using Serilog;
using SteamManager.Common.Config;
using SteamManager.Common.Networking;
using System;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SteamManager.Client.Services
{
	public sealed class ClientRuntime
	{
		private readonly AppConfig _config;
		private readonly CommsEncryption _comms;

		public ClientRuntime(AppConfig config)
		{
			_config = config;
			var shared = AppConfig.UnprotectToBytes(config.EncryptedSharedSecret);
			_comms = new CommsEncryption(shared);
		}

		public async Task<AssignAccountsResponse?> FetchAssignedAccountsAsync(CancellationToken ct)
		{
			using var tcp = new TcpClient();
			await tcp.ConnectAsync(_config.ServerIp, _config.ServerPort, ct);
			var stream = tcp.GetStream();
			var hello = new HelloMessage { Mac = GetPrimaryMac(), Name = Environment.MachineName };
			await SimpleTcp.SendAsync(stream, new Envelope { Type = Common.Models.MessageType.Hello, Payload = _comms.Encrypt(JsonSerializer.Serialize(hello)) }, ct);
			var ack = await SimpleTcp.ReceiveAsync(stream, ct);
			if (ack?.Type != Common.Models.MessageType.Ack) throw new Exception("Handshake failed");
			var req = new RequestAccountsMessage { Mac = hello.Mac };
			await SimpleTcp.SendAsync(stream, new Envelope { Type = Common.Models.MessageType.RequestAccounts, Payload = _comms.Encrypt(JsonSerializer.Serialize(req)) }, ct);
			var resp = await SimpleTcp.ReceiveAsync(stream, ct);
			if (resp?.Type != Common.Models.MessageType.AssignAccount) return null;
			var json = _comms.Decrypt(resp.Payload!);
			return JsonSerializer.Deserialize<AssignAccountsResponse>(json);
		}

		private static string GetPrimaryMac()
		{
			foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
			{
				if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback || nic.OperationalStatus != OperationalStatus.Up) continue;
				return nic.GetPhysicalAddress().ToString();
			}
			return "UNKNOWN";
		}
	}
}