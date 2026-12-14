using UnityEngine;

public class PlaneController : MonoBehaviour
{
    public float pitch;   
    public float roll;    
    public float yaw;     
    public float throttle; 

    void Update()
    {
        
        float p = 0f;
        if (Input.GetKey(KeyCode.W)) p -= 1f; 
        if (Input.GetKey(KeyCode.S)) p += 1f; 
        pitch = Mathf.Clamp(p, -1f, 1f);

        float r = 0f;
        if (Input.GetKey(KeyCode.D)) r += 1f;
        if (Input.GetKey(KeyCode.A)) r -= 1f;
        roll = Mathf.Clamp(r, -1f, 1f);

        float y = 0f;
        if (Input.GetKey(KeyCode.E)) y += 1f;
        if (Input.GetKey(KeyCode.Q)) y -= 1f;
        yaw = Mathf.Clamp(y, -1f, 1f);

        float t = 0f;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) t += 1f;
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) t -= 1f;
        throttle = Mathf.Clamp01(throttle + t * Time.deltaTime * 0.8f);

    }
}