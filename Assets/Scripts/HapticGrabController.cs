using System;
using System.Collections;
using Oculus.Interaction;
using UnityEngine;

public class HapticGrabController : MonoBehaviour
{
    [Range(0,2.5f)]
    public float amplitude = .1f;
    [Range(0,1f)]
    public float frequency = .7f;
    [Range(0,1f)]
    public float duration = 0.8f;

    public Grabbable grabbable;

    void Start()
    {
        Log("start");
        if (grabbable == null)
        {
            Err("No Grabbable found - assign the Grabbable component");
        }
    }
    
    void OnEnable()
    {
        grabbable = GetComponent<Grabbable>();
        grabbable.WhenPointerEventRaised += HandlePointerEvent;
    }

    void OnDisable()
    {
        grabbable.WhenPointerEventRaised -= HandlePointerEvent;
    }

    private void HandlePointerEvent(PointerEvent evt)
    {
        // Trigger haptics on Select (grab start)
        if (evt.Type == PointerEventType.Select)
        {
            TriggerHapticsForActiveController();
        }
    }

    private void TriggerHapticsForActiveController()
    {
        // Check which controller is active and trigger haptics
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch))
        {
            StartCoroutine(TriggerHaptics(OVRInput.Controller.RTouch));
        }
        else if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.LTouch))
        {
            StartCoroutine(TriggerHaptics(OVRInput.Controller.LTouch));
        }
    }


    public IEnumerator TriggerHaptics(OVRInput.Controller controller)
    {
        Log($"triggering haptics for {controller}");
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        
        yield return new WaitForSeconds(duration);

        Log("stopping haptics");
        OVRInput.SetControllerVibration(0, 0, controller);
    }

    private void Log(string msg)
    {
        Debug.Log($"[HapticGrabController] {msg}");
    }
    
    private void Err(string msg)
    {
        Debug.LogError($"[HapticGrabController] {msg}");
    }
}
