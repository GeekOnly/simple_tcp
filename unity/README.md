# Unity TCP Client Integration

This project provides Unity C# scripts to interface with a Rust TCP client library through FFI (Foreign Function Interface).

## Files Created

### C# Scripts
- `unity/TcpClient.cs` - Simple TCP client script with basic functionality
- `unity/TcpManager.cs` - Advanced TCP manager with UI integration and error handling

### Build Script
- `build_unity_dll.bat` - Windows batch script to build and copy the DLL

## Setup Instructions

### 1. Build the Rust DLL
Run the build script to compile the Rust library as a DLL:
```bash
./build_unity_dll.bat
```

Or manually:
```bash
cargo build --release --lib
```

### 2. Unity Project Setup

1. **Copy Files to Unity:**
   - Copy the entire `unity/` folder to your Unity project's `Assets/` folder
   - Ensure `simple_tcp.dll` is in `Assets/Plugins/`

2. **Platform Settings:**
   - Select the DLL in Unity
   - In Inspector, set Platform to Windows x86_64
   - Check "Load on startup"

### 3. Using TcpClient (Simple Version)

1. Create an empty GameObject in your scene
2. Attach the `TcpClient.cs` script
3. Configure the server address in the inspector
4. Use the OnGUI buttons in play mode to test, or call methods from other scripts:

```csharp
public class MyScript : MonoBehaviour 
{
    public TcpClient tcpClient;
    
    void Start() 
    {
        tcpClient.ConnectToServer();
        tcpClient.messageToSend = "Hello from my script!";
        tcpClient.SendAndReceive();
    }
}
```

### 4. Using TcpManager (Advanced Version)

1. Create a Canvas with UI elements:
   - InputField for host (name: "HostInput")
   - InputField for port (name: "PortInput") 
   - InputField for messages (name: "MessageInput")
   - Button for connect/disconnect (name: "ConnectButton")
   - Button for sending (name: "SendButton")
   - Text for status (name: "StatusText")
   - Text for received messages (name: "ReceivedText")

2. Attach `TcpManager.cs` to a GameObject
3. Drag the UI elements to the script's public fields
4. Configure auto-connect settings if desired

## Testing

### Start the Server
In your Rust project directory:
```bash
cargo run --bin tcp_demo server
```

### Test in Unity
1. Enter play mode
2. Click "Connect" or use auto-connect
3. Type a message and click "Send"
4. See the echo response from the server

## API Reference

### Rust FFI Functions
- `tcp_create()` - Initialize TCP client (returns 0 on success)
- `tcp_connect(address)` - Connect to server (returns 0 on success)
- `tcp_send(message)` - Send message (returns 0 on success)
- `tcp_receive()` - Receive message (returns string pointer or null)
- `tcp_free_string(ptr)` - Free memory allocated by Rust

### Error Codes
- `0` - Success
- `-1` - Null pointer / Invalid parameter
- `-3` - Connection error
- `-4` - Client not initialized

### TcpClient Public Methods
- `ConnectToServer()` - Connect to the configured server
- `SendMessage()` - Send the configured message
- `ReceiveMessage()` - Receive a message from server
- `SendAndReceive()` - Send message and automatically receive response

### TcpManager Public Methods
- `Connect()` - Connect using UI input values
- `Disconnect()` - Disconnect from server
- `SendMessage()` - Send message from UI input

## Troubleshooting

### DLL Not Found
- Ensure `simple_tcp.dll` is in `Assets/Plugins/`
- Check that the DLL is built for the correct architecture (x64)
- Restart Unity after adding the DLL

### Connection Failed
- Make sure the Rust server is running: `cargo run --bin tcp_demo server`
- Check firewall settings
- Verify the correct IP address and port

### Build Issues
- Ensure you have Rust toolchain installed
- Make sure you're building for the correct target (Windows x64)
- Check that all dependencies are available

## Platform Notes

### Windows
- The DLL should work out of the box
- Make sure Visual C++ Redistributable is installed

### Other Platforms
- For Linux/macOS, you'll need to build `.so`/`.dylib` files
- Modify the DllImport paths accordingly
- Cross-compilation may be needed

## Example Unity Scene Setup

```csharp
// Example of programmatic setup
public class TcpExample : MonoBehaviour
{
    private TcpManager tcpManager;
    
    void Start()
    {
        tcpManager = GetComponent<TcpManager>();
        tcpManager.serverHost = "127.0.0.1";
        tcpManager.serverPort = 7777;
        tcpManager.autoConnectOnStart = true;
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            tcpManager.SendMessage();
        }
    }
}
```

This setup provides a robust TCP client integration between Unity and your Rust library!
