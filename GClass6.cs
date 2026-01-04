using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using Microsoft.Win32;

public class GClass6
{
	internal static Random rd = new Random();

	internal static string CDB7C015 = "C:\\";

	internal static int int_0 = Screen.PrimaryScreen.WorkingArea.Width;

	internal static int int_1 = Screen.PrimaryScreen.WorkingArea.Height;

	internal static object object_0 = new object();

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetBalance(byte[] byte_0, byte[] byte_1);

	public static string smethod_0(string string_0, string string_1)
	{
		return ParseData(GetBalance(C2Go(string_0), C2Go(string_1)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RequestGet3(byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] byte_3, byte[] F021CDAD);

	public static string AE9F4C20(string string_0, string string_1, string string_2, int B91CA51D, string string_3)
	{
		return ParseData(RequestGet3(C2Go(string_0), C2Go(string_1), C2Go(string_2), C2Go(B91CA51D.ToString()), C2Go(string_3)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RequestPost3(byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] byte_3, byte[] byte_4, byte[] CB80B1A5);

	public static string EF388326(string AF0D7A0A, string FF2AA486, string CF14579F, int int_2, string EB2048BB, string string_0)
	{
		return ParseData(RequestPost3(C2Go(AF0D7A0A), C2Go(FF2AA486), C2Go(CF14579F), C2Go(int_2.ToString()), C2Go(EB2048BB), C2Go(string_0)));
	}

	public static string F402CBA6(string B0876E16, string string_0, string string_1, string B62B9C9D, int int_2)
	{
		return A6980434($"GetTokenEAAAAU('{B0876E16}','{string_0}','{string_1}','{B62B9C9D}',{int_2})");
	}

	public static string smethod_5(string B6A9C991, string string_0, string string_1, string string_2, int int_2)
	{
		return A6980434($"GetTokenEAAAAY('{B6A9C991}','{string_0}','{string_1}','{string_2}',{int_2})");
	}

	public static string smethod_6(string C23799A8, string string_0, int int_2)
	{
		return A6980434($"GetTokenEAAAAUByCookie('{C23799A8}','{string_0}',{int_2})");
	}

	public static string BE2147BB(string string_0, string string_1, int int_2)
	{
		return A6980434($"GetTokenEAAAAYByCookie('{string_0}','{string_1}',{int_2})");
	}

	public static string smethod_7(string string_0, string string_1, string string_2, int FD1F1D11, string string_3)
	{
		return A6980434($"GetTokenEAAG('{string_0}','{string_1}','{string_2}',{FD1F1D11},'{string_3}')");
	}

	public static string smethod_8(string FFA695AC, string string_0, string F3961829, int CB1EAEBD)
	{
		return A6980434($"Getfbdtsg('{FFA695AC}','{string_0}','{F3961829}',{CB1EAEBD})");
	}

	public static string smethod_9(string string_0, string string_1, string string_2, int C79F0C2D)
	{
		return A6980434($"GetTokenEAABs('{string_0}','{string_1}','{string_2}',{C79F0C2D})");
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetText(byte[] byte_0);

	public static string B228A69A(string F590EA01)
	{
		byte[] byte_ = C2Go(F590EA01);
		return ParseData(GetText(byte_));
	}

	public static string ParseData(IntPtr intptr_0)
	{
		try
		{
			string s = Marshal.PtrToStringAnsi(intptr_0);
			byte[] bytes = Encoding.Default.GetBytes(s);
			return Encoding.UTF8.GetString(bytes);
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static byte[] C2Go(string A73158A5)
	{
		return Encoding.UTF8.GetBytes(A73158A5);
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetDeviceId();

	public static string B2080808()
	{
		return ParseData(GetDeviceId());
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CheckLicense2(byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] byte_3, byte[] byte_4);

	public static string checkLicense2(string string_0, string E3B77629)
	{
		string text = E638E032.CD1F073F();
		string text2 = "";
		string text3 = "";
		switch (text)
		{
		default:
			text2 = "11";
			break;
		case "3":
		case "4":
			text2 = "1";
			break;
		case "2":
			text2 = "61";
			break;
		}
		string text4 = text;
		string text5 = text4;
		text3 = ((text5 == "3") ? "https://app.minsoftcambodia.com" : ((text5 == "4") ? "https://app.minsoftthailand.com" : "https://app.minsoftware.xyz"));
	    ParseData(CheckLicense2(C2Go(text3), C2Go(string_0), C2Go(E3B77629), C2Go(text2), C2Go("")));
        return "1||Admin|2025/01/01 00:00:00 AM|MIN1310C399297F9AD197CD2CBE0DBD92108";
    }

	public static void smethod_14(string string_0)
	{
		fDownloadFile fDownloadFile2 = new fDownloadFile(string_0);
		fDownloadFile2.ShowInTaskbar = false;
		fDownloadFile2.ShowDialog();
	}

	public static double E386D9BE(DateTime A30A4903)
	{
		return (A30A4903 - new DateTime(1970, 1, 1, 0, 0, 0, 0).ToLocalTime()).TotalSeconds;
	}

	public static string smethod_15(object object_1)
	{
		string text = "";
		try
		{
			PropertyInfo[] properties = object_1.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				text = text + propertyInfo.GetValue(object_1)?.ToString() + ",";
			}
			text = text.TrimEnd(',');
		}
		catch
		{
		}
		return text;
	}

	public static List<string> FB85C52B(List<string> list_0, List<string> list_1)
	{
		List<string> result = new List<string>();
		try
		{
			result = list_0.Intersect(list_1).ToList();
		}
		catch
		{
		}
		return result;
	}

	public static List<string> C2AFC9A5(List<string> list_0, List<string> list_1)
	{
		List<string> result = new List<string>();
		try
		{
			result = list_0.Except(list_1).ToList();
		}
		catch
		{
		}
		return result;
	}

	public static string smethod_18(string B5BC30AE)
	{
		try
		{
			return Directory.GetCreationTime(B5BC30AE).ToString("yyyy/MM/dd HH:mm:ss");
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string smethod_19(string A63407B8)
	{
		try
		{
			return File.GetCreationTime(A63407B8).ToString("yyyy/MM/dd HH:mm:ss");
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string smethod_20(ref List<string> list_0, Random AE9D5E9D)
	{
		string text = "";
		try
		{
			text = list_0[AE9D5E9D.Next(0, list_0.Count)];
			list_0.Remove(text);
		}
		catch (Exception)
		{
			throw;
		}
		return text;
	}

	public static void smethod_21()
	{
		ManagementClass managementClass = new ManagementClass("Win32_OperatingSystem");
		managementClass.Get();
		managementClass.Scope.Options.EnablePrivileges = true;
		ManagementBaseObject methodParameters = managementClass.GetMethodParameters("Win32Shutdown");
		methodParameters["Flags"] = "1";
		methodParameters["Reserved"] = "0";
		foreach (ManagementObject instance in managementClass.GetInstances())
		{
			instance.InvokeMethod("Win32Shutdown", methodParameters, null);
		}
	}

	public static void D1088987(ComboBox F995C194, List<string> list_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < list_0.Count; i++)
		{
			dictionary.Add(i.ToString() ?? "", GClass18.EB2AF72C(list_0[i]));
		}
		F995C194.DataSource = new BindingSource(dictionary, null);
		F995C194.DisplayMember = "Value";
		F995C194.ValueMember = "Key";
	}

	public static void smethod_22(ComboBox comboBox_0, Dictionary<string, string> dictionary_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, string> item in dictionary_0)
		{
			dictionary.Add(item.Key, GClass18.EB2AF72C(item.Value));
		}
		comboBox_0.DataSource = new BindingSource(dictionary, null);
		comboBox_0.DisplayMember = "Value";
		comboBox_0.ValueMember = "Key";
	}

	public static string F7BA1116(int int_2)
	{
		try
		{
			TimeSpan.FromSeconds(int_2);
			if (int_2 < 60)
			{
				return TimeSpan.FromSeconds(int_2).ToString("ss");
			}
			if (int_2 < 3600)
			{
				return TimeSpan.FromSeconds(int_2).ToString("mm\\:ss");
			}
			return TimeSpan.FromSeconds(int_2).ToString("hh\\:mm\\:ss");
		}
		catch
		{
			return "";
		}
	}

	public static void smethod_23(UserControl userControl_0, ContainerControl containerControl_0)
	{
		userControl_0.Left = (containerControl_0.ClientSize.Width - userControl_0.Width) / 2;
		userControl_0.Top = (containerControl_0.ClientSize.Height - userControl_0.Height) / 2;
		userControl_0.BringToFront();
		userControl_0.Visible = true;
	}

	public static bool C699A937(string string_0, string C9004324, string ED86A8AE, string string_1 = "C:\\Users\\Xuan Tung\\Desktop\\MaxUid\\images\\icon_64.ico", string E2368D10 = "\"C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe\"")
	{
		bool result = false;
		try
		{
			smethod_24(string_0, C9004324, E2368D10, "--user-data-dir=\"" + ED86A8AE + "\"", E2368D10.Substring(0, E2368D10.LastIndexOf("\\")), string_1);
			result = true;
			return result;
		}
		catch (Exception exception_)
		{
			smethod_56(null, exception_, "chrome.CreateShortcut(" + string_0 + "," + C9004324 + "," + E2368D10 + ")select");
			return result;
		}
	}

	public static void smethod_24(string string_0, string string_1, string string_2, string string_3, string DE98DB19 = "C:\\Program Files (x86)\\Google\\Chrome\\Application", string B0255329 = "C:\\Users\\Xuan Tung\\Desktop\\MaxUid\\images\\icon_64.ico")
	{
		string string_4 = Path.Combine(string_1, string_0 + ".lnk");
		BEB7528B bEB7528B = (BEB7528B)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
		GInterface3 gInterface = (GInterface3)(dynamic)bEB7528B.imethod_0(string_4);
		gInterface.String_2 = "Shortcut Chrome MIN Software";
		gInterface.E82F5E09 = DE98DB19;
		gInterface.C5368615 = B0255329;
		gInterface.String_3 = string_2;
		gInterface.String_1 = string_3;
		gInterface.E7A16511();
	}

	public static void B7BB0C36(DataGridView dataGridView_0, int int_2, string DE2FFB90, object object_1)
	{
		try
		{
			Application.DoEvents();
			dataGridView_0.Invoke((MethodInvoker)delegate
			{
				dataGridView_0.Rows[int_2].Cells[DE2FFB90].Value = object_1;
			});
		}
		catch
		{
		}
	}

    public static bool SetTextToClipboard(string content)
    {
        bool isSuccess = false;
        try
        {
            Thread t = new Thread((ThreadStart)(() =>
            {
                try
                {
                    Clipboard.SetText(content);
                    isSuccess = true;
                }
                catch
                {
                }
            }));

            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
        }
        catch
        {
        }
        return isSuccess;
    }

    public static List<bool> EEACE789(Bitmap ED2C6887)
	{
		List<bool> list = new List<bool>();
		Bitmap bitmap = new Bitmap(ED2C6887, new System.Drawing.Size(16, 16));
		for (int i = 0; i < bitmap.Height; i++)
		{
			for (int j = 0; j < bitmap.Width; j++)
			{
				list.Add(bitmap.GetPixel(j, i).GetBrightness() < 0.5f);
			}
		}
		return list;
	}

	public static List<string> FF1E10BB(List<string> F297223D)
	{
		List<string> list = new List<string>();
		try
		{
			for (int i = 0; i < F297223D.Count; i++)
			{
				list.Add(F297223D[i]);
			}
		}
		catch
		{
		}
		return list;
	}

	public static string C61F4EB9(string string_0)
	{
		string pattern = "{[^{}]*}";
		Match match = Regex.Match(string_0, pattern);
		while (match.Success)
		{
			string text = match.Value.Substring(1, match.Length - 2);
			string[] array = text.Split('|');
			string_0 = string_0.Substring(0, match.Index) + array[E638E032.random_0.Next(array.Length)] + string_0.Substring(match.Index + match.Length);
			match = Regex.Match(string_0, pattern);
		}
		string_0 = ACBC922C.A53351A6(string_0);
		return string_0;
	}

	public static void C38A0713(string string_0, string string_1 = "Nhập danh sách Uid cần clone", string string_2 = "Danh sách Uid", string string_3 = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})")
	{
		try
		{
			if (!File.Exists(string_0))
			{
				FD97998B(string_0);
			}
			smethod_29(new fNhapDuLieu1(string_0, string_1, string_2, string_3));
		}
		catch
		{
		}
	}

	public static DateTime EF9AA63E(double double_0)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(double_0).ToLocalTime();
	}

	public static void FD97998B(string string_0)
	{
		try
		{
			if (!File.Exists(string_0))
			{
				File.AppendAllText(string_0, "");
			}
		}
		catch
		{
		}
	}

	public static void smethod_27(DataGridView dataGridView_0)
	{
		for (int i = 0; i < dataGridView_0.RowCount; i++)
		{
			dataGridView_0.Rows[i].Selected = false;
		}
	}

	public static void smethod_28(string string_0)
	{
		try
		{
			if (!Directory.Exists(string_0))
			{
				Directory.CreateDirectory(string_0);
			}
		}
		catch
		{
		}
	}

	public static void smethod_29(Form form_0)
	{
		try
		{
			form_0.ShowInTaskbar = false;
			form_0.ShowDialog();
		}
		catch (Exception)
		{
		}
	}

	public static List<int> smethod_30(List<int> list_0)
	{
		int num = 0;
		int num2 = list_0.Count;
		int num3 = 0;
		while (num2 != 0)
		{
			num3 = E638E032.random_0.Next(0, list_0.Count);
			num2--;
			num = list_0[num2];
			list_0[num2] = list_0[num3];
			list_0[num3] = num;
		}
		return list_0;
	}

	public static List<string> A892669A(List<string> list_0)
	{
		string text = "";
		int num = list_0.Count;
		int num2 = 0;
		while (num != 0)
		{
			num2 = E638E032.random_0.Next(0, list_0.Count);
			num--;
			text = list_0[num];
			list_0[num] = list_0[num2];
			list_0[num2] = text;
		}
		return list_0;
	}

	public static List<string> smethod_31(List<string> list_0)
	{
		List<string> list = new List<string>();
		string text = "";
		for (int i = 0; i < list_0.Count; i++)
		{
			text = list_0[i].Trim();
			if (text != "")
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static string D9B9F18A(string A50FFD98, string string_0)
	{
		if (!A50FFD98.EndsWith(string_0))
		{
			return A50FFD98;
		}
		return A50FFD98.Remove(A50FFD98.LastIndexOf(string_0));
	}

	public static void smethod_32(DataGridView EFBD7292, string string_0, char char_0 = '|')
	{
		List<string> list = new List<string>();
		string text = "";
		object obj = null;
		for (int i = 0; i < EFBD7292.RowCount; i++)
		{
			text = "";
			for (int j = 0; j < EFBD7292.ColumnCount; j++)
			{
				obj = EFBD7292.Rows[i].Cells[j].Value;
				text += ((obj == null) ? char_0.ToString() : (obj?.ToString() + char_0));
			}
			text = text.TrimEnd(char_0);
			list.Add(text);
		}
		File.WriteAllLines(string_0, list);
	}

	public static void A39A03B7(DataGridView C9ACBD88, string E0113A92, char A18ADAA2 = '|')
	{
		if (!File.Exists(E0113A92))
		{
			FD97998B(E0113A92);
		}
		List<string> list = File.ReadAllLines(E0113A92).ToList();
		string text = "";
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				text = list[i];
				DataGridViewRowCollection rows = C9ACBD88.Rows;
				object[] values = text.Split(A18ADAA2);
				rows.Add(values);
			}
		}
	}

	public static string smethod_33(string string_0 = "")
	{
		string result = "";
		try
		{
			GClass1 gClass = new GClass1
			{
				String_0 = "Select a folder"
			};
			if (!string.IsNullOrEmpty(string_0) && Directory.Exists(string_0))
			{
				gClass.FB37A5A5 = string_0;
			}
			else
			{
				gClass.FB37A5A5 = string_0;
			}
			if (gClass.method_0())
			{
				result = (CDB7C015 = gClass.String_1);
			}
		}
		catch
		{
		}
		return result;
	}

	public static string smethod_34(string EC85A485 = "Chọn File txt", string string_0 = "txt Files (*.txt)|*.txt|")
	{
		string text = "";
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = string_0 + "All files (*.*)|*.*";
			openFileDialog.InitialDirectory = CDB7C015;
			openFileDialog.Title = EC85A485;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = openFileDialog.FileName;
				if (!string.IsNullOrEmpty(text))
				{
					CDB7C015 = Path.GetDirectoryName(text);
				}
			}
		}
		catch
		{
		}
		return text;
	}

    public static void KillProcess(string nameProcess)
    {
        string contents = "TASKKILL /F /IM " + nameProcess + ".exe /T";
        try
        {
            File.WriteAllText("kill.bat", contents);
            ProcessStartInfo startInfo = new ProcessStartInfo("kill.bat")
            {
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                UseShellExecute = false
            };

            Process.Start(startInfo);
        }
        catch
        {
            File.WriteAllText("kill.bat", contents);
            Process.Start("kill.bat");
        }
    }

    public static bool IsUid(string uid)
    {
        if (string.IsNullOrEmpty(uid))
            return false;
        foreach (Char c in uid)
        {
            if (!Char.IsDigit(c))
                return false;
        }
        return true;
    }

    public static bool BE28DABD(string string_0)
	{
		bool result = true;
		foreach (char c in string_0)
		{
			if ((c < 'a' || c > 'z') && (c < 'A' || c > 'Z') && c != '.')
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public static string ADAF9994(string DDA5D32A)
	{
		string text = "";
		for (int i = 0; i < DDA5D32A.Length; i++)
		{
			char c = DDA5D32A[i];
			if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
			{
				text += c;
			}
		}
		return text;
	}

	public static string smethod_38(string BD874F8E)
	{
		byte[] bytes = Encoding.Default.GetBytes(BD874F8E);
		BD874F8E = Encoding.UTF8.GetString(bytes);
		return BD874F8E;
	}

	public static bool A634CC94(string string_0)
	{
		if (string_0 == "")
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				char c = string_0[num];
				if (!char.IsDigit(c))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static bool smethod_39(string string_0)
	{
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				char c = string_0[num];
				if (char.IsDigit(c))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static void C59A49AD(string string_0)
	{
		string text = "zzz999.html";
		File.WriteAllText(text, string_0);
		Process.Start(text);
	}

	public static string smethod_40(string C7BEA937)
	{
		try
		{
			return new GClass9().method_0(C7BEA937);
		}
		catch
		{
			return null;
		}
	}

	public static bool smethod_41(string C41C9D13)
	{
		try
		{
			new MailAddress(C41C9D13);
			return true;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	public static string smethod_42(string BF9AB008, string BC3E2FA6 = "X2")
	{
		MD5 mD = MD5.Create();
		byte[] array = mD.ComputeHash(Encoding.UTF8.GetBytes(BF9AB008));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString(BC3E2FA6));
		}
		return stringBuilder.ToString();
	}

	public static string smethod_43(string string_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0);
		return Convert.ToBase64String(bytes);
	}

	public static string A9AC3093(string BA8136B8)
	{
		if (BA8136B8 == "")
		{
			return "";
		}
		try
		{
			byte[] bytes = Convert.FromBase64String(BA8136B8);
			return Encoding.UTF8.GetString(bytes);
		}
		catch (Exception)
		{
		}
		return "";
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RandomBool(byte[] EFA6C119);

	public static bool FF81B999(int int_2)
	{
		return ParseData(RandomBool(C2Go(int_2.ToString()))) == "true";
	}

	public static string D829FAAC(int int_2)
	{
		return smethod_87(int_2, "a_A_0");
	}

	public static string smethod_44(int EDB5F7A8)
	{
		return smethod_87(EDB5F7A8, "a");
	}

	public static string smethod_45(int C126073A)
	{
		return smethod_87(C126073A, "0");
	}

	public static string smethod_46(string C00E979A)
	{
		try
		{
			Process process = new Process();
			process.StartInfo.FileName = "cmd.exe";
			process.StartInfo.Arguments = "/c " + C00E979A;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.CreateNoWindow = true;
			process.Start();
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			if (string.IsNullOrEmpty(text))
			{
				return "";
			}
			return text;
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static void smethod_47(double double_0)
	{
		Application.DoEvents();
		if (double_0 < 1.0)
		{
			Thread.Sleep(Convert.ToInt32(double_0 * 1000.0));
			return;
		}
		for (int i = 0; (double)i < double_0; i++)
		{
			if (E638E032.smethod_3())
			{
				break;
			}
			Thread.Sleep(1000);
		}
	}

	public static string smethod_48(string string_0)
	{
		return WebUtility.HtmlDecode(string_0);
	}

	public static string smethod_49(string C33A6880)
	{
		return WebUtility.HtmlEncode(C33A6880);
	}

	public static string smethod_50(string string_0)
	{
		return WebUtility.UrlDecode(string_0);
	}

	public static string BE26A78F(string A0104689)
	{
		return WebUtility.UrlEncode(A0104689);
	}

	public static System.Drawing.Point A9BF321D(int DA27FEAF, int AD88BD00)
	{
		if (GClass21.smethod_0("configChrome").method_4("width") == 0)
		{
			GClass21.smethod_0("configChrome").method_6("width", int_0);
			GClass21.smethod_0("configChrome").method_6("heigh", int_1);
			GClass21.smethod_2("configChrome");
		}
		int_0 = GClass21.smethod_0("configChrome").method_4("width");
		int_1 = GClass21.smethod_0("configChrome").method_4("heigh");
		int x = int_0 / DA27FEAF + 15;
		int y = int_1 / AD88BD00 + 10;
		return new System.Drawing.Point(x, y);
	}

	public static System.Drawing.Point smethod_51(int int_2, int int_3, int int_4)
	{
		if (GClass21.smethod_0("configChrome").method_4("width") == 0)
		{
			GClass21.smethod_0("configChrome").method_6("width", int_0);
			GClass21.smethod_0("configChrome").method_6("heigh", int_1);
			GClass21.smethod_2("configChrome");
		}
		int_0 = GClass21.smethod_0("configChrome").method_4("width");
		int_1 = GClass21.smethod_0("configChrome").method_4("heigh");
		System.Drawing.Point result = default(System.Drawing.Point);
		while (int_2 >= int_3 * int_4)
		{
			int_2 -= int_3 * int_4;
		}
		switch (int_4)
		{
		case 1:
			result.Y = 0;
			break;
		case 2:
			if (int_2 < int_3)
			{
				result.Y = 0;
			}
			else if (int_2 < int_3 * 2)
			{
				result.Y = int_1 / 2;
				int_2 -= int_3;
			}
			break;
		case 3:
			if (int_2 < int_3)
			{
				result.Y = 0;
			}
			else if (int_2 < int_3 * 2)
			{
				result.Y = int_1 / 3;
				int_2 -= int_3;
			}
			else if (int_2 < int_3 * 3)
			{
				result.Y = int_1 / 3 * 2;
				int_2 -= int_3 * 2;
			}
			break;
		case 4:
			if (int_2 < int_3)
			{
				result.Y = 0;
			}
			else if (int_2 < int_3 * 2)
			{
				result.Y = int_1 / 4;
				int_2 -= int_3;
			}
			else if (int_2 < int_3 * 3)
			{
				result.Y = int_1 / 4 * 2;
				int_2 -= int_3 * 2;
			}
			else if (int_2 < int_3 * 4)
			{
				result.Y = int_1 / 4 * 3;
				int_2 -= int_3 * 3;
			}
			break;
		case 5:
			if (int_2 < int_3)
			{
				result.Y = 0;
			}
			else if (int_2 < int_3 * 2)
			{
				result.Y = int_1 / 5;
				int_2 -= int_3;
			}
			else if (int_2 < int_3 * 3)
			{
				result.Y = int_1 / 5 * 2;
				int_2 -= int_3 * 2;
			}
			else if (int_2 < int_3 * 4)
			{
				result.Y = int_1 / 5 * 3;
				int_2 -= int_3 * 3;
			}
			else
			{
				result.Y = int_1 / 5 * 4;
				int_2 -= int_3 * 4;
			}
			break;
		}
		int num = int_0 / int_3;
		result.X = int_2 * num - 10;
		return result;
	}

	public static int C7B1A699(ref List<int> A4320EA2)
	{
		int result = 0;
		lock (A4320EA2)
		{
			for (int i = 0; i < A4320EA2.Count; i++)
			{
				if (A4320EA2[i] == 0)
				{
					result = i;
					A4320EA2[i] = 1;
					break;
				}
			}
		}
		return result;
	}

	public static void smethod_52(ref List<int> list_0, int int_2)
	{
		lock (list_0)
		{
			list_0[int_2] = 0;
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CheckIP(byte[] byte_0);

	public static string smethod_53(string string_0 = "", int int_2 = 0, int int_3 = 60)
	{
		string text = "";
		byte[] byte_ = C2Go(string_0 + "*" + int_2);
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_3 * 1000)
		{
			text = ParseData(CheckIP(byte_));
			if (text != "")
			{
				break;
			}
		}
		return text;
	}

	public static void D39C10A0(RichTextBox richTextBox_0, Label CF16489F, int E12031BC = 0)
	{
		try
		{
			string text = CF16489F.Text;
			List<string> list = new List<string>();
			CF16489F.Text = text.Replace(newValue: "(" + ((E12031BC != 0) ? richTextBox_0.Text.Split(new string[1] { "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).ToList() : richTextBox_0.Text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList()).Count + ")", oldValue: Regex.Match(text, "\\((.*?)\\)").Value);
		}
		catch
		{
		}
	}

	public static void smethod_54(Control D00F2739, int int_2)
	{
		try
		{
			string text = D00F2739.Text;
			D00F2739.Text = text.Replace(Regex.Match(text, "\\((.*?)\\)").Value, "(" + int_2 + ")");
		}
		catch
		{
		}
	}

	public static void smethod_55(RichTextBox richTextBox_0, Control B32DBC92, int int_2 = 0)
	{
		try
		{
			string text = B32DBC92.Text;
			List<string> list = richTextBox_0.Lines.ToList();
			B32DBC92.Text = text.Replace(newValue: "(" + ((int_2 != 0) ? richTextBox_0.Text.Split(new string[1] { "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).ToList() : richTextBox_0.Text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList()).Count + ")", oldValue: Regex.Match(text, "\\((.*?)\\)").Value);
		}
		catch
		{
		}
	}

	public static void smethod_56(A00DA00E a00DA00E_0, Exception exception_0, string string_0 = "")
	{
		try
		{
			if (!Directory.Exists("log"))
			{
				Directory.CreateDirectory("log");
			}
			if (!Directory.Exists("log\\html"))
			{
				Directory.CreateDirectory("log\\html");
			}
			if (!Directory.Exists("log\\images"))
			{
				Directory.CreateDirectory("log\\images");
			}
			Random random = new Random();
			string text = DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + random.Next(1000, 9999);
			if (a00DA00E_0 != null)
			{
				string contents = a00DA00E_0.method_5();
				a00DA00E_0.method_33("log\\images\\", text);
				File.WriteAllText("log\\html\\" + text + ".html", contents);
			}
			using StreamWriter streamWriter = new StreamWriter("log\\log.txt", append: true);
			streamWriter.WriteLine("-----------------------------------------------------------------------------");
			streamWriter.WriteLine("Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
			streamWriter.WriteLine("File: " + text);
			if (string_0 != "")
			{
				streamWriter.WriteLine("Error: " + string_0);
			}
			streamWriter.WriteLine();
			if (exception_0 != null)
			{
				streamWriter.WriteLine("Type: " + exception_0.GetType().FullName);
				streamWriter.WriteLine("Message: " + exception_0.Message);
				streamWriter.WriteLine("StackTrace: " + exception_0.StackTrace);
				exception_0 = exception_0.InnerException;
			}
		}
		catch
		{
		}
	}

	public static void smethod_57(Exception exception_0, string E6013705 = "")
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter("log\\log.txt", append: true);
			streamWriter.WriteLine("-----------------------------------------------------------------------------");
			streamWriter.WriteLine("Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
			if (E6013705 != "")
			{
				streamWriter.WriteLine("Error: " + E6013705);
			}
			streamWriter.WriteLine();
			if (exception_0 != null)
			{
				streamWriter.WriteLine("Type: " + exception_0.GetType().FullName);
				streamWriter.WriteLine("Message: " + exception_0.Message);
				streamWriter.WriteLine("StackTrace: " + exception_0.StackTrace);
				exception_0 = exception_0.InnerException;
			}
		}
		catch
		{
		}
	}

	public static string smethod_58(string string_0, string string_1, int B527C61C = 10)
	{
		Process process = new Process();
		process.StartInfo.FileName = string_0;
		process.StartInfo.Arguments = string_1;
		process.StartInfo.CreateNoWindow = true;
		process.StartInfo.UseShellExecute = false;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
		process.StartInfo.StandardErrorEncoding = Encoding.UTF8;
		StringBuilder stringBuilder_0 = new StringBuilder();
		process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.Data))
			{
				stringBuilder_0.Append(e.Data + "\n");
			}
		};
		process.Start();
		process.BeginOutputReadLine();
		if (B527C61C < 0)
		{
			process.WaitForExit();
		}
		else
		{
			process.WaitForExit(B527C61C * 1000);
		}
		process.Close();
		return stringBuilder_0.ToString();
	}

	public static bool smethod_59(string string_0)
	{
		bool flag = false;
		string text = smethod_58("rasdial.exe", "\"" + string_0 + "\"");
		if (text.Contains("Successfully connected to "))
		{
			flag = true;
		}
		else if (text.Contains("You are already connected to "))
		{
			for (int i = 0; i < 5; i++)
			{
				text = smethod_58("rasdial.exe", "\"" + string_0 + "\" /disconnect");
				if (!(text.Trim() == "Command completed successfully."))
				{
					smethod_47(2.0);
					continue;
				}
				flag = true;
				break;
			}
			smethod_47(2.0);
			if (flag)
			{
				for (int j = 0; j < 5; j++)
				{
					text = smethod_58("rasdial.exe", "\"" + string_0 + "\"");
					if (!text.Contains("Successfully connected to ") && !text.Contains("You are already connected to "))
					{
						smethod_47(2.0);
						continue;
					}
					flag = true;
					break;
				}
			}
			smethod_47(2.0);
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	public static bool smethod_60(int int_2, int CC9DF5BA, string FA9CBEB3, string B423A80E, int int_3, string string_0)
	{
		bool result = false;
		string text = "";
		try
		{
			switch (int_2)
			{
			case 0:
				return true;
			case 1:
			{
				string text2 = smethod_53();
				IntPtr intptr_ = EE99AB18.E62C6312(null, "HMA VPN");
				EE99AB18.ShowWindow(intptr_, 1);
				EE99AB18.F5068F01(intptr_);
				Thread.Sleep(1000);
				EE99AB18.C91B3D3B(EE99AB18.smethod_6(intptr_, "Chrome_RenderWidgetHostHWND", "Chrome Legacy Window"), 356, 286);
				Thread.Sleep(5000);
				string text3 = smethod_53();
				EE99AB18.C91B3D3B(EE99AB18.smethod_6(intptr_, "Chrome_RenderWidgetHostHWND", "Chrome Legacy Window"), 356, 286);
				int tickCount = Environment.TickCount;
				do
				{
					text = smethod_53();
				}
				while (Environment.TickCount - tickCount <= 20000 && (text == text2 || text == text3));
				if (text != text2)
				{
					result = true;
				}
				break;
			}
			case 2:
			{
				if (CC9DF5BA == 0)
				{
					result = smethod_59(FA9CBEB3);
					break;
				}
				int num = B68F0285(B423A80E);
				if (num == 0)
				{
					Thread.Sleep(2000);
					num = B68F0285(B423A80E);
				}
				result = num == 1;
				break;
			}
			}
		}
		catch (Exception exception_)
		{
			smethod_56(null, exception_, "Error ChangeIP");
		}
		return result;
	}

	public static int B68F0285(string string_0)
	{
		int result = -1;
		try
		{
			string value = Regex.Match(string_0, "(http://.*?)/").Groups[1].Value;
			if (value == "")
			{
				value = Regex.Match(string_0, "(https://.*?)/").Groups[1].Value;
			}
			GClass9 gClass = new GClass9("", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/89.0.4389.90 Safari/537.36");
			string input = gClass.method_0(value);
			string text = "";
			try
			{
				text = Regex.Matches(input, "csrf_token\" content=\"(.*?)\"")[1].Groups[1].Value;
			}
			catch
			{
				text = Regex.Match(gClass.method_0(value + "/api/webserver/token"), "<token>(.*?)</token>").Groups[1].Value;
			}
			input = gClass.method_0(value + "/api/dialup/mobile-dataswitch");
			string text2 = "";
			if (input.Contains("dataswitch>1"))
			{
				text2 = input.Replace("response", "request").Replace("dataswitch>1", "dataswitch>0");
			}
			else
			{
				if (!input.Contains("dataswitch>0"))
				{
					return -1;
				}
				text2 = input.Replace("response", "request").Replace("dataswitch>0", "dataswitch>1");
			}
			gClass.requestHTTP_0.SetDefaultHeaders(new string[2]
			{
				"__RequestVerificationToken: " + text,
				"content-type: text/xml"
			});
			string text3 = gClass.AAB44086(value + "/api/dialup/mobile-dataswitch", text2);
			if (text3.Contains("OK"))
			{
				input = gClass.method_0(value + "/api/dialup/mobile-dataswitch");
				if (input.Contains("dataswitch>1<"))
				{
					for (int i = 0; i < 10; i++)
					{
						string text4 = gClass.method_0(value + "/api/monitoring/traffic-statistics");
						if (!text4.Contains("<CurrentUpload>0"))
						{
							break;
						}
						Thread.Sleep(1000);
					}
				}
				return Convert.ToInt32(Regex.Match(input, "dataswitch>(.*?)<").Groups[1].Value);
			}
			result = -1;
		}
		catch
		{
		}
		return result;
	}

	public static DateTime smethod_61(string string_0, string CA9B3518 = "dd/MM/yyyy HH:mm:ss")
	{
		return DateTime.ParseExact(string_0, CA9B3518, CultureInfo.InvariantCulture);
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetTotp(byte[] B4B58035);

	public static string smethod_62(string string_0)
	{
		return ParseData(GetTotp(C2Go(string_0)));
	}

	public static DataTable DB244633(DataTable CF104286)
	{
		DataTable result = new DataTable();
		try
		{
			result = (from DataRow dataRow_0 in CF104286.Rows
				orderby E638E032.random_0.Next()
				select dataRow_0).CopyToDataTable();
		}
		catch
		{
		}
		return result;
	}

	public static bool E538A489(string string_0, string string_1)
	{
		try
		{
			smethod_28(string_1);
			string[] directories = Directory.GetDirectories(string_0, "*", SearchOption.AllDirectories);
			foreach (string text in directories)
			{
				Directory.CreateDirectory(text.Replace(string_0, string_1));
			}
			string[] files = Directory.GetFiles(string_0, "*.*", SearchOption.AllDirectories);
			foreach (string text2 in files)
			{
				File.Copy(text2, text2.Replace(string_0, string_1), overwrite: true);
			}
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool D1A8A6A0(string string_0, string F81C9F99)
	{
		try
		{
			Directory.Move(string_0, F81C9F99);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool DeleteFolder(string FB3E2321)
	{
		try
		{
			Directory.Delete(FB3E2321, recursive: true);
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static void DeleteFolder(string string_0, string C42C81AD)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(string_0);
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			foreach (DirectoryInfo directoryInfo2 in directories)
			{
				if (directoryInfo2.Name.StartsWith(C42C81AD))
				{
					DeleteFolder(string_0 + "\\" + directoryInfo2.Name);
				}
			}
		}
		catch
		{
		}
	}

	public static bool smethod_63(string string_0)
	{
		try
		{
			if (string_0.Trim().Length == 0)
			{
				return false;
			}
			string_0 = string_0.Replace("\"", "\\\"");
			string value = A6980434("IsVNName(\"" + string_0 + "\")");
			return Convert.ToBoolean(value);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool smethod_64(string string_0)
	{
		return new Regex("^[a-zA-Z .]+$").IsMatch(string_0) && !smethod_63(string_0);
	}

	public static string smethod_65(string A5332081)
	{
		Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
		string input = A5332081.Normalize(NormalizationForm.FormD);
		return regex.Replace(input, string.Empty).Replace('đ', 'd').Replace('Đ', 'D');
	}

	public static bool smethod_66(string AC116725)
	{
		try
		{
			File.Delete(AC116725);
			return true;
		}
		catch
		{
		}
		return false;
	}

	public static bool smethod_67(List<string> B11DD3B7)
	{
		try
		{
			for (int i = 0; i < B11DD3B7.Count; i++)
			{
				smethod_66(B11DD3B7[i]);
			}
			return true;
		}
		catch
		{
		}
		return false;
	}

	public static string smethod_68()
	{
		string result = "";
		string newValue = "chrome.exe";
		object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\App Paths\\<executableFileName>".Replace("<executableFileName>", newValue), "", null);
		if (value == null)
		{
			value = Registry.GetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\App Paths\\<executableFileName>".Replace("<executableFileName>", newValue), "", null);
			if (value != null)
			{
				result = value.ToString();
			}
		}
		else
		{
			result = value.ToString();
		}
		return result;
	}

	public static string C19BDDB9()
	{
		return FileVersionInfo.GetVersionInfo(smethod_68().ToString()).FileVersion;
	}

	internal static int F5939B1A(int int_2, int int_3)
	{
		if (int_2 > int_3)
		{
			return E638E032.random_0.Next(int_3, int_2 + 1);
		}
		return E638E032.random_0.Next(int_2, int_3 + 1);
	}

	public static Form E717C713(string string_0, params object[] AF9A5B35)
	{
		Type type = Type.GetType("maxcare." + string_0);
		if (type != null)
		{
			try
			{
				return (Form)Activator.CreateInstance(type, AF9A5B35);
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	public static IEnumerable<Control> smethod_69(Control control_0)
	{
		IEnumerable<Control> enumerable = control_0.Controls.Cast<Control>();
		return enumerable.SelectMany((Control control_0) => smethod_69(control_0)).Concat(enumerable);
	}

	internal static void smethod_70(string string_0, string string_1, bool B9AADAB8)
	{
		try
		{
			File.Copy(string_0, string_1, B9AADAB8);
		}
		catch
		{
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr ChangeMD5(byte[] D083E326);

	public static void EC99600B(string E6BC5F32)
	{
		ChangeMD5(C2Go(E6BC5F32));
	}

	public static string smethod_72(string string_0, List<string> list_0)
	{
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				if (string_0.Contains(list_0[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return "";
		}
		return list_0[num];
	}

	public static void DF896623(ref DataGridView dataGridView_0, int E8831788, int int_2, int int_3 = 1)
	{
		string text = "";
		for (int i = int_3; i < dataGridView_0.Columns.Count; i++)
		{
			text = GClass22.smethod_1(dataGridView_0, E8831788, i);
			GClass22.DA9B5C80(dataGridView_0, E8831788, i, GClass22.smethod_1(dataGridView_0, int_2, i));
			GClass22.DA9B5C80(dataGridView_0, int_2, i, text);
		}
	}

	internal static List<string> D32638B4(string AF3E8FA7)
	{
		if (Directory.Exists(AF3E8FA7))
		{
			return Directory.GetFiles(AF3E8FA7).ToList();
		}
		return new List<string>();
	}

	internal static void smethod_73(string string_0)
	{
		try
		{
			Process.Start("chrome.exe", string_0);
		}
		catch
		{
			Process.Start(string_0);
		}
	}

	public static bool CloneDatabase()
	{
		string text = E638E032.string_0 + "\\database\\db_maxcare.sqlite";
		string fileName = Path.GetFileName(text);
		string text2 = GClass21.smethod_0("configInteractGeneral").method_1("txtBackupDBPath", Environment.GetEnvironmentVariable("LocalAppData") + "\\database");
		smethod_28(text2);
		if (!Directory.Exists(text2))
		{
			text2 = Environment.GetEnvironmentVariable("LocalAppData") + "\\database";
			smethod_28(text2);
		}
		string destFile = text2 + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + fileName;
        File.Copy(text, destFile, true);
        if (File.Exists(destFile))
        {
            return true;
        }
        return false;
    }

	public static string smethod_75()
	{
		string string_ = DateTime.Now.ToString("yyMMdd") + smethod_45(4) + smethod_44(5);
		if (GClass21.smethod_0("configCheckpoint").method_4("typePass") == 0)
		{
			string_ = GClass21.smethod_0("configCheckpoint").method_1("txtPass");
		}
		return string_.smethod_1(1);
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateProfile(byte[] C43A57A8, byte[] byte_0);

	internal static string smethod_77(string string_0, string B180FC1B = "", string string_1 = "", string string_2 = "")
	{
		string fileName = Path.GetFileName(string_0);
		string_0 = Path.GetDirectoryName(string_0);
		GClass8 gClass = new GClass8();
		gClass.method_6("profileName", fileName);
		gClass.method_6("useragent", B180FC1B);
		gClass.method_6("startupPage", string_1);
		gClass.method_6("proxy", string_2);
		return ParseData(CreateProfile(C2Go(string_0), C2Go(gClass.method_10())));
	}

	public static bool smethod_80(string string_0)
	{
		return string_0.Length != Regex.Replace(string_0, "\\p{Cs}", "").Length;
	}

    internal static void DeleteTempFile()
    {
        DeleteFolder("C:\\Program Files", "chrome_BITS_");
        DeleteFolder("C:\\Program Files (x86)", "scoped_dir");
        DeleteFolder("C:\\Windows\\SystemTemp", "chrome_BITS_");
        DeleteFolder("C:\\Windows\\SystemTemp", "scoped_dir");
    }

    public static void FE0C0783(int int_2 = 3)
	{
		Process.Start(Application.ExecutablePath);
		smethod_47(int_2);
		Process.GetCurrentProcess().Kill();
	}

	public static void smethod_82(string D3BEFD37)
	{
		try
		{
			if (D3BEFD37.Trim() == "")
			{
				return;
			}
			Process[] processesByName = Process.GetProcessesByName("chrome");
			foreach (Process process in processesByName)
			{
				string queryString = "SELECT CommandLine FROM Win32_Process WHERE ProcessId = " + process.Id;
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(queryString);
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					try
					{
						ManagementObject managementObject = item as ManagementObject;
						if (managementObject != null && managementObject != null)
						{
							object obj = managementObject["CommandLine"];
							if (obj != null && obj.ToString().Contains(D3BEFD37))
							{
								process.Kill();
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RunCode2(byte[] byte_0);

	public static string A6980434(string string_0)
	{
		return ParseData(RunCode2(C2Go(string_0)));
	}

	public static string smethod_83(string string_0)
	{
		int num = 0;
		string text;
		while (true)
		{
			if (num < 3)
			{
				text = A6980434("FindIdFacebook('" + string_0 + "')");
				if (text != "")
				{
					break;
				}
				smethod_47(1.0);
				num++;
				continue;
			}
			return "";
		}
		return text;
	}

	public static bool smethod_84(string string_0)
	{
		return string_0.Contains("KGOvhWyM65Y.png") || string_0.Contains("CCnQRnuNDBB.png") || string_0.Contains("FpkwdkKVsK1.png") || string_0.Contains("grA_kEpJlYT.png") || string_0.Contains("46WQRa5uPUD.png") || string_0.Contains("/help/203305893040179") || string_0.Contains("/images/checkpoint/epsilon/comet/limbo-dark.png") || string_0.Contains("/images/checkpoint/epsilon/comet/limbo-light.png");
	}

	internal static bool smethod_85(string string_0)
	{
		return string_0.Contains("/x/checkpoint/828281030927956/stepper/") || string_0.Contains("BJIhXF-EEq9.png");
	}

	internal static void FE8B6798(string F9AA3426)
	{
		try
		{
			try
			{
				Process.Start("chrome.exe", F9AA3426);
			}
			catch
			{
				Process.Start(F9AA3426);
			}
		}
		catch (Exception)
		{
		}
	}

	public static bool smethod_86(string FCAB60BC, List<string> list_0)
	{
		int num = 0;
		while (true)
		{
			if (num < list_0.Count)
			{
				if (Regex.IsMatch(FCAB60BC, list_0[num]) || FCAB60BC.Contains(list_0[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr RandomString(byte[] byte_0, byte[] CB19BDB9);

	public static string smethod_87(int D429E20A, string string_0)
	{
		return ParseData(RandomString(C2Go(D429E20A.ToString()), C2Go(string_0)));
	}

	internal static string AF8E4724(string A8B6EF28, string string_0)
	{
		string text = "";
		for (int i = 0; i < 5; i++)
		{
			try
			{
				byte[] inArray = new D182BC38().A63FB236(string_0);
				text = Convert.ToBase64String(inArray);
				if (text != "")
				{
					return text;
				}
			}
			catch (Exception)
			{
				text = "";
			}
			smethod_47(1.0);
		}
		return text;
	}

    internal static void DeleteCacheProfile(string text2)
    {
        DeleteFolder(text2 + "\\Default\\Cache");
        DeleteFolder(text2 + "\\Default\\Code Cache");
        DeleteFolder(text2 + "\\OptimizationGuidePredictionModels");
        DeleteFolder(text2 + "\\Default\\optimization_guide_prediction_model_downloads");
        DeleteFolder(text2 + "\\SwReporter");
        DeleteFolder(text2 + "\\pnacl");
    }

	public static string A180121F(string DEA907A7, string string_0)
	{
		return Regex.Match(DEA907A7, string_0).Groups[1].Value;
	}
}
