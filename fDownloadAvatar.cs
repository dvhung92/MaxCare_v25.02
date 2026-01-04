using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fDownloadAvatar : Form
{
	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button AC0B18AF;

	internal Button DAAFD831;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal Button metroButton1;

	internal TextBox EBB08A21;

	internal Label label1;

	internal CheckBox C0A9C42B;

	public fDownloadAvatar()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		bool_0 = false;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DAAFD831_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configGeneral").method_6("pathFolderAvatar", EBB08A21.Text);
		GClass21.smethod_0("configGeneral").method_6("ckbDownAvatarUseProxy", C0A9C42B.Checked);
		GClass21.smethod_2("configGeneral");
		bool_0 = true;
		Close();
	}

	private void F824AB20(object sender, EventArgs e)
	{
		Close();
	}

	private void fDownloadAvatar_Load(object sender, EventArgs e)
	{
		EBB08A21.Text = GClass21.smethod_0("configGeneral").method_1("pathFolderAvatar");
		C0A9C42B.Checked = GClass21.smethod_0("configGeneral").method_5("ckbDownAvatarUseProxy");
	}

	private void metroButton1_Click(object sender, EventArgs e)
	{
		string value = GClass6.smethod_33();
		if (!string.IsNullOrEmpty(value))
		{
			EBB08A21.Text = value;
		}
	}

	protected override void Dispose(bool D3068512)
	{
		if (D3068512 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(D3068512);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fDownloadAvatar));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		AC0B18AF = new System.Windows.Forms.Button();
		DAAFD831 = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		metroButton1 = new System.Windows.Forms.Button();
		EBB08A21 = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		C0A9C42B = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(449, 34);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(449, 28);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(417, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 28);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(449, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Cấu hình Tải xuống avatar";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AC0B18AF.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AC0B18AF.BackColor = System.Drawing.Color.Maroon;
		AC0B18AF.Cursor = System.Windows.Forms.Cursors.Hand;
		AC0B18AF.FlatAppearance.BorderSize = 0;
		AC0B18AF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AC0B18AF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AC0B18AF.ForeColor = System.Drawing.Color.White;
		AC0B18AF.Location = new System.Drawing.Point(231, 122);
		AC0B18AF.Name = "btnCancel";
		AC0B18AF.Size = new System.Drawing.Size(92, 29);
		AC0B18AF.TabIndex = 4;
		AC0B18AF.Text = "Đo\u0301ng";
		AC0B18AF.UseVisualStyleBackColor = false;
		AC0B18AF.Click += new System.EventHandler(F824AB20);
		DAAFD831.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		DAAFD831.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		DAAFD831.Cursor = System.Windows.Forms.Cursors.Hand;
		DAAFD831.FlatAppearance.BorderSize = 0;
		DAAFD831.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DAAFD831.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DAAFD831.ForeColor = System.Drawing.Color.White;
		DAAFD831.Location = new System.Drawing.Point(127, 122);
		DAAFD831.Name = "btnAdd";
		DAAFD831.Size = new System.Drawing.Size(92, 29);
		DAAFD831.TabIndex = 3;
		DAAFD831.Text = "Lưu";
		DAAFD831.UseVisualStyleBackColor = false;
		DAAFD831.Click += new System.EventHandler(DAAFD831_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton1.Location = new System.Drawing.Point(349, 55);
		metroButton1.Name = "metroButton1";
		metroButton1.Size = new System.Drawing.Size(61, 25);
		metroButton1.TabIndex = 37;
		metroButton1.Text = "Chọn";
		metroButton1.Click += new System.EventHandler(metroButton1_Click);
		EBB08A21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EBB08A21.Location = new System.Drawing.Point(147, 56);
		EBB08A21.Name = "txtPathFolder";
		EBB08A21.Size = new System.Drawing.Size(196, 23);
		EBB08A21.TabIndex = 35;
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(31, 59);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(93, 16);
		label1.TabIndex = 36;
		label1.Text = "Nơi lưu Avatar:";
		C0A9C42B.AutoSize = true;
		C0A9C42B.Cursor = System.Windows.Forms.Cursors.Hand;
		C0A9C42B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C0A9C42B.Location = new System.Drawing.Point(34, 85);
		C0A9C42B.Name = "ckbUseProxy";
		C0A9C42B.Size = new System.Drawing.Size(281, 20);
		C0A9C42B.TabIndex = 38;
		C0A9C42B.Text = "Sử dụng proxy đã gán mỗi tài khoản để chạy";
		C0A9C42B.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(449, 166);
		base.Controls.Add(C0A9C42B);
		base.Controls.Add(label1);
		base.Controls.Add(EBB08A21);
		base.Controls.Add(metroButton1);
		base.Controls.Add(AC0B18AF);
		base.Controls.Add(DAAFD831);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fDownloadAvatar";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fDownloadAvatar_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
