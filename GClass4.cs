using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class GClass4 : FC35DF8E
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int A8B006A1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string B90CAB9D;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int int_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string E226BF3D;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int E53A072B;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int DB027CBC;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal int int_1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_2;

	internal object F61C6B16 = new object();

	internal object object_0 = new object();

	internal int int_2 = 0;

	internal int int_3 = 0;

	internal int ACA6AB9C = 0;

	internal int int_4 = 3;

	internal bool C9303A2D = true;

	public int C0A17C22
	{
		[CompilerGenerated]
		get
		{
			return A8B006A1;
		}
		[CompilerGenerated]
		set
		{
			A8B006A1 = value;
		}
	}

	public string CE1D8D96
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

	public string String_0
	{
		[CompilerGenerated]
		get
		{
			return B90CAB9D;
		}
		[CompilerGenerated]
		set
		{
			B90CAB9D = value;
		}
	}

	public int Int32_0
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public string C6918BAF
	{
		[CompilerGenerated]
		get
		{
			return E226BF3D;
		}
		[CompilerGenerated]
		set
		{
			E226BF3D = value;
		}
	}

	public int Int32_1
	{
		[CompilerGenerated]
		get
		{
			return E53A072B;
		}
		[CompilerGenerated]
		set
		{
			E53A072B = value;
		}
	}

	public int Int32_2
	{
		[CompilerGenerated]
		get
		{
			return DB027CBC;
		}
		[CompilerGenerated]
		set
		{
			DB027CBC = value;
		}
	}

	public int Int32_3
	{
		[CompilerGenerated]
		get
		{
			return int_1;
		}
		[CompilerGenerated]
		set
		{
			int_1 = value;
		}
	}

	public string String_1
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public string String_2
	{
		[CompilerGenerated]
		get
		{
			return string_2;
		}
		[CompilerGenerated]
		set
		{
			string_2 = value;
		}
	}

	public GClass4(int E49EEB8C, string B836B887, int int_5, int int_6)
	{
		C0A17C22 = E49EEB8C;
		CE1D8D96 = B836B887;
		String_0 = "";
		C6918BAF = "";
		Int32_2 = 0;
		Int32_3 = 0;
		Int32_0 = int_5;
		int_4 = int_6;
		int_2 = 0;
		int_3 = 0;
		ACA6AB9C = 0;
		String_1 = "";
		String_2 = "";
	}

	public static bool AC92EA82(int CA020420, string C900BDA0)
	{
		string text = "";
		text = ((CA020420 != 0) ? smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy_v4/get-status?api_key=" + C900BDA0) : smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy/get-status?api_key=" + C900BDA0));
		if (text != "")
		{
			try
			{
				JObject jObject = JObject.Parse(text);
				if (jObject["code"]!.ToString() == "1")
				{
					return true;
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public string method_0()
	{
		lock (F61C6B16)
		{
			if (int_3 == 0)
			{
				if (ACA6AB9C > 0 && ACA6AB9C < int_4)
				{
					if (method_1() < 30 && method_3() != 1)
					{
						return "0";
					}
				}
				else if (method_3() != 1)
				{
					return "0";
				}
			}
			else
			{
				if (ACA6AB9C >= int_4)
				{
					return "2";
				}
				if (method_1() < 30 && method_3() != 1)
				{
					return "0";
				}
			}
			ACA6AB9C++;
			int_3++;
			return "1";
		}
	}

	public int method_1()
	{
		F41220AA();
		return Int32_1;
	}

	public void method_2()
	{
		lock (object_0)
		{
			int_3--;
			if (int_3 == 0 && ACA6AB9C == int_4)
			{
				C9303A2D = true;
				ACA6AB9C = 0;
			}
		}
	}

	public int method_3()
	{
		String_0 = "";
		C6918BAF = "";
		Int32_2 = 0;
		string text = "";
		text = ((C0A17C22 != 0) ? smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy_v4/get-new-proxy?api_key=" + CE1D8D96) : smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy/get-new-proxy?api_key=" + CE1D8D96));
		if (text != "")
		{
			if (text.Contains("api expired"))
			{
				return -1;
			}
			if (text.Contains("api wrong") || text.Contains("error"))
			{
				return -2;
			}
			try
			{
				JObject jObject = JObject.Parse(text);
				string value = Regex.Match(jObject["data"]!["next_request"]!.ToString(), "\\d+").Value;
				Int32_3 = ((!(value == "")) ? int.Parse(value) : 0);
				if (jObject["code"]!.ToString() == "2")
				{
					String_1 = jObject["data"]!["ip_allow"]!.ToString();
					String_2 = jObject["data"]!["your_ip"]!.ToString();
					if (C0A17C22 == 0)
					{
						String_0 = jObject["data"]!["http_proxy"]!.ToString();
						string[] array = String_0.Split(':');
						C6918BAF = array[0];
						Int32_2 = int.Parse(array[1]);
						return 1;
					}
					if (C0A17C22 == 1)
					{
						if (Int32_0 == 0)
						{
							String_0 = jObject["data"]!["http_proxy_ipv4"]!.ToString();
							string[] array2 = String_0.Split(':');
							C6918BAF = array2[0];
							Int32_2 = int.Parse(array2[1]);
						}
						else if (Int32_0 == 1)
						{
							String_0 = jObject["data"]!["http_proxy_ipv6"]!.ToString();
							string[] array3 = String_0.Split(':');
							C6918BAF = array3[0];
							Int32_2 = int.Parse(array3[1]);
						}
						else if (Int32_0 == 2)
						{
							String_0 = jObject["data"]!["sock_proxy_ipv4"]!.ToString();
							string[] array4 = String_0.Split(':');
							C6918BAF = array4[0];
							Int32_2 = int.Parse(array4[1]);
						}
						else
						{
							String_0 = jObject["data"]!["sock_proxy_ipv6"]!.ToString();
							string[] array5 = String_0.Split(':');
							C6918BAF = array5[0];
							Int32_2 = int.Parse(array5[1]);
						}
						return 1;
					}
				}
				return 0;
			}
			catch
			{
			}
		}
		Int32_3 = 0;
		return 0;
	}

	public bool F41220AA()
	{
		Int32_3 = 0;
		String_0 = "";
		C6918BAF = "";
		Int32_2 = 0;
		Int32_1 = 0;
		string text = "";
		text = ((C0A17C22 != 0) ? smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy_v4/get-current-proxy?api_key=" + CE1D8D96) : smethod_0("http://dash.minproxy.vn/api/rotating/v1/proxy/get-current-proxy?api_key=" + CE1D8D96));
		if (text != "")
		{
			try
			{
				JObject jObject = JObject.Parse(text);
				if (jObject["code"]!.ToString() == "1")
				{
					Int32_3 = Convert.ToInt32(jObject["data"]!["next_request"]!.ToString());
					Int32_1 = Convert.ToInt32(jObject["data"]!["timeout"]!.ToString());
					String_1 = jObject["data"]!["ip_allow"]!.ToString();
					String_2 = jObject["data"]!["your_ip"]!.ToString();
					if (C0A17C22 == 0)
					{
						String_0 = jObject["data"]!["http_proxy"]!.ToString();
						string[] array = String_0.Split(':');
						C6918BAF = array[0];
						Int32_2 = int.Parse(array[1]);
						return true;
					}
					if (C0A17C22 == 1)
					{
						if (Int32_0 == 0)
						{
							String_0 = jObject["data"]!["http_proxy_ipv4"]!.ToString();
							string[] array2 = String_0.Split(':');
							C6918BAF = array2[0];
							Int32_2 = int.Parse(array2[1]);
						}
						else if (Int32_0 == 1)
						{
							String_0 = jObject["data"]!["http_proxy_ipv6"]!.ToString();
							string[] array3 = String_0.Split(':');
							C6918BAF = array3[0];
							Int32_2 = int.Parse(array3[1]);
						}
						else if (Int32_0 == 2)
						{
							String_0 = jObject["data"]!["sock_proxy_ipv4"]!.ToString();
							string[] array4 = String_0.Split(':');
							C6918BAF = array4[0];
							Int32_2 = int.Parse(array4[1]);
						}
						else
						{
							String_0 = jObject["data"]!["sock_proxy_ipv6"]!.ToString();
							string[] array5 = String_0.Split(':');
							C6918BAF = array5[0];
							Int32_2 = int.Parse(array5[1]);
						}
						return true;
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	public string method_4()
	{
		while (!F41220AA())
		{
		}
		return String_0;
	}

	public static string smethod_0(string D182CAB0)
	{
		string text = "";
		try
		{
			new HttpClient();
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			Task<string> task = Task.Run(() => RequestHelper.GetURI(new Uri(D182CAB0)));
			task.Wait();
			return task.Result;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Request get");
			return "";
		}
	}
}
