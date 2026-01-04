using System;
using System.Threading;
using Newtonsoft.Json.Linq;

internal class Class11 : FC35DF8E
{
	internal int int_0;

	internal string string_0;

	internal string FB023FBE;

	internal string C5943F3B = "";

	internal bool bool_0 = true;

	internal int C8BD3183 = 0;

	internal int D99C1A3B = 0;

	internal int int_1 = 3;

	public Class11(string string_1, string string_2, int int_2, int int_3)
	{
		string_0 = string_1;
		FB023FBE = string_2;
		int_1 = int_3;
		C5943F3B = "";
		int_0 = int_2;
	}

	private void D23A1882(string string_1)
	{
	}

	public int method_0()
	{
		bool flag = false;
		try
		{
			_ = Environment.TickCount;
			string_0 = string_0.TrimEnd('/');
			string text = string_0 + "/reset?proxy=" + FB023FBE.Split(':')[0] + ":" + FB023FBE.Split(':')[1];
			D182BC38 d182BC = new D182BC38();
			string text2 = d182BC.DEA5CE91(text);
			if (text2.Contains("reset_too_much"))
			{
				Thread.Sleep(5000);
				return 2;
			}
			JObject jObject = JObject.Parse(text2);
			if (jObject.ContainsKey("msg") && (JObject.Parse(text2)["msg"]!.ToString() == "command_sent" || JObject.Parse(text2)["msg"]!.ToString() == "OK" || JObject.Parse(text2)["msg"]!.ToString().ToLower() == "ok"))
			{
				flag = true;
			}
			else if (jObject.ContainsKey("error_code") && JObject.Parse(text2)["error_code"]!.ToString().ToLower() == "0")
			{
				flag = true;
			}
			else
			{
				D23A1882(text + ": " + text2);
			}
		}
		catch (Exception)
		{
		}
		return flag ? 1 : 0;
	}

	public int method_1()
	{
		try
		{
			int num = 0;
			for (int i = 0; i < 5; i++)
			{
				num = method_0();
				if (num == 1)
				{
					GClass6.smethod_47(3.0);
					num = (method_2() ? 1 : 0);
				}
				if (num == 1)
				{
					break;
				}
			}
			return num;
		}
		catch
		{
		}
		return 0;
	}

	public bool method_2(int FAAB97AF = -1)
	{
		if (FAAB97AF == -1)
		{
			FAAB97AF = GClass21.smethod_0("configGeneral").method_4("nudDelayResetXProxy", 5) * 60;
		}
		int tickCount = Environment.TickCount;
		bool flag = false;
		try
		{
			string_0 = string_0.TrimEnd('/');
			string text = string_0 + "/status?proxy=" + FB023FBE.Split(':')[0] + ":" + FB023FBE.Split(':')[1];
			D182BC38 d182BC = new D182BC38();
			string text2 = "";
			do
			{
				text2 = d182BC.DEA5CE91(text);
				try
				{
					if (!text2.Contains("public_ip_v6") && !text2.Contains("public_ip"))
					{
						if (flag = Convert.ToBoolean(JObject.Parse(text2)["status"]!.ToString()))
						{
							flag = JObject.Parse(text2)["msg"]!.ToString() == "MODEM_READY";
						}
					}
					else
					{
						string text3 = FB023FBE.Split(':')[1];
						flag = ((text3.StartsWith("4") || text3.StartsWith("5")) ? (JObject.Parse(text2)["public_ip"]!.ToString() != "" && JObject.Parse(text2)["public_ip"]!.ToString() != "CONNECT_INTERNET_ERROR") : ((!text3.StartsWith("6") && !text3.StartsWith("7")) ? Convert.ToBoolean(JObject.Parse(text2)["status"]!.ToString()) : (JObject.Parse(text2)["public_ip_v6"]!.ToString() != "" && JObject.Parse(text2)["public_ip_v6"]!.ToString() != "CONNECT_INTERNET_ERROR")));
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
			while (Environment.TickCount - tickCount < FAAB97AF * 1000);
			return flag;
		}
		catch (Exception)
		{
			return flag;
		}
	}

	public void method_3()
	{
		C8BD3183--;
		if (GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 0 && C8BD3183 == 0 && D99C1A3B == int_1)
		{
			D99C1A3B = 0;
		}
	}
}
