using System;
using System.Collections.Generic;

namespace SteamManager.Common.Models
{
	public sealed class Account
	{
		public int Id { get; set; }
		public string SteamUsername { get; set; } = string.Empty;
		public string SteamPasswordEnc { get; set; } = string.Empty;
		public string GmailEmail { get; set; } = string.Empty;
		public string GmailPasswordEnc { get; set; } = string.Empty;
		public DateTime CreatedUtc { get; set; }
		public DateTime UpdatedUtc { get; set; }
	}

	public sealed class Client
	{
		public int Id { get; set; }
		public string? Name { get; set; }
		public string MacAddress { get; set; } = string.Empty;
		public DateTime? LastSeenUtc { get; set; }
	}

	public sealed class Assignment
	{
		public int Id { get; set; }
		public string ClientMac { get; set; } = string.Empty;
		public int AccountId { get; set; }
	}

	public sealed class ServerStatus
	{
		public string Mac { get; set; } = string.Empty;
		public bool Online { get; set; }
		public DateTime TimestampUtc { get; set; }
	}

	// Networking
	public enum MessageType
	{
		Hello = 0,
		Auth = 1,
		AssignAccount = 2,
		Ack = 3,
		Error = 4,
		RequestAccounts = 5,
	}

	public sealed class Envelope
	{
		public MessageType Type { get; set; }
		public string? Payload { get; set; }
	}
}