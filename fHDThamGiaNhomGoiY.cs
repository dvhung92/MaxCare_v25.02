using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDThamGiaNhomGoiY : Form
{
	internal GClass8 B33F04A0;

	internal string DDB9E231;

	internal string string_0;

	internal string string_1;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer F3A67686 = null;

	internal BunifuDragControl DC223C14;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown EEBD5491;

	internal NumericUpDown DE27CE10;

	internal TextBox AF047C30;

	internal Label DC3C8896;

	internal Label label2;

	internal Label F6A5DE31;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox D510B7BD;

	internal BunifuCustomLabel E39F9B2D;

	internal NumericUpDown D9BB5510;

	internal NumericUpDown EC8298B2;

	internal Label AF9BD333;

	internal Label label5;

	internal ToolTip toolTip_0;

	internal CheckBox BDB6A4A5;

	internal Panel plTuDongTraLoiCauHoi;

	internal ComboBox A10F9A1F;

	internal Label label8;

	internal RichTextBox txtCauTraLoi;

	internal Label lblCauTraLoi;

	public fHDThamGiaNhomGoiY(string string_2, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		DDB9E231 = string_2;
		string_1 = string_3;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDThamGiaNhomGoiY").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDThamGiaNhomGoiY', 'Tham gia nhóm gợi ý');");
		}
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDThamGiaNhomGoiY");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			AF047C30.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			AF047C30.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		B33F04A0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void F0B791AB(object sender, EventArgs e)
	{
		try
		{
			DE27CE10.Value = B33F04A0.method_4("nudSoLuongFrom", 3);
			EEBD5491.Value = B33F04A0.method_4("nudSoLuongTo", 5);
			EC8298B2.Value = B33F04A0.method_4("nudDelayFrom", 3);
			D9BB5510.Value = B33F04A0.method_4("nudDelayTo", 5);
			BDB6A4A5.Checked = B33F04A0.method_5("ckbTuDongTraLoiCauHoi");
			txtCauTraLoi.Text = B33F04A0.method_1("txtCauTraLoi");
		}
		catch
		{
		}
		BAB9DB8B();
	}

	private void BAB9DB8B()
	{
		BDB6A4A5_CheckedChanged(null, null);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BE19E116(object sender, EventArgs e)
	{
		string text = AF047C30.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (BDB6A4A5.Checked)
		{
			List<string> list_ = txtCauTraLoi.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			if (list_.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách câu trả lời!", 3);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", DE27CE10.Value);
		gClass.method_6("nudSoLuongTo", EEBD5491.Value);
		gClass.method_6("nudDelayFrom", EC8298B2.Value);
		gClass.method_6("nudDelayTo", D9BB5510.Value);
		gClass.method_6("ckbTuDongTraLoiCauHoi", BDB6A4A5.Checked);
		gClass.method_6("txtCauTraLoi", txtCauTraLoi.Text.Trim());
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(DDB9E231, text, string_0, text2))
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

	private void BDB6A4A5_CheckedChanged(object sender, EventArgs e)
	{
		plTuDongTraLoiCauHoi.Enabled = BDB6A4A5.Checked;
	}

	private void txtCauTraLoi_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtCauTraLoi, lblCauTraLoi);
	}

	protected override void Dispose(bool E28C3B36)
	{
		if (E28C3B36 && F3A67686 != null)
		{
			F3A67686.Dispose();
		}
		base.Dispose(E28C3B36);
	}

	private void InitializeComponent()
	{
		F3A67686 = new System.ComponentModel.Container();
		DC223C14 = new Bunifu.Framework.UI.BunifuDragControl(F3A67686);
		E39F9B2D = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F3A67686);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		D510B7BD = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		BDB6A4A5 = new System.Windows.Forms.CheckBox();
		D9BB5510 = new System.Windows.Forms.NumericUpDown();
		EC8298B2 = new System.Windows.Forms.NumericUpDown();
		AF9BD333 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		EEBD5491 = new System.Windows.Forms.NumericUpDown();
		DE27CE10 = new System.Windows.Forms.NumericUpDown();
		AF047C30 = new System.Windows.Forms.TextBox();
		DC3C8896 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		F6A5DE31 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(F3A67686);
		plTuDongTraLoiCauHoi = new System.Windows.Forms.Panel();
		A10F9A1F = new System.Windows.Forms.ComboBox();
		label8 = new System.Windows.Forms.Label();
		txtCauTraLoi = new System.Windows.Forms.RichTextBox();
		lblCauTraLoi = new System.Windows.Forms.Label();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D510B7BD).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D9BB5510).BeginInit();
		((System.ComponentModel.ISupportInitialize)EC8298B2).BeginInit();
		((System.ComponentModel.ISupportInitialize)EEBD5491).BeginInit();
		((System.ComponentModel.ISupportInitialize)DE27CE10).BeginInit();
		bunifuCards1.SuspendLayout();
		plTuDongTraLoiCauHoi.SuspendLayout();
		SuspendLayout();
		DC223C14.Fixed = true;
		DC223C14.Horizontal = true;
		DC223C14.TargetControl = E39F9B2D;
		DC223C14.Vertical = true;
		E39F9B2D.BackColor = System.Drawing.Color.Transparent;
		E39F9B2D.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E39F9B2D.Dock = System.Windows.Forms.DockStyle.Fill;
		E39F9B2D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E39F9B2D.ForeColor = System.Drawing.Color.Black;
		E39F9B2D.Location = new System.Drawing.Point(0, 0);
		E39F9B2D.Name = "bunifuCustomLabel1";
		E39F9B2D.Size = new System.Drawing.Size(317, 31);
		E39F9B2D.TabIndex = 12;
		E39F9B2D.Text = "Cấu hình Tham gia nhóm gợi ý";
		E39F9B2D.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(D510B7BD);
		pnlHeader.Controls.Add(E39F9B2D);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(317, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = B912121A.FF26B42E;
		button1.Location = new System.Drawing.Point(286, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		D510B7BD.Cursor = System.Windows.Forms.Cursors.Default;
		D510B7BD.Image = B912121A.D7043492;
		D510B7BD.Location = new System.Drawing.Point(3, 2);
		D510B7BD.Name = "pictureBox1";
		D510B7BD.Size = new System.Drawing.Size(34, 27);
		D510B7BD.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D510B7BD.TabIndex = 76;
		D510B7BD.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(plTuDongTraLoiCauHoi);
		panel1.Controls.Add(BDB6A4A5);
		panel1.Controls.Add(D9BB5510);
		panel1.Controls.Add(EC8298B2);
		panel1.Controls.Add(AF9BD333);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(EEBD5491);
		panel1.Controls.Add(DE27CE10);
		panel1.Controls.Add(AF047C30);
		panel1.Controls.Add(DC3C8896);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(F6A5DE31);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(320, 370);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		BDB6A4A5.AutoSize = true;
		BDB6A4A5.Cursor = System.Windows.Forms.Cursors.Hand;
		BDB6A4A5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BDB6A4A5.Location = new System.Drawing.Point(30, 136);
		BDB6A4A5.Name = "ckbTuDongTraLoiCauHoi";
		BDB6A4A5.Size = new System.Drawing.Size(156, 20);
		BDB6A4A5.TabIndex = 115;
		BDB6A4A5.Text = "Tự động trả lời câu hỏi";
		BDB6A4A5.UseVisualStyleBackColor = true;
		BDB6A4A5.CheckedChanged += new System.EventHandler(BDB6A4A5_CheckedChanged);
		D9BB5510.Location = new System.Drawing.Point(229, 107);
		D9BB5510.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D9BB5510.Name = "nudDelayTo";
		D9BB5510.Size = new System.Drawing.Size(56, 23);
		D9BB5510.TabIndex = 4;
		EC8298B2.Location = new System.Drawing.Point(132, 107);
		EC8298B2.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EC8298B2.Name = "nudDelayFrom";
		EC8298B2.Size = new System.Drawing.Size(56, 23);
		EC8298B2.TabIndex = 3;
		AF9BD333.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AF9BD333.Location = new System.Drawing.Point(194, 109);
		AF9BD333.Name = "label7";
		AF9BD333.Size = new System.Drawing.Size(29, 16);
		AF9BD333.TabIndex = 46;
		AF9BD333.Text = ">";
		AF9BD333.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		EEBD5491.Location = new System.Drawing.Point(229, 78);
		EEBD5491.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EEBD5491.Name = "nudSoLuongTo";
		EEBD5491.Size = new System.Drawing.Size(56, 23);
		EEBD5491.TabIndex = 2;
		DE27CE10.Location = new System.Drawing.Point(132, 78);
		DE27CE10.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DE27CE10.Name = "nudSoLuongFrom";
		DE27CE10.Size = new System.Drawing.Size(56, 23);
		DE27CE10.TabIndex = 1;
		AF047C30.Location = new System.Drawing.Point(132, 49);
		AF047C30.Name = "txtTenHanhDong";
		AF047C30.Size = new System.Drawing.Size(153, 23);
		AF047C30.TabIndex = 0;
		DC3C8896.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DC3C8896.Location = new System.Drawing.Point(194, 80);
		DC3C8896.Name = "label3";
		DC3C8896.Size = new System.Drawing.Size(29, 16);
		DC3C8896.TabIndex = 37;
		DC3C8896.Text = ">";
		DC3C8896.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(99, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng nhóm:";
		F6A5DE31.AutoSize = true;
		F6A5DE31.Location = new System.Drawing.Point(27, 52);
		F6A5DE31.Name = "label1";
		F6A5DE31.Size = new System.Drawing.Size(98, 16);
		F6A5DE31.TabIndex = 31;
		F6A5DE31.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(170, 327);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(63, 327);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(BE19E116);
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
		bunifuCards1.Size = new System.Drawing.Size(317, 37);
		bunifuCards1.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		plTuDongTraLoiCauHoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuDongTraLoiCauHoi.Controls.Add(A10F9A1F);
		plTuDongTraLoiCauHoi.Controls.Add(label8);
		plTuDongTraLoiCauHoi.Controls.Add(txtCauTraLoi);
		plTuDongTraLoiCauHoi.Controls.Add(lblCauTraLoi);
		plTuDongTraLoiCauHoi.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plTuDongTraLoiCauHoi.Location = new System.Drawing.Point(51, 158);
		plTuDongTraLoiCauHoi.Name = "plTuDongTraLoiCauHoi";
		plTuDongTraLoiCauHoi.Size = new System.Drawing.Size(234, 155);
		plTuDongTraLoiCauHoi.TabIndex = 117;
		A10F9A1F.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A10F9A1F.Cursor = System.Windows.Forms.Cursors.Hand;
		A10F9A1F.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A10F9A1F.FormattingEnabled = true;
		A10F9A1F.Location = new System.Drawing.Point(73, 159);
		A10F9A1F.Name = "cbbCauTraLoi";
		A10F9A1F.Size = new System.Drawing.Size(154, 24);
		A10F9A1F.TabIndex = 4;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(3, 152);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 3;
		label8.Text = "Tùy chọn:";
		txtCauTraLoi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtCauTraLoi.Location = new System.Drawing.Point(4, 22);
		txtCauTraLoi.Name = "txtCauTraLoi";
		txtCauTraLoi.Size = new System.Drawing.Size(225, 128);
		txtCauTraLoi.TabIndex = 2;
		txtCauTraLoi.Text = "";
		txtCauTraLoi.TextChanged += new System.EventHandler(txtCauTraLoi_TextChanged);
		lblCauTraLoi.AutoSize = true;
		lblCauTraLoi.Location = new System.Drawing.Point(1, 3);
		lblCauTraLoi.Name = "lblCauTraLoi";
		lblCauTraLoi.Size = new System.Drawing.Size(153, 16);
		lblCauTraLoi.TabIndex = 0;
		lblCauTraLoi.Text = "Danh sách câu trả lời (0):";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(320, 370);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDThamGiaNhomGoiY";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = " ";
		base.Load += new System.EventHandler(F0B791AB);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D510B7BD).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D9BB5510).EndInit();
		((System.ComponentModel.ISupportInitialize)EC8298B2).EndInit();
		((System.ComponentModel.ISupportInitialize)EEBD5491).EndInit();
		((System.ComponentModel.ISupportInitialize)DE27CE10).EndInit();
		bunifuCards1.ResumeLayout(false);
		plTuDongTraLoiCauHoi.ResumeLayout(false);
		plTuDongTraLoiCauHoi.PerformLayout();
		ResumeLayout(false);
	}
}
