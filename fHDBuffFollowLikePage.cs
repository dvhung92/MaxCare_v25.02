using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBuffFollowLikePage : Form
{
	internal GClass8 gclass8_0;

	internal string AFADDD9E;

	internal string B39A6612;

	internal string string_0;

	internal int int_0;

	internal static bool F00E2518;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel CC9CF4AB;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label C68E8A3B;

	internal Label D5278898;

	internal Label label1;

	internal Button D68E3E0C;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel AB27D21A;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label label2;

	internal RichTextBox BE397515;

	public fHDBuffFollowLikePage(string string_1, int int_1 = 0, string DE9F8136 = "")
	{
		InitializeComponent();
		F00E2518 = false;
		AFADDD9E = string_1;
		string_0 = DE9F8136;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Like page";
		Class144.smethod_6(text, text2);
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			B39A6612 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(DE9F8136);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void D7A66C0E(object sender, EventArgs e)
	{
		try
		{
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			BE397515.Text = gclass8_0.method_1("txtUid");
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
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
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtUid", BE397515.Text.Trim());
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(AFADDD9E, text, B39A6612, text2))
				{
					F00E2518 = true;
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
				F00E2518 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void EE26D0A8(object sender, EventArgs e)
	{
		Close();
	}

	private void FC100219(object sender, PaintEventArgs e)
	{
		if (CC9CF4AB.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, CC9CF4AB.ClientSize.Width - num, CC9CF4AB.ClientSize.Height - num));
		}
	}

	private void BE397515_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(BE397515, label2);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBuffFollowLikePage));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		AB27D21A = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		CC9CF4AB = new System.Windows.Forms.Panel();
		BE397515 = new System.Windows.Forms.RichTextBox();
		label2 = new System.Windows.Forms.Label();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		C68E8A3B = new System.Windows.Forms.Label();
		D5278898 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		D68E3E0C = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		AB27D21A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		CC9CF4AB.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(315, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Like page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = AB27D21A;
		bunifuDragControl_1.Vertical = true;
		AB27D21A.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AB27D21A.BackColor = System.Drawing.Color.White;
		AB27D21A.Controls.Add(button1);
		AB27D21A.Controls.Add(pictureBox1);
		AB27D21A.Controls.Add(bunifuCustomLabel1);
		AB27D21A.Cursor = System.Windows.Forms.Cursors.SizeAll;
		AB27D21A.Location = new System.Drawing.Point(0, 3);
		AB27D21A.Name = "pnlHeader";
		AB27D21A.Size = new System.Drawing.Size(315, 31);
		AB27D21A.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(284, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		CC9CF4AB.BackColor = System.Drawing.Color.White;
		CC9CF4AB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		CC9CF4AB.Controls.Add(BE397515);
		CC9CF4AB.Controls.Add(label2);
		CC9CF4AB.Controls.Add(nudDelayTo);
		CC9CF4AB.Controls.Add(nudDelayFrom);
		CC9CF4AB.Controls.Add(txtTenHanhDong);
		CC9CF4AB.Controls.Add(C68E8A3B);
		CC9CF4AB.Controls.Add(D5278898);
		CC9CF4AB.Controls.Add(label1);
		CC9CF4AB.Controls.Add(D68E3E0C);
		CC9CF4AB.Controls.Add(btnAdd);
		CC9CF4AB.Controls.Add(bunifuCards1);
		CC9CF4AB.Cursor = System.Windows.Forms.Cursors.Arrow;
		CC9CF4AB.Dock = System.Windows.Forms.DockStyle.Fill;
		CC9CF4AB.Location = new System.Drawing.Point(0, 0);
		CC9CF4AB.Name = "panel1";
		CC9CF4AB.Size = new System.Drawing.Size(318, 327);
		CC9CF4AB.TabIndex = 0;
		CC9CF4AB.Paint += new System.Windows.Forms.PaintEventHandler(FC100219);
		BE397515.Location = new System.Drawing.Point(31, 124);
		BE397515.Name = "txtUid";
		BE397515.Size = new System.Drawing.Size(253, 146);
		BE397515.TabIndex = 50;
		BE397515.Text = "";
		BE397515.TextChanged += new System.EventHandler(BE397515_TextChanged);
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 104);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(140, 16);
		label2.TabIndex = 40;
		label2.Text = "Nhập danh sách ID (0):";
		nudDelayTo.Location = new System.Drawing.Point(228, 78);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(131, 78);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		txtTenHanhDong.Location = new System.Drawing.Point(131, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		C68E8A3B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C68E8A3B.Location = new System.Drawing.Point(193, 80);
		C68E8A3B.Name = "label7";
		C68E8A3B.Size = new System.Drawing.Size(29, 16);
		C68E8A3B.TabIndex = 38;
		C68E8A3B.Text = ">";
		C68E8A3B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D5278898.AutoSize = true;
		D5278898.Location = new System.Drawing.Point(27, 80);
		D5278898.Name = "label5";
		D5278898.Size = new System.Drawing.Size(87, 16);
		D5278898.TabIndex = 34;
		D5278898.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		D68E3E0C.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D68E3E0C.BackColor = System.Drawing.Color.Maroon;
		D68E3E0C.Cursor = System.Windows.Forms.Cursors.Hand;
		D68E3E0C.FlatAppearance.BorderSize = 0;
		D68E3E0C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D68E3E0C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D68E3E0C.ForeColor = System.Drawing.Color.White;
		D68E3E0C.Location = new System.Drawing.Point(167, 285);
		D68E3E0C.Name = "btnCancel";
		D68E3E0C.Size = new System.Drawing.Size(92, 29);
		D68E3E0C.TabIndex = 10;
		D68E3E0C.Text = "Đóng";
		D68E3E0C.UseVisualStyleBackColor = false;
		D68E3E0C.Click += new System.EventHandler(EE26D0A8);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(60, 285);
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
		bunifuCards1.Controls.Add(AB27D21A);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(315, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(318, 327);
		base.Controls.Add(CC9CF4AB);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBuffFollowLikePage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(D7A66C0E);
		AB27D21A.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		CC9CF4AB.ResumeLayout(false);
		CC9CF4AB.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
