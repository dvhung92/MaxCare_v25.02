using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fThemHanhDong : Form
{
	internal string string_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl A4A0BB21;

	internal BunifuDragControl D2B05C1F;

	internal BunifuCards bunifuCards1;

	internal Panel FBA0E59E;

	internal PictureBox B70486AD;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel EDAC9CAC;

	internal ToolTip toolTip_0;

	internal Button btnClose;

	internal Panel plDanhSachHanhDong;

	internal Label C9B0A50E;

	internal GClass11 FB89630D;

	public fThemHanhDong(string CAA2C23E)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		string_0 = CAA2C23E;
	}

	private void fThemHanhDong_Load(object sender, EventArgs e)
	{
		FB89630D.Checked = false;
		FB89630D_CheckedChanged(null, null);
	}

	private void EDAC9CAC_Paint(object sender, PaintEventArgs e)
	{
	}

	private void B70486AD_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
			base.Height = 508;
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FB89630D_CheckedChanged(object sender, EventArgs e)
	{
		base.Width = 1180;
		plDanhSachHanhDong.Controls.Clear();
		plDanhSachHanhDong.Controls.Add(new ucThemHanhDong(this));
	}

	private void A3B9A48C(object sender, EventArgs e)
	{
	}

	private void E6982F8F(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fThemHanhDong));
		A4A0BB21 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		D2B05C1F = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FBA0E59E = new System.Windows.Forms.Panel();
		btnClose = new System.Windows.Forms.Button();
		B70486AD = new System.Windows.Forms.PictureBox();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		EDAC9CAC = new System.Windows.Forms.Panel();
		plDanhSachHanhDong = new System.Windows.Forms.Panel();
		C9B0A50E = new System.Windows.Forms.Label();
		FB89630D = new GClass11();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		FBA0E59E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B70486AD).BeginInit();
		bunifuCards1.SuspendLayout();
		EDAC9CAC.SuspendLayout();
		SuspendLayout();
		A4A0BB21.Fixed = true;
		A4A0BB21.Horizontal = true;
		A4A0BB21.TargetControl = bunifuCustomLabel1;
		A4A0BB21.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(1178, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Danh sách hành động";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D2B05C1F.Fixed = true;
		D2B05C1F.Horizontal = true;
		D2B05C1F.TargetControl = FBA0E59E;
		D2B05C1F.Vertical = true;
		FBA0E59E.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FBA0E59E.BackColor = System.Drawing.Color.White;
		FBA0E59E.Controls.Add(btnClose);
		FBA0E59E.Controls.Add(B70486AD);
		FBA0E59E.Controls.Add(bunifuCustomLabel1);
		FBA0E59E.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FBA0E59E.Location = new System.Drawing.Point(0, 3);
		FBA0E59E.Name = "pnlHeader";
		FBA0E59E.Size = new System.Drawing.Size(1178, 31);
		FBA0E59E.TabIndex = 9;
		btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnClose.ForeColor = System.Drawing.Color.White;
		btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
		btnClose.Location = new System.Drawing.Point(1147, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new System.Drawing.Size(32, 31);
		btnClose.TabIndex = 77;
		btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnClose.UseVisualStyleBackColor = true;
		btnClose.Click += new System.EventHandler(btnClose_Click);
		B70486AD.Cursor = System.Windows.Forms.Cursors.Default;
		B70486AD.Image = B912121A.D7043492;
		B70486AD.Location = new System.Drawing.Point(3, 2);
		B70486AD.Name = "pictureBox1";
		B70486AD.Size = new System.Drawing.Size(34, 27);
		B70486AD.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B70486AD.TabIndex = 76;
		B70486AD.TabStop = false;
		B70486AD.Click += new System.EventHandler(B70486AD_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(FBA0E59E);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(1180, 37);
		bunifuCards1.TabIndex = 12;
		EDAC9CAC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		EDAC9CAC.Controls.Add(plDanhSachHanhDong);
		EDAC9CAC.Controls.Add(C9B0A50E);
		EDAC9CAC.Controls.Add(FB89630D);
		EDAC9CAC.Controls.Add(bunifuCards1);
		EDAC9CAC.Dock = System.Windows.Forms.DockStyle.Fill;
		EDAC9CAC.Location = new System.Drawing.Point(0, 0);
		EDAC9CAC.Name = "panel1";
		EDAC9CAC.Size = new System.Drawing.Size(1183, 546);
		EDAC9CAC.TabIndex = 25;
		EDAC9CAC.Paint += new System.Windows.Forms.PaintEventHandler(EDAC9CAC_Paint);
		plDanhSachHanhDong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plDanhSachHanhDong.Location = new System.Drawing.Point(3, 38);
		plDanhSachHanhDong.Name = "plDanhSachHanhDong";
		plDanhSachHanhDong.Size = new System.Drawing.Size(1174, 476);
		plDanhSachHanhDong.TabIndex = 16;
		C9B0A50E.AutoSize = true;
		C9B0A50E.Location = new System.Drawing.Point(3, 520);
		C9B0A50E.Name = "label1";
		C9B0A50E.Size = new System.Drawing.Size(90, 16);
		C9B0A50E.TabIndex = 15;
		C9B0A50E.Text = "Giao diê\u0323n mơ\u0301i:";
		C9B0A50E.Visible = false;
		FB89630D.AutoSize = true;
		FB89630D.Cursor = System.Windows.Forms.Cursors.Hand;
		FB89630D.Location = new System.Drawing.Point(93, 518);
		FB89630D.MinimumSize = new System.Drawing.Size(45, 22);
		FB89630D.Name = "ckbGiaoDienMoi";
		FB89630D.D93ADCB1 = System.Drawing.Color.Gray;
		FB89630D.Color_2 = System.Drawing.Color.Gainsboro;
		FB89630D.Color_0 = System.Drawing.Color.MediumSlateBlue;
		FB89630D.Color_1 = System.Drawing.Color.WhiteSmoke;
		FB89630D.Size = new System.Drawing.Size(45, 22);
		FB89630D.TabIndex = 14;
		FB89630D.UseVisualStyleBackColor = true;
		FB89630D.Visible = false;
		FB89630D.CheckedChanged += new System.EventHandler(FB89630D_CheckedChanged);
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 500;
		toolTip_0.ReshowDelay = 0;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1183, 546);
		base.Controls.Add(EDAC9CAC);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fThemHanhDong";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fThemHanhDong_Load);
		FBA0E59E.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B70486AD).EndInit();
		bunifuCards1.ResumeLayout(false);
		EDAC9CAC.ResumeLayout(false);
		EDAC9CAC.PerformLayout();
		ResumeLayout(false);
	}
}
