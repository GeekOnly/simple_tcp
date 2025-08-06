using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class TcpManager : MonoBehaviour
{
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

    [Header("Connection Settings")]
    public string serverHost = "127.0.0.1";
    public int serverPort = 7777;
    
    [Header("UI References")]
    public InputField hostInput;
    public InputField portInput;
    public InputField messageInput;
    public Button connectButton;
    public Button sendButton;
    public Text statusText;
    public Text receivedText;
    
    [Header("Auto Connection")]
    public bool autoConnectOnStart = false;
    public float reconnectDelay = 5f;
    
    private bool isConnected = false;
    private bool isInitialized = false;
    private Coroutine reconnectCoroutine;
    
    // Return codes
    private const int SUCCESS = 0;
    private const int ERROR_NULL_POINTER = -1;
    private const int ERROR_CONNECTION = -3;
    private const int ERROR_NOT_INITIALIZED = -4;

    void Start()
    {
        InitializeRustClient();
        SetupUI();
        
        if (autoConnectOnStart)
        {
            StartCoroutine(DelayedConnect());
        }
    }

    private void InitializeRustClient()
    {
        try
        {
            int result = tcp_create();
            isInitialized = result == SUCCESS;
            
            if (isInitialized)
            {
                Debug.Log("Rust TCP client initialized successfully");
                UpdateStatus("TCP client initialized", Color.green);
            }
            else
            {
                Debug.LogError($"Failed to initialize Rust TCP client. Error: {result}");
                UpdateStatus("Failed to initialize", Color.red);
            }
        }
        catch (DllNotFoundException)
        {
            Debug.LogError("simple_tcp.dll not found! Make sure it's in the Plugins folder.");
            UpdateStatus("DLL not found", Color.red);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error initializing Rust client: {e.Message}");
            UpdateStatus("Initialization error", Color.red);
        }
    }

    private void SetupUI()
    {
        // Initialize UI with current values
        if (hostInput) hostInput.text = serverHost;
        if (portInput) portInput.text = serverPort.ToString();
        
        // Setup button callbacks
        if (connectButton)
        {
            connectButton.onClick.AddListener(() => {
                if (isConnected)
                    Disconnect();
                else
                    Connect();
            });
        }
        
        if (sendButton)
        {
            sendButton.onClick.AddListener(SendMessage);
            sendButton.interactable = false;
        }
        
        // Update UI state
        UpdateConnectionUI();
    }

    private IEnumerator DelayedConnect()
    {
        yield return new WaitForSeconds(0.5f); // Wait for UI setup
        Connect();
    }

    public void Connect()
    {
        if (!isInitialized)
        {
            Debug.LogError("TCP client not initialized");
            UpdateStatus("Not initialized", Color.red);
            return;
        }

        if (isConnected)
        {
            Debug.LogWarning("Already connected");
            return;
        }

        // Update connection parameters from UI
        if (hostInput && !string.IsNullOrEmpty(hostInput.text))
            serverHost = hostInput.text;
        
        if (portInput && int.TryParse(portInput.text, out int port))
            serverPort = port;

        string address = $"{serverHost}:{serverPort}";
        UpdateStatus($"Connecting to {address}...", Color.yellow);
        
        StartCoroutine(ConnectAsync(address));
    }

    private IEnumerator ConnectAsync(string address)
    {
        yield return new WaitForEndOfFrame(); // Ensure UI updates
        
        try
        {
            int result = tcp_connect(address);
            
            switch (result)
            {
                case SUCCESS:
                    isConnected = true;
                    UpdateStatus($"Connected to {address}", Color.green);
                    Debug.Log($"Successfully connected to {address}");
                    
                    // Stop any reconnection attempts
                    if (reconnectCoroutine != null)
                    {
                        StopCoroutine(reconnectCoroutine);
                        reconnectCoroutine = null;
                    }
                    break;
                    
                case ERROR_CONNECTION:
                    UpdateStatus("Connection failed", Color.red);
                    Debug.LogError("Could not connect to server");
                    
                    // Start auto-reconnect if enabled
                    if (autoConnectOnStart && reconnectCoroutine == null)
                    {
                        reconnectCoroutine = StartCoroutine(AutoReconnect());
                    }
                    break;
                    
                case ERROR_NULL_POINTER:
                    UpdateStatus("Invalid address", Color.red);
                    Debug.LogError("Invalid server address");
                    break;
                    
                case ERROR_NOT_INITIALIZED:
                    UpdateStatus("Client not initialized", Color.red);
                    Debug.LogError("TCP client not initialized");
                    break;
                    
                default:
                    UpdateStatus($"Connection error: {result}", Color.red);
                    Debug.LogError($"Unknown connection error: {result}");
                    break;
            }
        }
        catch (Exception e)
        {
            UpdateStatus("Connection exception", Color.red);
            Debug.LogError($"Connection exception: {e.Message}");
        }
        
        UpdateConnectionUI();
    }

    public void Disconnect()
    {
        isConnected = false;
        UpdateStatus("Disconnected", Color.gray);
        UpdateConnectionUI();
        
        // Stop auto-reconnect
        if (reconnectCoroutine != null)
        {
            StopCoroutine(reconnectCoroutine);
            reconnectCoroutine = null;
        }
    }

    public void SendMessage()
    {
        if (!isConnected)
        {
            UpdateStatus("Not connected", Color.red);
            return;
        }

        string message = messageInput ? messageInput.text : "Hello from Unity!";
        if (string.IsNullOrEmpty(message))
        {
            message = "Empty message from Unity";
        }

        StartCoroutine(SendMessageAsync(message));
    }

    private IEnumerator SendMessageAsync(string message)
    {
        UpdateStatus("Sending message...", Color.yellow);
        yield return new WaitForEndOfFrame();
        
        int result = -1;
        bool sendSuccess = false;
        
        try
        {
            result = tcp_send(message);
            sendSuccess = true;
        }
        catch (Exception e)
        {
            UpdateStatus("Send exception", Color.red);
            Debug.LogError($"Send exception: {e.Message}");
            yield break;
        }
        
        if (sendSuccess)
        {
            switch (result)
            {
                case SUCCESS:
                    Debug.Log($"Message sent: {message}");
                    UpdateStatus("Message sent", Color.green);
                    
                    // Auto-receive response
                    yield return new WaitForSeconds(0.1f);
                    StartCoroutine(ReceiveMessageAsync());
                    break;
                    
                case ERROR_CONNECTION:
                    UpdateStatus("Send failed - connection lost", Color.red);
                    isConnected = false;
                    UpdateConnectionUI();
                    break;
                    
                case ERROR_NULL_POINTER:
                    UpdateStatus("Send failed - invalid message", Color.red);
                    break;
                    
                case ERROR_NOT_INITIALIZED:
                    UpdateStatus("Send failed - not initialized", Color.red);
                    isConnected = false;
                    UpdateConnectionUI();
                    break;
                    
                default:
                    UpdateStatus($"Send failed: {result}", Color.red);
                    break;
            }
        }
    }

    private IEnumerator ReceiveMessageAsync()
    {
        yield return new WaitForEndOfFrame();
        
        try
        {
            IntPtr ptr = tcp_receive();
            
            if (ptr != IntPtr.Zero)
            {
                string receivedMessage = Marshal.PtrToStringAnsi(ptr);
                tcp_free_string(ptr);
                
                if (receivedText)
                {
                    receivedText.text = $"Received: {receivedMessage}";
                }
                
                Debug.Log($"Received: {receivedMessage}");
                UpdateStatus("Message received", Color.green);
            }
            else
            {
                UpdateStatus("Receive failed - connection lost", Color.red);
                isConnected = false;
                UpdateConnectionUI();
            }
        }
        catch (Exception e)
        {
            UpdateStatus("Receive exception", Color.red);
            Debug.LogError($"Receive exception: {e.Message}");
        }
    }

    private IEnumerator AutoReconnect()
    {
        while (!isConnected && autoConnectOnStart)
        {
            yield return new WaitForSeconds(reconnectDelay);
            
            if (!isConnected)
            {
                Debug.Log("Attempting to reconnect...");
                Connect();
            }
        }
    }

    private void UpdateStatus(string message, Color color)
    {
        if (statusText)
        {
            statusText.text = message;
            statusText.color = color;
        }
        
        Debug.Log($"TCP Status: {message}");
    }

    private void UpdateConnectionUI()
    {
        if (connectButton)
        {
            connectButton.GetComponentInChildren<Text>().text = isConnected ? "Disconnect" : "Connect";
        }
        
        if (sendButton)
        {
            sendButton.interactable = isConnected;
        }
        
        if (hostInput) hostInput.interactable = !isConnected;
        if (portInput) portInput.interactable = !isConnected;
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && isConnected)
        {
            Disconnect();
        }
    }

    void OnApplicationQuit()
    {
        if (isConnected)
        {
            Disconnect();
        }
    }

    void OnDestroy()
    {
        if (reconnectCoroutine != null)
        {
            StopCoroutine(reconnectCoroutine);
        }
    }
}
