using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDHuyKetBan : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool B92F8A25;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown F698019F;

	internal NumericUpDown D9A77588;

	internal TextBox txtTenHanhDong;

	internal Label C62C03B7;

	internal Label E9A638B4;

	internal Label D2AD14A0;

	internal Label label1;

	internal Button btnCancel;

	internal Button BCA68B27;

	internal BunifuCards bunifuCards1;

	internal Panel DB165A38;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown A4855530;

	internal Label E488E111;

	internal Label label6;

	internal Label label5;

	internal RichTextBox txtUidKhongHuyKetBan;

	internal Label label10;

	internal ComboBox DA183694;

	internal Panel plDieuKienID;

	internal RichTextBox DB8E1CB1;

	internal Label lblUidHuyKetBan;

	internal Label label12;

	public fHDHuyKetBan(string string_3, int FA14CF98 = 0, string AC842219 = "")
	{
		InitializeComponent();
		B92F8A25 = false;
		string_0 = string_3;
		string_2 = AC842219;
		int_0 = FA14CF98;
		string text = "";
		switch (FA14CF98)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDHuyKetBan");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(AC842219);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			BCA68B27.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDHuyKetBan_Load(object sender, EventArgs e)
	{
		EEB38ABB();
		try
		{
			D9A77588.Value = gclass8_0.method_4("nudSoLuongFrom");
			F698019F.Value = gclass8_0.method_4("nudSoLuongTo");
			A4855530.Value = gclass8_0.method_4("nudDelayFrom");
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo");
			DA183694.SelectedIndex = gclass8_0.method_4("cbbTypeHuyKetBan");
			DB8E1CB1.Text = gclass8_0.method_1("txtUidHuyKetBan");
			txtUidKhongHuyKetBan.Text = gclass8_0.method_1("txtUidKhongHuyKetBan");
		}
		catch
		{
		}
	}

	private void EEB38ABB()
	{
		List<string> list_ = new List<string> { "Ngẫu nhiên danh sách bạn", "Hủy kết bạn với tài khoản tên ngoại", "Hủy kết bạn theo UID" };
		GClass6.D1088987(DA183694, list_);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BCA68B27_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", D9A77588.Value);
		gClass.method_6("nudSoLuongTo", F698019F.Value);
		gClass.method_6("nudDelayFrom", A4855530.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("cbbTypeHuyKetBan", DA183694.SelectedIndex);
		gClass.method_6("txtUidHuyKetBan", DB8E1CB1.Text);
		gClass.method_6("txtUidKhongHuyKetBan", txtUidKhongHuyKetBan.Text);
		string d9A = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					B92F8A25 = true;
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
				B92F8A25 = true;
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

	private void C1331CA8(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void EF3E2D10(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUidKhongHuyKetBan, label10);
	}

	private void C68F7EAF(object sender, EventArgs e)
	{
	}

	private void DA183694_SelectedIndexChanged(object sender, EventArgs e)
	{
		plDieuKienID.Enabled = DA183694.SelectedIndex == 2;
	}

	private void DB8E1CB1_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(DB8E1CB1, lblUidHuyKetBan);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDHuyKetBan));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		DB165A38 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		plDieuKienID = new System.Windows.Forms.Panel();
		DB8E1CB1 = new System.Windows.Forms.RichTextBox();
		lblUidHuyKetBan = new System.Windows.Forms.Label();
		DA183694 = new System.Windows.Forms.ComboBox();
		label12 = new System.Windows.Forms.Label();
		D2AD14A0 = new System.Windows.Forms.Label();
		E9A638B4 = new System.Windows.Forms.Label();
		txtUidKhongHuyKetBan = new System.Windows.Forms.RichTextBox();
		C62C03B7 = new System.Windows.Forms.Label();
		D9A77588 = new System.Windows.Forms.NumericUpDown();
		F698019F = new System.Windows.Forms.NumericUpDown();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		A4855530 = new System.Windows.Forms.NumericUpDown();
		E488E111 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		BCA68B27 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		DB165A38.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plDieuKienID.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D9A77588).BeginInit();
		((System.ComponentModel.ISupportInitialize)F698019F).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)A4855530).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(651, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Hủy kết bạn";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = DB165A38;
		bunifuDragControl_1.Vertical = true;
		DB165A38.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DB165A38.BackColor = System.Drawing.Color.White;
		DB165A38.Controls.Add(button1);
		DB165A38.Controls.Add(pictureBox1);
		DB165A38.Controls.Add(bunifuCustomLabel1);
		DB165A38.Cursor = System.Windows.Forms.Cursors.SizeAll;
		DB165A38.Location = new System.Drawing.Point(0, 3);
		DB165A38.Name = "pnlHeader";
		DB165A38.Size = new System.Drawing.Size(651, 31);
		DB165A38.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(620, 1);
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
		panel1.Controls.Add(plDieuKienID);
		panel1.Controls.Add(DA183694);
		panel1.Controls.Add(label12);
		panel1.Controls.Add(D2AD14A0);
		panel1.Controls.Add(E9A638B4);
		panel1.Controls.Add(txtUidKhongHuyKetBan);
		panel1.Controls.Add(C62C03B7);
		panel1.Controls.Add(D9A77588);
		panel1.Controls.Add(F698019F);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(A4855530);
		panel1.Controls.Add(E488E111);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(label10);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(BCA68B27);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(654, 425);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(C1331CA8);
		plDieuKienID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDieuKienID.Controls.Add(DB8E1CB1);
		plDieuKienID.Controls.Add(lblUidHuyKetBan);
		plDieuKienID.Location = new System.Drawing.Point(30, 170);
		plDieuKienID.Name = "plDieuKienID";
		plDieuKienID.Size = new System.Drawing.Size(295, 188);
		plDieuKienID.TabIndex = 52;
		DB8E1CB1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DB8E1CB1.Location = new System.Drawing.Point(6, 22);
		DB8E1CB1.Name = "txtUidHuyKetBan";
		DB8E1CB1.Size = new System.Drawing.Size(284, 161);
		DB8E1CB1.TabIndex = 1;
		DB8E1CB1.Text = "";
		DB8E1CB1.WordWrap = false;
		DB8E1CB1.TextChanged += new System.EventHandler(DB8E1CB1_TextChanged);
		lblUidHuyKetBan.AutoSize = true;
		lblUidHuyKetBan.Location = new System.Drawing.Point(3, 3);
		lblUidHuyKetBan.Name = "lblUidHuyKetBan";
		lblUidHuyKetBan.Size = new System.Drawing.Size(114, 16);
		lblUidHuyKetBan.TabIndex = 0;
		lblUidHuyKetBan.Text = "Danh sách Uid (0):";
		DA183694.Cursor = System.Windows.Forms.Cursors.Hand;
		DA183694.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DA183694.DropDownWidth = 220;
		DA183694.FormattingEnabled = true;
		DA183694.Location = new System.Drawing.Point(132, 140);
		DA183694.Name = "cbbTypeHuyKetBan";
		DA183694.Size = new System.Drawing.Size(193, 24);
		DA183694.TabIndex = 124;
		DA183694.SelectedIndexChanged += new System.EventHandler(DA183694_SelectedIndexChanged);
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(27, 143);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(64, 16);
		label12.TabIndex = 122;
		label12.Text = "Tùy chọn:";
		D2AD14A0.AutoSize = true;
		D2AD14A0.Location = new System.Drawing.Point(27, 80);
		D2AD14A0.Name = "label2";
		D2AD14A0.Size = new System.Drawing.Size(63, 16);
		D2AD14A0.TabIndex = 32;
		D2AD14A0.Text = "Sô\u0301 lươ\u0323ng:";
		E9A638B4.AutoSize = true;
		E9A638B4.Location = new System.Drawing.Point(284, 80);
		E9A638B4.Name = "label4";
		E9A638B4.Size = new System.Drawing.Size(28, 16);
		E9A638B4.TabIndex = 35;
		E9A638B4.Text = "ba\u0323n";
		txtUidKhongHuyKetBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUidKhongHuyKetBan.Location = new System.Drawing.Point(364, 101);
		txtUidKhongHuyKetBan.Name = "txtUidKhongHuyKetBan";
		txtUidKhongHuyKetBan.Size = new System.Drawing.Size(257, 257);
		txtUidKhongHuyKetBan.TabIndex = 117;
		txtUidKhongHuyKetBan.Text = "";
		txtUidKhongHuyKetBan.WordWrap = false;
		txtUidKhongHuyKetBan.TextChanged += new System.EventHandler(EF3E2D10);
		C62C03B7.Location = new System.Drawing.Point(192, 80);
		C62C03B7.Name = "label3";
		C62C03B7.Size = new System.Drawing.Size(29, 16);
		C62C03B7.TabIndex = 37;
		C62C03B7.Text = "đê\u0301n";
		C62C03B7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D9A77588.Location = new System.Drawing.Point(132, 78);
		D9A77588.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D9A77588.Name = "nudSoLuongFrom";
		D9A77588.Size = new System.Drawing.Size(56, 23);
		D9A77588.TabIndex = 1;
		F698019F.Location = new System.Drawing.Point(226, 78);
		F698019F.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F698019F.Name = "nudSoLuongTo";
		F698019F.Size = new System.Drawing.Size(56, 23);
		F698019F.TabIndex = 2;
		nudDelayTo.Location = new System.Drawing.Point(226, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		A4855530.Location = new System.Drawing.Point(132, 107);
		A4855530.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A4855530.Name = "nudDelayFrom";
		A4855530.Size = new System.Drawing.Size(56, 23);
		A4855530.TabIndex = 3;
		E488E111.Location = new System.Drawing.Point(192, 109);
		E488E111.Name = "label7";
		E488E111.Size = new System.Drawing.Size(29, 16);
		E488E111.TabIndex = 46;
		E488E111.Text = "đê\u0301n";
		E488E111.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(285, 109);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(361, 82);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(222, 16);
		label10.TabIndex = 44;
		label10.Text = "Danh sách UID bạn bè cần giữ lại (0):";
		label10.Click += new System.EventHandler(C68F7EAF);
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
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
		btnCancel.Location = new System.Drawing.Point(349, 378);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		BCA68B27.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BCA68B27.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		BCA68B27.Cursor = System.Windows.Forms.Cursors.Hand;
		BCA68B27.FlatAppearance.BorderSize = 0;
		BCA68B27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BCA68B27.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BCA68B27.ForeColor = System.Drawing.Color.White;
		BCA68B27.Location = new System.Drawing.Point(242, 378);
		BCA68B27.Name = "btnAdd";
		BCA68B27.Size = new System.Drawing.Size(92, 29);
		BCA68B27.TabIndex = 6;
		BCA68B27.Text = "Thêm";
		BCA68B27.UseVisualStyleBackColor = false;
		BCA68B27.Click += new System.EventHandler(BCA68B27_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(DB165A38);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(651, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(654, 425);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDHuyKetBan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDHuyKetBan_Load);
		DB165A38.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plDieuKienID.ResumeLayout(false);
		plDieuKienID.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D9A77588).EndInit();
		((System.ComponentModel.ISupportInitialize)F698019F).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)A4855530).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
