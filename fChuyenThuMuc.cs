using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChuyenThuMuc : Form
{
	internal string B9A8B023 = "";

	internal string CA9F232B = "";

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel D720F5AD;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal ComboBox EE1E0D3C;

	internal Label label1;

	internal Button EDAF111F;

	internal Button B00E11BF;

	internal PictureBox pictureBox1;

	internal Button button1;

	internal BunifuDragControl E8078B98;

	internal BunifuDragControl A2852738;

	public fChuyenThuMuc()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		B9A8B023 = "";
		CA9F232B = "";
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void EE03A988(object sender, EventArgs e)
	{
		Close();
	}

	private void A93AF22C(object sender, EventArgs e)
	{
		B9A8B023 = EE1E0D3C.SelectedValue.ToString();
		CA9F232B = EE1E0D3C.Text.ToString();
		Close();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		fAddFile form_ = new fAddFile();
		GClass6.smethod_29(form_);
		if (fAddFile.C985C38E)
		{
			method_0();
			EE1E0D3C.SelectedIndex = EE1E0D3C.Items.Count - 1;
		}
	}

	private void method_0()
	{
		DataTable dataTable = C68154AC.smethod_1();
		if (dataTable.Rows.Count > 0)
		{
			EE1E0D3C.DataSource = dataTable;
			EE1E0D3C.ValueMember = "id";
			EE1E0D3C.DisplayMember = "Ten";
		}
	}

	private void fChuyenThuMuc_Load(object sender, EventArgs e)
	{
		method_0();
	}

	protected override void Dispose(bool D79F1639)
	{
		if (D79F1639 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(D79F1639);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fChuyenThuMuc));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		D720F5AD = new System.Windows.Forms.Panel();
		btnMinimize = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		EE1E0D3C = new System.Windows.Forms.ComboBox();
		label1 = new System.Windows.Forms.Label();
		EDAF111F = new System.Windows.Forms.Button();
		B00E11BF = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		E8078B98 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		A2852738 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCards1.SuspendLayout();
		D720F5AD.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(D720F5AD);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(416, 38);
		bunifuCards1.TabIndex = 12;
		D720F5AD.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D720F5AD.BackColor = System.Drawing.Color.White;
		D720F5AD.Controls.Add(btnMinimize);
		D720F5AD.Controls.Add(pictureBox1);
		D720F5AD.Controls.Add(bunifuCustomLabel1);
		D720F5AD.Location = new System.Drawing.Point(0, 5);
		D720F5AD.Name = "pnlHeader";
		D720F5AD.Size = new System.Drawing.Size(416, 32);
		D720F5AD.TabIndex = 9;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(382, -1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 79;
		pictureBox1.TabStop = false;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(416, 32);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Chọn thư mục";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EE1E0D3C.Cursor = System.Windows.Forms.Cursors.Hand;
		EE1E0D3C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		EE1E0D3C.DropDownWidth = 350;
		EE1E0D3C.FormattingEnabled = true;
		EE1E0D3C.ItemHeight = 16;
		EE1E0D3C.Items.AddRange(new object[10] { "Token", "Cookie", "Password", "Mail|pass", "PassMail", "2FA", "Birthday", "Useragent", "Proxy", "Notes" });
		EE1E0D3C.Location = new System.Drawing.Point(111, 66);
		EE1E0D3C.Name = "cbbThuMuc";
		EE1E0D3C.Size = new System.Drawing.Size(190, 24);
		EE1E0D3C.TabIndex = 13;
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(42, 69);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(63, 16);
		label1.TabIndex = 14;
		label1.Text = "Thư mục:";
		EDAF111F.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EDAF111F.BackColor = System.Drawing.Color.Maroon;
		EDAF111F.Cursor = System.Windows.Forms.Cursors.Hand;
		EDAF111F.FlatAppearance.BorderSize = 0;
		EDAF111F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EDAF111F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EDAF111F.ForeColor = System.Drawing.Color.White;
		EDAF111F.Location = new System.Drawing.Point(209, 108);
		EDAF111F.Name = "btnCancel";
		EDAF111F.Size = new System.Drawing.Size(92, 29);
		EDAF111F.TabIndex = 18;
		EDAF111F.Text = "Đóng";
		EDAF111F.UseVisualStyleBackColor = false;
		EDAF111F.Click += new System.EventHandler(EE03A988);
		B00E11BF.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		B00E11BF.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		B00E11BF.Cursor = System.Windows.Forms.Cursors.Hand;
		B00E11BF.FlatAppearance.BorderSize = 0;
		B00E11BF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B00E11BF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B00E11BF.ForeColor = System.Drawing.Color.White;
		B00E11BF.Location = new System.Drawing.Point(111, 108);
		B00E11BF.Name = "btnAdd";
		B00E11BF.Size = new System.Drawing.Size(92, 29);
		B00E11BF.TabIndex = 17;
		B00E11BF.Text = "Lưu";
		B00E11BF.UseVisualStyleBackColor = false;
		B00E11BF.Click += new System.EventHandler(A93AF22C);
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.Location = new System.Drawing.Point(307, 65);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(58, 26);
		button1.TabIndex = 19;
		button1.Text = "Thêm";
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		E8078B98.Fixed = true;
		E8078B98.Horizontal = true;
		E8078B98.TargetControl = D720F5AD;
		E8078B98.Vertical = true;
		A2852738.Fixed = true;
		A2852738.Horizontal = true;
		A2852738.TargetControl = bunifuCustomLabel1;
		A2852738.Vertical = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(416, 150);
		base.Controls.Add(button1);
		base.Controls.Add(EDAF111F);
		base.Controls.Add(B00E11BF);
		base.Controls.Add(label1);
		base.Controls.Add(EE1E0D3C);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fChuyenThuMuc";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fUpdateData";
		base.Load += new System.EventHandler(fChuyenThuMuc_Load);
		bunifuCards1.ResumeLayout(false);
		D720F5AD.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
