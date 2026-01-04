using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKetBanVoiBanBeCuaUid : Form
{
	internal GClass8 C8248883;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int B037F013;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel FBA49981;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox txtTenHanhDong;

	internal Label D1277301;

	internal Label label4;

	internal Label label2;

	internal Label CF0ABF2D;

	internal Button A0ADBA00;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel F40BD5A0;

	internal Button F8345402;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label lblStatus;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label6;

	internal Label label5;

	internal RichTextBox txtUid;

	internal ToolTip EB82E201;

	internal CheckBox ckbTuDongXoaUid;

	public fHDKetBanVoiBanBeCuaUid(string string_3, int int_0 = 0, string BD2A29A9 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = BD2A29A9;
		B037F013 = int_0;
		if (Class144.B6210A2D("", "HDKetBanVoiBanBeCuaUid").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDKetBanVoiBanBeCuaUid', 'Kết bạn với bạn bè của Uid');");
		}
		string text = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanVoiBanBeCuaUid");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(BD2A29A9);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		C8248883 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDKetBanVoiBanBeCuaUid_Load(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = C8248883.method_4("nudSoLuongFrom", 3);
			nudSoLuongTo.Value = C8248883.method_4("nudSoLuongTo", 5);
			nudDelayFrom.Value = C8248883.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = C8248883.method_4("nudDelayTo", 5);
			txtUid.Text = C8248883.method_1("txtUid");
			ckbTuDongXoaUid.Checked = C8248883.method_5("ckbTuDongXoaUid");
		}
		catch
		{
		}
	}

	private void FD3AC603(object sender, EventArgs e)
	{
		Close();
	}

	private void C4AB8A2C(object sender, EventArgs e)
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
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách uid!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtUid", txtUid.Text.Trim());
		gClass.method_6("ckbTuDongXoaUid", ckbTuDongXoaUid.Checked);
		string d9A = gClass.method_10();
		if (B037F013 == 0)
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

	private void A39D06BD(object sender, EventArgs e)
	{
		Close();
	}

	private void FBA49981_Paint(object sender, PaintEventArgs e)
	{
		if (FBA49981.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, FBA49981.ClientSize.Width - num, FBA49981.ClientSize.Height - num));
		}
	}

	private void txtUid_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, lblStatus);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDKetBanVoiBanBeCuaUid));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		F40BD5A0 = new System.Windows.Forms.Panel();
		F8345402 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		FBA49981 = new System.Windows.Forms.Panel();
		ckbTuDongXoaUid = new System.Windows.Forms.CheckBox();
		txtUid = new System.Windows.Forms.RichTextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		lblStatus = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		D1277301 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		CF0ABF2D = new System.Windows.Forms.Label();
		A0ADBA00 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		EB82E201 = new System.Windows.Forms.ToolTip(icontainer_0);
		F40BD5A0.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		FBA49981.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Kết bạn với bạn bè của Uid";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = F40BD5A0;
		bunifuDragControl_1.Vertical = true;
		F40BD5A0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F40BD5A0.BackColor = System.Drawing.Color.White;
		F40BD5A0.Controls.Add(F8345402);
		F40BD5A0.Controls.Add(pictureBox1);
		F40BD5A0.Controls.Add(bunifuCustomLabel1);
		F40BD5A0.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F40BD5A0.Location = new System.Drawing.Point(0, 3);
		F40BD5A0.Name = "pnlHeader";
		F40BD5A0.Size = new System.Drawing.Size(359, 31);
		F40BD5A0.TabIndex = 9;
		F8345402.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F8345402.Cursor = System.Windows.Forms.Cursors.Hand;
		F8345402.FlatAppearance.BorderSize = 0;
		F8345402.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F8345402.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F8345402.ForeColor = System.Drawing.Color.White;
		F8345402.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		F8345402.Location = new System.Drawing.Point(328, 1);
		F8345402.Name = "button1";
		F8345402.Size = new System.Drawing.Size(30, 30);
		F8345402.TabIndex = 77;
		F8345402.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F8345402.UseVisualStyleBackColor = true;
		F8345402.Click += new System.EventHandler(FD3AC603);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		FBA49981.BackColor = System.Drawing.Color.White;
		FBA49981.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FBA49981.Controls.Add(ckbTuDongXoaUid);
		FBA49981.Controls.Add(txtUid);
		FBA49981.Controls.Add(nudDelayTo);
		FBA49981.Controls.Add(lblStatus);
		FBA49981.Controls.Add(nudDelayFrom);
		FBA49981.Controls.Add(label7);
		FBA49981.Controls.Add(label6);
		FBA49981.Controls.Add(label5);
		FBA49981.Controls.Add(nudSoLuongTo);
		FBA49981.Controls.Add(nudSoLuongFrom);
		FBA49981.Controls.Add(txtTenHanhDong);
		FBA49981.Controls.Add(D1277301);
		FBA49981.Controls.Add(label4);
		FBA49981.Controls.Add(label2);
		FBA49981.Controls.Add(CF0ABF2D);
		FBA49981.Controls.Add(A0ADBA00);
		FBA49981.Controls.Add(btnAdd);
		FBA49981.Controls.Add(bunifuCards1);
		FBA49981.Cursor = System.Windows.Forms.Cursors.Arrow;
		FBA49981.Dock = System.Windows.Forms.DockStyle.Fill;
		FBA49981.Location = new System.Drawing.Point(0, 0);
		FBA49981.Name = "panel1";
		FBA49981.Size = new System.Drawing.Size(362, 383);
		FBA49981.TabIndex = 0;
		FBA49981.Paint += new System.Windows.Forms.PaintEventHandler(FBA49981_Paint);
		ckbTuDongXoaUid.AutoSize = true;
		ckbTuDongXoaUid.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoaUid.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongXoaUid.Location = new System.Drawing.Point(30, 300);
		ckbTuDongXoaUid.Name = "ckbTuDongXoaUid";
		ckbTuDongXoaUid.Size = new System.Drawing.Size(170, 20);
		ckbTuDongXoaUid.TabIndex = 115;
		ckbTuDongXoaUid.Text = "Tư\u0323 đô\u0323ng xo\u0301a Uid đa\u0303 dùng";
		ckbTuDongXoaUid.UseVisualStyleBackColor = true;
		txtUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUid.Location = new System.Drawing.Point(31, 159);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(295, 136);
		txtUid.TabIndex = 114;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(txtUid_TextChanged);
		nudDelayTo.Location = new System.Drawing.Point(229, 111);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(27, 139);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(114, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Danh sa\u0301ch Uid (0):";
		nudDelayFrom.Location = new System.Drawing.Point(132, 111);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.AutoSize = true;
		label7.Location = new System.Drawing.Point(194, 113);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(28, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(290, 113);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 113);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		nudSoLuongTo.Location = new System.Drawing.Point(229, 80);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 80);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		D1277301.AutoSize = true;
		D1277301.Location = new System.Drawing.Point(194, 82);
		D1277301.Name = "label3";
		D1277301.Size = new System.Drawing.Size(28, 16);
		D1277301.TabIndex = 37;
		D1277301.Text = "đê\u0301n";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(290, 82);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(28, 16);
		label4.TabIndex = 35;
		label4.Text = "ba\u0323n";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 82);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(88, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		CF0ABF2D.AutoSize = true;
		CF0ABF2D.Location = new System.Drawing.Point(27, 52);
		CF0ABF2D.Name = "label1";
		CF0ABF2D.Size = new System.Drawing.Size(98, 16);
		CF0ABF2D.TabIndex = 31;
		CF0ABF2D.Text = "Tên ha\u0300nh đô\u0323ng:";
		A0ADBA00.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A0ADBA00.BackColor = System.Drawing.Color.Maroon;
		A0ADBA00.Cursor = System.Windows.Forms.Cursors.Hand;
		A0ADBA00.FlatAppearance.BorderSize = 0;
		A0ADBA00.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A0ADBA00.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A0ADBA00.ForeColor = System.Drawing.Color.White;
		A0ADBA00.Location = new System.Drawing.Point(190, 337);
		A0ADBA00.Name = "btnCancel";
		A0ADBA00.Size = new System.Drawing.Size(92, 29);
		A0ADBA00.TabIndex = 7;
		A0ADBA00.Text = "Đóng";
		A0ADBA00.UseVisualStyleBackColor = false;
		A0ADBA00.Click += new System.EventHandler(A39D06BD);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(83, 337);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C4AB8A2C);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(F40BD5A0);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		EB82E201.AutomaticDelay = 0;
		EB82E201.AutoPopDelay = 0;
		EB82E201.InitialDelay = 0;
		EB82E201.ReshowDelay = 0;
		EB82E201.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 383);
		base.Controls.Add(FBA49981);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKetBanVoiBanBeCuaUid";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDKetBanVoiBanBeCuaUid_Load);
		F40BD5A0.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		FBA49981.ResumeLayout(false);
		FBA49981.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
