using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDOnOff2FA : Form
{
	internal GClass8 F18991AE;

	internal string C796D80F;

	internal string string_0;

	internal string C2A6C72F;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel E1B15C83;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button C81B4A13;

	internal BunifuCards bunifuCards1;

	internal Panel C934E294;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel E7B3C7A6;

	internal RadioButton rbBat2FA;

	internal RadioButton rbTat2FA;

	internal Panel BEB86939;

	internal RadioButton rbXoa2FACu;

	internal RadioButton A78B6A3A;

	internal RadioButton CBBD6306;

	internal Label label2;

	internal ComboBox cbbTuyChon;

	internal Label F382DDA2;

	public fHDOnOff2FA(string string_1, int C7819505 = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		C796D80F = string_1;
		C2A6C72F = string_2;
		int_0 = C7819505;
		string text = base.Name.Substring(1);
		string text2 = "Bật - Tắt 2FA";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string string_3 = "";
		switch (C7819505)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			string_3 = dataTable.Rows[0]["CauHinh"].ToString();
			C81B4A13.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F18991AE = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDOnOff2FA_Load(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = new List<string> { "Bật", "Tắt" };
			GClass6.D1088987(cbbTuyChon, list_);
			cbbTuyChon.SelectedIndex = F18991AE.method_4("cbbTuyChon");
			if (F18991AE.method_4("typeOnOff2FA") == 0)
			{
				rbTat2FA.Checked = true;
			}
			else
			{
				rbBat2FA.Checked = true;
			}
			if (F18991AE.method_4("neuDaCo2FA") == 0)
			{
				CBBD6306.Checked = true;
			}
			else if (F18991AE.method_4("neuDaCo2FA") == 1)
			{
				A78B6A3A.Checked = true;
			}
			else
			{
				rbXoa2FACu.Checked = true;
			}
			CE8A1F8B(null, null);
			rbBat2FA_CheckedChanged(null, null);
		}
		catch
		{
		}
	}

	private void FC2F5C2A(object sender, EventArgs e)
	{
		Close();
	}

	private void C81B4A13_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("cbbTuyChon", cbbTuyChon.SelectedIndex);
		if (rbTat2FA.Checked)
		{
			gClass.method_6("typeOnOff2FA", 0);
		}
		else
		{
			gClass.method_6("typeOnOff2FA", 1);
		}
		if (CBBD6306.Checked)
		{
			gClass.method_6("neuDaCo2FA", 0);
		}
		else if (A78B6A3A.Checked)
		{
			gClass.method_6("neuDaCo2FA", 1);
		}
		else
		{
			gClass.method_6("neuDaCo2FA", 2);
		}
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?")) == DialogResult.Yes)
			{
				if (Class144.smethod_9(C796D80F, text, string_0, text2))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5(GClass18.EB2AF72C("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
				}
			}
		}
		else if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?")) == DialogResult.Yes)
		{
			if (Class144.smethod_11(C2A6C72F, text, text2))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
			}
		}
	}

	private void E72EBB29(object sender, EventArgs e)
	{
		Close();
	}

	private void E1B15C83_Paint(object sender, PaintEventArgs e)
	{
		if (E1B15C83.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, E1B15C83.ClientSize.Width - num, E1B15C83.ClientSize.Height - num));
		}
	}

	private void CE8A1F8B(object sender, EventArgs e)
	{
	}

	private void rbBat2FA_CheckedChanged(object sender, EventArgs e)
	{
		BEB86939.Enabled = rbBat2FA.Checked;
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool A4893484)
	{
		if (A4893484 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A4893484);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDOnOff2FA));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		E7B3C7A6 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		C934E294 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E1B15C83 = new System.Windows.Forms.Panel();
		cbbTuyChon = new System.Windows.Forms.ComboBox();
		F382DDA2 = new System.Windows.Forms.Label();
		BEB86939 = new System.Windows.Forms.Panel();
		rbXoa2FACu = new System.Windows.Forms.RadioButton();
		A78B6A3A = new System.Windows.Forms.RadioButton();
		CBBD6306 = new System.Windows.Forms.RadioButton();
		label2 = new System.Windows.Forms.Label();
		rbBat2FA = new System.Windows.Forms.RadioButton();
		rbTat2FA = new System.Windows.Forms.RadioButton();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		C81B4A13 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C934E294.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		E1B15C83.SuspendLayout();
		BEB86939.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = E7B3C7A6;
		bunifuDragControl_0.Vertical = true;
		E7B3C7A6.BackColor = System.Drawing.Color.Transparent;
		E7B3C7A6.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E7B3C7A6.Dock = System.Windows.Forms.DockStyle.Fill;
		E7B3C7A6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E7B3C7A6.ForeColor = System.Drawing.Color.Black;
		E7B3C7A6.Location = new System.Drawing.Point(0, 0);
		E7B3C7A6.Name = "bunifuCustomLabel1";
		E7B3C7A6.Size = new System.Drawing.Size(358, 31);
		E7B3C7A6.TabIndex = 12;
		E7B3C7A6.Text = "Cấu hình Bật - Tắt 2FA";
		E7B3C7A6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = C934E294;
		bunifuDragControl_1.Vertical = true;
		C934E294.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C934E294.BackColor = System.Drawing.Color.White;
		C934E294.Controls.Add(button1);
		C934E294.Controls.Add(pictureBox1);
		C934E294.Controls.Add(E7B3C7A6);
		C934E294.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C934E294.Location = new System.Drawing.Point(0, 3);
		C934E294.Name = "pnlHeader";
		C934E294.Size = new System.Drawing.Size(358, 31);
		C934E294.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(327, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(FC2F5C2A);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		E1B15C83.BackColor = System.Drawing.Color.White;
		E1B15C83.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E1B15C83.Controls.Add(cbbTuyChon);
		E1B15C83.Controls.Add(F382DDA2);
		E1B15C83.Controls.Add(BEB86939);
		E1B15C83.Controls.Add(rbBat2FA);
		E1B15C83.Controls.Add(rbTat2FA);
		E1B15C83.Controls.Add(txtTenHanhDong);
		E1B15C83.Controls.Add(label1);
		E1B15C83.Controls.Add(btnCancel);
		E1B15C83.Controls.Add(C81B4A13);
		E1B15C83.Controls.Add(bunifuCards1);
		E1B15C83.Cursor = System.Windows.Forms.Cursors.Arrow;
		E1B15C83.Dock = System.Windows.Forms.DockStyle.Fill;
		E1B15C83.Location = new System.Drawing.Point(0, 0);
		E1B15C83.Name = "panel1";
		E1B15C83.Size = new System.Drawing.Size(361, 167);
		E1B15C83.TabIndex = 0;
		E1B15C83.Paint += new System.Windows.Forms.PaintEventHandler(E1B15C83_Paint);
		cbbTuyChon.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChon.FormattingEnabled = true;
		cbbTuyChon.Location = new System.Drawing.Point(131, 78);
		cbbTuyChon.Name = "cbbTuyChon";
		cbbTuyChon.Size = new System.Drawing.Size(194, 24);
		cbbTuyChon.TabIndex = 50;
		F382DDA2.AutoSize = true;
		F382DDA2.Location = new System.Drawing.Point(26, 81);
		F382DDA2.Name = "label3";
		F382DDA2.Size = new System.Drawing.Size(64, 16);
		F382DDA2.TabIndex = 49;
		F382DDA2.Text = "Tùy chọn:";
		BEB86939.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BEB86939.Controls.Add(rbXoa2FACu);
		BEB86939.Controls.Add(A78B6A3A);
		BEB86939.Controls.Add(CBBD6306);
		BEB86939.Controls.Add(label2);
		BEB86939.Location = new System.Drawing.Point(131, 297);
		BEB86939.Name = "plBat2FA";
		BEB86939.Size = new System.Drawing.Size(204, 97);
		BEB86939.TabIndex = 48;
		rbXoa2FACu.AutoSize = true;
		rbXoa2FACu.Cursor = System.Windows.Forms.Cursors.Hand;
		rbXoa2FACu.Location = new System.Drawing.Point(6, 72);
		rbXoa2FACu.Name = "rbXoa2FACu";
		rbXoa2FACu.Size = new System.Drawing.Size(193, 20);
		rbXoa2FACu.TabIndex = 34;
		rbXoa2FACu.TabStop = true;
		rbXoa2FACu.Text = "Xóa 2FA cũ rồi thêm 2FA mới";
		rbXoa2FACu.UseVisualStyleBackColor = true;
		A78B6A3A.AutoSize = true;
		A78B6A3A.Cursor = System.Windows.Forms.Cursors.Hand;
		A78B6A3A.Location = new System.Drawing.Point(6, 47);
		A78B6A3A.Name = "rbGiu2FACu";
		A78B6A3A.Size = new System.Drawing.Size(188, 20);
		A78B6A3A.TabIndex = 33;
		A78B6A3A.TabStop = true;
		A78B6A3A.Text = "Giữ 2FA cũ và thêm 2FA mới";
		A78B6A3A.UseVisualStyleBackColor = true;
		CBBD6306.AutoSize = true;
		CBBD6306.Cursor = System.Windows.Forms.Cursors.Hand;
		CBBD6306.Location = new System.Drawing.Point(6, 22);
		CBBD6306.Name = "rbKhongBat2FA";
		CBBD6306.Size = new System.Drawing.Size(134, 20);
		CBBD6306.TabIndex = 32;
		CBBD6306.TabStop = true;
		CBBD6306.Text = "Không bật 2FA nữa";
		CBBD6306.UseVisualStyleBackColor = true;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(3, 2);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(169, 16);
		label2.TabIndex = 31;
		label2.Text = "Nếu tài khoản đã có 2FA thì:";
		rbBat2FA.AutoSize = true;
		rbBat2FA.Cursor = System.Windows.Forms.Cursors.Hand;
		rbBat2FA.Location = new System.Drawing.Point(30, 297);
		rbBat2FA.Name = "rbBat2FA";
		rbBat2FA.Size = new System.Drawing.Size(69, 20);
		rbBat2FA.TabIndex = 47;
		rbBat2FA.Text = "Bật 2FA";
		rbBat2FA.UseVisualStyleBackColor = true;
		rbBat2FA.CheckedChanged += new System.EventHandler(rbBat2FA_CheckedChanged);
		rbTat2FA.AutoSize = true;
		rbTat2FA.Checked = true;
		rbTat2FA.Cursor = System.Windows.Forms.Cursors.Hand;
		rbTat2FA.Location = new System.Drawing.Point(29, 273);
		rbTat2FA.Name = "rbTat2FA";
		rbTat2FA.Size = new System.Drawing.Size(70, 20);
		rbTat2FA.TabIndex = 47;
		rbTat2FA.TabStop = true;
		rbTat2FA.Text = "Tắt 2FA";
		rbTat2FA.UseVisualStyleBackColor = true;
		txtTenHanhDong.Location = new System.Drawing.Point(131, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(26, 52);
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
		btnCancel.Location = new System.Drawing.Point(187, 122);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(E72EBB29);
		C81B4A13.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C81B4A13.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C81B4A13.Cursor = System.Windows.Forms.Cursors.Hand;
		C81B4A13.FlatAppearance.BorderSize = 0;
		C81B4A13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C81B4A13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C81B4A13.ForeColor = System.Drawing.Color.White;
		C81B4A13.Location = new System.Drawing.Point(80, 122);
		C81B4A13.Name = "btnAdd";
		C81B4A13.Size = new System.Drawing.Size(92, 29);
		C81B4A13.TabIndex = 6;
		C81B4A13.Text = "Thêm";
		C81B4A13.UseVisualStyleBackColor = false;
		C81B4A13.Click += new System.EventHandler(C81B4A13_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(C934E294);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(358, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(361, 167);
		base.Controls.Add(E1B15C83);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDOnOff2FA";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDOnOff2FA_Load);
		C934E294.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		E1B15C83.ResumeLayout(false);
		E1B15C83.PerformLayout();
		BEB86939.ResumeLayout(false);
		BEB86939.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
