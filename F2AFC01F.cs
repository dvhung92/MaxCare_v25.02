using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Newtonsoft.Json.Linq;

internal class F2AFC01F
{
	internal static string smethod_0(int int_0, string string_0, string string_1, string A5A0DC33 = "", int int_1 = 60)
	{
		D182BC38 d182BC = new D182BC38();
		string_0 = string_0.Substring(0, string_0.LastIndexOf("=") + 1) + string_1;
		int tickCount = Environment.TickCount;
		do
		{
			string text = d182BC.DEA5CE91(string_0);
			try
			{
				text = "{\"data\":" + text + "}";
				JObject jObject = JObject.Parse(text);
				int num = jObject["data"].Count() - 1;
				while (num >= 0)
				{
					jObject["data"]![num]!["created_at"]!.ToString();
					string e8329E = jObject["data"]![num]!["body"]!.ToString();
					string text2 = ECA72D1E(e8329E, int_0, A5A0DC33);
					if (!(text2 != ""))
					{
						num--;
						continue;
					}
					return text2;
				}
			}
			catch
			{
			}
			GClass6.smethod_47(3.0);
		}
		while (Environment.TickCount - tickCount < int_1 * 1000);
		return "";
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetOtp(byte[] D8158D99, byte[] byte_0, byte[] byte_1);

	public static string ECA72D1E(string E8329E04, int int_0, string string_0)
	{
		return GClass6.ParseData(GetOtp(GClass6.C2Go(int_0.ToString()), GClass6.C2Go(E8329E04), GClass6.C2Go(string_0)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CheckDonglaomail(byte[] C39E8485);

	public static bool CheckDonglaomail(string D89CBF3C)
	{
		string value = GClass6.ParseData(CheckDonglaomail(GClass6.C2Go(D89CBF3C)));
		bool result = false;
		bool.TryParse(value, out result);
		return result;
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetOtpByDonglaomail(byte[] byte_0, byte[] byte_1, byte[] BE049886, byte[] byte_2, byte[] byte_3, byte[] byte_4, byte[] byte_5);

	public static string BABA6FAA(int A621971F, string string_0, string EE08CFB3, int F197CE94 = 60, string string_1 = "", string string_2 = "")
	{
		string a73158A = GClass21.smethod_0("configGeneral").method_1("txtTokenDonglaomail");
		return GClass6.ParseData(GetOtpByDonglaomail(GClass6.C2Go(A621971F.ToString()), GClass6.C2Go(string_0), GClass6.C2Go(EE08CFB3), GClass6.C2Go(a73158A), GClass6.C2Go(F197CE94.ToString()), GClass6.C2Go(string_1), GClass6.C2Go(string_2)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CheckUnlimitMail(byte[] byte_0);

	public static bool CheckUnlimitMail(string E611EF91)
	{
		string value = GClass6.ParseData(CheckUnlimitMail(GClass6.C2Go(E611EF91)));
		bool result = false;
		bool.TryParse(value, out result);
		return result;
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetOtpByUnlimitMail(byte[] byte_0, byte[] A291CA23, byte[] F8183116, byte[] byte_1, byte[] byte_2, byte[] C1955C2C, byte[] BC16970E);

	public static string smethod_5(int int_0, string string_0, string E6B56CB2, int D92E65B0 = 60, string F438828A = "", string string_1 = "")
	{
		string a73158A = GClass21.smethod_0("configGeneral").method_1("txtTokenUnlimitMail");
		return GClass6.ParseData(GetOtpByUnlimitMail(GClass6.C2Go(int_0.ToString()), GClass6.C2Go(string_0), GClass6.C2Go(E6B56CB2), GClass6.C2Go(a73158A), GClass6.C2Go(D92E65B0.ToString()), GClass6.C2Go(F438828A), GClass6.C2Go(string_1)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CreateUnlimitMail(byte[] B99C83B9, byte[] BB8AE318, byte[] byte_0);

	public static string CCB803B5(string string_0, string string_1)
	{
		string a73158A = GClass21.smethod_0("configGeneral").method_1("txtTokenUnlimitMail");
		return GClass6.ParseData(CreateUnlimitMail(GClass6.C2Go(string_0), GClass6.C2Go(string_1), GClass6.C2Go(a73158A)));
	}

	public static string CreateMailtm(string string_0, string string_1)
	{
		return "";
		//return GClass6.ParseData(CreateMailtm(GClass6.C2Go(string_0), GClass6.C2Go(string_1)));
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetOtpGenerator(byte[] byte_0, byte[] FF961D87, byte[] byte_1, byte[] A1BEDC02, byte[] A81C9529);

	public static string E0853D99(int int_0, string FE3E8D20, int int_1, string F4ADD887, string string_0)
	{
		return GClass6.ParseData(GetOtpGenerator(GClass6.C2Go(int_0.ToString()), GClass6.C2Go(FE3E8D20), GClass6.C2Go(int_1.ToString()), GClass6.C2Go(F4ADD887), GClass6.C2Go(string_0)));
	}

	public static string smethod_10(string string_0)
	{
		string text = GClass6.smethod_65((from string_0q in Class21.smethod_2()
			orderby Guid.NewGuid()
			select string_0q).First() + (from string_0w in Class21.smethod_4()
			orderby Guid.NewGuid()
			select string_0w).First()).Replace(" ", "").ToLower() + GClass6.smethod_45(6);
		return text + "@" + string_0;
	}

	public static string GetOtpFromEmail(int type, string mail, string passmail, string refresh_token, int timeOut, string uid, string oldOtp)
	{
		string text = "";
        if (MaxCareLibPro.Common.Check1secMail(mail))
        {
            text = MaxCareLibPro.Common.GetOtp1secMail(type, mail, uid);
        }
		else if (CheckDonglaomail(mail))
		{
			text = BABA6FAA(type, mail, passmail, timeOut, uid, oldOtp);
		}
		else if (MaxCareLibPro.Hotmail9.CheckHotmail9(mail))
		{
            text = MaxCareLibPro.Hotmail9.GetOtpMailhotmail9(type, mail, passmail, uid);
        }
		else if (CheckUnlimitMail(mail))
		{
			text = smethod_5(type, mail, passmail, timeOut, uid, oldOtp);
		}
		else if (GClass6.smethod_72(mail, GClass21.smethod_0("configGeneral").method_3("txtGeneratorDomain")) != "")
		{
			text = E0853D99(type, mail, timeOut, uid, oldOtp);
		}
		else
		{
			if (passmail == "" && refresh_token == "")
			{
				return "empty_pass_email";
			}
			if (refresh_token != "")
			{
				text = F70BFBB6.smethod_5(type, mail, refresh_token, timeOut, uid, oldOtp);
                if (text == "" || text == "fail")
                {
                    text = MaxCareLibPro.Common.getOtpHotmail(type, mail, refresh_token, uid);
                }
            }
			if (text == "" || text == "fail")
			{
				text = F70BFBB6.B3A1051B(type, mail, passmail, timeOut, uid, oldOtp);
				if (text == "fail" && refresh_token != "")
				{
					text = "";
				}
			}
		}
		if (text == "")
		{
			text = oldOtp;
		}
		return text;
	}
}
