using System.Data;
using System.Data.SQLite;

public class GClass19
{
	internal static GClass19 CB95A6AD;

	internal string string_0 = "Data Source=database/db_post.db;Version=3;";

	public static GClass19 CBA7F616
	{
		get
		{
			if (CB95A6AD == null)
			{
				CB95A6AD = new GClass19();
			}
			return CB95A6AD;
		}
		private set
		{
			CB95A6AD = value;
		}
	}

	private GClass19()
	{
	}

	public DataTable method_0(string string_1)
	{
		DataTable dataTable = new DataTable();
		using (SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0))
		{
			sQLiteConnection.Open();
			SQLiteCommand cmd = new SQLiteCommand(string_1, sQLiteConnection);
			SQLiteDataAdapter sQLiteDataAdapter = new SQLiteDataAdapter(cmd);
			sQLiteDataAdapter.Fill(dataTable);
			sQLiteConnection.Close();
		}
		return dataTable;
	}

	public int method_1(string string_1)
	{
		int result = 0;
		try
		{
			using SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0);
			sQLiteConnection.Open();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(string_1, sQLiteConnection);
			result = sQLiteCommand.ExecuteNonQuery();
			sQLiteConnection.Close();
		}
		catch
		{
		}
		return result;
	}

	public object method_2(string D6052EAB)
	{
		object result = 0;
		using (SQLiteConnection sQLiteConnection = new SQLiteConnection(string_0))
		{
			sQLiteConnection.Open();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(D6052EAB, sQLiteConnection);
			long num = (long)sQLiteCommand.ExecuteScalar();
			result = (int)num;
			sQLiteConnection.Close();
		}
		return result;
	}
}
