using Microsoft.Data.Sqlite;
using SteamManager.Common.Models;
using System;
using System.Collections.Generic;

namespace SteamManager.Common.Data
{
	public sealed class ClientsRepository
	{
		private readonly SqliteConnection _conn;
		public ClientsRepository(SqliteConnection conn)
		{
			_conn = conn;
		}

		public IEnumerable<Client> GetAll()
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = "SELECT id, name, mac_address, last_seen_utc FROM clients ORDER BY name";
			using var reader = cmd.ExecuteReader();
			while (reader.Read())
			{
				yield return new Client
				{
					Id = reader.GetInt32(0),
					Name = reader.IsDBNull(1) ? null : reader.GetString(1),
					MacAddress = reader.GetString(2),
					LastSeenUtc = reader.IsDBNull(3) ? null : DateTime.Parse(reader.GetString(3))
				};
			}
		}

		public void UpsertByMac(string mac, string? name)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"INSERT INTO clients (name, mac_address, last_seen_utc)
VALUES ($n, $m, $ls)
ON CONFLICT(mac_address) DO UPDATE SET name=COALESCE(excluded.name, clients.name), last_seen_utc=excluded.last_seen_utc;";
			cmd.Parameters.AddWithValue("$n", (object?)name ?? DBNull.Value);
			cmd.Parameters.AddWithValue("$m", mac);
			cmd.Parameters.AddWithValue("$ls", DateTime.UtcNow.ToString("o"));
			cmd.ExecuteNonQuery();
		}
	}
}