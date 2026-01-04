using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GClass21
{
	internal static Dictionary<string, GClass8> dictionary_0 = new Dictionary<string, GClass8>();

	public static GClass8 smethod_0(string string_0, bool bool_0 = false)
	{
		if (bool_0)
		{
			smethod_1(string_0);
		}
		else
		{
			lock (dictionary_0)
			{
				if (!dictionary_0.ContainsKey(string_0))
				{
					dictionary_0.Add(string_0, new GClass8(string_0));
				}
			}
		}
		return dictionary_0[string_0];
	}

	private static void smethod_1(string string_0)
	{
		if (dictionary_0.ContainsKey(string_0))
		{
			dictionary_0[string_0] = new GClass8(string_0);
		}
		else
		{
			dictionary_0.Add(string_0, new GClass8(string_0));
		}
	}

	public static void smethod_2(string string_0)
	{
		if (dictionary_0.ContainsKey(string_0))
		{
			dictionary_0[string_0].method_9();
		}
		smethod_1(string_0);
	}

	public static string smethod_3()
	{
		string text = dictionary_0["configGeneral"].method_1("txbPathProfile");
		if (!text.Contains('\\'))
		{
			text = GClass23.smethod_0() + "\\" + ((text == "") ? "profiles" : text);
		}
		if (!Directory.Exists(text))
		{
			return GClass23.smethod_0() + "\\profiles";
		}
		return text;
	}

	public static string C223D895()
	{
		return GClass23.smethod_0() + "\\backup";
	}

	public static bool smethod_4()
	{
		return smethod_0("configGeneral").method_5("ckbMysqlServer") && smethod_0("configGeneral").method_1("txtMysqlServer") != "";
	}
}
