using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

public class F70BFBB6
{
	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr CheckConnectImap(byte[] D99D4B18, byte[] byte_0);

	public static bool smethod_0(string string_0, string string_1, string F42BF20A)
	{
		if (F42BF20A != "")
		{
			string text = MaxCareLibPro.Common.getAccessTokenHotmail(F42BF20A, "", 0);
			if (text != "")
			{
				try
				{
					using ImapClient imapClient = new ImapClient();
					imapClient.Connect("outlook.office365.com", 993, SecureSocketOptions.SslOnConnect);
					imapClient.Authenticate(new SaslMechanismOAuth2(string_0, text));
					imapClient.Inbox.Open(FolderAccess.ReadWrite);
					_ = imapClient.Inbox.Count;
					imapClient.Disconnect(quit: true);
					return true;
				}
				catch (Exception)
				{
				}
			}
		}
		string value = GClass6.ParseData(CheckConnectImap(GClass6.C2Go(string_0), GClass6.C2Go(string_1)));
		bool result = false;
		bool.TryParse(value, out result);
		return result;
	}

	public static string B3A1051B(int int_0, string string_0, string C2A69905, int int_1, string B48FDBB6, string string_1)
	{
		string text = "";
		try
		{
			if (int_0 == 5)
			{
				int_0 = 4;
			}
			int tickCount = Environment.TickCount;
			do
			{
				text = smethod_6(int_0, string_0, C2A69905, B48FDBB6, string_1);
				if (!text.Contains("error"))
				{
					if (!(text != ""))
					{
						GClass6.smethod_47(1.0);
						continue;
					}
					break;
				}
				text = "fail";
				break;
			}
			while (Environment.TickCount - tickCount < int_1 * 1000);
		}
		catch
		{
		}
		if (text == "fail")
		{
			string text2 = smethod_1(string_0, C2A69905);
			if (text2 != "")
			{
				text = GetOtpHotmailByCookie(int_0, string_0, text2, int_1, B48FDBB6, string_1);
			}
		}
		return text;
	}

	public static string GetOtpHotmailByCookie(int type, string email, string cookie, int F2AB3A35 = 60, string uidFb = "", string string_2 = "")
	{
        return MaxCareLibPro.Common.GetOtpHotmailByCookie(type, cookie, uidFb, "", 0);
        //return GClass6.ParseData(GetOtpHotmailByCookie(GClass6.C2Go(type.ToString()), GClass6.C2Go(email), GClass6.C2Go(cookie), GClass6.C2Go(F2AB3A35.ToString()), GClass6.C2Go(uidFb), GClass6.C2Go(string_2)));
    }

	public static string smethod_1(string string_0, string B8B080B8, string C2BA442D = "", int EAB6BB2D = 0)
	{
		string text = "";
		int num = 3;
		do
		{
			num--;
			if (num >= 0)
			{
				D182BC38 d182BC = new D182BC38("", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36", C2BA442D, EAB6BB2D);
				try
				{
					string input = d182BC.DEA5CE91("https://outlook.live.com/owa/?nlp=1");
					string value = Regex.Match(input, "name=\"PPFT\" id=\"i0327\" value=\"(.*?)\"").Groups[1].Value;
					string value2 = Regex.Match(input, "urlPostMsa:'(.*?)'").Groups[1].Value;
					string string_ = value2;
					List<KeyValuePair<string, string>> cABCA = new List<KeyValuePair<string, string>>
					{
						new KeyValuePair<string, string>("ps", "2"),
						new KeyValuePair<string, string>("psRNGCDefaultType", ""),
						new KeyValuePair<string, string>("psRNGCEntropy", ""),
						new KeyValuePair<string, string>("psRNGCSLK", ""),
						new KeyValuePair<string, string>("canary", ""),
						new KeyValuePair<string, string>("ctx", ""),
						new KeyValuePair<string, string>("hpgrequestid", ""),
						new KeyValuePair<string, string>("PPFT", value),
						new KeyValuePair<string, string>("PPSX", "Passp"),
						new KeyValuePair<string, string>("NewUser", "1"),
						new KeyValuePair<string, string>("FoundMSAs", ""),
						new KeyValuePair<string, string>("fspost", "0"),
						new KeyValuePair<string, string>("i21", "0"),
						new KeyValuePair<string, string>("CookieDisclosure", "0"),
						new KeyValuePair<string, string>("IsFidoSupported", "1"),
						new KeyValuePair<string, string>("isSignupPost", "0"),
						new KeyValuePair<string, string>("isRecoveryAttemptPost", "0"),
						new KeyValuePair<string, string>("i13", "0"),
						new KeyValuePair<string, string>("login", string_0),
						new KeyValuePair<string, string>("loginfmt", string_0),
						new KeyValuePair<string, string>("type", "11"),
						new KeyValuePair<string, string>("LoginOptions", "3"),
						new KeyValuePair<string, string>("lrt", ""),
						new KeyValuePair<string, string>("lrtPartition", ""),
						new KeyValuePair<string, string>("hisRegion", ""),
						new KeyValuePair<string, string>("hisScaleUnit", ""),
						new KeyValuePair<string, string>("passwd", B8B080B8)
					};
					string string_2 = smethod_2(cABCA);
					input = d182BC.method_0(string_, string_2);
					value = Regex.Match(input, "sFT:'(.*?)'").Groups[1].Value;
					string value3 = Regex.Match(input, "urlPost:'(.*?route.*?)'").Groups[1].Value;
					value2 = value3;
					string string_3 = value2;
					List<KeyValuePair<string, string>> cABCA2 = new List<KeyValuePair<string, string>>
					{
						new KeyValuePair<string, string>("LoginOptions", "1"),
						new KeyValuePair<string, string>("type", "28"),
						new KeyValuePair<string, string>("ctx", ""),
						new KeyValuePair<string, string>("hpgrequestid", ""),
						new KeyValuePair<string, string>("PPFT", value),
						new KeyValuePair<string, string>("canary", "")
					};
					string string_4 = smethod_2(cABCA2);
					input = d182BC.method_0(string_3, string_4);
					text = d182BC.D2B76BA5();
					string value4 = Regex.Match(text, "MSPCID=(.*?);").Groups[1].Value;
					string value5 = Regex.Match(input, "id=\"NAP\" value=\"(.*?)\"").Groups[1].Value;
					string value6 = Regex.Match(input, "id=\"ANON\" value=\"(.*?)\"").Groups[1].Value;
					string value7 = Regex.Match(input, "id=\"ANONExp\" value=\"(.*?)\"").Groups[1].Value;
					string value8 = Regex.Match(input, "id=\"t\" value=\"(.*?)\"").Groups[1].Value;
					string value9 = Regex.Match(input, "id=\"NAPExp\" value=\"(.*?)\"").Groups[1].Value;
					string value10 = Regex.Match(input, "action=\"(.*?)\"").Groups[1].Value;
					string string_5 = value10;
					List<KeyValuePair<string, string>> cABCA3 = new List<KeyValuePair<string, string>>
					{
						new KeyValuePair<string, string>("NAPExp", value9),
						new KeyValuePair<string, string>("wbids", "0"),
						new KeyValuePair<string, string>("pprid", value4),
						new KeyValuePair<string, string>("wbid", "MSFT"),
						new KeyValuePair<string, string>("NAP", value5),
						new KeyValuePair<string, string>("ANON", value6),
						new KeyValuePair<string, string>("ANONExp", value7),
						new KeyValuePair<string, string>("t", value8)
					};
					string string_6 = smethod_2(cABCA3);
					input = d182BC.method_0(string_5, string_6);
				}
				catch (Exception)
				{
					return "";
				}
				text = d182BC.D2B76BA5();
				continue;
			}
			return "";
		}
		while (!text.Contains("X-OWA-CANARY"));
		return text;
	}

	public static string smethod_2(List<KeyValuePair<string, string>> CABCA713)
	{
		return string.Join("&", CABCA713.Select((KeyValuePair<string, string> keyValuePair_0) => WebUtility.UrlEncode(keyValuePair_0.Key) + "=" + WebUtility.UrlEncode(keyValuePair_0.Value)));
	}

	public static string smethod_3(string string_0, string CC130011 = "", int int_0 = 0)
	{
		try
		{
			D182BC38 d182BC = new D182BC38(string_0, "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0.0.0 Safari/537.36", CC130011, int_0);
			try
			{
				string text = "9e5f94bc-e8a4-4e73-b8be-63364c29d753";
				string text2 = "https://login.microsoftonline.com/common/oauth2/v2.0/authorize?client_id=" + text + "&response_type=code&redirect_uri=https%3A%2F%2Flocalhost%2F&response_mode=query&scope=offline_access https://outlook.office.com/IMAP.AccessAsUser.All https://outlook.office.com/POP.AccessAsUser.All https://outlook.office.com/EWS.AccessAsUser.All https://outlook.office.com/SMTP.Send&state=PvCYEqIiGX";
				string text3 = d182BC.DEA5CE91(text2);
				if (!text3.Contains("urlGitHubFed"))
				{
					text3 = d182BC.DEA5CE91(text2 + "&sso_reload=true");
				}
				text2 = Regex.Unescape(Regex.Match(text3, "\"urlGitHubFed\":\"(.*?)\"").Groups[1].Value).Replace("&jshs=0&idp_hint=github.com", "&jshs=-1&jsh=&jshp=");
				if (text2 == "")
				{
					return "";
				}
				string text4 = "";
				string text5 = "";
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				try
				{
					text3 = d182BC.DEA5CE91(text2);
					if (text3.Contains("form name=\"fmHF\""))
					{
						text2 = Regex.Match(text3, "action=\"(.*?)\"").Groups[1].Value;
						list = new List<KeyValuePair<string, string>>
						{
							new KeyValuePair<string, string>("rd", Regex.Match(text3, "name=\"rd\" id=\"rd\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("avp", Regex.Match(text3, "name=\"avp\" id=\"avp\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("pprid", Regex.Match(text3, "name=\"pprid\" id=\"pprid\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("ipt", Regex.Match(text3, "name=\"ipt\" id=\"ipt\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("uaid", Regex.Match(text3, "name=\"uaid\" id=\"uaid\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("client_id", Regex.Match(text3, "name=\"client_id\" id=\"client_id\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("scope", Regex.Match(text3, "name=\"scope\" id=\"scope\" value=\"(.*?)\"").Groups[1].Value)
						};
						text5 = smethod_2(list);
						text3 = d182BC.method_0(text2, text5);
						list = new List<KeyValuePair<string, string>>
						{
							new KeyValuePair<string, string>("canary", Regex.Match(text3, "name=\"canary\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("client_id", Regex.Match(text3, "name=\"client_id\" value=\"(.*?)\"").Groups[1].Value),
							new KeyValuePair<string, string>("scope", Regex.Match(text3, "name=\"scope\" value=\"(.*?)\"").Groups[1].Value.Replace("&#32;", " ")),
							new KeyValuePair<string, string>("cscope", ""),
							new KeyValuePair<string, string>("ucaction", "Yes")
						};
						text5 = smethod_2(list);
						text3 = d182BC.method_0(text2, text5);
					}
					if (d182BC.method_4().Contains("localhost/?code="))
					{
						text4 = GClass6.A180121F(d182BC.method_4(), "code=(.*?)&");
					}
					if (text4 == "")
					{
						text3 = d182BC.DEA5CE91(d182BC.method_4());
					}
				}
				catch (Exception)
				{
					if (d182BC.method_4().Contains("localhost/?code="))
					{
						text4 = GClass6.A180121F(d182BC.method_4(), "code=(.*?)&");
					}
				}
				if (text4 == "")
				{
					return "";
				}
				text2 = "https://login.microsoftonline.com/common/oauth2/v2.0/token";
				list = new List<KeyValuePair<string, string>>
				{
					new KeyValuePair<string, string>("client_id", text),
					new KeyValuePair<string, string>("code", text4),
					new KeyValuePair<string, string>("redirect_uri", "https://localhost/"),
					new KeyValuePair<string, string>("grant_type", "authorization_code")
				};
				text5 = smethod_2(list);
				text3 = d182BC.method_0(text2, text5);
				string value = Regex.Match(text3, "\"refresh_token\":\"(.*?)\"").Groups[1].Value;
				return value + "|" + text;
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	public static string smethod_5(int int_0, string AA841283, string B4A5D5AD, int C3B75191 = 60, string F42BAB14 = "", string ECBBF0A6 = "")
	{
		string text = MaxCareLibPro.Common.getAccessTokenHotmail(B4A5D5AD, "", 0);
		if (text == "")
		{
			return "";
		}
		string text2 = "";
		try
		{
			using ImapClient imapClient = new ImapClient();
			imapClient.Connect("outlook.office365.com", 993, SecureSocketOptions.SslOnConnect);
			imapClient.Authenticate(new SaslMechanismOAuth2(AA841283, text));
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!E638E032.smethod_3())
				{
					imapClient.Inbox.Open(FolderAccess.ReadWrite);
					int count = imapClient.Inbox.Count;
					IList<IMessageSummary> list = imapClient.Inbox.Fetch(0, count - 1, MessageSummaryItems.Envelope | MessageSummaryItems.Flags);
					for (int num = list.Count - 1; num >= 0; num--)
					{
						IMessageSummary messageSummary = list[num];
						if (messageSummary.Flags.HasValue && messageSummary.Flags.Value.HasFlag(MessageFlags.Seen))
						{
							break;
						}
						imapClient.Inbox.AddFlags(messageSummary.Index, MessageFlags.Seen, silent: true);
						DateTime localDateTime = messageSummary.Envelope.Date.Value.LocalDateTime;
						int days = DateTime.Now.Subtract(localDateTime).Days;
						if (days > 1)
						{
							break;
						}
						string text3 = messageSummary.Envelope.From.ToString();
						List<string> list2 = new List<string> { "security@facebookmail.com", "security@account.meta.com" };
						switch (int_0)
						{
						case 7:
							list2 = new List<string> { "noreply@account.tiktok.com" };
							break;
						case 8:
							list2 = new List<string> { "account-security-noreply@accountprotection.microsoft.com" };
							break;
						case 9:
							list2 = new List<string> { "noreply@telegram.org" };
							break;
						case 10:
							list2 = new List<string> { "noreply@walletbot.net" };
							break;
						}
						bool flag = false;
						foreach (string item in list2)
						{
							if (text3.Contains(item))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							continue;
						}
						MimeMessage message = imapClient.Inbox.GetMessage(messageSummary.Index);
						string e8329E = message.HtmlBody ?? message.TextBody ?? "";
						text2 = F2AFC01F.ECA72D1E(e8329E, int_0, F42BAB14);
						if (text2 == "")
						{
							continue;
						}
						if (!(text2 != ECBBF0A6))
						{
							text2 = "";
							continue;
						}
						goto end_IL_0032;
					}
					if (Environment.TickCount - tickCount <= C3B75191 * 1000)
					{
						GClass6.smethod_47(3.0);
						continue;
					}
				}
				imapClient.Disconnect(quit: true);
				break;
			}
			end_IL_0032:;
		}
		catch (Exception)
		{
			if (text2 == "")
			{
				text2 = "fail";
			}
		}
		return text2;
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr ConnectImap(byte[] byte_0, byte[] byte_1, byte[] byte_2, byte[] C4379284, byte[] D2BA4029);

	public static string smethod_6(int E8155E04, string FF9CDC89, string string_0, string D619070A, string string_1)
	{
		return GClass6.ParseData(ConnectImap(GClass6.C2Go(FF9CDC89), GClass6.C2Go(string_0), GClass6.C2Go(E8155E04.ToString()), GClass6.C2Go(D619070A), GClass6.C2Go(string_1)));
	}
}
