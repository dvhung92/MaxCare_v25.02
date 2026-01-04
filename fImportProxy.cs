using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fImportProxy : Form
{
	internal IContainer C1304605 = null;

	internal BunifuCards DA8B9DB7;

	internal Panel D0A78691;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl E9290691;

	internal PictureBox BB145924;

	internal Label B29F9831;

	internal Label F1BF2787;

	internal RichTextBox txtProxy;

	internal Label label1;

	internal NumericUpDown CEB8CE13;

	internal CheckBox ckbKhongNhapTaiKhoanDaCo;

	internal Label label2;

	internal RadioButton B53D6E8D;

	internal RadioButton rbLanLuot;

	internal Label label3;

	internal ComboBox cbbTypeProxy;

	public fImportProxy()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		cbbTypeProxy.SelectedIndex = 0;
	}

	private void B9B05825(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(F1BF2787);
		GClass18.smethod_0(B29F9831);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(rbLanLuot);
		GClass18.smethod_0(B53D6E8D);
		GClass18.smethod_0(ckbKhongNhapTaiKhoanDaCo);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void D197F032(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtProxy.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			List<string> list = new List<string>();
			if (list_.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p thêm Proxy!", 3);
				return;
			}
			int num = Convert.ToInt32(CEB8CE13.Value);
			for (int i = 0; i < num; i++)
			{
				list.AddRange(list_);
			}
			if (B53D6E8D.Checked)
			{
				list = GClass6.A892669A(list);
			}
			Queue<string> queue = new Queue<string>(list);
			int selectedIndex = cbbTypeProxy.SelectedIndex;
			List<string> list2 = new List<string>();
			for (int j = 0; j < fMain.fMain_0.E2353C8F.Rows.Count; j++)
			{
				if (Convert.ToBoolean(fMain.fMain_0.method_132(j, "cChose")) && (!(fMain.fMain_0.method_132(j, "cProxy") != "") || !ckbKhongNhapTaiKhoanDaCo.Checked))
				{
					if (queue.Count == 0)
					{
						break;
					}
					string text = (queue.Dequeue() + "*" + selectedIndex).Replace("'", "''");
					list2.Add(fMain.fMain_0.method_132(j, "cId") + "|" + text);
				}
			}
			if (C68154AC.smethod_5("proxy", list2))
			{
				queue = new Queue<string>(list);
				for (int k = 0; k < fMain.fMain_0.E2353C8F.Rows.Count; k++)
				{
					if (Convert.ToBoolean(fMain.fMain_0.method_132(k, "cChose")) && (!(fMain.fMain_0.method_132(k, "cProxy") != "") || !ckbKhongNhapTaiKhoanDaCo.Checked))
					{
						if (queue.Count == 0)
						{
							break;
						}
						string object_ = (queue.Dequeue() + "*" + selectedIndex).Replace("'", "''");
						fMain.fMain_0.method_127(k, "cProxy", object_);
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

	private void B99E6415(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			D197F032(null, null);
		}
	}

	private void txtProxy_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtProxy.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			F1BF2787.Text = string.Format(GClass18.EB2AF72C("Danh sa\u0301ch Proxy ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && C1304605 != null)
		{
			C1304605.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		C1304605 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fImportProxy));
		DA8B9DB7 = new Bunifu.Framework.UI.BunifuCards();
		D0A78691 = new System.Windows.Forms.Panel();
		BB145924 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		E9290691 = new Bunifu.Framework.UI.BunifuDragControl(C1304605);
		B29F9831 = new System.Windows.Forms.Label();
		F1BF2787 = new System.Windows.Forms.Label();
		txtProxy = new System.Windows.Forms.RichTextBox();
		label1 = new System.Windows.Forms.Label();
		CEB8CE13 = new System.Windows.Forms.NumericUpDown();
		ckbKhongNhapTaiKhoanDaCo = new System.Windows.Forms.CheckBox();
		label2 = new System.Windows.Forms.Label();
		B53D6E8D = new System.Windows.Forms.RadioButton();
		rbLanLuot = new System.Windows.Forms.RadioButton();
		label3 = new System.Windows.Forms.Label();
		cbbTypeProxy = new System.Windows.Forms.ComboBox();
		DA8B9DB7.SuspendLayout();
		D0A78691.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BB145924).BeginInit();
		((System.ComponentModel.ISupportInitialize)CEB8CE13).BeginInit();
		SuspendLayout();
		DA8B9DB7.BackColor = System.Drawing.Color.White;
		DA8B9DB7.BorderRadius = 0;
		DA8B9DB7.BottomSahddow = true;
		DA8B9DB7.color = System.Drawing.Color.SaddleBrown;
		DA8B9DB7.Controls.Add(D0A78691);
		DA8B9DB7.Dock = System.Windows.Forms.DockStyle.Top;
		DA8B9DB7.LeftSahddow = false;
		DA8B9DB7.Location = new System.Drawing.Point(0, 0);
		DA8B9DB7.Name = "bunifuCards1";
		DA8B9DB7.RightSahddow = true;
		DA8B9DB7.ShadowDepth = 20;
		DA8B9DB7.Size = new System.Drawing.Size(477, 38);
		DA8B9DB7.TabIndex = 0;
		D0A78691.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D0A78691.BackColor = System.Drawing.Color.White;
		D0A78691.Controls.Add(BB145924);
		D0A78691.Controls.Add(btnMinimize);
		D0A78691.Controls.Add(bunifuCustomLabel1);
		D0A78691.Location = new System.Drawing.Point(0, 5);
		D0A78691.Name = "pnlHeader";
		D0A78691.Size = new System.Drawing.Size(477, 32);
		D0A78691.TabIndex = 9;
		BB145924.Cursor = System.Windows.Forms.Cursors.Default;
		BB145924.Image = B912121A.D7043492;
		BB145924.Location = new System.Drawing.Point(4, 1);
		BB145924.Name = "pictureBox1";
		BB145924.Size = new System.Drawing.Size(34, 27);
		BB145924.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		BB145924.TabIndex = 77;
		BB145924.TabStop = false;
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
		btnMinimize.Click += new System.EventHandler(B9B05825);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(477, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Nhâ\u0323p Proxy";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(244, 386);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(135, 386);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Xa\u0301c nhâ\u0323n";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(D197F032);
		E9290691.Fixed = true;
		E9290691.Horizontal = true;
		E9290691.TargetControl = bunifuCustomLabel1;
		E9290691.Vertical = true;
		B29F9831.AutoSize = true;
		B29F9831.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B29F9831.Location = new System.Drawing.Point(331, 252);
		B29F9831.Name = "label8";
		B29F9831.Size = new System.Drawing.Size(115, 16);
		B29F9831.TabIndex = 5;
		B29F9831.Text = "(Mỗi proxy 1 dòng)";
		F1BF2787.AutoSize = true;
		F1BF2787.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F1BF2787.Location = new System.Drawing.Point(30, 47);
		F1BF2787.Name = "lblStatus";
		F1BF2787.Size = new System.Drawing.Size(127, 16);
		F1BF2787.TabIndex = 6;
		F1BF2787.Text = "Danh sa\u0301ch Proxy (0):";
		txtProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtProxy.Location = new System.Drawing.Point(34, 66);
		txtProxy.Name = "txtProxy";
		txtProxy.Size = new System.Drawing.Size(409, 181);
		txtProxy.TabIndex = 118;
		txtProxy.Text = "";
		txtProxy.WordWrap = false;
		txtProxy.TextChanged += new System.EventHandler(txtProxy_TextChanged);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(31, 298);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(119, 16);
		label1.TabIndex = 119;
		label1.Text = "Sô\u0301 ta\u0300i khoa\u0309n/proxy:";
		CEB8CE13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		CEB8CE13.Location = new System.Drawing.Point(157, 296);
		CEB8CE13.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		CEB8CE13.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		CEB8CE13.Name = "nudTaiKhoanPerUa";
		CEB8CE13.Size = new System.Drawing.Size(69, 23);
		CEB8CE13.TabIndex = 120;
		CEB8CE13.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		ckbKhongNhapTaiKhoanDaCo.AutoSize = true;
		ckbKhongNhapTaiKhoanDaCo.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhongNhapTaiKhoanDaCo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbKhongNhapTaiKhoanDaCo.Location = new System.Drawing.Point(33, 349);
		ckbKhongNhapTaiKhoanDaCo.Name = "ckbKhongNhapTaiKhoanDaCo";
		ckbKhongNhapTaiKhoanDaCo.Size = new System.Drawing.Size(283, 20);
		ckbKhongNhapTaiKhoanDaCo.TabIndex = 121;
		ckbKhongNhapTaiKhoanDaCo.Text = "Không nhâ\u0323p va\u0300o như\u0303ng ta\u0300i khoa\u0309n đa\u0303 co\u0301 Proxy";
		ckbKhongNhapTaiKhoanDaCo.UseVisualStyleBackColor = true;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(30, 325);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(131, 16);
		label2.TabIndex = 119;
		label2.Text = "Tu\u0300y cho\u0323n nhâ\u0323p Proxy:";
		B53D6E8D.AutoSize = true;
		B53D6E8D.Cursor = System.Windows.Forms.Cursors.Hand;
		B53D6E8D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B53D6E8D.Location = new System.Drawing.Point(246, 323);
		B53D6E8D.Name = "rbNgauNhien";
		B53D6E8D.Size = new System.Drawing.Size(89, 20);
		B53D6E8D.TabIndex = 122;
		B53D6E8D.Text = "Ngâ\u0303u nhiên";
		B53D6E8D.UseVisualStyleBackColor = true;
		rbLanLuot.AutoSize = true;
		rbLanLuot.Checked = true;
		rbLanLuot.Cursor = System.Windows.Forms.Cursors.Hand;
		rbLanLuot.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbLanLuot.Location = new System.Drawing.Point(157, 323);
		rbLanLuot.Name = "rbLanLuot";
		rbLanLuot.Size = new System.Drawing.Size(71, 20);
		rbLanLuot.TabIndex = 122;
		rbLanLuot.TabStop = true;
		rbLanLuot.Text = "Lâ\u0300n lươ\u0323t";
		rbLanLuot.UseVisualStyleBackColor = true;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(31, 267);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(70, 16);
		label3.TabIndex = 119;
		label3.Text = "Loa\u0323i Proxy:";
		cbbTypeProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeProxy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbTypeProxy.FormattingEnabled = true;
		cbbTypeProxy.Items.AddRange(new object[2] { "HTTP", "Sock5" });
		cbbTypeProxy.Location = new System.Drawing.Point(157, 264);
		cbbTypeProxy.Name = "cbbTypeProxy";
		cbbTypeProxy.Size = new System.Drawing.Size(140, 24);
		cbbTypeProxy.TabIndex = 123;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(477, 432);
		base.Controls.Add(cbbTypeProxy);
		base.Controls.Add(rbLanLuot);
		base.Controls.Add(B53D6E8D);
		base.Controls.Add(ckbKhongNhapTaiKhoanDaCo);
		base.Controls.Add(CEB8CE13);
		base.Controls.Add(label2);
		base.Controls.Add(label3);
		base.Controls.Add(label1);
		base.Controls.Add(txtProxy);
		base.Controls.Add(B29F9831);
		base.Controls.Add(F1BF2787);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(DA8B9DB7);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fImportProxy";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		DA8B9DB7.ResumeLayout(false);
		D0A78691.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)BB145924).EndInit();
		((System.ComponentModel.ISupportInitialize)CEB8CE13).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
