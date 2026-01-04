using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChiTietBaiViet : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards E71D33B1;

	internal Panel panel1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip CE8C5015;

	internal BunifuCards E02BE5AE;

	internal Panel B49F4B26;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button FB17CC94;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem C70F4F0B;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal Label lblNanh;

	internal DataGridView D9106B35;

	internal DataGridViewTextBoxColumn EBA07405;

	internal TextBox txtChuDe;

	internal Label label5;

	internal TextBox txtConten;

	internal Label label4;

	internal Label label2;

	internal TextBox txtName;

	public fChiTietBaiViet(int int_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		List<F6970D08> list = C68154AC.C5A15FB2(int_0.ToString());
		foreach (F6970D08 item in list)
		{
			txtChuDe.Text = item.String_0;
			txtName.Text = item.F0BE8C03;
			txtConten.Text = item.String_2;
			string[] array = item.E087CA09.Split('|');
			lblNanh.Text = "Ảnh (" + (array.Length - 1) + "):";
			item.String_1.Split('|');
			for (int i = 0; i < array.Length - 1; i++)
			{
				D9106B35.Rows.Add(array[i]);
			}
		}
	}

	private void method_0(object sender, EventArgs e)
	{
		Close();
	}

	private void fChiTietBaiViet_Load(object sender, EventArgs e)
	{
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void D692A625(object sender, EventArgs e)
	{
		Close();
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void CB9BD5BF(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			Process.Start(D9106B35.SelectedRows[0].Cells[0].Value.ToString());
		}
		catch (Exception)
		{
			GClass24.A83252B5("Link ảnh không tồn tại!");
		}
	}

	private void CCA6B58C(object sender, EventArgs e)
	{
	}

	private void method_3(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void D9106B35_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
		E71D33B1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		lblNanh = new System.Windows.Forms.Label();
		E02BE5AE = new Bunifu.Framework.UI.BunifuCards();
		B49F4B26 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		FB17CC94 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		D9106B35 = new System.Windows.Forms.DataGridView();
		EBA07405 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		txtChuDe = new System.Windows.Forms.TextBox();
		label5 = new System.Windows.Forms.Label();
		txtConten = new System.Windows.Forms.TextBox();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		txtName = new System.Windows.Forms.TextBox();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		C70F4F0B = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		CE8C5015 = new System.Windows.Forms.ToolTip(icontainer_0);
		panel1.SuspendLayout();
		E02BE5AE.SuspendLayout();
		B49F4B26.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)D9106B35).BeginInit();
		contextMenuStrip1.SuspendLayout();
		SuspendLayout();
		E71D33B1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E71D33B1.BackColor = System.Drawing.Color.White;
		E71D33B1.BorderRadius = 5;
		E71D33B1.BottomSahddow = true;
		E71D33B1.color = System.Drawing.Color.SaddleBrown;
		E71D33B1.LeftSahddow = false;
		E71D33B1.Location = new System.Drawing.Point(0, 0);
		E71D33B1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		E71D33B1.Name = "bunifuCards1";
		E71D33B1.RightSahddow = true;
		E71D33B1.ShadowDepth = 20;
		E71D33B1.Size = new System.Drawing.Size(36, 47);
		E71D33B1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(lblNanh);
		panel1.Controls.Add(E02BE5AE);
		panel1.Controls.Add(D9106B35);
		panel1.Controls.Add(txtChuDe);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(txtConten);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(txtName);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(365, 342);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		lblNanh.AutoSize = true;
		lblNanh.Location = new System.Drawing.Point(6, 100);
		lblNanh.Name = "lblNanh";
		lblNanh.Size = new System.Drawing.Size(56, 16);
		lblNanh.TabIndex = 50;
		lblNanh.Text = "Ảnh (0):";
		lblNanh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E02BE5AE.BackColor = System.Drawing.Color.White;
		E02BE5AE.BorderRadius = 0;
		E02BE5AE.BottomSahddow = true;
		E02BE5AE.color = System.Drawing.Color.SaddleBrown;
		E02BE5AE.Controls.Add(B49F4B26);
		E02BE5AE.Dock = System.Windows.Forms.DockStyle.Top;
		E02BE5AE.LeftSahddow = false;
		E02BE5AE.Location = new System.Drawing.Point(0, 0);
		E02BE5AE.Name = "bunifuCards2";
		E02BE5AE.RightSahddow = true;
		E02BE5AE.ShadowDepth = 20;
		E02BE5AE.Size = new System.Drawing.Size(363, 37);
		E02BE5AE.TabIndex = 43;
		B49F4B26.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B49F4B26.BackColor = System.Drawing.Color.White;
		B49F4B26.Controls.Add(button2);
		B49F4B26.Controls.Add(pictureBox1);
		B49F4B26.Controls.Add(FB17CC94);
		B49F4B26.Controls.Add(bunifuCustomLabel1);
		B49F4B26.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B49F4B26.Location = new System.Drawing.Point(0, 3);
		B49F4B26.Name = "pnlHeader";
		B49F4B26.Size = new System.Drawing.Size(363, 31);
		B49F4B26.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(332, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(D692A625);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		FB17CC94.Cursor = System.Windows.Forms.Cursors.Hand;
		FB17CC94.FlatAppearance.BorderSize = 0;
		FB17CC94.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FB17CC94.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		FB17CC94.ForeColor = System.Drawing.Color.White;
		FB17CC94.Location = new System.Drawing.Point(899, 1);
		FB17CC94.Name = "btnMinimize";
		FB17CC94.Size = new System.Drawing.Size(30, 30);
		FB17CC94.TabIndex = 9;
		FB17CC94.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		FB17CC94.UseVisualStyleBackColor = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(363, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Chi tiết bài viết";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D9106B35.AllowUserToAddRows = false;
		D9106B35.AllowUserToDeleteRows = false;
		D9106B35.AllowUserToResizeColumns = false;
		D9106B35.AllowUserToResizeRows = false;
		D9106B35.BackgroundColor = System.Drawing.Color.White;
		D9106B35.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		D9106B35.ColumnHeadersVisible = false;
		D9106B35.Columns.AddRange(EBA07405);
		D9106B35.Cursor = System.Windows.Forms.Cursors.Hand;
		D9106B35.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		D9106B35.Location = new System.Drawing.Point(85, 97);
		D9106B35.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		D9106B35.Name = "dgvPic";
		D9106B35.RowHeadersVisible = false;
		D9106B35.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		D9106B35.Size = new System.Drawing.Size(270, 76);
		D9106B35.TabIndex = 42;
		D9106B35.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(D9106B35_CellContentClick);
		D9106B35.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(CB9BD5BF);
		EBA07405.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		EBA07405.DataPropertyName = "Day";
		EBA07405.FillWeight = 57.38708f;
		EBA07405.HeaderText = "Đường dẫn";
		EBA07405.Name = "dataGridViewTextBoxColumn4";
		txtChuDe.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtChuDe.Location = new System.Drawing.Point(85, 41);
		txtChuDe.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		txtChuDe.Name = "txtChuDe";
		txtChuDe.ReadOnly = true;
		txtChuDe.Size = new System.Drawing.Size(270, 23);
		txtChuDe.TabIndex = 46;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(6, 72);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(56, 16);
		label5.TabIndex = 44;
		label5.Text = "Tiêu đề:";
		label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		txtConten.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtConten.Location = new System.Drawing.Point(85, 181);
		txtConten.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		txtConten.Multiline = true;
		txtConten.Name = "txtConten";
		txtConten.ReadOnly = true;
		txtConten.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		txtConten.Size = new System.Drawing.Size(270, 149);
		txtConten.TabIndex = 48;
		txtConten.WordWrap = false;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.SystemColors.ControlText;
		label4.Location = new System.Drawing.Point(6, 44);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(53, 16);
		label4.TabIndex = 43;
		label4.Text = "Chủ đề:";
		label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(6, 184);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 45;
		label2.Text = "Nội dung:";
		label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		txtName.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtName.Location = new System.Drawing.Point(85, 69);
		txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		txtName.Name = "txtName";
		txtName.ReadOnly = true;
		txtName.Size = new System.Drawing.Size(270, 23);
		txtName.TabIndex = 47;
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { C70F4F0B, toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(153, 70);
		C70F4F0B.Name = "thêmMớiToolStripMenuItem";
		C70F4F0B.Size = new System.Drawing.Size(152, 22);
		C70F4F0B.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_0.Text = "Sửa tên chủ đề";
		toolStripMenuItem_1.Name = "xóaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_1.Text = "Xóa chủ đề";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		CE8C5015.AutomaticDelay = 0;
		CE8C5015.AutoPopDelay = 10000;
		CE8C5015.InitialDelay = 200;
		CE8C5015.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(365, 342);
		base.Controls.Add(panel1);
		base.Controls.Add(E71D33B1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fChiTietBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fChiTietBaiViet_Load);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		E02BE5AE.ResumeLayout(false);
		B49F4B26.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)D9106B35).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
