using System;
using System.Configuration;

namespace NeuroMS.Mqtt
{
    public class ApsaraMqttSettings
    {
        public const string ConfigPrefix = "ApsaraMqtt.";

        public string GroupId { get; set; }
        public string InstanceId { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string DeviceId { get; set; }
        public string PublishTopic { get; set; }
        public string SubscribeTopic { get; set; }
        public int BrokerPort { get; set; } = 1883;
        public int KeepAliveSeconds { get; set; } = 90;
        public int ReconnectDelaySeconds { get; set; } = 5;
        public bool EnableDiagnostics { get; set; }

        public string BrokerEndpoint => $"{InstanceId}.mqtt.aliyuncs.com";

        public string ClientId => $"{GroupId}@@@{DeviceId}";

        public string Username => $"Signature|{AccessKey}|{InstanceId}";

        public static ApsaraMqttSettings FromAppSettings()
        {
            return new ApsaraMqttSettings
            {
                GroupId = GetRequiredSetting(nameof(GroupId)),
                InstanceId = GetRequiredSetting(nameof(InstanceId)),
                AccessKey = GetRequiredSetting(nameof(AccessKey)),
                SecretKey = GetRequiredSetting(nameof(SecretKey)),
                DeviceId = GetRequiredSetting(nameof(DeviceId)),
                PublishTopic = GetRequiredSetting(nameof(PublishTopic)),
                SubscribeTopic = GetRequiredSetting(nameof(SubscribeTopic)),
                BrokerPort = GetIntSetting(nameof(BrokerPort), 1883),
                KeepAliveSeconds = GetIntSetting(nameof(KeepAliveSeconds), 90),
                ReconnectDelaySeconds = GetIntSetting(nameof(ReconnectDelaySeconds), 5),
                EnableDiagnostics = GetBoolSetting(nameof(EnableDiagnostics), false)
            };
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(GroupId))
                throw new InvalidOperationException($"{nameof(GroupId)} is required.");

            if (string.IsNullOrWhiteSpace(InstanceId))
                throw new InvalidOperationException($"{nameof(InstanceId)} is required.");

            if (string.IsNullOrWhiteSpace(AccessKey))
                throw new InvalidOperationException($"{nameof(AccessKey)} is required.");

            if (string.IsNullOrWhiteSpace(SecretKey))
                throw new InvalidOperationException($"{nameof(SecretKey)} is required.");

            if (string.IsNullOrWhiteSpace(DeviceId))
                throw new InvalidOperationException($"{nameof(DeviceId)} is required.");

            if (string.IsNullOrWhiteSpace(PublishTopic))
                throw new InvalidOperationException($"{nameof(PublishTopic)} is required.");

            if (string.IsNullOrWhiteSpace(SubscribeTopic))
                throw new InvalidOperationException($"{nameof(SubscribeTopic)} is required.");

            if (BrokerPort <= 0)
                throw new InvalidOperationException($"{nameof(BrokerPort)} must be greater than zero.");
        }

        private static string GetRequiredSetting(string key)
        {
            string value = ConfigurationManager.AppSettings[ConfigPrefix + key];
            if (string.IsNullOrWhiteSpace(value))
                throw new ConfigurationErrorsException($"Missing app setting '{ConfigPrefix}{key}'.");

            return value.Trim();
        }

        private static int GetIntSetting(string key, int defaultValue)
        {
            string value = ConfigurationManager.AppSettings[ConfigPrefix + key];
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (!int.TryParse(value, out int parsed))
                throw new ConfigurationErrorsException($"App setting '{ConfigPrefix}{key}' must be an integer.");

            return parsed;
        }

        private static bool GetBoolSetting(string key, bool defaultValue)
        {
            string value = ConfigurationManager.AppSettings[ConfigPrefix + key];
            if (string.IsNullOrWhiteSpace(value))
                return defaultValue;

            if (!bool.TryParse(value, out bool parsed))
                throw new ConfigurationErrorsException($"App setting '{ConfigPrefix}{key}' must be true or false.");

            return parsed;
        }
    }
}
