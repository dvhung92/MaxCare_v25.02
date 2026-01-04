using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fSuaBaiViet : Form
{
	internal int int_0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel FB9F6E06;

	internal BunifuDragControl E52A5988;

	internal ToolTip toolTip_0;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem E40B0A14;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal Label label1;

	internal ComboBox cbbChuDe;

	internal BunifuCards D02C5028;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel D83D7938;

	internal Label AE191AB6;

	internal DataGridView BB2279B2;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	internal TextBox txtName;

	internal Label A5A35BB6;

	internal Label label5;

	internal Button E52E8B28;

	internal Button button1;

	internal Button metroButton2;

	internal Button metroButton3;

	internal Label AB06361C;

	internal RichTextBox txtConten;

	public fSuaBaiViet(int C7252EB1)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_0();
		int_0 = C7252EB1;
		List<F6970D08> list = C68154AC.C5A15FB2(C7252EB1.ToString());
		foreach (F6970D08 item in list)
		{
			cbbChuDe.Text = item.String_0;
			txtName.Text = item.F0BE8C03;
			txtConten.Text = item.String_2;
			string[] array = item.E087CA09.Split('|');
			AE191AB6.Text = "Ảnh (" + (array.Length - 1) + "):";
			item.String_1.Split('|');
			for (int i = 0; i < array.Length - 1; i++)
			{
				BB2279B2.Rows.Add(array[i]);
			}
		}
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

	private void C23A020D(object sender, EventArgs e)
	{
		Close();
	}

	private void fSuaBaiViet_Load(object sender, EventArgs e)
	{
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void C096843B(object sender, PaintEventArgs e)
	{
	}

	private void E61DE418(object sender, EventArgs e)
	{
		Close();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		if (txtName.Text != "")
		{
			string text = "";
			if (BB2279B2.Rows.Count != 0)
			{
				for (int i = 0; i < BB2279B2.Rows.Count; i++)
				{
					text = text + BB2279B2.Rows[i].Cells[0].Value.ToString() + "|";
				}
			}
			string string_ = "";
			F6970D08 f6970D08_ = new F6970D08
			{
				F0BE8C03 = txtName.Text,
				E087CA09 = text,
				String_1 = string_,
				String_2 = txtConten.Text
			};
			C68154AC.smethod_23(int_0, f6970D08_);
			if (GClass24.smethod_0("Cập nhập thành công. Bạn có muốn thoát?") == DialogResult.Yes)
			{
				Close();
			}
		}
		else
		{
			GClass24.A83252B5("Chưa nhập tiêu đề");
		}
	}

	private void metroButton2_Click(object sender, EventArgs e)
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
				BB2279B2.Rows.Add(fileNames[i]);
			}
			AE191AB6.Text = "Ảnh (" + BB2279B2.Rows.Count + "):";
		}
	}

	private void A13BC31B(object sender, EventArgs e)
	{
		foreach (DataGridViewRow selectedRow in BB2279B2.SelectedRows)
		{
			BB2279B2.Rows.RemoveAt(selectedRow.Index);
		}
		AE191AB6.Text = "Ảnh (" + BB2279B2.Rows.Count + "):";
	}

	private void A1AAA99B(object sender, EventArgs e)
	{
		Close();
	}

	private void B9109D13(object sender, DataGridViewCellEventArgs e)
	{
		Process.Start(BB2279B2.SelectedRows[0].Cells[0].Value.ToString());
	}

	private void cbbChuDe_Click(object sender, EventArgs e)
	{
	}

	private void fSuaBaiViet_FormClosed(object sender, FormClosedEventArgs e)
	{
		List<string> list_ = new List<string>();
		new fChonBaiViet(ref list_);
	}

	private void cbbChuDe_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void method_2(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fDanhSachChuDe());
		cbbChuDe.Items.Clear();
		method_0();
	}

	private void method_3(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	protected override void Dispose(bool BDA025BA)
	{
		if (BDA025BA && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(BDA025BA);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		FB9F6E06 = new System.Windows.Forms.Panel();
		txtConten = new System.Windows.Forms.RichTextBox();
		AB06361C = new System.Windows.Forms.Label();
		metroButton3 = new System.Windows.Forms.Button();
		metroButton2 = new System.Windows.Forms.Button();
		E52E8B28 = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		AE191AB6 = new System.Windows.Forms.Label();
		BB2279B2 = new System.Windows.Forms.DataGridView();
		dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		txtName = new System.Windows.Forms.TextBox();
		A5A35BB6 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		cbbChuDe = new System.Windows.Forms.ComboBox();
		D02C5028 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D83D7938 = new Bunifu.Framework.UI.BunifuCustomLabel();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		E40B0A14 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		E52A5988 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		FB9F6E06.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BB2279B2).BeginInit();
		D02C5028.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
		bunifuCards1.Size = new System.Drawing.Size(46, 47);
		bunifuCards1.TabIndex = 12;
		FB9F6E06.BackColor = System.Drawing.Color.White;
		FB9F6E06.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FB9F6E06.Controls.Add(txtConten);
		FB9F6E06.Controls.Add(AB06361C);
		FB9F6E06.Controls.Add(metroButton3);
		FB9F6E06.Controls.Add(metroButton2);
		FB9F6E06.Controls.Add(E52E8B28);
		FB9F6E06.Controls.Add(button1);
		FB9F6E06.Controls.Add(AE191AB6);
		FB9F6E06.Controls.Add(BB2279B2);
		FB9F6E06.Controls.Add(txtName);
		FB9F6E06.Controls.Add(A5A35BB6);
		FB9F6E06.Controls.Add(label5);
		FB9F6E06.Controls.Add(label1);
		FB9F6E06.Controls.Add(cbbChuDe);
		FB9F6E06.Controls.Add(D02C5028);
		FB9F6E06.Dock = System.Windows.Forms.DockStyle.Fill;
		FB9F6E06.Location = new System.Drawing.Point(0, 0);
		FB9F6E06.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		FB9F6E06.Name = "panel1";
		FB9F6E06.Size = new System.Drawing.Size(375, 414);
		FB9F6E06.TabIndex = 37;
		FB9F6E06.Paint += new System.Windows.Forms.PaintEventHandler(C096843B);
		txtConten.Location = new System.Drawing.Point(89, 184);
		txtConten.Name = "txtConten";
		txtConten.Size = new System.Drawing.Size(271, 149);
		txtConten.TabIndex = 119;
		txtConten.Text = "";
		txtConten.WordWrap = false;
		AB06361C.AutoSize = true;
		AB06361C.Location = new System.Drawing.Point(86, 336);
		AB06361C.Name = "label8";
		AB06361C.Size = new System.Drawing.Size(134, 16);
		AB06361C.TabIndex = 117;
		AB06361C.Text = "Spin nội dung {a|b|c}";
		metroButton3.BackgroundImage = B912121A.F223E98F;
		metroButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton3.Location = new System.Drawing.Point(330, 148);
		metroButton3.Name = "metroButton3";
		metroButton3.Size = new System.Drawing.Size(30, 30);
		metroButton3.TabIndex = 113;
		metroButton3.Click += new System.EventHandler(A13BC31B);
		metroButton2.BackgroundImage = B912121A.D2273786;
		metroButton2.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton2.Location = new System.Drawing.Point(330, 109);
		metroButton2.Name = "metroButton2";
		metroButton2.Size = new System.Drawing.Size(30, 30);
		metroButton2.TabIndex = 113;
		metroButton2.Click += new System.EventHandler(metroButton2_Click);
		E52E8B28.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E52E8B28.BackColor = System.Drawing.Color.Maroon;
		E52E8B28.Cursor = System.Windows.Forms.Cursors.Hand;
		E52E8B28.FlatAppearance.BorderSize = 0;
		E52E8B28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E52E8B28.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E52E8B28.ForeColor = System.Drawing.Color.White;
		E52E8B28.Location = new System.Drawing.Point(192, 370);
		E52E8B28.Name = "btnCancel";
		E52E8B28.Size = new System.Drawing.Size(92, 29);
		E52E8B28.TabIndex = 103;
		E52E8B28.Text = "Đóng";
		E52E8B28.UseVisualStyleBackColor = false;
		E52E8B28.Click += new System.EventHandler(A1AAA99B);
		button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		button1.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Location = new System.Drawing.Point(85, 370);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(92, 29);
		button1.TabIndex = 102;
		button1.Text = "Cập nhật";
		button1.UseVisualStyleBackColor = false;
		button1.Click += new System.EventHandler(button1_Click);
		AE191AB6.AutoSize = true;
		AE191AB6.Location = new System.Drawing.Point(11, 109);
		AE191AB6.Name = "lblNanh";
		AE191AB6.Size = new System.Drawing.Size(56, 16);
		AE191AB6.TabIndex = 90;
		AE191AB6.Text = "Ảnh (0):";
		AE191AB6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BB2279B2.AllowUserToAddRows = false;
		BB2279B2.AllowUserToDeleteRows = false;
		BB2279B2.AllowUserToResizeColumns = false;
		BB2279B2.AllowUserToResizeRows = false;
		BB2279B2.BackgroundColor = System.Drawing.Color.White;
		BB2279B2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		BB2279B2.ColumnHeadersVisible = false;
		BB2279B2.Columns.AddRange(dataGridViewTextBoxColumn4);
		BB2279B2.Cursor = System.Windows.Forms.Cursors.Hand;
		BB2279B2.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		BB2279B2.Location = new System.Drawing.Point(90, 109);
		BB2279B2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		BB2279B2.Name = "dgvPic";
		BB2279B2.RowHeadersVisible = false;
		BB2279B2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		BB2279B2.Size = new System.Drawing.Size(236, 69);
		BB2279B2.TabIndex = 83;
		BB2279B2.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(B9109D13);
		dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewTextBoxColumn4.DataPropertyName = "Day";
		dataGridViewTextBoxColumn4.FillWeight = 57.38708f;
		dataGridViewTextBoxColumn4.HeaderText = "Đường dẫn";
		dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
		txtName.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtName.Location = new System.Drawing.Point(90, 78);
		txtName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		txtName.Name = "txtName";
		txtName.Size = new System.Drawing.Size(269, 23);
		txtName.TabIndex = 87;
		A5A35BB6.AutoSize = true;
		A5A35BB6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A5A35BB6.ForeColor = System.Drawing.SystemColors.ControlText;
		A5A35BB6.Location = new System.Drawing.Point(11, 187);
		A5A35BB6.Name = "label2";
		A5A35BB6.Size = new System.Drawing.Size(63, 16);
		A5A35BB6.TabIndex = 86;
		A5A35BB6.Text = "Nội dung:";
		A5A35BB6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.SystemColors.ControlText;
		label5.Location = new System.Drawing.Point(11, 81);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(56, 16);
		label5.TabIndex = 85;
		label5.Text = "Tiêu đề:";
		label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(11, 50);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(53, 16);
		label1.TabIndex = 81;
		label1.Text = "Chủ đề:";
		cbbChuDe.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbChuDe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbChuDe.Enabled = false;
		cbbChuDe.FormattingEnabled = true;
		cbbChuDe.Location = new System.Drawing.Point(90, 47);
		cbbChuDe.Name = "cbbChuDe";
		cbbChuDe.Size = new System.Drawing.Size(269, 24);
		cbbChuDe.TabIndex = 80;
		cbbChuDe.SelectedIndexChanged += new System.EventHandler(cbbChuDe_SelectedIndexChanged);
		cbbChuDe.Click += new System.EventHandler(cbbChuDe_Click);
		D02C5028.BackColor = System.Drawing.Color.White;
		D02C5028.BorderRadius = 0;
		D02C5028.BottomSahddow = true;
		D02C5028.color = System.Drawing.Color.SaddleBrown;
		D02C5028.Controls.Add(pnlHeader);
		D02C5028.Dock = System.Windows.Forms.DockStyle.Top;
		D02C5028.LeftSahddow = false;
		D02C5028.Location = new System.Drawing.Point(0, 0);
		D02C5028.Name = "bunifuCards2";
		D02C5028.RightSahddow = true;
		D02C5028.ShadowDepth = 20;
		D02C5028.Size = new System.Drawing.Size(373, 37);
		D02C5028.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(D83D7938);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(373, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(342, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(E61DE418);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		D83D7938.BackColor = System.Drawing.Color.Transparent;
		D83D7938.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D83D7938.Dock = System.Windows.Forms.DockStyle.Fill;
		D83D7938.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D83D7938.ForeColor = System.Drawing.Color.Black;
		D83D7938.Location = new System.Drawing.Point(0, 0);
		D83D7938.Name = "bunifuCustomLabel1";
		D83D7938.Size = new System.Drawing.Size(373, 31);
		D83D7938.TabIndex = 12;
		D83D7938.Text = "Sửa bình luận";
		D83D7938.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { E40B0A14, toolStripMenuItem_0, toolStripMenuItem_1 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(153, 70);
		E40B0A14.Name = "thêmMớiToolStripMenuItem";
		E40B0A14.Size = new System.Drawing.Size(152, 22);
		E40B0A14.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_0.Text = "Sửa tên chủ đề";
		toolStripMenuItem_1.Name = "xóaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_1.Text = "Xóa chủ đề";
		E52A5988.Fixed = true;
		E52A5988.Horizontal = true;
		E52A5988.TargetControl = D83D7938;
		E52A5988.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(375, 414);
		base.Controls.Add(FB9F6E06);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fSuaBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình chung";
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(fSuaBaiViet_FormClosed);
		base.Load += new System.EventHandler(fSuaBaiViet_Load);
		FB9F6E06.ResumeLayout(false);
		FB9F6E06.PerformLayout();
		((System.ComponentModel.ISupportInitialize)BB2279B2).EndInit();
		D02C5028.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
