using UnityEngine;

public class SpheripedeMover : MonoBehaviour {
    [SerializeField] private float moveSpeed = 2f;
    private Vector3 _targetPosition;

    public Vector2 Velocity => (_targetPosition - transform.position).normalized;
    public bool IsMoving => Vector3.Distance(transform.position, _targetPosition) > 0.05f;

    private void Start() {
        _targetPosition = transform.position;
    }

    private void Update() {
        if (Input.GetMouseButtonDown(0)) {
            var mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0;
            _targetPosition = mouseWorld;
        }

        transform.position = Vector3.MoveTowards(
            transform.position, _targetPosition, moveSpeed * Time.deltaTime);
    }
}