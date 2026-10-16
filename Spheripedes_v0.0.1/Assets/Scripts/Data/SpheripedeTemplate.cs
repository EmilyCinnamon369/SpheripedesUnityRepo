using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTemplate", menuName = "Spheripedes/Template")]
public class SpheripedeTemplate : ScriptableObject {
    [Header("Identity")]
    public string templateName = "New Spheripede";
    public Sprite portrait;

    [Header("Parts")]
    public PartData head;
    public PartData antenna;
    public PartData terminal;
    public PartData mouth;
    public PartData body;
    public PartData legs;
    public PartData special;

    [Header("AI")]
    public AIBehavior defaultBehavior = AIBehavior.Normal;

    // Cached stats — computed once, reused
    private SpheripedeStats _cachedStats;

    public SpheripedeStats GetStats() {
        if (_cachedStats == null) {
            _cachedStats = SpheripedeStats.ComputeFrom(this);
        }
        return _cachedStats;
    }

    // Called by Unity when the asset is edited in the Inspector
    private void OnValidate() {
        _cachedStats = null; // invalidate cache
    }
}