using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDUpAvatar : Form
{
	internal GClass8 gclass8_0 = null;

	internal string string_0;

	internal string string_1;

	internal string C3AFC0AD;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox B504C082;

	internal Label F8B587A7;

	internal Label label1;

	internal Button BA2F14A3;

	internal Button F7022883;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal TextBox C32A4F91;

	internal CheckBox ckbXoaAnhDaDung;

	internal CheckBox D92560B0;

	internal CheckBox BB34D11F;

	internal CheckBox C19C9FA6;

	public fHDUpAvatar(string string_2, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		C3AFC0AD = string_3;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Up Avatar";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			B504C082.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			F7022883.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			B504C082.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDUpAvatar_Load(object sender, EventArgs e)
	{
		try
		{
			C32A4F91.Text = gclass8_0.method_1("txtPathFolder");
			ckbXoaAnhDaDung.Checked = gclass8_0.method_5("ckbXoaAnhDaDung");
			BB34D11F.Checked = gclass8_0.method_5("ckbThemKhungAvatar");
			D92560B0.Checked = gclass8_0.method_5("ckbSkipIfHave");
			C19C9FA6.Checked = gclass8_0.method_5("ckbUuTienMbasic");
			E796091B(null, null);
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ECB5363E(object sender, EventArgs e)
	{
		string text = B504C082.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		_ = C32A4F91.Text;
		GClass8 gClass = new GClass8();
		gClass.method_6("txtPathFolder", C32A4F91.Text);
		gClass.method_6("ckbXoaAnhDaDung", ckbXoaAnhDaDung.Checked);
		gClass.method_6("ckbThemKhungAvatar", BB34D11F.Checked);
		gClass.method_6("ckbSkipIfHave", D92560B0.Checked);
		gClass.method_6("ckbUuTienMbasic", C19C9FA6.Checked);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, text2))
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
			if (Class144.smethod_11(C3AFC0AD, text, text2))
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

	private void ACAAFC10(object sender, EventArgs e)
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

	private void DB9AFE13(object sender, EventArgs e)
	{
	}

	private void E796091B(object sender, EventArgs e)
	{
		if (C19C9FA6.Checked)
		{
			BB34D11F.Checked = false;
			BB34D11F.Enabled = false;
		}
		else
		{
			BB34D11F.Enabled = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDUpAvatar));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		D92560B0 = new System.Windows.Forms.CheckBox();
		C32A4F91 = new System.Windows.Forms.TextBox();
		B504C082 = new System.Windows.Forms.TextBox();
		F8B587A7 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		BA2F14A3 = new System.Windows.Forms.Button();
		F7022883 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		BB34D11F = new System.Windows.Forms.CheckBox();
		ckbXoaAnhDaDung = new System.Windows.Forms.CheckBox();
		C19C9FA6 = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Up Avatar";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(328, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(button1_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(DB9AFE13);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(C19C9FA6);
		panel1.Controls.Add(D92560B0);
		panel1.Controls.Add(C32A4F91);
		panel1.Controls.Add(B504C082);
		panel1.Controls.Add(F8B587A7);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(BA2F14A3);
		panel1.Controls.Add(F7022883);
		panel1.Controls.Add(bunifuCards1);
		panel1.Controls.Add(BB34D11F);
		panel1.Controls.Add(ckbXoaAnhDaDung);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 271);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		D92560B0.AutoSize = true;
		D92560B0.Cursor = System.Windows.Forms.Cursors.Hand;
		D92560B0.Location = new System.Drawing.Point(132, 159);
		D92560B0.Name = "ckbSkipIfHave";
		D92560B0.Size = new System.Drawing.Size(165, 20);
		D92560B0.TabIndex = 35;
		D92560B0.Text = "Bỏ qua nếu đã có avatar";
		D92560B0.UseVisualStyleBackColor = true;
		C32A4F91.Location = new System.Drawing.Point(132, 79);
		C32A4F91.Name = "txtPathFolder";
		C32A4F91.Size = new System.Drawing.Size(194, 23);
		C32A4F91.TabIndex = 0;
		B504C082.Location = new System.Drawing.Point(132, 49);
		B504C082.Name = "txtTenHanhDong";
		B504C082.Size = new System.Drawing.Size(194, 23);
		B504C082.TabIndex = 0;
		F8B587A7.AutoSize = true;
		F8B587A7.Location = new System.Drawing.Point(27, 82);
		F8B587A7.Name = "label5";
		F8B587A7.Size = new System.Drawing.Size(73, 16);
		F8B587A7.TabIndex = 34;
		F8B587A7.Text = "Folder ảnh:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		BA2F14A3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BA2F14A3.BackColor = System.Drawing.Color.Maroon;
		BA2F14A3.Cursor = System.Windows.Forms.Cursors.Hand;
		BA2F14A3.FlatAppearance.BorderSize = 0;
		BA2F14A3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BA2F14A3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BA2F14A3.ForeColor = System.Drawing.Color.White;
		BA2F14A3.Location = new System.Drawing.Point(189, 226);
		BA2F14A3.Name = "btnCancel";
		BA2F14A3.Size = new System.Drawing.Size(92, 29);
		BA2F14A3.TabIndex = 10;
		BA2F14A3.Text = "Đóng";
		BA2F14A3.UseVisualStyleBackColor = false;
		BA2F14A3.Click += new System.EventHandler(ACAAFC10);
		F7022883.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F7022883.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F7022883.Cursor = System.Windows.Forms.Cursors.Hand;
		F7022883.FlatAppearance.BorderSize = 0;
		F7022883.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F7022883.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F7022883.ForeColor = System.Drawing.Color.White;
		F7022883.Location = new System.Drawing.Point(82, 226);
		F7022883.Name = "btnAdd";
		F7022883.Size = new System.Drawing.Size(92, 29);
		F7022883.TabIndex = 9;
		F7022883.Text = "Thêm";
		F7022883.UseVisualStyleBackColor = false;
		F7022883.Click += new System.EventHandler(ECB5363E);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		BB34D11F.AutoSize = true;
		BB34D11F.Cursor = System.Windows.Forms.Cursors.Hand;
		BB34D11F.Location = new System.Drawing.Point(132, 133);
		BB34D11F.Name = "ckbThemKhungAvatar";
		BB34D11F.Size = new System.Drawing.Size(137, 20);
		BB34D11F.TabIndex = 35;
		BB34D11F.Text = "Thêm khung avatar";
		BB34D11F.UseVisualStyleBackColor = true;
		ckbXoaAnhDaDung.AutoSize = true;
		ckbXoaAnhDaDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaAnhDaDung.Location = new System.Drawing.Point(132, 108);
		ckbXoaAnhDaDung.Name = "ckbXoaAnhDaDung";
		ckbXoaAnhDaDung.Size = new System.Drawing.Size(173, 20);
		ckbXoaAnhDaDung.TabIndex = 35;
		ckbXoaAnhDaDung.Text = "Tự động xóa ảnh đã dùng";
		ckbXoaAnhDaDung.UseVisualStyleBackColor = true;
		C19C9FA6.AutoSize = true;
		C19C9FA6.Cursor = System.Windows.Forms.Cursors.Hand;
		C19C9FA6.Location = new System.Drawing.Point(132, 185);
		C19C9FA6.Name = "ckbUuTienMbasic";
		C19C9FA6.Size = new System.Drawing.Size(173, 20);
		C19C9FA6.TabIndex = 198;
		C19C9FA6.Text = "Ưu tiên chạy bằng mbasic";
		C19C9FA6.UseVisualStyleBackColor = true;
		C19C9FA6.CheckedChanged += new System.EventHandler(E796091B);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 271);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDUpAvatar";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDUpAvatar_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
