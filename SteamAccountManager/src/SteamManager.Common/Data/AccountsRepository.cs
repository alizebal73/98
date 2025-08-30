using Microsoft.Data.Sqlite;
using SteamManager.Common.Models;
using SteamManager.Common.Security;
using System;
using System.Collections.Generic;

namespace SteamManager.Common.Data
{
	public sealed class AccountsRepository
	{
		private readonly SqliteConnection _conn;
		private readonly AesEncryptionService _aes;
		public AccountsRepository(SqliteConnection conn, AesEncryptionService aes)
		{
			_conn = conn;
			_aes = aes;
		}

		public IEnumerable<Account> GetAll()
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = "SELECT id, steam_username, steam_password_enc, gmail_email, gmail_password_enc, created_utc, updated_utc FROM accounts ORDER BY id DESC";
			using var reader = cmd.ExecuteReader();
			while (reader.Read())
			{
				yield return new Account
				{
					Id = reader.GetInt32(0),
					SteamUsername = reader.GetString(1),
					SteamPasswordEnc = reader.GetString(2),
					GmailEmail = reader.GetString(3),
					GmailPasswordEnc = reader.GetString(4),
					CreatedUtc = DateTime.Parse(reader.GetString(5)),
					UpdatedUtc = DateTime.Parse(reader.GetString(6))
				};
			}
		}

		public int Add(string steamUsername, string steamPasswordPlain, string gmailEmail, string gmailPasswordPlain)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"INSERT INTO accounts (steam_username, steam_password_enc, gmail_email, gmail_password_enc, created_utc, updated_utc)
VALUES ($u, $sp, $ge, $gp, $c, $u2); SELECT last_insert_rowid();";
			cmd.Parameters.AddWithValue("$u", steamUsername);
			cmd.Parameters.AddWithValue("$sp", _aes.EncryptToBase64(steamPasswordPlain));
			cmd.Parameters.AddWithValue("$ge", gmailEmail);
			cmd.Parameters.AddWithValue("$gp", _aes.EncryptToBase64(gmailPasswordPlain));
			var now = DateTime.UtcNow.ToString("o");
			cmd.Parameters.AddWithValue("$c", now);
			cmd.Parameters.AddWithValue("$u2", now);
			return Convert.ToInt32((long)cmd.ExecuteScalar()!);
		}

		public void Update(int id, string steamUsername, string steamPasswordPlain, string gmailEmail, string gmailPasswordPlain)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = @"UPDATE accounts SET steam_username=$u, steam_password_enc=$sp, gmail_email=$ge, gmail_password_enc=$gp, updated_utc=$u2 WHERE id=$id";
			cmd.Parameters.AddWithValue("$id", id);
			cmd.Parameters.AddWithValue("$u", steamUsername);
			cmd.Parameters.AddWithValue("$sp", _aes.EncryptToBase64(steamPasswordPlain));
			cmd.Parameters.AddWithValue("$ge", gmailEmail);
			cmd.Parameters.AddWithValue("$gp", _aes.EncryptToBase64(gmailPasswordPlain));
			cmd.Parameters.AddWithValue("$u2", DateTime.UtcNow.ToString("o"));
			cmd.ExecuteNonQuery();
		}

		public void Delete(int id)
		{
			using var cmd = _conn.CreateCommand();
			cmd.CommandText = "DELETE FROM accounts WHERE id=$id";
			cmd.Parameters.AddWithValue("$id", id);
			cmd.ExecuteNonQuery();
		}
	}
}