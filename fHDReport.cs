using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDReport : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string C3815F02;

	internal string string_1;

	internal int EF94C008;

	internal static bool A6B90030;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox AFA19A25;

	internal Label label3;

	internal Label A83BE782;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button C324CA2A;

	internal BunifuCards C9A70D0F;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox BD960318;

	internal BunifuCustomLabel F5316EA7;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label6;

	internal Label DF12713F;

	internal CheckBox D8ABA61B;

	internal CheckBox ckbTinhDuc;

	internal Label label9;

	internal Panel panel2;

	internal CheckBox ckbTinGia;

	internal CheckBox ckbKhac;

	internal CheckBox ckbNoiDungCam;

	internal CheckBox ckbSpam;

	internal CheckBox FFA8771E;

	internal CheckBox FA21BD19;

	internal Label label8;

	internal RichTextBox C4003938;

	public fHDReport(string string_2, int B98F4D3F = 0, string D684BB92 = "")
	{
		InitializeComponent();
		A6B90030 = false;
		string_0 = string_2;
		string_1 = D684BB92;
		EF94C008 = B98F4D3F;
		if (Class144.B6210A2D("", "HDReport").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDReport', 'Report');");
		}
		string text = "";
		switch (B98F4D3F)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDReport");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			C3815F02 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			AFA19A25.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(D684BB92);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			C324CA2A.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			AFA19A25.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void A1099F19()
	{
		GClass18.smethod_0(F5316EA7);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(A83BE782);
		GClass18.smethod_0(DF12713F);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(label6);
		GClass18.smethod_0(D8ABA61B);
		GClass18.smethod_0(ckbTinhDuc);
		GClass18.smethod_0(C324CA2A);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDReport_Load(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 10);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 15);
			C4003938.Text = gclass8_0.method_1("txtIdAds");
			D8ABA61B.Checked = gclass8_0.method_1("typeReport").Contains("1");
			ckbTinhDuc.Checked = gclass8_0.method_1("typeReport").Contains("2");
			FFA8771E.Checked = gclass8_0.method_1("typeReport").Contains("3");
			FA21BD19.Checked = gclass8_0.method_1("typeReport").Contains("4");
			ckbNoiDungCam.Checked = gclass8_0.method_1("typeReport").Contains("5");
			ckbSpam.Checked = gclass8_0.method_1("typeReport").Contains("6");
			ckbTinGia.Checked = gclass8_0.method_1("typeReport").Contains("7");
			ckbKhac.Checked = gclass8_0.method_1("typeReport").Contains("8");
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void C324CA2A_Click(object sender, EventArgs e)
	{
		string text = AFA19A25.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtIdAds", C4003938.Text);
		List<int> list = new List<int>();
		if (D8ABA61B.Checked)
		{
			list.Add(1);
		}
		if (ckbTinhDuc.Checked)
		{
			list.Add(2);
		}
		if (FFA8771E.Checked)
		{
			list.Add(3);
		}
		if (FA21BD19.Checked)
		{
			list.Add(4);
		}
		if (ckbNoiDungCam.Checked)
		{
			list.Add(5);
		}
		if (ckbSpam.Checked)
		{
			list.Add(6);
		}
		if (ckbTinGia.Checked)
		{
			list.Add(7);
		}
		if (ckbKhac.Checked)
		{
			list.Add(8);
		}
		gClass.method_6("typeReport", string.Join("\n", list));
		string text2 = gClass.method_10();
		if (EF94C008 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, C3815F02, text2))
				{
					A6B90030 = true;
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
			if (Class144.smethod_11(string_1, text, text2))
			{
				A6B90030 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void D7A5FEBE(object sender, EventArgs e)
	{
		Close();
	}

	private void B10AFD0D(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void C4003938_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = C4003938.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			label8.Text = string.Format(GClass18.EB2AF72C("Danh sách ID ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool D8986C20)
	{
		if (D8986C20 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(D8986C20);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDReport));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		F5316EA7 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		BD960318 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		label9 = new System.Windows.Forms.Label();
		panel2 = new System.Windows.Forms.Panel();
		ckbTinGia = new System.Windows.Forms.CheckBox();
		ckbKhac = new System.Windows.Forms.CheckBox();
		ckbNoiDungCam = new System.Windows.Forms.CheckBox();
		ckbSpam = new System.Windows.Forms.CheckBox();
		FFA8771E = new System.Windows.Forms.CheckBox();
		FA21BD19 = new System.Windows.Forms.CheckBox();
		D8ABA61B = new System.Windows.Forms.CheckBox();
		ckbTinhDuc = new System.Windows.Forms.CheckBox();
		label8 = new System.Windows.Forms.Label();
		C4003938 = new System.Windows.Forms.RichTextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		DF12713F = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		AFA19A25 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		A83BE782 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		C324CA2A = new System.Windows.Forms.Button();
		C9A70D0F = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BD960318).BeginInit();
		panel1.SuspendLayout();
		panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		C9A70D0F.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = F5316EA7;
		bunifuDragControl_0.Vertical = true;
		F5316EA7.BackColor = System.Drawing.Color.Transparent;
		F5316EA7.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F5316EA7.Dock = System.Windows.Forms.DockStyle.Fill;
		F5316EA7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F5316EA7.ForeColor = System.Drawing.Color.Black;
		F5316EA7.Location = new System.Drawing.Point(0, 0);
		F5316EA7.Name = "bunifuCustomLabel1";
		F5316EA7.Size = new System.Drawing.Size(672, 31);
		F5316EA7.TabIndex = 12;
		F5316EA7.Text = "Cấu hình Report";
		F5316EA7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(BD960318);
		pnlHeader.Controls.Add(F5316EA7);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(672, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(641, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		BD960318.Cursor = System.Windows.Forms.Cursors.Default;
		BD960318.Image = B912121A.D7043492;
		BD960318.Location = new System.Drawing.Point(3, 2);
		BD960318.Name = "pictureBox1";
		BD960318.Size = new System.Drawing.Size(34, 27);
		BD960318.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		BD960318.TabIndex = 76;
		BD960318.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(label9);
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(C4003938);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(DF12713F);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(AFA19A25);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(A83BE782);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(C324CA2A);
		panel1.Controls.Add(C9A70D0F);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(675, 454);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(B10AFD0D);
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(347, 144);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(64, 16);
		label9.TabIndex = 51;
		label9.Text = "Tùy chọn:";
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(ckbTinGia);
		panel2.Controls.Add(ckbKhac);
		panel2.Controls.Add(ckbNoiDungCam);
		panel2.Controls.Add(ckbSpam);
		panel2.Controls.Add(FFA8771E);
		panel2.Controls.Add(FA21BD19);
		panel2.Controls.Add(D8ABA61B);
		panel2.Controls.Add(ckbTinhDuc);
		panel2.Location = new System.Drawing.Point(364, 169);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(246, 213);
		panel2.TabIndex = 50;
		ckbTinGia.AutoSize = true;
		ckbTinGia.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTinGia.Location = new System.Drawing.Point(3, 159);
		ckbTinGia.Name = "ckbTinGia";
		ckbTinGia.Size = new System.Drawing.Size(65, 20);
		ckbTinGia.TabIndex = 52;
		ckbTinGia.Text = "Tin giả";
		ckbTinGia.UseVisualStyleBackColor = true;
		ckbKhac.AutoSize = true;
		ckbKhac.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhac.Location = new System.Drawing.Point(3, 185);
		ckbKhac.Name = "ckbKhac";
		ckbKhac.Size = new System.Drawing.Size(53, 20);
		ckbKhac.TabIndex = 53;
		ckbKhac.Text = "Khác";
		ckbKhac.UseVisualStyleBackColor = true;
		ckbNoiDungCam.AutoSize = true;
		ckbNoiDungCam.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbNoiDungCam.Location = new System.Drawing.Point(3, 107);
		ckbNoiDungCam.Name = "ckbNoiDungCam";
		ckbNoiDungCam.Size = new System.Drawing.Size(118, 20);
		ckbNoiDungCam.TabIndex = 50;
		ckbNoiDungCam.Text = "Nội dung bị cấm";
		ckbNoiDungCam.UseVisualStyleBackColor = true;
		ckbSpam.AutoSize = true;
		ckbSpam.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSpam.Location = new System.Drawing.Point(3, 133);
		ckbSpam.Name = "ckbSpam";
		ckbSpam.Size = new System.Drawing.Size(59, 20);
		ckbSpam.TabIndex = 51;
		ckbSpam.Text = "Spam";
		ckbSpam.UseVisualStyleBackColor = true;
		FFA8771E.AutoSize = true;
		FFA8771E.Cursor = System.Windows.Forms.Cursors.Hand;
		FFA8771E.Location = new System.Drawing.Point(3, 55);
		FFA8771E.Name = "ckbXucPham";
		FFA8771E.Size = new System.Drawing.Size(83, 20);
		FFA8771E.TabIndex = 48;
		FFA8771E.Text = "Xúc phạm";
		FFA8771E.UseVisualStyleBackColor = true;
		FA21BD19.AutoSize = true;
		FA21BD19.Cursor = System.Windows.Forms.Cursors.Hand;
		FA21BD19.Location = new System.Drawing.Point(3, 81);
		FA21BD19.Name = "ckbBaoLuc";
		FA21BD19.Size = new System.Drawing.Size(68, 20);
		FA21BD19.TabIndex = 49;
		FA21BD19.Text = "Bạo lực";
		FA21BD19.UseVisualStyleBackColor = true;
		D8ABA61B.AutoSize = true;
		D8ABA61B.Cursor = System.Windows.Forms.Cursors.Hand;
		D8ABA61B.Location = new System.Drawing.Point(3, 3);
		D8ABA61B.Name = "ckbLuaDao";
		D8ABA61B.Size = new System.Drawing.Size(189, 20);
		D8ABA61B.TabIndex = 47;
		D8ABA61B.Text = "Gây hiểu nhầm hoặc lừa đảo";
		D8ABA61B.UseVisualStyleBackColor = true;
		ckbTinhDuc.AutoSize = true;
		ckbTinhDuc.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTinhDuc.Location = new System.Drawing.Point(3, 29);
		ckbTinhDuc.Name = "ckbTinhDuc";
		ckbTinhDuc.Size = new System.Drawing.Size(208, 20);
		ckbTinhDuc.TabIndex = 47;
		ckbTinhDuc.Text = "Thiếu đứng đắn về mặt tình dục";
		ckbTinhDuc.UseVisualStyleBackColor = true;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(27, 150);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(108, 16);
		label8.TabIndex = 49;
		label8.Text = "Danh sách ID (0):";
		C4003938.Location = new System.Drawing.Point(30, 169);
		C4003938.Name = "txtIdAds";
		C4003938.Size = new System.Drawing.Size(276, 213);
		C4003938.TabIndex = 48;
		C4003938.Text = "";
		C4003938.TextChanged += new System.EventHandler(C4003938_TextChanged);
		nudDelayTo.Location = new System.Drawing.Point(229, 112);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 112);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Location = new System.Drawing.Point(194, 114);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(287, 114);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
		DF12713F.AutoSize = true;
		DF12713F.Location = new System.Drawing.Point(27, 114);
		DF12713F.Name = "label5";
		DF12713F.Size = new System.Drawing.Size(89, 16);
		DF12713F.TabIndex = 44;
		DF12713F.Text = "Thơ\u0300i gian chơ\u0300:";
		nudSoLuongTo.Location = new System.Drawing.Point(229, 81);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 81);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		AFA19A25.Location = new System.Drawing.Point(132, 49);
		AFA19A25.Name = "txtTenHanhDong";
		AFA19A25.Size = new System.Drawing.Size(194, 23);
		AFA19A25.TabIndex = 0;
		label3.Location = new System.Drawing.Point(194, 83);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = "đê\u0301n";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A83BE782.AutoSize = true;
		A83BE782.Location = new System.Drawing.Point(287, 83);
		A83BE782.Name = "label4";
		A83BE782.Size = new System.Drawing.Size(28, 16);
		A83BE782.TabIndex = 35;
		A83BE782.Text = "ba\u0323n";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 83);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng:";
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
		btnCancel.Location = new System.Drawing.Point(343, 416);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(D7A5FEBE);
		C324CA2A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C324CA2A.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C324CA2A.Cursor = System.Windows.Forms.Cursors.Hand;
		C324CA2A.FlatAppearance.BorderSize = 0;
		C324CA2A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C324CA2A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C324CA2A.ForeColor = System.Drawing.Color.White;
		C324CA2A.Location = new System.Drawing.Point(236, 416);
		C324CA2A.Name = "btnAdd";
		C324CA2A.Size = new System.Drawing.Size(92, 29);
		C324CA2A.TabIndex = 6;
		C324CA2A.Text = "Thêm";
		C324CA2A.UseVisualStyleBackColor = false;
		C324CA2A.Click += new System.EventHandler(C324CA2A_Click);
		C9A70D0F.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C9A70D0F.BackColor = System.Drawing.Color.White;
		C9A70D0F.BorderRadius = 0;
		C9A70D0F.BottomSahddow = true;
		C9A70D0F.color = System.Drawing.Color.DarkViolet;
		C9A70D0F.Controls.Add(pnlHeader);
		C9A70D0F.LeftSahddow = false;
		C9A70D0F.Location = new System.Drawing.Point(1, 0);
		C9A70D0F.Name = "bunifuCards1";
		C9A70D0F.RightSahddow = true;
		C9A70D0F.ShadowDepth = 20;
		C9A70D0F.Size = new System.Drawing.Size(672, 37);
		C9A70D0F.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(675, 454);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDReport";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDReport_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)BD960318).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		C9A70D0F.ResumeLayout(false);
		ResumeLayout(false);
	}
}
