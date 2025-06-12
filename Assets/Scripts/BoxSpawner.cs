using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnBox), 1f, spawnInterval);
    }

    public void SpawnBox()
    {
        Quaternion rotation = Quaternion.Euler(0, 90, 0);
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
    }
}