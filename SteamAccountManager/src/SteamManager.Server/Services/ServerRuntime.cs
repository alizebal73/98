using Microsoft.Data.Sqlite;
using Serilog;
using SteamManager.Common.Config;
using SteamManager.Common.Data;
using SteamManager.Common.Models;
using SteamManager.Common.Networking;
using SteamManager.Common.Security;
using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SteamManager.Server.Services
{
	public sealed class ServerRuntime
	{
		private readonly AppConfig _config;
		private readonly SqliteConnection _conn;
		private readonly AccountsRepository _accounts;
		private readonly ClientsRepository _clients;
		private readonly AssignmentsRepository _assignments;
		private readonly AesEncryptionService _aesStorage;
		private readonly CommsEncryption _comms;
		private readonly TcpServer _server;
		private readonly CancellationTokenSource _cts = new CancellationTokenSource();
		private readonly ConcurrentDictionary<string, DateTime> _online = new ConcurrentDictionary<string, DateTime>();

		public event Action? OnlineChanged;

		public ServerRuntime(AppConfig config)
		{
			_config = config;
			var dbKey = AppConfig.UnprotectToBytes(config.EncryptedDatabaseKey);
			var master = AppConfig.UnprotectToBytes(config.EncryptedMasterKey);
			_conn = SteamManager.Common.Data.Database.OpenEncrypted(config.DatabasePath, dbKey);
			_accounts = new AccountsRepository(_conn, new AesEncryptionService(master));
			_clients = new ClientsRepository(_conn);
			_assignments = new AssignmentsRepository(_conn);
			_aesStorage = new AesEncryptionService(master);
			var shared = AppConfig.UnprotectToBytes(config.EncryptedSharedSecret);
			_comms = new CommsEncryption(shared);
			_server = new TcpServer(IPAddress.Any, config.ServerPort);
		}

		public void Start()
		{
			_server.Start();
			_ = Task.Run(AcceptLoopAsync);
		}

		public void Stop()
		{
			_cts.Cancel();
			_server.Stop();
		}

		public ConcurrentDictionary<string, DateTime> Online => _online;

		private async Task AcceptLoopAsync()
		{
			Log.Information("Server listening on {Port}", _config.ServerPort);
			while (!_cts.IsCancellationRequested)
			{
				TcpClient? client = null;
				try
				{
					client = await _server.AcceptAsync(_cts.Token);
					_ = Task.Run(() => HandleClientAsync(client));
				}
				catch (OperationCanceledException) { break; }
				catch (Exception ex)
				{
					Log.Error(ex, "AcceptLoop error");
					client?.Close();
				}
			}
		}

		private async Task HandleClientAsync(TcpClient tcp)
		{
			using (tcp)
			{
				var stream = tcp.GetStream();
				var ct = _cts.Token;
				try
				{
					var helloEnv = await SimpleTcp.ReceiveAsync(stream, ct);
					if (helloEnv == null) return;
					var helloJson = _comms.Decrypt(helloEnv.Payload!);
					var hello = JsonSerializer.Deserialize<HelloMessage>(helloJson)!;
					_clients.UpsertByMac(hello.Mac, hello.Name);
					_online[hello.Mac] = DateTime.UtcNow;
					OnlineChanged?.Invoke();
					await SimpleTcp.SendAsync(stream, new Envelope { Type = MessageType.Ack, Payload = _comms.Encrypt(JsonSerializer.Serialize(new AckMessage())) }, ct);

					while (!ct.IsCancellationRequested)
					{
						var env = await SimpleTcp.ReceiveAsync(stream, ct);
						if (env == null) break;
						switch (env.Type)
						{
							case MessageType.RequestAccounts:
							{
								var reqJson = _comms.Decrypt(env.Payload!);
								var req = JsonSerializer.Deserialize<RequestAccountsMessage>(reqJson)!;
								var ids = _assignments.GetAssignedAccountIds(req.Mac);
								var result = new AssignAccountsResponse();
								foreach (var id in ids)
								{
									var account = FindAccount(id);
									if (account == null) continue;
									result.Accounts.Add(new AssignedAccount
									{
										AccountId = id,
										SteamUsername = account.SteamUsername,
										SteamPassword = _aesStorage.DecryptFromBase64(account.SteamPasswordEnc),
										GmailEmail = account.GmailEmail,
										GmailPassword = _aesStorage.DecryptFromBase64(account.GmailPasswordEnc)
									});
								}
								var payload = _comms.Encrypt(JsonSerializer.Serialize(result));
								await SimpleTcp.SendAsync(stream, new Envelope { Type = MessageType.AssignAccount, Payload = payload }, ct);
								break;
							}
							default:
								await SimpleTcp.SendAsync(stream, new Envelope { Type = MessageType.Error, Payload = _comms.Encrypt(JsonSerializer.Serialize(new ErrorMessage { Message = "Unknown message" })) }, ct);
								break;
						}
					}
				}
				catch (Exception ex)
				{
					Log.Error(ex, "Client handler error");
				}
				finally
				{
					tcp.Close();
				}
			}
		}

		private Account? FindAccount(int id)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = "SELECT id, steam_username, steam_password_enc, gmail_email, gmail_password_enc, created_utc, updated_utc FROM accounts WHERE id=$id";
			cmd.Parameters.AddWithValue("$id", id);
			using var r = cmd.ExecuteReader();
			if (!r.Read()) return null;
			return new Account
			{
				Id = r.GetInt32(0),
				SteamUsername = r.GetString(1),
				SteamPasswordEnc = r.GetString(2),
				GmailEmail = r.GetString(3),
				GmailPasswordEnc = r.GetString(4),
				CreatedUtc = DateTime.Parse(r.GetString(5)),
				UpdatedUtc = DateTime.Parse(r.GetString(6))
			};
		}
	}
}