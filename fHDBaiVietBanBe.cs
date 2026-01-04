using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBaiVietBanBe : Form
{
	internal GClass8 gclass8_0;

	internal string F595961B;

	internal string D803F435;

	internal string string_0;

	internal int B906492D;

	internal static bool bool_0;

	internal ucTuongTacBaiVietv2 ED06DE3C;

	internal IContainer C7977199 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl DB2079B7;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button DDB80211;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel DBBBC793;

	internal Button button1;

	internal PictureBox CE9F9E1D;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label label49;

	internal NumericUpDown nudSoLuongBanBeFrom;

	internal Label F428EF32;

	internal NumericUpDown nudSoLuongBanBeTo;

	internal Label A2A1B110;

	internal NumericUpDown D41D64BB;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label5;

	internal Panel B33EA60B;

	internal NumericUpDown nudSoLuongBaiVietTo;

	internal NumericUpDown nudSoLuongBaiVietFrom;

	internal Label label3;

	internal Panel F0166882;

	internal TabControl B23CAE04;

	internal TabPage A8934480;

	internal TabPage DE264120;

	internal Label CEB0AB9C;

	internal Label label9;

	internal NumericUpDown nudThoiGianFrom;

	internal NumericUpDown E4B4901B;

	internal ComboBox DCBCFFB1;

	internal Label EE1256BC;

	public fHDBaiVietBanBe(string string_1, int int_0 = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		F595961B = string_1;
		string_0 = string_2;
		B906492D = int_0;
		string string_3 = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDBaiVietBanBe");
			D803F435 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			string_3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDBaiVietBanBe_Load(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudSoLuongBanBeFrom.Value = gclass8_0.method_4("nudSoLuongBanBeFrom", 1);
			nudSoLuongBanBeTo.Value = gclass8_0.method_4("nudSoLuongBanBeTo", 1);
			DCBCFFB1.SelectedIndex = gclass8_0.method_4("cbbOptionsPost");
			nudSoLuongBaiVietFrom.Value = gclass8_0.method_4("nudSoLuongBaiVietFrom", 1);
			nudSoLuongBaiVietTo.Value = gclass8_0.method_4("nudSoLuongBaiVietTo", 2);
			nudThoiGianFrom.Value = gclass8_0.method_4("nudThoiGianFrom", 30);
			E4B4901B.Value = gclass8_0.method_4("nudThoiGianTo", 30);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			D41D64BB.Value = gclass8_0.method_4("nudDelayTo", 5);
			ED06DE3C = new ucTuongTacBaiVietv2(gclass8_0);
			B33EA60B.Controls.Add(ED06DE3C);
		}
		catch
		{
		}
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Giơ\u0301i ha\u0323n sô\u0301 ba\u0300i viê\u0301t tương ta\u0301c", "Giơ\u0301i ha\u0323n thơ\u0300i gian tương ta\u0301c" };
		GClass6.D1088987(DCBCFFB1, list_);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D6364B0C(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = ED06DE3C.method_1();
		gClass.method_6("nudSoLuongBanBeFrom", nudSoLuongBanBeFrom.Value);
		gClass.method_6("nudSoLuongBanBeTo", nudSoLuongBanBeTo.Value);
		gClass.method_6("cbbOptionsPost", DCBCFFB1.SelectedIndex);
		gClass.method_6("nudSoLuongBaiVietFrom", nudSoLuongBaiVietFrom.Value);
		gClass.method_6("nudSoLuongBaiVietTo", nudSoLuongBaiVietTo.Value);
		gClass.method_6("nudThoiGianFrom", nudThoiGianFrom.Value);
		gClass.method_6("nudThoiGianTo", E4B4901B.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", D41D64BB.Value);
		string text2 = gClass.method_10();
		if (B906492D == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(F595961B, text, D803F435, text2))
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
			if (Class144.smethod_11(string_0, text, text2))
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

	private void DDB80211_Click(object sender, EventArgs e)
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

	private void CE9F9E1D_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
		}
	}

	private void DCBCFFB1_SelectedIndexChanged(object sender, EventArgs e)
	{
		B23CAE04.SelectedIndex = DCBCFFB1.SelectedIndex;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && C7977199 != null)
		{
			C7977199.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		C7977199 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBaiVietBanBe));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(C7977199);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		DB2079B7 = new Bunifu.Framework.UI.BunifuDragControl(C7977199);
		DBBBC793 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		CE9F9E1D = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		F0166882 = new System.Windows.Forms.Panel();
		B23CAE04 = new System.Windows.Forms.TabControl();
		A8934480 = new System.Windows.Forms.TabPage();
		F428EF32 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		nudSoLuongBaiVietFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongBaiVietTo = new System.Windows.Forms.NumericUpDown();
		DE264120 = new System.Windows.Forms.TabPage();
		CEB0AB9C = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		nudThoiGianFrom = new System.Windows.Forms.NumericUpDown();
		E4B4901B = new System.Windows.Forms.NumericUpDown();
		DCBCFFB1 = new System.Windows.Forms.ComboBox();
		EE1256BC = new System.Windows.Forms.Label();
		B33EA60B = new System.Windows.Forms.Panel();
		D41D64BB = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label49 = new System.Windows.Forms.Label();
		nudSoLuongBanBeFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongBanBeTo = new System.Windows.Forms.NumericUpDown();
		A2A1B110 = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		DDB80211 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		DBBBC793.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CE9F9E1D).BeginInit();
		panel1.SuspendLayout();
		F0166882.SuspendLayout();
		B23CAE04.SuspendLayout();
		A8934480.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietTo).BeginInit();
		DE264120.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)E4B4901B).BeginInit();
		((System.ComponentModel.ISupportInitialize)D41D64BB).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBanBeFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBanBeTo).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(716, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Bài viết Bạn bè";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		DB2079B7.Fixed = true;
		DB2079B7.Horizontal = true;
		DB2079B7.TargetControl = DBBBC793;
		DB2079B7.Vertical = true;
		DBBBC793.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DBBBC793.BackColor = System.Drawing.Color.White;
		DBBBC793.Controls.Add(button1);
		DBBBC793.Controls.Add(CE9F9E1D);
		DBBBC793.Controls.Add(bunifuCustomLabel1);
		DBBBC793.Cursor = System.Windows.Forms.Cursors.SizeAll;
		DBBBC793.Location = new System.Drawing.Point(0, 3);
		DBBBC793.Name = "pnlHeader";
		DBBBC793.Size = new System.Drawing.Size(716, 31);
		DBBBC793.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(685, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		CE9F9E1D.Cursor = System.Windows.Forms.Cursors.Default;
		CE9F9E1D.Image = B912121A.D7043492;
		CE9F9E1D.Location = new System.Drawing.Point(3, 2);
		CE9F9E1D.Name = "pictureBox1";
		CE9F9E1D.Size = new System.Drawing.Size(34, 27);
		CE9F9E1D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		CE9F9E1D.TabIndex = 76;
		CE9F9E1D.TabStop = false;
		CE9F9E1D.Click += new System.EventHandler(CE9F9E1D_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(F0166882);
		panel1.Controls.Add(DCBCFFB1);
		panel1.Controls.Add(EE1256BC);
		panel1.Controls.Add(B33EA60B);
		panel1.Controls.Add(D41D64BB);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label49);
		panel1.Controls.Add(nudSoLuongBanBeFrom);
		panel1.Controls.Add(nudSoLuongBanBeTo);
		panel1.Controls.Add(A2A1B110);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(DDB80211);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(719, 495);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		F0166882.Controls.Add(B23CAE04);
		F0166882.Location = new System.Drawing.Point(28, 137);
		F0166882.Name = "panel2";
		F0166882.Size = new System.Drawing.Size(266, 23);
		F0166882.TabIndex = 202;
		B23CAE04.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		B23CAE04.Controls.Add(A8934480);
		B23CAE04.Controls.Add(DE264120);
		B23CAE04.Location = new System.Drawing.Point(-5, -5);
		B23CAE04.Name = "tabOptionsPost";
		B23CAE04.SelectedIndex = 0;
		B23CAE04.Size = new System.Drawing.Size(276, 54);
		B23CAE04.TabIndex = 198;
		A8934480.Controls.Add(F428EF32);
		A8934480.Controls.Add(label3);
		A8934480.Controls.Add(nudSoLuongBaiVietFrom);
		A8934480.Controls.Add(nudSoLuongBaiVietTo);
		A8934480.Location = new System.Drawing.Point(4, 4);
		A8934480.Name = "tabPage1";
		A8934480.Padding = new System.Windows.Forms.Padding(3);
		A8934480.Size = new System.Drawing.Size(268, 25);
		A8934480.TabIndex = 0;
		A8934480.Text = "tabPage1";
		A8934480.UseVisualStyleBackColor = true;
		F428EF32.AutoSize = true;
		F428EF32.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F428EF32.Location = new System.Drawing.Point(0, 3);
		F428EF32.Name = "label19";
		F428EF32.Size = new System.Drawing.Size(98, 16);
		F428EF32.TabIndex = 101;
		F428EF32.Text = "Sô\u0301 ba\u0300i viê\u0301t/ba\u0323n:";
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(174, 3);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongBaiVietFrom.Location = new System.Drawing.Point(112, 1);
		nudSoLuongBaiVietFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongBaiVietFrom.Name = "nudSoLuongBaiVietFrom";
		nudSoLuongBaiVietFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongBaiVietFrom.TabIndex = 3;
		nudSoLuongBaiVietTo.Location = new System.Drawing.Point(209, 1);
		nudSoLuongBaiVietTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongBaiVietTo.Name = "nudSoLuongBaiVietTo";
		nudSoLuongBaiVietTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongBaiVietTo.TabIndex = 4;
		DE264120.Controls.Add(CEB0AB9C);
		DE264120.Controls.Add(label9);
		DE264120.Controls.Add(nudThoiGianFrom);
		DE264120.Controls.Add(E4B4901B);
		DE264120.Location = new System.Drawing.Point(4, 4);
		DE264120.Name = "tabPage2";
		DE264120.Padding = new System.Windows.Forms.Padding(3);
		DE264120.Size = new System.Drawing.Size(268, 28);
		DE264120.TabIndex = 1;
		DE264120.Text = "tabPage2";
		DE264120.UseVisualStyleBackColor = true;
		CEB0AB9C.AutoSize = true;
		CEB0AB9C.Location = new System.Drawing.Point(0, 3);
		CEB0AB9C.Name = "label8";
		CEB0AB9C.Size = new System.Drawing.Size(111, 16);
		CEB0AB9C.TabIndex = 40;
		CEB0AB9C.Text = "Thơ\u0300i gian/ba\u0323n (s):";
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(174, 3);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 41;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudThoiGianFrom.Location = new System.Drawing.Point(112, 1);
		nudThoiGianFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianFrom.Name = "nudThoiGianFrom";
		nudThoiGianFrom.Size = new System.Drawing.Size(56, 23);
		nudThoiGianFrom.TabIndex = 38;
		E4B4901B.Location = new System.Drawing.Point(209, 1);
		E4B4901B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E4B4901B.Name = "nudThoiGianTo";
		E4B4901B.Size = new System.Drawing.Size(56, 23);
		E4B4901B.TabIndex = 39;
		DCBCFFB1.Cursor = System.Windows.Forms.Cursors.Hand;
		DCBCFFB1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DCBCFFB1.DropDownWidth = 200;
		DCBCFFB1.FormattingEnabled = true;
		DCBCFFB1.Location = new System.Drawing.Point(139, 107);
		DCBCFFB1.Name = "cbbOptionsPost";
		DCBCFFB1.Size = new System.Drawing.Size(153, 24);
		DCBCFFB1.TabIndex = 200;
		DCBCFFB1.SelectedIndexChanged += new System.EventHandler(DCBCFFB1_SelectedIndexChanged);
		EE1256BC.AutoSize = true;
		EE1256BC.Location = new System.Drawing.Point(27, 110);
		EE1256BC.Name = "label6";
		EE1256BC.Size = new System.Drawing.Size(64, 16);
		EE1256BC.TabIndex = 201;
		EE1256BC.Text = "Tu\u0300y cho\u0323n:";
		B33EA60B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B33EA60B.Location = new System.Drawing.Point(30, 167);
		B33EA60B.Name = "plTuongTacBaiViet";
		B33EA60B.Size = new System.Drawing.Size(657, 266);
		B33EA60B.TabIndex = 198;
		D41D64BB.Location = new System.Drawing.Point(236, 167);
		D41D64BB.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D41D64BB.Name = "nudDelayTo";
		D41D64BB.Size = new System.Drawing.Size(56, 23);
		D41D64BB.TabIndex = 195;
		nudDelayFrom.Location = new System.Drawing.Point(139, 167);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 194;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(201, 169);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 197;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 169);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 196;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label49.AutoSize = true;
		label49.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label49.Location = new System.Drawing.Point(27, 80);
		label49.Name = "label49";
		label49.Size = new System.Drawing.Size(88, 16);
		label49.TabIndex = 92;
		label49.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		nudSoLuongBanBeFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongBanBeFrom.Location = new System.Drawing.Point(139, 78);
		nudSoLuongBanBeFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongBanBeFrom.Name = "nudSoLuongBanBeFrom";
		nudSoLuongBanBeFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongBanBeFrom.TabIndex = 1;
		nudSoLuongBanBeFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		nudSoLuongBanBeTo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongBanBeTo.Location = new System.Drawing.Point(236, 78);
		nudSoLuongBanBeTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongBanBeTo.Name = "nudSoLuongBanBeTo";
		nudSoLuongBanBeTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongBanBeTo.TabIndex = 2;
		nudSoLuongBanBeTo.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		A2A1B110.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		A2A1B110.Location = new System.Drawing.Point(201, 80);
		A2A1B110.Name = "label66";
		A2A1B110.Size = new System.Drawing.Size(29, 16);
		A2A1B110.TabIndex = 105;
		A2A1B110.Text = ">";
		A2A1B110.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		txtTenHanhDong.Location = new System.Drawing.Point(139, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		DDB80211.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		DDB80211.BackColor = System.Drawing.Color.Maroon;
		DDB80211.Cursor = System.Windows.Forms.Cursors.Hand;
		DDB80211.FlatAppearance.BorderSize = 0;
		DDB80211.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DDB80211.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DDB80211.ForeColor = System.Drawing.Color.White;
		DDB80211.Location = new System.Drawing.Point(367, 450);
		DDB80211.Name = "btnCancel";
		DDB80211.Size = new System.Drawing.Size(92, 29);
		DDB80211.TabIndex = 12;
		DDB80211.Text = "Đóng";
		DDB80211.UseVisualStyleBackColor = false;
		DDB80211.Click += new System.EventHandler(DDB80211_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(260, 450);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(D6364B0C);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(DBBBC793);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(716, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(719, 495);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBaiVietBanBe";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBaiVietBanBe_Load);
		DBBBC793.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)CE9F9E1D).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		F0166882.ResumeLayout(false);
		B23CAE04.ResumeLayout(false);
		A8934480.ResumeLayout(false);
		A8934480.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietTo).EndInit();
		DE264120.ResumeLayout(false);
		DE264120.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)E4B4901B).EndInit();
		((System.ComponentModel.ISupportInitialize)D41D64BB).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBanBeFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBanBeTo).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
