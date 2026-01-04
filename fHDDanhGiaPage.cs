using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDanhGiaPage : Form
{
	internal GClass8 DD0FAC91;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer B5B55E2A = null;

	internal BunifuDragControl AA300C00;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label CBA09F0A;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards AD0A7229;

	internal Panel pnlHeader;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label F52A4E05;

	internal RichTextBox txtComment;

	internal Button btnMinimize;

	internal Label lblUid;

	internal TextBox txtUid;

	internal CheckBox F239E685;

	internal ComboBox C18F650C;

	internal Button CB802499;

	internal Label label8;

	public fHDDanhGiaPage(string BE97CD20, int int_1 = 0, string EE1DC781 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = BE97CD20;
		string_2 = EE1DC781;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Đánh giá Page";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(EE1DC781);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = "Câ\u0323p nhâ\u0323t";
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		DD0FAC91 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDDanhGiaPage_Load(object sender, EventArgs e)
	{
		E6287218();
		try
		{
			txtUid.Text = DD0FAC91.method_1("txtUid");
			txtComment.Text = DD0FAC91.method_1("txtComment");
			C18F650C.SelectedIndex = DD0FAC91.method_4("typeNganCach");
			F239E685.Checked = DD0FAC91.method_5("ckbTuDongXoaNoiDung");
		}
		catch
		{
		}
		method_0();
	}

	private void E6287218()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(C18F650C, list_);
	}

	private void C1ACE71A(object sender, EventArgs e)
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
		List<string> list_ = txtComment.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p nô\u0323i dung đánh giá!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtUid", txtUid.Text.Trim());
		gClass.method_6("txtComment", txtComment.Text.Trim());
		gClass.method_6("typeNganCach", C18F650C.SelectedIndex);
		gClass.method_6("ckbTuDongXoaNoiDung", F239E685.Checked);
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

	private void txtComment_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, F52A4E05, C18F650C.SelectedIndex);
	}

	private void method_0()
	{
		method_2(null, null);
		method_1(null, null);
		A3943582(null, null);
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void A3943582(object sender, EventArgs e)
	{
	}

	private void F3B7B2B4(object sender, EventArgs e)
	{
		if (C18F650C.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtComment.Focus();
	}

	private void C18F650C_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, F52A4E05, C18F650C.SelectedIndex);
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && B5B55E2A != null)
		{
			B5B55E2A.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		B5B55E2A = new System.ComponentModel.Container();
		AA300C00 = new Bunifu.Framework.UI.BunifuDragControl(B5B55E2A);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(B5B55E2A);
		pnlHeader = new System.Windows.Forms.Panel();
		btnMinimize = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		C18F650C = new System.Windows.Forms.ComboBox();
		CB802499 = new System.Windows.Forms.Button();
		label8 = new System.Windows.Forms.Label();
		F239E685 = new System.Windows.Forms.CheckBox();
		txtComment = new System.Windows.Forms.RichTextBox();
		txtUid = new System.Windows.Forms.TextBox();
		F52A4E05 = new System.Windows.Forms.Label();
		lblUid = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		CBA09F0A = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		AD0A7229 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		AD0A7229.SuspendLayout();
		SuspendLayout();
		AA300C00.Fixed = true;
		AA300C00.Horizontal = true;
		AA300C00.TargetControl = bunifuCustomLabel1;
		AA300C00.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(343, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Đánh giá Page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(343, 31);
		pnlHeader.TabIndex = 9;
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = B912121A.FF26B42E;
		btnMinimize.Location = new System.Drawing.Point(310, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 78;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(C1ACE71A);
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
		panel1.Controls.Add(C18F650C);
		panel1.Controls.Add(CB802499);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(F239E685);
		panel1.Controls.Add(txtComment);
		panel1.Controls.Add(txtUid);
		panel1.Controls.Add(F52A4E05);
		panel1.Controls.Add(lblUid);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(CBA09F0A);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(AD0A7229);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(346, 350);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		C18F650C.Cursor = System.Windows.Forms.Cursors.Hand;
		C18F650C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C18F650C.FormattingEnabled = true;
		C18F650C.Location = new System.Drawing.Point(89, 244);
		C18F650C.Name = "cbbTuyChonNoiDung";
		C18F650C.Size = new System.Drawing.Size(193, 24);
		C18F650C.TabIndex = 198;
		C18F650C.SelectedIndexChanged += new System.EventHandler(C18F650C_SelectedIndexChanged);
		CB802499.Cursor = System.Windows.Forms.Cursors.Hand;
		CB802499.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CB802499.Location = new System.Drawing.Point(288, 243);
		CB802499.Name = "btnHuongDanNhapNoiDung";
		CB802499.Size = new System.Drawing.Size(26, 26);
		CB802499.TabIndex = 197;
		CB802499.Text = "?";
		CB802499.UseVisualStyleBackColor = true;
		CB802499.Click += new System.EventHandler(F3B7B2B4);
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(23, 247);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 196;
		label8.Text = "Tùy chọn:";
		F239E685.AutoSize = true;
		F239E685.Cursor = System.Windows.Forms.Cursors.Hand;
		F239E685.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F239E685.Location = new System.Drawing.Point(27, 274);
		F239E685.Name = "ckbTuDongXoaNoiDung";
		F239E685.Size = new System.Drawing.Size(219, 20);
		F239E685.TabIndex = 130;
		F239E685.Text = "Tư\u0323 đô\u0323ng xo\u0301a nô\u0323i dung đa\u0303 sư\u0309 du\u0323ng";
		F239E685.UseVisualStyleBackColor = true;
		txtComment.Location = new System.Drawing.Point(27, 128);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(287, 111);
		txtComment.TabIndex = 106;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(txtComment_TextChanged);
		txtUid.Location = new System.Drawing.Point(134, 78);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(180, 23);
		txtUid.TabIndex = 129;
		F52A4E05.AutoSize = true;
		F52A4E05.Location = new System.Drawing.Point(23, 108);
		F52A4E05.Name = "lblComment";
		F52A4E05.Size = new System.Drawing.Size(136, 16);
		F52A4E05.TabIndex = 0;
		F52A4E05.Text = "Nội dung đánh giá (0):";
		lblUid.AutoSize = true;
		lblUid.Location = new System.Drawing.Point(23, 81);
		lblUid.Name = "lblUid";
		lblUid.Size = new System.Drawing.Size(55, 16);
		lblUid.TabIndex = 126;
		lblUid.Text = "Id Page:";
		txtTenHanhDong.Location = new System.Drawing.Point(134, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(180, 23);
		txtTenHanhDong.TabIndex = 0;
		CBA09F0A.AutoSize = true;
		CBA09F0A.Location = new System.Drawing.Point(23, 52);
		CBA09F0A.Name = "label1";
		CBA09F0A.Size = new System.Drawing.Size(98, 16);
		CBA09F0A.TabIndex = 31;
		CBA09F0A.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(177, 308);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 12;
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
		btnAdd.Location = new System.Drawing.Point(79, 308);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		AD0A7229.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AD0A7229.BackColor = System.Drawing.Color.White;
		AD0A7229.BorderRadius = 0;
		AD0A7229.BottomSahddow = true;
		AD0A7229.color = System.Drawing.Color.DarkViolet;
		AD0A7229.Controls.Add(pnlHeader);
		AD0A7229.LeftSahddow = false;
		AD0A7229.Location = new System.Drawing.Point(1, 0);
		AD0A7229.Name = "bunifuCards1";
		AD0A7229.RightSahddow = true;
		AD0A7229.ShadowDepth = 20;
		AD0A7229.Size = new System.Drawing.Size(343, 37);
		AD0A7229.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(346, 350);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDanhGiaPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDDanhGiaPage_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		AD0A7229.ResumeLayout(false);
		ResumeLayout(false);
	}
}
