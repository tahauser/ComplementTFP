using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileValidation
{
	/// <summary>
	/// Personal class to check if file is lock
	/// </summary>
	public static class FileInformation
	{
		/// <summary>
		/// Check if file is already open
		/// </summary>
		/// <param name="fileName">Name of file to check</param>
		/// <returns></returns>
		public static bool IsFileLocked(string fileName)
		{
			FileInfo fi = new FileInfo(fileName);

			try
			{
				using (FileStream stream = fi.Open(FileMode.Open, FileAccess.Read, FileShare.None))
				{
					stream.Close();
				}
			}
			catch (IOException)
			{
				return true;
			}
			return false;
		}
	}
}