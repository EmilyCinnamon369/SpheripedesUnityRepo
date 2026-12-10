using System.Collections.Generic;
using UnityEngine;

public class BattleDebugManager : MonoBehaviour {
    [SerializeField] private SpheripedeView[] attackerViews;
    [SerializeField] private SpheripedeView[] defenderViews;

    public void RunBattle() {
        // 1. Convert views to CombatUnits
        var attackers = new List<CombatUnit>();
        for (int i = 0; i < attackerViews.Length; i++) {
            if (attackerViews[i] == null || attackerViews[i].runtime == null) {
                Debug.LogWarning($"Attacker {i} is missing runtime.");
                continue;
            }
            attackers.Add(CombatUnit.FromSpheripede(attackerViews[i].runtime, 0, i));
        }

        var defenders = new List<CombatUnit>();
        for (int i = 0; i < defenderViews.Length; i++) {
            if (defenderViews[i] == null || defenderViews[i].runtime == null) {
                Debug.LogWarning($"Defender {i} is missing runtime.");
                continue;
            }
            defenders.Add(CombatUnit.FromSpheripede(defenderViews[i].runtime, 1, i));
        }

        // 2. Run the simulation
        var sim = new CombatSimulator(seed: 42);
        var result = sim.Simulate(attackers, defenders);

        // 3. Log the result
        Debug.Log($"=== BATTLE RESULT: winner = team {result.winningTeam} ===");
        foreach (var evt in result.events) {
            Debug.Log($"[T{evt.turnNumber}] {evt.message}");
        }

        // 4. Convert to playback log and play back
        var log = CombatSimulator.ToLogEntries(result);
        BattlePlaybackController.Instance.Play(log, attackerViews, defenderViews);
    }
}