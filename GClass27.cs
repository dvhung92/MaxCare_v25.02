using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

public class GClass27
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_0;

	public string String_0
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		private set
		{
			string_0 = value;
		}
	}

	public GClass27(string B50C57BD)
	{
		String_0 = B50C57BD;
	}

	public bool method_0(int F20918B1, string string_1, out string string_2)
	{
		string text = "";
		string text2 = "";
		text2 = ((F20918B1 != 0) ? "api.captcha.guru" : "2captcha.com");
		using (WebClient webClient = new WebClient())
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["method"] = "base64";
			nameValueCollection["key"] = String_0;
			nameValueCollection["body"] = string_1;
			byte[] bytes = webClient.UploadValues("http://" + text2 + "/in.php", nameValueCollection);
			text = Encoding.Default.GetString(bytes);
		}
		Thread.Sleep(TimeSpan.FromSeconds(5.0));
		if (text.Substring(0, 3) == "OK|")
		{
			string text3 = text.Remove(0, 3);
			for (int i = 0; i < 24; i++)
			{
				WebRequest webRequest = WebRequest.Create("http://" + text2 + "/res.php?key=" + String_0 + "&action=get&id=" + text3);
				using (WebResponse webResponse = webRequest.GetResponse())
				{
					using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
					string text4 = streamReader.ReadToEnd();
					if (text4.Length < 3)
					{
						string_2 = text4;
						return false;
					}
					if (text4.Substring(0, 3) == "OK|")
					{
						string_2 = text4.Remove(0, 3);
						return true;
					}
					if (text4 != "CAPCHA_NOT_READY")
					{
						string_2 = text4;
						return false;
					}
				}
				Thread.Sleep(5000);
			}
			string_2 = "Timeout";
			return false;
		}
		string_2 = text;
		return false;
	}

	public static string smethod_0(int int_0, string EAB201B5, string A0032E00)
	{
		string string_ = "";
		GClass27 gClass = new GClass27(EAB201B5);
		bool flag = gClass.method_0(int_0, A0032E00, out string_);
		while (!flag)
		{
			flag = gClass.method_0(int_0, A0032E00, out string_);
			Thread.Sleep(TimeSpan.FromSeconds(2.0));
		}
		return string_;
	}

	public static string smethod_1(string string_1, string D13E9D20, int FDA88295, string string_2 = "", string string_3 = "")
	{
		string F8AA4BB = "";
		GClass27 gClass = new GClass27(string_1);
		gClass.method_1(D13E9D20, FDA88295, out F8AA4BB, string_2, string_3);
		return F8AA4BB;
	}

	private bool method_1(string string_1, int BF2929BB, out string F8AA4BB1, string string_2 = "", string string_3 = "")
	{
		string text = "";
		using (WebClient webClient = new WebClient())
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["method"] = "base64";
			nameValueCollection["key"] = String_0;
			nameValueCollection["body"] = string_1;
			nameValueCollection["type"] = BF2929BB.ToString();
			nameValueCollection["code"] = string_2;
			nameValueCollection["hash"] = string_3;
			byte[] bytes = webClient.UploadValues("http://captchafb.xyz/in.php", nameValueCollection);
			text = Encoding.Default.GetString(bytes);
		}
		Thread.Sleep(TimeSpan.FromSeconds(1.0));
		if (text.Substring(0, 3) == "OK|")
		{
			string text2 = text.Remove(0, 3);
			for (int i = 0; i < 24; i++)
			{
				WebRequest webRequest = WebRequest.Create("http://captchafb.xyz/res.php?id=" + text2);
				using (WebResponse webResponse = webRequest.GetResponse())
				{
					using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
					string text3 = streamReader.ReadToEnd();
					if (text3.Length < 3)
					{
						F8AA4BB1 = text3;
						return false;
					}
					if (text3.Substring(0, 3) == "OK|")
					{
						F8AA4BB1 = text3.Remove(0, 3);
						return true;
					}
					if (text3 != "CAPCHA_NOT_READY")
					{
						F8AA4BB1 = text3;
						return false;
					}
				}
				Thread.Sleep(2000);
			}
			F8AA4BB1 = "Timeout";
			return false;
		}
		F8AA4BB1 = text;
		return false;
	}

	public bool AA3BBD9F(int int_0, string string_1, string FFB2B3AD, out string string_2, string string_3 = "")
	{
		string text = "";
		switch (int_0)
		{
		case 0:
			text = "2captcha.com";
			break;
		case 1:
			text = "api.captcha.guru";
			break;
		case 3:
			text = string_3.Split('*')[0];
			String_0 = string_3.Split('*')[1];
			break;
		}
		string requestUriString = "http://" + text + "/in.php?key=" + String_0 + "&method=userrecaptcha&googlekey=" + string_1 + "&pageurl=" + FFB2B3AD;
		try
		{
			WebRequest webRequest = WebRequest.Create(requestUriString);
			using WebResponse webResponse = webRequest.GetResponse();
			using StreamReader streamReader = new StreamReader(webResponse.GetResponseStream());
			string text2 = streamReader.ReadToEnd();
			if (text2.Length < 3)
			{
				string_2 = text2;
				return false;
			}
			if (text2.Substring(0, 3) == "OK|")
			{
				string text3 = text2.Remove(0, 3);
				for (int i = 0; i < 24; i++)
				{
					WebRequest webRequest2 = WebRequest.Create("http://" + text + "/res.php?key=" + String_0 + "&action=get&id=" + text3);
					using (WebResponse webResponse2 = webRequest2.GetResponse())
					{
						using StreamReader streamReader2 = new StreamReader(webResponse2.GetResponseStream());
						string text4 = streamReader2.ReadToEnd();
						if (text4.Length < 3)
						{
							string_2 = text4;
							return false;
						}
						if (text4.Substring(0, 3) == "OK|")
						{
							string_2 = text4.Remove(0, 3);
							return true;
						}
						if (text4 != "CAPCHA_NOT_READY")
						{
							string_2 = text4;
							return false;
						}
					}
					Thread.Sleep(5000);
				}
				string_2 = "Timeout";
				return false;
			}
			string_2 = text2;
			return false;
		}
		catch
		{
		}
		string_2 = "Unknown error";
		return false;
	}

	public static string smethod_2(int int_0, string D4B62E14, string string_1, string B088AA1D)
	{
		string string_2 = "";
		GClass27 gClass = null;
		gClass = ((!D4B62E14.Contains("*")) ? new GClass27(D4B62E14) : new GClass27(D4B62E14.Split('*')[1]));
		bool flag = gClass.AA3BBD9F(int_0, string_1, B088AA1D, out string_2, D4B62E14);
		while (!flag)
		{
			flag = gClass.AA3BBD9F(int_0, string_1, B088AA1D, out string_2, D4B62E14);
			Thread.Sleep(TimeSpan.FromSeconds(2.0));
		}
		return string_2;
	}
}
