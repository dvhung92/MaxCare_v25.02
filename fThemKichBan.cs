using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fThemKichBan : Form
{
	internal int int_0 = 0;

	internal string string_0 = "";

	internal IContainer F3A07807 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal BunifuCards bunifuCards1;

	internal Panel F8B976A6;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button BEA40ABF;

	internal Label label2;

	internal Button btnCancel;

	internal Button C7BA779E;

	internal TextBox txtTen;

	internal Panel A32C2F9B;

	public fThemKichBan(int A7882FBA, string string_1 = "")
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		int_0 = A7882FBA;
		string_0 = string_1;
		if (A7882FBA == 1)
		{
			bunifuCustomLabel1.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t ki\u0323ch ba\u0309n");
			C7BA779E.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTen.Text = Class144.smethod_0(string_1).Rows[0]["TenKichBan"].ToString();
		}
	}

	private void F2B96184()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(C7BA779E);
		GClass18.smethod_0(btnCancel);
	}

	private void fThemKichBan_Load(object sender, EventArgs e)
	{
	}

	private void FFB40B9A(object sender, EventArgs e)
	{
		Close();
	}

	private void B9A3953C(object sender, EventArgs e)
	{
		string text = txtTen.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ki\u0323ch ba\u0309n!", 2);
		}
		else if (int_0 == 0)
		{
			string text2 = "";
			try
			{
				text2 = GClass28.GClass28_0.method_1("SELECT STT FROM Kich_Ban ORDER BY STT DESC LIMIT 1").Rows[0]["STT"].ToString();
			}
			catch
			{
			}
			text2 = ((text2 == "") ? "1" : (Convert.ToInt32(text2) + 1).ToString());
			if (Class144.smethod_4(text, text2))
			{
				Close();
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
		else if (Class144.BE86BC01(string_0, text))
		{
			Close();
		}
		else
		{
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CB21D43D(object sender, PaintEventArgs e)
	{
		if (A32C2F9B.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, A32C2F9B.ClientSize.Width - num, A32C2F9B.ClientSize.Height - num));
		}
	}

	private void B19CF838(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			B9A3953C(null, null);
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && F3A07807 != null)
		{
			F3A07807.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		F3A07807 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fThemKichBan));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F3A07807);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(F3A07807);
		F8B976A6 = new System.Windows.Forms.Panel();
		BEA40ABF = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		label2 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		C7BA779E = new System.Windows.Forms.Button();
		txtTen = new System.Windows.Forms.TextBox();
		A32C2F9B = new System.Windows.Forms.Panel();
		F8B976A6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(324, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Thêm kịch bản";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = F8B976A6;
		bunifuDragControl_1.Vertical = true;
		F8B976A6.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F8B976A6.BackColor = System.Drawing.Color.White;
		F8B976A6.Controls.Add(BEA40ABF);
		F8B976A6.Controls.Add(pictureBox1);
		F8B976A6.Controls.Add(bunifuCustomLabel1);
		F8B976A6.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F8B976A6.Location = new System.Drawing.Point(1, 3);
		F8B976A6.Name = "pnlHeader";
		F8B976A6.Size = new System.Drawing.Size(324, 31);
		F8B976A6.TabIndex = 9;
		BEA40ABF.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		BEA40ABF.Cursor = System.Windows.Forms.Cursors.Hand;
		BEA40ABF.FlatAppearance.BorderSize = 0;
		BEA40ABF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BEA40ABF.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		BEA40ABF.ForeColor = System.Drawing.Color.White;
		BEA40ABF.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		BEA40ABF.Location = new System.Drawing.Point(293, 1);
		BEA40ABF.Name = "button1";
		BEA40ABF.Size = new System.Drawing.Size(30, 30);
		BEA40ABF.TabIndex = 77;
		BEA40ABF.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		BEA40ABF.UseVisualStyleBackColor = true;
		BEA40ABF.Click += new System.EventHandler(FFB40B9A);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(F8B976A6);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(2, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(327, 37);
		bunifuCards1.TabIndex = 12;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label2.Location = new System.Drawing.Point(32, 55);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(85, 16);
		label2.TabIndex = 24;
		label2.Text = "Tên kịch bản:";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(171, 96);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 2;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		C7BA779E.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C7BA779E.Cursor = System.Windows.Forms.Cursors.Hand;
		C7BA779E.FlatAppearance.BorderSize = 0;
		C7BA779E.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C7BA779E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C7BA779E.ForeColor = System.Drawing.Color.White;
		C7BA779E.Location = new System.Drawing.Point(67, 96);
		C7BA779E.Name = "btnAdd";
		C7BA779E.Size = new System.Drawing.Size(92, 29);
		C7BA779E.TabIndex = 1;
		C7BA779E.Text = "Thêm";
		C7BA779E.UseVisualStyleBackColor = false;
		C7BA779E.Click += new System.EventHandler(B9A3953C);
		txtTen.Location = new System.Drawing.Point(124, 52);
		txtTen.Name = "txtTen";
		txtTen.Size = new System.Drawing.Size(171, 23);
		txtTen.TabIndex = 0;
		txtTen.KeyDown += new System.Windows.Forms.KeyEventHandler(B19CF838);
		A32C2F9B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		A32C2F9B.Dock = System.Windows.Forms.DockStyle.Fill;
		A32C2F9B.Location = new System.Drawing.Point(0, 0);
		A32C2F9B.Name = "panel1";
		A32C2F9B.Size = new System.Drawing.Size(330, 137);
		A32C2F9B.TabIndex = 25;
		A32C2F9B.Paint += new System.Windows.Forms.PaintEventHandler(CB21D43D);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(330, 137);
		base.Controls.Add(label2);
		base.Controls.Add(btnCancel);
		base.Controls.Add(C7BA779E);
		base.Controls.Add(txtTen);
		base.Controls.Add(bunifuCards1);
		base.Controls.Add(A32C2F9B);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fThemKichBan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fThemKichBan_Load);
		F8B976A6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
		PerformLayout();
	}
}
