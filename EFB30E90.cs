using System;
using Newtonsoft.Json.Linq;

public class EFB30E90
{
	public static string smethod_0(string C2394097, string string_0)
	{
		string text = "https://omocaptcha.com";
		try
		{
			string text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiZGF0YSI6IHsKCQkidHlwZV9qb2JfaWQiOiAiMzAiLAoJCSJpbWFnZV9iYXNlNjQiOiAie2ltYWdlQmFzZTY0fSIKCX0KfQ==");
			text2 = text2.Replace("{apiKey}", C2394097);
			text2 = text2.Replace("{imageBase64}", string_0);
			string text3 = new D182BC38().method_0(text + "/api/createJob", text2, "application/json").ToString();
			string newValue = JObject.Parse(text3)["job_id"]!.ToString();
			text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiam9iX2lkIjoge2pvYl9pZH0KfQ==");
			text2 = text2.Replace("{apiKey}", C2394097);
			text2 = text2.Replace("{job_id}", newValue);
			int tickCount = Environment.TickCount;
			do
			{
				try
				{
					text3 = new D182BC38().method_0(text + "/api/getJobResult", text2, "application/json");
				}
				catch (Exception)
				{
					continue;
				}
				string text4 = JObject.Parse(text3)["status"]!.ToString();
				if (!(text4 == "fail") && !(text4 == "timeout"))
				{
					if (text4 == "success")
					{
						break;
					}
					GClass6.smethod_47(1.0);
					continue;
				}
				return "";
			}
			while (Environment.TickCount - tickCount < 300000);
			if (!text3.Contains("result"))
			{
				return "";
			}
			return JObject.Parse(text3)["result"]!.ToString();
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string smethod_1(string ECB97133, string string_0, int int_0 = 0)
	{
		string text = "https://omocaptcha.com";
		if (int_0 == 1)
		{
			text = "https://mincaptcha.com";
		}
		try
		{
			string text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiZGF0YSI6IHsKCQkidHlwZV9qb2JfaWQiOiAiNDEiLAoJCSJpbnB1dCI6ICJ7aW5wdXR9IgoJfQp9");
			text2 = text2.Replace("{apiKey}", ECB97133);
			text2 = text2.Replace("{input}", string_0);
			string text3 = "";
			string text4 = "";
			int tickCount = Environment.TickCount;
			do
			{
				try
				{
					text3 = new D182BC38().method_0(text + "/api/createJob", text2, "application/json");
					text4 = JObject.Parse(text3)["job_id"]!.ToString();
					if (text4 != "")
					{
						break;
					}
				}
				catch
				{
				}
				GClass6.smethod_47(3.0);
			}
			while (Environment.TickCount - tickCount < 300000);
			if (text4 == "")
			{
				return "";
			}
			text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiam9iX2lkIjoge2pvYl9pZH0KfQ==");
			text2 = text2.Replace("{apiKey}", ECB97133);
			text2 = text2.Replace("{job_id}", text4);
			do
			{
				text3 = new D182BC38().method_0(text + "/api/getJobResult", text2, "application/json");
				string text5 = JObject.Parse(text3)["status"]!.ToString();
				if (!(text5 == "fail") && !(text5 == "timeout"))
				{
					if (text5 == "success")
					{
						break;
					}
					GClass6.smethod_47(3.0);
					continue;
				}
				return "";
			}
			while (Environment.TickCount - tickCount < 300000);
			if (!text3.Contains("result"))
			{
				return "";
			}
			return JObject.Parse(text3)["result"]!.ToString();
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string BB0BE70C(string D58A641A, string C7209700, string string_0)
	{
		string text = "https://omocaptcha.com";
		try
		{
			string text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiZGF0YSI6IHsKCQkidHlwZV9qb2JfaWQiOiAiMiIsCgkJIndlYnNpdGVfdXJsIjogInt3ZWJzaXRlVVJMfSIsCgkJIndlYnNpdGVfa2V5IjogInt3ZWJzaXRlS2V5fSIKCX0KfQ==");
			text2 = text2.Replace("{apiKey}", D58A641A);
			text2 = text2.Replace("{websiteKey}", C7209700);
			text2 = text2.Replace("{websiteURL}", string_0);
			string text3 = "";
			string text4 = "";
			int tickCount = Environment.TickCount;
			do
			{
				try
				{
					text3 = new D182BC38().method_0(text + "/api/createJob", text2, "application/json");
					text4 = JObject.Parse(text3)["job_id"]!.ToString();
					if (text4 != "")
					{
						break;
					}
				}
				catch
				{
				}
				GClass6.smethod_47(3.0);
			}
			while (Environment.TickCount - tickCount < 300000);
			if (text4 == "")
			{
				return "";
			}
			text2 = GClass6.A9AC3093("ewoJImFwaV90b2tlbiI6ICJ7YXBpS2V5fSIsCgkiam9iX2lkIjoge2pvYl9pZH0KfQ==");
			text2 = text2.Replace("{apiKey}", D58A641A);
			text2 = text2.Replace("{job_id}", text4);
			do
			{
				text3 = new D182BC38().method_0(text + "/api/getJobResult", text2, "application/json");
				string text5 = JObject.Parse(text3)["status"]!.ToString();
				if (!(text5 == "fail") && !(text5 == "timeout"))
				{
					if (text5 == "success")
					{
						break;
					}
					GClass6.smethod_47(3.0);
					continue;
				}
				return "";
			}
			while (Environment.TickCount - tickCount < 300000);
			if (!text3.Contains("result"))
			{
				return "";
			}
			return JObject.Parse(text3)["result"]!.ToString();
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static bool D83C5C1A(string FEBD7AA6)
	{
		if (FEBD7AA6 == "")
		{
			return false;
		}
		string text = GClass6.smethod_0("https://omocaptcha.com/", FEBD7AA6);
		return text != "";
	}
}
