using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

public static class AF9ED70D
{
	public static bool AD96E638(List<string> B0206C23, List<string> list_0)
	{
		List<string> source = B0206C23.Except(list_0).ToList();
		List<string> source2 = list_0.Except(B0206C23).ToList();
		return !source.Any() && !source2.Any();
	}

	public static List<string> smethod_0(List<string> BA89BEA9)
	{
		string text = "";
		int num = BA89BEA9.Count;
		int num2 = 0;
		while (num != 0)
		{
			num2 = E638E032.random_0.Next(0, BA89BEA9.Count);
			num--;
			text = BA89BEA9[num];
			BA89BEA9[num] = BA89BEA9[num2];
			BA89BEA9[num2] = text;
		}
		return BA89BEA9;
	}

	public static List<string> smethod_1(List<string> list_0)
	{
		List<string> list = new List<string>();
		try
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				list.Add(list_0[i]);
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<List<string>> CBA6658B(List<string> A82BCD96, int int_0)
	{
		List<List<string>> list = new List<List<string>>();
		try
		{
			int num = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)A82BCD96.Count * 1.0 / (double)int_0)));
			for (int i = 0; i < num; i++)
			{
				list.Add(A82BCD96.GetRange(int_0 * i, (int_0 * i + int_0 <= A82BCD96.Count) ? int_0 : (A82BCD96.Count % int_0)));
			}
		}
		catch
		{
		}
		return list;
	}

	public static string smethod_2(List<string> list_0, string string_0 = "\r\n")
	{
		return string.Join(string_0, list_0);
	}

	public static string smethod_3(List<string> list_0)
	{
		string result = "";
		if (list_0.Count > 0)
		{
			result = list_0.Last();
			list_0.RemoveAt(list_0.Count - 1);
		}
		return result;
	}

	public static List<string> smethod_4(List<string> DCAB992A, List<string> list_0)
	{
		foreach (string item in list_0)
		{
			DCAB992A.Remove(item);
		}
		return DCAB992A;
	}

	public static int smethod_5(int int_0)
	{
		return D9AAB23B(0, int_0 - 1);
	}

	public static int D9AAB23B(int int_0, int B3A2F227)
	{
		return E638E032.random_0.Next(int_0, B3A2F227 + 1);
	}

	public static int smethod_6(this List<string> list_0)
	{
		return smethod_5(list_0.Count);
	}

	public static string smethod_7(this List<string> list_0)
	{
		if (list_0.Count == 0)
		{
			return null;
		}
		return list_0.OrderBy((string string_0) => Guid.NewGuid()).First();
	}
}
