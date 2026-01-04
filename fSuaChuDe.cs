using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fSuaChuDe : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards D1253A3D;

	internal Panel panel1;

	internal BunifuDragControl A4899F93;

	internal ToolTip toolTip_0;

	internal BunifuCards bunifuCards2;

	internal Panel E2992987;

	internal Button E2A75434;

	internal PictureBox C89C6619;

	internal Button btnMinimize;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal ContextMenuStrip AA9A4C22;

	internal ToolStripMenuItem D79E4294;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem F889D60A;

	internal Label label2;

	internal Button btnCancel;

	internal Button A90EE598;

	internal TextBox txtNewChuDe;

	internal Label label1;

	internal TextBox txtChude;

	public fSuaChuDe(string string_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		txtChude.Text = string_0;
	}

	private void fSuaChuDe_Load(object sender, EventArgs e)
	{
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void E7066905(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void A90EE598_Click(object sender, EventArgs e)
	{
		List<string> list = C68154AC.A514A039();
		string string_ = txtChude.Text;
		string text = txtNewChuDe.Text;
		if (text == "")
		{
			GClass24.A83252B5("Vui lòng nhập tên chủ đề mới!", 2);
		}
		else if (!list.Contains(text))
		{
			C68154AC.smethod_24(string_, text);
			if (GClass24.smethod_0("Cập nhật thành công, bạn có muốn đóng cửa sổ?") == DialogResult.Yes)
			{
				Close();
			}
		}
		else
		{
			GClass24.A83252B5("Tên chủ đề đã tồn tại, vui lòng đổi tên khác!", 2);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fSuaChuDe_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	protected override void Dispose(bool CE03AF37)
	{
		if (CE03AF37 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(CE03AF37);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		D1253A3D = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		label1 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		txtChude = new System.Windows.Forms.TextBox();
		A90EE598 = new System.Windows.Forms.Button();
		txtNewChuDe = new System.Windows.Forms.TextBox();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		E2992987 = new System.Windows.Forms.Panel();
		E2A75434 = new System.Windows.Forms.Button();
		C89C6619 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		AA9A4C22 = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		D79E4294 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		F889D60A = new System.Windows.Forms.ToolStripMenuItem();
		A4899F93 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		panel1.SuspendLayout();
		bunifuCards2.SuspendLayout();
		E2992987.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C89C6619).BeginInit();
		AA9A4C22.SuspendLayout();
		SuspendLayout();
		D1253A3D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D1253A3D.BackColor = System.Drawing.Color.White;
		D1253A3D.BorderRadius = 5;
		D1253A3D.BottomSahddow = true;
		D1253A3D.color = System.Drawing.Color.SaddleBrown;
		D1253A3D.LeftSahddow = false;
		D1253A3D.Location = new System.Drawing.Point(0, 0);
		D1253A3D.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		D1253A3D.Name = "bunifuCards1";
		D1253A3D.RightSahddow = true;
		D1253A3D.ShadowDepth = 20;
		D1253A3D.Size = new System.Drawing.Size(0, 47);
		D1253A3D.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(label1);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(txtChude);
		panel1.Controls.Add(A90EE598);
		panel1.Controls.Add(txtNewChuDe);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(329, 164);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label1.Location = new System.Drawing.Point(28, 49);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(94, 16);
		label1.TabIndex = 47;
		label1.Text = "Tên chủ đề cũ:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label2.Location = new System.Drawing.Point(28, 78);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(102, 16);
		label2.TabIndex = 47;
		label2.Text = "Tên chủ đề mới:";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(173, 116);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 46;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		txtChude.Lines = new string[0];
		txtChude.Location = new System.Drawing.Point(138, 46);
		txtChude.MaxLength = 32767;
		txtChude.Name = "txtChude";
		txtChude.PasswordChar = '\0';
		txtChude.ReadOnly = true;
		txtChude.ScrollBars = System.Windows.Forms.ScrollBars.None;
		txtChude.SelectedText = "";
		txtChude.SelectionLength = 0;
		txtChude.SelectionStart = 0;
		txtChude.ShortcutsEnabled = true;
		txtChude.Size = new System.Drawing.Size(153, 23);
		txtChude.TabIndex = 44;
		A90EE598.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		A90EE598.Cursor = System.Windows.Forms.Cursors.Hand;
		A90EE598.FlatAppearance.BorderSize = 0;
		A90EE598.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A90EE598.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A90EE598.ForeColor = System.Drawing.Color.White;
		A90EE598.Location = new System.Drawing.Point(69, 116);
		A90EE598.Name = "btnAdd";
		A90EE598.Size = new System.Drawing.Size(92, 29);
		A90EE598.TabIndex = 45;
		A90EE598.Text = "Cập nhật";
		A90EE598.UseVisualStyleBackColor = false;
		A90EE598.Click += new System.EventHandler(A90EE598_Click);
		txtNewChuDe.Lines = new string[0];
		txtNewChuDe.Location = new System.Drawing.Point(138, 75);
		txtNewChuDe.MaxLength = 32767;
		txtNewChuDe.Name = "txtNewChuDe";
		txtNewChuDe.PasswordChar = '\0';
		txtNewChuDe.ScrollBars = System.Windows.Forms.ScrollBars.None;
		txtNewChuDe.SelectedText = "";
		txtNewChuDe.SelectionLength = 0;
		txtNewChuDe.SelectionStart = 0;
		txtNewChuDe.ShortcutsEnabled = true;
		txtNewChuDe.Size = new System.Drawing.Size(153, 23);
		txtNewChuDe.TabIndex = 44;
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(E2992987);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(327, 37);
		bunifuCards2.TabIndex = 43;
		E2992987.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E2992987.BackColor = System.Drawing.Color.White;
		E2992987.Controls.Add(E2A75434);
		E2992987.Controls.Add(C89C6619);
		E2992987.Controls.Add(btnMinimize);
		E2992987.Controls.Add(bunifuCustomLabel1);
		E2992987.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E2992987.Location = new System.Drawing.Point(0, 3);
		E2992987.Name = "pnlHeader";
		E2992987.Size = new System.Drawing.Size(327, 31);
		E2992987.TabIndex = 9;
		E2A75434.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E2A75434.Cursor = System.Windows.Forms.Cursors.Hand;
		E2A75434.FlatAppearance.BorderSize = 0;
		E2A75434.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E2A75434.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E2A75434.ForeColor = System.Drawing.Color.White;
		E2A75434.Image = B912121A.FF26B42E;
		E2A75434.Location = new System.Drawing.Point(296, 1);
		E2A75434.Name = "button2";
		E2A75434.Size = new System.Drawing.Size(30, 30);
		E2A75434.TabIndex = 77;
		E2A75434.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E2A75434.UseVisualStyleBackColor = true;
		E2A75434.Click += new System.EventHandler(E7066905);
		C89C6619.Cursor = System.Windows.Forms.Cursors.Default;
		C89C6619.Image = B912121A.D7043492;
		C89C6619.Location = new System.Drawing.Point(3, 2);
		C89C6619.Name = "pictureBox1";
		C89C6619.Size = new System.Drawing.Size(34, 27);
		C89C6619.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		C89C6619.TabIndex = 76;
		C89C6619.TabStop = false;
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
		bunifuCustomLabel1.Text = "Cập nhật chủ đề";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AA9A4C22.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { D79E4294, toolStripMenuItem_0, F889D60A });
		AA9A4C22.Name = "contextMenuStrip1";
		AA9A4C22.Size = new System.Drawing.Size(153, 70);
		D79E4294.Name = "thêmMớiToolStripMenuItem";
		D79E4294.Size = new System.Drawing.Size(152, 22);
		D79E4294.Text = "Thêm chủ đề";
		toolStripMenuItem_0.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(152, 22);
		toolStripMenuItem_0.Text = "Sửa tên chủ đề";
		F889D60A.Name = "xóaToolStripMenuItem";
		F889D60A.Size = new System.Drawing.Size(152, 22);
		F889D60A.Text = "Xóa chủ đề";
		A4899F93.Fixed = true;
		A4899F93.Horizontal = true;
		A4899F93.TargetControl = bunifuCustomLabel1;
		A4899F93.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(329, 164);
		base.Controls.Add(panel1);
		base.Controls.Add(D1253A3D);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fSuaChuDe";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(fSuaChuDe_FormClosing);
		base.Load += new System.EventHandler(fSuaChuDe_Load);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		E2992987.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)C89C6619).EndInit();
		AA9A4C22.ResumeLayout(false);
		ResumeLayout(false);
	}
}
