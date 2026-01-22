using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CommandMessageHandler
{
    public Action<string> OnCommandReceived;
    public Action<VRCommandData> OnVRCommandReceived;
    
    [System.Serializable]
    public class CommandData
    {
        public string type;
        public string command;
        public string timestamp;
        public string from;
        public VRCommandData command_data;
    }
    
    [System.Serializable]
    public class VRCommandData
    {
        public bool hr_aware;
        public string language;
        public int conversation;
    }
    
    public void HandleMessage(CommandData commandData)
    {
        if (commandData?.type != "command")
        {
            return;
        }
        
        LogMessage($"Received command: {commandData.command} from: {commandData.from} at: {commandData.timestamp}");
        
        // Handle VR_COMMAND specifically
        if (commandData.command == "VR_COMMAND" && commandData.command_data != null)
        {
            LogMessage($"VR Command data - HR Aware: {commandData.command_data.hr_aware}, Language: {commandData.command_data.language}, Conversation: {commandData.command_data.conversation}");
            OnVRCommandReceived?.Invoke(commandData.command_data);
        }
        else
        {
            // Notify listeners about other commands
            OnCommandReceived?.Invoke(commandData.command);
        }
    }
    
    // Overload to handle WebSocketClient.CommandMessage
    public void HandleMessage(WebSocketClient.CommandMessage commandMessage)
    {
        if (commandMessage?.type != "command")
        {
            return;
        }
        
        LogMessage($"Received command: {commandMessage.command} from: {commandMessage.from} at: {commandMessage.timestamp}");
        
        // Handle VR_COMMAND specifically
        if (commandMessage.command == "VR_COMMAND" && commandMessage.command_data != null)
        {
            LogMessage($"VR Command data - HR Aware: {commandMessage.command_data.hr_aware}, Language: {commandMessage.command_data.language}, Conversation: {commandMessage.command_data.conversation}");
            OnVRCommandReceived?.Invoke(commandMessage.command_data);
        }
        else
        {
            // Notify listeners about other commands
            OnCommandReceived?.Invoke(commandMessage.command);
        }
    }
    
    public void LogMessage(string message)
    {
        Debug.Log($"CommandMessageHandler| {message}");
    }
    
    public void LogError(string message)
    {
        Debug.LogError($"CommandMessageHandler| {message}");
    }
}
