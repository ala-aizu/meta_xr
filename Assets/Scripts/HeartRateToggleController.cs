using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class HeartRateToggleController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _heartRateLabel;

    private Toggle _toggle;
    private int _currentHeartRate;
    private bool _isDirty;

    void Start()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.onValueChanged.AddListener(OnToggleChanged);
        OnToggleChanged(_toggle.isOn);
    }

    void Update()
    {
        if (_isDirty)
        {
            _isDirty = false;
            UpdateLabel();
        }
    }

    private void OnToggleChanged(bool isOn)
    {
        _log($"OnToggleChanged {isOn}");

        if (isOn)
        {
            WebSocketClient.Instance.OnHeartRateUpdate += OnHeartRateUpdate;
        }
        else if (!isOn)
        {
            WebSocketClient.Instance.OnHeartRateUpdate -= OnHeartRateUpdate;
            _currentHeartRate = 0;
        }
        _isDirty = true;
    }

    private void OnHeartRateUpdate(int heartRate)
    {
        _currentHeartRate = heartRate;
        _isDirty = true;
    }

    private void UpdateLabel()
    {
        _heartRateLabel.text = _currentHeartRate > 0
            ? $"{_currentHeartRate} BPM"
            : "--";
    }

    private void _log(string message)
    {
        Debug.Log($"[HeartRateToggleController] {message}");
    }
}
