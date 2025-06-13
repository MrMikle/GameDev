using UnityEngine;

public class SecondConveyorBelt : MonoBehaviour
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

    public float GetSpeed()
    {
        return speed;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}