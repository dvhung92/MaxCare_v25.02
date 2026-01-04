using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhKhoiPhucTaiKhoan : Form
{
	internal static bool D49B241C = false;

	internal static int int_0 = 0;

	internal static string string_0 = "";

	internal int B4B69C1A = 0;

	internal IContainer D581A630 = null;

	internal BunifuCards bunifuCards1;

	internal Panel BE23CAAE;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button B716C504;

	internal Button E8930501;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal RadioButton B72005A2;

	internal RadioButton rbThuMucKhac;

	internal Button D0247B08;

	internal ComboBox cbbThuMuc;

	internal Panel plThuMucKhac;

	public fCauHinhKhoiPhucTaiKhoan()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_1();
		D49B241C = false;
		int_0 = 0;
		string_0 = "";
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(B72005A2);
		GClass18.smethod_0(rbThuMucKhac);
		GClass18.smethod_0(D0247B08);
		GClass18.smethod_0(E8930501);
		GClass18.smethod_0(B716C504);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BC32E484(object sender, EventArgs e)
	{
		if (rbThuMucKhac.Checked)
		{
			if (cbbThuMuc.SelectedIndex == -1)
			{
				GClass24.A83252B5("Vui lòng thêm thư mục để lưu tài khoản!", 3);
				return;
			}
			int_0 = 1;
			string_0 = cbbThuMuc.SelectedValue.ToString();
		}
		D49B241C = true;
		Close();
	}

	private void B716C504_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhKhoiPhucTaiKhoan_Load(object sender, EventArgs e)
	{
		rbThuMucKhac_CheckedChanged(null, null);
	}

	private void DC2BF797(object sender, EventArgs e)
	{
		fAddFile form_ = new fAddFile();
		GClass6.smethod_29(form_);
		if (fAddFile.C985C38E)
		{
			method_1();
			cbbThuMuc.SelectedIndex = cbbThuMuc.Items.Count - 1;
		}
	}

	private void method_1()
	{
		B4B69C1A = cbbThuMuc.SelectedIndex;
		DataTable dataTable = C68154AC.F9B765B6();
		if (dataTable.Rows.Count > 0)
		{
			cbbThuMuc.DataSource = dataTable;
			cbbThuMuc.ValueMember = "id";
			cbbThuMuc.DisplayMember = "name";
			if (B4B69C1A == -1)
			{
				B4B69C1A = 0;
			}
			cbbThuMuc.SelectedIndex = B4B69C1A;
		}
	}

	private void rbThuMucKhac_CheckedChanged(object sender, EventArgs e)
	{
		plThuMucKhac.Enabled = rbThuMucKhac.Checked;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && D581A630 != null)
		{
			D581A630.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		D581A630 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhKhoiPhucTaiKhoan));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		BE23CAAE = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		B716C504 = new System.Windows.Forms.Button();
		E8930501 = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(D581A630);
		B72005A2 = new System.Windows.Forms.RadioButton();
		rbThuMucKhac = new System.Windows.Forms.RadioButton();
		D0247B08 = new System.Windows.Forms.Button();
		cbbThuMuc = new System.Windows.Forms.ComboBox();
		plThuMucKhac = new System.Windows.Forms.Panel();
		bunifuCards1.SuspendLayout();
		BE23CAAE.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		plThuMucKhac.SuspendLayout();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(BE23CAAE);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(365, 34);
		bunifuCards1.TabIndex = 0;
		BE23CAAE.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		BE23CAAE.BackColor = System.Drawing.Color.White;
		BE23CAAE.Controls.Add(pictureBox1);
		BE23CAAE.Controls.Add(btnMinimize);
		BE23CAAE.Controls.Add(bunifuCustomLabel1);
		BE23CAAE.Location = new System.Drawing.Point(0, 3);
		BE23CAAE.Name = "pnlHeader";
		BE23CAAE.Size = new System.Drawing.Size(365, 28);
		BE23CAAE.TabIndex = 9;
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
		btnMinimize.Location = new System.Drawing.Point(333, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(365, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Khôi phu\u0323c ta\u0300i khoa\u0309n";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B716C504.BackColor = System.Drawing.Color.Maroon;
		B716C504.Cursor = System.Windows.Forms.Cursors.Hand;
		B716C504.FlatAppearance.BorderSize = 0;
		B716C504.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B716C504.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B716C504.ForeColor = System.Drawing.Color.White;
		B716C504.Location = new System.Drawing.Point(188, 162);
		B716C504.Name = "btnCancel";
		B716C504.Size = new System.Drawing.Size(92, 29);
		B716C504.TabIndex = 4;
		B716C504.Text = "Đo\u0301ng";
		B716C504.UseVisualStyleBackColor = false;
		B716C504.Click += new System.EventHandler(B716C504_Click);
		E8930501.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		E8930501.Cursor = System.Windows.Forms.Cursors.Hand;
		E8930501.FlatAppearance.BorderSize = 0;
		E8930501.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E8930501.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E8930501.ForeColor = System.Drawing.Color.White;
		E8930501.Location = new System.Drawing.Point(84, 162);
		E8930501.Name = "btnAdd";
		E8930501.Size = new System.Drawing.Size(92, 29);
		E8930501.TabIndex = 3;
		E8930501.Text = "Lưu";
		E8930501.UseVisualStyleBackColor = false;
		E8930501.Click += new System.EventHandler(BC32E484);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		B72005A2.AutoSize = true;
		B72005A2.Checked = true;
		B72005A2.Cursor = System.Windows.Forms.Cursors.Hand;
		B72005A2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B72005A2.Location = new System.Drawing.Point(36, 56);
		B72005A2.Name = "rbThuMucCu";
		B72005A2.Size = new System.Drawing.Size(165, 20);
		B72005A2.TabIndex = 5;
		B72005A2.TabStop = true;
		B72005A2.Text = "Khôi phu\u0323c vê\u0300 thư mu\u0323c cu\u0303";
		B72005A2.UseVisualStyleBackColor = true;
		rbThuMucKhac.AutoSize = true;
		rbThuMucKhac.Cursor = System.Windows.Forms.Cursors.Hand;
		rbThuMucKhac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbThuMucKhac.Location = new System.Drawing.Point(36, 82);
		rbThuMucKhac.Name = "rbThuMucKhac";
		rbThuMucKhac.Size = new System.Drawing.Size(179, 20);
		rbThuMucKhac.TabIndex = 5;
		rbThuMucKhac.Text = "Chuyê\u0309n sang thư mu\u0323c kha\u0301c";
		rbThuMucKhac.UseVisualStyleBackColor = true;
		rbThuMucKhac.CheckedChanged += new System.EventHandler(rbThuMucKhac_CheckedChanged);
		D0247B08.Cursor = System.Windows.Forms.Cursors.Hand;
		D0247B08.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D0247B08.Location = new System.Drawing.Point(210, 2);
		D0247B08.Name = "button1";
		D0247B08.Size = new System.Drawing.Size(62, 27);
		D0247B08.TabIndex = 48;
		D0247B08.Text = "Thêm";
		D0247B08.UseVisualStyleBackColor = true;
		D0247B08.Click += new System.EventHandler(DC2BF797);
		cbbThuMuc.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbThuMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbThuMuc.DropDownWidth = 269;
		cbbThuMuc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbThuMuc.FormattingEnabled = true;
		cbbThuMuc.Location = new System.Drawing.Point(3, 3);
		cbbThuMuc.Name = "cbbThuMuc";
		cbbThuMuc.Size = new System.Drawing.Size(201, 24);
		cbbThuMuc.TabIndex = 47;
		plThuMucKhac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plThuMucKhac.Controls.Add(cbbThuMuc);
		plThuMucKhac.Controls.Add(D0247B08);
		plThuMucKhac.Location = new System.Drawing.Point(55, 108);
		plThuMucKhac.Name = "plThuMucKhac";
		plThuMucKhac.Size = new System.Drawing.Size(278, 33);
		plThuMucKhac.TabIndex = 49;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(365, 205);
		base.Controls.Add(plThuMucKhac);
		base.Controls.Add(rbThuMucKhac);
		base.Controls.Add(B72005A2);
		base.Controls.Add(B716C504);
		base.Controls.Add(E8930501);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhKhoiPhucTaiKhoan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhKhoiPhucTaiKhoan_Load);
		bunifuCards1.ResumeLayout(false);
		BE23CAAE.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		plThuMucKhac.ResumeLayout(false);
		ResumeLayout(false);
		PerformLayout();
	}
}
