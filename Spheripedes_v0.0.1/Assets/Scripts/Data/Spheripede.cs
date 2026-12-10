using UnityEngine;

public class Spheripede {
    public SpheripedeTemplate template;
    public SpheripedeStats stats;

    public float currentHP;
    public bool hasActedToday;

    public Spheripede(SpheripedeTemplate template) {
        this.template = template;
        this.stats = template.GetStats();
        this.currentHP = stats.maxHP;
    }

    public bool IsAlive => currentHP > 0f;

    public void TakeDamage(float amount) {
        currentHP = Mathf.Max(0f, currentHP - amount);
    }

    public void Heal(float amount) {
        currentHP = Mathf.Min(stats.maxHP, currentHP + amount);
    }

    public void ResetForNewDay() {
        hasActedToday = false;
        Heal(stats.maxHP * 0.1f);
    }
}