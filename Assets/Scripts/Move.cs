using UnityEngine;

public class ConveyorBelt : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Vector3 direction = Vector3.forward;

    private void OnCollisionStay(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            collision.rigidbody.linearVelocity = direction * speed;
        }
    }
}