using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using MQTTnet.Diagnostics;
using MQTTnet.Diagnostics.Logger;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace NeuroMS.Mqtt
{
    public sealed class ApsaraMqttClient : IDisposable
    {
        private readonly ApsaraMqttSettings _settings;
        private readonly IMqttClient _mqttClient;
        private readonly IMqttClientOptions _mqttOptions;
        private readonly string _password;
        private bool _disposed;

        public ApsaraMqttClient(ApsaraMqttSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _settings.Validate();

            _password = ApsaraSignatureHelper.ComputeSignature(_settings.ClientId, _settings.SecretKey);

            MqttFactory factory;
            if (_settings.EnableDiagnostics)
            {
                var eventLogger = new MqttNetEventLogger();
                eventLogger.LogMessagePublished += (sender, logEvent) =>
                {
                    LogMessage?.Invoke(this, $"{logEvent.LogMessage.Source}: {logEvent.LogMessage.Message}");

                    if (logEvent.LogMessage.Exception != null)
                        LogMessage?.Invoke(this, $"Exception: {logEvent.LogMessage.Exception.Message}");
                };

                factory = new MqttFactory(eventLogger);
            }
            else
            {
                factory = new MqttFactory();
            }

            _mqttClient = factory.CreateMqttClient();

            var optionsBuilder = new MqttClientOptionsBuilder()
                .WithClientId(_settings.ClientId)
                .WithTcpServer(_settings.BrokerEndpoint, _settings.BrokerPort)
                .WithCredentials(_settings.Username, _password)
                .WithCleanSession(true)
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(_settings.KeepAliveSeconds));

            if (_settings.BrokerPort == 8883)
                optionsBuilder.WithTls();

            _mqttOptions = optionsBuilder.Build();

            _mqttClient.UseConnectedHandler(async e =>
            {
                await SubscribeConfiguredTopicAsync().ConfigureAwait(false);
                Connected?.Invoke(this, EventArgs.Empty);
            });

            _mqttClient.UseDisconnectedHandler(async e =>
            {
                Disconnected?.Invoke(this, EventArgs.Empty);

                await Task.Delay(TimeSpan.FromSeconds(_settings.ReconnectDelaySeconds)).ConfigureAwait(false);

                try
                {
                    LogMessage?.Invoke(this, "Reconnecting...");
                    LogMessage?.Invoke(this, $"ClientId: {_settings.ClientId}");
                    LogMessage?.Invoke(this, $"Username: {_settings.Username}");
                    LogMessage?.Invoke(this, $"Password (Base64): {_password}");

                    await ConnectAsync().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    LogMessage?.Invoke(this, $"Reconnect failed: {ex.Message}");
                }
            });

            _mqttClient.UseApplicationMessageReceivedHandler(OnMessageReceived);
        }

        public event EventHandler Connected;

        public event EventHandler Disconnected;

        public event EventHandler<MqttMessageReceivedEventArgs> MessageReceived;

        public event EventHandler<string> LogMessage;

        public bool IsConnected => _mqttClient.IsConnected;

        public ApsaraMqttSettings Settings => _settings;

        public Task ConnectAsync(CancellationToken cancellationToken = default)
        {
            return _mqttClient.ConnectAsync(_mqttOptions, cancellationToken);
        }

        public Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            return _mqttClient.DisconnectAsync(cancellationToken: cancellationToken);
        }

        public Task PublishAsync(string topic, string payload, CancellationToken cancellationToken = default)
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic)
                .WithPayload(payload)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            return _mqttClient.PublishAsync(message, cancellationToken);
        }

        public Task PublishJsonAsync<T>(string topic, T payload, CancellationToken cancellationToken = default)
        {
            return PublishAsync(topic, JsonConvert.SerializeObject(payload), cancellationToken);
        }

        public Task PublishConfiguredTopicAsync(string payload, CancellationToken cancellationToken = default)
        {
            return PublishAsync(_settings.PublishTopic, payload, cancellationToken);
        }

        public Task PublishConfiguredTopicJsonAsync<T>(T payload, CancellationToken cancellationToken = default)
        {
            return PublishJsonAsync(_settings.PublishTopic, payload, cancellationToken);
        }

        public Task SubscribeAsync(string topic, CancellationToken cancellationToken = default)
        {
            var filter = new MqttTopicFilterBuilder()
                .WithTopic(topic)
                .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            return _mqttClient.SubscribeAsync(filter);
        }

        public Task SubscribeConfiguredTopicAsync(CancellationToken cancellationToken = default)
        {
            return SubscribeAsync(_settings.SubscribeTopic, cancellationToken);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _mqttClient?.Dispose();
        }

        private void OnMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            MessageReceived?.Invoke(this, new MqttMessageReceivedEventArgs(
                e.ApplicationMessage.Topic,
                e.ApplicationMessage.Payload));
        }
    }
}
