using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDoiMatKhau : Form
{
	internal GClass8 D412751D;

	internal string string_0;

	internal string FC2BA498;

	internal string string_1;

	internal int B6843783;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl DA1B631F;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox D3054B1F;

	internal Label label1;

	internal Button FB17BA2D;

	internal Button btnAdd;

	internal BunifuCards B3911018;

	internal Panel pnlHeader;

	internal Button F89C70AB;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel EEB87229;

	internal ToolTip toolTip_0;

	internal Label E614C799;

	internal TextBox B90703A7;

	internal Button FE150927;

	internal ComboBox cbbTypeDoiMatKhau;

	internal Label label3;

	public fHDDoiMatKhau(string string_2, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		string_1 = string_3;
		B6843783 = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Đổi mật khẩu";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			FC2BA498 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			D3054B1F.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			D3054B1F.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		D412751D = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void CEA6C502(object sender, EventArgs e)
	{
		method_0();
		try
		{
			cbbTypeDoiMatKhau.SelectedValue = D412751D.method_1("cbbTypeDoiMatKhau", "2");
			B90703A7.Text = D412751D.method_1("txtNewPass");
		}
		catch
		{
		}
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("2", "Sư\u0309 du\u0323ng Account Center");
		dictionary.Add("1", "Sử dụng link hacked");
		dictionary.Add("3", "Tut không câ\u0300n xa\u0301c minh otp");
		GClass6.smethod_22(cbbTypeDoiMatKhau, dictionary);
	}

	private void F89C70AB_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BE857511(object sender, EventArgs e)
	{
		string text = D3054B1F.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtNewPass", B90703A7.Text.Trim());
		gClass.method_6("cbbTypeDoiMatKhau", cbbTypeDoiMatKhau.SelectedValue);
		string text2 = gClass.method_10();
		if (B6843783 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, FC2BA498, text2))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
			}
		}
		else if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?") == DialogResult.Yes)
		{
			if (Class144.smethod_11(string_1, text, text2))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void FB17BA2D_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void D723B380(object sender, EventArgs e)
	{
	}

	private void FE150927_Click(object sender, EventArgs e)
	{
		string object_ = "Có thể sử dụng ký tự * để random 1 ký tự ngẫu nhiên!\r\nVí dụ: MIN****** => MINdfghta";
		GClass24.A83252B5(object_);
	}

	protected override void Dispose(bool BBB72991)
	{
		if (BBB72991 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(BBB72991);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDoiMatKhau));
		DA1B631F = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		EEB87229 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		F89C70AB = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		cbbTypeDoiMatKhau = new System.Windows.Forms.ComboBox();
		FE150927 = new System.Windows.Forms.Button();
		label3 = new System.Windows.Forms.Label();
		E614C799 = new System.Windows.Forms.Label();
		B90703A7 = new System.Windows.Forms.TextBox();
		D3054B1F = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		FB17BA2D = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		B3911018 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		B3911018.SuspendLayout();
		SuspendLayout();
		DA1B631F.Fixed = true;
		DA1B631F.Horizontal = true;
		DA1B631F.TargetControl = EEB87229;
		DA1B631F.Vertical = true;
		EEB87229.BackColor = System.Drawing.Color.Transparent;
		EEB87229.Cursor = System.Windows.Forms.Cursors.SizeAll;
		EEB87229.Dock = System.Windows.Forms.DockStyle.Fill;
		EEB87229.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EEB87229.ForeColor = System.Drawing.Color.Black;
		EEB87229.Location = new System.Drawing.Point(0, 0);
		EEB87229.Name = "bunifuCustomLabel1";
		EEB87229.Size = new System.Drawing.Size(345, 31);
		EEB87229.TabIndex = 12;
		EEB87229.Text = "Cấu hình Đổi mật khẩu";
		EEB87229.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(F89C70AB);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(EEB87229);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(345, 31);
		pnlHeader.TabIndex = 9;
		F89C70AB.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F89C70AB.Cursor = System.Windows.Forms.Cursors.Hand;
		F89C70AB.FlatAppearance.BorderSize = 0;
		F89C70AB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F89C70AB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F89C70AB.ForeColor = System.Drawing.Color.White;
		F89C70AB.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		F89C70AB.Location = new System.Drawing.Point(314, 1);
		F89C70AB.Name = "button1";
		F89C70AB.Size = new System.Drawing.Size(30, 30);
		F89C70AB.TabIndex = 77;
		F89C70AB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F89C70AB.UseVisualStyleBackColor = true;
		F89C70AB.Click += new System.EventHandler(F89C70AB_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(cbbTypeDoiMatKhau);
		panel1.Controls.Add(FE150927);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(E614C799);
		panel1.Controls.Add(B90703A7);
		panel1.Controls.Add(D3054B1F);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(FB17BA2D);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(B3911018);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(348, 191);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		cbbTypeDoiMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeDoiMatKhau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeDoiMatKhau.FormattingEnabled = true;
		cbbTypeDoiMatKhau.Location = new System.Drawing.Point(125, 78);
		cbbTypeDoiMatKhau.Name = "cbbTypeDoiMatKhau";
		cbbTypeDoiMatKhau.Size = new System.Drawing.Size(194, 24);
		cbbTypeDoiMatKhau.TabIndex = 153;
		FE150927.Cursor = System.Windows.Forms.Cursors.Hand;
		FE150927.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FE150927.Location = new System.Drawing.Point(295, 107);
		FE150927.Name = "button2";
		FE150927.Size = new System.Drawing.Size(24, 24);
		FE150927.TabIndex = 152;
		FE150927.Text = "?";
		FE150927.UseVisualStyleBackColor = true;
		FE150927.Click += new System.EventHandler(FE150927_Click);
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(20, 81);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(64, 16);
		label3.TabIndex = 31;
		label3.Text = "Tùy chọn:";
		E614C799.AutoSize = true;
		E614C799.Location = new System.Drawing.Point(20, 111);
		E614C799.Name = "label2";
		E614C799.Size = new System.Drawing.Size(89, 16);
		E614C799.TabIndex = 31;
		E614C799.Text = "Mật khẩu mới:";
		B90703A7.Location = new System.Drawing.Point(125, 108);
		B90703A7.Name = "txtNewPass";
		B90703A7.Size = new System.Drawing.Size(167, 23);
		B90703A7.TabIndex = 0;
		D3054B1F.Location = new System.Drawing.Point(125, 49);
		D3054B1F.Name = "txtTenHanhDong";
		D3054B1F.Size = new System.Drawing.Size(194, 23);
		D3054B1F.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(20, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		FB17BA2D.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		FB17BA2D.BackColor = System.Drawing.Color.Maroon;
		FB17BA2D.Cursor = System.Windows.Forms.Cursors.Hand;
		FB17BA2D.FlatAppearance.BorderSize = 0;
		FB17BA2D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FB17BA2D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FB17BA2D.ForeColor = System.Drawing.Color.White;
		FB17BA2D.Location = new System.Drawing.Point(184, 148);
		FB17BA2D.Name = "btnCancel";
		FB17BA2D.Size = new System.Drawing.Size(92, 29);
		FB17BA2D.TabIndex = 7;
		FB17BA2D.Text = "Đóng";
		FB17BA2D.UseVisualStyleBackColor = false;
		FB17BA2D.Click += new System.EventHandler(FB17BA2D_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(77, 148);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(BE857511);
		B3911018.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B3911018.BackColor = System.Drawing.Color.White;
		B3911018.BorderRadius = 0;
		B3911018.BottomSahddow = true;
		B3911018.color = System.Drawing.Color.DarkViolet;
		B3911018.Controls.Add(pnlHeader);
		B3911018.LeftSahddow = false;
		B3911018.Location = new System.Drawing.Point(1, 0);
		B3911018.Name = "bunifuCards1";
		B3911018.RightSahddow = true;
		B3911018.ShadowDepth = 20;
		B3911018.Size = new System.Drawing.Size(345, 37);
		B3911018.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(348, 191);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDoiMatKhau";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(CEA6C502);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		B3911018.ResumeLayout(false);
		ResumeLayout(false);
	}
}
