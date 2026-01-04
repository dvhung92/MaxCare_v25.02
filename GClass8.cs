using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

public class GClass8
{
	internal string string_0;

	internal JObject jobject_0;

	public GClass8(string string_1, bool bool_0 = false)
	{
		try
		{
			if (bool_0)
			{
				if (string_1.Trim() == "")
				{
					string_1 = "{}";
				}
				jobject_0 = JObject.Parse(string_1);
				return;
			}
			string_0 = "settings\\" + string_1 + ".json";
			if (!File.Exists(string_0))
			{
				using (File.AppendText(string_0))
				{
				}
			}
			jobject_0 = JObject.Parse(File.ReadAllText(string_0));
		}
		catch
		{
			jobject_0 = new JObject();
		}
	}

	public GClass8()
	{
		jobject_0 = new JObject();
	}

	public string method_1(string B12752B7, string string_1 = "")
	{
		string result = string_1;
		try
		{
			result = ((jobject_0[B12752B7] == null) ? string_1 : jobject_0[B12752B7]!.ToString());
		}
		catch
		{
		}
		return result;
	}

	public bool method_2(string string_1)
	{
		return jobject_0.ContainsKey(string_1);
	}

	public List<string> method_3(string string_1, int F7BE672B = 0)
	{
		List<string> list = new List<string>();
		try
		{
			list = ((F7BE672B != 0) ? method_1(string_1).Split(new string[1] { "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).ToList() : method_1(string_1).Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList());
			list = GClass6.smethod_31(list);
		}
		catch
		{
		}
		return list;
	}

	public int method_4(string string_1, int int_0 = 0)
	{
		int result = int_0;
		try
		{
			result = ((jobject_0[string_1] == null) ? int_0 : Convert.ToInt32(jobject_0[string_1]!.ToString()));
		}
		catch
		{
		}
		return result;
	}

	public bool method_5(string string_1, bool E09B8081 = false)
	{
		bool result = E09B8081;
		try
		{
			result = ((jobject_0[string_1] == null) ? E09B8081 : Convert.ToBoolean(jobject_0[string_1]!.ToString()));
			return result;
		}
		catch
		{
			return result;
		}
	}

	public void method_6(string string_1, object object_0)
	{
		try
		{
			if (object_0.GetType() == typeof(bool))
			{
				jobject_0[string_1] = (JToken)object_0.ToString().ToLower();
			}
			else
			{
				jobject_0[string_1] = (JToken)object_0.ToString();
			}
		}
		catch
		{
		}
	}

	public void method_7(string D306A003, List<string> list_0)
	{
		try
		{
			if (list_0.Any((string F885BC8D) => F885BC8D.Contains("\n")))
			{
				jobject_0[D306A003] = (JToken)string.Join("\n|\n", list_0).ToString();
			}
			else
			{
				jobject_0[D306A003] = (JToken)string.Join("\n", list_0).ToString();
			}
		}
		catch
		{
		}
	}

	public void method_8(string string_1)
	{
		try
		{
			jobject_0.Remove(string_1);
		}
		catch
		{
		}
	}

	public void method_9(string string_1 = "")
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				if (string_1 == "")
				{
					string_1 = string_0;
				}
				File.WriteAllText(string_1, jobject_0.ToString());
				return;
			}
			catch
			{
			}
			GClass6.smethod_47(1.0);
		}
	}

	public string method_10()
	{
		string result = "";
		try
		{
			result = jobject_0.ToString().Replace("\r\n", "");
		}
		catch (Exception)
		{
		}
		return result;
	}
}
