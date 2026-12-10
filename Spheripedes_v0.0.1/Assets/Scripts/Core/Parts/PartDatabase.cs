using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PartDatabase", menuName = "Spheripedes/Part Database")]
public class PartDatabase : ScriptableObject {
    [SerializeField] private List<PartData> allParts = new();

    public IReadOnlyList<PartData> AllParts => allParts;

    public List<PartData> GetPartsByCategory(PartCategory category) {
        var result = new List<PartData>();
        foreach (var part in allParts) {
            if (part != null && part.category == category) {
                result.Add(part);
            }
        }
        return result;
    }
}