using UnityEngine;

public class SpheripedeSpawner : MonoBehaviour {
    [SerializeField] private SpheripedeView spheripedePrefab;
    [SerializeField] private SpheripedeTemplate templateToSpawn;
    [SerializeField] private Vector3 spawnPosition = Vector3.zero;

    private void Start() {
        if (templateToSpawn != null) {
            Spawn(templateToSpawn, spawnPosition);
        }
    }

    public SpheripedeView Spawn(SpheripedeTemplate template, Vector3 position) {
        Debug.Log("Spawning");
        if (spheripedePrefab == null) {
            Debug.LogError("SpheripedeSpawner: No prefab assigned.");
            return null;
        }

        var instance = Instantiate(spheripedePrefab, position, Quaternion.identity);
        instance.ApplyTemplate(template);
        return instance;
    }
}