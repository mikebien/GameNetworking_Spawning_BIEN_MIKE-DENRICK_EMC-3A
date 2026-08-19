using Unity.Netcode;
using UnityEngine;

public class NetworkHUD : MonoBehaviour
{
    private void OnGUI()
    {
        // 1. Guard against null reference when exiting Play Mode or before NetworkManager initializes
        if (NetworkManager.Singleton == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 300));

        // 2. Check connection status before showing buttons
        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            if (GUILayout.Button("Host")) NetworkManager.Singleton.StartHost();
            if (GUILayout.Button("Server")) NetworkManager.Singleton.StartServer();
            if (GUILayout.Button("Client")) NetworkManager.Singleton.StartClient();
        }

        GUILayout.EndArea();
    }
}