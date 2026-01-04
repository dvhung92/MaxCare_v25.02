using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDangReel : Form
{
	internal ucTuongTacReel ucTuongTacReel_0;

	internal GClass8 gclass8_0;

	internal string A1166EB2;

	internal string string_0;

	internal string string_1;

	internal int D92D5B30;

	internal static bool A03E0035;

	internal IContainer D39F9B04 = null;

	internal BunifuDragControl D98A849C;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button AC8CCABA;

	internal Button ED36A09D;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox B6B8B13E;

	internal BunifuCustomLabel BE089D2D;

	internal CheckBox ckbVanBan;

	internal Panel plVanBan;

	internal Label label8;

	internal Label F835BE87;

	internal RichTextBox txtNoiDung;

	internal Label label20;

	internal NumericUpDown nudKhoangCachTo;

	internal NumericUpDown B9183909;

	internal Label label17;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal Label label16;

	internal Label label15;

	internal CheckBox ckbXoaNguyenLieuDaDung;

	internal LinkLabel linkLabel1;

	internal TextBox txtPathAnh;

	internal Label label3;

	internal NumericUpDown BAA377A9;

	internal Label label5;

	internal Label label4;

	internal CheckBox F82AE0A5;

	internal Panel D7A14620;

	internal RichTextBox B0880B11;

	internal Label lblHashtag;

	internal Label label6;

	internal NumericUpDown F7887915;

	internal NumericUpDown A1B3BD8B;

	internal Label label7;

	internal CheckBox ckbXoaVideoDaDang;

	internal LinkLabel CCA94099;

	internal CheckBox F688FA2F;

	internal TextBox DD188D34;

	internal CheckBox ckbKhoNoiDung;

	internal TextBox E3A22D99;

	internal CheckBox ckbThuMucMedia;

	internal Button button2;

	internal Label label9;

	internal ComboBox E22F73B2;

	public fHDDangReel(string string_2, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		A03E0035 = false;
		A1166EB2 = string_2;
		string_1 = string_3;
		D92D5B30 = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Đăng Reel";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			ED36A09D.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		ucTuongTacReel_0 = new ucTuongTacReel(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacReel_0);
		ucTuongTacReel_0.smethod_0(F1890EB7: true);
		GClass18.smethod_3(this);
	}

	private void fHDDangReel_Load(object sender, EventArgs e)
	{
		BF249ABA();
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			B9183909.Value = gclass8_0.method_4("nudKhoangCachFrom", 5);
			nudKhoangCachTo.Value = gclass8_0.method_4("nudKhoangCachTo", 10);
			ckbVanBan.Checked = gclass8_0.method_5("ckbVanBan");
			ckbXoaNguyenLieuDaDung.Checked = gclass8_0.method_5("ckbXoaNguyenLieuDaDung");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			E22F73B2.SelectedIndex = gclass8_0.method_4("typeNganCach");
			F82AE0A5.Checked = gclass8_0.method_5("ckbHashtag");
			B0880B11.Text = gclass8_0.method_1("txtHashtag");
			F7887915.Value = gclass8_0.method_4("nudSoHashtagFrom", 1);
			A1B3BD8B.Value = gclass8_0.method_4("nudSoHashtagTo", 1);
			txtPathAnh.Text = gclass8_0.method_1("txtPathAnh");
			ckbXoaVideoDaDang.Checked = gclass8_0.method_5("ckbXoaVideoDaDang");
			BAA377A9.Value = gclass8_0.method_4("nudTimeOutLoadVideo", 300);
			F688FA2F.Checked = gclass8_0.method_5("ckbXuatLinkReel");
			ckbKhoNoiDung.Checked = gclass8_0.method_5("ckbKhoNoiDung");
			DD188D34.Text = gclass8_0.method_1("txtKhoNoiDung");
			ckbThuMucMedia.Checked = gclass8_0.method_5("ckbThuMucMedia");
			E3A22D99.Text = gclass8_0.method_1("txtThuMucMedia");
		}
		catch (Exception)
		{
		}
		method_0();
	}

	private void BF249ABA()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(E22F73B2, list_);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ED36A09D_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5(GClass18.EB2AF72C("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!"), 3);
			return;
		}
		gclass8_0.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gclass8_0.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gclass8_0.method_6("nudKhoangCachFrom", B9183909.Value);
		gclass8_0.method_6("nudKhoangCachTo", nudKhoangCachTo.Value);
		gclass8_0.method_6("ckbVanBan", ckbVanBan.Checked);
		gclass8_0.method_6("ckbXoaNguyenLieuDaDung", ckbXoaNguyenLieuDaDung.Checked);
		gclass8_0.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gclass8_0.method_6("typeNganCach", E22F73B2.SelectedIndex);
		gclass8_0.method_6("ckbHashtag", F82AE0A5.Checked);
		gclass8_0.method_6("txtHashtag", B0880B11.Text.Trim());
		gclass8_0.method_6("nudSoHashtagFrom", F7887915.Value);
		gclass8_0.method_6("nudSoHashtagTo", A1B3BD8B.Value);
		gclass8_0.method_6("txtPathAnh", txtPathAnh.Text.Trim());
		gclass8_0.method_6("ckbXoaVideoDaDang", ckbXoaVideoDaDang.Checked);
		gclass8_0.method_6("nudTimeOutLoadVideo", BAA377A9.Value);
		gclass8_0.method_6("ckbXuatLinkReel", F688FA2F.Checked);
		gclass8_0.method_6("ckbThuMucMedia", ckbThuMucMedia.Checked);
		gclass8_0.method_6("txtThuMucMedia", E3A22D99.Text);
		gclass8_0.method_6("ckbKhoNoiDung", ckbKhoNoiDung.Checked);
		gclass8_0.method_6("txtKhoNoiDung", DD188D34.Text);
		string text2 = gclass8_0.method_10();
		if (D92D5B30 == 0)
		{
			if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?")) == DialogResult.Yes)
			{
				if (Class144.smethod_9(A1166EB2, text, string_0, text2))
				{
					A03E0035 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5(GClass18.EB2AF72C("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
				}
			}
		}
		else if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?")) == DialogResult.Yes)
		{
			if (Class144.smethod_11(string_1, text, text2))
			{
				A03E0035 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
			}
		}
	}

	private void E69FE391(object sender, EventArgs e)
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

	private void method_0()
	{
		ckbVanBan_CheckedChanged(null, null);
		EF2F2CBE(null, null);
		EDBD5288(null, null);
		BAA5B80B(null, null);
		ckbKhoNoiDung_CheckedChanged(null, null);
		ckbThuMucMedia_CheckedChanged(null, null);
	}

	private void ckbVanBan_CheckedChanged(object sender, EventArgs e)
	{
		plVanBan.Enabled = ckbVanBan.Checked;
	}

	private void txtNoiDung_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, F835BE87, E22F73B2.SelectedIndex);
	}

	private void D2AABD95(object sender, EventArgs e)
	{
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (E22F73B2.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtNoiDung.Focus();
	}

	private void EF2F2CBE(object sender, EventArgs e)
	{
	}

	private void FBAC40A7(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B0880B11, lblHashtag);
	}

	private void EDBD5288(object sender, EventArgs e)
	{
		D7A14620.Enabled = F82AE0A5.Checked;
	}

	private void CCA94099_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		string text = GClass23.smethod_0() + "\\output\\LinkReel.txt";
		if (!File.Exists(text))
		{
			GClass6.FD97998B(text);
		}
		Process.Start(text);
	}

	private void BAA5B80B(object sender, EventArgs e)
	{
		CCA94099.Enabled = F688FA2F.Checked;
	}

	private void ckbKhoNoiDung_CheckedChanged(object sender, EventArgs e)
	{
		DD188D34.Enabled = ckbKhoNoiDung.Checked;
	}

	private void ckbThuMucMedia_CheckedChanged(object sender, EventArgs e)
	{
		E3A22D99.Enabled = ckbThuMucMedia.Checked;
	}

	private void E22F73B2_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, F835BE87, E22F73B2.SelectedIndex);
	}

	protected override void Dispose(bool FF02D012)
	{
		if (FF02D012 && D39F9B04 != null)
		{
			D39F9B04.Dispose();
		}
		base.Dispose(FF02D012);
	}

	private void InitializeComponent()
	{
		D39F9B04 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDangReel));
		D98A849C = new Bunifu.Framework.UI.BunifuDragControl(D39F9B04);
		BE089D2D = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(D39F9B04);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		B6B8B13E = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		E3A22D99 = new System.Windows.Forms.TextBox();
		DD188D34 = new System.Windows.Forms.TextBox();
		txtPathAnh = new System.Windows.Forms.TextBox();
		label20 = new System.Windows.Forms.Label();
		nudKhoangCachTo = new System.Windows.Forms.NumericUpDown();
		label3 = new System.Windows.Forms.Label();
		B9183909 = new System.Windows.Forms.NumericUpDown();
		ckbXoaVideoDaDang = new System.Windows.Forms.CheckBox();
		label17 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		BAA377A9 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		label5 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label16 = new System.Windows.Forms.Label();
		label15 = new System.Windows.Forms.Label();
		plVanBan = new System.Windows.Forms.Panel();
		E22F73B2 = new System.Windows.Forms.ComboBox();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		button2 = new System.Windows.Forms.Button();
		label9 = new System.Windows.Forms.Label();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		label8 = new System.Windows.Forms.Label();
		F835BE87 = new System.Windows.Forms.Label();
		ckbXoaNguyenLieuDaDung = new System.Windows.Forms.CheckBox();
		F82AE0A5 = new System.Windows.Forms.CheckBox();
		D7A14620 = new System.Windows.Forms.Panel();
		F7887915 = new System.Windows.Forms.NumericUpDown();
		A1B3BD8B = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		B0880B11 = new System.Windows.Forms.RichTextBox();
		lblHashtag = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		ckbThuMucMedia = new System.Windows.Forms.CheckBox();
		ED36A09D = new System.Windows.Forms.Button();
		ckbKhoNoiDung = new System.Windows.Forms.CheckBox();
		ckbVanBan = new System.Windows.Forms.CheckBox();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		AC8CCABA = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		CCA94099 = new System.Windows.Forms.LinkLabel();
		F688FA2F = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B6B8B13E).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)B9183909).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)BAA377A9).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		plVanBan.SuspendLayout();
		D7A14620.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F7887915).BeginInit();
		((System.ComponentModel.ISupportInitialize)A1B3BD8B).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		D98A849C.Fixed = true;
		D98A849C.Horizontal = true;
		D98A849C.TargetControl = BE089D2D;
		D98A849C.Vertical = true;
		BE089D2D.BackColor = System.Drawing.Color.Transparent;
		BE089D2D.Cursor = System.Windows.Forms.Cursors.SizeAll;
		BE089D2D.Dock = System.Windows.Forms.DockStyle.Fill;
		BE089D2D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BE089D2D.ForeColor = System.Drawing.Color.Black;
		BE089D2D.Location = new System.Drawing.Point(0, 0);
		BE089D2D.Name = "bunifuCustomLabel1";
		BE089D2D.Size = new System.Drawing.Size(593, 31);
		BE089D2D.TabIndex = 12;
		BE089D2D.Text = "Cấu hình Đăng Reel";
		BE089D2D.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(B6B8B13E);
		pnlHeader.Controls.Add(BE089D2D);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(593, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(562, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 0;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		B6B8B13E.Cursor = System.Windows.Forms.Cursors.Default;
		B6B8B13E.Image = B912121A.D7043492;
		B6B8B13E.Location = new System.Drawing.Point(3, 2);
		B6B8B13E.Name = "pictureBox1";
		B6B8B13E.Size = new System.Drawing.Size(34, 27);
		B6B8B13E.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B6B8B13E.TabIndex = 76;
		B6B8B13E.TabStop = false;
		B6B8B13E.Click += new System.EventHandler(D2AABD95);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(E3A22D99);
		panel1.Controls.Add(DD188D34);
		panel1.Controls.Add(txtPathAnh);
		panel1.Controls.Add(label20);
		panel1.Controls.Add(nudKhoangCachTo);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(B9183909);
		panel1.Controls.Add(ckbXoaVideoDaDang);
		panel1.Controls.Add(label17);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(BAA377A9);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label16);
		panel1.Controls.Add(label15);
		panel1.Controls.Add(plVanBan);
		panel1.Controls.Add(ckbThuMucMedia);
		panel1.Controls.Add(ED36A09D);
		panel1.Controls.Add(ckbKhoNoiDung);
		panel1.Controls.Add(ckbVanBan);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(AC8CCABA);
		panel1.Controls.Add(bunifuCards1);
		panel1.Controls.Add(CCA94099);
		panel1.Controls.Add(F688FA2F);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(596, 701);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		E3A22D99.Location = new System.Drawing.Point(168, 772);
		E3A22D99.Name = "txtThuMucMedia";
		E3A22D99.Size = new System.Drawing.Size(393, 23);
		E3A22D99.TabIndex = 1;
		DD188D34.Location = new System.Drawing.Point(168, 801);
		DD188D34.Name = "txtKhoNoiDung";
		DD188D34.Size = new System.Drawing.Size(393, 23);
		DD188D34.TabIndex = 1;
		txtPathAnh.Location = new System.Drawing.Point(168, 136);
		txtPathAnh.Name = "txtPathAnh";
		txtPathAnh.Size = new System.Drawing.Size(260, 23);
		txtPathAnh.TabIndex = 1;
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(222, 109);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(29, 16);
		label20.TabIndex = 42;
		label20.Text = ">";
		label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudKhoangCachTo.Location = new System.Drawing.Point(253, 107);
		nudKhoangCachTo.Name = "nudKhoangCachTo";
		nudKhoangCachTo.Size = new System.Drawing.Size(51, 23);
		nudKhoangCachTo.TabIndex = 41;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(30, 139);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(97, 16);
		label3.TabIndex = 0;
		label3.Text = "Thư mu\u0323c video:";
		B9183909.Location = new System.Drawing.Point(168, 107);
		B9183909.Name = "nudKhoangCachFrom";
		B9183909.Size = new System.Drawing.Size(51, 23);
		B9183909.TabIndex = 40;
		ckbXoaVideoDaDang.AutoSize = true;
		ckbXoaVideoDaDang.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaVideoDaDang.Location = new System.Drawing.Point(436, 138);
		ckbXoaVideoDaDang.Name = "ckbXoaVideoDaDang";
		ckbXoaVideoDaDang.Size = new System.Drawing.Size(132, 20);
		ckbXoaVideoDaDang.TabIndex = 32;
		ckbXoaVideoDaDang.Text = "Xóa video đã đăng";
		ckbXoaVideoDaDang.UseVisualStyleBackColor = true;
		ckbXoaVideoDaDang.CheckedChanged += new System.EventHandler(ckbVanBan_CheckedChanged);
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label17.Location = new System.Drawing.Point(222, 83);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(29, 16);
		label17.TabIndex = 38;
		label17.Text = ">";
		label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongTo.Location = new System.Drawing.Point(253, 78);
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(51, 23);
		nudSoLuongTo.TabIndex = 37;
		BAA377A9.Location = new System.Drawing.Point(168, 625);
		BAA377A9.Maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		BAA377A9.Name = "nudTimeOutLoadVideo";
		BAA377A9.Size = new System.Drawing.Size(51, 23);
		BAA377A9.TabIndex = 36;
		nudSoLuongFrom.Location = new System.Drawing.Point(168, 78);
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(51, 23);
		nudSoLuongFrom.TabIndex = 36;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(225, 627);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(30, 16);
		label5.TabIndex = 34;
		label5.Text = "giây";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(30, 627);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(132, 16);
		label4.TabIndex = 34;
		label4.Text = "Chờ load video tối đa:";
		label16.AutoSize = true;
		label16.Location = new System.Drawing.Point(30, 109);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(136, 16);
		label16.TabIndex = 35;
		label16.Text = "Khoảng cách đăng (s):";
		label15.AutoSize = true;
		label15.Location = new System.Drawing.Point(30, 80);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(89, 16);
		label15.TabIndex = 34;
		label15.Text = "Số lượng reel:";
		plVanBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plVanBan.Controls.Add(E22F73B2);
		plVanBan.Controls.Add(linkLabel1);
		plVanBan.Controls.Add(button2);
		plVanBan.Controls.Add(label9);
		plVanBan.Controls.Add(txtNoiDung);
		plVanBan.Controls.Add(label8);
		plVanBan.Controls.Add(F835BE87);
		plVanBan.Controls.Add(ckbXoaNguyenLieuDaDung);
		plVanBan.Controls.Add(F82AE0A5);
		plVanBan.Controls.Add(D7A14620);
		plVanBan.Location = new System.Drawing.Point(47, 186);
		plVanBan.Name = "plVanBan";
		plVanBan.Size = new System.Drawing.Size(514, 434);
		plVanBan.TabIndex = 33;
		E22F73B2.Cursor = System.Windows.Forms.Cursors.Hand;
		E22F73B2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E22F73B2.DropDownWidth = 180;
		E22F73B2.FormattingEnabled = true;
		E22F73B2.Location = new System.Drawing.Point(325, 197);
		E22F73B2.Name = "cbbTuyChonNoiDung";
		E22F73B2.Size = new System.Drawing.Size(154, 24);
		E22F73B2.TabIndex = 196;
		E22F73B2.SelectedIndexChanged += new System.EventHandler(E22F73B2_SelectedIndexChanged);
		linkLabel1.AutoSize = true;
		linkLabel1.Cursor = System.Windows.Forms.Cursors.Hand;
		linkLabel1.Location = new System.Drawing.Point(154, 197);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(81, 16);
		linkLabel1.TabIndex = 195;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "Random icon";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
		button2.Cursor = System.Windows.Forms.Cursors.Help;
		button2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button2.Location = new System.Drawing.Point(485, 197);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(21, 24);
		button2.TabIndex = 194;
		button2.Text = "?";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(261, 200);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(64, 16);
		label9.TabIndex = 35;
		label9.Text = "Tùy chọn:";
		txtNoiDung.Location = new System.Drawing.Point(7, 23);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(499, 172);
		txtNoiDung.TabIndex = 34;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(txtNoiDung_TextChanged);
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(4, 197);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(143, 16);
		label8.TabIndex = 0;
		label8.Text = "(Spin nội dung {a|b|c})";
		F835BE87.AutoSize = true;
		F835BE87.Location = new System.Drawing.Point(3, 4);
		F835BE87.Name = "lblNoiDung";
		F835BE87.Size = new System.Drawing.Size(145, 16);
		F835BE87.TabIndex = 0;
		F835BE87.Text = "Danh sa\u0301ch nô\u0323i dung (0):";
		ckbXoaNguyenLieuDaDung.AutoSize = true;
		ckbXoaNguyenLieuDaDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaNguyenLieuDaDung.Location = new System.Drawing.Point(7, 220);
		ckbXoaNguyenLieuDaDung.Name = "ckbXoaNguyenLieuDaDung";
		ckbXoaNguyenLieuDaDung.Size = new System.Drawing.Size(151, 20);
		ckbXoaNguyenLieuDaDung.TabIndex = 32;
		ckbXoaNguyenLieuDaDung.Text = "Xóa nội dung đã đăng";
		ckbXoaNguyenLieuDaDung.UseVisualStyleBackColor = true;
		ckbXoaNguyenLieuDaDung.CheckedChanged += new System.EventHandler(ckbVanBan_CheckedChanged);
		F82AE0A5.AutoSize = true;
		F82AE0A5.Cursor = System.Windows.Forms.Cursors.Hand;
		F82AE0A5.Location = new System.Drawing.Point(7, 246);
		F82AE0A5.Name = "ckbHashtag";
		F82AE0A5.Size = new System.Drawing.Size(101, 20);
		F82AE0A5.TabIndex = 32;
		F82AE0A5.Text = "Kèm Hashtag";
		F82AE0A5.UseVisualStyleBackColor = true;
		F82AE0A5.CheckedChanged += new System.EventHandler(EDBD5288);
		D7A14620.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D7A14620.Controls.Add(F7887915);
		D7A14620.Controls.Add(A1B3BD8B);
		D7A14620.Controls.Add(label7);
		D7A14620.Controls.Add(B0880B11);
		D7A14620.Controls.Add(lblHashtag);
		D7A14620.Controls.Add(label6);
		D7A14620.Location = new System.Drawing.Point(19, 271);
		D7A14620.Name = "plHashtag";
		D7A14620.Size = new System.Drawing.Size(487, 156);
		D7A14620.TabIndex = 33;
		F7887915.Location = new System.Drawing.Point(170, 127);
		F7887915.Name = "nudSoHashtagFrom";
		F7887915.Size = new System.Drawing.Size(51, 23);
		F7887915.TabIndex = 40;
		A1B3BD8B.Location = new System.Drawing.Point(255, 127);
		A1B3BD8B.Name = "nudSoHashtagTo";
		A1B3BD8B.Size = new System.Drawing.Size(51, 23);
		A1B3BD8B.TabIndex = 41;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(224, 129);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 42;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B0880B11.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B0880B11.Location = new System.Drawing.Point(7, 22);
		B0880B11.Name = "txtHashtag";
		B0880B11.Size = new System.Drawing.Size(472, 102);
		B0880B11.TabIndex = 34;
		B0880B11.Text = "";
		B0880B11.WordWrap = false;
		B0880B11.TextChanged += new System.EventHandler(FBAC40A7);
		lblHashtag.AutoSize = true;
		lblHashtag.Location = new System.Drawing.Point(3, 3);
		lblHashtag.Name = "lblHashtag";
		lblHashtag.Size = new System.Drawing.Size(141, 16);
		lblHashtag.TabIndex = 0;
		lblHashtag.Text = "Danh sa\u0301ch hashtag (0):";
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(4, 129);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(166, 16);
		label6.TabIndex = 35;
		label6.Text = "Số lượng hashtag/nội dung:";
		ckbThuMucMedia.AutoSize = true;
		ckbThuMucMedia.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThuMucMedia.Location = new System.Drawing.Point(33, 774);
		ckbThuMucMedia.Name = "ckbThuMucMedia";
		ckbThuMucMedia.Size = new System.Drawing.Size(121, 20);
		ckbThuMucMedia.TabIndex = 32;
		ckbThuMucMedia.Text = "Thư mục media:";
		ckbThuMucMedia.UseVisualStyleBackColor = true;
		ckbThuMucMedia.CheckedChanged += new System.EventHandler(ckbThuMucMedia_CheckedChanged);
		ED36A09D.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ED36A09D.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		ED36A09D.Cursor = System.Windows.Forms.Cursors.Hand;
		ED36A09D.FlatAppearance.BorderSize = 0;
		ED36A09D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		ED36A09D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		ED36A09D.ForeColor = System.Drawing.Color.White;
		ED36A09D.Location = new System.Drawing.Point(205, 659);
		ED36A09D.Name = "btnAdd";
		ED36A09D.Size = new System.Drawing.Size(92, 29);
		ED36A09D.TabIndex = 3;
		ED36A09D.Text = "Thêm";
		ED36A09D.UseVisualStyleBackColor = false;
		ED36A09D.Click += new System.EventHandler(ED36A09D_Click);
		ckbKhoNoiDung.AutoSize = true;
		ckbKhoNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhoNoiDung.Location = new System.Drawing.Point(33, 803);
		ckbKhoNoiDung.Name = "ckbKhoNoiDung";
		ckbKhoNoiDung.Size = new System.Drawing.Size(140, 20);
		ckbKhoNoiDung.TabIndex = 32;
		ckbKhoNoiDung.Text = "Kho video/nội dung:";
		ckbKhoNoiDung.UseVisualStyleBackColor = true;
		ckbKhoNoiDung.CheckedChanged += new System.EventHandler(ckbKhoNoiDung_CheckedChanged);
		ckbVanBan.AutoSize = true;
		ckbVanBan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbVanBan.Location = new System.Drawing.Point(33, 164);
		ckbVanBan.Name = "ckbVanBan";
		ckbVanBan.Size = new System.Drawing.Size(113, 20);
		ckbVanBan.TabIndex = 32;
		ckbVanBan.Text = "Nội dung mô tả";
		ckbVanBan.UseVisualStyleBackColor = true;
		ckbVanBan.CheckedChanged += new System.EventHandler(ckbVanBan_CheckedChanged);
		txtTenHanhDong.Location = new System.Drawing.Point(168, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(174, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(30, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		AC8CCABA.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AC8CCABA.BackColor = System.Drawing.Color.Maroon;
		AC8CCABA.Cursor = System.Windows.Forms.Cursors.Hand;
		AC8CCABA.FlatAppearance.BorderSize = 0;
		AC8CCABA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AC8CCABA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AC8CCABA.ForeColor = System.Drawing.Color.White;
		AC8CCABA.Location = new System.Drawing.Point(304, 659);
		AC8CCABA.Name = "btnCancel";
		AC8CCABA.Size = new System.Drawing.Size(92, 29);
		AC8CCABA.TabIndex = 4;
		AC8CCABA.Text = "Đóng";
		AC8CCABA.UseVisualStyleBackColor = false;
		AC8CCABA.Click += new System.EventHandler(E69FE391);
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
		bunifuCards1.Size = new System.Drawing.Size(593, 37);
		bunifuCards1.TabIndex = 28;
		CCA94099.AutoSize = true;
		CCA94099.Cursor = System.Windows.Forms.Cursors.Hand;
		CCA94099.Location = new System.Drawing.Point(492, 627);
		CCA94099.Name = "lblCaiDatTuongTacReel";
		CCA94099.Size = new System.Drawing.Size(73, 16);
		CCA94099.TabIndex = 184;
		CCA94099.TabStop = true;
		CCA94099.Text = "File kê\u0301t qua\u0309";
		CCA94099.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(CCA94099_LinkClicked);
		F688FA2F.AutoSize = true;
		F688FA2F.Cursor = System.Windows.Forms.Cursors.Hand;
		F688FA2F.Location = new System.Drawing.Point(316, 626);
		F688FA2F.Name = "ckbXuatLinkReel";
		F688FA2F.Size = new System.Drawing.Size(177, 20);
		F688FA2F.TabIndex = 32;
		F688FA2F.Text = "Xuâ\u0301t link reel sau khi đăng";
		F688FA2F.UseVisualStyleBackColor = true;
		F688FA2F.CheckedChanged += new System.EventHandler(BAA5B80B);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(596, 701);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDangReel";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDDangReel_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B6B8B13E).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachTo).EndInit();
		((System.ComponentModel.ISupportInitialize)B9183909).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)BAA377A9).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		plVanBan.ResumeLayout(false);
		plVanBan.PerformLayout();
		D7A14620.ResumeLayout(false);
		D7A14620.PerformLayout();
		((System.ComponentModel.ISupportInitialize)F7887915).EndInit();
		((System.ComponentModel.ISupportInitialize)A1B3BD8B).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
