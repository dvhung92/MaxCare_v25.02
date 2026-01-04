using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public class GClass22
{
	internal static Dictionary<DataGridView, bool> dictionary_0 = new Dictionary<DataGridView, bool>();

	public static void AB214B09(DataGridView D59E8E0D, bool bool_0)
	{
		try
		{
			if (!dictionary_0.ContainsKey(D59E8E0D))
			{
				dictionary_0.Add(D59E8E0D, value: true);
			}
			if (dictionary_0[D59E8E0D] == bool_0)
			{
				return;
			}
			D59E8E0D.Invoke((MethodInvoker)delegate
			{
				foreach (DataGridViewColumn column in D59E8E0D.Columns)
				{
					column.SortMode = (bool_0 ? DataGridViewColumnSortMode.Automatic : DataGridViewColumnSortMode.NotSortable);
				}
			});
			dictionary_0[D59E8E0D] = bool_0;
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_0(DataGridView dataGridView_0, int int_0)
	{
		if (int_0 == -1)
		{
			for (int i = 0; i < dataGridView_0.RowCount; i++)
			{
				BFA62E00(dataGridView_0, i, -1);
			}
		}
		else
		{
			BFA62E00(dataGridView_0, int_0, -1);
		}
	}

	public static void BFA62E00(DataGridView dataGridView_0, int AE31F7B5, int E32F333B)
	{
		if (E32F333B == -1)
		{
			string text = smethod_2(dataGridView_0, AE31F7B5, "cInfo");
			if (text == "Live")
			{
				E32F333B = 2;
			}
			else if (text.Contains("Die") || text.Contains("Checkpoint") || text.Contains("Changed pass"))
			{
				E32F333B = 1;
			}
		}
		switch (GClass21.smethod_0("configGeneral").method_4("typePhanBietMau"))
		{
		case 0:
			switch (E32F333B)
			{
			case 0:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.BackColor = Color.White;
				break;
			case 1:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.BackColor = Color.FromArgb(255, 182, 193);
				break;
			case 2:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 182);
				break;
			}
			break;
		case 1:
			switch (E32F333B)
			{
			case 0:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.ForeColor = Color.Black;
				break;
			case 1:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.ForeColor = Color.Red;
				break;
			case 2:
				dataGridView_0.Rows[AE31F7B5].DefaultCellStyle.ForeColor = Color.Green;
				break;
			}
			break;
		}
	}

	public static void DDB93EB4(DataGridView F0346F2F, int int_0, string E295463B, int AC8D788A = 0, string string_0 = "Đơ\u0323i {time} giây...")
	{
		try
		{
			int tickCount = Environment.TickCount;
			while (true)
			{
				int num = AC8D788A - (Environment.TickCount - tickCount) / 1000;
				if (num > 0)
				{
					smethod_3(F0346F2F, int_0, E295463B, string_0.Replace("{time}", num.ToString()));
					GClass6.smethod_47(0.5);
					continue;
				}
				break;
			}
		}
		catch
		{
		}
	}

	public static string smethod_1(DataGridView dataGridView_0, int int_0, int int_1)
	{
		string string_0 = "";
		try
		{
			if (dataGridView_0.Rows[int_0].Cells[int_1].Value == null)
			{
				return "";
			}
			try
			{
				string_0 = dataGridView_0.Rows[int_0].Cells[int_1].Value.ToString();
			}
			catch
			{
				dataGridView_0.Invoke((MethodInvoker)delegate
				{
					string_0 = dataGridView_0.Rows[int_0].Cells[int_1].Value.ToString();
				});
			}
		}
		catch
		{
		}
		return string_0;
	}

	public static string smethod_2(DataGridView dataGridView_0, int E6266037, string A52EE6BB)
	{
		string string_0 = "";
		try
		{
			if (dataGridView_0.Rows[E6266037].Cells[A52EE6BB].Value == null)
			{
				return "";
			}
			try
			{
				string_0 = dataGridView_0.Rows[E6266037].Cells[A52EE6BB].Value.ToString();
			}
			catch
			{
				dataGridView_0.Invoke((MethodInvoker)delegate
				{
					string_0 = dataGridView_0.Rows[E6266037].Cells[A52EE6BB].Value.ToString();
				});
			}
		}
		catch
		{
		}
		return string_0;
	}

	public static void DA9B5C80(DataGridView dataGridView_0, int int_0, int int_1, object DCB080B9)
	{
		try
		{
			try
			{
				dataGridView_0.Invoke((MethodInvoker)delegate
				{
					dataGridView_0.Rows[int_0].Cells[int_1].Value = DCB080B9;
				});
			}
			catch
			{
				dataGridView_0.Rows[int_0].Cells[int_1].Value = DCB080B9;
			}
		}
		catch
		{
		}
	}

	public static void smethod_3(DataGridView AD184B80, int int_0, string string_0, object FA112E94)
	{
		try
		{
			if (Class78.bool_0 && string_0 == "cStatus")
			{
				string c698218E = smethod_2(AD184B80, int_0, "cId");
				Class78.EC86ED9C(c698218E, FA112E94.ToString());
			}
			try
			{
				AD184B80.Invoke((MethodInvoker)delegate
				{
					AD184B80.Rows[int_0].Cells[string_0].Value = FA112E94;
				});
			}
			catch
			{
				AD184B80.Rows[int_0].Cells[string_0].Value = FA112E94;
			}
		}
		catch
		{
		}
	}

	public static void DD9E992D(DataGridView dataGridView_0, DataTable EA90D03F, bool FA960F88 = false)
	{
		if (FA960F88)
		{
			for (int i = 0; i < EA90D03F.Rows.Count; i++)
			{
				DataRow dataRow = EA90D03F.Rows[i];
				dataGridView_0.Rows.Add(false, dataGridView_0.RowCount + 1, dataRow["id"], dataRow["uid"], dataRow["token"], dataRow["cookie1"], dataRow["email"], dataRow["phone"], dataRow["name"], dataRow["follow"], dataRow["friends"], dataRow["groups"], dataRow["pages"], dataRow["pagePro5"], dataRow["birthday"], dataRow["gender"], dataRow["pass"], dataRow["mailrecovery"], dataRow["passmail"], dataRow["backup"], dataRow["fa2"], dataRow["useragent"], dataRow["proxy"], dataRow["dateCreateAcc"], dataRow["avatar"], dataRow["profile"], dataRow["nameFile"], dataRow["interactEnd"], dataRow["info"], dataRow["ghiChu"], dataRow["location"], dataRow["hometown"], dataRow["currentCity"], dataRow["dating"], dataRow["ads"], dataRow["bm"], dataRow["wallPosts"], dataRow["fbBlock"], dataRow["job"], dataRow["dateDelete"], Class78.smethod_0(dataRow["id"].ToString()));
			}
			return;
		}
		for (int j = 0; j < EA90D03F.Rows.Count; j++)
		{
			DataRow dataRow2 = EA90D03F.Rows[j];
			dataGridView_0.Rows.Add(false, dataGridView_0.RowCount + 1, dataRow2["id"], dataRow2["uid"], dataRow2["pass"], dataRow2["fa2"], dataRow2["token"], dataRow2["cookie1"], dataRow2["email"], dataRow2["email2"], dataRow2["passmail"], dataRow2["mailrecovery"], dataRow2["passmailrecovery"], dataRow2["phone"], dataRow2["name"], dataRow2["follow"], dataRow2["friends"], dataRow2["groups"], dataRow2["pages"], dataRow2["pagePro5"], dataRow2["birthday"], dataRow2["gender"], dataRow2["backup"], dataRow2["useragent"], dataRow2["proxy"], dataRow2["dateCreateAcc"], dataRow2["avatar"], dataRow2["profile"], dataRow2["nameFile"], dataRow2["interactEnd"], dataRow2["info"], dataRow2["ghiChu"], dataRow2["status282"], dataRow2["location"], dataRow2["hometown"], dataRow2["currentCity"], dataRow2["dating"], dataRow2["ads"], dataRow2["bm"], dataRow2["wallPosts"], dataRow2["fbBlock"], dataRow2["job"], dataRow2["kichban"], Class78.smethod_0(dataRow2["id"].ToString()));
		}
	}

	internal static void A99DAB37(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		try
		{
			List<string> list = new List<string> { "cStt", "cFriend", "cGroup", "cFollow", "cPage", "cPagePro5", "cBM" };
			string text = dataGridViewSortCompareEventArgs_0.CellValue1.ToString().Trim();
			string text2 = dataGridViewSortCompareEventArgs_0.CellValue2.ToString().Trim();
			if (text == "" || text2 == "")
			{
				dataGridViewSortCompareEventArgs_0.SortResult = text.CompareTo(text2);
				dataGridViewSortCompareEventArgs_0.Handled = true;
				return;
			}
			if (list.Contains(dataGridViewSortCompareEventArgs_0.Column.Name))
			{
				if (!GClass6.A634CC94(text))
				{
					text = ((text != "") ? "-1" : "-2");
				}
				if (!GClass6.A634CC94(text2))
				{
					text2 = ((text2 != "") ? "-1" : "-2");
				}
				dataGridViewSortCompareEventArgs_0.SortResult = int.Parse(text).CompareTo(int.Parse(text2));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cWallPosts")
			{
				dataGridViewSortCompareEventArgs_0.SortResult = int.Parse(text.Replace("+", "")).CompareTo(int.Parse(text2.Replace("+", "")));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cInteractEnd")
			{
				dataGridViewSortCompareEventArgs_0.SortResult = GClass6.smethod_61(text).CompareTo(GClass6.smethod_61(text2));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cDateDelete")
			{
				dataGridViewSortCompareEventArgs_0.SortResult = GClass6.smethod_61(text, "HH:mm:ss dd/MM/yyyy").CompareTo(GClass6.smethod_61(text2, "HH:mm:ss dd/MM/yyyy"));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cJob")
			{
				string[] array = dataGridViewSortCompareEventArgs_0.CellValue1.ToString().Split(' ');
				string[] array2 = dataGridViewSortCompareEventArgs_0.CellValue2.ToString().Split(' ');
				string text3 = array[0].Trim().Substring(1, 10);
				string text4 = array2[0].Trim().Substring(1, 10);
				int num = int.Parse(array[1].Trim());
				int value = int.Parse(array2[1].Trim());
				if (text3 == text4)
				{
					dataGridViewSortCompareEventArgs_0.SortResult = num.CompareTo(value);
				}
				else
				{
					DateTime dateTime = DateTime.ParseExact(text3, "dd/MM/yyyy", CultureInfo.InvariantCulture);
					DateTime value2 = DateTime.ParseExact(text4, "dd/MM/yyyy", CultureInfo.InvariantCulture);
					dataGridViewSortCompareEventArgs_0.SortResult = dateTime.CompareTo(value2);
				}
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cStatus282")
			{
				string[] array3 = dataGridViewSortCompareEventArgs_0.CellValue1.ToString().Split('-');
				string[] array4 = dataGridViewSortCompareEventArgs_0.CellValue2.ToString().Split('-');
				string text5 = array3[0].Trim();
				string text6 = array4[0].Trim();
				if (text5 == text6)
				{
					int num2 = 0;
					int num3 = 0;
					if (array3.Count() > 2)
					{
						num2 = int.Parse(array3[2].Trim().Split(' ')[0]);
					}
					if (array4.Count() > 2)
					{
						num3 = int.Parse(array4[2].Trim().Split(' ')[0]);
					}
					if (num2 != num3)
					{
						dataGridViewSortCompareEventArgs_0.SortResult = num2.CompareTo(num3);
					}
					else
					{
						string s = array3[1].Trim();
						string s2 = array4[1].Trim();
						DateTime dateTime2 = DateTime.ParseExact(s, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
						DateTime value3 = DateTime.ParseExact(s2, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
						dataGridViewSortCompareEventArgs_0.SortResult = dateTime2.CompareTo(value3);
					}
				}
				else
				{
					dataGridViewSortCompareEventArgs_0.SortResult = text5.CompareTo(text6);
				}
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cStatus")
			{
				string text7 = text;
				string strB = text2;
				if (text.StartsWith("("))
				{
					text7 = text.Substring(text.IndexOf(")") + 1).Trim();
				}
				if (text2.StartsWith("("))
				{
					strB = text2.Substring(text2.IndexOf(")") + 1).Trim();
				}
				dataGridViewSortCompareEventArgs_0.SortResult = text7.CompareTo(strB);
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cBirthday")
			{
				dataGridViewSortCompareEventArgs_0.SortResult = GClass6.smethod_61(text, "M/d/yyyy").CompareTo(GClass6.smethod_61(text2, "M/d/yyyy"));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cDateCreateAcc")
			{
				text = Regex.Match(text, "2\\d{3}").Value;
				text2 = Regex.Match(text2, "2\\d{3}").Value;
				if (!GClass6.A634CC94(text))
				{
					text = ((text != "") ? "-1" : "-2");
				}
				if (!GClass6.A634CC94(text2))
				{
					text2 = ((text2 != "") ? "-1" : "-2");
				}
				dataGridViewSortCompareEventArgs_0.SortResult = int.Parse(text).CompareTo(int.Parse(text2));
			}
			else if (dataGridViewSortCompareEventArgs_0.Column.Name == "cEmail" || dataGridViewSortCompareEventArgs_0.Column.Name == "cMailRecovery")
			{
				string text8 = "";
				string strB2 = "";
				if (text.Contains("@"))
				{
					text8 = text.Split('@')[1];
				}
				if (text2.Contains("@"))
				{
					strB2 = text2.Split('@')[1];
				}
				dataGridViewSortCompareEventArgs_0.SortResult = text8.CompareTo(strB2);
			}
			else
			{
				dataGridViewSortCompareEventArgs_0.SortResult = text.CompareTo(text2);
			}
		}
		catch (Exception)
		{
			dataGridViewSortCompareEventArgs_0.SortResult = 0;
		}
		dataGridViewSortCompareEventArgs_0.Handled = true;
	}
}
