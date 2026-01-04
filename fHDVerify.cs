using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDVerify : Form
{
	internal GClass8 gclass8_0 = null;

	internal string string_0;

	internal string DB8A9194;

	internal string DA3D8898;

	internal int int_0;

	internal static bool E586B78D;

	internal IContainer B4A7A801 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel D8914D3E;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button F61DCA2E;

	internal BunifuCards E43C1C9D;

	internal Panel pnlHeader;

	internal Button D18AF2A9;

	internal PictureBox D1AABE01;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ckbUpAvatar;

	internal TextBox txtPath;

	internal TextBox txtApi;

	internal Label F9A8320F;

	public fHDVerify(string string_1, int int_1 = 0, string DB0E530B = "")
	{
		InitializeComponent();
		E586B78D = false;
		string_0 = string_1;
		DA3D8898 = DB0E530B;
		int_0 = int_1;
		if (Class144.B6210A2D("", "fHDVerify").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDVerify', 'Verify Phone');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDVerify");
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			DB8A9194 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(DB0E530B);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			F61DCA2E.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void AB1384A6()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(F61DCA2E);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDVerify_Load(object sender, EventArgs e)
	{
		try
		{
			txtApi.Text = gclass8_0.method_1("txtApi");
			ckbUpAvatar.Checked = gclass8_0.method_5("ckbUpAvatar");
			txtPath.Text = gclass8_0.method_1("txtPath");
		}
		catch
		{
		}
	}

	private void CA006D05(object sender, EventArgs e)
	{
		Close();
	}

	private void B8334B1D(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtApi", txtApi.Text);
		gClass.method_6("ckbUpAvatar", ckbUpAvatar.Checked);
		gClass.method_6("txtPath", txtPath.Text);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, DB8A9194, text2))
				{
					E586B78D = true;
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
			if (Class144.smethod_11(DA3D8898, text, text2))
			{
				E586B78D = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void AAA27511(object sender, EventArgs e)
	{
		Close();
	}

	private void D8914D3E_Paint(object sender, PaintEventArgs e)
	{
		if (D8914D3E.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, D8914D3E.ClientSize.Width - num, D8914D3E.ClientSize.Height - num));
		}
	}

	private void ckbUpAvatar_CheckedChanged(object sender, EventArgs e)
	{
		txtPath.Enabled = ckbUpAvatar.Checked;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && B4A7A801 != null)
		{
			B4A7A801.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		B4A7A801 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDVerify));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(B4A7A801);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(B4A7A801);
		pnlHeader = new System.Windows.Forms.Panel();
		D18AF2A9 = new System.Windows.Forms.Button();
		D1AABE01 = new System.Windows.Forms.PictureBox();
		D8914D3E = new System.Windows.Forms.Panel();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		F61DCA2E = new System.Windows.Forms.Button();
		E43C1C9D = new Bunifu.Framework.UI.BunifuCards();
		F9A8320F = new System.Windows.Forms.Label();
		txtApi = new System.Windows.Forms.TextBox();
		ckbUpAvatar = new System.Windows.Forms.CheckBox();
		txtPath = new System.Windows.Forms.TextBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D1AABE01).BeginInit();
		D8914D3E.SuspendLayout();
		E43C1C9D.SuspendLayout();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(424, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Verify";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(D18AF2A9);
		pnlHeader.Controls.Add(D1AABE01);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(424, 31);
		pnlHeader.TabIndex = 9;
		D18AF2A9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		D18AF2A9.Cursor = System.Windows.Forms.Cursors.Hand;
		D18AF2A9.FlatAppearance.BorderSize = 0;
		D18AF2A9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D18AF2A9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D18AF2A9.ForeColor = System.Drawing.Color.White;
		D18AF2A9.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		D18AF2A9.Location = new System.Drawing.Point(393, 1);
		D18AF2A9.Name = "button1";
		D18AF2A9.Size = new System.Drawing.Size(30, 30);
		D18AF2A9.TabIndex = 77;
		D18AF2A9.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D18AF2A9.UseVisualStyleBackColor = true;
		D18AF2A9.Click += new System.EventHandler(CA006D05);
		D1AABE01.Cursor = System.Windows.Forms.Cursors.Default;
		D1AABE01.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		D1AABE01.Location = new System.Drawing.Point(3, 2);
		D1AABE01.Name = "pictureBox1";
		D1AABE01.Size = new System.Drawing.Size(34, 27);
		D1AABE01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D1AABE01.TabIndex = 76;
		D1AABE01.TabStop = false;
		D8914D3E.BackColor = System.Drawing.Color.White;
		D8914D3E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D8914D3E.Controls.Add(ckbUpAvatar);
		D8914D3E.Controls.Add(txtPath);
		D8914D3E.Controls.Add(txtApi);
		D8914D3E.Controls.Add(txtTenHanhDong);
		D8914D3E.Controls.Add(F9A8320F);
		D8914D3E.Controls.Add(label1);
		D8914D3E.Controls.Add(btnCancel);
		D8914D3E.Controls.Add(F61DCA2E);
		D8914D3E.Controls.Add(E43C1C9D);
		D8914D3E.Cursor = System.Windows.Forms.Cursors.Arrow;
		D8914D3E.Dock = System.Windows.Forms.DockStyle.Fill;
		D8914D3E.Location = new System.Drawing.Point(0, 0);
		D8914D3E.Name = "panel1";
		D8914D3E.Size = new System.Drawing.Size(427, 294);
		D8914D3E.TabIndex = 0;
		D8914D3E.Paint += new System.Windows.Forms.PaintEventHandler(D8914D3E_Paint);
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(274, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(220, 252);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(AAA27511);
		F61DCA2E.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F61DCA2E.Cursor = System.Windows.Forms.Cursors.Hand;
		F61DCA2E.FlatAppearance.BorderSize = 0;
		F61DCA2E.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F61DCA2E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F61DCA2E.ForeColor = System.Drawing.Color.White;
		F61DCA2E.Location = new System.Drawing.Point(113, 252);
		F61DCA2E.Name = "btnAdd";
		F61DCA2E.Size = new System.Drawing.Size(92, 29);
		F61DCA2E.TabIndex = 9;
		F61DCA2E.Text = "Thêm";
		F61DCA2E.UseVisualStyleBackColor = false;
		F61DCA2E.Click += new System.EventHandler(B8334B1D);
		E43C1C9D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E43C1C9D.BackColor = System.Drawing.Color.White;
		E43C1C9D.BorderRadius = 0;
		E43C1C9D.BottomSahddow = true;
		E43C1C9D.color = System.Drawing.Color.DarkViolet;
		E43C1C9D.Controls.Add(pnlHeader);
		E43C1C9D.LeftSahddow = false;
		E43C1C9D.Location = new System.Drawing.Point(1, 0);
		E43C1C9D.Name = "bunifuCards1";
		E43C1C9D.RightSahddow = true;
		E43C1C9D.ShadowDepth = 20;
		E43C1C9D.Size = new System.Drawing.Size(424, 37);
		E43C1C9D.TabIndex = 28;
		F9A8320F.AutoSize = true;
		F9A8320F.Location = new System.Drawing.Point(27, 87);
		F9A8320F.Name = "label2";
		F9A8320F.Size = new System.Drawing.Size(54, 16);
		F9A8320F.TabIndex = 31;
		F9A8320F.Text = "Api sim:";
		txtApi.Location = new System.Drawing.Point(132, 84);
		txtApi.Name = "txtApi";
		txtApi.Size = new System.Drawing.Size(274, 23);
		txtApi.TabIndex = 0;
		ckbUpAvatar.AutoSize = true;
		ckbUpAvatar.Location = new System.Drawing.Point(30, 123);
		ckbUpAvatar.Name = "ckbUpAvatar";
		ckbUpAvatar.Size = new System.Drawing.Size(78, 20);
		ckbUpAvatar.TabIndex = 32;
		ckbUpAvatar.Text = "UpAvatar";
		ckbUpAvatar.UseVisualStyleBackColor = true;
		ckbUpAvatar.CheckedChanged += new System.EventHandler(ckbUpAvatar_CheckedChanged);
		txtPath.Location = new System.Drawing.Point(132, 121);
		txtPath.Name = "txtPath";
		txtPath.Size = new System.Drawing.Size(274, 23);
		txtPath.TabIndex = 0;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(427, 294);
		base.Controls.Add(D8914D3E);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDVerify";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDVerify_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D1AABE01).EndInit();
		D8914D3E.ResumeLayout(false);
		D8914D3E.PerformLayout();
		E43C1C9D.ResumeLayout(false);
		ResumeLayout(false);
	}
}
