using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fNhapMailAdd : Form
{
	internal string string_0 = "configschange\\addmail\\hotmail.txt";

	internal string string_1 = "";

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl AF278034;

	internal ToolTip FAB62332;

	internal BunifuCards bunifuCards2;

	internal Panel D68FFA1D;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button D5ABDA16;

	internal BunifuCustomLabel lblTitle;

	internal Label E839B6A7;

	internal Button FE196222;

	internal Button btnAdd;

	internal Label lblFooter;

	internal RichTextBox EBA30085;

	internal Label B63AF3AF;

	internal Label label4;

	internal Label label2;

	internal Label label1;

	public fNhapMailAdd()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		GClass6.FD97998B(string_0);
	}

	private void CA165317()
	{
		GClass18.smethod_0(lblTitle);
		GClass18.smethod_0(E839B6A7);
		GClass18.smethod_0(lblFooter);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(FE196222);
	}

	private void BD0A4219(object sender, EventArgs e)
	{
		Close();
	}

	private void fNhapMailAdd_Load(object sender, EventArgs e)
	{
		EBA30085.Lines = File.ReadAllLines(string_0);
	}

	private void D9BF90A5(object sender, EventArgs e)
	{
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void B800D383(object sender, EventArgs e)
	{
		try
		{
			File.WriteAllText(string_0, EBA30085.Text.Trim());
			if (GClass24.smethod_0("Lưu thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
			{
				Close();
			}
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void FE196222_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void EBA30085_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = EBA30085.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E839B6A7.Text = "Danh sách Email (" + list_.Count + "):";
		}
		catch
		{
		}
	}

	protected override void Dispose(bool A6A7B907)
	{
		if (A6A7B907 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A6A7B907);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		EBA30085 = new System.Windows.Forms.RichTextBox();
		lblFooter = new System.Windows.Forms.Label();
		E839B6A7 = new System.Windows.Forms.Label();
		FE196222 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		D68FFA1D = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D5ABDA16 = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		AF278034 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FAB62332 = new System.Windows.Forms.ToolTip(icontainer_0);
		label1 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		B63AF3AF = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		panel1.SuspendLayout();
		bunifuCards2.SuspendLayout();
		D68FFA1D.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(234, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B63AF3AF);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(EBA30085);
		panel1.Controls.Add(lblFooter);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(E839B6A7);
		panel1.Controls.Add(FE196222);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(563, 364);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		EBA30085.Location = new System.Drawing.Point(16, 64);
		EBA30085.Name = "txtComment";
		EBA30085.Size = new System.Drawing.Size(528, 231);
		EBA30085.TabIndex = 50;
		EBA30085.Text = "";
		EBA30085.WordWrap = false;
		EBA30085.TextChanged += new System.EventHandler(EBA30085_TextChanged);
		lblFooter.AutoSize = true;
		lblFooter.Location = new System.Drawing.Point(13, 299);
		lblFooter.Name = "lblFooter";
		lblFooter.Size = new System.Drawing.Size(134, 16);
		lblFooter.TabIndex = 49;
		lblFooter.Text = "(Mỗi nội dung 1 dòng)";
		E839B6A7.AutoSize = true;
		E839B6A7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E839B6A7.Location = new System.Drawing.Point(13, 45);
		E839B6A7.Name = "lblStatus";
		E839B6A7.Size = new System.Drawing.Size(128, 16);
		E839B6A7.TabIndex = 47;
		E839B6A7.Text = "Danh sách Email (0):";
		FE196222.BackColor = System.Drawing.Color.Maroon;
		FE196222.Cursor = System.Windows.Forms.Cursors.Hand;
		FE196222.FlatAppearance.BorderSize = 0;
		FE196222.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FE196222.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FE196222.ForeColor = System.Drawing.Color.White;
		FE196222.Location = new System.Drawing.Point(286, 321);
		FE196222.Name = "btnCancel";
		FE196222.Size = new System.Drawing.Size(92, 29);
		FE196222.TabIndex = 46;
		FE196222.Text = "Đóng";
		FE196222.UseVisualStyleBackColor = false;
		FE196222.Click += new System.EventHandler(FE196222_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(182, 321);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(B800D383);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(D68FFA1D);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(561, 37);
		bunifuCards2.TabIndex = 43;
		D68FFA1D.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D68FFA1D.BackColor = System.Drawing.Color.White;
		D68FFA1D.Controls.Add(button2);
		D68FFA1D.Controls.Add(pictureBox1);
		D68FFA1D.Controls.Add(D5ABDA16);
		D68FFA1D.Controls.Add(lblTitle);
		D68FFA1D.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D68FFA1D.Location = new System.Drawing.Point(0, 3);
		D68FFA1D.Name = "pnlHeader";
		D68FFA1D.Size = new System.Drawing.Size(561, 31);
		D68FFA1D.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(530, 1);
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
		D5ABDA16.Cursor = System.Windows.Forms.Cursors.Hand;
		D5ABDA16.FlatAppearance.BorderSize = 0;
		D5ABDA16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D5ABDA16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D5ABDA16.ForeColor = System.Drawing.Color.White;
		D5ABDA16.Location = new System.Drawing.Point(899, 1);
		D5ABDA16.Name = "btnMinimize";
		D5ABDA16.Size = new System.Drawing.Size(30, 30);
		D5ABDA16.TabIndex = 9;
		D5ABDA16.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D5ABDA16.UseVisualStyleBackColor = true;
		lblTitle.BackColor = System.Drawing.Color.Transparent;
		lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		lblTitle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTitle.ForeColor = System.Drawing.Color.Black;
		lblTitle.Location = new System.Drawing.Point(0, 0);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(561, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Nhâ\u0323p danh sa\u0301ch Email cần add";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AF278034.Fixed = true;
		AF278034.Horizontal = true;
		AF278034.TargetControl = lblTitle;
		AF278034.Vertical = true;
		FAB62332.AutomaticDelay = 0;
		FAB62332.AutoPopDelay = 10000;
		FAB62332.InitialDelay = 200;
		FAB62332.ReshowDelay = 40;
		label1.AutoSize = true;
		label1.BackColor = System.Drawing.Color.Transparent;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label1.ForeColor = System.Drawing.Color.DarkRed;
		label1.Location = new System.Drawing.Point(187, 45);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(103, 16);
		label1.TabIndex = 47;
		label1.Text = "Định dạng nhập:";
		label2.AutoSize = true;
		label2.ForeColor = System.Drawing.Color.DarkGreen;
		label2.Location = new System.Drawing.Point(286, 45);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(102, 16);
		label2.TabIndex = 51;
		label2.Text = "Email|Pass Mail ";
		B63AF3AF.AutoSize = true;
		B63AF3AF.BackColor = System.Drawing.Color.Transparent;
		B63AF3AF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B63AF3AF.ForeColor = System.Drawing.Color.DarkRed;
		B63AF3AF.Location = new System.Drawing.Point(381, 45);
		B63AF3AF.Name = "label3";
		B63AF3AF.Size = new System.Drawing.Size(35, 16);
		B63AF3AF.TabIndex = 47;
		B63AF3AF.Text = "hoặc";
		label4.AutoSize = true;
		label4.ForeColor = System.Drawing.Color.DarkGreen;
		label4.Location = new System.Drawing.Point(414, 45);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(133, 16);
		label4.TabIndex = 51;
		label4.Text = "Email|Pass Mail|Imap";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(563, 364);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fNhapMailAdd";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fNhapMailAdd_Load);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		D68FFA1D.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
