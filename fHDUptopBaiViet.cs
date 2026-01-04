using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDUptopBaiViet : Form
{
	internal GClass8 FF999E0C;

	internal string CC13BF0E;

	internal string C739DB25;

	internal string string_0;

	internal int int_0;

	internal static bool DE342396;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel FF9A181C;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox BFB81026;

	internal Label label7;

	internal Label label5;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards B0941CBF;

	internal Panel pnlHeader;

	internal Button E980B681;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel FA188208;

	internal Label label2;

	internal NumericUpDown nudTimeTo;

	internal NumericUpDown AC276601;

	internal Label label9;

	internal Label label3;

	internal Panel plCommentText;

	internal RichTextBox B28F9233;

	internal Label BF16CDAD;

	internal RichTextBox txtIdPost;

	internal Label label49;

	internal NumericUpDown nudSoLuongUidFrom;

	internal NumericUpDown E32AA68D;

	internal Label E5A7C0B6;

	internal CheckBox ckbAutoDeleteComment;

	internal ComboBox cbbTuyChonNoiDung;

	internal Button btnHuongDanNhapNoiDung;

	internal Label D52A5DAA;

	internal CheckBox ckbTuDongXoa;

	internal Panel panel2;

	internal CheckBox ckbUuTienMbasic;

	internal Label label25;

	internal Label B695752F;

	internal NumericUpDown B1A4A6BD;

	internal NumericUpDown nudDelayDeleteTo;

	public fHDUptopBaiViet(string string_1, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		DE342396 = false;
		CC13BF0E = string_1;
		string_0 = string_2;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Uptop ba\u0300i viê\u0301t";
		Class144.smethod_6(text, text2);
		string string_3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			C739DB25 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			BFB81026.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			string_3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			BFB81026.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		FF999E0C = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void AAA797A5(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudSoLuongUidFrom.Value = FF999E0C.method_4("nudSoLuongUidFrom", 1);
			E32AA68D.Value = FF999E0C.method_4("nudSoLuongUidTo", 1);
			nudDelayFrom.Value = FF999E0C.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = FF999E0C.method_4("nudDelayTo", 5);
			txtIdPost.Text = FF999E0C.method_1("txtIdPost");
			ckbTuDongXoa.Checked = FF999E0C.method_5("ckbTuDongXoa");
			ckbUuTienMbasic.Checked = FF999E0C.method_5("ckbUuTienMbasic");
			AC276601.Value = FF999E0C.method_4("nudTimeFrom", 3);
			nudTimeTo.Value = FF999E0C.method_4("nudTimeTo", 5);
			B28F9233.Text = FF999E0C.method_1("txtComment");
			cbbTuyChonNoiDung.SelectedIndex = FF999E0C.method_4("typeNganCach");
			ckbAutoDeleteComment.Checked = FF999E0C.method_5("ckbAutoDeleteComment");
			B1A4A6BD.Value = FF999E0C.method_4("nudDelayDeleteFrom", 1);
			nudDelayDeleteTo.Value = FF999E0C.method_4("nudDelayDeleteTo", 1);
		}
		catch
		{
		}
		E49B190F();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDung, list_);
	}

	private void F1B4503B(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = BFB81026.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongUidFrom", nudSoLuongUidFrom.Value);
		gClass.method_6("nudSoLuongUidTo", E32AA68D.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtIdPost", txtIdPost.Text.Trim());
		gClass.method_6("ckbTuDongXoa", ckbTuDongXoa.Checked);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		gClass.method_6("nudTimeFrom", AC276601.Value);
		gClass.method_6("nudTimeTo", nudTimeTo.Value);
		gClass.method_6("txtComment", B28F9233.Text.Trim());
		gClass.method_6("typeNganCach", cbbTuyChonNoiDung.SelectedIndex);
		gClass.method_6("ckbAutoDeleteComment", ckbAutoDeleteComment.Checked);
		gClass.method_6("nudDelayDeleteFrom", B1A4A6BD.Value);
		gClass.method_6("nudDelayDeleteTo", nudDelayDeleteTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(CC13BF0E, text, C739DB25, text2))
				{
					DE342396 = true;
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
			if (Class144.smethod_11(string_0, text, text2))
			{
				DE342396 = true;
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

	private void FF9A181C_Paint(object sender, PaintEventArgs e)
	{
		if (FF9A181C.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, FF9A181C.ClientSize.Width - num, FF9A181C.ClientSize.Height - num));
		}
	}

	private void B28F9233_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B28F9233, BF16CDAD, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void E49B190F()
	{
		B28F9233_TextChanged(null, null);
	}

	private void txtIdPost_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtIdPost, label2);
	}

	private void FF9A181C_Click(object sender, EventArgs e)
	{
	}

	private void DBBBD88F(object sender, EventArgs e)
	{
	}

	private void cbbTuyChonNoiDung_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B28F9233, BF16CDAD, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void btnHuongDanNhapNoiDung_Click(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		B28F9233.Focus();
	}

	private void C481AD3E(object sender, PaintEventArgs e)
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDUptopBaiViet));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FA188208 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		E980B681 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		FF9A181C = new System.Windows.Forms.Panel();
		label25 = new System.Windows.Forms.Label();
		B695752F = new System.Windows.Forms.Label();
		plCommentText = new System.Windows.Forms.Panel();
		cbbTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		btnHuongDanNhapNoiDung = new System.Windows.Forms.Button();
		D52A5DAA = new System.Windows.Forms.Label();
		ckbAutoDeleteComment = new System.Windows.Forms.CheckBox();
		B28F9233 = new System.Windows.Forms.RichTextBox();
		BF16CDAD = new System.Windows.Forms.Label();
		B1A4A6BD = new System.Windows.Forms.NumericUpDown();
		panel2 = new System.Windows.Forms.Panel();
		label2 = new System.Windows.Forms.Label();
		txtIdPost = new System.Windows.Forms.RichTextBox();
		ckbTuDongXoa = new System.Windows.Forms.CheckBox();
		nudDelayDeleteTo = new System.Windows.Forms.NumericUpDown();
		label49 = new System.Windows.Forms.Label();
		nudSoLuongUidFrom = new System.Windows.Forms.NumericUpDown();
		E32AA68D = new System.Windows.Forms.NumericUpDown();
		E5A7C0B6 = new System.Windows.Forms.Label();
		nudTimeTo = new System.Windows.Forms.NumericUpDown();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		AC276601 = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		BFB81026 = new System.Windows.Forms.TextBox();
		label9 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		B0941CBF = new Bunifu.Framework.UI.BunifuCards();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		FF9A181C.SuspendLayout();
		plCommentText.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B1A4A6BD).BeginInit();
		panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayDeleteTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)E32AA68D).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)AC276601).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		B0941CBF.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = FA188208;
		bunifuDragControl_0.Vertical = true;
		FA188208.BackColor = System.Drawing.Color.Transparent;
		FA188208.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FA188208.Dock = System.Windows.Forms.DockStyle.Fill;
		FA188208.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FA188208.ForeColor = System.Drawing.Color.Black;
		FA188208.Location = new System.Drawing.Point(0, 0);
		FA188208.Name = "bunifuCustomLabel1";
		FA188208.Size = new System.Drawing.Size(660, 31);
		FA188208.TabIndex = 12;
		FA188208.Text = "Câ\u0301u hi\u0300nh Uptop ba\u0300i viê\u0301t";
		FA188208.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(E980B681);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(FA188208);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(660, 31);
		pnlHeader.TabIndex = 9;
		E980B681.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E980B681.Cursor = System.Windows.Forms.Cursors.Hand;
		E980B681.FlatAppearance.BorderSize = 0;
		E980B681.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E980B681.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E980B681.ForeColor = System.Drawing.Color.White;
		E980B681.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		E980B681.Location = new System.Drawing.Point(629, 1);
		E980B681.Name = "button1";
		E980B681.Size = new System.Drawing.Size(30, 30);
		E980B681.TabIndex = 77;
		E980B681.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E980B681.UseVisualStyleBackColor = true;
		E980B681.Click += new System.EventHandler(F1B4503B);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(DBBBD88F);
		FF9A181C.BackColor = System.Drawing.Color.White;
		FF9A181C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FF9A181C.Controls.Add(label25);
		FF9A181C.Controls.Add(B695752F);
		FF9A181C.Controls.Add(plCommentText);
		FF9A181C.Controls.Add(B1A4A6BD);
		FF9A181C.Controls.Add(panel2);
		FF9A181C.Controls.Add(nudDelayDeleteTo);
		FF9A181C.Controls.Add(label49);
		FF9A181C.Controls.Add(nudSoLuongUidFrom);
		FF9A181C.Controls.Add(E32AA68D);
		FF9A181C.Controls.Add(E5A7C0B6);
		FF9A181C.Controls.Add(nudTimeTo);
		FF9A181C.Controls.Add(nudDelayTo);
		FF9A181C.Controls.Add(AC276601);
		FF9A181C.Controls.Add(nudDelayFrom);
		FF9A181C.Controls.Add(BFB81026);
		FF9A181C.Controls.Add(label9);
		FF9A181C.Controls.Add(label7);
		FF9A181C.Controls.Add(label3);
		FF9A181C.Controls.Add(label5);
		FF9A181C.Controls.Add(label1);
		FF9A181C.Controls.Add(btnCancel);
		FF9A181C.Controls.Add(btnAdd);
		FF9A181C.Controls.Add(B0941CBF);
		FF9A181C.Controls.Add(ckbUuTienMbasic);
		FF9A181C.Cursor = System.Windows.Forms.Cursors.Arrow;
		FF9A181C.Dock = System.Windows.Forms.DockStyle.Fill;
		FF9A181C.Location = new System.Drawing.Point(0, 0);
		FF9A181C.Name = "panel1";
		FF9A181C.Size = new System.Drawing.Size(663, 476);
		FF9A181C.TabIndex = 0;
		FF9A181C.Click += new System.EventHandler(FF9A181C_Click);
		FF9A181C.Paint += new System.Windows.Forms.PaintEventHandler(FF9A181C_Paint);
		label25.AutoSize = true;
		label25.Location = new System.Drawing.Point(314, 108);
		label25.Name = "label25";
		label25.Size = new System.Drawing.Size(135, 16);
		label25.TabIndex = 34;
		label25.Text = "Chơ\u0300 xo\u0301a comment (s):";
		B695752F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B695752F.Location = new System.Drawing.Point(526, 108);
		B695752F.Name = "label27";
		B695752F.Size = new System.Drawing.Size(29, 16);
		B695752F.TabIndex = 38;
		B695752F.Text = ">";
		B695752F.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		plCommentText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentText.Controls.Add(cbbTuyChonNoiDung);
		plCommentText.Controls.Add(btnHuongDanNhapNoiDung);
		plCommentText.Controls.Add(D52A5DAA);
		plCommentText.Controls.Add(ckbAutoDeleteComment);
		plCommentText.Controls.Add(B28F9233);
		plCommentText.Controls.Add(BF16CDAD);
		plCommentText.Location = new System.Drawing.Point(317, 135);
		plCommentText.Name = "plCommentText";
		plCommentText.Size = new System.Drawing.Size(311, 273);
		plCommentText.TabIndex = 164;
		plCommentText.Paint += new System.Windows.Forms.PaintEventHandler(C481AD3E);
		cbbTuyChonNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDung.FormattingEnabled = true;
		cbbTuyChonNoiDung.Location = new System.Drawing.Point(69, 219);
		cbbTuyChonNoiDung.Name = "cbbTuyChonNoiDung";
		cbbTuyChonNoiDung.Size = new System.Drawing.Size(202, 24);
		cbbTuyChonNoiDung.TabIndex = 180;
		cbbTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(cbbTuyChonNoiDung_SelectedIndexChanged);
		btnHuongDanNhapNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnHuongDanNhapNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuongDanNhapNoiDung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuongDanNhapNoiDung.Location = new System.Drawing.Point(277, 218);
		btnHuongDanNhapNoiDung.Name = "btnHuongDanNhapNoiDung";
		btnHuongDanNhapNoiDung.Size = new System.Drawing.Size(26, 26);
		btnHuongDanNhapNoiDung.TabIndex = 179;
		btnHuongDanNhapNoiDung.Text = "?";
		btnHuongDanNhapNoiDung.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Click += new System.EventHandler(btnHuongDanNhapNoiDung_Click);
		D52A5DAA.AutoSize = true;
		D52A5DAA.Location = new System.Drawing.Point(3, 222);
		D52A5DAA.Name = "label8";
		D52A5DAA.Size = new System.Drawing.Size(64, 16);
		D52A5DAA.TabIndex = 178;
		D52A5DAA.Text = "Tùy chọn:";
		ckbAutoDeleteComment.AutoSize = true;
		ckbAutoDeleteComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoDeleteComment.Location = new System.Drawing.Point(6, 247);
		ckbAutoDeleteComment.Name = "ckbAutoDeleteComment";
		ckbAutoDeleteComment.Size = new System.Drawing.Size(169, 20);
		ckbAutoDeleteComment.TabIndex = 176;
		ckbAutoDeleteComment.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		ckbAutoDeleteComment.UseVisualStyleBackColor = true;
		B28F9233.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B28F9233.Location = new System.Drawing.Point(7, 26);
		B28F9233.Name = "txtComment";
		B28F9233.Size = new System.Drawing.Size(296, 186);
		B28F9233.TabIndex = 1;
		B28F9233.Text = "";
		B28F9233.WordWrap = false;
		B28F9233.TextChanged += new System.EventHandler(B28F9233_TextChanged);
		BF16CDAD.AutoSize = true;
		BF16CDAD.Location = new System.Drawing.Point(3, 6);
		BF16CDAD.Name = "lblComment";
		BF16CDAD.Size = new System.Drawing.Size(139, 16);
		BF16CDAD.TabIndex = 0;
		BF16CDAD.Text = "Nội dung bình luận (0):";
		B1A4A6BD.Location = new System.Drawing.Point(455, 106);
		B1A4A6BD.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		B1A4A6BD.Name = "nudDelayDeleteFrom";
		B1A4A6BD.Size = new System.Drawing.Size(56, 23);
		B1A4A6BD.TabIndex = 5;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(label2);
		panel2.Controls.Add(txtIdPost);
		panel2.Controls.Add(ckbTuDongXoa);
		panel2.Location = new System.Drawing.Point(30, 135);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(252, 273);
		panel2.TabIndex = 181;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(3, 4);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(176, 16);
		label2.TabIndex = 40;
		label2.Text = "Nhâ\u0323p Id hoă\u0323c link ba\u0300i viê\u0301t (0):";
		txtIdPost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtIdPost.Location = new System.Drawing.Point(6, 24);
		txtIdPost.Name = "txtIdPost";
		txtIdPost.Size = new System.Drawing.Size(238, 220);
		txtIdPost.TabIndex = 1;
		txtIdPost.Text = "";
		txtIdPost.WordWrap = false;
		txtIdPost.TextChanged += new System.EventHandler(txtIdPost_TextChanged);
		ckbTuDongXoa.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbTuDongXoa.AutoSize = true;
		ckbTuDongXoa.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoa.Location = new System.Drawing.Point(6, 247);
		ckbTuDongXoa.Name = "ckbTuDongXoa";
		ckbTuDongXoa.Size = new System.Drawing.Size(192, 20);
		ckbTuDongXoa.TabIndex = 176;
		ckbTuDongXoa.Text = "Xóa link ba\u0300i viê\u0301t đã tương tác";
		ckbTuDongXoa.UseVisualStyleBackColor = true;
		nudDelayDeleteTo.Location = new System.Drawing.Point(572, 106);
		nudDelayDeleteTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayDeleteTo.Name = "nudDelayDeleteTo";
		nudDelayDeleteTo.Size = new System.Drawing.Size(56, 23);
		nudDelayDeleteTo.TabIndex = 6;
		label49.AutoSize = true;
		label49.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label49.Location = new System.Drawing.Point(27, 79);
		label49.Name = "label49";
		label49.Size = new System.Drawing.Size(84, 16);
		label49.TabIndex = 169;
		label49.Text = "Sô\u0301 lươ\u0323ng ba\u0300i:";
		nudSoLuongUidFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidFrom.Location = new System.Drawing.Point(129, 77);
		nudSoLuongUidFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidFrom.Name = "nudSoLuongUidFrom";
		nudSoLuongUidFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidFrom.TabIndex = 167;
		nudSoLuongUidFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		E32AA68D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E32AA68D.Location = new System.Drawing.Point(226, 77);
		E32AA68D.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		E32AA68D.Name = "nudSoLuongUidTo";
		E32AA68D.Size = new System.Drawing.Size(56, 23);
		E32AA68D.TabIndex = 168;
		E32AA68D.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		E5A7C0B6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		E5A7C0B6.Location = new System.Drawing.Point(191, 79);
		E5A7C0B6.Name = "label66";
		E5A7C0B6.Size = new System.Drawing.Size(29, 16);
		E5A7C0B6.TabIndex = 171;
		E5A7C0B6.Text = ">";
		E5A7C0B6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudTimeTo.Location = new System.Drawing.Point(572, 77);
		nudTimeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeTo.Name = "nudTimeTo";
		nudTimeTo.Size = new System.Drawing.Size(56, 23);
		nudTimeTo.TabIndex = 4;
		nudDelayTo.Location = new System.Drawing.Point(226, 106);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		AC276601.Location = new System.Drawing.Point(455, 77);
		AC276601.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AC276601.Name = "nudTimeFrom";
		AC276601.Size = new System.Drawing.Size(56, 23);
		AC276601.TabIndex = 3;
		nudDelayFrom.Location = new System.Drawing.Point(129, 106);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		BFB81026.Location = new System.Drawing.Point(129, 49);
		BFB81026.Name = "txtTenHanhDong";
		BFB81026.Size = new System.Drawing.Size(153, 23);
		BFB81026.TabIndex = 0;
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(526, 79);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 38;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(191, 108);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 38;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(314, 79);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(103, 16);
		label3.TabIndex = 34;
		label3.Text = "Xem bài viết (s):";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 108);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 34;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(317, 434);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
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
		btnAdd.Location = new System.Drawing.Point(210, 434);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		B0941CBF.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B0941CBF.BackColor = System.Drawing.Color.White;
		B0941CBF.BorderRadius = 0;
		B0941CBF.BottomSahddow = true;
		B0941CBF.color = System.Drawing.Color.DarkViolet;
		B0941CBF.Controls.Add(pnlHeader);
		B0941CBF.LeftSahddow = false;
		B0941CBF.Location = new System.Drawing.Point(1, 0);
		B0941CBF.Name = "bunifuCards1";
		B0941CBF.RightSahddow = true;
		B0941CBF.ShadowDepth = 20;
		B0941CBF.Size = new System.Drawing.Size(660, 37);
		B0941CBF.TabIndex = 28;
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(30, 414);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 176;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(663, 476);
		base.Controls.Add(FF9A181C);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDUptopBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(AAA797A5);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		FF9A181C.ResumeLayout(false);
		FF9A181C.PerformLayout();
		plCommentText.ResumeLayout(false);
		plCommentText.PerformLayout();
		((System.ComponentModel.ISupportInitialize)B1A4A6BD).EndInit();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayDeleteTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)E32AA68D).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)AC276601).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		B0941CBF.ResumeLayout(false);
		ResumeLayout(false);
	}
}
