using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fQuanLyTinNhan : Form
{
	[CompilerGenerated]
	private sealed class Class70
	{
		internal A00DA00E a00DA00E_0;

		internal Control control_0;

		internal void method_0()
		{
			SetParent(a00DA00E_0.E9313927.MainWindowHandle, control_0.Handle);
			MoveWindow(a00DA00E_0.E9313927.MainWindowHandle, -10, 0, control_0.Size.Width + 20, control_0.Size.Height + 20, bool_0: false);
		}
	}

	[CompilerGenerated]
	private sealed class AA157A2C
	{
		internal string string_0;

		internal fQuanLyTinNhan F404E7BF;

		internal void method_0()
		{
			F404E7BF.tabMain.TabPages.Remove(F404E7BF.tabMain.TabPages[string_0]);
		}
	}

	[CompilerGenerated]
	private sealed class EE094505
	{
		internal int B09DD003;

		internal List<int> list_0;

		internal fQuanLyTinNhan fQuanLyTinNhan_0;

		internal void method_0()
		{
			try
			{
				int num = 0;
				while (num < list_0.Count && fQuanLyTinNhan_0.F6145FA3.Count < B09DD003)
				{
					Class71 CS_0024_003C_003E8__locals0 = new Class71
					{
						EE12580A = this,
						int_0 = list_0[num++]
					};
					if (CS_0024_003C_003E8__locals0.int_0 != 0)
					{
						Thread.Sleep(E638E032.random_0.Next(GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom"), GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo") + 1) * 1000);
					}
					Thread thread = new Thread((ThreadStart)delegate
					{
						try
						{
							CS_0024_003C_003E8__locals0.EE12580A.fQuanLyTinNhan_0.C2B1889E(CS_0024_003C_003E8__locals0.int_0);
						}
						catch (Exception exception_2)
						{
							GClass6.smethod_56(null, exception_2);
						}
					})
					{
						Name = CS_0024_003C_003E8__locals0.int_0.ToString()
					};
					fQuanLyTinNhan_0.F6145FA3.Add(thread);
					GClass6.smethod_47(1.0);
					thread.Start();
				}
				for (int i = 0; i < fQuanLyTinNhan_0.F6145FA3.Count; i++)
				{
					fQuanLyTinNhan_0.F6145FA3[i].Join();
				}
			}
			catch (Exception exception_)
			{
				GClass6.smethod_56(null, exception_);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class71
	{
		internal int int_0;

		internal EE094505 EE12580A;

		internal void method_0()
		{
			try
			{
				EE12580A.fQuanLyTinNhan_0.C2B1889E(int_0);
			}
			catch (Exception exception_)
			{
				GClass6.smethod_56(null, exception_);
			}
		}
	}

	[CompilerGenerated]
	private sealed class E6B2D207
	{
		internal fQuanLyTinNhan fQuanLyTinNhan_0;

		internal TabPage D01BC8BA;

		internal void C402C101()
		{
			fQuanLyTinNhan_0.tabMain.ItemSize = new Size(0, 1);
			fQuanLyTinNhan_0.tabMain.TabPages.Add(D01BC8BA);
		}
	}

	[CompilerGenerated]
	private sealed class AC3D7238
	{
		internal string F12EAD8C;

		internal fQuanLyTinNhan B31E6937;

		internal MethodInvoker methodInvoker_0;

		internal void A11E2A89()
		{
			B31E6937.tabMain.TabPages.Remove(B31E6937.tabMain.TabPages[F12EAD8C]);
		}
	}

	internal List<string> C23CE795 = new List<string>();

	internal List<Thread> F6145FA3 = null;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl F50818BC;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip F40BAF23;

	internal Panel pnlHeader;

	internal PictureBox E9840911;

	internal Button CB303390;

	internal Button button1;

	internal Button F713D1B3;

	internal BunifuCustomLabel E18C0394;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal TabControl tabMain;

	internal DataGridView AABFD88D;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal Panel panel2;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewImageColumn EEB88415;

	internal DataGridViewTextBoxColumn D89BB193;

	internal DataGridViewTextBoxColumn cUid;

	internal DataGridViewTextBoxColumn cPassword;

	internal DataGridViewTextBoxColumn cFa2;

	internal DataGridViewTextBoxColumn cCookies;

	internal DataGridViewTextBoxColumn cProxy;

	internal DataGridViewTextBoxColumn cGhiChu;

	internal DataGridViewTextBoxColumn DAA39698;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern long SetParent(IntPtr A83F6101, IntPtr intptr_0);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool MoveWindow(IntPtr AE93A707, int int_0, int int_1, int E6B3D4B1, int int_2, bool bool_0);

	public fQuanLyTinNhan(List<string> F7AABC92)
	{
		InitializeComponent();
		GClass6.smethod_28("avatar");
		C23CE795 = F7AABC92;
		base.Width = Screen.PrimaryScreen.WorkingArea.Width;
		base.Height = Screen.PrimaryScreen.WorkingArea.Height;
		GClass18.smethod_3(this);
	}

	public int method_0()
	{
		int result = 0;
		try
		{
			result = AABFD88D.SelectedRows.Count;
		}
		catch
		{
		}
		return result;
	}

	public void F3870BA8(object sender, EventArgs e)
	{
		Close();
	}

	private void DF30EE8A(object sender, EventArgs e)
	{
		if (base.WindowState == FormWindowState.Maximized)
		{
			base.WindowState = FormWindowState.Normal;
			return;
		}
		Rectangle workingArea = Screen.FromHandle(base.Handle).WorkingArea;
		workingArea.Location = new Point(0, 0);
		base.MaximizedBounds = workingArea;
		base.WindowState = FormWindowState.Maximized;
	}

	public void EF9682B9(int int_0, string F5B9EF3B, object object_0, bool BE94C7AE = true)
	{
		if (BE94C7AE || !(object_0.ToString().Trim() == ""))
		{
			GClass22.smethod_3(AABFD88D, int_0, F5B9EF3B, object_0);
		}
	}

	public string E8A4778E(int int_0, string string_0)
	{
		return GClass22.smethod_2(AABFD88D, int_0, string_0);
	}

	private void CB303390_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	private void method_1()
	{
		for (int i = 0; i < C23CE795.Count; i++)
		{
			string[] array = C23CE795[i].Split('|');
			AABFD88D.Rows.Add(AABFD88D.RowCount + 1, Image.FromFile("images\\no_avatar.png"), array[0] + "\r\n" + array[5], array[0], array[1], array[2], array[3], array[4], array[6], array[7]);
		}
	}

	private void fQuanLyTinNhan_Load(object sender, EventArgs e)
	{
		method_1();
	}

	private void AABFD88D_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void method_2(A00DA00E a00DA00E_0, Control E79D8431)
	{
		Invoke((MethodInvoker)delegate
		{
			SetParent(a00DA00E_0.E9313927.MainWindowHandle, E79D8431.Handle);
			MoveWindow(a00DA00E_0.E9313927.MainWindowHandle, -10, 0, E79D8431.Size.Width + 20, E79D8431.Size.Height + 20, bool_0: false);
		});
	}

	public int method_3(int int_0, string A51ECE83, string string_0, string C2B09715, TabPage tabPage_0, string string_1 = "", string string_2 = "")
	{
		int result = 0;
		int num = 0;
		try
		{
			if (A51ECE83 == "")
			{
				A51ECE83 = Regex.Match(string_1, "c_user=(\\d+)").Groups[1].Value;
			}
			A00DA00E a00DA00E = null;
			bool flag = false;
			string text = "";
			if (A51ECE83 != "")
			{
				text = GClass21.smethod_3() + "\\" + A51ECE83;
				if (!Directory.Exists(text))
				{
					text = "";
				}
			}
			a00DA00E = new A00DA00E
			{
				Boolean_2 = false,
				Point_0 = new Point(300, 500),
				Point_1 = new Point(0, -1000),
				String_1 = text
			};
			a00DA00E.CCBDF700 = int_0;
			a00DA00E.D21BA33B = A51ECE83;
			a00DA00E.String_3 = string_0;
			a00DA00E.String_4 = C2B09715;
			a00DA00E.String_5 = string_1;
			if (string_2 != "")
			{
				int int32_ = 0;
				if (string_2.EndsWith("*1"))
				{
					int32_ = 1;
				}
				if (string_2.EndsWith("*0") || string_2.EndsWith("*1"))
				{
					string_2 = string_2.Substring(0, string_2.Length - 2);
				}
				a00DA00E.String_9 = string_2;
				a00DA00E.Int32_1 = int32_;
			}
			do
			{
				(bool success, string error) tuple = a00DA00E.method_0();
				var (flag2, _) = tuple;
				_ = tuple.error;
				if (!flag2)
				{
					break;
				}
				if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP") && !a00DA00E.method_117())
				{
					a00DA00E.method_31();
					num++;
					continue;
				}
				method_2(a00DA00E, tabPage_0);
				if (!(flag = a00DA00E.D2B02E36("https://m.facebook.com/") == 1))
				{
					if (A51ECE83 != "" && string_0 != "")
					{
						flag = a00DA00E.method_123(-1, "https://m.facebook.com/") == "1";
					}
					else if (string_1 != "")
					{
						flag = GClass7.smethod_5(a00DA00E, string_1, "https://m.facebook.com/") == "1";
					}
				}
				if (!flag)
				{
					method_4(int_0, 1);
					string string_3 = AABFD88D.Rows[int_0].Cells[3].Value.ToString();
					tabMain.Invoke((MethodInvoker)delegate
					{
						tabMain.TabPages.Remove(tabMain.TabPages[string_3]);
					});
					break;
				}
				method_4(int_0, 2);
				a00DA00E.method_14("https://www.facebook.com/messages/t");
				string text2 = ADBF772A.smethod_4(A51ECE83, "avatar");
				if (File.Exists(text2))
				{
					AABFD88D.Rows[int_0].Cells[1].Value = Image.FromFile(text2);
				}
				break;
			}
			while (num < 3);
		}
		catch (Exception)
		{
		}
		return result;
	}

	private void method_4(int BD83CB13, int int_0)
	{
		switch (int_0)
		{
		case 1:
			AABFD88D.Rows[BD83CB13].DefaultCellStyle.BackColor = Color.FromArgb(255, 182, 193);
			break;
		case 2:
			AABFD88D.Rows[BD83CB13].DefaultCellStyle.BackColor = Color.FromArgb(212, 237, 182);
			break;
		case 3:
			AABFD88D.Rows[BD83CB13].DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);
			break;
		}
	}

	private void CD2F3517(string string_0, string string_1)
	{
		try
		{
			using WebClient webClient = new WebClient();
			byte[] buffer = webClient.DownloadData(string_0);
			using MemoryStream stream = new MemoryStream(buffer);
			using Image image = Image.FromStream(stream);
			try
			{
				image.Save(string_1 + ".png", ImageFormat.Png);
			}
			catch
			{
				image.Save(string_1 + ".jpg", ImageFormat.Jpeg);
			}
		}
		catch
		{
		}
	}

	private void DE1C9014(object sender, EventArgs e)
	{
		try
		{
			F6145FA3 = new List<Thread>();
			List<int> list_0 = new List<int>();
			foreach (DataGridViewRow selectedRow in AABFD88D.SelectedRows)
			{
				list_0.Add(selectedRow.Index);
			}
			int B09DD3 = list_0.Count;
			new Thread((ThreadStart)delegate
			{
				try
				{
					int num = 0;
					while (num < list_0.Count && F6145FA3.Count < B09DD3)
					{
						int int_0 = list_0[num++];
						if (int_0 != 0)
						{
							Thread.Sleep(E638E032.random_0.Next(GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom"), GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo") + 1) * 1000);
						}
						Thread thread = new Thread((ThreadStart)delegate
						{
							try
							{
								C2B1889E(int_0);
							}
							catch (Exception exception_3)
							{
								GClass6.smethod_56(null, exception_3);
							}
						})
						{
							Name = int_0.ToString()
						};
						F6145FA3.Add(thread);
						GClass6.smethod_47(1.0);
						thread.Start();
					}
					for (int i = 0; i < F6145FA3.Count; i++)
					{
						F6145FA3[i].Join();
					}
				}
				catch (Exception exception_2)
				{
					GClass6.smethod_56(null, exception_2);
				}
			}).Start();
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
		}
	}

	private void C2B1889E(int int_0)
	{
		int num = 0;
		string string_ = AABFD88D.Rows[int_0].Cells[6].Value.ToString();
		string text = AABFD88D.Rows[int_0].Cells[3].Value.ToString();
		string string_2 = AABFD88D.Rows[int_0].Cells[4].Value.ToString();
		string c2B = AABFD88D.Rows[int_0].Cells[5].Value.ToString();
		string string_3 = AABFD88D.Rows[int_0].Cells[7].Value.ToString();
		TabPage D01BC8BA = new TabPage();
		D01BC8BA.Name = text;
		D01BC8BA.Text = text;
		D01BC8BA.BackColor = Color.White;
		D01BC8BA.ForeColor = Color.White;
		for (int i = 0; i < tabMain.TabPages.Count; i++)
		{
			if (tabMain.TabPages[i].Name.ToString() == D01BC8BA.Name)
			{
				num++;
				break;
			}
		}
		if (num == 0)
		{
			tabMain.Invoke((MethodInvoker)delegate
			{
				tabMain.ItemSize = new Size(0, 1);
				tabMain.TabPages.Add(D01BC8BA);
			});
			method_3(int_0, text, string_2, c2B, D01BC8BA, string_, string_3);
		}
	}

	private void C5317E9D(object sender, EventArgs e)
	{
		try
		{
			string F12EAD8C = "";
			for (int i = 0; i < AABFD88D.SelectedRows.Count; i++)
			{
				F12EAD8C = AABFD88D.SelectedRows[i].Cells[3].Value.ToString();
				if (tabMain.TabPages.Contains(tabMain.TabPages[F12EAD8C]))
				{
					tabMain.Invoke((MethodInvoker)delegate
					{
						tabMain.TabPages.Remove(tabMain.TabPages[F12EAD8C]);
					});
					method_4(AABFD88D.SelectedRows[i].Index, 3);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void E6305803(object sender, DataGridViewCellEventArgs e)
	{
		string text = AABFD88D.SelectedRows[0].Cells[3].Value.ToString();
		int num = 0;
		while (true)
		{
			if (num < tabMain.TabPages.Count)
			{
				if (tabMain.TabPages[num].Name.ToString() == text)
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		tabMain.SelectedTab = tabMain.TabPages[text];
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void CAB67F30(object sender, EventArgs e)
	{
		method_5("Notes");
	}

	private void method_5(string string_0)
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < AABFD88D.SelectedRows.Count; i++)
			{
				list.Add(E8A4778E(AABFD88D.SelectedRows[i].Index, "cId"));
			}
			if (list.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n ta\u0300i khoa\u0309n câ\u0300n câ\u0323p nhâ\u0323t!", 3);
			}
			else
			{
				GClass6.smethod_29(new fUpdateData2(this, string_0));
			}
		}
		catch
		{
		}
	}

	protected override void Dispose(bool C8A5EB8D)
	{
		if (C8A5EB8D && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(C8A5EB8D);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		F50818BC = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		E9840911 = new System.Windows.Forms.PictureBox();
		CB303390 = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		F713D1B3 = new System.Windows.Forms.Button();
		E18C0394 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		F40BAF23 = new System.Windows.Forms.ToolTip(icontainer_0);
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		panel2 = new System.Windows.Forms.Panel();
		tabMain = new System.Windows.Forms.TabControl();
		AABFD88D = new System.Windows.Forms.DataGridView();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		EEB88415 = new System.Windows.Forms.DataGridViewImageColumn();
		D89BB193 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cUid = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cPassword = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cFa2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cCookies = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cProxy = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
		DAA39698 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E9840911).BeginInit();
		bunifuCards1.SuspendLayout();
		panel1.SuspendLayout();
		panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)AABFD88D).BeginInit();
		contextMenuStrip1.SuspendLayout();
		SuspendLayout();
		F50818BC.Fixed = true;
		F50818BC.Horizontal = true;
		F50818BC.TargetControl = pnlHeader;
		F50818BC.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(E9840911);
		pnlHeader.Controls.Add(CB303390);
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(F713D1B3);
		pnlHeader.Controls.Add(E18C0394);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(1080, 29);
		pnlHeader.TabIndex = 0;
		E9840911.Cursor = System.Windows.Forms.Cursors.Arrow;
		E9840911.Image = B912121A.D7043492;
		E9840911.Location = new System.Drawing.Point(6, 1);
		E9840911.Name = "pictureBox1";
		E9840911.Size = new System.Drawing.Size(34, 27);
		E9840911.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		E9840911.TabIndex = 12;
		E9840911.TabStop = false;
		CB303390.Cursor = System.Windows.Forms.Cursors.Hand;
		CB303390.Dock = System.Windows.Forms.DockStyle.Right;
		CB303390.FlatAppearance.BorderSize = 0;
		CB303390.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		CB303390.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		CB303390.ForeColor = System.Drawing.Color.White;
		CB303390.Image = B912121A.A9A85D23;
		CB303390.Location = new System.Drawing.Point(984, 0);
		CB303390.Name = "button2";
		CB303390.Size = new System.Drawing.Size(32, 29);
		CB303390.TabIndex = 0;
		CB303390.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		CB303390.UseVisualStyleBackColor = true;
		CB303390.Click += new System.EventHandler(CB303390_Click);
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.Dock = System.Windows.Forms.DockStyle.Right;
		button1.Enabled = false;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = B912121A.AF8E2C89;
		button1.Location = new System.Drawing.Point(1016, 0);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(32, 29);
		button1.TabIndex = 1;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(DF30EE8A);
		F713D1B3.Cursor = System.Windows.Forms.Cursors.Hand;
		F713D1B3.Dock = System.Windows.Forms.DockStyle.Right;
		F713D1B3.FlatAppearance.BorderSize = 0;
		F713D1B3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F713D1B3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F713D1B3.ForeColor = System.Drawing.Color.White;
		F713D1B3.Image = B912121A.FF26B42E;
		F713D1B3.Location = new System.Drawing.Point(1048, 0);
		F713D1B3.Name = "btnMinimize";
		F713D1B3.Size = new System.Drawing.Size(32, 29);
		F713D1B3.TabIndex = 2;
		F713D1B3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F713D1B3.UseVisualStyleBackColor = true;
		F713D1B3.Click += new System.EventHandler(F3870BA8);
		E18C0394.AutoSize = true;
		E18C0394.BackColor = System.Drawing.Color.Transparent;
		E18C0394.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E18C0394.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E18C0394.ForeColor = System.Drawing.Color.Black;
		E18C0394.Location = new System.Drawing.Point(43, 6);
		E18C0394.Name = "bunifuCustomLabel1";
		E18C0394.Size = new System.Drawing.Size(177, 16);
		E18C0394.TabIndex = 3;
		E18C0394.Text = "Quản lý tin nhắn hàng loạt";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = E18C0394;
		bunifuDragControl_0.Vertical = true;
		F40BAF23.AutomaticDelay = 0;
		F40BAF23.AutoPopDelay = 30000;
		F40BAF23.InitialDelay = 0;
		F40BAF23.ReshowDelay = 40;
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.RoyalBlue;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, -1);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(1081, 38);
		bunifuCards1.TabIndex = 0;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(AABFD88D);
		panel1.Controls.Add(bunifuCards1);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(1082, 565);
		panel1.TabIndex = 8;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(tabMain);
		panel2.Location = new System.Drawing.Point(7, 39);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(693, 519);
		panel2.TabIndex = 8;
		tabMain.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		tabMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		tabMain.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		tabMain.Location = new System.Drawing.Point(0, 0);
		tabMain.Multiline = true;
		tabMain.Name = "tabMain";
		tabMain.SelectedIndex = 0;
		tabMain.Size = new System.Drawing.Size(693, 518);
		tabMain.TabIndex = 7;
		AABFD88D.AllowUserToAddRows = false;
		AABFD88D.AllowUserToDeleteRows = false;
		AABFD88D.AllowUserToResizeColumns = false;
		AABFD88D.AllowUserToResizeRows = false;
		AABFD88D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		AABFD88D.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		AABFD88D.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		AABFD88D.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		AABFD88D.Columns.AddRange(cStt, EEB88415, D89BB193, cUid, cPassword, cFa2, cCookies, cProxy, cGhiChu, DAA39698);
		AABFD88D.ContextMenuStrip = contextMenuStrip1;
		AABFD88D.Cursor = System.Windows.Forms.Cursors.Hand;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		AABFD88D.DefaultCellStyle = dataGridViewCellStyle2;
		AABFD88D.Location = new System.Drawing.Point(706, 39);
		AABFD88D.Name = "dgvTaiKhoan";
		AABFD88D.ReadOnly = true;
		AABFD88D.RowHeadersVisible = false;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		AABFD88D.RowsDefaultCellStyle = dataGridViewCellStyle3;
		AABFD88D.RowTemplate.Height = 50;
		AABFD88D.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		AABFD88D.Size = new System.Drawing.Size(369, 519);
		AABFD88D.TabIndex = 6;
		AABFD88D.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(E6305803);
		AABFD88D.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(AABFD88D_CellContentClick);
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.ReadOnly = true;
		cStt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		cStt.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cStt.Width = 40;
		EEB88415.FillWeight = 50f;
		EEB88415.HeaderText = "Avatar";
		EEB88415.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Stretch;
		EEB88415.Name = "cAvatar";
		EEB88415.ReadOnly = true;
		EEB88415.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		EEB88415.Width = 70;
		D89BB193.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		D89BB193.DefaultCellStyle = dataGridViewCellStyle4;
		D89BB193.HeaderText = "Tài khoản";
		D89BB193.Name = "cTaiKhoan";
		D89BB193.ReadOnly = true;
		D89BB193.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		D89BB193.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cUid.HeaderText = "Uid";
		cUid.Name = "cUid";
		cUid.ReadOnly = true;
		cUid.Visible = false;
		cPassword.HeaderText = "Password";
		cPassword.Name = "cPassword";
		cPassword.ReadOnly = true;
		cPassword.Visible = false;
		cFa2.HeaderText = "2fa";
		cFa2.Name = "cFa2";
		cFa2.ReadOnly = true;
		cFa2.Visible = false;
		cCookies.HeaderText = "Cookie";
		cCookies.Name = "cCookies";
		cCookies.ReadOnly = true;
		cCookies.Visible = false;
		cProxy.HeaderText = "Proxy";
		cProxy.Name = "cProxy";
		cProxy.ReadOnly = true;
		cProxy.Visible = false;
		cGhiChu.HeaderText = "Ghi chú";
		cGhiChu.Name = "cGhiChu";
		cGhiChu.ReadOnly = true;
		DAA39698.HeaderText = "Id";
		DAA39698.Name = "cId";
		DAA39698.ReadOnly = true;
		DAA39698.Visible = false;
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(165, 70);
		toolStripMenuItem_0.Image = B912121A.Bitmap_110;
		toolStripMenuItem_0.Name = "hiểnThịToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(164, 22);
		toolStripMenuItem_0.Text = "Mở trình duyệt";
		toolStripMenuItem_0.Click += new System.EventHandler(DE1C9014);
		toolStripMenuItem_1.Image = B912121A.Bitmap_139;
		toolStripMenuItem_1.Name = "đóngToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(164, 22);
		toolStripMenuItem_1.Text = "Đóng trình duyệt";
		toolStripMenuItem_1.Click += new System.EventHandler(C5317E9D);
		toolStripMenuItem_2.Image = B912121A.Bitmap_76;
		toolStripMenuItem_2.Name = "sửaGhiChúToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(164, 22);
		toolStripMenuItem_2.Text = "Sửa ghi chú";
		toolStripMenuItem_2.Click += new System.EventHandler(CAB67F30);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(1082, 565);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fQuanLyTinNhan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Quản lý tin nhắn";
		base.Load += new System.EventHandler(fQuanLyTinNhan_Load);
		pnlHeader.ResumeLayout(false);
		pnlHeader.PerformLayout();
		((System.ComponentModel.ISupportInitialize)E9840911).EndInit();
		bunifuCards1.ResumeLayout(false);
		panel1.ResumeLayout(false);
		panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)AABFD88D).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
