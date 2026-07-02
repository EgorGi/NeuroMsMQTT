namespace NeuroMS.Mqtt.Models
{
    public class TelemetryPayload
    {
        public string DeviceId { get; set; }

        public TelemetryState Status { get; set; }

        public string ErrorMessage { get; set; }

        public int GlobalCounter { get; set; }
    }
}
