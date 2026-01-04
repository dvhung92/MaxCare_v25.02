using System;
using System.Threading;
using Newtonsoft.Json.Linq;

public class A33C3A1C : FC35DF8E
{
	internal int B4325E8E;

	internal string string_0;

	internal string string_1;

	internal string B6A99B0E = "";

	internal bool CE1232BE = true;

	internal int int_0 = 0;

	internal int E4AD5C2B = 0;

	internal int int_1 = 3;

	internal string F60B0C87 = "";

	public A33C3A1C(string FC00EF8F, string string_2, int int_2, int int_3, string string_3)
	{
		string_0 = FC00EF8F;
		string_1 = string_2;
		int_1 = int_3;
		B6A99B0E = "";
		B4325E8E = int_2;
		C99010A2(string_3);
	}

	private void D5984094(string DFB6A092)
	{
	}

	public bool method_0()
	{
		bool result = false;
		try
		{
			_ = Environment.TickCount;
			string_0 = string_0.TrimEnd('/');
			string text = string_0 + "/reset?proxy=" + string_1;
			D182BC38 d182BC = new D182BC38();
			string text2 = d182BC.DEA5CE91(text);
			D5984094(text + ": " + text2);
			JObject jObject = JObject.Parse(text2);
			if (jObject.ContainsKey("msg") && (JObject.Parse(text2)["msg"]!.ToString() == "command_sent" || JObject.Parse(text2)["msg"]!.ToString() == "OK" || JObject.Parse(text2)["msg"]!.ToString().ToLower() == "ok"))
			{
				result = true;
				return result;
			}
			if (jObject.ContainsKey("error_code") && JObject.Parse(text2)["error_code"]!.ToString().ToLower() == "0")
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public bool DEAA699C()
	{
		bool result = false;
		try
		{
			_ = Environment.TickCount;
			string_0 = string_0.TrimEnd('/');
			string text = string_0 + "/reset?proxy=" + string_1;
			D182BC38 d182BC = new D182BC38();
			string text2 = d182BC.DEA5CE91(text);
			D5984094(text + ": " + text2);
			JObject jObject = JObject.Parse(text2);
			bool flag = false;
			if (jObject.ContainsKey("msg") && (JObject.Parse(text2)["msg"]!.ToString() == "command_sent" || JObject.Parse(text2)["msg"]!.ToString() == "OK" || JObject.Parse(text2)["msg"]!.ToString().ToLower() == "ok"))
			{
				flag = true;
			}
			else if (jObject.ContainsKey("error_code") && JObject.Parse(text2)["error_code"]!.ToString().ToLower() == "0")
			{
				flag = true;
			}
			if (flag)
			{
				return method_2();
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public void method_1(int B8061A9B = 1)
	{
		int_0--;
		if (B8061A9B == 0 && int_0 == 0 && E4AD5C2B == int_1)
		{
			E4AD5C2B = 0;
		}
	}

	public bool method_2(int int_2 = -1)
	{
		if (int_2 == -1)
		{
			int_2 = GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIPObcProxy", 5) * 60;
		}
		int tickCount = Environment.TickCount;
		bool flag = false;
		try
		{
			string_0 = string_0.TrimEnd('/');
			string text = string_0 + "/status?proxy=" + string_1;
			D182BC38 d182BC = new D182BC38();
			string text2 = "";
			do
			{
				text2 = d182BC.DEA5CE91(text);
				D5984094(text + ": " + text2);
				try
				{
					if (!text2.Contains("public_ip_v6") && !text2.Contains("public_ip"))
					{
						flag = Convert.ToBoolean(JObject.Parse(text2)["status"]!.ToString());
					}
					else
					{
						string text3 = string_1.Split(':')[1];
						if (text3.StartsWith("4") || text3.StartsWith("5"))
						{
							flag = JObject.Parse(text2)["public_ip"]!.ToString() != "" && JObject.Parse(text2)["public_ip"]!.ToString() != "CONNECT_INTERNET_ERROR";
						}
						else if (text3.StartsWith("6") || text3.StartsWith("7"))
						{
							flag = JObject.Parse(text2)["public_ip_v6"]!.ToString() != "" && JObject.Parse(text2)["public_ip_v6"]!.ToString() != "CONNECT_INTERNET_ERROR";
						}
					}
				}
				catch
				{
					flag = JObject.Parse(text2)["error_code"]!.ToString() == "0";
				}
				Thread.Sleep(1000);
				if (flag)
				{
					return flag;
				}
			}
			while (Environment.TickCount - tickCount < int_2 * 1000);
			return flag;
		}
		catch
		{
			return flag;
		}
	}

	public string method_3()
	{
		return F60B0C87;
	}

	public void C99010A2(string E59F572C)
	{
		F60B0C87 = E59F572C;
	}

	public string method_4()
	{
		return string_0;
	}

	public string method_5()
	{
		return string_1.Split(':')[1];
	}
}
