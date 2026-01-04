using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fHDHuyLoiMoiKetBan : Form
{
	internal JObject F6912281;

	internal string string_0;

	internal string FBBBDA3A;

	internal string string_1;

	internal int int_0;

	internal static bool E324C68A;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown A88D1406;

	internal TextBox txtTenHanhDong;

	internal Label label3;

	internal Label D5036989;

	internal Label AF841988;

	internal Label label1;

	internal Button B534E5B1;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel C8902B15;

	internal Button button1;

	internal PictureBox B5AF81AF;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown D8965C88;

	internal Label label7;

	internal Label B614DEA6;

	internal Label C68186BC;

	public fHDHuyLoiMoiKetBan(string string_2, int int_1 = 0, string E49F163E = "")
	{
		InitializeComponent();
		E324C68A = false;
		string_0 = string_2;
		string_1 = E49F163E;
		int_0 = int_1;
		string json = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDHuyLoiMoiKetBan");
			json = dataTable2.Rows[0]["CauHinh"].ToString();
			FBBBDA3A = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(E49F163E);
			json = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F6912281 = JObject.Parse(json);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(AF841988);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(D5036989);
		GClass18.smethod_0(C68186BC);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(B614DEA6);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(B534E5B1);
	}

	private void D5B5F4A8(object sender, EventArgs e)
	{
		try
		{
			A88D1406.Value = Convert.ToInt32(F6912281["nudSoLuongFrom"]);
			nudSoLuongTo.Value = Convert.ToInt32(F6912281["nudSoLuongTo"]);
			D8965C88.Value = Convert.ToInt32(F6912281["nudDelayFrom"]);
			nudDelayTo.Value = Convert.ToInt32(F6912281["nudDelayTo"]);
		}
		catch
		{
		}
	}

	private void D206001D(object sender, EventArgs e)
	{
		Close();
	}

	private void C5B63FA3(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", A88D1406.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", D8965C88.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, FBBBDA3A, text2))
				{
					E324C68A = true;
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
				E324C68A = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void B534E5B1_Click(object sender, EventArgs e)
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
		if (A1342C8A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDHuyLoiMoiKetBan));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		C8902B15 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		B5AF81AF = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		D8965C88 = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		B614DEA6 = new System.Windows.Forms.Label();
		C68186BC = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		A88D1406 = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		D5036989 = new System.Windows.Forms.Label();
		AF841988 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		B534E5B1 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C8902B15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B5AF81AF).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)D8965C88).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)A88D1406).BeginInit();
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
		bunifuCustomLabel1.Text = "Cấu hình Hủy lời mời kết bạn";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = C8902B15;
		bunifuDragControl_1.Vertical = true;
		C8902B15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C8902B15.BackColor = System.Drawing.Color.White;
		C8902B15.Controls.Add(button1);
		C8902B15.Controls.Add(B5AF81AF);
		C8902B15.Controls.Add(bunifuCustomLabel1);
		C8902B15.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C8902B15.Location = new System.Drawing.Point(0, 3);
		C8902B15.Name = "pnlHeader";
		C8902B15.Size = new System.Drawing.Size(359, 31);
		C8902B15.TabIndex = 9;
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
		button1.Click += new System.EventHandler(D206001D);
		B5AF81AF.Cursor = System.Windows.Forms.Cursors.Default;
		B5AF81AF.Image = B912121A.D7043492;
		B5AF81AF.Location = new System.Drawing.Point(3, 2);
		B5AF81AF.Name = "pictureBox1";
		B5AF81AF.Size = new System.Drawing.Size(34, 27);
		B5AF81AF.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B5AF81AF.TabIndex = 76;
		B5AF81AF.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(D8965C88);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(B614DEA6);
		panel1.Controls.Add(C68186BC);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(A88D1406);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(D5036989);
		panel1.Controls.Add(AF841988);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(B534E5B1);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 206);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		nudDelayTo.Location = new System.Drawing.Point(223, 112);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		D8965C88.Location = new System.Drawing.Point(132, 112);
		D8965C88.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D8965C88.Name = "nudDelayFrom";
		D8965C88.Size = new System.Drawing.Size(56, 23);
		D8965C88.TabIndex = 3;
		label7.Location = new System.Drawing.Point(191, 114);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B614DEA6.AutoSize = true;
		B614DEA6.Location = new System.Drawing.Point(280, 114);
		B614DEA6.Name = "label6";
		B614DEA6.Size = new System.Drawing.Size(30, 16);
		B614DEA6.TabIndex = 45;
		B614DEA6.Text = "giây";
		C68186BC.AutoSize = true;
		C68186BC.Location = new System.Drawing.Point(27, 114);
		C68186BC.Name = "label5";
		C68186BC.Size = new System.Drawing.Size(89, 16);
		C68186BC.TabIndex = 44;
		C68186BC.Text = "Thơ\u0300i gian chơ\u0300:";
		nudSoLuongTo.Location = new System.Drawing.Point(223, 81);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		A88D1406.Location = new System.Drawing.Point(132, 81);
		A88D1406.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A88D1406.Name = "nudSoLuongFrom";
		A88D1406.Size = new System.Drawing.Size(56, 23);
		A88D1406.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label3.Location = new System.Drawing.Point(191, 83);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = "đê\u0301n";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D5036989.AutoSize = true;
		D5036989.Location = new System.Drawing.Point(280, 83);
		D5036989.Name = "label4";
		D5036989.Size = new System.Drawing.Size(45, 16);
		D5036989.TabIndex = 35;
		D5036989.Text = "lời mời";
		AF841988.AutoSize = true;
		AF841988.Location = new System.Drawing.Point(27, 83);
		AF841988.Name = "label2";
		AF841988.Size = new System.Drawing.Size(63, 16);
		AF841988.TabIndex = 32;
		AF841988.Text = "Sô\u0301 lươ\u0323ng:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		B534E5B1.BackColor = System.Drawing.Color.Maroon;
		B534E5B1.Cursor = System.Windows.Forms.Cursors.Hand;
		B534E5B1.FlatAppearance.BorderSize = 0;
		B534E5B1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B534E5B1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B534E5B1.ForeColor = System.Drawing.Color.White;
		B534E5B1.Location = new System.Drawing.Point(191, 158);
		B534E5B1.Name = "btnCancel";
		B534E5B1.Size = new System.Drawing.Size(92, 29);
		B534E5B1.TabIndex = 7;
		B534E5B1.Text = "Đóng";
		B534E5B1.UseVisualStyleBackColor = false;
		B534E5B1.Click += new System.EventHandler(B534E5B1_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(84, 158);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C5B63FA3);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(C8902B15);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 206);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDHuyLoiMoiKetBan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(D5B5F4A8);
		C8902B15.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B5AF81AF).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)D8965C88).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)A88D1406).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
