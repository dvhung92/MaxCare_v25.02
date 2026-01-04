using System;
using System.IO;
using System.Linq;
using System.Net;
using xNet;

public class D182BC38
{
	internal xNet.HttpRequest httpRequest_0;

	public D182BC38(string string_0 = "", string A4213AAD = "", string string_1 = "", int int_0 = 0)
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		if (A4213AAD == "")
		{
			A4213AAD = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36";
		}
		httpRequest_0 = new xNet.HttpRequest
		{
			KeepAlive = true,
			AllowAutoRedirect = true,
			Cookies = new CookieDictionary(),
			UserAgent = A4213AAD
		};
		httpRequest_0.AddHeader("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8");
		httpRequest_0.AddHeader("Accept-Language", "en-US,en;q=0.9");
		httpRequest_0.AddHeader("sec-fetch-site", "same-origin");
		if (string_0 != "")
		{
			method_3(string_0);
		}
		if (!(string_1 != ""))
		{
			return;
		}
		switch (string_1.Split(':').Count())
		{
		case 1:
			if (int_0 == 0)
			{
				httpRequest_0.Proxy = HttpProxyClient.Parse("127.0.0.1:" + string_1);
			}
			else
			{
				httpRequest_0.Proxy = Socks5ProxyClient.Parse("127.0.0.1:" + string_1);
			}
			break;
		case 2:
			if (int_0 == 0)
			{
				httpRequest_0.Proxy = HttpProxyClient.Parse(string_1);
			}
			else
			{
				httpRequest_0.Proxy = Socks5ProxyClient.Parse(string_1);
			}
			break;
		case 4:
			if (int_0 == 0)
			{
				httpRequest_0.Proxy = new HttpProxyClient(string_1.Split(':')[0], Convert.ToInt32(string_1.Split(':')[1]), string_1.Split(':')[2], string_1.Split(':')[3]);
			}
			else
			{
				httpRequest_0.Proxy = new Socks5ProxyClient(string_1.Split(':')[0], Convert.ToInt32(string_1.Split(':')[1]), string_1.Split(':')[2], string_1.Split(':')[3]);
			}
			break;
		case 3:
			break;
		}
	}

	public string DEA5CE91(string string_0)
	{
		for (int i = 0; i < 5 && !E638E032.smethod_3(); i++)
		{
			try
			{
				httpRequest_0.AddHeader("sec-fetch-site", "same-origin");
				return httpRequest_0.Get(string_0).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(httpRequest_0.Response.ToString()))
					{
						text = httpRequest_0.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public byte[] A63FB236(string E086BD94)
	{
		try
		{
			return httpRequest_0.Get(E086BD94).ToBytes();
		}
		catch (Exception)
		{
			return httpRequest_0.Response.ToBytes();
		}
	}

	public string method_0(string string_0, string string_1 = "", string DDB52D9F = "application/x-www-form-urlencoded")
	{
		for (int i = 0; i < 5 && !E638E032.smethod_3(); i++)
		{
			try
			{
				httpRequest_0.AddHeader("sec-fetch-site", "same-origin");
				if (string_1 == "" || DDB52D9F == "")
				{
					return httpRequest_0.Post(string_0).ToString();
				}
				return httpRequest_0.Post(string_0, string_1, DDB52D9F).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(httpRequest_0.Response.ToString()))
					{
						text = httpRequest_0.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public string method_1(string string_0, string CA887880, string string_1, string[] A11F911F)
	{
		foreach (string text in A11F911F)
		{
			string[] array = text.Split(':');
			if (array.Count() > 1)
			{
				httpRequest_0.AddHeader(array[0], array[1].Trim());
			}
		}
		return method_0(string_0, CA887880, string_1);
	}

	public string method_2(string AC3C5A09, string string_0)
	{
		for (int i = 0; i < 5 && !E638E032.smethod_3(); i++)
		{
			try
			{
				httpRequest_0.AddHeader("offset", "0");
				httpRequest_0.AddHeader("x-entity-length", new FileInfo(string_0).Length.ToString());
				httpRequest_0.AddHeader("x-entity-name", Path.GetFileName(string_0));
				httpRequest_0.AddHeader("x-entity-type", "image/jpeg");
				return httpRequest_0.Post(AC3C5A09, new FileContent(string_0)).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(httpRequest_0.Response.ToString()))
					{
						text = httpRequest_0.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public void method_3(string string_0)
	{
		string[] array = string_0.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=');
			if (array3.Count() > 1)
			{
				try
				{
					httpRequest_0.Cookies.Add(array3[0], array3[1]);
				}
				catch
				{
				}
			}
		}
	}

	public string D2B76BA5()
	{
		return httpRequest_0.Cookies.ToString();
	}

	public string method_4()
	{
		return httpRequest_0.Address.AbsoluteUri;
	}

	internal void E40F6498(string string_0, string E50510A7)
	{
		httpRequest_0.AddHeader(string_0, E50510A7);
	}
}
