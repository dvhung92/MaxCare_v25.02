using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class ucTuongTacProfile : UserControl
{
	internal GClass8 gclass8_0;

	internal List<CheckBox> list_0;

	internal IContainer B2389CB6 = null;

	internal Panel plCommentText;

	internal CheckBox E789572F;

	internal Button F5A89F1B;

	internal LinkLabel linkLabel1;

	internal Panel panel3;

	internal RadioButton F43D29AA;

	internal RadioButton rbCommentNgauNhien;

	internal Label label13;

	internal Label label8;

	internal RichTextBox A7A09A87;

	internal Label F2BB3FBE;

	internal Label A02E3F8F;

	internal Panel plCommentImage;

	internal TextBox txtTTPImagePath;

	internal Label D71ACC91;

	internal CheckBox ckbTTPCommentImage;

	internal CheckBox DCAEB830;

	internal CheckBox D12568AD;

	internal CheckBox ckbTTPInteract;

	internal ComboBox cbbTTPTuyChonNoiDung;

	internal Panel C8B29E3F;

	internal CheckBox F5840B1D;

	internal CheckBox ckbBuon;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox A017571D;

	internal CheckBox DF8FCDAE;

	internal CheckBox ckbLike;

	internal Panel E1255BBF;

	internal RadioButton radioButton3;

	internal RadioButton radioButton4;

	internal Label label26;

	internal Button btnSave;

	internal Button F2211C90;

	internal Label B1167001;

	internal NumericUpDown nudTTPDelayTo;

	internal NumericUpDown nudTTPSoLuongTo;

	internal NumericUpDown nudTTPDelayFrom;

	internal NumericUpDown BA87FF0F;

	internal Label label3;

	internal Label label5;

	internal Label label1;

	public ucTuongTacProfile(GClass8 gclass8_1)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		gclass8_0 = gclass8_1;
		list_0 = new List<CheckBox> { ckbLike, DF8FCDAE, A017571D, ckbHaha, ckbWow, ckbBuon, F5840B1D };
		method_0();
	}

	private void A7A09A87_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(A7A09A87, A02E3F8F, cbbTTPTuyChonNoiDung.SelectedIndex);
	}

	private void method_0()
	{
		List<string> list = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTTPTuyChonNoiDung, list);
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void F5A89F1B_Click(object sender, EventArgs e)
	{
		if (cbbTTPTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		A7A09A87.Focus();
	}

	private void C6927C3E(object sender, EventArgs e)
	{
		C8B29E3F.Enabled = ckbTTPInteract.Checked;
	}

	private void DCAEB830_CheckedChanged(object sender, EventArgs e)
	{
		plCommentText.Enabled = DCAEB830.Checked;
	}

	private void ckbTTPCommentImage_CheckedChanged(object sender, EventArgs e)
	{
		plCommentImage.Enabled = ckbTTPCommentImage.Checked;
	}

	private void F2211C90_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void EFADD0A0(object sender, EventArgs e)
	{
		method_1();
		C6927C3E(null, null);
		DCAEB830_CheckedChanged(null, null);
		ckbTTPCommentImage_CheckedChanged(null, null);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		method_2();
		Hide();
	}

	private void method_1()
	{
		BA87FF0F.Value = gclass8_0.method_4("nudTTPSoLuongFrom", 1);
		nudTTPSoLuongTo.Value = gclass8_0.method_4("nudTTPSoLuongTo", 1);
		nudTTPDelayFrom.Value = gclass8_0.method_4("nudTTPDelayFrom", 3);
		nudTTPDelayTo.Value = gclass8_0.method_4("nudTTPDelayTo", 5);
		ckbTTPInteract.Checked = gclass8_0.method_5("ckbTTPInteract");
		string text = gclass8_0.method_1("TTPtypeReaction", "0");
		for (int i = 0; i < list_0.Count; i++)
		{
			list_0[i].Checked = text.Split('|').Contains(i.ToString());
		}
		DCAEB830.Checked = gclass8_0.method_5("ckbTTPCommentText");
		A7A09A87.Text = gclass8_0.method_1("txtTTPComment");
		cbbTTPTuyChonNoiDung.SelectedIndex = gclass8_0.method_4("cbbTTPTuyChonNoiDung");
		ckbTTPCommentImage.Checked = gclass8_0.method_5("ckbTTPCommentImage");
		txtTTPImagePath.Text = gclass8_0.method_1("txtTTPImagePath");
		D12568AD.Checked = gclass8_0.method_5("ckbTTPShareWall");
	}

	private void method_2()
	{
		gclass8_0.method_6("nudTTPSoLuongFrom", BA87FF0F.Value);
		gclass8_0.method_6("nudTTPSoLuongTo", nudTTPSoLuongTo.Value);
		gclass8_0.method_6("nudTTPDelayFrom", nudTTPDelayFrom.Value);
		gclass8_0.method_6("nudTTPDelayTo", nudTTPDelayTo.Value);
		gclass8_0.method_6("ckbTTPInteract", ckbTTPInteract.Checked);
		string text = "";
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].Checked)
			{
				text = text + i + "|";
			}
		}
		gclass8_0.method_6("TTPtypeReaction", text.TrimEnd('|'));
		gclass8_0.method_6("ckbTTPCommentText", DCAEB830.Checked);
		gclass8_0.method_6("txtTTPComment", A7A09A87.Text);
		gclass8_0.method_6("cbbTTPTuyChonNoiDung", cbbTTPTuyChonNoiDung.SelectedIndex);
		gclass8_0.method_6("ckbTTPCommentImage", ckbTTPCommentImage.Checked);
		gclass8_0.method_6("txtTTPImagePath", txtTTPImagePath.Text);
		gclass8_0.method_6("ckbTTPShareWall", D12568AD.Checked);
	}

	private void A61AD132(object sender, EventArgs e)
	{
		GClass6.D39C10A0(A7A09A87, A02E3F8F, cbbTTPTuyChonNoiDung.SelectedIndex);
	}

	private void ucTuongTacProfile_VisibleChanged(object sender, EventArgs e)
	{
		if (base.Visible)
		{
			method_1();
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && B2389CB6 != null)
		{
			B2389CB6.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		plCommentText = new System.Windows.Forms.Panel();
		cbbTTPTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		E789572F = new System.Windows.Forms.CheckBox();
		F5A89F1B = new System.Windows.Forms.Button();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		panel3 = new System.Windows.Forms.Panel();
		F43D29AA = new System.Windows.Forms.RadioButton();
		rbCommentNgauNhien = new System.Windows.Forms.RadioButton();
		label13 = new System.Windows.Forms.Label();
		A7A09A87 = new System.Windows.Forms.RichTextBox();
		F2BB3FBE = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		A02E3F8F = new System.Windows.Forms.Label();
		plCommentImage = new System.Windows.Forms.Panel();
		txtTTPImagePath = new System.Windows.Forms.TextBox();
		D71ACC91 = new System.Windows.Forms.Label();
		ckbTTPCommentImage = new System.Windows.Forms.CheckBox();
		DCAEB830 = new System.Windows.Forms.CheckBox();
		D12568AD = new System.Windows.Forms.CheckBox();
		ckbTTPInteract = new System.Windows.Forms.CheckBox();
		C8B29E3F = new System.Windows.Forms.Panel();
		F5840B1D = new System.Windows.Forms.CheckBox();
		ckbBuon = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		A017571D = new System.Windows.Forms.CheckBox();
		DF8FCDAE = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		E1255BBF = new System.Windows.Forms.Panel();
		radioButton3 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		label26 = new System.Windows.Forms.Label();
		btnSave = new System.Windows.Forms.Button();
		F2211C90 = new System.Windows.Forms.Button();
		B1167001 = new System.Windows.Forms.Label();
		nudTTPDelayTo = new System.Windows.Forms.NumericUpDown();
		nudTTPSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudTTPDelayFrom = new System.Windows.Forms.NumericUpDown();
		BA87FF0F = new System.Windows.Forms.NumericUpDown();
		label3 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		plCommentText.SuspendLayout();
		panel3.SuspendLayout();
		plCommentImage.SuspendLayout();
		C8B29E3F.SuspendLayout();
		E1255BBF.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudTTPDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTTPSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTTPDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)BA87FF0F).BeginInit();
		SuspendLayout();
		plCommentText.Anchor = System.Windows.Forms.AnchorStyles.None;
		plCommentText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentText.Controls.Add(cbbTTPTuyChonNoiDung);
		plCommentText.Controls.Add(E789572F);
		plCommentText.Controls.Add(F5A89F1B);
		plCommentText.Controls.Add(linkLabel1);
		plCommentText.Controls.Add(panel3);
		plCommentText.Controls.Add(label13);
		plCommentText.Controls.Add(A7A09A87);
		plCommentText.Controls.Add(F2BB3FBE);
		plCommentText.Controls.Add(label8);
		plCommentText.Controls.Add(A02E3F8F);
		plCommentText.Location = new System.Drawing.Point(39, 154);
		plCommentText.Name = "plCommentText";
		plCommentText.Size = new System.Drawing.Size(310, 184);
		plCommentText.TabIndex = 176;
		cbbTTPTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTTPTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTTPTuyChonNoiDung.FormattingEnabled = true;
		cbbTTPTuyChonNoiDung.Location = new System.Drawing.Point(82, 153);
		cbbTTPTuyChonNoiDung.Name = "cbbTTPTuyChonNoiDung";
		cbbTTPTuyChonNoiDung.Size = new System.Drawing.Size(190, 24);
		cbbTTPTuyChonNoiDung.TabIndex = 177;
		cbbTTPTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(A61AD132);
		E789572F.AutoSize = true;
		E789572F.Cursor = System.Windows.Forms.Cursors.Hand;
		E789572F.Location = new System.Drawing.Point(8, 182);
		E789572F.Name = "ckbAutoDeleteComment";
		E789572F.Size = new System.Drawing.Size(225, 20);
		E789572F.TabIndex = 176;
		E789572F.Text = "Tự động xóa nội dung đã bình luận";
		E789572F.UseVisualStyleBackColor = true;
		F5A89F1B.Cursor = System.Windows.Forms.Cursors.Hand;
		F5A89F1B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F5A89F1B.Location = new System.Drawing.Point(278, 152);
		F5A89F1B.Name = "btnHuongDanNhapNoiDung";
		F5A89F1B.Size = new System.Drawing.Size(26, 26);
		F5A89F1B.TabIndex = 173;
		F5A89F1B.Text = "?";
		F5A89F1B.UseVisualStyleBackColor = true;
		F5A89F1B.Click += new System.EventHandler(F5A89F1B_Click);
		linkLabel1.AutoSize = true;
		linkLabel1.Cursor = System.Windows.Forms.Cursors.Hand;
		linkLabel1.Location = new System.Drawing.Point(223, 129);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(81, 16);
		linkLabel1.TabIndex = 175;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "Random icon";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
		panel3.Controls.Add(F43D29AA);
		panel3.Controls.Add(rbCommentNgauNhien);
		panel3.Location = new System.Drawing.Point(66, 397);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(200, 43);
		panel3.TabIndex = 43;
		F43D29AA.AutoSize = true;
		F43D29AA.Checked = true;
		F43D29AA.Cursor = System.Windows.Forms.Cursors.Hand;
		F43D29AA.Location = new System.Drawing.Point(3, 2);
		F43D29AA.Name = "rbCommentTheoThuTu";
		F43D29AA.Size = new System.Drawing.Size(201, 20);
		F43D29AA.TabIndex = 3;
		F43D29AA.TabStop = true;
		F43D29AA.Text = "Comment theo thứ tự nội dung";
		F43D29AA.UseVisualStyleBackColor = true;
		rbCommentNgauNhien.AutoSize = true;
		rbCommentNgauNhien.Cursor = System.Windows.Forms.Cursors.Hand;
		rbCommentNgauNhien.Location = new System.Drawing.Point(3, 23);
		rbCommentNgauNhien.Name = "rbCommentNgauNhien";
		rbCommentNgauNhien.Size = new System.Drawing.Size(200, 20);
		rbCommentNgauNhien.TabIndex = 3;
		rbCommentNgauNhien.Text = "Comment ngẫu nhiên nội dung";
		rbCommentNgauNhien.UseVisualStyleBackColor = true;
		label13.AutoSize = true;
		label13.Location = new System.Drawing.Point(3, 399);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(64, 16);
		label13.TabIndex = 2;
		label13.Text = "Tùy chọn:";
		A7A09A87.Location = new System.Drawing.Point(7, 24);
		A7A09A87.Name = "txtTTPComment";
		A7A09A87.Size = new System.Drawing.Size(297, 102);
		A7A09A87.TabIndex = 1;
		A7A09A87.Text = "";
		A7A09A87.WordWrap = false;
		A7A09A87.TextChanged += new System.EventHandler(A7A09A87_TextChanged);
		F2BB3FBE.AutoSize = true;
		F2BB3FBE.Location = new System.Drawing.Point(5, 129);
		F2BB3FBE.Name = "label11";
		F2BB3FBE.Size = new System.Drawing.Size(143, 16);
		F2BB3FBE.TabIndex = 0;
		F2BB3FBE.Text = "(Spin nội dung {a|b|c})";
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(5, 156);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 2;
		label8.Text = "Tùy chọn:";
		A02E3F8F.AutoSize = true;
		A02E3F8F.Location = new System.Drawing.Point(3, 4);
		A02E3F8F.Name = "lblComment";
		A02E3F8F.Size = new System.Drawing.Size(139, 16);
		A02E3F8F.TabIndex = 0;
		A02E3F8F.Text = "Nội dung bình luận (0):";
		plCommentImage.Anchor = System.Windows.Forms.AnchorStyles.None;
		plCommentImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentImage.Controls.Add(txtTTPImagePath);
		plCommentImage.Controls.Add(D71ACC91);
		plCommentImage.Enabled = false;
		plCommentImage.Location = new System.Drawing.Point(39, 366);
		plCommentImage.Name = "plCommentImage";
		plCommentImage.Size = new System.Drawing.Size(310, 31);
		plCommentImage.TabIndex = 178;
		txtTTPImagePath.Location = new System.Drawing.Point(82, 3);
		txtTTPImagePath.Name = "txtTTPImagePath";
		txtTTPImagePath.Size = new System.Drawing.Size(222, 23);
		txtTTPImagePath.TabIndex = 155;
		D71ACC91.AutoSize = true;
		D71ACC91.Location = new System.Drawing.Point(3, 6);
		D71ACC91.Name = "label12";
		D71ACC91.Size = new System.Drawing.Size(73, 16);
		D71ACC91.TabIndex = 39;
		D71ACC91.Text = "Folder ảnh:";
		ckbTTPCommentImage.Anchor = System.Windows.Forms.AnchorStyles.None;
		ckbTTPCommentImage.AutoSize = true;
		ckbTTPCommentImage.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTTPCommentImage.Location = new System.Drawing.Point(21, 343);
		ckbTTPCommentImage.Name = "ckbTTPCommentImage";
		ckbTTPCommentImage.Size = new System.Drawing.Size(103, 20);
		ckbTTPCommentImage.TabIndex = 177;
		ckbTTPCommentImage.Text = "Bình luận ảnh";
		ckbTTPCommentImage.UseVisualStyleBackColor = true;
		ckbTTPCommentImage.CheckedChanged += new System.EventHandler(ckbTTPCommentImage_CheckedChanged);
		DCAEB830.Anchor = System.Windows.Forms.AnchorStyles.None;
		DCAEB830.AutoSize = true;
		DCAEB830.Cursor = System.Windows.Forms.Cursors.Hand;
		DCAEB830.Location = new System.Drawing.Point(21, 132);
		DCAEB830.Name = "ckbTTPCommentText";
		DCAEB830.Size = new System.Drawing.Size(127, 20);
		DCAEB830.TabIndex = 174;
		DCAEB830.Text = "Bi\u0300nh luâ\u0323n văn bản";
		DCAEB830.UseVisualStyleBackColor = true;
		DCAEB830.CheckedChanged += new System.EventHandler(DCAEB830_CheckedChanged);
		D12568AD.Anchor = System.Windows.Forms.AnchorStyles.None;
		D12568AD.AutoSize = true;
		D12568AD.Cursor = System.Windows.Forms.Cursors.Hand;
		D12568AD.Location = new System.Drawing.Point(21, 401);
		D12568AD.Name = "ckbTTPShareWall";
		D12568AD.Size = new System.Drawing.Size(143, 20);
		D12568AD.TabIndex = 170;
		D12568AD.Text = "Chia sẻ bài về tường";
		D12568AD.UseVisualStyleBackColor = true;
		ckbTTPInteract.Anchor = System.Windows.Forms.AnchorStyles.None;
		ckbTTPInteract.AutoSize = true;
		ckbTTPInteract.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTTPInteract.Location = new System.Drawing.Point(21, 73);
		ckbTTPInteract.Name = "ckbTTPInteract";
		ckbTTPInteract.Size = new System.Drawing.Size(112, 20);
		ckbTTPInteract.TabIndex = 169;
		ckbTTPInteract.Text = "Bày tỏ cảm xúc";
		ckbTTPInteract.UseVisualStyleBackColor = true;
		ckbTTPInteract.CheckedChanged += new System.EventHandler(C6927C3E);
		C8B29E3F.Anchor = System.Windows.Forms.AnchorStyles.None;
		C8B29E3F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C8B29E3F.Controls.Add(F5840B1D);
		C8B29E3F.Controls.Add(ckbBuon);
		C8B29E3F.Controls.Add(ckbWow);
		C8B29E3F.Controls.Add(ckbHaha);
		C8B29E3F.Controls.Add(A017571D);
		C8B29E3F.Controls.Add(DF8FCDAE);
		C8B29E3F.Controls.Add(ckbLike);
		C8B29E3F.Controls.Add(E1255BBF);
		C8B29E3F.Controls.Add(label26);
		C8B29E3F.Location = new System.Drawing.Point(39, 94);
		C8B29E3F.Name = "plInteract";
		C8B29E3F.Size = new System.Drawing.Size(310, 33);
		C8B29E3F.TabIndex = 179;
		F5840B1D.Cursor = System.Windows.Forms.Cursors.Hand;
		F5840B1D.Image = B912121A.DBAE2110;
		F5840B1D.Location = new System.Drawing.Point(266, 1);
		F5840B1D.Name = "ckbGian";
		F5840B1D.Size = new System.Drawing.Size(40, 30);
		F5840B1D.TabIndex = 179;
		F5840B1D.UseVisualStyleBackColor = true;
		ckbBuon.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBuon.Image = B912121A.Bitmap_174;
		ckbBuon.Location = new System.Drawing.Point(222, 1);
		ckbBuon.Name = "ckbBuon";
		ckbBuon.Size = new System.Drawing.Size(40, 30);
		ckbBuon.TabIndex = 178;
		ckbBuon.UseVisualStyleBackColor = true;
		ckbWow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWow.Image = B912121A.A10FE43A;
		ckbWow.Location = new System.Drawing.Point(178, 1);
		ckbWow.Name = "ckbWow";
		ckbWow.Size = new System.Drawing.Size(40, 30);
		ckbWow.TabIndex = 177;
		ckbWow.UseVisualStyleBackColor = true;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Image = B912121A.Bitmap_37;
		ckbHaha.Location = new System.Drawing.Point(134, 1);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(40, 30);
		ckbHaha.TabIndex = 176;
		ckbHaha.UseVisualStyleBackColor = true;
		A017571D.Cursor = System.Windows.Forms.Cursors.Hand;
		A017571D.Image = B912121A.Bitmap_12;
		A017571D.Location = new System.Drawing.Point(90, 1);
		A017571D.Name = "ckbThuong";
		A017571D.Size = new System.Drawing.Size(40, 30);
		A017571D.TabIndex = 175;
		A017571D.UseVisualStyleBackColor = true;
		DF8FCDAE.Cursor = System.Windows.Forms.Cursors.Hand;
		DF8FCDAE.Image = B912121A.F739D11D;
		DF8FCDAE.Location = new System.Drawing.Point(46, 1);
		DF8FCDAE.Name = "ckbTym";
		DF8FCDAE.Size = new System.Drawing.Size(40, 30);
		DF8FCDAE.TabIndex = 174;
		DF8FCDAE.UseVisualStyleBackColor = true;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Image = B912121A.Bitmap_158;
		ckbLike.Location = new System.Drawing.Point(2, 1);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(40, 30);
		ckbLike.TabIndex = 173;
		ckbLike.UseVisualStyleBackColor = true;
		E1255BBF.Controls.Add(radioButton3);
		E1255BBF.Controls.Add(radioButton4);
		E1255BBF.Location = new System.Drawing.Point(67, 300);
		E1255BBF.Name = "panel7";
		E1255BBF.Size = new System.Drawing.Size(200, 43);
		E1255BBF.TabIndex = 43;
		radioButton3.AutoSize = true;
		radioButton3.Checked = true;
		radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton3.Location = new System.Drawing.Point(3, 2);
		radioButton3.Name = "radioButton3";
		radioButton3.Size = new System.Drawing.Size(201, 20);
		radioButton3.TabIndex = 3;
		radioButton3.TabStop = true;
		radioButton3.Text = "Comment theo thứ tự nội dung";
		radioButton3.UseVisualStyleBackColor = true;
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Location = new System.Drawing.Point(3, 23);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(200, 20);
		radioButton4.TabIndex = 3;
		radioButton4.Text = "Comment ngẫu nhiên nội dung";
		radioButton4.UseVisualStyleBackColor = true;
		label26.AutoSize = true;
		label26.Location = new System.Drawing.Point(4, 302);
		label26.Name = "label26";
		label26.Size = new System.Drawing.Size(64, 16);
		label26.TabIndex = 2;
		label26.Text = "Tùy chọn:";
		btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(84, 433);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 180;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(btnSave_Click);
		F2211C90.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F2211C90.BackColor = System.Drawing.Color.Maroon;
		F2211C90.Cursor = System.Windows.Forms.Cursors.Hand;
		F2211C90.FlatAppearance.BorderSize = 0;
		F2211C90.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F2211C90.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F2211C90.ForeColor = System.Drawing.Color.White;
		F2211C90.Location = new System.Drawing.Point(194, 433);
		F2211C90.Name = "btnCancel";
		F2211C90.Size = new System.Drawing.Size(92, 29);
		F2211C90.TabIndex = 181;
		F2211C90.Text = "Đóng";
		F2211C90.UseVisualStyleBackColor = false;
		F2211C90.Click += new System.EventHandler(F2211C90_Click);
		B1167001.Anchor = System.Windows.Forms.AnchorStyles.None;
		B1167001.AutoSize = true;
		B1167001.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B1167001.Location = new System.Drawing.Point(18, 17);
		B1167001.Name = "label19";
		B1167001.Size = new System.Drawing.Size(72, 16);
		B1167001.TabIndex = 191;
		B1167001.Text = "Sô\u0301 ba\u0300i viết:";
		nudTTPDelayTo.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudTTPDelayTo.Location = new System.Drawing.Point(230, 44);
		nudTTPDelayTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudTTPDelayTo.Name = "nudTTPDelayTo";
		nudTTPDelayTo.Size = new System.Drawing.Size(56, 23);
		nudTTPDelayTo.TabIndex = 185;
		nudTTPSoLuongTo.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudTTPSoLuongTo.Location = new System.Drawing.Point(230, 15);
		nudTTPSoLuongTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudTTPSoLuongTo.Name = "nudTTPSoLuongTo";
		nudTTPSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudTTPSoLuongTo.TabIndex = 183;
		nudTTPDelayFrom.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudTTPDelayFrom.Location = new System.Drawing.Point(133, 44);
		nudTTPDelayFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudTTPDelayFrom.Name = "nudTTPDelayFrom";
		nudTTPDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudTTPDelayFrom.TabIndex = 184;
		BA87FF0F.Anchor = System.Windows.Forms.AnchorStyles.None;
		BA87FF0F.Location = new System.Drawing.Point(133, 15);
		BA87FF0F.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		BA87FF0F.Name = "nudTTPSoLuongFrom";
		BA87FF0F.Size = new System.Drawing.Size(56, 23);
		BA87FF0F.TabIndex = 182;
		label3.Anchor = System.Windows.Forms.AnchorStyles.None;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(195, 17);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 189;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.Anchor = System.Windows.Forms.AnchorStyles.None;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(18, 46);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(109, 16);
		label5.TabIndex = 186;
		label5.Text = "Thơ\u0300i gian chơ\u0300 (s):";
		label1.Anchor = System.Windows.Forms.AnchorStyles.None;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(195, 46);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(29, 16);
		label1.TabIndex = 189;
		label1.Text = ">";
		label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		base.Controls.Add(B1167001);
		base.Controls.Add(nudTTPDelayTo);
		base.Controls.Add(nudTTPSoLuongTo);
		base.Controls.Add(nudTTPDelayFrom);
		base.Controls.Add(BA87FF0F);
		base.Controls.Add(label1);
		base.Controls.Add(label3);
		base.Controls.Add(label5);
		base.Controls.Add(btnSave);
		base.Controls.Add(F2211C90);
		base.Controls.Add(C8B29E3F);
		base.Controls.Add(plCommentText);
		base.Controls.Add(plCommentImage);
		base.Controls.Add(ckbTTPCommentImage);
		base.Controls.Add(DCAEB830);
		base.Controls.Add(D12568AD);
		base.Controls.Add(ckbTTPInteract);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Name = "ucTuongTacProfile";
		base.Size = new System.Drawing.Size(367, 475);
		base.Load += new System.EventHandler(EFADD0A0);
		base.VisibleChanged += new System.EventHandler(ucTuongTacProfile_VisibleChanged);
		plCommentText.ResumeLayout(false);
		plCommentText.PerformLayout();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		plCommentImage.ResumeLayout(false);
		plCommentImage.PerformLayout();
		C8B29E3F.ResumeLayout(false);
		C8B29E3F.PerformLayout();
		E1255BBF.ResumeLayout(false);
		E1255BBF.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudTTPDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTTPSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTTPDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)BA87FF0F).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
