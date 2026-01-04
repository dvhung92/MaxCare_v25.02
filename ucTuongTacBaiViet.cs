using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class ucTuongTacBaiViet : UserControl
{
	internal GClass8 gclass8_0;

	internal List<CheckBox> FFB30B8F;

	internal IContainer icontainer_0 = null;

	internal Panel plCommentText;

	internal CheckBox CE096F19;

	internal Button btnHuongDanNhapNoiDung;

	internal LinkLabel B68A3C2F;

	internal Panel B02EA712;

	internal RadioButton EC971E9E;

	internal RadioButton rbCommentNgauNhien;

	internal Label label13;

	internal Label C184FFA2;

	internal RichTextBox txtTTBVComment;

	internal Label label11;

	internal Label F8924009;

	internal Panel F5077895;

	internal TextBox F716A02C;

	internal Label label12;

	internal CheckBox AE35C9B5;

	internal CheckBox DB2CA1AB;

	internal CheckBox ckbTTBVShareWall;

	internal CheckBox A78381A3;

	internal NumericUpDown CC930086;

	internal NumericUpDown nudTTBVTimeFrom;

	internal Label label9;

	internal Label label3;

	internal ComboBox cbbTTBVTuyChonNoiDung;

	internal Panel plInteract;

	internal CheckBox C70D0FAB;

	internal CheckBox ckbBuon;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox ckbThuong;

	internal CheckBox ckbTym;

	internal CheckBox ckbLike;

	internal Panel panel7;

	internal RadioButton radioButton3;

	internal RadioButton F8B34F38;

	internal Label AD19E1BE;

	internal Button btnSave;

	internal Button B2292C06;

	internal Button btnDown;

	internal Button D91D1204;

	public ucTuongTacBaiViet(GClass8 F193C01A)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		gclass8_0 = F193C01A;
		FFB30B8F = new List<CheckBox> { ckbLike, ckbTym, ckbThuong, ckbHaha, ckbWow, ckbBuon, C70D0FAB };
		method_0();
	}

	private void txtTTBVComment_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtTTBVComment, F8924009, cbbTTBVTuyChonNoiDung.SelectedIndex);
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTTBVTuyChonNoiDung, list_);
	}

	private void B68A3C2F_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void btnHuongDanNhapNoiDung_Click(object sender, EventArgs e)
	{
		if (cbbTTBVTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtTTBVComment.Focus();
	}

	private void A78381A3_CheckedChanged(object sender, EventArgs e)
	{
		plInteract.Enabled = A78381A3.Checked;
	}

	private void EBB77238(object sender, EventArgs e)
	{
		plCommentText.Enabled = DB2CA1AB.Checked;
	}

	private void FD3B2524(object sender, EventArgs e)
	{
		F5077895.Enabled = AE35C9B5.Checked;
	}

	private void B2292C06_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		F8297323();
		Hide();
	}

	private void A3398488()
	{
		nudTTBVTimeFrom.Value = gclass8_0.method_4("nudTTBVTimeFrom", 3);
		CC930086.Value = gclass8_0.method_4("nudTTBVTimeTo", 5);
		A78381A3.Checked = gclass8_0.method_5("ckbTTBVInteract");
		string text = gclass8_0.method_1("TTBVtypeReaction", "0");
		for (int i = 0; i < FFB30B8F.Count; i++)
		{
			FFB30B8F[i].Checked = text.Split('|').Contains(i.ToString());
		}
		DB2CA1AB.Checked = gclass8_0.method_5("ckbTTBVCommentText");
		txtTTBVComment.Text = gclass8_0.method_1("txtTTBVComment");
		cbbTTBVTuyChonNoiDung.SelectedIndex = gclass8_0.method_4("cbbTTBVTuyChonNoiDung");
		CE096F19.Checked = gclass8_0.method_5("ckbTTBVAutoDeleteComment");
		AE35C9B5.Checked = gclass8_0.method_5("ckbTTBVCommentImage");
		F716A02C.Text = gclass8_0.method_1("txtTTBVImagePath");
		ckbTTBVShareWall.Checked = gclass8_0.method_5("ckbTTBVShareWall");
	}

	private void F8297323()
	{
		gclass8_0.method_6("nudTTBVTimeFrom", nudTTBVTimeFrom.Value);
		gclass8_0.method_6("nudTTBVTimeTo", CC930086.Value);
		gclass8_0.method_6("ckbTTBVInteract", A78381A3.Checked);
		string text = "";
		for (int i = 0; i < FFB30B8F.Count; i++)
		{
			if (FFB30B8F[i].Checked)
			{
				text = text + i + "|";
			}
		}
		gclass8_0.method_6("TTBVtypeReaction", text.TrimEnd('|'));
		gclass8_0.method_6("ckbTTBVCommentText", DB2CA1AB.Checked);
		gclass8_0.method_6("txtTTBVComment", txtTTBVComment.Text);
		gclass8_0.method_6("cbbTTBVTuyChonNoiDung", cbbTTBVTuyChonNoiDung.SelectedIndex);
		gclass8_0.method_6("ckbTTBVAutoDeleteComment", CE096F19.Checked);
		gclass8_0.method_6("ckbTTBVCommentImage", AE35C9B5.Checked);
		gclass8_0.method_6("txtTTBVImagePath", F716A02C.Text);
		gclass8_0.method_6("ckbTTBVShareWall", ckbTTBVShareWall.Checked);
	}

	private void B7272108(object sender, EventArgs e)
	{
		A3398488();
		A78381A3_CheckedChanged(null, null);
		EBB77238(null, null);
		FD3B2524(null, null);
	}

	private void cbbTTBVTuyChonNoiDung_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtTTBVComment, F8924009, cbbTTBVTuyChonNoiDung.SelectedIndex);
	}

	private void B890A822(object sender, EventArgs e)
	{
		if (base.Visible)
		{
			A3398488();
		}
	}

	private void D91D1204_Click(object sender, EventArgs e)
	{
		plCommentText.Height = 183;
	}

	private void btnDown_Click(object sender, EventArgs e)
	{
		plCommentText.Height = 208;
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
		plCommentText = new System.Windows.Forms.Panel();
		cbbTTBVTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		CE096F19 = new System.Windows.Forms.CheckBox();
		btnHuongDanNhapNoiDung = new System.Windows.Forms.Button();
		B68A3C2F = new System.Windows.Forms.LinkLabel();
		B02EA712 = new System.Windows.Forms.Panel();
		EC971E9E = new System.Windows.Forms.RadioButton();
		rbCommentNgauNhien = new System.Windows.Forms.RadioButton();
		label13 = new System.Windows.Forms.Label();
		txtTTBVComment = new System.Windows.Forms.RichTextBox();
		label11 = new System.Windows.Forms.Label();
		C184FFA2 = new System.Windows.Forms.Label();
		F8924009 = new System.Windows.Forms.Label();
		F5077895 = new System.Windows.Forms.Panel();
		F716A02C = new System.Windows.Forms.TextBox();
		label12 = new System.Windows.Forms.Label();
		AE35C9B5 = new System.Windows.Forms.CheckBox();
		DB2CA1AB = new System.Windows.Forms.CheckBox();
		ckbTTBVShareWall = new System.Windows.Forms.CheckBox();
		A78381A3 = new System.Windows.Forms.CheckBox();
		CC930086 = new System.Windows.Forms.NumericUpDown();
		nudTTBVTimeFrom = new System.Windows.Forms.NumericUpDown();
		label9 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		plInteract = new System.Windows.Forms.Panel();
		C70D0FAB = new System.Windows.Forms.CheckBox();
		ckbBuon = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		ckbThuong = new System.Windows.Forms.CheckBox();
		ckbTym = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		panel7 = new System.Windows.Forms.Panel();
		radioButton3 = new System.Windows.Forms.RadioButton();
		F8B34F38 = new System.Windows.Forms.RadioButton();
		AD19E1BE = new System.Windows.Forms.Label();
		btnSave = new System.Windows.Forms.Button();
		B2292C06 = new System.Windows.Forms.Button();
		btnDown = new System.Windows.Forms.Button();
		D91D1204 = new System.Windows.Forms.Button();
		plCommentText.SuspendLayout();
		B02EA712.SuspendLayout();
		F5077895.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CC930086).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTTBVTimeFrom).BeginInit();
		plInteract.SuspendLayout();
		panel7.SuspendLayout();
		SuspendLayout();
		plCommentText.Anchor = System.Windows.Forms.AnchorStyles.None;
		plCommentText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentText.Controls.Add(btnDown);
		plCommentText.Controls.Add(D91D1204);
		plCommentText.Controls.Add(cbbTTBVTuyChonNoiDung);
		plCommentText.Controls.Add(CE096F19);
		plCommentText.Controls.Add(btnHuongDanNhapNoiDung);
		plCommentText.Controls.Add(B68A3C2F);
		plCommentText.Controls.Add(B02EA712);
		plCommentText.Controls.Add(label13);
		plCommentText.Controls.Add(txtTTBVComment);
		plCommentText.Controls.Add(label11);
		plCommentText.Controls.Add(C184FFA2);
		plCommentText.Controls.Add(F8924009);
		plCommentText.Location = new System.Drawing.Point(37, 122);
		plCommentText.Name = "plCommentText";
		plCommentText.Size = new System.Drawing.Size(310, 183);
		plCommentText.TabIndex = 176;
		cbbTTBVTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTTBVTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTTBVTuyChonNoiDung.FormattingEnabled = true;
		cbbTTBVTuyChonNoiDung.Location = new System.Drawing.Point(81, 153);
		cbbTTBVTuyChonNoiDung.Name = "cbbTTBVTuyChonNoiDung";
		cbbTTBVTuyChonNoiDung.Size = new System.Drawing.Size(190, 24);
		cbbTTBVTuyChonNoiDung.TabIndex = 177;
		cbbTTBVTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(cbbTTBVTuyChonNoiDung_SelectedIndexChanged);
		CE096F19.AutoSize = true;
		CE096F19.Cursor = System.Windows.Forms.Cursors.Hand;
		CE096F19.Location = new System.Drawing.Point(8, 182);
		CE096F19.Name = "ckbTTBVAutoDeleteComment";
		CE096F19.Size = new System.Drawing.Size(225, 20);
		CE096F19.TabIndex = 176;
		CE096F19.Text = "Tự động xóa nội dung đã bình luận";
		CE096F19.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuongDanNhapNoiDung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuongDanNhapNoiDung.Location = new System.Drawing.Point(277, 152);
		btnHuongDanNhapNoiDung.Name = "btnHuongDanNhapNoiDung";
		btnHuongDanNhapNoiDung.Size = new System.Drawing.Size(26, 26);
		btnHuongDanNhapNoiDung.TabIndex = 173;
		btnHuongDanNhapNoiDung.Text = "?";
		btnHuongDanNhapNoiDung.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Click += new System.EventHandler(btnHuongDanNhapNoiDung_Click);
		B68A3C2F.AutoSize = true;
		B68A3C2F.Cursor = System.Windows.Forms.Cursors.Hand;
		B68A3C2F.Location = new System.Drawing.Point(222, 129);
		B68A3C2F.Name = "linkLabel1";
		B68A3C2F.Size = new System.Drawing.Size(81, 16);
		B68A3C2F.TabIndex = 175;
		B68A3C2F.TabStop = true;
		B68A3C2F.Text = "Random icon";
		B68A3C2F.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(B68A3C2F_LinkClicked);
		B02EA712.Controls.Add(EC971E9E);
		B02EA712.Controls.Add(rbCommentNgauNhien);
		B02EA712.Location = new System.Drawing.Point(66, 397);
		B02EA712.Name = "panel3";
		B02EA712.Size = new System.Drawing.Size(200, 43);
		B02EA712.TabIndex = 43;
		EC971E9E.AutoSize = true;
		EC971E9E.Checked = true;
		EC971E9E.Cursor = System.Windows.Forms.Cursors.Hand;
		EC971E9E.Location = new System.Drawing.Point(3, 2);
		EC971E9E.Name = "rbCommentTheoThuTu";
		EC971E9E.Size = new System.Drawing.Size(201, 20);
		EC971E9E.TabIndex = 3;
		EC971E9E.TabStop = true;
		EC971E9E.Text = "Comment theo thứ tự nội dung";
		EC971E9E.UseVisualStyleBackColor = true;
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
		txtTTBVComment.Location = new System.Drawing.Point(6, 24);
		txtTTBVComment.Name = "txtTTBVComment";
		txtTTBVComment.Size = new System.Drawing.Size(297, 102);
		txtTTBVComment.TabIndex = 1;
		txtTTBVComment.Text = "";
		txtTTBVComment.WordWrap = false;
		txtTTBVComment.TextChanged += new System.EventHandler(txtTTBVComment_TextChanged);
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(4, 129);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(143, 16);
		label11.TabIndex = 0;
		label11.Text = "(Spin nội dung {a|b|c})";
		C184FFA2.AutoSize = true;
		C184FFA2.Location = new System.Drawing.Point(4, 156);
		C184FFA2.Name = "label8";
		C184FFA2.Size = new System.Drawing.Size(64, 16);
		C184FFA2.TabIndex = 2;
		C184FFA2.Text = "Tùy chọn:";
		F8924009.AutoSize = true;
		F8924009.Location = new System.Drawing.Point(2, 4);
		F8924009.Name = "lblComment";
		F8924009.Size = new System.Drawing.Size(139, 16);
		F8924009.TabIndex = 0;
		F8924009.Text = "Nội dung bình luận (0):";
		F5077895.Anchor = System.Windows.Forms.AnchorStyles.None;
		F5077895.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F5077895.Controls.Add(F716A02C);
		F5077895.Controls.Add(label12);
		F5077895.Enabled = false;
		F5077895.Location = new System.Drawing.Point(37, 334);
		F5077895.Name = "plCommentImage";
		F5077895.Size = new System.Drawing.Size(310, 31);
		F5077895.TabIndex = 178;
		F716A02C.Location = new System.Drawing.Point(82, 3);
		F716A02C.Name = "txtTTBVImagePath";
		F716A02C.Size = new System.Drawing.Size(222, 23);
		F716A02C.TabIndex = 155;
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(3, 6);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(73, 16);
		label12.TabIndex = 39;
		label12.Text = "Folder ảnh:";
		AE35C9B5.Anchor = System.Windows.Forms.AnchorStyles.None;
		AE35C9B5.AutoSize = true;
		AE35C9B5.Cursor = System.Windows.Forms.Cursors.Hand;
		AE35C9B5.Location = new System.Drawing.Point(19, 311);
		AE35C9B5.Name = "ckbTTBVCommentImage";
		AE35C9B5.Size = new System.Drawing.Size(103, 20);
		AE35C9B5.TabIndex = 177;
		AE35C9B5.Text = "Bình luận ảnh";
		AE35C9B5.UseVisualStyleBackColor = true;
		AE35C9B5.CheckedChanged += new System.EventHandler(FD3B2524);
		DB2CA1AB.Anchor = System.Windows.Forms.AnchorStyles.None;
		DB2CA1AB.AutoSize = true;
		DB2CA1AB.Cursor = System.Windows.Forms.Cursors.Hand;
		DB2CA1AB.Location = new System.Drawing.Point(19, 100);
		DB2CA1AB.Name = "ckbTTBVCommentText";
		DB2CA1AB.Size = new System.Drawing.Size(127, 20);
		DB2CA1AB.TabIndex = 174;
		DB2CA1AB.Text = "Bi\u0300nh luâ\u0323n văn bản";
		DB2CA1AB.UseVisualStyleBackColor = true;
		DB2CA1AB.CheckedChanged += new System.EventHandler(EBB77238);
		ckbTTBVShareWall.Anchor = System.Windows.Forms.AnchorStyles.None;
		ckbTTBVShareWall.AutoSize = true;
		ckbTTBVShareWall.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTTBVShareWall.Location = new System.Drawing.Point(19, 369);
		ckbTTBVShareWall.Name = "ckbTTBVShareWall";
		ckbTTBVShareWall.Size = new System.Drawing.Size(143, 20);
		ckbTTBVShareWall.TabIndex = 170;
		ckbTTBVShareWall.Text = "Chia sẻ bài về tường";
		ckbTTBVShareWall.UseVisualStyleBackColor = true;
		A78381A3.Anchor = System.Windows.Forms.AnchorStyles.None;
		A78381A3.AutoSize = true;
		A78381A3.Cursor = System.Windows.Forms.Cursors.Hand;
		A78381A3.Location = new System.Drawing.Point(19, 41);
		A78381A3.Name = "ckbTTBVInteract";
		A78381A3.Size = new System.Drawing.Size(112, 20);
		A78381A3.TabIndex = 169;
		A78381A3.Text = "Bày tỏ cảm xúc";
		A78381A3.UseVisualStyleBackColor = true;
		A78381A3.CheckedChanged += new System.EventHandler(A78381A3_CheckedChanged);
		CC930086.Anchor = System.Windows.Forms.AnchorStyles.None;
		CC930086.Location = new System.Drawing.Point(258, 11);
		CC930086.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CC930086.Name = "nudTTBVTimeTo";
		CC930086.Size = new System.Drawing.Size(51, 23);
		CC930086.TabIndex = 168;
		nudTTBVTimeFrom.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudTTBVTimeFrom.Location = new System.Drawing.Point(180, 11);
		nudTTBVTimeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTTBVTimeFrom.Name = "nudTTBVTimeFrom";
		nudTTBVTimeFrom.Size = new System.Drawing.Size(51, 23);
		nudTTBVTimeFrom.TabIndex = 167;
		label9.Anchor = System.Windows.Forms.AnchorStyles.None;
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(231, 13);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 173;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Anchor = System.Windows.Forms.AnchorStyles.None;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(16, 13);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(158, 16);
		label3.TabIndex = 171;
		label3.Text = "Thơ\u0300i gian xem bài viết (s):";
		plInteract.Anchor = System.Windows.Forms.AnchorStyles.None;
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(C70D0FAB);
		plInteract.Controls.Add(ckbBuon);
		plInteract.Controls.Add(ckbWow);
		plInteract.Controls.Add(ckbHaha);
		plInteract.Controls.Add(ckbThuong);
		plInteract.Controls.Add(ckbTym);
		plInteract.Controls.Add(ckbLike);
		plInteract.Controls.Add(panel7);
		plInteract.Controls.Add(AD19E1BE);
		plInteract.Location = new System.Drawing.Point(37, 61);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(310, 33);
		plInteract.TabIndex = 179;
		C70D0FAB.Cursor = System.Windows.Forms.Cursors.Hand;
		C70D0FAB.Image = B912121A.DBAE2110;
		C70D0FAB.Location = new System.Drawing.Point(266, 1);
		C70D0FAB.Name = "ckbGian";
		C70D0FAB.Size = new System.Drawing.Size(40, 30);
		C70D0FAB.TabIndex = 179;
		C70D0FAB.UseVisualStyleBackColor = true;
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
		ckbThuong.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThuong.Image = B912121A.Bitmap_12;
		ckbThuong.Location = new System.Drawing.Point(90, 1);
		ckbThuong.Name = "ckbThuong";
		ckbThuong.Size = new System.Drawing.Size(40, 30);
		ckbThuong.TabIndex = 175;
		ckbThuong.UseVisualStyleBackColor = true;
		ckbTym.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTym.Image = B912121A.F739D11D;
		ckbTym.Location = new System.Drawing.Point(46, 1);
		ckbTym.Name = "ckbTym";
		ckbTym.Size = new System.Drawing.Size(40, 30);
		ckbTym.TabIndex = 174;
		ckbTym.UseVisualStyleBackColor = true;
		ckbLike.Checked = true;
		ckbLike.CheckState = System.Windows.Forms.CheckState.Checked;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Image = B912121A.Bitmap_158;
		ckbLike.Location = new System.Drawing.Point(2, 1);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(40, 30);
		ckbLike.TabIndex = 173;
		ckbLike.UseVisualStyleBackColor = true;
		panel7.Controls.Add(radioButton3);
		panel7.Controls.Add(F8B34F38);
		panel7.Location = new System.Drawing.Point(67, 300);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(200, 43);
		panel7.TabIndex = 43;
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
		F8B34F38.AutoSize = true;
		F8B34F38.Cursor = System.Windows.Forms.Cursors.Hand;
		F8B34F38.Location = new System.Drawing.Point(3, 23);
		F8B34F38.Name = "radioButton4";
		F8B34F38.Size = new System.Drawing.Size(200, 20);
		F8B34F38.TabIndex = 3;
		F8B34F38.Text = "Comment ngẫu nhiên nội dung";
		F8B34F38.UseVisualStyleBackColor = true;
		AD19E1BE.AutoSize = true;
		AD19E1BE.Location = new System.Drawing.Point(4, 302);
		AD19E1BE.Name = "label26";
		AD19E1BE.Size = new System.Drawing.Size(64, 16);
		AD19E1BE.TabIndex = 2;
		AD19E1BE.Text = "Tùy chọn:";
		btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(84, 402);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 180;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(btnSave_Click);
		B2292C06.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		B2292C06.BackColor = System.Drawing.Color.Maroon;
		B2292C06.Cursor = System.Windows.Forms.Cursors.Hand;
		B2292C06.FlatAppearance.BorderSize = 0;
		B2292C06.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B2292C06.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B2292C06.ForeColor = System.Drawing.Color.White;
		B2292C06.Location = new System.Drawing.Point(194, 402);
		B2292C06.Name = "btnCancel";
		B2292C06.Size = new System.Drawing.Size(92, 29);
		B2292C06.TabIndex = 181;
		B2292C06.Text = "Đóng";
		B2292C06.UseVisualStyleBackColor = false;
		B2292C06.Click += new System.EventHandler(B2292C06_Click);
		btnDown.BackgroundImage = B912121A.E62D088D;
		btnDown.Cursor = System.Windows.Forms.Cursors.Hand;
		btnDown.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnDown.Location = new System.Drawing.Point(253, -1);
		btnDown.Name = "btnDown";
		btnDown.Size = new System.Drawing.Size(25, 25);
		btnDown.TabIndex = 201;
		btnDown.Click += new System.EventHandler(btnDown_Click);
		D91D1204.BackgroundImage = B912121A.Bitmap_71;
		D91D1204.Cursor = System.Windows.Forms.Cursors.Hand;
		D91D1204.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		D91D1204.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D91D1204.Location = new System.Drawing.Point(284, -1);
		D91D1204.Name = "btnUp";
		D91D1204.Size = new System.Drawing.Size(25, 25);
		D91D1204.TabIndex = 202;
		D91D1204.Click += new System.EventHandler(D91D1204_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		base.Controls.Add(btnSave);
		base.Controls.Add(B2292C06);
		base.Controls.Add(plInteract);
		base.Controls.Add(plCommentText);
		base.Controls.Add(F5077895);
		base.Controls.Add(AE35C9B5);
		base.Controls.Add(DB2CA1AB);
		base.Controls.Add(ckbTTBVShareWall);
		base.Controls.Add(A78381A3);
		base.Controls.Add(CC930086);
		base.Controls.Add(nudTTBVTimeFrom);
		base.Controls.Add(label9);
		base.Controls.Add(label3);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Name = "ucTuongTacBaiViet";
		base.Size = new System.Drawing.Size(367, 444);
		base.Load += new System.EventHandler(B7272108);
		base.VisibleChanged += new System.EventHandler(B890A822);
		plCommentText.ResumeLayout(false);
		plCommentText.PerformLayout();
		B02EA712.ResumeLayout(false);
		B02EA712.PerformLayout();
		F5077895.ResumeLayout(false);
		F5077895.PerformLayout();
		((System.ComponentModel.ISupportInitialize)CC930086).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTTBVTimeFrom).EndInit();
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}
}
