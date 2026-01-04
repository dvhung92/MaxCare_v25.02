using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXoaNhatKyHoatDong : Form
{
	internal GClass8 FE96BA9F;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool B123641A;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl B7911639;

	internal Panel D612D985;

	internal NumericUpDown B7AB5432;

	internal TextBox txtTenHanhDong;

	internal Label label4;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox C8271897;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label label6;

	internal Label D323B126;

	internal CheckBox DF245EAF;

	public fHDXoaNhatKyHoatDong(string DF1BA009, int B5AF01B7 = 0, string D73E1C8E = "")
	{
		InitializeComponent();
		B123641A = false;
		string_0 = DF1BA009;
		string_2 = D73E1C8E;
		int_0 = B5AF01B7;
		string text = "";
		if (Class144.B6210A2D("", "HDXoaNhatKyHoatDong").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDXoaNhatKyHoatDong', 'Xóa nhật ký hoạt động');");
		}
		switch (B5AF01B7)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDXoaNhatKyHoatDong");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(D73E1C8E);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		FE96BA9F = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label4);
		GClass18.smethod_0(D323B126);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(label6);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDXoaNhatKyHoatDong_Load(object sender, EventArgs e)
	{
		try
		{
			B7AB5432.Value = FE96BA9F.method_4("nudSoLuong");
			nudDelayFrom.Value = FE96BA9F.method_4("nudDelayFrom");
			nudDelayTo.Value = FE96BA9F.method_4("nudDelayTo");
			DF245EAF.Checked = FE96BA9F.method_5("ckbXoaThangNay");
		}
		catch
		{
		}
	}

	private void E222DC27(object sender, EventArgs e)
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
		gClass.method_6("nudSoLuong", B7AB5432.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("ckbXoaThangNay", DF245EAF.Checked);
		string d9A = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					B123641A = true;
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
				B123641A = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void B0A036B2(object sender, EventArgs e)
	{
		Close();
	}

	private void D612D985_Paint(object sender, PaintEventArgs e)
	{
		if (D612D985.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, D612D985.ClientSize.Width - num, D612D985.ClientSize.Height - num));
		}
	}

	protected override void Dispose(bool D321A933)
	{
		if (D321A933 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(D321A933);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXoaNhatKyHoatDong));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		B7911639 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		C8271897 = new System.Windows.Forms.PictureBox();
		D612D985 = new System.Windows.Forms.Panel();
		DF245EAF = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		D323B126 = new System.Windows.Forms.Label();
		B7AB5432 = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C8271897).BeginInit();
		D612D985.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)B7AB5432).BeginInit();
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
		bunifuCustomLabel1.Text = "Cấu hình Xóa nhật ký hoạt động";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B7911639.Fixed = true;
		B7911639.Horizontal = true;
		B7911639.TargetControl = pnlHeader;
		B7911639.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(C8271897);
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
		button1.Click += new System.EventHandler(E222DC27);
		C8271897.Cursor = System.Windows.Forms.Cursors.Default;
		C8271897.Image = B912121A.D7043492;
		C8271897.Location = new System.Drawing.Point(3, 2);
		C8271897.Name = "pictureBox1";
		C8271897.Size = new System.Drawing.Size(34, 27);
		C8271897.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		C8271897.TabIndex = 76;
		C8271897.TabStop = false;
		D612D985.BackColor = System.Drawing.Color.White;
		D612D985.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D612D985.Controls.Add(DF245EAF);
		D612D985.Controls.Add(nudDelayTo);
		D612D985.Controls.Add(nudDelayFrom);
		D612D985.Controls.Add(label7);
		D612D985.Controls.Add(label6);
		D612D985.Controls.Add(D323B126);
		D612D985.Controls.Add(B7AB5432);
		D612D985.Controls.Add(txtTenHanhDong);
		D612D985.Controls.Add(label4);
		D612D985.Controls.Add(label2);
		D612D985.Controls.Add(label1);
		D612D985.Controls.Add(btnCancel);
		D612D985.Controls.Add(btnAdd);
		D612D985.Controls.Add(bunifuCards1);
		D612D985.Cursor = System.Windows.Forms.Cursors.Arrow;
		D612D985.Dock = System.Windows.Forms.DockStyle.Fill;
		D612D985.Location = new System.Drawing.Point(0, 0);
		D612D985.Name = "panel1";
		D612D985.Size = new System.Drawing.Size(362, 274);
		D612D985.TabIndex = 0;
		D612D985.Paint += new System.Windows.Forms.PaintEventHandler(D612D985_Paint);
		DF245EAF.AutoSize = true;
		DF245EAF.Location = new System.Drawing.Point(30, 148);
		DF245EAF.Name = "ckbXoaThangNay";
		DF245EAF.Size = new System.Drawing.Size(130, 20);
		DF245EAF.TabIndex = 47;
		DF245EAF.Text = "Xóa tháng hiện tại";
		DF245EAF.UseVisualStyleBackColor = true;
		nudDelayTo.Location = new System.Drawing.Point(229, 112);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 112);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Location = new System.Drawing.Point(194, 114);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(287, 114);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
		D323B126.AutoSize = true;
		D323B126.Location = new System.Drawing.Point(27, 114);
		D323B126.Name = "label5";
		D323B126.Size = new System.Drawing.Size(89, 16);
		D323B126.TabIndex = 44;
		D323B126.Text = "Thơ\u0300i gian chơ\u0300:";
		B7AB5432.Location = new System.Drawing.Point(132, 81);
		B7AB5432.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B7AB5432.Name = "nudSoLuong";
		B7AB5432.Size = new System.Drawing.Size(56, 23);
		B7AB5432.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(194, 83);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(39, 16);
		label4.TabIndex = 35;
		label4.Text = "tháng";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 83);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng:";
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
		btnCancel.Location = new System.Drawing.Point(187, 230);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(B0A036B2);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(80, 230);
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
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 274);
		base.Controls.Add(D612D985);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXoaNhatKyHoatDong";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDXoaNhatKyHoatDong_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)C8271897).EndInit();
		D612D985.ResumeLayout(false);
		D612D985.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)B7AB5432).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
