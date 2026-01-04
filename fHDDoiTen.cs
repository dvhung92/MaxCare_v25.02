using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDoiTen : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int E51B07AA;

	internal static bool bool_0;

	internal List<string> FF83391B = new List<string>();

	internal List<string> AAB79D13 = new List<string>();

	internal List<string> AF30A92C = new List<string>();

	internal List<string> list_0 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl CA84FB10;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label CE25138D;

	internal Button F721280A;

	internal Button btnAdd;

	internal BunifuCards E6852697;

	internal Panel pnlHeader;

	internal Button BE396D15;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel plTenTuDat1;

	internal Button B31A58AA;

	internal Button button7;

	internal Button button6;

	internal RadioButton C52BDC97;

	internal RadioButton B39E0B22;

	internal Panel plTenNgauNhien;

	internal RadioButton rdTenRandomNgoai;

	internal RadioButton CC14B681;

	internal Panel plTenTuDat;

	internal RadioButton rdTenTuDat2;

	internal RadioButton rdTenTuDat1;

	internal Panel EB884EB2;

	internal Button button2;

	internal CheckBox CC18B0BA;

	public fHDDoiTen(string string_3, int DEBE5084 = 0, string string_4 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = string_4;
		E51B07AA = DEBE5084;
		string text = base.Name.Substring(1);
		string text2 = "Đổi tên";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (DEBE5084)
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
			DataTable dataTable = Class144.D0BE6D3D(string_4);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void CD1B64A9(object sender, EventArgs e)
	{
		try
		{
			if (gclass8_0.method_4("typeDatTen") == 0)
			{
				B39E0B22.Checked = true;
			}
			else
			{
				C52BDC97.Checked = true;
			}
			if (gclass8_0.method_4("typeTenRandom") == 0)
			{
				CC14B681.Checked = true;
			}
			else
			{
				rdTenRandomNgoai.Checked = true;
			}
			if (gclass8_0.method_4("typeTenTuDat") == 0)
			{
				rdTenTuDat1.Checked = true;
			}
			else
			{
				rdTenTuDat2.Checked = true;
			}
			FF83391B = gclass8_0.method_3("lstHo");
			AAB79D13 = gclass8_0.method_3("lstTenDem");
			AF30A92C = gclass8_0.method_3("lstTen");
			list_0 = gclass8_0.method_3("lstHoTen");
			CC18B0BA.Checked = gclass8_0.method_5("ckbTuDongXoaNoiDung");
			B39E0B22_CheckedChanged(null, null);
			C52BDC97_CheckedChanged(null, null);
			B3B37D17(null, null);
			rdTenTuDat2_CheckedChanged(null, null);
		}
		catch
		{
		}
	}

	private void AC13231A(object sender, EventArgs e)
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
		GClass8 gClass = new GClass8();
		int num = 0;
		if (C52BDC97.Checked)
		{
			num = 1;
		}
		gClass.method_6("typeDatTen", num);
		int num2 = 0;
		if (rdTenRandomNgoai.Checked)
		{
			num2 = 1;
		}
		gClass.method_6("typeTenRandom", num2);
		int num3 = 0;
		if (rdTenTuDat2.Checked)
		{
			num3 = 1;
		}
		gClass.method_6("typeTenTuDat", num3);
		gClass.method_7("lstHo", FF83391B);
		gClass.method_7("lstTenDem", AAB79D13);
		gClass.method_7("lstTen", AF30A92C);
		gClass.method_7("lstHoTen", list_0);
		gClass.method_6("ckbTuDongXoaNoiDung", CC18B0BA.Checked);
		string d9A = gClass.method_10();
		if (E51B07AA == 0)
		{
			if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?")) == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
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
			if (Class144.smethod_11(string_2, text, d9A))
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

	private void F721280A_Click(object sender, EventArgs e)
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

	private void C52BDC97_CheckedChanged(object sender, EventArgs e)
	{
		plTenTuDat.Enabled = C52BDC97.Checked;
	}

	private void B39E0B22_CheckedChanged(object sender, EventArgs e)
	{
		plTenNgauNhien.Enabled = B39E0B22.Checked;
	}

	private void button6_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(FF83391B, "Nhâ\u0323p danh sa\u0301ch Họ", "Danh sa\u0301ch Họ", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		FF83391B = fNhapDuLieu4.list_0;
	}

	private void button7_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(AAB79D13, "Nhâ\u0323p danh sa\u0301ch Tên đệm", "Danh sa\u0301ch Tên đệm", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		AAB79D13 = fNhapDuLieu4.list_0;
	}

	private void B31A58AA_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(AF30A92C, "Nhâ\u0323p danh sa\u0301ch Tên", "Danh sa\u0301ch Tên", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		AF30A92C = fNhapDuLieu4.list_0;
	}

	private void B3B37D17(object sender, EventArgs e)
	{
		plTenTuDat1.Enabled = rdTenTuDat1.Checked;
	}

	private void rdTenTuDat2_CheckedChanged(object sender, EventArgs e)
	{
		EB884EB2.Enabled = rdTenTuDat2.Checked;
	}

	private void button2_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_0, "Nhập danh sách họ tên", "Danh sách họ tên", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_0 = fNhapDuLieu4.list_0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDoiTen));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		CA84FB10 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		BE396D15 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		C52BDC97 = new System.Windows.Forms.RadioButton();
		B39E0B22 = new System.Windows.Forms.RadioButton();
		plTenTuDat = new System.Windows.Forms.Panel();
		EB884EB2 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		plTenTuDat1 = new System.Windows.Forms.Panel();
		B31A58AA = new System.Windows.Forms.Button();
		button7 = new System.Windows.Forms.Button();
		button6 = new System.Windows.Forms.Button();
		rdTenTuDat2 = new System.Windows.Forms.RadioButton();
		rdTenTuDat1 = new System.Windows.Forms.RadioButton();
		plTenNgauNhien = new System.Windows.Forms.Panel();
		rdTenRandomNgoai = new System.Windows.Forms.RadioButton();
		CC14B681 = new System.Windows.Forms.RadioButton();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		CE25138D = new System.Windows.Forms.Label();
		F721280A = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		E6852697 = new Bunifu.Framework.UI.BunifuCards();
		CC18B0BA = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plTenTuDat.SuspendLayout();
		EB884EB2.SuspendLayout();
		plTenTuDat1.SuspendLayout();
		plTenNgauNhien.SuspendLayout();
		E6852697.SuspendLayout();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(341, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Đổi tên";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CA84FB10.Fixed = true;
		CA84FB10.Horizontal = true;
		CA84FB10.TargetControl = pnlHeader;
		CA84FB10.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(BE396D15);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(341, 31);
		pnlHeader.TabIndex = 9;
		BE396D15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		BE396D15.Cursor = System.Windows.Forms.Cursors.Hand;
		BE396D15.FlatAppearance.BorderSize = 0;
		BE396D15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BE396D15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		BE396D15.ForeColor = System.Drawing.Color.White;
		BE396D15.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		BE396D15.Location = new System.Drawing.Point(310, 1);
		BE396D15.Name = "button1";
		BE396D15.Size = new System.Drawing.Size(30, 30);
		BE396D15.TabIndex = 77;
		BE396D15.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		BE396D15.UseVisualStyleBackColor = true;
		BE396D15.Click += new System.EventHandler(AC13231A);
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
		panel1.Controls.Add(C52BDC97);
		panel1.Controls.Add(B39E0B22);
		panel1.Controls.Add(plTenTuDat);
		panel1.Controls.Add(plTenNgauNhien);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(CE25138D);
		panel1.Controls.Add(F721280A);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(E6852697);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(344, 317);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		C52BDC97.AutoSize = true;
		C52BDC97.Checked = true;
		C52BDC97.Cursor = System.Windows.Forms.Cursors.Hand;
		C52BDC97.Location = new System.Drawing.Point(29, 131);
		C52BDC97.Name = "rdTenTuDat";
		C52BDC97.Size = new System.Drawing.Size(155, 20);
		C52BDC97.TabIndex = 138;
		C52BDC97.TabStop = true;
		C52BDC97.Text = "Tên do người dùng đặt";
		C52BDC97.UseVisualStyleBackColor = true;
		C52BDC97.CheckedChanged += new System.EventHandler(C52BDC97_CheckedChanged);
		B39E0B22.AutoSize = true;
		B39E0B22.Cursor = System.Windows.Forms.Cursors.Hand;
		B39E0B22.Location = new System.Drawing.Point(29, 78);
		B39E0B22.Name = "rdTenRandom";
		B39E0B22.Size = new System.Drawing.Size(114, 20);
		B39E0B22.TabIndex = 137;
		B39E0B22.Text = "Tên ngẫu nhiên";
		B39E0B22.UseVisualStyleBackColor = true;
		B39E0B22.CheckedChanged += new System.EventHandler(B39E0B22_CheckedChanged);
		plTenTuDat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTenTuDat.Controls.Add(EB884EB2);
		plTenTuDat.Controls.Add(plTenTuDat1);
		plTenTuDat.Controls.Add(rdTenTuDat2);
		plTenTuDat.Controls.Add(rdTenTuDat1);
		plTenTuDat.Location = new System.Drawing.Point(44, 153);
		plTenTuDat.Name = "plTenTuDat";
		plTenTuDat.Size = new System.Drawing.Size(266, 101);
		plTenTuDat.TabIndex = 139;
		EB884EB2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		EB884EB2.Controls.Add(CC18B0BA);
		EB884EB2.Controls.Add(button2);
		EB884EB2.Location = new System.Drawing.Point(21, 38);
		EB884EB2.Name = "plTenTuDat2";
		EB884EB2.Size = new System.Drawing.Size(240, 56);
		EB884EB2.TabIndex = 136;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Location = new System.Drawing.Point(0, 0);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(238, 27);
		button2.TabIndex = 124;
		button2.Text = "Nhập danh sách họ tên";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		plTenTuDat1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTenTuDat1.Controls.Add(B31A58AA);
		plTenTuDat1.Controls.Add(button7);
		plTenTuDat1.Controls.Add(button6);
		plTenTuDat1.Location = new System.Drawing.Point(21, 3);
		plTenTuDat1.Name = "plTenTuDat1";
		plTenTuDat1.Size = new System.Drawing.Size(240, 29);
		plTenTuDat1.TabIndex = 136;
		B31A58AA.Cursor = System.Windows.Forms.Cursors.Hand;
		B31A58AA.Location = new System.Drawing.Point(171, 0);
		B31A58AA.Name = "button8";
		B31A58AA.Size = new System.Drawing.Size(67, 27);
		B31A58AA.TabIndex = 124;
		B31A58AA.Text = "Nhập tên";
		B31A58AA.UseVisualStyleBackColor = true;
		B31A58AA.Click += new System.EventHandler(B31A58AA_Click);
		button7.Cursor = System.Windows.Forms.Cursors.Hand;
		button7.Location = new System.Drawing.Point(69, 0);
		button7.Name = "button7";
		button7.Size = new System.Drawing.Size(96, 27);
		button7.TabIndex = 124;
		button7.Text = "Nhập tên đệm";
		button7.UseVisualStyleBackColor = true;
		button7.Click += new System.EventHandler(button7_Click);
		button6.Cursor = System.Windows.Forms.Cursors.Hand;
		button6.Location = new System.Drawing.Point(0, 0);
		button6.Name = "button6";
		button6.Size = new System.Drawing.Size(63, 27);
		button6.TabIndex = 124;
		button6.Text = "Nhập họ";
		button6.UseVisualStyleBackColor = true;
		button6.Click += new System.EventHandler(button6_Click);
		rdTenTuDat2.AutoSize = true;
		rdTenTuDat2.Cursor = System.Windows.Forms.Cursors.Hand;
		rdTenTuDat2.Location = new System.Drawing.Point(3, 46);
		rdTenTuDat2.Name = "rdTenTuDat2";
		rdTenTuDat2.Size = new System.Drawing.Size(14, 13);
		rdTenTuDat2.TabIndex = 134;
		rdTenTuDat2.UseVisualStyleBackColor = true;
		rdTenTuDat2.CheckedChanged += new System.EventHandler(rdTenTuDat2_CheckedChanged);
		rdTenTuDat1.AutoSize = true;
		rdTenTuDat1.Checked = true;
		rdTenTuDat1.Cursor = System.Windows.Forms.Cursors.Hand;
		rdTenTuDat1.Location = new System.Drawing.Point(3, 11);
		rdTenTuDat1.Name = "rdTenTuDat1";
		rdTenTuDat1.Size = new System.Drawing.Size(14, 13);
		rdTenTuDat1.TabIndex = 134;
		rdTenTuDat1.TabStop = true;
		rdTenTuDat1.UseVisualStyleBackColor = true;
		rdTenTuDat1.CheckedChanged += new System.EventHandler(B3B37D17);
		plTenNgauNhien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTenNgauNhien.Controls.Add(rdTenRandomNgoai);
		plTenNgauNhien.Controls.Add(CC14B681);
		plTenNgauNhien.Location = new System.Drawing.Point(44, 100);
		plTenNgauNhien.Name = "plTenNgauNhien";
		plTenNgauNhien.Size = new System.Drawing.Size(266, 25);
		plTenNgauNhien.TabIndex = 139;
		rdTenRandomNgoai.AutoSize = true;
		rdTenRandomNgoai.Cursor = System.Windows.Forms.Cursors.Hand;
		rdTenRandomNgoai.Location = new System.Drawing.Point(80, 1);
		rdTenRandomNgoai.Name = "rdTenRandomNgoai";
		rdTenRandomNgoai.Size = new System.Drawing.Size(82, 20);
		rdTenRandomNgoai.TabIndex = 134;
		rdTenRandomNgoai.Text = "Tên ngoại";
		rdTenRandomNgoai.UseVisualStyleBackColor = true;
		CC14B681.AutoSize = true;
		CC14B681.Checked = true;
		CC14B681.Cursor = System.Windows.Forms.Cursors.Hand;
		CC14B681.Location = new System.Drawing.Point(2, 1);
		CC14B681.Name = "rdTenRandomViet";
		CC14B681.Size = new System.Drawing.Size(71, 20);
		CC14B681.TabIndex = 134;
		CC14B681.TabStop = true;
		CC14B681.Text = "Tên việt";
		CC14B681.UseVisualStyleBackColor = true;
		txtTenHanhDong.Location = new System.Drawing.Point(125, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(185, 23);
		txtTenHanhDong.TabIndex = 0;
		CE25138D.AutoSize = true;
		CE25138D.Location = new System.Drawing.Point(26, 52);
		CE25138D.Name = "label1";
		CE25138D.Size = new System.Drawing.Size(98, 16);
		CE25138D.TabIndex = 31;
		CE25138D.Text = "Tên ha\u0300nh đô\u0323ng:";
		F721280A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F721280A.BackColor = System.Drawing.Color.Maroon;
		F721280A.Cursor = System.Windows.Forms.Cursors.Hand;
		F721280A.FlatAppearance.BorderSize = 0;
		F721280A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F721280A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F721280A.ForeColor = System.Drawing.Color.White;
		F721280A.Location = new System.Drawing.Point(179, 272);
		F721280A.Name = "btnCancel";
		F721280A.Size = new System.Drawing.Size(92, 29);
		F721280A.TabIndex = 7;
		F721280A.Text = "Đóng";
		F721280A.UseVisualStyleBackColor = false;
		F721280A.Click += new System.EventHandler(F721280A_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(72, 272);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		E6852697.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E6852697.BackColor = System.Drawing.Color.White;
		E6852697.BorderRadius = 0;
		E6852697.BottomSahddow = true;
		E6852697.color = System.Drawing.Color.DarkViolet;
		E6852697.Controls.Add(pnlHeader);
		E6852697.LeftSahddow = false;
		E6852697.Location = new System.Drawing.Point(1, 0);
		E6852697.Name = "bunifuCards1";
		E6852697.RightSahddow = true;
		E6852697.ShadowDepth = 20;
		E6852697.Size = new System.Drawing.Size(341, 37);
		E6852697.TabIndex = 28;
		CC18B0BA.AutoSize = true;
		CC18B0BA.Cursor = System.Windows.Forms.Cursors.Hand;
		CC18B0BA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		CC18B0BA.Location = new System.Drawing.Point(2, 30);
		CC18B0BA.Name = "ckbTuDongXoaNoiDung";
		CC18B0BA.Size = new System.Drawing.Size(138, 20);
		CC18B0BA.TabIndex = 133;
		CC18B0BA.Text = "Xo\u0301a tên đa\u0303 sư\u0309 du\u0323ng";
		CC18B0BA.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(344, 317);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDoiTen";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(CD1B64A9);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plTenTuDat.ResumeLayout(false);
		plTenTuDat.PerformLayout();
		EB884EB2.ResumeLayout(false);
		EB884EB2.PerformLayout();
		plTenTuDat1.ResumeLayout(false);
		plTenNgauNhien.ResumeLayout(false);
		plTenNgauNhien.PerformLayout();
		E6852697.ResumeLayout(false);
		ResumeLayout(false);
	}
}
