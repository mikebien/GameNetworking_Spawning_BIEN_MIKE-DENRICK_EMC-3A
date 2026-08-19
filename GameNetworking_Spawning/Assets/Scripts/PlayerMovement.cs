using UnityEngine;
using Unity.Netcode; // 1. Add the Netcode namespace

// 2. Inherit from NetworkBehaviour instead of MonoBehaviour
public class PlayerMovement : NetworkBehaviour 
{
    public float speed = 5f;
    private Rigidbody rb;

    void Start() 
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update() 
    {
        // 3. Only run this code if this specific object belongs to the local player
        if (!IsOwner) return;

        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) direction += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) direction += Vector3.back;
        if (Input.GetKey(KeyCode.A)) direction += Vector3.left;
        if (Input.GetKey(KeyCode.D)) direction += Vector3.right;

        rb.linearVelocity = new Vector3(direction.normalized.x * speed, rb.linearVelocity.y, direction.normalized.z * speed);
    }
}