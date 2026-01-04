using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhDebug : Form
{
	internal IContainer D6A32698 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F2B2DDBD;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button E71BF233;

	internal Button F98DCFAA;

	internal Button btnAdd;

	internal BunifuDragControl A2998BAD;

	internal PictureBox pictureBox1;

	internal CheckBox D2085CB8;

	internal TextBox E8835F14;

	internal Panel plFilePath;

	internal Label DD2839AF;

	internal CheckBox ckbModeDev;

	internal CheckBox ckbLogWelike;

	internal CheckBox DEA95EB7;

	public fCauHinhDebug()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void E71BF233_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void C738DB35(object sender, EventArgs e)
	{
		GClass21.smethod_0("configDebug").method_6("ckbModeDev", ckbModeDev.Checked);
		GClass21.smethod_0("configDebug").method_6("ckbUseScriptFile", D2085CB8.Checked);
		GClass21.smethod_0("configDebug").method_6("txtFilePath", E8835F14.Text);
		GClass21.smethod_0("configDebug").method_6("ckbLogWelike", ckbLogWelike.Checked);
		GClass21.smethod_0("configDebug").method_6("ckbDebugWelike", DEA95EB7.Checked);
		GClass21.smethod_2("configDebug");
		if (GClass24.smethod_0("Lưu thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
		{
			Close();
		}
	}

	private void CC8C41B9(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void E1A95D06(object sender, EventArgs e)
	{
		ckbModeDev.Checked = GClass21.smethod_0("configDebug").method_5("ckbModeDev");
		D2085CB8.Checked = GClass21.smethod_0("configDebug").method_5("ckbUseScriptFile");
		E8835F14.Text = GClass21.smethod_0("configDebug").method_1("txtFilePath");
		ckbLogWelike.Checked = GClass21.smethod_0("configDebug").method_5("ckbLogWelike");
		DEA95EB7.Checked = GClass21.smethod_0("configDebug").method_5("ckbDebugWelike");
		D2085CB8_CheckedChanged(null, null);
	}

	private void D2085CB8_CheckedChanged(object sender, EventArgs e)
	{
		plFilePath.Enabled = D2085CB8.Checked;
	}

	protected override void Dispose(bool A9ABDA2E)
	{
		if (A9ABDA2E && D6A32698 != null)
		{
			D6A32698.Dispose();
		}
		base.Dispose(A9ABDA2E);
	}

	private void InitializeComponent()
	{
		D6A32698 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhDebug));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F2B2DDBD = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E71BF233 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		F98DCFAA = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		A2998BAD = new Bunifu.Framework.UI.BunifuDragControl(D6A32698);
		D2085CB8 = new System.Windows.Forms.CheckBox();
		E8835F14 = new System.Windows.Forms.TextBox();
		plFilePath = new System.Windows.Forms.Panel();
		DD2839AF = new System.Windows.Forms.Label();
		ckbModeDev = new System.Windows.Forms.CheckBox();
		ckbLogWelike = new System.Windows.Forms.CheckBox();
		DEA95EB7 = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		F2B2DDBD.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		plFilePath.SuspendLayout();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(F2B2DDBD);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(445, 38);
		bunifuCards1.TabIndex = 0;
		F2B2DDBD.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F2B2DDBD.BackColor = System.Drawing.Color.White;
		F2B2DDBD.Controls.Add(pictureBox1);
		F2B2DDBD.Controls.Add(E71BF233);
		F2B2DDBD.Controls.Add(bunifuCustomLabel1);
		F2B2DDBD.Location = new System.Drawing.Point(0, 5);
		F2B2DDBD.Name = "pnlHeader";
		F2B2DDBD.Size = new System.Drawing.Size(445, 32);
		F2B2DDBD.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		E71BF233.Cursor = System.Windows.Forms.Cursors.Hand;
		E71BF233.Dock = System.Windows.Forms.DockStyle.Right;
		E71BF233.FlatAppearance.BorderSize = 0;
		E71BF233.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E71BF233.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E71BF233.ForeColor = System.Drawing.Color.White;
		E71BF233.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		E71BF233.Location = new System.Drawing.Point(413, 0);
		E71BF233.Name = "btnMinimize";
		E71BF233.Size = new System.Drawing.Size(32, 32);
		E71BF233.TabIndex = 9;
		E71BF233.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E71BF233.UseVisualStyleBackColor = true;
		E71BF233.Click += new System.EventHandler(E71BF233_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(445, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Debug";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F98DCFAA.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F98DCFAA.BackColor = System.Drawing.Color.Maroon;
		F98DCFAA.Cursor = System.Windows.Forms.Cursors.Hand;
		F98DCFAA.FlatAppearance.BorderSize = 0;
		F98DCFAA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F98DCFAA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F98DCFAA.ForeColor = System.Drawing.Color.White;
		F98DCFAA.Location = new System.Drawing.Point(230, 171);
		F98DCFAA.Name = "btnCancel";
		F98DCFAA.Size = new System.Drawing.Size(92, 29);
		F98DCFAA.TabIndex = 4;
		F98DCFAA.Text = "Đo\u0301ng";
		F98DCFAA.UseVisualStyleBackColor = false;
		F98DCFAA.Click += new System.EventHandler(CC8C41B9);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(126, 171);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C738DB35);
		A2998BAD.Fixed = true;
		A2998BAD.Horizontal = true;
		A2998BAD.TargetControl = bunifuCustomLabel1;
		A2998BAD.Vertical = true;
		D2085CB8.AutoSize = true;
		D2085CB8.Cursor = System.Windows.Forms.Cursors.Hand;
		D2085CB8.Location = new System.Drawing.Point(50, 84);
		D2085CB8.Name = "ckbUseScriptFile";
		D2085CB8.Size = new System.Drawing.Size(130, 20);
		D2085CB8.TabIndex = 5;
		D2085CB8.Text = "Sử dụng file script";
		D2085CB8.UseVisualStyleBackColor = true;
		D2085CB8.CheckedChanged += new System.EventHandler(D2085CB8_CheckedChanged);
		E8835F14.Location = new System.Drawing.Point(67, 1);
		E8835F14.Name = "txtFilePath";
		E8835F14.Size = new System.Drawing.Size(240, 23);
		E8835F14.TabIndex = 6;
		plFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plFilePath.Controls.Add(DD2839AF);
		plFilePath.Controls.Add(E8835F14);
		plFilePath.Location = new System.Drawing.Point(70, 106);
		plFilePath.Name = "plFilePath";
		plFilePath.Size = new System.Drawing.Size(310, 27);
		plFilePath.TabIndex = 8;
		DD2839AF.AutoSize = true;
		DD2839AF.Location = new System.Drawing.Point(3, 3);
		DD2839AF.Name = "label21";
		DD2839AF.Size = new System.Drawing.Size(61, 16);
		DD2839AF.TabIndex = 49;
		DD2839AF.Text = "File path:";
		ckbModeDev.AutoSize = true;
		ckbModeDev.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbModeDev.Location = new System.Drawing.Point(50, 58);
		ckbModeDev.Name = "ckbModeDev";
		ckbModeDev.Size = new System.Drawing.Size(110, 20);
		ckbModeDev.TabIndex = 5;
		ckbModeDev.Text = "Bật chế độ dev";
		ckbModeDev.UseVisualStyleBackColor = true;
		ckbLogWelike.AutoSize = true;
		ckbLogWelike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLogWelike.Location = new System.Drawing.Point(50, 139);
		ckbLogWelike.Name = "ckbLogWelike";
		ckbLogWelike.Size = new System.Drawing.Size(140, 20);
		ckbLogWelike.TabIndex = 5;
		ckbLogWelike.Text = "Xuất log getjobs fail";
		ckbLogWelike.UseVisualStyleBackColor = true;
		DEA95EB7.AutoSize = true;
		DEA95EB7.Cursor = System.Windows.Forms.Cursors.Hand;
		DEA95EB7.Location = new System.Drawing.Point(230, 139);
		DEA95EB7.Name = "ckbDebugWelike";
		DEA95EB7.Size = new System.Drawing.Size(104, 20);
		DEA95EB7.TabIndex = 5;
		DEA95EB7.Text = "Debug Welike";
		DEA95EB7.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(445, 213);
		base.Controls.Add(plFilePath);
		base.Controls.Add(DEA95EB7);
		base.Controls.Add(ckbLogWelike);
		base.Controls.Add(ckbModeDev);
		base.Controls.Add(D2085CB8);
		base.Controls.Add(F98DCFAA);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhDebug";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(E1A95D06);
		bunifuCards1.ResumeLayout(false);
		F2B2DDBD.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		plFilePath.ResumeLayout(false);
		plFilePath.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}
}
