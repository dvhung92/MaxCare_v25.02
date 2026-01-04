using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

public class D5B1248E
{
	internal string string_0;

	internal string string_1 = Assembly.GetExecutingAssembly().GetName().Name;

	[DllImport("kernel32", CharSet = CharSet.Unicode)]
	private static extern long WritePrivateProfileString(string DDB46F0A, string FAA37526, string D5319D3A, string string_2);

	[DllImport("kernel32", CharSet = CharSet.Unicode)]
	private static extern int GetPrivateProfileString(string B40BF018, string string_2, string CE2B18BF, StringBuilder stringBuilder_0, int int_0, string string_3);

	[DllImport("KERNEL32.DLL", CharSet = CharSet.Unicode)]
	private static extern uint GetPrivateProfileStringW(string F83189B0, string string_2, string string_3, byte[] byte_0, uint C4A48A1C, string BF3974AA);

	public D5B1248E(string FF9A6A13 = null)
	{
		string_0 = new FileInfo(FF9A6A13 ?? (string_1 + ".ini")).FullName.ToString();
	}

	public string method_0(string string_2, string DEA7F70C = null)
	{
		byte[] array = new byte[1024];
		uint privateProfileStringW = GetPrivateProfileStringW(DEA7F70C ?? string_1, string_2, "", array, (uint)array.Length, string_0);
		return Encoding.Unicode.GetString(array, 0, (int)(privateProfileStringW * 2));
	}

	public string method_1(string string_2, string string_3 = null)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		GetPrivateProfileString(string_3 ?? string_1, string_2, "", stringBuilder, 255, string_0);
		return stringBuilder.ToString();
	}

	public void B2A01DAF(string string_2, string string_3, string string_4 = null)
	{
		WritePrivateProfileString(string_4 ?? string_1, string_2, string_3, string_0);
	}

	public void method_2(string string_2, string D9B53025 = null)
	{
		B2A01DAF(string_2, null, D9B53025 ?? string_1);
	}

	public void method_3(string string_2 = null)
	{
		B2A01DAF(null, null, string_2 ?? string_1);
	}

	public bool method_4(string D6A4208B, string string_2 = null)
	{
		return method_1(D6A4208B, string_2).Length > 0;
	}
}
