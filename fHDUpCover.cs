using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDUpCover : Form
{
	internal GClass8 E30CE518 = null;

	internal string string_0;

	internal string string_1;

	internal string E0AAE71F;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer C5391CBA = null;

	internal BunifuDragControl C31F2E01;

	internal BunifuDragControl B4A6AB3D;

	internal Panel panel1;

	internal TextBox D12CE193;

	internal Label label5;

	internal Label label1;

	internal Button A81AC60A;

	internal Button FC3FD821;

	internal BunifuCards bunifuCards1;

	internal Panel C706738C;

	internal Button button1;

	internal PictureBox DC24E29D;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal TextBox E78A63BC;

	internal CheckBox ckbXoaAnhDaDung;

	internal CheckBox ckbSkipIfHave;

	internal CheckBox ckbUuTienMbasic;

	public fHDUpCover(string BE0AE8AD, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = BE0AE8AD;
		E0AAE71F = string_2;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Up Cover";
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
			D12CE193.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			FC3FD821.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			D12CE193.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		E30CE518 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDUpCover_Load(object sender, EventArgs e)
	{
		try
		{
			E78A63BC.Text = E30CE518.method_1("txtPathFolder");
			ckbXoaAnhDaDung.Checked = E30CE518.method_5("ckbXoaAnhDaDung");
			ckbSkipIfHave.Checked = E30CE518.method_5("ckbSkipIfHave");
			ckbUuTienMbasic.Checked = E30CE518.method_5("ckbUuTienMbasic");
		}
		catch
		{
		}
	}

	private void DDBF1099(object sender, EventArgs e)
	{
		Close();
	}

	private void FC3FD821_Click(object sender, EventArgs e)
	{
		string text = D12CE193.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		_ = E78A63BC.Text;
		GClass8 gClass = new GClass8();
		gClass.method_6("txtPathFolder", E78A63BC.Text);
		gClass.method_6("ckbXoaAnhDaDung", ckbXoaAnhDaDung.Checked);
		gClass.method_6("ckbSkipIfHave", ckbSkipIfHave.Checked);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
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
			if (Class144.smethod_11(E0AAE71F, text, text2))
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

	private void A81AC60A_Click(object sender, EventArgs e)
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

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && C5391CBA != null)
		{
			C5391CBA.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		C5391CBA = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDUpCover));
		C31F2E01 = new Bunifu.Framework.UI.BunifuDragControl(C5391CBA);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		B4A6AB3D = new Bunifu.Framework.UI.BunifuDragControl(C5391CBA);
		C706738C = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		DC24E29D = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		ckbSkipIfHave = new System.Windows.Forms.CheckBox();
		ckbXoaAnhDaDung = new System.Windows.Forms.CheckBox();
		E78A63BC = new System.Windows.Forms.TextBox();
		D12CE193 = new System.Windows.Forms.TextBox();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		A81AC60A = new System.Windows.Forms.Button();
		FC3FD821 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		C706738C.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DC24E29D).BeginInit();
		panel1.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		C31F2E01.Fixed = true;
		C31F2E01.Horizontal = true;
		C31F2E01.TargetControl = bunifuCustomLabel1;
		C31F2E01.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Up Cover";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B4A6AB3D.Fixed = true;
		B4A6AB3D.Horizontal = true;
		B4A6AB3D.TargetControl = C706738C;
		B4A6AB3D.Vertical = true;
		C706738C.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C706738C.BackColor = System.Drawing.Color.White;
		C706738C.Controls.Add(button1);
		C706738C.Controls.Add(DC24E29D);
		C706738C.Controls.Add(bunifuCustomLabel1);
		C706738C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C706738C.Location = new System.Drawing.Point(0, 3);
		C706738C.Name = "pnlHeader";
		C706738C.Size = new System.Drawing.Size(359, 31);
		C706738C.TabIndex = 9;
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
		button1.Click += new System.EventHandler(DDBF1099);
		DC24E29D.Cursor = System.Windows.Forms.Cursors.Default;
		DC24E29D.Image = B912121A.D7043492;
		DC24E29D.Location = new System.Drawing.Point(3, 2);
		DC24E29D.Name = "pictureBox1";
		DC24E29D.Size = new System.Drawing.Size(34, 27);
		DC24E29D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		DC24E29D.TabIndex = 76;
		DC24E29D.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(ckbUuTienMbasic);
		panel1.Controls.Add(ckbSkipIfHave);
		panel1.Controls.Add(ckbXoaAnhDaDung);
		panel1.Controls.Add(E78A63BC);
		panel1.Controls.Add(D12CE193);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(A81AC60A);
		panel1.Controls.Add(FC3FD821);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 239);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		ckbSkipIfHave.AutoSize = true;
		ckbSkipIfHave.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSkipIfHave.Location = new System.Drawing.Point(132, 134);
		ckbSkipIfHave.Name = "ckbSkipIfHave";
		ckbSkipIfHave.Size = new System.Drawing.Size(171, 20);
		ckbSkipIfHave.TabIndex = 36;
		ckbSkipIfHave.Text = "Bỏ qua nếu đã có ảnh bìa";
		ckbSkipIfHave.UseVisualStyleBackColor = true;
		ckbXoaAnhDaDung.AutoSize = true;
		ckbXoaAnhDaDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaAnhDaDung.Location = new System.Drawing.Point(132, 108);
		ckbXoaAnhDaDung.Name = "ckbXoaAnhDaDung";
		ckbXoaAnhDaDung.Size = new System.Drawing.Size(173, 20);
		ckbXoaAnhDaDung.TabIndex = 35;
		ckbXoaAnhDaDung.Text = "Tự động xóa ảnh đã dùng";
		ckbXoaAnhDaDung.UseVisualStyleBackColor = true;
		E78A63BC.Location = new System.Drawing.Point(132, 79);
		E78A63BC.Name = "txtPathFolder";
		E78A63BC.Size = new System.Drawing.Size(194, 23);
		E78A63BC.TabIndex = 0;
		D12CE193.Location = new System.Drawing.Point(132, 49);
		D12CE193.Name = "txtTenHanhDong";
		D12CE193.Size = new System.Drawing.Size(194, 23);
		D12CE193.TabIndex = 0;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 82);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(73, 16);
		label5.TabIndex = 34;
		label5.Text = "Folder ảnh:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		A81AC60A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A81AC60A.BackColor = System.Drawing.Color.Maroon;
		A81AC60A.Cursor = System.Windows.Forms.Cursors.Hand;
		A81AC60A.FlatAppearance.BorderSize = 0;
		A81AC60A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A81AC60A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A81AC60A.ForeColor = System.Drawing.Color.White;
		A81AC60A.Location = new System.Drawing.Point(189, 194);
		A81AC60A.Name = "btnCancel";
		A81AC60A.Size = new System.Drawing.Size(92, 29);
		A81AC60A.TabIndex = 10;
		A81AC60A.Text = "Đóng";
		A81AC60A.UseVisualStyleBackColor = false;
		A81AC60A.Click += new System.EventHandler(A81AC60A_Click);
		FC3FD821.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		FC3FD821.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		FC3FD821.Cursor = System.Windows.Forms.Cursors.Hand;
		FC3FD821.FlatAppearance.BorderSize = 0;
		FC3FD821.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FC3FD821.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FC3FD821.ForeColor = System.Drawing.Color.White;
		FC3FD821.Location = new System.Drawing.Point(82, 194);
		FC3FD821.Name = "btnAdd";
		FC3FD821.Size = new System.Drawing.Size(92, 29);
		FC3FD821.TabIndex = 9;
		FC3FD821.Text = "Thêm";
		FC3FD821.UseVisualStyleBackColor = false;
		FC3FD821.Click += new System.EventHandler(FC3FD821_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(C706738C);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(132, 160);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 199;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 239);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDUpCover";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDUpCover_Load);
		C706738C.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)DC24E29D).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
