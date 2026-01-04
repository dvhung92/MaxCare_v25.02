using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDLinkToInstagram : Form
{
	internal GClass8 gclass8_0 = null;

	internal string string_0;

	internal string D8A60D98;

	internal string string_1;

	internal int BD817532;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl AC3A0C9D;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox ED91CF8D;

	internal Label B6B00D89;

	internal Button btnCancel;

	internal Button DAADFC10;

	internal BunifuCards E6099F9B;

	internal Panel pnlHeader;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button BB16C189;

	internal TextBox F0333A98;

	internal Label label5;

	internal RadioButton E8B4F322;

	internal RadioButton F4311D94;

	internal Label lblStatus;

	internal CheckBox ckbFollow;

	internal TextBox EC145B3E;

	internal Panel panel3;

	internal TextBox txtPathImage;

	internal Label EE0A2AA1;

	internal CheckBox ckbUpAvatar;

	internal Panel CE9F6F8A;

	internal NumericUpDown DD3C6BBE;

	internal NumericUpDown nudSoLuongTo;

	internal Label label4;

	internal Label label3;

	internal RichTextBox F20BED15;

	internal CheckBox ckbBio;

	internal Panel panel4;

	internal Label B6A27F1D;

	public fHDLinkToInstagram(string string_2, int int_0 = 0, string AEA97393 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		string_1 = AEA97393;
		BD817532 = int_0;
		if (Class144.B6210A2D("", "HDLinkToInstagram").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDLinkToInstagram', 'Liên kết Instagram');");
		}
		string text = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDLinkToInstagram");
			D8A60D98 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			ED91CF8D.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(AEA97393);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			DAADFC10.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			ED91CF8D.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(B6B00D89);
		GClass18.smethod_0(lblStatus);
		GClass18.smethod_0(EE0A2AA1);
		GClass18.smethod_0(label4);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(DAADFC10);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDLinkToInstagram_Load(object sender, EventArgs e)
	{
		try
		{
			if (gclass8_0.method_4("typePass") == 0)
			{
				F4311D94.Checked = true;
			}
			else
			{
				E8B4F322.Checked = true;
			}
			F0333A98.Text = gclass8_0.method_1("txtPassword");
			EC145B3E.Text = GClass23.smethod_0() + "\\accountIG.txt";
			ckbUpAvatar.Checked = gclass8_0.method_5("ckbUpAvatar");
			txtPathImage.Text = gclass8_0.method_1("txtPathImage");
			ckbFollow.Checked = gclass8_0.method_5("ckbFollow");
			DD3C6BBE.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			ckbBio.Checked = gclass8_0.method_5("ckbBio");
			F20BED15.Text = gclass8_0.method_1("txtBio");
		}
		catch
		{
		}
		DE1F6713(null, null);
		ckbUpAvatar_CheckedChanged(null, null);
		C933F0B9(null, null);
		ckbBio_CheckedChanged(null, null);
		F20BED15_TextChanged(null, null);
	}

	private void BB16C189_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DAADFC10_Click(object sender, EventArgs e)
	{
		string text = ED91CF8D.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		int num = 0;
		if (E8B4F322.Checked)
		{
			num = 1;
		}
		gClass.method_6("typePass", num);
		gClass.method_6("txtPassword", F0333A98.Text.Trim());
		gClass.method_6("ckbUpAvatar", ckbUpAvatar.Checked);
		gClass.method_6("txtPathImage", txtPathImage.Text.Trim());
		gClass.method_6("ckbFollow", ckbFollow.Checked);
		gClass.method_6("nudSoLuongFrom", DD3C6BBE.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("ckbBio", ckbBio.Checked);
		gClass.method_6("txtBio", F20BED15.Text);
		string text2 = gClass.method_10();
		if (BD817532 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, D8A60D98, text2))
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

	private void btnCancel_Click(object sender, EventArgs e)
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

	private void DE1F6713(object sender, EventArgs e)
	{
		F0333A98.Enabled = E8B4F322.Checked;
	}

	private void C7225835(object sender, EventArgs e)
	{
	}

	private void ckbUpAvatar_CheckedChanged(object sender, EventArgs e)
	{
		panel3.Enabled = ckbUpAvatar.Checked;
	}

	private void C933F0B9(object sender, EventArgs e)
	{
		CE9F6F8A.Enabled = ckbFollow.Checked;
	}

	private void ckbBio_CheckedChanged(object sender, EventArgs e)
	{
		panel4.Enabled = ckbBio.Checked;
	}

	private void F20BED15_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			list = F20BED15.Lines.ToList();
			list = GClass6.smethod_31(list);
			B6A27F1D.Text = string.Format(GClass18.EB2AF72C("Danh sách Bio ({0}):"), list.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool C92A2709)
	{
		if (C92A2709 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(C92A2709);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		AC3A0C9D = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		BB16C189 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		panel4 = new System.Windows.Forms.Panel();
		B6A27F1D = new System.Windows.Forms.Label();
		F20BED15 = new System.Windows.Forms.RichTextBox();
		ckbBio = new System.Windows.Forms.CheckBox();
		panel3 = new System.Windows.Forms.Panel();
		txtPathImage = new System.Windows.Forms.TextBox();
		EE0A2AA1 = new System.Windows.Forms.Label();
		ckbUpAvatar = new System.Windows.Forms.CheckBox();
		CE9F6F8A = new System.Windows.Forms.Panel();
		DD3C6BBE = new System.Windows.Forms.NumericUpDown();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		label4 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		ckbFollow = new System.Windows.Forms.CheckBox();
		label5 = new System.Windows.Forms.Label();
		E8B4F322 = new System.Windows.Forms.RadioButton();
		F4311D94 = new System.Windows.Forms.RadioButton();
		F0333A98 = new System.Windows.Forms.TextBox();
		lblStatus = new System.Windows.Forms.Label();
		EC145B3E = new System.Windows.Forms.TextBox();
		ED91CF8D = new System.Windows.Forms.TextBox();
		B6B00D89 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		DAADFC10 = new System.Windows.Forms.Button();
		E6099F9B = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		panel4.SuspendLayout();
		panel3.SuspendLayout();
		CE9F6F8A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DD3C6BBE).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		E6099F9B.SuspendLayout();
		SuspendLayout();
		AC3A0C9D.Fixed = true;
		AC3A0C9D.Horizontal = true;
		AC3A0C9D.TargetControl = bunifuCustomLabel1;
		AC3A0C9D.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(407, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Liên kết Instagram";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(BB16C189);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(407, 31);
		pnlHeader.TabIndex = 9;
		BB16C189.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		BB16C189.Cursor = System.Windows.Forms.Cursors.Hand;
		BB16C189.FlatAppearance.BorderSize = 0;
		BB16C189.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BB16C189.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		BB16C189.ForeColor = System.Drawing.Color.White;
		BB16C189.Image = B912121A.FF26B42E;
		BB16C189.Location = new System.Drawing.Point(376, 1);
		BB16C189.Name = "button1";
		BB16C189.Size = new System.Drawing.Size(30, 30);
		BB16C189.TabIndex = 77;
		BB16C189.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		BB16C189.UseVisualStyleBackColor = true;
		BB16C189.Click += new System.EventHandler(BB16C189_Click);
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
		panel1.Controls.Add(panel4);
		panel1.Controls.Add(ckbBio);
		panel1.Controls.Add(panel3);
		panel1.Controls.Add(ckbUpAvatar);
		panel1.Controls.Add(CE9F6F8A);
		panel1.Controls.Add(ckbFollow);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(E8B4F322);
		panel1.Controls.Add(F4311D94);
		panel1.Controls.Add(F0333A98);
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(EC145B3E);
		panel1.Controls.Add(ED91CF8D);
		panel1.Controls.Add(B6B00D89);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(DAADFC10);
		panel1.Controls.Add(E6099F9B);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(410, 206);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel4.Controls.Add(B6A27F1D);
		panel4.Controls.Add(F20BED15);
		panel4.Location = new System.Drawing.Point(145, 393);
		panel4.Name = "panel4";
		panel4.Size = new System.Drawing.Size(231, 145);
		panel4.TabIndex = 50;
		B6A27F1D.AutoSize = true;
		B6A27F1D.Location = new System.Drawing.Point(3, 3);
		B6A27F1D.Name = "label6";
		B6A27F1D.Size = new System.Drawing.Size(113, 16);
		B6A27F1D.TabIndex = 50;
		B6A27F1D.Text = "Danh sách bio (0):";
		F20BED15.Location = new System.Drawing.Point(6, 22);
		F20BED15.Name = "txtBio";
		F20BED15.Size = new System.Drawing.Size(220, 118);
		F20BED15.TabIndex = 49;
		F20BED15.Text = "";
		F20BED15.WordWrap = false;
		F20BED15.TextChanged += new System.EventHandler(F20BED15_TextChanged);
		ckbBio.AutoSize = true;
		ckbBio.Location = new System.Drawing.Point(31, 389);
		ckbBio.Name = "ckbBio";
		ckbBio.Size = new System.Drawing.Size(85, 20);
		ckbBio.TabIndex = 48;
		ckbBio.Text = "Thêm bio:";
		ckbBio.UseVisualStyleBackColor = true;
		ckbBio.CheckedChanged += new System.EventHandler(ckbBio_CheckedChanged);
		panel3.Controls.Add(txtPathImage);
		panel3.Controls.Add(EE0A2AA1);
		panel3.Location = new System.Drawing.Point(145, 330);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(231, 27);
		panel3.TabIndex = 47;
		txtPathImage.Location = new System.Drawing.Point(97, 2);
		txtPathImage.Name = "txtPathImage";
		txtPathImage.Size = new System.Drawing.Size(131, 23);
		txtPathImage.TabIndex = 0;
		EE0A2AA1.AutoSize = true;
		EE0A2AA1.Location = new System.Drawing.Point(3, 5);
		EE0A2AA1.Name = "label2";
		EE0A2AA1.Size = new System.Drawing.Size(88, 16);
		EE0A2AA1.TabIndex = 41;
		EE0A2AA1.Text = "Thư mục ảnh:";
		ckbUpAvatar.AutoSize = true;
		ckbUpAvatar.Location = new System.Drawing.Point(31, 333);
		ckbUpAvatar.Name = "ckbUpAvatar";
		ckbUpAvatar.Size = new System.Drawing.Size(87, 20);
		ckbUpAvatar.TabIndex = 42;
		ckbUpAvatar.Text = "Up Avatar:";
		ckbUpAvatar.UseVisualStyleBackColor = true;
		ckbUpAvatar.CheckedChanged += new System.EventHandler(ckbUpAvatar_CheckedChanged);
		CE9F6F8A.Controls.Add(DD3C6BBE);
		CE9F6F8A.Controls.Add(nudSoLuongTo);
		CE9F6F8A.Controls.Add(label4);
		CE9F6F8A.Controls.Add(label3);
		CE9F6F8A.Location = new System.Drawing.Point(145, 360);
		CE9F6F8A.Name = "panel2";
		CE9F6F8A.Size = new System.Drawing.Size(200, 27);
		CE9F6F8A.TabIndex = 47;
		DD3C6BBE.Location = new System.Drawing.Point(1, 2);
		DD3C6BBE.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DD3C6BBE.Name = "nudSoLuongFrom";
		DD3C6BBE.Size = new System.Drawing.Size(56, 23);
		DD3C6BBE.TabIndex = 43;
		nudSoLuongTo.Location = new System.Drawing.Point(97, 2);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 44;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(155, 4);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(39, 16);
		label4.TabIndex = 45;
		label4.Text = "người";
		label3.Location = new System.Drawing.Point(62, 4);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 46;
		label3.Text = "đê\u0301n";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		ckbFollow.AutoSize = true;
		ckbFollow.Location = new System.Drawing.Point(31, 363);
		ckbFollow.Name = "ckbFollow";
		ckbFollow.Size = new System.Drawing.Size(99, 20);
		ckbFollow.TabIndex = 42;
		ckbFollow.Text = "Follow gợi ý:";
		ckbFollow.UseVisualStyleBackColor = true;
		ckbFollow.CheckedChanged += new System.EventHandler(C933F0B9);
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(28, 131);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(110, 16);
		label5.TabIndex = 41;
		label5.Text = "File lưu tài khoản:";
		E8B4F322.AutoSize = true;
		E8B4F322.Cursor = System.Windows.Forms.Cursors.Hand;
		E8B4F322.Location = new System.Drawing.Point(145, 100);
		E8B4F322.Name = "rbPassTuNhap";
		E8B4F322.Size = new System.Drawing.Size(78, 20);
		E8B4F322.TabIndex = 40;
		E8B4F322.Text = "Tự nhập:";
		E8B4F322.UseVisualStyleBackColor = true;
		E8B4F322.CheckedChanged += new System.EventHandler(DE1F6713);
		F4311D94.AutoSize = true;
		F4311D94.Checked = true;
		F4311D94.Cursor = System.Windows.Forms.Cursors.Hand;
		F4311D94.Location = new System.Drawing.Point(145, 76);
		F4311D94.Name = "rbPassRandom";
		F4311D94.Size = new System.Drawing.Size(89, 20);
		F4311D94.TabIndex = 39;
		F4311D94.TabStop = true;
		F4311D94.Text = "Ngẫu nhiên";
		F4311D94.UseVisualStyleBackColor = true;
		F0333A98.Location = new System.Drawing.Point(230, 99);
		F0333A98.Name = "txtPassword";
		F0333A98.Size = new System.Drawing.Size(146, 23);
		F0333A98.TabIndex = 38;
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(28, 76);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(64, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Mật khẩu:";
		EC145B3E.Location = new System.Drawing.Point(145, 128);
		EC145B3E.Name = "txtPathFileSaveAcc";
		EC145B3E.ReadOnly = true;
		EC145B3E.Size = new System.Drawing.Size(231, 23);
		EC145B3E.TabIndex = 0;
		EC145B3E.TextChanged += new System.EventHandler(C7225835);
		ED91CF8D.Location = new System.Drawing.Point(145, 49);
		ED91CF8D.Name = "txtTenHanhDong";
		ED91CF8D.Size = new System.Drawing.Size(231, 23);
		ED91CF8D.TabIndex = 0;
		B6B00D89.AutoSize = true;
		B6B00D89.Location = new System.Drawing.Point(27, 52);
		B6B00D89.Name = "label1";
		B6B00D89.Size = new System.Drawing.Size(98, 16);
		B6B00D89.TabIndex = 31;
		B6B00D89.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(217, 165);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		DAADFC10.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		DAADFC10.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		DAADFC10.Cursor = System.Windows.Forms.Cursors.Hand;
		DAADFC10.FlatAppearance.BorderSize = 0;
		DAADFC10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DAADFC10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DAADFC10.ForeColor = System.Drawing.Color.White;
		DAADFC10.Location = new System.Drawing.Point(110, 165);
		DAADFC10.Name = "btnAdd";
		DAADFC10.Size = new System.Drawing.Size(92, 29);
		DAADFC10.TabIndex = 9;
		DAADFC10.Text = "Thêm";
		DAADFC10.UseVisualStyleBackColor = false;
		DAADFC10.Click += new System.EventHandler(DAADFC10_Click);
		E6099F9B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E6099F9B.BackColor = System.Drawing.Color.White;
		E6099F9B.BorderRadius = 0;
		E6099F9B.BottomSahddow = true;
		E6099F9B.color = System.Drawing.Color.DarkViolet;
		E6099F9B.Controls.Add(pnlHeader);
		E6099F9B.LeftSahddow = false;
		E6099F9B.Location = new System.Drawing.Point(1, 0);
		E6099F9B.Name = "bunifuCards1";
		E6099F9B.RightSahddow = true;
		E6099F9B.ShadowDepth = 20;
		E6099F9B.Size = new System.Drawing.Size(407, 37);
		E6099F9B.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(410, 206);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDLinkToInstagram";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDLinkToInstagram_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		panel4.ResumeLayout(false);
		panel4.PerformLayout();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		CE9F6F8A.ResumeLayout(false);
		CE9F6F8A.PerformLayout();
		((System.ComponentModel.ISupportInitialize)DD3C6BBE).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		E6099F9B.ResumeLayout(false);
		ResumeLayout(false);
	}
}
