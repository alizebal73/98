using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace SteamManager.Common.Data
{
	public sealed class AssignmentsRepository
	{
		private readonly SqliteConnection _conn;
		public AssignmentsRepository(SqliteConnection conn)
		{
			_conn = conn;
		}

		public void Assign(string clientMac, int accountId)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"INSERT INTO assignments (client_mac, account_id) VALUES ($m, $a)";
			cmd.Parameters.AddWithValue("$m", clientMac);
			cmd.Parameters.AddWithValue("$a", accountId);
			cmd.ExecuteNonQuery();
		}

		public void UnassignAll(string clientMac)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"DELETE FROM assignments WHERE client_mac=$m";
			cmd.Parameters.AddWithValue("$m", clientMac);
			cmd.ExecuteNonQuery();
		}

		public IEnumerable<int> GetAssignedAccountIds(string clientMac)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"SELECT account_id FROM assignments WHERE client_mac=$m";
			cmd.Parameters.AddWithValue("$m", clientMac);
			using var reader = cmd.ExecuteReader();
			while (reader.Read())
				yield return reader.GetInt32(0);
		}
	}
}