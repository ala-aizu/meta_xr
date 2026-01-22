using UnityEngine;
using System;
using System.Collections.Generic;

public class HeartRateMessageHandler
{
    public Action<int> OnHeartRateUpdate;
    public Action<string> OnStatusUpdate;
    
    private DataMessage _currentDataMessage;
    
    [System.Serializable]
    public class DataMessage
    {
        public List<List<float>> IbiList;
        public List<List<float>> IbiAccuracy;
        public int[] hr;
        public long it;
        public string type;
        public int[] status;
        public long[] timestamp;
    }
    
    public DataMessage CurrentDataMessage => _currentDataMessage;
    
    public void HandleMessage(DataMessage dataMessage)
    {
        if (dataMessage?.type != "heartrate2")
        {
            return;
        }
        
        _currentDataMessage = dataMessage;
        
        // Heart rate: use the first value if present
        if (dataMessage.hr != null && dataMessage.hr.Length > 0)
        {
            OnHeartRateUpdate?.Invoke(dataMessage.hr[0]);
        }
        
        // Status: store first status code if present
        if (dataMessage.status != null && dataMessage.status.Length > 0)
        {
            OnStatusUpdate?.Invoke(dataMessage.status[0].ToString());
        }
    }
    
    public void LogMessage(string message)
    {
        Debug.Log($"HeartRateMessageHandler| {message}");
    }
    
    public void LogError(string message)
    {
        Debug.LogError($"HeartRateMessageHandler| {message}");
    }
}
