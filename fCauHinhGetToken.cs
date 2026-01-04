using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhGetToken : Form
{
	internal bool bool_0 = false;

	internal IContainer icontainer_0 = null;

	internal BunifuCards C5B812AD;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl AEB85595;

	internal PictureBox D30A523B;

	internal CheckBox ckbGetCookie;

	internal ComboBox E33FF99A;

	internal Label AD0307A2;

	internal CheckBox FB9358AA;

	internal ComboBox B73DBB94;

	internal Label label2;

	public fCauHinhGetToken()
	{
		InitializeComponent();
		bool_0 = false;
		GClass18.smethod_3(this);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configGetToken").method_6("cbbGetToken", E33FF99A.SelectedIndex);
		GClass21.smethod_0("configGetToken").method_6("cbbRunBy", B73DBB94.SelectedIndex);
		GClass21.smethod_0("configGetToken").method_6("ckbCheckWall", FB9358AA.Checked);
		GClass21.smethod_0("configGetToken").method_6("ckbGetCookie", ckbGetCookie.Checked);
		GClass21.smethod_2("configGetToken");
		bool_0 = true;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhGetToken_Load(object sender, EventArgs e)
	{
		E33FF99A.SelectedIndex = GClass21.smethod_0("configGetToken").method_4("cbbGetToken");
		B73DBB94.SelectedIndex = GClass21.smethod_0("configGetToken").method_4("cbbRunBy");
		FB9358AA.Checked = GClass21.smethod_0("configGetToken").method_5("ckbCheckWall");
		ckbGetCookie.Checked = GClass21.smethod_0("configGetToken").method_5("ckbGetCookie");
	}

	private void B73DBB94_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (B73DBB94.SelectedIndex == 1)
		{
			ckbGetCookie.Enabled = false;
			ckbGetCookie.Checked = false;
		}
		else
		{
			ckbGetCookie.Enabled = true;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhGetToken));
		C5B812AD = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		D30A523B = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		AEB85595 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		ckbGetCookie = new System.Windows.Forms.CheckBox();
		E33FF99A = new System.Windows.Forms.ComboBox();
		AD0307A2 = new System.Windows.Forms.Label();
		FB9358AA = new System.Windows.Forms.CheckBox();
		B73DBB94 = new System.Windows.Forms.ComboBox();
		label2 = new System.Windows.Forms.Label();
		C5B812AD.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D30A523B).BeginInit();
		SuspendLayout();
		C5B812AD.BackColor = System.Drawing.Color.White;
		C5B812AD.BorderRadius = 0;
		C5B812AD.BottomSahddow = true;
		C5B812AD.color = System.Drawing.Color.SaddleBrown;
		C5B812AD.Controls.Add(pnlHeader);
		C5B812AD.Dock = System.Windows.Forms.DockStyle.Top;
		C5B812AD.LeftSahddow = false;
		C5B812AD.Location = new System.Drawing.Point(0, 0);
		C5B812AD.Name = "bunifuCards1";
		C5B812AD.RightSahddow = true;
		C5B812AD.ShadowDepth = 20;
		C5B812AD.Size = new System.Drawing.Size(304, 38);
		C5B812AD.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(D30A523B);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(304, 32);
		pnlHeader.TabIndex = 9;
		D30A523B.Cursor = System.Windows.Forms.Cursors.Default;
		D30A523B.Image = B912121A.D7043492;
		D30A523B.Location = new System.Drawing.Point(3, 2);
		D30A523B.Name = "pictureBox1";
		D30A523B.Size = new System.Drawing.Size(34, 27);
		D30A523B.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D30A523B.TabIndex = 17;
		D30A523B.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(272, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(304, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Get Token";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(160, 148);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(56, 148);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		AEB85595.Fixed = true;
		AEB85595.Horizontal = true;
		AEB85595.TargetControl = bunifuCustomLabel1;
		AEB85595.Vertical = true;
		ckbGetCookie.AutoSize = true;
		ckbGetCookie.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGetCookie.Location = new System.Drawing.Point(175, 115);
		ckbGetCookie.Name = "ckbGetCookie";
		ckbGetCookie.Size = new System.Drawing.Size(85, 20);
		ckbGetCookie.TabIndex = 5;
		ckbGetCookie.Text = "Get cookie";
		ckbGetCookie.UseVisualStyleBackColor = true;
		E33FF99A.Cursor = System.Windows.Forms.Cursors.Hand;
		E33FF99A.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E33FF99A.FormattingEnabled = true;
		E33FF99A.Items.AddRange(new object[2] { "EAAAAU", "EAAAAY" });
		E33FF99A.Location = new System.Drawing.Point(129, 55);
		E33FF99A.Name = "cbbGetToken";
		E33FF99A.Size = new System.Drawing.Size(131, 24);
		E33FF99A.TabIndex = 6;
		AD0307A2.AutoSize = true;
		AD0307A2.Location = new System.Drawing.Point(53, 58);
		AD0307A2.Name = "label1";
		AD0307A2.Size = new System.Drawing.Size(70, 16);
		AD0307A2.TabIndex = 7;
		AD0307A2.Text = "Loa\u0323i token:";
		FB9358AA.AutoSize = true;
		FB9358AA.Cursor = System.Windows.Forms.Cursors.Hand;
		FB9358AA.Location = new System.Drawing.Point(56, 115);
		FB9358AA.Name = "ckbCheckWall";
		FB9358AA.Size = new System.Drawing.Size(89, 20);
		FB9358AA.TabIndex = 5;
		FB9358AA.Text = "Check Wall";
		FB9358AA.UseVisualStyleBackColor = true;
		B73DBB94.Cursor = System.Windows.Forms.Cursors.Hand;
		B73DBB94.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		B73DBB94.FormattingEnabled = true;
		B73DBB94.Items.AddRange(new object[3] { "Uid|pass", "Cookie", "Cookie>Uid|pass" });
		B73DBB94.Location = new System.Drawing.Point(129, 85);
		B73DBB94.Name = "cbbRunBy";
		B73DBB94.Size = new System.Drawing.Size(131, 24);
		B73DBB94.TabIndex = 6;
		B73DBB94.SelectedIndexChanged += new System.EventHandler(B73DBB94_SelectedIndexChanged);
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(53, 88);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(72, 16);
		label2.TabIndex = 7;
		label2.Text = "Chạy bằng:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(304, 190);
		base.Controls.Add(label2);
		base.Controls.Add(AD0307A2);
		base.Controls.Add(B73DBB94);
		base.Controls.Add(E33FF99A);
		base.Controls.Add(FB9358AA);
		base.Controls.Add(ckbGetCookie);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(C5B812AD);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhGetToken";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhGetToken_Load);
		C5B812AD.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D30A523B).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
