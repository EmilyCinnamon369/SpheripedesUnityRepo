using System.Collections.Generic;
using UnityEngine;

public class SpheripedeStats {
    // Stats
    public float maxHP;
    public float attack;
    public float defense;
    public float speed;

    // misc stats
    public float foragingOutput;// acts as a percentage
    public float huntingOutput;
    public float children;

    // Costs
    public int totalPlantCost;
    public int totalMeatCost;
    public int totalMassCost;

    public static SpheripedeStats ComputeFrom(SpheripedeTemplate template) {
        var stats = new SpheripedeStats();

        // Start with base values
        stats.maxHP = 0;
        stats.attack = 0;
        stats.defense = 0;
        stats.speed = 0;
        stats.foragingOutput = 0;
        stats.huntingOutput = 0;
        stats.children = 0;

        // Collect all parts
        var parts = new[] { template.head, template.body, template.antennae, template.eyes, template.mouth, template.legs, template.rear, template.special};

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
        foragingOutput = Mathf.Max(0f, foragingOutput);
        huntingOutput = Mathf.Max(0f, huntingOutput);
        children = Mathf.Max(1f, children);
    }
}