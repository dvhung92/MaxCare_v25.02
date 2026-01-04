using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;

internal class Class78
{
	[Serializable]
	[CompilerGenerated]
	private sealed class C8B02E1C
	{
		internal static readonly C8B02E1C _003C_003E9 = new C8B02E1C();

		internal static Func<DataRow, string> _003C_003E9__4_0;

		internal static Func<DataRow, string> _003C_003E9__4_1;

		internal static Func<DataRow, string> _003C_003E9__4_2;

		internal static Func<IGrouping<string, DataRow>, string> _003C_003E9__4_3;

		internal static Func<IGrouping<string, DataRow>, string> _003C_003E9__4_4;

		internal static Func<KeyValuePair<string, string>, bool> _003C_003E9__5_0;

		internal static Func<KeyValuePair<string, string>, string> _003C_003E9__5_1;

		internal string method_0(DataRow dataRow_0)
		{
			return dataRow_0[0].ToString();
		}

		internal string method_1(DataRow dataRow_0)
		{
			return dataRow_0[1].ToString();
		}

		internal string method_2(DataRow A5B93D07)
		{
			return A5B93D07[0].ToString();
		}

		internal string method_3(IGrouping<string, DataRow> EF27259A)
		{
			return EF27259A.Key;
		}

		internal string method_4(IGrouping<string, DataRow> igrouping_0)
		{
			return igrouping_0.First()[1].ToString();
		}

		internal bool method_5(KeyValuePair<string, string> F00FD986)
		{
			KeyValuePair<string, string> keyValuePair = F00FD986;
			return keyValuePair.Value.Trim() != "";
		}

		internal string F92F9E8A(KeyValuePair<string, string> keyValuePair_0)
		{
			KeyValuePair<string, string> keyValuePair = keyValuePair_0;
			string key = keyValuePair.Key;
			keyValuePair = keyValuePair_0;
			return key + "|" + keyValuePair.Value;
		}
	}

	internal static Dictionary<string, string> E9ACA00B = new Dictionary<string, string>();

	internal static bool bool_0 = false;

	public static string smethod_0(string string_0)
	{
		if (!bool_0)
		{
			return "";
		}
		string result = "";
		if (E9ACA00B.ContainsKey(string_0))
		{
			result = E9ACA00B[string_0];
		}
		return result;
	}

	public static void EC86ED9C(string C698218E, string E7BF1580)
	{
		if (bool_0)
		{
			if (E9ACA00B.ContainsKey(C698218E))
			{
				E9ACA00B[C698218E] = E7BF1580;
			}
			else
			{
				E9ACA00B.Add(C698218E, E7BF1580);
			}
		}
	}

	public static void BE83292E()
	{
		if (!bool_0)
		{
			return;
		}
		DataTable source = C68154AC.B3157301();
		try
		{
			E9ACA00B = source.AsEnumerable().ToDictionary((DataRow dataRow_0) => dataRow_0[0].ToString(), (DataRow dataRow_0) => dataRow_0[1].ToString());
		}
		catch
		{
			E9ACA00B = (from A5B93D07 in source.AsEnumerable()
				group A5B93D07 by A5B93D07[0].ToString()).ToDictionary((IGrouping<string, DataRow> EF27259A) => EF27259A.Key, (IGrouping<string, DataRow> igrouping_0) => igrouping_0.First()[1].ToString());
		}
	}

	public static void F02C3301()
	{
		if (bool_0)
		{
			List<string> f999D = E9ACA00B.Where(delegate(KeyValuePair<string, string> F00FD986)
			{
				KeyValuePair<string, string> keyValuePair2 = F00FD986;
				return keyValuePair2.Value.Trim() != "";
			}).Select(delegate(KeyValuePair<string, string> keyValuePair_0)
			{
				KeyValuePair<string, string> keyValuePair = keyValuePair_0;
				string key = keyValuePair.Key;
				keyValuePair = keyValuePair_0;
				return key + "|" + keyValuePair.Value;
			}).ToList();
			C68154AC.smethod_5("status", f999D);
		}
	}
}
