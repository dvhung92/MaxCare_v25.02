using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTuongTacBaiVietTuKhoa : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal ucTuongTacBaiVietv2 B131C822;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel C81616BC;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox FF18CF04;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown CC81643C;

	internal NumericUpDown B49BED08;

	internal TextBox txtTenHanhDong;

	internal Label label7;

	internal Label label5;

	internal Label label1;

	internal Panel F9A4071D;

	internal Panel panel2;

	internal TabControl E4388316;

	internal TabPage tabPage1;

	internal Label label2;

	internal Label label3;

	internal NumericUpDown nudSoLuongFrom;

	internal NumericUpDown BD0FE5B2;

	internal TabPage tabPage2;

	internal Label EB01B491;

	internal Label label9;

	internal NumericUpDown nudThoiGianFrom;

	internal NumericUpDown EAA4E28D;

	internal ComboBox F13E6605;

	internal Label label4;

	internal RichTextBox C9A50E1C;

	internal Label E88ED69B;

	internal CheckBox F99E1D01;

	public fHDTuongTacBaiVietTuKhoa(string string_3, int int_1 = 0, string D5056810 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = D5056810;
		int_0 = int_1;
		string d8294F = base.Name.Substring(1);
		string text = "Tương tác bài viết từ khóa";
		Class144.smethod_6(d8294F, text);
		string text2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDTuongTacBaiVietTuKhoa");
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(D5056810);
			text2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDTuongTacBaiVietTuKhoa_Load(object sender, EventArgs e)
	{
		B70F6912();
		try
		{
			F13E6605.SelectedIndex = gclass8_0.method_4("cbbOptionsPost");
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			BD0FE5B2.Value = gclass8_0.method_4("nudSoLuongTo", 2);
			nudThoiGianFrom.Value = gclass8_0.method_4("nudThoiGianFrom", 30);
			EAA4E28D.Value = gclass8_0.method_4("nudThoiGianTo", 30);
			B49BED08.Value = gclass8_0.method_4("nudDelayFrom", 3);
			CC81643C.Value = gclass8_0.method_4("nudDelayTo", 5);
			C9A50E1C.Text = gclass8_0.method_1("txtTuKhoa");
			F99E1D01.Checked = gclass8_0.method_5("ckbPostAds");
			B131C822 = new ucTuongTacBaiVietv2(gclass8_0);
			F9A4071D.Controls.Add(B131C822);
		}
		catch
		{
		}
	}

	private void B70F6912()
	{
		List<string> list_ = new List<string> { "Giơ\u0301i ha\u0323n sô\u0301 ba\u0300i viê\u0301t tương ta\u0301c", "Giơ\u0301i ha\u0323n thơ\u0300i gian tương ta\u0301c" };
		GClass6.D1088987(F13E6605, list_);
	}

	private void AC909124(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = B131C822.method_1();
		gClass.method_6("cbbOptionsPost", F13E6605.SelectedIndex);
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", BD0FE5B2.Value);
		gClass.method_6("nudThoiGianFrom", nudThoiGianFrom.Value);
		gClass.method_6("nudThoiGianTo", EAA4E28D.Value);
		gClass.method_6("nudDelayFrom", B49BED08.Value);
		gClass.method_6("nudDelayTo", CC81643C.Value);
		gClass.method_6("txtTuKhoa", C9A50E1C.Text);
		gClass.method_6("ckbPostAds", F99E1D01.Checked);
		string d9A = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					bool_0 = true;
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
			if (Class144.smethod_11(string_2, text, d9A))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void BB2B188A(object sender, EventArgs e)
	{
		Close();
	}

	private void E71EFF0E(object sender, PaintEventArgs e)
	{
		if (C81616BC.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, C81616BC.ClientSize.Width - num, C81616BC.ClientSize.Height - num));
		}
	}

	private void FF18CF04_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
		}
	}

	private void F13E6605_SelectedIndexChanged(object sender, EventArgs e)
	{
		E4388316.SelectedIndex = F13E6605.SelectedIndex;
	}

	private void C9A50E1C_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(C9A50E1C, E88ED69B);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTuongTacBaiVietTuKhoa));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		FF18CF04 = new System.Windows.Forms.PictureBox();
		C81616BC = new System.Windows.Forms.Panel();
		F99E1D01 = new System.Windows.Forms.CheckBox();
		C9A50E1C = new System.Windows.Forms.RichTextBox();
		E88ED69B = new System.Windows.Forms.Label();
		panel2 = new System.Windows.Forms.Panel();
		E4388316 = new System.Windows.Forms.TabControl();
		tabPage1 = new System.Windows.Forms.TabPage();
		label2 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		BD0FE5B2 = new System.Windows.Forms.NumericUpDown();
		tabPage2 = new System.Windows.Forms.TabPage();
		EB01B491 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		nudThoiGianFrom = new System.Windows.Forms.NumericUpDown();
		EAA4E28D = new System.Windows.Forms.NumericUpDown();
		F9A4071D = new System.Windows.Forms.Panel();
		F13E6605 = new System.Windows.Forms.ComboBox();
		label4 = new System.Windows.Forms.Label();
		CC81643C = new System.Windows.Forms.NumericUpDown();
		B49BED08 = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FF18CF04).BeginInit();
		C81616BC.SuspendLayout();
		panel2.SuspendLayout();
		E4388316.SuspendLayout();
		tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)BD0FE5B2).BeginInit();
		tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)EAA4E28D).BeginInit();
		((System.ComponentModel.ISupportInitialize)CC81643C).BeginInit();
		((System.ComponentModel.ISupportInitialize)B49BED08).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(717, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Tương tác bài viết từ khóa";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(FF18CF04);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(717, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(686, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(AC909124);
		FF18CF04.Cursor = System.Windows.Forms.Cursors.Default;
		FF18CF04.Image = B912121A.D7043492;
		FF18CF04.Location = new System.Drawing.Point(3, 2);
		FF18CF04.Name = "pictureBox1";
		FF18CF04.Size = new System.Drawing.Size(34, 27);
		FF18CF04.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		FF18CF04.TabIndex = 76;
		FF18CF04.TabStop = false;
		FF18CF04.Click += new System.EventHandler(FF18CF04_Click);
		C81616BC.BackColor = System.Drawing.Color.White;
		C81616BC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C81616BC.Controls.Add(F99E1D01);
		C81616BC.Controls.Add(C9A50E1C);
		C81616BC.Controls.Add(E88ED69B);
		C81616BC.Controls.Add(panel2);
		C81616BC.Controls.Add(F9A4071D);
		C81616BC.Controls.Add(F13E6605);
		C81616BC.Controls.Add(label4);
		C81616BC.Controls.Add(CC81643C);
		C81616BC.Controls.Add(B49BED08);
		C81616BC.Controls.Add(txtTenHanhDong);
		C81616BC.Controls.Add(label7);
		C81616BC.Controls.Add(label5);
		C81616BC.Controls.Add(label1);
		C81616BC.Controls.Add(btnCancel);
		C81616BC.Controls.Add(btnAdd);
		C81616BC.Controls.Add(bunifuCards1);
		C81616BC.Cursor = System.Windows.Forms.Cursors.Arrow;
		C81616BC.Dock = System.Windows.Forms.DockStyle.Fill;
		C81616BC.Location = new System.Drawing.Point(0, 0);
		C81616BC.Name = "panel1";
		C81616BC.Size = new System.Drawing.Size(720, 468);
		C81616BC.TabIndex = 0;
		C81616BC.Paint += new System.Windows.Forms.PaintEventHandler(E71EFF0E);
		F99E1D01.AutoSize = true;
		F99E1D01.Cursor = System.Windows.Forms.Cursors.Hand;
		F99E1D01.Location = new System.Drawing.Point(619, 54);
		F99E1D01.Name = "ckbPostAds";
		F99E1D01.Size = new System.Drawing.Size(75, 20);
		F99E1D01.TabIndex = 207;
		F99E1D01.Text = "Post Ads";
		F99E1D01.UseVisualStyleBackColor = true;
		F99E1D01.Visible = false;
		C9A50E1C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C9A50E1C.Location = new System.Drawing.Point(380, 75);
		C9A50E1C.Name = "txtTuKhoa";
		C9A50E1C.Size = new System.Drawing.Size(309, 60);
		C9A50E1C.TabIndex = 205;
		C9A50E1C.Text = "";
		C9A50E1C.WordWrap = false;
		C9A50E1C.TextChanged += new System.EventHandler(C9A50E1C_TextChanged);
		E88ED69B.AutoSize = true;
		E88ED69B.Location = new System.Drawing.Point(377, 55);
		E88ED69B.Name = "lblTuKhoa";
		E88ED69B.Size = new System.Drawing.Size(171, 16);
		E88ED69B.TabIndex = 206;
		E88ED69B.Text = "Nhâ\u0323p danh sa\u0301ch từ khóa (0):";
		panel2.Controls.Add(E4388316);
		panel2.Location = new System.Drawing.Point(30, 111);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(266, 23);
		panel2.TabIndex = 202;
		E4388316.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		E4388316.Controls.Add(tabPage1);
		E4388316.Controls.Add(tabPage2);
		E4388316.Location = new System.Drawing.Point(-5, -5);
		E4388316.Name = "tabOptionsPost";
		E4388316.SelectedIndex = 0;
		E4388316.Size = new System.Drawing.Size(276, 54);
		E4388316.TabIndex = 198;
		tabPage1.Controls.Add(label2);
		tabPage1.Controls.Add(label3);
		tabPage1.Controls.Add(nudSoLuongFrom);
		tabPage1.Controls.Add(BD0FE5B2);
		tabPage1.Location = new System.Drawing.Point(4, 4);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new System.Windows.Forms.Padding(3);
		tabPage1.Size = new System.Drawing.Size(268, 25);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(0, 3);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(84, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng ba\u0300i:";
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(174, 3);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 1;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongFrom.Location = new System.Drawing.Point(112, 1);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 0;
		BD0FE5B2.Location = new System.Drawing.Point(209, 1);
		BD0FE5B2.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BD0FE5B2.Name = "nudSoLuongTo";
		BD0FE5B2.Size = new System.Drawing.Size(56, 23);
		BD0FE5B2.TabIndex = 2;
		tabPage2.Controls.Add(EB01B491);
		tabPage2.Controls.Add(label9);
		tabPage2.Controls.Add(nudThoiGianFrom);
		tabPage2.Controls.Add(EAA4E28D);
		tabPage2.Location = new System.Drawing.Point(4, 4);
		tabPage2.Name = "tabPage2";
		tabPage2.Padding = new System.Windows.Forms.Padding(3);
		tabPage2.Size = new System.Drawing.Size(268, 28);
		tabPage2.TabIndex = 1;
		tabPage2.Text = "tabPage2";
		tabPage2.UseVisualStyleBackColor = true;
		EB01B491.AutoSize = true;
		EB01B491.Location = new System.Drawing.Point(0, 3);
		EB01B491.Name = "label8";
		EB01B491.Size = new System.Drawing.Size(85, 16);
		EB01B491.TabIndex = 40;
		EB01B491.Text = "Thơ\u0300i gian (s):";
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(174, 3);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 41;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudThoiGianFrom.Location = new System.Drawing.Point(112, 1);
		nudThoiGianFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianFrom.Name = "nudThoiGianFrom";
		nudThoiGianFrom.Size = new System.Drawing.Size(56, 23);
		nudThoiGianFrom.TabIndex = 38;
		EAA4E28D.Location = new System.Drawing.Point(209, 1);
		EAA4E28D.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EAA4E28D.Name = "nudThoiGianTo";
		EAA4E28D.Size = new System.Drawing.Size(56, 23);
		EAA4E28D.TabIndex = 39;
		F9A4071D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F9A4071D.Location = new System.Drawing.Point(32, 140);
		F9A4071D.Name = "plTuongTacBaiViet";
		F9A4071D.Size = new System.Drawing.Size(657, 266);
		F9A4071D.TabIndex = 204;
		F13E6605.Cursor = System.Windows.Forms.Cursors.Hand;
		F13E6605.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		F13E6605.DropDownWidth = 200;
		F13E6605.FormattingEnabled = true;
		F13E6605.Location = new System.Drawing.Point(141, 81);
		F13E6605.Name = "cbbOptionsPost";
		F13E6605.Size = new System.Drawing.Size(153, 24);
		F13E6605.TabIndex = 200;
		F13E6605.SelectedIndexChanged += new System.EventHandler(F13E6605_SelectedIndexChanged);
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(29, 84);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(64, 16);
		label4.TabIndex = 201;
		label4.Text = "Tu\u0300y cho\u0323n:";
		CC81643C.Location = new System.Drawing.Point(238, 140);
		CC81643C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CC81643C.Name = "nudDelayTo";
		CC81643C.Size = new System.Drawing.Size(56, 23);
		CC81643C.TabIndex = 198;
		B49BED08.Location = new System.Drawing.Point(141, 140);
		B49BED08.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B49BED08.Name = "nudDelayFrom";
		B49BED08.Size = new System.Drawing.Size(56, 23);
		B49BED08.TabIndex = 197;
		txtTenHanhDong.Location = new System.Drawing.Point(141, 52);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 194;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(203, 142);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 203;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(29, 142);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 201;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(29, 55);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 199;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(368, 425);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(BB2B188A);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(261, 425);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(717, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(720, 468);
		base.Controls.Add(C81616BC);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTuongTacBaiVietTuKhoa";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDTuongTacBaiVietTuKhoa_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)FF18CF04).EndInit();
		C81616BC.ResumeLayout(false);
		C81616BC.PerformLayout();
		panel2.ResumeLayout(false);
		E4388316.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)BD0FE5B2).EndInit();
		tabPage2.ResumeLayout(false);
		tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)EAA4E28D).EndInit();
		((System.ComponentModel.ISupportInitialize)CC81643C).EndInit();
		((System.ComponentModel.ISupportInitialize)B49BED08).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
