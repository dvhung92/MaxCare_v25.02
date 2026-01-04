using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fMoTrinhDuyet : Form
{
	internal static bool bool_0;

	internal IContainer F0AF6DB0 = null;

	internal BunifuCards DCAFEDB9;

	internal Panel pnlHeader;

	internal BunifuCustomLabel B017453C;

	internal Button btnMinimize;

	internal Button F989EFA9;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal Panel CC81131B;

	internal Button btnCauHinh;

	internal Label label3;

	internal Button btnSave;

	internal CheckBox ckbAutoCloseChromeLoginFail;

	internal TextBox ED9802AB;

	internal CheckBox A9A992B2;

	internal CheckBox C426ACBC;

	internal Panel plAddChromeVaoFormView;

	internal NumericUpDown nudWidthChrome;

	internal Label F8893EB4;

	internal Label label33;

	internal NumericUpDown nudHeighChrome;

	internal CheckBox F8833B23;

	internal Panel plSapXepCuaSoChrome;

	internal Label C092658D;

	internal Label label11;

	internal ComboBox cbbColumnChrome;

	internal ComboBox cbbRowChrome;

	internal Panel panel3;

	internal RadioButton rbSuDungProfile;

	internal RadioButton rbKhongDungProfile;

	internal Label B59E0D09;

	public fMoTrinhDuyet()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		bool_0 = false;
	}

	private void E60C549D(object sender, EventArgs e)
	{
		Close();
	}

	private void D037AFA9(object sender, EventArgs e)
	{
		Close();
	}

	private void btnCauHinh_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fCauHinhChung());
	}

	private void fMoTrinhDuyet_Load(object sender, EventArgs e)
	{
		if (GClass21.smethod_0("configOpenBrowser").method_5("isUseProfile", E09B8081: true))
		{
			rbSuDungProfile.Checked = true;
		}
		else
		{
			rbKhongDungProfile.Checked = true;
		}
		F8833B23.Checked = GClass21.smethod_0("configOpenBrowser").method_5("ckbAddChromeIntoForm");
		nudWidthChrome.Value = GClass21.smethod_0("configOpenBrowser").method_4("nudWidthChrome", 520);
		nudHeighChrome.Value = GClass21.smethod_0("configOpenBrowser").method_4("nudHeighChrome", 480);
		cbbColumnChrome.Text = GClass21.smethod_0("configOpenBrowser").method_1("cbbColumnChrome", "5");
		cbbRowChrome.Text = GClass21.smethod_0("configOpenBrowser").method_1("cbbRowChrome", "2");
		ckbAutoCloseChromeLoginFail.Checked = GClass21.smethod_0("configOpenBrowser").method_5("isAutoCloseChromeLoginFail");
		A9A992B2.Checked = GClass21.smethod_0("configOpenBrowser").method_5("ckbAutoOpenLink");
		ED9802AB.Text = GClass21.smethod_0("configOpenBrowser").method_1("txtLink");
		C426ACBC.Checked = GClass21.smethod_0("configOpenBrowser").method_5("ckbLoginHotmail");
		A9A992B2_CheckedChanged(null, null);
		D738739C(null, null);
		F8833B23_CheckedChanged(null, null);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		if (rbSuDungProfile.Checked)
		{
			GClass21.smethod_0("configOpenBrowser").method_6("isUseProfile", true);
		}
		else
		{
			GClass21.smethod_0("configOpenBrowser").method_6("isUseProfile", false);
		}
		GClass21.smethod_0("configOpenBrowser").method_6("ckbAddChromeIntoForm", F8833B23.Checked);
		GClass21.smethod_0("configOpenBrowser").method_6("nudWidthChrome", nudWidthChrome.Value);
		GClass21.smethod_0("configOpenBrowser").method_6("nudHeighChrome", nudHeighChrome.Value);
		GClass21.smethod_0("configOpenBrowser").method_6("cbbColumnChrome", cbbColumnChrome.Text);
		GClass21.smethod_0("configOpenBrowser").method_6("cbbRowChrome", cbbRowChrome.Text);
		GClass21.smethod_0("configOpenBrowser").method_6("isAutoCloseChromeLoginFail", ckbAutoCloseChromeLoginFail.Checked);
		GClass21.smethod_0("configOpenBrowser").method_6("ckbAutoOpenLink", A9A992B2.Checked);
		GClass21.smethod_0("configOpenBrowser").method_6("txtLink", ED9802AB.Text);
		GClass21.smethod_0("configOpenBrowser").method_6("ckbLoginHotmail", C426ACBC.Checked);
		GClass21.smethod_2("configOpenBrowser");
		bool_0 = true;
		Close();
	}

	private void ED9802AB_TextChanged(object sender, EventArgs e)
	{
	}

	private void A9A992B2_CheckedChanged(object sender, EventArgs e)
	{
		ED9802AB.Enabled = A9A992B2.Checked;
	}

	private void D738739C(object sender, EventArgs e)
	{
	}

	private void F8833B23_CheckedChanged(object sender, EventArgs e)
	{
		plAddChromeVaoFormView.Enabled = F8833B23.Checked;
		plSapXepCuaSoChrome.Enabled = !F8833B23.Checked;
	}

	private void CC81131B_Paint(object sender, PaintEventArgs e)
	{
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && F0AF6DB0 != null)
		{
			F0AF6DB0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		F0AF6DB0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMoTrinhDuyet));
		DCAFEDB9 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		B017453C = new Bunifu.Framework.UI.BunifuCustomLabel();
		F989EFA9 = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F0AF6DB0);
		CC81131B = new System.Windows.Forms.Panel();
		plSapXepCuaSoChrome = new System.Windows.Forms.Panel();
		C092658D = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		cbbColumnChrome = new System.Windows.Forms.ComboBox();
		cbbRowChrome = new System.Windows.Forms.ComboBox();
		plAddChromeVaoFormView = new System.Windows.Forms.Panel();
		nudWidthChrome = new System.Windows.Forms.NumericUpDown();
		F8893EB4 = new System.Windows.Forms.Label();
		label33 = new System.Windows.Forms.Label();
		nudHeighChrome = new System.Windows.Forms.NumericUpDown();
		F8833B23 = new System.Windows.Forms.CheckBox();
		C426ACBC = new System.Windows.Forms.CheckBox();
		ED9802AB = new System.Windows.Forms.TextBox();
		btnCauHinh = new System.Windows.Forms.Button();
		A9A992B2 = new System.Windows.Forms.CheckBox();
		ckbAutoCloseChromeLoginFail = new System.Windows.Forms.CheckBox();
		btnSave = new System.Windows.Forms.Button();
		panel3 = new System.Windows.Forms.Panel();
		rbSuDungProfile = new System.Windows.Forms.RadioButton();
		rbKhongDungProfile = new System.Windows.Forms.RadioButton();
		label3 = new System.Windows.Forms.Label();
		B59E0D09 = new System.Windows.Forms.Label();
		DCAFEDB9.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		CC81131B.SuspendLayout();
		plSapXepCuaSoChrome.SuspendLayout();
		plAddChromeVaoFormView.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).BeginInit();
		panel3.SuspendLayout();
		SuspendLayout();
		DCAFEDB9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DCAFEDB9.BackColor = System.Drawing.Color.White;
		DCAFEDB9.BorderRadius = 0;
		DCAFEDB9.BottomSahddow = true;
		DCAFEDB9.color = System.Drawing.Color.SaddleBrown;
		DCAFEDB9.Controls.Add(pnlHeader);
		DCAFEDB9.LeftSahddow = false;
		DCAFEDB9.Location = new System.Drawing.Point(1, 0);
		DCAFEDB9.Name = "bunifuCards1";
		DCAFEDB9.RightSahddow = true;
		DCAFEDB9.ShadowDepth = 20;
		DCAFEDB9.Size = new System.Drawing.Size(452, 38);
		DCAFEDB9.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(B017453C);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(452, 32);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(419, -1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(E60C549D);
		B017453C.BackColor = System.Drawing.Color.Transparent;
		B017453C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B017453C.Dock = System.Windows.Forms.DockStyle.Fill;
		B017453C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B017453C.ForeColor = System.Drawing.Color.Black;
		B017453C.Location = new System.Drawing.Point(0, 0);
		B017453C.Name = "bunifuCustomLabel1";
		B017453C.Size = new System.Drawing.Size(452, 32);
		B017453C.TabIndex = 1;
		B017453C.Text = "Cấu hình Mở trình duyệt";
		B017453C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F989EFA9.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F989EFA9.BackColor = System.Drawing.Color.Maroon;
		F989EFA9.Cursor = System.Windows.Forms.Cursors.Hand;
		F989EFA9.FlatAppearance.BorderSize = 0;
		F989EFA9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F989EFA9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F989EFA9.ForeColor = System.Drawing.Color.White;
		F989EFA9.Location = new System.Drawing.Point(233, 258);
		F989EFA9.Name = "btnCancel";
		F989EFA9.Size = new System.Drawing.Size(92, 29);
		F989EFA9.TabIndex = 4;
		F989EFA9.Text = "Đo\u0301ng";
		F989EFA9.UseVisualStyleBackColor = false;
		F989EFA9.Click += new System.EventHandler(D037AFA9);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B017453C;
		bunifuDragControl_0.Vertical = true;
		CC81131B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		CC81131B.Controls.Add(plSapXepCuaSoChrome);
		CC81131B.Controls.Add(plAddChromeVaoFormView);
		CC81131B.Controls.Add(F8833B23);
		CC81131B.Controls.Add(C426ACBC);
		CC81131B.Controls.Add(ED9802AB);
		CC81131B.Controls.Add(btnCauHinh);
		CC81131B.Controls.Add(A9A992B2);
		CC81131B.Controls.Add(ckbAutoCloseChromeLoginFail);
		CC81131B.Controls.Add(btnSave);
		CC81131B.Controls.Add(F989EFA9);
		CC81131B.Controls.Add(panel3);
		CC81131B.Controls.Add(label3);
		CC81131B.Controls.Add(B59E0D09);
		CC81131B.Dock = System.Windows.Forms.DockStyle.Fill;
		CC81131B.Location = new System.Drawing.Point(0, 0);
		CC81131B.Name = "panel1";
		CC81131B.Size = new System.Drawing.Size(453, 300);
		CC81131B.TabIndex = 5;
		CC81131B.Paint += new System.Windows.Forms.PaintEventHandler(CC81131B_Paint);
		plSapXepCuaSoChrome.Controls.Add(C092658D);
		plSapXepCuaSoChrome.Controls.Add(label11);
		plSapXepCuaSoChrome.Controls.Add(cbbColumnChrome);
		plSapXepCuaSoChrome.Controls.Add(cbbRowChrome);
		plSapXepCuaSoChrome.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		plSapXepCuaSoChrome.Location = new System.Drawing.Point(32, 145);
		plSapXepCuaSoChrome.Name = "plSapXepCuaSoChrome";
		plSapXepCuaSoChrome.Size = new System.Drawing.Size(358, 28);
		plSapXepCuaSoChrome.TabIndex = 159;
		C092658D.AutoSize = true;
		C092658D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C092658D.Location = new System.Drawing.Point(3, 4);
		C092658D.Name = "label10";
		C092658D.Size = new System.Drawing.Size(147, 16);
		C092658D.TabIndex = 33;
		C092658D.Text = "Sắp xếp cửa sổ chrome:";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Tahoma", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label11.Location = new System.Drawing.Point(245, 2);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(23, 23);
		label11.TabIndex = 33;
		label11.Text = "X";
		cbbColumnChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbColumnChrome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbColumnChrome.FormattingEnabled = true;
		cbbColumnChrome.Items.AddRange(new object[10] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
		cbbColumnChrome.Location = new System.Drawing.Point(200, 2);
		cbbColumnChrome.Name = "cbbColumnChrome";
		cbbColumnChrome.Size = new System.Drawing.Size(41, 24);
		cbbColumnChrome.TabIndex = 145;
		cbbRowChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbRowChrome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbRowChrome.FormattingEnabled = true;
		cbbRowChrome.Items.AddRange(new object[5] { "1", "2", "3", "4", "5" });
		cbbRowChrome.Location = new System.Drawing.Point(272, 2);
		cbbRowChrome.Name = "cbbRowChrome";
		cbbRowChrome.Size = new System.Drawing.Size(41, 24);
		cbbRowChrome.TabIndex = 145;
		plAddChromeVaoFormView.Controls.Add(nudWidthChrome);
		plAddChromeVaoFormView.Controls.Add(F8893EB4);
		plAddChromeVaoFormView.Controls.Add(label33);
		plAddChromeVaoFormView.Controls.Add(nudHeighChrome);
		plAddChromeVaoFormView.Location = new System.Drawing.Point(224, 118);
		plAddChromeVaoFormView.Name = "plAddChromeVaoFormView";
		plAddChromeVaoFormView.Size = new System.Drawing.Size(175, 27);
		plAddChromeVaoFormView.TabIndex = 158;
		nudWidthChrome.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		nudWidthChrome.Location = new System.Drawing.Point(41, 2);
		nudWidthChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudWidthChrome.Name = "nudWidthChrome";
		nudWidthChrome.Size = new System.Drawing.Size(53, 23);
		nudWidthChrome.TabIndex = 151;
		nudWidthChrome.Value = new decimal(new int[4] { 516, 0, 0, 0 });
		F8893EB4.AutoSize = true;
		F8893EB4.Font = new System.Drawing.Font("Tahoma", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F8893EB4.Location = new System.Drawing.Point(95, 2);
		F8893EB4.Name = "label35";
		F8893EB4.Size = new System.Drawing.Size(23, 23);
		F8893EB4.TabIndex = 33;
		F8893EB4.Text = "X";
		label33.AutoSize = true;
		label33.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label33.Location = new System.Drawing.Point(3, 4);
		label33.Name = "label33";
		label33.Size = new System.Drawing.Size(36, 16);
		label33.TabIndex = 33;
		label33.Text = "Size:";
		nudHeighChrome.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		nudHeighChrome.Location = new System.Drawing.Point(118, 2);
		nudHeighChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudHeighChrome.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudHeighChrome.Name = "nudHeighChrome";
		nudHeighChrome.Size = new System.Drawing.Size(53, 23);
		nudHeighChrome.TabIndex = 151;
		nudHeighChrome.Value = new decimal(new int[4] { 480, 0, 0, 0 });
		F8833B23.AutoSize = true;
		F8833B23.Cursor = System.Windows.Forms.Cursors.Hand;
		F8833B23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F8833B23.Location = new System.Drawing.Point(37, 120);
		F8833B23.Name = "ckbAddChromeIntoForm";
		F8833B23.Size = new System.Drawing.Size(187, 20);
		F8833B23.TabIndex = 157;
		F8833B23.Text = "Add Chrome vào Form View";
		F8833B23.UseVisualStyleBackColor = true;
		F8833B23.CheckedChanged += new System.EventHandler(F8833B23_CheckedChanged);
		C426ACBC.AutoSize = true;
		C426ACBC.Cursor = System.Windows.Forms.Cursors.Hand;
		C426ACBC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C426ACBC.Location = new System.Drawing.Point(37, 229);
		C426ACBC.Name = "ckbLoginHotmail";
		C426ACBC.Size = new System.Drawing.Size(184, 20);
		C426ACBC.TabIndex = 25;
		C426ACBC.Text = "Tự động đăng nhập hotmail";
		C426ACBC.UseVisualStyleBackColor = true;
		ED9802AB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ED9802AB.Location = new System.Drawing.Point(183, 201);
		ED9802AB.Name = "txtLink";
		ED9802AB.Size = new System.Drawing.Size(233, 23);
		ED9802AB.TabIndex = 24;
		ED9802AB.TextChanged += new System.EventHandler(ED9802AB_TextChanged);
		btnCauHinh.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCauHinh.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnCauHinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCauHinh.Location = new System.Drawing.Point(157, 60);
		btnCauHinh.Name = "btnCauHinh";
		btnCauHinh.Size = new System.Drawing.Size(75, 25);
		btnCauHinh.TabIndex = 5;
		btnCauHinh.Text = "Cấu hình";
		btnCauHinh.Click += new System.EventHandler(btnCauHinh_Click);
		A9A992B2.AutoSize = true;
		A9A992B2.Cursor = System.Windows.Forms.Cursors.Hand;
		A9A992B2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A9A992B2.Location = new System.Drawing.Point(37, 203);
		A9A992B2.Name = "ckbAutoOpenLink";
		A9A992B2.Size = new System.Drawing.Size(149, 20);
		A9A992B2.TabIndex = 21;
		A9A992B2.Text = "Tự động mở website:";
		A9A992B2.UseVisualStyleBackColor = true;
		A9A992B2.CheckedChanged += new System.EventHandler(A9A992B2_CheckedChanged);
		ckbAutoCloseChromeLoginFail.AutoSize = true;
		ckbAutoCloseChromeLoginFail.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoCloseChromeLoginFail.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbAutoCloseChromeLoginFail.Location = new System.Drawing.Point(37, 177);
		ckbAutoCloseChromeLoginFail.Name = "ckbAutoCloseChromeLoginFail";
		ckbAutoCloseChromeLoginFail.Size = new System.Drawing.Size(326, 20);
		ckbAutoCloseChromeLoginFail.TabIndex = 21;
		ckbAutoCloseChromeLoginFail.Text = "Tự động đóng những tab chrome đăng nhập thất bại";
		ckbAutoCloseChromeLoginFail.UseVisualStyleBackColor = true;
		btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(125, 258);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 20;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(btnSave_Click);
		panel3.Controls.Add(rbSuDungProfile);
		panel3.Controls.Add(rbKhongDungProfile);
		panel3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		panel3.Location = new System.Drawing.Point(157, 88);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(273, 26);
		panel3.TabIndex = 8;
		rbSuDungProfile.AutoSize = true;
		rbSuDungProfile.Checked = true;
		rbSuDungProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		rbSuDungProfile.Location = new System.Drawing.Point(3, 3);
		rbSuDungProfile.Name = "rbSuDungProfile";
		rbSuDungProfile.Size = new System.Drawing.Size(113, 20);
		rbSuDungProfile.TabIndex = 4;
		rbSuDungProfile.TabStop = true;
		rbSuDungProfile.Text = "Sử dụng Profile";
		rbSuDungProfile.UseVisualStyleBackColor = true;
		rbKhongDungProfile.AutoSize = true;
		rbKhongDungProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		rbKhongDungProfile.Location = new System.Drawing.Point(127, 3);
		rbKhongDungProfile.Name = "rbKhongDungProfile";
		rbKhongDungProfile.Size = new System.Drawing.Size(132, 20);
		rbKhongDungProfile.TabIndex = 4;
		rbKhongDungProfile.Text = "Không dùng Profile";
		rbKhongDungProfile.UseVisualStyleBackColor = true;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(34, 64);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(98, 16);
		label3.TabIndex = 7;
		label3.Text = "Cấu hình đổi IP:";
		B59E0D09.AutoSize = true;
		B59E0D09.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B59E0D09.Location = new System.Drawing.Point(34, 93);
		B59E0D09.Name = "label1";
		B59E0D09.Size = new System.Drawing.Size(104, 16);
		B59E0D09.TabIndex = 7;
		B59E0D09.Text = "Tùy chọn Profile:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(453, 300);
		base.Controls.Add(DCAFEDB9);
		base.Controls.Add(CC81131B);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fMoTrinhDuyet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fMoTrinhDuyet_Load);
		DCAFEDB9.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		CC81131B.ResumeLayout(false);
		CC81131B.PerformLayout();
		plSapXepCuaSoChrome.ResumeLayout(false);
		plSapXepCuaSoChrome.PerformLayout();
		plAddChromeVaoFormView.ResumeLayout(false);
		plAddChromeVaoFormView.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).EndInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).EndInit();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		ResumeLayout(false);
	}
}
