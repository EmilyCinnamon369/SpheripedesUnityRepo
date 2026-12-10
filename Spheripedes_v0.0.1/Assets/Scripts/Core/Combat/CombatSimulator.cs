using System.Collections.Generic;

public class CombatSimulator {
    private const float DEFENSE_SCALING = 100f;
    private const float MIN_DAMAGE = 1f;
    private const int MAX_TURNS = 200;

    private System.Random _rng;

    public CombatSimulator(int seed) {
        _rng = new System.Random(seed);
    }

    public CombatResult Simulate(List<CombatUnit> attackers, List<CombatUnit> defenders) {
        var result = new CombatResult();
        var allUnits = new List<CombatUnit>(attackers);
        allUnits.AddRange(defenders);

        int turn = 1;
        while (turn <= MAX_TURNS) {
            bool attackersAlive = attackers.Exists(u => u.IsAlive);
            bool defendersAlive = defenders.Exists(u => u.IsAlive);
            if (!attackersAlive || !defendersAlive) break;

            var order = new List<CombatUnit>(allUnits);
            order.Sort((a, b) => b.speed.CompareTo(a.speed));

            foreach (var actor in order) {
                if (!actor.IsAlive) continue;

                var enemies = actor.teamIndex == 0 ? defenders : attackers;
                var target = PickTarget(actor, enemies);
                if (target == null) continue;

                var evt = ResolveAttack(actor, target, turn);
                result.events.Add(evt);

                if (!enemies.Exists(u => u.IsAlive)) break;
            }

            turn++;
        }

        bool attackersSurvived = attackers.Exists(u => u.IsAlive);
        bool defendersSurvived = defenders.Exists(u => u.IsAlive);
        if (attackersSurvived && !defendersSurvived) result.winningTeam = 0;
        else if (defendersSurvived && !attackersSurvived) result.winningTeam = 1;
        else result.winningTeam = -1;

        result.events.Add(new CombatEvent {
            type = CombatEventType.BattleEnd,
            turnNumber = turn,
            message = $"Battle ended. Winner: {result.winningTeam}",
        });

        return result;
    }

    private CombatUnit PickTarget(CombatUnit actor, List<CombatUnit> enemies) {
        var alive = enemies.FindAll(u => u.IsAlive);
        if (alive.Count == 0) return null;

        switch (actor.behavior) {
            case AIBehavior.Frontline:
                alive.Sort((a, b) => a.currentHP.CompareTo(b.currentHP));
                return alive[0];
            case AIBehavior.Backline:
                alive.Sort((a, b) => b.attack.CompareTo(a.attack));
                return alive[0];
            default:
                return alive[_rng.Next(alive.Count)];
        }
    }

    private CombatEvent ResolveAttack(CombatUnit actor, CombatUnit target, int turn) {
        float rawDamage = actor.attack * (DEFENSE_SCALING / (DEFENSE_SCALING + target.defense));
        int damage = (int)System.Math.Max(MIN_DAMAGE, rawDamage);

        target.currentHP -= damage;
        if (target.currentHP < 0) target.currentHP = 0;

        bool lethal = !target.IsAlive;

        return new CombatEvent {
            type = CombatEventType.Attack,
            turnNumber = turn,
            attackerTeamIndex = actor.teamIndex,
            attackerSlotIndex = actor.slotIndex,
            defenderTeamIndex = target.teamIndex,
            defenderSlotIndex = target.slotIndex,
            damageDealt = damage,
            isLethal = lethal,
            message = $"{actor.displayName} hits {target.displayName} for {damage}{(lethal ? " (LETHAL!)" : "")}",
        };
    }

    public static CombatLogEntry[] ToLogEntries(CombatResult result) {
        var entries = new List<CombatLogEntry>();
        foreach (var evt in result.events) {
            if (evt.type != CombatEventType.Attack) continue;
            entries.Add(new CombatLogEntry {
                attackerIndex = evt.attackerSlotIndex,
                defenderIndex = evt.defenderSlotIndex,
                damageDealt = evt.damageDealt,
                isLethal = evt.isLethal,
                turnNumber = evt.turnNumber,
            });
        }
        return entries.ToArray();
    }
}