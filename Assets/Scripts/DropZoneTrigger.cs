using UnityEngine;

public class DropZoneTrigger : MonoBehaviour
{
    public bool boxIsInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            boxIsInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            boxIsInside = false;
        }
    }
}