using System.Collections.Generic;

namespace SteamManager.Common.Networking
{
	public sealed class HelloMessage
	{
		public string Mac { get; set; } = string.Empty;
		public string? Name { get; set; }
		public string Version { get; set; } = "1.0";
	}

	public sealed class AckMessage
	{
		public string Status { get; set; } = "ok";
	}

	public sealed class ErrorMessage
	{
		public string Code { get; set; } = "error";
		public string Message { get; set; } = string.Empty;
	}

	public sealed class RequestAccountsMessage
	{
		public string Mac { get; set; } = string.Empty;
	}

	public sealed class AssignedAccount
	{
		public int AccountId { get; set; }
		public string SteamUsername { get; set; } = string.Empty;
		public string SteamPassword { get; set; } = string.Empty;
		public string GmailEmail { get; set; } = string.Empty;
		public string GmailPassword { get; set; } = string.Empty;
	}

	public sealed class AssignAccountsResponse
	{
		public List<AssignedAccount> Accounts { get; set; } = new();
	}
}