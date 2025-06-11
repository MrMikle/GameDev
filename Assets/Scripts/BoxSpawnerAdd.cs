using UnityEngine;

public class BoxSpawnerAdd : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;

    public void SpawnBox()
    {
        Quaternion rotation = Quaternion.Euler(0, 0, 0);
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
    }
}