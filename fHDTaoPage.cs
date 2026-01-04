using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTaoPage : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string B928A085;

	internal int int_0;

	internal static bool EA9BFD11;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl EC94CC30;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown CC8EDB8A;

	internal TextBox txtTenHanhDong;

	internal Label label3;

	internal Label label2;

	internal Label D08323AD;

	internal Button btnCancel;

	internal Button D62E4527;

	internal BunifuCards bunifuCards1;

	internal Panel EA292AB7;

	internal Button button1;

	internal PictureBox A42A458F;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown A3992D15;

	internal NumericUpDown nudDelayFrom;

	internal Label F2152C39;

	internal Label CA06943F;

	internal RichTextBox txtPageName;

	internal RichTextBox CD8D2A0E;

	internal Label lblPageName;

	internal Label lblCatagory;

	internal TextBox C684DEBF;

	internal Label lblToCookie;

	internal CheckBox ckbAutoDeleteContent;

	public fHDTaoPage(string string_2, int ECA4D10E = 0, string string_3 = "")
	{
		InitializeComponent();
		EA9BFD11 = false;
		string_0 = string_2;
		B928A085 = string_3;
		int_0 = ECA4D10E;
		if (Class144.B6210A2D("", "HDTaoPage").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDTaoPage', 'Tạo Page');");
		}
		string text = "";
		switch (ECA4D10E)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDTaoPage");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = dataTable2.Rows[0]["MoTa"].ToString();
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			D62E4527.Text = "Câ\u0323p nhâ\u0323t";
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
		lblToCookie.Visible = E638E032.bool_0;
		C684DEBF.Visible = E638E032.bool_0;
	}

	private void fHDTaoPage_Load(object sender, EventArgs e)
	{
		try
		{
			CC8EDB8A.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			A3992D15.Value = gclass8_0.method_4("nudDelayTo", 5);
			txtPageName.Text = gclass8_0.method_1("txtPageName");
			CD8D2A0E.Text = gclass8_0.method_1("txtCatagory");
			ckbAutoDeleteContent.Checked = gclass8_0.method_5("ckbAutoDeleteContent");
			C684DEBF.Text = gclass8_0.method_1("txtToCookie");
		}
		catch
		{
		}
		txtPageName.smethod_4("Nhập tên page (có thể sử dụng ký tự * để random 1 số từ 0 -> 9, ví dụ: Phần mềm nuôi nick ***)...");
		CD8D2A0E.smethod_4("Nhập tên danh mục page bằng tiếng anh (ví dụ: digital creator, creator)...");
	}

	private void A009C39F(object sender, EventArgs e)
	{
		Close();
	}

	private void D62E4527_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", CC8EDB8A.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", A3992D15.Value);
		gClass.method_6("txtPageName", (txtPageName.Text == "Nhập tên page (có thể sử dụng ký tự * để random 1 số từ 0 -> 9, ví dụ: Phần mềm nuôi nick ***)...") ? "" : txtPageName.Text);
		gClass.method_6("txtCatagory", (CD8D2A0E.Text == "Nhập tên danh mục page bằng tiếng anh (ví dụ: digital creator, creator)...") ? "" : CD8D2A0E.Text);
		gClass.method_6("ckbAutoDeleteContent", ckbAutoDeleteContent.Checked);
		gClass.method_6("txtToCookie", C684DEBF.Text);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, text2))
				{
					EA9BFD11 = true;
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
			if (Class144.smethod_11(B928A085, text, text2))
			{
				EA9BFD11 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void DA0ACC8A(object sender, EventArgs e)
	{
		Close();
	}

	private void A98EFD83(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void txtPageName_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtPageName, lblPageName);
	}

	private void C38209BF(object sender, EventArgs e)
	{
		GClass6.D39C10A0(CD8D2A0E, lblCatagory);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTaoPage));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		EC94CC30 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		EA292AB7 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		A42A458F = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		txtPageName = new System.Windows.Forms.RichTextBox();
		CD8D2A0E = new System.Windows.Forms.RichTextBox();
		A3992D15 = new System.Windows.Forms.NumericUpDown();
		lblPageName = new System.Windows.Forms.Label();
		lblCatagory = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		F2152C39 = new System.Windows.Forms.Label();
		CA06943F = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		CC8EDB8A = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		D08323AD = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		D62E4527 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C684DEBF = new System.Windows.Forms.TextBox();
		lblToCookie = new System.Windows.Forms.Label();
		ckbAutoDeleteContent = new System.Windows.Forms.CheckBox();
		EA292AB7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A42A458F).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A3992D15).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)CC8EDB8A).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(352, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Tạo page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EC94CC30.Fixed = true;
		EC94CC30.Horizontal = true;
		EC94CC30.TargetControl = EA292AB7;
		EC94CC30.Vertical = true;
		EA292AB7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EA292AB7.BackColor = System.Drawing.Color.White;
		EA292AB7.Controls.Add(button1);
		EA292AB7.Controls.Add(A42A458F);
		EA292AB7.Controls.Add(bunifuCustomLabel1);
		EA292AB7.Cursor = System.Windows.Forms.Cursors.SizeAll;
		EA292AB7.Location = new System.Drawing.Point(0, 3);
		EA292AB7.Name = "pnlHeader";
		EA292AB7.Size = new System.Drawing.Size(352, 31);
		EA292AB7.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(321, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(A009C39F);
		A42A458F.Cursor = System.Windows.Forms.Cursors.Default;
		A42A458F.Image = B912121A.D7043492;
		A42A458F.Location = new System.Drawing.Point(3, 2);
		A42A458F.Name = "pictureBox1";
		A42A458F.Size = new System.Drawing.Size(34, 27);
		A42A458F.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		A42A458F.TabIndex = 76;
		A42A458F.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(ckbAutoDeleteContent);
		panel1.Controls.Add(txtPageName);
		panel1.Controls.Add(CD8D2A0E);
		panel1.Controls.Add(A3992D15);
		panel1.Controls.Add(lblPageName);
		panel1.Controls.Add(lblCatagory);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(F2152C39);
		panel1.Controls.Add(CA06943F);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(CC8EDB8A);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(D08323AD);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(D62E4527);
		panel1.Controls.Add(bunifuCards1);
		panel1.Controls.Add(C684DEBF);
		panel1.Controls.Add(lblToCookie);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(355, 438);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(A98EFD83);
		txtPageName.Location = new System.Drawing.Point(30, 153);
		txtPageName.Name = "txtPageName";
		txtPageName.Size = new System.Drawing.Size(295, 98);
		txtPageName.TabIndex = 47;
		txtPageName.Text = "";
		txtPageName.WordWrap = false;
		txtPageName.TextChanged += new System.EventHandler(txtPageName_TextChanged);
		CD8D2A0E.Location = new System.Drawing.Point(30, 272);
		CD8D2A0E.Name = "txtCatagory";
		CD8D2A0E.Size = new System.Drawing.Size(295, 98);
		CD8D2A0E.TabIndex = 47;
		CD8D2A0E.Text = "";
		CD8D2A0E.WordWrap = false;
		CD8D2A0E.TextChanged += new System.EventHandler(C38209BF);
		A3992D15.Location = new System.Drawing.Point(229, 107);
		A3992D15.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A3992D15.Name = "nudDelayTo";
		A3992D15.Size = new System.Drawing.Size(56, 23);
		A3992D15.TabIndex = 4;
		lblPageName.AutoSize = true;
		lblPageName.Location = new System.Drawing.Point(27, 135);
		lblPageName.Name = "lblPageName";
		lblPageName.Size = new System.Drawing.Size(87, 16);
		lblPageName.TabIndex = 0;
		lblPageName.Text = "Tên page (0):";
		lblCatagory.AutoSize = true;
		lblCatagory.Location = new System.Drawing.Point(27, 254);
		lblCatagory.Name = "lblCatagory";
		lblCatagory.Size = new System.Drawing.Size(122, 16);
		lblCatagory.TabIndex = 0;
		lblCatagory.Text = "Danh mục page (0):";
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		F2152C39.AutoSize = true;
		F2152C39.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F2152C39.Location = new System.Drawing.Point(199, 109);
		F2152C39.Name = "label7";
		F2152C39.Size = new System.Drawing.Size(18, 16);
		F2152C39.TabIndex = 46;
		F2152C39.Text = ">";
		CA06943F.AutoSize = true;
		CA06943F.Location = new System.Drawing.Point(27, 109);
		CA06943F.Name = "label5";
		CA06943F.Size = new System.Drawing.Size(92, 16);
		CA06943F.TabIndex = 44;
		CA06943F.Text = "Delay time (s):";
		nudSoLuongTo.Location = new System.Drawing.Point(229, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		CC8EDB8A.Location = new System.Drawing.Point(132, 78);
		CC8EDB8A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CC8EDB8A.Name = "nudSoLuongFrom";
		CC8EDB8A.Size = new System.Drawing.Size(56, 23);
		CC8EDB8A.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(199, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(18, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(95, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng page:";
		D08323AD.AutoSize = true;
		D08323AD.Location = new System.Drawing.Point(27, 52);
		D08323AD.Name = "label1";
		D08323AD.Size = new System.Drawing.Size(98, 16);
		D08323AD.TabIndex = 31;
		D08323AD.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(184, 394);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(DA0ACC8A);
		D62E4527.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D62E4527.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		D62E4527.Cursor = System.Windows.Forms.Cursors.Hand;
		D62E4527.FlatAppearance.BorderSize = 0;
		D62E4527.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D62E4527.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D62E4527.ForeColor = System.Drawing.Color.White;
		D62E4527.Location = new System.Drawing.Point(77, 394);
		D62E4527.Name = "btnAdd";
		D62E4527.Size = new System.Drawing.Size(92, 29);
		D62E4527.TabIndex = 6;
		D62E4527.Text = "Thêm";
		D62E4527.UseVisualStyleBackColor = false;
		D62E4527.Click += new System.EventHandler(D62E4527_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(EA292AB7);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(352, 37);
		bunifuCards1.TabIndex = 28;
		C684DEBF.Location = new System.Drawing.Point(147, 375);
		C684DEBF.Name = "txtToCookie";
		C684DEBF.Size = new System.Drawing.Size(178, 23);
		C684DEBF.TabIndex = 0;
		lblToCookie.AutoSize = true;
		lblToCookie.Location = new System.Drawing.Point(27, 377);
		lblToCookie.Name = "lblToCookie";
		lblToCookie.Size = new System.Drawing.Size(114, 16);
		lblToCookie.TabIndex = 31;
		lblToCookie.Text = "Cookie nhận page:";
		ckbAutoDeleteContent.AutoSize = true;
		ckbAutoDeleteContent.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoDeleteContent.Location = new System.Drawing.Point(132, 133);
		ckbAutoDeleteContent.Name = "ckbAutoDeleteContent";
		ckbAutoDeleteContent.Size = new System.Drawing.Size(169, 20);
		ckbAutoDeleteContent.TabIndex = 177;
		ckbAutoDeleteContent.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		ckbAutoDeleteContent.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(355, 438);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTaoPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDTaoPage_Load);
		EA292AB7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)A42A458F).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A3992D15).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)CC8EDB8A).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
