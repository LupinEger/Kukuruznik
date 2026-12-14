using UnityEngine;
using UnityEngine.UI;

public class PlaneHud : MonoBehaviour
{
    public Rigidbody rb;
    public PlaneController controller;
    public PlaneEngine engine;
    public Text hudText;

    void Update()
    {
        if (rb == null || hudText == null) return;

        float speedMs = rb.linearVelocity.magnitude;
        float speedKmh = speedMs * 3.6f;
        float verticalSpeed = rb.linearVelocity.y;
        float gForce = (rb.linearVelocity.magnitude > 0.1f)
            ? (rb.linearVelocity.magnitude / 9.81f)
            : 0f;

        hudText.text =
            $"Скорость: {speedMs:F1} м/с ({speedKmh:F0} км/ч)\n" +
            $"Угол атаки: {(controller != null ? controller.pitch * 15f : 0f):F1}°\n" +
            $"Тяга: {(engine != null ? engine.CurrentThrust / 1000f : 0f):F1} кН\n" +
            $"Верт. скорость: {verticalSpeed:F1} м/с\n" +
            $"Крен: {rb.transform.eulerAngles.z:F0}°  Тангаж: {rb.transform.eulerAngles.x:F0}°  Курс: {rb.transform.eulerAngles.y:F0}°\n" +
            $"Перегрузка: {gForce:F1} g\n" +
            $"Газ: {(controller != null ? controller.throttle * 100f : 0f):F0}%";
    }
}