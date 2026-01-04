using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhTaiAnhTuNhom : Form
{
	internal bool AC20372E = false;

	internal IContainer icontainer_0 = null;

	internal BunifuCards DCAA0BAF;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button D12A9E0B;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal NumericUpDown nudSoLuong;

	internal Label label1;

	internal TextBox F3268680;

	internal Label B985A036;

	internal Label lblIdNhom;

	internal RichTextBox E33F7402;

	public fCauHinhTaiAnhTuNhom()
	{
		InitializeComponent();
		AC20372E = false;
		GClass18.smethod_3(this);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DAAADC1A(object sender, EventArgs e)
	{
		GClass21.smethod_0("configTaiAnhTuNhom").method_6("txtIdNhom", E33F7402.Text.Trim());
		GClass21.smethod_0("configTaiAnhTuNhom").method_6("nudSoLuong", nudSoLuong.Value);
		GClass21.smethod_0("configTaiAnhTuNhom").method_6("txtFolderPath", F3268680.Text.Trim());
		GClass21.smethod_2("configTaiAnhTuNhom");
		AC20372E = true;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhTaiAnhTuNhom_Load(object sender, EventArgs e)
	{
		E33F7402.Text = GClass21.smethod_0("configTaiAnhTuNhom").method_1("txtIdNhom");
		nudSoLuong.Value = GClass21.smethod_0("configTaiAnhTuNhom").method_4("nudSoLuong", 100);
		F3268680.Text = GClass21.smethod_0("configTaiAnhTuNhom").method_1("txtFolderPath");
	}

	private void lblIdNhom_Click(object sender, EventArgs e)
	{
	}

	private void nudSoLuong_ValueChanged(object sender, EventArgs e)
	{
	}

	private void CBADDA9D(object sender, EventArgs e)
	{
		GClass6.D39C10A0(E33F7402, lblIdNhom);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhTaiAnhTuNhom));
		DCAA0BAF = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		D12A9E0B = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		nudSoLuong = new System.Windows.Forms.NumericUpDown();
		label1 = new System.Windows.Forms.Label();
		F3268680 = new System.Windows.Forms.TextBox();
		B985A036 = new System.Windows.Forms.Label();
		lblIdNhom = new System.Windows.Forms.Label();
		E33F7402 = new System.Windows.Forms.RichTextBox();
		DCAA0BAF.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
		SuspendLayout();
		DCAA0BAF.BackColor = System.Drawing.Color.White;
		DCAA0BAF.BorderRadius = 0;
		DCAA0BAF.BottomSahddow = true;
		DCAA0BAF.color = System.Drawing.Color.SaddleBrown;
		DCAA0BAF.Controls.Add(pnlHeader);
		DCAA0BAF.Dock = System.Windows.Forms.DockStyle.Top;
		DCAA0BAF.LeftSahddow = false;
		DCAA0BAF.Location = new System.Drawing.Point(0, 0);
		DCAA0BAF.Name = "bunifuCards1";
		DCAA0BAF.RightSahddow = true;
		DCAA0BAF.ShadowDepth = 20;
		DCAA0BAF.Size = new System.Drawing.Size(296, 38);
		DCAA0BAF.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(296, 32);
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
		btnMinimize.Location = new System.Drawing.Point(264, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(296, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Ta\u0309i a\u0309nh tư\u0300 nho\u0301m";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(156, 278);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		D12A9E0B.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D12A9E0B.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		D12A9E0B.Cursor = System.Windows.Forms.Cursors.Hand;
		D12A9E0B.FlatAppearance.BorderSize = 0;
		D12A9E0B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D12A9E0B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D12A9E0B.ForeColor = System.Drawing.Color.White;
		D12A9E0B.Location = new System.Drawing.Point(52, 278);
		D12A9E0B.Name = "btnAdd";
		D12A9E0B.Size = new System.Drawing.Size(92, 29);
		D12A9E0B.TabIndex = 3;
		D12A9E0B.Text = "Lưu";
		D12A9E0B.UseVisualStyleBackColor = false;
		D12A9E0B.Click += new System.EventHandler(DAAADC1A);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		nudSoLuong.Location = new System.Drawing.Point(156, 211);
		nudSoLuong.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		nudSoLuong.Name = "nudSoLuong";
		nudSoLuong.Size = new System.Drawing.Size(112, 23);
		nudSoLuong.TabIndex = 1;
		nudSoLuong.ValueChanged += new System.EventHandler(nudSoLuong_ValueChanged);
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(25, 213);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(125, 16);
		label1.TabIndex = 0;
		label1.Text = "Sô\u0301 lươ\u0323ng a\u0309nh/nho\u0301m:";
		label1.Click += new System.EventHandler(lblIdNhom_Click);
		F3268680.Location = new System.Drawing.Point(93, 240);
		F3268680.Name = "txtFolderPath";
		F3268680.Size = new System.Drawing.Size(175, 23);
		F3268680.TabIndex = 1;
		B985A036.AutoSize = true;
		B985A036.Location = new System.Drawing.Point(24, 243);
		B985A036.Name = "label2";
		B985A036.Size = new System.Drawing.Size(70, 16);
		B985A036.TabIndex = 0;
		B985A036.Text = "Folder lưu:";
		lblIdNhom.AutoSize = true;
		lblIdNhom.Location = new System.Drawing.Point(25, 51);
		lblIdNhom.Name = "lblIdNhom";
		lblIdNhom.Size = new System.Drawing.Size(143, 16);
		lblIdNhom.TabIndex = 0;
		lblIdNhom.Text = "Danh sa\u0301ch Id nho\u0301m (0):";
		lblIdNhom.Click += new System.EventHandler(lblIdNhom_Click);
		E33F7402.Location = new System.Drawing.Point(28, 71);
		E33F7402.Name = "txtIdNhom";
		E33F7402.Size = new System.Drawing.Size(240, 134);
		E33F7402.TabIndex = 5;
		E33F7402.Text = "";
		E33F7402.WordWrap = false;
		E33F7402.TextChanged += new System.EventHandler(CBADDA9D);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(296, 320);
		base.Controls.Add(E33F7402);
		base.Controls.Add(F3268680);
		base.Controls.Add(B985A036);
		base.Controls.Add(nudSoLuong);
		base.Controls.Add(lblIdNhom);
		base.Controls.Add(label1);
		base.Controls.Add(btnCancel);
		base.Controls.Add(D12A9E0B);
		base.Controls.Add(DCAA0BAF);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhTaiAnhTuNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhTaiAnhTuNhom_Load);
		DCAA0BAF.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
