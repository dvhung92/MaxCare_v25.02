using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHuongDanRandom : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards D898F12B;

	internal Panel F0B471B9;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip FB19551E;

	internal BunifuCards bunifuCards2;

	internal Panel D8BE2499;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel EAA7450B;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem F333C020;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal DataGridView dgv;

	internal DataGridViewTextBoxColumn D6A9C682;

	internal DataGridViewTextBoxColumn cTuKhoa;

	internal DataGridViewImageColumn cNoiDung;

	public fHuongDanRandom()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_1();
	}

	private void method_0()
	{
		GClass18.smethod_0(EAA7450B);
		foreach (DataGridViewColumn column in dgv.Columns)
		{
			GClass18.D29DD915(column);
		}
	}

	private void method_1()
	{
		new Random();
		dgv.Rows.Add(dgv.RowCount + 1, "[r1]", B912121A.Bitmap_43);
		dgv.Rows.Add(dgv.RowCount + 1, "[r2]", B912121A.Bitmap_44);
		dgv.Rows.Add(dgv.RowCount + 1, "[r3]", B912121A.Bitmap_45);
		dgv.Rows.Add(dgv.RowCount + 1, "[r4]", B912121A.Bitmap_46);
		dgv.Rows.Add(dgv.RowCount + 1, "[r5]", B912121A.Bitmap_47);
		dgv.Rows.Add(dgv.RowCount + 1, "[r6]", B912121A.Bitmap_48);
		dgv.Rows.Add(dgv.RowCount + 1, "[r7]", B912121A.Bitmap_49);
		dgv.Rows.Add(dgv.RowCount + 1, "[r8]", B912121A.Bitmap_50);
		dgv.Rows.Add(dgv.RowCount + 1, "[d]", B912121A.EEBE9B3C);
		dgv.Rows.Add(dgv.RowCount + 1, "[t]", B912121A.B5B76F18);
		dgv.Rows.Add(dgv.RowCount + 1, "[n*]", B912121A.Bitmap_51);
		dgv.Rows.Add(dgv.RowCount + 1, "[s*]", B912121A.Bitmap_52);
		dgv.Rows.Add(dgv.RowCount + 1, "[q***]", B912121A.FB3F203E);
	}

	private void E592B912(object sender, EventArgs e)
	{
	}

	private void F0B471B9_Paint(object sender, PaintEventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		D898F12B = new Bunifu.Framework.UI.BunifuCards();
		F0B471B9 = new System.Windows.Forms.Panel();
		dgv = new System.Windows.Forms.DataGridView();
		D6A9C682 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTuKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cNoiDung = new System.Windows.Forms.DataGridViewImageColumn();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		D8BE2499 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		EAA7450B = new Bunifu.Framework.UI.BunifuCustomLabel();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		F333C020 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FB19551E = new System.Windows.Forms.ToolTip(icontainer_0);
		F0B471B9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
		bunifuCards2.SuspendLayout();
		D8BE2499.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		contextMenuStrip1.SuspendLayout();
		SuspendLayout();
		D898F12B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D898F12B.BackColor = System.Drawing.Color.White;
		D898F12B.BorderRadius = 5;
		D898F12B.BottomSahddow = true;
		D898F12B.color = System.Drawing.Color.SaddleBrown;
		D898F12B.LeftSahddow = false;
		D898F12B.Location = new System.Drawing.Point(0, 0);
		D898F12B.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		D898F12B.Name = "bunifuCards1";
		D898F12B.RightSahddow = true;
		D898F12B.ShadowDepth = 20;
		D898F12B.Size = new System.Drawing.Size(243, 47);
		D898F12B.TabIndex = 12;
		F0B471B9.BackColor = System.Drawing.Color.White;
		F0B471B9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F0B471B9.Controls.Add(dgv);
		F0B471B9.Controls.Add(bunifuCards2);
		F0B471B9.Dock = System.Windows.Forms.DockStyle.Fill;
		F0B471B9.Location = new System.Drawing.Point(0, 0);
		F0B471B9.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F0B471B9.Name = "panel1";
		F0B471B9.Size = new System.Drawing.Size(572, 503);
		F0B471B9.TabIndex = 37;
		F0B471B9.Paint += new System.Windows.Forms.PaintEventHandler(F0B471B9_Paint);
		dgv.AllowUserToAddRows = false;
		dgv.AllowUserToDeleteRows = false;
		dgv.AllowUserToResizeRows = false;
		dgv.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
		dgv.BackgroundColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgv.Columns.AddRange(D6A9C682, cTuKhoa, cNoiDung);
		dgv.Location = new System.Drawing.Point(11, 43);
		dgv.Name = "dgv";
		dgv.ReadOnly = true;
		dgv.RowHeadersVisible = false;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
		dgv.RowsDefaultCellStyle = dataGridViewCellStyle2;
		dgv.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dgv.Size = new System.Drawing.Size(547, 447);
		dgv.TabIndex = 75;
		D6A9C682.HeaderText = "STT";
		D6A9C682.Name = "cSTT";
		D6A9C682.ReadOnly = true;
		D6A9C682.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		D6A9C682.Width = 40;
		cTuKhoa.HeaderText = "Từ khóa";
		cTuKhoa.Name = "cTuKhoa";
		cTuKhoa.ReadOnly = true;
		cTuKhoa.Width = 80;
		cNoiDung.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cNoiDung.HeaderText = "Nội dung random";
		cNoiDung.Name = "cNoiDung";
		cNoiDung.ReadOnly = true;
		cNoiDung.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		cNoiDung.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(D8BE2499);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(570, 37);
		bunifuCards2.TabIndex = 43;
		D8BE2499.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D8BE2499.BackColor = System.Drawing.Color.White;
		D8BE2499.Controls.Add(button2);
		D8BE2499.Controls.Add(pictureBox1);
		D8BE2499.Controls.Add(btnMinimize);
		D8BE2499.Controls.Add(EAA7450B);
		D8BE2499.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D8BE2499.Location = new System.Drawing.Point(0, 3);
		D8BE2499.Name = "pnlHeader";
		D8BE2499.Size = new System.Drawing.Size(570, 31);
		D8BE2499.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(539, 1);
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
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Location = new System.Drawing.Point(899, 1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		EAA7450B.BackColor = System.Drawing.Color.Transparent;
		EAA7450B.Cursor = System.Windows.Forms.Cursors.SizeAll;
		EAA7450B.Dock = System.Windows.Forms.DockStyle.Fill;
		EAA7450B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EAA7450B.ForeColor = System.Drawing.Color.Black;
		EAA7450B.Location = new System.Drawing.Point(0, 0);
		EAA7450B.Name = "bunifuCustomLabel1";
		EAA7450B.Size = new System.Drawing.Size(570, 31);
		EAA7450B.TabIndex = 12;
		EAA7450B.Text = "Hướng dẫn random nội dung";
		EAA7450B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { F333C020, toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(153, 70);
		F333C020.Name = "thêmMớiToolStripMenuItem";
		F333C020.Size = new System.Drawing.Size(152, 22);
		F333C020.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_0.Text = "Sửa tên chủ đề";
		toolStripMenuItem_1.Name = "xóaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_1.Text = "Xóa chủ đề";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = EAA7450B;
		bunifuDragControl_0.Vertical = true;
		FB19551E.AutomaticDelay = 0;
		FB19551E.AutoPopDelay = 10000;
		FB19551E.InitialDelay = 200;
		FB19551E.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(572, 503);
		base.Controls.Add(F0B471B9);
		base.Controls.Add(D898F12B);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHuongDanRandom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(E592B912);
		F0B471B9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)dgv).EndInit();
		bunifuCards2.ResumeLayout(false);
		D8BE2499.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
