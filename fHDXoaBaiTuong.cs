using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXoaBaiTuong : Form
{
	internal GClass8 gclass8_0 = null;

	internal string DB8C7A20;

	internal string string_0;

	internal string string_1;

	internal int int_0;

	internal static bool B0B6C630;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl F7B20BBD;

	internal Panel panel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label label7;

	internal Label FA1EF226;

	internal Label label1;

	internal Button E29CE034;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel FFB7B11E;

	internal Button EC22F533;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel D81B7299;

	internal NumericUpDown nudSoLuongBaiTo;

	internal NumericUpDown D2008B01;

	internal Label label8;

	internal Label label3;

	internal CheckBox ckbOnlyDeleteTagPost;

	public fHDXoaBaiTuong(string string_2, int DA0FA88C = 0, string string_3 = "")
	{
		InitializeComponent();
		B0B6C630 = false;
		DB8C7A20 = string_2;
		string_1 = string_3;
		int_0 = DA0FA88C;
		if (Class144.B6210A2D("", "HDXoaBaiTuong").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDXoaBaiTuong', 'Xóa bài trên tươ\u0300ng');");
		}
		string text = "";
		switch (DA0FA88C)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDXoaBaiTuong");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDXoaBaiTuong_Load(object sender, EventArgs e)
	{
		try
		{
			D2008B01.Value = gclass8_0.method_4("nudSoLuongBaiFrom", 3);
			nudSoLuongBaiTo.Value = gclass8_0.method_4("nudSoLuongBaiTo", 3);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			ckbOnlyDeleteTagPost.Checked = gclass8_0.method_5("ckbOnlyDeleteTagPost");
		}
		catch
		{
		}
	}

	private void B59AA519(object sender, EventArgs e)
	{
		Close();
	}

	private void C3006D89(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongBaiFrom", D2008B01.Value);
		gClass.method_6("nudSoLuongBaiTo", nudSoLuongBaiTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("ckbOnlyDeleteTagPost", ckbOnlyDeleteTagPost.Checked);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(DB8C7A20, text, string_0, text2))
				{
					B0B6C630 = true;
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
				B0B6C630 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void E29CE034_Click(object sender, EventArgs e)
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
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		D81B7299 = new Bunifu.Framework.UI.BunifuCustomLabel();
		F7B20BBD = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FFB7B11E = new System.Windows.Forms.Panel();
		EC22F533 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		ckbOnlyDeleteTagPost = new System.Windows.Forms.CheckBox();
		nudSoLuongBaiTo = new System.Windows.Forms.NumericUpDown();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		D2008B01 = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label8 = new System.Windows.Forms.Label();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label7 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		FA1EF226 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		E29CE034 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		FFB7B11E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)D2008B01).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = D81B7299;
		bunifuDragControl_0.Vertical = true;
		D81B7299.BackColor = System.Drawing.Color.Transparent;
		D81B7299.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D81B7299.Dock = System.Windows.Forms.DockStyle.Fill;
		D81B7299.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D81B7299.ForeColor = System.Drawing.Color.Black;
		D81B7299.Location = new System.Drawing.Point(0, 0);
		D81B7299.Name = "bunifuCustomLabel1";
		D81B7299.Size = new System.Drawing.Size(315, 31);
		D81B7299.TabIndex = 12;
		D81B7299.Text = "Cấu hình Xóa bài viết trên tươ\u0300ng";
		D81B7299.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F7B20BBD.Fixed = true;
		F7B20BBD.Horizontal = true;
		F7B20BBD.TargetControl = FFB7B11E;
		F7B20BBD.Vertical = true;
		FFB7B11E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FFB7B11E.BackColor = System.Drawing.Color.White;
		FFB7B11E.Controls.Add(EC22F533);
		FFB7B11E.Controls.Add(pictureBox1);
		FFB7B11E.Controls.Add(D81B7299);
		FFB7B11E.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FFB7B11E.Location = new System.Drawing.Point(0, 3);
		FFB7B11E.Name = "pnlHeader";
		FFB7B11E.Size = new System.Drawing.Size(315, 31);
		FFB7B11E.TabIndex = 9;
		EC22F533.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		EC22F533.Cursor = System.Windows.Forms.Cursors.Hand;
		EC22F533.FlatAppearance.BorderSize = 0;
		EC22F533.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EC22F533.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EC22F533.ForeColor = System.Drawing.Color.White;
		EC22F533.Image = B912121A.FF26B42E;
		EC22F533.Location = new System.Drawing.Point(284, 1);
		EC22F533.Name = "button1";
		EC22F533.Size = new System.Drawing.Size(30, 30);
		EC22F533.TabIndex = 77;
		EC22F533.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		EC22F533.UseVisualStyleBackColor = true;
		EC22F533.Click += new System.EventHandler(B59AA519);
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
		panel1.Controls.Add(ckbOnlyDeleteTagPost);
		panel1.Controls.Add(nudSoLuongBaiTo);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(D2008B01);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(FA1EF226);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(E29CE034);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(318, 204);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		ckbOnlyDeleteTagPost.AutoSize = true;
		ckbOnlyDeleteTagPost.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbOnlyDeleteTagPost.Location = new System.Drawing.Point(132, 135);
		ckbOnlyDeleteTagPost.Name = "ckbOnlyDeleteTagPost";
		ckbOnlyDeleteTagPost.Size = new System.Drawing.Size(160, 20);
		ckbOnlyDeleteTagPost.TabIndex = 39;
		ckbOnlyDeleteTagPost.Text = "Chỉ xóa bài viết gắn thẻ";
		ckbOnlyDeleteTagPost.UseVisualStyleBackColor = true;
		nudSoLuongBaiTo.Location = new System.Drawing.Point(229, 78);
		nudSoLuongBaiTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongBaiTo.Name = "nudSoLuongBaiTo";
		nudSoLuongBaiTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongBaiTo.TabIndex = 4;
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		D2008B01.Location = new System.Drawing.Point(132, 78);
		D2008B01.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D2008B01.Name = "nudSoLuongBaiFrom";
		D2008B01.Size = new System.Drawing.Size(56, 23);
		D2008B01.TabIndex = 3;
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label8.Location = new System.Drawing.Point(194, 80);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(29, 16);
		label8.TabIndex = 38;
		label8.Text = ">";
		label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 38;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(27, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(84, 16);
		label3.TabIndex = 34;
		label3.Text = "Số lượng bài:";
		FA1EF226.AutoSize = true;
		FA1EF226.Location = new System.Drawing.Point(27, 109);
		FA1EF226.Name = "label5";
		FA1EF226.Size = new System.Drawing.Size(87, 16);
		FA1EF226.TabIndex = 34;
		FA1EF226.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		E29CE034.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E29CE034.BackColor = System.Drawing.Color.Maroon;
		E29CE034.Cursor = System.Windows.Forms.Cursors.Hand;
		E29CE034.FlatAppearance.BorderSize = 0;
		E29CE034.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E29CE034.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E29CE034.ForeColor = System.Drawing.Color.White;
		E29CE034.Location = new System.Drawing.Point(167, 165);
		E29CE034.Name = "btnCancel";
		E29CE034.Size = new System.Drawing.Size(92, 29);
		E29CE034.TabIndex = 10;
		E29CE034.Text = "Đóng";
		E29CE034.UseVisualStyleBackColor = false;
		E29CE034.Click += new System.EventHandler(E29CE034_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(60, 165);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C3006D89);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(FFB7B11E);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(315, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(318, 204);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXoaBaiTuong";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDXoaBaiTuong_Load);
		FFB7B11E.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongBaiTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)D2008B01).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
