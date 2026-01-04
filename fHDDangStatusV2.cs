using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDangStatusV2 : Form
{
	internal GClass8 gclass8_0;

	internal string F90682AE;

	internal string A8B07F3A;

	internal string DE9191A7;

	internal int int_0;

	internal static bool CA0F5832;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl CE1A7215;

	internal BunifuDragControl CD09F422;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label C7BACB37;

	internal Button btnCancel;

	internal Button C52676B9;

	internal BunifuCards EB9DE21F;

	internal Panel pnlHeader;

	internal Button A30F84B2;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ckbAnh;

	internal CheckBox C207F18E;

	internal Panel plVanBan;

	internal Label lblNoiDung;

	internal Panel plAnh;

	internal TextBox EC9C9BA5;

	internal RichTextBox txtNoiDung;

	internal Panel plTag;

	internal Label label10;

	internal CheckBox ckbTag;

	internal NumericUpDown nudUidTo;

	internal NumericUpDown nudUidFrom;

	internal Label label20;

	internal NumericUpDown nudKhoangCachTo;

	internal NumericUpDown nudKhoangCachFrom;

	internal Label label17;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal Label label16;

	internal Label B431C421;

	internal NumericUpDown nudSoLuongAnhTo;

	internal NumericUpDown nudSoLuongAnhFrom;

	internal Label label2;

	internal CheckBox ckbOnlyTagVNName;

	internal CheckBox ckbDangAnhTheoThuTu;

	internal Label label4;

	internal Label label6;

	internal NumericUpDown nudDelayTagTo;

	internal NumericUpDown nudDelayTagFrom;

	internal Label D994EB2C;

	internal Label label7;

	internal Label label11;

	internal CheckBox ckbClickPrivacy;

	internal ComboBox C82BC326;

	internal Button E1A2122B;

	internal Label label3;

	public fHDDangStatusV2(string string_0, int int_1 = 0, string string_1 = "")
	{
		InitializeComponent();
		CA0F5832 = false;
		F90682AE = string_0;
		DE9191A7 = string_1;
		int_0 = int_1;
		string text = "HDDangStatusV2";
		string text2 = "Đăng status v2";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			A8B07F3A = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_1);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			C52676B9.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void FB86E584(object sender, EventArgs e)
	{
		F63ED39C();
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudKhoangCachFrom.Value = gclass8_0.method_4("nudKhoangCachFrom", 5);
			nudKhoangCachTo.Value = gclass8_0.method_4("nudKhoangCachTo", 10);
			C207F18E.Checked = gclass8_0.method_5("ckbVanBan");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			ckbAnh.Checked = gclass8_0.method_5("ckbAnh");
			ckbDangAnhTheoThuTu.Checked = gclass8_0.method_5("ckbDangAnhTheoThuTu");
			nudSoLuongAnhFrom.Value = gclass8_0.method_4("nudSoLuongAnhFrom", 1);
			nudSoLuongAnhTo.Value = gclass8_0.method_4("nudSoLuongAnhTo", 1);
			EC9C9BA5.Text = gclass8_0.method_1("txtPathAnh");
			C82BC326.SelectedIndex = gclass8_0.method_4("typeNganCach");
			ckbTag.Checked = gclass8_0.method_5("ckbTag");
			nudUidFrom.Value = gclass8_0.method_4("nudUidFrom", 1);
			nudUidTo.Value = gclass8_0.method_4("nudUidTo", 1);
			ckbOnlyTagVNName.Checked = gclass8_0.method_5("ckbOnlyTagVNName");
			nudDelayTagFrom.Value = gclass8_0.method_4("nudDelayTagFrom");
			nudDelayTagTo.Value = gclass8_0.method_4("nudDelayTagTo");
			ckbClickPrivacy.Checked = gclass8_0.method_5("ckbClickPrivacy", E09B8081: true);
		}
		catch (Exception)
		{
		}
		D28DCA0F();
	}

	private void F63ED39C()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(C82BC326, list_);
	}

	private void A30F84B2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void C52676B9_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (ckbAnh.Checked && !Directory.Exists(EC9C9BA5.Text.Trim()))
		{
			GClass24.A83252B5("Đường dẫn ảnh không tồn tại!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudKhoangCachFrom", nudKhoangCachFrom.Value);
		gClass.method_6("nudKhoangCachTo", nudKhoangCachTo.Value);
		gClass.method_6("ckbVanBan", C207F18E.Checked);
		gClass.method_6("ckbAnh", ckbAnh.Checked);
		gClass.method_6("ckbDangAnhTheoThuTu", ckbDangAnhTheoThuTu.Checked);
		gClass.method_6("nudSoLuongAnhFrom", nudSoLuongAnhFrom.Value);
		gClass.method_6("nudSoLuongAnhTo", nudSoLuongAnhTo.Value);
		gClass.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gClass.method_6("txtPathAnh", EC9C9BA5.Text.Trim());
		gClass.method_6("typeNganCach", C82BC326.SelectedIndex);
		gClass.method_6("ckbTag", ckbTag.Checked);
		gClass.method_6("nudUidFrom", nudUidFrom.Value);
		gClass.method_6("nudUidTo", nudUidTo.Value);
		gClass.method_6("ckbOnlyTagVNName", ckbOnlyTagVNName.Checked);
		gClass.method_6("nudDelayTagFrom", nudDelayTagFrom.Value);
		gClass.method_6("nudDelayTagTo", nudDelayTagTo.Value);
		gClass.method_6("ckbClickPrivacy", ckbClickPrivacy.Checked);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(F90682AE, text, A8B07F3A, text2))
				{
					CA0F5832 = true;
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
			if (Class144.smethod_11(DE9191A7, text, text2))
			{
				CA0F5832 = true;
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

	private void D28DCA0F()
	{
		F817A09E(null, null);
		ckbAnh_CheckedChanged(null, null);
		ckbTag_CheckedChanged(null, null);
		method_0(null, null);
	}

	private void F817A09E(object sender, EventArgs e)
	{
		plVanBan.Enabled = C207F18E.Checked;
	}

	private void ckbAnh_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = ckbAnh.Checked;
	}

	private void C52666B0(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, lblNoiDung, C82BC326.SelectedIndex);
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void ckbTag_CheckedChanged(object sender, EventArgs e)
	{
		plTag.Enabled = ckbTag.Checked;
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void FCAB20AC(object sender, EventArgs e)
	{
	}

	private void C82BC326_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, lblNoiDung, C82BC326.SelectedIndex);
	}

	private void D419360B(object sender, EventArgs e)
	{
		if (C82BC326.SelectedIndex == 0)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDangStatusV2));
		CE1A7215 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		CD09F422 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		A30F84B2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		label20 = new System.Windows.Forms.Label();
		nudKhoangCachTo = new System.Windows.Forms.NumericUpDown();
		nudKhoangCachFrom = new System.Windows.Forms.NumericUpDown();
		label17 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		label16 = new System.Windows.Forms.Label();
		B431C421 = new System.Windows.Forms.Label();
		plTag = new System.Windows.Forms.Panel();
		label6 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		nudDelayTagTo = new System.Windows.Forms.NumericUpDown();
		nudUidTo = new System.Windows.Forms.NumericUpDown();
		nudDelayTagFrom = new System.Windows.Forms.NumericUpDown();
		nudUidFrom = new System.Windows.Forms.NumericUpDown();
		D994EB2C = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		ckbOnlyTagVNName = new System.Windows.Forms.CheckBox();
		plVanBan = new System.Windows.Forms.Panel();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		lblNoiDung = new System.Windows.Forms.Label();
		C52676B9 = new System.Windows.Forms.Button();
		plAnh = new System.Windows.Forms.Panel();
		label7 = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		nudSoLuongAnhTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongAnhFrom = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		EC9C9BA5 = new System.Windows.Forms.TextBox();
		ckbDangAnhTheoThuTu = new System.Windows.Forms.CheckBox();
		ckbTag = new System.Windows.Forms.CheckBox();
		ckbAnh = new System.Windows.Forms.CheckBox();
		C207F18E = new System.Windows.Forms.CheckBox();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		C7BACB37 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		EB9DE21F = new Bunifu.Framework.UI.BunifuCards();
		C82BC326 = new System.Windows.Forms.ComboBox();
		E1A2122B = new System.Windows.Forms.Button();
		label3 = new System.Windows.Forms.Label();
		ckbClickPrivacy = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		plTag.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTagTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudUidTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTagFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudUidFrom).BeginInit();
		plVanBan.SuspendLayout();
		plAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).BeginInit();
		EB9DE21F.SuspendLayout();
		SuspendLayout();
		CE1A7215.Fixed = true;
		CE1A7215.Horizontal = true;
		CE1A7215.TargetControl = bunifuCustomLabel1;
		CE1A7215.Vertical = true;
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
		CD09F422.Fixed = true;
		CD09F422.Horizontal = true;
		CD09F422.TargetControl = pnlHeader;
		CD09F422.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(A30F84B2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(654, 31);
		pnlHeader.TabIndex = 9;
		A30F84B2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		A30F84B2.Cursor = System.Windows.Forms.Cursors.Hand;
		A30F84B2.FlatAppearance.BorderSize = 0;
		A30F84B2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A30F84B2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A30F84B2.ForeColor = System.Drawing.Color.White;
		A30F84B2.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		A30F84B2.Location = new System.Drawing.Point(623, 1);
		A30F84B2.Name = "button1";
		A30F84B2.Size = new System.Drawing.Size(30, 30);
		A30F84B2.TabIndex = 0;
		A30F84B2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		A30F84B2.UseVisualStyleBackColor = true;
		A30F84B2.Click += new System.EventHandler(A30F84B2_Click);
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
		panel1.Controls.Add(ckbClickPrivacy);
		panel1.Controls.Add(label20);
		panel1.Controls.Add(nudKhoangCachTo);
		panel1.Controls.Add(nudKhoangCachFrom);
		panel1.Controls.Add(label17);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(label16);
		panel1.Controls.Add(B431C421);
		panel1.Controls.Add(plTag);
		panel1.Controls.Add(plVanBan);
		panel1.Controls.Add(C52676B9);
		panel1.Controls.Add(plAnh);
		panel1.Controls.Add(ckbTag);
		panel1.Controls.Add(ckbAnh);
		panel1.Controls.Add(C207F18E);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(C7BACB37);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(EB9DE21F);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(657, 411);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(188, 109);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(29, 16);
		label20.TabIndex = 42;
		label20.Text = ">";
		label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudKhoangCachTo.Location = new System.Drawing.Point(219, 107);
		nudKhoangCachTo.Name = "nudKhoangCachTo";
		nudKhoangCachTo.Size = new System.Drawing.Size(51, 23);
		nudKhoangCachTo.TabIndex = 41;
		nudKhoangCachFrom.Location = new System.Drawing.Point(134, 107);
		nudKhoangCachFrom.Name = "nudKhoangCachFrom";
		nudKhoangCachFrom.Size = new System.Drawing.Size(51, 23);
		nudKhoangCachFrom.TabIndex = 40;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label17.Location = new System.Drawing.Point(188, 83);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(29, 16);
		label17.TabIndex = 38;
		label17.Text = ">";
		label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongTo.Location = new System.Drawing.Point(219, 78);
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(51, 23);
		nudSoLuongTo.TabIndex = 37;
		nudSoLuongFrom.Location = new System.Drawing.Point(134, 78);
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(51, 23);
		nudSoLuongFrom.TabIndex = 36;
		label16.AutoSize = true;
		label16.Location = new System.Drawing.Point(30, 109);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(87, 16);
		label16.TabIndex = 35;
		label16.Text = "Gia\u0303n ca\u0301ch (s):";
		B431C421.AutoSize = true;
		B431C421.Location = new System.Drawing.Point(30, 80);
		B431C421.Name = "label15";
		B431C421.Size = new System.Drawing.Size(84, 16);
		B431C421.TabIndex = 34;
		B431C421.Text = "Số lượng bài:";
		plTag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTag.Controls.Add(label6);
		plTag.Controls.Add(label4);
		plTag.Controls.Add(nudDelayTagTo);
		plTag.Controls.Add(nudUidTo);
		plTag.Controls.Add(nudDelayTagFrom);
		plTag.Controls.Add(nudUidFrom);
		plTag.Controls.Add(D994EB2C);
		plTag.Controls.Add(label10);
		plTag.Controls.Add(ckbOnlyTagVNName);
		plTag.Enabled = false;
		plTag.Location = new System.Drawing.Point(368, 264);
		plTag.Name = "plTag";
		plTag.Size = new System.Drawing.Size(256, 82);
		plTag.TabIndex = 33;
		label6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label6.Location = new System.Drawing.Point(169, 55);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(29, 16);
		label6.TabIndex = 33;
		label6.Text = ">";
		label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label4.Location = new System.Drawing.Point(169, 5);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(29, 16);
		label4.TabIndex = 33;
		label4.Text = ">";
		label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudDelayTagTo.Location = new System.Drawing.Point(204, 53);
		nudDelayTagTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTagTo.Name = "nudDelayTagTo";
		nudDelayTagTo.Size = new System.Drawing.Size(46, 23);
		nudDelayTagTo.TabIndex = 39;
		nudDelayTagTo.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudUidTo.Location = new System.Drawing.Point(204, 3);
		nudUidTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudUidTo.Name = "nudUidTo";
		nudUidTo.Size = new System.Drawing.Size(46, 23);
		nudUidTo.TabIndex = 39;
		nudUidTo.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudDelayTagFrom.Location = new System.Drawing.Point(118, 53);
		nudDelayTagFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTagFrom.Name = "nudDelayTagFrom";
		nudDelayTagFrom.Size = new System.Drawing.Size(46, 23);
		nudDelayTagFrom.TabIndex = 38;
		nudDelayTagFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudUidFrom.Location = new System.Drawing.Point(118, 3);
		nudUidFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudUidFrom.Name = "nudUidFrom";
		nudUidFrom.Size = new System.Drawing.Size(46, 23);
		nudUidFrom.TabIndex = 38;
		nudUidFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		D994EB2C.AutoSize = true;
		D994EB2C.Location = new System.Drawing.Point(3, 55);
		D994EB2C.Name = "label5";
		D994EB2C.Size = new System.Drawing.Size(87, 16);
		D994EB2C.TabIndex = 0;
		D994EB2C.Text = "Gia\u0303n ca\u0301ch (s):";
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(3, 5);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(109, 16);
		label10.TabIndex = 0;
		label10.Text = "Số người cần tag:";
		ckbOnlyTagVNName.AutoSize = true;
		ckbOnlyTagVNName.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbOnlyTagVNName.Location = new System.Drawing.Point(6, 30);
		ckbOnlyTagVNName.Name = "ckbOnlyTagVNName";
		ckbOnlyTagVNName.Size = new System.Drawing.Size(192, 20);
		ckbOnlyTagVNName.TabIndex = 32;
		ckbOnlyTagVNName.Text = "Chỉ gắn thẻ ngươ\u0300i co\u0301 tên Việt";
		ckbOnlyTagVNName.UseVisualStyleBackColor = true;
		plVanBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plVanBan.Controls.Add(C82BC326);
		plVanBan.Controls.Add(E1A2122B);
		plVanBan.Controls.Add(label3);
		plVanBan.Controls.Add(txtNoiDung);
		plVanBan.Controls.Add(lblNoiDung);
		plVanBan.Location = new System.Drawing.Point(47, 159);
		plVanBan.Name = "plVanBan";
		plVanBan.Size = new System.Drawing.Size(278, 187);
		plVanBan.TabIndex = 33;
		txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNoiDung.Location = new System.Drawing.Point(7, 24);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(263, 125);
		txtNoiDung.TabIndex = 34;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(C52666B0);
		lblNoiDung.AutoSize = true;
		lblNoiDung.Location = new System.Drawing.Point(3, 5);
		lblNoiDung.Name = "lblNoiDung";
		lblNoiDung.Size = new System.Drawing.Size(145, 16);
		lblNoiDung.TabIndex = 0;
		lblNoiDung.Text = "Danh sa\u0301ch nô\u0323i dung (0):";
		C52676B9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C52676B9.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C52676B9.Cursor = System.Windows.Forms.Cursors.Hand;
		C52676B9.FlatAppearance.BorderSize = 0;
		C52676B9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C52676B9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C52676B9.ForeColor = System.Drawing.Color.White;
		C52676B9.Location = new System.Drawing.Point(231, 366);
		C52676B9.Name = "btnAdd";
		C52676B9.Size = new System.Drawing.Size(92, 29);
		C52676B9.TabIndex = 3;
		C52676B9.Text = "Thêm";
		C52676B9.UseVisualStyleBackColor = false;
		C52676B9.Click += new System.EventHandler(C52676B9_Click);
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(label7);
		plAnh.Controls.Add(label11);
		plAnh.Controls.Add(nudSoLuongAnhTo);
		plAnh.Controls.Add(nudSoLuongAnhFrom);
		plAnh.Controls.Add(label2);
		plAnh.Controls.Add(EC9C9BA5);
		plAnh.Controls.Add(ckbDangAnhTheoThuTu);
		plAnh.Location = new System.Drawing.Point(368, 157);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(256, 82);
		plAnh.TabIndex = 33;
		label7.AutoSize = true;
		label7.Location = new System.Drawing.Point(3, 6);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(73, 16);
		label7.TabIndex = 44;
		label7.Text = "Folder ảnh:";
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(3, 34);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(74, 16);
		label11.TabIndex = 45;
		label11.Text = "Sô\u0301 a\u0309nh/bài:";
		nudSoLuongAnhTo.Location = new System.Drawing.Point(176, 32);
		nudSoLuongAnhTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhTo.Name = "nudSoLuongAnhTo";
		nudSoLuongAnhTo.Size = new System.Drawing.Size(45, 23);
		nudSoLuongAnhTo.TabIndex = 7;
		nudSoLuongAnhFrom.Location = new System.Drawing.Point(82, 32);
		nudSoLuongAnhFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhFrom.Name = "nudSoLuongAnhFrom";
		nudSoLuongAnhFrom.Size = new System.Drawing.Size(45, 23);
		nudSoLuongAnhFrom.TabIndex = 8;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(138, 34);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(29, 16);
		label2.TabIndex = 4;
		label2.Text = ">";
		label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EC9C9BA5.Location = new System.Drawing.Point(82, 3);
		EC9C9BA5.Name = "txtPathAnh";
		EC9C9BA5.Size = new System.Drawing.Size(168, 23);
		EC9C9BA5.TabIndex = 1;
		EC9C9BA5.TextChanged += new System.EventHandler(FCAB20AC);
		ckbDangAnhTheoThuTu.AutoSize = true;
		ckbDangAnhTheoThuTu.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDangAnhTheoThuTu.Location = new System.Drawing.Point(6, 58);
		ckbDangAnhTheoThuTu.Name = "ckbDangAnhTheoThuTu";
		ckbDangAnhTheoThuTu.Size = new System.Drawing.Size(170, 20);
		ckbDangAnhTheoThuTu.TabIndex = 32;
		ckbDangAnhTheoThuTu.Text = "Đăng file a\u0309nh theo thư\u0301 tư\u0323";
		ckbDangAnhTheoThuTu.UseVisualStyleBackColor = true;
		ckbTag.AutoSize = true;
		ckbTag.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTag.Location = new System.Drawing.Point(354, 242);
		ckbTag.Name = "ckbTag";
		ckbTag.Size = new System.Drawing.Size(182, 20);
		ckbTag.TabIndex = 32;
		ckbTag.Text = "Gắn thẻ bạn bè vào bài viết";
		ckbTag.UseVisualStyleBackColor = true;
		ckbTag.CheckedChanged += new System.EventHandler(ckbTag_CheckedChanged);
		ckbAnh.AutoSize = true;
		ckbAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAnh.Location = new System.Drawing.Point(354, 135);
		ckbAnh.Name = "ckbAnh";
		ckbAnh.Size = new System.Drawing.Size(48, 20);
		ckbAnh.TabIndex = 32;
		ckbAnh.Text = "A\u0309nh";
		ckbAnh.UseVisualStyleBackColor = true;
		ckbAnh.CheckedChanged += new System.EventHandler(ckbAnh_CheckedChanged);
		C207F18E.AutoSize = true;
		C207F18E.Cursor = System.Windows.Forms.Cursors.Hand;
		C207F18E.Location = new System.Drawing.Point(33, 137);
		C207F18E.Name = "ckbVanBan";
		C207F18E.Size = new System.Drawing.Size(73, 20);
		C207F18E.TabIndex = 32;
		C207F18E.Text = "Văn ba\u0309n";
		C207F18E.UseVisualStyleBackColor = true;
		C207F18E.CheckedChanged += new System.EventHandler(F817A09E);
		txtTenHanhDong.Location = new System.Drawing.Point(134, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(191, 23);
		txtTenHanhDong.TabIndex = 0;
		C7BACB37.AutoSize = true;
		C7BACB37.Location = new System.Drawing.Point(30, 52);
		C7BACB37.Name = "label1";
		C7BACB37.Size = new System.Drawing.Size(98, 16);
		C7BACB37.TabIndex = 31;
		C7BACB37.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(330, 366);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		EB9DE21F.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EB9DE21F.BackColor = System.Drawing.Color.White;
		EB9DE21F.BorderRadius = 0;
		EB9DE21F.BottomSahddow = true;
		EB9DE21F.color = System.Drawing.Color.DarkViolet;
		EB9DE21F.Controls.Add(pnlHeader);
		EB9DE21F.LeftSahddow = false;
		EB9DE21F.Location = new System.Drawing.Point(1, 0);
		EB9DE21F.Name = "bunifuCards1";
		EB9DE21F.RightSahddow = true;
		EB9DE21F.ShadowDepth = 20;
		EB9DE21F.Size = new System.Drawing.Size(654, 37);
		EB9DE21F.TabIndex = 28;
		C82BC326.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C82BC326.Cursor = System.Windows.Forms.Cursors.Hand;
		C82BC326.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C82BC326.FormattingEnabled = true;
		C82BC326.Location = new System.Drawing.Point(69, 155);
		C82BC326.Name = "cbbTuyChonNoiDung";
		C82BC326.Size = new System.Drawing.Size(169, 24);
		C82BC326.TabIndex = 203;
		C82BC326.SelectedIndexChanged += new System.EventHandler(C82BC326_SelectedIndexChanged);
		E1A2122B.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E1A2122B.Cursor = System.Windows.Forms.Cursors.Hand;
		E1A2122B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E1A2122B.Location = new System.Drawing.Point(244, 154);
		E1A2122B.Name = "btnHuongDanNhapNoiDung";
		E1A2122B.Size = new System.Drawing.Size(26, 26);
		E1A2122B.TabIndex = 202;
		E1A2122B.Text = "?";
		E1A2122B.UseVisualStyleBackColor = true;
		E1A2122B.Click += new System.EventHandler(D419360B);
		label3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(3, 158);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(64, 16);
		label3.TabIndex = 201;
		label3.Text = "Tùy chọn:";
		ckbClickPrivacy.AutoSize = true;
		ckbClickPrivacy.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbClickPrivacy.Location = new System.Drawing.Point(33, 434);
		ckbClickPrivacy.Name = "ckbClickPrivacy";
		ckbClickPrivacy.Size = new System.Drawing.Size(251, 20);
		ckbClickPrivacy.TabIndex = 206;
		ckbClickPrivacy.Text = "Tư\u0323 đô\u0323ng set ba\u0300i viê\u0301t ơ\u0309 chê\u0301 đô\u0323 công khai";
		ckbClickPrivacy.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(657, 411);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDangStatusV2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(FB86E584);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudKhoangCachFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		plTag.ResumeLayout(false);
		plTag.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTagTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudUidTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTagFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudUidFrom).EndInit();
		plVanBan.ResumeLayout(false);
		plVanBan.PerformLayout();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).EndInit();
		EB9DE21F.ResumeLayout(false);
		ResumeLayout(false);
	}
}
