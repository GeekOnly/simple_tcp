using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This script automatically sets up a basic UI for testing the TCP connection
/// Attach this to a Canvas to create a simple test interface
/// </summary>
public class TcpTestUI : MonoBehaviour
{
    [Header("Prefab References (optional)")]
    public Button connectButtonPrefab;
    public Button sendButtonPrefab;
    public InputField inputFieldPrefab;
    public Text textPrefab;

    private TcpManager tcpManager;
    private GameObject tcpManagerObject;

    void Start()
    {
        SetupTestUI();
    }

    void SetupTestUI()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("TcpTestUI must be attached to a Canvas!");
            return;
        }

        // Create TcpManager GameObject
        tcpManagerObject = new GameObject("TcpManager");
        tcpManager = tcpManagerObject.AddComponent<TcpManager>();
        tcpManager.autoConnectOnStart = false;

        // Create UI elements
        CreateUI();
        
        Debug.Log("TCP Test UI setup complete!");
    }

    void CreateUI()
    {
        float yPos = 200f;
        float spacing = -40f;

        // Status Text
        GameObject statusObj = CreateText("Status: Ready", new Vector3(0, yPos, 0));
        Text statusText = statusObj.GetComponent<Text>();
        statusText.fontSize = 16;
        statusText.color = Color.white;
        tcpManager.statusText = statusText;
        yPos += spacing;

        // Host Input
        GameObject hostInputObj = CreateInputField("127.0.0.1", new Vector3(-100, yPos, 0));
        InputField hostInput = hostInputObj.GetComponent<InputField>();
        hostInput.placeholder.GetComponent<Text>().text = "Host";
        tcpManager.hostInput = hostInput;

        // Port Input  
        GameObject portInputObj = CreateInputField("7777", new Vector3(100, yPos, 0));
        InputField portInput = portInputObj.GetComponent<InputField>();
        portInput.placeholder.GetComponent<Text>().text = "Port";
        portInput.contentType = InputField.ContentType.IntegerNumber;
        tcpManager.portInput = portInput;
        yPos += spacing;

        // Connect Button
        GameObject connectBtnObj = CreateButton("Connect", new Vector3(0, yPos, 0));
        Button connectButton = connectBtnObj.GetComponent<Button>();
        tcpManager.connectButton = connectButton;
        yPos += spacing;

        // Message Input
        GameObject messageInputObj = CreateInputField("Hello from Unity!", new Vector3(0, yPos, 0));
        InputField messageInput = messageInputObj.GetComponent<InputField>();
        messageInput.placeholder.GetComponent<Text>().text = "Message to send";
        tcpManager.messageInput = messageInput;
        yPos += spacing;

        // Send Button
        GameObject sendBtnObj = CreateButton("Send Message", new Vector3(0, yPos, 0));
        Button sendButton = sendBtnObj.GetComponent<Button>();
        tcpManager.sendButton = sendButton;
        yPos += spacing;

        // Received Text
        GameObject receivedObj = CreateText("Received: (none)", new Vector3(0, yPos, 0));
        Text receivedText = receivedObj.GetComponent<Text>();
        receivedText.fontSize = 14;
        receivedText.color = Color.cyan;
        tcpManager.receivedText = receivedText;
        yPos += spacing;

        // Instructions
        yPos += spacing;
        GameObject instructionsObj = CreateText("Instructions:\n1. Start Rust server: cargo run --bin tcp_demo server\n2. Click Connect\n3. Type message and Send", new Vector3(0, yPos, 0));
        Text instructions = instructionsObj.GetComponent<Text>();
        instructions.fontSize = 12;
        instructions.color = Color.yellow;
        instructions.alignment = TextAnchor.MiddleCenter;
        
        RectTransform instructionsRect = instructionsObj.GetComponent<RectTransform>();
        instructionsRect.sizeDelta = new Vector2(400, 80);
    }

    GameObject CreateText(string content, Vector3 position)
    {
        GameObject textObj;
        
        if (textPrefab != null)
        {
            textObj = Instantiate(textPrefab.gameObject, transform);
        }
        else
        {
            textObj = new GameObject("Text");
            textObj.transform.SetParent(transform);
            
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
        }
        
        textObj.GetComponent<Text>().text = content;
        
        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(200, 30);
        
        return textObj;
    }

    GameObject CreateButton(string label, Vector3 position)
    {
        GameObject buttonObj;
        
        if (connectButtonPrefab != null)
        {
            buttonObj = Instantiate(connectButtonPrefab.gameObject, transform);
        }
        else
        {
            buttonObj = new GameObject("Button");
            buttonObj.transform.SetParent(transform);
            
            Image image = buttonObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
            
            Button button = buttonObj.AddComponent<Button>();
            
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform);
            
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
        }
        
        buttonObj.GetComponentInChildren<Text>().text = label;
        
        RectTransform rect = buttonObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(150, 30);
        
        return buttonObj;
    }

    GameObject CreateInputField(string placeholder, Vector3 position)
    {
        GameObject inputObj;
        
        if (inputFieldPrefab != null)
        {
            inputObj = Instantiate(inputFieldPrefab.gameObject, transform);
        }
        else
        {
            inputObj = new GameObject("InputField");
            inputObj.transform.SetParent(transform);
            
            Image image = inputObj.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.2f);
            
            // Text component for input text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(inputObj.transform);
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.color = Color.black;
            text.alignment = TextAnchor.MiddleLeft;
            
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 0);
            textRect.offsetMax = new Vector2(-10, 0);
            
            // Placeholder
            GameObject placeholderObj = new GameObject("Placeholder");
            placeholderObj.transform.SetParent(inputObj.transform);
            Text placeholderText = placeholderObj.AddComponent<Text>();
            placeholderText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            placeholderText.fontSize = 14;
            placeholderText.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            placeholderText.alignment = TextAnchor.MiddleLeft;
            placeholderText.text = placeholder;
            
            RectTransform placeholderRect = placeholderObj.GetComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = new Vector2(10, 0);
            placeholderRect.offsetMax = new Vector2(-10, 0);
            
            InputField inputField = inputObj.AddComponent<InputField>();
            inputField.textComponent = text;
            inputField.placeholder = placeholderText;
        }
        
        RectTransform rect = inputObj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(150, 30);
        
        return inputObj;
    }

    void OnDestroy()
    {
        if (tcpManagerObject != null)
        {
            DestroyImmediate(tcpManagerObject);
        }
    }
}
