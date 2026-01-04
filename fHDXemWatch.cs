using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXemWatch : Form
{
	internal GClass8 F98D28BC;

	internal string F09CF53C;

	internal string string_0;

	internal string string_1;

	internal int D104F926;

	internal static bool bool_0;

	internal ucTuongTacBaiVietv2 ucTuongTacBaiVietv2_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl F91F8FB0;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown AC3307A6;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown BDA9E10C;

	internal NumericUpDown B1313115;

	internal TextBox BD27BA33;

	internal Label CC27330C;

	internal Label label3;

	internal Label E59C0831;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox B4A55511;

	internal BunifuCustomLabel E6B22401;

	internal Panel B23A4489;

	internal ComboBox cbbOptionsPost;

	internal Label F23C159A;

	internal Panel B42B2FA0;

	internal TabControl tabOptionsPost;

	internal TabPage DEA602B7;

	internal TabPage F1998006;

	internal Label F51FB009;

	internal Label label9;

	internal NumericUpDown nudThoiGianFrom;

	internal NumericUpDown nudThoiGianTo;

	internal Panel plDieuKien;

	internal RichTextBox txtTuKhoa;

	internal Label lblTuKhoa;

	internal Label label10;

	internal Label label6;

	internal NumericUpDown nudLuotToiDa;

	internal CheckBox ckbDieuKien;

	public fHDXemWatch(string string_2, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		F09CF53C = string_2;
		string_1 = string_3;
		D104F926 = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Xem Watch";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			BD27BA33.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			BD27BA33.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F98D28BC = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void E3A4DA86(object sender, EventArgs e)
	{
		BEA79911();
		try
		{
			cbbOptionsPost.SelectedIndex = F98D28BC.method_4("cbbOptionsPost");
			B1313115.Value = F98D28BC.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = F98D28BC.method_4("nudSoLuongTo", 2);
			nudThoiGianFrom.Value = F98D28BC.method_4("nudThoiGianFrom", 30);
			nudThoiGianTo.Value = F98D28BC.method_4("nudThoiGianTo", 30);
			BDA9E10C.Value = F98D28BC.method_4("nudDelayFrom", 3);
			AC3307A6.Value = F98D28BC.method_4("nudDelayTo", 5);
			ucTuongTacBaiVietv2_0 = new ucTuongTacBaiVietv2(F98D28BC);
			B23A4489.Controls.Add(ucTuongTacBaiVietv2_0);
			ckbDieuKien.Checked = F98D28BC.method_5("ckbDieuKien");
			txtTuKhoa.Text = F98D28BC.method_1("txtTuKhoa");
			nudLuotToiDa.Value = F98D28BC.method_4("nudLuotToiDa", 50);
		}
		catch
		{
		}
		E6345FB5();
	}

	private void BEA79911()
	{
		List<string> list_ = new List<string> { "Giơ\u0301i ha\u0323n sô\u0301 ba\u0300i viê\u0301t tương ta\u0301c", "Giơ\u0301i ha\u0323n thơ\u0300i gian tương ta\u0301c" };
		GClass6.D1088987(cbbOptionsPost, list_);
	}

	private void F62C5437(object sender, EventArgs e)
	{
		Close();
	}

	private void C3AF8193(object sender, EventArgs e)
	{
		string text = BD27BA33.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = ucTuongTacBaiVietv2_0.method_1();
		gClass.method_6("cbbOptionsPost", cbbOptionsPost.SelectedIndex);
		gClass.method_6("nudSoLuongFrom", B1313115.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudThoiGianFrom", nudThoiGianFrom.Value);
		gClass.method_6("nudThoiGianTo", nudThoiGianTo.Value);
		gClass.method_6("nudDelayFrom", BDA9E10C.Value);
		gClass.method_6("nudDelayTo", AC3307A6.Value);
		gClass.method_6("ckbDieuKien", ckbDieuKien.Checked);
		gClass.method_6("txtTuKhoa", txtTuKhoa.Text.Trim());
		gClass.method_6("nudLuotToiDa", nudLuotToiDa.Value);
		string text2 = gClass.method_10();
		if (D104F926 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(F09CF53C, text, string_0, text2))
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
			if (Class144.smethod_11(string_1, text, text2))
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

	private void F097A925(object sender, EventArgs e)
	{
		Close();
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void E6345FB5()
	{
		ckbDieuKien_CheckedChanged(null, null);
	}

	private void B4A55511_Click(object sender, EventArgs e)
	{
	}

	private void cbbOptionsPost_SelectedIndexChanged(object sender, EventArgs e)
	{
		tabOptionsPost.SelectedIndex = cbbOptionsPost.SelectedIndex;
	}

	private void ckbDieuKien_CheckedChanged(object sender, EventArgs e)
	{
		plDieuKien.Enabled = ckbDieuKien.Checked;
	}

	private void CEB74D90(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtTuKhoa, lblTuKhoa);
	}

	private void B2122A94(object sender, EventArgs e)
	{
		plDieuKien.Height = 205;
	}

	private void txtTuKhoa_MouseLeave(object sender, EventArgs e)
	{
		plDieuKien.Height = 86;
	}

	protected override void Dispose(bool EC9A69B3)
	{
		if (EC9A69B3 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(EC9A69B3);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXemWatch));
		F91F8FB0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		E6B22401 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		B4A55511 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		plDieuKien = new System.Windows.Forms.Panel();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		lblTuKhoa = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		nudLuotToiDa = new System.Windows.Forms.NumericUpDown();
		ckbDieuKien = new System.Windows.Forms.CheckBox();
		B42B2FA0 = new System.Windows.Forms.Panel();
		tabOptionsPost = new System.Windows.Forms.TabControl();
		DEA602B7 = new System.Windows.Forms.TabPage();
		label2 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		B1313115 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		F1998006 = new System.Windows.Forms.TabPage();
		F51FB009 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		nudThoiGianFrom = new System.Windows.Forms.NumericUpDown();
		nudThoiGianTo = new System.Windows.Forms.NumericUpDown();
		cbbOptionsPost = new System.Windows.Forms.ComboBox();
		B23A4489 = new System.Windows.Forms.Panel();
		AC3307A6 = new System.Windows.Forms.NumericUpDown();
		BDA9E10C = new System.Windows.Forms.NumericUpDown();
		BD27BA33 = new System.Windows.Forms.TextBox();
		CC27330C = new System.Windows.Forms.Label();
		E59C0831 = new System.Windows.Forms.Label();
		F23C159A = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B4A55511).BeginInit();
		panel1.SuspendLayout();
		plDieuKien.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLuotToiDa).BeginInit();
		B42B2FA0.SuspendLayout();
		tabOptionsPost.SuspendLayout();
		DEA602B7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B1313115).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		F1998006.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)AC3307A6).BeginInit();
		((System.ComponentModel.ISupportInitialize)BDA9E10C).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		F91F8FB0.Fixed = true;
		F91F8FB0.Horizontal = true;
		F91F8FB0.TargetControl = E6B22401;
		F91F8FB0.Vertical = true;
		E6B22401.BackColor = System.Drawing.Color.Transparent;
		E6B22401.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E6B22401.Dock = System.Windows.Forms.DockStyle.Fill;
		E6B22401.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E6B22401.ForeColor = System.Drawing.Color.Black;
		E6B22401.Location = new System.Drawing.Point(0, 0);
		E6B22401.Name = "bunifuCustomLabel1";
		E6B22401.Size = new System.Drawing.Size(716, 31);
		E6B22401.TabIndex = 12;
		E6B22401.Text = "Cấu hình Xem Watch";
		E6B22401.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(B4A55511);
		pnlHeader.Controls.Add(E6B22401);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(716, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(685, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(F62C5437);
		B4A55511.Cursor = System.Windows.Forms.Cursors.Default;
		B4A55511.Image = B912121A.D7043492;
		B4A55511.Location = new System.Drawing.Point(3, 2);
		B4A55511.Name = "pictureBox1";
		B4A55511.Size = new System.Drawing.Size(34, 27);
		B4A55511.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B4A55511.TabIndex = 76;
		B4A55511.TabStop = false;
		B4A55511.Click += new System.EventHandler(B4A55511_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(plDieuKien);
		panel1.Controls.Add(ckbDieuKien);
		panel1.Controls.Add(B42B2FA0);
		panel1.Controls.Add(cbbOptionsPost);
		panel1.Controls.Add(B23A4489);
		panel1.Controls.Add(AC3307A6);
		panel1.Controls.Add(BDA9E10C);
		panel1.Controls.Add(BD27BA33);
		panel1.Controls.Add(CC27330C);
		panel1.Controls.Add(E59C0831);
		panel1.Controls.Add(F23C159A);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(719, 489);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		plDieuKien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDieuKien.Controls.Add(txtTuKhoa);
		plDieuKien.Controls.Add(lblTuKhoa);
		plDieuKien.Controls.Add(label10);
		plDieuKien.Controls.Add(label6);
		plDieuKien.Controls.Add(nudLuotToiDa);
		plDieuKien.Location = new System.Drawing.Point(381, 74);
		plDieuKien.Name = "plDieuKien";
		plDieuKien.Size = new System.Drawing.Size(306, 86);
		plDieuKien.TabIndex = 200;
		plDieuKien.Visible = false;
		txtTuKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtTuKhoa.Location = new System.Drawing.Point(7, 25);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(291, 55);
		txtTuKhoa.TabIndex = 0;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(CEB74D90);
		txtTuKhoa.MouseEnter += new System.EventHandler(B2122A94);
		txtTuKhoa.MouseLeave += new System.EventHandler(txtTuKhoa_MouseLeave);
		lblTuKhoa.AutoSize = true;
		lblTuKhoa.Location = new System.Drawing.Point(3, 5);
		lblTuKhoa.Name = "lblTuKhoa";
		lblTuKhoa.Size = new System.Drawing.Size(114, 16);
		lblTuKhoa.TabIndex = 0;
		lblTuKhoa.Text = "Danh sa\u0301ch tên (0):";
		label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(276, 3);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(24, 16);
		label10.TabIndex = 32;
		label10.Text = "ba\u0300i";
		label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(148, 3);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(73, 16);
		label6.TabIndex = 32;
		label6.Text = "Lươ\u0301t tô\u0301i đa:";
		nudLuotToiDa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		nudLuotToiDa.Location = new System.Drawing.Point(222, 1);
		nudLuotToiDa.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudLuotToiDa.Name = "nudLuotToiDa";
		nudLuotToiDa.Size = new System.Drawing.Size(54, 23);
		nudLuotToiDa.TabIndex = 1;
		nudLuotToiDa.Value = new decimal(new int[4] { 500, 0, 0, 0 });
		ckbDieuKien.AutoSize = true;
		ckbDieuKien.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDieuKien.Location = new System.Drawing.Point(381, 51);
		ckbDieuKien.Name = "ckbDieuKien";
		ckbDieuKien.Size = new System.Drawing.Size(293, 20);
		ckbDieuKien.TabIndex = 201;
		ckbDieuKien.Text = "Chi\u0309 tương ta\u0301c khi tên page co\u0301 chư\u0301a ca\u0301c tư\u0300 sau:";
		ckbDieuKien.UseVisualStyleBackColor = true;
		ckbDieuKien.Visible = false;
		ckbDieuKien.CheckedChanged += new System.EventHandler(ckbDieuKien_CheckedChanged);
		B42B2FA0.Controls.Add(tabOptionsPost);
		B42B2FA0.Location = new System.Drawing.Point(28, 108);
		B42B2FA0.Name = "panel2";
		B42B2FA0.Size = new System.Drawing.Size(266, 23);
		B42B2FA0.TabIndex = 199;
		tabOptionsPost.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		tabOptionsPost.Controls.Add(DEA602B7);
		tabOptionsPost.Controls.Add(F1998006);
		tabOptionsPost.Location = new System.Drawing.Point(-5, -5);
		tabOptionsPost.Name = "tabOptionsPost";
		tabOptionsPost.SelectedIndex = 0;
		tabOptionsPost.Size = new System.Drawing.Size(276, 54);
		tabOptionsPost.TabIndex = 198;
		DEA602B7.Controls.Add(label2);
		DEA602B7.Controls.Add(label3);
		DEA602B7.Controls.Add(B1313115);
		DEA602B7.Controls.Add(nudSoLuongTo);
		DEA602B7.Location = new System.Drawing.Point(4, 4);
		DEA602B7.Name = "tabPage1";
		DEA602B7.Padding = new System.Windows.Forms.Padding(3);
		DEA602B7.Size = new System.Drawing.Size(268, 25);
		DEA602B7.TabIndex = 0;
		DEA602B7.Text = "tabPage1";
		DEA602B7.UseVisualStyleBackColor = true;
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
		B1313115.Location = new System.Drawing.Point(112, 1);
		B1313115.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B1313115.Name = "nudSoLuongFrom";
		B1313115.Size = new System.Drawing.Size(56, 23);
		B1313115.TabIndex = 0;
		nudSoLuongTo.Location = new System.Drawing.Point(209, 1);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		F1998006.Controls.Add(F51FB009);
		F1998006.Controls.Add(label9);
		F1998006.Controls.Add(nudThoiGianFrom);
		F1998006.Controls.Add(nudThoiGianTo);
		F1998006.Location = new System.Drawing.Point(4, 4);
		F1998006.Name = "tabPage2";
		F1998006.Padding = new System.Windows.Forms.Padding(3);
		F1998006.Size = new System.Drawing.Size(268, 28);
		F1998006.TabIndex = 1;
		F1998006.Text = "tabPage2";
		F1998006.UseVisualStyleBackColor = true;
		F51FB009.AutoSize = true;
		F51FB009.Location = new System.Drawing.Point(0, 3);
		F51FB009.Name = "label8";
		F51FB009.Size = new System.Drawing.Size(85, 16);
		F51FB009.TabIndex = 40;
		F51FB009.Text = "Thơ\u0300i gian (s):";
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
		nudThoiGianTo.Location = new System.Drawing.Point(209, 1);
		nudThoiGianTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianTo.Name = "nudThoiGianTo";
		nudThoiGianTo.Size = new System.Drawing.Size(56, 23);
		nudThoiGianTo.TabIndex = 39;
		cbbOptionsPost.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbOptionsPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbOptionsPost.DropDownWidth = 200;
		cbbOptionsPost.FormattingEnabled = true;
		cbbOptionsPost.Location = new System.Drawing.Point(139, 78);
		cbbOptionsPost.Name = "cbbOptionsPost";
		cbbOptionsPost.Size = new System.Drawing.Size(153, 24);
		cbbOptionsPost.TabIndex = 1;
		cbbOptionsPost.SelectedIndexChanged += new System.EventHandler(cbbOptionsPost_SelectedIndexChanged);
		B23A4489.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B23A4489.Location = new System.Drawing.Point(30, 166);
		B23A4489.Name = "plTuongTacBaiViet";
		B23A4489.Size = new System.Drawing.Size(657, 266);
		B23A4489.TabIndex = 193;
		AC3307A6.Location = new System.Drawing.Point(236, 137);
		AC3307A6.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AC3307A6.Name = "nudDelayTo";
		AC3307A6.Size = new System.Drawing.Size(56, 23);
		AC3307A6.TabIndex = 4;
		BDA9E10C.Location = new System.Drawing.Point(139, 137);
		BDA9E10C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BDA9E10C.Name = "nudDelayFrom";
		BDA9E10C.Size = new System.Drawing.Size(56, 23);
		BDA9E10C.TabIndex = 2;
		BD27BA33.Location = new System.Drawing.Point(139, 49);
		BD27BA33.Name = "txtTenHanhDong";
		BD27BA33.Size = new System.Drawing.Size(153, 23);
		BD27BA33.TabIndex = 0;
		CC27330C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CC27330C.Location = new System.Drawing.Point(201, 139);
		CC27330C.Name = "label7";
		CC27330C.Size = new System.Drawing.Size(29, 16);
		CC27330C.TabIndex = 3;
		CC27330C.Text = ">";
		CC27330C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E59C0831.AutoSize = true;
		E59C0831.Location = new System.Drawing.Point(27, 139);
		E59C0831.Name = "label5";
		E59C0831.Size = new System.Drawing.Size(87, 16);
		E59C0831.TabIndex = 34;
		E59C0831.Text = "Gia\u0303n ca\u0301ch (s):";
		F23C159A.AutoSize = true;
		F23C159A.Location = new System.Drawing.Point(27, 81);
		F23C159A.Name = "label4";
		F23C159A.Size = new System.Drawing.Size(64, 16);
		F23C159A.TabIndex = 32;
		F23C159A.Text = "Tu\u0300y cho\u0323n:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(367, 446);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F097A925);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(260, 446);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C3AF8193);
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
		bunifuCards1.Size = new System.Drawing.Size(716, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(719, 489);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXemWatch";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(E3A4DA86);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B4A55511).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plDieuKien.ResumeLayout(false);
		plDieuKien.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLuotToiDa).EndInit();
		B42B2FA0.ResumeLayout(false);
		tabOptionsPost.ResumeLayout(false);
		DEA602B7.ResumeLayout(false);
		DEA602B7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)B1313115).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		F1998006.ResumeLayout(false);
		F1998006.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).EndInit();
		((System.ComponentModel.ISupportInitialize)AC3307A6).EndInit();
		((System.ComponentModel.ISupportInitialize)BDA9E10C).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
