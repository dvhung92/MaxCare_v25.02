using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

internal class Class13
{
	internal object F0A94AA5 = new object();

	internal object object_0 = new object();

	internal int int_0;

	internal string string_0;

	internal string string_1;

	internal string string_2 = "";

	internal int int_1 = 0;

	internal int int_2 = 0;

	internal int int_3 = 3;

	public Class13(string E2B85B9B, string string_3, int C9B92D21, int int_4)
	{
		string_0 = E2B85B9B;
		string_1 = string_3;
		int_3 = int_4;
		string_2 = "";
		int_0 = C9B92D21;
	}

	public bool method_0()
	{
		bool result = false;
		try
		{
			string a3A2722F = "https://apiv2-public.vitechcheap.com/v1/public/rotate";
			string string_ = "{\"proxy\": \"" + string_1 + "\"}";
			smethod_0(a3A2722F, string_0, string_);
			return result;
		}
		catch
		{
			return false;
		}
	}

	private static string smethod_0(string A3A2722F, string string_3, string string_4)
	{
		string text = "";
		try
		{
			HttpClient httpClient = new HttpClient();
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string_3);
			HttpContent FA23D70D = new StringContent(string_4, Encoding.UTF8, "application/json");
			Task<string> task = Task.Run(() => RequestHelper.PostURI(new Uri(A3A2722F), FA23D70D));
			task.Wait();
			return task.Result;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Request Post");
			return "";
		}
	}

	public void method_1()
	{
		lock (F0A94AA5)
		{
			int_1--;
			if (int_1 == 0 && int_2 == int_3)
			{
				int_2 = 0;
			}
		}
	}

	public bool method_2()
	{
		bool result = false;
		try
		{
			return result;
		}
		catch
		{
			return result;
		}
	}
}
