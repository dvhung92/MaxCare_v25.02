using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fHDReviewPage : Form
{
	internal JObject jobject_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer CFBD1ABC = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown D4256335;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox txtTenHanhDong;

	internal Label label3;

	internal Label label4;

	internal Label label2;

	internal Label A7030E23;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards EB28FABE;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel E53C7B3B;

	internal Label AE2E0982;

	internal Label E62EDF89;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label C7321687;

	internal Label label5;

	internal RichTextBox FCA81284;

	internal CheckBox ckbTuDongXoaUid;

	internal ToolTip toolTip_0;

	internal Panel plTuongTacComment;

	internal TextBox txtComment;

	internal Label lblStatusComment;

	internal Label label17;

	internal RadioButton rbNo;

	internal RadioButton rbYes;

	internal Label D2936C3F;

	public fHDReviewPage(string CC92BF30, int int_1 = 0, string EE20F206 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = CC92BF30;
		string_2 = EE20F206;
		int_0 = int_1;
		string json = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanTepUid");
			json = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(EE20F206);
			json = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		jobject_0 = JObject.Parse(json);
		GClass18.smethod_3(this);
	}

	private void A68FA039()
	{
		GClass18.smethod_0(E53C7B3B);
		GClass18.smethod_0(A7030E23);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(label4);
		GClass18.smethod_0(label5);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(C7321687);
		GClass18.smethod_0(E62EDF89);
		GClass18.smethod_0(AE2E0982);
		GClass18.smethod_0(ckbTuDongXoaUid);
		GClass18.smethod_0(lblStatusComment);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void BF295424(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = Convert.ToInt32(jobject_0["nudSoLuongFrom"]);
			D4256335.Value = Convert.ToInt32(jobject_0["nudSoLuongTo"]);
			nudDelayFrom.Value = Convert.ToInt32(jobject_0["nudDelayFrom"]);
			nudDelayTo.Value = Convert.ToInt32(jobject_0["nudDelayTo"]);
			if (Convert.ToInt32(jobject_0["typeReview"]) == 0)
			{
				rbNo.Checked = true;
			}
			else
			{
				rbYes.Checked = true;
			}
			FCA81284.Text = jobject_0["txtUid"]!.ToString();
			ckbTuDongXoaUid.Checked = Convert.ToBoolean(jobject_0["ckbTuDongXoaUid"]);
			txtComment.Text = jobject_0["txtComment"]!.ToString();
		}
		catch
		{
		}
		method_0();
	}

	private void method_0()
	{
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
		List<string> list_ = FCA81284.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách Id page cần đánh giá!", 3);
			return;
		}
		list_ = txtComment.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p nội dung đánh giá!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", D4256335.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		int num = 0;
		if (rbYes.Checked)
		{
			num = 1;
		}
		gClass.method_6("type", num);
		gClass.method_6("txtUid", FCA81284.Text.Trim());
		gClass.method_6("txtComment", txtComment.Text.Trim());
		gClass.method_6("ckbTuDongXoaUid", ckbTuDongXoaUid.Checked);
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

	private void F7B6958B(object sender, EventArgs e)
	{
		Close();
	}

	private void C62C9C3C(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void FCA81284_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = FCA81284.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E62EDF89.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch Id cần đánh giá ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void C6366B2B(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtComment.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblStatusComment.Text = string.Format(GClass18.EB2AF72C("Nội dung đánh giá ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void method_2(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	protected override void Dispose(bool CC85A399)
	{
		if (CC85A399 && CFBD1ABC != null)
		{
			CFBD1ABC.Dispose();
		}
		base.Dispose(CC85A399);
	}

	private void InitializeComponent()
	{
		CFBD1ABC = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDReviewPage));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(CFBD1ABC);
		E53C7B3B = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(CFBD1ABC);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		rbNo = new System.Windows.Forms.RadioButton();
		rbYes = new System.Windows.Forms.RadioButton();
		D2936C3F = new System.Windows.Forms.Label();
		plTuongTacComment = new System.Windows.Forms.Panel();
		label17 = new System.Windows.Forms.Label();
		txtComment = new System.Windows.Forms.TextBox();
		lblStatusComment = new System.Windows.Forms.Label();
		FCA81284 = new System.Windows.Forms.RichTextBox();
		ckbTuDongXoaUid = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		AE2E0982 = new System.Windows.Forms.Label();
		E62EDF89 = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		C7321687 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		D4256335 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		A7030E23 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		EB28FABE = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(CFBD1ABC);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plTuongTacComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)D4256335).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		EB28FABE.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = E53C7B3B;
		bunifuDragControl_0.Vertical = true;
		E53C7B3B.BackColor = System.Drawing.Color.Transparent;
		E53C7B3B.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E53C7B3B.Dock = System.Windows.Forms.DockStyle.Fill;
		E53C7B3B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E53C7B3B.ForeColor = System.Drawing.Color.Black;
		E53C7B3B.Location = new System.Drawing.Point(0, 0);
		E53C7B3B.Name = "bunifuCustomLabel1";
		E53C7B3B.Size = new System.Drawing.Size(687, 31);
		E53C7B3B.TabIndex = 12;
		E53C7B3B.Text = "Cấu hình Đánh giá page";
		E53C7B3B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(E53C7B3B);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(687, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(656, 1);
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
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(rbNo);
		panel1.Controls.Add(rbYes);
		panel1.Controls.Add(D2936C3F);
		panel1.Controls.Add(plTuongTacComment);
		panel1.Controls.Add(FCA81284);
		panel1.Controls.Add(ckbTuDongXoaUid);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(AE2E0982);
		panel1.Controls.Add(E62EDF89);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(C7321687);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(D4256335);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(A7030E23);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(EB28FABE);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(690, 435);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(C62C9C3C);
		rbNo.AutoSize = true;
		rbNo.Location = new System.Drawing.Point(222, 140);
		rbNo.Name = "rbNo";
		rbNo.Size = new System.Drawing.Size(60, 20);
		rbNo.TabIndex = 116;
		rbNo.TabStop = true;
		rbNo.Text = "Không";
		rbNo.UseVisualStyleBackColor = true;
		rbYes.AutoSize = true;
		rbYes.Location = new System.Drawing.Point(125, 140);
		rbYes.Name = "rbYes";
		rbYes.Size = new System.Drawing.Size(40, 20);
		rbYes.TabIndex = 116;
		rbYes.TabStop = true;
		rbYes.Text = "Có";
		rbYes.UseVisualStyleBackColor = true;
		D2936C3F.AutoSize = true;
		D2936C3F.Location = new System.Drawing.Point(24, 142);
		D2936C3F.Name = "label9";
		D2936C3F.Size = new System.Drawing.Size(56, 16);
		D2936C3F.TabIndex = 115;
		D2936C3F.Text = "Đề xuất:";
		plTuongTacComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTacComment.Controls.Add(label17);
		plTuongTacComment.Controls.Add(txtComment);
		plTuongTacComment.Controls.Add(lblStatusComment);
		plTuongTacComment.Location = new System.Drawing.Point(345, 49);
		plTuongTacComment.Name = "plTuongTacComment";
		plTuongTacComment.Size = new System.Drawing.Size(332, 297);
		plTuongTacComment.TabIndex = 93;
		label17.AutoSize = true;
		label17.Location = new System.Drawing.Point(196, 277);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(131, 16);
		label17.TabIndex = 188;
		label17.Text = "Spin content: {a|b|c}";
		txtComment.Location = new System.Drawing.Point(7, 27);
		txtComment.Multiline = true;
		txtComment.Name = "txtComment";
		txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		txtComment.Size = new System.Drawing.Size(320, 246);
		txtComment.TabIndex = 1;
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(C6366B2B);
		lblStatusComment.AutoSize = true;
		lblStatusComment.Location = new System.Drawing.Point(3, 5);
		lblStatusComment.Name = "lblStatusComment";
		lblStatusComment.Size = new System.Drawing.Size(136, 16);
		lblStatusComment.TabIndex = 0;
		lblStatusComment.Text = "Nội dung đánh giá (0):";
		FCA81284.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FCA81284.Location = new System.Drawing.Point(24, 194);
		FCA81284.Name = "txtUid";
		FCA81284.Size = new System.Drawing.Size(295, 141);
		FCA81284.TabIndex = 114;
		FCA81284.Text = "";
		FCA81284.WordWrap = false;
		FCA81284.TextChanged += new System.EventHandler(FCA81284_TextChanged);
		ckbTuDongXoaUid.AutoSize = true;
		ckbTuDongXoaUid.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoaUid.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongXoaUid.Location = new System.Drawing.Point(24, 358);
		ckbTuDongXoaUid.Name = "ckbTuDongXoaUid";
		ckbTuDongXoaUid.Size = new System.Drawing.Size(184, 20);
		ckbTuDongXoaUid.TabIndex = 113;
		ckbTuDongXoaUid.Text = "Tư\u0323 đô\u0323ng xo\u0301a Id đa\u0303 đánh giá";
		ckbTuDongXoaUid.UseVisualStyleBackColor = true;
		nudDelayTo.Location = new System.Drawing.Point(222, 111);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		AE2E0982.AutoSize = true;
		AE2E0982.Location = new System.Drawing.Point(220, 338);
		AE2E0982.Name = "label8";
		AE2E0982.Size = new System.Drawing.Size(95, 16);
		AE2E0982.TabIndex = 0;
		AE2E0982.Text = "(Mỗi Id 1 dòng)";
		E62EDF89.AutoSize = true;
		E62EDF89.Location = new System.Drawing.Point(20, 172);
		E62EDF89.Name = "lblStatus";
		E62EDF89.Size = new System.Drawing.Size(184, 16);
		E62EDF89.TabIndex = 0;
		E62EDF89.Text = "Danh sa\u0301ch Id cần đánh giá (0):";
		nudDelayFrom.Location = new System.Drawing.Point(125, 111);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Location = new System.Drawing.Point(187, 113);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C7321687.AutoSize = true;
		C7321687.Location = new System.Drawing.Point(280, 113);
		C7321687.Name = "label6";
		C7321687.Size = new System.Drawing.Size(30, 16);
		C7321687.TabIndex = 45;
		C7321687.Text = "giây";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(20, 113);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		D4256335.Location = new System.Drawing.Point(222, 80);
		D4256335.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D4256335.Name = "nudSoLuongTo";
		D4256335.Size = new System.Drawing.Size(56, 23);
		D4256335.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(125, 80);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(125, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label3.Location = new System.Drawing.Point(187, 82);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = "đê\u0301n";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(280, 82);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(35, 16);
		label4.TabIndex = 35;
		label4.Text = "page";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(20, 82);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(95, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng page:";
		A7030E23.AutoSize = true;
		A7030E23.Location = new System.Drawing.Point(20, 52);
		A7030E23.Name = "label1";
		A7030E23.Size = new System.Drawing.Size(98, 16);
		A7030E23.TabIndex = 31;
		A7030E23.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(349, 393);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F7B6958B);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(242, 393);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		EB28FABE.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EB28FABE.BackColor = System.Drawing.Color.White;
		EB28FABE.BorderRadius = 0;
		EB28FABE.BottomSahddow = true;
		EB28FABE.color = System.Drawing.Color.DarkViolet;
		EB28FABE.Controls.Add(pnlHeader);
		EB28FABE.LeftSahddow = false;
		EB28FABE.Location = new System.Drawing.Point(1, 0);
		EB28FABE.Name = "bunifuCards1";
		EB28FABE.RightSahddow = true;
		EB28FABE.ShadowDepth = 20;
		EB28FABE.Size = new System.Drawing.Size(687, 37);
		EB28FABE.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(690, 435);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDReviewPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(BF295424);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plTuongTacComment.ResumeLayout(false);
		plTuongTacComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)D4256335).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		EB28FABE.ResumeLayout(false);
		ResumeLayout(false);
	}
}
