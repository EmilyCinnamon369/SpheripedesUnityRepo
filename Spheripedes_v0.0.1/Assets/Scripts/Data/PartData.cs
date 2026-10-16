using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "NewPart", menuName = "Spheripedes/Part")]
public class PartData : ScriptableObject
{
    public string partName;
    public PartCategory category;
    public Sprite icon;
    public enum Rarity { Common, Uncommon, Rare, Epic, Legendary, Unique} // Check if this is the correct implementation of this enum

    [TextArea] public string description;

    public List<PartStat> stats = new();

    // Costs
    public int plantCost;
    public int meatCost;
    public int massCost;

    // id
    public string partId;   // unique string, e.g. "leg_armored_01"
    public Rarity rarity;
}