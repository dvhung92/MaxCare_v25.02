using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhKhoiPhucMatKhau : Form
{
	internal static bool bool_0;

	internal IContainer D1802B9B = null;

	internal Button btnCancel;

	internal Button BB9DD488;

	internal BunifuDragControl ECBB9029;

	internal RadioButton rbPassNgauNhien;

	internal RadioButton rbPassTuDat;

	internal TextBox txtPass;

	internal BunifuCards D5241907;

	internal Button btnClose;

	internal PictureBox A838D8B1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel F3358601;

	internal CheckBox ckbKhongSuDungProfile;

	internal CheckBox C2BD2A2B;

	internal CheckBox ckbQuenMatKhauByChrome;

	public fCauHinhKhoiPhucMatKhau()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		bool_0 = false;
	}

	private void BB9DD488_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (rbPassNgauNhien.Checked)
		{
			num = 1;
		}
		GClass21.smethod_0("configGeneral").method_6("typePass", num);
		GClass21.smethod_0("configGeneral").method_6("txtPass", txtPass.Text.Trim());
		GClass21.smethod_0("configGeneral").method_6("ckbKillSession", C2BD2A2B.Checked);
		GClass21.smethod_0("configGeneral").method_6("ckbKhongSuDungProfile", ckbKhongSuDungProfile.Checked);
		GClass21.smethod_0("configGeneral").method_6("ckbQuenMatKhauByChrome", ckbQuenMatKhauByChrome.Checked);
		GClass21.smethod_2("configGeneral");
		bool_0 = true;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B08DCB1E(object sender, EventArgs e)
	{
		if (GClass21.smethod_0("configGeneral").method_4("typePass") == 0)
		{
			rbPassTuDat.Checked = true;
		}
		else
		{
			rbPassNgauNhien.Checked = true;
		}
		txtPass.Text = GClass21.smethod_0("configGeneral").method_1("txtPass");
		C2BD2A2B.Checked = GClass21.smethod_0("configGeneral").method_5("ckbKillSession");
		ckbKhongSuDungProfile.Checked = GClass21.smethod_0("configGeneral").method_5("ckbKhongSuDungProfile");
		ckbQuenMatKhauByChrome.Checked = GClass21.smethod_0("configGeneral").method_5("ckbQuenMatKhauByChrome");
		BBB9431E(null, null);
	}

	private void BBB9431E(object sender, EventArgs e)
	{
		txtPass.Enabled = rbPassTuDat.Checked;
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	protected override void Dispose(bool CB307039)
	{
		if (CB307039 && D1802B9B != null)
		{
			D1802B9B.Dispose();
		}
		base.Dispose(CB307039);
	}

	private void InitializeComponent()
	{
		D1802B9B = new System.ComponentModel.Container();
		btnCancel = new System.Windows.Forms.Button();
		BB9DD488 = new System.Windows.Forms.Button();
		ECBB9029 = new Bunifu.Framework.UI.BunifuDragControl(D1802B9B);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		rbPassNgauNhien = new System.Windows.Forms.RadioButton();
		rbPassTuDat = new System.Windows.Forms.RadioButton();
		txtPass = new System.Windows.Forms.TextBox();
		D5241907 = new Bunifu.Framework.UI.BunifuCards();
		btnClose = new System.Windows.Forms.Button();
		A838D8B1 = new System.Windows.Forms.PictureBox();
		F3358601 = new System.Windows.Forms.Panel();
		C2BD2A2B = new System.Windows.Forms.CheckBox();
		ckbQuenMatKhauByChrome = new System.Windows.Forms.CheckBox();
		ckbKhongSuDungProfile = new System.Windows.Forms.CheckBox();
		D5241907.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A838D8B1).BeginInit();
		F3358601.SuspendLayout();
		SuspendLayout();
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(172, 188);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		BB9DD488.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BB9DD488.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		BB9DD488.Cursor = System.Windows.Forms.Cursors.Hand;
		BB9DD488.FlatAppearance.BorderSize = 0;
		BB9DD488.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BB9DD488.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BB9DD488.ForeColor = System.Drawing.Color.White;
		BB9DD488.Location = new System.Drawing.Point(68, 188);
		BB9DD488.Name = "btnAdd";
		BB9DD488.Size = new System.Drawing.Size(92, 29);
		BB9DD488.TabIndex = 3;
		BB9DD488.Text = "Lưu";
		BB9DD488.UseVisualStyleBackColor = false;
		BB9DD488.Click += new System.EventHandler(BB9DD488_Click);
		ECBB9029.Fixed = true;
		ECBB9029.Horizontal = true;
		ECBB9029.TargetControl = bunifuCustomLabel1;
		ECBB9029.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(330, 38);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Khôi phục mật khẩu";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		rbPassNgauNhien.AutoSize = true;
		rbPassNgauNhien.Cursor = System.Windows.Forms.Cursors.Hand;
		rbPassNgauNhien.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbPassNgauNhien.Location = new System.Drawing.Point(27, 81);
		rbPassNgauNhien.Name = "rbPassNgauNhien";
		rbPassNgauNhien.Size = new System.Drawing.Size(144, 20);
		rbPassNgauNhien.TabIndex = 5;
		rbPassNgauNhien.TabStop = true;
		rbPassNgauNhien.Text = "Mâ\u0323t khâ\u0309u ngẫu nhiên";
		rbPassNgauNhien.UseVisualStyleBackColor = true;
		rbPassTuDat.AutoSize = true;
		rbPassTuDat.Cursor = System.Windows.Forms.Cursors.Hand;
		rbPassTuDat.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbPassTuDat.Location = new System.Drawing.Point(27, 55);
		rbPassTuDat.Name = "rbPassTuDat";
		rbPassTuDat.Size = new System.Drawing.Size(130, 20);
		rbPassTuDat.TabIndex = 6;
		rbPassTuDat.TabStop = true;
		rbPassTuDat.Text = "Mâ\u0323t khâ\u0309u chỉ định:";
		rbPassTuDat.UseVisualStyleBackColor = true;
		rbPassTuDat.CheckedChanged += new System.EventHandler(BBB9431E);
		txtPass.Location = new System.Drawing.Point(163, 54);
		txtPass.Name = "txtPass";
		txtPass.Size = new System.Drawing.Size(132, 23);
		txtPass.TabIndex = 7;
		D5241907.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D5241907.BackColor = System.Drawing.Color.White;
		D5241907.BorderRadius = 0;
		D5241907.BottomSahddow = true;
		D5241907.color = System.Drawing.Color.DarkViolet;
		D5241907.Controls.Add(btnClose);
		D5241907.Controls.Add(A838D8B1);
		D5241907.Controls.Add(bunifuCustomLabel1);
		D5241907.LeftSahddow = false;
		D5241907.Location = new System.Drawing.Point(1, 0);
		D5241907.Name = "bunifuCards1";
		D5241907.RightSahddow = true;
		D5241907.ShadowDepth = 20;
		D5241907.Size = new System.Drawing.Size(330, 38);
		D5241907.TabIndex = 29;
		btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnClose.ForeColor = System.Drawing.Color.White;
		btnClose.Image = B912121A.ABAADE0C;
		btnClose.Location = new System.Drawing.Point(298, 5);
		btnClose.Name = "btnClose";
		btnClose.Size = new System.Drawing.Size(30, 30);
		btnClose.TabIndex = 77;
		btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnClose.UseVisualStyleBackColor = true;
		btnClose.Click += new System.EventHandler(btnClose_Click);
		A838D8B1.Cursor = System.Windows.Forms.Cursors.Default;
		A838D8B1.Image = B912121A.D7043492;
		A838D8B1.Location = new System.Drawing.Point(2, 6);
		A838D8B1.Name = "pictureBox1";
		A838D8B1.Size = new System.Drawing.Size(34, 27);
		A838D8B1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		A838D8B1.TabIndex = 76;
		A838D8B1.TabStop = false;
		F3358601.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F3358601.Controls.Add(txtPass);
		F3358601.Controls.Add(C2BD2A2B);
		F3358601.Controls.Add(ckbQuenMatKhauByChrome);
		F3358601.Controls.Add(ckbKhongSuDungProfile);
		F3358601.Controls.Add(rbPassTuDat);
		F3358601.Controls.Add(rbPassNgauNhien);
		F3358601.Controls.Add(D5241907);
		F3358601.Dock = System.Windows.Forms.DockStyle.Fill;
		F3358601.Location = new System.Drawing.Point(0, 0);
		F3358601.Name = "panel2";
		F3358601.Size = new System.Drawing.Size(332, 229);
		F3358601.TabIndex = 30;
		C2BD2A2B.AutoSize = true;
		C2BD2A2B.Cursor = System.Windows.Forms.Cursors.Hand;
		C2BD2A2B.Location = new System.Drawing.Point(27, 107);
		C2BD2A2B.Name = "ckbKillSession";
		C2BD2A2B.Size = new System.Drawing.Size(144, 20);
		C2BD2A2B.TabIndex = 30;
		C2BD2A2B.Text = "Đăng xuất thiết bị cũ";
		C2BD2A2B.UseVisualStyleBackColor = true;
		ckbQuenMatKhauByChrome.AutoSize = true;
		ckbQuenMatKhauByChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbQuenMatKhauByChrome.Location = new System.Drawing.Point(27, 159);
		ckbQuenMatKhauByChrome.Name = "ckbQuenMatKhauByChrome";
		ckbQuenMatKhauByChrome.Size = new System.Drawing.Size(192, 20);
		ckbQuenMatKhauByChrome.TabIndex = 30;
		ckbQuenMatKhauByChrome.Text = "Quên mâ\u0323t khâ\u0309u bă\u0300ng chrome";
		ckbQuenMatKhauByChrome.UseVisualStyleBackColor = true;
		ckbQuenMatKhauByChrome.Visible = false;
		ckbKhongSuDungProfile.AutoSize = true;
		ckbKhongSuDungProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhongSuDungProfile.Location = new System.Drawing.Point(27, 133);
		ckbKhongSuDungProfile.Name = "ckbKhongSuDungProfile";
		ckbKhongSuDungProfile.Size = new System.Drawing.Size(198, 20);
		ckbKhongSuDungProfile.TabIndex = 30;
		ckbKhongSuDungProfile.Text = "Không sử dụng profile chrome";
		ckbKhongSuDungProfile.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(332, 229);
		base.Controls.Add(btnCancel);
		base.Controls.Add(BB9DD488);
		base.Controls.Add(F3358601);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhKhoiPhucMatKhau";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(B08DCB1E);
		D5241907.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)A838D8B1).EndInit();
		F3358601.ResumeLayout(false);
		F3358601.PerformLayout();
		ResumeLayout(false);
	}
}
