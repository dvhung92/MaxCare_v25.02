using System;
using System.Data;
using System.Data.SQLite;

public class GClass28
{
	internal static GClass28 gclass28_0;

	internal string string_0 = "Data Source=interact\\interact.sqlite;Version=3;";

	internal SQLiteConnection sqliteConnection_0 = null;

	public static GClass28 GClass28_0
	{
		get
		{
			if (gclass28_0 == null)
			{
				gclass28_0 = new GClass28();
			}
			return gclass28_0;
		}
		private set
		{
			gclass28_0 = value;
		}
	}

	private GClass28()
	{
	}

	private void method_0()
	{
		try
		{
			if (sqliteConnection_0 == null)
			{
				sqliteConnection_0 = new SQLiteConnection(string_0);
			}
			if (sqliteConnection_0.State == ConnectionState.Closed)
			{
				sqliteConnection_0.Open();
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_57(exception_, "CheckConnectServer");
		}
	}

	public DataTable method_1(string D0992896)
	{
		DataTable dataTable = new DataTable();
		try
		{
			method_0();
			SQLiteCommand cmd = new SQLiteCommand(D0992896, sqliteConnection_0);
			SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(cmd);
			sQLiteDataAdapter.Fill(dataTable);
		}
		catch
		{
		}
		return dataTable;
	}

	public int method_2(string string_1)
	{
		int result = 0;
		try
		{
			method_0();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(string_1, sqliteConnection_0);
			result = sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception)
		{
		}
		return result;
	}

	public int method_3(string BD921B2E)
	{
		int result = -1;
		try
		{
			method_0();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(BD921B2E, sqliteConnection_0);
			long num = (long)sQLiteCommand.ExecuteScalar();
			result = (int)num;
		}
		catch
		{
		}
		return result;
	}
}
