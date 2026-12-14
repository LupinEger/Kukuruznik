using UnityEngine;

public class AeroSurface : MonoBehaviour
{
    [Header("Параметры поверхности")]
    public float area = 1.0f;            // площадь S, м²
    public float liftSlope = 5.0f;       // наклон кривой CL (на радиан)
    public float zeroLiftAoA = 0f;       // угол нулевой подъёмной силы (градусы)
    public float dragCoefficient = 0.03f;// Cd0
    public float stallAoA = 15f;         // угол срыва (градусы)
    public float stallDrop = 0.6f;       // насколько падает CL после срыва (0..1)

    [Header("Связи")]
    public Transform surfaceTransform;   // если не задан — берётся этот объект
    public Rigidbody rb;

    public Vector3 LastForce { get; private set; }
    public float CurrentAoA { get; private set; }
    public float CurrentLift { get; private set; }
    public float CurrentDrag { get; private set; }

    void Awake()
    {
        if (surfaceTransform == null) surfaceTransform = transform;
        if (rb == null) rb = GetComponentInParent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 pointVel = rb.GetPointVelocity(surfaceTransform.position);
        float speed = pointVel.magnitude;
        if (speed < 0.01f)
        {
            LastForce = Vector3.zero;
            return;
        }

        Vector3 localVel = surfaceTransform.InverseTransformDirection(pointVel);
        
        Vector3 forward = surfaceTransform.forward;
        Vector3 chordDir = Vector3.ProjectOnPlane(pointVel, surfaceTransform.right).normalized;
        float aoa = Vector3.SignedAngle(forward, chordDir, surfaceTransform.right);
        
        float aoaRad = aoa * Mathf.Deg2Rad;
        float effectiveAoA = aoa - zeroLiftAoA;
        CurrentAoA = aoa;

        
        float cl = liftSlope * effectiveAoA * Mathf.Deg2Rad;
        float absAoA = Mathf.Abs(aoa);
        if (absAoA > stallAoA)
        {
            float excess = (absAoA - stallAoA) / stallAoA;
            cl *= Mathf.Clamp01(1f - stallDrop * excess);
        }
        CurrentLift = cl;

        float cd = dragCoefficient + (cl * cl) / (Mathf.PI * 0.8f * area); 

        float rho = 1.225f;
        float q = 0.5f * rho * speed * speed;

        float liftMag = q * area * cl;
        float dragMag = q * area * cd;

        Vector3 flowDir = pointVel.normalized;
        Vector3 liftDir = Vector3.Cross(flowDir, surfaceTransform.right).normalized;
        if (liftDir.y < 0f && aoa > 0f) liftDir = -liftDir;

        Vector3 force = liftDir * liftMag - flowDir * dragMag;
        LastForce = force;
        CurrentDrag = dragMag;

        rb.AddForceAtPosition(force, surfaceTransform.position, ForceMode.Force);
    }
}