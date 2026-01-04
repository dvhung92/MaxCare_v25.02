using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

internal class Class53
{
	internal string string_0;

	internal string string_1;

	internal string B50B4136;

	internal string string_2;

	internal int int_0;

	internal string C39C5731;

	internal string D8BB4700;

	internal D182BC38 d182BC38_0;

	internal bool B12A2029 = false;

	internal string string_3 = "";

	internal string string_4 = "";

	internal string E62057A3 = "";

	internal int B5A0543D = 0;

	public Class53(string string_5, string string_6, string string_7, string string_8, int D010B7A2, string AC94E927)
	{
		if (Regex.Match(string_6, "i_user=\\d+").Success)
		{
			string_6 = string_6.Replace(Regex.Match(string_6, "i_user=\\d+").Value, "");
		}
		string_0 = string_5;
		string_1 = string_6;
		B50B4136 = string_7;
		string_2 = string_8;
		int_0 = D010B7A2;
		C39C5731 = AC94E927;
		d182BC38_0 = new D182BC38(string_6, string_7, string_8, D010B7A2);
	}

	public bool EEB11317(string string_5)
	{
		return string_5.Contains("The user is enrolled in a blocking, logged-in checkpoint") || string_5.Contains("The session has been invalidated") || string_5.Contains("Sessions for the user are not allowed") || string_5.Contains("Malformed access token") || string_5.Contains("Error loading application") || string_5.Contains("This Page access token belongs to a Page that is not accessible") || string_5.Contains("Invalid OAuth access token - Cannot parse access token");
	}

	public bool method_4(string string_5)
	{
		return string_5.Contains("temporarily restricted") || string_5.Contains("The action attempted has been deemed abusive or is otherwise disallowed") || string_5.Contains("sentry_block_data");
	}
}
