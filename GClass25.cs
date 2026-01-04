using System;

public static class GClass25
{
	public static bool smethod_0(string string_0)
	{
		try
		{
			Convert.ToInt32(string_0);
			return true;
		}
		catch
		{
		}
		return false;
	}

	public static string smethod_1(this string string_0, int F4087D2E = 0, char EA9E5EA8 = '*')
	{
		try
		{
			string text = "";
			for (int i = 0; i < string_0.Length; i++)
			{
				if (string_0[i] != EA9E5EA8)
				{
					text += string_0[i];
					continue;
				}
				switch (F4087D2E)
				{
				case 0:
					text += GClass6.smethod_45(1);
					break;
				case 1:
					text += GClass6.smethod_44(1);
					break;
				case 2:
					text += GClass6.D829FAAC(1);
					break;
				}
			}
			return text;
		}
		catch
		{
		}
		return "";
	}
}
