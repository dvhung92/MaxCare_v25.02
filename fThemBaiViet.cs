using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fThemBaiViet : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards C910F1B5;

	internal Panel panel1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip toolTip_0;

	internal ContextMenuStrip A393C4BE;

	internal ToolStripMenuItem A8299CAB;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal Button D0BA529E;

	internal Label label1;

	internal ComboBox cbbChuDe;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel CDBA9690;

	internal DataGridView dgvPic;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	internal TextBox txtName;

	internal Label label2;

	internal Label label5;

	internal Button btnCancel;

	internal Button ECA7E18A;

	internal Label DAAD819D;

	internal Button metroButton3;

	internal Button B324388D;

	internal RichTextBox txtConten;

	internal Label C38E8F0E;

	public fThemBaiViet(int int_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_0();
		cbbChuDe.SelectedIndex = int_0;
	}

	private void method_0()
	{
		List<string> list = C68154AC.A514A039();
		for (int i = 0; i < list.Count; i++)
		{
			cbbChuDe.Items.Add(list[i]);
		}
		try
		{
			cbbChuDe.SelectedIndex = 0;
		}
		catch
		{
		}
	}

	private void method_1(object sender, EventArgs e)
	{
		Close();
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void A4962D9C(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fDanhSachChuDe());
		cbbChuDe.Items.Clear();
		method_0();
	}

	private void B324388D_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
		openFileDialog.FilterIndex = 0;
		openFileDialog.Multiselect = true;
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			string[] fileNames = openFileDialog.FileNames;
			for (int i = 0; i < fileNames.Length; i++)
			{
				dgvPic.Rows.Add(fileNames[i]);
			}
			DAAD819D.Text = "Ảnh (" + dgvPic.Rows.Count + "):";
		}
	}

	private void metroButton3_Click(object sender, EventArgs e)
	{
		foreach (DataGridViewRow selectedRow in dgvPic.SelectedRows)
		{
			dgvPic.Rows.RemoveAt(selectedRow.Index);
		}
		DAAD819D.Text = "Ảnh (" + dgvPic.Rows.Count + "):";
	}

	private void ECA7E18A_Click(object sender, EventArgs e)
	{
		if (txtName.Text != "")
		{
			string text = "";
			if (dgvPic.Rows.Count != 0)
			{
				for (int i = 0; i < dgvPic.Rows.Count; i++)
				{
					text = text + dgvPic.Rows[i].Cells[0].Value.ToString() + "|";
				}
			}
			string string_ = "";
			string f7B = cbbChuDe.SelectedItem.ToString();
			F6970D08 b11A8A1B = new F6970D08
			{
				F0BE8C03 = txtName.Text,
				E087CA09 = text,
				String_1 = string_,
				ED343212 = DateTime.Now.ToString("dd/MM/yyyy"),
				String_2 = txtConten.Text
			};
			C68154AC.E035E9AB(f7B, b11A8A1B);
			DialogResult dialogResult = GClass24.smethod_0("Thêm thành công. Bạn muốn có muốn đóng cửa sổ không?");
			if (dialogResult == DialogResult.Yes)
			{
				Close();
			}
		}
		else
		{
			GClass24.A83252B5("Chưa nhập tiêu đề!", 2);
		}
	}

	private void FE9ABD8C(object sender, EventArgs e)
	{
		Close();
	}

	private void D3B72A31(object sender, DataGridViewCellEventArgs e)
	{
		Process.Start(dgvPic.SelectedRows[0].Cells[0].Value.ToString());
	}

	private void A1826B2A(object sender, EventArgs e)
	{
	}

	private void FDB0DF1A(object sender, PaintEventArgs e)
	{
	}

	private void method_2(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void D79C1C86(object sender, EventArgs e)
	{
	}

	private void E0251015(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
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
		C910F1B5 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		txtConten = new System.Windows.Forms.RichTextBox();
		metroButton3 = new System.Windows.Forms.Button();
		B324388D = new System.Windows.Forms.Button();
		DAAD819D = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		ECA7E18A = new System.Windows.Forms.Button();
		dgvPic = new System.Windows.Forms.DataGridView();
		dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		txtName = new System.Windows.Forms.TextBox();
		label2 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		D0BA529E = new System.Windows.Forms.Button();
		label1 = new System.Windows.Forms.Label();
		cbbChuDe = new System.Windows.Forms.ComboBox();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		CDBA9690 = new Bunifu.Framework.UI.BunifuCustomLabel();
		A393C4BE = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		A8299CAB = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		C38E8F0E = new System.Windows.Forms.Label();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dgvPic).BeginInit();
		bunifuCards2.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		A393C4BE.SuspendLayout();
		SuspendLayout();
		C910F1B5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C910F1B5.BackColor = System.Drawing.Color.White;
		C910F1B5.BorderRadius = 5;
		C910F1B5.BottomSahddow = true;
		C910F1B5.color = System.Drawing.Color.SaddleBrown;
		C910F1B5.LeftSahddow = false;
		C910F1B5.Location = new System.Drawing.Point(0, 0);
		C910F1B5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		C910F1B5.Name = "bunifuCards1";
		C910F1B5.RightSahddow = true;
		C910F1B5.ShadowDepth = 20;
		C910F1B5.Size = new System.Drawing.Size(43, 47);
		C910F1B5.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(C38E8F0E);
		panel1.Controls.Add(txtConten);
		panel1.Controls.Add(metroButton3);
		panel1.Controls.Add(B324388D);
		panel1.Controls.Add(DAAD819D);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(ECA7E18A);
		panel1.Controls.Add(dgvPic);
		panel1.Controls.Add(txtName);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(D0BA529E);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(cbbChuDe);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(372, 411);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(FDB0DF1A);
		txtConten.Location = new System.Drawing.Point(76, 187);
		txtConten.Name = "txtConten";
		txtConten.Size = new System.Drawing.Size(271, 149);
		txtConten.TabIndex = 120;
		txtConten.Text = "";
		txtConten.WordWrap = false;
		metroButton3.BackgroundImage = B912121A.F223E98F;
		metroButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton3.Location = new System.Drawing.Point(317, 149);
		metroButton3.Name = "metroButton3";
		metroButton3.Size = new System.Drawing.Size(30, 30);
		metroButton3.TabIndex = 114;
		metroButton3.Click += new System.EventHandler(metroButton3_Click);
		B324388D.BackgroundImage = B912121A.D2273786;
		B324388D.Cursor = System.Windows.Forms.Cursors.Hand;
		B324388D.Location = new System.Drawing.Point(317, 110);
		B324388D.Name = "metroButton2";
		B324388D.Size = new System.Drawing.Size(30, 30);
		B324388D.TabIndex = 115;
		B324388D.Click += new System.EventHandler(B324388D_Click);
		DAAD819D.AutoSize = true;
		DAAD819D.Location = new System.Drawing.Point(6, 110);
		DAAD819D.Name = "lblNanh";
		DAAD819D.Size = new System.Drawing.Size(56, 16);
		DAAD819D.TabIndex = 109;
		DAAD819D.Text = "Ảnh (0):";
		DAAD819D.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(184, 369);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 108;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(FE9ABD8C);
		ECA7E18A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ECA7E18A.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		ECA7E18A.Cursor = System.Windows.Forms.Cursors.Hand;
		ECA7E18A.FlatAppearance.BorderSize = 0;
		ECA7E18A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		ECA7E18A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		ECA7E18A.ForeColor = System.Drawing.Color.White;
		ECA7E18A.Location = new System.Drawing.Point(77, 369);
		ECA7E18A.Name = "button1";
		ECA7E18A.Size = new System.Drawing.Size(92, 29);
		ECA7E18A.TabIndex = 107;
		ECA7E18A.Text = "Lưu";
		ECA7E18A.UseVisualStyleBackColor = false;
		ECA7E18A.Click += new System.EventHandler(ECA7E18A_Click);
		dgvPic.AllowUserToAddRows = false;
		dgvPic.AllowUserToDeleteRows = false;
		dgvPic.AllowUserToResizeColumns = false;
		dgvPic.AllowUserToResizeRows = false;
		dgvPic.BackgroundColor = System.Drawing.Color.White;
		dgvPic.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgvPic.ColumnHeadersVisible = false;
		dgvPic.Columns.AddRange(dataGridViewTextBoxColumn4);
		dgvPic.Cursor = System.Windows.Forms.Cursors.Hand;
		dgvPic.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dgvPic.Location = new System.Drawing.Point(77, 109);
		dgvPic.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		dgvPic.Name = "dgvPic";
		dgvPic.RowHeadersVisible = false;
		dgvPic.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dgvPic.Size = new System.Drawing.Size(234, 70);
		dgvPic.TabIndex = 83;
		dgvPic.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(D3B72A31);
		dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewTextBoxColumn4.DataPropertyName = "Day";
		dataGridViewTextBoxColumn4.FillWeight = 57.38708f;
		dataGridViewTextBoxColumn4.HeaderText = "Đường dẫn";
		dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
		txtName.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtName.Location = new System.Drawing.Point(77, 78);
		txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		txtName.Name = "txtName";
		txtName.Size = new System.Drawing.Size(270, 23);
		txtName.TabIndex = 87;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.ForeColor = System.Drawing.SystemColors.ControlText;
		label2.Location = new System.Drawing.Point(6, 187);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 86;
		label2.Text = "Nội dung:";
		label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(6, 81);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(56, 16);
		label5.TabIndex = 85;
		label5.Text = "Tiêu đề:";
		label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		D0BA529E.Cursor = System.Windows.Forms.Cursors.Hand;
		D0BA529E.Location = new System.Drawing.Point(254, 46);
		D0BA529E.Name = "metroButton1";
		D0BA529E.Size = new System.Drawing.Size(93, 25);
		D0BA529E.TabIndex = 82;
		D0BA529E.Text = "Quản lý chủ đề";
		D0BA529E.Click += new System.EventHandler(A4962D9C);
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(6, 50);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(53, 16);
		label1.TabIndex = 81;
		label1.Text = "Chủ đề:";
		cbbChuDe.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbChuDe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbChuDe.FormattingEnabled = true;
		cbbChuDe.Location = new System.Drawing.Point(77, 47);
		cbbChuDe.Name = "cbbChuDe";
		cbbChuDe.Size = new System.Drawing.Size(171, 24);
		cbbChuDe.TabIndex = 80;
		cbbChuDe.Click += new System.EventHandler(A1826B2A);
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
		bunifuCards2.Size = new System.Drawing.Size(370, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(CDBA9690);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(370, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(339, 1);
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
		CDBA9690.BackColor = System.Drawing.Color.Transparent;
		CDBA9690.Cursor = System.Windows.Forms.Cursors.SizeAll;
		CDBA9690.Dock = System.Windows.Forms.DockStyle.Fill;
		CDBA9690.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CDBA9690.ForeColor = System.Drawing.Color.Black;
		CDBA9690.Location = new System.Drawing.Point(0, 0);
		CDBA9690.Name = "bunifuCustomLabel1";
		CDBA9690.Size = new System.Drawing.Size(370, 31);
		CDBA9690.TabIndex = 12;
		CDBA9690.Text = "Thêm bình luận";
		CDBA9690.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CDBA9690.Click += new System.EventHandler(D79C1C86);
		A393C4BE.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { A8299CAB, toolStripMenuItem_0, toolStripMenuItem_1 });
		A393C4BE.Name = "contextMenuStrip1";
		A393C4BE.Size = new System.Drawing.Size(153, 70);
		A8299CAB.Name = "thêmMớiToolStripMenuItem";
		A8299CAB.Size = new System.Drawing.Size(152, 22);
		A8299CAB.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_0.Text = "Sửa tên chủ đề";
		toolStripMenuItem_1.Name = "xóaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_1.Text = "Xóa chủ đề";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = CDBA9690;
		bunifuDragControl_0.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		C38E8F0E.AutoSize = true;
		C38E8F0E.Location = new System.Drawing.Point(74, 339);
		C38E8F0E.Name = "label8";
		C38E8F0E.Size = new System.Drawing.Size(134, 16);
		C38E8F0E.TabIndex = 121;
		C38E8F0E.Text = "Spin nội dung {a|b|c}";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(372, 411);
		base.Controls.Add(panel1);
		base.Controls.Add(C910F1B5);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fThemBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dgvPic).EndInit();
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		A393C4BE.ResumeLayout(false);
		ResumeLayout(false);
	}
}
