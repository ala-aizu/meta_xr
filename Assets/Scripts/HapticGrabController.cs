using System;
using System.Collections;
using Oculus.Interaction;
using UnityEngine;
using Oculus.Haptics;

public class HapticGrabController : MonoBehaviour
{
    [Range(0,2.5f)]
    public float amplitude = .1f;
    [Range(0,1f)]
    public float frequency = .7f;
    [Range(0,1f)]
    public float duration = 0.8f;

    public Grabbable grabbable;

    public HapticClip hapticClip;
    private HapticClipPlayer player;

    void Start()
    {
        Log("start");
        if (grabbable == null)
        {
            Err("No Grabbable found - assign the Grabbable component");
        }
        player = new HapticClipPlayer(hapticClip);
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
            Log($"evt {evt.Type} - {evt.Data}");
            TriggerHapticsForActiveController();
        }
    }

    private void TriggerHapticsForActiveController()
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.RTouch))
        {
            if (hapticClip != null)
            {
                player.Play(Oculus.Haptics.Controller.Right);
                return;
            }
            StartCoroutine(TriggerHaptics(OVRInput.Controller.RTouch));
        }
        else if (OVRInput.Get(OVRInput.Button.PrimaryHandTrigger, OVRInput.Controller.LTouch))
        {
            if (hapticClip != null)
            {
                player.Play(Oculus.Haptics.Controller.Left);
                return;
            }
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
