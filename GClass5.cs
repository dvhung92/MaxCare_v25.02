using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

public class GClass5
{
	internal static GClass5 F392A888;

	internal string E737FA31 = "Data Source=" + E638E032.string_0 + "\\database\\db_maxcare.sqlite;Version=3;";

	internal SQLiteConnection BB18F787 = null;

	public static GClass5 AB84B3BF
	{
		get
		{
			if (F392A888 == null)
			{
				F392A888 = new GClass5();
			}
			return F392A888;
		}
		private set
		{
			F392A888 = value;
		}
	}

	private GClass5()
	{
	}

	private void A3165290()
	{
		try
		{
			string text = "Data Source=" + E638E032.string_0 + "\\database\\db_maxcare.sqlite;Version=3;";
			if (text != E737FA31)
			{
				E737FA31 = text;
				if (BB18F787.State == ConnectionState.Open)
				{
					BB18F787.Close();
				}
				BB18F787.ConnectionString = E737FA31;
				BB18F787.Open();
			}
			else
			{
				if (BB18F787 == null)
				{
					BB18F787 = new SQLiteConnection(E737FA31);
				}
				if (BB18F787.State == ConnectionState.Closed)
				{
					BB18F787.Open();
				}
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_57(exception_, "CheckConnectServer");
		}
	}

	public DataTable method_0(string string_0)
	{
		DataTable dataTable = new DataTable();
		try
		{
			A3165290();
			SQLiteCommand cmd = new SQLiteCommand(string_0, BB18F787);
			SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(cmd);
			sQLiteDataAdapter.Fill(dataTable);
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "ExecuteQuery");
		}
		return dataTable;
	}

	public DataTable method_1(List<string> list_0)
	{
		DataTable dataTable = new DataTable();
		try
		{
			A3165290();
			for (int i = 0; i < list_0.Count; i++)
			{
				string commandText = list_0[i];
				SQLiteCommand cmd = new SQLiteCommand(commandText, BB18F787);
				SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(cmd);
				sQLiteDataAdapter.Fill(dataTable);
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "ExecuteQuery");
		}
		return dataTable;
	}

	public int D5183F93(List<string> list_0)
	{
		int result = 0;
		try
		{
			A3165290();
			for (int i = 0; i < list_0.Count; i++)
			{
				string commandText = list_0[i];
				SQLiteCommand sQLiteCommand = new SQLiteCommand(commandText, BB18F787);
				result = sQLiteCommand.ExecuteNonQuery();
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "ExecuteNonQuery");
		}
		return result;
	}

	public int A5BBD012(string string_0)
	{
		int result = 0;
		try
		{
			A3165290();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(string_0, BB18F787);
			result = sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "ExecuteNonQuery: " + string_0);
		}
		return result;
	}

	public int method_2(string string_0)
	{
		int result = 0;
		try
		{
			A3165290();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(string_0, BB18F787);
			long num = (long)sQLiteCommand.ExecuteScalar();
			result = (int)num;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "ExecuteScalar: " + string_0);
		}
		return result;
	}
}
