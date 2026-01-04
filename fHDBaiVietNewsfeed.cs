using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBaiVietNewsfeed : Form
{
	internal GClass8 gclass8_0;

	internal string B28CF7A8;

	internal string string_0;

	internal string B32896A2;

	internal int int_0;

	internal static bool E13E5AA7;

	internal ucTuongTacBaiVietv2 AE13771B;

	internal IContainer C6B7B824 = null;

	internal BunifuDragControl FD1C6C91;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown F13C3786;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudDelayFrom;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox txtTenHanhDong;

	internal Label A08E31AC;

	internal Label label3;

	internal Label FC29D91F;

	internal Label ED303197;

	internal Label F4A6FF18;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel AF93D594;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel plTuongTacBaiViet;

	internal CheckBox ckbDieuKien;

	internal Panel ADAE1596;

	internal RichTextBox txtTuKhoa;

	internal Label lblTuKhoa;

	internal Label label10;

	internal Label B8355025;

	internal NumericUpDown DFBB9A20;

	internal ComboBox cbbOptionsPost;

	internal Label E9B36C88;

	internal Panel panel2;

	internal TabControl tabOptionsPost;

	internal TabPage tabPage1;

	internal TabPage tabPage2;

	internal Label DF8C621E;

	internal Label label9;

	internal NumericUpDown nudThoiGianFrom;

	internal NumericUpDown B41EBFAF;

	internal Panel BDB1788F;

	internal Label label12;

	internal Label label13;

	internal NumericUpDown nudFeedAdsLuotToiDa;

	internal CheckBox ckbFeedAds;

	internal Panel plFeedGroup;

	internal RichTextBox B002799B;

	internal Label lblIdNhom;

	internal Label label14;

	internal Label D3B87CA8;

	internal NumericUpDown C0943899;

	internal CheckBox EC9B1B85;

	internal Panel plClickXemAnh;

	internal NumericUpDown nudDelayXemAnhTo;

	internal NumericUpDown nudDelayXemAnhFrom;

	internal Label label11;

	internal Label label16;

	internal Panel A383B38E;

	internal NumericUpDown D7AAE721;

	internal NumericUpDown AEB0ED82;

	internal Label label17;

	internal Label FC8822AE;

	internal CheckBox ckbClickXemAnh;

	internal CheckBox ckbClickXemThem;

	public fHDBaiVietNewsfeed(string string_1, int int_1 = 0, string C7017314 = "")
	{
		InitializeComponent();
		E13E5AA7 = false;
		B28CF7A8 = string_1;
		B32896A2 = C7017314;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Bài viết Newsfeed";
		Class144.smethod_6(text, text2);
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(C7017314);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDBaiVietNewsfeed_Load(object sender, EventArgs e)
	{
		method_0();
		try
		{
			cbbOptionsPost.SelectedIndex = gclass8_0.method_4("cbbOptionsPost");
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 2);
			nudThoiGianFrom.Value = gclass8_0.method_4("nudThoiGianFrom", 30);
			B41EBFAF.Value = gclass8_0.method_4("nudThoiGianTo", 30);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			F13C3786.Value = gclass8_0.method_4("nudDelayTo", 5);
			AE13771B = new ucTuongTacBaiVietv2(gclass8_0);
			plTuongTacBaiViet.Controls.Add(AE13771B);
			ckbDieuKien.Checked = gclass8_0.method_5("ckbDieuKien");
			txtTuKhoa.Text = gclass8_0.method_1("txtTuKhoa");
			DFBB9A20.Value = gclass8_0.method_4("nudLuotToiDa", 50);
			ckbFeedAds.Checked = gclass8_0.method_5("ckbFeedAds");
			nudFeedAdsLuotToiDa.Value = gclass8_0.method_4("nudFeedAdsLuotToiDa", 50);
			EC9B1B85.Checked = gclass8_0.method_5("ckbFeedGroup");
			B002799B.Text = gclass8_0.method_1("txtIdNhom");
			C0943899.Value = gclass8_0.method_4("nudFeedGroupLuotToiDa", 50);
			ckbClickXemThem.Checked = gclass8_0.method_5("ckbClickXemThem");
			AEB0ED82.Value = gclass8_0.method_4("nudDelayXemThemFrom", 3);
			D7AAE721.Value = gclass8_0.method_4("nudDelayXemThemTo", 3);
			ckbClickXemAnh.Checked = gclass8_0.method_5("ckbClickXemAnh");
			nudDelayXemAnhFrom.Value = gclass8_0.method_4("nudDelayXemAnhFrom", 3);
			nudDelayXemAnhTo.Value = gclass8_0.method_4("nudDelayXemAnhTo", 3);
		}
		catch
		{
		}
		method_1();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Giơ\u0301i ha\u0323n sô\u0301 ba\u0300i viê\u0301t tương ta\u0301c", "Giơ\u0301i ha\u0323n thơ\u0300i gian tương ta\u0301c" };
		GClass6.D1088987(cbbOptionsPost, list_);
	}

	private void button1_Click(object sender, EventArgs e)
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
		GClass8 gClass = AE13771B.method_1();
		gClass.method_6("cbbOptionsPost", cbbOptionsPost.SelectedIndex);
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudThoiGianFrom", nudThoiGianFrom.Value);
		gClass.method_6("nudThoiGianTo", B41EBFAF.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", F13C3786.Value);
		gClass.method_6("ckbDieuKien", ckbDieuKien.Checked);
		gClass.method_6("txtTuKhoa", txtTuKhoa.Text.Trim());
		gClass.method_6("nudLuotToiDa", DFBB9A20.Value);
		gClass.method_6("ckbFeedAds", ckbFeedAds.Checked);
		gClass.method_6("nudFeedAdsLuotToiDa", nudFeedAdsLuotToiDa.Value);
		gClass.method_6("ckbFeedGroup", EC9B1B85.Checked);
		gClass.method_6("txtIdNhom", B002799B.Text.Trim());
		gClass.method_6("nudFeedGroupLuotToiDa", C0943899.Value);
		gClass.method_6("ckbClickXemThem", ckbClickXemThem.Checked);
		gClass.method_6("nudDelayXemThemFrom", AEB0ED82.Value);
		gClass.method_6("nudDelayXemThemTo", D7AAE721.Value);
		gClass.method_6("ckbClickXemAnh", ckbClickXemAnh.Checked);
		gClass.method_6("nudDelayXemAnhFrom", nudDelayXemAnhFrom.Value);
		gClass.method_6("nudDelayXemAnhTo", nudDelayXemAnhTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(B28CF7A8, text, string_0, text2))
				{
					E13E5AA7 = true;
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
			if (Class144.smethod_11(B32896A2, text, text2))
			{
				E13E5AA7 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void F327F68E(object sender, EventArgs e)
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
		ckbDieuKien_CheckedChanged(null, null);
		ckbFeedAds_CheckedChanged(null, null);
		EC9B1B85_CheckedChanged(null, null);
		DC94711B(null, null);
		ckbClickXemAnh_CheckedChanged(null, null);
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void ckbDieuKien_CheckedChanged(object sender, EventArgs e)
	{
		ADAE1596.Enabled = ckbDieuKien.Checked;
	}

	private void txtTuKhoa_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtTuKhoa, lblTuKhoa);
	}

	private void A4B5CF90(object sender, EventArgs e)
	{
		tabOptionsPost.SelectedIndex = cbbOptionsPost.SelectedIndex;
	}

	private void txtTuKhoa_MouseEnter(object sender, EventArgs e)
	{
		ADAE1596.Height = 205;
	}

	private void txtTuKhoa_MouseLeave(object sender, EventArgs e)
	{
		ADAE1596.Height = 86;
	}

	private void ckbFeedAds_CheckedChanged(object sender, EventArgs e)
	{
		BDB1788F.Enabled = ckbFeedAds.Checked;
	}

	private void EC9B1B85_CheckedChanged(object sender, EventArgs e)
	{
		plFeedGroup.Enabled = EC9B1B85.Checked;
	}

	private void D026FA37(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B002799B, lblIdNhom);
	}

	private void DC94711B(object sender, EventArgs e)
	{
		A383B38E.Enabled = ckbClickXemThem.Checked;
	}

	private void ckbClickXemAnh_CheckedChanged(object sender, EventArgs e)
	{
		plClickXemAnh.Enabled = ckbClickXemAnh.Checked;
	}

	protected override void Dispose(bool DC9CF100)
	{
		if (DC9CF100 && C6B7B824 != null)
		{
			C6B7B824.Dispose();
		}
		base.Dispose(DC9CF100);
	}

	private void InitializeComponent()
	{
		C6B7B824 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBaiVietNewsfeed));
		FD1C6C91 = new Bunifu.Framework.UI.BunifuDragControl(C6B7B824);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(C6B7B824);
		AF93D594 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		plTuongTacBaiViet = new System.Windows.Forms.Panel();
		plClickXemAnh = new System.Windows.Forms.Panel();
		nudDelayXemAnhTo = new System.Windows.Forms.NumericUpDown();
		nudDelayXemAnhFrom = new System.Windows.Forms.NumericUpDown();
		label11 = new System.Windows.Forms.Label();
		label16 = new System.Windows.Forms.Label();
		A383B38E = new System.Windows.Forms.Panel();
		D7AAE721 = new System.Windows.Forms.NumericUpDown();
		AEB0ED82 = new System.Windows.Forms.NumericUpDown();
		label17 = new System.Windows.Forms.Label();
		FC8822AE = new System.Windows.Forms.Label();
		ckbClickXemAnh = new System.Windows.Forms.CheckBox();
		ckbClickXemThem = new System.Windows.Forms.CheckBox();
		panel2 = new System.Windows.Forms.Panel();
		tabOptionsPost = new System.Windows.Forms.TabControl();
		tabPage1 = new System.Windows.Forms.TabPage();
		ED303197 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		tabPage2 = new System.Windows.Forms.TabPage();
		DF8C621E = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		nudThoiGianFrom = new System.Windows.Forms.NumericUpDown();
		B41EBFAF = new System.Windows.Forms.NumericUpDown();
		cbbOptionsPost = new System.Windows.Forms.ComboBox();
		F13C3786 = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		A08E31AC = new System.Windows.Forms.Label();
		FC29D91F = new System.Windows.Forms.Label();
		E9B36C88 = new System.Windows.Forms.Label();
		F4A6FF18 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		plFeedGroup = new System.Windows.Forms.Panel();
		B002799B = new System.Windows.Forms.RichTextBox();
		lblIdNhom = new System.Windows.Forms.Label();
		label14 = new System.Windows.Forms.Label();
		D3B87CA8 = new System.Windows.Forms.Label();
		C0943899 = new System.Windows.Forms.NumericUpDown();
		ADAE1596 = new System.Windows.Forms.Panel();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		lblTuKhoa = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		B8355025 = new System.Windows.Forms.Label();
		DFBB9A20 = new System.Windows.Forms.NumericUpDown();
		EC9B1B85 = new System.Windows.Forms.CheckBox();
		ckbDieuKien = new System.Windows.Forms.CheckBox();
		BDB1788F = new System.Windows.Forms.Panel();
		label12 = new System.Windows.Forms.Label();
		label13 = new System.Windows.Forms.Label();
		nudFeedAdsLuotToiDa = new System.Windows.Forms.NumericUpDown();
		ckbFeedAds = new System.Windows.Forms.CheckBox();
		AF93D594.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plClickXemAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayXemAnhTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayXemAnhFrom).BeginInit();
		A383B38E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D7AAE721).BeginInit();
		((System.ComponentModel.ISupportInitialize)AEB0ED82).BeginInit();
		panel2.SuspendLayout();
		tabOptionsPost.SuspendLayout();
		tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)B41EBFAF).BeginInit();
		((System.ComponentModel.ISupportInitialize)F13C3786).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		plFeedGroup.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C0943899).BeginInit();
		ADAE1596.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DFBB9A20).BeginInit();
		BDB1788F.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudFeedAdsLuotToiDa).BeginInit();
		SuspendLayout();
		FD1C6C91.Fixed = true;
		FD1C6C91.Horizontal = true;
		FD1C6C91.TargetControl = bunifuCustomLabel1;
		FD1C6C91.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(716, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Bài viết Newsfeed";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = AF93D594;
		bunifuDragControl_0.Vertical = true;
		AF93D594.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AF93D594.BackColor = System.Drawing.Color.White;
		AF93D594.Controls.Add(button1);
		AF93D594.Controls.Add(pictureBox1);
		AF93D594.Controls.Add(bunifuCustomLabel1);
		AF93D594.Cursor = System.Windows.Forms.Cursors.SizeAll;
		AF93D594.Location = new System.Drawing.Point(0, 3);
		AF93D594.Name = "pnlHeader";
		AF93D594.Size = new System.Drawing.Size(716, 31);
		AF93D594.TabIndex = 9;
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
		button1.Click += new System.EventHandler(button1_Click);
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
		panel1.Controls.Add(plTuongTacBaiViet);
		panel1.Controls.Add(plClickXemAnh);
		panel1.Controls.Add(A383B38E);
		panel1.Controls.Add(ckbClickXemAnh);
		panel1.Controls.Add(ckbClickXemThem);
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(cbbOptionsPost);
		panel1.Controls.Add(F13C3786);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(A08E31AC);
		panel1.Controls.Add(FC29D91F);
		panel1.Controls.Add(E9B36C88);
		panel1.Controls.Add(F4A6FF18);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Controls.Add(plFeedGroup);
		panel1.Controls.Add(ADAE1596);
		panel1.Controls.Add(EC9B1B85);
		panel1.Controls.Add(ckbDieuKien);
		panel1.Controls.Add(BDB1788F);
		panel1.Controls.Add(ckbFeedAds);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(719, 464);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		plTuongTacBaiViet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTacBaiViet.Location = new System.Drawing.Point(30, 138);
		plTuongTacBaiViet.Name = "plTuongTacBaiViet";
		plTuongTacBaiViet.Size = new System.Drawing.Size(657, 266);
		plTuongTacBaiViet.TabIndex = 193;
		plClickXemAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plClickXemAnh.Controls.Add(nudDelayXemAnhTo);
		plClickXemAnh.Controls.Add(nudDelayXemAnhFrom);
		plClickXemAnh.Controls.Add(label11);
		plClickXemAnh.Controls.Add(label16);
		plClickXemAnh.Location = new System.Drawing.Point(379, 251);
		plClickXemAnh.Name = "plClickXemAnh";
		plClickXemAnh.Size = new System.Drawing.Size(306, 33);
		plClickXemAnh.TabIndex = 204;
		nudDelayXemAnhTo.Location = new System.Drawing.Point(198, 4);
		nudDelayXemAnhTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayXemAnhTo.Name = "nudDelayXemAnhTo";
		nudDelayXemAnhTo.Size = new System.Drawing.Size(56, 23);
		nudDelayXemAnhTo.TabIndex = 40;
		nudDelayXemAnhFrom.Location = new System.Drawing.Point(101, 4);
		nudDelayXemAnhFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayXemAnhFrom.Name = "nudDelayXemAnhFrom";
		nudDelayXemAnhFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayXemAnhFrom.TabIndex = 39;
		label11.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label11.Location = new System.Drawing.Point(163, 6);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(29, 16);
		label11.TabIndex = 43;
		label11.Text = ">";
		label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label16.AutoSize = true;
		label16.Location = new System.Drawing.Point(3, 6);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(92, 16);
		label16.TabIndex = 41;
		label16.Text = "Delay time (s):";
		A383B38E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		A383B38E.Controls.Add(D7AAE721);
		A383B38E.Controls.Add(AEB0ED82);
		A383B38E.Controls.Add(label17);
		A383B38E.Controls.Add(FC8822AE);
		A383B38E.Location = new System.Drawing.Point(30, 251);
		A383B38E.Name = "plClickXemThem";
		A383B38E.Size = new System.Drawing.Size(262, 33);
		A383B38E.TabIndex = 205;
		D7AAE721.Location = new System.Drawing.Point(198, 4);
		D7AAE721.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		D7AAE721.Name = "nudDelayXemThemTo";
		D7AAE721.Size = new System.Drawing.Size(56, 23);
		D7AAE721.TabIndex = 40;
		AEB0ED82.Location = new System.Drawing.Point(101, 4);
		AEB0ED82.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		AEB0ED82.Name = "nudDelayXemThemFrom";
		AEB0ED82.Size = new System.Drawing.Size(56, 23);
		AEB0ED82.TabIndex = 39;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label17.Location = new System.Drawing.Point(163, 6);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(29, 16);
		label17.TabIndex = 43;
		label17.Text = ">";
		label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FC8822AE.AutoSize = true;
		FC8822AE.Location = new System.Drawing.Point(3, 6);
		FC8822AE.Name = "label18";
		FC8822AE.Size = new System.Drawing.Size(92, 16);
		FC8822AE.TabIndex = 41;
		FC8822AE.Text = "Delay time (s):";
		ckbClickXemAnh.AutoSize = true;
		ckbClickXemAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbClickXemAnh.Location = new System.Drawing.Point(379, 229);
		ckbClickXemAnh.Name = "ckbClickXemAnh";
		ckbClickXemAnh.Size = new System.Drawing.Size(88, 20);
		ckbClickXemAnh.TabIndex = 202;
		ckbClickXemAnh.Text = "Click Photo";
		ckbClickXemAnh.UseVisualStyleBackColor = true;
		ckbClickXemAnh.CheckedChanged += new System.EventHandler(ckbClickXemAnh_CheckedChanged);
		ckbClickXemThem.AutoSize = true;
		ckbClickXemThem.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbClickXemThem.Location = new System.Drawing.Point(30, 229);
		ckbClickXemThem.Name = "ckbClickXemThem";
		ckbClickXemThem.Size = new System.Drawing.Size(112, 20);
		ckbClickXemThem.TabIndex = 203;
		ckbClickXemThem.Text = "Click See more";
		ckbClickXemThem.UseVisualStyleBackColor = true;
		ckbClickXemThem.CheckedChanged += new System.EventHandler(DC94711B);
		panel2.Controls.Add(tabOptionsPost);
		panel2.Location = new System.Drawing.Point(28, 108);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(266, 23);
		panel2.TabIndex = 199;
		tabOptionsPost.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		tabOptionsPost.Controls.Add(tabPage1);
		tabOptionsPost.Controls.Add(tabPage2);
		tabOptionsPost.Location = new System.Drawing.Point(-5, -5);
		tabOptionsPost.Name = "tabOptionsPost";
		tabOptionsPost.SelectedIndex = 0;
		tabOptionsPost.Size = new System.Drawing.Size(276, 54);
		tabOptionsPost.TabIndex = 198;
		tabPage1.Controls.Add(ED303197);
		tabPage1.Controls.Add(label3);
		tabPage1.Controls.Add(nudSoLuongFrom);
		tabPage1.Controls.Add(nudSoLuongTo);
		tabPage1.Location = new System.Drawing.Point(4, 4);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new System.Windows.Forms.Padding(3);
		tabPage1.Size = new System.Drawing.Size(268, 25);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		ED303197.AutoSize = true;
		ED303197.Location = new System.Drawing.Point(0, 3);
		ED303197.Name = "label2";
		ED303197.Size = new System.Drawing.Size(84, 16);
		ED303197.TabIndex = 32;
		ED303197.Text = "Sô\u0301 lươ\u0323ng ba\u0300i:";
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(172, 3);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 1;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongFrom.Location = new System.Drawing.Point(110, 1);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 0;
		nudSoLuongTo.Location = new System.Drawing.Point(207, 1);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		tabPage2.Controls.Add(DF8C621E);
		tabPage2.Controls.Add(label9);
		tabPage2.Controls.Add(nudThoiGianFrom);
		tabPage2.Controls.Add(B41EBFAF);
		tabPage2.Location = new System.Drawing.Point(4, 4);
		tabPage2.Name = "tabPage2";
		tabPage2.Padding = new System.Windows.Forms.Padding(3);
		tabPage2.Size = new System.Drawing.Size(268, 28);
		tabPage2.TabIndex = 1;
		tabPage2.Text = "tabPage2";
		tabPage2.UseVisualStyleBackColor = true;
		DF8C621E.AutoSize = true;
		DF8C621E.Location = new System.Drawing.Point(0, 3);
		DF8C621E.Name = "label8";
		DF8C621E.Size = new System.Drawing.Size(85, 16);
		DF8C621E.TabIndex = 40;
		DF8C621E.Text = "Thơ\u0300i gian (s):";
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(172, 3);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 41;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudThoiGianFrom.Location = new System.Drawing.Point(110, 1);
		nudThoiGianFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianFrom.Name = "nudThoiGianFrom";
		nudThoiGianFrom.Size = new System.Drawing.Size(56, 23);
		nudThoiGianFrom.TabIndex = 38;
		B41EBFAF.Location = new System.Drawing.Point(207, 1);
		B41EBFAF.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B41EBFAF.Name = "nudThoiGianTo";
		B41EBFAF.Size = new System.Drawing.Size(56, 23);
		B41EBFAF.TabIndex = 39;
		cbbOptionsPost.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbOptionsPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbOptionsPost.DropDownWidth = 200;
		cbbOptionsPost.FormattingEnabled = true;
		cbbOptionsPost.Location = new System.Drawing.Point(137, 78);
		cbbOptionsPost.Name = "cbbOptionsPost";
		cbbOptionsPost.Size = new System.Drawing.Size(153, 24);
		cbbOptionsPost.TabIndex = 1;
		cbbOptionsPost.SelectedIndexChanged += new System.EventHandler(A4B5CF90);
		F13C3786.Location = new System.Drawing.Point(234, 381);
		F13C3786.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F13C3786.Name = "nudDelayTo";
		F13C3786.Size = new System.Drawing.Size(56, 23);
		F13C3786.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(137, 381);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 2;
		txtTenHanhDong.Location = new System.Drawing.Point(137, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		A08E31AC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A08E31AC.Location = new System.Drawing.Point(199, 383);
		A08E31AC.Name = "label7";
		A08E31AC.Size = new System.Drawing.Size(29, 16);
		A08E31AC.TabIndex = 3;
		A08E31AC.Text = ">";
		A08E31AC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FC29D91F.AutoSize = true;
		FC29D91F.Location = new System.Drawing.Point(27, 383);
		FC29D91F.Name = "label5";
		FC29D91F.Size = new System.Drawing.Size(87, 16);
		FC29D91F.TabIndex = 34;
		FC29D91F.Text = "Gia\u0303n ca\u0301ch (s):";
		E9B36C88.AutoSize = true;
		E9B36C88.Location = new System.Drawing.Point(27, 81);
		E9B36C88.Name = "label4";
		E9B36C88.Size = new System.Drawing.Size(64, 16);
		E9B36C88.TabIndex = 32;
		E9B36C88.Text = "Tu\u0300y cho\u0323n:";
		F4A6FF18.AutoSize = true;
		F4A6FF18.Location = new System.Drawing.Point(27, 52);
		F4A6FF18.Name = "label1";
		F4A6FF18.Size = new System.Drawing.Size(98, 16);
		F4A6FF18.TabIndex = 31;
		F4A6FF18.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(367, 421);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F327F68E);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(260, 421);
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
		bunifuCards1.Controls.Add(AF93D594);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(716, 37);
		bunifuCards1.TabIndex = 28;
		plFeedGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plFeedGroup.Controls.Add(B002799B);
		plFeedGroup.Controls.Add(lblIdNhom);
		plFeedGroup.Controls.Add(label14);
		plFeedGroup.Controls.Add(D3B87CA8);
		plFeedGroup.Controls.Add(C0943899);
		plFeedGroup.Location = new System.Drawing.Point(30, 313);
		plFeedGroup.Name = "plFeedGroup";
		plFeedGroup.Size = new System.Drawing.Size(306, 86);
		plFeedGroup.TabIndex = 195;
		B002799B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B002799B.Location = new System.Drawing.Point(7, 25);
		B002799B.Name = "txtIdNhom";
		B002799B.Size = new System.Drawing.Size(291, 55);
		B002799B.TabIndex = 0;
		B002799B.Text = "";
		B002799B.WordWrap = false;
		B002799B.TextChanged += new System.EventHandler(D026FA37);
		lblIdNhom.AutoSize = true;
		lblIdNhom.Location = new System.Drawing.Point(3, 5);
		lblIdNhom.Name = "lblIdNhom";
		lblIdNhom.Size = new System.Drawing.Size(143, 16);
		lblIdNhom.TabIndex = 0;
		lblIdNhom.Text = "Danh sa\u0301ch Id nho\u0301m (0):";
		label14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label14.AutoSize = true;
		label14.Location = new System.Drawing.Point(276, 5);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(24, 16);
		label14.TabIndex = 32;
		label14.Text = "ba\u0300i";
		D3B87CA8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		D3B87CA8.AutoSize = true;
		D3B87CA8.Location = new System.Drawing.Point(161, 5);
		D3B87CA8.Name = "label15";
		D3B87CA8.Size = new System.Drawing.Size(73, 16);
		D3B87CA8.TabIndex = 32;
		D3B87CA8.Text = "Lươ\u0301t tô\u0301i đa:";
		C0943899.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C0943899.Location = new System.Drawing.Point(234, 1);
		C0943899.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		C0943899.Name = "nudFeedGroupLuotToiDa";
		C0943899.Size = new System.Drawing.Size(42, 23);
		C0943899.TabIndex = 1;
		C0943899.Value = new decimal(new int[4] { 50, 0, 0, 0 });
		ADAE1596.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		ADAE1596.Controls.Add(txtTuKhoa);
		ADAE1596.Controls.Add(lblTuKhoa);
		ADAE1596.Controls.Add(label10);
		ADAE1596.Controls.Add(B8355025);
		ADAE1596.Controls.Add(DFBB9A20);
		ADAE1596.Location = new System.Drawing.Point(379, 313);
		ADAE1596.Name = "plDieuKien";
		ADAE1596.Size = new System.Drawing.Size(306, 86);
		ADAE1596.TabIndex = 195;
		ADAE1596.Visible = false;
		txtTuKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtTuKhoa.Location = new System.Drawing.Point(7, 25);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(291, 55);
		txtTuKhoa.TabIndex = 0;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(txtTuKhoa_TextChanged);
		txtTuKhoa.MouseEnter += new System.EventHandler(txtTuKhoa_MouseEnter);
		txtTuKhoa.MouseLeave += new System.EventHandler(txtTuKhoa_MouseLeave);
		lblTuKhoa.AutoSize = true;
		lblTuKhoa.Location = new System.Drawing.Point(3, 5);
		lblTuKhoa.Name = "lblTuKhoa";
		lblTuKhoa.Size = new System.Drawing.Size(114, 16);
		lblTuKhoa.TabIndex = 0;
		lblTuKhoa.Text = "Danh sa\u0301ch tên (0):";
		label10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(276, 5);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(24, 16);
		label10.TabIndex = 32;
		label10.Text = "ba\u0300i";
		B8355025.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B8355025.AutoSize = true;
		B8355025.Location = new System.Drawing.Point(148, 5);
		B8355025.Name = "label6";
		B8355025.Size = new System.Drawing.Size(73, 16);
		B8355025.TabIndex = 32;
		B8355025.Text = "Lươ\u0301t tô\u0301i đa:";
		DFBB9A20.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		DFBB9A20.Location = new System.Drawing.Point(222, 1);
		DFBB9A20.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DFBB9A20.Name = "nudLuotToiDa";
		DFBB9A20.Size = new System.Drawing.Size(54, 23);
		DFBB9A20.TabIndex = 1;
		DFBB9A20.Value = new decimal(new int[4] { 500, 0, 0, 0 });
		EC9B1B85.AutoSize = true;
		EC9B1B85.Cursor = System.Windows.Forms.Cursors.Hand;
		EC9B1B85.Location = new System.Drawing.Point(30, 290);
		EC9B1B85.Name = "ckbFeedGroup";
		EC9B1B85.Size = new System.Drawing.Size(257, 20);
		EC9B1B85.TabIndex = 196;
		EC9B1B85.Text = "Chi\u0309 tương ta\u0301c vơ\u0301i ba\u0300i viê\u0301t cu\u0309a group sau:";
		EC9B1B85.UseVisualStyleBackColor = true;
		EC9B1B85.CheckedChanged += new System.EventHandler(EC9B1B85_CheckedChanged);
		ckbDieuKien.AutoSize = true;
		ckbDieuKien.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDieuKien.Location = new System.Drawing.Point(379, 290);
		ckbDieuKien.Name = "ckbDieuKien";
		ckbDieuKien.Size = new System.Drawing.Size(293, 20);
		ckbDieuKien.TabIndex = 196;
		ckbDieuKien.Text = "Chi\u0309 tương ta\u0301c khi tên page co\u0301 chư\u0301a ca\u0301c tư\u0300 sau:";
		ckbDieuKien.UseVisualStyleBackColor = true;
		ckbDieuKien.Visible = false;
		ckbDieuKien.CheckedChanged += new System.EventHandler(ckbDieuKien_CheckedChanged);
		BDB1788F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BDB1788F.Controls.Add(label12);
		BDB1788F.Controls.Add(label13);
		BDB1788F.Controls.Add(nudFeedAdsLuotToiDa);
		BDB1788F.Location = new System.Drawing.Point(386, 71);
		BDB1788F.Name = "plFeedAds";
		BDB1788F.Size = new System.Drawing.Size(306, 33);
		BDB1788F.TabIndex = 200;
		BDB1788F.Visible = false;
		label12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(132, 6);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(24, 16);
		label12.TabIndex = 32;
		label12.Text = "ba\u0300i";
		label13.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		label13.AutoSize = true;
		label13.Location = new System.Drawing.Point(4, 6);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(73, 16);
		label13.TabIndex = 32;
		label13.Text = "Lươ\u0301t tô\u0301i đa:";
		nudFeedAdsLuotToiDa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		nudFeedAdsLuotToiDa.Location = new System.Drawing.Point(78, 4);
		nudFeedAdsLuotToiDa.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudFeedAdsLuotToiDa.Name = "nudFeedAdsLuotToiDa";
		nudFeedAdsLuotToiDa.Size = new System.Drawing.Size(54, 23);
		nudFeedAdsLuotToiDa.TabIndex = 1;
		nudFeedAdsLuotToiDa.Value = new decimal(new int[4] { 500, 0, 0, 0 });
		ckbFeedAds.AutoSize = true;
		ckbFeedAds.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFeedAds.Location = new System.Drawing.Point(386, 48);
		ckbFeedAds.Name = "ckbFeedAds";
		ckbFeedAds.Size = new System.Drawing.Size(167, 20);
		ckbFeedAds.TabIndex = 201;
		ckbFeedAds.Text = "Chi\u0309 tương ta\u0301c vơ\u0301i ba\u0300i ads";
		ckbFeedAds.UseVisualStyleBackColor = true;
		ckbFeedAds.Visible = false;
		ckbFeedAds.CheckedChanged += new System.EventHandler(ckbFeedAds_CheckedChanged);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(719, 464);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBaiVietNewsfeed";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBaiVietNewsfeed_Load);
		AF93D594.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plClickXemAnh.ResumeLayout(false);
		plClickXemAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayXemAnhTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayXemAnhFrom).EndInit();
		A383B38E.ResumeLayout(false);
		A383B38E.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D7AAE721).EndInit();
		((System.ComponentModel.ISupportInitialize)AEB0ED82).EndInit();
		panel2.ResumeLayout(false);
		tabOptionsPost.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		tabPage2.ResumeLayout(false);
		tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)B41EBFAF).EndInit();
		((System.ComponentModel.ISupportInitialize)F13C3786).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		plFeedGroup.ResumeLayout(false);
		plFeedGroup.PerformLayout();
		((System.ComponentModel.ISupportInitialize)C0943899).EndInit();
		ADAE1596.ResumeLayout(false);
		ADAE1596.PerformLayout();
		((System.ComponentModel.ISupportInitialize)DFBB9A20).EndInit();
		BDB1788F.ResumeLayout(false);
		BDB1788F.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudFeedAdsLuotToiDa).EndInit();
		ResumeLayout(false);
	}
}
