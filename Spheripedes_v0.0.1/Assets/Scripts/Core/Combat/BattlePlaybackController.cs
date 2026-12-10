using System.Collections;
using UnityEngine;

public class BattlePlaybackController : MonoBehaviour {
    public static BattlePlaybackController Instance { get; private set; }

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Play(CombatLogEntry[] log, SpheripedeView[] attackers, SpheripedeView[] defenders, System.Action onComplete = null) {
        StartCoroutine(PlayRoutine(log, attackers, defenders, onComplete));
    }

    private IEnumerator PlayRoutine(CombatLogEntry[] log, SpheripedeView[] attackers, SpheripedeView[] defenders, System.Action onComplete) {
        foreach (var entry in log) {
            var attacker = attackers[entry.attackerIndex];
            var defender = defenders[entry.defenderIndex];

            if (attacker == null || defender == null) continue;

            Debug.Log($"Turn {entry.turnNumber}: {attacker.name} hits {defender.name} for {entry.damageDealt}");

            yield return new WaitForSeconds(0.3f);

            if (entry.isLethal) {
                defender.gameObject.SetActive(false);
                yield return new WaitForSeconds(0.3f);
            }
        }

        // Notify caller that playback is finished
        onComplete?.Invoke();
    }
}