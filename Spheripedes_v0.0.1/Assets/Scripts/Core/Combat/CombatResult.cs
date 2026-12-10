using System.Collections.Generic;

public class CombatResult {
    public List<CombatEvent> events = new();
    public int winningTeam = -1;
    public bool HasWinner => winningTeam != -1;
}