using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDShareBai : Form
{
	internal ucTuongTacBaiViet ucTuongTacBaiViet_0;

	internal ucTuongTacProfile ucTuongTacProfile_0;

	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int A02D732D;

	internal static bool bool_0;

	internal IContainer EE145799 = null;

	internal BunifuDragControl E337C5BB;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox F3A644AA;

	internal Label label1;

	internal Button D1AF5A8C;

	internal Button BF31313F;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox BD02468A;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox D0AD213E;

	internal Panel plVanBan;

	internal NumericUpDown B31EF4A1;

	internal NumericUpDown DE06120A;

	internal Label label20;

	internal Label D81F0A99;

	internal GroupBox BB379D1E;

	internal Panel plDangBaiLenPage;

	internal Label label21;

	internal NumericUpDown B00F1F08;

	internal Label label23;

	internal NumericUpDown nudCountPageFrom;

	internal Panel FB98E394;

	internal NumericUpDown CF19179A;

	internal NumericUpDown FE25DF84;

	internal Label ABB3C9BB;

	internal Label label26;

	internal CheckBox CDA98083;

	internal CheckBox C0A77728;

	internal CheckBox D4B42A07;

	internal Label lblLinkChiaSe;

	internal CheckBox DD240A19;

	internal Label label3;

	internal CheckBox C524A3A2;

	internal CheckBox ckbKhongShareTrung;

	internal CheckBox ckbUuTienNhomNhieuThanhVien;

	internal Panel panel3;

	internal RadioButton rbTuNhap;

	internal RadioButton rbRandom;

	internal Label label11;

	internal ToolTip toolTip_0;

	internal Panel plTuNhap;

	internal RichTextBox txtNhomTuNhap;

	internal CheckBox AF807E1E;

	internal ComboBox cbbKieuShare;

	internal RichTextBox D5A7F404;

	internal CheckBox ckbTuongTacBaiViet;

	internal ComboBox C1BCC989;

	internal Button A3066E28;

	internal RichTextBox txtNoiDung;

	internal Label label8;

	internal Label A5265F96;

	internal LinkLabel lblCaiDatTuongTacBaiViet;

	internal LinkLabel F7267214;

	internal CheckBox FD101EBD;

	internal GroupBox groupBox1;

	public fHDShareBai(string DD031F31, int F426F41D = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = DD031F31;
		string_2 = string_3;
		A02D732D = F426F41D;
		string text = base.Name.Substring(1);
		string text2 = "Share bài";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\",\"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (F426F41D)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			F3A644AA.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			BF31313F.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			F3A644AA.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
		ucTuongTacBaiViet_0 = new ucTuongTacBaiViet(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacBaiViet_0);
		ucTuongTacBaiViet_0.smethod_0(F1890EB7: true);
		ucTuongTacProfile_0 = new ucTuongTacProfile(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacProfile_0);
		ucTuongTacProfile_0.smethod_0(F1890EB7: true);
	}

	private void E5999908(object sender, EventArgs e)
	{
		method_0();
		method_1();
		try
		{
			DE06120A.Value = gclass8_0.method_4("nudDelayFrom", 3);
			B31EF4A1.Value = gclass8_0.method_4("nudDelayTo", 5);
			D5A7F404.Text = gclass8_0.method_1("txtLinkChiaSe");
			cbbKieuShare.SelectedIndex = gclass8_0.method_4("cbbKieuShare");
			D0AD213E.Checked = gclass8_0.method_5("ckbVanBan");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			C1BCC989.SelectedIndex = gclass8_0.method_4("typeNganCach");
			FD101EBD.Checked = gclass8_0.method_5("ckbTuDongXoaNoiDung");
			ckbTuongTacBaiViet.Checked = gclass8_0.method_5("ckbTuongTacBaiViet");
			D4B42A07.Checked = gclass8_0.method_5("ckbShareBaiLenTuong");
			C0A77728.Checked = gclass8_0.method_5("ckbShareBaiLenNhom");
			FE25DF84.Value = gclass8_0.method_4("nudCountGroupFrom", 1);
			CF19179A.Value = gclass8_0.method_4("nudCountGroupTo", 1);
			if (gclass8_0.method_4("typeShare") == 0)
			{
				rbRandom.Checked = true;
			}
			else
			{
				rbTuNhap.Checked = true;
			}
			txtNhomTuNhap.Text = gclass8_0.method_1("lstNhomTuNhap");
			AF807E1E.Checked = gclass8_0.method_5("ckbChiShareNhomDaThamGia");
			DD240A19.Checked = gclass8_0.method_5("ckbOnlyShareNhomKhongKiemDuyet");
			ckbUuTienNhomNhieuThanhVien.Checked = gclass8_0.method_5("ckbUuTienNhomNhieuThanhVien");
			ckbKhongShareTrung.Checked = gclass8_0.method_5("ckbKhongShareTrung");
			C524A3A2.Checked = gclass8_0.method_5("ckbTuongTacNhom");
			CDA98083.Checked = gclass8_0.method_5("ckbShareBaiLenPage");
			nudCountPageFrom.Value = gclass8_0.method_4("nudCountPageFrom", 1);
			B00F1F08.Value = gclass8_0.method_4("nudCountPageTo", 1);
		}
		catch (Exception)
		{
		}
		A9B724A4();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "(www) Đăng link", "(m.fb) Đăng link", "(m.fb) Mở Link > click Chia sẻ" };
		GClass6.D1088987(cbbKieuShare, list_);
	}

	private void method_1()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(C1BCC989, list_);
	}

	private void D9BFF3B6(object sender, EventArgs e)
	{
		Close();
	}

	private void BF31313F_Click(object sender, EventArgs e)
	{
		string text = F3A644AA.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		gclass8_0.method_6("nudDelayFrom", DE06120A.Value);
		gclass8_0.method_6("nudDelayTo", B31EF4A1.Value);
		gclass8_0.method_6("txtLinkChiaSe", D5A7F404.Text.Trim());
		gclass8_0.method_6("cbbKieuShare", cbbKieuShare.SelectedIndex);
		gclass8_0.method_6("ckbVanBan", D0AD213E.Checked);
		gclass8_0.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gclass8_0.method_6("typeNganCach", C1BCC989.SelectedIndex);
		gclass8_0.method_6("ckbTuDongXoaNoiDung", FD101EBD.Checked);
		gclass8_0.method_6("ckbTuongTacBaiViet", ckbTuongTacBaiViet.Checked);
		gclass8_0.method_6("ckbShareBaiLenTuong", D4B42A07.Checked);
		gclass8_0.method_6("ckbShareBaiLenNhom", C0A77728.Checked);
		gclass8_0.method_6("nudCountGroupFrom", FE25DF84.Value);
		gclass8_0.method_6("nudCountGroupTo", CF19179A.Value);
		int num = 0;
		if (rbTuNhap.Checked)
		{
			num = 1;
		}
		gclass8_0.method_6("typeShare", num);
		gclass8_0.method_6("lstNhomTuNhap", txtNhomTuNhap.Text);
		gclass8_0.method_6("ckbChiShareNhomDaThamGia", AF807E1E.Checked);
		gclass8_0.method_6("ckbOnlyShareNhomKhongKiemDuyet", DD240A19.Checked);
		gclass8_0.method_6("ckbUuTienNhomNhieuThanhVien", ckbUuTienNhomNhieuThanhVien.Checked);
		gclass8_0.method_6("ckbKhongShareTrung", ckbKhongShareTrung.Checked);
		gclass8_0.method_6("ckbTuongTacNhom", C524A3A2.Checked);
		gclass8_0.method_6("ckbShareBaiLenPage", CDA98083.Checked);
		gclass8_0.method_6("nudCountPageFrom", nudCountPageFrom.Value);
		gclass8_0.method_6("nudCountPageTo", B00F1F08.Value);
		string d9A = gclass8_0.method_10();
		if (A02D732D == 0)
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

	private void D1AF5A8C_Click(object sender, EventArgs e)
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

	private void A9B724A4()
	{
		BE160397(null, null);
		DC3A19B4(null, null);
		D0AD213E_CheckedChanged(null, null);
		C524A3A2_CheckedChanged(null, null);
		ckbTuongTacBaiViet_CheckedChanged(null, null);
		DD995E2D(null, null);
	}

	private void D0AD213E_CheckedChanged(object sender, EventArgs e)
	{
		plVanBan.Enabled = D0AD213E.Checked;
	}

	private void BE160397(object sender, EventArgs e)
	{
		FB98E394.Enabled = C0A77728.Checked;
	}

	private void DC3A19B4(object sender, EventArgs e)
	{
		plDangBaiLenPage.Enabled = CDA98083.Checked;
	}

	private void C524A3A2_CheckedChanged(object sender, EventArgs e)
	{
		F7267214.Enabled = C524A3A2.Checked;
	}

	private void DD995E2D(object sender, EventArgs e)
	{
		plTuNhap.Enabled = rbTuNhap.Checked;
		if (rbTuNhap.Checked)
		{
			if (!AF807E1E.Checked)
			{
				DD240A19.Checked = false;
				DD240A19.Enabled = false;
				ckbUuTienNhomNhieuThanhVien.Checked = false;
				ckbUuTienNhomNhieuThanhVien.Enabled = false;
			}
		}
		else
		{
			DD240A19.Enabled = true;
			ckbUuTienNhomNhieuThanhVien.Enabled = true;
		}
	}

	private void txtNhomTuNhap_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(sender as RichTextBox, rbTuNhap);
	}

	private void CF92A791(object sender, EventArgs e)
	{
		if (!AF807E1E.Checked)
		{
			DD240A19.Checked = false;
			DD240A19.Enabled = false;
			ckbUuTienNhomNhieuThanhVien.Checked = false;
			ckbUuTienNhomNhieuThanhVien.Enabled = false;
		}
		else
		{
			DD240A19.Enabled = true;
			ckbUuTienNhomNhieuThanhVien.Enabled = true;
		}
	}

	private void D5A7F404_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(D5A7F404, lblLinkChiaSe);
	}

	private void txtNoiDung_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, A5265F96, C1BCC989.SelectedIndex);
	}

	private void DB08C431(object sender, EventArgs e)
	{
		if (C1BCC989.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtNoiDung.Focus();
	}

	private void method_2(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void ckbTuongTacBaiViet_CheckedChanged(object sender, EventArgs e)
	{
		lblCaiDatTuongTacBaiViet.Enabled = ckbTuongTacBaiViet.Checked;
	}

	private void lblCaiDatTuongTacBaiViet_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(ucTuongTacBaiViet_0, this);
	}

	private void F7267214_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(ucTuongTacProfile_0, this);
	}

	private void C1BCC989_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, A5265F96, C1BCC989.SelectedIndex);
	}

	private void F28AB808(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool E383DF06)
	{
		if (E383DF06 && EE145799 != null)
		{
			EE145799.Dispose();
		}
		base.Dispose(E383DF06);
	}

	private void InitializeComponent()
	{
		EE145799 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDShareBai));
		E337C5BB = new Bunifu.Framework.UI.BunifuDragControl(EE145799);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(EE145799);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		BD02468A = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		groupBox1 = new System.Windows.Forms.GroupBox();
		lblLinkChiaSe = new System.Windows.Forms.Label();
		ckbTuongTacBaiViet = new System.Windows.Forms.CheckBox();
		D0AD213E = new System.Windows.Forms.CheckBox();
		D5A7F404 = new System.Windows.Forms.RichTextBox();
		plVanBan = new System.Windows.Forms.Panel();
		FD101EBD = new System.Windows.Forms.CheckBox();
		C1BCC989 = new System.Windows.Forms.ComboBox();
		A3066E28 = new System.Windows.Forms.Button();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		label8 = new System.Windows.Forms.Label();
		A5265F96 = new System.Windows.Forms.Label();
		lblCaiDatTuongTacBaiViet = new System.Windows.Forms.LinkLabel();
		label3 = new System.Windows.Forms.Label();
		cbbKieuShare = new System.Windows.Forms.ComboBox();
		BB379D1E = new System.Windows.Forms.GroupBox();
		plDangBaiLenPage = new System.Windows.Forms.Panel();
		label21 = new System.Windows.Forms.Label();
		B00F1F08 = new System.Windows.Forms.NumericUpDown();
		label23 = new System.Windows.Forms.Label();
		nudCountPageFrom = new System.Windows.Forms.NumericUpDown();
		FB98E394 = new System.Windows.Forms.Panel();
		ckbKhongShareTrung = new System.Windows.Forms.CheckBox();
		ckbUuTienNhomNhieuThanhVien = new System.Windows.Forms.CheckBox();
		F7267214 = new System.Windows.Forms.LinkLabel();
		DD240A19 = new System.Windows.Forms.CheckBox();
		panel3 = new System.Windows.Forms.Panel();
		plTuNhap = new System.Windows.Forms.Panel();
		txtNhomTuNhap = new System.Windows.Forms.RichTextBox();
		AF807E1E = new System.Windows.Forms.CheckBox();
		rbTuNhap = new System.Windows.Forms.RadioButton();
		rbRandom = new System.Windows.Forms.RadioButton();
		label11 = new System.Windows.Forms.Label();
		CF19179A = new System.Windows.Forms.NumericUpDown();
		C524A3A2 = new System.Windows.Forms.CheckBox();
		FE25DF84 = new System.Windows.Forms.NumericUpDown();
		ABB3C9BB = new System.Windows.Forms.Label();
		label26 = new System.Windows.Forms.Label();
		CDA98083 = new System.Windows.Forms.CheckBox();
		C0A77728 = new System.Windows.Forms.CheckBox();
		D4B42A07 = new System.Windows.Forms.CheckBox();
		B31EF4A1 = new System.Windows.Forms.NumericUpDown();
		DE06120A = new System.Windows.Forms.NumericUpDown();
		label20 = new System.Windows.Forms.Label();
		D81F0A99 = new System.Windows.Forms.Label();
		BF31313F = new System.Windows.Forms.Button();
		F3A644AA = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		D1AF5A8C = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(EE145799);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BD02468A).BeginInit();
		panel1.SuspendLayout();
		groupBox1.SuspendLayout();
		plVanBan.SuspendLayout();
		BB379D1E.SuspendLayout();
		plDangBaiLenPage.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B00F1F08).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).BeginInit();
		FB98E394.SuspendLayout();
		panel3.SuspendLayout();
		plTuNhap.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CF19179A).BeginInit();
		((System.ComponentModel.ISupportInitialize)FE25DF84).BeginInit();
		((System.ComponentModel.ISupportInitialize)B31EF4A1).BeginInit();
		((System.ComponentModel.ISupportInitialize)DE06120A).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		E337C5BB.Fixed = true;
		E337C5BB.Horizontal = true;
		E337C5BB.TargetControl = bunifuCustomLabel1;
		E337C5BB.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(738, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Share bài";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(BD02468A);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(738, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(707, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 0;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(D9BFF3B6);
		BD02468A.Cursor = System.Windows.Forms.Cursors.Default;
		BD02468A.Image = B912121A.D7043492;
		BD02468A.Location = new System.Drawing.Point(3, 2);
		BD02468A.Name = "pictureBox1";
		BD02468A.Size = new System.Drawing.Size(34, 27);
		BD02468A.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		BD02468A.TabIndex = 76;
		BD02468A.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(groupBox1);
		panel1.Controls.Add(BB379D1E);
		panel1.Controls.Add(B31EF4A1);
		panel1.Controls.Add(DE06120A);
		panel1.Controls.Add(label20);
		panel1.Controls.Add(D81F0A99);
		panel1.Controls.Add(BF31313F);
		panel1.Controls.Add(F3A644AA);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(D1AF5A8C);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(741, 565);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		groupBox1.Controls.Add(plVanBan);
		groupBox1.Controls.Add(lblLinkChiaSe);
		groupBox1.Controls.Add(ckbTuongTacBaiViet);
		groupBox1.Controls.Add(D0AD213E);
		groupBox1.Controls.Add(D5A7F404);
		groupBox1.Controls.Add(lblCaiDatTuongTacBaiViet);
		groupBox1.Controls.Add(label3);
		groupBox1.Controls.Add(cbbKieuShare);
		groupBox1.Location = new System.Drawing.Point(33, 105);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(354, 410);
		groupBox1.TabIndex = 184;
		groupBox1.TabStop = false;
		groupBox1.Text = "Nội dung";
		lblLinkChiaSe.AutoSize = true;
		lblLinkChiaSe.Location = new System.Drawing.Point(11, 21);
		lblLinkChiaSe.Name = "lblLinkChiaSe";
		lblLinkChiaSe.Size = new System.Drawing.Size(136, 16);
		lblLinkChiaSe.TabIndex = 64;
		lblLinkChiaSe.Text = "Link bài cần share (0):";
		ckbTuongTacBaiViet.AutoSize = true;
		ckbTuongTacBaiViet.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuongTacBaiViet.Location = new System.Drawing.Point(34, 384);
		ckbTuongTacBaiViet.Name = "ckbTuongTacBaiViet";
		ckbTuongTacBaiViet.Size = new System.Drawing.Size(219, 20);
		ckbTuongTacBaiViet.TabIndex = 107;
		ckbTuongTacBaiViet.Text = "Tương ta\u0301c bài viết trươ\u0301c khi share";
		ckbTuongTacBaiViet.UseVisualStyleBackColor = true;
		ckbTuongTacBaiViet.CheckedChanged += new System.EventHandler(ckbTuongTacBaiViet_CheckedChanged);
		D0AD213E.AutoSize = true;
		D0AD213E.Cursor = System.Windows.Forms.Cursors.Hand;
		D0AD213E.Location = new System.Drawing.Point(14, 151);
		D0AD213E.Name = "ckbVanBan";
		D0AD213E.Size = new System.Drawing.Size(76, 20);
		D0AD213E.TabIndex = 32;
		D0AD213E.Text = "Nội dung";
		D0AD213E.UseVisualStyleBackColor = true;
		D0AD213E.CheckedChanged += new System.EventHandler(D0AD213E_CheckedChanged);
		D5A7F404.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D5A7F404.Location = new System.Drawing.Point(14, 39);
		D5A7F404.Name = "txtLinkChiaSe";
		D5A7F404.Size = new System.Drawing.Size(331, 108);
		D5A7F404.TabIndex = 34;
		D5A7F404.Text = "";
		D5A7F404.WordWrap = false;
		D5A7F404.TextChanged += new System.EventHandler(D5A7F404_TextChanged);
		plVanBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plVanBan.Controls.Add(FD101EBD);
		plVanBan.Controls.Add(C1BCC989);
		plVanBan.Controls.Add(A3066E28);
		plVanBan.Controls.Add(txtNoiDung);
		plVanBan.Controls.Add(label8);
		plVanBan.Controls.Add(A5265F96);
		plVanBan.Location = new System.Drawing.Point(33, 173);
		plVanBan.Name = "plVanBan";
		plVanBan.Size = new System.Drawing.Size(312, 231);
		plVanBan.TabIndex = 33;
		FD101EBD.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		FD101EBD.AutoSize = true;
		FD101EBD.Cursor = System.Windows.Forms.Cursors.Hand;
		FD101EBD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		FD101EBD.Location = new System.Drawing.Point(7, 207);
		FD101EBD.Name = "ckbTuDongXoaNoiDung";
		FD101EBD.Size = new System.Drawing.Size(169, 20);
		FD101EBD.TabIndex = 197;
		FD101EBD.Text = "Xóa nội dung đã sử dụng";
		FD101EBD.UseVisualStyleBackColor = true;
		C1BCC989.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C1BCC989.Cursor = System.Windows.Forms.Cursors.Hand;
		C1BCC989.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C1BCC989.FormattingEnabled = true;
		C1BCC989.Location = new System.Drawing.Point(81, 179);
		C1BCC989.Name = "cbbTuyChonNoiDung";
		C1BCC989.Size = new System.Drawing.Size(190, 24);
		C1BCC989.TabIndex = 184;
		C1BCC989.SelectedIndexChanged += new System.EventHandler(C1BCC989_SelectedIndexChanged);
		A3066E28.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A3066E28.Cursor = System.Windows.Forms.Cursors.Hand;
		A3066E28.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A3066E28.Location = new System.Drawing.Point(277, 178);
		A3066E28.Name = "btnHuongDanNhapNoiDung";
		A3066E28.Size = new System.Drawing.Size(26, 26);
		A3066E28.TabIndex = 182;
		A3066E28.Text = "?";
		A3066E28.UseVisualStyleBackColor = true;
		A3066E28.Click += new System.EventHandler(DB08C431);
		txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNoiDung.Location = new System.Drawing.Point(7, 24);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(297, 149);
		txtNoiDung.TabIndex = 180;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(txtNoiDung_TextChanged);
		label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(4, 182);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 181;
		label8.Text = "Tùy chọn:";
		A5265F96.AutoSize = true;
		A5265F96.Location = new System.Drawing.Point(3, 4);
		A5265F96.Name = "lblNoiDung";
		A5265F96.Size = new System.Drawing.Size(83, 16);
		A5265F96.TabIndex = 179;
		A5265F96.Text = "Nội dung (0):";
		lblCaiDatTuongTacBaiViet.AutoSize = true;
		lblCaiDatTuongTacBaiViet.Cursor = System.Windows.Forms.Cursors.Hand;
		lblCaiDatTuongTacBaiViet.Location = new System.Drawing.Point(249, 385);
		lblCaiDatTuongTacBaiViet.Name = "lblCaiDatTuongTacBaiViet";
		lblCaiDatTuongTacBaiViet.Size = new System.Drawing.Size(47, 16);
		lblCaiDatTuongTacBaiViet.TabIndex = 183;
		lblCaiDatTuongTacBaiViet.TabStop = true;
		lblCaiDatTuongTacBaiViet.Text = "Cài đặt";
		lblCaiDatTuongTacBaiViet.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblCaiDatTuongTacBaiViet_LinkClicked);
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(11, 126);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(72, 16);
		label3.TabIndex = 66;
		label3.Text = "Kiểu share:";
		cbbKieuShare.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbKieuShare.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbKieuShare.FormattingEnabled = true;
		cbbKieuShare.Location = new System.Drawing.Point(89, 123);
		cbbKieuShare.Name = "cbbKieuShare";
		cbbKieuShare.Size = new System.Drawing.Size(256, 24);
		cbbKieuShare.TabIndex = 106;
		cbbKieuShare.SelectedIndexChanged += new System.EventHandler(F28AB808);
		BB379D1E.Controls.Add(plDangBaiLenPage);
		BB379D1E.Controls.Add(FB98E394);
		BB379D1E.Controls.Add(CDA98083);
		BB379D1E.Controls.Add(C0A77728);
		BB379D1E.Controls.Add(D4B42A07);
		BB379D1E.Location = new System.Drawing.Point(393, 105);
		BB379D1E.Name = "groupBox2";
		BB379D1E.Size = new System.Drawing.Size(311, 410);
		BB379D1E.TabIndex = 62;
		BB379D1E.TabStop = false;
		BB379D1E.Text = "Tùy chọn";
		plDangBaiLenPage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDangBaiLenPage.Controls.Add(label21);
		plDangBaiLenPage.Controls.Add(B00F1F08);
		plDangBaiLenPage.Controls.Add(label23);
		plDangBaiLenPage.Controls.Add(nudCountPageFrom);
		plDangBaiLenPage.Location = new System.Drawing.Point(33, 447);
		plDangBaiLenPage.Name = "plDangBaiLenPage";
		plDangBaiLenPage.Size = new System.Drawing.Size(270, 27);
		plDangBaiLenPage.TabIndex = 1;
		label21.AutoSize = true;
		label21.Location = new System.Drawing.Point(3, 3);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(95, 16);
		label21.TabIndex = 49;
		label21.Text = "Số lượng page:";
		B00F1F08.Location = new System.Drawing.Point(187, 1);
		B00F1F08.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B00F1F08.Name = "nudCountPageTo";
		B00F1F08.Size = new System.Drawing.Size(56, 23);
		B00F1F08.TabIndex = 48;
		label23.AutoSize = true;
		label23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label23.Location = new System.Drawing.Point(166, 3);
		label23.Name = "label23";
		label23.Size = new System.Drawing.Size(18, 16);
		label23.TabIndex = 51;
		label23.Text = ">";
		nudCountPageFrom.Location = new System.Drawing.Point(108, 1);
		nudCountPageFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountPageFrom.Name = "nudCountPageFrom";
		nudCountPageFrom.Size = new System.Drawing.Size(56, 23);
		nudCountPageFrom.TabIndex = 47;
		FB98E394.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FB98E394.Controls.Add(ckbKhongShareTrung);
		FB98E394.Controls.Add(ckbUuTienNhomNhieuThanhVien);
		FB98E394.Controls.Add(F7267214);
		FB98E394.Controls.Add(DD240A19);
		FB98E394.Controls.Add(panel3);
		FB98E394.Controls.Add(label11);
		FB98E394.Controls.Add(CF19179A);
		FB98E394.Controls.Add(C524A3A2);
		FB98E394.Controls.Add(FE25DF84);
		FB98E394.Controls.Add(ABB3C9BB);
		FB98E394.Controls.Add(label26);
		FB98E394.Location = new System.Drawing.Point(33, 70);
		FB98E394.Name = "plDangBaiLenNhom";
		FB98E394.Size = new System.Drawing.Size(270, 334);
		FB98E394.TabIndex = 1;
		ckbKhongShareTrung.AutoSize = true;
		ckbKhongShareTrung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhongShareTrung.Location = new System.Drawing.Point(6, 281);
		ckbKhongShareTrung.Name = "ckbKhongShareTrung";
		ckbKhongShareTrung.Size = new System.Drawing.Size(167, 20);
		ckbKhongShareTrung.TabIndex = 2;
		ckbKhongShareTrung.Text = "Không share trùng nhóm";
		ckbKhongShareTrung.UseVisualStyleBackColor = true;
		ckbUuTienNhomNhieuThanhVien.AutoSize = true;
		ckbUuTienNhomNhieuThanhVien.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienNhomNhieuThanhVien.Location = new System.Drawing.Point(6, 255);
		ckbUuTienNhomNhieuThanhVien.Name = "ckbUuTienNhomNhieuThanhVien";
		ckbUuTienNhomNhieuThanhVien.Size = new System.Drawing.Size(254, 20);
		ckbUuTienNhomNhieuThanhVien.TabIndex = 1;
		ckbUuTienNhomNhieuThanhVien.Text = "Ưu tiên share nhóm có nhiều thành viên";
		ckbUuTienNhomNhieuThanhVien.UseVisualStyleBackColor = true;
		F7267214.AutoSize = true;
		F7267214.Cursor = System.Windows.Forms.Cursors.Hand;
		F7267214.Location = new System.Drawing.Point(213, 308);
		F7267214.Name = "lblTuongTacNhom";
		F7267214.Size = new System.Drawing.Size(47, 16);
		F7267214.TabIndex = 183;
		F7267214.TabStop = true;
		F7267214.Text = "Cài đặt";
		F7267214.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(F7267214_LinkClicked);
		DD240A19.AutoSize = true;
		DD240A19.Cursor = System.Windows.Forms.Cursors.Hand;
		DD240A19.Location = new System.Drawing.Point(6, 229);
		DD240A19.Name = "ckbOnlyShareNhomKhongKiemDuyet";
		DD240A19.Size = new System.Drawing.Size(220, 20);
		DD240A19.TabIndex = 0;
		DD240A19.Text = "Chỉ share nhóm không kiểm duyệt";
		DD240A19.UseVisualStyleBackColor = true;
		panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel3.Controls.Add(plTuNhap);
		panel3.Controls.Add(rbTuNhap);
		panel3.Controls.Add(rbRandom);
		panel3.Location = new System.Drawing.Point(6, 52);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(257, 171);
		panel3.TabIndex = 67;
		plTuNhap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plTuNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuNhap.Controls.Add(txtNhomTuNhap);
		plTuNhap.Controls.Add(AF807E1E);
		plTuNhap.Location = new System.Drawing.Point(22, 49);
		plTuNhap.Name = "plTuNhap";
		plTuNhap.Size = new System.Drawing.Size(230, 117);
		plTuNhap.TabIndex = 193;
		txtNhomTuNhap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNhomTuNhap.Location = new System.Drawing.Point(3, 3);
		txtNhomTuNhap.Name = "txtNhomTuNhap";
		txtNhomTuNhap.Size = new System.Drawing.Size(222, 88);
		txtNhomTuNhap.TabIndex = 34;
		txtNhomTuNhap.Text = "";
		txtNhomTuNhap.WordWrap = false;
		txtNhomTuNhap.TextChanged += new System.EventHandler(txtNhomTuNhap_TextChanged);
		AF807E1E.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		AF807E1E.AutoSize = true;
		AF807E1E.Cursor = System.Windows.Forms.Cursors.Hand;
		AF807E1E.Location = new System.Drawing.Point(3, 92);
		AF807E1E.Name = "ckbChiShareNhomDaThamGia";
		AF807E1E.Size = new System.Drawing.Size(190, 20);
		AF807E1E.TabIndex = 33;
		AF807E1E.Text = "Chỉ Share nhóm đã tham gia";
		AF807E1E.UseVisualStyleBackColor = true;
		AF807E1E.CheckedChanged += new System.EventHandler(CF92A791);
		rbTuNhap.AutoSize = true;
		rbTuNhap.Cursor = System.Windows.Forms.Cursors.Hand;
		rbTuNhap.Location = new System.Drawing.Point(3, 27);
		rbTuNhap.Name = "rbTuNhap";
		rbTuNhap.Size = new System.Drawing.Size(197, 20);
		rbTuNhap.TabIndex = 1;
		rbTuNhap.Text = "Nhóm do người dùng nhập (0)";
		rbTuNhap.UseVisualStyleBackColor = true;
		rbTuNhap.CheckedChanged += new System.EventHandler(DD995E2D);
		rbRandom.AutoSize = true;
		rbRandom.Checked = true;
		rbRandom.Cursor = System.Windows.Forms.Cursors.Hand;
		rbRandom.Location = new System.Drawing.Point(3, 3);
		rbRandom.Name = "rbRandom";
		rbRandom.Size = new System.Drawing.Size(197, 20);
		rbRandom.TabIndex = 0;
		rbRandom.TabStop = true;
		rbRandom.Text = "Ngẫu nhiên nhóm đã tham gia";
		rbRandom.UseVisualStyleBackColor = true;
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(3, 31);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(100, 16);
		label11.TabIndex = 66;
		label11.Text = "Tùy chọn nhóm:";
		CF19179A.Location = new System.Drawing.Point(187, 4);
		CF19179A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CF19179A.Name = "nudCountGroupTo";
		CF19179A.Size = new System.Drawing.Size(56, 23);
		CF19179A.TabIndex = 53;
		C524A3A2.AutoSize = true;
		C524A3A2.Cursor = System.Windows.Forms.Cursors.Hand;
		C524A3A2.Location = new System.Drawing.Point(6, 307);
		C524A3A2.Name = "ckbTuongTacNhom";
		C524A3A2.Size = new System.Drawing.Size(210, 20);
		C524A3A2.TabIndex = 57;
		C524A3A2.Text = "Tương tác nhóm trước khi share";
		C524A3A2.UseVisualStyleBackColor = true;
		C524A3A2.CheckedChanged += new System.EventHandler(C524A3A2_CheckedChanged);
		FE25DF84.Location = new System.Drawing.Point(108, 4);
		FE25DF84.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		FE25DF84.Name = "nudCountGroupFrom";
		FE25DF84.Size = new System.Drawing.Size(56, 23);
		FE25DF84.TabIndex = 52;
		ABB3C9BB.AutoSize = true;
		ABB3C9BB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		ABB3C9BB.Location = new System.Drawing.Point(166, 6);
		ABB3C9BB.Name = "label24";
		ABB3C9BB.Size = new System.Drawing.Size(18, 16);
		ABB3C9BB.TabIndex = 56;
		ABB3C9BB.Text = ">";
		label26.AutoSize = true;
		label26.Location = new System.Drawing.Point(3, 6);
		label26.Name = "label26";
		label26.Size = new System.Drawing.Size(99, 16);
		label26.TabIndex = 54;
		label26.Text = "Số lượng nhóm:";
		CDA98083.AutoSize = true;
		CDA98083.Cursor = System.Windows.Forms.Cursors.Hand;
		CDA98083.Location = new System.Drawing.Point(10, 425);
		CDA98083.Name = "ckbShareBaiLenPage";
		CDA98083.Size = new System.Drawing.Size(134, 20);
		CDA98083.TabIndex = 0;
		CDA98083.Text = "Share bài lên page";
		CDA98083.UseVisualStyleBackColor = true;
		CDA98083.CheckedChanged += new System.EventHandler(DC3A19B4);
		C0A77728.AutoSize = true;
		C0A77728.Cursor = System.Windows.Forms.Cursors.Hand;
		C0A77728.Location = new System.Drawing.Point(10, 46);
		C0A77728.Name = "ckbShareBaiLenNhom";
		C0A77728.Size = new System.Drawing.Size(138, 20);
		C0A77728.TabIndex = 0;
		C0A77728.Text = "Share bài lên nhóm";
		C0A77728.UseVisualStyleBackColor = true;
		C0A77728.CheckedChanged += new System.EventHandler(BE160397);
		D4B42A07.AutoSize = true;
		D4B42A07.Cursor = System.Windows.Forms.Cursors.Hand;
		D4B42A07.Location = new System.Drawing.Point(10, 20);
		D4B42A07.Name = "ckbShareBaiLenTuong";
		D4B42A07.Size = new System.Drawing.Size(139, 20);
		D4B42A07.TabIndex = 0;
		D4B42A07.Text = "Share bài lên tường";
		D4B42A07.UseVisualStyleBackColor = true;
		B31EF4A1.Location = new System.Drawing.Point(220, 76);
		B31EF4A1.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B31EF4A1.Name = "nudDelayTo";
		B31EF4A1.Size = new System.Drawing.Size(56, 23);
		B31EF4A1.TabIndex = 58;
		DE06120A.Location = new System.Drawing.Point(134, 76);
		DE06120A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DE06120A.Name = "nudDelayFrom";
		DE06120A.Size = new System.Drawing.Size(56, 23);
		DE06120A.TabIndex = 57;
		label20.AutoSize = true;
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(196, 78);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(18, 16);
		label20.TabIndex = 61;
		label20.Text = ">";
		D81F0A99.AutoSize = true;
		D81F0A99.Location = new System.Drawing.Point(30, 78);
		D81F0A99.Name = "label15";
		D81F0A99.Size = new System.Drawing.Size(87, 16);
		D81F0A99.TabIndex = 59;
		D81F0A99.Text = "Gia\u0303n ca\u0301ch (s):";
		BF31313F.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BF31313F.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		BF31313F.Cursor = System.Windows.Forms.Cursors.Hand;
		BF31313F.FlatAppearance.BorderSize = 0;
		BF31313F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BF31313F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BF31313F.ForeColor = System.Drawing.Color.White;
		BF31313F.Location = new System.Drawing.Point(295, 523);
		BF31313F.Name = "btnAdd";
		BF31313F.Size = new System.Drawing.Size(92, 29);
		BF31313F.TabIndex = 3;
		BF31313F.Text = "Thêm";
		BF31313F.UseVisualStyleBackColor = false;
		BF31313F.Click += new System.EventHandler(BF31313F_Click);
		F3A644AA.Location = new System.Drawing.Point(134, 47);
		F3A644AA.Name = "txtTenHanhDong";
		F3A644AA.Size = new System.Drawing.Size(142, 23);
		F3A644AA.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(30, 50);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		D1AF5A8C.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D1AF5A8C.BackColor = System.Drawing.Color.Maroon;
		D1AF5A8C.Cursor = System.Windows.Forms.Cursors.Hand;
		D1AF5A8C.FlatAppearance.BorderSize = 0;
		D1AF5A8C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D1AF5A8C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D1AF5A8C.ForeColor = System.Drawing.Color.White;
		D1AF5A8C.Location = new System.Drawing.Point(393, 523);
		D1AF5A8C.Name = "btnCancel";
		D1AF5A8C.Size = new System.Drawing.Size(92, 29);
		D1AF5A8C.TabIndex = 4;
		D1AF5A8C.Text = "Đóng";
		D1AF5A8C.UseVisualStyleBackColor = false;
		D1AF5A8C.Click += new System.EventHandler(D1AF5A8C_Click);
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
		bunifuCards1.Size = new System.Drawing.Size(738, 37);
		bunifuCards1.TabIndex = 28;
		toolTip_0.AutomaticDelay = 100;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(741, 565);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDShareBai";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(E5999908);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)BD02468A).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		plVanBan.ResumeLayout(false);
		plVanBan.PerformLayout();
		BB379D1E.ResumeLayout(false);
		BB379D1E.PerformLayout();
		plDangBaiLenPage.ResumeLayout(false);
		plDangBaiLenPage.PerformLayout();
		((System.ComponentModel.ISupportInitialize)B00F1F08).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).EndInit();
		FB98E394.ResumeLayout(false);
		FB98E394.PerformLayout();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		plTuNhap.ResumeLayout(false);
		plTuNhap.PerformLayout();
		((System.ComponentModel.ISupportInitialize)CF19179A).EndInit();
		((System.ComponentModel.ISupportInitialize)FE25DF84).EndInit();
		((System.ComponentModel.ISupportInitialize)B31EF4A1).EndInit();
		((System.ComponentModel.ISupportInitialize)DE06120A).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
