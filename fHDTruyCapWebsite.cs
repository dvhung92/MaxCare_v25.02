using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTruyCapWebsite : Form
{
	internal GClass8 C9BD242F = null;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool B8912227;

	internal IContainer DDA6073D = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button BE3A4236;

	internal Button C182B60F;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button DAB07407;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label lblStatus;

	internal RichTextBox FA31461D;

	internal NumericUpDown nudCountLinkClickTo;

	internal NumericUpDown nudCountLinkTo;

	internal NumericUpDown nudCountLinkClickFrom;

	internal NumericUpDown AF26471B;

	internal Label label17;

	internal Label label13;

	internal Label label16;

	internal Label D8A69722;

	internal Label label15;

	internal Label E194558B;

	internal CheckBox ckbLuot;

	internal NumericUpDown DCB4299C;

	internal Label label2;

	internal Label CF1C1DAA;

	internal Label EF0B7AB0;

	internal NumericUpDown ED8102AA;

	public fHDTruyCapWebsite(string string_3, int int_1 = 0, string string_4 = "")
	{
		InitializeComponent();
		B8912227 = false;
		string_0 = string_3;
		string_2 = string_4;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDTruyCapWebsite").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDTruyCapWebsite', 'Truy cập Website');");
		}
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDTruyCapWebsite");
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_4);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			C182B60F.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		C9BD242F = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDTruyCapWebsite_Load(object sender, EventArgs e)
	{
		try
		{
			AF26471B.Value = C9BD242F.method_4("nudCountLinkFrom", 1);
			nudCountLinkTo.Value = C9BD242F.method_4("nudCountLinkTo", 1);
			nudCountLinkClickFrom.Value = C9BD242F.method_4("nudCountLinkClickFrom", 3);
			nudCountLinkClickTo.Value = C9BD242F.method_4("nudCountLinkClickTo", 5);
			ED8102AA.Value = C9BD242F.method_4("nudCountTimeScrollFrom", 30);
			DCB4299C.Value = C9BD242F.method_4("nudCountTimeScrollTo", 30);
			FA31461D.Text = C9BD242F.method_1("txtLinkWeb");
			ckbLuot.Checked = C9BD242F.method_5("ckbLuot", E09B8081: true);
		}
		catch
		{
		}
	}

	private void AC88299D(object sender, EventArgs e)
	{
		Close();
	}

	private void C182B60F_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudCountLinkFrom", AF26471B.Value);
		gClass.method_6("nudCountLinkTo", nudCountLinkTo.Value);
		gClass.method_6("nudCountLinkClickFrom", nudCountLinkClickFrom.Value);
		gClass.method_6("nudCountLinkClickTo", nudCountLinkClickTo.Value);
		gClass.method_6("nudCountTimeScrollFrom", ED8102AA.Value);
		gClass.method_6("nudCountTimeScrollTo", DCB4299C.Value);
		gClass.method_6("txtLinkWeb", FA31461D.Text.Trim());
		gClass.method_6("ckbLuot", ckbLuot.Checked);
		string d9A = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					B8912227 = true;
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
				B8912227 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void B1258991(object sender, EventArgs e)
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

	private void FA31461D_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = FA31461D.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblStatus.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch Link Web ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && DDA6073D != null)
		{
			DDA6073D.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		DDA6073D = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTruyCapWebsite));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(DDA6073D);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(DDA6073D);
		pnlHeader = new System.Windows.Forms.Panel();
		DAB07407 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		DCB4299C = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		CF1C1DAA = new System.Windows.Forms.Label();
		ckbLuot = new System.Windows.Forms.CheckBox();
		EF0B7AB0 = new System.Windows.Forms.Label();
		FA31461D = new System.Windows.Forms.RichTextBox();
		ED8102AA = new System.Windows.Forms.NumericUpDown();
		lblStatus = new System.Windows.Forms.Label();
		nudCountLinkClickTo = new System.Windows.Forms.NumericUpDown();
		nudCountLinkTo = new System.Windows.Forms.NumericUpDown();
		nudCountLinkClickFrom = new System.Windows.Forms.NumericUpDown();
		AF26471B = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label17 = new System.Windows.Forms.Label();
		label13 = new System.Windows.Forms.Label();
		label16 = new System.Windows.Forms.Label();
		D8A69722 = new System.Windows.Forms.Label();
		label15 = new System.Windows.Forms.Label();
		E194558B = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		BE3A4236 = new System.Windows.Forms.Button();
		C182B60F = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DCB4299C).BeginInit();
		((System.ComponentModel.ISupportInitialize)ED8102AA).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)AF26471B).BeginInit();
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
		bunifuCustomLabel1.Text = "Cấu hình Truy cập Website";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(DAB07407);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		DAB07407.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		DAB07407.Cursor = System.Windows.Forms.Cursors.Hand;
		DAB07407.FlatAppearance.BorderSize = 0;
		DAB07407.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DAB07407.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DAB07407.ForeColor = System.Drawing.Color.White;
		DAB07407.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		DAB07407.Location = new System.Drawing.Point(328, 1);
		DAB07407.Name = "button1";
		DAB07407.Size = new System.Drawing.Size(30, 30);
		DAB07407.TabIndex = 77;
		DAB07407.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		DAB07407.UseVisualStyleBackColor = true;
		DAB07407.Click += new System.EventHandler(AC88299D);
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
		panel1.Controls.Add(DCB4299C);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(CF1C1DAA);
		panel1.Controls.Add(ckbLuot);
		panel1.Controls.Add(EF0B7AB0);
		panel1.Controls.Add(FA31461D);
		panel1.Controls.Add(ED8102AA);
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(nudCountLinkClickTo);
		panel1.Controls.Add(nudCountLinkTo);
		panel1.Controls.Add(nudCountLinkClickFrom);
		panel1.Controls.Add(AF26471B);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label17);
		panel1.Controls.Add(label13);
		panel1.Controls.Add(label16);
		panel1.Controls.Add(D8A69722);
		panel1.Controls.Add(label15);
		panel1.Controls.Add(E194558B);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(BE3A4236);
		panel1.Controls.Add(C182B60F);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 419);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		DCB4299C.Location = new System.Drawing.Point(263, 316);
		DCB4299C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DCB4299C.Name = "nudCountTimeScrollTo";
		DCB4299C.Size = new System.Drawing.Size(36, 23);
		DCB4299C.TabIndex = 2;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(28, 318);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(120, 16);
		label2.TabIndex = 32;
		label2.Text = "Thời gian trên web:";
		CF1C1DAA.AutoSize = true;
		CF1C1DAA.Location = new System.Drawing.Point(299, 318);
		CF1C1DAA.Name = "label3";
		CF1C1DAA.Size = new System.Drawing.Size(30, 16);
		CF1C1DAA.TabIndex = 35;
		CF1C1DAA.Text = "giây";
		ckbLuot.AutoSize = true;
		ckbLuot.Checked = true;
		ckbLuot.CheckState = System.Windows.Forms.CheckState.Checked;
		ckbLuot.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLuot.Location = new System.Drawing.Point(30, 343);
		ckbLuot.Name = "ckbLuot";
		ckbLuot.Size = new System.Drawing.Size(157, 20);
		ckbLuot.TabIndex = 43;
		ckbLuot.Text = "Tự động lướt trên Web";
		ckbLuot.UseVisualStyleBackColor = true;
		EF0B7AB0.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EF0B7AB0.Location = new System.Drawing.Point(231, 318);
		EF0B7AB0.Name = "label4";
		EF0B7AB0.Size = new System.Drawing.Size(29, 16);
		EF0B7AB0.TabIndex = 37;
		EF0B7AB0.Text = ">";
		EF0B7AB0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FA31461D.Location = new System.Drawing.Point(30, 94);
		FA31461D.Name = "txtLinkWeb";
		FA31461D.Size = new System.Drawing.Size(298, 160);
		FA31461D.TabIndex = 42;
		FA31461D.Text = "";
		FA31461D.WordWrap = false;
		FA31461D.TextChanged += new System.EventHandler(FA31461D_TextChanged);
		ED8102AA.Location = new System.Drawing.Point(192, 316);
		ED8102AA.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		ED8102AA.Name = "nudCountTimeScrollFrom";
		ED8102AA.Size = new System.Drawing.Size(36, 23);
		ED8102AA.TabIndex = 1;
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(27, 75);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(148, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Danh sa\u0301ch Link Web (0):";
		nudCountLinkClickTo.Location = new System.Drawing.Point(263, 288);
		nudCountLinkClickTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountLinkClickTo.Name = "nudCountLinkClickTo";
		nudCountLinkClickTo.Size = new System.Drawing.Size(36, 23);
		nudCountLinkClickTo.TabIndex = 2;
		nudCountLinkTo.Location = new System.Drawing.Point(263, 260);
		nudCountLinkTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountLinkTo.Name = "nudCountLinkTo";
		nudCountLinkTo.Size = new System.Drawing.Size(36, 23);
		nudCountLinkTo.TabIndex = 2;
		nudCountLinkClickFrom.Location = new System.Drawing.Point(192, 288);
		nudCountLinkClickFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountLinkClickFrom.Name = "nudCountLinkClickFrom";
		nudCountLinkClickFrom.Size = new System.Drawing.Size(36, 23);
		nudCountLinkClickFrom.TabIndex = 1;
		AF26471B.Location = new System.Drawing.Point(192, 260);
		AF26471B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AF26471B.Name = "nudCountLinkFrom";
		AF26471B.Size = new System.Drawing.Size(36, 23);
		AF26471B.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(134, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label17.Location = new System.Drawing.Point(231, 290);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(29, 16);
		label17.TabIndex = 37;
		label17.Text = ">";
		label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label13.Location = new System.Drawing.Point(231, 262);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(29, 16);
		label13.TabIndex = 37;
		label13.Text = ">";
		label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label16.AutoSize = true;
		label16.Location = new System.Drawing.Point(299, 290);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(26, 16);
		label16.TabIndex = 35;
		label16.Text = "link";
		D8A69722.AutoSize = true;
		D8A69722.Location = new System.Drawing.Point(299, 262);
		D8A69722.Name = "label11";
		D8A69722.Size = new System.Drawing.Size(26, 16);
		D8A69722.TabIndex = 35;
		D8A69722.Text = "link";
		label15.AutoSize = true;
		label15.Location = new System.Drawing.Point(28, 290);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(164, 16);
		label15.TabIndex = 34;
		label15.Text = "Click random link trên web:";
		E194558B.AutoSize = true;
		E194558B.Location = new System.Drawing.Point(27, 262);
		E194558B.Name = "label9";
		E194558B.Size = new System.Drawing.Size(152, 16);
		E194558B.TabIndex = 32;
		E194558B.Text = "Sô\u0301 link web cần truy cập:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		BE3A4236.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		BE3A4236.BackColor = System.Drawing.Color.Maroon;
		BE3A4236.Cursor = System.Windows.Forms.Cursors.Hand;
		BE3A4236.FlatAppearance.BorderSize = 0;
		BE3A4236.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BE3A4236.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BE3A4236.ForeColor = System.Drawing.Color.White;
		BE3A4236.Location = new System.Drawing.Point(189, 375);
		BE3A4236.Name = "btnCancel";
		BE3A4236.Size = new System.Drawing.Size(92, 29);
		BE3A4236.TabIndex = 10;
		BE3A4236.Text = "Đóng";
		BE3A4236.UseVisualStyleBackColor = false;
		BE3A4236.Click += new System.EventHandler(B1258991);
		C182B60F.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		C182B60F.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C182B60F.Cursor = System.Windows.Forms.Cursors.Hand;
		C182B60F.FlatAppearance.BorderSize = 0;
		C182B60F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C182B60F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C182B60F.ForeColor = System.Drawing.Color.White;
		C182B60F.Location = new System.Drawing.Point(82, 375);
		C182B60F.Name = "btnAdd";
		C182B60F.Size = new System.Drawing.Size(92, 29);
		C182B60F.TabIndex = 9;
		C182B60F.Text = "Thêm";
		C182B60F.UseVisualStyleBackColor = false;
		C182B60F.Click += new System.EventHandler(C182B60F_Click);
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
		base.ClientSize = new System.Drawing.Size(362, 419);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTruyCapWebsite";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDTruyCapWebsite_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)DCB4299C).EndInit();
		((System.ComponentModel.ISupportInitialize)ED8102AA).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountLinkClickFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)AF26471B).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
