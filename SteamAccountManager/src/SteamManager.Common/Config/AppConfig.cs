using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace SteamManager.Common.Config
{
	public sealed class AppConfig
	{
		public string DatabasePath { get; set; } = string.Empty;
		public string EncryptedDatabaseKey { get; set; } = string.Empty; // DPAPI-protected
		public string EncryptedMasterKey { get; set; } = string.Empty; // DPAPI-protected
		public string ServerIp { get; set; } = "127.0.0.1";
		public int ServerPort { get; set; } = 51515;
		public string SharedSecretName { get; set; } = "default"; // used for comms key derivation
		public string EncryptedSharedSecret { get; set; } = string.Empty; // DPAPI-protected
		public string SettingsPasswordHash { get; set; } = string.Empty; // PBKDF2 hash for client settings UI

		public static string GetDefaultConfigPath(string appName)
		{
			var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			var dir = Path.Combine(appData, appName);
			Directory.CreateDirectory(dir);
			return Path.Combine(dir, "appsettings.json");
		}

		public static AppConfig LoadOrCreate(string appName)
		{
			var path = GetDefaultConfigPath(appName);
			if (File.Exists(path))
			{
				var json = File.ReadAllText(path);
				return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
			}
			var cfg = new AppConfig();
			cfg.DatabasePath = Path.Combine(Path.GetDirectoryName(path)!, "data.sqlite");
			// Generate random secrets and protect with DPAPI (CurrentUser scope)
			cfg.EncryptedDatabaseKey = Protect(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
			cfg.EncryptedMasterKey = Protect(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
			cfg.EncryptedSharedSecret = Protect(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
			cfg.Save(appName);
			return cfg;
		}

		public void Save(string appName)
		{
			var path = GetDefaultConfigPath(appName);
			var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(path, json);
		}

		public static string Protect(string plaintextBase64)
		{
			var bytes = System.Convert.FromBase64String(plaintextBase64);
			var protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
			return System.Convert.ToBase64String(protectedBytes);
		}

		public static byte[] UnprotectToBytes(string protectedBase64)
		{
			var bytes = System.Convert.FromBase64String(protectedBase64);
			return ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
		}
	}
}