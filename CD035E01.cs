using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

internal class CD035E01
{
	internal string B2A89CAE;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal D182BC38 d182BC38_0;

	internal string string_3;

	internal string C09A9F0D;

	internal string string_4;

	public string method_0()
	{
		return string_4;
	}

	public static bool D38A6B2C()
	{
		return GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin") || GClass21.smethod_0("configGeneral").method_5("ckbGemLogin");
	}

	public static string smethod_0()
	{
		if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
		{
			return GClass21.smethod_0("configGeneral").method_1("txtGpmApiUrl").TrimEnd('/') + "/api/v3/";
		}
		if (GClass21.smethod_0("configGeneral").method_5("ckbGemLogin"))
		{
			return GClass21.smethod_0("configGeneral").method_1("txtGemApiUrl").TrimEnd('/') + "/api/";
		}
		return "";
	}

	public static List<string> smethod_1()
	{
		List<string> list = new List<string>();
		try
		{
			string json = new D182BC38().DEA5CE91(smethod_0() + "profiles?per_page=100000");
			foreach (JToken item in (IEnumerable<JToken>)(JObject.Parse(json)["data"]!))
			{
				list.Add(item["name"]!.ToString());
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static Dictionary<string, string> smethod_2()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			GClass21.smethod_0("configGeneral").method_1("txtGpmApiUrl").TrimEnd('/');
			string json = new D182BC38().DEA5CE91(smethod_0() + "profiles?per_page=100000");
			foreach (JToken item in (IEnumerable<JToken>)(JObject.Parse(json)["data"]!))
			{
				dictionary.Add(item["name"]!.ToString(), item["id"]!.ToString());
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public static Dictionary<string, string> AD00DF2F()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			string json = new D182BC38().DEA5CE91(smethod_0() + "profiles?per_page=100000");
			string text = "";
			if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
			{
				text = smethod_3() + "\\";
			}
			foreach (JToken item in (IEnumerable<JToken>)(JObject.Parse(json)["data"]!))
			{
				dictionary.Add(item["name"]!.ToString(), text + item["profile_path"]!.ToString());
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public static bool CB3365A5(string string_5)
	{
		C8AC069E(string_5);
		try
		{
			string json = new D182BC38().DEA5CE91(smethod_0() + "profiles/delete/" + string_5 + "?mode=2");
			return Convert.ToBoolean(JObject.Parse(json)["success"]);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static bool C8AC069E(string string_5)
	{
		try
		{
			string json = new D182BC38().DEA5CE91(smethod_0() + "profiles/close/" + string_5);
			return Convert.ToBoolean(JObject.Parse(json)["success"]);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static string smethod_3()
	{
		try
		{
			string result = "";
			if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
			{
				string json = File.ReadAllText(Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\GPMLogin\\setting.dat");
				result = JObject.Parse(json)["ProfileSavePath"]!.ToString();
			}
			if (GClass21.smethod_0("configGeneral").method_5("ckbGemLogin"))
			{
				result = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\.gemlogin\\profile\\profiles";
			}
			return result;
		}
		catch (Exception)
		{
		}
		return "";
	}

	public CD035E01(string string_5)
	{
		d182BC38_0 = new D182BC38();
		string_0 = string_5;
		string_2 = GClass21.smethod_0("configGeneral").method_1("cbbBrowserVersion", "121.0.6167.140");
		B2A89CAE = smethod_0();
		string_1 = "";
		method_1();
	}

	private void method_1()
	{
		try
		{
			string json = d182BC38_0.DEA5CE91(B2A89CAE + "profiles?per_page=100000&search=" + string_0.Trim('+'));
			foreach (JToken item in (IEnumerable<JToken>)(JObject.Parse(json)["data"]!))
			{
				if (item["name"]!.ToString() == string_0)
				{
					string_1 = item["id"]!.ToString();
					break;
				}
			}
			if (string.IsNullOrEmpty(string_1))
			{
				CC1207BA();
			}
		}
		catch (Exception)
		{
			string_4 = "Check profile fail";
		}
	}

	private void CC1207BA()
	{
		string text = B2A89CAE + "profiles/create";
		try
		{
			string text2 = "";
			if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
			{
				text2 = "{\r\n    \"profile_name\" : \"{profileName}\",\r\n    \"group_name\": \"All\",\r\n    \"browser_core\": \"chromium\",\r\n    \"browser_name\": \"Chrome\",\r\n    \"browser_version\": \"{browser_version}\",\r\n    \"is_random_browser_version\": false,\r\n    \"raw_proxy\" : \"\",\r\n    \"startup_urls\": \"\",\r\n    \"is_masked_font\": true,\r\n    \"is_noise_canvas\": true,\r\n    \"is_noise_webgl\": true,\r\n    \"is_noise_client_rect\": true,\r\n    \"is_noise_audio_context\": true,\r\n    \"is_random_screen\": true,\r\n    \"is_masked_webgl_data\": true,\r\n    \"is_masked_media_device\": true,\r\n    \"is_random_os\": true,\r\n    \"os\": \"Windows 11\",\r\n    \"webrtc_mode\": 1,\r\n    \"user_agent\": \"\"\r\n}";
			}
			if (GClass21.smethod_0("configGeneral").method_5("ckbGemLogin"))
			{
				text2 = "{\r\n    \"profile_name\": \"{profileName}\",\r\n    \"group_name\": \"All\",\r\n    \"raw_proxy\": \"\",\r\n    \"startup_urls\": \"\",\r\n    \"is_masked_font\": true,\r\n    \"is_noise_canvas\": true,\r\n    \"is_noise_webgl\": true,\r\n    \"is_noise_client_rect\": true,\r\n    \"is_noise_audio_context\": true,\r\n    \"is_random_screen\": true,\r\n    \"is_masked_webgl_data\": true,\r\n    \"is_masked_media_device\": true,\r\n    \"is_random_os\": true,\r\n    \"os\": {\r\n        \"type\": \"Windows\",\r\n        \"version\": \"Windows 10\"\r\n    },\r\n    \"webrtc_mode\": 1,\r\n    \"user_agent\": \"\"\r\n}";
			}
			text2 = text2.Replace("{profileName}", string_0);
			text2 = text2.Replace("{browser_version}", string_2);
			string json = d182BC38_0.method_0(text, text2, "application/json");
			string_1 = JObject.Parse(json)["data"]!["id"]!.ToString();
		}
		catch (Exception)
		{
			string_4 = "Create profile fail";
		}
	}

	public void C0379184(string A2891EAF, string string_5)
	{
		string text = B2A89CAE + "profiles/update/" + string_1;
		string text2 = "";
		if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
		{
			text2 = "{\"raw_proxy\" : \"{proxy}\", \"user_agent\": \"{useragent}\", \"browser_version\":\"{browser_version}\", \"webrtc_mode\":1}";
		}
		if (GClass21.smethod_0("configGeneral").method_5("ckbGemLogin"))
		{
			text2 = "{\"raw_proxy\": \"http://{proxy}\",\r\n  \"user_agent\": \"{useragent}\", \"webrtc_mode\":1}";
		}
		text2 = text2.Replace("{proxy}", A2891EAF);
		text2 = text2.Replace("{useragent}", string_5);
		text2 = text2.Replace("{browser_version}", GClass21.smethod_0("configGeneral").method_1("cbbBrowserVersion", "127.0.6533.73"));
		try
		{
			d182BC38_0.method_0(text, text2, "application/json");
		}
		catch (Exception)
		{
			string_4 = "Update profile fail";
		}
	}

	public void method_2(string string_5 = "")
	{
		method_3();
		string text = B2A89CAE + "profiles/start/" + string_1 + "?skip_proxy_check=true";
		if (string_5 != "")
		{
			text = text + "&addination_args=" + string_5;
		}
		try
		{
			string json = d182BC38_0.DEA5CE91(text);
			C09A9F0D = JObject.Parse(json)["data"]!["driver_path"]!.ToString();
			string_3 = JObject.Parse(json)["data"]!["remote_debugging_address"]!.ToString();
		}
		catch (Exception)
		{
			string_4 = "Open profile fail";
		}
	}

	public void method_3()
	{
		C8AC069E(string_1);
	}
}
