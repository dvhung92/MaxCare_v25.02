using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckStatusXProxy : Form
{
	[CompilerGenerated]
	private sealed class Class91
	{
		internal string FA159A29;

		internal fTienIchCheckStatusXProxy AE22A7A6;

		internal void CE80DE3E()
		{
			try
			{
				if (FA159A29 == "")
				{
					for (int i = 0; i < AE22A7A6.dtgv.RowCount; i++)
					{
						Thread thread = new Thread(new Class92
						{
							CA3B7A3E = this,
							FC020484 = i
						}.E3B7E4A4);
						thread.IsBackground = true;
						thread.Start();
					}
				}
				else if (FA159A29.StartsWith("http"))
				{
					for (int j = 0; j < AE22A7A6.dtgv.RowCount; j++)
					{
						Thread thread2 = new Thread(new Class93
						{
							class91_0 = this,
							B53196AF = j
						}.E2A23D95);
						thread2.IsBackground = true;
						thread2.Start();
					}
				}
				else
				{
					for (int k = 0; k < AE22A7A6.dtgv.RowCount; k++)
					{
						Thread thread3 = new Thread(new Class94
						{
							B725809E = this,
							int_0 = k
						}.method_0);
						thread3.IsBackground = true;
						thread3.Start();
					}
				}
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class92
	{
		internal int FC020484;

		internal Class91 CA3B7A3E;

		internal void E3B7E4A4()
		{
			try
			{
				string string_ = CA3B7A3E.AE22A7A6.dtgv.Rows[FC020484].Cells["cProxy"].Value.ToString();
				string fA112E = GClass6.smethod_53(string_);
				GClass22.smethod_3(CA3B7A3E.AE22A7A6.dtgv, FC020484, "cStatus", fA112E);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class93
	{
		internal int B53196AF;

		internal Class91 class91_0;

		internal void E2A23D95()
		{
			try
			{
				string text = class91_0.AE22A7A6.dtgv.Rows[B53196AF].Cells["cProxy"].Value.ToString();
				string string_ = class91_0.FA159A29 + "/status?proxy=" + text;
				string fA112E = new D182BC38().DEA5CE91(string_);
				GClass22.smethod_3(class91_0.AE22A7A6.dtgv, B53196AF, "cStatus", fA112E);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class94
	{
		internal int int_0;

		internal Class91 B725809E;

		internal void method_0()
		{
			try
			{
				string text = B725809E.AE22A7A6.dtgv.Rows[int_0].Cells["cProxy"].Value.ToString();
				string string_ = "https://api.proxyv6.net/api/check-list-proxy?api_key=" + B725809E.FA159A29;
				string text2 = text.Split(':')[2] + ":" + text.Split(':')[3] + "@" + text.Split(':')[0] + ":" + text.Split(':')[1];
				string string_2 = "{\"proxies\": [\"" + text2 + "\"]}";
				D182BC38 d182BC = new D182BC38();
				string fA112E = d182BC.method_0(string_, string_2, "application/json");
				GClass22.smethod_3(B725809E.AE22A7A6.dtgv, int_0, "cStatus", fA112E);
			}
			catch
			{
			}
		}
	}

	internal bool bool_0 = false;

	internal static List<string> AC281222;

	internal static List<string> list_0;

	internal static bool BDB98081;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel E1183E2F;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox F82F7130;

	internal DataGridView dtgv;

	internal RichTextBox E8169EA6;

	internal Label label17;

	internal Label label1;

	internal DataGridViewTextBoxColumn C82DE683;

	internal DataGridViewTextBoxColumn cProxy;

	internal DataGridViewTextBoxColumn EA9CEA11;

	internal Button btnCheck;

	internal Label A89FE0AE;

	internal TextBox txtUrl;

	public fTienIchCheckStatusXProxy(bool A6B8EF27 = false)
	{
		InitializeComponent();
		BDB98081 = false;
		bool_0 = A6B8EF27;
		GClass18.smethod_3(this);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
		BDB98081 = true;
		if (bool_0)
		{
			list_0 = new List<string>();
			for (int i = 0; i < dtgv.Rows.Count; i++)
			{
				if (Convert.ToBoolean(dtgv.Rows[i].Cells["cChose"].Value))
				{
					list_0.Add(GClass22.smethod_2(dtgv, i, "cId"));
				}
			}
			if (list_0.Count == 0)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng chọn ít nhất 1 thư mục!"), 2);
				return;
			}
		}
		else
		{
			AC281222 = new List<string>();
			for (int j = 0; j < dtgv.Rows.Count; j++)
			{
				if (Convert.ToBoolean(dtgv.Rows[j].Cells["cChose"].Value))
				{
					AC281222.Add(GClass22.smethod_2(dtgv, j, "cId"));
				}
			}
			if (AC281222.Count == 0)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng chọn ít nhất 1 thư mục!"), 2);
				return;
			}
		}
		Close();
	}

	private void dtgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (Convert.ToBoolean(dtgv.CurrentRow.Cells["cChose"].Value))
			{
				dtgv.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				dtgv.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private int method_1()
	{
		int num = 0;
		for (int i = 0; i < dtgv.Rows.Count; i++)
		{
			if (Convert.ToBoolean(dtgv.Rows[i].Cells["cChose"].Value))
			{
				num++;
			}
		}
		return num;
	}

	private void DC1001A8(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != 0)
		{
			return;
		}
		try
		{
			if (Convert.ToBoolean(dtgv.CurrentRow.Cells["cChose"].Value))
			{
				dtgv.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				dtgv.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private void E8169EA6_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(E8169EA6, label17);
	}

	private void B5964F05(object sender, EventArgs e)
	{
		if (E8169EA6.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lòng nhập proxy trước!", 3);
			E8169EA6.Focus();
			return;
		}
		string FA159A29 = txtUrl.Text.Trim().TrimEnd('/');
		List<string> list = E8169EA6.Lines.ToList();
		list = GClass6.smethod_31(list);
		dtgv.Rows.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			dtgv.Rows.Add(i + 1, list[i], "Đang check...");
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				if (FA159A29 == "")
				{
					for (int j = 0; j < dtgv.RowCount; j++)
					{
						int FC20484 = j;
						Thread thread2 = new Thread((ThreadStart)delegate
						{
							try
							{
								string string_4 = dtgv.Rows[FC20484].Cells["cProxy"].Value.ToString();
								string fA112E3 = GClass6.smethod_53(string_4);
								GClass22.smethod_3(dtgv, FC20484, "cStatus", fA112E3);
							}
							catch
							{
							}
						});
						thread2.IsBackground = true;
						thread2.Start();
					}
				}
				else if (FA159A29.StartsWith("http"))
				{
					for (int k = 0; k < dtgv.RowCount; k++)
					{
						int B53196AF = k;
						Thread thread3 = new Thread((ThreadStart)delegate
						{
							try
							{
								string text3 = dtgv.Rows[B53196AF].Cells["cProxy"].Value.ToString();
								string string_3 = FA159A29 + "/status?proxy=" + text3;
								string fA112E2 = new D182BC38().DEA5CE91(string_3);
								GClass22.smethod_3(dtgv, B53196AF, "cStatus", fA112E2);
							}
							catch
							{
							}
						});
						thread3.IsBackground = true;
						thread3.Start();
					}
				}
				else
				{
					for (int l = 0; l < dtgv.RowCount; l++)
					{
						int int_0 = l;
						Thread thread4 = new Thread((ThreadStart)delegate
						{
							try
							{
								string text = dtgv.Rows[int_0].Cells["cProxy"].Value.ToString();
								string string_ = "https://api.proxyv6.net/api/check-list-proxy?api_key=" + FA159A29;
								string text2 = text.Split(':')[2] + ":" + text.Split(':')[3] + "@" + text.Split(':')[0] + ":" + text.Split(':')[1];
								string string_2 = "{\"proxies\": [\"" + text2 + "\"]}";
								D182BC38 d182BC = new D182BC38();
								string fA112E = d182BC.method_0(string_, string_2, "application/json");
								GClass22.smethod_3(dtgv, int_0, "cStatus", fA112E);
							}
							catch
							{
							}
						});
						thread4.IsBackground = true;
						thread4.Start();
					}
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E1183E2F = new System.Windows.Forms.Panel();
		F82F7130 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		dtgv = new System.Windows.Forms.DataGridView();
		C82DE683 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cProxy = new System.Windows.Forms.DataGridViewTextBoxColumn();
		EA9CEA11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		E8169EA6 = new System.Windows.Forms.RichTextBox();
		label17 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCheck = new System.Windows.Forms.Button();
		A89FE0AE = new System.Windows.Forms.Label();
		txtUrl = new System.Windows.Forms.TextBox();
		bunifuCards1.SuspendLayout();
		E1183E2F.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F82F7130).BeginInit();
		((System.ComponentModel.ISupportInitialize)dtgv).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(E1183E2F);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(530, 34);
		bunifuCards1.TabIndex = 0;
		E1183E2F.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E1183E2F.BackColor = System.Drawing.Color.White;
		E1183E2F.Controls.Add(F82F7130);
		E1183E2F.Controls.Add(btnMinimize);
		E1183E2F.Controls.Add(bunifuCustomLabel1);
		E1183E2F.Location = new System.Drawing.Point(0, 3);
		E1183E2F.Name = "pnlHeader";
		E1183E2F.Size = new System.Drawing.Size(530, 28);
		E1183E2F.TabIndex = 9;
		F82F7130.Cursor = System.Windows.Forms.Cursors.Default;
		F82F7130.Image = B912121A.D7043492;
		F82F7130.Location = new System.Drawing.Point(3, 2);
		F82F7130.Name = "pictureBox1";
		F82F7130.Size = new System.Drawing.Size(34, 27);
		F82F7130.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		F82F7130.TabIndex = 17;
		F82F7130.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = B912121A.FF26B42E;
		btnMinimize.Location = new System.Drawing.Point(498, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 28);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(530, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Check status XProxy";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		dtgv.AllowUserToAddRows = false;
		dtgv.AllowUserToDeleteRows = false;
		dtgv.AllowUserToResizeRows = false;
		dtgv.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgv.Columns.AddRange(C82DE683, cProxy, EA9CEA11);
		dtgv.Location = new System.Drawing.Point(15, 318);
		dtgv.Name = "dtgv";
		dtgv.ReadOnly = true;
		dtgv.RowHeadersVisible = false;
		dtgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgv.Size = new System.Drawing.Size(499, 211);
		dtgv.TabIndex = 7;
		dtgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(DC1001A8);
		dtgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgv_CellDoubleClick);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		C82DE683.DefaultCellStyle = dataGridViewCellStyle2;
		C82DE683.HeaderText = "STT";
		C82DE683.Name = "cStt";
		C82DE683.ReadOnly = true;
		C82DE683.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		C82DE683.Width = 35;
		cProxy.HeaderText = "Proxy";
		cProxy.Name = "cProxy";
		cProxy.ReadOnly = true;
		cProxy.Width = 90;
		EA9CEA11.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		EA9CEA11.HeaderText = "Status";
		EA9CEA11.Name = "cStatus";
		EA9CEA11.ReadOnly = true;
		E8169EA6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E8169EA6.Font = new System.Drawing.Font("Tahoma", 9.75f);
		E8169EA6.Location = new System.Drawing.Point(15, 92);
		E8169EA6.Name = "txtListProxy";
		E8169EA6.Size = new System.Drawing.Size(499, 158);
		E8169EA6.TabIndex = 146;
		E8169EA6.Text = "";
		E8169EA6.WordWrap = false;
		E8169EA6.TextChanged += new System.EventHandler(E8169EA6_TextChanged);
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label17.Location = new System.Drawing.Point(12, 73);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(97, 16);
		label17.TabIndex = 145;
		label17.Text = "Nhập Proxy (0):";
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label1.Location = new System.Drawing.Point(12, 299);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(55, 16);
		label1.TabIndex = 145;
		label1.Text = "Kết quả:";
		btnCheck.BackColor = System.Drawing.Color.Green;
		btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCheck.FlatAppearance.BorderSize = 0;
		btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCheck.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCheck.ForeColor = System.Drawing.Color.White;
		btnCheck.Location = new System.Drawing.Point(223, 261);
		btnCheck.Name = "btnCheck";
		btnCheck.Size = new System.Drawing.Size(82, 33);
		btnCheck.TabIndex = 147;
		btnCheck.Text = "Check";
		btnCheck.UseVisualStyleBackColor = false;
		btnCheck.Click += new System.EventHandler(B5964F05);
		A89FE0AE.AutoSize = true;
		A89FE0AE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A89FE0AE.Location = new System.Drawing.Point(12, 48);
		A89FE0AE.Name = "label2";
		A89FE0AE.Size = new System.Drawing.Size(34, 16);
		A89FE0AE.TabIndex = 145;
		A89FE0AE.Text = "URL:";
		txtUrl.Font = new System.Drawing.Font("Tahoma", 9.75f);
		txtUrl.Location = new System.Drawing.Point(53, 47);
		txtUrl.Name = "txtUrl";
		txtUrl.Size = new System.Drawing.Size(461, 23);
		txtUrl.TabIndex = 148;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(530, 547);
		base.Controls.Add(txtUrl);
		base.Controls.Add(btnCheck);
		base.Controls.Add(E8169EA6);
		base.Controls.Add(A89FE0AE);
		base.Controls.Add(label1);
		base.Controls.Add(label17);
		base.Controls.Add(dtgv);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fTienIchCheckStatusXProxy";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		bunifuCards1.ResumeLayout(false);
		E1183E2F.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)F82F7130).EndInit();
		((System.ComponentModel.ISupportInitialize)dtgv).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
