using System;
using System.Buffers.Binary;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SteamManager.Common.Models;

namespace SteamManager.Common.Networking
{
	public static class SimpleTcp
	{
		public static async Task SendAsync(NetworkStream stream, Envelope message, CancellationToken ct)
		{
			var json = JsonSerializer.Serialize(message);
			var bytes = Encoding.UTF8.GetBytes(json);
			Span<byte> length = stackalloc byte[4];
			BinaryPrimitives.WriteInt32BigEndian(length, bytes.Length);
			await stream.WriteAsync(length, ct);
			await stream.WriteAsync(bytes, ct);
			await stream.FlushAsync(ct);
		}

		public static async Task<Envelope?> ReceiveAsync(NetworkStream stream, CancellationToken ct)
		{
			byte[] lengthBytes = new byte[4];
			int read = await stream.ReadAsync(lengthBytes, 0, 4, ct);
			if (read == 0) return null;
			if (read < 4) throw new IOException("Incomplete frame length");
			int length = BinaryPrimitives.ReadInt32BigEndian(lengthBytes);
			byte[] payload = new byte[length];
			int total = 0;
			while (total < length)
			{
				int r = await stream.ReadAsync(payload, total, length - total, ct);
				if (r == 0) throw new IOException("Stream closed during payload");
				total += r;
			}
			var json = Encoding.UTF8.GetString(payload);
			return JsonSerializer.Deserialize<Envelope>(json);
		}
	}

	public sealed class TcpServer
	{
		private readonly TcpListener _listener;
		public TcpServer(IPAddress address, int port)
		{
			_listener = new TcpListener(address, port);
		}
		public void Start() => _listener.Start();
		public void Stop() => _listener.Stop();
		public Task<TcpClient> AcceptAsync(CancellationToken ct) => _listener.AcceptTcpClientAsync(ct).AsTask();
	}
}