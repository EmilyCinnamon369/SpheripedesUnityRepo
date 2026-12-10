using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CombatUnit {
    public int teamIndex;          // 0 = attackers, 1 = defenders
    public int slotIndex;          // index within the team
    public string displayName;

    // Stats (copied from SpheripedeStats at battle start)
    public float maxHP;
    public float currentHP;
    public float attack;
    public float defense;
    public float speed;
    public float stamina;

    // AI
    public AIBehavior behavior;

    public bool IsAlive => currentHP > 0f;

    public static CombatUnit FromTemplate(SpheripedeTemplate template, int teamIndex, int slotIndex) {
        var s = template.GetStats();
        return new CombatUnit {
            teamIndex = teamIndex,
            slotIndex = slotIndex,
            displayName = template.templateName,
            maxHP = s.maxHP,
            currentHP = s.maxHP,
            attack = s.attack,
            defense = s.defense,
            speed = s.speed,
            behavior = template.defaultBehavior,
        };
    }

    public static CombatUnit FromSpheripede(Spheripede pede, int teamIndex, int slotIndex) {
        var s = pede.stats;
        return new CombatUnit {
            teamIndex = teamIndex,
            slotIndex = slotIndex,
            displayName = pede.template != null ? pede.template.templateName : $"Pede {slotIndex}",
            maxHP = s.maxHP,
            currentHP = s.maxHP,
            attack = s.attack,
            defense = s.defense,
            speed = s.speed,
            behavior = pede.template != null ? pede.template.defaultBehavior : AIBehavior.Normal,
        };
    }
}