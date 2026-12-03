
using UnityEngine;
using TMPro;
using SimulationCourse;

public class KartTelemetry : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KartController _kart;
    [SerializeField] private TMP_Text _telemetryText;

    private void Update()
    {
        if (_kart == null || _telemetryText == null)
            return;

        Rigidbody rb = _kart.GetComponent<Rigidbody>();

        if (rb == null || _kart.Engine == null)
            return;

        float speedMs = rb.linearVelocity.magnitude;
        float speedKmh = speedMs * 3.6f;

        float rpm = _kart.Engine.CurrentRpm;
        float torque = _kart.EngineTorque;

        WheelState[] wheels = _kart.Wheels;

        float rearFx =
            wheels[KartController.RearLeft].Fx +
            wheels[KartController.RearRight].Fx;

        float frontFy =
            wheels[KartController.FrontLeft].Fy +
            wheels[KartController.FrontRight].Fy;

        _telemetryText.text =
            $"Speed: {speedMs:F1} m/s | {speedKmh:F1} km/h\n" +
            $"Engine RPM: {rpm:F0}\n" +
            $"Engine Torque: {torque:F1} Nm\n" +
            $"Rear Fx: {rearFx:F1} N\n" +
            $"Front Fy: {frontFy:F1} N\n" +
            $"FL vlat: {wheels[KartController.FrontLeft].VLat:F2} m/s\n" +
            $"FR vlat: {wheels[KartController.FrontRight].VLat:F2} m/s\n" +
            $"RL vlat: {wheels[KartController.RearLeft].VLat:F2} m/s\n" +
            $"RR vlat: {wheels[KartController.RearRight].VLat:F2} m/s";
    }
}
