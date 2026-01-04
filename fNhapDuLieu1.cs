using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fNhapDuLieu1 : Form
{
	internal string C2973023 = "";

	internal string string_0 = "";

	internal List<string> list_0 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip AC8B3D8B;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button F93BE601;

	internal BunifuCustomLabel D7A94F18;

	internal Label lblStatus;

	internal Button btnCancel;

	internal Button btnAdd;

	internal Label lblFooter;

	internal RichTextBox B0294C98;

	public fNhapDuLieu1(string F9A98298, string string_1 = "Nhập danh sách Uid cần clone", string E2BDAD2B = "Danh sách Uid", string string_2 = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})", List<string> list_1 = null)
	{
		InitializeComponent();
		GClass6.FD97998B(F9A98298);
		C2973023 = F9A98298;
		string_0 = E2BDAD2B;
		D7A94F18.Text = string_1;
		lblStatus.Text = E2BDAD2B + " (0):";
		lblFooter.Text = string_2;
		if (list_1 != null)
		{
			File.WriteAllLines(F9A98298, list_1);
			B0294C98.Lines = list_1.ToArray();
		}
		else
		{
			B0294C98.Lines = File.ReadAllLines(F9A98298);
		}
		B0294C98_TextChanged(null, null);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(D7A94F18);
		GClass18.smethod_0(lblStatus);
		GClass18.smethod_0(lblFooter);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	public fNhapDuLieu1(List<string> list_1, string string_1 = "Nhập danh sách Uid cần clone", string DD202993 = "Danh sách Uid", string string_2 = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})")
	{
		InitializeComponent();
		list_0 = list_1;
		string_0 = DD202993;
		D7A94F18.Text = string_1;
		lblStatus.Text = DD202993 + " (0):";
		lblFooter.Text = string_2;
		GClass18.smethod_3(this);
	}

	private void DEBF171F(object sender, EventArgs e)
	{
		if (C2973023 != "")
		{
			B0294C98.Lines = File.ReadAllLines(C2973023);
		}
		else
		{
			B0294C98.Lines = list_0.ToArray();
		}
	}

	private void FA30241D(object sender, PaintEventArgs e)
	{
	}

	private void FB351DB7(object sender, EventArgs e)
	{
		Close();
	}

	private void AC37E09A(object sender, EventArgs e)
	{
		try
		{
			if (C2973023 != "")
			{
				File.WriteAllText(C2973023, B0294C98.Text.Trim());
			}
			else
			{
				list_0 = B0294C98.Text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			}
			Close();
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void F436EE2F(object sender, EventArgs e)
	{
		Close();
	}

	private void B0294C98_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B0294C98, lblStatus);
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
		lblFooter = new System.Windows.Forms.Label();
		lblStatus = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		F93BE601 = new System.Windows.Forms.Button();
		D7A94F18 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		AC8B3D8B = new System.Windows.Forms.ToolTip(icontainer_0);
		B0294C98 = new System.Windows.Forms.RichTextBox();
		panel1.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(234, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B0294C98);
		panel1.Controls.Add(lblFooter);
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(563, 364);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(FA30241D);
		lblFooter.AutoSize = true;
		lblFooter.Location = new System.Drawing.Point(13, 299);
		lblFooter.Name = "lblFooter";
		lblFooter.Size = new System.Drawing.Size(266, 16);
		lblFooter.TabIndex = 49;
		lblFooter.Text = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})";
		lblStatus.AutoSize = true;
		lblStatus.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		lblStatus.Location = new System.Drawing.Point(13, 45);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(140, 16);
		lblStatus.TabIndex = 47;
		lblStatus.Text = "Nội dung bình luận (0):";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(286, 321);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 46;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F436EE2F);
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
		btnAdd.Click += new System.EventHandler(AC37E09A);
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
		bunifuCards2.Size = new System.Drawing.Size(561, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(F93BE601);
		pnlHeader.Controls.Add(D7A94F18);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(561, 31);
		pnlHeader.TabIndex = 9;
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
		button2.Click += new System.EventHandler(FB351DB7);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		F93BE601.Cursor = System.Windows.Forms.Cursors.Hand;
		F93BE601.FlatAppearance.BorderSize = 0;
		F93BE601.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F93BE601.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F93BE601.ForeColor = System.Drawing.Color.White;
		F93BE601.Location = new System.Drawing.Point(899, 1);
		F93BE601.Name = "btnMinimize";
		F93BE601.Size = new System.Drawing.Size(30, 30);
		F93BE601.TabIndex = 9;
		F93BE601.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F93BE601.UseVisualStyleBackColor = true;
		D7A94F18.BackColor = System.Drawing.Color.Transparent;
		D7A94F18.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D7A94F18.Dock = System.Windows.Forms.DockStyle.Fill;
		D7A94F18.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D7A94F18.ForeColor = System.Drawing.Color.Black;
		D7A94F18.Location = new System.Drawing.Point(0, 0);
		D7A94F18.Name = "lblTitle";
		D7A94F18.Size = new System.Drawing.Size(561, 31);
		D7A94F18.TabIndex = 12;
		D7A94F18.Text = "Nhập nội dung comment";
		D7A94F18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = D7A94F18;
		bunifuDragControl_0.Vertical = true;
		AC8B3D8B.AutomaticDelay = 0;
		AC8B3D8B.AutoPopDelay = 10000;
		AC8B3D8B.InitialDelay = 200;
		AC8B3D8B.ReshowDelay = 40;
		B0294C98.Location = new System.Drawing.Point(16, 64);
		B0294C98.Name = "txtComment";
		B0294C98.Size = new System.Drawing.Size(528, 231);
		B0294C98.TabIndex = 50;
		B0294C98.Text = "";
		B0294C98.WordWrap = false;
		B0294C98.TextChanged += new System.EventHandler(B0294C98_TextChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(563, 364);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fNhapDuLieu1";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(DEBF171F);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
