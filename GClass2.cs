using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json.Linq;

public class GClass2
{
	public static string D2A69216(int CFBA3810, string string_0)
	{
		string result = "";
		if (CFBA3810 == 0 || CFBA3810 == 1)
		{
			result = GClass27.smethod_2(CFBA3810, string_0, "6LeyIlkaAAAAAE-EjcALU28lwxWPusUvGL3e0avS", "https://fbsbx.com/captcha/recaptcha/iframe/");
		}
		else
		{
			switch (CFBA3810)
			{
			case 4:
				result = EFB30E90.BB0BE70C(string_0, "6LeyIlkaAAAAAE-EjcALU28lwxWPusUvGL3e0avS", "https://fbsbx.com/captcha/recaptcha/iframe/");
				break;
			case 7:
				result = AEBA4414.smethod_1(string_0, "6LeyIlkaAAAAAE-EjcALU28lwxWPusUvGL3e0avS", "https://fbsbx.com/captcha/recaptcha/iframe/");
				break;
			case 8:
				result = GClass10.smethod_0(string_0, "6LeyIlkaAAAAAE-EjcALU28lwxWPusUvGL3e0avS", "https://fbsbx.com/captcha/recaptcha/iframe/");
				break;
			}
		}
		return result;
	}

	public static string smethod_0(int A420882F, string string_0, string FA1AA92C)
	{
		string result = "";
		if (EFB30E90.D83C5C1A(GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4")))
		{
			return EFB30E90.smethod_0(GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4"), FA1AA92C);
		}
		if (A420882F == 0)
		{
			result = GClass27.smethod_0(A420882F, string_0, FA1AA92C);
		}
		return result;
	}

	public static string smethod_1(int int_0, string C7B2C12E, int A92D73B0, string string_0 = "", string string_1 = "")
	{
		string result = "";
		switch (int_0)
		{
		case 1:
			result = smethod_55(C7B2C12E, A92D73B0);
			break;
		case 2:
			result = smethod_53(C7B2C12E, A92D73B0);
			break;
		case 3:
			result = smethod_45(C7B2C12E, A92D73B0);
			break;
		case 4:
			result = smethod_47(C7B2C12E, A92D73B0);
			break;
		case 5:
			result = smethod_49(C7B2C12E, A92D73B0);
			break;
		case 6:
			result = E4893206(C7B2C12E, A92D73B0);
			break;
		case 8:
			result = B9A1180C(C7B2C12E, A92D73B0);
			break;
		case 9:
			result = smethod_14(C7B2C12E, A92D73B0);
			break;
		case 10:
			result = smethod_41(C7B2C12E, A92D73B0, string_0);
			break;
		case 12:
			result = smethod_34(C7B2C12E, A92D73B0);
			break;
		case 13:
			result = D8A3B831(C7B2C12E, A92D73B0);
			break;
		case 14:
			result = A50781BA(C7B2C12E, A92D73B0);
			break;
		case 15:
			result = smethod_33(C7B2C12E, A92D73B0);
			break;
		case 16:
			result = smethod_3(C7B2C12E, A92D73B0);
			break;
		case 17:
			result = smethod_2(C7B2C12E, A92D73B0);
			break;
		case 18:
			result = smethod_28(C7B2C12E, A92D73B0);
			break;
		case 19:
			result = smethod_5(C7B2C12E, A92D73B0);
			break;
		case 21:
			result = smethod_32(C7B2C12E, A92D73B0);
			break;
		case 23:
			result = smethod_4(C7B2C12E, A92D73B0);
			break;
		case 25:
			result = EB9A6FA8(C7B2C12E, A92D73B0);
			break;
		case 26:
			result = BFA0A4A3(C7B2C12E, A92D73B0);
			break;
		case 27:
			result = smethod_6(C7B2C12E, A92D73B0);
			break;
		case 28:
			result = smethod_29(C7B2C12E, A92D73B0);
			break;
		case 29:
			result = F3A8A807(C7B2C12E, A92D73B0);
			break;
		case 30:
			result = smethod_42(C7B2C12E, A92D73B0);
			break;
		case 31:
			result = smethod_30(C7B2C12E, A92D73B0);
			break;
		case 32:
			result = smethod_31(C7B2C12E, A92D73B0);
			break;
		case 33:
			result = B02C613D(C7B2C12E, A92D73B0);
			break;
		case 34:
			result = FA024E9D(C7B2C12E, A92D73B0);
			break;
		case 35:
			result = smethod_7(C7B2C12E, A92D73B0);
			break;
		case 36:
			result = smethod_8(C7B2C12E, A92D73B0);
			break;
		case 38:
			result = C73C35AB(C7B2C12E, A92D73B0, 1);
			break;
		case 39:
			result = smethod_12(C7B2C12E, A92D73B0);
			break;
		case 40:
			result = smethod_13(C7B2C12E, A92D73B0);
			break;
		case 41:
			result = smethod_42(C7B2C12E, A92D73B0, 428);
			break;
		case 42:
			result = smethod_11(C7B2C12E, A92D73B0);
			break;
		case 43:
			result = C73C35AB(C7B2C12E, A92D73B0, 6);
			break;
		case 45:
			result = smethod_34(C7B2C12E, A92D73B0, "facebook_ru");
			break;
		case 46:
			result = smethod_10(C7B2C12E, A92D73B0);
			break;
		case 47:
			result = smethod_9(C7B2C12E, A92D73B0);
			break;
		case 48:
			result = smethod_14(C7B2C12E, A92D73B0, 133);
			break;
		case 49:
			result = smethod_15(C7B2C12E, A92D73B0);
			break;
		case 52:
			result = D8A3B831(C7B2C12E, A92D73B0, "facebook_us");
			break;
		case 53:
			result = B2245780(C7B2C12E, A92D73B0);
			break;
		case 54:
			result = smethod_42(C7B2C12E, A92D73B0, 440);
			break;
		case 56:
			result = CE95451A(C7B2C12E, A92D73B0);
			break;
		case 59:
			result = C91C96BF(C7B2C12E, A92D73B0);
			break;
		case 61:
			result = smethod_43(C7B2C12E, A92D73B0);
			break;
		case 62:
			result = FE2FCEBD(C7B2C12E, A92D73B0);
			break;
		}
		return result;
	}

	private static string smethod_2(string string_0, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		List<string> list = new List<string>();
		do
		{
			for (int num = 4; num > 0; num--)
			{
				try
				{
					string c12CE = $"https://2ndline.pro/apiv1/order?apikey={string_0}&serviceId=275&networkId={num}&allowVoiceSms=false";
					text = gClass.method_0(c12CE);
					JObject jObject = JObject.Parse(text);
					text3 = jObject["id"]!.ToString();
					text2 = jObject["phone"]!.ToString();
					if (text3 != "" && text2 != "")
					{
						return text3 + "|" + text2;
					}
					if (text3 != "")
					{
						list.Add(text3);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		while (list.Count <= 0);
		do
		{
			for (int i = 0; i < list.Count; i++)
			{
				text3 = list[i];
				try
				{
					text = gClass.method_0("https://2ndline.pro/apiv1/ordercheck?apikey=" + string_0 + "&id=" + text3);
					JObject jObject2 = JObject.Parse(text);
					text2 = jObject2["data"]!["phone"]!.ToString();
					if (text3 != "" && text2 != "")
					{
						return text3 + "|" + text2;
					}
				}
				catch (Exception)
				{
				}
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text2;
	}

	private static string smethod_3(string string_0, int FA26E218)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("https://otp282.com/api/createRequestOTP/" + string_0 + "/service_id/1");
				JObject jObject = JObject.Parse(text);
				text3 = jObject["data"]![0]!["request_id"]!.ToString();
				text2 = jObject["data"]![0]!["phone"]!.ToString();
				if (text3 != "" && text2 != "")
				{
					break;
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < FA26E218 * 1000);
		return text3 + "|" + text2;
	}

	private static string smethod_4(string string_0, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.AAB44086("https://codeotp.site/api/getphone", "token=" + string_0 + "&appid=9");
				JObject jObject = JObject.Parse(text);
				text3 = jObject["msg"]!["id"]!.ToString();
				text2 = jObject["msg"]!["number"]!.ToString();
				if (text3 != "" && text2 != "")
				{
					break;
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text2;
	}

	private static string smethod_5(string EE8E0F13, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("http://hcotp.com/api/v2/createrequest?token=" + EE8E0F13 + "&serviceId=1&carrier=all");
				JObject jObject = JObject.Parse(text);
				text3 = jObject["id"]!.ToString();
				text2 = jObject["phoneNum"]!.ToString();
				if (text3 != "" && text2 != "")
				{
					break;
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text2;
	}

	public static string B9A1180C(string string_0, int int_0, int int_1 = 7)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://api.viotp.com/request/getv2?token=" + string_0 + "&serviceId=" + int_1);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["request_id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone_number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_6(string F517708A, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://otptele.com/json/request/getv2.php?token=" + F517708A + "&serviceId=63c1131b0e33b");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["request_id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone_number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string F3A8A807(string F8B4FCA2, int B8864A93)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://otpngon.com/public/api/getNumber?api_key=" + F8B4FCA2 + "&service_id=1");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Data"]![0]!["Request_ID"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Data"]![0]!["Phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < B8864A93 * 1000);
		return text3 + "|" + text;
	}

	public static string FA024E9D(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://atmteamfb.com/public/api/getNumber?api_key=" + string_0 + "&service_id=1");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Data"]![0]!["Request_ID"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Data"]![0]!["Phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_7(string string_0, int E705DE88)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://tskvb.com/pick_isdn?service=Facebook&apikey=" + string_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["isdn"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < E705DE88 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_8(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://api.usotp.xyz/create-request?apikey=" + string_0 + "&service=facebook&softid=tungmin");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_9(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://otp.vocfor.site/pick_isdn?Brand=facebook&Token=" + string_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["isdn"]!.ToString();
				if (text3 != "")
				{
					text = jObject["isdn"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_10(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://live24h.shop/api/w1/BuyService?api_token=" + string_0 + "&service_id=6");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_11(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://api.thuesim.cloud/utils/request-number-for-tool?clientId=" + string_0 + "&appCode=Facebook");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["requestId"]!.ToString();
				if (text3 != "")
				{
					text = jObject["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_12(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://api.smartotp.net:3001/api/facebook/" + string_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["phoneNumber"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_13(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://access.thuesimgiare.com/api/sim-request?token=" + string_0 + "&service=19");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string C73C35AB(string string_0, int BB336AA1, int CAB70BA8)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				d182BC.httpRequest_0.AddHeader("code", "maxcarecutevippro");
				text2 = d182BC.DEA5CE91($"https://fullcode.me/api/public/user/sim/buy/v2?appId={CAB70BA8}&apiKey={string_0}");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["resultObj"]!["value"]!["id"]!.ToString();
				text = jObject["resultObj"]!["value"]!["number"]!.ToString();
				if (text3 != "" && text != "")
				{
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < BB336AA1 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_14(string E8271217, int int_0, int E799F23F = 1)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://otptextnow.com/api/?key=" + E8271217 + "&action=get_number&id=" + E799F23F);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["request_id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string B2245780(string CD967E0E, int int_0, int AA80AB87 = 1)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://fastsim.online/api/sim/buy?key=" + CD967E0E + "&app=1");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_15(string string_0, int int_0)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string string_ = "{ \"api_key\":\"" + string_0 + "\", \"appId\":9}";
				text2 = d182BC.method_0("https://api.233io9.info/api/dangkysim", string_, "application/json");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Result"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Result"]!["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_16(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://api.viotp.com/session/getv2?requestId=" + string_1 + "&token=" + string_0);
				JObject jObject = JObject.Parse(json);
				if (jObject["status_code"]!.ToString() == "200")
				{
					try
					{
						text = Regex.Match(jObject["data"]!["Code"]!.ToString(), "\\d+").Value;
						if (text != "")
						{
							return text;
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_17(string string_0, string string_1, int E6231B2D = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= E6231B2D * 1000)
		{
			try
			{
				string json = gClass.method_0("http://mthgroup.vn:8066/api2/?key=" + string_0 + "&phone=" + string_1 + "&excludeLayout&brand=Facebook");
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["content"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_18(string A6BF438E, string string_0, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://fastsim.online/api/sim/check?key=" + A6BF438E + "&id=" + string_0);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["data"]!["code"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string B213C321(string B7B9183E, string D939B6A8, int BF0FEB1E = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= BF0FEB1E * 1000)
		{
			try
			{
				string json = gClass.method_0("https://api.random-otp.io.vn:8450/sms/getStatusCode?apiKey=" + B7B9183E + "&idPhoneNumber=" + D939B6A8);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["otp"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string BDB0E637(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://muasms.com/api/order.php?token=" + string_0 + "&trans_id=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["data"]!["otp"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string CE877486(string string_0, string E79A2900, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://apisim.codesim.net/otp/get_otp_by_phone_api_key?otp_id=" + E79A2900 + "&api_key=" + string_0);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["data"]!["code"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(5000);
		}
		return text;
	}

	public static string A60B99A9(string FDBC2E36, string string_0, int D791B3BA = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= D791B3BA * 1000)
		{
			try
			{
				string json = gClass.method_0("http://otptele.com/json/session/getv2.php?requestId=" + string_0 + "&token=" + FDBC2E36);
				JObject jObject = JObject.Parse(json);
				text = jObject["data"]!["Code"]!.ToString();
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_19(string D72D2F29, string string_0, int E81F2DA2 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= E81F2DA2 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://otpngon.com/public/api/getOTP?api_key=" + D72D2F29 + "&request_id=" + string_0);
				JObject jObject = JObject.Parse(json);
				text = jObject["Data"]![0]!["OTP"]!.ToString();
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string CE90BDA5(string string_0, string A5AF5A85, int F58CCC88 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= F58CCC88 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://atmteamfb.com/public/api/getOTP?api_key=" + string_0 + "&request_id=" + A5AF5A85);
				JObject jObject = JObject.Parse(json);
				text = jObject["Data"]![0]!["OTP"]!.ToString();
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string CD35BB2E(string string_0, string string_1, int A53F20B4 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= A53F20B4 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://tskvb.com/get_otp?id_order=" + string_1 + "&apikey=" + string_0);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["data"]![0]!["content"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_20(string string_0, string EB2EFE18, int E9934C0F = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= E9934C0F * 1000)
		{
			try
			{
				string json = gClass.method_0("https://api.usotp.xyz/get-request?apikey=" + string_0 + "&id=" + EB2EFE18);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["code"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_21(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("http://live24h.shop/api/w1/SessionData?api_token=" + string_0 + "&id=" + string_1);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["data"]!["code"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string D2AD0F35(string F4293B32, string string_0, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("http://otp.vocfor.site/get_otp?Brand=facebook&Token=" + F4293B32 + "&Isdn=" + string_0);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["otp"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_22(string C52A5F23, string D836482C, int E72036BC = 120)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= E72036BC * 1000)
		{
			try
			{
				string string_ = "{ \"api_key\":\"" + C52A5F23 + "\", \"id\":" + D836482C + "}";
				string json = d182BC.method_0("https://api.233io9.info/api/layotpByID", string_, "application/json");
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["Result"]![0]!["otp"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_23(string string_0, string string_1, int D7B27116 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= D7B27116 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://api.thuesim.cloud/utils/get-code-for-tool?clientId=" + string_0 + "&requestId=" + string_1);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["content"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_24(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("http://api.smartotp.net:3001/api/order/" + string_1 + "/" + string_0);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["content"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_25(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://access.thuesimgiare.com/api/get-message?token=" + string_0 + "&phone=" + string_1);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["message"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_26(string string_0, string B5A94114, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://fullcode.me/api/public/user/sim/v2?orderId=" + B5A94114 + "&apiKey=" + string_0);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["resultObj"]!["code"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_27(string D3B8EC01, string B138EBA0, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("http://otptextnow.com/api/?key=" + D3B8EC01 + "&action=get_code&id=" + B138EBA0);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["otp_code"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
				Thread.Sleep(3000);
			}
			catch
			{
			}
		}
		return text;
	}

	public static string A50781BA(string string_0, int BE3C3EA0)
	{
		D182BC38 d182BC = new D182BC38();
		string text = "";
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = d182BC.DEA5CE91("https://administrator.codetext247.com/api/sim-request?token=" + string_0 + "&service=19");
				JObject jObject = JObject.Parse(text);
				text2 = jObject["phone"]!.ToString();
				if (text2 != "")
				{
					return text2;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < BE3C3EA0 * 1000);
		return text2;
	}

	public static string smethod_28(string A310C32D, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("https://sosotps.com/get_sdt.php?apikey=" + A310C32D + "&dichvu=10");
				if (text.Split('|')[0] == "OK")
				{
					text2 = text.Split('|')[1];
				}
				if (text2 != "")
				{
					return text2;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text2;
	}

	public static string smethod_29(string string_0, int A38D440C)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("http://171.244.56.172:9152/pick_isdn?service=Facebook&apikey=" + string_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["isdn"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < A38D440C * 1000);
		return text3 + "|" + text;
	}

	public static string D8A3B831(string ABA77434, int int_0, string D408E60C = "facebook")
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://funotp.com/api?action=number&service=" + D408E60C + "&apikey=" + ABA77434);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Result"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Result"]!["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_30(string CD284D9D, int DC0C633E)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text3 == "")
				{
					text2 = gClass.method_0("https://sell282.xyz/api/sim/buy?api_key=" + CD284D9D + "&service=9");
					JObject jObject = JObject.Parse(text2);
					text3 = jObject["data"]!["code_order"]!.ToString();
					text = jObject["data"]!["phone"]!.ToString();
				}
				if (text3 != "" && text != "")
				{
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < DC0C633E * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_31(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text3 == "")
				{
					text2 = gClass.method_0("https://api.thuesim.app/api/facebook/" + string_0);
					JObject jObject = JObject.Parse(text2);
					text3 = jObject["id"]!.ToString();
					text = jObject["phoneNumber"]!.ToString();
				}
				if (text3 != "" && text != "")
				{
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string EB9A6FA8(string BDB8F0A6, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text3 == "")
				{
					text2 = gClass.method_0("https://numberotp.co/public/api/gsm/order/facebook/" + BDB8F0A6);
					JObject jObject = JObject.Parse(text2);
					text3 = jObject["id"]!.ToString();
					text = jObject["phoneNumber"]!.ToString();
				}
				if (text3 != "" && text != "")
				{
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_32(string string_0, int F4228B29)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text3 == "")
				{
					gClass.requestHTTP_0.SetDefaultHeaders(new string[1] { "Authorization: Basic " + string_0 });
					text2 = gClass.method_0("https://zimablue.click/zimablue/getmsisdn/Facebook");
					JObject jObject = JObject.Parse(text2);
					text3 = jObject["request_id"]!.ToString();
					text = jObject["msisdn"]!.ToString();
				}
				if (text3 != "")
				{
					if (text != "")
					{
						break;
					}
					gClass.requestHTTP_0.SetDefaultHeaders(new string[1] { "Authorization: Basic " + string_0 });
					text2 = gClass.method_0("https://zimablue.click/zimablue/getcontent/" + text3);
					JObject jObject2 = JObject.Parse(text2);
					text = jObject2["msisdn"]!.ToString();
					if (text != "")
					{
						break;
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < F4228B29 * 1000);
		return text3 + "|" + text;
	}

	public static string BFA0A4A3(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				gClass.requestHTTP_0.SetDefaultHeaders(new string[1] { "Authorization: OTP " + string_0 });
				text2 = gClass.AAB44086("https://trumotpvn.com/api/v1/order", "service=9");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["id"]!.ToString();
				text = jObject["data"]!["phoneNumber"]!.ToString();
				if (text3 != "" && text != "")
				{
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_33(string string_0, int int_0)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		string text4 = GClass6.A9AC3093("ewkKCSJhcGlfa2V5Ijoie2FwaV9rZXl9IiwKCSJhcHBJZCI6InthcHBJZH0iCn0=");
		text4 = text4.Replace("{api_key}", string_0);
		text4 = text4.Replace("{appId}", "9");
		do
		{
			try
			{
				text2 = d182BC.method_0("https://api.goodotp.xyz/api/dangkysim", text4, "application/json");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Result"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Result"]!["number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_34(string A2011C0A, int int_0, string D83AFD22 = "facebook")
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text2 == "")
				{
					text = gClass.method_0("https://api.winmail.shop/phone/rent?clientId=" + A2011C0A + "&serviceId=" + D83AFD22);
					JObject jObject = JObject.Parse(text);
					text3 = jObject["email"]!["phone"]!.ToString();
					text2 = jObject["email"]!["phoneId"]!.ToString();
				}
				if (text2 != "")
				{
					if (text3 != "")
					{
						break;
					}
					text = gClass.method_0("https://api.winmail.shop/phone/code?clientId=" + A2011C0A + "&phoneId=" + text2);
					JObject jObject2 = JObject.Parse(text);
					text3 = jObject2["result"]!["phone"]!.ToString();
					if (text3 != "")
					{
						break;
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text2 + "|" + text3;
	}

	public static string B02C613D(string AB9A5500, int FE3957B5)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				if (text2 == "")
				{
					text = gClass.method_0("https://api.tempsms.co/create?api_key=" + AB9A5500 + "&service_id=13");
					JObject jObject = JObject.Parse(text);
					text2 = jObject["request_id"]!.ToString();
				}
				if (text2 != "")
				{
					if (text3 != "")
					{
						break;
					}
					text = gClass.method_0("https://api.tempsms.co/detail?api_key=" + AB9A5500 + "&request_id=" + text2);
					JObject jObject2 = JObject.Parse(text);
					text3 = jObject2["phone"]!.ToString();
					if (text3 != "")
					{
						break;
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < FE3957B5 * 1000);
		return text2 + "|" + text3;
	}

	public static string smethod_35(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("https://api.winmail.shop/phone/code?clientId=" + string_0 + "&phoneId=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["result"]!["code"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(5000);
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string smethod_36(string string_0, string string_1, int BF168BBE = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("https://api.tempsms.co/detail?api_key=" + string_0 + "&request_id=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["otp"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(5000);
		}
		while (Environment.TickCount - tickCount <= BF168BBE * 1000);
		return text;
	}

	public static string smethod_37(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			string text2 = "";
			try
			{
				text2 = gClass.method_0("https://funotp.com/api?action=code&id=" + string_1 + "&apikey=" + string_0);
				JObject jObject = JObject.Parse(text2);
				if (!(jObject["ResponseCode"]!.ToString() == "2"))
				{
					text = Regex.Match(jObject["Result"]!["otp"]!.ToString(), "\\d+").Value;
					if (!(text != ""))
					{
						goto IL_00a6;
					}
				}
			}
			catch
			{
				goto IL_00a6;
			}
			break;
			IL_00a6:
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string smethod_38(string string_0, string string_1, int ECB03B3B = 120)
	{
		string text = "";
		new D182BC38();
		int tickCount = Environment.TickCount;
		string text2 = GClass6.A9AC3093("ewkKCSJhcGlfa2V5Ijoie2FwaV9rZXl9IiwKCSJpZCI6IntpZH0iCn0=");
		text2 = text2.Replace("{api_key}", string_0);
		text2 = text2.Replace("{id}", string_1);
		do
		{
			try
			{
				string json = new D182BC38().method_0("https://api.goodotp.xyz/api/layotpByID", text2, "application/json");
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["Result"]![0]!["message"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= ECB03B3B * 1000);
		return text;
	}

	public static string D0A43801(string string_0, string string_1, int B4881417 = 120)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = d182BC.DEA5CE91("https://administrator.codetext247.com/api/get-message?token=" + string_0 + "&phone=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["message"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= B4881417 * 1000);
		return text;
	}

	public static string B5B60F29(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.AAB44086("https://codeotp.site/api/getotp", "token=" + string_0 + "&id=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = jObject["msg"]!["otp"]!.ToString();
				if (text == "")
				{
					text = Regex.Match(jObject["msg"]!["msg"]!.ToString(), "\\d+").Value;
				}
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string smethod_39(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string text2 = gClass.method_0("https://sosotps.com/get_code.php?apikey=" + string_0 + "&dichvu=10&sdt=" + string_1);
				text2 = text2.Replace("NO|||", "");
				if (text2.Split('|')[0] == "OK")
				{
					text = text2.Split('|')[2];
				}
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string smethod_40(string string_0, string FE95B584, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("http://171.244.56.172:9152/get_otp?id_order=" + FE95B584 + "&apikey=" + string_0);
				text = Regex.Match(JObject.Parse(json)["data"]![0]!["content"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string smethod_41(string string_0, int E194DD17, string string_1)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.AAB44086("https://tempcode.co/api/orders.php", "api_key=" + string_0 + "&act=buy_number&service_id=" + string_1);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["order_id"]!.ToString();
				if (text3 != "")
				{
					text = (jObject["data"]!["phonenumber"]!.ToString().Contains("+") ? jObject["data"]!["phonenumber"]!.ToString().Remove(0, 2) : jObject["data"]!["phonenumber"]!.ToString().Remove(0, 1));
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < E194DD17 * 1000);
		return text3 + "|" + text;
	}

	public static string E0383896(string string_0, string string_1, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.AAB44086("https://tempcode.co/api/orders.php", "api_key=" + string_0 + "&act=read_message&order_id=" + string_1);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = Regex.Match(jObject["data"]!["otp"]!.ToString(), "\\d+").Value;
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
				Thread.Sleep(3000);
			}
			catch
			{
			}
		}
		return text;
	}

	public static string smethod_42(string D280D695, int int_0, int int_1 = 7)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://ironsim.com/api/phone/new-session?token=" + D280D695 + "&service=" + int_1);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["session"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone_number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string CE95451A(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://api.random-otp.io.vn:8450/sms/getNumber?apiKey=" + string_0 + "&country=6&service=fb");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["phoneNumber"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string C91C96BF(string string_0, int C5AFBB9B)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://muasms.com/api/create-request.php?token=" + string_0 + "&id=3");
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["trans_id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["sdt"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < C5AFBB9B * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_43(string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://apisim.codesim.net/sim/get_sim?service_id=1&api_key=" + string_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["otpId"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string FE2FCEBD(string FF3B683C, int int_0)
	{
		string text = "";
		GClass0 gClass = new GClass0();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_1("https://globalotp.org/api.php?action=createNew&country=39&service=fb&apikey=" + FF3B683C);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["data"]!["id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["data"]!["phone_number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_44(string F438228B, string BE391DA2, int int_0 = 90)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("https://ironsim.com/api/session/" + BE391DA2 + "/get-otp?token=" + F438228B);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = jObject["data"]!["messages"]![0]!["otp"]!.ToString();
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
				Thread.Sleep(3000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount <= int_0 * 1000);
		return text;
	}

	public static string A4A14F3A(string string_0, string B805BD84, int EA255028 = 90)
	{
		string text = "";
		GClass0 gClass = new GClass0();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_1("https://globalotp.org/api.php?action=getSMS&apikey=" + string_0 + "&id=" + B805BD84);
				JObject jObject = JObject.Parse(json);
				try
				{
					text = jObject["data"]!["otp"]!.ToString();
					if (text != "")
					{
						return text;
					}
				}
				catch
				{
				}
				Thread.Sleep(3000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount <= EA255028 * 1000);
		return text;
	}

	public static string smethod_45(string string_0, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("https://otpmmo.xyz/textnow/api.php?apikey=" + string_0 + "&type=getphone&qty=1");
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return "";
	}

	public static string smethod_46(string string_0, string EFA8BB01, int int_0 = 60)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		for (int i = 0; i < int_0; i++)
		{
			try
			{
				text = gClass.method_0("https://otpmmo.xyz/textnow/api.php?apikey=" + string_0 + "&type=getotp&sdt=" + EFA8BB01);
				if (text != "")
				{
					text = text.Remove(0, 1);
					text = text.Remove(text.Length - 1, 1);
					JObject jObject = JObject.Parse(text);
					text2 = jObject["otp"]!.ToString();
					if (text2 != "")
					{
						return Regex.Match(text2, "\\d+").Value;
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return "";
	}

	public static string smethod_47(string string_0, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("http://primeotp.me/api.php?apikey=" + string_0 + "&action=create-request&serviceId=1&count=1");
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					return jObject["results"]!["data"]![0]!["requestId"]!.ToString() + "|" + jObject["results"]!["data"]![0]!["sdt"]!.ToString();
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return "";
	}

	public static string smethod_48(string string_0, string B622EB17, int int_0 = 60)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		for (int i = 0; i < int_0; i++)
		{
			try
			{
				text = gClass.method_0("http://primeotp.me/api.php?apikey=" + string_0 + "&action=data-request&requestId=" + B622EB17);
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					text2 = jObject["data"]![0]!["otp"]!.ToString();
					if (text2 != "")
					{
						return Regex.Match(text2, "\\d+").Value;
					}
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		return "";
	}

	public static string smethod_49(string E1AFD49D, int int_0, string B92188A2 = "servertextnow.xyz")
	{
		GClass9 gClass = new GClass9();
		string text = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("http://" + B92188A2 + "/api/get-phone/?access_token=" + E1AFD49D);
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					return jObject["phone"]!.ToString();
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return "";
	}

	public static string smethod_50(string string_0, string CB022603, string DF0835A8 = "servertextnow.xyz", int C9BF3DAC = 60)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("http://" + DF0835A8 + "/api/get-otp/?access_token=" + string_0 + "&phone=" + CB022603);
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					text2 = jObject["otp"]!.ToString();
					if (text2 != "")
					{
						return Regex.Match(text2, "\\d+").Value;
					}
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount < C9BF3DAC * 1000);
		return "";
	}

	public static string E4893206(string string_0, int AC282004)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text = gClass.method_0("http://otpfb.com/api.php?apikey=" + string_0 + "&action=create-request&serviceId=1&count=1");
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					return jObject["results"]!["data"]![0]!["requestId"]!.ToString() + "|" + jObject["results"]!["data"]![0]!["sdt"]!.ToString();
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		while (Environment.TickCount - tickCount < AC282004 * 1000);
		return "";
	}

	public static string smethod_51(string string_0, string string_1, int int_0 = 60)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		string text2 = "";
		for (int i = 0; i < int_0; i++)
		{
			try
			{
				text = gClass.method_0("http://otpfb.com/api.php?apikey=" + string_0 + "&action=data-request&requestId=" + string_1);
				if (text != "")
				{
					JObject jObject = JObject.Parse(text);
					text2 = jObject["data"]![0]!["otp"]!.ToString();
					if (text2 != "")
					{
						return Regex.Match(text2, "\\d+").Value;
					}
				}
				Thread.Sleep(1000);
			}
			catch
			{
			}
		}
		return "";
	}

	public static string smethod_52(string string_0, string A022153F, int B7905FB1 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= B7905FB1 * 1000)
		{
			try
			{
				string json = gClass.method_0("http://otpsim.com/api/sessions/" + A022153F + "?token=" + string_0);
				JObject jObject = JObject.Parse(json);
				if (Convert.ToBoolean(jObject["success"]!.ToString()))
				{
					try
					{
						text = JObject.Parse(json)["data"]!["messages"]![0]!["otp"]!.ToString();
						if (text != "")
						{
							return text;
						}
					}
					catch
					{
					}
				}
				Thread.Sleep(3000);
			}
			catch
			{
			}
		}
		return text;
	}

	public static string smethod_53(string D883C3B8, int EE8F86A2, int int_0 = 1001)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://chaycodeso3.com/api?act=number&apik=" + D883C3B8 + "&appId=" + int_0);
				JObject jObject = JObject.Parse(text2);
				text3 = jObject["Result"]!["Id"]!.ToString();
				if (text3 != "")
				{
					text = jObject["Result"]!["Number"]!.ToString();
					break;
				}
			}
			catch
			{
			}
			Thread.Sleep(1000);
		}
		while (Environment.TickCount - tickCount < EE8F86A2 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_54(string string_0, string E4222EA6, int int_0 = 120)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		while (Environment.TickCount - tickCount <= int_0 * 1000)
		{
			try
			{
				string json = gClass.method_0("https://chaycodeso3.com/api?act=code&apik=" + string_0 + "&id=" + E4222EA6);
				JObject jObject = JObject.Parse(json);
				if (jObject["ResponseCode"]!.ToString() == "0")
				{
					try
					{
						text = jObject["Result"]!["Code"]!.ToString();
						if (text != "")
						{
							return text;
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	public static string smethod_55(string string_0, int int_0, int int_1 = 7)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		string text3 = "";
		int tickCount = Environment.TickCount;
		do
		{
			text2 = gClass.method_0("http://otpsim.com/api/phones/request?token=" + string_0 + "&service=" + int_1);
			try
			{
				JObject jObject = JObject.Parse(text2);
				if (!Convert.ToBoolean(jObject["success"]!.ToString()))
				{
					goto IL_00cc;
				}
				text = JObject.Parse(text2)["data"]!["phone_number"]!.ToString();
				text3 = JObject.Parse(text2)["data"]!["session"]!.ToString();
				if (!(text != "") || !(text3 != ""))
				{
					goto IL_00cc;
				}
				goto end_IL_004d;
				IL_00cc:
				Thread.Sleep(5000);
				continue;
				end_IL_004d:;
			}
			catch
			{
				continue;
			}
			break;
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text3 + "|" + text;
	}

	public static string smethod_56(int int_0, string string_0, string D202629B, string string_1, int E119B802)
	{
		string result = "";
		switch (int_0)
		{
		case 1:
			result = smethod_52(string_0, D202629B, E119B802);
			break;
		case 2:
			result = smethod_54(string_0, D202629B, E119B802);
			break;
		case 3:
			result = smethod_46(string_0, string_1, E119B802);
			break;
		case 4:
			result = smethod_48(string_0, D202629B, E119B802);
			break;
		case 5:
			result = smethod_50(string_0, string_1, "servertextnow.xyz", E119B802);
			break;
		case 6:
			result = smethod_51(string_0, D202629B, E119B802);
			break;
		case 8:
			result = smethod_16(string_0, D202629B, E119B802);
			break;
		case 10:
			result = E0383896(string_0, D202629B, E119B802);
			break;
		case 14:
			result = D0A43801(string_0, string_1, E119B802);
			break;
		case 15:
			result = smethod_38(string_0, D202629B, E119B802);
			break;
		case 16:
			result = CF9534A8(string_0, D202629B, E119B802);
			break;
		case 17:
			result = smethod_57(string_0, D202629B, E119B802);
			break;
		case 18:
			result = smethod_39(string_0, string_1, E119B802);
			break;
		case 19:
			result = smethod_58(string_0, D202629B, E119B802);
			break;
		case 21:
			result = AB280003(string_0, D202629B, E119B802);
			break;
		case 23:
			result = B5B60F29(string_0, D202629B, E119B802);
			break;
		case 25:
			result = DDB58F9E(string_0, D202629B, E119B802);
			break;
		case 26:
			result = smethod_63(string_0, D202629B, E119B802);
			break;
		case 27:
			result = A60B99A9(string_0, D202629B, E119B802);
			break;
		case 28:
			result = smethod_40(string_0, D202629B, E119B802);
			break;
		case 29:
			result = smethod_19(string_0, D202629B, E119B802);
			break;
		case 31:
			result = smethod_62(string_0, D202629B, E119B802);
			break;
		case 32:
			result = B697D0B4(string_0, D202629B, E119B802);
			break;
		case 33:
			result = smethod_36(string_0, D202629B, E119B802);
			break;
		case 34:
			result = CE90BDA5(string_0, D202629B, E119B802);
			break;
		case 35:
			result = CD35BB2E(string_0, D202629B, E119B802);
			break;
		case 36:
			result = smethod_20(string_0, D202629B, E119B802);
			break;
		case 39:
			result = smethod_24(string_0, D202629B, E119B802);
			break;
		case 40:
			result = smethod_25(string_0, string_1, E119B802);
			break;
		case 42:
			result = smethod_23(string_0, D202629B, E119B802);
			break;
		case 38:
		case 43:
			result = smethod_26(string_0, D202629B, E119B802);
			break;
		case 12:
		case 45:
			result = smethod_35(string_0, D202629B, E119B802);
			break;
		case 46:
			result = smethod_21(string_0, D202629B, E119B802);
			break;
		case 47:
			result = D2AD0F35(string_0, D202629B, E119B802);
			break;
		case 9:
		case 48:
			result = smethod_27(string_0, D202629B, E119B802);
			break;
		case 49:
			result = smethod_22(string_0, D202629B, E119B802);
			break;
		case 50:
			result = smethod_17(string_0, string_1, E119B802);
			break;
		case 13:
		case 52:
			result = smethod_37(string_0, D202629B, E119B802);
			break;
		case 53:
			result = smethod_18(string_0, D202629B, E119B802);
			break;
		case 30:
		case 41:
		case 54:
			result = smethod_44(string_0, D202629B, E119B802);
			break;
		case 56:
			result = B213C321(string_0, D202629B, E119B802);
			break;
		case 59:
			result = BDB0E637(string_0, D202629B, E119B802);
			break;
		case 61:
			result = CE877486(string_0, D202629B, E119B802);
			break;
		case 62:
			result = A4A14F3A(string_0, D202629B, E119B802);
			break;
		}
		return result;
	}

	private static string smethod_57(string string_0, string string_1, int int_0)
	{
		GClass9 gClass = new GClass9();
		string text = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("https://2ndline.pro/apiv1/ordercheck?apikey=" + string_0 + "&id=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = Regex.Match(jObject["data"]!["message"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text;
	}

	private static string CF9534A8(string string_0, string E89FA204, int DA98F817)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("https://otp282.com/api/getOTPCode/" + string_0 + "/request_id/" + E89FA204);
				JObject jObject = JObject.Parse(json);
				text = jObject["otpcode"]!.ToString();
				if (text == "")
				{
					text = Regex.Match(jObject["message"]!.ToString(), "\\d+").Value;
				}
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= DA98F817 * 1000);
		return text;
	}

	private static string smethod_58(string string_0, string string_1, int F18E1320)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				string json = gClass.method_0("http://hcotp.com/api/v2/getcode?token=" + string_0 + "&requestId=" + string_1);
				JObject jObject = JObject.Parse(json);
				text = jObject["code"]!.ToString();
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount <= F18E1320 * 1000);
		return text;
	}

	internal static void CC1E26B5(int int_0, string A888298E, string DC849201, string string_0)
	{
		switch (int_0)
		{
		case 15:
			smethod_60(A888298E, DC849201);
			break;
		case 12:
			AB8DD530(A888298E, string_0);
			break;
		case 36:
			smethod_59(A888298E, string_0);
			break;
		case 33:
			E223DCB8(A888298E, string_0);
			break;
		case 30:
			smethod_61(A888298E, string_0);
			break;
		}
	}

	public static bool smethod_59(string string_0, string string_1, int int_0 = 120)
	{
		GClass9 gClass = new GClass9();
		try
		{
			string text = gClass.method_0("https://api.usotp.xyz/cancel-request?apikey=" + string_0 + "&id=" + string_1);
			return text.Trim() == "{}";
		}
		catch
		{
		}
		return false;
	}

	public static bool AB8DD530(string D0A7F333, string AB2C6E15, int int_0 = 120)
	{
		GClass9 gClass = new GClass9();
		try
		{
			string json = gClass.method_0("https://api.winmail.shop/phone/cancel?clientId=" + D0A7F333 + "&phoneId=" + AB2C6E15);
			JObject jObject = JObject.Parse(json);
			return jObject["status"]!.ToString() == "canceled";
		}
		catch
		{
		}
		return false;
	}

	public static bool E223DCB8(string string_0, string B20433A6, int BE8A23B1 = 120)
	{
		GClass9 gClass = new GClass9();
		try
		{
			string json = gClass.method_0("https://api.tempsms.co/cancel?api_key=" + string_0 + "&request_id=" + B20433A6);
			JObject jObject = JObject.Parse(json);
			return jObject["status_code"]!.ToString() == "0";
		}
		catch
		{
		}
		return false;
	}

	public static string smethod_60(string B30CF50D, string string_0)
	{
		string result = "";
		new D182BC38();
		string text = GClass6.A9AC3093("ewkKCSJhcGlfa2V5Ijoie2FwaV9rZXl9IiwKCSJhcHBfaWQiOiJ7YXBwX2lkfSIsCiAgICAgICAgIm51bWJlciI6IntudW1iZXJ9Igp9");
		text = text.Replace("{api_key}", B30CF50D);
		text = text.Replace("{app_id}", "9");
		text = text.Replace("{number}", string_0);
		try
		{
			string json = new D182BC38().method_0("https://api.goodotp.xyz/api/huydangky", text, "application/json");
			JObject.Parse(json);
		}
		catch
		{
		}
		return result;
	}

	public static string smethod_61(string D690731A, string D8B84807)
	{
		string result = "";
		GClass9 gClass = new GClass9();
		try
		{
			string json = gClass.method_0("https://ironsim.com/api/session/cancel?token=" + D690731A + "&session=" + D8B84807);
			JObject jObject = JObject.Parse(json);
			result = jObject["success"]!.ToString();
		}
		catch
		{
		}
		return result;
	}

	public static string smethod_62(string D6A85324, string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://sell282.xyz/api/sim/code?api_key=" + D6A85324 + "&code_order=" + string_0);
				JObject jObject = JObject.Parse(text2);
				text = Regex.Match(jObject["data"]!["code"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text;
	}

	public static string B697D0B4(string BBBEAF15, string string_0, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://api.thuesim.app/api/order/" + string_0 + "/" + BBBEAF15);
				JObject jObject = JObject.Parse(text2);
				text = Regex.Match(jObject["content"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text;
	}

	public static string DDB58F9E(string string_0, string A4B7AFA9, int C239648A)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				text2 = gClass.method_0("https://numberotp.co/public/api/gsm/get-order/" + A4B7AFA9 + "/" + string_0);
				JObject jObject = JObject.Parse(text2);
				text = Regex.Match(jObject["content"]!.ToString(), "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < C239648A * 1000);
		return text;
	}

	public static string AB280003(string string_0, string FFAAA336, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				gClass.requestHTTP_0.SetDefaultHeaders(new string[1] { "Authorization: Basic " + string_0 });
				text2 = gClass.method_0("https://zimablue.click/zimablue/getcontent/" + FFAAA336);
				JObject jObject = JObject.Parse(text2);
				text = jObject["otp"]!.ToString();
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text;
	}

	public static string smethod_63(string string_0, string C0B4A314, int int_0)
	{
		string text = "";
		GClass9 gClass = new GClass9();
		string text2 = "";
		int tickCount = Environment.TickCount;
		do
		{
			try
			{
				gClass.requestHTTP_0.SetDefaultHeaders(new string[1] { "Authorization: OTP " + string_0 });
				text2 = gClass.method_0("https://trumotpvn.com/api/v1/order/" + C0B4A314);
				JObject jObject = JObject.Parse(text2);
				text = jObject["data"]!["content"]!.ToString();
				text = Regex.Match(text, "\\d+").Value;
				if (text != "")
				{
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		while (Environment.TickCount - tickCount < int_0 * 1000);
		return text;
	}
}
