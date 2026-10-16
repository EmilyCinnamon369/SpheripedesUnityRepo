[System.Serializable]
public struct PartStat {
    public enum StatType {
        MaxHealth,
        Attack,
        Defense,
        Speed,
        Stamina,
        ForagingOutput,
        HuntingOutput,
        Children}
    public float value;
    public bool isPercentage;
    public StatType type;
}