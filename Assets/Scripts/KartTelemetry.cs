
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

        float speed = rb.linearVelocity.magnitude * 3.6f;
        float rpm = _kart.Engine.CurrentRpm;
        float torque = _kart.EngineTorque;
        float forwardSpeed = _kart.ForwardSpeed;

        WheelState[] wheels = _kart.Wheels;

        float rearFx = (wheels[KartController.RearLeft].Fx +
                        wheels[KartController.RearRight].Fx) / 2f;

        float frontFy = (wheels[KartController.FrontLeft].Fy +
                         wheels[KartController.FrontRight].Fy) / 2f;

        float averageSlip = 0f;

        for (int i = 0; i < wheels.Length; i++)
        {
            averageSlip += Mathf.Abs(wheels[i].VLat);
        }

        averageSlip /= wheels.Length;

        _telemetryText.text =
            $"Speed: {speed:F1} km/h\n" +
            $"Engine RPM: {rpm:F0}\n" +
            $"Engine Torque: {torque:F1} Nm\n" +
            $"Rear Fx: {rearFx:F1} N\n" +
            $"Front Fy: {frontFy:F1} N\n" +
            $"Average Slip: {averageSlip:F2} m/s";
    }
}
