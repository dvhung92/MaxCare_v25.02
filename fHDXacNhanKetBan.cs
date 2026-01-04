using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXacNhanKetBan : Form
{
	internal GClass8 E111CC20;

	internal string D081C9AA;

	internal string string_0;

	internal string string_1;

	internal int int_0;

	internal static bool B41029AF;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl D605F395;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown AB3FEF0E;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox txtTenHanhDong;

	internal Label BC2CF0B5;

	internal Label D6B5AD87;

	internal Label D7187E39;

	internal Button D881B494;

	internal Button F6AFD083;

	internal BunifuCards F511B0BD;

	internal Panel pnlHeader;

	internal Button FC313E85;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown B2152325;

	internal Label B2B65535;

	internal Label label5;

	internal CheckBox ckbChiKetBanTenCoDau;

	internal CheckBox F494CE94;

	internal NumericUpDown A6B6FEBC;

	internal Label label9;

	internal Label label8;

	internal CheckBox C69E00A9;

	internal ComboBox cbbFacebookWeb;

	internal Label label4;

	public fHDXacNhanKetBan(string string_2, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		B41029AF = false;
		D081C9AA = string_2;
		string_1 = string_3;
		int_0 = int_1;
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDXacNhanKetBan");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			F6AFD083.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		E111CC20 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void C00B273E(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudSoLuongFrom.Value = E111CC20.method_4("nudSoLuongFrom", 3);
			AB3FEF0E.Value = E111CC20.method_4("nudSoLuongTo", 3);
			B2152325.Value = E111CC20.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = E111CC20.method_4("nudDelayTo", 5);
			ckbChiKetBanTenCoDau.Checked = E111CC20.method_5("ckbChiKetBanTenCoDau");
			F494CE94.Checked = E111CC20.method_5("ckbOnlyAddFriendWithMutualFriends");
			A6B6FEBC.Value = E111CC20.method_4("nudTimesWarning", 5);
			C69E00A9.Checked = E111CC20.method_5("ckbAddFriendApi");
			cbbFacebookWeb.SelectedValue = E111CC20.method_1("cbbFacebookWeb", "1");
		}
		catch
		{
		}
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("3", "https://mbasic.facebook.com/");
		dictionary.Add("1", "https://www.facebook.com/");
		dictionary.Add("2", "https://m.facebook.com/");
		GClass6.smethod_22(cbbFacebookWeb, dictionary);
	}

	private void FC313E85_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void AC22A4A5(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", AB3FEF0E.Value);
		gClass.method_6("nudDelayFrom", B2152325.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("ckbChiKetBanTenCoDau", ckbChiKetBanTenCoDau.Checked);
		gClass.method_6("ckbOnlyAddFriendWithMutualFriends", F494CE94.Checked);
		gClass.method_6("nudTimesWarning", A6B6FEBC.Value);
		gClass.method_6("ckbAddFriendApi", C69E00A9.Checked);
		gClass.method_6("cbbFacebookWeb", cbbFacebookWeb.SelectedValue);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(D081C9AA, text, string_0, text2))
				{
					B41029AF = true;
					Close();
				}
				else
				{
					GClass24.A83252B5("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
			}
		}
		else if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?") == DialogResult.Yes)
		{
			if (Class144.smethod_11(string_1, text, text2))
			{
				B41029AF = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void F8ABDAA7(object sender, EventArgs e)
	{
		Close();
	}

	private void DE3239B7(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	protected override void Dispose(bool E6841532)
	{
		if (E6841532 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(E6841532);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXacNhanKetBan));
		D605F395 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		FC313E85 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		cbbFacebookWeb = new System.Windows.Forms.ComboBox();
		F6AFD083 = new System.Windows.Forms.Button();
		A6B6FEBC = new System.Windows.Forms.NumericUpDown();
		label9 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		F494CE94 = new System.Windows.Forms.CheckBox();
		ckbChiKetBanTenCoDau = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		B2152325 = new System.Windows.Forms.NumericUpDown();
		B2B65535 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		AB3FEF0E = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		BC2CF0B5 = new System.Windows.Forms.Label();
		D6B5AD87 = new System.Windows.Forms.Label();
		D7187E39 = new System.Windows.Forms.Label();
		D881B494 = new System.Windows.Forms.Button();
		F511B0BD = new Bunifu.Framework.UI.BunifuCards();
		C69E00A9 = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A6B6FEBC).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)B2152325).BeginInit();
		((System.ComponentModel.ISupportInitialize)AB3FEF0E).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		F511B0BD.SuspendLayout();
		SuspendLayout();
		D605F395.Fixed = true;
		D605F395.Horizontal = true;
		D605F395.TargetControl = bunifuCustomLabel1;
		D605F395.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Xác nhận kết bạn";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(FC313E85);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		FC313E85.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		FC313E85.Cursor = System.Windows.Forms.Cursors.Hand;
		FC313E85.FlatAppearance.BorderSize = 0;
		FC313E85.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FC313E85.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		FC313E85.ForeColor = System.Drawing.Color.White;
		FC313E85.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		FC313E85.Location = new System.Drawing.Point(328, 1);
		FC313E85.Name = "button1";
		FC313E85.Size = new System.Drawing.Size(30, 30);
		FC313E85.TabIndex = 77;
		FC313E85.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		FC313E85.UseVisualStyleBackColor = true;
		FC313E85.Click += new System.EventHandler(FC313E85_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(cbbFacebookWeb);
		panel1.Controls.Add(F6AFD083);
		panel1.Controls.Add(A6B6FEBC);
		panel1.Controls.Add(label9);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(F494CE94);
		panel1.Controls.Add(ckbChiKetBanTenCoDau);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(B2152325);
		panel1.Controls.Add(B2B65535);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(AB3FEF0E);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(BC2CF0B5);
		panel1.Controls.Add(D6B5AD87);
		panel1.Controls.Add(D7187E39);
		panel1.Controls.Add(D881B494);
		panel1.Controls.Add(F511B0BD);
		panel1.Controls.Add(C69E00A9);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 263);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(DE3239B7);
		cbbFacebookWeb.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbFacebookWeb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbFacebookWeb.DropDownWidth = 120;
		cbbFacebookWeb.FormattingEnabled = true;
		cbbFacebookWeb.Location = new System.Drawing.Point(132, 312);
		cbbFacebookWeb.Name = "cbbFacebookWeb";
		cbbFacebookWeb.Size = new System.Drawing.Size(194, 24);
		cbbFacebookWeb.TabIndex = 115;
		F6AFD083.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F6AFD083.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F6AFD083.Cursor = System.Windows.Forms.Cursors.Hand;
		F6AFD083.FlatAppearance.BorderSize = 0;
		F6AFD083.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F6AFD083.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F6AFD083.ForeColor = System.Drawing.Color.White;
		F6AFD083.Location = new System.Drawing.Point(82, 219);
		F6AFD083.Name = "btnAdd";
		F6AFD083.Size = new System.Drawing.Size(92, 29);
		F6AFD083.TabIndex = 6;
		F6AFD083.Text = "Thêm";
		F6AFD083.UseVisualStyleBackColor = false;
		F6AFD083.Click += new System.EventHandler(AC22A4A5);
		A6B6FEBC.Location = new System.Drawing.Point(253, 183);
		A6B6FEBC.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A6B6FEBC.Name = "nudTimesWarning";
		A6B6FEBC.Size = new System.Drawing.Size(43, 23);
		A6B6FEBC.TabIndex = 50;
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(299, 185);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(24, 16);
		label9.TabIndex = 52;
		label9.Text = "lần";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(27, 315);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(96, 16);
		label4.TabIndex = 51;
		label4.Text = "Facebook Web:";
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(27, 185);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(225, 16);
		label8.TabIndex = 51;
		label8.Text = "Dừng khi gặp cảnh báo của Facebook:";
		F494CE94.AutoSize = true;
		F494CE94.Cursor = System.Windows.Forms.Cursors.Hand;
		F494CE94.Location = new System.Drawing.Point(30, 160);
		F494CE94.Name = "ckbOnlyAddFriendWithMutualFriends";
		F494CE94.Size = new System.Drawing.Size(226, 20);
		F494CE94.TabIndex = 49;
		F494CE94.Text = "Chỉ kết bạn với người có bạn chung";
		F494CE94.UseVisualStyleBackColor = true;
		ckbChiKetBanTenCoDau.AutoSize = true;
		ckbChiKetBanTenCoDau.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbChiKetBanTenCoDau.Location = new System.Drawing.Point(30, 136);
		ckbChiKetBanTenCoDau.Name = "ckbChiKetBanTenCoDau";
		ckbChiKetBanTenCoDau.Size = new System.Drawing.Size(211, 20);
		ckbChiKetBanTenCoDau.TabIndex = 48;
		ckbChiKetBanTenCoDau.Text = "Chỉ kết bạn với người có tên Việt";
		ckbChiKetBanTenCoDau.UseVisualStyleBackColor = true;
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		B2152325.Location = new System.Drawing.Point(132, 107);
		B2152325.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B2152325.Name = "nudDelayFrom";
		B2152325.Size = new System.Drawing.Size(56, 23);
		B2152325.TabIndex = 3;
		B2B65535.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B2B65535.Location = new System.Drawing.Point(194, 109);
		B2B65535.Name = "label7";
		B2B65535.Size = new System.Drawing.Size(29, 16);
		B2B65535.TabIndex = 46;
		B2B65535.Text = ">";
		B2B65535.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 44;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		AB3FEF0E.Location = new System.Drawing.Point(229, 78);
		AB3FEF0E.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AB3FEF0E.Name = "nudSoLuongTo";
		AB3FEF0E.Size = new System.Drawing.Size(56, 23);
		AB3FEF0E.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		BC2CF0B5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BC2CF0B5.Location = new System.Drawing.Point(194, 80);
		BC2CF0B5.Name = "label3";
		BC2CF0B5.Size = new System.Drawing.Size(29, 16);
		BC2CF0B5.TabIndex = 37;
		BC2CF0B5.Text = ">";
		BC2CF0B5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D6B5AD87.AutoSize = true;
		D6B5AD87.Location = new System.Drawing.Point(27, 80);
		D6B5AD87.Name = "label2";
		D6B5AD87.Size = new System.Drawing.Size(88, 16);
		D6B5AD87.TabIndex = 32;
		D6B5AD87.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		D7187E39.AutoSize = true;
		D7187E39.Location = new System.Drawing.Point(27, 52);
		D7187E39.Name = "label1";
		D7187E39.Size = new System.Drawing.Size(98, 16);
		D7187E39.TabIndex = 31;
		D7187E39.Text = "Tên ha\u0300nh đô\u0323ng:";
		D881B494.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D881B494.BackColor = System.Drawing.Color.Maroon;
		D881B494.Cursor = System.Windows.Forms.Cursors.Hand;
		D881B494.FlatAppearance.BorderSize = 0;
		D881B494.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D881B494.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D881B494.ForeColor = System.Drawing.Color.White;
		D881B494.Location = new System.Drawing.Point(189, 219);
		D881B494.Name = "btnCancel";
		D881B494.Size = new System.Drawing.Size(92, 29);
		D881B494.TabIndex = 7;
		D881B494.Text = "Đóng";
		D881B494.UseVisualStyleBackColor = false;
		D881B494.Click += new System.EventHandler(F8ABDAA7);
		F511B0BD.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F511B0BD.BackColor = System.Drawing.Color.White;
		F511B0BD.BorderRadius = 0;
		F511B0BD.BottomSahddow = true;
		F511B0BD.color = System.Drawing.Color.DarkViolet;
		F511B0BD.Controls.Add(pnlHeader);
		F511B0BD.LeftSahddow = false;
		F511B0BD.Location = new System.Drawing.Point(1, 0);
		F511B0BD.Name = "bunifuCards1";
		F511B0BD.RightSahddow = true;
		F511B0BD.ShadowDepth = 20;
		F511B0BD.Size = new System.Drawing.Size(359, 37);
		F511B0BD.TabIndex = 28;
		C69E00A9.AutoSize = true;
		C69E00A9.Cursor = System.Windows.Forms.Cursors.Hand;
		C69E00A9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C69E00A9.Location = new System.Drawing.Point(30, 337);
		C69E00A9.Name = "ckbAddFriendApi";
		C69E00A9.Size = new System.Drawing.Size(99, 20);
		C69E00A9.TabIndex = 114;
		C69E00A9.Text = "Run API (ẩn)";
		C69E00A9.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 263);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXacNhanKetBan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(C00B273E);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A6B6FEBC).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)B2152325).EndInit();
		((System.ComponentModel.ISupportInitialize)AB3FEF0E).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		F511B0BD.ResumeLayout(false);
		ResumeLayout(false);
	}
}
