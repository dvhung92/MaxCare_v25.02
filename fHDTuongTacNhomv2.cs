using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTuongTacNhomv2 : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal ucTuongTacBaiVietv2 ucTuongTacBaiVietv2_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal Button btnCancel;

	internal Button FF88FD89;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label C38A3427;

	internal Label FA30021D;

	internal Label label1;

	internal Panel plTuongTacBaiViet;

	internal Panel panel2;

	internal TabControl tabOptionsPost;

	internal TabPage tabPage1;

	internal Label F6BCCD0A;

	internal Label label3;

	internal NumericUpDown D83B7B0A;

	internal NumericUpDown FE199A81;

	internal TabPage A0892917;

	internal Label label8;

	internal Label E013E027;

	internal NumericUpDown EBB11C0B;

	internal NumericUpDown BDA54A13;

	internal ComboBox cbbOptionsPost;

	internal Label label4;

	public fHDTuongTacNhomv2(string string_3, int int_1 = 0, string string_4 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = string_4;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Bài viết Nhóm (www)";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_4);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			FF88FD89.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void F6B275A7(object sender, EventArgs e)
	{
		method_0();
		try
		{
			cbbOptionsPost.SelectedIndex = gclass8_0.method_4("cbbOptionsPost");
			D83B7B0A.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			FE199A81.Value = gclass8_0.method_4("nudSoLuongTo", 2);
			EBB11C0B.Value = gclass8_0.method_4("nudThoiGianFrom", 30);
			BDA54A13.Value = gclass8_0.method_4("nudThoiGianTo", 30);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			ucTuongTacBaiVietv2_0 = new ucTuongTacBaiVietv2(gclass8_0);
			plTuongTacBaiViet.Controls.Add(ucTuongTacBaiVietv2_0);
		}
		catch
		{
		}
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Giơ\u0301i ha\u0323n sô\u0301 ba\u0300i viê\u0301t tương ta\u0301c", "Giơ\u0301i ha\u0323n thơ\u0300i gian tương ta\u0301c" };
		GClass6.D1088987(cbbOptionsPost, list_);
	}

	private void E1158A8E(object sender, EventArgs e)
	{
		Close();
	}

	private void FF88FD89_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = ucTuongTacBaiVietv2_0.method_1();
		gClass.method_6("cbbOptionsPost", cbbOptionsPost.SelectedIndex);
		gClass.method_6("nudSoLuongFrom", D83B7B0A.Value);
		gClass.method_6("nudSoLuongTo", FE199A81.Value);
		gClass.method_6("nudThoiGianFrom", EBB11C0B.Value);
		gClass.method_6("nudThoiGianTo", BDA54A13.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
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

	private void C7997128(object sender, EventArgs e)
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

	private void AB2035AA(object sender, EventArgs e)
	{
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void CFBAFAB8(object sender, EventArgs e)
	{
		tabOptionsPost.SelectedIndex = cbbOptionsPost.SelectedIndex;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTuongTacNhomv2));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		panel2 = new System.Windows.Forms.Panel();
		tabOptionsPost = new System.Windows.Forms.TabControl();
		tabPage1 = new System.Windows.Forms.TabPage();
		F6BCCD0A = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		D83B7B0A = new System.Windows.Forms.NumericUpDown();
		FE199A81 = new System.Windows.Forms.NumericUpDown();
		A0892917 = new System.Windows.Forms.TabPage();
		label8 = new System.Windows.Forms.Label();
		E013E027 = new System.Windows.Forms.Label();
		EBB11C0B = new System.Windows.Forms.NumericUpDown();
		BDA54A13 = new System.Windows.Forms.NumericUpDown();
		cbbOptionsPost = new System.Windows.Forms.ComboBox();
		label4 = new System.Windows.Forms.Label();
		plTuongTacBaiViet = new System.Windows.Forms.Panel();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		C38A3427 = new System.Windows.Forms.Label();
		FA30021D = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		FF88FD89 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		panel2.SuspendLayout();
		tabOptionsPost.SuspendLayout();
		tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D83B7B0A).BeginInit();
		((System.ComponentModel.ISupportInitialize)FE199A81).BeginInit();
		A0892917.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)EBB11C0B).BeginInit();
		((System.ComponentModel.ISupportInitialize)BDA54A13).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(713, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Bài viết Nhóm (www)";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(713, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(682, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(E1158A8E);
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
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(cbbOptionsPost);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(plTuongTacBaiViet);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(C38A3427);
		panel1.Controls.Add(FA30021D);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(FF88FD89);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(716, 465);
		panel1.TabIndex = 0;
		panel1.Click += new System.EventHandler(AB2035AA);
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		panel2.Controls.Add(tabOptionsPost);
		panel2.Location = new System.Drawing.Point(26, 109);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(266, 23);
		panel2.TabIndex = 207;
		tabOptionsPost.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		tabOptionsPost.Controls.Add(tabPage1);
		tabOptionsPost.Controls.Add(A0892917);
		tabOptionsPost.Location = new System.Drawing.Point(-5, -5);
		tabOptionsPost.Name = "tabOptionsPost";
		tabOptionsPost.SelectedIndex = 0;
		tabOptionsPost.Size = new System.Drawing.Size(276, 54);
		tabOptionsPost.TabIndex = 198;
		tabPage1.Controls.Add(F6BCCD0A);
		tabPage1.Controls.Add(label3);
		tabPage1.Controls.Add(D83B7B0A);
		tabPage1.Controls.Add(FE199A81);
		tabPage1.Location = new System.Drawing.Point(4, 4);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new System.Windows.Forms.Padding(3);
		tabPage1.Size = new System.Drawing.Size(268, 25);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		F6BCCD0A.AutoSize = true;
		F6BCCD0A.Location = new System.Drawing.Point(0, 3);
		F6BCCD0A.Name = "label2";
		F6BCCD0A.Size = new System.Drawing.Size(84, 16);
		F6BCCD0A.TabIndex = 32;
		F6BCCD0A.Text = "Sô\u0301 lươ\u0323ng ba\u0300i:";
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(174, 3);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 1;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D83B7B0A.Location = new System.Drawing.Point(112, 1);
		D83B7B0A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D83B7B0A.Name = "nudSoLuongFrom";
		D83B7B0A.Size = new System.Drawing.Size(56, 23);
		D83B7B0A.TabIndex = 0;
		FE199A81.Location = new System.Drawing.Point(209, 1);
		FE199A81.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		FE199A81.Name = "nudSoLuongTo";
		FE199A81.Size = new System.Drawing.Size(56, 23);
		FE199A81.TabIndex = 2;
		A0892917.Controls.Add(label8);
		A0892917.Controls.Add(E013E027);
		A0892917.Controls.Add(EBB11C0B);
		A0892917.Controls.Add(BDA54A13);
		A0892917.Location = new System.Drawing.Point(4, 4);
		A0892917.Name = "tabPage2";
		A0892917.Padding = new System.Windows.Forms.Padding(3);
		A0892917.Size = new System.Drawing.Size(268, 28);
		A0892917.TabIndex = 1;
		A0892917.Text = "tabPage2";
		A0892917.UseVisualStyleBackColor = true;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(0, 3);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(85, 16);
		label8.TabIndex = 40;
		label8.Text = "Thơ\u0300i gian (s):";
		E013E027.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E013E027.Location = new System.Drawing.Point(174, 3);
		E013E027.Name = "label9";
		E013E027.Size = new System.Drawing.Size(29, 16);
		E013E027.TabIndex = 41;
		E013E027.Text = ">";
		E013E027.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EBB11C0B.Location = new System.Drawing.Point(112, 1);
		EBB11C0B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EBB11C0B.Name = "nudThoiGianFrom";
		EBB11C0B.Size = new System.Drawing.Size(56, 23);
		EBB11C0B.TabIndex = 38;
		BDA54A13.Location = new System.Drawing.Point(209, 1);
		BDA54A13.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BDA54A13.Name = "nudThoiGianTo";
		BDA54A13.Size = new System.Drawing.Size(56, 23);
		BDA54A13.TabIndex = 39;
		cbbOptionsPost.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbOptionsPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbOptionsPost.DropDownWidth = 200;
		cbbOptionsPost.FormattingEnabled = true;
		cbbOptionsPost.Location = new System.Drawing.Point(137, 79);
		cbbOptionsPost.Name = "cbbOptionsPost";
		cbbOptionsPost.Size = new System.Drawing.Size(153, 24);
		cbbOptionsPost.TabIndex = 205;
		cbbOptionsPost.SelectedIndexChanged += new System.EventHandler(CFBAFAB8);
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(25, 82);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(64, 16);
		label4.TabIndex = 206;
		label4.Text = "Tu\u0300y cho\u0323n:";
		plTuongTacBaiViet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTacBaiViet.Location = new System.Drawing.Point(28, 138);
		plTuongTacBaiViet.Name = "plTuongTacBaiViet";
		plTuongTacBaiViet.Size = new System.Drawing.Size(657, 266);
		plTuongTacBaiViet.TabIndex = 204;
		nudDelayTo.Location = new System.Drawing.Point(234, 138);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 198;
		nudDelayFrom.Location = new System.Drawing.Point(137, 138);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 197;
		txtTenHanhDong.Location = new System.Drawing.Point(137, 50);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 194;
		C38A3427.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C38A3427.Location = new System.Drawing.Point(199, 140);
		C38A3427.Name = "label7";
		C38A3427.Size = new System.Drawing.Size(29, 16);
		C38A3427.TabIndex = 203;
		C38A3427.Text = ">";
		C38A3427.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FA30021D.AutoSize = true;
		FA30021D.Location = new System.Drawing.Point(25, 140);
		FA30021D.Name = "label5";
		FA30021D.Size = new System.Drawing.Size(87, 16);
		FA30021D.TabIndex = 201;
		FA30021D.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(25, 53);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 199;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(364, 423);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(C7997128);
		FF88FD89.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		FF88FD89.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		FF88FD89.Cursor = System.Windows.Forms.Cursors.Hand;
		FF88FD89.FlatAppearance.BorderSize = 0;
		FF88FD89.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FF88FD89.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FF88FD89.ForeColor = System.Drawing.Color.White;
		FF88FD89.Location = new System.Drawing.Point(257, 423);
		FF88FD89.Name = "btnAdd";
		FF88FD89.Size = new System.Drawing.Size(92, 29);
		FF88FD89.TabIndex = 9;
		FF88FD89.Text = "Thêm";
		FF88FD89.UseVisualStyleBackColor = false;
		FF88FD89.Click += new System.EventHandler(FF88FD89_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(713, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(716, 465);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTuongTacNhomv2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F6B275A7);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		panel2.ResumeLayout(false);
		tabOptionsPost.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D83B7B0A).EndInit();
		((System.ComponentModel.ISupportInitialize)FE199A81).EndInit();
		A0892917.ResumeLayout(false);
		A0892917.PerformLayout();
		((System.ComponentModel.ISupportInitialize)EBB11C0B).EndInit();
		((System.ComponentModel.ISupportInitialize)BDA54A13).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
