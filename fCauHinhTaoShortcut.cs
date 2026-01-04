using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhTaoShortcut : Form
{
	internal static bool bool_0;

	internal string string_0 = "";

	internal IContainer BCB8D619 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button A59A5209;

	internal BunifuDragControl DF95E802;

	internal PictureBox pictureBox1;

	internal Label label1;

	internal TextBox D0B6209C;

	internal Button BDA7E2AC;

	internal Label label2;

	internal TextBox BF37D227;

	internal Button metroButton2;

	public fCauHinhTaoShortcut()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		bool_0 = false;
		string path = "C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe";
		string path2 = "C:\\Program Files (x64)\\Google\\Chrome\\Application\\chrome.exe";
		string path3 = "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe";
		if (!File.Exists(path))
		{
			if (!File.Exists(path2))
			{
				if (File.Exists(path3))
				{
					string_0 = path3;
				}
			}
			else
			{
				string_0 = path2;
			}
		}
		else
		{
			string_0 = path;
		}
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(BDA7E2AC);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(metroButton2);
		GClass18.smethod_0(A59A5209);
		GClass18.smethod_0(btnCancel);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void A59A5209_Click(object sender, EventArgs e)
	{
		if (D0B6209C.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p đươ\u0300ng dâ\u0303n đê\u0301n Thư mu\u0323c lưu Shortcut!", 3);
			return;
		}
		if (BF37D227.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p đươ\u0300ng dâ\u0303n đê\u0301n chrome.exe!", 3);
			return;
		}
		if (!BF37D227.Text.Trim().EndsWith("chrome.exe"))
		{
			GClass24.A83252B5("Đươ\u0300ng dâ\u0303n đê\u0301n chrome.exe không hơ\u0323p lê\u0323!", 3);
			return;
		}
		GClass21.smethod_0("configInteractGeneral").method_6("txtPathShortcut", D0B6209C.Text.Trim());
		GClass21.smethod_0("configInteractGeneral").method_6("txtPathChromeOrigin", BF37D227.Text.Trim());
		GClass21.smethod_2("configInteractGeneral");
		bool_0 = true;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B1355ABF(object sender, EventArgs e)
	{
	}

	private void fCauHinhTaoShortcut_Load(object sender, EventArgs e)
	{
		D0B6209C.Text = GClass21.smethod_0("configInteractGeneral").method_1("txtPathShortcut");
		if (D0B6209C.Text.Trim() == "" || !Directory.Exists(D0B6209C.Text.Trim()))
		{
			D0B6209C.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
		}
		if (File.Exists(GClass21.smethod_0("configInteractGeneral").method_1("txtPathChromeOrigin")))
		{
			BF37D227.Text = GClass21.smethod_0("configInteractGeneral").method_1("txtPathChromeOrigin");
		}
		else
		{
			BF37D227.Text = string_0;
		}
	}

	private void A9142412(object sender, EventArgs e)
	{
		string value = GClass6.smethod_33();
		if (!string.IsNullOrEmpty(value))
		{
			D0B6209C.Text = value;
		}
	}

	private void metroButton2_Click(object sender, EventArgs e)
	{
		BF37D227.Text = GClass6.smethod_34(GClass18.EB2AF72C("Cho\u0323n File"), "");
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && BCB8D619 != null)
		{
			BCB8D619.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		BCB8D619 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhTaoShortcut));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		A59A5209 = new System.Windows.Forms.Button();
		DF95E802 = new Bunifu.Framework.UI.BunifuDragControl(BCB8D619);
		label1 = new System.Windows.Forms.Label();
		D0B6209C = new System.Windows.Forms.TextBox();
		BDA7E2AC = new System.Windows.Forms.Button();
		label2 = new System.Windows.Forms.Label();
		BF37D227 = new System.Windows.Forms.TextBox();
		metroButton2 = new System.Windows.Forms.Button();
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
		bunifuCards1.Size = new System.Drawing.Size(594, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(594, 32);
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
		btnMinimize.Location = new System.Drawing.Point(562, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(594, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh ta\u0323o Shortcut Chrome";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(303, 139);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		A59A5209.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		A59A5209.Cursor = System.Windows.Forms.Cursors.Hand;
		A59A5209.FlatAppearance.BorderSize = 0;
		A59A5209.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A59A5209.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A59A5209.ForeColor = System.Drawing.Color.White;
		A59A5209.Location = new System.Drawing.Point(199, 139);
		A59A5209.Name = "btnAdd";
		A59A5209.Size = new System.Drawing.Size(92, 29);
		A59A5209.TabIndex = 3;
		A59A5209.Text = "Lưu";
		A59A5209.UseVisualStyleBackColor = false;
		A59A5209.Click += new System.EventHandler(A59A5209_Click);
		DF95E802.Fixed = true;
		DF95E802.Horizontal = true;
		DF95E802.TargetControl = bunifuCustomLabel1;
		DF95E802.Vertical = true;
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(33, 60);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(104, 16);
		label1.TabIndex = 5;
		label1.Text = "Nơi lưu Shortcut:";
		D0B6209C.Location = new System.Drawing.Point(157, 58);
		D0B6209C.Name = "txtPathShortcut";
		D0B6209C.Size = new System.Drawing.Size(352, 23);
		D0B6209C.TabIndex = 6;
		BDA7E2AC.Cursor = System.Windows.Forms.Cursors.Hand;
		BDA7E2AC.Location = new System.Drawing.Point(515, 58);
		BDA7E2AC.Name = "metroButton1";
		BDA7E2AC.Size = new System.Drawing.Size(47, 24);
		BDA7E2AC.TabIndex = 7;
		BDA7E2AC.Text = "Cho\u0323n";
		BDA7E2AC.Click += new System.EventHandler(A9142412);
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(33, 91);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(124, 16);
		label2.TabIndex = 5;
		label2.Text = "Đươ\u0300ng dâ\u0303n Chrome:";
		BF37D227.Location = new System.Drawing.Point(157, 89);
		BF37D227.Name = "txtPathChromeOrigin";
		BF37D227.Size = new System.Drawing.Size(352, 23);
		BF37D227.TabIndex = 6;
		BF37D227.Text = "C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe";
		metroButton2.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton2.Location = new System.Drawing.Point(515, 89);
		metroButton2.Name = "metroButton2";
		metroButton2.Size = new System.Drawing.Size(47, 24);
		metroButton2.TabIndex = 7;
		metroButton2.Text = "Cho\u0323n";
		metroButton2.Click += new System.EventHandler(metroButton2_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(594, 187);
		base.Controls.Add(metroButton2);
		base.Controls.Add(BDA7E2AC);
		base.Controls.Add(BF37D227);
		base.Controls.Add(label2);
		base.Controls.Add(D0B6209C);
		base.Controls.Add(label1);
		base.Controls.Add(btnCancel);
		base.Controls.Add(A59A5209);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhTaoShortcut";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhTaoShortcut_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
