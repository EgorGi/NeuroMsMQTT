using System;
using System.Text;

namespace NeuroMS.Mqtt
{
    public class MqttMessageReceivedEventArgs : EventArgs
    {
        public MqttMessageReceivedEventArgs(string topic, byte[] payload)
        {
            Topic = topic ?? string.Empty;
            Payload = payload ?? Array.Empty<byte>();
        }

        public string Topic { get; }

        public byte[] Payload { get; }

        public string PayloadText => Encoding.UTF8.GetString(Payload);
    }
}
