using System;
using System.Collections.Generic;
using System.Data;

internal class Class144
{
	public static bool EC889696(string string_0, string string_1)
	{
		bool result = false;
		try
		{
			int num = GClass28.GClass28_0.method_3("SELECT COUNT(*) AS count FROM pragma_table_info('" + string_0 + "') WHERE name='" + string_1 + "'");
			if (num > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool CA06D702(string D48C12B1, string string_0, int FB377920)
	{
		bool result = false;
		try
		{
			if (EC889696(D48C12B1, string_0))
			{
				return true;
			}
			if (GClass28.GClass28_0.method_2("ALTER TABLE " + D48C12B1 + " ADD COLUMN '" + string_0 + "' " + ((FB377920 == 0) ? "INT" : "TEXT") + ";") > 0)
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	public static DataTable smethod_0(string string_0)
	{
		DataTable result = new DataTable();
		try
		{
			string d = "SELECT * FROM Kich_Ban WHERE Id_KichBan = " + string_0;
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static string E49B56B3(string string_0)
	{
		string result = "";
		try
		{
			string d = "SELECT TenKichBan FROM Kich_Ban WHERE Id_KichBan = " + string_0;
			result = GClass28.GClass28_0.method_1(d).Rows[0][0].ToString();
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static DataTable smethod_1()
	{
		DataTable result = new DataTable();
		try
		{
			string d = "DROP TABLE IF EXISTS tmp;CREATE TEMPORARY TABLE tmp(Stt INTEGER PRIMARY KEY AUTOINCREMENT, Id_KichBan INTEGER, TenKichBan TEXT);INSERT INTO tmp (Id_KichBan, TenKichBan) SELECT Id_KichBan, TenKichBan FROM Kich_Ban ORDER BY STT;SELECT Id_KichBan, TenKichBan, (Stt||'. '||TenKichBan) AS Ten FROM tmp;";
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static DataTable smethod_2()
	{
		DataTable result = new DataTable();
		try
		{
			string d = "SELECT * FROM Kich_Ban ORDER BY Id_KichBan DESC LIMIT 1";
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static string CF03F09A(string BE2CC996)
	{
		string result = "";
		try
		{
			string d = "SELECT CauHinh FROM Kich_Ban WHERE Id_KichBan = " + BE2CC996;
			result = GClass28.GClass28_0.method_1(d).Rows[0]["CauHinh"].ToString();
		}
		catch
		{
		}
		return result;
	}

	public static bool D3833C37(string string_0, string string_1)
	{
		try
		{
			string string_2 = "UPDATE Kich_Ban SET CauHinh = '" + string_1.Replace("'", "''") + "' WHERE Id_KichBan = " + string_0;
			return GClass28.GClass28_0.method_2(string_2) > 0;
		}
		catch
		{
		}
		return false;
	}

	public static bool smethod_3(string F73DBA90)
	{
		try
		{
			string d = "SELECT Id_KichBan FROM Kich_Ban WHERE TenKichBan = '" + F73DBA90.Replace("'", "''") + "'";
			if (GClass28.GClass28_0.method_1(d).Rows.Count > 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool smethod_4(string string_0, string string_1)
	{
		bool result = false;
		try
		{
			string string_2 = "INSERT INTO Kich_Ban (TenKichBan, STT) VALUES ('" + string_0 + "', " + string_1 + ")";
			if (GClass28.GClass28_0.method_2(string_2) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool BE86BC01(string string_0, string B0065784)
	{
		bool result = false;
		try
		{
			string string_ = "UPDATE Kich_Ban SET TenKichBan = '" + B0065784.Replace("'", "''") + "' WHERE Id_KichBan = " + string_0;
			if (GClass28.GClass28_0.method_2(string_) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool BD2BB924(string string_0)
	{
		bool result = false;
		try
		{
			string string_ = "DELETE FROM Kich_Ban WHERE Id_KichBan = " + string_0;
			if (GClass28.GClass28_0.method_2(string_) > 0)
			{
				smethod_14(string_0);
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_5(string string_0, string BF10F38E)
	{
		bool result = false;
		try
		{
			string text = "";
			try
			{
				text = GClass28.GClass28_0.method_1("SELECT STT FROM Kich_Ban ORDER BY STT DESC LIMIT 1").Rows[0]["STT"].ToString();
			}
			catch
			{
			}
			text = ((text == "") ? "1" : (Convert.ToInt32(text) + 1).ToString());
			if (smethod_4(BF10F38E, text))
			{
				string text2 = smethod_2().Rows[0]["Id_KichBan"].ToString();
				DataTable dataTable = GClass28.GClass28_0.method_1("SELECT * FROM Hanh_Dong WHERE Id_KichBan = " + string_0);
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					string string_ = "INSERT INTO Hanh_Dong (STT,Id_KichBan, TenHanhDong, Id_TuongTac, CauHinh) VALUES (" + dataTable.Rows[i]["STT"].ToString() + "," + text2 + ", '" + dataTable.Rows[i]["TenHanhDong"].ToString() + "', " + dataTable.Rows[i]["Id_TuongTac"].ToString() + ", '" + dataTable.Rows[i]["CauHinh"].ToString().Replace("'", "''") + "')";
					GClass28.GClass28_0.method_2(string_);
				}
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static DataTable B6210A2D(string string_0 = "", string B731741D = "")
	{
		DataTable result = new DataTable();
		try
		{
			string text = "";
			if (string_0 != "")
			{
				text = text + "Id_TuongTac = " + string_0 + " AND ";
			}
			if (B731741D != "")
			{
				text = text + "TenTuongTac = '" + B731741D.Replace("'", "''") + "'";
			}
			if (text != "")
			{
				if (text.EndsWith(" AND "))
				{
					text = text.Replace(" AND ", "");
				}
				string d = "SELECT * FROM Tuong_Tac WHERE " + text;
				result = GClass28.GClass28_0.method_1(d);
			}
		}
		catch
		{
		}
		return result;
	}

	internal static void smethod_6(string D8294F85, string string_0)
	{
		DataTable dataTable = B6210A2D("", D8294F85);
		if (dataTable.Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO main.Tuong_Tac (TenTuongTac, MoTa) VALUES ('" + D8294F85.Replace("'", "''") + "', '" + string_0.Replace("'", "''") + "');");
		}
		else
		{
			string text = dataTable.Rows[0]["MoTa"].ToString();
			if (text != string_0)
			{
				GClass28.GClass28_0.method_2(string.Format("UPDATE main.Tuong_Tac SET MoTa='{0}' WHERE Id_TuongTac={1};", string_0.Replace("'", "''"), dataTable.Rows[0]["Id_TuongTac"]));
			}
		}
	}

	public static DataTable smethod_7(string string_0)
	{
		DataTable result = new DataTable();
		try
		{
			string d = "SELECT t1.Id_HanhDong, t1.TenHanhDong,t2.Id_TuongTac,t2.TenTuongTac, t2.MoTa FROM Hanh_Dong t1 JOIN Tuong_Tac t2 ON t1.Id_TuongTac = t2.Id_TuongTac WHERE t1.Id_KichBan = " + string_0 + " ORDER BY t1.STT";
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static DataTable D0BE6D3D(string string_0)
	{
		DataTable result = new DataTable();
		try
		{
			string d = "SELECT t1.TenHanhDong,t1.CauHinh,t2.Id_TuongTac,t2.TenTuongTac, t2.MoTa FROM Hanh_Dong t1 JOIN Tuong_Tac t2 ON t1.Id_TuongTac = t2.Id_TuongTac WHERE t1.Id_HanhDong = " + string_0;
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static DataTable smethod_8()
	{
		DataTable result = new DataTable();
		try
		{
			string d = "SELECT t1.Id_HanhDong,t1.TenHanhDong,t1.CauHinh,t2.Id_TuongTac,t2.TenTuongTac, t2.MoTa FROM Hanh_Dong t1 JOIN Tuong_Tac t2 ON t1.Id_TuongTac = t2.Id_TuongTac ORDER BY Id_HanhDong DESC LIMIT 1";
			result = GClass28.GClass28_0.method_1(d);
		}
		catch
		{
		}
		return result;
	}

	public static bool F1B1BE9F(string string_0)
	{
		try
		{
			string d = "SELECT Id_HanhDong FROM Hanh_Dong WHERE TenHanhDong = '" + string_0.Replace("'", "''") + "'";
			if (GClass28.GClass28_0.method_1(d).Rows.Count > 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static bool smethod_9(string string_0, string string_1, string CC919733, string string_2)
	{
		bool result = false;
		try
		{
			string text = "";
			try
			{
				text = GClass28.GClass28_0.method_1("SELECT STT FROM Hanh_Dong WHERE Id_KichBan = " + string_0 + " ORDER BY STT DESC LIMIT 1").Rows[0]["STT"].ToString();
			}
			catch
			{
			}
			text = ((text == "") ? "1" : (Convert.ToInt32(text) + 1).ToString());
			string_2 = string_2.Replace("'", "''");
			string string_3 = "INSERT INTO Hanh_Dong (STT,Id_KichBan, TenHanhDong, Id_TuongTac, CauHinh) VALUES (" + text + "," + string_0 + ", '" + string_1.Replace("'", "''") + "', " + CC919733 + ", '" + string_2.Replace("'", "''") + "')";
			if (GClass28.GClass28_0.method_2(string_3) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_10(string string_0, string C015EE9C)
	{
		bool result = false;
		try
		{
			DataTable dataTable = GClass28.GClass28_0.method_1("SELECT * FROM Hanh_Dong WHERE Id_HanhDong = " + string_0);
			string text = "";
			try
			{
				text = GClass28.GClass28_0.method_1("SELECT STT FROM Hanh_Dong WHERE Id_KichBan = " + dataTable.Rows[0]["Id_KichBan"].ToString() + " ORDER BY STT DESC LIMIT 1").Rows[0]["STT"].ToString();
			}
			catch
			{
			}
			text = ((text == "") ? "1" : (Convert.ToInt32(text) + 1).ToString());
			string string_ = "INSERT INTO Hanh_Dong (STT,Id_KichBan, TenHanhDong, Id_TuongTac, CauHinh) VALUES (" + text + "," + dataTable.Rows[0]["Id_KichBan"].ToString() + ", '" + C015EE9C.Replace("'", "''") + "', " + dataTable.Rows[0]["Id_TuongTac"].ToString() + ", '" + dataTable.Rows[0]["CauHinh"].ToString() + "')";
			if (GClass28.GClass28_0.method_2(string_) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_11(string string_0, string string_1 = "", string D9A70107 = "")
	{
		bool result = false;
		try
		{
			string text = "";
			if (string_1 != "")
			{
				text = text + "TenHanhDong = '" + string_1.Replace("'", "''") + "',";
			}
			if (D9A70107 != "")
			{
				text = text + "CauHinh = '" + D9A70107.Replace("'", "''") + "'";
			}
			if (text != "")
			{
				text = text.TrimEnd(',');
				string string_2 = "UPDATE Hanh_Dong SET " + text + " WHERE Id_HanhDong = " + string_0;
				if (GClass28.GClass28_0.method_2(string_2) > 0)
				{
					result = true;
					return result;
				}
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_12(string F0A2E7A7, string string_0)
	{
		bool result = false;
		try
		{
			string text = GClass28.GClass28_0.method_1("SELECT STT FROM Kich_Ban WHERE Id_KichBan = " + F0A2E7A7).Rows[0]["STT"].ToString();
			string text2 = GClass28.GClass28_0.method_1("SELECT STT FROM Kich_Ban WHERE Id_KichBan = " + string_0).Rows[0]["STT"].ToString();
			string string_ = "UPDATE Kich_Ban SET STT = " + text2 + " WHERE Id_KichBan = " + F0A2E7A7;
			string string_2 = "UPDATE Kich_Ban SET STT = " + text + " WHERE Id_KichBan = " + string_0;
			if (GClass28.GClass28_0.method_2(string_) > 0 && GClass28.GClass28_0.method_2(string_2) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool B49FCA94(string string_0, string string_1)
	{
		bool result = false;
		try
		{
			string text = GClass28.GClass28_0.method_1("SELECT STT FROM Hanh_Dong WHERE Id_HanhDong = " + string_0).Rows[0]["STT"].ToString();
			string text2 = GClass28.GClass28_0.method_1("SELECT STT FROM Hanh_Dong WHERE Id_HanhDong = " + string_1).Rows[0]["STT"].ToString();
			string string_2 = "UPDATE Hanh_Dong SET STT = " + text2 + " WHERE Id_HanhDong = " + string_0;
			string string_3 = "UPDATE Hanh_Dong SET STT = " + text + " WHERE Id_HanhDong = " + string_1;
			if (GClass28.GClass28_0.method_2(string_2) > 0 && GClass28.GClass28_0.method_2(string_3) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_13(string string_0)
	{
		bool result = false;
		try
		{
			string string_ = "DELETE FROM Hanh_Dong WHERE Id_HanhDong = " + string_0;
			if (GClass28.GClass28_0.method_2(string_) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_14(string D5B4C111)
	{
		bool result = false;
		try
		{
			string string_ = "DELETE FROM Hanh_Dong WHERE Id_KichBan = " + D5B4C111;
			if (GClass28.GClass28_0.method_2(string_) > 0)
			{
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static List<string> C72BCD0C(string string_0, string FDB739A3)
	{
		List<string> list = new List<string>();
		try
		{
			string d = "SELECT t1.Id_HanhDong FROM Hanh_Dong t1 JOIN Tuong_Tac t2 ON t1.Id_TuongTac = t2.Id_TuongTac WHERE t1.Id_KichBan = " + string_0 + " AND t2.TenTuongTac = '" + FDB739A3.Replace("'", "''") + "'";
			DataTable dataTable = GClass28.GClass28_0.method_1(d);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				list.Add(dataTable.Rows[i]["Id_HanhDong"].ToString());
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<string> smethod_15(string string_0, string E9B3800A)
	{
		List<string> list = new List<string>();
		try
		{
			string d = "SELECT t1.Id_HanhDong FROM Hanh_Dong t1 JOIN Tuong_Tac t2 ON t1.Id_TuongTac = t2.Id_TuongTac WHERE t1.Id_KichBan = " + string_0;
			DataTable dataTable = GClass28.GClass28_0.method_1(d);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				list.Add(dataTable.Rows[i]["Id_HanhDong"].ToString());
			}
		}
		catch
		{
		}
		return list;
	}

	public static string smethod_16(string string_0)
	{
		string result = "";
		try
		{
			string d = "SELECT CauHinh FROM Hanh_Dong WHERE Id_HanhDong = " + string_0;
			result = GClass28.GClass28_0.method_1(d).Rows[0]["CauHinh"].ToString();
		}
		catch
		{
		}
		return result;
	}
}
