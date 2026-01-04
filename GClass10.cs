using System;
using Newtonsoft.Json.Linq;

public class GClass10
{
	public static string smethod_0(string string_0, string AA09D393, string B9852308)
	{
		try
		{
			string text = "";
			string text2 = "";
			string text3 = "{\r\n\t              \"clientKey\": \"{apiKey}\",\r\n                  \"appId\": \"655D40FB-5EB9-4A9C-8846-CC7A7C276246\",\r\n\t              \"task\": {\r\n\t\t            \"websiteURL\": \"{websiteURL}\",\r\n\t\t            \"websiteKey\": \"{websiteKey}\",\r\n\t\t            \"type\": \"ReCaptchaV2Task\"\r\n\t              }\r\n\t            }";
			text3 = text3.Replace("{apiKey}", string_0);
			text3 = text3.Replace("{websiteKey}", AA09D393);
			text3 = text3.Replace("{websiteURL}", B9852308);
			int tickCount = Environment.TickCount;
			do
			{
				try
				{
					text = new D182BC38().method_0("https://api.capsolver.com/createTask", text3, "application/json");
					text2 = JObject.Parse(text)["taskId"]!.ToString();
					if (text2 != "")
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
			if (text2 == "")
			{
				return "";
			}
			text3 = "{\r\n\t\t            \"clientKey\": \"{apiKey}\",\r\n\t\t            \"taskId\": \"{jobId}\"\r\n\t            }";
			text3 = text3.Replace("{apiKey}", string_0);
			text3 = text3.Replace("{jobId}", text2);
			do
			{
				text = new D182BC38().method_0("https://api.capsolver.com/getTaskResult", text3, "application/json");
				try
				{
					string text4 = JObject.Parse(text)["solution"]!["gRecaptchaResponse"]!.ToString();
					if (text4 != "")
					{
						return text4;
					}
				}
				catch (Exception)
				{
				}
				GClass6.smethod_47(3.0);
			}
			while (Environment.TickCount - tickCount < 300000);
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string A0AE5533(string string_0, string string_1)
	{
		try
		{
			string text = "";
			string text2 = "{\r\n\t              \"clientKey\": \"{apiKey}\",\r\n\t              \"task\": {\r\n\t\t            \"body\": \"{body}\",\r\n\t\t            \"module\": \"queueit\",\r\n\t\t            \"type\": \"ImageToTextTask\"\r\n\t              }\r\n\t            }";
			text2 = text2.Replace("{apiKey}", string_0);
			text2 = text2.Replace("{body}", string_1);
			int tickCount = Environment.TickCount;
			do
			{
				try
				{
					text = new D182BC38().method_0("https://api.capsolver.com/createTask", text2, "application/json");
					string text3 = JObject.Parse(text)["solution"]!["text"]!.ToString();
					if (text3 != "")
					{
						return text3;
					}
				}
				catch
				{
				}
				GClass6.smethod_47(3.0);
			}
			while (Environment.TickCount - tickCount < 300000);
		}
		catch (Exception)
		{
		}
		return "";
	}
}
