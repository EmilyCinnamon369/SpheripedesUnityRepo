using System.Text;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public class PartListUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI outputText;
    [SerializeField] private List<PartData> allParts;

    private void Start() {
        var sb = new StringBuilder();
        foreach (var part in allParts) {
            sb.AppendLine(FormatPart(part));
            sb.AppendLine(); // blank line between parts
        }
        outputText.text = sb.ToString();
    }

    private string FormatPart(PartData part) {
        var sb = new StringBuilder();
        sb.AppendLine(part.partName);
        sb.AppendLine($"Category: {part.category}");
        sb.AppendLine($"Rarity: {part.rarity}");
        sb.AppendLine($"Cost: {part.plantCost}p / {part.meatCost}m / {part.massCost}m");

        if (part.stats.Count > 0) {
            sb.AppendLine("Stats:");
            foreach (var stat in part.stats) {
                string sign = stat.value >= 0 ? "+" : "";
                string suffix = stat.isPercentage ? "%" : "";
                float displayValue = stat.isPercentage ? stat.value * 100f : stat.value;
                sb.AppendLine($"  {stat.type}: {sign}{displayValue:0.#}{suffix}");
            }
        }

        return sb.ToString();
    }
}

//public class PartListUI : MonoBehaviour {
//    [SerializeField] private Transform contentParent;      // drag the Content transform here
//    [SerializeField] private GameObject partRowPrefab;     // drag the prefab here
//    [SerializeField] private List<PartData> allParts;      // drag all your part assets here
//
  //  void Start() {
    //    foreach (var part in allParts) {
      //      var row = Instantiate(partRowPrefab, contentParent);
        //    var texts = row.GetComponentsInChildren<TextMeshProUGUI>();
          //  texts[0].text = part.partName;
//
            // Build a readable stat string
  //          var statLines = new List<string>();
    //        foreach (var stat in part.stats) {
      //          string sign = stat.value >= 0 ? "+" : "";
        //        string suffix = stat.isPercentage ? "%" : "";
          //      float displayValue = stat.isPercentage ? stat.value * 100f : stat.value;
            //    statLines.Add($"{stat.type}: {sign}{displayValue:0.#}{suffix}");
            //}
            //texts[1].text = string.Join("\n", statLines);
        //}
    //}
//}