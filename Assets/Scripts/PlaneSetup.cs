using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlaneSetup : MonoBehaviour
{
    public Vector3 centerOfMass = new Vector3(0f, 0f, -0.2f); // чуть вперёд
    public Vector3 inertiaTensor = new Vector3(300f, 500f, 200f);

    void Awake()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.centerOfMass = centerOfMass;
        rb.inertiaTensor = inertiaTensor;
        rb.inertiaTensorRotation = Quaternion.identity;
    }
}