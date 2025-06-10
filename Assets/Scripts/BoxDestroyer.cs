using UnityEngine;

public class BoxDestroyer : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.gameObject.name + ", tag: " + other.tag);

        if (other.CompareTag("Box"))
        {
            Debug.Log("Destroying box: " + other.gameObject.name);
            Destroy(other.gameObject);
        }
    }
}