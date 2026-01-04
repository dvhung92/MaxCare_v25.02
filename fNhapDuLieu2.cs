using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fNhapDuLieu2 : Form
{
	internal string string_0 = "";

	internal Random random_0 = new Random();

	internal bool E52DB18A = false;

	internal IContainer E388608F = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl FAADCF99;

	internal ToolTip toolTip_0;

	internal BunifuCards BA25D786;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button A7A8F18D;

	internal BunifuCustomLabel BD04B3A6;

	internal Button DBA6F09F;

	internal TextBox txtContent;

	internal GroupBox B3876C0A;

	internal GroupBox A5395B25;

	internal DataGridView dtgvDanhSach;

	internal Button btnAdd;

	internal DataGridViewTextBoxColumn cSTT;

	internal DataGridViewTextBoxColumn cName;

	internal DataGridViewButtonColumn cChiTiet;

	internal DataGridViewButtonColumn cSua;

	internal DataGridViewButtonColumn cXoa;

	internal Button btnHuy;

	public fNhapDuLieu2(string F02C549A, string EB0471A6)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		string_0 = F02C549A;
		BD04B3A6.Text = EB0471A6;
	}

	private void F33A7E28()
	{
		GClass18.smethod_0(BD04B3A6);
		GClass18.smethod_0(B3876C0A);
		GClass18.smethod_0(A5395B25);
		foreach (DataGridViewColumn column in dtgvDanhSach.Columns)
		{
			GClass18.D29DD915(column);
		}
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(DBA6F09F);
		GClass18.smethod_0(btnHuy);
	}

	private void D0B60C2F(object sender, EventArgs e)
	{
		GClass6.smethod_28(string_0);
		method_1(string_0);
	}

	private void method_0(int D4A0B7A7)
	{
		txtContent.Lines = File.ReadAllLines(GClass22.smethod_2(dtgvDanhSach, D4A0B7A7, "cName"));
	}

	private void method_1(string AE3ADA1A)
	{
		int num = -1;
		switch (dtgvDanhSach.RowCount)
		{
		default:
			num = dtgvDanhSach.SelectedRows[0].Index;
			break;
		case 1:
			num = 0;
			break;
		case 0:
			break;
		}
		dtgvDanhSach.Rows.Clear();
		List<string> list = GClass6.D32638B4(AE3ADA1A);
		for (int i = 0; i < list.Count; i++)
		{
			dtgvDanhSach.Rows.Add(i + 1, list[i], GClass18.EB2AF72C("Chi tiê\u0301t"), GClass18.EB2AF72C("Sư\u0309a"), GClass18.EB2AF72C("Xo\u0301a"));
		}
		if (num == -1 && dtgvDanhSach.RowCount > 0)
		{
			num = 0;
		}
		else if (num + 1 > dtgvDanhSach.RowCount)
		{
			num = dtgvDanhSach.RowCount - 1;
		}
		if (num == -1)
		{
			txtContent.Text = "";
			return;
		}
		GClass6.smethod_27(dtgvDanhSach);
		dtgvDanhSach.Rows[num].Selected = true;
		method_0(num);
	}

	private void D09ACF9F(object sender, PaintEventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_2(int int_0)
	{
		if (int_0 == 1)
		{
			dtgvDanhSach.Enabled = false;
			btnAdd.Enabled = false;
			DBA6F09F.Enabled = true;
			btnHuy.Enabled = true;
			txtContent.ReadOnly = false;
			txtContent.Focus();
		}
		else
		{
			dtgvDanhSach.Enabled = true;
			btnAdd.Enabled = true;
			DBA6F09F.Enabled = false;
			btnHuy.Enabled = false;
			txtContent.ReadOnly = true;
		}
	}

	private void A482E212(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			string text2;
			do
			{
				text2 = DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss_") + GClass6.smethod_44(3) + ".txt";
			}
			while (File.Exists(text2));
			text = string_0 + "\\" + text2;
			GClass6.FD97998B(text);
			txtContent.Lines = File.ReadAllLines(text);
			dtgvDanhSach.Rows.Add(dtgvDanhSach.RowCount + 1, text, GClass18.EB2AF72C("Chi tiê\u0301t"), GClass18.EB2AF72C("Sư\u0309a"), GClass18.EB2AF72C("Xo\u0301a"));
			GClass6.smethod_27(dtgvDanhSach);
			dtgvDanhSach.Rows[dtgvDanhSach.RowCount - 1].Selected = true;
			method_2(1);
			E52DB18A = true;
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void txtContent_TextChanged(object sender, EventArgs e)
	{
	}

	private void D1968830(object sender, EventArgs e)
	{
	}

	private void dtgvDanhSach_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		string name = dtgvDanhSach.Columns[e.ColumnIndex].Name;
		if (name != "cChiTiet" && name != "cSua" && name != "cXoa")
		{
			dtgvDanhSach.Cursor = Cursors.Default;
		}
		else if (e.RowIndex < dtgvDanhSach.RowCount)
		{
			dtgvDanhSach.Cursor = Cursors.Hand;
		}
	}

	private void dtgvDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView dataGridView = (DataGridView)sender;
		if (!(dataGridView.Columns[e.ColumnIndex] is DataGridViewButtonColumn) || e.RowIndex < 0)
		{
			return;
		}
		switch (dataGridView.Columns[e.ColumnIndex].Name)
		{
		case "cXoa":
			if (GClass24.smethod_0("Bạn có muốn xóa?") == DialogResult.Yes)
			{
				File.Delete(GClass22.smethod_2(dtgvDanhSach, e.RowIndex, "cName"));
				method_1(string_0);
			}
			break;
		case "cSua":
			txtContent.Lines = File.ReadAllLines(GClass22.smethod_2(dtgvDanhSach, e.RowIndex, "cName"));
			E52DB18A = false;
			method_2(1);
			break;
		case "cChiTiet":
			method_0(e.RowIndex);
			break;
		}
	}

	private void DBA6F09F_Click(object sender, EventArgs e)
	{
		try
		{
			string path = dtgvDanhSach.SelectedRows[0].Cells["cName"].Value.ToString();
			GClass6.FD97998B(path);
			if (txtContent.Text.Trim() == "")
			{
				GClass24.A83252B5("Vui lòng nhập nội dung cần lưu!", 3);
			}
			else if (GClass24.smethod_0("Bạn có muốn lưu lại?") == DialogResult.Yes)
			{
				File.WriteAllLines(path, txtContent.Lines);
				GClass24.A83252B5("Lưu thành công!");
				method_2(2);
			}
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void FC224898(object sender, EventArgs e)
	{
		try
		{
			string path = dtgvDanhSach.SelectedRows[0].Cells["cName"].Value.ToString();
			GClass6.FD97998B(path);
			if (GClass24.smethod_0("Bạn có muốn hủy?") == DialogResult.Yes)
			{
				if (E52DB18A)
				{
					File.Delete(path);
				}
				method_2(2);
				method_1(string_0);
			}
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && E388608F != null)
		{
			E388608F.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		E388608F = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		B3876C0A = new System.Windows.Forms.GroupBox();
		dtgvDanhSach = new System.Windows.Forms.DataGridView();
		cSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cChiTiet = new System.Windows.Forms.DataGridViewButtonColumn();
		cSua = new System.Windows.Forms.DataGridViewButtonColumn();
		cXoa = new System.Windows.Forms.DataGridViewButtonColumn();
		btnAdd = new System.Windows.Forms.Button();
		A5395B25 = new System.Windows.Forms.GroupBox();
		txtContent = new System.Windows.Forms.TextBox();
		DBA6F09F = new System.Windows.Forms.Button();
		BA25D786 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		A7A8F18D = new System.Windows.Forms.Button();
		BD04B3A6 = new Bunifu.Framework.UI.BunifuCustomLabel();
		FAADCF99 = new Bunifu.Framework.UI.BunifuDragControl(E388608F);
		toolTip_0 = new System.Windows.Forms.ToolTip(E388608F);
		btnHuy = new System.Windows.Forms.Button();
		panel1.SuspendLayout();
		B3876C0A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvDanhSach).BeginInit();
		A5395B25.SuspendLayout();
		BA25D786.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(425, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B3876C0A);
		panel1.Controls.Add(A5395B25);
		panel1.Controls.Add(BA25D786);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(754, 388);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(D09ACF9F);
		B3876C0A.Controls.Add(dtgvDanhSach);
		B3876C0A.Controls.Add(btnAdd);
		B3876C0A.Location = new System.Drawing.Point(3, 43);
		B3876C0A.Name = "groupBox1";
		B3876C0A.Size = new System.Drawing.Size(284, 339);
		B3876C0A.TabIndex = 50;
		B3876C0A.TabStop = false;
		B3876C0A.Text = " Danh sa\u0301ch nô\u0323i dung";
		dtgvDanhSach.AllowUserToAddRows = false;
		dtgvDanhSach.AllowUserToDeleteRows = false;
		dtgvDanhSach.AllowUserToResizeRows = false;
		dtgvDanhSach.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvDanhSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgvDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvDanhSach.Columns.AddRange(cSTT, cName, cChiTiet, cSua, cXoa);
		dtgvDanhSach.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvDanhSach.Location = new System.Drawing.Point(6, 22);
		dtgvDanhSach.Name = "dtgvDanhSach";
		dtgvDanhSach.RowHeadersVisible = false;
		dtgvDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvDanhSach.Size = new System.Drawing.Size(272, 277);
		dtgvDanhSach.TabIndex = 76;
		dtgvDanhSach.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvDanhSach_CellContentClick);
		dtgvDanhSach.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvDanhSach_CellMouseEnter);
		dtgvDanhSach.MouseHover += new System.EventHandler(D1968830);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		cSTT.DefaultCellStyle = dataGridViewCellStyle2;
		cSTT.HeaderText = "STT";
		cSTT.Name = "cSTT";
		cSTT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cSTT.Width = 40;
		cName.HeaderText = "Tên file";
		cName.Name = "cName";
		cName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cName.Visible = false;
		cChiTiet.HeaderText = "Chi tiê\u0301t";
		cChiTiet.Name = "cChiTiet";
		cChiTiet.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		cChiTiet.Width = 80;
		cSua.HeaderText = "Sư\u0309a";
		cSua.Name = "cSua";
		cSua.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		cSua.Width = 71;
		cXoa.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cXoa.HeaderText = "Xo\u0301a";
		cXoa.Name = "cXoa";
		cXoa.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(186, 303);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(A482E212);
		A5395B25.Controls.Add(txtContent);
		A5395B25.Controls.Add(btnHuy);
		A5395B25.Controls.Add(DBA6F09F);
		A5395B25.Location = new System.Drawing.Point(293, 43);
		A5395B25.Name = "groupBox2";
		A5395B25.Size = new System.Drawing.Size(455, 339);
		A5395B25.TabIndex = 50;
		A5395B25.TabStop = false;
		A5395B25.Text = "Chi tiê\u0301t";
		txtContent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtContent.Location = new System.Drawing.Point(5, 22);
		txtContent.Multiline = true;
		txtContent.Name = "txtContent";
		txtContent.ReadOnly = true;
		txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		txtContent.Size = new System.Drawing.Size(444, 277);
		txtContent.TabIndex = 48;
		txtContent.WordWrap = false;
		txtContent.TextChanged += new System.EventHandler(txtContent_TextChanged);
		DBA6F09F.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		DBA6F09F.Cursor = System.Windows.Forms.Cursors.Hand;
		DBA6F09F.Enabled = false;
		DBA6F09F.FlatAppearance.BorderSize = 0;
		DBA6F09F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DBA6F09F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DBA6F09F.ForeColor = System.Drawing.Color.White;
		DBA6F09F.Location = new System.Drawing.Point(256, 304);
		DBA6F09F.Name = "btnSave";
		DBA6F09F.Size = new System.Drawing.Size(92, 29);
		DBA6F09F.TabIndex = 45;
		DBA6F09F.Text = "Lưu";
		DBA6F09F.UseVisualStyleBackColor = false;
		DBA6F09F.Click += new System.EventHandler(DBA6F09F_Click);
		BA25D786.BackColor = System.Drawing.Color.White;
		BA25D786.BorderRadius = 0;
		BA25D786.BottomSahddow = true;
		BA25D786.color = System.Drawing.Color.SaddleBrown;
		BA25D786.Controls.Add(pnlHeader);
		BA25D786.Dock = System.Windows.Forms.DockStyle.Top;
		BA25D786.LeftSahddow = false;
		BA25D786.Location = new System.Drawing.Point(0, 0);
		BA25D786.Name = "bunifuCards2";
		BA25D786.RightSahddow = true;
		BA25D786.ShadowDepth = 20;
		BA25D786.Size = new System.Drawing.Size(752, 37);
		BA25D786.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(A7A8F18D);
		pnlHeader.Controls.Add(BD04B3A6);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(752, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(721, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		A7A8F18D.Cursor = System.Windows.Forms.Cursors.Hand;
		A7A8F18D.FlatAppearance.BorderSize = 0;
		A7A8F18D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A7A8F18D.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A7A8F18D.ForeColor = System.Drawing.Color.White;
		A7A8F18D.Location = new System.Drawing.Point(899, 1);
		A7A8F18D.Name = "btnMinimize";
		A7A8F18D.Size = new System.Drawing.Size(30, 30);
		A7A8F18D.TabIndex = 9;
		A7A8F18D.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		A7A8F18D.UseVisualStyleBackColor = true;
		BD04B3A6.BackColor = System.Drawing.Color.Transparent;
		BD04B3A6.Cursor = System.Windows.Forms.Cursors.SizeAll;
		BD04B3A6.Dock = System.Windows.Forms.DockStyle.Fill;
		BD04B3A6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BD04B3A6.ForeColor = System.Drawing.Color.Black;
		BD04B3A6.Location = new System.Drawing.Point(0, 0);
		BD04B3A6.Name = "lblTitle";
		BD04B3A6.Size = new System.Drawing.Size(752, 31);
		BD04B3A6.TabIndex = 12;
		BD04B3A6.Text = "Nhập nội dung comment";
		BD04B3A6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FAADCF99.Fixed = true;
		FAADCF99.Horizontal = true;
		FAADCF99.TargetControl = BD04B3A6;
		FAADCF99.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		btnHuy.BackColor = System.Drawing.Color.FromArgb(128, 64, 0);
		btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuy.Enabled = false;
		btnHuy.FlatAppearance.BorderSize = 0;
		btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnHuy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuy.ForeColor = System.Drawing.Color.White;
		btnHuy.Location = new System.Drawing.Point(357, 304);
		btnHuy.Name = "btnHuy";
		btnHuy.Size = new System.Drawing.Size(92, 29);
		btnHuy.TabIndex = 45;
		btnHuy.Text = "Hủy";
		btnHuy.UseVisualStyleBackColor = false;
		btnHuy.Click += new System.EventHandler(FC224898);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(754, 388);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fNhapDuLieu2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(D0B60C2F);
		panel1.ResumeLayout(false);
		B3876C0A.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)dtgvDanhSach).EndInit();
		A5395B25.ResumeLayout(false);
		A5395B25.PerformLayout();
		BA25D786.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
