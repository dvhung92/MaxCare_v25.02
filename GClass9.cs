using System;
using System.Linq;
using System.Net;
using System.Text;
using HttpRequest;

public class GClass9
{
	internal RequestHTTP requestHTTP_0;

	internal string CC0A8C00;

	internal string C1B7592E;

	public GClass9(string string_0 = "", string D716420E = "", string DA382F2F = "", int A006D69C = 0)
	{
		if (D716420E == "")
		{
			CC0A8C00 = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36";
		}
		else
		{
			CC0A8C00 = D716420E;
		}
		requestHTTP_0 = new RequestHTTP();
		requestHTTP_0.SetSSL(SecurityProtocolType.Tls12);
		requestHTTP_0.SetKeepAlive(k: true);
		requestHTTP_0.SetDefaultHeaders(new string[2]
		{
			"content-type: text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8",
			"user-agent: " + CC0A8C00
		});
		if (string_0 != "")
		{
			E932B793(string_0);
		}
		C1B7592E = DA382F2F;
	}

	public string method_0(string C12CE101)
	{
		if (C1B7592E != "")
		{
			if (C1B7592E.Contains(":"))
			{
				return requestHTTP_0.Request("GET", C12CE101, null, null, autoredrirect: true, new WebProxy(C1B7592E.Split(':')[0], Convert.ToInt32(C1B7592E.Split(':')[1]))).ToString();
			}
			return requestHTTP_0.Request("GET", C12CE101, null, null, autoredrirect: true, new WebProxy("127.0.0.1", Convert.ToInt32(C1B7592E))).ToString();
		}
		return requestHTTP_0.Request("GET", C12CE101).ToString();
	}

	public string AAB44086(string D222CF2E, string CFB2982F = "")
	{
		if (C1B7592E != "")
		{
			if (C1B7592E.Contains(":"))
			{
				return requestHTTP_0.Request("POST", D222CF2E, null, Encoding.ASCII.GetBytes(CFB2982F), autoredrirect: true, new WebProxy(C1B7592E.Split(':')[0], Convert.ToInt32(C1B7592E.Split(':')[1]))).ToString();
			}
			return requestHTTP_0.Request("POST", D222CF2E, null, Encoding.ASCII.GetBytes(CFB2982F), autoredrirect: true, new WebProxy("127.0.0.1", Convert.ToInt32(C1B7592E))).ToString();
		}
		return requestHTTP_0.Request("POST", D222CF2E, null, Encoding.ASCII.GetBytes(CFB2982F)).ToString();
	}

	public void E932B793(string string_0)
	{
		string[] array = string_0.Split(';');
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split('=');
			if (array3.Count() > 1)
			{
				try
				{
					text = text + array3[0] + "=" + array3[1] + ";";
				}
				catch
				{
				}
			}
		}
		requestHTTP_0.SetDefaultHeaders(new string[3]
		{
			"content-type: text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8;charset=UTF-8",
			"user-agent: " + CC0A8C00,
			"cookie: " + text
		});
	}

	public string method_1()
	{
		return requestHTTP_0.GetCookiesString();
	}
}
