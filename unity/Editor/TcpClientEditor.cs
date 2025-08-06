using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR
[CustomEditor(typeof(TcpManager))]
public class TcpManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        TcpManager tcpManager = (TcpManager)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Controls", EditorStyles.boldLabel);
        
        if (Application.isPlaying)
        {
            if (GUILayout.Button("Connect to Server"))
            {
                tcpManager.Connect();
            }
            
            if (GUILayout.Button("Disconnect"))
            {
                tcpManager.Disconnect();
            }
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("Send Test Message"))
            {
                tcpManager.SendMessage();
            }
            
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Make sure your Rust server is running:\ncargo run --bin tcp_demo server", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("Runtime controls available in Play mode", MessageType.Info);
        }
    }
}

[CustomEditor(typeof(TcpClient))]
public class TcpClientEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        TcpClient tcpClient = (TcpClient)target;
        
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Controls", EditorStyles.boldLabel);
        
        if (Application.isPlaying)
        {
            if (GUILayout.Button("Connect to Server"))
            {
                tcpClient.ConnectToServer();
            }
            
            if (GUILayout.Button("Send Message"))
            {
                tcpClient.SendMessage();
            }
            
            if (GUILayout.Button("Receive Message"))
            {
                tcpClient.ReceiveMessage();
            }
            
            if (GUILayout.Button("Send & Receive"))
            {
                tcpClient.SendAndReceive();
            }
            
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Make sure your Rust server is running:\ncargo run --bin tcp_demo server", MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox("Runtime controls available in Play mode", MessageType.Info);
        }
    }
}
#endif
