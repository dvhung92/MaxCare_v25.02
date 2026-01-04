using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

internal class Class10 : FC35DF8E
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string EE3674A8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string EE2B51BD;

	internal object object_0 = new object();

	internal int E00DAC27 = 0;

	internal bool bool_0 = true;

	internal int int_0 = 0;

	internal int int_1 = 0;

	internal int E13A7A0D = 3;

	public string D22C1D29
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string A23F078B
	{
		[CompilerGenerated]
		get
		{
			return EE3674A8;
		}
		[CompilerGenerated]
		set
		{
			EE3674A8 = value;
		}
	}

	public string F13B7B1B
	{
		[CompilerGenerated]
		get
		{
			return EE2B51BD;
		}
		[CompilerGenerated]
		set
		{
			EE2B51BD = value;
		}
	}

	public Class10(string D8B28201, int int_2)
	{
		D22C1D29 = D8B28201;
		A23F078B = "";
		F13B7B1B = GClass21.smethod_0("configGeneral").method_1("ip_iTypeChangeIp");
		E13A7A0D = int_2;
		int_0 = 0;
		int_1 = 0;
		bool_0 = true;
	}

	public void method_0()
	{
		lock (object_0)
		{
			int_0--;
			if (int_0 == 0 && int_1 == E13A7A0D)
			{
				int_1 = 0;
			}
		}
	}

	public bool C7003FA6()
	{
		if (!C0231702())
		{
			return false;
		}
		A23F078B = "";
		try
		{
			string eE2B51BD = EE2B51BD;
			string text = eE2B51BD;
			switch (Class145.AE114F16(text))
			{
			case 418063755u:
				if (text == "15")
				{
					string string_ = new D182BC38().DEA5CE91("http://api.proxyfb.com/api/changeProxy.php?key=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						method_2(string_);
					}
				}
				break;
			case 350953279u:
				if (text == "19")
				{
					string string_ = new D182BC38().DEA5CE91("https://api.netproxy.io/api/rotateProxy/getNewProxy?apiKey=" + string_0 + "&country=all&type=all");
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						method_2(string_);
					}
				}
				break;
			case 334175660u:
				if (text == "18")
				{
					string string_ = new D182BC38().DEA5CE91("https://proxymxh.com/api/GetNew.php?api_key=" + string_0 + "&location=0");
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						method_2(string_);
					}
				}
				break;
			case 468396612u:
				if (text == "10")
				{
					string b6B6F = "{\"api_key\": \"" + string_0 + "\"}";
					string string_ = AD88CCA0("https://tmproxy.com/api/proxy/get-new-proxy", b6B6F);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					string value = Regex.Match(gClass.method_1("message"), "\\d+").Value;
					if (value == "" || int.Parse(value) == 0)
					{
						A23F078B = JObject.Parse(string_)["data"]!["https"]!.ToString();
					}
				}
				break;
			case 451618993u:
				if (text == "17")
				{
					string string_ = new D182BC38().DEA5CE91("https://api.kiotproxy.com/api/v1/proxies/new?key=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						method_2(string_);
					}
				}
				break;
			case 434841374u:
				if (text == "16")
				{
					string string_ = new D182BC38().DEA5CE91("https://wwproxy.com/api/client/proxy/available?key=" + string_0 + "&provinceId=-1");
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_1("message") == "success")
					{
						method_2(string_);
					}
				}
				break;
			case 839689206u:
				if (text == "7")
				{
					string string_ = new D182BC38().DEA5CE91("http://proxy.tinsoftsv.com/api/changeProxy.php?key=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						method_2(string_);
					}
				}
				break;
			case 501951850u:
				if (text == "12")
				{
					string string_ = smethod_0("http://proxy.shoplike.vn/Api/getNewProxy?access_token=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_1("status") == "success")
					{
						A23F078B = JObject.Parse(string_)["data"]!["proxy"]!.ToString();
					}
				}
				break;
			case 485174231u:
			{
				if (!(text == "11"))
				{
					break;
				}
				string string_;
				GClass8 gClass;
				while (true)
				{
					string_ = new MaxCareLibPro.RequestXNet().RequestGet("https://api.proxyv6.net/key/get-new-ip?api_key_rotating=" + string_0 + "&authIp=" + GClass6.smethod_53());
					gClass = new GClass8(string_, bool_0: true);
					if (!(gClass.method_1("message") == "GET_IP_TOO_FAST"))
					{
						break;
					}
					int num = Convert.ToInt32(JObject.Parse(string_)["data"]!["remainTime"]!.ToString());
					GClass6.smethod_47(num + 1);
				}
				if (gClass.method_1("message") == "SUCCESS")
				{
					A23F078B = JObject.Parse(string_)["data"]!["host"]!.ToString() + ":" + JObject.Parse(string_)["data"]!["port"]!.ToString();
				}
				break;
			}
			case 2381486463u:
				if (text == "20")
				{
					string string_ = new D182BC38().DEA5CE91("https://be.raiproxy.com/api/package/" + string_0 + "/reload");
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success") || gClass.method_5("status"))
					{
						method_2(string_);
					}
				}
				break;
			case 2364708844u:
				if (text == "21")
				{
					string string_ = new D182BC38().DEA5CE91("https://api.nortonproxy.com/get-new-proxy?api_key=" + string_0 + "&id_location=1");
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_4("code") == 0)
					{
						method_2(string_);
					}
				}
				break;
			case 2415041701u:
				if (text == "22")
				{
					string string_ = new D182BC38().method_0("https://fproxy.vn/api/items/get-new-proxy", "api_key=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("status"))
					{
						method_2(string_);
					}
				}
				break;
			case 2398264082u:
				if (text == "23")
				{
					string string_ = new D182BC38().DEA5CE91("https://betacaptcha.com/api/change_proxy?api_key=" + string_0);
					GClass8 gClass = new GClass8(string_, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = gClass.method_1("proxy");
					}
				}
				break;
			}
		}
		catch
		{
		}
		return !string.IsNullOrEmpty(EE3674A8);
	}

	public string method_1()
	{
		while (!method_2())
		{
		}
		return A23F078B;
	}

	public bool method_2(string FD3575BC = "")
	{
		A23F078B = "";
		try
		{
			string eE2B51BD = EE2B51BD;
			string text = eE2B51BD;
			switch (Class145.AE114F16(text))
			{
			case 350953279u:
				if (text == "19")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://api.netproxy.io/api/rotateProxy/getCurrentProxy?apiKey=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["proxy"]!.ToString();
					}
				}
				break;
			case 334175660u:
				if (text == "18")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://fproxy.me/api/GetCurrent.php?api_key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["proxy"]!.ToString();
					}
				}
				break;
			case 451618993u:
				if (text == "17")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://api.kiotproxy.com/api/v1/proxies/current?key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["http"]!.ToString();
					}
				}
				break;
			case 434841374u:
				if (text == "16")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://wwproxy.com/api/client/proxy/current?key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_1("message") == "success")
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["proxy"]!.ToString();
					}
				}
				break;
			case 418063755u:
				if (text == "15")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("http://api.proxyfb.com/api/getProxy.php?key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = gClass.method_1("proxy");
					}
				}
				break;
			case 839689206u:
				if (text == "7")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("http://proxy.tinsoftsv.com/api/getProxy.php?key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = gClass.method_1("proxy");
					}
				}
				break;
			case 501951850u:
				if (text == "12")
				{
					FD3575BC = smethod_0("http://proxy.shoplike.vn/Api/getCurrentProxy?access_token=" + string_0);
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_1("status") == "success")
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["proxy"]!.ToString();
					}
				}
				break;
			case 468396612u:
				if (text == "10")
				{
					string b6B6F = "{\"api_key\": \"" + string_0 + "\"}";
					FD3575BC = AD88CCA0("https://tmproxy.com/api/proxy/get-current-proxy", b6B6F);
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_1("code") == "0")
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["https"]!.ToString();
					}
				}
				break;
			case 2415041701u:
				if (text == "22")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().method_0("https://fproxy.vn/api/items/get-current-proxy", "api_key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("status") || gClass.method_4("code") == 0)
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["http"]!.ToString();
					}
				}
				break;
			case 2381486463u:
				if (text == "20")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://be.raiproxy.com/api/package/" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_5("success"))
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["proxy"]!.ToString();
					}
					else if (gClass.method_5("status"))
					{
						A23F078B = JObject.Parse(FD3575BC)["result"]!["http"]!.ToString();
					}
				}
				break;
			case 2364708844u:
				if (text == "21")
				{
					if (FD3575BC == "")
					{
						FD3575BC = new D182BC38().DEA5CE91("https://api.nortonproxy.com/get-current-proxy?api_key=" + string_0);
					}
					GClass8 gClass = new GClass8(FD3575BC, bool_0: true);
					if (gClass.method_4("code") == 0)
					{
						A23F078B = JObject.Parse(FD3575BC)["data"]!["https"]!.ToString();
					}
				}
				break;
			}
		}
		catch (Exception)
		{
		}
		return !string.IsNullOrEmpty(EE3674A8);
	}

	private bool C0231702(int int_2 = 10)
	{
		try
		{
			DateTime dateTime = new DateTime(2001, 1, 1);
			long ticks = DateTime.Now.Ticks - dateTime.Ticks;
			int num = (int)new TimeSpan(ticks).TotalSeconds;
			if (num - E00DAC27 >= int_2)
			{
				E00DAC27 = num;
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string smethod_0(string string_1)
	{
		string text = "";
		try
		{
			new HttpClient();
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			Task<string> task = Task.Run(() => RequestHelper.GetURI(new Uri(string_1)));
			task.Wait();
			return task.Result;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Request get");
			return "";
		}
	}

	private static string AD88CCA0(string string_1, string B6B6F901)
	{
		string text = "";
		try
		{
			new HttpClient();
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			HttpContent FD1CB808 = new StringContent(B6B6F901, Encoding.UTF8, "application/json");
			Task<string> task = Task.Run(() => RequestHelper.PostURI(new Uri(string_1), FD1CB808));
			task.Wait();
			return task.Result;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Request Post");
			return "";
		}
	}
}
