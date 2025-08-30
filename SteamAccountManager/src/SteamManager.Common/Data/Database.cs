using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace SteamManager.Common.Data
{
	public static class Database
	{
		public static SqliteConnection OpenEncrypted(string dbPath, byte[] key)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
			var connectionString = new SqliteConnectionStringBuilder
			{
				DataSource = dbPath,
				Mode = SqliteOpenMode.ReadWriteCreate
			}.ToString();
			var conn = new SqliteConnection(connectionString);
			conn.Open();
			// Apply SQLCipher key
			using (var cmd = conn.CreateCommand())
			{
				cmd.CommandText = "PRAGMA key = $key;";
				cmd.Parameters.AddWithValue("$key", System.Text.Encoding.UTF8.GetString(key));
				cmd.ExecuteNonQuery();
			}
			// quick cipher check
			using (var cmd = conn.CreateCommand())
			{
				cmd.CommandText = "PRAGMA cipher_migrate;";
				cmd.ExecuteNonQuery();
			}
			EnsureSchema(conn);
			return conn;
		}

		private static void EnsureSchema(SqliteConnection conn)
		{
			using var cmd = conn.CreateCommand();
			cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS accounts (
	id INTEGER PRIMARY KEY AUTOINCREMENT,
	steam_username TEXT NOT NULL,
	steam_password_enc TEXT NOT NULL,
	gmail_email TEXT NOT NULL,
	gmail_password_enc TEXT NOT NULL,
	created_utc TEXT NOT NULL,
	updated_utc TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS clients (
	id INTEGER PRIMARY KEY AUTOINCREMENT,
	name TEXT,
	mac_address TEXT NOT NULL UNIQUE,
	last_seen_utc TEXT
);
CREATE TABLE IF NOT EXISTS assignments (
	id INTEGER PRIMARY KEY AUTOINCREMENT,
	client_mac TEXT NOT NULL,
	account_id INTEGER NOT NULL,
	FOREIGN KEY(account_id) REFERENCES accounts(id)
);
CREATE TABLE IF NOT EXISTS logs (
	id INTEGER PRIMARY KEY AUTOINCREMENT,
	created_utc TEXT NOT NULL,
	level TEXT NOT NULL,
	message TEXT NOT NULL
);
";
			cmd.ExecuteNonQuery();
		}
	}
}