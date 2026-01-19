using System;
using System.Text;
using System.Security.Cryptography;
using System.IO;

namespace CipherEncrypting
{
	/// <summary>
	/// Classe personnalisée pour la gestion de l'encryption.
	/// </summary>
	public static class StringCipher
	{
		// This constant string is used as a "salt" value for the PasswordDeriveBytes function calls.
		// This size of the IV (in bytes) must = (keysize / 8).  Default keysize is 256, so the IV must be
		// 32 bytes long.  Using a 16 character string here gives us 32 bytes when converted to a byte array.
		private const string initVector = "89u2tu89geji340t";

		// This constant is used to determine the keysize of the encryption algorithm.
		private const int keysize = 256;

		/// <summary>
		/// Encryption de la chaîne de caractères
		/// </summary>
		/// <param name="plainText">Chaîne à encrypter</param>
		/// <param name="passPhrase">Clef d'encryption</param>
		/// <returns></returns>
		public static string Encrypt(string plainText, string passPhrase)
		{
			byte[] initVectorBytes = Encoding.UTF8.GetBytes(initVector);
			byte[] plainTextBytes = Encoding.UTF8.GetBytes(plainText);

			PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, null);
			byte[] keyBytes = password.GetBytes(keysize / 8);

			RijndaelManaged symmetricKey = new RijndaelManaged();
			symmetricKey.Mode = CipherMode.CBC;
			ICryptoTransform encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes);

			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write);

			cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
			cryptoStream.FlushFinalBlock();

			byte[] cipherTextBytes = memoryStream.ToArray();

			memoryStream.Close();

			return Convert.ToBase64String(cipherTextBytes);
		}

		/// <summary>
		/// Décryption de la chaîne de caractères
		/// </summary>
		/// <param name="cipherText">Chaîne à décrypter</param>
		/// <param name="passPhrase">Clef de décryption</param>
		/// <returns></returns>
		public static string Decrypt(string cipherText, string passPhrase)
		{
			byte[] initVectorBytes = Encoding.ASCII.GetBytes(initVector);
			byte[] cipherTextBytes = Convert.FromBase64String(cipherText);

			PasswordDeriveBytes password = new PasswordDeriveBytes(passPhrase, null);
			byte[] keyBytes = password.GetBytes(keysize / 8);

			RijndaelManaged symmetricKey = new RijndaelManaged();

			symmetricKey.Mode = CipherMode.CBC;
			ICryptoTransform decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes);

			MemoryStream memoryStream = new MemoryStream(cipherTextBytes);
			CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read);

			byte[] plainTextBytes = new byte[cipherTextBytes.Length];

			int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);

			memoryStream.Close();

			return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
		}

	}
}
