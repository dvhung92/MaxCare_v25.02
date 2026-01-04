using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDChangeSoThich : Form
{
	internal GClass8 gclass8_0 = null;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer C91BB52C = null;

	internal BunifuDragControl BD945936;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox A920F981;

	internal Label F9858EB9;

	internal Label label6;

	internal Label E4166429;

	internal Label label1;

	internal Button btnCancel;

	internal Button C012C18D;

	internal BunifuCards ACBCDE81;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel FCBF4C00;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown nudSoLuongFrom;

	internal Label label8;

	internal Label BC0A2011;

	internal Label label3;

	internal RichTextBox txtTuKhoa;

	internal Label D69F3989;

	public fHDChangeSoThich(string string_3, int int_1 = 0, string string_4 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = string_4;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDChangeSoThich").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDChangeSoThich', 'Thay đổi sở thích');");
		}
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDChangeSoThich");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			A920F981.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_4);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			C012C18D.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			A920F981.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(FCBF4C00);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(E4166429);
		GClass18.smethod_0(F9858EB9);
		GClass18.smethod_0(label6);
		GClass18.smethod_0(C012C18D);
		GClass18.smethod_0(btnCancel);
	}

	private void C58B3AAC(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			txtTuKhoa.Text = gclass8_0.method_1("txtTuKhoa");
		}
		catch
		{
		}
		txtTuKhoa_TextChanged(null, null);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D43A590A(object sender, EventArgs e)
	{
		string text = A920F981.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtTuKhoa", txtTuKhoa.Text.Trim());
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

	private void DA318089(object sender, EventArgs e)
	{
		Close();
	}

	private void BD3D8A26(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void txtTuKhoa_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtTuKhoa.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			D69F3989.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch từ khóa ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool AA3F731C)
	{
		if (AA3F731C && C91BB52C != null)
		{
			C91BB52C.Dispose();
		}
		base.Dispose(AA3F731C);
	}

	private void InitializeComponent()
	{
		C91BB52C = new System.ComponentModel.Container();
		BD945936 = new Bunifu.Framework.UI.BunifuDragControl(C91BB52C);
		FCBF4C00 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(C91BB52C);
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		button1 = new System.Windows.Forms.Button();
		panel1 = new System.Windows.Forms.Panel();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		D69F3989 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label8 = new System.Windows.Forms.Label();
		A920F981 = new System.Windows.Forms.TextBox();
		BC0A2011 = new System.Windows.Forms.Label();
		F9858EB9 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		E4166429 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		C012C18D = new System.Windows.Forms.Button();
		ACBCDE81 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		ACBCDE81.SuspendLayout();
		SuspendLayout();
		BD945936.Fixed = true;
		BD945936.Horizontal = true;
		BD945936.TargetControl = FCBF4C00;
		BD945936.Vertical = true;
		FCBF4C00.BackColor = System.Drawing.Color.Transparent;
		FCBF4C00.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FCBF4C00.Dock = System.Windows.Forms.DockStyle.Fill;
		FCBF4C00.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FCBF4C00.ForeColor = System.Drawing.Color.Black;
		FCBF4C00.Location = new System.Drawing.Point(0, 0);
		FCBF4C00.Name = "bunifuCustomLabel1";
		FCBF4C00.Size = new System.Drawing.Size(357, 31);
		FCBF4C00.TabIndex = 12;
		FCBF4C00.Text = "Cấu hình Thay đổi sở thích";
		FCBF4C00.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(FCBF4C00);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(357, 31);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = B912121A.FF26B42E;
		button1.Location = new System.Drawing.Point(324, 5);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(txtTuKhoa);
		panel1.Controls.Add(D69F3989);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(A920F981);
		panel1.Controls.Add(BC0A2011);
		panel1.Controls.Add(F9858EB9);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(E4166429);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(C012C18D);
		panel1.Controls.Add(ACBCDE81);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(359, 418);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(BD3D8A26);
		txtTuKhoa.Location = new System.Drawing.Point(30, 156);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(296, 201);
		txtTuKhoa.TabIndex = 41;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(txtTuKhoa_TextChanged);
		D69F3989.AutoSize = true;
		D69F3989.Location = new System.Drawing.Point(27, 136);
		D69F3989.Name = "label2";
		D69F3989.Size = new System.Drawing.Size(139, 16);
		D69F3989.TabIndex = 43;
		D69F3989.Text = "Danh sa\u0301ch từ khóa (0):";
		nudSoLuongTo.Location = new System.Drawing.Point(216, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 4;
		nudDelayTo.Location = new System.Drawing.Point(216, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 3;
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label8.Location = new System.Drawing.Point(188, 80);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(29, 16);
		label8.TabIndex = 38;
		label8.Text = ">";
		label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A920F981.Location = new System.Drawing.Point(132, 49);
		A920F981.Name = "txtTenHanhDong";
		A920F981.Size = new System.Drawing.Size(194, 23);
		A920F981.TabIndex = 0;
		BC0A2011.AutoSize = true;
		BC0A2011.Location = new System.Drawing.Point(274, 80);
		BC0A2011.Name = "label4";
		BC0A2011.Size = new System.Drawing.Size(51, 16);
		BC0A2011.TabIndex = 36;
		BC0A2011.Text = "sở thích";
		F9858EB9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F9858EB9.Location = new System.Drawing.Point(188, 109);
		F9858EB9.Name = "label7";
		F9858EB9.Size = new System.Drawing.Size(29, 16);
		F9858EB9.TabIndex = 38;
		F9858EB9.Text = ">";
		F9858EB9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(274, 109);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 36;
		label6.Text = "giây";
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(27, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(63, 16);
		label3.TabIndex = 34;
		label3.Text = "Số lượng:";
		E4166429.AutoSize = true;
		E4166429.Location = new System.Drawing.Point(27, 109);
		E4166429.Name = "label5";
		E4166429.Size = new System.Drawing.Size(89, 16);
		E4166429.TabIndex = 34;
		E4166429.Text = "Thơ\u0300i gian chơ\u0300:";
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
		btnCancel.Location = new System.Drawing.Point(183, 376);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(DA318089);
		C012C18D.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C012C18D.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C012C18D.Cursor = System.Windows.Forms.Cursors.Hand;
		C012C18D.FlatAppearance.BorderSize = 0;
		C012C18D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C012C18D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C012C18D.ForeColor = System.Drawing.Color.White;
		C012C18D.Location = new System.Drawing.Point(76, 376);
		C012C18D.Name = "btnAdd";
		C012C18D.Size = new System.Drawing.Size(92, 29);
		C012C18D.TabIndex = 9;
		C012C18D.Text = "Thêm";
		C012C18D.UseVisualStyleBackColor = false;
		C012C18D.Click += new System.EventHandler(D43A590A);
		ACBCDE81.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		ACBCDE81.BackColor = System.Drawing.Color.White;
		ACBCDE81.BorderRadius = 0;
		ACBCDE81.BottomSahddow = true;
		ACBCDE81.color = System.Drawing.Color.DarkViolet;
		ACBCDE81.Controls.Add(button1);
		ACBCDE81.Controls.Add(pnlHeader);
		ACBCDE81.LeftSahddow = false;
		ACBCDE81.Location = new System.Drawing.Point(1, 0);
		ACBCDE81.Name = "bunifuCards1";
		ACBCDE81.RightSahddow = true;
		ACBCDE81.ShadowDepth = 20;
		ACBCDE81.Size = new System.Drawing.Size(357, 37);
		ACBCDE81.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(359, 418);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDChangeSoThich";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(C58B3AAC);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		ACBCDE81.ResumeLayout(false);
		ResumeLayout(false);
	}
}
