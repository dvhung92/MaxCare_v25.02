using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fUpdateData2 : Form
{
	internal fQuanLyTinNhan fQuanLyTinNhan_0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button AB3EE8A9;

	internal ComboBox C2236D0C;

	internal Label label1;

	internal TextBox txbData;

	internal Label label2;

	internal Button btnCancel;

	internal Button btnAdd;

	internal PictureBox pictureBox1;

	internal Label label3;

	internal ComboBox cbbTypeProxy;

	public fUpdateData2(fQuanLyTinNhan fQuanLyTinNhan_1, string string_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		fQuanLyTinNhan_0 = fQuanLyTinNhan_1;
		C2236D0C.Text = string_0;
		cbbTypeProxy.SelectedIndex = 0;
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void AB3EE8A9_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			bool flag = false;
			if (txbData.Text.Equals("") || txbData.Text.Equals("|"))
			{
				if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Ba\u0323n co\u0301 chă\u0301c muô\u0301n xo\u0301a dư\u0303 liê\u0323u của {0} tài khoản?"), fQuanLyTinNhan_0.method_0())) == DialogResult.Yes)
				{
					flag = true;
				}
			}
			else if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Ba\u0323n co\u0301 chă\u0301c muô\u0301n câ\u0323p nhâ\u0323t dư\u0303 liê\u0323u của {0} tài khoản?"), fQuanLyTinNhan_0.method_0())) == DialogResult.Yes)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			List<string> list = new List<string>();
			string text = txbData.Text;
			for (int i = 0; i < fQuanLyTinNhan_0.AABFD88D.SelectedRows.Count; i++)
			{
				list.Add(fQuanLyTinNhan_0.E8A4778E(fQuanLyTinNhan_0.AABFD88D.SelectedRows[i].Index, "cId"));
			}
			string text2 = C2236D0C.Text;
			string text3 = text2;
			if (text3 == "Notes" && C68154AC.smethod_10(list, "ghiChu", text))
			{
				for (int j = 0; j < fQuanLyTinNhan_0.AABFD88D.SelectedRows.Count; j++)
				{
					fQuanLyTinNhan_0.EF9682B9(fQuanLyTinNhan_0.AABFD88D.SelectedRows[j].Index, "cGhiChu", text);
				}
			}
			Close();
		}
		catch
		{
			GClass24.A83252B5("Vui lòng thử lại sau!", 2);
		}
	}

	private void C2236D0C_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool visible = C2236D0C.Text == "Proxy";
		label3.Visible = visible;
		cbbTypeProxy.Visible = visible;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fUpdateData2));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		AB3EE8A9 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		C2236D0C = new System.Windows.Forms.ComboBox();
		label1 = new System.Windows.Forms.Label();
		txbData = new System.Windows.Forms.TextBox();
		label2 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		label3 = new System.Windows.Forms.Label();
		cbbTypeProxy = new System.Windows.Forms.ComboBox();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(416, 38);
		bunifuCards1.TabIndex = 12;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(AB3EE8A9);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(416, 32);
		pnlHeader.TabIndex = 9;
		AB3EE8A9.Cursor = System.Windows.Forms.Cursors.Hand;
		AB3EE8A9.FlatAppearance.BorderSize = 0;
		AB3EE8A9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AB3EE8A9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AB3EE8A9.ForeColor = System.Drawing.Color.White;
		AB3EE8A9.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		AB3EE8A9.Location = new System.Drawing.Point(382, -1);
		AB3EE8A9.Name = "btnMinimize";
		AB3EE8A9.Size = new System.Drawing.Size(32, 32);
		AB3EE8A9.TabIndex = 9;
		AB3EE8A9.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		AB3EE8A9.UseVisualStyleBackColor = true;
		AB3EE8A9.Click += new System.EventHandler(AB3EE8A9_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 79;
		pictureBox1.TabStop = false;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(416, 32);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cập nhật dữ liệu";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C2236D0C.Cursor = System.Windows.Forms.Cursors.Hand;
		C2236D0C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C2236D0C.FormattingEnabled = true;
		C2236D0C.ItemHeight = 16;
		C2236D0C.Items.AddRange(new object[10] { "Token", "Cookie", "Password", "Mail|pass", "PassMail", "2FA", "Birthday", "Useragent", "Proxy", "Notes" });
		C2236D0C.Location = new System.Drawing.Point(146, 43);
		C2236D0C.Name = "cbbTypeUpdate";
		C2236D0C.Size = new System.Drawing.Size(238, 24);
		C2236D0C.TabIndex = 13;
		C2236D0C.SelectedIndexChanged += new System.EventHandler(C2236D0C_SelectedIndexChanged);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(34, 46);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(105, 16);
		label1.TabIndex = 14;
		label1.Text = "Dữ liệu cập nhật:";
		txbData.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txbData.Location = new System.Drawing.Point(146, 73);
		txbData.Name = "txbData";
		txbData.Size = new System.Drawing.Size(238, 23);
		txbData.TabIndex = 15;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(34, 76);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(84, 16);
		label2.TabIndex = 16;
		label2.Text = "Nhập dữ liệu:";
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(209, 139);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 18;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(111, 139);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 17;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(34, 105);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(70, 16);
		label3.TabIndex = 16;
		label3.Text = "Loại proxy:";
		cbbTypeProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeProxy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbTypeProxy.FormattingEnabled = true;
		cbbTypeProxy.Items.AddRange(new object[2] { "HTTP", "Sock5" });
		cbbTypeProxy.Location = new System.Drawing.Point(146, 102);
		cbbTypeProxy.Name = "cbbTypeProxy";
		cbbTypeProxy.Size = new System.Drawing.Size(130, 24);
		cbbTypeProxy.TabIndex = 124;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(416, 181);
		base.Controls.Add(cbbTypeProxy);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(label3);
		base.Controls.Add(label2);
		base.Controls.Add(txbData);
		base.Controls.Add(label1);
		base.Controls.Add(C2236D0C);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fUpdateData2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fUpdateData";
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
