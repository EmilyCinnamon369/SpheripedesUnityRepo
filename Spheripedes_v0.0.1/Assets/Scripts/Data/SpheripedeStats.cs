using System.Collections.Generic;
using UnityEngine;

public class SpheripedeStats {
    // Base values for a 'Pede with no parts
        // Stat meanings:
        //    (add stat meanings here lol)
    public const float BASE_MAX_HP = 5f;
    public const float BASE_ATTACK = 5f;
    public const float BASE_DEFENSE = 0f;
    public const float BASE_SPEED = 5f;

    public const float BASE_FORAGING = 1f;   // 1.0 = 100% (no bonus)
    public const float BASE_HUNTING = 0.1f;
    public const float BASE_CHILDREN = 0f;

    // Final computed values
    public float maxHP;
    public float attack;
    public float defense;
    public float speed;
    public float stamina;

    // misc stats
    public float foragingOutput;
    public float huntingOutput;
    public float children;

    // Costs
    public int totalPlantCost;
    public int totalMeatCost;
    public int totalMassCost;

    public static SpheripedeStats ComputeFrom(SpheripedeTemplate template) {
        var stats = new SpheripedeStats();

        // Start with base values
        stats.maxHP = BASE_MAX_HP;
        stats.attack = BASE_ATTACK;
        stats.defense = BASE_DEFENSE;
        stats.speed = BASE_SPEED;
        stats.stamina = BASE_STAMINA;
        stats.foragingOutput = BASE_FORAGING;
        stats.huntingOutput = BASE_HUNTING;
        stats.children = BASE_CHILDREN;

        // Collect all parts
        var parts = new[] { template.head, template.body, template.rear, template.antennae, template.eyes, template.mouth, template.legs, template.stinger, template.special};

        foreach (var part in parts) {
            if (part == null) continue;
            stats.ApplyPart(part);
        }

        // Clamp to sane minimums
        stats.ClampValues();

        return stats;
    }

    private void ApplyPart(PartData part) {
        // Apply costs
        totalPlantCost += part.plantCost;
        totalMeatCost += part.meatCost;
        totalMassCost += part.massCost;

        // Apply stat modifiers
        foreach (var stat in part.stats) {
            ApplyStat(stat);
        }
    }

    private void ApplyStat(PartStat stat) {
        // For percentages, we ADD to the current value.
        // (A +20% foraging bonus on a base of 1.0 makes it 1.2)
        switch (stat.type) {
            case PartStat.StatType.MaxHealth:
                maxHP += stat.isPercentage ? maxHP * stat.value : stat.value;
                break;
            case PartStat.StatType.Attack:
                attack += stat.isPercentage ? attack * stat.value : stat.value;
                break;
            case PartStat.StatType.Defense:
                defense += stat.isPercentage ? defense * stat.value : stat.value;
                break;
            case PartStat.StatType.Speed:
                speed += stat.isPercentage ? speed * stat.value : stat.value;
                break;
            case PartStat.StatType.Stamina:
                stamina += stat.isPercentage ? stamina * stat.value : stat.value;
                break;
            case PartStat.StatType.ForagingOutput:
                foragingOutput += stat.isPercentage ? foragingOutput * stat.value : stat.value;
                break;
            case PartStat.StatType.HuntingOutput:
                huntingOutput += stat.isPercentage ? huntingOutput * stat.value : stat.value;
                break;
            case PartStat.StatType.Children:
                children += stat.isPercentage ? children * stat.value : stat.value;
                break;
            // BuildCostReduction is handled at build time, not here
        }
    }

    private void ClampValues() {
        maxHP = Mathf.Max(1f, maxHP);
        attack = Mathf.Max(0f, attack);
        defense = Mathf.Max(0f, defense);
        speed = Mathf.Max(1f, speed);
        stamina = Mathf.Max(1f, stamina);
        foragingOutput = Mathf.Max(0f, foragingOutput);
        huntingOutput = Mathf.Max(0f, huntingOutput);
        children = Mathf.Max(1f, children);
    }
}