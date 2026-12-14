using UnityEngine;

public class PlaneEngine : MonoBehaviour
{
    public Rigidbody rb;
    public PlaneController controller;
    public Transform nose;              // точка приложения тяги (нос)
    public float maxThrust = 4000f;     // 4 кН
    public float speedFalloff = 0.002f; // падение тяги с ростом скорости

    public float CurrentThrust { get; private set; }

    void FixedUpdate()
    {
        if (rb == null) return;
        float speed = rb.linearVelocity.magnitude;
        float falloff = Mathf.Clamp01(1f - speed * speedFalloff);
        CurrentThrust = maxThrust * controller.throttle * falloff;
        rb.AddForceAtPosition(nose.forward * CurrentThrust, nose.position, ForceMode.Force);
    }
}