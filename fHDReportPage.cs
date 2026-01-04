using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDReportPage : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown C6B85698;

	internal TextBox E00AE9A2;

	internal Label label3;

	internal Label label2;

	internal Label label1;

	internal Button D52B6618;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button AA8F4897;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown B2187289;

	internal NumericUpDown D28C2B0B;

	internal Label label7;

	internal Label label5;

	internal Label lblId;

	internal RichTextBox F83BE99C;

	public fHDReportPage(string string_3, int int_1 = 0, string EE82362B = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = EE82362B;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Report page";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			E00AE9A2.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(EE82362B);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			E00AE9A2.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void EB2D748A(object sender, EventArgs e)
	{
		try
		{
			C6B85698.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			D28C2B0B.Value = gclass8_0.method_4("nudDelayFrom", 10);
			B2187289.Value = gclass8_0.method_4("nudDelayTo", 15);
			F83BE99C.Text = gclass8_0.method_1("txtId");
		}
		catch
		{
		}
	}

	private void AA8F4897_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = E00AE9A2.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", C6B85698.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", D28C2B0B.Value);
		gClass.method_6("nudDelayTo", B2187289.Value);
		gClass.method_6("txtId", F83BE99C.Text);
		string d9A = gClass.method_10();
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

	private void D52B6618_Click(object sender, EventArgs e)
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

	private void F83BE99C_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(F83BE99C, lblId);
	}

	protected override void Dispose(bool CFBF4388)
	{
		if (CFBF4388 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(CFBF4388);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDReportPage));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		AA8F4897 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		lblId = new System.Windows.Forms.Label();
		F83BE99C = new System.Windows.Forms.RichTextBox();
		B2187289 = new System.Windows.Forms.NumericUpDown();
		D28C2B0B = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		C6B85698 = new System.Windows.Forms.NumericUpDown();
		E00AE9A2 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		D52B6618 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B2187289).BeginInit();
		((System.ComponentModel.ISupportInitialize)D28C2B0B).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)C6B85698).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(314, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Report page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(AA8F4897);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(314, 31);
		pnlHeader.TabIndex = 9;
		AA8F4897.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		AA8F4897.Cursor = System.Windows.Forms.Cursors.Hand;
		AA8F4897.FlatAppearance.BorderSize = 0;
		AA8F4897.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AA8F4897.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AA8F4897.ForeColor = System.Drawing.Color.White;
		AA8F4897.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		AA8F4897.Location = new System.Drawing.Point(283, 1);
		AA8F4897.Name = "button1";
		AA8F4897.Size = new System.Drawing.Size(30, 30);
		AA8F4897.TabIndex = 77;
		AA8F4897.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		AA8F4897.UseVisualStyleBackColor = true;
		AA8F4897.Click += new System.EventHandler(AA8F4897_Click);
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
		panel1.Controls.Add(lblId);
		panel1.Controls.Add(F83BE99C);
		panel1.Controls.Add(B2187289);
		panel1.Controls.Add(D28C2B0B);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(C6B85698);
		panel1.Controls.Add(E00AE9A2);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(D52B6618);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(317, 347);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		lblId.AutoSize = true;
		lblId.Location = new System.Drawing.Point(27, 77);
		lblId.Name = "lblId";
		lblId.Size = new System.Drawing.Size(193, 16);
		lblId.TabIndex = 49;
		lblId.Text = "Danh sách Id hoặc link page (0):";
		F83BE99C.Location = new System.Drawing.Point(30, 96);
		F83BE99C.Name = "txtId";
		F83BE99C.Size = new System.Drawing.Size(255, 195);
		F83BE99C.TabIndex = 48;
		F83BE99C.Text = "";
		F83BE99C.WordWrap = false;
		F83BE99C.TextChanged += new System.EventHandler(F83BE99C_TextChanged);
		B2187289.Location = new System.Drawing.Point(229, 135);
		B2187289.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B2187289.Name = "nudDelayTo";
		B2187289.Size = new System.Drawing.Size(56, 23);
		B2187289.TabIndex = 4;
		B2187289.Visible = false;
		D28C2B0B.Location = new System.Drawing.Point(132, 135);
		D28C2B0B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D28C2B0B.Name = "nudDelayFrom";
		D28C2B0B.Size = new System.Drawing.Size(56, 23);
		D28C2B0B.TabIndex = 3;
		D28C2B0B.Visible = false;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 137);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label7.Visible = false;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 137);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 44;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label5.Visible = false;
		nudSoLuongTo.Location = new System.Drawing.Point(229, 106);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		nudSoLuongTo.Visible = false;
		C6B85698.Location = new System.Drawing.Point(132, 106);
		C6B85698.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		C6B85698.Name = "nudSoLuongFrom";
		C6B85698.Size = new System.Drawing.Size(56, 23);
		C6B85698.TabIndex = 1;
		C6B85698.Visible = false;
		E00AE9A2.Location = new System.Drawing.Point(132, 49);
		E00AE9A2.Name = "txtTenHanhDong";
		E00AE9A2.Size = new System.Drawing.Size(153, 23);
		E00AE9A2.TabIndex = 0;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 108);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Visible = false;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 108);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng:";
		label2.Visible = false;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		D52B6618.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D52B6618.BackColor = System.Drawing.Color.Maroon;
		D52B6618.Cursor = System.Windows.Forms.Cursors.Hand;
		D52B6618.FlatAppearance.BorderSize = 0;
		D52B6618.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D52B6618.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D52B6618.ForeColor = System.Drawing.Color.White;
		D52B6618.Location = new System.Drawing.Point(164, 304);
		D52B6618.Name = "btnCancel";
		D52B6618.Size = new System.Drawing.Size(92, 29);
		D52B6618.TabIndex = 7;
		D52B6618.Text = "Đóng";
		D52B6618.UseVisualStyleBackColor = false;
		D52B6618.Click += new System.EventHandler(D52B6618_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(57, 304);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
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
		bunifuCards1.Size = new System.Drawing.Size(314, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(317, 347);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDReportPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(EB2D748A);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)B2187289).EndInit();
		((System.ComponentModel.ISupportInitialize)D28C2B0B).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)C6B85698).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
