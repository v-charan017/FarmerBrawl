
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkLauncher : MonoBehaviour
{
    [Header("Connection Settings")]
    [SerializeField] private string serverAddress = "127.0.0.1";
    [SerializeField] private ushort port = 7777;

    public void StartHost()
    {
        UnityTransport transport =
            NetworkManager.Singleton.GetComponent<UnityTransport>();

        transport.SetConnectionData(
            "127.0.0.1",
            port,
            "0.0.0.0"
        );

        NetworkManager.Singleton.StartHost();
    }

    public void StartClient()
    {
        UnityTransport transport =
            NetworkManager.Singleton.GetComponent<UnityTransport>();

        transport.SetConnectionData(serverAddress, port);

        NetworkManager.Singleton.StartClient();
    }
}
