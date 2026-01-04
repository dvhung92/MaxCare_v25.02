using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

internal class C68154AC
{
	public static bool smethod_0(string F989B404)
	{
		return Class52.B6AE4186("SELECT COUNT(*) FROM files WHERE name='" + F989B404 + "' AND active=1;") > 0;
	}

	public static DataTable F9B765B6(bool bool_0 = false, bool D73C2130 = false)
	{
		DataTable result = new DataTable();
		try
		{
			string text = "";
			text = (D73C2130 ? (bool_0 ? ("select id, name, STT from files WHERE id IN (SELECT DISTINCT idfile FROM accounts WHERE active=0) UNION SELECT -2 AS id, '" + GClass18.EB2AF72C("[Tất cả thư mục]") + "' AS name, -2 AS STT UNION SELECT 999999 AS id, '" + GClass18.EB2AF72C("[Chọn nhiều thư mục]") + "' AS name, 999999 AS STT ORDER BY STT") : "select id, name from files WHERE id IN (SELECT DISTINCT idfile FROM accounts WHERE active=0) ORDER BY STT") : (bool_0 ? ("select id, name, STT from files where active=1 UNION SELECT -2 AS id, '" + GClass18.EB2AF72C("[Tất cả thư mục]") + "' AS name, -2 AS STT UNION SELECT 999999 AS id, '" + GClass18.EB2AF72C("[Chọn nhiều thư mục]") + "' AS name, 999999 AS STT ORDER BY STT") : "select id, name from files where active=1 ORDER BY STT"));
			result = Class52.E70CE588(text);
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
			string dEACDE = (GClass21.smethod_4() ? "DROP TEMPORARY TABLE IF EXISTS tmp;CREATE TEMPORARY TABLE tmp (Stt INT AUTO_INCREMENT PRIMARY KEY, id INT, name TEXT);INSERT INTO tmp (id, name)SELECT id, name FROM files WHERE active = 1 ORDER BY Stt;SELECT id, CONCAT(Stt, '. ', name) AS Ten FROM tmp;" : "DROP TABLE IF EXISTS tmp;CREATE TEMPORARY TABLE tmp(Stt INTEGER PRIMARY KEY AUTOINCREMENT, id INTEGER, name TEXT);INSERT INTO tmp (id, name) select id, name from files where active=1 ORDER BY STT;SELECT id, (Stt||'. '||name) AS Ten FROM tmp;");
			result = Class52.E70CE588(dEACDE);
		}
		catch
		{
		}
		return result;
	}

	public static bool smethod_2(string C6A57783)
	{
		bool result = true;
		try
		{
			int num = Class52.B6AE4186("SELECT IFNULL(MAX(STT),0) FROM files");
			string dEACDE = "INSERT INTO files (name, createddate, active, STT) values('" + C6A57783 + "','" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "',1," + (num + 1) + ")";
			Class52.E70CE588(dEACDE);
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static bool smethod_3(string AC36E28B, string string_0)
	{
		try
		{
			string dC152A = "UPDATE files SET name='" + string_0 + "' where id=" + AC36E28B;
			return Class52.D9990236(dC152A) > 0;
		}
		catch
		{
		}
		return false;
	}

	public static bool smethod_4(string string_0)
	{
		bool result = false;
		try
		{
			if (Class52.B6AE4186("SELECT COUNT(idfile) FROM accounts WHERE idfile=" + string_0) == 0)
			{
				result = Class52.D9990236("delete from files where id=" + string_0) > 0;
				return result;
			}
			if (Class52.D9990236("UPDATE files SET active=0 where id=" + string_0) > 0)
			{
				result = E591762C(string_0);
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_5(string string_0, List<string> F999D882, string string_1 = "accounts")
	{
		List<string> list = new List<string>();
		string text = "";
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < F999D882.Count; i++)
		{
			text = F999D882[i].Split('|')[0];
			text2 = F999D882[i].Split('|')[1];
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
				text3 = text3 + "WHEN '" + text + "' THEN '" + text2 + "' ";
			}
		}
		string dC152A = "UPDATE " + string_1 + " SET " + string_0 + " = CASE id " + text3 + "END WHERE id IN('" + string.Join("','", list) + "'); ";
		return Class52.D9990236(dC152A) > 0;
	}

	public static bool smethod_6(JArray A1306DA6, string B6928BBD = "uid")
	{
		List<string> list = new List<string>();
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (JObject item in A1306DA6)
		{
			string text = item[B6928BBD]!.ToString();
			if (text == "")
			{
				continue;
			}
			list.Add(text);
			foreach (JProperty item2 in item.Properties())
			{
				if (!(item2.Name == B6928BBD))
				{
					if (!dictionary.ContainsKey(item2.Name))
					{
						dictionary.Add(item2.Name, new List<string>());
					}
					dictionary[item2.Name].Add("WHEN '" + text + "' THEN '" + item2.Value?.ToString() + "' ");
				}
			}
		}
		string text2 = "UPDATE accounts SET ";
		foreach (KeyValuePair<string, List<string>> item3 in dictionary)
		{
			string key = item3.Key;
			text2 = text2 + key + " = CASE " + B6928BBD + " " + string.Join(" ", item3.Value) + " END, ";
		}
		text2 = text2.TrimEnd(' ', ',') + " WHERE " + B6928BBD + " IN('" + string.Join("','", list) + "'); ";
		return Class52.D9990236(text2) > 0;
	}

	public static bool D8BC6401()
	{
		bool result = false;
		try
		{
			result = Class52.D9990236("delete from files where id NOT IN (SELECT DISTINCT idfile FROM accounts) AND active=0") > 0;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static DataTable B3157301()
	{
		DataTable result = new DataTable();
		try
		{
			string dEACDE = "SELECT id, status FROM accounts";
			result = Class52.E70CE588(dEACDE);
		}
		catch
		{
		}
		return result;
	}

	public static DataTable smethod_7(List<string> C1800C1B, bool E435D8BF = true)
	{
		DataTable result = new DataTable();
		try
		{
			string text = "";
			text = ((C1800C1B != null && C1800C1B.Count != 0) ? ("where idfile IN (" + string.Join(",", C1800C1B) + ") AND active=" + (E435D8BF ? 1 : 0)) : ("where active=" + (E435D8BF ? 1 : 0)));
			string dEACDE = "SELECT '-1' as id, '" + GClass18.EB2AF72C("[Tất cả tình trạng]") + "' AS name UNION select DISTINCT '0' as id,info from accounts " + text + " ORDER BY id,name ASC";
			result = Class52.E70CE588(dEACDE);
		}
		catch
		{
		}
		return result;
	}

	public static List<string> C3B4E7A8(List<string> list_0)
	{
		List<string> list = new List<string>();
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text = "INSERT INTO accounts(uid, pass,token,cookie1,email,name,friends,groups,birthday,gender,info,fa2,idfile,passmail,useragent,proxy,dateCreateAcc,dateImport,mailrecovery,passmailrecovery,active,ghiChu,location,backup) VALUES " + string.Join(",", list_0.GetRange(num * i, (num * i + num <= list_0.Count) ? num : (list_0.Count % num)));
				list.Add(text);
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public static string smethod_8(string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string E8BF1A88, string string_7, string string_8, string string_9, string string_10, string AFB133A6, string string_11, string string_12, string string_13, string D0212E9B, string string_14, string B9BFD689, string string_15, string string_16, string CEBD2929)
	{
		string text = "";
		try
		{
			text = "('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}',1,'{20}','{21}','{22}')";
			text = string.Format(text, string_0.Replace("'", "''"), string_1.Replace("'", "''"), string_2, string_3, string_4.Replace("'", "''"), string_5.Replace("'", "''"), string_6, E8BF1A88, string_7, string_8, string_9, string_10, AFB133A6, string_11.Replace("'", "''"), string_12, string_13, D0212E9B, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), string_14, B9BFD689, string_15, string_16, CEBD2929);
		}
		catch
		{
		}
		return text;
	}

	public static bool smethod_9(string F0270317, string EB959EAC, string string_0)
	{
		bool result = false;
		try
		{
			if (GClass21.smethod_4())
			{
				List<string> list = new List<string> { "pass", "interactEnd", "info", "status282" };
				if (!list.Contains(EB959EAC))
				{
					return true;
				}
			}
			string text = "";
			if (EB959EAC == "pass")
			{
				text += ",pass_old=pass";
			}
			if (EB959EAC == "email")
			{
				text += ",email_old=email";
			}
			if (EB959EAC == "passmail")
			{
				text += ",passmail_old=passmail";
			}
			if (EB959EAC == "uid" && string_0.ToString().Trim() == "")
			{
				return false;
			}
			if (EB959EAC == "cookie1" && string_0.ToString().Trim() == "")
			{
				return false;
			}
			string dC152A = "update accounts set " + EB959EAC + " = '" + string_0.Replace("'", "''") + "'" + text + " where id=" + F0270317;
			return Class52.D9990236(dC152A) > 0;
		}
		catch
		{
		}
		return result;
	}

	public static bool AA08090C(string string_0, string string_1, string string_2, bool bool_0 = true)
	{
		bool result = false;
		try
		{
			if (string_1.Split('|').Length == string_2.Split('|').Length)
			{
				int num = string_1.Split('|').Length;
				string text = "";
				for (int i = 0; i < num; i++)
				{
					if (bool_0 || !(string_2.Split('|')[i].Trim() == ""))
					{
						text = text + string_1.Split('|')[i] + "='" + string_2.Split('|')[i].Replace("'", "''") + "',";
					}
				}
				text = text.TrimEnd(',');
				string dC152A = "update accounts set " + text + " where id=" + string_0;
				result = Class52.D9990236(dC152A) > 0;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool A5AFA0B7(List<string> list_0, string string_0, string string_1)
	{
		bool result = false;
		try
		{
			if (string_0.Split('|').Length == string_1.Split('|').Length)
			{
				int num = string_0.Split('|').Length;
				string text = "";
				for (int i = 0; i < num; i++)
				{
					string text2 = string_0.Split('|')[i];
					text = text + text2 + "='" + string_1.Split('|')[i].Replace("'", "''") + "',";
					if (text2 == "email")
					{
						text += "email_old=email,";
					}
				}
				text = text.TrimEnd(',');
				int num2 = 100;
				int num3 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
				List<string> list = new List<string>();
				string text3 = "";
				for (int j = 0; j < num3; j++)
				{
					text3 = "update accounts set " + text + " where id IN (" + string.Join(",", list_0.GetRange(num2 * j, (num2 * j + num2 <= list_0.Count) ? num2 : (list_0.Count % num2))) + ")";
					list.Add(text3);
				}
				if (Class52.smethod_0(list) > 0)
				{
					result = true;
					return result;
				}
				result = false;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool A0A27638(string string_0, string string_1, string string_2)
	{
		bool result = false;
		try
		{
			string dC152A = "update files set " + string_1 + " = '" + string_2.Replace("'", "''") + "' where id=" + string_0;
			if (Class52.D9990236(dC152A) > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_10(List<string> list_0, string string_0, string string_1)
	{
		bool result = false;
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			List<string> list = new List<string>();
			string text = "";
			string text2 = "";
			if (string_0 == "pass")
			{
				text2 = ",pass_old=pass";
			}
			if (string_0 == "email")
			{
				text2 = ",email_old=email";
			}
			if (string_0 == "passmail")
			{
				text2 = ",passmail_old=passmail";
			}
			for (int i = 0; i < num2; i++)
			{
				text = "update accounts set " + string_0 + " = '" + string_1.Replace("'", "''") + "'" + text2 + " where id IN (" + string.Join(",", list_0.GetRange(num * i, (num * i + num <= list_0.Count) ? num : (list_0.Count % num))) + ")";
				list.Add(text);
			}
			return Class52.smethod_0(list) > 0;
		}
		catch (Exception ex)
		{
			GClass6.smethod_57(null, ex.ToString());
		}
		return result;
	}

	public static bool smethod_11(List<string> list_0, string string_0, string string_1)
	{
		bool result = true;
		try
		{
			string dC152A = "update files set " + string_0 + " = '" + string_1 + "' where id IN (" + string.Join(",", list_0) + ")";
			if (Class52.D9990236(dC152A) > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static DataTable smethod_12(List<string> EE028531 = null, string string_0 = "", bool bool_0 = true)
	{
		DataTable result = new DataTable();
		try
		{
			string text = "WHERE ";
			string text2 = ((EE028531 == null || EE028531.Count <= 0) ? "" : ("t1.idFile IN (" + string.Join(",", EE028531) + ")"));
			if (text2 != "")
			{
				text = text + text2 + " AND ";
			}
			string text3 = ((string_0 != "") ? ("t1.info = '" + string_0 + "'") : "");
			if (text3 != "")
			{
				text = text + text3 + " AND ";
			}
			string text4 = $"t1.active = '{(bool_0 ? 1 : 0)}'";
			text += text4;
			string dEACDE = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id " + text + " ORDER BY t1.idfile";
			result = Class52.E70CE588(dEACDE);
		}
		catch
		{
		}
		return result;
	}

	public static DataTable F933BC34(List<string> E2B03915, bool F1A2ECB3 = true, bool bool_0 = false)
	{
		DataTable result = new DataTable();
		try
		{
			if (E2B03915[0].Contains("Mozilla") || bool_0)
			{
				int num = 100;
				int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)E2B03915.Count * 1.0 / 100.0)));
				List<string> list = new List<string>();
				string text = "";
				for (int i = 0; i < num2; i++)
				{
					text = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.useragent IN ('" + string.Join("','", E2B03915.GetRange(num * i, (num * i + num <= E2B03915.Count) ? num : (E2B03915.Count % num))) + "') and t1.active=" + (F1A2ECB3 ? "1" : "0") + " ORDER BY t1.useragent";
					list.Add(text);
				}
				result = Class52.smethod_1(list);
			}
			else if (E2B03915[0].StartsWith("@"))
			{
				E2B03915 = E2B03915.Select((string D49BF624) => D49BF624.ToLower()).ToList();
				List<string> list2 = new List<string>();
				string text2 = "";
				for (int j = 0; j < E2B03915.Count; j++)
				{
					text2 = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.email Like ('%" + E2B03915[j] + "%') and t1.active=" + (F1A2ECB3 ? "1" : "0");
					list2.Add(text2);
				}
				result = Class52.smethod_1(list2);
			}
			else if (E2B03915[0].Contains("@"))
			{
				E2B03915 = E2B03915.Select((string D123AA3C) => D123AA3C.ToLower()).ToList();
				int num3 = 100;
				int num4 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)E2B03915.Count * 1.0 / 100.0)));
				List<string> list3 = new List<string>();
				string text3 = "";
				for (int k = 0; k < num4; k++)
				{
					text3 = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.email IN ('" + string.Join("','", E2B03915.GetRange(num3 * k, (num3 * k + num3 <= E2B03915.Count) ? num3 : (E2B03915.Count % num3))) + "') and t1.active=" + (F1A2ECB3 ? "1" : "0") + " ORDER BY t1.email";
					list3.Add(text3);
				}
				result = Class52.smethod_1(list3);
			}
			else
			{
				int num5 = 5000;
				int num6 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)E2B03915.Count * 1.0 / 5000.0)));
				List<string> list4 = new List<string>();
				string text4 = "";
				for (int l = 0; l < num6; l++)
				{
					text4 = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.uid IN ('" + string.Join("','", E2B03915.GetRange(num5 * l, (num5 * l + num5 <= E2B03915.Count) ? num5 : (E2B03915.Count % num5))) + "') and t1.active=" + (F1A2ECB3 ? "1" : "0") + " ORDER BY t1.uid";
					list4.Add(text4);
				}
				result = Class52.smethod_1(list4);
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "GetAccFromFile");
		}
		return result;
	}

	public static DataTable DABA5C3A(List<string> DE237436)
	{
		DataTable result = new DataTable();
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)DE237436.Count * 1.0 / 100.0)));
			List<string> list = new List<string>();
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.email IN ('" + string.Join("','", DE237436.GetRange(num * i, (num * i + num <= DE237436.Count) ? num : (DE237436.Count % num))) + "') and t1.active=1 ORDER BY t1.email";
				list.Add(text);
			}
			result = Class52.smethod_1(list);
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "GetAccFromFile");
		}
		return result;
	}

	public static DataTable EA237FB6(bool bool_0 = true)
	{
		DataTable result = new DataTable();
		try
		{
			string dEACDE = $"select uid from accounts where active={(bool_0 ? 1 : 0)};";
			result = Class52.E70CE588(dEACDE);
		}
		catch
		{
		}
		return result;
	}

	public static bool E591762C(string string_0)
	{
		bool result = true;
		try
		{
			if (Class52.D9990236("UPDATE accounts SET active=0, dateDelete='" + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "' where idfile=" + string_0) > 0)
			{
				result = true;
				return result;
			}
			result = false;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool EE3CF39A(string AF10389E)
	{
		try
		{
			return Class52.D9990236("UPDATE accounts SET active=0, dateDelete='" + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "' where id=" + AF10389E) > 0;
		}
		catch
		{
		}
		return false;
	}

	public static DataTable smethod_13(List<string> list_0)
	{
		DataTable result = new DataTable();
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			List<string> list = new List<string>();
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text = "SELECT uid, pass, token, cookie1,email, passmail, fa2 FROM accounts WHERE id IN ('" + string.Join("','", list_0.GetRange(num * i, (num * i + num <= list_0.Count) ? num : (list_0.Count % num))) + "')";
				list.Add(text);
			}
			result = Class52.smethod_1(list);
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "GetAccFromFile");
		}
		return result;
	}

	public static bool smethod_14(List<string> list_0, bool D116A50A = false)
	{
		if (D116A50A)
		{
			List<string> list = new List<string>();
			DataTable dataTable = smethod_13(list_0);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				string text = "";
				for (int j = 0; j < dataTable.Columns.Count; j++)
				{
					text = text + dataTable.Rows[i][j].ToString() + "|";
				}
				text = text.Substring(0, text.Length - 1);
				list.Add(text);
			}
			File.AppendAllText("bin.txt", "======" + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "======\r\n");
			File.AppendAllLines("bin.txt", list);
		}
		bool result = true;
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			List<string> list2 = new List<string>();
			string text2 = "";
			for (int k = 0; k < num2; k++)
			{
				text2 = ((!D116A50A) ? ("UPDATE accounts SET active=0, dateDelete='" + DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy") + "' where id IN (" + string.Join(",", list_0.GetRange(num * k, (num * k + num <= list_0.Count) ? num : (list_0.Count % num))) + ")") : ("delete from accounts where id IN (" + string.Join(",", list_0.GetRange(num * k, (num * k + num <= list_0.Count) ? num : (list_0.Count % num))) + ")"));
				list2.Add(text2);
			}
			for (int l = 0; l < list2.Count; l++)
			{
				result = Class52.D9990236(list2[l]) > 0;
			}
			return result;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "DeleteAccountToDatabase");
			return result;
		}
	}

	public static JObject smethod_15(string string_0)
	{
		string[] array = string_0.Split('|');
		string text = array[0].Trim();
		string text2 = array[4].Trim();
		if (text == "" && text2 == "")
		{
			return null;
		}
		string text3 = array[1];
		string text4 = array[2];
		string text5 = array[3];
		string text6 = array[5];
		string text7 = array[6];
		string text8 = array[7];
		string text9 = array[8];
		string text10 = array[9];
		string text11 = array[10];
		string text12 = array[11];
		string text13 = array[12];
		string text14 = array[13];
		string text15 = array[14];
		string text16 = array[15];
		string text17 = array[16];
		string text18 = array[17];
		string text19 = array[18];
		JObject jObject = new JObject();
		if (text != "")
		{
			jObject["uid"] = (JToken)text;
		}
		if (text3 != "")
		{
			jObject["pass"] = (JToken)text3;
		}
		if (text4 != "")
		{
			jObject["token"] = (JToken)text4;
		}
		if (text5 != "")
		{
			jObject["cookie1"] = (JToken)text5;
		}
		if (text2 != "")
		{
			jObject["email"] = (JToken)text2;
		}
		if (text6 != "")
		{
			jObject["passmail"] = (JToken)text6;
		}
		if (text7 != "")
		{
			jObject["fa2"] = (JToken)text7;
		}
		if (text8 != "")
		{
			jObject["useragent"] = (JToken)text8;
		}
		if (text9 != "")
		{
			jObject["proxy"] = (JToken)text9;
		}
		if (text10 != "")
		{
			jObject["birthday"] = (JToken)text10;
		}
		if (text11 != "")
		{
			jObject["friends"] = (JToken)text11;
		}
		if (text12 != "")
		{
			jObject["gender"] = (JToken)text12;
		}
		if (text13 != "")
		{
			jObject["dateCreateAcc"] = (JToken)text13;
		}
		if (text14 != "")
		{
			jObject["mailrecovery"] = (JToken)text14;
		}
		if (text15 != "")
		{
			jObject["passmailrecovery"] = (JToken)text15;
		}
		if (text16 != "")
		{
			jObject["ghiChu"] = (JToken)text16;
		}
		if (text17 != "")
		{
			jObject["interactEnd"] = (JToken)text17;
		}
		if (text18 + "|" + text19 != "|")
		{
			jObject["backup"] = (JToken)(text18 + "|" + text19);
		}
		return jObject;
	}

	public static string smethod_16(string C3B3D63C)
	{
		try
		{
			return Class52.B6AE4186("SELECT idFile FROM accounts WHERE id='" + C3B3D63C + "'").ToString();
		}
		catch
		{
		}
		return "";
	}

	public static bool smethod_17(string A93BCF98, string DF1DBB1E)
	{
		return Class52.B6AE4186("SELECT COUNT(*) AS count FROM pragma_table_info('" + A93BCF98 + "') WHERE name='" + DF1DBB1E + "'") > 0;
	}

	public static bool D28F808B(string string_0)
	{
		return Class52.B6AE4186("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='" + string_0 + "';") > 0;
	}

	public static bool smethod_18(string B3339C30, string string_0, int int_0)
	{
		bool result = false;
		try
		{
			if (smethod_17(B3339C30, string_0))
			{
				return true;
			}
			if (Class52.D9990236("ALTER TABLE " + B3339C30 + " ADD COLUMN '" + string_0 + "' " + ((int_0 == 0) ? "INT" : "TEXT") + ";") > 0)
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	public static bool B924DF07(string string_0, string D41B970A, string A01822AC)
	{
		bool result = true;
		try
		{
			string dEACDE = "INSERT INTO interacts(uid, timeInteract,hanhDong,cauHinh) VALUES ('" + string_0 + "','" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "','" + D41B970A + "','" + A01822AC + "')";
			Class52.E70CE588(dEACDE);
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static List<F6970D08> C5A15FB2(string F7B18494)
	{
		List<F6970D08> result = new List<F6970D08>();
		try
		{
			string string_ = "select id, tenChuDe,ngaytao,tieude,anh,video,noidung from BaiViet WHERE id = " + F7B18494;
			DataTable source = GClass19.CBA7F616.method_0(string_);
			result = (from CE2A7D27 in source.AsEnumerable()
				select new F6970D08
				{
					AEB64C30 = Convert.ToInt32(CE2A7D27["id"]),
					String_0 = Convert.ToString(CE2A7D27["tenChuDe"]),
					ED343212 = Convert.ToString(CE2A7D27["ngaytao"]),
					E087CA09 = Convert.ToString(CE2A7D27["anh"]),
					String_1 = Convert.ToString(CE2A7D27["video"]),
					F0BE8C03 = Convert.ToString(CE2A7D27["tieude"]),
					String_2 = Convert.ToString(CE2A7D27["noidung"])
				}).ToList();
		}
		catch
		{
		}
		return result;
	}

	public static List<string> A514A039()
	{
		List<string> list = new List<string>();
		try
		{
			string string_ = "select ten from ChuDe;";
			DataTable dataTable = GClass19.CBA7F616.method_0(string_);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				list.Add(dataTable.Rows[i][0].ToString());
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<F6970D08> B824B007(string DC089316 = "")
	{
		List<F6970D08> result = new List<F6970D08>();
		try
		{
			string text = "";
			text = ((!(DC089316 != "")) ? "select id,tenchude,ngaytao,tieude,anh,video,noidung from BaiViet" : ("select id,tenchude,ngaytao,tieude,anh,video,noidung from BaiViet WHERE tenchude='" + DC089316 + "'"));
			DataTable source = GClass19.CBA7F616.method_0(text);
			result = (from ECA7B4BF in source.AsEnumerable()
				select new F6970D08
				{
					AEB64C30 = Convert.ToInt32(ECA7B4BF["id"]),
					String_0 = Convert.ToString(ECA7B4BF["tenChuDe"]),
					ED343212 = Convert.ToString(ECA7B4BF["ngaytao"]),
					E087CA09 = Convert.ToString(ECA7B4BF["anh"]),
					String_1 = Convert.ToString(ECA7B4BF["video"]),
					F0BE8C03 = Convert.ToString(ECA7B4BF["tieude"]),
					String_2 = Convert.ToString(ECA7B4BF["noidung"])
				}).ToList();
		}
		catch
		{
		}
		return result;
	}

	public static bool smethod_19(int int_0)
	{
		bool result = false;
		if (GClass19.CBA7F616.method_1("delete from BaiViet where id=" + int_0) > 0)
		{
			result = true;
		}
		return result;
	}

	public static bool smethod_20(string string_0)
	{
		bool flag = false;
		try
		{
			string string_ = "delete from ChuDe where ten='" + string_0 + "'";
			if (GClass19.CBA7F616.method_1(string_) > 0)
			{
				D432E6A0(string_0);
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public static bool D432E6A0(string string_0)
	{
		bool result = false;
		if (GClass19.CBA7F616.method_1("delete from BaiViet where tenchude='" + string_0 + "'") > 0)
		{
			result = true;
		}
		return result;
	}

	public static bool smethod_21(string string_0)
	{
		bool result = true;
		try
		{
			string string_ = "insert into ChuDe values('" + string_0 + "')";
			GClass19.CBA7F616.method_1(string_);
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static List<F6970D08> smethod_22()
	{
		List<F6970D08> result = new List<F6970D08>();
		try
		{
			string string_ = "select id, tenChuDe,ngaytao,tieude,anh,video,noidung from BaiViet ORDER BY id DESC LIMIT 1";
			DataTable source = GClass19.CBA7F616.method_0(string_);
			result = (from dataRow_0 in source.AsEnumerable()
				select new F6970D08
				{
					AEB64C30 = Convert.ToInt32(dataRow_0["id"]),
					String_0 = Convert.ToString(dataRow_0["tenChuDe"]),
					ED343212 = Convert.ToString(dataRow_0["ngaytao"]),
					E087CA09 = Convert.ToString(dataRow_0["anh"]),
					String_1 = Convert.ToString(dataRow_0["video"]),
					F0BE8C03 = Convert.ToString(dataRow_0["tieude"]),
					String_2 = Convert.ToString(dataRow_0["noidung"])
				}).ToList();
		}
		catch
		{
		}
		return result;
	}

	public static bool smethod_23(int A08E3190, F6970D08 f6970D08_0)
	{
		bool result = true;
		try
		{
			string text = "";
			if (f6970D08_0.F0BE8C03 != null)
			{
				text = text + "tieude = '" + f6970D08_0.F0BE8C03.Replace("'", "''") + "',";
			}
			if (f6970D08_0.E087CA09 != null)
			{
				text = text + "anh = '" + f6970D08_0.E087CA09 + "',";
			}
			if (f6970D08_0.String_2 != null)
			{
				text = text + "noidung = '" + f6970D08_0.String_2.Replace("'", "''") + "',";
			}
			if (f6970D08_0.ED343212 != null)
			{
				text = text + "ngaytao = '" + f6970D08_0.ED343212 + "',";
			}
			if (f6970D08_0.String_0 != null)
			{
				text = text + "tenchude = '" + f6970D08_0.String_0 + "',";
			}
			if (f6970D08_0.String_1 != null)
			{
				text = text + "video = '" + f6970D08_0.String_1 + "',";
			}
			text = text.TrimEnd(',');
			if (text != "")
			{
				string string_ = "UPDATE BaiViet SET " + text + " WHERE id=" + A08E3190;
				GClass19.CBA7F616.method_1(string_);
				return true;
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static bool smethod_24(string string_0, string string_1)
	{
		bool result = true;
		try
		{
			string string_2 = "UPDATE ChuDe SET ten = '" + string_1 + "' WHERE ten='" + string_0 + "'";
			if (GClass19.CBA7F616.method_1(string_2) > 0)
			{
				List<F6970D08> list = B824B007(string_0);
				for (int i = 0; i < list.Count; i++)
				{
					smethod_23(list[i].AEB64C30, new F6970D08
					{
						String_0 = string_1
					});
				}
				return result;
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	public static bool E035E9AB(string F7B21792, F6970D08 B11A8A1B)
	{
		bool result = true;
		try
		{
			string string_ = "insert into BaiViet(tenChuDe, tieude, noidung, ngaytao, anh,video) values('" + F7B21792 + "','" + B11A8A1B.F0BE8C03.Replace("'", "''") + "','" + B11A8A1B.String_2.Replace("'", "''") + "','" + B11A8A1B.ED343212 + "','" + B11A8A1B.E087CA09 + "','" + B11A8A1B.String_1 + "')";
			GClass19.CBA7F616.method_1(string_);
			return result;
		}
		catch
		{
			return false;
		}
	}

	internal static DataTable smethod_25(string E1AD3903)
	{
		DataTable result = new DataTable();
		try
		{
			string dEACDE = "SELECT pass, cookie1, email, fa2, proxy FROM accounts WHERE uid='" + E1AD3903 + "'AND active=1";
			result = Class52.E70CE588(dEACDE);
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "GetPassByUid");
		}
		return result;
	}

	public static DataTable E53D4230(List<string> DC1F7E89, bool bool_0 = true)
	{
		DataTable result = new DataTable();
		try
		{
			if (DC1F7E89[0].StartsWith("@"))
			{
				List<string> list = new List<string>();
				string text = "";
				for (int i = 0; i < DC1F7E89.Count; i++)
				{
					text = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.email Like ('%" + DC1F7E89[i] + "%') and t1.active=" + (bool_0 ? 1 : 0);
					list.Add(text);
				}
				result = Class52.smethod_1(list);
			}
			else if (DC1F7E89[0].Contains("@"))
			{
				int num = 100;
				int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)DC1F7E89.Count * 1.0 / 100.0)));
				List<string> list2 = new List<string>();
				string text2 = "";
				for (int j = 0; j < num2; j++)
				{
					text2 = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.email IN ('" + string.Join("','", DC1F7E89.GetRange(num * j, (num * j + num <= DC1F7E89.Count) ? num : (DC1F7E89.Count % num))) + "') and t1.active=" + (bool_0 ? 1 : 0) + " ORDER BY t1.email";
					list2.Add(text2);
				}
				result = Class52.smethod_1(list2);
			}
			else
			{
				int num3 = 100;
				int num4 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)DC1F7E89.Count * 1.0 / 100.0)));
				List<string> list3 = new List<string>();
				string text3 = "";
				for (int k = 0; k < num4; k++)
				{
					text3 = "SELECT t1.*, t2.name AS nameFile FROM accounts t1 JOIN files t2 ON t1.idfile=t2.id WHERE t1.uid IN ('" + string.Join("','", DC1F7E89.GetRange(num3 * k, (num3 * k + num3 <= DC1F7E89.Count) ? num3 : (DC1F7E89.Count % num3))) + "') and t1.active=" + (bool_0 ? 1 : 0) + " ORDER BY t1.uid";
					list3.Add(text3);
				}
				result = Class52.smethod_1(list3);
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "GetAccFromFile");
		}
		return result;
	}

	public static string FF8CAB82(string string_0)
	{
		try
		{
			DataTable dataTable = Class52.E70CE588("SELECT email, passmail FROM accounts WHERE id = " + string_0);
			return dataTable.Rows[0]["email"]?.ToString() + "|" + dataTable.Rows[0]["passmail"];
		}
		catch (Exception)
		{
		}
		return "|";
	}

	public static bool smethod_26(List<string> list_0)
	{
		bool result = false;
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			List<string> list = new List<string>();
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text = "update accounts set pass=pass_old, pass_old=pass where id IN (" + string.Join(",", list_0.GetRange(num * i, (num * i + num <= list_0.Count) ? num : (list_0.Count % num))) + ")";
				list.Add(text);
			}
			result = Class52.smethod_0(list) > 0;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool CA8BAA1C(List<string> list_0)
	{
		bool result = false;
		try
		{
			int num = 100;
			int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list_0.Count * 1.0 / 100.0)));
			List<string> list = new List<string>();
			string text = "";
			for (int i = 0; i < num2; i++)
			{
				text = "update accounts set email=email_old, email_old=email, passmail=passmail_old, passmail_old=passmail where id IN (" + string.Join(",", list_0.GetRange(num * i, (num * i + num <= list_0.Count) ? num : (list_0.Count % num))) + ")";
				list.Add(text);
			}
			result = Class52.smethod_0(list) > 0;
			return result;
		}
		catch
		{
			return result;
		}
	}

	public static bool smethod_27(string string_0, string string_1)
	{
		bool result = false;
		try
		{
			string text = Class52.E70CE588("SELECT STT FROM files WHERE id = " + string_0).Rows[0]["STT"].ToString();
			string text2 = Class52.E70CE588("SELECT STT FROM files WHERE id = " + string_1).Rows[0]["STT"].ToString();
			string dC152A = "UPDATE files SET STT = " + text2 + " WHERE id = " + string_0;
			string dC152A2 = "UPDATE files SET STT = " + text + " WHERE id = " + string_1;
			if (Class52.D9990236(dC152A) > 0 && Class52.D9990236(dC152A2) > 0)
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
}
