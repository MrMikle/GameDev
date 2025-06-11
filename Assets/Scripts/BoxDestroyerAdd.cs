using UnityEngine;

public class BoxDestroyerAdd : MonoBehaviour
{
    public Economy Economy;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            Destroy(other.gameObject);
            Economy.supply += 1;
        }
    }
}