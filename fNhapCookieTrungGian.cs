using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fNhapCookieTrungGian : Form
{
	internal static bool bool_0;

	internal IContainer F59FF9BF = null;

	internal BunifuCards AA10971F;

	internal Panel E4176129;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button A096F737;

	internal Button FBA8E918;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox EC114009;

	internal Label label2;

	internal TextBox txtCookie;

	internal Button AFBFC7A2;

	public fNhapCookieTrungGian()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		bool_0 = false;
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(FBA8E918);
	}

	private void A096F737_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E608C8A7(object sender, EventArgs e)
	{
		GClass21.smethod_0("configGeneral").method_6("cookie", txtCookie.Text);
		GClass21.smethod_2("configGeneral");
		bool_0 = true;
		Close();
	}

	private void A114CA35(object sender, EventArgs e)
	{
		Close();
	}

	private void fNhapCookieTrungGian_Load(object sender, EventArgs e)
	{
		txtCookie.Text = GClass21.smethod_0("configGeneral").method_1("cookie");
	}

	private void AFBFC7A2_Click(object sender, EventArgs e)
	{
		if (ADBF772A.smethod_0(txtCookie.Text, "", "", 0).StartsWith("1|"))
		{
			GClass24.A83252B5("Cookie live!");
		}
		else
		{
			GClass24.A83252B5("Cookie die!");
		}
	}

	protected override void Dispose(bool A338352D)
	{
		if (A338352D && F59FF9BF != null)
		{
			F59FF9BF.Dispose();
		}
		base.Dispose(A338352D);
	}

	private void InitializeComponent()
	{
		F59FF9BF = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fNhapCookieTrungGian));
		AA10971F = new Bunifu.Framework.UI.BunifuCards();
		E4176129 = new System.Windows.Forms.Panel();
		EC114009 = new System.Windows.Forms.PictureBox();
		A096F737 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		FBA8E918 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F59FF9BF);
		label2 = new System.Windows.Forms.Label();
		txtCookie = new System.Windows.Forms.TextBox();
		AFBFC7A2 = new System.Windows.Forms.Button();
		AA10971F.SuspendLayout();
		E4176129.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)EC114009).BeginInit();
		SuspendLayout();
		AA10971F.BackColor = System.Drawing.Color.White;
		AA10971F.BorderRadius = 0;
		AA10971F.BottomSahddow = true;
		AA10971F.color = System.Drawing.Color.SaddleBrown;
		AA10971F.Controls.Add(E4176129);
		AA10971F.Dock = System.Windows.Forms.DockStyle.Top;
		AA10971F.LeftSahddow = false;
		AA10971F.Location = new System.Drawing.Point(0, 0);
		AA10971F.Name = "bunifuCards1";
		AA10971F.RightSahddow = true;
		AA10971F.ShadowDepth = 20;
		AA10971F.Size = new System.Drawing.Size(449, 34);
		AA10971F.TabIndex = 0;
		E4176129.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E4176129.BackColor = System.Drawing.Color.White;
		E4176129.Controls.Add(EC114009);
		E4176129.Controls.Add(A096F737);
		E4176129.Controls.Add(bunifuCustomLabel1);
		E4176129.Location = new System.Drawing.Point(0, 3);
		E4176129.Name = "pnlHeader";
		E4176129.Size = new System.Drawing.Size(449, 28);
		E4176129.TabIndex = 9;
		EC114009.Cursor = System.Windows.Forms.Cursors.Default;
		EC114009.Image = B912121A.D7043492;
		EC114009.Location = new System.Drawing.Point(3, 2);
		EC114009.Name = "pictureBox1";
		EC114009.Size = new System.Drawing.Size(34, 27);
		EC114009.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		EC114009.TabIndex = 17;
		EC114009.TabStop = false;
		A096F737.Cursor = System.Windows.Forms.Cursors.Hand;
		A096F737.Dock = System.Windows.Forms.DockStyle.Right;
		A096F737.FlatAppearance.BorderSize = 0;
		A096F737.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A096F737.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A096F737.ForeColor = System.Drawing.Color.White;
		A096F737.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		A096F737.Location = new System.Drawing.Point(417, 0);
		A096F737.Name = "btnMinimize";
		A096F737.Size = new System.Drawing.Size(32, 28);
		A096F737.TabIndex = 9;
		A096F737.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		A096F737.UseVisualStyleBackColor = true;
		A096F737.Click += new System.EventHandler(A096F737_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(449, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Nhập Cookie trung gian";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FBA8E918.BackColor = System.Drawing.Color.Maroon;
		FBA8E918.Cursor = System.Windows.Forms.Cursors.Hand;
		FBA8E918.FlatAppearance.BorderSize = 0;
		FBA8E918.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FBA8E918.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FBA8E918.ForeColor = System.Drawing.Color.White;
		FBA8E918.Location = new System.Drawing.Point(230, 112);
		FBA8E918.Name = "btnCancel";
		FBA8E918.Size = new System.Drawing.Size(92, 29);
		FBA8E918.TabIndex = 4;
		FBA8E918.Text = "Đo\u0301ng";
		FBA8E918.UseVisualStyleBackColor = false;
		FBA8E918.Click += new System.EventHandler(A114CA35);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(126, 112);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(E608C8A7);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(31, 61);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(112, 16);
		label2.TabIndex = 36;
		label2.Text = "Cookie trung gian:";
		txtCookie.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtCookie.Location = new System.Drawing.Point(147, 58);
		txtCookie.Name = "txtCookie";
		txtCookie.Size = new System.Drawing.Size(196, 23);
		txtCookie.TabIndex = 35;
		AFBFC7A2.Cursor = System.Windows.Forms.Cursors.Hand;
		AFBFC7A2.Location = new System.Drawing.Point(349, 58);
		AFBFC7A2.Name = "btnCheckLiveTokenTg";
		AFBFC7A2.Size = new System.Drawing.Size(65, 23);
		AFBFC7A2.TabIndex = 37;
		AFBFC7A2.Text = "Kiểm tra";
		AFBFC7A2.Click += new System.EventHandler(AFBFC7A2_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(449, 159);
		base.Controls.Add(label2);
		base.Controls.Add(txtCookie);
		base.Controls.Add(AFBFC7A2);
		base.Controls.Add(FBA8E918);
		base.Controls.Add(btnAdd);
		base.Controls.Add(AA10971F);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fNhapCookieTrungGian";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fNhapCookieTrungGian_Load);
		AA10971F.ResumeLayout(false);
		E4176129.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)EC114009).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
