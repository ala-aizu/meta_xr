using UnityEngine;

public class HeartRateUpdate : MonoBehaviour
{
    [Header("Heart Rate Settings")]
    [SerializeField] private float currentHeartRate;
    [SerializeField] private float minHeartRate = 40f;
    [SerializeField] private float maxHeartRate = 200f;

    [Header("Visual Settings")]
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color elevatedColor = Color.red;
    [SerializeField] private Color noSignalColor = Color.gray;
    [SerializeField] private float pulseScale = 1.2f;
    [SerializeField] private float pulseSpeed = 2f;

    private Vector3 originalScale;
    private Material heartMaterial;
    private WebSocketClient webSocketClient;

    void Start()
    {
        webSocketClient = GameObject.FindWithTag("ws")?.GetComponent<WebSocketClient>();
        if (webSocketClient == null)
        {
            Debug.LogError("WebSocketClient not found. Ensure a GameObject with 'ws' tag has the WebSocketClient component.");
            return;
        }
        webSocketClient.OnHeartRateUpdate += OnHeartRateUpdate;

        var renderer = GetComponent<Renderer>();
        if (renderer != null)
            heartMaterial = renderer.material;

        originalScale = transform.localScale;
    }

    private void OnHeartRateUpdate(int hr)
    {
        currentHeartRate = hr;
    }

    void Update()
    {
        UpdateHeartRateVisualization();
    }

    private void UpdateHeartRateVisualization()
    {
        if (heartMaterial != null)
        {
            if (currentHeartRate <= 0)
            {
                // No signal state - static gray color, no pulsing
                heartMaterial.color = noSignalColor;
                transform.localScale = originalScale;
            }
            else
            {
                // Normal heart rate visualization
                float normalizedHeartRate = Mathf.InverseLerp(minHeartRate, maxHeartRate, currentHeartRate);
                Color currentColor = Color.Lerp(normalColor, elevatedColor, normalizedHeartRate);
                heartMaterial.color = currentColor;

                // Create pulsing effect based on heart rate
                float pulse = Mathf.Sin(Time.time * pulseSpeed * (currentHeartRate / 60f)) * 0.5f + 0.5f;
                float scale = Mathf.Lerp(1f, pulseScale, pulse);
                transform.localScale = originalScale * scale;
            }
        }
    }
}
