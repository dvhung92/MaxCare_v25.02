using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDSharePage : Form
{
	internal GClass8 BA89D53C;

	internal string string_0;

	internal string A29BF60B;

	internal string string_1;

	internal int F59E55AD;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl DA2197A5;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel BB1BB50F;

	internal NumericUpDown E0309B08;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox BEAF01B6;

	internal Label A1A007B7;

	internal Label label4;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button BB3778A5;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label FC938119;

	internal Label label5;

	internal TextBox E73E1F84;

	internal Label BC3E1412;

	internal CheckBox B6BA0D02;

	public fHDSharePage(string string_2, int A11EA111 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		string_1 = string_3;
		F59E55AD = A11EA111;
		if (Class144.B6210A2D("", "HDSharePage").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDSharePage', 'Share page');");
		}
		string text = "";
		switch (A11EA111)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDSharePage");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			A29BF60B = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			BEAF01B6.Text = dataTable2.Rows[0]["MoTa"].ToString();
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			BB3778A5.Text = "Câ\u0323p nhâ\u0323t";
			BEAF01B6.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		BA89D53C = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDSharePage_Load(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = BA89D53C.method_4("nudSoLuongFrom", 1);
			E0309B08.Value = BA89D53C.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = BA89D53C.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = BA89D53C.method_4("nudDelayTo", 5);
			E73E1F84.Text = BA89D53C.method_1("txtToCookie");
			B6BA0D02.Checked = BA89D53C.method_5("ckbLeavePage");
		}
		catch
		{
		}
	}

	private void AC3A8E18(object sender, EventArgs e)
	{
		Close();
	}

	private void E88D7592(object sender, EventArgs e)
	{
		string text = BEAF01B6.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", E0309B08.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtToCookie", E73E1F84.Text);
		gClass.method_6("ckbLeavePage", B6BA0D02.Checked);
		string text2 = gClass.method_10();
		if (F59E55AD == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, A29BF60B, text2))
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

	private void C2BCD783(object sender, PaintEventArgs e)
	{
		if (BB1BB50F.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, BB1BB50F.ClientSize.Width - num, BB1BB50F.ClientSize.Height - num));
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDSharePage));
		DA2197A5 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		BB1BB50F = new System.Windows.Forms.Panel();
		B6BA0D02 = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		FC938119 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		E0309B08 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		E73E1F84 = new System.Windows.Forms.TextBox();
		BEAF01B6 = new System.Windows.Forms.TextBox();
		A1A007B7 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		BC3E1412 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		BB3778A5 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		BB1BB50F.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)E0309B08).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		DA2197A5.Fixed = true;
		DA2197A5.Horizontal = true;
		DA2197A5.TargetControl = bunifuCustomLabel1;
		DA2197A5.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(352, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Share page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(352, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(321, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(AC3A8E18);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		BB1BB50F.BackColor = System.Drawing.Color.White;
		BB1BB50F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BB1BB50F.Controls.Add(B6BA0D02);
		BB1BB50F.Controls.Add(nudDelayTo);
		BB1BB50F.Controls.Add(nudDelayFrom);
		BB1BB50F.Controls.Add(label7);
		BB1BB50F.Controls.Add(FC938119);
		BB1BB50F.Controls.Add(label5);
		BB1BB50F.Controls.Add(E0309B08);
		BB1BB50F.Controls.Add(nudSoLuongFrom);
		BB1BB50F.Controls.Add(E73E1F84);
		BB1BB50F.Controls.Add(BEAF01B6);
		BB1BB50F.Controls.Add(A1A007B7);
		BB1BB50F.Controls.Add(label4);
		BB1BB50F.Controls.Add(BC3E1412);
		BB1BB50F.Controls.Add(label2);
		BB1BB50F.Controls.Add(label1);
		BB1BB50F.Controls.Add(btnCancel);
		BB1BB50F.Controls.Add(BB3778A5);
		BB1BB50F.Controls.Add(bunifuCards1);
		BB1BB50F.Cursor = System.Windows.Forms.Cursors.Arrow;
		BB1BB50F.Dock = System.Windows.Forms.DockStyle.Fill;
		BB1BB50F.Location = new System.Drawing.Point(0, 0);
		BB1BB50F.Name = "panel1";
		BB1BB50F.Size = new System.Drawing.Size(355, 240);
		BB1BB50F.TabIndex = 0;
		BB1BB50F.Paint += new System.Windows.Forms.PaintEventHandler(C2BCD783);
		B6BA0D02.AutoSize = true;
		B6BA0D02.Cursor = System.Windows.Forms.Cursors.Hand;
		B6BA0D02.Location = new System.Drawing.Point(30, 164);
		B6BA0D02.Name = "ckbLeavePage";
		B6BA0D02.Size = new System.Drawing.Size(223, 20);
		B6BA0D02.TabIndex = 47;
		B6BA0D02.Text = "Rời page sau khi share thành công";
		B6BA0D02.UseVisualStyleBackColor = true;
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(199, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(18, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		FC938119.AutoSize = true;
		FC938119.Location = new System.Drawing.Point(290, 109);
		FC938119.Name = "label6";
		FC938119.Size = new System.Drawing.Size(13, 16);
		FC938119.TabIndex = 45;
		FC938119.Text = "s";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(92, 16);
		label5.TabIndex = 44;
		label5.Text = "Delay time (s):";
		E0309B08.Location = new System.Drawing.Point(229, 78);
		E0309B08.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E0309B08.Name = "nudSoLuongTo";
		E0309B08.Size = new System.Drawing.Size(56, 23);
		E0309B08.TabIndex = 2;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		E73E1F84.Location = new System.Drawing.Point(132, 135);
		E73E1F84.Name = "txtToCookie";
		E73E1F84.Size = new System.Drawing.Size(194, 23);
		E73E1F84.TabIndex = 0;
		BEAF01B6.Location = new System.Drawing.Point(132, 49);
		BEAF01B6.Name = "txtTenHanhDong";
		BEAF01B6.Size = new System.Drawing.Size(194, 23);
		BEAF01B6.TabIndex = 0;
		A1A007B7.AutoSize = true;
		A1A007B7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A1A007B7.Location = new System.Drawing.Point(199, 80);
		A1A007B7.Name = "label3";
		A1A007B7.Size = new System.Drawing.Size(18, 16);
		A1A007B7.TabIndex = 37;
		A1A007B7.Text = ">";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(290, 80);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(35, 16);
		label4.TabIndex = 35;
		label4.Text = "page";
		BC3E1412.AutoSize = true;
		BC3E1412.Location = new System.Drawing.Point(27, 137);
		BC3E1412.Name = "label10";
		BC3E1412.Size = new System.Drawing.Size(82, 16);
		BC3E1412.TabIndex = 31;
		BC3E1412.Text = "Cookie nhận:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(95, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng page:";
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
		btnCancel.Location = new System.Drawing.Point(184, 196);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		BB3778A5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BB3778A5.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		BB3778A5.Cursor = System.Windows.Forms.Cursors.Hand;
		BB3778A5.FlatAppearance.BorderSize = 0;
		BB3778A5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BB3778A5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BB3778A5.ForeColor = System.Drawing.Color.White;
		BB3778A5.Location = new System.Drawing.Point(77, 196);
		BB3778A5.Name = "btnAdd";
		BB3778A5.Size = new System.Drawing.Size(92, 29);
		BB3778A5.TabIndex = 6;
		BB3778A5.Text = "Thêm";
		BB3778A5.UseVisualStyleBackColor = false;
		BB3778A5.Click += new System.EventHandler(E88D7592);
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
		bunifuCards1.Size = new System.Drawing.Size(352, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(355, 240);
		base.Controls.Add(BB1BB50F);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDSharePage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDSharePage_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		BB1BB50F.ResumeLayout(false);
		BB1BB50F.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)E0309B08).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
