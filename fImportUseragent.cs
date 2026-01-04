using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fImportUseragent : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button F09C0887;

	internal BunifuDragControl AE95CD03;

	internal PictureBox pictureBox1;

	internal Label label8;

	internal Label lblStatus;

	internal RichTextBox txtUseragent;

	internal Label BB169BBD;

	internal NumericUpDown nudTaiKhoanPerUa;

	internal CheckBox F802E520;

	internal Label label2;

	internal RadioButton AB13AEAE;

	internal RadioButton rbLanLuot;

	public fImportUseragent()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void EB844926(object sender, EventArgs e)
	{
		Close();
	}

	private void C825A6B1()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(lblStatus);
		GClass18.smethod_0(BB169BBD);
		GClass18.smethod_0(label8);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(rbLanLuot);
		GClass18.smethod_0(AB13AEAE);
		GClass18.smethod_0(F802E520);
		GClass18.smethod_0(F09C0887);
		GClass18.smethod_0(btnCancel);
	}

	private void AE1FC23C(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtUseragent.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			List<string> list = new List<string>();
			if (list_.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p thêm Useragent!", 3);
				return;
			}
			int num = Convert.ToInt32(nudTaiKhoanPerUa.Value);
			for (int i = 0; i < list_.Count; i++)
			{
				for (int j = 0; j < num; j++)
				{
					list.Add(list_[i]);
				}
			}
			if (AB13AEAE.Checked)
			{
				list = GClass6.A892669A(list);
			}
			Queue<string> queue = new Queue<string>(list);
			for (int k = 0; k < fMain.fMain_0.E2353C8F.Rows.Count; k++)
			{
				if (Convert.ToBoolean(fMain.fMain_0.method_132(k, "cChose")) && (!(fMain.fMain_0.method_132(k, "cUseragent") != "") || !F802E520.Checked))
				{
					if (queue.Count == 0)
					{
						break;
					}
					string text = queue.Dequeue().Replace("'", "''");
					if (C68154AC.smethod_9(fMain.fMain_0.method_132(k, "cId"), "useragent", text))
					{
						fMain.fMain_0.method_127(k, "cUseragent", text);
					}
				}
			}
			if (GClass24.smethod_0("Nhâ\u0323p thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
			{
				Close();
			}
		}
		catch (Exception)
		{
			GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			AE1FC23C(null, null);
		}
	}

	private void E4078AA6(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtUseragent.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblStatus.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch Useragent ({0}):"), list_.Count);
		}
		catch
		{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fImportUseragent));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		F09C0887 = new System.Windows.Forms.Button();
		AE95CD03 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		label8 = new System.Windows.Forms.Label();
		lblStatus = new System.Windows.Forms.Label();
		txtUseragent = new System.Windows.Forms.RichTextBox();
		BB169BBD = new System.Windows.Forms.Label();
		nudTaiKhoanPerUa = new System.Windows.Forms.NumericUpDown();
		F802E520 = new System.Windows.Forms.CheckBox();
		label2 = new System.Windows.Forms.Label();
		AB13AEAE = new System.Windows.Forms.RadioButton();
		rbLanLuot = new System.Windows.Forms.RadioButton();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTaiKhoanPerUa).BeginInit();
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
		bunifuCards1.Size = new System.Drawing.Size(477, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(477, 32);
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
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(445, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(EB844926);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(477, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Nhâ\u0323p Useragent";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(245, 342);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		F09C0887.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F09C0887.Cursor = System.Windows.Forms.Cursors.Hand;
		F09C0887.FlatAppearance.BorderSize = 0;
		F09C0887.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F09C0887.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F09C0887.ForeColor = System.Drawing.Color.White;
		F09C0887.Location = new System.Drawing.Point(136, 342);
		F09C0887.Name = "btnAdd";
		F09C0887.Size = new System.Drawing.Size(92, 29);
		F09C0887.TabIndex = 3;
		F09C0887.Text = "Xa\u0301c nhâ\u0323n";
		F09C0887.UseVisualStyleBackColor = false;
		F09C0887.Click += new System.EventHandler(AE1FC23C);
		AE95CD03.Fixed = true;
		AE95CD03.Horizontal = true;
		AE95CD03.TargetControl = bunifuCustomLabel1;
		AE95CD03.Vertical = true;
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.Location = new System.Drawing.Point(301, 252);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(141, 16);
		label8.TabIndex = 5;
		label8.Text = "(Mỗi useragent 1 dòng)";
		lblStatus.AutoSize = true;
		lblStatus.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatus.Location = new System.Drawing.Point(30, 47);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(154, 16);
		lblStatus.TabIndex = 6;
		lblStatus.Text = "Danh sa\u0301ch Useragent (0):";
		txtUseragent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUseragent.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtUseragent.Location = new System.Drawing.Point(34, 66);
		txtUseragent.Name = "txtUseragent";
		txtUseragent.Size = new System.Drawing.Size(409, 181);
		txtUseragent.TabIndex = 118;
		txtUseragent.Text = "";
		txtUseragent.WordWrap = false;
		txtUseragent.TextChanged += new System.EventHandler(E4078AA6);
		BB169BBD.AutoSize = true;
		BB169BBD.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		BB169BBD.Location = new System.Drawing.Point(31, 252);
		BB169BBD.Name = "label1";
		BB169BBD.Size = new System.Drawing.Size(146, 16);
		BB169BBD.TabIndex = 119;
		BB169BBD.Text = "Sô\u0301 ta\u0300i khoa\u0309n/Useragent:";
		nudTaiKhoanPerUa.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		nudTaiKhoanPerUa.Location = new System.Drawing.Point(184, 250);
		nudTaiKhoanPerUa.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTaiKhoanPerUa.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudTaiKhoanPerUa.Name = "nudTaiKhoanPerUa";
		nudTaiKhoanPerUa.Size = new System.Drawing.Size(69, 23);
		nudTaiKhoanPerUa.TabIndex = 120;
		nudTaiKhoanPerUa.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		F802E520.AutoSize = true;
		F802E520.Cursor = System.Windows.Forms.Cursors.Hand;
		F802E520.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F802E520.Location = new System.Drawing.Point(33, 303);
		F802E520.Name = "ckbKhongNhapTaiKhoanDaCo";
		F802E520.Size = new System.Drawing.Size(310, 20);
		F802E520.TabIndex = 121;
		F802E520.Text = "Không nhâ\u0323p va\u0300o như\u0303ng ta\u0300i khoa\u0309n đa\u0303 co\u0301 Useragent";
		F802E520.UseVisualStyleBackColor = true;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(30, 279);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(158, 16);
		label2.TabIndex = 119;
		label2.Text = "Tu\u0300y cho\u0323n nhâ\u0323p Useragent:";
		AB13AEAE.AutoSize = true;
		AB13AEAE.Cursor = System.Windows.Forms.Cursors.Hand;
		AB13AEAE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AB13AEAE.Location = new System.Drawing.Point(274, 277);
		AB13AEAE.Name = "rbNgauNhien";
		AB13AEAE.Size = new System.Drawing.Size(89, 20);
		AB13AEAE.TabIndex = 122;
		AB13AEAE.Text = "Ngâ\u0303u nhiên";
		AB13AEAE.UseVisualStyleBackColor = true;
		rbLanLuot.AutoSize = true;
		rbLanLuot.Checked = true;
		rbLanLuot.Cursor = System.Windows.Forms.Cursors.Hand;
		rbLanLuot.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbLanLuot.Location = new System.Drawing.Point(184, 277);
		rbLanLuot.Name = "rbLanLuot";
		rbLanLuot.Size = new System.Drawing.Size(71, 20);
		rbLanLuot.TabIndex = 122;
		rbLanLuot.TabStop = true;
		rbLanLuot.Text = "Lâ\u0300n lươ\u0323t";
		rbLanLuot.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(477, 388);
		base.Controls.Add(rbLanLuot);
		base.Controls.Add(AB13AEAE);
		base.Controls.Add(F802E520);
		base.Controls.Add(nudTaiKhoanPerUa);
		base.Controls.Add(label2);
		base.Controls.Add(BB169BBD);
		base.Controls.Add(txtUseragent);
		base.Controls.Add(label8);
		base.Controls.Add(lblStatus);
		base.Controls.Add(btnCancel);
		base.Controls.Add(F09C0887);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fImportUseragent";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTaiKhoanPerUa).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
