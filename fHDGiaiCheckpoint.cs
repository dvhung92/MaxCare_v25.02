using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDGiaiCheckpoint : Form
{
	internal GClass8 gclass8_0;

	internal string C4181226;

	internal string C927C18C;

	internal string string_0;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl F60EBE82;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox D5893A1A;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ckbCaptcha;

	internal TextBox txtImage;

	internal CheckBox D49997B7;

	internal TextBox txtPhone;

	internal CheckBox ckbPhone;

	internal TextBox txtCaptcha;

	public fHDGiaiCheckpoint(string A32AB38D, int int_1 = 0, string string_1 = "")
	{
		InitializeComponent();
		bool_0 = false;
		C4181226 = A32AB38D;
		string_0 = string_1;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDGiaiCheckpoint").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDGiaiCheckpoint', 'Giải checkpoint');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDGiaiCheckpoint");
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			C927C18C = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_1);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void CEB5248D()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void A18F8AB7(object sender, EventArgs e)
	{
		try
		{
			ckbCaptcha.Checked = gclass8_0.method_5("ckbCaptcha");
			txtCaptcha.Text = gclass8_0.method_1("txtCaptcha");
			ckbPhone.Checked = gclass8_0.method_5("ckbPhone");
			txtPhone.Text = gclass8_0.method_1("txtPhone");
			D49997B7.Checked = gclass8_0.method_5("ckbImage");
			txtImage.Text = gclass8_0.method_1("txtImage");
		}
		catch
		{
		}
		C13CE61A();
	}

	private void CEA613BA(object sender, EventArgs e)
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
		gClass.method_6("ckbCaptcha", ckbCaptcha.Checked);
		gClass.method_6("txtCaptcha", txtCaptcha.Text);
		gClass.method_6("ckbPhone", ckbPhone.Checked);
		gClass.method_6("txtPhone", txtPhone.Text);
		gClass.method_6("ckbImage", D49997B7.Checked);
		gClass.method_6("txtImage", txtImage.Text);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(C4181226, text, C927C18C, text2))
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
			if (Class144.smethod_11(string_0, text, text2))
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

	private void C13CE61A()
	{
		ckbCaptcha_CheckedChanged(null, null);
		ckbPhone_CheckedChanged(null, null);
		D49997B7_CheckedChanged(null, null);
	}

	private void C13B4F3E(object sender, EventArgs e)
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

	private void ckbCaptcha_CheckedChanged(object sender, EventArgs e)
	{
		txtCaptcha.Enabled = ckbCaptcha.Checked;
	}

	private void ckbPhone_CheckedChanged(object sender, EventArgs e)
	{
		txtPhone.Enabled = ckbPhone.Checked;
	}

	private void D49997B7_CheckedChanged(object sender, EventArgs e)
	{
		txtImage.Enabled = D49997B7.Checked;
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
		F60EBE82 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		D5893A1A = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		txtImage = new System.Windows.Forms.TextBox();
		D49997B7 = new System.Windows.Forms.CheckBox();
		txtPhone = new System.Windows.Forms.TextBox();
		ckbPhone = new System.Windows.Forms.CheckBox();
		txtCaptcha = new System.Windows.Forms.TextBox();
		ckbCaptcha = new System.Windows.Forms.CheckBox();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D5893A1A).BeginInit();
		panel1.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		F60EBE82.Fixed = true;
		F60EBE82.Horizontal = true;
		F60EBE82.TargetControl = bunifuCustomLabel1;
		F60EBE82.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Giải Checkpoint";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(D5893A1A);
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
		button1.Image = B912121A.ABAADE0C;
		button1.Location = new System.Drawing.Point(328, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(CEA613BA);
		D5893A1A.Cursor = System.Windows.Forms.Cursors.Default;
		D5893A1A.Image = B912121A.D7043492;
		D5893A1A.Location = new System.Drawing.Point(3, 2);
		D5893A1A.Name = "pictureBox1";
		D5893A1A.Size = new System.Drawing.Size(34, 27);
		D5893A1A.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D5893A1A.TabIndex = 76;
		D5893A1A.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(txtImage);
		panel1.Controls.Add(D49997B7);
		panel1.Controls.Add(txtPhone);
		panel1.Controls.Add(ckbPhone);
		panel1.Controls.Add(txtCaptcha);
		panel1.Controls.Add(ckbCaptcha);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 222);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		txtImage.Location = new System.Drawing.Point(122, 138);
		txtImage.Name = "txtImage";
		txtImage.Size = new System.Drawing.Size(220, 23);
		txtImage.TabIndex = 37;
		D49997B7.AutoSize = true;
		D49997B7.Location = new System.Drawing.Point(20, 140);
		D49997B7.Name = "ckbImage";
		D49997B7.Size = new System.Drawing.Size(72, 20);
		D49997B7.TabIndex = 36;
		D49997B7.Text = "Up ảnh:";
		D49997B7.UseVisualStyleBackColor = true;
		D49997B7.CheckedChanged += new System.EventHandler(D49997B7_CheckedChanged);
		txtPhone.Location = new System.Drawing.Point(122, 109);
		txtPhone.Name = "txtPhone";
		txtPhone.Size = new System.Drawing.Size(220, 23);
		txtPhone.TabIndex = 35;
		ckbPhone.AutoSize = true;
		ckbPhone.Location = new System.Drawing.Point(20, 111);
		ckbPhone.Name = "ckbPhone";
		ckbPhone.Size = new System.Drawing.Size(94, 20);
		ckbPhone.TabIndex = 34;
		ckbPhone.Text = "Thêm SĐT:";
		ckbPhone.UseVisualStyleBackColor = true;
		ckbPhone.CheckedChanged += new System.EventHandler(ckbPhone_CheckedChanged);
		txtCaptcha.Location = new System.Drawing.Point(122, 80);
		txtCaptcha.Name = "txtCaptcha";
		txtCaptcha.Size = new System.Drawing.Size(220, 23);
		txtCaptcha.TabIndex = 33;
		ckbCaptcha.AutoSize = true;
		ckbCaptcha.Location = new System.Drawing.Point(20, 82);
		ckbCaptcha.Name = "ckbCaptcha";
		ckbCaptcha.Size = new System.Drawing.Size(101, 20);
		ckbCaptcha.TabIndex = 32;
		ckbCaptcha.Text = "Giải captcha:";
		ckbCaptcha.UseVisualStyleBackColor = true;
		ckbCaptcha.CheckedChanged += new System.EventHandler(ckbCaptcha_CheckedChanged);
		txtTenHanhDong.Location = new System.Drawing.Point(122, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(220, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(17, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(99, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(191, 180);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(C13B4F3E);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(84, 180);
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
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 222);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDGiaiCheckpoint";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(A18F8AB7);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D5893A1A).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
