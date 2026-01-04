using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKetBanTheoTuKhoa : Form
{
	internal GClass8 B616811F;

	internal string C7A69EBF;

	internal string string_0;

	internal string string_1;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel A6974710;

	internal NumericUpDown DC199536;

	internal NumericUpDown DF9126BC;

	internal TextBox txtTenHanhDong;

	internal Label C185BE34;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button E89C5110;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox EBB07C33;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label A31D4539;

	internal NumericUpDown B1A51B9A;

	internal NumericUpDown nudDelayFrom;

	internal Label A308843B;

	internal Label label5;

	internal RichTextBox AA847394;

	public fHDKetBanTheoTuKhoa(string string_2, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		C7A69EBF = string_2;
		string_1 = string_3;
		int_0 = int_1;
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanTheoTuKhoa");
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			E89C5110.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		B616811F = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void F63E8208(object sender, EventArgs e)
	{
		try
		{
			DF9126BC.Value = B616811F.method_4("nudSoLuongFrom", 1);
			DC199536.Value = B616811F.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = B616811F.method_4("nudDelayFrom", 3);
			B1A51B9A.Value = B616811F.method_4("nudDelayTo", 5);
			AA847394.Text = B616811F.method_1("txtTuKhoa");
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E89C5110_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = AA847394.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p từ khóa!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", DF9126BC.Value);
		gClass.method_6("nudSoLuongTo", DC199536.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", B1A51B9A.Value);
		gClass.method_6("txtTuKhoa", AA847394.Text.Trim());
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(C7A69EBF, text, string_0, text2))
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B0919A81(object sender, PaintEventArgs e)
	{
		if (A6974710.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, A6974710.ClientSize.Width - num, A6974710.ClientSize.Height - num));
		}
	}

	private void F6257A38(object sender, EventArgs e)
	{
		GClass6.D39C10A0(AA847394, A31D4539);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDKetBanTheoTuKhoa));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		EBB07C33 = new System.Windows.Forms.PictureBox();
		A6974710 = new System.Windows.Forms.Panel();
		B1A51B9A = new System.Windows.Forms.NumericUpDown();
		A31D4539 = new System.Windows.Forms.Label();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		A308843B = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		DC199536 = new System.Windows.Forms.NumericUpDown();
		DF9126BC = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		C185BE34 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		E89C5110 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		AA847394 = new System.Windows.Forms.RichTextBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)EBB07C33).BeginInit();
		A6974710.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B1A51B9A).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)DC199536).BeginInit();
		((System.ComponentModel.ISupportInitialize)DF9126BC).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(320, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Kết bạn theo từ khóa";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(EBB07C33);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(320, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(289, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		EBB07C33.Cursor = System.Windows.Forms.Cursors.Default;
		EBB07C33.Image = B912121A.D7043492;
		EBB07C33.Location = new System.Drawing.Point(3, 2);
		EBB07C33.Name = "pictureBox1";
		EBB07C33.Size = new System.Drawing.Size(34, 27);
		EBB07C33.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		EBB07C33.TabIndex = 76;
		EBB07C33.TabStop = false;
		A6974710.BackColor = System.Drawing.Color.White;
		A6974710.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		A6974710.Controls.Add(AA847394);
		A6974710.Controls.Add(B1A51B9A);
		A6974710.Controls.Add(A31D4539);
		A6974710.Controls.Add(nudDelayFrom);
		A6974710.Controls.Add(A308843B);
		A6974710.Controls.Add(label5);
		A6974710.Controls.Add(DC199536);
		A6974710.Controls.Add(DF9126BC);
		A6974710.Controls.Add(txtTenHanhDong);
		A6974710.Controls.Add(C185BE34);
		A6974710.Controls.Add(label2);
		A6974710.Controls.Add(label1);
		A6974710.Controls.Add(btnCancel);
		A6974710.Controls.Add(E89C5110);
		A6974710.Controls.Add(bunifuCards1);
		A6974710.Cursor = System.Windows.Forms.Cursors.Arrow;
		A6974710.Dock = System.Windows.Forms.DockStyle.Fill;
		A6974710.Location = new System.Drawing.Point(0, 0);
		A6974710.Name = "panel1";
		A6974710.Size = new System.Drawing.Size(323, 361);
		A6974710.TabIndex = 0;
		A6974710.Paint += new System.Windows.Forms.PaintEventHandler(B0919A81);
		B1A51B9A.Location = new System.Drawing.Point(229, 107);
		B1A51B9A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B1A51B9A.Name = "nudDelayTo";
		B1A51B9A.Size = new System.Drawing.Size(56, 23);
		B1A51B9A.TabIndex = 4;
		A31D4539.AutoSize = true;
		A31D4539.Location = new System.Drawing.Point(28, 134);
		A31D4539.Name = "lblTuKhoa";
		A31D4539.Size = new System.Drawing.Size(139, 16);
		A31D4539.TabIndex = 0;
		A31D4539.Text = "Danh sa\u0301ch từ khóa (0):";
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		A308843B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A308843B.Location = new System.Drawing.Point(194, 109);
		A308843B.Name = "label7";
		A308843B.Size = new System.Drawing.Size(29, 16);
		A308843B.TabIndex = 46;
		A308843B.Text = ">";
		A308843B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 44;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		DC199536.Location = new System.Drawing.Point(229, 78);
		DC199536.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DC199536.Name = "nudSoLuongTo";
		DC199536.Size = new System.Drawing.Size(56, 23);
		DC199536.TabIndex = 2;
		DF9126BC.Location = new System.Drawing.Point(132, 78);
		DF9126BC.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DF9126BC.Name = "nudSoLuongFrom";
		DF9126BC.Size = new System.Drawing.Size(56, 23);
		DF9126BC.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		C185BE34.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C185BE34.Location = new System.Drawing.Point(194, 80);
		C185BE34.Name = "label3";
		C185BE34.Size = new System.Drawing.Size(29, 16);
		C185BE34.TabIndex = 37;
		C185BE34.Text = ">";
		C185BE34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(88, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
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
		btnCancel.Location = new System.Drawing.Point(167, 319);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		E89C5110.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E89C5110.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		E89C5110.Cursor = System.Windows.Forms.Cursors.Hand;
		E89C5110.FlatAppearance.BorderSize = 0;
		E89C5110.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E89C5110.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E89C5110.ForeColor = System.Drawing.Color.White;
		E89C5110.Location = new System.Drawing.Point(60, 319);
		E89C5110.Name = "btnAdd";
		E89C5110.Size = new System.Drawing.Size(92, 29);
		E89C5110.TabIndex = 6;
		E89C5110.Text = "Thêm";
		E89C5110.UseVisualStyleBackColor = false;
		E89C5110.Click += new System.EventHandler(E89C5110_Click);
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
		bunifuCards1.Size = new System.Drawing.Size(320, 37);
		bunifuCards1.TabIndex = 28;
		AA847394.Location = new System.Drawing.Point(31, 154);
		AA847394.Name = "txtTuKhoa";
		AA847394.Size = new System.Drawing.Size(254, 151);
		AA847394.TabIndex = 47;
		AA847394.Text = "";
		AA847394.WordWrap = false;
		AA847394.TextChanged += new System.EventHandler(F6257A38);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(323, 361);
		base.Controls.Add(A6974710);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKetBanTheoTuKhoa";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F63E8208);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)EBB07C33).EndInit();
		A6974710.ResumeLayout(false);
		A6974710.PerformLayout();
		((System.ComponentModel.ISupportInitialize)B1A51B9A).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)DC199536).EndInit();
		((System.ComponentModel.ISupportInitialize)DF9126BC).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
