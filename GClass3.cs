using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

public class GClass3
{
	internal string string_0 = "";

	internal string string_1 = "";

	internal string string_2 = "";

	internal List<A33C3A1C> B11F3D33;

	public GClass3(string CB94900A)
	{
		string_2 = CB94900A;
		B11F3D33 = new List<A33C3A1C>();
	}

	public string D0B33FB7()
	{
		return string_2;
	}

	public void method_0(A33C3A1C a33C3A1C_0)
	{
		string_0 = a33C3A1C_0.method_4();
		string_1 = a33C3A1C_0.method_5();
		B11F3D33.Add(a33C3A1C_0);
	}

	public List<A33C3A1C> method_1()
	{
		return B11F3D33;
	}

	public List<A33C3A1C> E895FE84()
	{
		List<A33C3A1C> list = new List<A33C3A1C>();
		for (int i = 0; i < B11F3D33.Count; i++)
		{
			A33C3A1C a33C3A1C = B11F3D33[i];
			if (a33C3A1C.CE1232BE && a33C3A1C.E4AD5C2B < a33C3A1C.int_1)
			{
				list.Add(a33C3A1C);
			}
		}
		return list;
	}

	public bool method_2()
	{
		bool result = false;
		try
		{
			_ = Environment.TickCount;
			string text = string_0.TrimEnd('/') + "/reset?proxy=" + string_1 + "&type=deep";
			D182BC38 d182BC = new D182BC38();
			string json = d182BC.DEA5CE91(text);
			JObject jObject = JObject.Parse(json);
			if (jObject.ContainsKey("msg") && (JObject.Parse(json)["msg"]!.ToString() == "command_sent" || JObject.Parse(json)["msg"]!.ToString() == "OK" || JObject.Parse(json)["msg"]!.ToString().ToLower() == "ok"))
			{
				result = true;
			}
			else if (jObject.ContainsKey("error_code") && JObject.Parse(json)["error_code"]!.ToString().ToLower() == "0")
			{
				result = true;
			}
		}
		catch
		{
		}
		foreach (A33C3A1C item in B11F3D33)
		{
			item.E4AD5C2B = 0;
		}
		return result;
	}

	public bool B5366AAB()
	{
		int num = 0;
		while (true)
		{
			if (num < B11F3D33.Count)
			{
				A33C3A1C a33C3A1C = B11F3D33[num];
				if (a33C3A1C.CE1232BE && (a33C3A1C.E4AD5C2B != a33C3A1C.int_1 || a33C3A1C.int_0 != 0))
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

	public static Dictionary<string, List<string>> smethod_0(string B12EA793)
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		try
		{
			B12EA793 = B12EA793.TrimEnd('/') + "/api/v1/dongles/all";
			string text = new D182BC38().DEA5CE91(B12EA793);
			text = "{data:" + text + "}";
			JObject jObject = JObject.Parse(text);
			foreach (JToken item2 in (IEnumerable<JToken>)(jObject["data"]!))
			{
				string key = item2["rootId"]!.ToString();
				string item = item2["httpPortV6"]!.ToString();
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, new List<string>());
				}
				dictionary[key].Add(item);
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public static GClass3 smethod_1(List<GClass3> D99E7081, string string_3)
	{
		GClass3 result = null;
		for (int i = 0; i < D99E7081.Count; i++)
		{
			if (D99E7081[i].D0B33FB7() == string_3)
			{
				result = D99E7081[i];
				break;
			}
		}
		return result;
	}
}
