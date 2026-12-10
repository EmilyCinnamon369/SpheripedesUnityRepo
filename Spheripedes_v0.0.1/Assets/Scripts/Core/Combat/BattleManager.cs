using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class BattleManager : MonoBehaviourPunCallbacks {
    [Header("Team Data")]
    [SerializeField] private SpheripedeTemplate[] availableTemplates;
    [SerializeField] private PartDatabase partDatabase;

    [Header("Views")]
    [SerializeField] private SpheripedeView[] attackerViews;
    [SerializeField] private SpheripedeView[] defenderViews;
    [SerializeField] private GameObject spheripedePrefab;
    [SerializeField] private TMPro.TextMeshProUGUI resultText;

    private Dictionary<int, List<string>> _submittedTeams = new();

    // --- Ready button entry point ---

    public void OnReadyButtonClicked() {
        if (SpheripedeBattleHandoff.ConfirmedTeamIds == null ||
            SpheripedeBattleHandoff.ConfirmedTeamIds.Count == 0) {
            Debug.LogWarning("Ready clicked but no team was handed off. Did the player confirm in the launcher?");
            return;
        }

        var teamIds = SpheripedeBattleHandoff.ConfirmedTeamIds;
        Debug.Log($"Ready clicked. Submitting {teamIds.Count} template(s).");
        SubmitTeam(teamIds);

        // Clear so a second click doesn't resubmit
        SpheripedeBattleHandoff.ConfirmedTeamIds = null;
    }

    // --- Network-facing API ---

    public void SubmitTeam(List<string> templateIds) {
        // Defensive: replace any nulls with empty strings
        var cleaned = new List<string>();
        foreach (var id in templateIds) {
            cleaned.Add(id ?? "");
        }

        Debug.Log($"SubmitTeam: sending {cleaned.Count} template(s) to Master.");
        photonView.RPC("RPC_ReceiveTeam", RpcTarget.MasterClient,
            PhotonNetwork.LocalPlayer.ActorNumber, cleaned.ToArray());
    }

    [PunRPC]
    private void RPC_ReceiveTeam(int actorNumber, string[] templateIds) {
        if (!PhotonNetwork.IsMasterClient) return;

        _submittedTeams[actorNumber] = new List<string>(templateIds);
        Debug.Log($"Master received team from actor {actorNumber}. " +
                  $"({_submittedTeams.Count}/{PhotonNetwork.CurrentRoom.PlayerCount})");

        if (_submittedTeams.Count == PhotonNetwork.CurrentRoom.PlayerCount) {
            StartBattle();
        }
    }

    // --- Master-only battle orchestration ---

    private void StartBattle() {
        var actorIds = new List<int>(_submittedTeams.Keys);
        actorIds.Sort();

        var attackerIds = _submittedTeams[actorIds[0]];
        var defenderIds = _submittedTeams[actorIds[1]];

        var attackers = new List<CombatUnit>();
        for (int i = 0; i < attackerIds.Count; i++)
            attackers.Add(BuildUnitFromSerialized(attackerIds[i], 0, i));

        var defenders = new List<CombatUnit>();
        for (int i = 0; i < defenderIds.Count; i++)
            defenders.Add(BuildUnitFromSerialized(defenderIds[i], 1, i));

        var sim = new CombatSimulator(seed: 42);
        var result = sim.Simulate(attackers, defenders);
        var log = CombatSimulator.ToLogEntries(result);

        // Flatten the log to primitive arrays (Photon can't serialize custom structs)
        int[] atkIdx = new int[log.Length];
        int[] defIdx = new int[log.Length];
        int[] dmg = new int[log.Length];
        bool[] lethal = new bool[log.Length];
        int[] turn = new int[log.Length];
        for (int i = 0; i < log.Length; i++) {
            atkIdx[i] = log[i].attackerIndex;
            defIdx[i] = log[i].defenderIndex;
            dmg[i] = log[i].damageDealt;
            lethal[i] = log[i].isLethal;
            turn[i] = log[i].turnNumber;
        }

        // Broadcast teams, log, and the actor assignments so each client can identify itself
        photonView.RPC("RPC_StartBattlePlayback",
            RpcTarget.All,
            attackerIds.ToArray(), defenderIds.ToArray(),
            result.winningTeam,
            actorIds[0], actorIds[1],
            atkIdx, defIdx, dmg, lethal, turn);
    }

    [PunRPC]
    private void RPC_StartBattlePlayback(
        string[] attackerTemplateIds,
        string[] defenderTemplateIds,
        int winningTeam,
        int attackerActor,
        int defenderActor,
        int[] atkIdx, int[] defIdx, int[] dmg, bool[] lethal, int[] turn)
    {
        // 1. Rebuild the CombatLogEntry[] from parallel arrays
        var log = new CombatLogEntry[atkIdx.Length];
        for (int i = 0; i < log.Length; i++) {
            log[i] = new CombatLogEntry {
                attackerIndex = atkIdx[i],
                defenderIndex = defIdx[i],
                damageDealt = dmg[i],
                isLethal = lethal[i],
                turnNumber = turn[i],
            };
        }

        // 2. Spawn views for both teams
        var attackers = SpawnTeam(attackerTemplateIds, isAttacker: true);
        var defenders = SpawnTeam(defenderTemplateIds, isAttacker: false);

        // 3. Store them (for the playback and for future cleanup)
        attackerViews = attackers;
        defenderViews = defenders;

        // 4. Play, and show the result when playback finishes
        BattlePlaybackController.Instance.Play(log, attackers, defenders,
            onComplete: () => ShowResult(winningTeam, attackerActor, defenderActor));
    }

    // --- Serialization helpers ---

    private CombatUnit BuildUnitFromSerialized(string serialized, int teamIndex, int slotIndex) {
        if (string.IsNullOrEmpty(serialized)) {
            Debug.LogWarning($"BuildUnitFromSerialized: empty string for team {teamIndex}, slot {slotIndex}.");
            return null;
        }

        var parts = serialized.Split('|');
        if (parts.Length < 8) {
            Debug.LogWarning($"BuildUnitFromSerialized: expected 8 parts, got {parts.Length}.");
            return null;
        }

        var template = ScriptableObject.CreateInstance<SpheripedeTemplate>();
        template.head     = FindPartById(parts[0]);
        template.body     = FindPartById(parts[1]);
        template.legs     = FindPartById(parts[2]);
        template.eyes     = FindPartById(parts[3]);
        template.antennae = FindPartById(parts[4]);
        template.rear     = FindPartById(parts[5]);
        template.mouth    = FindPartById(parts[6]);
        template.special  = FindPartById(parts[7]);

        var pede = new Spheripede(template);
        return CombatUnit.FromSpheripede(pede, teamIndex, slotIndex);
    }

    private PartData FindPartById(string partId) {
        if (string.IsNullOrEmpty(partId)) return null;
        if (partDatabase == null) {
            Debug.LogError("BattleManager: partDatabase is not assigned. Can't look up parts.");
            return null;
        }
        foreach (var part in partDatabase.AllParts) {
            if (part != null && part.partId == partId) return part;
        }
        Debug.LogWarning($"BattleManager: no part with id '{partId}' found.");
        return null;
    }

    private SpheripedeTemplate BuildTemplateFromSerialized(string serialized) {
        var parts = serialized.Split('|');
        var template = ScriptableObject.CreateInstance<SpheripedeTemplate>();
        template.head     = FindPartById(parts.Length > 0 ? parts[0] : "");
        template.body     = FindPartById(parts.Length > 1 ? parts[1] : "");
        template.legs     = FindPartById(parts.Length > 2 ? parts[2] : "");
        template.eyes     = FindPartById(parts.Length > 3 ? parts[3] : "");
        template.antennae = FindPartById(parts.Length > 4 ? parts[4] : "");
        template.rear     = FindPartById(parts.Length > 5 ? parts[5] : "");
        template.mouth    = FindPartById(parts.Length > 6 ? parts[6] : "");
        template.special  = FindPartById(parts.Length > 7 ? parts[7] : "");
        return template;
    }

    // --- View spawning ---

    private SpheripedeView[] SpawnTeam(string[] templateIds, bool isAttacker) {
        var views = new SpheripedeView[templateIds.Length];
        for (int i = 0; i < templateIds.Length; i++) {
            var template = BuildTemplateFromSerialized(templateIds[i]);

            var viewGO = Instantiate(spheripedePrefab);
            var view = viewGO.GetComponent<SpheripedeView>();
            view.ApplyTemplate(template);

            // Position: attackers on the left, defenders on the right, staggered vertically
            float x = isAttacker ? -5f : 5f;
            float y = i * 1.5f - (templateIds.Length - 1) * 0.75f;
            viewGO.transform.position = new Vector3(x, y, 0);

            // Flip defenders to face attackers
            if (!isAttacker) viewGO.transform.localScale = new Vector3(-1, 1, 1);

            views[i] = view;
        }
        return views;
    }

    // --- Result display ---

    private void ShowResult(int winningTeam, int attackerActor, int defenderActor) {
        if (resultText == null) {
            Debug.LogWarning("BattleManager: resultText is not assigned in the Inspector.");
            return;
        }

        int localActor = PhotonNetwork.LocalPlayer.ActorNumber;
        bool localIsAttacker = (localActor == attackerActor);

        Debug.Log($"ShowResult: local={localActor}, attacker={attackerActor}, defender={defenderActor}, winner={winningTeam}, localIsAttacker={localIsAttacker}");

        if (winningTeam == -1) {
            resultText.text = "Draw!";
            resultText.color = Color.white;
        } else if ((winningTeam == 0 && localIsAttacker) || (winningTeam == 1 && !localIsAttacker)) {
            resultText.text = "You Win!";
            resultText.color = new Color(1f, 0.85f, 0.1f);
        } else {
            resultText.text = "You Lost";
            resultText.color = new Color(0.9f, 0.2f, 0.2f);
        }
    }
}