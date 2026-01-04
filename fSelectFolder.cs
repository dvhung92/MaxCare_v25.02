using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fSelectFolder : Form
{
	internal static string B5083C8C = "";

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel DBBF4C8B;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button D43EEA21;

	internal Button D63579BD;

	internal Button C091728C;

	internal BunifuDragControl E123C5A1;

	internal PictureBox pictureBox1;

	internal Label label2;

	internal TextBox txtPathFolder;

	internal Button metroButton1;

	public fSelectFolder()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		B5083C8C = "";
	}

	private void B33E53AF()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(C091728C);
		GClass18.smethod_0(D63579BD);
	}

	private void D43EEA21_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void A11B181A(object sender, EventArgs e)
	{
		B5083C8C = txtPathFolder.Text.Trim();
		if (B5083C8C == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p đươ\u0300ng dâ\u0303n Folder!", 2);
			txtPathFolder.Focus();
		}
		else
		{
			Close();
		}
	}

	private void D63579BD_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ED061111(object sender, EventArgs e)
	{
		B5083C8C = "";
	}

	private void metroButton1_Click(object sender, EventArgs e)
	{
		string value = GClass6.smethod_33();
		if (!string.IsNullOrEmpty(value))
		{
			txtPathFolder.Text = value;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fSelectFolder));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		DBBF4C8B = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D43EEA21 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		D63579BD = new System.Windows.Forms.Button();
		C091728C = new System.Windows.Forms.Button();
		E123C5A1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		label2 = new System.Windows.Forms.Label();
		txtPathFolder = new System.Windows.Forms.TextBox();
		metroButton1 = new System.Windows.Forms.Button();
		bunifuCards1.SuspendLayout();
		DBBF4C8B.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(DBBF4C8B);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(449, 34);
		bunifuCards1.TabIndex = 0;
		DBBF4C8B.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DBBF4C8B.BackColor = System.Drawing.Color.White;
		DBBF4C8B.Controls.Add(pictureBox1);
		DBBF4C8B.Controls.Add(D43EEA21);
		DBBF4C8B.Controls.Add(bunifuCustomLabel1);
		DBBF4C8B.Location = new System.Drawing.Point(0, 3);
		DBBF4C8B.Name = "pnlHeader";
		DBBF4C8B.Size = new System.Drawing.Size(449, 28);
		DBBF4C8B.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		D43EEA21.Cursor = System.Windows.Forms.Cursors.Hand;
		D43EEA21.Dock = System.Windows.Forms.DockStyle.Right;
		D43EEA21.FlatAppearance.BorderSize = 0;
		D43EEA21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D43EEA21.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D43EEA21.ForeColor = System.Drawing.Color.White;
		D43EEA21.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		D43EEA21.Location = new System.Drawing.Point(417, 0);
		D43EEA21.Name = "btnMinimize";
		D43EEA21.Size = new System.Drawing.Size(32, 28);
		D43EEA21.TabIndex = 9;
		D43EEA21.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D43EEA21.UseVisualStyleBackColor = true;
		D43EEA21.Click += new System.EventHandler(D43EEA21_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(449, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Cho\u0323n nơi lưu";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D63579BD.BackColor = System.Drawing.Color.Maroon;
		D63579BD.Cursor = System.Windows.Forms.Cursors.Hand;
		D63579BD.FlatAppearance.BorderSize = 0;
		D63579BD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D63579BD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D63579BD.ForeColor = System.Drawing.Color.White;
		D63579BD.Location = new System.Drawing.Point(230, 108);
		D63579BD.Name = "btnCancel";
		D63579BD.Size = new System.Drawing.Size(92, 29);
		D63579BD.TabIndex = 4;
		D63579BD.Text = "Đo\u0301ng";
		D63579BD.UseVisualStyleBackColor = false;
		D63579BD.Click += new System.EventHandler(D63579BD_Click);
		C091728C.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C091728C.Cursor = System.Windows.Forms.Cursors.Hand;
		C091728C.FlatAppearance.BorderSize = 0;
		C091728C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C091728C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C091728C.ForeColor = System.Drawing.Color.White;
		C091728C.Location = new System.Drawing.Point(126, 108);
		C091728C.Name = "btnAdd";
		C091728C.Size = new System.Drawing.Size(92, 29);
		C091728C.TabIndex = 3;
		C091728C.Text = "Lưu";
		C091728C.UseVisualStyleBackColor = false;
		C091728C.Click += new System.EventHandler(A11B181A);
		E123C5A1.Fixed = true;
		E123C5A1.Horizontal = true;
		E123C5A1.TargetControl = bunifuCustomLabel1;
		E123C5A1.Vertical = true;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(31, 61);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(146, 16);
		label2.TabIndex = 36;
		label2.Text = "Nhâ\u0323p đươ\u0300ng dâ\u0303n Folder:";
		txtPathFolder.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtPathFolder.Location = new System.Drawing.Point(184, 58);
		txtPathFolder.Name = "txtPathFolder";
		txtPathFolder.Size = new System.Drawing.Size(172, 23);
		txtPathFolder.TabIndex = 35;
		metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton1.Location = new System.Drawing.Point(362, 57);
		metroButton1.Name = "metroButton1";
		metroButton1.Size = new System.Drawing.Size(61, 25);
		metroButton1.TabIndex = 38;
		metroButton1.Text = "Chọn";
		metroButton1.Click += new System.EventHandler(metroButton1_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(449, 159);
		base.Controls.Add(metroButton1);
		base.Controls.Add(label2);
		base.Controls.Add(txtPathFolder);
		base.Controls.Add(D63579BD);
		base.Controls.Add(C091728C);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fSelectFolder";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(ED061111);
		bunifuCards1.ResumeLayout(false);
		DBBF4C8B.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
