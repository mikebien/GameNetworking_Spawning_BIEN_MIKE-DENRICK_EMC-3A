using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform spawnPoint; // Create an empty child transform on your player prefab for this

    void Update()
    {
        // Only allow the client who owns THIS player instance to press the spawn key
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            RequestSpawnServerRpc();
        }
    }

    [ServerRpc]
    private void RequestSpawnServerRpc()
    {
        // Fallback spawn position if spawnPoint isn't assigned
        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position + transform.forward;
        Quaternion spawnRot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        GameObject spawnedBullet = Instantiate(bulletPrefab, spawnPos, spawnRot);
        
        NetworkObject netObj = spawnedBullet.GetComponent<NetworkObject>();
        netObj.Spawn();

        Destroy(spawnedBullet, 3.0f);
    }
}