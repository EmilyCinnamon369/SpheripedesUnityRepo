[System.Serializable]
public struct CombatLogEntry {
    public int attackerIndex;   // index into the attacker team array
    public int defenderIndex;   // index into the defender team array
    public int damageDealt;
    public bool isLethal;
    public int turnNumber;
}