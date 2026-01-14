using UnityEngine;

[System.Serializable]
public class PIDController
{
    public float kp = 8f;
    public float ki = 0.0f;
    public float kd = 4f;

    public float integralLimit = 5f;

    private Vector3 integral;
    private Vector3 lastError;

    public void Reset()
    {
        integral = Vector3.zero;
        lastError = Vector3.zero;
    }

    public Vector3 Update(Vector3 error, float dt)
    {
        if (dt <= Mathf.Epsilon)
            return Vector3.zero;

        integral += error * dt;
        integral = Vector3.ClampMagnitude(integral, integralLimit);

        Vector3 derivative = (error - lastError) / dt;
        lastError = error;

        return kp * error + ki * integral + kd * derivative;
    }
}
