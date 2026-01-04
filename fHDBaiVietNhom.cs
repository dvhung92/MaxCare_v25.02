using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBaiVietNhom : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string C033211A;

	internal string BB21A1AD;

	internal int B1B94D30;

	internal static bool DE1F0C0D;

	internal ucTuongTacBaiVietv2 ucTuongTacBaiVietv2_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label BC2AA5AB;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox C1091A31;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label BE07C3AB;

	internal NumericUpDown nudSoLuongNhomFrom;

	internal NumericUpDown EFA7DD3B;

	internal Label label66;

	internal CheckBox ckbNangCao;

	internal CheckBox DCB79498;

	internal NumericUpDown AD24D68B;

	internal NumericUpDown nudDelayFrom;

	internal Label E81341B2;

	internal Label label5;

	internal Panel plTuongTacBaiViet;

	internal Panel panel2;

	internal TabControl B93B958B;

	internal TabPage tabPage1;

	internal Label label19;

	internal Label label3;

	internal NumericUpDown nudSoLuongBaiVietFrom;

	internal NumericUpDown E608053C;

	internal TabPage tabPage2;

	internal Label C3244183;

	internal Label label9;

	internal NumericUpDown nudThoiGianFrom;

	internal NumericUpDown nudThoiGianTo;

	internal ComboBox cbbOptionsPost;

	internal Label label6;

	public fHDBaiVietNhom(string string_1, int D6ADC98A = 0, string string_2 = "")
	{
		InitializeComponent();
		DE1F0C0D = false;
		string_0 = string_1;
		BB21A1AD = string_2;
		B1B94D30 = D6ADC98A;
		string string_3 = "";
		switch (D6ADC98A)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDBaiVietNhom");
			C033211A = dataTable2.Rows[0]["Id_TuongTac"].ToString();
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

	private void fHDBaiVietNhom_Load(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudSoLuongNhomFrom.Value = gclass8_0.method_4("nudSoLuongNhomFrom", 1);
			EFA7DD3B.Value = gclass8_0.method_4("nudSoLuongNhomTo", 1);
			cbbOptionsPost.SelectedIndex = gclass8_0.method_4("cbbOptionsPost");
			nudSoLuongBaiVietFrom.Value = gclass8_0.method_4("nudSoLuongBaiVietFrom", 1);
			E608053C.Value = gclass8_0.method_4("nudSoLuongBaiVietTo", 2);
			nudThoiGianFrom.Value = gclass8_0.method_4("nudThoiGianFrom", 30);
			nudThoiGianTo.Value = gclass8_0.method_4("nudThoiGianTo", 30);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			AD24D68B.Value = gclass8_0.method_4("nudDelayTo", 5);
			ucTuongTacBaiVietv2_0 = new ucTuongTacBaiVietv2(gclass8_0);
			plTuongTacBaiViet.Controls.Add(ucTuongTacBaiVietv2_0);
			DCB79498.Checked = gclass8_0.method_5("ckbKhongCommentTrungBaiCu");
			ckbNangCao.Checked = gclass8_0.method_5("ckbNangCao");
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

	private void BC38FB11(object sender, EventArgs e)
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
		GClass8 gClass = ucTuongTacBaiVietv2_0.method_1();
		gClass.method_6("nudSoLuongNhomFrom", nudSoLuongNhomFrom.Value);
		gClass.method_6("nudSoLuongNhomTo", EFA7DD3B.Value);
		gClass.method_6("cbbOptionsPost", cbbOptionsPost.SelectedIndex);
		gClass.method_6("nudSoLuongBaiVietFrom", nudSoLuongBaiVietFrom.Value);
		gClass.method_6("nudSoLuongBaiVietTo", E608053C.Value);
		gClass.method_6("nudThoiGianFrom", nudThoiGianFrom.Value);
		gClass.method_6("nudThoiGianTo", nudThoiGianTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", AD24D68B.Value);
		string text2 = gClass.method_10();
		if (B1B94D30 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, C033211A, text2))
				{
					DE1F0C0D = true;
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
			if (Class144.smethod_11(BB21A1AD, text, text2))
			{
				DE1F0C0D = true;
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

	private void B4BD3CAB(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void C1091A31_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
		}
	}

	private void cbbOptionsPost_SelectedIndexChanged(object sender, EventArgs e)
	{
		B93B958B.SelectedIndex = cbbOptionsPost.SelectedIndex;
	}

	protected override void Dispose(bool AC28860C)
	{
		if (AC28860C && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(AC28860C);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBaiVietNhom));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		C1091A31 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		panel2 = new System.Windows.Forms.Panel();
		B93B958B = new System.Windows.Forms.TabControl();
		tabPage1 = new System.Windows.Forms.TabPage();
		label19 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		nudSoLuongBaiVietFrom = new System.Windows.Forms.NumericUpDown();
		E608053C = new System.Windows.Forms.NumericUpDown();
		tabPage2 = new System.Windows.Forms.TabPage();
		nudThoiGianFrom = new System.Windows.Forms.NumericUpDown();
		C3244183 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		nudThoiGianTo = new System.Windows.Forms.NumericUpDown();
		cbbOptionsPost = new System.Windows.Forms.ComboBox();
		label6 = new System.Windows.Forms.Label();
		plTuongTacBaiViet = new System.Windows.Forms.Panel();
		AD24D68B = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		E81341B2 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		DCB79498 = new System.Windows.Forms.CheckBox();
		ckbNangCao = new System.Windows.Forms.CheckBox();
		BE07C3AB = new System.Windows.Forms.Label();
		nudSoLuongNhomFrom = new System.Windows.Forms.NumericUpDown();
		EFA7DD3B = new System.Windows.Forms.NumericUpDown();
		label66 = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		BC2AA5AB = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C1091A31).BeginInit();
		panel1.SuspendLayout();
		panel2.SuspendLayout();
		B93B958B.SuspendLayout();
		tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)E608053C).BeginInit();
		tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)AD24D68B).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongNhomFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)EFA7DD3B).BeginInit();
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
		bunifuCustomLabel1.Text = "Cấu hình Bài viết Nhóm";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(C1091A31);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(716, 31);
		pnlHeader.TabIndex = 9;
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
		button1.Click += new System.EventHandler(BC38FB11);
		C1091A31.Cursor = System.Windows.Forms.Cursors.Default;
		C1091A31.Image = B912121A.D7043492;
		C1091A31.Location = new System.Drawing.Point(3, 2);
		C1091A31.Name = "pictureBox1";
		C1091A31.Size = new System.Drawing.Size(34, 27);
		C1091A31.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		C1091A31.TabIndex = 76;
		C1091A31.TabStop = false;
		C1091A31.Click += new System.EventHandler(C1091A31_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(cbbOptionsPost);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(plTuongTacBaiViet);
		panel1.Controls.Add(AD24D68B);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(E81341B2);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(DCB79498);
		panel1.Controls.Add(ckbNangCao);
		panel1.Controls.Add(BE07C3AB);
		panel1.Controls.Add(nudSoLuongNhomFrom);
		panel1.Controls.Add(EFA7DD3B);
		panel1.Controls.Add(label66);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(BC2AA5AB);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(719, 491);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(B4BD3CAB);
		panel2.Controls.Add(B93B958B);
		panel2.Location = new System.Drawing.Point(28, 137);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(266, 23);
		panel2.TabIndex = 206;
		B93B958B.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		B93B958B.Controls.Add(tabPage1);
		B93B958B.Controls.Add(tabPage2);
		B93B958B.Location = new System.Drawing.Point(-5, -5);
		B93B958B.Name = "tabOptionsPost";
		B93B958B.SelectedIndex = 0;
		B93B958B.Size = new System.Drawing.Size(276, 54);
		B93B958B.TabIndex = 198;
		tabPage1.Controls.Add(label19);
		tabPage1.Controls.Add(label3);
		tabPage1.Controls.Add(nudSoLuongBaiVietFrom);
		tabPage1.Controls.Add(E608053C);
		tabPage1.Location = new System.Drawing.Point(4, 4);
		tabPage1.Name = "tabPage1";
		tabPage1.Padding = new System.Windows.Forms.Padding(3);
		tabPage1.Size = new System.Drawing.Size(268, 25);
		tabPage1.TabIndex = 0;
		tabPage1.Text = "tabPage1";
		tabPage1.UseVisualStyleBackColor = true;
		label19.AutoSize = true;
		label19.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label19.Location = new System.Drawing.Point(0, 3);
		label19.Name = "label19";
		label19.Size = new System.Drawing.Size(109, 16);
		label19.TabIndex = 101;
		label19.Text = "Sô\u0301 ba\u0300i viê\u0301t/nho\u0301m:";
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
		E608053C.Location = new System.Drawing.Point(209, 1);
		E608053C.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		E608053C.Name = "nudSoLuongBaiVietTo";
		E608053C.Size = new System.Drawing.Size(56, 23);
		E608053C.TabIndex = 4;
		tabPage2.Controls.Add(nudThoiGianFrom);
		tabPage2.Controls.Add(C3244183);
		tabPage2.Controls.Add(label9);
		tabPage2.Controls.Add(nudThoiGianTo);
		tabPage2.Location = new System.Drawing.Point(4, 4);
		tabPage2.Name = "tabPage2";
		tabPage2.Padding = new System.Windows.Forms.Padding(3);
		tabPage2.Size = new System.Drawing.Size(268, 28);
		tabPage2.TabIndex = 1;
		tabPage2.Text = "tabPage2";
		tabPage2.UseVisualStyleBackColor = true;
		nudThoiGianFrom.Location = new System.Drawing.Point(112, 1);
		nudThoiGianFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianFrom.Name = "nudThoiGianFrom";
		nudThoiGianFrom.Size = new System.Drawing.Size(56, 23);
		nudThoiGianFrom.TabIndex = 38;
		C3244183.AutoSize = true;
		C3244183.Location = new System.Drawing.Point(0, 3);
		C3244183.Name = "label8";
		C3244183.Size = new System.Drawing.Size(122, 16);
		C3244183.TabIndex = 40;
		C3244183.Text = "Thơ\u0300i gian/nho\u0301m (s):";
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(174, 3);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 41;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudThoiGianTo.Location = new System.Drawing.Point(209, 1);
		nudThoiGianTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianTo.Name = "nudThoiGianTo";
		nudThoiGianTo.Size = new System.Drawing.Size(56, 23);
		nudThoiGianTo.TabIndex = 39;
		cbbOptionsPost.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbOptionsPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbOptionsPost.DropDownWidth = 200;
		cbbOptionsPost.FormattingEnabled = true;
		cbbOptionsPost.Location = new System.Drawing.Point(139, 107);
		cbbOptionsPost.Name = "cbbOptionsPost";
		cbbOptionsPost.Size = new System.Drawing.Size(153, 24);
		cbbOptionsPost.TabIndex = 204;
		cbbOptionsPost.SelectedIndexChanged += new System.EventHandler(cbbOptionsPost_SelectedIndexChanged);
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(27, 110);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(64, 16);
		label6.TabIndex = 205;
		label6.Text = "Tu\u0300y cho\u0323n:";
		plTuongTacBaiViet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTacBaiViet.Location = new System.Drawing.Point(30, 166);
		plTuongTacBaiViet.Name = "plTuongTacBaiViet";
		plTuongTacBaiViet.Size = new System.Drawing.Size(657, 266);
		plTuongTacBaiViet.TabIndex = 203;
		AD24D68B.Location = new System.Drawing.Point(236, 166);
		AD24D68B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AD24D68B.Name = "nudDelayTo";
		AD24D68B.Size = new System.Drawing.Size(56, 23);
		AD24D68B.TabIndex = 200;
		nudDelayFrom.Location = new System.Drawing.Point(139, 166);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 199;
		E81341B2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E81341B2.Location = new System.Drawing.Point(201, 168);
		E81341B2.Name = "label7";
		E81341B2.Size = new System.Drawing.Size(29, 16);
		E81341B2.TabIndex = 202;
		E81341B2.Text = ">";
		E81341B2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 168);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 201;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		DCB79498.AutoSize = true;
		DCB79498.Cursor = System.Windows.Forms.Cursors.Hand;
		DCB79498.Location = new System.Drawing.Point(30, 532);
		DCB79498.Name = "ckbKhongCommentTrungBaiCu";
		DCB79498.Size = new System.Drawing.Size(152, 20);
		DCB79498.TabIndex = 169;
		DCB79498.Text = "Không comment trùng";
		DCB79498.UseVisualStyleBackColor = true;
		ckbNangCao.AutoSize = true;
		ckbNangCao.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbNangCao.Location = new System.Drawing.Point(30, 558);
		ckbNangCao.Name = "ckbNangCao";
		ckbNangCao.Size = new System.Drawing.Size(129, 20);
		ckbNangCao.TabIndex = 168;
		ckbNangCao.Text = "Random nâng cao";
		ckbNangCao.UseVisualStyleBackColor = true;
		BE07C3AB.AutoSize = true;
		BE07C3AB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BE07C3AB.Location = new System.Drawing.Point(27, 80);
		BE07C3AB.Name = "label49";
		BE07C3AB.Size = new System.Drawing.Size(99, 16);
		BE07C3AB.TabIndex = 92;
		BE07C3AB.Text = "Sô\u0301 lươ\u0323ng nhóm:";
		nudSoLuongNhomFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongNhomFrom.Location = new System.Drawing.Point(139, 78);
		nudSoLuongNhomFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongNhomFrom.Name = "nudSoLuongNhomFrom";
		nudSoLuongNhomFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongNhomFrom.TabIndex = 1;
		nudSoLuongNhomFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		EFA7DD3B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		EFA7DD3B.Location = new System.Drawing.Point(236, 78);
		EFA7DD3B.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		EFA7DD3B.Name = "nudSoLuongNhomTo";
		EFA7DD3B.Size = new System.Drawing.Size(56, 23);
		EFA7DD3B.TabIndex = 2;
		EFA7DD3B.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label66.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label66.Location = new System.Drawing.Point(201, 80);
		label66.Name = "label66";
		label66.Size = new System.Drawing.Size(29, 16);
		label66.TabIndex = 105;
		label66.Text = ">";
		label66.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		txtTenHanhDong.Location = new System.Drawing.Point(139, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		BC2AA5AB.AutoSize = true;
		BC2AA5AB.Location = new System.Drawing.Point(27, 52);
		BC2AA5AB.Name = "label1";
		BC2AA5AB.Size = new System.Drawing.Size(98, 16);
		BC2AA5AB.TabIndex = 31;
		BC2AA5AB.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(366, 448);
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
		btnAdd.Location = new System.Drawing.Point(259, 448);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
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
		bunifuCards1.Size = new System.Drawing.Size(716, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(719, 491);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBaiVietNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBaiVietNhom_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)C1091A31).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		panel2.ResumeLayout(false);
		B93B958B.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)E608053C).EndInit();
		tabPage2.ResumeLayout(false);
		tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).EndInit();
		((System.ComponentModel.ISupportInitialize)AD24D68B).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongNhomFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)EFA7DD3B).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
