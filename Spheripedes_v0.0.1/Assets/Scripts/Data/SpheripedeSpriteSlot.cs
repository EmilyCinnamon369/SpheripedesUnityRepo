using UnityEngine;

public class SpheripedeSpriteSlot : MonoBehaviour {
    [SerializeField] private PartCategory category;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public PartCategory Category => category;

    private void Awake() {
        if (spriteRenderer == null) {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void SetSprite(Sprite sprite) {
        if (spriteRenderer != null) {
            spriteRenderer.sprite = sprite;
        }
    }

    public SpriteRenderer Renderer => spriteRenderer;
}