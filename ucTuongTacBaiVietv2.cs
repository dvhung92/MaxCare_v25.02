using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class ucTuongTacBaiVietv2 : UserControl
{
	internal GClass8 FEA1933A;

	internal List<CheckBox> list_0;

	internal IContainer icontainer_0 = null;

	internal Panel EB12DC2D;

	internal Panel BAA97E08;

	internal NumericUpDown CF2C7BB6;

	internal Label C9A92B27;

	internal Label label4;

	internal NumericUpDown nudTimeTo;

	internal CheckBox D3A949A7;

	internal NumericUpDown nudTimeFrom;

	internal Label CBB3CABE;

	internal CheckBox ckbComment;

	internal CheckBox ckbShareWall;

	internal CheckBox ckbSendAnh;

	internal Panel plInteract;

	internal NumericUpDown E538D213;

	internal CheckBox ckbAngry;

	internal Label label11;

	internal CheckBox ckbSad;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox CA35FB1C;

	internal CheckBox ckbLove;

	internal CheckBox ckbLike;

	internal Panel panel7;

	internal RadioButton C101B637;

	internal RadioButton radioButton4;

	internal Label label26;

	internal Panel plAnh;

	internal NumericUpDown nudPercentCommentImage;

	internal TextBox D4A83315;

	internal Label FF12B51F;

	internal Label D30CB407;

	internal Panel plComment;

	internal NumericUpDown nudPercentCommentText;

	internal ComboBox cbbTuyChonNoiDung;

	internal Label AF9B1431;

	internal Button AB2E8A17;

	internal Label label8;

	internal Button A0BF2E8E;

	internal Button F5232721;

	internal RichTextBox BF017EBB;

	internal Label lblComment;

	internal CheckBox ckbAutoDeleteComment;

	public ucTuongTacBaiVietv2()
	{
		InitializeComponent();
	}

	public ucTuongTacBaiVietv2(GClass8 gclass8_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		FEA1933A = gclass8_0;
		list_0 = new List<CheckBox> { ckbLike, ckbLove, CA35FB1C, ckbHaha, ckbWow, ckbSad, ckbAngry };
	}

	private void D982289B(object sender, EventArgs e)
	{
		plInteract.Enabled = D3A949A7.Checked;
	}

	private void ckbSendAnh_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = ckbSendAnh.Checked;
	}

	private void ckbComment_CheckedChanged(object sender, EventArgs e)
	{
		plComment.Enabled = ckbComment.Checked;
	}

	private void ckbShareWall_CheckedChanged(object sender, EventArgs e)
	{
		BAA97E08.Enabled = ckbShareWall.Checked;
	}

	private void A4BF048B(object sender, EventArgs e)
	{
		GClass6.D39C10A0(BF017EBB, lblComment, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void cbbTuyChonNoiDung_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(BF017EBB, lblComment, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void AB2E8A17_Click(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		BF017EBB.Focus();
	}

	private void DFA4E621(object sender, EventArgs e)
	{
		CD924737();
		try
		{
			nudTimeFrom.Value = FEA1933A.method_4("nudTimeFrom", 3);
			nudTimeTo.Value = FEA1933A.method_4("nudTimeTo", 5);
			D3A949A7.Checked = FEA1933A.method_5("ckbInteract");
			E538D213.Value = FEA1933A.method_4("nudPercentLike", 100);
			string text = FEA1933A.method_1("typeReaction", "Like");
			List<string> list = text.Split('|').ToList();
			for (int i = 0; i < list.Count; i++)
			{
				foreach (CheckBox item in list_0)
				{
					if (item.Name.Substring(3) == list[i])
					{
						item.Checked = true;
					}
				}
			}
			ckbShareWall.Checked = FEA1933A.method_5("ckbShareWall");
			CF2C7BB6.Value = FEA1933A.method_4("nudPercentShareWall", 100);
			ckbSendAnh.Checked = FEA1933A.method_5("ckbSendAnh");
			nudPercentCommentImage.Value = FEA1933A.method_4("nudPercentCommentImage", 100);
			D4A83315.Text = FEA1933A.method_1("txtAnh");
			ckbComment.Checked = FEA1933A.method_5("ckbComment");
			nudPercentCommentText.Value = FEA1933A.method_4("nudPercentCommentText", 100);
			BF017EBB.Text = FEA1933A.method_1("txtComment");
			cbbTuyChonNoiDung.SelectedIndex = FEA1933A.method_4("typeNganCach");
			ckbAutoDeleteComment.Checked = FEA1933A.method_5("ckbAutoDeleteComment");
		}
		catch
		{
		}
		method_0();
	}

	private void CD924737()
	{
		List<string> list = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDung, list);
	}

	private void method_0()
	{
		D982289B(null, null);
		ckbComment_CheckedChanged(null, null);
		ckbSendAnh_CheckedChanged(null, null);
		ckbShareWall_CheckedChanged(null, null);
	}

	public GClass8 method_1()
	{
		FEA1933A.method_6("nudTimeFrom", nudTimeFrom.Value);
		FEA1933A.method_6("nudTimeTo", nudTimeTo.Value);
		FEA1933A.method_6("ckbInteract", D3A949A7.Checked);
		FEA1933A.method_6("nudPercentLike", E538D213.Value);
		string text = "";
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].Checked)
			{
				text = text + list_0[i].Name.Substring(3) + "|";
			}
		}
		FEA1933A.method_6("typeReaction", text.TrimEnd('|'));
		FEA1933A.method_6("ckbSendAnh", ckbSendAnh.Checked);
		FEA1933A.method_6("nudPercentCommentImage", nudPercentCommentImage.Value);
		FEA1933A.method_6("txtAnh", D4A83315.Text.Trim());
		FEA1933A.method_6("ckbShareWall", ckbShareWall.Checked);
		FEA1933A.method_6("nudPercentShareWall", CF2C7BB6.Value);
		FEA1933A.method_6("ckbComment", ckbComment.Checked);
		FEA1933A.method_6("nudPercentCommentText", nudPercentCommentText.Value);
		FEA1933A.method_6("txtComment", BF017EBB.Text.Trim());
		FEA1933A.method_6("typeNganCach", cbbTuyChonNoiDung.SelectedIndex);
		FEA1933A.method_6("ckbAutoDeleteComment", ckbAutoDeleteComment.Checked);
		return FEA1933A;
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
		EB12DC2D = new System.Windows.Forms.Panel();
		BAA97E08 = new System.Windows.Forms.Panel();
		CF2C7BB6 = new System.Windows.Forms.NumericUpDown();
		C9A92B27 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		nudTimeTo = new System.Windows.Forms.NumericUpDown();
		D3A949A7 = new System.Windows.Forms.CheckBox();
		nudTimeFrom = new System.Windows.Forms.NumericUpDown();
		CBB3CABE = new System.Windows.Forms.Label();
		ckbComment = new System.Windows.Forms.CheckBox();
		ckbShareWall = new System.Windows.Forms.CheckBox();
		ckbSendAnh = new System.Windows.Forms.CheckBox();
		plInteract = new System.Windows.Forms.Panel();
		E538D213 = new System.Windows.Forms.NumericUpDown();
		ckbAngry = new System.Windows.Forms.CheckBox();
		label11 = new System.Windows.Forms.Label();
		ckbSad = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		CA35FB1C = new System.Windows.Forms.CheckBox();
		ckbLove = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		panel7 = new System.Windows.Forms.Panel();
		C101B637 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		label26 = new System.Windows.Forms.Label();
		plAnh = new System.Windows.Forms.Panel();
		nudPercentCommentImage = new System.Windows.Forms.NumericUpDown();
		D4A83315 = new System.Windows.Forms.TextBox();
		FF12B51F = new System.Windows.Forms.Label();
		D30CB407 = new System.Windows.Forms.Label();
		plComment = new System.Windows.Forms.Panel();
		nudPercentCommentText = new System.Windows.Forms.NumericUpDown();
		cbbTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		AF9B1431 = new System.Windows.Forms.Label();
		AB2E8A17 = new System.Windows.Forms.Button();
		label8 = new System.Windows.Forms.Label();
		A0BF2E8E = new System.Windows.Forms.Button();
		F5232721 = new System.Windows.Forms.Button();
		BF017EBB = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		ckbAutoDeleteComment = new System.Windows.Forms.CheckBox();
		EB12DC2D.SuspendLayout();
		BAA97E08.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CF2C7BB6).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).BeginInit();
		plInteract.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E538D213).BeginInit();
		panel7.SuspendLayout();
		plAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudPercentCommentImage).BeginInit();
		plComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudPercentCommentText).BeginInit();
		SuspendLayout();
		EB12DC2D.Controls.Add(BAA97E08);
		EB12DC2D.Controls.Add(label4);
		EB12DC2D.Controls.Add(nudTimeTo);
		EB12DC2D.Controls.Add(D3A949A7);
		EB12DC2D.Controls.Add(nudTimeFrom);
		EB12DC2D.Controls.Add(CBB3CABE);
		EB12DC2D.Controls.Add(ckbComment);
		EB12DC2D.Controls.Add(ckbShareWall);
		EB12DC2D.Controls.Add(ckbSendAnh);
		EB12DC2D.Controls.Add(plInteract);
		EB12DC2D.Controls.Add(plAnh);
		EB12DC2D.Controls.Add(plComment);
		EB12DC2D.Location = new System.Drawing.Point(0, 0);
		EB12DC2D.Name = "panel2";
		EB12DC2D.Size = new System.Drawing.Size(656, 266);
		EB12DC2D.TabIndex = 194;
		BAA97E08.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BAA97E08.Controls.Add(CF2C7BB6);
		BAA97E08.Controls.Add(C9A92B27);
		BAA97E08.Location = new System.Drawing.Point(6, 230);
		BAA97E08.Name = "plShareWall";
		BAA97E08.Size = new System.Drawing.Size(313, 29);
		BAA97E08.TabIndex = 197;
		CF2C7BB6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		CF2C7BB6.Location = new System.Drawing.Point(112, 2);
		CF2C7BB6.Name = "nudPercentShareWall";
		CF2C7BB6.Size = new System.Drawing.Size(42, 23);
		CF2C7BB6.TabIndex = 189;
		CF2C7BB6.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		C9A92B27.AutoSize = true;
		C9A92B27.Location = new System.Drawing.Point(1, 5);
		C9A92B27.Name = "label15";
		C9A92B27.Size = new System.Drawing.Size(112, 16);
		C9A92B27.TabIndex = 191;
		C9A92B27.Text = "Xa\u0301c suâ\u0301t la\u0300m (%):";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 7);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(103, 16);
		label4.TabIndex = 191;
		label4.Text = "Xem bài viết (s):";
		nudTimeTo.Location = new System.Drawing.Point(205, 5);
		nudTimeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeTo.Name = "nudTimeTo";
		nudTimeTo.Size = new System.Drawing.Size(56, 23);
		nudTimeTo.TabIndex = 190;
		D3A949A7.AutoSize = true;
		D3A949A7.Cursor = System.Windows.Forms.Cursors.Hand;
		D3A949A7.Location = new System.Drawing.Point(6, 30);
		D3A949A7.Name = "ckbInteract";
		D3A949A7.Size = new System.Drawing.Size(99, 20);
		D3A949A7.TabIndex = 182;
		D3A949A7.Text = "Thả cảm xúc";
		D3A949A7.UseVisualStyleBackColor = true;
		D3A949A7.CheckedChanged += new System.EventHandler(D982289B);
		nudTimeFrom.Location = new System.Drawing.Point(108, 5);
		nudTimeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeFrom.Name = "nudTimeFrom";
		nudTimeFrom.Size = new System.Drawing.Size(56, 23);
		nudTimeFrom.TabIndex = 189;
		CBB3CABE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CBB3CABE.Location = new System.Drawing.Point(170, 7);
		CBB3CABE.Name = "label9";
		CBB3CABE.Size = new System.Drawing.Size(29, 16);
		CBB3CABE.TabIndex = 192;
		CBB3CABE.Text = ">";
		CBB3CABE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(347, 30);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(127, 20);
		ckbComment.TabIndex = 184;
		ckbComment.Text = "Bi\u0300nh luâ\u0323n văn bản";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(ckbComment_CheckedChanged);
		ckbShareWall.AutoSize = true;
		ckbShareWall.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbShareWall.Location = new System.Drawing.Point(6, 208);
		ckbShareWall.Name = "ckbShareWall";
		ckbShareWall.Size = new System.Drawing.Size(87, 20);
		ckbShareWall.TabIndex = 183;
		ckbShareWall.Text = "Share wall";
		ckbShareWall.UseVisualStyleBackColor = true;
		ckbShareWall.CheckedChanged += new System.EventHandler(ckbShareWall_CheckedChanged);
		ckbSendAnh.AutoSize = true;
		ckbSendAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSendAnh.Location = new System.Drawing.Point(6, 118);
		ckbSendAnh.Name = "ckbSendAnh";
		ckbSendAnh.Size = new System.Drawing.Size(103, 20);
		ckbSendAnh.TabIndex = 186;
		ckbSendAnh.Text = "Bình luận ảnh";
		ckbSendAnh.UseVisualStyleBackColor = true;
		ckbSendAnh.CheckedChanged += new System.EventHandler(ckbSendAnh_CheckedChanged);
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(E538D213);
		plInteract.Controls.Add(ckbAngry);
		plInteract.Controls.Add(label11);
		plInteract.Controls.Add(ckbSad);
		plInteract.Controls.Add(ckbWow);
		plInteract.Controls.Add(ckbHaha);
		plInteract.Controls.Add(CA35FB1C);
		plInteract.Controls.Add(ckbLove);
		plInteract.Controls.Add(ckbLike);
		plInteract.Controls.Add(panel7);
		plInteract.Controls.Add(label26);
		plInteract.Location = new System.Drawing.Point(6, 52);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(313, 60);
		plInteract.TabIndex = 188;
		E538D213.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E538D213.Location = new System.Drawing.Point(112, 4);
		E538D213.Name = "nudPercentLike";
		E538D213.Size = new System.Drawing.Size(42, 23);
		E538D213.TabIndex = 189;
		E538D213.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		ckbAngry.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbAngry.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAngry.Image = B912121A.DBAE2110;
		ckbAngry.Location = new System.Drawing.Point(269, 28);
		ckbAngry.Name = "ckbAngry";
		ckbAngry.Size = new System.Drawing.Size(40, 30);
		ckbAngry.TabIndex = 179;
		ckbAngry.Tag = "Angry";
		ckbAngry.UseVisualStyleBackColor = true;
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(3, 6);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(112, 16);
		label11.TabIndex = 191;
		label11.Text = "Xa\u0301c suâ\u0301t la\u0300m (%):";
		ckbSad.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbSad.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSad.Image = B912121A.Bitmap_174;
		ckbSad.Location = new System.Drawing.Point(225, 28);
		ckbSad.Name = "ckbSad";
		ckbSad.Size = new System.Drawing.Size(40, 30);
		ckbSad.TabIndex = 178;
		ckbSad.Tag = "Sad";
		ckbSad.UseVisualStyleBackColor = true;
		ckbWow.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbWow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWow.Image = B912121A.A10FE43A;
		ckbWow.Location = new System.Drawing.Point(181, 28);
		ckbWow.Name = "ckbWow";
		ckbWow.Size = new System.Drawing.Size(40, 30);
		ckbWow.TabIndex = 177;
		ckbWow.Tag = "Wow";
		ckbWow.UseVisualStyleBackColor = true;
		ckbHaha.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Image = B912121A.Bitmap_37;
		ckbHaha.Location = new System.Drawing.Point(137, 28);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(40, 30);
		ckbHaha.TabIndex = 176;
		ckbHaha.Tag = "Haha";
		ckbHaha.UseVisualStyleBackColor = true;
		CA35FB1C.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		CA35FB1C.Cursor = System.Windows.Forms.Cursors.Hand;
		CA35FB1C.Image = B912121A.Bitmap_12;
		CA35FB1C.Location = new System.Drawing.Point(93, 28);
		CA35FB1C.Name = "ckbCare";
		CA35FB1C.Size = new System.Drawing.Size(40, 30);
		CA35FB1C.TabIndex = 175;
		CA35FB1C.Tag = "Care";
		CA35FB1C.UseVisualStyleBackColor = true;
		ckbLove.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbLove.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLove.Image = B912121A.F739D11D;
		ckbLove.Location = new System.Drawing.Point(49, 28);
		ckbLove.Name = "ckbLove";
		ckbLove.Size = new System.Drawing.Size(40, 30);
		ckbLove.TabIndex = 174;
		ckbLove.Tag = "Love";
		ckbLove.UseVisualStyleBackColor = true;
		ckbLike.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Image = B912121A.Bitmap_158;
		ckbLike.Location = new System.Drawing.Point(5, 28);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(40, 30);
		ckbLike.TabIndex = 173;
		ckbLike.Tag = "Like";
		ckbLike.UseVisualStyleBackColor = true;
		panel7.Controls.Add(C101B637);
		panel7.Controls.Add(radioButton4);
		panel7.Location = new System.Drawing.Point(67, 300);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(200, 43);
		panel7.TabIndex = 43;
		C101B637.AutoSize = true;
		C101B637.Checked = true;
		C101B637.Cursor = System.Windows.Forms.Cursors.Hand;
		C101B637.Location = new System.Drawing.Point(3, 2);
		C101B637.Name = "radioButton3";
		C101B637.Size = new System.Drawing.Size(201, 20);
		C101B637.TabIndex = 3;
		C101B637.TabStop = true;
		C101B637.Text = "Comment theo thứ tự nội dung";
		C101B637.UseVisualStyleBackColor = true;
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
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(nudPercentCommentImage);
		plAnh.Controls.Add(D4A83315);
		plAnh.Controls.Add(FF12B51F);
		plAnh.Controls.Add(D30CB407);
		plAnh.Enabled = false;
		plAnh.Location = new System.Drawing.Point(6, 140);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(313, 63);
		plAnh.TabIndex = 187;
		nudPercentCommentImage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		nudPercentCommentImage.Location = new System.Drawing.Point(112, 5);
		nudPercentCommentImage.Name = "nudPercentCommentImage";
		nudPercentCommentImage.Size = new System.Drawing.Size(42, 23);
		nudPercentCommentImage.TabIndex = 189;
		nudPercentCommentImage.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		D4A83315.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D4A83315.Location = new System.Drawing.Point(112, 33);
		D4A83315.Name = "txtAnh";
		D4A83315.Size = new System.Drawing.Size(193, 23);
		D4A83315.TabIndex = 159;
		FF12B51F.AutoSize = true;
		FF12B51F.Location = new System.Drawing.Point(3, 7);
		FF12B51F.Name = "label14";
		FF12B51F.Size = new System.Drawing.Size(112, 16);
		FF12B51F.TabIndex = 191;
		FF12B51F.Text = "Xa\u0301c suâ\u0301t la\u0300m (%):";
		D30CB407.AutoSize = true;
		D30CB407.Location = new System.Drawing.Point(3, 36);
		D30CB407.Name = "label12";
		D30CB407.Size = new System.Drawing.Size(73, 16);
		D30CB407.TabIndex = 158;
		D30CB407.Text = "Folder ảnh:";
		plComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plComment.Controls.Add(nudPercentCommentText);
		plComment.Controls.Add(cbbTuyChonNoiDung);
		plComment.Controls.Add(AF9B1431);
		plComment.Controls.Add(AB2E8A17);
		plComment.Controls.Add(label8);
		plComment.Controls.Add(A0BF2E8E);
		plComment.Controls.Add(F5232721);
		plComment.Controls.Add(BF017EBB);
		plComment.Controls.Add(lblComment);
		plComment.Controls.Add(ckbAutoDeleteComment);
		plComment.Location = new System.Drawing.Point(347, 52);
		plComment.Name = "plComment";
		plComment.Size = new System.Drawing.Size(302, 207);
		plComment.TabIndex = 185;
		nudPercentCommentText.Location = new System.Drawing.Point(112, 5);
		nudPercentCommentText.Name = "nudPercentCommentText";
		nudPercentCommentText.Size = new System.Drawing.Size(42, 23);
		nudPercentCommentText.TabIndex = 189;
		nudPercentCommentText.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		cbbTuyChonNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDung.FormattingEnabled = true;
		cbbTuyChonNoiDung.Location = new System.Drawing.Point(69, 175);
		cbbTuyChonNoiDung.Name = "cbbTuyChonNoiDung";
		cbbTuyChonNoiDung.Size = new System.Drawing.Size(193, 24);
		cbbTuyChonNoiDung.TabIndex = 195;
		cbbTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(cbbTuyChonNoiDung_SelectedIndexChanged);
		AF9B1431.AutoSize = true;
		AF9B1431.Location = new System.Drawing.Point(3, 7);
		AF9B1431.Name = "label13";
		AF9B1431.Size = new System.Drawing.Size(112, 16);
		AF9B1431.TabIndex = 191;
		AF9B1431.Text = "Xa\u0301c suâ\u0301t la\u0300m (%):";
		AB2E8A17.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		AB2E8A17.Cursor = System.Windows.Forms.Cursors.Hand;
		AB2E8A17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AB2E8A17.Location = new System.Drawing.Point(268, 174);
		AB2E8A17.Name = "btnHuongDanNhapNoiDung";
		AB2E8A17.Size = new System.Drawing.Size(26, 26);
		AB2E8A17.TabIndex = 194;
		AB2E8A17.Text = "?";
		AB2E8A17.UseVisualStyleBackColor = true;
		AB2E8A17.Click += new System.EventHandler(AB2E8A17_Click);
		label8.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(3, 178);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 193;
		label8.Text = "Tùy chọn:";
		A0BF2E8E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		A0BF2E8E.BackgroundImage = B912121A.E62D088D;
		A0BF2E8E.Cursor = System.Windows.Forms.Cursors.Hand;
		A0BF2E8E.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		A0BF2E8E.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A0BF2E8E.Location = new System.Drawing.Point(245, -1);
		A0BF2E8E.Name = "btnDown";
		A0BF2E8E.Size = new System.Drawing.Size(25, 25);
		A0BF2E8E.TabIndex = 191;
		A0BF2E8E.Visible = false;
		F5232721.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F5232721.BackgroundImage = B912121A.Bitmap_71;
		F5232721.Cursor = System.Windows.Forms.Cursors.Hand;
		F5232721.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		F5232721.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F5232721.Location = new System.Drawing.Point(276, -1);
		F5232721.Name = "btnUp";
		F5232721.Size = new System.Drawing.Size(25, 25);
		F5232721.TabIndex = 192;
		F5232721.Visible = false;
		BF017EBB.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		BF017EBB.Location = new System.Drawing.Point(7, 52);
		BF017EBB.Name = "txtComment";
		BF017EBB.Size = new System.Drawing.Size(287, 118);
		BF017EBB.TabIndex = 1;
		BF017EBB.Text = "";
		BF017EBB.WordWrap = false;
		BF017EBB.TextChanged += new System.EventHandler(A4BF048B);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(3, 32);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 0;
		lblComment.Text = "Nội dung bình luận (0):";
		ckbAutoDeleteComment.AutoSize = true;
		ckbAutoDeleteComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoDeleteComment.Location = new System.Drawing.Point(7, 209);
		ckbAutoDeleteComment.Name = "ckbAutoDeleteComment";
		ckbAutoDeleteComment.Size = new System.Drawing.Size(169, 20);
		ckbAutoDeleteComment.TabIndex = 8;
		ckbAutoDeleteComment.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		ckbAutoDeleteComment.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(EB12DC2D);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucTuongTacBaiVietv2";
		base.Size = new System.Drawing.Size(656, 266);
		base.Load += new System.EventHandler(DFA4E621);
		EB12DC2D.ResumeLayout(false);
		EB12DC2D.PerformLayout();
		BAA97E08.ResumeLayout(false);
		BAA97E08.PerformLayout();
		((System.ComponentModel.ISupportInitialize)CF2C7BB6).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).EndInit();
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		((System.ComponentModel.ISupportInitialize)E538D213).EndInit();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudPercentCommentImage).EndInit();
		plComment.ResumeLayout(false);
		plComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudPercentCommentText).EndInit();
		ResumeLayout(false);
	}
}
