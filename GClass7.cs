using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

public class GClass7
{
	public static void smethod_0(A00DA00E a00DA00E_0, List<string> list_0)
	{
		List<string> list = new List<string>();
		int num = a00DA00E_0.F9AC8B01("textarea");
		string text = "";
		for (int i = 0; i < num; i++)
		{
			if (list.Count == 0)
			{
				list = GClass6.FF1E10BB(list_0);
			}
			text = list[E638E032.random_0.Next(0, list.Count)];
			text = GClass6.C61F4EB9(text);
			list.Remove(text);
			a00DA00E_0.DC108C3D("textarea|" + i);
			a00DA00E_0.method_41(1, 2);
			a00DA00E_0.D4AB1315("textarea|" + i, text);
			a00DA00E_0.method_41(1, 2);
		}
	}

	public static string smethod_1(A00DA00E D0AE1A01)
	{
		string text = D0AE1A01.method_16("var x='';document.querySelectorAll('[property=\"og:title\"]').length>0&&(x=document.querySelector('[property=\"og:title\"]').getAttribute('content')),''==x&&document.querySelectorAll('[data-gt] a').length>0&&(x=document.querySelector('[data-gt] a').innerText),''==x&&document.querySelectorAll('.actor').length>0&&(x=document.querySelector('.actor').innerText), x+''; return x;").ToString();
		if (text == "")
		{
			text = D0AE1A01.method_16("return document.title").ToString().Split('-', '|')[0].Trim();
		}
		return text;
	}

	public static string smethod_2(A00DA00E CAB12E8A)
	{
		return CAB12E8A.method_16("var x='';document.querySelectorAll('.overflowText').length>0&&(x=document.querySelector('.overflowText').innerText), x+''; return x;").ToString();
	}

	public static int smethod_3(A00DA00E a00DA00E_0)
	{
		try
		{
			if (a00DA00E_0 == null)
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num = 30;
			do
			{
				if (!a00DA00E_0.method_3())
				{
					string text = a00DA00E_0.method_13();
					if (!text.StartsWith(a00DA00E_0.FE3D0D9B("https://mobile.facebook.com/home.php", text)) && !(text == a00DA00E_0.FE3D0D9B("https://mobile.facebook.com", text)))
					{
						if (!a00DA00E_0.F51C9FAA("#feed_jewel a"))
						{
							a00DA00E_0.method_14("https://mobile.facebook.com/home.php");
						}
						if (a00DA00E_0.method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
						{
							a00DA00E_0.method_17("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
							if (a00DA00E_0.method_28("#qf_skip_dialog_skip_link", 5.0))
							{
								a00DA00E_0.method_17("#qf_skip_dialog_skip_link");
							}
						}
						a00DA00E_0.method_40(1.0);
						continue;
					}
					return 1;
				}
				return -2;
			}
			while (Environment.TickCount - tickCount < num * 1000);
		}
		catch
		{
		}
		return 0;
	}

	public static int smethod_4(A00DA00E a00DA00E_0)
	{
		try
		{
			if (a00DA00E_0 != null)
			{
				if (a00DA00E_0.method_3())
				{
					return -2;
				}
				a00DA00E_0.method_14("https://mobile.facebook.com/watch/?ref=bookmarks");
				a00DA00E_0.method_59();
			}
		}
		catch
		{
		}
		return 0;
	}

	public static int B3B17D37(A00DA00E a00DA00E_0)
	{
		a00DA00E_0.method_14("https://mobile.facebook.com/messages/?folder=unread&ref=bookmarks");
		return 1;
	}

	public static int B11AD089(A00DA00E D5A773A3)
	{
		try
		{
			if (D5A773A3 != null)
			{
				D5A773A3.method_14("https://mobile.facebook.com/browse/birthdays/");
				D5A773A3.method_41(2, 5);
				return 1;
			}
		}
		catch
		{
		}
		return 0;
	}

	public static string smethod_5(A00DA00E DA3DBC36, string string_0, string string_1 = "https://www.facebook.com")
	{
		try
		{
			DA3DBC36.method_14(string_1);
			DA3DBC36.B524A80C(string_0);
			DA3DBC36.F49F5326();
			return DA3DBC36.D2B02E36().ToString() ?? "";
		}
		catch
		{
		}
		return "0";
	}

	public static string C11826A9(A00DA00E A69BF191, string string_0)
	{
		string result = "";
		try
		{
			if (!A69BF191.method_13().Contains("https://graph.facebook.com/"))
			{
				A69BF191.method_14("https://graph.facebook.com/");
			}
			string json = A69BF191.method_16("async function RequestGet() { var output = ''; try { var response = await fetch('https://graph.facebook.com/me?fields=id,birthday,name&access_token=" + string_0 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestGet(); return c;");
			JObject jObject = JObject.Parse(json);
			return jObject["id"]!.ToString() + "|" + jObject["birthday"]!.ToString() + "|" + jObject["name"]!.ToString();
		}
		catch
		{
		}
		return result;
	}

	public static List<string> A6173B0E(A00DA00E B5229930)
	{
		List<string> list = new List<string>();
		try
		{
			if (!B5229930.method_13().Contains("https://mbasic.facebook.com/"))
			{
				B5229930.method_14("https://mbasic.facebook.com/");
			}
			string input = B5229930.method_16("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://mbasic.facebook.com/messages/'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
			int num = 1;
			string text = "";
			string text2 = "";
			do
			{
				MatchCollection matchCollection = Regex.Matches(input, "#fua\">(.*?)<");
				for (int i = 0; i < matchCollection.Count; i++)
				{
					try
					{
						text2 = matchCollection[i].Groups[1].Value.Replace("\"", "");
						text2 = WebUtility.HtmlDecode(text2);
						if (!list.Contains(text2))
						{
							list.Add(text2);
						}
					}
					catch
					{
					}
				}
				text = Regex.Match(input, "/messages/.pageNum=(.*?)\"").Value.Replace("amp;", "");
				input = B5229930.method_16("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://mbasic.facebook.com" + text + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
				num++;
			}
			while (num < 5 && text != "");
		}
		catch
		{
		}
		return list;
	}

	public static List<string> smethod_6(A00DA00E a00DA00E_0, int int_0)
	{
		List<string> list = new List<string>();
		try
		{
			if (!a00DA00E_0.method_13().Contains("https://mbasic.facebook.com/"))
			{
				a00DA00E_0.method_14("https://mbasic.facebook.com/");
			}
			string format = "https://mbasic.facebook.com/{0}/allactivity/?category_key=commentscluster&timestart={1}&timeend={2}";
			string text = a00DA00E_0.method_16("return (document.cookie + ';').match(new RegExp('c_user=(.*?);'))[1]").ToString();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			MatchCollection matchCollection = null;
			List<string> list2 = new List<string>();
			for (int i = 0; i < int_0; i++)
			{
				DateTime dateTime = DateTime.Now.AddMonths(2 - i);
				DateTime dateTime2 = DateTime.Now.AddMonths(1 - i);
				text2 = GClass6.E386D9BE(new DateTime(dateTime.Year, dateTime.Month, 1)).ToString();
				text3 = GClass6.E386D9BE(new DateTime(dateTime2.Year, dateTime2.Month, 1)).ToString();
				text4 = string.Format(format, text, text2, text3);
				list2.Add(text4);
			}
			for (int j = 0; j < list2.Count; j++)
			{
				text4 = list2[j];
				bool flag = false;
				do
				{
					flag = false;
					text5 = a00DA00E_0.method_46(text4);
					text5 = WebUtility.HtmlDecode(text5);
					matchCollection = Regex.Matches(text5, "<span>(.*?)</h4>");
					for (int k = 0; k < matchCollection.Count; k++)
					{
						string value = matchCollection[k].Groups[1].Value;
						value = value.Substring(0, value.LastIndexOf('<'));
						MatchCollection matchCollection2 = Regex.Matches(value, "<(.*?)>");
						for (int l = 0; l < matchCollection2.Count; l++)
						{
							value = value.Replace(matchCollection2[l].Value, "");
						}
						if (value != "" && !list.Contains(value))
						{
							list.Add(value);
						}
					}
					if (Regex.IsMatch(text5, "/" + text + "/allactivity/\\?category_key=commentscluster&timeend(.*?)\""))
					{
						text4 = "https://mbasic.facebook.com" + Regex.Match(text5, "/" + text + "/allactivity/\\?category_key=commentscluster&timeend(.*?)\"").Value.Replace("\"", "");
						flag = true;
					}
				}
				while (flag);
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<string> smethod_7(A00DA00E C009A1A5, string string_0, string string_1, string string_2, int int_0 = 20)
	{
		List<string> list = new List<string>();
		try
		{
			if (!C009A1A5.method_13().Contains("https://graph.facebook.com/"))
			{
				C009A1A5.method_14("https://graph.facebook.com/");
			}
			string text = C009A1A5.method_16("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://graph.facebook.com/" + string_0 + "/photos?fields=images&limit=" + int_0 + "&access_token=" + string_2 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
			JObject jObject = JObject.Parse(text);
			int num = 0;
			if (jObject != null && text.Contains("images"))
			{
				for (int i = 0; i < jObject["data"].Count(); i++)
				{
					num = jObject["data"]![i]!["images"].ToList().Count - 1;
					list.Add(string_0 + "*" + string_1 + "*" + jObject["data"]![i]!["images"]![num]!["source"]?.ToString() + "|" + jObject["data"]![i]!["images"]![num]!["width"]?.ToString() + "|" + jObject["data"]![i]!["images"]![num]!["height"]);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<string> F31BCA3B(A00DA00E a00DA00E_0)
	{
		_ = a00DA00E_0.String_4;
		List<string> result = new List<string>();
		try
		{
			string input = a00DA00E_0.method_46("https://mbasic.facebook.com/pages/?viewallpywo=1");
			List<string> list = new List<string>();
			MatchCollection matchCollection = Regex.Matches(input, "page_suggestion_(\\d+)\"");
			foreach (Match item in matchCollection)
			{
				list.Add(item.Groups[1].Value);
			}
			List<string> list2 = new List<string>();
			matchCollection = Regex.Matches(input, "id=(\\d+)&");
			foreach (Match item2 in matchCollection)
			{
				list2.Add(item2.Groups[1].Value);
			}
			result = list.Except(list2).ToList();
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static List<string> smethod_8(A00DA00E a00DA00E_0, bool bool_0 = false)
	{
		List<string> list = new List<string>();
		try
		{
			string propertyName = a00DA00E_0.method_36();
			string text = a00DA00E_0.method_37();
			if (!a00DA00E_0.method_13().Contains("https://www.facebook.com/api/graphql"))
			{
				a00DA00E_0.method_14("https://www.facebook.com/api/graphql");
			}
			string json = a00DA00E_0.method_16("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				try
				{
					string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
					if (bool_0)
					{
						if (GClass6.smethod_63(text2))
						{
							list.Add(text2);
						}
					}
					else
					{
						list.Add(text2);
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
		if (list.Count == 0)
		{
			try
			{
				string text3 = a00DA00E_0.method_76();
				if (!a00DA00E_0.method_13().Contains("https://graph.facebook.com/"))
				{
					a00DA00E_0.method_14("https://graph.facebook.com/");
				}
				string json2 = a00DA00E_0.method_16("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://graph.facebook.com/me/friends?limit=5000&fields=name&access_token=" + text3 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
				JObject jObject2 = JObject.Parse(json2);
				for (int j = 0; j < jObject2["data"].Count(); j++)
				{
					try
					{
						string text4 = jObject2["data"]![j]!["name"]!.ToString();
						if (bool_0)
						{
							if (GClass6.smethod_63(text4))
							{
								list.Add(text4);
							}
						}
						else
						{
							list.Add(text4);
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
		}
		return list;
	}

	public static string smethod_9(A00DA00E D2837B38)
	{
		return "";
	}
}
