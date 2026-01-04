using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class GClass18
{
	public static string EB2AF72C(string BE913829)
	{
		string text = "";
		if (E638E032.A1B75A85() == "VN")
		{
			return BE913829;
		}
		if (BE913829 == "")
		{
			return BE913829;
		}
		text = smethod_5(BE913829);
		if (text == "")
		{
			text = BE913829;
		}
		return text;
	}

	public static void smethod_0(Control control_0, string string_0 = "VN")
	{
		if (control_0.Text.ToLower().Contains("(ẩn)"))
		{
			if (E638E032.bool_0)
			{
				control_0.Text = control_0.Text.Replace("(ẩn)", "");
			}
			else
			{
				control_0.Visible = false;
			}
		}
		control_0.Text = EB2AF72C(control_0.Text);
	}

	public static void smethod_1(ToolStripItem toolStripItem_0, string A90D0B22 = "VN")
	{
		if (toolStripItem_0.Text.ToLower().Contains("(ẩn)"))
		{
			if (E638E032.bool_0)
			{
				toolStripItem_0.Text = toolStripItem_0.Text.Replace("(ẩn)", "");
			}
			else
			{
				toolStripItem_0.Visible = false;
			}
		}
		toolStripItem_0.Text = EB2AF72C(toolStripItem_0.Text);
	}

	public static void D29DD915(DataGridViewColumn dataGridViewColumn_0, string string_0 = "VN")
	{
		dataGridViewColumn_0.HeaderText = EB2AF72C(dataGridViewColumn_0.HeaderText);
	}

	public static IEnumerable<Control> smethod_2(Control control_0)
	{
		IEnumerable<Control> enumerable = control_0.Controls.Cast<Control>();
		return enumerable.SelectMany((Control control_0) => smethod_2(control_0)).Concat(enumerable);
	}

	public static void smethod_3(Control AD98EB34)
	{
		IEnumerable<Control> enumerable = smethod_2(AD98EB34);
		foreach (Control item in enumerable)
		{
			if (item is DataGridView)
			{
				foreach (DataGridViewColumn column in (item as DataGridView).Columns)
				{
					D29DD915(column);
				}
			}
			else if (item is MenuStrip)
			{
				foreach (ToolStripMenuItem item2 in (item as MenuStrip).Items)
				{
					smethod_1(item2);
					if (item2.HasDropDownItems)
					{
						smethod_4(item2);
					}
				}
			}
			else if (item is StatusStrip)
			{
				foreach (ToolStripItem item3 in (item as StatusStrip).Items)
				{
					smethod_1(item3);
				}
			}
			else if (item is RichTextBox)
			{
				(item as RichTextBox).smethod_7();
				smethod_0(item);
			}
			else
			{
				smethod_0(item);
			}
		}
	}

	public static void EC91E286(ContextMenuStrip C2090912)
	{
		foreach (ToolStripMenuItem item in C2090912.Items)
		{
			smethod_1(item);
			if (item.HasDropDownItems)
			{
				smethod_4(item);
			}
		}
	}

	public static void smethod_4(ToolStripMenuItem toolStripMenuItem_0)
	{
		foreach (ToolStripMenuItem dropDownItem in toolStripMenuItem_0.DropDownItems)
		{
			smethod_1(dropDownItem);
			if (dropDownItem.HasDropDownItems)
			{
				smethod_4(dropDownItem);
			}
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetLanguage(byte[] byte_0);

	public static string smethod_5(string string_0)
	{
		byte[] byte_ = GClass6.C2Go(string_0);
		return GClass6.ParseData(GetLanguage(byte_));
	}
}
