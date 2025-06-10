using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;
    public Vector3 moveDirection = new Vector3(0, 0, 1);
    public float moveSpeed = 1.5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnBox), 1f, spawnInterval);
    }

    void SpawnBox()
    {
        Quaternion rotation = Quaternion.Euler(0, 90, 0);
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
        box.AddComponent<BoxMover>().Init(moveDirection, moveSpeed);
    }
}