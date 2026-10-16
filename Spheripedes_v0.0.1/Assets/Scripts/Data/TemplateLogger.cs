using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class TemplateLogger : MonoBehaviour {
    [SerializeField] private List<SpheripedeTemplate> allTemplates;

    private void Start() {
        if (allTemplates == null || allTemplates.Count == 0) {
            Debug.LogWarning("TemplateLogger: No templates assigned in the Inspector.");
            return;
        }

        Debug.Log($"===== {allTemplates.Count} TEMPLATE(S) LOADED =====");

        foreach (var template in allTemplates) {
            if (template == null) {
                Debug.LogWarning("TemplateLogger: Found a null entry in the templates list.");
                continue;
            }

            Debug.Log(FormatTemplate(template));
        }

        Debug.Log("===== END OF TEMPLATE LIST =====");
    }

    private string FormatTemplate(SpheripedeTemplate template) {
        var sb = new StringBuilder();

        sb.AppendLine($"=== {template.templateName} ===");

        // Slots
        sb.AppendLine("  Slots:");
        sb.AppendLine($"    Head:    {SlotName(template.head)}");
        sb.AppendLine($"    Body:    {SlotName(template.body)}");
        sb.AppendLine($"    Legs:    {SlotName(template.legs)}");
        sb.AppendLine($"    Mouth:    {SlotName(template.mouth)}");
        sb.AppendLine($"    Terminal:    {SlotName(template.terminal)}");
        sb.AppendLine($"    Antenna:    {SlotName(template.antenna)}");
        sb.AppendLine($"    Special: {SlotName(template.special)}");

        // AI behavior
        sb.AppendLine($"  AI Behavior: {template.defaultBehavior}");

        // Stats
        var stats = template.GetStats();
        sb.AppendLine("  Computed Stats:");
        sb.AppendLine($"    Max HP:     {stats.maxHP:0.#}");
        sb.AppendLine($"    Attack:     {stats.attack:0.#}");
        sb.AppendLine($"    Defense:    {stats.defense:0.#}");
        sb.AppendLine($"    Speed:      {stats.speed:0.#}");
        sb.AppendLine($"    Stamina:    {stats.stamina:0.#}");
        sb.AppendLine($"    Foraging:   {stats.foragingOutput * 100f:0.#}%");
        sb.AppendLine($"    Hunting:    {stats.huntingOutput * 100f:0.#}%");
        sb.AppendLine($"    Child Output:  {stats.children * 100f:0.#}%");

        sb.AppendLine($"  Total Cost: {stats.totalPlantCost} plants / {stats.totalMeatCost} meat / {stats.totalMassCost} mass");

        return sb.ToString();
    }

    private string SlotName(PartData part) {
        return part != null ? part.partName : "(empty)";
    }
}