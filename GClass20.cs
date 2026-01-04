using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public static class GClass20
{
	public static Bitmap smethod_0(this string BC2AC626)
	{
		try
		{
			byte[] array = Convert.FromBase64String(BC2AC626);
			MemoryStream memoryStream = new MemoryStream(array, 0, array.Length);
			memoryStream.Write(array, 0, array.Length);
			Image original = Image.FromStream(memoryStream, useEmbeddedColorManagement: true);
			return new Bitmap(original);
		}
		catch
		{
		}
		return null;
	}

	public static void smethod_1(this Control control_0, bool F90DCFA6 = true)
	{
		try
		{
			control_0.Invoke((MethodInvoker)delegate
			{
				control_0.Enabled = F90DCFA6;
			});
		}
		catch
		{
		}
	}

	public static void smethod_2(this Control control_0, string AEADD624)
	{
		try
		{
			control_0.Invoke((MethodInvoker)delegate
			{
				control_0.Text = AEADD624;
			});
		}
		catch
		{
		}
	}

	public static string B7ADB703(this string string_0)
	{
		return WebUtility.UrlEncode(string_0);
	}

	public static string smethod_3(this string DA269317)
	{
		return WebUtility.HtmlDecode(DA269317);
	}

	public static void B0B068A6(this Form F020149C)
	{
		if (F020149C.WindowState == FormWindowState.Maximized)
		{
			F020149C.WindowState = FormWindowState.Normal;
			return;
		}
		Rectangle workingArea = Screen.FromHandle(F020149C.Handle).WorkingArea;
		workingArea.Location = new Point(0, 0);
		F020149C.MaximumSize = workingArea.Size;
		F020149C.WindowState = FormWindowState.Maximized;
	}

	public static void smethod_4(this Control control_0, string string_0 = "Search...")
	{
		control_0.Tag = string_0;
		if (control_0.Text == "" || control_0.Text == string_0)
		{
			control_0.Text = string_0;
			control_0.ForeColor = Color.Gray;
		}
		control_0.Leave += smethod_6;
		control_0.Enter += smethod_5;
	}

	private static void smethod_5(object sender, EventArgs e)
	{
		Control control = sender as Control;
		if (control.Text == control.Tag.ToString())
		{
			control.Text = "";
			control.ForeColor = Color.Black;
		}
	}

	private static void smethod_6(object sender, EventArgs e)
	{
		Control control = sender as Control;
		if (control.Text == "")
		{
			control.Text = control.Tag.ToString();
			control.ForeColor = Color.Gray;
		}
	}

	public static void smethod_7(this RichTextBox richTextBox_0)
	{
		ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem("Select All");
		ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("Copy");
		ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem("Cut");
		ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem("Paste");
		toolStripMenuItem.Click += delegate
		{
			richTextBox_0.SelectAll();
		};
		toolStripMenuItem2.Click += delegate
		{
			richTextBox_0.Copy();
		};
		toolStripMenuItem3.Click += delegate
		{
			richTextBox_0.Cut();
		};
		toolStripMenuItem4.Click += delegate
		{
			richTextBox_0.Paste();
		};
		contextMenuStrip.Items.Add(toolStripMenuItem);
		contextMenuStrip.Items.Add(toolStripMenuItem2);
		contextMenuStrip.Items.Add(toolStripMenuItem3);
		contextMenuStrip.Items.Add(toolStripMenuItem4);
		richTextBox_0.ContextMenuStrip = contextMenuStrip;
	}

	public static Dictionary<string, List<string>> smethod_8(this Dictionary<string, List<string>> dictionary_0)
	{
		return dictionary_0.ToDictionary((KeyValuePair<string, List<string>> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<string, List<string>> D03CFCB3) => new List<string>(D03CFCB3.Value));
	}

	public static List<string> smethod_9(this RichTextBox FA26A435)
	{
		return FA26A435.Text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	public static List<string> smethod_10(this List<string> CFB2D984)
	{
		return CFB2D984.Where((string string_0) => !string.IsNullOrWhiteSpace(string_0)).ToList();
	}
}
