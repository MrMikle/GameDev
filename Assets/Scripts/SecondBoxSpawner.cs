using UnityEngine;

public class SecondBoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public Quaternion rotation = Quaternion.Euler(0, 0, 0);

    public void StartSpawning()
    {
        InvokeRepeating(nameof(SpawnBox), 1f, spawnInterval);
    }

    public void StopSpawning()
    {
        CancelInvoke(nameof(SpawnBox));
    }


    public void SpawnBox()
    {
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
    }
}