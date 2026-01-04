using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class CFBEDABF : Form
{
	internal GClass8 gclass8_0 = null;

	internal string ED363520;

	internal string string_0;

	internal string CB2F4E34;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer B08D0A0E = null;

	internal BunifuDragControl A9A25131;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label ABA6490E;

	internal Button B12484B4;

	internal Button B5B2DEA0;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox E32ED102;

	internal BunifuCustomLabel bunifuCustomLabel1;

	public CFBEDABF(string EBAC9D31, int int_1 = 0, string string_1 = "")
	{
		InitializeComponent();
		bool_0 = false;
		ED363520 = EBAC9D31;
		CB2F4E34 = string_1;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Unlock profile";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_1);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			B5B2DEA0.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void E01081AE()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(ABA6490E);
		GClass18.smethod_0(B5B2DEA0);
		GClass18.smethod_0(B12484B4);
	}

	private void CFBEDABF_Load(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B5B2DEA0_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		string text2 = gclass8_0.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(ED363520, text, string_0, text2))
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
			if (Class144.smethod_11(CB2F4E34, text, text2))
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

	private void B12484B4_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B432C0A5(object sender, PaintEventArgs e)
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
		if (A1342C8A && B08D0A0E != null)
		{
			B08D0A0E.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		B08D0A0E = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CFBEDABF));
		A9A25131 = new Bunifu.Framework.UI.BunifuDragControl(B08D0A0E);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(B08D0A0E);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		E32ED102 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		ABA6490E = new System.Windows.Forms.Label();
		B12484B4 = new System.Windows.Forms.Button();
		B5B2DEA0 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E32ED102).BeginInit();
		panel1.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		A9A25131.Fixed = true;
		A9A25131.Horizontal = true;
		A9A25131.TargetControl = bunifuCustomLabel1;
		A9A25131.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Unlock profile";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(E32ED102);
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
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(328, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		E32ED102.Cursor = System.Windows.Forms.Cursors.Default;
		E32ED102.Image = B912121A.D7043492;
		E32ED102.Location = new System.Drawing.Point(3, 2);
		E32ED102.Name = "pictureBox1";
		E32ED102.Size = new System.Drawing.Size(34, 27);
		E32ED102.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		E32ED102.TabIndex = 76;
		E32ED102.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(ABA6490E);
		panel1.Controls.Add(B12484B4);
		panel1.Controls.Add(B5B2DEA0);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 132);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(B432C0A5);
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		ABA6490E.AutoSize = true;
		ABA6490E.Location = new System.Drawing.Point(27, 52);
		ABA6490E.Name = "label1";
		ABA6490E.Size = new System.Drawing.Size(98, 16);
		ABA6490E.TabIndex = 31;
		ABA6490E.Text = "Tên ha\u0300nh đô\u0323ng:";
		B12484B4.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		B12484B4.BackColor = System.Drawing.Color.Maroon;
		B12484B4.Cursor = System.Windows.Forms.Cursors.Hand;
		B12484B4.FlatAppearance.BorderSize = 0;
		B12484B4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B12484B4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B12484B4.ForeColor = System.Drawing.Color.White;
		B12484B4.Location = new System.Drawing.Point(189, 88);
		B12484B4.Name = "btnCancel";
		B12484B4.Size = new System.Drawing.Size(92, 29);
		B12484B4.TabIndex = 10;
		B12484B4.Text = "Đóng";
		B12484B4.UseVisualStyleBackColor = false;
		B12484B4.Click += new System.EventHandler(B12484B4_Click);
		B5B2DEA0.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		B5B2DEA0.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		B5B2DEA0.Cursor = System.Windows.Forms.Cursors.Hand;
		B5B2DEA0.FlatAppearance.BorderSize = 0;
		B5B2DEA0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B5B2DEA0.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B5B2DEA0.ForeColor = System.Drawing.Color.White;
		B5B2DEA0.Location = new System.Drawing.Point(82, 88);
		B5B2DEA0.Name = "btnAdd";
		B5B2DEA0.Size = new System.Drawing.Size(92, 29);
		B5B2DEA0.TabIndex = 9;
		B5B2DEA0.Text = "Thêm";
		B5B2DEA0.UseVisualStyleBackColor = false;
		B5B2DEA0.Click += new System.EventHandler(B5B2DEA0_Click);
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
		base.ClientSize = new System.Drawing.Size(362, 132);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDUnlockProfile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(CFBEDABF_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)E32ED102).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
