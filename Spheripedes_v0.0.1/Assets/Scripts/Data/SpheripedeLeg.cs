using UnityEngine;

public class SpheripedeLeg : MonoBehaviour {
    [SerializeField] private float stepAmplitude = 25f;    // degrees
    [SerializeField] private float stepFrequency = 8f;
    [SerializeField] private float baseAngle = 0f;         // resting rotation
    [SerializeField] private int phaseOffset = 0;          // 0 or 1 for left/right

    private SpheripedeMover _mover;

    public void Initialize(SpheripedeMover mover) {
        _mover = mover;
    }

    private void Update() {
        if (_mover == null) return;

        if (_mover.IsMoving) {
            // Walk cycle: sine wave rotation
            float t = Time.time + phaseOffset * Mathf.PI;  // 0 or π phase
            float angle = Mathf.Sin(t * stepFrequency) * stepAmplitude;
            transform.localRotation = Quaternion.Euler(0, 0, baseAngle + angle);
        } else {
            // Idle: return to rest
            transform.localRotation = Quaternion.Euler(0, 0, baseAngle);
        }
    }
}