using NeuroMS.Mqtt;
using NeuroMS.Mqtt.Models;
using System;
using System.Threading.Tasks;

namespace MqttTest
{
    class Program
    {
        static int GlobalCounter = 123456;
        static async Task Main(string[] args)
        {
            var settings = ApsaraMqttSettings.FromAppSettings();

            using (var mqttClient = new ApsaraMqttClient(settings))
            {
                mqttClient.Connected += (sender, e) =>
                {
                    Console.WriteLine("Connected successfully to ApsaraMQ for MQTT!");
                    Console.WriteLine($"Subscribed to: {settings.SubscribeTopic}");
                };

                mqttClient.Disconnected += (sender, e) =>
                {
                    Console.WriteLine("Disconnected. Reconnecting...");
                };

                mqttClient.MessageReceived += (sender, e) =>
                {
                    Console.WriteLine($"[Received] {e.Topic} -> {e.PayloadText}");
                };

                mqttClient.LogMessage += (sender, message) =>
                {
                    Console.WriteLine($"[MQTT] {message}");
                };

                try
                {
                    await mqttClient.ConnectAsync();

                    var payload = new TelemetryPayload
                    {
                        Status = TelemetryState.Error,
                        DeviceId = settings.DeviceId,
                        ErrorMessage = "Coil overheated, stimulation paused",
                        GlobalCounter = GlobalCounter++
                    };

                    while (true)
                    {
                        if (mqttClient.IsConnected)
                        {
                            await mqttClient.PublishConfiguredTopicJsonAsync(payload);
                            Console.WriteLine($"Published to {settings.PublishTopic}");
                        }

                        await Task.Delay(TimeSpan.FromSeconds(10));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    Console.ReadLine();
                }
            }
        }
    }
}
