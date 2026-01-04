using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBaiVietFanpage : Form
{
	internal GClass8 F4825620;

	internal string CA999DB3;

	internal string string_0;

	internal string string_1;

	internal int E8BB441E;

	internal static bool bool_0;

	internal ucTuongTacBaiVietv2 ucTuongTacBaiVietv2_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl C8B2CE9F;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel F1B66AA5;

	internal NumericUpDown C08F138D;

	internal NumericUpDown nudDelayFrom;

	internal TextBox AB286B18;

	internal Label B79EE71F;

	internal Label A1B95034;

	internal Label label1;

	internal Button F1A9CB39;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel CD1CAC91;

	internal Label label49;

	internal NumericUpDown D4196B98;

	internal NumericUpDown nudSoLuongPageTo;

	internal Label E23B0992;

	internal Label lblStatusUid;

	internal RichTextBox txtUid;

	internal CheckBox BD1CA5A6;

	internal Panel plTuongTacBaiViet;

	internal Panel A9117D3C;

	internal TabControl tabOptionsPost;

	internal TabPage tabPage1;

	internal Label label19;

	internal Label label3;

	internal NumericUpDown nudSoLuongBaiVietFrom;

	internal NumericUpDown DEA1BE8F;

	internal TabPage BC0E5096;

	internal Label D4378EB6;

	internal Label C983E40B;

	internal NumericUpDown BB17AD96;

	internal NumericUpDown nudThoiGianTo;

	internal ComboBox cbbOptionsPost;

	internal Label label6;

	public fHDBaiVietFanpage(string string_2, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		CA999DB3 = string_2;
		string_1 = string_3;
		E8BB441E = int_0;
		string text = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDBaiVietFanpage");
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			AB286B18.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			AB286B18.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F4825620 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDBaiVietFanpage_Load(object sender, EventArgs e)
	{
		method_0();
		try
		{
			D4196B98.Value = F4825620.method_4("nudSoLuongPageFrom", 1);
			nudSoLuongPageTo.Value = F4825620.method_4("nudSoLuongPageTo", 1);
			cbbOptionsPost.SelectedIndex = F4825620.method_4("cbbOptionsPost");
			nudSoLuongBaiVietFrom.Value = F4825620.method_4("nudSoLuongBaiVietFrom", 1);
			DEA1BE8F.Value = F4825620.method_4("nudSoLuongBaiVietTo", 2);
			BB17AD96.Value = F4825620.method_4("nudThoiGianFrom", 30);
			nudThoiGianTo.Value = F4825620.method_4("nudThoiGianTo", 30);
			nudDelayFrom.Value = F4825620.method_4("nudDelayFrom", 3);
			C08F138D.Value = F4825620.method_4("nudDelayTo", 5);
			txtUid.Text = F4825620.method_1("txtUid");
			BD1CA5A6.Checked = F4825620.method_5("ckbLikePage");
			ucTuongTacBaiVietv2_0 = new ucTuongTacBaiVietv2(F4825620);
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

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void C48CCF18(object sender, EventArgs e)
	{
		string text = AB286B18.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = txtUid.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sa\u0301ch Id page!", 3);
			return;
		}
		GClass8 gClass = ucTuongTacBaiVietv2_0.method_1();
		gClass.method_6("nudSoLuongPageFrom", D4196B98.Value);
		gClass.method_6("nudSoLuongPageTo", nudSoLuongPageTo.Value);
		gClass.method_6("cbbOptionsPost", cbbOptionsPost.SelectedIndex);
		gClass.method_6("nudSoLuongBaiVietFrom", nudSoLuongBaiVietFrom.Value);
		gClass.method_6("nudSoLuongBaiVietTo", DEA1BE8F.Value);
		gClass.method_6("nudThoiGianFrom", BB17AD96.Value);
		gClass.method_6("nudThoiGianTo", nudThoiGianTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", C08F138D.Value);
		gClass.method_6("txtUid", txtUid.Text.Trim());
		gClass.method_6("ckbLikePage", BD1CA5A6.Checked);
		string text2 = gClass.method_10();
		if (E8BB441E == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(CA999DB3, text, string_0, text2))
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
			if (Class144.smethod_11(string_1, text, text2))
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

	private void F1A9CB39_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F1B66AA5_Paint(object sender, PaintEventArgs e)
	{
		if (F1B66AA5.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, F1B66AA5.ClientSize.Width - num, F1B66AA5.ClientSize.Height - num));
		}
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
		}
	}

	private void B838773A(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, lblStatusUid);
	}

	private void cbbOptionsPost_SelectedIndexChanged(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBaiVietFanpage));
		C8B2CE9F = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		CD1CAC91 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		F1B66AA5 = new System.Windows.Forms.Panel();
		A9117D3C = new System.Windows.Forms.Panel();
		tabOptionsPost = new System.Windows.Forms.TabControl();
		tabPage1 = new System.Windows.Forms.TabPage();
		label19 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		nudSoLuongBaiVietFrom = new System.Windows.Forms.NumericUpDown();
		DEA1BE8F = new System.Windows.Forms.NumericUpDown();
		BC0E5096 = new System.Windows.Forms.TabPage();
		BB17AD96 = new System.Windows.Forms.NumericUpDown();
		D4378EB6 = new System.Windows.Forms.Label();
		C983E40B = new System.Windows.Forms.Label();
		nudThoiGianTo = new System.Windows.Forms.NumericUpDown();
		plTuongTacBaiViet = new System.Windows.Forms.Panel();
		cbbOptionsPost = new System.Windows.Forms.ComboBox();
		label6 = new System.Windows.Forms.Label();
		txtUid = new System.Windows.Forms.RichTextBox();
		lblStatusUid = new System.Windows.Forms.Label();
		label49 = new System.Windows.Forms.Label();
		D4196B98 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongPageTo = new System.Windows.Forms.NumericUpDown();
		E23B0992 = new System.Windows.Forms.Label();
		BD1CA5A6 = new System.Windows.Forms.CheckBox();
		C08F138D = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		AB286B18 = new System.Windows.Forms.TextBox();
		B79EE71F = new System.Windows.Forms.Label();
		A1B95034 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		F1A9CB39 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		F1B66AA5.SuspendLayout();
		A9117D3C.SuspendLayout();
		tabOptionsPost.SuspendLayout();
		tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)DEA1BE8F).BeginInit();
		BC0E5096.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BB17AD96).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)D4196B98).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongPageTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)C08F138D).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		C8B2CE9F.Fixed = true;
		C8B2CE9F.Horizontal = true;
		C8B2CE9F.TargetControl = CD1CAC91;
		C8B2CE9F.Vertical = true;
		CD1CAC91.BackColor = System.Drawing.Color.Transparent;
		CD1CAC91.Cursor = System.Windows.Forms.Cursors.SizeAll;
		CD1CAC91.Dock = System.Windows.Forms.DockStyle.Fill;
		CD1CAC91.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CD1CAC91.ForeColor = System.Drawing.Color.Black;
		CD1CAC91.Location = new System.Drawing.Point(0, 0);
		CD1CAC91.Name = "bunifuCustomLabel1";
		CD1CAC91.Size = new System.Drawing.Size(713, 31);
		CD1CAC91.TabIndex = 12;
		CD1CAC91.Text = "Cấu hình Bài viết Fanpage";
		CD1CAC91.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(CD1CAC91);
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
		button1.Click += new System.EventHandler(button1_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		F1B66AA5.BackColor = System.Drawing.Color.White;
		F1B66AA5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F1B66AA5.Controls.Add(A9117D3C);
		F1B66AA5.Controls.Add(plTuongTacBaiViet);
		F1B66AA5.Controls.Add(cbbOptionsPost);
		F1B66AA5.Controls.Add(label6);
		F1B66AA5.Controls.Add(txtUid);
		F1B66AA5.Controls.Add(lblStatusUid);
		F1B66AA5.Controls.Add(label49);
		F1B66AA5.Controls.Add(D4196B98);
		F1B66AA5.Controls.Add(nudSoLuongPageTo);
		F1B66AA5.Controls.Add(E23B0992);
		F1B66AA5.Controls.Add(BD1CA5A6);
		F1B66AA5.Controls.Add(C08F138D);
		F1B66AA5.Controls.Add(nudDelayFrom);
		F1B66AA5.Controls.Add(AB286B18);
		F1B66AA5.Controls.Add(B79EE71F);
		F1B66AA5.Controls.Add(A1B95034);
		F1B66AA5.Controls.Add(label1);
		F1B66AA5.Controls.Add(F1A9CB39);
		F1B66AA5.Controls.Add(btnAdd);
		F1B66AA5.Controls.Add(bunifuCards1);
		F1B66AA5.Cursor = System.Windows.Forms.Cursors.Arrow;
		F1B66AA5.Dock = System.Windows.Forms.DockStyle.Fill;
		F1B66AA5.Location = new System.Drawing.Point(0, 0);
		F1B66AA5.Name = "panel1";
		F1B66AA5.Size = new System.Drawing.Size(716, 524);
		F1B66AA5.TabIndex = 0;
		F1B66AA5.Paint += new System.Windows.Forms.PaintEventHandler(F1B66AA5_Paint);
		A9117D3C.Controls.Add(tabOptionsPost);
		A9117D3C.Location = new System.Drawing.Point(28, 137);
		A9117D3C.Name = "panel2";
		A9117D3C.Size = new System.Drawing.Size(266, 23);
		A9117D3C.TabIndex = 205;
		tabOptionsPost.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		tabOptionsPost.Controls.Add(tabPage1);
		tabOptionsPost.Controls.Add(BC0E5096);
		tabOptionsPost.Location = new System.Drawing.Point(-5, -5);
		tabOptionsPost.Name = "tabOptionsPost";
		tabOptionsPost.SelectedIndex = 0;
		tabOptionsPost.Size = new System.Drawing.Size(276, 54);
		tabOptionsPost.TabIndex = 198;
		tabPage1.Controls.Add(label19);
		tabPage1.Controls.Add(label3);
		tabPage1.Controls.Add(nudSoLuongBaiVietFrom);
		tabPage1.Controls.Add(DEA1BE8F);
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
		label19.Size = new System.Drawing.Size(105, 16);
		label19.TabIndex = 101;
		label19.Text = "Sô\u0301 ba\u0300i viê\u0301t/page:";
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
		DEA1BE8F.Location = new System.Drawing.Point(209, 1);
		DEA1BE8F.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		DEA1BE8F.Name = "nudSoLuongBaiVietTo";
		DEA1BE8F.Size = new System.Drawing.Size(56, 23);
		DEA1BE8F.TabIndex = 4;
		BC0E5096.Controls.Add(BB17AD96);
		BC0E5096.Controls.Add(D4378EB6);
		BC0E5096.Controls.Add(C983E40B);
		BC0E5096.Controls.Add(nudThoiGianTo);
		BC0E5096.Location = new System.Drawing.Point(4, 4);
		BC0E5096.Name = "tabPage2";
		BC0E5096.Padding = new System.Windows.Forms.Padding(3);
		BC0E5096.Size = new System.Drawing.Size(268, 28);
		BC0E5096.TabIndex = 1;
		BC0E5096.Text = "tabPage2";
		BC0E5096.UseVisualStyleBackColor = true;
		BB17AD96.Location = new System.Drawing.Point(112, 1);
		BB17AD96.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BB17AD96.Name = "nudThoiGianFrom";
		BB17AD96.Size = new System.Drawing.Size(56, 23);
		BB17AD96.TabIndex = 38;
		D4378EB6.AutoSize = true;
		D4378EB6.Location = new System.Drawing.Point(0, 3);
		D4378EB6.Name = "label8";
		D4378EB6.Size = new System.Drawing.Size(118, 16);
		D4378EB6.TabIndex = 40;
		D4378EB6.Text = "Thơ\u0300i gian/page (s):";
		C983E40B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C983E40B.Location = new System.Drawing.Point(174, 3);
		C983E40B.Name = "label9";
		C983E40B.Size = new System.Drawing.Size(29, 16);
		C983E40B.TabIndex = 41;
		C983E40B.Text = ">";
		C983E40B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudThoiGianTo.Location = new System.Drawing.Point(209, 1);
		nudThoiGianTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudThoiGianTo.Name = "nudThoiGianTo";
		nudThoiGianTo.Size = new System.Drawing.Size(56, 23);
		nudThoiGianTo.TabIndex = 39;
		plTuongTacBaiViet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTacBaiViet.Location = new System.Drawing.Point(30, 166);
		plTuongTacBaiViet.Name = "plTuongTacBaiViet";
		plTuongTacBaiViet.Size = new System.Drawing.Size(657, 266);
		plTuongTacBaiViet.TabIndex = 194;
		cbbOptionsPost.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbOptionsPost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbOptionsPost.DropDownWidth = 200;
		cbbOptionsPost.FormattingEnabled = true;
		cbbOptionsPost.Location = new System.Drawing.Point(139, 107);
		cbbOptionsPost.Name = "cbbOptionsPost";
		cbbOptionsPost.Size = new System.Drawing.Size(153, 24);
		cbbOptionsPost.TabIndex = 203;
		cbbOptionsPost.SelectedIndexChanged += new System.EventHandler(cbbOptionsPost_SelectedIndexChanged);
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(27, 110);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(64, 16);
		label6.TabIndex = 204;
		label6.Text = "Tu\u0300y cho\u0323n:";
		txtUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUid.Location = new System.Drawing.Point(380, 71);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(307, 64);
		txtUid.TabIndex = 7;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(B838773A);
		lblStatusUid.AutoSize = true;
		lblStatusUid.Location = new System.Drawing.Point(377, 51);
		lblStatusUid.Name = "lblStatusUid";
		lblStatusUid.Size = new System.Drawing.Size(171, 16);
		lblStatusUid.TabIndex = 116;
		lblStatusUid.Text = "Nhâ\u0323p danh sa\u0301ch Id page (0):";
		label49.AutoSize = true;
		label49.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label49.Location = new System.Drawing.Point(27, 80);
		label49.Name = "label49";
		label49.Size = new System.Drawing.Size(95, 16);
		label49.TabIndex = 92;
		label49.Text = "Sô\u0301 lươ\u0323ng page:";
		D4196B98.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		D4196B98.Location = new System.Drawing.Point(139, 78);
		D4196B98.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		D4196B98.Name = "nudSoLuongPageFrom";
		D4196B98.Size = new System.Drawing.Size(56, 23);
		D4196B98.TabIndex = 1;
		D4196B98.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		nudSoLuongPageTo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongPageTo.Location = new System.Drawing.Point(236, 78);
		nudSoLuongPageTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongPageTo.Name = "nudSoLuongPageTo";
		nudSoLuongPageTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongPageTo.TabIndex = 2;
		nudSoLuongPageTo.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		E23B0992.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		E23B0992.Location = new System.Drawing.Point(201, 80);
		E23B0992.Name = "label66";
		E23B0992.Size = new System.Drawing.Size(29, 16);
		E23B0992.TabIndex = 105;
		E23B0992.Text = ">";
		E23B0992.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BD1CA5A6.AutoSize = true;
		BD1CA5A6.Cursor = System.Windows.Forms.Cursors.Hand;
		BD1CA5A6.Location = new System.Drawing.Point(380, 141);
		BD1CA5A6.Name = "ckbLikePage";
		BD1CA5A6.Size = new System.Drawing.Size(182, 20);
		BD1CA5A6.TabIndex = 8;
		BD1CA5A6.Text = "Like page sau khi tương ta\u0301c";
		BD1CA5A6.UseVisualStyleBackColor = true;
		C08F138D.Location = new System.Drawing.Point(236, 166);
		C08F138D.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		C08F138D.Name = "nudDelayTo";
		C08F138D.Size = new System.Drawing.Size(56, 23);
		C08F138D.TabIndex = 6;
		nudDelayFrom.Location = new System.Drawing.Point(139, 166);
		nudDelayFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 5;
		AB286B18.Location = new System.Drawing.Point(139, 49);
		AB286B18.Name = "txtTenHanhDong";
		AB286B18.Size = new System.Drawing.Size(153, 23);
		AB286B18.TabIndex = 0;
		B79EE71F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B79EE71F.Location = new System.Drawing.Point(201, 168);
		B79EE71F.Name = "label7";
		B79EE71F.Size = new System.Drawing.Size(29, 16);
		B79EE71F.TabIndex = 38;
		B79EE71F.Text = ">";
		B79EE71F.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A1B95034.AutoSize = true;
		A1B95034.Location = new System.Drawing.Point(27, 168);
		A1B95034.Name = "label5";
		A1B95034.Size = new System.Drawing.Size(87, 16);
		A1B95034.TabIndex = 34;
		A1B95034.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		F1A9CB39.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F1A9CB39.BackColor = System.Drawing.Color.Maroon;
		F1A9CB39.Cursor = System.Windows.Forms.Cursors.Hand;
		F1A9CB39.FlatAppearance.BorderSize = 0;
		F1A9CB39.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F1A9CB39.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F1A9CB39.ForeColor = System.Drawing.Color.White;
		F1A9CB39.Location = new System.Drawing.Point(365, 478);
		F1A9CB39.Name = "btnCancel";
		F1A9CB39.Size = new System.Drawing.Size(92, 29);
		F1A9CB39.TabIndex = 12;
		F1A9CB39.Text = "Đóng";
		F1A9CB39.UseVisualStyleBackColor = false;
		F1A9CB39.Click += new System.EventHandler(F1A9CB39_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(258, 478);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C48CCF18);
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
		base.ClientSize = new System.Drawing.Size(716, 524);
		base.Controls.Add(F1B66AA5);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBaiVietFanpage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBaiVietFanpage_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		F1B66AA5.ResumeLayout(false);
		F1B66AA5.PerformLayout();
		A9117D3C.ResumeLayout(false);
		tabOptionsPost.ResumeLayout(false);
		tabPage1.ResumeLayout(false);
		tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiVietFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)DEA1BE8F).EndInit();
		BC0E5096.ResumeLayout(false);
		BC0E5096.PerformLayout();
		((System.ComponentModel.ISupportInitialize)BB17AD96).EndInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianTo).EndInit();
		((System.ComponentModel.ISupportInitialize)D4196B98).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongPageTo).EndInit();
		((System.ComponentModel.ISupportInitialize)C08F138D).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
