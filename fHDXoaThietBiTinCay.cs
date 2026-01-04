using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXoaThietBiTinCay : Form
{
	internal GClass8 DC89FE8A = null;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button E586C4BB;

	internal BunifuCards FFB9B083;

	internal Panel pnlHeader;

	internal Button AC2C0138;

	internal PictureBox FE04198F;

	internal BunifuCustomLabel bunifuCustomLabel1;

	public fHDXoaThietBiTinCay(string string_3, int F9994298 = 0, string F8A1FB94 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = F8A1FB94;
		int_0 = F9994298;
		string text = base.Name.Substring(1);
		string text2 = "Xóa thiết bị tin cậy";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (F9994298)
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
			DataTable dataTable = Class144.D0BE6D3D(F8A1FB94);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			E586C4BB.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		DC89FE8A = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void ED257928()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(E586C4BB);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDXoaThietBiTinCay_Load(object sender, EventArgs e)
	{
	}

	private void AC2C0138_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CF132A33(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		string d9A = DC89FE8A.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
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
			if (Class144.smethod_11(string_2, text, d9A))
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

	private void F1B126B9(object sender, PaintEventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXoaThietBiTinCay));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		AC2C0138 = new System.Windows.Forms.Button();
		FE04198F = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		E586C4BB = new System.Windows.Forms.Button();
		FFB9B083 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FE04198F).BeginInit();
		panel1.SuspendLayout();
		FFB9B083.SuspendLayout();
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
		bunifuCustomLabel1.Text = "Cấu hình Xóa thiết bị tin cậy";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(AC2C0138);
		pnlHeader.Controls.Add(FE04198F);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		AC2C0138.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		AC2C0138.Cursor = System.Windows.Forms.Cursors.Hand;
		AC2C0138.FlatAppearance.BorderSize = 0;
		AC2C0138.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AC2C0138.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AC2C0138.ForeColor = System.Drawing.Color.White;
		AC2C0138.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		AC2C0138.Location = new System.Drawing.Point(328, 1);
		AC2C0138.Name = "button1";
		AC2C0138.Size = new System.Drawing.Size(30, 30);
		AC2C0138.TabIndex = 77;
		AC2C0138.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		AC2C0138.UseVisualStyleBackColor = true;
		AC2C0138.Click += new System.EventHandler(AC2C0138_Click);
		FE04198F.Cursor = System.Windows.Forms.Cursors.Default;
		FE04198F.Image = B912121A.D7043492;
		FE04198F.Location = new System.Drawing.Point(3, 2);
		FE04198F.Name = "pictureBox1";
		FE04198F.Size = new System.Drawing.Size(34, 27);
		FE04198F.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		FE04198F.TabIndex = 76;
		FE04198F.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(E586C4BB);
		panel1.Controls.Add(FFB9B083);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 135);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(F1B126B9);
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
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
		btnCancel.Location = new System.Drawing.Point(189, 91);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		E586C4BB.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E586C4BB.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		E586C4BB.Cursor = System.Windows.Forms.Cursors.Hand;
		E586C4BB.FlatAppearance.BorderSize = 0;
		E586C4BB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E586C4BB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E586C4BB.ForeColor = System.Drawing.Color.White;
		E586C4BB.Location = new System.Drawing.Point(82, 91);
		E586C4BB.Name = "btnAdd";
		E586C4BB.Size = new System.Drawing.Size(92, 29);
		E586C4BB.TabIndex = 9;
		E586C4BB.Text = "Thêm";
		E586C4BB.UseVisualStyleBackColor = false;
		E586C4BB.Click += new System.EventHandler(CF132A33);
		FFB9B083.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FFB9B083.BackColor = System.Drawing.Color.White;
		FFB9B083.BorderRadius = 0;
		FFB9B083.BottomSahddow = true;
		FFB9B083.color = System.Drawing.Color.DarkViolet;
		FFB9B083.Controls.Add(pnlHeader);
		FFB9B083.LeftSahddow = false;
		FFB9B083.Location = new System.Drawing.Point(1, 0);
		FFB9B083.Name = "bunifuCards1";
		FFB9B083.RightSahddow = true;
		FFB9B083.ShadowDepth = 20;
		FFB9B083.Size = new System.Drawing.Size(359, 37);
		FFB9B083.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 135);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXoaThietBiTinCay";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDXoaThietBiTinCay_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)FE04198F).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		FFB9B083.ResumeLayout(false);
		ResumeLayout(false);
	}
}
