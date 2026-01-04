using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhBackupGroup : Form
{
	internal bool bool_0 = false;

	internal IContainer icontainer_0 = null;

	internal BunifuCards FD10C924;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button D1A715B5;

	internal Button btnCancel;

	internal Button D40B2D3F;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox CC89AF3D;

	internal CheckBox E7A95D14;

	internal Label F515A9BE;

	internal TextBox txtFolderPath;

	public fCauHinhBackupGroup()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void D1A715B5_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D40B2D3F_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configBackupGroup").method_6("txtFolderPath", txtFolderPath.Text.Trim());
		GClass21.smethod_0("configBackupGroup").method_6("ckbCheckNhomKiemDuyet", E7A95D14.Checked);
		GClass21.smethod_2("configBackupGroup");
		bool_0 = true;
		Close();
	}

	private void FAAEE723(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhBackupGroup_Load(object sender, EventArgs e)
	{
		txtFolderPath.Text = GClass21.smethod_0("configBackupGroup").method_1("txtFolderPath");
		E7A95D14.Checked = GClass21.smethod_0("configBackupGroup").method_5("ckbCheckNhomKiemDuyet");
	}

	private void DB98B838(object sender, EventArgs e)
	{
		if (E7A95D14.Checked && GClass24.smethod_0(GClass18.EB2AF72C("Tính năng này có thể khiến tài khoản bị khóa, bạn vẫn muốn sử dụng?")) == DialogResult.No)
		{
			E7A95D14.Checked = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhBackupGroup));
		FD10C924 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		CC89AF3D = new System.Windows.Forms.PictureBox();
		D1A715B5 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		D40B2D3F = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		E7A95D14 = new System.Windows.Forms.CheckBox();
		F515A9BE = new System.Windows.Forms.Label();
		txtFolderPath = new System.Windows.Forms.TextBox();
		FD10C924.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)CC89AF3D).BeginInit();
		SuspendLayout();
		FD10C924.BackColor = System.Drawing.Color.White;
		FD10C924.BorderRadius = 0;
		FD10C924.BottomSahddow = true;
		FD10C924.color = System.Drawing.Color.SaddleBrown;
		FD10C924.Controls.Add(pnlHeader);
		FD10C924.Dock = System.Windows.Forms.DockStyle.Top;
		FD10C924.LeftSahddow = false;
		FD10C924.Location = new System.Drawing.Point(0, 0);
		FD10C924.Name = "bunifuCards1";
		FD10C924.RightSahddow = true;
		FD10C924.ShadowDepth = 20;
		FD10C924.Size = new System.Drawing.Size(444, 38);
		FD10C924.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(CC89AF3D);
		pnlHeader.Controls.Add(D1A715B5);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(444, 32);
		pnlHeader.TabIndex = 9;
		CC89AF3D.Cursor = System.Windows.Forms.Cursors.Default;
		CC89AF3D.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		CC89AF3D.Location = new System.Drawing.Point(3, 2);
		CC89AF3D.Name = "pictureBox1";
		CC89AF3D.Size = new System.Drawing.Size(34, 27);
		CC89AF3D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		CC89AF3D.TabIndex = 17;
		CC89AF3D.TabStop = false;
		D1A715B5.Cursor = System.Windows.Forms.Cursors.Hand;
		D1A715B5.Dock = System.Windows.Forms.DockStyle.Right;
		D1A715B5.FlatAppearance.BorderSize = 0;
		D1A715B5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D1A715B5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D1A715B5.ForeColor = System.Drawing.Color.White;
		D1A715B5.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		D1A715B5.Location = new System.Drawing.Point(412, 0);
		D1A715B5.Name = "btnMinimize";
		D1A715B5.Size = new System.Drawing.Size(32, 32);
		D1A715B5.TabIndex = 9;
		D1A715B5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D1A715B5.UseVisualStyleBackColor = true;
		D1A715B5.Click += new System.EventHandler(D1A715B5_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(444, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Backup Group";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(230, 117);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(FAAEE723);
		D40B2D3F.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D40B2D3F.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		D40B2D3F.Cursor = System.Windows.Forms.Cursors.Hand;
		D40B2D3F.FlatAppearance.BorderSize = 0;
		D40B2D3F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D40B2D3F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D40B2D3F.ForeColor = System.Drawing.Color.White;
		D40B2D3F.Location = new System.Drawing.Point(126, 117);
		D40B2D3F.Name = "btnAdd";
		D40B2D3F.Size = new System.Drawing.Size(92, 29);
		D40B2D3F.TabIndex = 3;
		D40B2D3F.Text = "Lưu";
		D40B2D3F.UseVisualStyleBackColor = false;
		D40B2D3F.Click += new System.EventHandler(D40B2D3F_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		E7A95D14.AutoSize = true;
		E7A95D14.Cursor = System.Windows.Forms.Cursors.Hand;
		E7A95D14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E7A95D14.Location = new System.Drawing.Point(30, 82);
		E7A95D14.Name = "ckbCheckNhomKiemDuyet";
		E7A95D14.Size = new System.Drawing.Size(162, 20);
		E7A95D14.TabIndex = 22;
		E7A95D14.Text = "Check nhóm kiểm duyệt";
		E7A95D14.UseVisualStyleBackColor = true;
		E7A95D14.Click += new System.EventHandler(DB98B838);
		F515A9BE.AutoSize = true;
		F515A9BE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F515A9BE.Location = new System.Drawing.Point(27, 56);
		F515A9BE.Name = "label2";
		F515A9BE.Size = new System.Drawing.Size(140, 16);
		F515A9BE.TabIndex = 23;
		F515A9BE.Text = "Folder MaxPhoneFarm:";
		txtFolderPath.Location = new System.Drawing.Point(173, 53);
		txtFolderPath.Name = "txtFolderPath";
		txtFolderPath.Size = new System.Drawing.Size(241, 23);
		txtFolderPath.TabIndex = 24;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(444, 159);
		base.Controls.Add(txtFolderPath);
		base.Controls.Add(F515A9BE);
		base.Controls.Add(E7A95D14);
		base.Controls.Add(btnCancel);
		base.Controls.Add(D40B2D3F);
		base.Controls.Add(FD10C924);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhBackupGroup";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhBackupGroup_Load);
		FD10C924.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)CC89AF3D).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
