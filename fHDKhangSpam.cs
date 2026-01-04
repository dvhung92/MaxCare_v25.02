using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKhangSpam : Form
{
	internal GClass8 gclass8_0 = null;

	internal string A7AF9091;

	internal string string_0;

	internal string string_1;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer E410BAB5 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown EF2F9CBC;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label label7;

	internal Label label6;

	internal Label label5;

	internal Label label1;

	internal Button F58826BD;

	internal Button D8A7D187;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button F01FEE2D;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown E027A986;

	internal Label B8AD3713;

	internal Label EA03379C;

	internal Label label4;

	public fHDKhangSpam(string A026E391, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		A7AF9091 = A026E391;
		string_1 = string_2;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDKhangSpam").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDKhangSpam', 'Kháng spam');");
		}
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKhangSpam");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			D8A7D187.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void F4921C08()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label5);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(label6);
		GClass18.smethod_0(D8A7D187);
		GClass18.smethod_0(F58826BD);
	}

	private void fHDKhangSpam_Load(object sender, EventArgs e)
	{
		try
		{
			E027A986.Value = gclass8_0.method_4("nudSoLuongFrom", 3);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 3);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			EF2F9CBC.Value = gclass8_0.method_4("nudDelayTo", 5);
		}
		catch
		{
		}
	}

	private void F01FEE2D_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D8A7D187_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", E027A986.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", EF2F9CBC.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(A7AF9091, text, string_0, text2))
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

	private void F58826BD_Click(object sender, EventArgs e)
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

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && E410BAB5 != null)
		{
			E410BAB5.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		E410BAB5 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDKhangSpam));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(E410BAB5);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(E410BAB5);
		pnlHeader = new System.Windows.Forms.Panel();
		F01FEE2D = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		E027A986 = new System.Windows.Forms.NumericUpDown();
		B8AD3713 = new System.Windows.Forms.Label();
		EA03379C = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		EF2F9CBC = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label7 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		F58826BD = new System.Windows.Forms.Button();
		D8A7D187 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)E027A986).BeginInit();
		((System.ComponentModel.ISupportInitialize)EF2F9CBC).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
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
		bunifuCustomLabel1.Text = "Cấu hình Kháng spam";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(F01FEE2D);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		F01FEE2D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F01FEE2D.Cursor = System.Windows.Forms.Cursors.Hand;
		F01FEE2D.FlatAppearance.BorderSize = 0;
		F01FEE2D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F01FEE2D.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F01FEE2D.ForeColor = System.Drawing.Color.White;
		F01FEE2D.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		F01FEE2D.Location = new System.Drawing.Point(328, 1);
		F01FEE2D.Name = "button1";
		F01FEE2D.Size = new System.Drawing.Size(30, 30);
		F01FEE2D.TabIndex = 77;
		F01FEE2D.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F01FEE2D.UseVisualStyleBackColor = true;
		F01FEE2D.Click += new System.EventHandler(F01FEE2D_Click);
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
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(E027A986);
		panel1.Controls.Add(B8AD3713);
		panel1.Controls.Add(EA03379C);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(EF2F9CBC);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(F58826BD);
		panel1.Controls.Add(D8A7D187);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 158);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		nudSoLuongTo.Location = new System.Drawing.Point(229, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 40;
		E027A986.Location = new System.Drawing.Point(132, 78);
		E027A986.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E027A986.Name = "nudSoLuongFrom";
		E027A986.Size = new System.Drawing.Size(56, 23);
		E027A986.TabIndex = 39;
		B8AD3713.Location = new System.Drawing.Point(194, 80);
		B8AD3713.Name = "label2";
		B8AD3713.Size = new System.Drawing.Size(29, 16);
		B8AD3713.TabIndex = 43;
		B8AD3713.Text = "đê\u0301n";
		B8AD3713.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EA03379C.AutoSize = true;
		EA03379C.Location = new System.Drawing.Point(287, 214);
		EA03379C.Name = "label3";
		EA03379C.Size = new System.Drawing.Size(0, 16);
		EA03379C.TabIndex = 42;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(27, 80);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(63, 16);
		label4.TabIndex = 41;
		label4.Text = "Số lượng:";
		EF2F9CBC.Location = new System.Drawing.Point(229, 242);
		EF2F9CBC.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EF2F9CBC.Name = "nudDelayTo";
		EF2F9CBC.Size = new System.Drawing.Size(56, 23);
		EF2F9CBC.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 242);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label7.Location = new System.Drawing.Point(194, 244);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 38;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(287, 244);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 36;
		label6.Text = "giây";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 244);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 34;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		F58826BD.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F58826BD.BackColor = System.Drawing.Color.Maroon;
		F58826BD.Cursor = System.Windows.Forms.Cursors.Hand;
		F58826BD.FlatAppearance.BorderSize = 0;
		F58826BD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F58826BD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F58826BD.ForeColor = System.Drawing.Color.White;
		F58826BD.Location = new System.Drawing.Point(190, 116);
		F58826BD.Name = "btnCancel";
		F58826BD.Size = new System.Drawing.Size(92, 29);
		F58826BD.TabIndex = 10;
		F58826BD.Text = "Đóng";
		F58826BD.UseVisualStyleBackColor = false;
		F58826BD.Click += new System.EventHandler(F58826BD_Click);
		D8A7D187.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D8A7D187.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		D8A7D187.Cursor = System.Windows.Forms.Cursors.Hand;
		D8A7D187.FlatAppearance.BorderSize = 0;
		D8A7D187.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D8A7D187.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D8A7D187.ForeColor = System.Drawing.Color.White;
		D8A7D187.Location = new System.Drawing.Point(83, 116);
		D8A7D187.Name = "btnAdd";
		D8A7D187.Size = new System.Drawing.Size(92, 29);
		D8A7D187.TabIndex = 9;
		D8A7D187.Text = "Thêm";
		D8A7D187.UseVisualStyleBackColor = false;
		D8A7D187.Click += new System.EventHandler(D8A7D187_Click);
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
		base.ClientSize = new System.Drawing.Size(362, 158);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKhangSpam";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDKhangSpam_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)E027A986).EndInit();
		((System.ComponentModel.ISupportInitialize)EF2F9CBC).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
