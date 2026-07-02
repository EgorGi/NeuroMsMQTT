NeuroMS.Mqtt - Reusable ApsaraMQ MQTT client library for .NET Framework 4.8

Data models live in NeuroMS.Mqtt\Models\:
  TelemetryState   - device state enum
  TelemetryPayload - outbound telemetry message

Usage in another project:
1. Add a project reference to NeuroMS.Mqtt\NeuroMS.Mqtt.csproj
2. Add appSettings to App.config (see MqttTest\App.config for keys)
3. Create client:

   var settings = ApsaraMqttSettings.FromAppSettings();
   using (var client = new ApsaraMqttClient(settings))
   {
       client.MessageReceived += (s, e) => { ... };
       await client.ConnectAsync();
       await client.PublishConfiguredTopicJsonAsync(myPayload);
   }

You can also construct ApsaraMqttSettings manually instead of loading from App.config.

Required appSettings keys (prefix: ApsaraMqtt.):
  GroupId, InstanceId, AccessKey, SecretKey, DeviceId,
  PublishTopic, SubscribeTopic

Optional:
  BrokerPort (default 1883, use 8883 for TLS)
  KeepAliveSeconds (default 90)
  ReconnectDelaySeconds (default 5)
  EnableDiagnostics (default false)
