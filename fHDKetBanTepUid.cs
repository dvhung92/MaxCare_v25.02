using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKetBanTepUid : Form
{
	internal ucTuongTacProfile F309DDA6;

	internal GClass8 gclass8_0;

	internal string DE8CBA8B;

	internal string string_0;

	internal string string_1;

	internal int DA26F78F;

	internal static bool bool_0;

	internal IContainer DCA8AA8E = null;

	internal BunifuDragControl AC0FB12A;

	internal BunifuDragControl DC3A299F;

	internal Panel CF31DC13;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown E715F9BE;

	internal TextBox txtTenHanhDong;

	internal Label label3;

	internal Label BAAB7808;

	internal Label EF3DC425;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel E735C428;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel C7AA38B8;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label5;

	internal ToolTip D58D021B;

	internal CheckBox ckbTuongTac;

	internal NumericUpDown D9A623AD;

	internal Label F0A7F28F;

	internal Label label8;

	internal CheckBox A4897230;

	internal LinkLabel BCA31DB6;

	internal Panel plUid;

	internal Label D2A5FD82;

	internal CheckBox ckbTuDongXoaUid;

	internal RichTextBox txtUid;

	internal CheckBox C1BECCB9;

	public fHDKetBanTepUid(string D424F8BF, int AA15A92E = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		DE8CBA8B = D424F8BF;
		string_1 = string_2;
		DA26F78F = AA15A92E;
		string text = "";
		switch (AA15A92E)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanTepUid");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
		F309DDA6 = new ucTuongTacProfile(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(F309DDA6);
		F309DDA6.smethod_0(F1890EB7: true);
	}

	private void F09BD21F(object sender, EventArgs e)
	{
		try
		{
			E715F9BE.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			ckbTuDongXoaUid.Checked = gclass8_0.method_5("ckbKetBanTrungNhau");
			txtUid.Text = gclass8_0.method_1("txtUid");
			ckbTuongTac.Checked = gclass8_0.method_5("ckbTuongTac");
			ckbTuDongXoaUid.Checked = gclass8_0.method_5("ckbTuDongXoaUid");
			A4897230.Checked = gclass8_0.method_5("ckbAddFriendApi");
			D9A623AD.Value = gclass8_0.method_4("nudTimesWarning", 1);
			C1BECCB9.Checked = gclass8_0.method_4("cbbFacebookWeb") == 1;
		}
		catch
		{
		}
		method_0();
	}

	private void method_0()
	{
		ckbTuongTac_CheckedChanged(null, null);
		method_2(null, null);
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
		List<string> list_ = txtUid.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách uid cần kết bạn!", 3);
			return;
		}
		gclass8_0.method_6("nudSoLuongFrom", E715F9BE.Value);
		gclass8_0.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gclass8_0.method_6("nudDelayFrom", nudDelayFrom.Value);
		gclass8_0.method_6("nudDelayTo", nudDelayTo.Value);
		gclass8_0.method_6("ckbKetBanTrungNhau", ckbTuDongXoaUid.Checked);
		gclass8_0.method_6("txtUid", txtUid.Text.Trim());
		gclass8_0.method_6("ckbTuongTac", ckbTuongTac.Checked);
		gclass8_0.method_6("ckbTuDongXoaUid", ckbTuDongXoaUid.Checked);
		gclass8_0.method_6("ckbAddFriendApi", A4897230.Checked);
		gclass8_0.method_6("nudTimesWarning", D9A623AD.Value);
		gclass8_0.method_6("cbbFacebookWeb", C1BECCB9.Checked ? 1 : 0);
		string text2 = gclass8_0.method_10();
		if (DA26F78F == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(DE8CBA8B, text, string_0, text2))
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CF31DC13_Paint(object sender, PaintEventArgs e)
	{
		if (CF31DC13.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, CF31DC13.ClientSize.Width - num, CF31DC13.ClientSize.Height - num));
		}
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void txtUid_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, D2A5FD82);
	}

	private void ckbTuongTac_CheckedChanged(object sender, EventArgs e)
	{
		BCA31DB6.Enabled = ckbTuongTac.Checked;
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void BCA31DB6_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(F309DDA6, this);
	}

	protected override void Dispose(bool B28D0F1A)
	{
		if (B28D0F1A && DCA8AA8E != null)
		{
			DCA8AA8E.Dispose();
		}
		base.Dispose(B28D0F1A);
	}

	private void InitializeComponent()
	{
		DCA8AA8E = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDKetBanTepUid));
		AC0FB12A = new Bunifu.Framework.UI.BunifuDragControl(DCA8AA8E);
		C7AA38B8 = new Bunifu.Framework.UI.BunifuCustomLabel();
		DC3A299F = new Bunifu.Framework.UI.BunifuDragControl(DCA8AA8E);
		E735C428 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		CF31DC13 = new System.Windows.Forms.Panel();
		plUid = new System.Windows.Forms.Panel();
		D2A5FD82 = new System.Windows.Forms.Label();
		ckbTuDongXoaUid = new System.Windows.Forms.CheckBox();
		txtUid = new System.Windows.Forms.RichTextBox();
		BCA31DB6 = new System.Windows.Forms.LinkLabel();
		D9A623AD = new System.Windows.Forms.NumericUpDown();
		F0A7F28F = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		ckbTuongTac = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		E715F9BE = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		BAAB7808 = new System.Windows.Forms.Label();
		EF3DC425 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C1BECCB9 = new System.Windows.Forms.CheckBox();
		A4897230 = new System.Windows.Forms.CheckBox();
		D58D021B = new System.Windows.Forms.ToolTip(DCA8AA8E);
		E735C428.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		CF31DC13.SuspendLayout();
		plUid.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D9A623AD).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)E715F9BE).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		AC0FB12A.Fixed = true;
		AC0FB12A.Horizontal = true;
		AC0FB12A.TargetControl = C7AA38B8;
		AC0FB12A.Vertical = true;
		C7AA38B8.BackColor = System.Drawing.Color.Transparent;
		C7AA38B8.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C7AA38B8.Dock = System.Windows.Forms.DockStyle.Fill;
		C7AA38B8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C7AA38B8.ForeColor = System.Drawing.Color.Black;
		C7AA38B8.Location = new System.Drawing.Point(0, 0);
		C7AA38B8.Name = "bunifuCustomLabel1";
		C7AA38B8.Size = new System.Drawing.Size(569, 31);
		C7AA38B8.TabIndex = 12;
		C7AA38B8.Text = "Cấu hình Kết bạn theo tệp UID";
		C7AA38B8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		DC3A299F.Fixed = true;
		DC3A299F.Horizontal = true;
		DC3A299F.TargetControl = E735C428;
		DC3A299F.Vertical = true;
		E735C428.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E735C428.BackColor = System.Drawing.Color.White;
		E735C428.Controls.Add(button1);
		E735C428.Controls.Add(pictureBox1);
		E735C428.Controls.Add(C7AA38B8);
		E735C428.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E735C428.Location = new System.Drawing.Point(0, 3);
		E735C428.Name = "pnlHeader";
		E735C428.Size = new System.Drawing.Size(569, 31);
		E735C428.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(538, 1);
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
		CF31DC13.BackColor = System.Drawing.Color.White;
		CF31DC13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		CF31DC13.Controls.Add(plUid);
		CF31DC13.Controls.Add(BCA31DB6);
		CF31DC13.Controls.Add(D9A623AD);
		CF31DC13.Controls.Add(F0A7F28F);
		CF31DC13.Controls.Add(label8);
		CF31DC13.Controls.Add(ckbTuongTac);
		CF31DC13.Controls.Add(nudDelayTo);
		CF31DC13.Controls.Add(nudDelayFrom);
		CF31DC13.Controls.Add(label7);
		CF31DC13.Controls.Add(label5);
		CF31DC13.Controls.Add(nudSoLuongTo);
		CF31DC13.Controls.Add(E715F9BE);
		CF31DC13.Controls.Add(txtTenHanhDong);
		CF31DC13.Controls.Add(label3);
		CF31DC13.Controls.Add(BAAB7808);
		CF31DC13.Controls.Add(EF3DC425);
		CF31DC13.Controls.Add(btnCancel);
		CF31DC13.Controls.Add(btnAdd);
		CF31DC13.Controls.Add(bunifuCards1);
		CF31DC13.Controls.Add(C1BECCB9);
		CF31DC13.Controls.Add(A4897230);
		CF31DC13.Cursor = System.Windows.Forms.Cursors.Arrow;
		CF31DC13.Dock = System.Windows.Forms.DockStyle.Fill;
		CF31DC13.Location = new System.Drawing.Point(0, 0);
		CF31DC13.Name = "panel1";
		CF31DC13.Size = new System.Drawing.Size(572, 495);
		CF31DC13.TabIndex = 0;
		CF31DC13.Paint += new System.Windows.Forms.PaintEventHandler(CF31DC13_Paint);
		plUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plUid.Controls.Add(D2A5FD82);
		plUid.Controls.Add(ckbTuDongXoaUid);
		plUid.Controls.Add(txtUid);
		plUid.Location = new System.Drawing.Point(28, 136);
		plUid.Name = "plUid";
		plUid.Size = new System.Drawing.Size(255, 305);
		plUid.TabIndex = 195;
		D2A5FD82.AutoSize = true;
		D2A5FD82.Location = new System.Drawing.Point(1, 4);
		D2A5FD82.Name = "lblUid";
		D2A5FD82.Size = new System.Drawing.Size(114, 16);
		D2A5FD82.TabIndex = 0;
		D2A5FD82.Text = "Danh sa\u0301ch Uid (0):";
		ckbTuDongXoaUid.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		ckbTuDongXoaUid.AutoSize = true;
		ckbTuDongXoaUid.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoaUid.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongXoaUid.Location = new System.Drawing.Point(5, 280);
		ckbTuDongXoaUid.Name = "ckbTuDongXoaUid";
		ckbTuDongXoaUid.Size = new System.Drawing.Size(170, 20);
		ckbTuDongXoaUid.TabIndex = 113;
		ckbTuDongXoaUid.Text = "Tư\u0323 đô\u0323ng xo\u0301a Uid đa\u0303 dùng";
		ckbTuDongXoaUid.UseVisualStyleBackColor = true;
		txtUid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUid.Location = new System.Drawing.Point(5, 23);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(243, 255);
		txtUid.TabIndex = 114;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(txtUid_TextChanged);
		BCA31DB6.AutoSize = true;
		BCA31DB6.Cursor = System.Windows.Forms.Cursors.Hand;
		BCA31DB6.Location = new System.Drawing.Point(500, 133);
		BCA31DB6.Name = "lblCaiDat";
		BCA31DB6.Size = new System.Drawing.Size(47, 16);
		BCA31DB6.TabIndex = 194;
		BCA31DB6.TabStop = true;
		BCA31DB6.Text = "Cài đặt";
		BCA31DB6.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(BCA31DB6_LinkClicked);
		D9A623AD.Location = new System.Drawing.Point(456, 153);
		D9A623AD.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D9A623AD.Name = "nudTimesWarning";
		D9A623AD.Size = new System.Drawing.Size(43, 23);
		D9A623AD.TabIndex = 117;
		F0A7F28F.AutoSize = true;
		F0A7F28F.Location = new System.Drawing.Point(502, 155);
		F0A7F28F.Name = "label9";
		F0A7F28F.Size = new System.Drawing.Size(24, 16);
		F0A7F28F.TabIndex = 119;
		F0A7F28F.Text = "lần";
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(314, 155);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(136, 16);
		label8.TabIndex = 118;
		label8.Text = "Dừng khi Fb cảnh báo:";
		ckbTuongTac.AutoSize = true;
		ckbTuongTac.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuongTac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuongTac.Location = new System.Drawing.Point(317, 132);
		ckbTuongTac.Name = "ckbTuongTac";
		ckbTuongTac.Size = new System.Drawing.Size(184, 20);
		ckbTuongTac.TabIndex = 115;
		ckbTuongTac.Text = "Tương tác trước khi kết bạn";
		ckbTuongTac.UseVisualStyleBackColor = true;
		ckbTuongTac.CheckedChanged += new System.EventHandler(ckbTuongTac_CheckedChanged);
		nudDelayTo.Location = new System.Drawing.Point(227, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(130, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(192, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(25, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 44;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		nudSoLuongTo.Location = new System.Drawing.Point(227, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		E715F9BE.Location = new System.Drawing.Point(130, 78);
		E715F9BE.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E715F9BE.Name = "nudSoLuongFrom";
		E715F9BE.Size = new System.Drawing.Size(56, 23);
		E715F9BE.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(130, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(192, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BAAB7808.AutoSize = true;
		BAAB7808.Location = new System.Drawing.Point(25, 80);
		BAAB7808.Name = "label2";
		BAAB7808.Size = new System.Drawing.Size(88, 16);
		BAAB7808.TabIndex = 32;
		BAAB7808.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		EF3DC425.AutoSize = true;
		EF3DC425.Location = new System.Drawing.Point(25, 52);
		EF3DC425.Name = "label1";
		EF3DC425.Size = new System.Drawing.Size(98, 16);
		EF3DC425.TabIndex = 31;
		EF3DC425.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(292, 453);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(185, 453);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(E735C428);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(569, 37);
		bunifuCards1.TabIndex = 28;
		C1BECCB9.AutoSize = true;
		C1BECCB9.Cursor = System.Windows.Forms.Cursors.Hand;
		C1BECCB9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C1BECCB9.Location = new System.Drawing.Point(317, 179);
		C1BECCB9.Name = "ckbUuTienWWW";
		C1BECCB9.Size = new System.Drawing.Size(163, 20);
		C1BECCB9.TabIndex = 113;
		C1BECCB9.Text = "Ưu tiên chạy bằng www";
		C1BECCB9.UseVisualStyleBackColor = true;
		A4897230.AutoSize = true;
		A4897230.Cursor = System.Windows.Forms.Cursors.Hand;
		A4897230.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A4897230.Location = new System.Drawing.Point(317, 205);
		A4897230.Name = "ckbAddFriendApi";
		A4897230.Size = new System.Drawing.Size(99, 20);
		A4897230.TabIndex = 113;
		A4897230.Text = "Run API (ẩn)";
		A4897230.UseVisualStyleBackColor = true;
		D58D021B.AutomaticDelay = 0;
		D58D021B.AutoPopDelay = 0;
		D58D021B.InitialDelay = 0;
		D58D021B.ReshowDelay = 0;
		D58D021B.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(572, 495);
		base.Controls.Add(CF31DC13);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKetBanTepUid";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F09BD21F);
		E735C428.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		CF31DC13.ResumeLayout(false);
		CF31DC13.PerformLayout();
		plUid.ResumeLayout(false);
		plUid.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D9A623AD).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)E715F9BE).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
