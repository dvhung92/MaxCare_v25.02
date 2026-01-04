using System;
using Newtonsoft.Json.Linq;

public class GClass0
{
	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int CC029621;

	internal string AC2FAF8F;

	internal string A18E1925;

	public GClass0(string BA00412A = "", string string_3 = "", string D02E3E85 = "", int int_0 = 0)
	{
		string_0 = BA00412A;
		string_1 = string_3;
		string_2 = D02E3E85;
		CC029621 = int_0;
	}

	public void method_0(string F5B73028)
	{
		string_1 = F5B73028;
	}

	public string method_1(string AE88B8A0)
	{
		for (int i = 0; i < 5; i++)
		{
			if (E638E032.smethod_3())
			{
				break;
			}
			string json = GClass6.AE9F4C20(string_0, string_1, string_2, CC029621, AE88B8A0);
			JObject jObject = JObject.Parse(json);
			if (!Convert.ToBoolean(jObject["success"]))
			{
				string text = jObject["error"]!.ToString();
				if (!text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					if (text.Contains(".facebook.com/dialog/unsupported_browser/"))
					{
						AC2FAF8F = "https://www.facebook.com";
					}
					break;
				}
				continue;
			}
			AC2FAF8F = jObject["url"]!.ToString();
			string_0 = jObject["cookie"]!.ToString();
			A18E1925 = jObject["response"]!.ToString();
			return A18E1925;
		}
		return "";
	}

	public string FD34810C(string string_3, string string_4 = "")
	{
		for (int i = 0; i < 5; i++)
		{
			if (E638E032.smethod_3())
			{
				break;
			}
			string json = GClass6.EF388326(string_0, string_1, string_2, CC029621, string_3, string_4);
			JObject jObject = JObject.Parse(json);
			if (!Convert.ToBoolean(jObject["success"]))
			{
				string text = jObject["error"]!.ToString();
				if (!(string_3 == "https://www.facebook.com/api/graphql/") || !text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					break;
				}
				continue;
			}
			AC2FAF8F = jObject["url"]!.ToString();
			string_0 = jObject["cookie"]!.ToString();
			A18E1925 = jObject["response"]!.ToString();
			return A18E1925;
		}
		return "";
	}
}
