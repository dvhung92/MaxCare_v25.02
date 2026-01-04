using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDangStatus : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl FA19B9B9;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox B7171CAE;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button C09BB313;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ckbAnh;

	internal CheckBox ckbVanBan;

	internal Panel plVanBan;

	internal Label A58243A7;

	internal Panel plAnh;

	internal TextBox txtPathAnh;

	internal RichTextBox txtNoiDung;

	internal CheckBox C32D1F14;

	internal Panel plTag;

	internal RichTextBox C683D518;

	internal Label label10;

	internal Label lblUidTag;

	internal CheckBox ckbTag;

	internal NumericUpDown A3B65C91;

	internal NumericUpDown nudUidFrom;

	internal Label CB10D8B7;

	internal RadioButton D799AC02;

	internal RadioButton rbUidBanBe;

	internal Label label12;

	internal Panel plUidTuNhap;

	internal Label label20;

	internal NumericUpDown A83C242E;

	internal NumericUpDown nudKhoangCachFrom;

	internal Label label17;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal NumericUpDown nudSoLuongAnhTo;

	internal NumericUpDown nudSoLuongAnhFrom;

	internal Label label2;

	internal Label C51AFB92;

	internal Label label15;

	internal Label label4;

	internal Label BB2C5515;

	internal ComboBox C9ADBEBF;

	internal Button btnHuongDanNhapNoiDung;

	internal Label label11;

	public fHDDangStatus(string E9AA2C07, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = E9AA2C07;
		string_2 = string_3;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDDangStatus").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"CauHinh\", \"MoTa\") VALUES ('HDDangStatus', '{  \"ckbVanBan\": \"False\",\"txtNoiDung\": \"\",   \"ckbAnh\": \"False\",\"txtPathAnh\":\"\",\"nudSoLuongAnh\": \"1\",  \"ckbVideo\": \"False\",\"txtPathVideo\":\"\",\"nudSoLuongVideo\": \"1\"}', 'Đăng status');");
		}
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDDangStatus");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			B7171CAE.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			B7171CAE.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void E216F284(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudKhoangCachFrom.Value = gclass8_0.method_4("nudKhoangCachFrom", 5);
			A83C242E.Value = gclass8_0.method_4("nudKhoangCachTo", 10);
			ckbVanBan.Checked = gclass8_0.method_5("ckbVanBan");
			C32D1F14.Checked = gclass8_0.method_5("ckbUseBackground");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			ckbAnh.Checked = gclass8_0.method_5("ckbAnh");
			nudSoLuongAnhFrom.Value = gclass8_0.method_4("nudSoLuongAnhFrom", 1);
			nudSoLuongAnhTo.Value = gclass8_0.method_4("nudSoLuongAnhTo", 1);
			txtPathAnh.Text = gclass8_0.method_1("txtPathAnh");
			C9ADBEBF.SelectedIndex = gclass8_0.method_4("typeNganCach");
			if (gclass8_0.method_4("typeUidTag") == 0)
			{
				rbUidBanBe.Checked = true;
			}
			else
			{
				D799AC02.Checked = true;
			}
			ckbTag.Checked = gclass8_0.method_5("ckbTag");
			C683D518.Text = gclass8_0.method_1("txtUidTag");
			nudUidFrom.Value = gclass8_0.method_4("nudUidFrom", 1);
			A3B65C91.Value = gclass8_0.method_4("nudUidTo", 1);
		}
		catch (Exception)
		{
		}
		method_1();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(C9ADBEBF, list_);
	}

	private void F436F004(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = B7171CAE.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (ckbAnh.Checked && !Directory.Exists(txtPathAnh.Text.Trim()))
		{
			GClass24.A83252B5("Đường dẫn ảnh không tồn tại!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudKhoangCachFrom", nudKhoangCachFrom.Value);
		gClass.method_6("nudKhoangCachTo", A83C242E.Value);
		gClass.method_6("ckbVanBan", ckbVanBan.Checked);
		gClass.method_6("ckbUseBackground", C32D1F14.Checked);
		gClass.method_6("ckbAnh", ckbAnh.Checked);
		gClass.method_6("nudSoLuongAnhFrom", nudSoLuongAnhFrom.Value);
		gClass.method_6("nudSoLuongAnhTo", nudSoLuongAnhTo.Value);
		gClass.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gClass.method_6("txtPathAnh", txtPathAnh.Text.Trim());
		gClass.method_6("typeNganCach", C9ADBEBF.SelectedIndex);
		if (rbUidBanBe.Checked)
		{
			gClass.method_6("typeUidTag", 0);
		}
		else if (D799AC02.Checked)
		{
			gClass.method_6("typeUidTag", 1);
		}
		gClass.method_6("ckbTag", ckbTag.Checked);
		gClass.method_6("txtUidTag", C683D518.Text.Trim());
		gClass.method_6("nudUidFrom", nudUidFrom.Value);
		gClass.method_6("nudUidTo", A3B65C91.Value);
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

	private void btnCancel_Click(object sender, EventArgs e)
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

	private void method_1()
	{
		ckbVanBan_CheckedChanged(null, null);
		ckbAnh_CheckedChanged(null, null);
		method_2(null, null);
		ckbTag_CheckedChanged(null, null);
		BE29E590(null, null);
	}

	private void ckbVanBan_CheckedChanged(object sender, EventArgs e)
	{
		plVanBan.Enabled = ckbVanBan.Checked;
		if (!ckbVanBan.Checked)
		{
			C32D1F14.Checked = false;
		}
	}

	private void ckbAnh_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = ckbAnh.Checked;
		if (ckbAnh.Checked)
		{
			C32D1F14.Checked = false;
		}
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void txtNoiDung_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, A58243A7, C9ADBEBF.SelectedIndex);
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void A7B01298(object sender, EventArgs e)
	{
	}

	private void ckbTag_CheckedChanged(object sender, EventArgs e)
	{
		plTag.Enabled = ckbTag.Checked;
	}

	private void EA909E3D(object sender, EventArgs e)
	{
		GClass6.D39C10A0(C683D518, lblUidTag);
	}

	private void lblUidTag_Click(object sender, EventArgs e)
	{
	}

	private void C20FB337(object sender, EventArgs e)
	{
	}

	private void BE29E590(object sender, EventArgs e)
	{
		plUidTuNhap.Enabled = D799AC02.Checked;
	}

	private void FB8FC495(object sender, EventArgs e)
	{
	}

	private void E4BF8F1B(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, A58243A7, C9ADBEBF.SelectedIndex);
	}

	private void btnHuongDanNhapNoiDung_Click(object sender, EventArgs e)
	{
		if (C9ADBEBF.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtNoiDung.Focus();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDangStatus));
		FA19B9B9 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		C09BB313 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		C51AFB92 = new System.Windows.Forms.Label();
		label15 = new System.Windows.Forms.Label();
		label20 = new System.Windows.Forms.Label();
		A83C242E = new System.Windows.Forms.NumericUpDown();
		nudKhoangCachFrom = new System.Windows.Forms.NumericUpDown();
		label17 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		plTag = new System.Windows.Forms.Panel();
		plUidTuNhap = new System.Windows.Forms.Panel();
		lblUidTag = new System.Windows.Forms.Label();
		C683D518 = new System.Windows.Forms.RichTextBox();
		D799AC02 = new System.Windows.Forms.RadioButton();
		rbUidBanBe = new System.Windows.Forms.RadioButton();
		A3B65C91 = new System.Windows.Forms.NumericUpDown();
		nudUidFrom = new System.Windows.Forms.NumericUpDown();
		label12 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		CB10D8B7 = new System.Windows.Forms.Label();
		plVanBan = new System.Windows.Forms.Panel();
		C9ADBEBF = new System.Windows.Forms.ComboBox();
		btnHuongDanNhapNoiDung = new System.Windows.Forms.Button();
		label11 = new System.Windows.Forms.Label();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		A58243A7 = new System.Windows.Forms.Label();
		btnAdd = new System.Windows.Forms.Button();
		plAnh = new System.Windows.Forms.Panel();
		label4 = new System.Windows.Forms.Label();
		BB2C5515 = new System.Windows.Forms.Label();
		nudSoLuongAnhTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongAnhFrom = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		txtPathAnh = new System.Windows.Forms.TextBox();
		ckbTag = new System.Windows.Forms.CheckBox();
		C32D1F14 = new System.Windows.Forms.CheckBox();
		ckbAnh = new System.Windows.Forms.CheckBox();
		ckbVanBan = new System.Windows.Forms.CheckBox();
		B7171CAE = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A83C242E).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		plTag.SuspendLayout();
		plUidTuNhap.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A3B65C91).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudUidFrom).BeginInit();
		plVanBan.SuspendLayout();
		plAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		FA19B9B9.Fixed = true;
		FA19B9B9.Horizontal = true;
		FA19B9B9.TargetControl = bunifuCustomLabel1;
		FA19B9B9.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(654, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Đăng status";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(C09BB313);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(654, 31);
		pnlHeader.TabIndex = 9;
		C09BB313.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C09BB313.Cursor = System.Windows.Forms.Cursors.Hand;
		C09BB313.FlatAppearance.BorderSize = 0;
		C09BB313.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C09BB313.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C09BB313.ForeColor = System.Drawing.Color.White;
		C09BB313.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		C09BB313.Location = new System.Drawing.Point(623, 1);
		C09BB313.Name = "button1";
		C09BB313.Size = new System.Drawing.Size(30, 30);
		C09BB313.TabIndex = 0;
		C09BB313.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C09BB313.UseVisualStyleBackColor = true;
		C09BB313.Click += new System.EventHandler(F436F004);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(C51AFB92);
		panel1.Controls.Add(label15);
		panel1.Controls.Add(label20);
		panel1.Controls.Add(A83C242E);
		panel1.Controls.Add(nudKhoangCachFrom);
		panel1.Controls.Add(label17);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(plTag);
		panel1.Controls.Add(plVanBan);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(plAnh);
		panel1.Controls.Add(ckbTag);
		panel1.Controls.Add(C32D1F14);
		panel1.Controls.Add(ckbAnh);
		panel1.Controls.Add(ckbVanBan);
		panel1.Controls.Add(B7171CAE);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(657, 589);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		C51AFB92.AutoSize = true;
		C51AFB92.Location = new System.Drawing.Point(30, 112);
		C51AFB92.Name = "label16";
		C51AFB92.Size = new System.Drawing.Size(87, 16);
		C51AFB92.TabIndex = 45;
		C51AFB92.Text = "Gia\u0303n ca\u0301ch (s):";
		label15.AutoSize = true;
		label15.Location = new System.Drawing.Point(30, 83);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(84, 16);
		label15.TabIndex = 44;
		label15.Text = "Số lượng bài:";
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(205, 109);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(29, 16);
		label20.TabIndex = 42;
		label20.Text = ">";
		label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A83C242E.Location = new System.Drawing.Point(236, 107);
		A83C242E.Name = "nudKhoangCachTo";
		A83C242E.Size = new System.Drawing.Size(51, 23);
		A83C242E.TabIndex = 41;
		nudKhoangCachFrom.Location = new System.Drawing.Point(151, 107);
		nudKhoangCachFrom.Name = "nudKhoangCachFrom";
		nudKhoangCachFrom.Size = new System.Drawing.Size(51, 23);
		nudKhoangCachFrom.TabIndex = 40;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label17.Location = new System.Drawing.Point(205, 83);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(29, 16);
		label17.TabIndex = 38;
		label17.Text = ">";
		label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongTo.Location = new System.Drawing.Point(236, 78);
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(51, 23);
		nudSoLuongTo.TabIndex = 37;
		nudSoLuongFrom.Location = new System.Drawing.Point(151, 78);
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(51, 23);
		nudSoLuongFrom.TabIndex = 36;
		plTag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTag.Controls.Add(plUidTuNhap);
		plTag.Controls.Add(D799AC02);
		plTag.Controls.Add(rbUidBanBe);
		plTag.Controls.Add(A3B65C91);
		plTag.Controls.Add(nudUidFrom);
		plTag.Controls.Add(label12);
		plTag.Controls.Add(label10);
		plTag.Controls.Add(CB10D8B7);
		plTag.Enabled = false;
		plTag.Location = new System.Drawing.Point(370, 269);
		plTag.Name = "plTag";
		plTag.Size = new System.Drawing.Size(251, 255);
		plTag.TabIndex = 33;
		plUidTuNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plUidTuNhap.Controls.Add(lblUidTag);
		plUidTuNhap.Controls.Add(C683D518);
		plUidTuNhap.Location = new System.Drawing.Point(17, 97);
		plUidTuNhap.Name = "plUidTuNhap";
		plUidTuNhap.Size = new System.Drawing.Size(227, 151);
		plUidTuNhap.TabIndex = 34;
		lblUidTag.AutoSize = true;
		lblUidTag.Location = new System.Drawing.Point(3, 3);
		lblUidTag.Name = "lblUidTag";
		lblUidTag.Size = new System.Drawing.Size(114, 16);
		lblUidTag.TabIndex = 0;
		lblUidTag.Text = "Danh sa\u0301ch Uid (0):";
		lblUidTag.Click += new System.EventHandler(lblUidTag_Click);
		C683D518.Location = new System.Drawing.Point(7, 22);
		C683D518.Name = "txtUidTag";
		C683D518.Size = new System.Drawing.Size(215, 124);
		C683D518.TabIndex = 34;
		C683D518.Text = "";
		C683D518.WordWrap = false;
		C683D518.TextChanged += new System.EventHandler(EA909E3D);
		D799AC02.AutoSize = true;
		D799AC02.Cursor = System.Windows.Forms.Cursors.Hand;
		D799AC02.Location = new System.Drawing.Point(17, 73);
		D799AC02.Name = "rbUidTuNhap";
		D799AC02.Size = new System.Drawing.Size(186, 20);
		D799AC02.TabIndex = 42;
		D799AC02.Text = "Theo danh sách Uid tự nhập";
		D799AC02.UseVisualStyleBackColor = true;
		D799AC02.CheckedChanged += new System.EventHandler(BE29E590);
		rbUidBanBe.AutoSize = true;
		rbUidBanBe.Checked = true;
		rbUidBanBe.Cursor = System.Windows.Forms.Cursors.Hand;
		rbUidBanBe.Location = new System.Drawing.Point(17, 50);
		rbUidBanBe.Name = "rbUidBanBe";
		rbUidBanBe.Size = new System.Drawing.Size(194, 20);
		rbUidBanBe.TabIndex = 42;
		rbUidBanBe.TabStop = true;
		rbUidBanBe.Text = "Ngẫu nhiên danh sách bạn bè";
		rbUidBanBe.UseVisualStyleBackColor = true;
		A3B65C91.Location = new System.Drawing.Point(208, 4);
		A3B65C91.Maximum = new decimal(new int[4] { 50, 0, 0, 0 });
		A3B65C91.Name = "nudUidTo";
		A3B65C91.Size = new System.Drawing.Size(36, 23);
		A3B65C91.TabIndex = 39;
		A3B65C91.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudUidFrom.Location = new System.Drawing.Point(137, 4);
		nudUidFrom.Maximum = new decimal(new int[4] { 50, 0, 0, 0 });
		nudUidFrom.Name = "nudUidFrom";
		nudUidFrom.Size = new System.Drawing.Size(36, 23);
		nudUidFrom.TabIndex = 38;
		nudUidFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(3, 31);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(126, 16);
		label12.TabIndex = 0;
		label12.Text = "Tùy chọn Uid để tag:";
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(3, 6);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(117, 16);
		label10.TabIndex = 0;
		label10.Text = "Số Uid cần tag/bài:";
		CB10D8B7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CB10D8B7.Location = new System.Drawing.Point(176, 6);
		CB10D8B7.Name = "label13";
		CB10D8B7.Size = new System.Drawing.Size(29, 16);
		CB10D8B7.TabIndex = 41;
		CB10D8B7.Text = ">";
		CB10D8B7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		plVanBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plVanBan.Controls.Add(C9ADBEBF);
		plVanBan.Controls.Add(btnHuongDanNhapNoiDung);
		plVanBan.Controls.Add(label11);
		plVanBan.Controls.Add(txtNoiDung);
		plVanBan.Controls.Add(A58243A7);
		plVanBan.Location = new System.Drawing.Point(47, 159);
		plVanBan.Name = "plVanBan";
		plVanBan.Size = new System.Drawing.Size(278, 365);
		plVanBan.TabIndex = 33;
		C9ADBEBF.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C9ADBEBF.Cursor = System.Windows.Forms.Cursors.Hand;
		C9ADBEBF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C9ADBEBF.FormattingEnabled = true;
		C9ADBEBF.Location = new System.Drawing.Point(66, 333);
		C9ADBEBF.Name = "cbbTuyChonNoiDung";
		C9ADBEBF.Size = new System.Drawing.Size(172, 24);
		C9ADBEBF.TabIndex = 200;
		C9ADBEBF.SelectedIndexChanged += new System.EventHandler(E4BF8F1B);
		btnHuongDanNhapNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnHuongDanNhapNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuongDanNhapNoiDung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuongDanNhapNoiDung.Location = new System.Drawing.Point(244, 332);
		btnHuongDanNhapNoiDung.Name = "btnHuongDanNhapNoiDung";
		btnHuongDanNhapNoiDung.Size = new System.Drawing.Size(26, 26);
		btnHuongDanNhapNoiDung.TabIndex = 199;
		btnHuongDanNhapNoiDung.Text = "?";
		btnHuongDanNhapNoiDung.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Click += new System.EventHandler(btnHuongDanNhapNoiDung_Click);
		label11.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(0, 336);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(64, 16);
		label11.TabIndex = 198;
		label11.Text = "Tùy chọn:";
		txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNoiDung.Location = new System.Drawing.Point(7, 24);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(263, 304);
		txtNoiDung.TabIndex = 34;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(txtNoiDung_TextChanged);
		A58243A7.AutoSize = true;
		A58243A7.Location = new System.Drawing.Point(3, 4);
		A58243A7.Name = "lblNoiDung";
		A58243A7.Size = new System.Drawing.Size(145, 16);
		A58243A7.TabIndex = 0;
		A58243A7.Text = "Danh sa\u0301ch nô\u0323i dung (0):";
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(245, 542);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(label4);
		plAnh.Controls.Add(BB2C5515);
		plAnh.Controls.Add(nudSoLuongAnhTo);
		plAnh.Controls.Add(nudSoLuongAnhFrom);
		plAnh.Controls.Add(label2);
		plAnh.Controls.Add(txtPathAnh);
		plAnh.Location = new System.Drawing.Point(370, 181);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(251, 60);
		plAnh.TabIndex = 33;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 6);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(73, 16);
		label4.TabIndex = 46;
		label4.Text = "Folder ảnh:";
		BB2C5515.AutoSize = true;
		BB2C5515.Location = new System.Drawing.Point(3, 32);
		BB2C5515.Name = "label5";
		BB2C5515.Size = new System.Drawing.Size(74, 16);
		BB2C5515.TabIndex = 47;
		BB2C5515.Text = "Sô\u0301 a\u0309nh/bài:";
		nudSoLuongAnhTo.Location = new System.Drawing.Point(171, 30);
		nudSoLuongAnhTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhTo.Name = "nudSoLuongAnhTo";
		nudSoLuongAnhTo.Size = new System.Drawing.Size(45, 23);
		nudSoLuongAnhTo.TabIndex = 7;
		nudSoLuongAnhFrom.Location = new System.Drawing.Point(82, 30);
		nudSoLuongAnhFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhFrom.Name = "nudSoLuongAnhFrom";
		nudSoLuongAnhFrom.Size = new System.Drawing.Size(45, 23);
		nudSoLuongAnhFrom.TabIndex = 8;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(134, 32);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(29, 16);
		label2.TabIndex = 4;
		label2.Text = ">";
		label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		txtPathAnh.Location = new System.Drawing.Point(82, 3);
		txtPathAnh.Name = "txtPathAnh";
		txtPathAnh.Size = new System.Drawing.Size(162, 23);
		txtPathAnh.TabIndex = 1;
		txtPathAnh.TextChanged += new System.EventHandler(FB8FC495);
		ckbTag.AutoSize = true;
		ckbTag.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTag.Location = new System.Drawing.Point(356, 245);
		ckbTag.Name = "ckbTag";
		ckbTag.Size = new System.Drawing.Size(139, 20);
		ckbTag.TabIndex = 32;
		ckbTag.Text = "Tag Uid vào bài viết";
		ckbTag.UseVisualStyleBackColor = true;
		ckbTag.CheckedChanged += new System.EventHandler(ckbTag_CheckedChanged);
		C32D1F14.AutoSize = true;
		C32D1F14.Cursor = System.Windows.Forms.Cursors.Hand;
		C32D1F14.Location = new System.Drawing.Point(356, 135);
		C32D1F14.Name = "ckbUseBackground";
		C32D1F14.Size = new System.Drawing.Size(144, 20);
		C32D1F14.TabIndex = 32;
		C32D1F14.Text = "Sử dụng Background";
		C32D1F14.UseVisualStyleBackColor = true;
		C32D1F14.CheckedChanged += new System.EventHandler(A7B01298);
		ckbAnh.AutoSize = true;
		ckbAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAnh.Location = new System.Drawing.Point(356, 159);
		ckbAnh.Name = "ckbAnh";
		ckbAnh.Size = new System.Drawing.Size(48, 20);
		ckbAnh.TabIndex = 32;
		ckbAnh.Text = "A\u0309nh";
		ckbAnh.UseVisualStyleBackColor = true;
		ckbAnh.CheckedChanged += new System.EventHandler(ckbAnh_CheckedChanged);
		ckbVanBan.AutoSize = true;
		ckbVanBan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbVanBan.Location = new System.Drawing.Point(33, 135);
		ckbVanBan.Name = "ckbVanBan";
		ckbVanBan.Size = new System.Drawing.Size(73, 20);
		ckbVanBan.TabIndex = 32;
		ckbVanBan.Text = "Văn ba\u0309n";
		ckbVanBan.UseVisualStyleBackColor = true;
		ckbVanBan.CheckedChanged += new System.EventHandler(ckbVanBan_CheckedChanged);
		B7171CAE.Location = new System.Drawing.Point(151, 49);
		B7171CAE.Name = "txtTenHanhDong";
		B7171CAE.Size = new System.Drawing.Size(174, 23);
		B7171CAE.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(30, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(344, 542);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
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
		bunifuCards1.Size = new System.Drawing.Size(654, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(657, 589);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDangStatus";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(E216F284);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A83C242E).EndInit();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		plTag.ResumeLayout(false);
		plTag.PerformLayout();
		plUidTuNhap.ResumeLayout(false);
		plUidTuNhap.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A3B65C91).EndInit();
		((System.ComponentModel.ISupportInitialize)nudUidFrom).EndInit();
		plVanBan.ResumeLayout(false);
		plVanBan.PerformLayout();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
