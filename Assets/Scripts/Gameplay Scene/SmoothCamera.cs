using Unity.VisualScripting;
using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    private Transform target;

    [Header("Camera Offset (Local Space)")]
    public Vector3 offset;

    [Header("Position PID")]
    public PIDController positionPID = new PIDController();
    public float maxSpeed = 60f;

    [Header("Rotation")]
    public float rotationSmoothTime = 0.15f;

    private Vector3 velocity;
    private Quaternion rotationVelocity;

    private void Start()
    {
        target = SceneSingleton.GetSingleton().GetPlane().transform;
        if (!target) return;

        transform.position = target.TransformPoint(offset);
        transform.LookAt(target.position);

        positionPID.Reset();
    }

    private void LateUpdate()
    {
        if (!target) return;

        float dt = Time.deltaTime;


        Vector3 desiredPosition = target.TransformPoint(offset);
        Vector3 error = desiredPosition - transform.position;

        Vector3 accel = positionPID.Update(error, dt);
        accel = Vector3.ClampMagnitude(accel, maxSpeed);

        velocity += accel * dt;
        transform.position += velocity * dt;

        
        Vector3 lookPoint = target.position;
        Quaternion desiredRotation =
            Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            1f - Mathf.Exp(-dt / rotationSmoothTime)
        );
    }
}
