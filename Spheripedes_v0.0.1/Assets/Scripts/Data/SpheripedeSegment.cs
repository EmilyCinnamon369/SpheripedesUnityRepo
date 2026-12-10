using UnityEngine;

public class SpheripedeSegment : MonoBehaviour {
    [Header("Chain")]
    [SerializeField] private int index;
    [SerializeField] private float spacing = 0.4f;
    [SerializeField] private float followSmoothness = 8f;

    [Header("Idle Bob")]
    [SerializeField] private float idleAmplitude = 0.03f;
    [SerializeField] private float idleFrequency = 1.5f;

    [Header("Move Bob")]
    [SerializeField] private float moveAmplitude = 0.08f;
    [SerializeField] private float moveFrequency = 6f;
    [SerializeField] private float phaseDelayPerSegment = 0.4f;

    private Transform _anchor;
    private SpheripedeMover _mover;

    public void Initialize(Transform anchor, SpheripedeMover mover) {
        _anchor = anchor;
        _mover = mover;
    }

    private void LateUpdate() {
        if (_anchor == null || _mover == null) {
            Debug.LogError($"{name}: anchor or mover is NULL. Initialize() not called?");
            return;
        }

        Vector3 baseTarget = _anchor.position - _anchor.right * (index * spacing);

        //Debug.Log($"{name}: idx={index}, spacing={spacing}, baseTarget={baseTarget}, current={transform.position}, anchor={_anchor.position}");
        //Debug.Log($"  bob: index={index}, phaseDelay={phaseDelayPerSegment}, time={Time.time}, bobY={ComputeBobOffset()}");

        transform.position = Vector3.Lerp(transform.position, baseTarget, followSmoothness * Time.deltaTime);
        transform.position += new Vector3(0, ComputeBobOffset(), 0);
    }

    private float ComputeBobOffset() {
        float t = Time.time + index * phaseDelayPerSegment;
        float idle = Mathf.Sin(t * idleFrequency) * idleAmplitude;
        float move = Mathf.Sin(t * moveFrequency) * moveAmplitude;

        float speedFactor = _mover.IsMoving ? 1f : 0f;
        return Mathf.Lerp(idle, move, speedFactor);
    }
}