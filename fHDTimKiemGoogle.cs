using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTimKiemGoogle : Form
{
	internal GClass8 F12C51A1 = null;

	internal string D18E0913;

	internal string B9315F84;

	internal string string_0;

	internal int int_0;

	internal static bool C2359127;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl C482ACA2;

	internal Panel E31E5F0E;

	internal TextBox txtTenHanhDong;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label lblStatus;

	internal RichTextBox txtTuKhoa;

	internal NumericUpDown AF25F106;

	internal NumericUpDown A4B3D90B;

	internal NumericUpDown F29DFE92;

	internal NumericUpDown FDA46AA1;

	internal NumericUpDown nudCountTimeScrollFrom;

	internal NumericUpDown nudCountLinkClickFrom;

	internal NumericUpDown nudCountPageFrom;

	internal NumericUpDown F520DE81;

	internal Label C61FC808;

	internal Label E315420C;

	internal Label label14;

	internal Label label3;

	internal Label label13;

	internal Label label16;

	internal Label label12;

	internal Label label11;

	internal Label E936B295;

	internal Label label10;

	internal Label label9;

	public fHDTimKiemGoogle(string string_1, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		C2359127 = false;
		D18E0913 = string_1;
		string_0 = string_2;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDTimKiemGoogle").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDTimKiemGoogle', 'Ti\u0300m kiê\u0301m Google');");
		}
		string string_3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDTimKiemGoogle");
			B9315F84 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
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
		F12C51A1 = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void AE133F80()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(lblStatus);
		GClass18.smethod_0(label9);
		GClass18.smethod_0(label13);
		GClass18.smethod_0(label11);
		GClass18.smethod_0(label10);
		GClass18.smethod_0(label14);
		GClass18.smethod_0(label12);
		GClass18.smethod_0(E936B295);
		GClass18.smethod_0(E315420C);
		GClass18.smethod_0(label16);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(C61FC808);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDTimKiemGoogle_Load(object sender, EventArgs e)
	{
		try
		{
			F520DE81.Value = F12C51A1.method_4("nudCountTuKhoaFrom", 1);
			FDA46AA1.Value = F12C51A1.method_4("nudCountTuKhoaTo", 1);
			nudCountPageFrom.Value = F12C51A1.method_4("nudCountPageFrom", 3);
			F29DFE92.Value = F12C51A1.method_4("nudCountPageTo", 3);
			nudCountLinkClickFrom.Value = F12C51A1.method_4("nudCountLinkClickFrom", 3);
			A4B3D90B.Value = F12C51A1.method_4("nudCountLinkClickTo", 5);
			nudCountTimeScrollFrom.Value = F12C51A1.method_4("nudCountTimeScrollFrom", 30);
			AF25F106.Value = F12C51A1.method_4("nudCountTimeScrollTo", 30);
			txtTuKhoa.Text = F12C51A1.method_1("txtTuKhoa");
		}
		catch
		{
		}
	}

	private void A4223226(object sender, EventArgs e)
	{
		Close();
	}

	private void AB24E098(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudCountTuKhoaFrom", F520DE81.Value);
		gClass.method_6("nudCountTuKhoaTo", FDA46AA1.Value);
		gClass.method_6("nudCountPageFrom", nudCountPageFrom.Value);
		gClass.method_6("nudCountPageTo", F29DFE92.Value);
		gClass.method_6("nudCountLinkClickFrom", nudCountLinkClickFrom.Value);
		gClass.method_6("nudCountLinkClickTo", A4B3D90B.Value);
		gClass.method_6("nudCountTimeScrollFrom", nudCountTimeScrollFrom.Value);
		gClass.method_6("nudCountTimeScrollTo", AF25F106.Value);
		gClass.method_6("txtTuKhoa", txtTuKhoa.Text.Trim());
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(D18E0913, text, B9315F84, text2))
				{
					C2359127 = true;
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
				C2359127 = true;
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

	private void E31E5F0E_Paint(object sender, PaintEventArgs e)
	{
		if (E31E5F0E.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, E31E5F0E.ClientSize.Width - num, E31E5F0E.ClientSize.Height - num));
		}
	}

	private void txtTuKhoa_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtTuKhoa.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblStatus.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch Tư\u0300 kho\u0301a|Link Web ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTimKiemGoogle));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		C482ACA2 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E31E5F0E = new System.Windows.Forms.Panel();
		nudCountTimeScrollFrom = new System.Windows.Forms.NumericUpDown();
		nudCountLinkClickFrom = new System.Windows.Forms.NumericUpDown();
		nudCountPageFrom = new System.Windows.Forms.NumericUpDown();
		F520DE81 = new System.Windows.Forms.NumericUpDown();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		lblStatus = new System.Windows.Forms.Label();
		AF25F106 = new System.Windows.Forms.NumericUpDown();
		A4B3D90B = new System.Windows.Forms.NumericUpDown();
		F29DFE92 = new System.Windows.Forms.NumericUpDown();
		FDA46AA1 = new System.Windows.Forms.NumericUpDown();
		C61FC808 = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		E315420C = new System.Windows.Forms.Label();
		label14 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		label13 = new System.Windows.Forms.Label();
		label16 = new System.Windows.Forms.Label();
		label12 = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		E936B295 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		E31E5F0E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountTimeScrollFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)F520DE81).BeginInit();
		((System.ComponentModel.ISupportInitialize)AF25F106).BeginInit();
		((System.ComponentModel.ISupportInitialize)A4B3D90B).BeginInit();
		((System.ComponentModel.ISupportInitialize)F29DFE92).BeginInit();
		((System.ComponentModel.ISupportInitialize)FDA46AA1).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Ti\u0300m kiê\u0301m Google";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C482ACA2.Fixed = true;
		C482ACA2.Horizontal = true;
		C482ACA2.TargetControl = pnlHeader;
		C482ACA2.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(328, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(A4223226);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		E31E5F0E.BackColor = System.Drawing.Color.White;
		E31E5F0E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E31E5F0E.Controls.Add(nudCountTimeScrollFrom);
		E31E5F0E.Controls.Add(nudCountLinkClickFrom);
		E31E5F0E.Controls.Add(nudCountPageFrom);
		E31E5F0E.Controls.Add(F520DE81);
		E31E5F0E.Controls.Add(txtTuKhoa);
		E31E5F0E.Controls.Add(lblStatus);
		E31E5F0E.Controls.Add(AF25F106);
		E31E5F0E.Controls.Add(A4B3D90B);
		E31E5F0E.Controls.Add(F29DFE92);
		E31E5F0E.Controls.Add(FDA46AA1);
		E31E5F0E.Controls.Add(C61FC808);
		E31E5F0E.Controls.Add(txtTenHanhDong);
		E31E5F0E.Controls.Add(E315420C);
		E31E5F0E.Controls.Add(label14);
		E31E5F0E.Controls.Add(label3);
		E31E5F0E.Controls.Add(label13);
		E31E5F0E.Controls.Add(label16);
		E31E5F0E.Controls.Add(label12);
		E31E5F0E.Controls.Add(label11);
		E31E5F0E.Controls.Add(E936B295);
		E31E5F0E.Controls.Add(label10);
		E31E5F0E.Controls.Add(label9);
		E31E5F0E.Controls.Add(label2);
		E31E5F0E.Controls.Add(label1);
		E31E5F0E.Controls.Add(btnCancel);
		E31E5F0E.Controls.Add(btnAdd);
		E31E5F0E.Controls.Add(bunifuCards1);
		E31E5F0E.Cursor = System.Windows.Forms.Cursors.Arrow;
		E31E5F0E.Dock = System.Windows.Forms.DockStyle.Fill;
		E31E5F0E.Location = new System.Drawing.Point(0, 0);
		E31E5F0E.Name = "panel1";
		E31E5F0E.Size = new System.Drawing.Size(362, 413);
		E31E5F0E.TabIndex = 0;
		E31E5F0E.Paint += new System.Windows.Forms.PaintEventHandler(E31E5F0E_Paint);
		nudCountTimeScrollFrom.Location = new System.Drawing.Point(192, 330);
		nudCountTimeScrollFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountTimeScrollFrom.Name = "nudCountTimeScrollFrom";
		nudCountTimeScrollFrom.Size = new System.Drawing.Size(36, 23);
		nudCountTimeScrollFrom.TabIndex = 1;
		nudCountLinkClickFrom.Location = new System.Drawing.Point(192, 302);
		nudCountLinkClickFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountLinkClickFrom.Name = "nudCountLinkClickFrom";
		nudCountLinkClickFrom.Size = new System.Drawing.Size(36, 23);
		nudCountLinkClickFrom.TabIndex = 1;
		nudCountPageFrom.Location = new System.Drawing.Point(192, 274);
		nudCountPageFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountPageFrom.Name = "nudCountPageFrom";
		nudCountPageFrom.Size = new System.Drawing.Size(36, 23);
		nudCountPageFrom.TabIndex = 1;
		F520DE81.Location = new System.Drawing.Point(192, 246);
		F520DE81.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F520DE81.Name = "nudCountTuKhoaFrom";
		F520DE81.Size = new System.Drawing.Size(36, 23);
		F520DE81.TabIndex = 1;
		txtTuKhoa.Location = new System.Drawing.Point(30, 96);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(298, 142);
		txtTuKhoa.TabIndex = 42;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(txtTuKhoa_TextChanged);
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(27, 77);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(201, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Danh sa\u0301ch Tư\u0300 kho\u0301a|Link Web (0):";
		AF25F106.Location = new System.Drawing.Point(248, 330);
		AF25F106.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AF25F106.Name = "nudCountTimeScrollTo";
		AF25F106.Size = new System.Drawing.Size(36, 23);
		AF25F106.TabIndex = 2;
		A4B3D90B.Location = new System.Drawing.Point(248, 302);
		A4B3D90B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A4B3D90B.Name = "nudCountLinkClickTo";
		A4B3D90B.Size = new System.Drawing.Size(36, 23);
		A4B3D90B.TabIndex = 2;
		F29DFE92.Location = new System.Drawing.Point(248, 274);
		F29DFE92.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F29DFE92.Name = "nudCountPageTo";
		F29DFE92.Size = new System.Drawing.Size(36, 23);
		F29DFE92.TabIndex = 2;
		FDA46AA1.Location = new System.Drawing.Point(248, 246);
		FDA46AA1.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		FDA46AA1.Name = "nudCountTuKhoaTo";
		FDA46AA1.Size = new System.Drawing.Size(36, 23);
		FDA46AA1.TabIndex = 2;
		C61FC808.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C61FC808.Location = new System.Drawing.Point(226, 332);
		C61FC808.Name = "label4";
		C61FC808.Size = new System.Drawing.Size(26, 16);
		C61FC808.TabIndex = 37;
		C61FC808.Text = ">";
		C61FC808.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		txtTenHanhDong.Location = new System.Drawing.Point(134, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		E315420C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E315420C.Location = new System.Drawing.Point(226, 304);
		E315420C.Name = "label17";
		E315420C.Size = new System.Drawing.Size(26, 16);
		E315420C.TabIndex = 37;
		E315420C.Text = ">";
		E315420C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label14.Location = new System.Drawing.Point(226, 276);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(26, 16);
		label14.TabIndex = 37;
		label14.Text = ">";
		label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(284, 332);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(30, 16);
		label3.TabIndex = 35;
		label3.Text = "giây";
		label13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label13.Location = new System.Drawing.Point(226, 248);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(26, 16);
		label13.TabIndex = 37;
		label13.Text = ">";
		label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label16.AutoSize = true;
		label16.Location = new System.Drawing.Point(284, 304);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(26, 16);
		label16.TabIndex = 35;
		label16.Text = "link";
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(284, 276);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(37, 16);
		label12.TabIndex = 35;
		label12.Text = "trang";
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(284, 248);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(50, 16);
		label11.TabIndex = 35;
		label11.Text = "tư\u0300 khóa";
		E936B295.AutoSize = true;
		E936B295.Location = new System.Drawing.Point(28, 304);
		E936B295.Name = "label15";
		E936B295.Size = new System.Drawing.Size(164, 16);
		E936B295.TabIndex = 34;
		E936B295.Text = "Click random link trên web:";
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(27, 276);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(150, 16);
		label10.TabIndex = 34;
		label10.Text = "Sô\u0301 trang ti\u0300m kiê\u0301m tô\u0301i đa:";
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(27, 248);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(120, 16);
		label9.TabIndex = 32;
		label9.Text = "Sô\u0301 tư\u0300 kho\u0301a câ\u0300n ti\u0300m:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 332);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(146, 16);
		label2.TabIndex = 32;
		label2.Text = "Thơ\u0300i gian lươ\u0301t trên web:";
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
		btnCancel.Location = new System.Drawing.Point(189, 369);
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
		btnAdd.Location = new System.Drawing.Point(82, 369);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(AB24E098);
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
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 413);
		base.Controls.Add(E31E5F0E);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTimKiemGoogle";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDTimKiemGoogle_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		E31E5F0E.ResumeLayout(false);
		E31E5F0E.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountTimeScrollFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)F520DE81).EndInit();
		((System.ComponentModel.ISupportInitialize)AF25F106).EndInit();
		((System.ComponentModel.ISupportInitialize)A4B3D90B).EndInit();
		((System.ComponentModel.ISupportInitialize)F29DFE92).EndInit();
		((System.ComponentModel.ISupportInitialize)FDA46AA1).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
