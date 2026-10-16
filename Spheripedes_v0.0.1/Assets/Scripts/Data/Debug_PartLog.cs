using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Debug_PartLog : MonoBehaviour {
    [SerializeField] private List<PartData> allParts;

    private void Start() {
        if (allParts == null || allParts.Count == 0) {
            Debug.LogWarning("PartLogger: No parts assigned in the Inspector.");
            return;
        }

        Debug.Log($"===== {allParts.Count} PART(S) LOADED =====");

        foreach (var part in allParts) {
            if (part == null) {
                Debug.LogWarning("PartLogger: Found a null entry in the parts list.");
                continue;
            }

            Debug.Log(FormatPart(part));
        }

        Debug.Log("===== END OF PART LIST =====");
    }

    private string FormatPart(PartData part) {
        var sb = new StringBuilder();

        sb.AppendLine($"--- {part.partName} ---");
        sb.AppendLine($" ID: {part.partId}");
        sb.AppendLine($" Category: {part.category}");
        sb.AppendLine($" Rarity: {part.rarity}");
        sb.AppendLine($" Cost: {part.plantCost} Plant / {part.meatCost} Meat / {part.massCost} Mass");

        if (!string.IsNullOrEmpty(part.description)) {
            sb.AppendLine($" Desc: {part.description}");
        }

        if (part.stats != null && part.stats.Count > 0) {
            sb.AppendLine($"  Stats ({part.stats.Count}):");
            foreach (var stat in part.stats) {
                string sign = stat.value >= 0 ? "+" : "";
                string suffix = stat.isPercentage ? "%" : "";
                float displayValue = stat.isPercentage ? stat.value * 100f : stat.value;
                sb.AppendLine($"    {stat.type}: {sign}{displayValue:0.#}{suffix}");
            }
        } else {
            sb.AppendLine(" Stats: (none)");
        }

        return sb.ToString();
    }
}