using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class TcpClient : MonoBehaviour
{
    // Import functions from the Rust DLL
    // On Windows, the DLL will be named "simple_tcp.dll"
    // Make sure to place the DLL in your Unity project's Assets/Plugins folder
    
    [DllImport("simple_tcp")]
    private static extern int tcp_create();
    
    [DllImport("simple_tcp")]
    private static extern int tcp_connect(string addr);
    
    [DllImport("simple_tcp")]
    private static extern int tcp_send(string text);
    
    [DllImport("simple_tcp")]
    private static extern IntPtr tcp_receive();
    
    [DllImport("simple_tcp")]
    private static extern void tcp_free_string(IntPtr ptr);

    [Header("TCP Connection Settings")]
    public string serverAddress = "127.0.0.1:7777";
    
    [Header("UI Controls")]
    public string messageToSend = "Hello from Unity!";
    
    [Header("Status")]
    public bool isConnected = false;
    public string lastReceivedMessage = "";
    
    // Return codes from Rust functions
    private const int SUCCESS = 0;
    private const int ERROR_NULL_POINTER = -1;
    private const int ERROR_CONNECTION = -3;
    private const int ERROR_NOT_INITIALIZED = -4;

    void Start()
    {
        Debug.Log("TcpClient initialized");
        
        // Create the TCP client instance in Rust
        int result = tcp_create();
        if (result == SUCCESS)
        {
            Debug.Log("Rust TCP client created successfully");
        }
        else
        {
            Debug.LogError($"Failed to create Rust TCP client. Error code: {result}");
        }
    }

    public void ConnectToServer()
    {
        if (isConnected)
        {
            Debug.LogWarning("Already connected to server");
            return;
        }

        Debug.Log($"Attempting to connect to {serverAddress}...");
        int result = tcp_connect(serverAddress);
        
        switch (result)
        {
            case SUCCESS:
                isConnected = true;
                Debug.Log("Successfully connected to server!");
                break;
            case ERROR_NULL_POINTER:
                Debug.LogError("Connection failed: Invalid address");
                break;
            case ERROR_CONNECTION:
                Debug.LogError("Connection failed: Could not connect to server");
                break;
            case ERROR_NOT_INITIALIZED:
                Debug.LogError("Connection failed: TCP client not initialized");
                break;
            default:
                Debug.LogError($"Connection failed with unknown error code: {result}");
                break;
        }
    }

    public void SendMessage()
    {
        if (!isConnected)
        {
            Debug.LogWarning("Not connected to server. Connect first!");
            return;
        }

        Debug.Log($"Sending message: {messageToSend}");
        int result = tcp_send(messageToSend);
        
        switch (result)
        {
            case SUCCESS:
                Debug.Log("Message sent successfully!");
                break;
            case ERROR_NULL_POINTER:
                Debug.LogError("Send failed: Invalid message");
                break;
            case ERROR_CONNECTION:
                Debug.LogError("Send failed: Connection error");
                isConnected = false;
                break;
            case ERROR_NOT_INITIALIZED:
                Debug.LogError("Send failed: TCP client not initialized");
                isConnected = false;
                break;
            default:
                Debug.LogError($"Send failed with unknown error code: {result}");
                break;
        }
    }

    public void ReceiveMessage()
    {
        if (!isConnected)
        {
            Debug.LogWarning("Not connected to server. Connect first!");
            return;
        }

        Debug.Log("Attempting to receive message...");
        IntPtr ptr = tcp_receive();
        
        if (ptr != IntPtr.Zero)
        {
            try
            {
                // Convert the C string to a C# string
                lastReceivedMessage = Marshal.PtrToStringAnsi(ptr);
                Debug.Log($"Received message: {lastReceivedMessage}");
                
                // Free the string memory in Rust
                tcp_free_string(ptr);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error processing received message: {e.Message}");
                tcp_free_string(ptr);
            }
        }
        else
        {
            Debug.LogError("Failed to receive message or connection lost");
            isConnected = false;
        }
    }

    public void SendAndReceive()
    {
        if (!isConnected)
        {
            ConnectToServer();
            if (!isConnected)
                return;
        }

        SendMessage();
        
        // Small delay to ensure message is sent before receiving
        Invoke(nameof(ReceiveMessage), 0.1f);
    }

    void OnDisable()
    {
        isConnected = false;
    }

    void OnApplicationQuit()
    {
        isConnected = false;
    }

    // Optional: GUI for testing in the editor
    void OnGUI()
    {
        if (Application.isEditor)
        {
            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            
            GUILayout.Label($"Connection Status: {(isConnected ? "Connected" : "Disconnected")}");
            GUILayout.Label($"Server: {serverAddress}");
            
            if (GUILayout.Button("Connect"))
            {
                ConnectToServer();
            }
            
            messageToSend = GUILayout.TextField(messageToSend);
            
            if (GUILayout.Button("Send Message"))
            {
                SendMessage();
            }
            
            if (GUILayout.Button("Receive Message"))
            {
                ReceiveMessage();
            }
            
            if (GUILayout.Button("Send & Receive"))
            {
                SendAndReceive();
            }
            
            if (!string.IsNullOrEmpty(lastReceivedMessage))
            {
                GUILayout.Label($"Last received: {lastReceivedMessage}");
            }
            
            GUILayout.EndArea();
        }
    }
}
