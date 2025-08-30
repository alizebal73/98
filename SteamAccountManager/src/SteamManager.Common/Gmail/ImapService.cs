using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace SteamManager.Common.Gmail
{
	public sealed class ImapService
	{
		public async Task<string?> TryGetLatestSteamGuardCodeAsync(string email, string password, CancellationToken ct)
		{
			using var client = new ImapClient();
			await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect, ct);
			await client.AuthenticateAsync(email, password, ct);
			var inbox = client.Inbox;
			await inbox.OpenAsync(MailKit.FolderAccess.ReadOnly, ct);
			var query = SearchQuery.DeliveredAfter(DateTime.UtcNow.AddDays(-2))
				.And(SearchQuery.FromContains("steam")
				.Or(SearchQuery.SubjectContains("Steam Guard")));
			var uids = await inbox.SearchAsync(query, ct);
			foreach (var uid in uids.Reverse())
			{
				var message = await inbox.GetMessageAsync(uid, ct);
				var body = message.TextBody ?? message.HtmlBody ?? string.Empty;
				var code = ExtractCode(body);
				if (code != null)
					return code;
			}
			return null;
		}

		private static string? ExtractCode(string text)
		{
			var m = Regex.Match(text, @"\b(\d{5})\b");
			if (m.Success) return m.Groups[1].Value;
			m = Regex.Match(text, @"\b(\d{6})\b");
			if (m.Success) return m.Groups[1].Value;
			return null;
		}
	}
}