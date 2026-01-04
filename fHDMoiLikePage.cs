using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDMoiLikePage : Form
{
	internal GClass8 F88D6582 = null;

	internal string string_0;

	internal string string_1;

	internal string CB0972AB;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox D80D64B6;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel A9B62606;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel BF84C131;

	internal Label lblStatus;

	internal NumericUpDown CC843B1E;

	internal NumericUpDown F69DEF93;

	internal Label label13;

	internal Label label9;

	internal NumericUpDown nudDelayTo;

	internal Label A496069D;

	internal Label EA32051D;

	internal NumericUpDown E23F01AD;

	internal Button AB896382;

	internal TextBox txtIdPage;

	public fHDMoiLikePage(string FFB97528, int int_1 = 0, string CD8781A4 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = FFB97528;
		CB0972AB = CD8781A4;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Mời like Page";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			D80D64B6.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(CD8781A4);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			D80D64B6.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F88D6582 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void F02CB2B4(object sender, EventArgs e)
	{
		try
		{
			txtIdPage.Text = F88D6582.method_1("txtIdPage");
			F69DEF93.Value = F88D6582.method_4("nudSoLuongFrom", 10);
			CC843B1E.Value = F88D6582.method_4("nudSoLuongTo", 10);
			E23F01AD.Value = F88D6582.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = F88D6582.method_4("nudDelayTo", 5);
		}
		catch
		{
		}
	}

	private void AB896382_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = D80D64B6.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtIdPage", txtIdPage.Text.Trim());
		gClass.method_6("nudSoLuongFrom", F69DEF93.Value);
		gClass.method_6("nudSoLuongTo", CC843B1E.Value);
		gClass.method_6("nudDelayFrom", E23F01AD.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, text2))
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
			if (Class144.smethod_11(CB0972AB, text, text2))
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

	private void FC09AC1A(object sender, EventArgs e)
	{
		Close();
	}

	private void B187F92D(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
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
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		BF84C131 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		A9B62606 = new System.Windows.Forms.Panel();
		AB896382 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		txtIdPage = new System.Windows.Forms.TextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		A496069D = new System.Windows.Forms.Label();
		EA32051D = new System.Windows.Forms.Label();
		E23F01AD = new System.Windows.Forms.NumericUpDown();
		lblStatus = new System.Windows.Forms.Label();
		CC843B1E = new System.Windows.Forms.NumericUpDown();
		F69DEF93 = new System.Windows.Forms.NumericUpDown();
		D80D64B6 = new System.Windows.Forms.TextBox();
		label13 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		A9B62606.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)E23F01AD).BeginInit();
		((System.ComponentModel.ISupportInitialize)CC843B1E).BeginInit();
		((System.ComponentModel.ISupportInitialize)F69DEF93).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = BF84C131;
		bunifuDragControl_0.Vertical = true;
		BF84C131.BackColor = System.Drawing.Color.Transparent;
		BF84C131.Cursor = System.Windows.Forms.Cursors.SizeAll;
		BF84C131.Dock = System.Windows.Forms.DockStyle.Fill;
		BF84C131.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BF84C131.ForeColor = System.Drawing.Color.Black;
		BF84C131.Location = new System.Drawing.Point(0, 0);
		BF84C131.Name = "bunifuCustomLabel1";
		BF84C131.Size = new System.Drawing.Size(326, 31);
		BF84C131.TabIndex = 12;
		BF84C131.Text = "Cấu hình Mời like Page";
		BF84C131.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = A9B62606;
		bunifuDragControl_1.Vertical = true;
		A9B62606.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A9B62606.BackColor = System.Drawing.Color.White;
		A9B62606.Controls.Add(AB896382);
		A9B62606.Controls.Add(pictureBox1);
		A9B62606.Controls.Add(BF84C131);
		A9B62606.Cursor = System.Windows.Forms.Cursors.SizeAll;
		A9B62606.Location = new System.Drawing.Point(0, 3);
		A9B62606.Name = "pnlHeader";
		A9B62606.Size = new System.Drawing.Size(326, 31);
		A9B62606.TabIndex = 9;
		AB896382.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		AB896382.Cursor = System.Windows.Forms.Cursors.Hand;
		AB896382.FlatAppearance.BorderSize = 0;
		AB896382.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AB896382.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AB896382.ForeColor = System.Drawing.Color.White;
		AB896382.Image = B912121A.FF26B42E;
		AB896382.Location = new System.Drawing.Point(295, 1);
		AB896382.Name = "button1";
		AB896382.Size = new System.Drawing.Size(30, 30);
		AB896382.TabIndex = 77;
		AB896382.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		AB896382.UseVisualStyleBackColor = true;
		AB896382.Click += new System.EventHandler(AB896382_Click);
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
		panel1.Controls.Add(txtIdPage);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(A496069D);
		panel1.Controls.Add(EA32051D);
		panel1.Controls.Add(E23F01AD);
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(CC843B1E);
		panel1.Controls.Add(F69DEF93);
		panel1.Controls.Add(D80D64B6);
		panel1.Controls.Add(label13);
		panel1.Controls.Add(label9);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(329, 222);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(B187F92D);
		txtIdPage.Location = new System.Drawing.Point(134, 78);
		txtIdPage.Name = "txtIdPage";
		txtIdPage.Size = new System.Drawing.Size(158, 23);
		txtIdPage.TabIndex = 38;
		nudDelayTo.Location = new System.Drawing.Point(232, 136);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(60, 23);
		nudDelayTo.TabIndex = 2;
		A496069D.AutoSize = true;
		A496069D.Location = new System.Drawing.Point(27, 138);
		A496069D.Name = "label2";
		A496069D.Size = new System.Drawing.Size(87, 16);
		A496069D.TabIndex = 32;
		A496069D.Text = "Gia\u0303n ca\u0301ch (s):";
		EA32051D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EA32051D.Location = new System.Drawing.Point(200, 138);
		EA32051D.Name = "label4";
		EA32051D.Size = new System.Drawing.Size(29, 16);
		EA32051D.TabIndex = 37;
		EA32051D.Text = ">";
		EA32051D.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E23F01AD.Location = new System.Drawing.Point(134, 136);
		E23F01AD.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E23F01AD.Name = "nudDelayFrom";
		E23F01AD.Size = new System.Drawing.Size(60, 23);
		E23F01AD.TabIndex = 1;
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(27, 78);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(89, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Nhập ID Page:";
		CC843B1E.Location = new System.Drawing.Point(232, 107);
		CC843B1E.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CC843B1E.Name = "nudSoLuongTo";
		CC843B1E.Size = new System.Drawing.Size(60, 23);
		CC843B1E.TabIndex = 2;
		F69DEF93.Location = new System.Drawing.Point(134, 107);
		F69DEF93.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F69DEF93.Name = "nudSoLuongFrom";
		F69DEF93.Size = new System.Drawing.Size(60, 23);
		F69DEF93.TabIndex = 1;
		D80D64B6.Location = new System.Drawing.Point(134, 49);
		D80D64B6.Name = "txtTenHanhDong";
		D80D64B6.Size = new System.Drawing.Size(158, 23);
		D80D64B6.TabIndex = 0;
		label13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label13.Location = new System.Drawing.Point(200, 109);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(29, 16);
		label13.TabIndex = 37;
		label13.Text = ">";
		label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(27, 109);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(63, 16);
		label9.TabIndex = 32;
		label9.Text = "Sô\u0301 lươ\u0323ng:";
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
		btnCancel.Location = new System.Drawing.Point(176, 181);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(FC09AC1A);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(69, 181);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(A9B62606);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(326, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(329, 222);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDMoiLikePage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F02CB2B4);
		A9B62606.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)E23F01AD).EndInit();
		((System.ComponentModel.ISupportInitialize)CC843B1E).EndInit();
		((System.ComponentModel.ISupportInitialize)F69DEF93).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
