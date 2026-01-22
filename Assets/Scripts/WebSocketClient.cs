using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Meta.Net.NativeWebSocket;
using Newtonsoft.Json;
using System; // or your preferred JSON library

public class WebSocketClient : MonoBehaviour
{
    public static WebSocketClient Instance { get; private set; }

    public WebSocket websocket;
    public string serverUrl = "ws://192.168.8.187:8082/heartrate2?tag=VR";

    public string Status = "unknown";

    public Action<int> OnHeartRateUpdate;
    public Action<int> OnLevelTrigger;
    public Action<string> OnCommandReceived;
    public Action<CommandMessageHandler.VRCommandData> OnVRCommandReceived;

    [System.Serializable]
    public class Message
    {
        public string from;
        public HeartRateMessageHandler.DataMessage data;
        public CommandMessageHandler.CommandData command;
    }
    
    [System.Serializable]
    public class CommandMessage
    {
        public string type;
        public string command;
        public string timestamp;
        public string from;
        public CommandMessageHandler.VRCommandData command_data;
    }

    private HeartRateMessageHandler _heartRateHandler;
    private CommandMessageHandler _commandHandler;

    public CommandMessageHandler commandHandler => _commandHandler;
    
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
        // Initialize the heart rate handler
        _heartRateHandler = new HeartRateMessageHandler();
        _heartRateHandler.OnHeartRateUpdate += (heartRate) => OnHeartRateUpdate?.Invoke(heartRate);
        _heartRateHandler.OnStatusUpdate += (status) => Status = status;
        
        // Initialize the command handler
        _commandHandler = new CommandMessageHandler();
        _commandHandler.OnCommandReceived += (command) => OnCommandReceived?.Invoke(command);
        _commandHandler.OnVRCommandReceived += (vrData) => OnVRCommandReceived?.Invoke(vrData);
        
        _log("Opening connection to " + serverUrl);
        websocket = new WebSocket(serverUrl);

        websocket.OnOpen += () => {
            _log("Connection open!");
            Status = "connected";
        };
        websocket.OnError += (e) => {
            _logError("Error! " + e);
            Status = "error";
        };

        websocket.OnClose += (e) => {
            _log("Connection closed!");
            Status = "closed";
        };

        websocket.OnMessage += (data, offset, length) =>
        {
            var messageString = System.Text.Encoding.UTF8.GetString(data, offset, length);
            _log("OnMessage! " + messageString);

            try
            {
                // First try to parse as a command message
                var commandMessage = JsonConvert.DeserializeObject<CommandMessage>(messageString);
                if (commandMessage?.type == "command")
                {
                    _commandHandler.HandleMessage(commandMessage);
                    return;
                }
                
                // If not a command, try to parse as a heart rate message
                var message = JsonConvert.DeserializeObject<Message>(messageString);
                if (message?.data != null)
                {
                    _heartRateHandler.HandleMessage(message.data);
                }
            }
            catch (JsonException e)
            {
                _logError("JSON parsing error: " + e.Message);
            }
        };

        await websocket.Connect();
    }

    private async void OnApplicationQuit()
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