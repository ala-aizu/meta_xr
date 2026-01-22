using System;
using UnityEngine;
using Meta.Net.NativeWebSocket;
using Newtonsoft.Json;

public class WebSocketClient : MonoBehaviour
{
    public static WebSocketClient Instance { get; private set; }

    public WebSocket websocket;
    public string serverUrl = "ws://192.168.8.187:8082/heartrate2?tag=VR";
    public string Status = "unknown";

    public Action<int> OnHeartRateUpdate;
    public Action<string> OnCommandReceived;

    [Serializable]
    public class Message
    {
        public string from;
        public HeartRateMessageHandler.DataMessage data;
    }

    [Serializable]
    public class CommandMessage
    {
        public string type;
        public string command;
        public string timestamp;
        public string from;
    }

    private HeartRateMessageHandler _heartRateHandler;

    public HeartRateMessageHandler.DataMessage dataMessage => _heartRateHandler?.CurrentDataMessage;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    async void Start()
    {
        _heartRateHandler = new HeartRateMessageHandler();
        _heartRateHandler.OnHeartRateUpdate += (hr) => OnHeartRateUpdate?.Invoke(hr);
        _heartRateHandler.OnStatusUpdate += (status) => Status = status;

        
        _log("Opening connection to " + serverUrl);
        websocket = new WebSocket(serverUrl);

        websocket.OnOpen += () =>
        {
            _log("Connection open!");
            Status = "connected";
        };

        websocket.OnError += (e) =>
        {
            _logError("Error! " + e);
            Status = "error";
        };

        websocket.OnClose += (e) =>
        {
            _log("Connection closed!");
            Status = "closed";
        };

        websocket.OnMessage += (data, offset, length) =>
        {
            var messageString = System.Text.Encoding.UTF8.GetString(data, offset, length);
            _log("OnMessage! " + messageString);

            try
            {
                var commandMessage = JsonConvert.DeserializeObject<CommandMessage>(messageString);
                
                var message = JsonConvert.DeserializeObject<Message>(messageString);
                if (message?.data != null)
                    _heartRateHandler.HandleMessage(message.data);
            }
            catch (JsonException e)
            {
                _logError("JSON parsing error: " + e.Message);
            }
        };

        await websocket.Connect();
    }

    async void OnApplicationQuit()
    {
        await websocket.Close();
    }

    private void _log(string message)
    {
        Debug.Log($"WebSocketClient| {message}");
    }

    private void _logError(string message)
    {
        Debug.LogError($"WebSocketClient| {message}");
    }
}