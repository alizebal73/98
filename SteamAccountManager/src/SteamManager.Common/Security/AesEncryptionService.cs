using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SteamManager.Common.Security
{
	public sealed class AesEncryptionService
	{
		private readonly byte[] _masterKey;
		private const int SaltSizeBytes = 16;
		private const int IvSizeBytes = 16;
		private const int KeySizeBits = 256;
		private const int Pbkdf2Iterations = 100_000;

		public AesEncryptionService(byte[] masterKey)
		{
			_masterKey = masterKey ?? throw new ArgumentNullException(nameof(masterKey));
			if (_masterKey.Length < 16)
			{
				throw new ArgumentException("Master key must be at least 16 bytes.");
			}
		}

		public string EncryptToBase64(string plaintext)
		{
			if (plaintext == null) throw new ArgumentNullException(nameof(plaintext));

			byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
			byte[] iv = RandomNumberGenerator.GetBytes(IvSizeBytes);
			using var derive = new Rfc2898DeriveBytes(_masterKey, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256);
			byte[] key = derive.GetBytes(KeySizeBits / 8);

			using var aes = Aes.Create();
			aes.KeySize = KeySizeBits;
			aes.BlockSize = 128;
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			aes.Key = key;
			aes.IV = iv;

			using var ms = new MemoryStream();
			using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
			{
				var plainBytes = Encoding.UTF8.GetBytes(plaintext);
				cs.Write(plainBytes, 0, plainBytes.Length);
				cs.FlushFinalBlock();
			}
			var cipher = ms.ToArray();

			// HMAC for AEAD-like integrity (encrypt-then-MAC)
			using var hmac = new HMACSHA256(key);
			byte[] mac = hmac.ComputeHash(Combine(salt, iv, cipher));

			return Convert.ToBase64String(Combine(salt, iv, mac, cipher));
		}

		public string DecryptFromBase64(string base64)
		{
			if (string.IsNullOrWhiteSpace(base64)) throw new ArgumentNullException(nameof(base64));
			byte[] data = Convert.FromBase64String(base64);
			if (data.Length < SaltSizeBytes + IvSizeBytes + 32)
				throw new CryptographicException("Ciphertext too short.");

			int offset = 0;
			byte[] salt = new byte[SaltSizeBytes];
			Buffer.BlockCopy(data, offset, salt, 0, SaltSizeBytes);
			offset += SaltSizeBytes;
			byte[] iv = new byte[IvSizeBytes];
			Buffer.BlockCopy(data, offset, iv, 0, IvSizeBytes);
			offset += IvSizeBytes;
			byte[] mac = new byte[32];
			Buffer.BlockCopy(data, offset, mac, 0, 32);
			offset += 32;
			byte[] cipher = new byte[data.Length - offset];
			Buffer.BlockCopy(data, offset, cipher, 0, cipher.Length);

			using var derive = new Rfc2898DeriveBytes(_masterKey, salt, Pbkdf2Iterations, HashAlgorithmName.SHA256);
			byte[] key = derive.GetBytes(KeySizeBits / 8);

			using var hmac = new HMACSHA256(key);
			byte[] calcMac = hmac.ComputeHash(Combine(salt, iv, cipher));
			if (!CryptographicOperations.FixedTimeEquals(mac, calcMac))
				throw new CryptographicException("MAC validation failed.");

			using var aes = Aes.Create();
			aes.KeySize = KeySizeBits;
			aes.BlockSize = 128;
			aes.Mode = CipherMode.CBC;
			aes.Padding = PaddingMode.PKCS7;
			aes.Key = key;
			aes.IV = iv;

			using var ms = new MemoryStream();
			using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
			{
				cs.Write(cipher, 0, cipher.Length);
				cs.FlushFinalBlock();
			}
			return Encoding.UTF8.GetString(ms.ToArray());
		}

		private static byte[] Combine(params byte[][] arrays)
		{
			int len = 0;
			foreach (var a in arrays) len += a.Length;
			var result = new byte[len];
			int pos = 0;
			foreach (var a in arrays)
			{
				Buffer.BlockCopy(a, 0, result, pos, a.Length);
				pos += a.Length;
			}
			return result;
		}
	}
}