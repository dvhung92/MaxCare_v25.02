using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhHienThi : Form
{
	internal IContainer E9BECE86 = null;

	internal BunifuCards bunifuCards1;

	internal Panel FEAEFA04;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button D92844AF;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl F1B3D0B3;

	internal BunifuCustomLabel lblStatus;

	internal PictureBox pictureBox1;

	internal CheckBox F4903AA8;

	internal CheckBox ckbCookie;

	internal CheckBox CA338C30;

	internal CheckBox ckbTen;

	internal CheckBox ckbBanBe;

	internal CheckBox CEAE4C04;

	internal CheckBox ckbNgaySinh;

	internal CheckBox E636D025;

	internal CheckBox ckbMatKhau;

	internal CheckBox ckbMatKhauMail;

	internal CheckBox ckbOAuth2;

	internal CheckBox EF98AE2A;

	internal CheckBox B012518C;

	internal CheckBox F08B1E29;

	internal CheckBox C736FC0B;

	internal CheckBox AC1036B6;

	internal CheckBox ckbProfile;

	internal CheckBox A6209917;

	internal CheckBox A022A82C;

	internal CheckBox ckbThuMuc;

	internal CheckBox ckbFollow;

	internal CheckBox ckbInteractEnd;

	internal CheckBox ckbMailRecovery;

	internal CheckBox ckbPhone;

	internal CheckBox ckbLocation;

	internal CheckBox ckbDating;

	internal CheckBox ckbAds;

	internal CheckBox ckbBM;

	internal CheckBox ckbHometown;

	internal CheckBox ckbCurrentCity;

	internal CheckBox ckbWallPosts;

	internal CheckBox ckbFbBlock;

	internal CheckBox ckbJob;

	internal CheckBox ABA28704;

	internal CheckBox ckbEmailFull;

	internal CheckBox A3A62D37;

	internal Button F7282204;

	internal CheckBox DD2CA13F;

	internal CheckBox F439519D;

	public fCauHinhHienThi()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void D92844AF_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			A3A62D37.Visible = true;
		}
		else
		{
			Close();
		}
	}

	private void CDB46E1A(object sender, EventArgs e)
	{
		GClass21.smethod_0("configDatagridview").method_6("cToken", F4903AA8.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbCookie", ckbCookie.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbEmail", CA338C30.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbEmailFull", ckbEmailFull.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbTen", ckbTen.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbBanBe", ckbBanBe.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbNhom", CEAE4C04.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbPagePro5", F439519D.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbNgaySinh", ckbNgaySinh.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbGioiTinh", E636D025.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbMatKhau", ckbMatKhau.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbMatKhauMail", ckbMatKhauMail.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbOAuth2", ckbOAuth2.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbMa2FA", EF98AE2A.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbUseragent", B012518C.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbProxy", F08B1E29.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbNgayTao", C736FC0B.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbAvatar", AC1036B6.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbProfile", ckbProfile.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbTinhTrang", A6209917.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbThuMuc", ckbThuMuc.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbGhiChu", A022A82C.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbStatus282", ABA28704.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbFollow", ckbFollow.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbInteractEnd", ckbInteractEnd.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbMailRecovery", ckbMailRecovery.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbPassMailRecovery", DD2CA13F.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbPhone", ckbPhone.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbHometown", ckbHometown.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbLocation", ckbLocation.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbCurrentCity", ckbCurrentCity.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbJob", ckbJob.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbDating", ckbDating.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbAds", ckbAds.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbBM", ckbBM.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbWallPosts", ckbWallPosts.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbFbBlock", ckbFbBlock.Checked);
		GClass21.smethod_0("configDatagridview").method_6("ckbKichBan", A3A62D37.Checked);
		if (EF98AE2A.Checked && !E638E032.smethod_1())
		{
			GClass21.smethod_0("configDatagridview").method_6("ckbMa2FA", false);
		}
		GClass21.smethod_2("configDatagridview");
		Close();
	}

	private void AEB55997(object sender, EventArgs e)
	{
		Close();
	}

	private void lblStatus_Click(object sender, EventArgs e)
	{
	}

	private void fCauHinhHienThi_Load(object sender, EventArgs e)
	{
		F4903AA8.Checked = GClass21.smethod_0("configDatagridview").method_5("cToken");
		ckbCookie.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbCookie");
		CA338C30.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbEmail");
		ckbEmailFull.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbEmailFull");
		ckbTen.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbTen");
		ckbBanBe.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbBanBe");
		CEAE4C04.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbNhom");
		F439519D.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbPagePro5");
		ckbNgaySinh.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbNgaySinh");
		E636D025.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbGioiTinh");
		ckbMatKhau.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhau");
		ckbMatKhauMail.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhauMail");
		ckbOAuth2.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbOAuth2");
		EF98AE2A.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbMa2FA");
		B012518C.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbUseragent");
		F08B1E29.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbProxy");
		C736FC0B.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbNgayTao");
		AC1036B6.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbAvatar");
		ckbProfile.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbProfile");
		A6209917.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbTinhTrang");
		ckbThuMuc.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbThuMuc");
		A022A82C.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbGhiChu");
		ABA28704.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbStatus282");
		ckbFollow.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbFollow");
		ckbInteractEnd.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbInteractEnd");
		ckbMailRecovery.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbMailRecovery");
		DD2CA13F.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbPassMailRecovery");
		ckbPhone.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbPhone");
		ckbHometown.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbHometown");
		ckbLocation.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbLocation");
		ckbCurrentCity.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbCurrentCity");
		ckbJob.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbJob");
		ckbDating.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbDating");
		ckbAds.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbAds");
		ckbBM.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbBM");
		ckbWallPosts.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbWallPosts");
		ckbFbBlock.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbFbBlock");
		A3A62D37.Checked = GClass21.smethod_0("configDatagridview").method_5("ckbKichBan");
		F10B4A22(null, null);
	}

	private void F10B4A22(object sender, EventArgs e)
	{
		if (!CA338C30.Checked)
		{
			ckbEmailFull.Enabled = false;
			ckbEmailFull.Checked = false;
		}
		else
		{
			ckbEmailFull.Enabled = true;
		}
	}

	private void F7282204_Click(object sender, EventArgs e)
	{
		List<string> list = new List<string> { "ckbMatKhau", "ckbTen", "ckbProxy", "ckbInteractEnd", "ckbTinhTrang", "ckbThuMuc", "ckbEmail" };
		List<CheckBox> list2 = base.Controls.OfType<CheckBox>().ToList();
		foreach (CheckBox item in list2)
		{
			item.Checked = list.Contains(item.Name);
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && E9BECE86 != null)
		{
			E9BECE86.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		E9BECE86 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhHienThi));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		FEAEFA04 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D92844AF = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		F1B3D0B3 = new Bunifu.Framework.UI.BunifuDragControl(E9BECE86);
		lblStatus = new Bunifu.Framework.UI.BunifuCustomLabel();
		F4903AA8 = new System.Windows.Forms.CheckBox();
		ckbCookie = new System.Windows.Forms.CheckBox();
		CA338C30 = new System.Windows.Forms.CheckBox();
		ckbTen = new System.Windows.Forms.CheckBox();
		ckbBanBe = new System.Windows.Forms.CheckBox();
		CEAE4C04 = new System.Windows.Forms.CheckBox();
		ckbNgaySinh = new System.Windows.Forms.CheckBox();
		E636D025 = new System.Windows.Forms.CheckBox();
		ckbMatKhau = new System.Windows.Forms.CheckBox();
		ckbMatKhauMail = new System.Windows.Forms.CheckBox();
		ckbOAuth2 = new System.Windows.Forms.CheckBox();
		EF98AE2A = new System.Windows.Forms.CheckBox();
		B012518C = new System.Windows.Forms.CheckBox();
		F08B1E29 = new System.Windows.Forms.CheckBox();
		C736FC0B = new System.Windows.Forms.CheckBox();
		AC1036B6 = new System.Windows.Forms.CheckBox();
		ckbProfile = new System.Windows.Forms.CheckBox();
		A6209917 = new System.Windows.Forms.CheckBox();
		A022A82C = new System.Windows.Forms.CheckBox();
		ckbThuMuc = new System.Windows.Forms.CheckBox();
		ckbFollow = new System.Windows.Forms.CheckBox();
		ckbInteractEnd = new System.Windows.Forms.CheckBox();
		ckbMailRecovery = new System.Windows.Forms.CheckBox();
		ckbPhone = new System.Windows.Forms.CheckBox();
		ckbLocation = new System.Windows.Forms.CheckBox();
		ckbDating = new System.Windows.Forms.CheckBox();
		ckbAds = new System.Windows.Forms.CheckBox();
		ckbBM = new System.Windows.Forms.CheckBox();
		ckbHometown = new System.Windows.Forms.CheckBox();
		ckbCurrentCity = new System.Windows.Forms.CheckBox();
		ckbWallPosts = new System.Windows.Forms.CheckBox();
		ckbFbBlock = new System.Windows.Forms.CheckBox();
		ckbJob = new System.Windows.Forms.CheckBox();
		ABA28704 = new System.Windows.Forms.CheckBox();
		ckbEmailFull = new System.Windows.Forms.CheckBox();
		A3A62D37 = new System.Windows.Forms.CheckBox();
		F7282204 = new System.Windows.Forms.Button();
		DD2CA13F = new System.Windows.Forms.CheckBox();
		F439519D = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		FEAEFA04.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(FEAEFA04);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(613, 38);
		bunifuCards1.TabIndex = 0;
		FEAEFA04.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FEAEFA04.BackColor = System.Drawing.Color.White;
		FEAEFA04.Controls.Add(pictureBox1);
		FEAEFA04.Controls.Add(D92844AF);
		FEAEFA04.Controls.Add(bunifuCustomLabel1);
		FEAEFA04.Location = new System.Drawing.Point(0, 5);
		FEAEFA04.Name = "pnlHeader";
		FEAEFA04.Size = new System.Drawing.Size(613, 32);
		FEAEFA04.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		D92844AF.Cursor = System.Windows.Forms.Cursors.Hand;
		D92844AF.Dock = System.Windows.Forms.DockStyle.Right;
		D92844AF.FlatAppearance.BorderSize = 0;
		D92844AF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D92844AF.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D92844AF.ForeColor = System.Drawing.Color.White;
		D92844AF.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		D92844AF.Location = new System.Drawing.Point(581, 0);
		D92844AF.Name = "btnMinimize";
		D92844AF.Size = new System.Drawing.Size(32, 32);
		D92844AF.TabIndex = 9;
		D92844AF.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D92844AF.UseVisualStyleBackColor = true;
		D92844AF.Click += new System.EventHandler(D92844AF_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(613, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh hiê\u0309n thi\u0323";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(369, 294);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(AEB55997);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(265, 294);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(CDB46E1A);
		F1B3D0B3.Fixed = true;
		F1B3D0B3.Horizontal = true;
		F1B3D0B3.TargetControl = bunifuCustomLabel1;
		F1B3D0B3.Vertical = true;
		lblStatus.BackColor = System.Drawing.Color.Transparent;
		lblStatus.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblStatus.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatus.ForeColor = System.Drawing.Color.Black;
		lblStatus.Location = new System.Drawing.Point(51, 41);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(384, 32);
		lblStatus.TabIndex = 21;
		lblStatus.Text = "Vui lo\u0300ng cho\u0323n như\u0303ng cô\u0323t câ\u0300n hiê\u0309n thi\u0323!";
		lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		lblStatus.Click += new System.EventHandler(lblStatus_Click);
		F4903AA8.AutoSize = true;
		F4903AA8.Cursor = System.Windows.Forms.Cursors.Hand;
		F4903AA8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F4903AA8.Location = new System.Drawing.Point(31, 137);
		F4903AA8.Name = "ckbToken";
		F4903AA8.Size = new System.Drawing.Size(61, 20);
		F4903AA8.TabIndex = 22;
		F4903AA8.Text = "Token";
		F4903AA8.UseVisualStyleBackColor = true;
		ckbCookie.AutoSize = true;
		ckbCookie.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCookie.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbCookie.Location = new System.Drawing.Point(31, 163);
		ckbCookie.Name = "ckbCookie";
		ckbCookie.Size = new System.Drawing.Size(64, 20);
		ckbCookie.TabIndex = 22;
		ckbCookie.Text = "Cookie";
		ckbCookie.UseVisualStyleBackColor = true;
		CA338C30.AutoSize = true;
		CA338C30.Cursor = System.Windows.Forms.Cursors.Hand;
		CA338C30.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		CA338C30.Location = new System.Drawing.Point(31, 189);
		CA338C30.Name = "ckbEmail";
		CA338C30.Size = new System.Drawing.Size(57, 20);
		CA338C30.TabIndex = 22;
		CA338C30.Text = "Email";
		CA338C30.UseVisualStyleBackColor = true;
		CA338C30.CheckedChanged += new System.EventHandler(F10B4A22);
		ckbTen.AutoSize = true;
		ckbTen.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTen.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbTen.Location = new System.Drawing.Point(158, 85);
		ckbTen.Name = "ckbTen";
		ckbTen.Size = new System.Drawing.Size(48, 20);
		ckbTen.TabIndex = 22;
		ckbTen.Text = "Tên";
		ckbTen.UseVisualStyleBackColor = true;
		ckbBanBe.AutoSize = true;
		ckbBanBe.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBanBe.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbBanBe.Location = new System.Drawing.Point(158, 137);
		ckbBanBe.Name = "ckbBanBe";
		ckbBanBe.Size = new System.Drawing.Size(65, 20);
		ckbBanBe.TabIndex = 22;
		ckbBanBe.Text = "Ba\u0323n be\u0300";
		ckbBanBe.UseVisualStyleBackColor = true;
		CEAE4C04.AutoSize = true;
		CEAE4C04.Cursor = System.Windows.Forms.Cursors.Hand;
		CEAE4C04.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		CEAE4C04.Location = new System.Drawing.Point(158, 163);
		CEAE4C04.Name = "ckbNhom";
		CEAE4C04.Size = new System.Drawing.Size(59, 20);
		CEAE4C04.TabIndex = 22;
		CEAE4C04.Text = "Nho\u0301m";
		CEAE4C04.UseVisualStyleBackColor = true;
		ckbNgaySinh.AutoSize = true;
		ckbNgaySinh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbNgaySinh.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbNgaySinh.Location = new System.Drawing.Point(265, 85);
		ckbNgaySinh.Name = "ckbNgaySinh";
		ckbNgaySinh.Size = new System.Drawing.Size(81, 20);
		ckbNgaySinh.TabIndex = 22;
		ckbNgaySinh.Text = "Nga\u0300y sinh";
		ckbNgaySinh.UseVisualStyleBackColor = true;
		E636D025.AutoSize = true;
		E636D025.Cursor = System.Windows.Forms.Cursors.Hand;
		E636D025.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E636D025.Location = new System.Drawing.Point(265, 137);
		E636D025.Name = "ckbGioiTinh";
		E636D025.Size = new System.Drawing.Size(72, 20);
		E636D025.TabIndex = 22;
		E636D025.Text = "Giơ\u0301i ti\u0301nh";
		E636D025.UseVisualStyleBackColor = true;
		ckbMatKhau.AutoSize = true;
		ckbMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbMatKhau.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbMatKhau.Location = new System.Drawing.Point(31, 85);
		ckbMatKhau.Name = "ckbMatKhau";
		ckbMatKhau.Size = new System.Drawing.Size(78, 20);
		ckbMatKhau.TabIndex = 22;
		ckbMatKhau.Text = "Mâ\u0323t khâ\u0309u";
		ckbMatKhau.UseVisualStyleBackColor = true;
		ckbMatKhauMail.AutoSize = true;
		ckbMatKhauMail.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbMatKhauMail.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbMatKhauMail.Location = new System.Drawing.Point(31, 215);
		ckbMatKhauMail.Name = "ckbMatKhauMail";
		ckbMatKhauMail.Size = new System.Drawing.Size(106, 20);
		ckbMatKhauMail.TabIndex = 22;
		ckbMatKhauMail.Text = "Mâ\u0323t khâ\u0309u mail";
		ckbMatKhauMail.UseVisualStyleBackColor = true;
		ckbOAuth2.AutoSize = true;
		ckbOAuth2.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbOAuth2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbOAuth2.Location = new System.Drawing.Point(158, 215);
		ckbOAuth2.Name = "ckbOAuth2";
		ckbOAuth2.Size = new System.Drawing.Size(68, 20);
		ckbOAuth2.TabIndex = 22;
		ckbOAuth2.Text = "OAuth2";
		ckbOAuth2.UseVisualStyleBackColor = true;
		EF98AE2A.AutoSize = true;
		EF98AE2A.Cursor = System.Windows.Forms.Cursors.Hand;
		EF98AE2A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EF98AE2A.Location = new System.Drawing.Point(31, 111);
		EF98AE2A.Name = "ckbMa2FA";
		EF98AE2A.Size = new System.Drawing.Size(69, 20);
		EF98AE2A.TabIndex = 22;
		EF98AE2A.Text = "Ma\u0303 2FA";
		EF98AE2A.UseVisualStyleBackColor = true;
		B012518C.AutoSize = true;
		B012518C.Cursor = System.Windows.Forms.Cursors.Hand;
		B012518C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B012518C.Location = new System.Drawing.Point(265, 163);
		B012518C.Name = "ckbUseragent";
		B012518C.Size = new System.Drawing.Size(84, 20);
		B012518C.TabIndex = 22;
		B012518C.Text = "Useragent";
		B012518C.UseVisualStyleBackColor = true;
		F08B1E29.AutoSize = true;
		F08B1E29.Cursor = System.Windows.Forms.Cursors.Hand;
		F08B1E29.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F08B1E29.Location = new System.Drawing.Point(265, 189);
		F08B1E29.Name = "ckbProxy";
		F08B1E29.Size = new System.Drawing.Size(57, 20);
		F08B1E29.TabIndex = 22;
		F08B1E29.Text = "Proxy";
		F08B1E29.UseVisualStyleBackColor = true;
		C736FC0B.AutoSize = true;
		C736FC0B.Cursor = System.Windows.Forms.Cursors.Hand;
		C736FC0B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C736FC0B.Location = new System.Drawing.Point(265, 215);
		C736FC0B.Name = "ckbNgayTao";
		C736FC0B.Size = new System.Drawing.Size(76, 20);
		C736FC0B.TabIndex = 22;
		C736FC0B.Text = "Nga\u0300y ta\u0323o";
		C736FC0B.UseVisualStyleBackColor = true;
		AC1036B6.AutoSize = true;
		AC1036B6.Cursor = System.Windows.Forms.Cursors.Hand;
		AC1036B6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AC1036B6.Location = new System.Drawing.Point(265, 241);
		AC1036B6.Name = "ckbAvatar";
		AC1036B6.Size = new System.Drawing.Size(63, 20);
		AC1036B6.TabIndex = 22;
		AC1036B6.Text = "Avatar";
		AC1036B6.UseVisualStyleBackColor = true;
		ckbProfile.AutoSize = true;
		ckbProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbProfile.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbProfile.Location = new System.Drawing.Point(373, 85);
		ckbProfile.Name = "ckbProfile";
		ckbProfile.Size = new System.Drawing.Size(62, 20);
		ckbProfile.TabIndex = 22;
		ckbProfile.Text = "Profile";
		ckbProfile.UseVisualStyleBackColor = true;
		A6209917.AutoSize = true;
		A6209917.Cursor = System.Windows.Forms.Cursors.Hand;
		A6209917.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A6209917.Location = new System.Drawing.Point(373, 137);
		A6209917.Name = "ckbTinhTrang";
		A6209917.Size = new System.Drawing.Size(85, 20);
		A6209917.TabIndex = 22;
		A6209917.Text = "Ti\u0300nh tra\u0323ng";
		A6209917.UseVisualStyleBackColor = true;
		A022A82C.AutoSize = true;
		A022A82C.Cursor = System.Windows.Forms.Cursors.Hand;
		A022A82C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A022A82C.Location = new System.Drawing.Point(373, 189);
		A022A82C.Name = "ckbGhiChu";
		A022A82C.Size = new System.Drawing.Size(68, 20);
		A022A82C.TabIndex = 22;
		A022A82C.Text = "Ghi chú";
		A022A82C.UseVisualStyleBackColor = true;
		ckbThuMuc.AutoSize = true;
		ckbThuMuc.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThuMuc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbThuMuc.Location = new System.Drawing.Point(373, 163);
		ckbThuMuc.Name = "ckbThuMuc";
		ckbThuMuc.Size = new System.Drawing.Size(77, 20);
		ckbThuMuc.TabIndex = 22;
		ckbThuMuc.Text = "Thư mục";
		ckbThuMuc.UseVisualStyleBackColor = true;
		ckbFollow.AutoSize = true;
		ckbFollow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFollow.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbFollow.Location = new System.Drawing.Point(158, 111);
		ckbFollow.Name = "ckbFollow";
		ckbFollow.Size = new System.Drawing.Size(76, 20);
		ckbFollow.TabIndex = 22;
		ckbFollow.Text = "Theo do\u0303i";
		ckbFollow.UseVisualStyleBackColor = true;
		ckbInteractEnd.AutoSize = true;
		ckbInteractEnd.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbInteractEnd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbInteractEnd.Location = new System.Drawing.Point(373, 111);
		ckbInteractEnd.Name = "ckbInteractEnd";
		ckbInteractEnd.Size = new System.Drawing.Size(111, 20);
		ckbInteractEnd.TabIndex = 22;
		ckbInteractEnd.Text = "Tương ta\u0301c cuô\u0301i";
		ckbInteractEnd.UseVisualStyleBackColor = true;
		ckbMailRecovery.AutoSize = true;
		ckbMailRecovery.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbMailRecovery.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbMailRecovery.Location = new System.Drawing.Point(30, 241);
		ckbMailRecovery.Name = "ckbMailRecovery";
		ckbMailRecovery.Size = new System.Drawing.Size(107, 20);
		ckbMailRecovery.TabIndex = 22;
		ckbMailRecovery.Text = "Mail khôi phục";
		ckbMailRecovery.UseVisualStyleBackColor = true;
		ckbPhone.AutoSize = true;
		ckbPhone.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbPhone.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbPhone.Location = new System.Drawing.Point(265, 111);
		ckbPhone.Name = "ckbPhone";
		ckbPhone.Size = new System.Drawing.Size(61, 20);
		ckbPhone.TabIndex = 22;
		ckbPhone.Text = "Phone";
		ckbPhone.UseVisualStyleBackColor = true;
		ckbLocation.AutoSize = true;
		ckbLocation.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLocation.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbLocation.Location = new System.Drawing.Point(496, 111);
		ckbLocation.Name = "ckbLocation";
		ckbLocation.Size = new System.Drawing.Size(73, 20);
		ckbLocation.TabIndex = 22;
		ckbLocation.Text = "Location";
		ckbLocation.UseVisualStyleBackColor = true;
		ckbDating.AutoSize = true;
		ckbDating.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDating.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbDating.Location = new System.Drawing.Point(373, 215);
		ckbDating.Name = "ckbDating";
		ckbDating.Size = new System.Drawing.Size(62, 20);
		ckbDating.TabIndex = 22;
		ckbDating.Text = "Dating";
		ckbDating.UseVisualStyleBackColor = true;
		ckbAds.AutoSize = true;
		ckbAds.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAds.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbAds.Location = new System.Drawing.Point(496, 85);
		ckbAds.Name = "ckbAds";
		ckbAds.Size = new System.Drawing.Size(47, 20);
		ckbAds.TabIndex = 22;
		ckbAds.Text = "Ads";
		ckbAds.UseVisualStyleBackColor = true;
		ckbBM.AutoSize = true;
		ckbBM.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbBM.Location = new System.Drawing.Point(547, 85);
		ckbBM.Name = "ckbBM";
		ckbBM.Size = new System.Drawing.Size(43, 20);
		ckbBM.TabIndex = 22;
		ckbBM.Text = "BM";
		ckbBM.UseVisualStyleBackColor = true;
		ckbHometown.AutoSize = true;
		ckbHometown.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHometown.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbHometown.Location = new System.Drawing.Point(496, 137);
		ckbHometown.Name = "ckbHometown";
		ckbHometown.Size = new System.Drawing.Size(87, 20);
		ckbHometown.TabIndex = 22;
		ckbHometown.Text = "Hometown";
		ckbHometown.UseVisualStyleBackColor = true;
		ckbCurrentCity.AutoSize = true;
		ckbCurrentCity.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCurrentCity.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbCurrentCity.Location = new System.Drawing.Point(496, 163);
		ckbCurrentCity.Name = "ckbCurrentCity";
		ckbCurrentCity.Size = new System.Drawing.Size(94, 20);
		ckbCurrentCity.TabIndex = 22;
		ckbCurrentCity.Text = "Current City";
		ckbCurrentCity.UseVisualStyleBackColor = true;
		ckbWallPosts.AutoSize = true;
		ckbWallPosts.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWallPosts.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbWallPosts.Location = new System.Drawing.Point(496, 241);
		ckbWallPosts.Name = "ckbWallPosts";
		ckbWallPosts.Size = new System.Drawing.Size(85, 20);
		ckbWallPosts.TabIndex = 22;
		ckbWallPosts.Text = "Wall posts";
		ckbWallPosts.UseVisualStyleBackColor = true;
		ckbFbBlock.AutoSize = true;
		ckbFbBlock.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFbBlock.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbFbBlock.Location = new System.Drawing.Point(496, 215);
		ckbFbBlock.Name = "ckbFbBlock";
		ckbFbBlock.Size = new System.Drawing.Size(73, 20);
		ckbFbBlock.TabIndex = 22;
		ckbFbBlock.Text = "Fb Block";
		ckbFbBlock.UseVisualStyleBackColor = true;
		ckbJob.AutoSize = true;
		ckbJob.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbJob.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbJob.Location = new System.Drawing.Point(496, 189);
		ckbJob.Name = "ckbJob";
		ckbJob.Size = new System.Drawing.Size(45, 20);
		ckbJob.TabIndex = 22;
		ckbJob.Text = "Job";
		ckbJob.UseVisualStyleBackColor = true;
		ABA28704.AutoSize = true;
		ABA28704.Cursor = System.Windows.Forms.Cursors.Hand;
		ABA28704.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ABA28704.Location = new System.Drawing.Point(373, 241);
		ABA28704.Name = "ckbStatus282";
		ABA28704.Size = new System.Drawing.Size(87, 20);
		ABA28704.TabIndex = 22;
		ABA28704.Text = "Status 282";
		ABA28704.UseVisualStyleBackColor = true;
		ckbEmailFull.AutoSize = true;
		ckbEmailFull.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbEmailFull.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbEmailFull.Location = new System.Drawing.Point(85, 189);
		ckbEmailFull.Name = "ckbEmailFull";
		ckbEmailFull.Size = new System.Drawing.Size(46, 20);
		ckbEmailFull.TabIndex = 22;
		ckbEmailFull.Text = "Full";
		ckbEmailFull.UseVisualStyleBackColor = true;
		A3A62D37.AutoSize = true;
		A3A62D37.Cursor = System.Windows.Forms.Cursors.Hand;
		A3A62D37.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A3A62D37.Location = new System.Drawing.Point(496, 376);
		A3A62D37.Name = "ckbKichBan";
		A3A62D37.Size = new System.Drawing.Size(74, 20);
		A3A62D37.TabIndex = 22;
		A3A62D37.Text = "Kịch bản";
		A3A62D37.UseVisualStyleBackColor = true;
		A3A62D37.Visible = false;
		F7282204.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F7282204.BackColor = System.Drawing.Color.FromArgb(255, 128, 0);
		F7282204.Cursor = System.Windows.Forms.Cursors.Hand;
		F7282204.FlatAppearance.BorderSize = 0;
		F7282204.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F7282204.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F7282204.ForeColor = System.Drawing.Color.White;
		F7282204.Location = new System.Drawing.Point(133, 294);
		F7282204.Name = "button1";
		F7282204.Size = new System.Drawing.Size(119, 29);
		F7282204.TabIndex = 3;
		F7282204.Text = "Hiê\u0309n thi\u0323 tô\u0301i ưu";
		F7282204.UseVisualStyleBackColor = false;
		F7282204.Click += new System.EventHandler(F7282204_Click);
		DD2CA13F.AutoSize = true;
		DD2CA13F.Cursor = System.Windows.Forms.Cursors.Hand;
		DD2CA13F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DD2CA13F.Location = new System.Drawing.Point(30, 267);
		DD2CA13F.Name = "ckbPassMailRecovery";
		DD2CA13F.Size = new System.Drawing.Size(138, 20);
		DD2CA13F.TabIndex = 23;
		DD2CA13F.Text = "Pass mail khôi phu\u0323c";
		DD2CA13F.UseVisualStyleBackColor = true;
		F439519D.AutoSize = true;
		F439519D.Cursor = System.Windows.Forms.Cursors.Hand;
		F439519D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F439519D.Location = new System.Drawing.Point(158, 189);
		F439519D.Name = "ckbPagePro5";
		F439519D.Size = new System.Drawing.Size(54, 20);
		F439519D.TabIndex = 22;
		F439519D.Text = "Page";
		F439519D.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(613, 335);
		base.Controls.Add(DD2CA13F);
		base.Controls.Add(ckbNgaySinh);
		base.Controls.Add(ckbThuMuc);
		base.Controls.Add(ckbPhone);
		base.Controls.Add(ckbBM);
		base.Controls.Add(ckbAds);
		base.Controls.Add(ckbDating);
		base.Controls.Add(ckbFbBlock);
		base.Controls.Add(A3A62D37);
		base.Controls.Add(ckbWallPosts);
		base.Controls.Add(ckbJob);
		base.Controls.Add(ckbCurrentCity);
		base.Controls.Add(ckbHometown);
		base.Controls.Add(ckbLocation);
		base.Controls.Add(ckbMailRecovery);
		base.Controls.Add(ABA28704);
		base.Controls.Add(A022A82C);
		base.Controls.Add(ckbInteractEnd);
		base.Controls.Add(A6209917);
		base.Controls.Add(ckbProfile);
		base.Controls.Add(AC1036B6);
		base.Controls.Add(C736FC0B);
		base.Controls.Add(F08B1E29);
		base.Controls.Add(B012518C);
		base.Controls.Add(EF98AE2A);
		base.Controls.Add(ckbOAuth2);
		base.Controls.Add(ckbMatKhauMail);
		base.Controls.Add(ckbMatKhau);
		base.Controls.Add(E636D025);
		base.Controls.Add(F439519D);
		base.Controls.Add(CEAE4C04);
		base.Controls.Add(ckbFollow);
		base.Controls.Add(ckbBanBe);
		base.Controls.Add(ckbTen);
		base.Controls.Add(ckbEmailFull);
		base.Controls.Add(CA338C30);
		base.Controls.Add(ckbCookie);
		base.Controls.Add(F4903AA8);
		base.Controls.Add(lblStatus);
		base.Controls.Add(btnCancel);
		base.Controls.Add(F7282204);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhHienThi";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhHienThi_Load);
		bunifuCards1.ResumeLayout(false);
		FEAEFA04.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
