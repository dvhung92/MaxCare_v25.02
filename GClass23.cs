using System;
using System.IO;
using System.Windows.Forms;

public class GClass23
{
	public static string smethod_0()
	{
		return Path.GetDirectoryName(Application.ExecutablePath);
	}

	public static string A8119D03()
	{
		string result = "";
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			DialogResult dialogResult = folderBrowserDialog.ShowDialog();
			if (dialogResult == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog.SelectedPath))
			{
				result = folderBrowserDialog.SelectedPath;
			}
		}
		catch
		{
		}
		return result;
	}

	public static string smethod_1(string E1336F29 = "Chọn File txt", string string_0 = "C:\\", string string_1 = "txt Files (*.txt)|*.txt|All files (*.*)|*.*")
	{
		string result = "";
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = string_1;
			openFileDialog.InitialDirectory = string_0;
			openFileDialog.Title = E1336F29;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				result = openFileDialog.FileName;
			}
		}
		catch
		{
		}
		return result;
	}

	public static bool EAA24221(string string_0, string string_1, bool bool_0)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(string_0);
			if (!directoryInfo.Exists)
			{
				return false;
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			Directory.CreateDirectory(string_1);
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string destFileName = Path.Combine(string_1, fileInfo.Name);
				fileInfo.CopyTo(destFileName, overwrite: true);
			}
			if (bool_0)
			{
				DirectoryInfo[] array2 = directories;
				foreach (DirectoryInfo directoryInfo2 in array2)
				{
					string string_2 = Path.Combine(string_1, directoryInfo2.Name);
					EAA24221(directoryInfo2.FullName, string_2, bool_0);
				}
			}
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static void B9AEDD3C(string B4902905)
	{
		try
		{
			File.AppendAllText(B4902905, "");
		}
		catch
		{
		}
	}

	public static void BE0B9D11(string F08FDF35)
	{
		try
		{
			Directory.CreateDirectory(F08FDF35);
		}
		catch
		{
		}
	}
}
