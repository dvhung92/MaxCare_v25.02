using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fDanhSachChuDe : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F026C0A1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip EDA9EAB2;

	internal GroupBox groupBox2;

	internal DataGridView dgvChuDe;

	internal Label B98C1095;

	internal Label D2B38FB2;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal DataGridViewTextBoxColumn B4162518;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem B734D094;

	internal ToolStripMenuItem toolStripMenuItem_2;

	public fDanhSachChuDe()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		CD2FB702();
	}

	private void CD2FB702()
	{
		List<string> list = C68154AC.A514A039();
		for (int i = 0; i < list.Count; i++)
		{
			dgvChuDe.Rows.Add(i + 1, list[i]);
		}
		B98C1095.Text = list.Count().ToString();
	}

	private void E6AB5EB8(object sender, EventArgs e)
	{
		Close();
	}

	private void E3147107(object sender, PaintEventArgs e)
	{
	}

	private void D383F0B2(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fThemChuDe());
		dgvChuDe.Rows.Clear();
		CD2FB702();
	}

	private void C29444A1(object sender, EventArgs e)
	{
		string string_ = dgvChuDe.SelectedRows[0].Cells[1].Value.ToString();
		GClass6.smethod_29(new fSuaChuDe(string_));
		dgvChuDe.Rows.Clear();
		CD2FB702();
	}

	private void B39387B0(object sender, EventArgs e)
	{
	}

	private void B98C1095_Click(object sender, EventArgs e)
	{
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void D6B83C31(object sender, EventArgs e)
	{
	}

	private void D6A098BD(object sender, PopupEventArgs e)
	{
	}

	private void B734D094_Click(object sender, EventArgs e)
	{
		if (GClass24.smethod_0("Bạn có muốn xóa chủ đề này không?") == DialogResult.Yes)
		{
			string string_ = dgvChuDe.SelectedRows[0].Cells[1].Value.ToString();
			C68154AC.smethod_20(string_);
			C68154AC.D432E6A0(string_);
			dgvChuDe.Rows.Clear();
			CD2FB702();
		}
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		dgvChuDe.Rows.Clear();
		CD2FB702();
	}

	private void dgvChuDe_Click(object sender, EventArgs e)
	{
	}

	private void BABB0F1B(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void fDanhSachChuDe_Load(object sender, EventArgs e)
	{
	}

	private void EB028537(object sender, EventArgs e)
	{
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
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F026C0A1 = new System.Windows.Forms.Panel();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		groupBox2 = new System.Windows.Forms.GroupBox();
		B98C1095 = new System.Windows.Forms.Label();
		D2B38FB2 = new System.Windows.Forms.Label();
		dgvChuDe = new System.Windows.Forms.DataGridView();
		B4162518 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		B734D094 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		EDA9EAB2 = new System.Windows.Forms.ToolTip(icontainer_0);
		F026C0A1.SuspendLayout();
		bunifuCards2.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dgvChuDe).BeginInit();
		contextMenuStrip1.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(0, 47);
		bunifuCards1.TabIndex = 12;
		F026C0A1.BackColor = System.Drawing.Color.White;
		F026C0A1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F026C0A1.Controls.Add(bunifuCards2);
		F026C0A1.Controls.Add(groupBox2);
		F026C0A1.Dock = System.Windows.Forms.DockStyle.Fill;
		F026C0A1.Location = new System.Drawing.Point(0, 0);
		F026C0A1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F026C0A1.Name = "panel1";
		F026C0A1.Size = new System.Drawing.Size(329, 317);
		F026C0A1.TabIndex = 37;
		F026C0A1.Paint += new System.Windows.Forms.PaintEventHandler(E3147107);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(pnlHeader);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(327, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(327, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.Bitmap_68;
		button2.Location = new System.Drawing.Point(296, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(D383F0B2);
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
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(327, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Danh sách chủ đề";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		groupBox2.BackColor = System.Drawing.Color.White;
		groupBox2.Controls.Add(B98C1095);
		groupBox2.Controls.Add(D2B38FB2);
		groupBox2.Controls.Add(dgvChuDe);
		groupBox2.Location = new System.Drawing.Point(6, 40);
		groupBox2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
		groupBox2.Name = "groupBox2";
		groupBox2.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
		groupBox2.Size = new System.Drawing.Size(311, 269);
		groupBox2.TabIndex = 41;
		groupBox2.TabStop = false;
		groupBox2.Text = "Danh sách chủ đề";
		groupBox2.Enter += new System.EventHandler(EB028537);
		B98C1095.AutoSize = true;
		B98C1095.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		B98C1095.ForeColor = System.Drawing.Color.Blue;
		B98C1095.Location = new System.Drawing.Point(273, 248);
		B98C1095.Name = "lblCountChuDe";
		B98C1095.Size = new System.Drawing.Size(16, 16);
		B98C1095.TabIndex = 78;
		B98C1095.Text = "0";
		B98C1095.Click += new System.EventHandler(B98C1095_Click);
		D2B38FB2.AutoSize = true;
		D2B38FB2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		D2B38FB2.Location = new System.Drawing.Point(231, 248);
		D2B38FB2.Name = "label7";
		D2B38FB2.Size = new System.Drawing.Size(44, 16);
		D2B38FB2.TabIndex = 79;
		D2B38FB2.Text = "Tổng:";
		D2B38FB2.Click += new System.EventHandler(B39387B0);
		dgvChuDe.AllowUserToAddRows = false;
		dgvChuDe.AllowUserToDeleteRows = false;
		dgvChuDe.AllowUserToResizeRows = false;
		dgvChuDe.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dgvChuDe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dgvChuDe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgvChuDe.Columns.AddRange(B4162518, dataGridViewTextBoxColumn4);
		dgvChuDe.ContextMenuStrip = contextMenuStrip1;
		dgvChuDe.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dgvChuDe.Location = new System.Drawing.Point(9, 23);
		dgvChuDe.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		dgvChuDe.MultiSelect = false;
		dgvChuDe.Name = "dgvChuDe";
		dgvChuDe.RowHeadersVisible = false;
		dgvChuDe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dgvChuDe.Size = new System.Drawing.Size(293, 221);
		dgvChuDe.TabIndex = 76;
		dgvChuDe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(BABB0F1B);
		dgvChuDe.Click += new System.EventHandler(dgvChuDe_Click);
		B4162518.HeaderText = "STT";
		B4162518.Name = "dataGridViewTextBoxColumn1";
		B4162518.Width = 35;
		dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewTextBoxColumn4.HeaderText = "Tên chủ đề";
		dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { toolStripMenuItem_0, toolStripMenuItem_1, B734D094, toolStripMenuItem_2 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(179, 92);
		toolStripMenuItem_0.Name = "thêmMớiToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem_0.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Click += new System.EventHandler(toolStripMenuItem_0_Click);
		toolStripMenuItem_1.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem_1.Text = "Sửa tên chủ đề";
		toolStripMenuItem_1.Click += new System.EventHandler(C29444A1);
		B734D094.Name = "xóaToolStripMenuItem";
		B734D094.Size = new System.Drawing.Size(178, 22);
		B734D094.Text = "Xóa chủ đề";
		B734D094.Click += new System.EventHandler(B734D094_Click);
		toolStripMenuItem_2.Name = "tảiLạiToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem_2.Text = "Làm mới danh sách";
		toolStripMenuItem_2.Click += new System.EventHandler(toolStripMenuItem_2_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		EDA9EAB2.AutomaticDelay = 0;
		EDA9EAB2.AutoPopDelay = 10000;
		EDA9EAB2.InitialDelay = 200;
		EDA9EAB2.ReshowDelay = 40;
		EDA9EAB2.Popup += new System.Windows.Forms.PopupEventHandler(D6A098BD);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(329, 317);
		base.Controls.Add(F026C0A1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fDanhSachChuDe";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fDanhSachChuDe_Load);
		F026C0A1.ResumeLayout(false);
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		groupBox2.ResumeLayout(false);
		groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dgvChuDe).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
