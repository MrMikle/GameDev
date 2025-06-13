using UnityEngine;

public class FirstBoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public Quaternion rotation = Quaternion.Euler(0, 0, 0);

    private void Start()
    {
        InvokeRepeating(nameof(SpawnBox), 1f, spawnInterval);
    }

    public void SpawnBox()
    {
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
    }
}