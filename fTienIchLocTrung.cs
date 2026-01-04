using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchLocTrung : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl EC33E09C;

	internal ToolTip toolTip_0;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button B6B2B137;

	internal PictureBox pictureBox1;

	internal Button D0A06711;

	internal BunifuCustomLabel DB2728A6;

	internal Button btnAdd;

	internal RichTextBox FD069B28;

	internal GroupBox groupBox2;

	internal RichTextBox EC9A098D;

	internal GroupBox groupBox1;

	internal Button btnNhapTuFile;

	internal TextBox txtNhapTuFile;

	internal RadioButton D515AEB2;

	internal RadioButton rbNhapTuFile;

	public fTienIchLocTrung()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void DC003DA4()
	{
		GClass18.smethod_0(DB2728A6);
		GClass18.smethod_0(rbNhapTuFile);
		GClass18.smethod_0(btnNhapTuFile);
		GClass18.smethod_0(D515AEB2);
	}

	private void EB272D08(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> source = new List<string>();
			string text = txtNhapTuFile.Text.Trim();
			if (rbNhapTuFile.Checked)
			{
				if (text.EndsWith(".txt"))
				{
					if (!File.Exists(text))
					{
						GClass24.A83252B5("File dữ liệu nhập không tồn tại!", 2);
					}
				}
				else
				{
					GClass24.A83252B5("File nhập vào chỉ hỗ trợ đối với File (.txt)!", 2);
				}
			}
			if (rbNhapTuFile.Checked)
			{
				source = File.ReadAllLines(text).ToList();
			}
			else if (D515AEB2.Checked)
			{
				source = FD069B28.Lines.ToList();
			}
			List<string> list = source.Distinct().ToList();
			EC9A098D.Lines = list.ToArray();
			GClass24.A83252B5("Đã lọc xong!");
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void FD069B28_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = FD069B28.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			D515AEB2.Text = string.Format(GClass18.EB2AF72C("Tự nhập ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void AE8C659F(object sender, EventArgs e)
	{
		txtNhapTuFile.Enabled = rbNhapTuFile.Checked;
		btnNhapTuFile.Enabled = rbNhapTuFile.Checked;
	}

	private void D515AEB2_CheckedChanged(object sender, EventArgs e)
	{
		FD069B28.Enabled = D515AEB2.Checked;
	}

	private void btnNhapTuFile_Click(object sender, EventArgs e)
	{
		txtNhapTuFile.Text = GClass6.smethod_34();
	}

	private void D5B0D9BE(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = EC9A098D.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			groupBox2.Text = $"Output ({list_.Count.ToString()})";
		}
		catch
		{
		}
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchLocTrung_Load(object sender, EventArgs e)
	{
		AE8C659F(null, null);
		D515AEB2_CheckedChanged(null, null);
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
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		groupBox2 = new System.Windows.Forms.GroupBox();
		EC9A098D = new System.Windows.Forms.RichTextBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		btnNhapTuFile = new System.Windows.Forms.Button();
		FD069B28 = new System.Windows.Forms.RichTextBox();
		txtNhapTuFile = new System.Windows.Forms.TextBox();
		D515AEB2 = new System.Windows.Forms.RadioButton();
		rbNhapTuFile = new System.Windows.Forms.RadioButton();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		B6B2B137 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D0A06711 = new System.Windows.Forms.Button();
		DB2728A6 = new Bunifu.Framework.UI.BunifuCustomLabel();
		EC33E09C = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		panel1.SuspendLayout();
		groupBox2.SuspendLayout();
		groupBox1.SuspendLayout();
		bunifuCards2.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(509, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(groupBox2);
		panel1.Controls.Add(groupBox1);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(838, 270);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		groupBox2.Controls.Add(EC9A098D);
		groupBox2.Location = new System.Drawing.Point(469, 40);
		groupBox2.Name = "groupBox2";
		groupBox2.Size = new System.Drawing.Size(361, 223);
		groupBox2.TabIndex = 51;
		groupBox2.TabStop = false;
		groupBox2.Text = "Output (0)";
		EC9A098D.Location = new System.Drawing.Point(6, 22);
		EC9A098D.Name = "txtOutput";
		EC9A098D.Size = new System.Drawing.Size(349, 194);
		EC9A098D.TabIndex = 50;
		EC9A098D.Text = "";
		EC9A098D.WordWrap = false;
		EC9A098D.TextChanged += new System.EventHandler(D5B0D9BE);
		groupBox1.Controls.Add(btnNhapTuFile);
		groupBox1.Controls.Add(FD069B28);
		groupBox1.Controls.Add(txtNhapTuFile);
		groupBox1.Controls.Add(D515AEB2);
		groupBox1.Controls.Add(rbNhapTuFile);
		groupBox1.Location = new System.Drawing.Point(6, 40);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(361, 223);
		groupBox1.TabIndex = 51;
		groupBox1.TabStop = false;
		groupBox1.Text = "Input";
		btnNhapTuFile.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapTuFile.Location = new System.Drawing.Point(287, 22);
		btnNhapTuFile.Name = "btnNhapTuFile";
		btnNhapTuFile.Size = new System.Drawing.Size(65, 24);
		btnNhapTuFile.TabIndex = 2;
		btnNhapTuFile.Text = "Chọn";
		btnNhapTuFile.Click += new System.EventHandler(btnNhapTuFile_Click);
		FD069B28.Location = new System.Drawing.Point(30, 75);
		FD069B28.Name = "txtInput";
		FD069B28.Size = new System.Drawing.Size(322, 141);
		FD069B28.TabIndex = 50;
		FD069B28.Text = "";
		FD069B28.WordWrap = false;
		FD069B28.TextChanged += new System.EventHandler(FD069B28_TextChanged);
		txtNhapTuFile.Location = new System.Drawing.Point(110, 22);
		txtNhapTuFile.Name = "txtNhapTuFile";
		txtNhapTuFile.Size = new System.Drawing.Size(171, 23);
		txtNhapTuFile.TabIndex = 1;
		D515AEB2.AutoSize = true;
		D515AEB2.Cursor = System.Windows.Forms.Cursors.Hand;
		D515AEB2.Location = new System.Drawing.Point(9, 49);
		D515AEB2.Name = "rbTuNhap";
		D515AEB2.Size = new System.Drawing.Size(95, 20);
		D515AEB2.TabIndex = 0;
		D515AEB2.Text = "Tự nhập (0)";
		D515AEB2.UseVisualStyleBackColor = true;
		D515AEB2.CheckedChanged += new System.EventHandler(D515AEB2_CheckedChanged);
		rbNhapTuFile.AutoSize = true;
		rbNhapTuFile.Checked = true;
		rbNhapTuFile.Cursor = System.Windows.Forms.Cursors.Hand;
		rbNhapTuFile.Location = new System.Drawing.Point(9, 23);
		rbNhapTuFile.Name = "rbNhapTuFile";
		rbNhapTuFile.Size = new System.Drawing.Size(95, 20);
		rbNhapTuFile.TabIndex = 0;
		rbNhapTuFile.TabStop = true;
		rbNhapTuFile.Text = "Nhập từ File";
		rbNhapTuFile.UseVisualStyleBackColor = true;
		rbNhapTuFile.CheckedChanged += new System.EventHandler(AE8C659F);
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(379, 138);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(78, 29);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Start";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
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
		bunifuCards2.Size = new System.Drawing.Size(836, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(B6B2B137);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(D0A06711);
		pnlHeader.Controls.Add(DB2728A6);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(836, 31);
		pnlHeader.TabIndex = 9;
		B6B2B137.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B6B2B137.Cursor = System.Windows.Forms.Cursors.Hand;
		B6B2B137.FlatAppearance.BorderSize = 0;
		B6B2B137.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B6B2B137.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B6B2B137.ForeColor = System.Drawing.Color.White;
		B6B2B137.Image = B912121A.FF26B42E;
		B6B2B137.Location = new System.Drawing.Point(805, 1);
		B6B2B137.Name = "button2";
		B6B2B137.Size = new System.Drawing.Size(30, 30);
		B6B2B137.TabIndex = 77;
		B6B2B137.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		B6B2B137.UseVisualStyleBackColor = true;
		B6B2B137.Click += new System.EventHandler(EB272D08);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		D0A06711.Cursor = System.Windows.Forms.Cursors.Hand;
		D0A06711.FlatAppearance.BorderSize = 0;
		D0A06711.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D0A06711.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D0A06711.ForeColor = System.Drawing.Color.White;
		D0A06711.Location = new System.Drawing.Point(899, 1);
		D0A06711.Name = "btnMinimize";
		D0A06711.Size = new System.Drawing.Size(30, 30);
		D0A06711.TabIndex = 9;
		D0A06711.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D0A06711.UseVisualStyleBackColor = true;
		DB2728A6.BackColor = System.Drawing.Color.Transparent;
		DB2728A6.Cursor = System.Windows.Forms.Cursors.SizeAll;
		DB2728A6.Dock = System.Windows.Forms.DockStyle.Fill;
		DB2728A6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DB2728A6.ForeColor = System.Drawing.Color.Black;
		DB2728A6.Location = new System.Drawing.Point(0, 0);
		DB2728A6.Name = "lblTitle";
		DB2728A6.Size = new System.Drawing.Size(836, 31);
		DB2728A6.TabIndex = 12;
		DB2728A6.Text = "Lọc trùng dữ liệu";
		DB2728A6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EC33E09C.Fixed = true;
		EC33E09C.Horizontal = true;
		EC33E09C.TargetControl = DB2728A6;
		EC33E09C.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(838, 270);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchLocTrung";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchLocTrung_Load);
		panel1.ResumeLayout(false);
		groupBox2.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
