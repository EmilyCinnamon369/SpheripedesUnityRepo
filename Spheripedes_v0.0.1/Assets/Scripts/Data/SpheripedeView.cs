using System.Collections.Generic;
using UnityEngine;

public class SpheripedeView : MonoBehaviour {
    [SerializeField] private SpheripedeMover mover;
    [SerializeField] private SpheripedeSegment[] segments;
    [SerializeField] private SpheripedeLeg[] legs;
    [SerializeField] private SpheripedeSpriteSlot[] spriteSlots;
    [SerializeField] private SpriteRenderer[] legRenderers;  // all leg SpriteRenderers
    [SerializeField] private SpheripedeTemplate initialTemplate;
    public SpheripedeTemplate Template => initialTemplate;
    public Spheripede runtime;

    private SpheripedeTemplate _currentTemplate;

    private void Start() {
        // Initialize segments
        for (int i = 0; i < segments.Length; i++) {
            segments[i].Initialize(transform, mover);
        }

        // Initialize legs
        foreach (var leg in legs) {
            leg.Initialize(mover);
        }

        // Cache sprite slots
        if (spriteSlots == null || spriteSlots.Length == 0) {
            spriteSlots = GetComponentsInChildren<SpheripedeSpriteSlot>();
        }

        if (initialTemplate != null) {
            runtime = new Spheripede(initialTemplate);
            ApplyTemplate(initialTemplate);
        }
    }

    public void ApplyTemplate(SpheripedeTemplate template) {
        if (template == null) {
            Debug.LogWarning("SpheripedeView.ApplyTemplate: template is null.");
            return;
        }

        _currentTemplate = template;

        // Assign each slot based on its category
        foreach (var slot in spriteSlots) {
            PartData part = GetPartForCategory(template, slot.Category);
            if (part != null && part.icon != null) {
                slot.SetSprite(part.icon);
            } else {
                // If no part for this slot, hide the sprite (or show a placeholder)
                slot.SetSprite(null);
            }
        }

        if (legRenderers != null && legRenderers.Length > 0) {
            Sprite legSprite = template.legs != null ? template.legs.icon : null;
            foreach (var r in legRenderers) {
                if (r != null) r.sprite = legSprite;
            }
        }
    }

    private PartData GetPartForCategory(SpheripedeTemplate template, PartCategory category) {
        switch (category) {
            case PartCategory.Head:    return template.head;
            case PartCategory.Body:    return template.body;  // shared across all body segments
            case PartCategory.Legs:    return template.legs;
            case PartCategory.Rear:   return template.rear;  // queens use head sprite for now
            case PartCategory.Special: return template.special;
            default: return null;
        }
    }

    
}