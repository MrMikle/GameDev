using UnityEngine;

public class BoxSpawnerAdd : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;
    public Vector3 moveDirection = new Vector3(0, 0, 1);
    public float moveSpeed = 1.5f;

    public void Init(Vector3 direction, float speed)
    {
        moveDirection = direction;
        moveSpeed = speed;
    }

    public void SpawnBox()
    {
        Quaternion rotation = Quaternion.Euler(0, 0, 0);
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, rotation);
        box.AddComponent<BoxMover>().Init(moveDirection, moveSpeed);
    }
}