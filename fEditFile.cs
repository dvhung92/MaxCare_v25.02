using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fEditFile : Form
{
	internal string string_0;

	internal string string_1;

	internal bool bool_0 = false;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel FEBBB99C;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal Label E0A9F431;

	internal BunifuDragControl bunifuDragControl_0;

	internal TextBox D2106880;

	internal PictureBox pictureBox1;

	internal TextBox txtNameFileNew;

	internal Label AF12FC3D;

	public fEditFile(string D5A6FC25, string string_2)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		string_0 = D5A6FC25;
		string_1 = string_2;
		bool_0 = false;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0()
	{
		GClass18.smethod_0(FEBBB99C);
		GClass18.smethod_0(E0A9F431);
		GClass18.smethod_0(AF12FC3D);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtNameFileNew.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lòng điền tên thư mục mới!", 3);
			txtNameFileNew.Focus();
		}
		else if (C68154AC.smethod_0(text))
		{
			GClass24.A83252B5("Tên thư mục này đã tồn tại, vui lòng nhập tên khác!", 3);
			txtNameFileNew.Focus();
		}
		else if (text.Equals(D2106880.Text.Trim()))
		{
			GClass24.A83252B5("Tên thư mục mới phải khác thư mục cũ!", 3);
			txtNameFileNew.Focus();
		}
		else if (C68154AC.smethod_3(string_0, text))
		{
			bool_0 = true;
			if (GClass24.smethod_0("Cập nhật thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
			{
				Close();
			}
		}
		else
		{
			GClass24.A83252B5("Cập nhật tên thư mục lỗi!");
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtNameFileNew_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnAdd_Click(null, null);
		}
	}

	private void fEditFile_Load(object sender, EventArgs e)
	{
		D2106880.Text = string_1;
	}

	protected override void Dispose(bool B4BB3A31)
	{
		if (B4BB3A31 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(B4BB3A31);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fEditFile));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		FEBBB99C = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		E0A9F431 = new System.Windows.Forms.Label();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		D2106880 = new System.Windows.Forms.TextBox();
		txtNameFileNew = new System.Windows.Forms.TextBox();
		AF12FC3D = new System.Windows.Forms.Label();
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
		bunifuCards1.Size = new System.Drawing.Size(396, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(FEBBB99C);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(396, 32);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(4, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 77;
		pictureBox1.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(362, -2);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		FEBBB99C.BackColor = System.Drawing.Color.Transparent;
		FEBBB99C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FEBBB99C.Dock = System.Windows.Forms.DockStyle.Fill;
		FEBBB99C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FEBBB99C.ForeColor = System.Drawing.Color.Black;
		FEBBB99C.Location = new System.Drawing.Point(0, 0);
		FEBBB99C.Name = "bunifuCustomLabel1";
		FEBBB99C.Size = new System.Drawing.Size(396, 32);
		FEBBB99C.TabIndex = 1;
		FEBBB99C.Text = "Cập nhật Tên thư mục";
		FEBBB99C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(204, 138);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Hủy";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(100, 138);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Cập nhật";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		E0A9F431.AutoSize = true;
		E0A9F431.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E0A9F431.Location = new System.Drawing.Point(33, 69);
		E0A9F431.Name = "label1";
		E0A9F431.Size = new System.Drawing.Size(102, 16);
		E0A9F431.TabIndex = 20;
		E0A9F431.Text = "Tên thư mu\u0323c cũ:";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = FEBBB99C;
		bunifuDragControl_0.Vertical = true;
		D2106880.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		D2106880.Location = new System.Drawing.Point(150, 66);
		D2106880.Name = "txtNameFileOld";
		D2106880.ReadOnly = true;
		D2106880.Size = new System.Drawing.Size(209, 23);
		D2106880.TabIndex = 2;
		D2106880.KeyDown += new System.Windows.Forms.KeyEventHandler(txtNameFileNew_KeyDown);
		txtNameFileNew.Location = new System.Drawing.Point(150, 95);
		txtNameFileNew.Name = "txtNameFileNew";
		txtNameFileNew.Size = new System.Drawing.Size(209, 23);
		txtNameFileNew.TabIndex = 2;
		txtNameFileNew.KeyDown += new System.Windows.Forms.KeyEventHandler(txtNameFileNew_KeyDown);
		AF12FC3D.AutoSize = true;
		AF12FC3D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		AF12FC3D.Location = new System.Drawing.Point(33, 98);
		AF12FC3D.Name = "label2";
		AF12FC3D.Size = new System.Drawing.Size(110, 16);
		AF12FC3D.TabIndex = 20;
		AF12FC3D.Text = "Tên thư mu\u0323c mới:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(396, 182);
		base.Controls.Add(AF12FC3D);
		base.Controls.Add(E0A9F431);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(txtNameFileNew);
		base.Controls.Add(D2106880);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fEditFile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fEditFile_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
