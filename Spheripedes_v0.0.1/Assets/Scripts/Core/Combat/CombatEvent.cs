public enum CombatEventType {
    Attack,
    Miss,
    Death,
    BattleEnd,
}

public struct CombatEvent {
    public CombatEventType type;
    public int turnNumber;
    public int attackerTeamIndex;
    public int attackerSlotIndex;
    public int defenderTeamIndex;
    public int defenderSlotIndex;
    public int damageDealt;
    public bool isLethal;
    public string message;
}