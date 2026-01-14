using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MovementController : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
//    [Header("Movement")] public float forwardSpeed = 20f;
    private Transform _plane;
    public float rotationSpeed = 0.2f;
    public float maxPitch = 45f;

    private float pitch;
    private float yaw;
    private bool activated = true;
    
    public void DisableControls()
    {
        activated = false;
    }

    public void EnableControls()
    {
        activated = true;
    }

    public void Start()
    {
        _plane = SceneSingleton.GetSingleton().GetPlane().transform;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(!activated)
            return;
        float dragX = eventData.delta.x;
        float dragY = eventData.delta.y;
            //   Debug.Log($"delta x : {eventData.delta.x}, y: {eventData.delta.y}");
        // Yaw (left/right)
        yaw += dragX * rotationSpeed;

        // Pitch (up/down)
        pitch -= dragY * rotationSpeed;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        
//        Debug.Log($"delta x : {eventData.delta.x}, y: {eventData.delta.y}, pitch  = {pitch}");
        _plane.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }



    public void OnBeginDrag(PointerEventData eventData)
    {
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
    }

   
}
