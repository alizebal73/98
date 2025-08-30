using SteamManager.Common.Security;
using System;

namespace SteamManager.Common.Networking
{
	public sealed class CommsEncryption
	{
		private readonly AesEncryptionService _aes;
		public CommsEncryption(byte[] sharedSecret)
		{
			_aes = new AesEncryptionService(sharedSecret);
		}

		public string Encrypt(string json)
		{
			return _aes.EncryptToBase64(json);
		}

		public string Decrypt(string base64)
		{
			return _aes.DecryptFromBase64(base64);
		}
	}
}