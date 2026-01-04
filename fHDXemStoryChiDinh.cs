using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXemStoryChiDinh : Form
{
	internal GClass8 BB93B132;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int D3A7CA0B;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl E78F4F09;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel EE9732BD;

	internal TextBox A6A58F86;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards A8944402;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel E3A0061B;

	internal Panel plComment;

	internal Label lblStatus;

	internal Panel plInteract;

	internal Label label25;

	internal Label CC339C3C;

	internal Label DE8109AE;

	internal Label label28;

	internal Label label29;

	internal Label label30;

	internal CheckBox ckbGian;

	internal CheckBox D7163537;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox D798C0B7;

	internal CheckBox D1BF079B;

	internal CheckBox ckbLike;

	internal Label label32;

	internal CheckBox ckbComment;

	internal CheckBox ckbInteract;

	internal TextBox txtComment;

	internal Button button2;

	internal Label label8;

	internal Label E10B7680;

	internal TextBox txtLinkStory;

	public fHDXemStoryChiDinh(string string_3, int int_0 = 0, string CC272E1D = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_3;
		string_2 = CC272E1D;
		D3A7CA0B = int_0;
		if (Class144.B6210A2D("", "HDXemStoryChiDinh").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDXemStoryChiDinh','Xem story chỉ định');");
		}
		string text = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDXemStoryChiDinh");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			A6A58F86.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(CC272E1D);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			A6A58F86.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		BB93B132 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(E3A0061B);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(E10B7680);
		GClass18.smethod_0(ckbInteract);
		GClass18.smethod_0(CC339C3C);
		GClass18.smethod_0(DE8109AE);
		GClass18.smethod_0(label30);
		GClass18.smethod_0(label32);
		GClass18.smethod_0(ckbComment);
		GClass18.smethod_0(lblStatus);
		GClass18.smethod_0(button2);
		GClass18.smethod_0(label8);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void C514B812(object sender, EventArgs e)
	{
		try
		{
			txtLinkStory.Text = BB93B132.method_1("txtLinkStory");
			ckbInteract.Checked = BB93B132.method_5("ckbInteract");
			string text = BB93B132.method_1("typeReaction");
			List<CheckBox> list = new List<CheckBox> { ckbLike, D1BF079B, D798C0B7, ckbHaha, ckbWow, D7163537, ckbGian };
			for (int i = 0; i < list.Count; i++)
			{
				if (text.Contains(i.ToString()))
				{
					list[i].Checked = true;
				}
			}
			ckbComment.Checked = BB93B132.method_5("ckbComment");
			txtComment.Text = BB93B132.method_1("txtComment");
		}
		catch
		{
		}
		method_1();
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E82E76B9(object sender, EventArgs e)
	{
		string text = A6A58F86.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (ckbComment.Checked)
		{
			List<string> list_ = txtComment.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			if (list_.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p nô\u0323i dung bi\u0300nh luâ\u0323n!", 3);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtLinkStory", txtLinkStory.Text);
		gClass.method_6("ckbInteract", ckbInteract.Checked);
		string text2 = "";
		List<CheckBox> list = new List<CheckBox> { ckbLike, D1BF079B, D798C0B7, ckbHaha, ckbWow, D7163537, ckbGian };
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Checked)
			{
				text2 += i;
			}
		}
		gClass.method_6("typeReaction", text2);
		gClass.method_6("ckbComment", ckbComment.Checked);
		gClass.method_6("txtComment", txtComment.Text.Trim());
		string d9A = gClass.method_10();
		if (D3A7CA0B == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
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
			if (Class144.smethod_11(string_2, text, d9A))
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

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BA2FA5A0(object sender, PaintEventArgs e)
	{
		if (EE9732BD.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, EE9732BD.ClientSize.Width - num, EE9732BD.ClientSize.Height - num));
		}
	}

	private void D999CDB0(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtComment.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblStatus.Text = string.Format(GClass18.EB2AF72C("Nội dung bình luận ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void method_1()
	{
		F5B27035(null, null);
		ckbComment_CheckedChanged(null, null);
	}

	private void F5B27035(object sender, EventArgs e)
	{
		plInteract.Enabled = ckbInteract.Checked;
	}

	private void ckbComment_CheckedChanged(object sender, EventArgs e)
	{
		plComment.Enabled = ckbComment.Checked;
	}

	private void label25_Click(object sender, EventArgs e)
	{
		ckbLike.Checked = !ckbLike.Checked;
	}

	private void FD33F48E(object sender, EventArgs e)
	{
		D1BF079B.Checked = !D1BF079B.Checked;
	}

	private void B132553E(object sender, EventArgs e)
	{
		D798C0B7.Checked = !D798C0B7.Checked;
	}

	private void ED9B4A31(object sender, EventArgs e)
	{
		ckbHaha.Checked = !ckbHaha.Checked;
	}

	private void label29_Click(object sender, EventArgs e)
	{
		ckbWow.Checked = !ckbWow.Checked;
	}

	private void label30_Click(object sender, EventArgs e)
	{
		D7163537.Checked = !D7163537.Checked;
	}

	private void label32_Click(object sender, EventArgs e)
	{
		ckbGian.Checked = !ckbGian.Checked;
	}

	private void button2_Click(object sender, EventArgs e)
	{
		GClass24.A83252B5("Có thể dùng [u] để thay thế tên của người đăng story!");
	}

	private void E415AB36(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtLinkStory.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E10B7680.Text = string.Format(GClass18.EB2AF72C("Danh sách link ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	protected override void Dispose(bool A21BF608)
	{
		if (A21BF608 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A21BF608);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXemStoryChiDinh));
		E78F4F09 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		E3A0061B = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		EE9732BD = new System.Windows.Forms.Panel();
		txtLinkStory = new System.Windows.Forms.TextBox();
		plComment = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		label8 = new System.Windows.Forms.Label();
		txtComment = new System.Windows.Forms.TextBox();
		lblStatus = new System.Windows.Forms.Label();
		plInteract = new System.Windows.Forms.Panel();
		label25 = new System.Windows.Forms.Label();
		CC339C3C = new System.Windows.Forms.Label();
		DE8109AE = new System.Windows.Forms.Label();
		label28 = new System.Windows.Forms.Label();
		label29 = new System.Windows.Forms.Label();
		label30 = new System.Windows.Forms.Label();
		ckbGian = new System.Windows.Forms.CheckBox();
		D7163537 = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		D798C0B7 = new System.Windows.Forms.CheckBox();
		D1BF079B = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		label32 = new System.Windows.Forms.Label();
		ckbComment = new System.Windows.Forms.CheckBox();
		ckbInteract = new System.Windows.Forms.CheckBox();
		A6A58F86 = new System.Windows.Forms.TextBox();
		E10B7680 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		A8944402 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		EE9732BD.SuspendLayout();
		plComment.SuspendLayout();
		plInteract.SuspendLayout();
		A8944402.SuspendLayout();
		SuspendLayout();
		E78F4F09.Fixed = true;
		E78F4F09.Horizontal = true;
		E78F4F09.TargetControl = E3A0061B;
		E78F4F09.Vertical = true;
		E3A0061B.BackColor = System.Drawing.Color.Transparent;
		E3A0061B.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E3A0061B.Dock = System.Windows.Forms.DockStyle.Fill;
		E3A0061B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E3A0061B.ForeColor = System.Drawing.Color.Black;
		E3A0061B.Location = new System.Drawing.Point(0, 0);
		E3A0061B.Name = "bunifuCustomLabel1";
		E3A0061B.Size = new System.Drawing.Size(359, 31);
		E3A0061B.TabIndex = 12;
		E3A0061B.Text = "Cấu hình Xem Story";
		E3A0061B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(E3A0061B);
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
		EE9732BD.BackColor = System.Drawing.Color.White;
		EE9732BD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		EE9732BD.Controls.Add(txtLinkStory);
		EE9732BD.Controls.Add(plComment);
		EE9732BD.Controls.Add(plInteract);
		EE9732BD.Controls.Add(ckbComment);
		EE9732BD.Controls.Add(ckbInteract);
		EE9732BD.Controls.Add(A6A58F86);
		EE9732BD.Controls.Add(E10B7680);
		EE9732BD.Controls.Add(label1);
		EE9732BD.Controls.Add(btnCancel);
		EE9732BD.Controls.Add(btnAdd);
		EE9732BD.Controls.Add(A8944402);
		EE9732BD.Cursor = System.Windows.Forms.Cursors.Arrow;
		EE9732BD.Dock = System.Windows.Forms.DockStyle.Fill;
		EE9732BD.Location = new System.Drawing.Point(0, 0);
		EE9732BD.Name = "panel1";
		EE9732BD.Size = new System.Drawing.Size(362, 266);
		EE9732BD.TabIndex = 0;
		EE9732BD.Paint += new System.Windows.Forms.PaintEventHandler(BA2FA5A0);
		txtLinkStory.Location = new System.Drawing.Point(30, 98);
		txtLinkStory.Multiline = true;
		txtLinkStory.Name = "txtLinkStory";
		txtLinkStory.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		txtLinkStory.Size = new System.Drawing.Size(296, 111);
		txtLinkStory.TabIndex = 32;
		txtLinkStory.WordWrap = false;
		txtLinkStory.TextChanged += new System.EventHandler(E415AB36);
		plComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plComment.Controls.Add(button2);
		plComment.Controls.Add(label8);
		plComment.Controls.Add(txtComment);
		plComment.Controls.Add(lblStatus);
		plComment.Location = new System.Drawing.Point(48, 378);
		plComment.Name = "plComment";
		plComment.Size = new System.Drawing.Size(278, 164);
		plComment.TabIndex = 8;
		button2.Cursor = System.Windows.Forms.Cursors.Help;
		button2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button2.Location = new System.Drawing.Point(246, 2);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(23, 23);
		button2.TabIndex = 3;
		button2.Text = "?";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(3, 141);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(265, 16);
		label8.TabIndex = 2;
		label8.Text = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})";
		txtComment.Location = new System.Drawing.Point(7, 27);
		txtComment.Multiline = true;
		txtComment.Name = "txtComment";
		txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		txtComment.Size = new System.Drawing.Size(261, 111);
		txtComment.TabIndex = 1;
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(D999CDB0);
		lblStatus.AutoSize = true;
		lblStatus.Location = new System.Drawing.Point(3, 5);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(139, 16);
		lblStatus.TabIndex = 0;
		lblStatus.Text = "Nội dung bình luận (0):";
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(label25);
		plInteract.Controls.Add(CC339C3C);
		plInteract.Controls.Add(DE8109AE);
		plInteract.Controls.Add(label28);
		plInteract.Controls.Add(label29);
		plInteract.Controls.Add(label30);
		plInteract.Controls.Add(ckbGian);
		plInteract.Controls.Add(D7163537);
		plInteract.Controls.Add(ckbWow);
		plInteract.Controls.Add(ckbHaha);
		plInteract.Controls.Add(D798C0B7);
		plInteract.Controls.Add(D1BF079B);
		plInteract.Controls.Add(ckbLike);
		plInteract.Controls.Add(label32);
		plInteract.Location = new System.Drawing.Point(48, 309);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(278, 40);
		plInteract.TabIndex = 6;
		label25.Cursor = System.Windows.Forms.Cursors.Hand;
		label25.Location = new System.Drawing.Point(4, 1);
		label25.Name = "label25";
		label25.Size = new System.Drawing.Size(30, 16);
		label25.TabIndex = 0;
		label25.Text = "Like";
		label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label25.Click += new System.EventHandler(label25_Click);
		CC339C3C.Cursor = System.Windows.Forms.Cursors.Hand;
		CC339C3C.Location = new System.Drawing.Point(40, 1);
		CC339C3C.Name = "label26";
		CC339C3C.Size = new System.Drawing.Size(33, 16);
		CC339C3C.TabIndex = 2;
		CC339C3C.Text = "Tym";
		CC339C3C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CC339C3C.Click += new System.EventHandler(FD33F48E);
		DE8109AE.Cursor = System.Windows.Forms.Cursors.Hand;
		DE8109AE.Location = new System.Drawing.Point(75, 1);
		DE8109AE.Name = "label27";
		DE8109AE.Size = new System.Drawing.Size(52, 16);
		DE8109AE.TabIndex = 4;
		DE8109AE.Text = "Thương";
		DE8109AE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		DE8109AE.Click += new System.EventHandler(B132553E);
		label28.Cursor = System.Windows.Forms.Cursors.Hand;
		label28.Location = new System.Drawing.Point(128, 1);
		label28.Name = "label28";
		label28.Size = new System.Drawing.Size(37, 16);
		label28.TabIndex = 6;
		label28.Text = "Haha";
		label28.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label28.Click += new System.EventHandler(ED9B4A31);
		label29.Cursor = System.Windows.Forms.Cursors.Hand;
		label29.Location = new System.Drawing.Point(167, 1);
		label29.Name = "label29";
		label29.Size = new System.Drawing.Size(37, 16);
		label29.TabIndex = 8;
		label29.Text = "Wow";
		label29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label29.Click += new System.EventHandler(label29_Click);
		label30.Cursor = System.Windows.Forms.Cursors.Hand;
		label30.Location = new System.Drawing.Point(206, 1);
		label30.Name = "label30";
		label30.Size = new System.Drawing.Size(36, 16);
		label30.TabIndex = 10;
		label30.Text = "Buồn";
		label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label30.Click += new System.EventHandler(label30_Click);
		ckbGian.AutoSize = true;
		ckbGian.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGian.Location = new System.Drawing.Point(252, 20);
		ckbGian.Name = "ckbGian";
		ckbGian.Size = new System.Drawing.Size(15, 14);
		ckbGian.TabIndex = 13;
		ckbGian.UseVisualStyleBackColor = true;
		D7163537.AutoSize = true;
		D7163537.Cursor = System.Windows.Forms.Cursors.Hand;
		D7163537.Location = new System.Drawing.Point(218, 20);
		D7163537.Name = "ckbBuon";
		D7163537.Size = new System.Drawing.Size(15, 14);
		D7163537.TabIndex = 11;
		D7163537.UseVisualStyleBackColor = true;
		ckbWow.AutoSize = true;
		ckbWow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWow.Location = new System.Drawing.Point(179, 20);
		ckbWow.Name = "ckbWow";
		ckbWow.Size = new System.Drawing.Size(15, 14);
		ckbWow.TabIndex = 9;
		ckbWow.UseVisualStyleBackColor = true;
		ckbHaha.AutoSize = true;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Location = new System.Drawing.Point(139, 20);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(15, 14);
		ckbHaha.TabIndex = 7;
		ckbHaha.UseVisualStyleBackColor = true;
		D798C0B7.AutoSize = true;
		D798C0B7.Cursor = System.Windows.Forms.Cursors.Hand;
		D798C0B7.Location = new System.Drawing.Point(94, 20);
		D798C0B7.Name = "ckbThuong";
		D798C0B7.Size = new System.Drawing.Size(15, 14);
		D798C0B7.TabIndex = 5;
		D798C0B7.UseVisualStyleBackColor = true;
		D1BF079B.AutoSize = true;
		D1BF079B.Cursor = System.Windows.Forms.Cursors.Hand;
		D1BF079B.Location = new System.Drawing.Point(48, 20);
		D1BF079B.Name = "ckbTym";
		D1BF079B.Size = new System.Drawing.Size(15, 14);
		D1BF079B.TabIndex = 3;
		D1BF079B.UseVisualStyleBackColor = true;
		ckbLike.AutoSize = true;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Location = new System.Drawing.Point(11, 20);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(15, 14);
		ckbLike.TabIndex = 1;
		ckbLike.UseVisualStyleBackColor = true;
		label32.Cursor = System.Windows.Forms.Cursors.Hand;
		label32.Location = new System.Drawing.Point(242, 1);
		label32.Name = "label32";
		label32.Size = new System.Drawing.Size(33, 16);
		label32.TabIndex = 12;
		label32.Text = "Giận";
		label32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label32.Click += new System.EventHandler(label32_Click);
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(30, 353);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(130, 20);
		ckbComment.TabIndex = 7;
		ckbComment.Text = "Tư\u0323 đô\u0323ng bi\u0300nh luâ\u0323n";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(ckbComment_CheckedChanged);
		ckbInteract.AutoSize = true;
		ckbInteract.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbInteract.Location = new System.Drawing.Point(30, 285);
		ckbInteract.Name = "ckbInteract";
		ckbInteract.Size = new System.Drawing.Size(112, 20);
		ckbInteract.TabIndex = 5;
		ckbInteract.Text = "Ba\u0300y to\u0309 ca\u0309m xu\u0301c";
		ckbInteract.UseVisualStyleBackColor = true;
		ckbInteract.CheckedChanged += new System.EventHandler(F5B27035);
		A6A58F86.Location = new System.Drawing.Point(132, 49);
		A6A58F86.Name = "txtTenHanhDong";
		A6A58F86.Size = new System.Drawing.Size(194, 23);
		A6A58F86.TabIndex = 0;
		E10B7680.AutoSize = true;
		E10B7680.Location = new System.Drawing.Point(27, 78);
		E10B7680.Name = "label2";
		E10B7680.Size = new System.Drawing.Size(115, 16);
		E10B7680.TabIndex = 31;
		E10B7680.Text = "Danh sách link (0):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(189, 224);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(82, 224);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(E82E76B9);
		A8944402.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A8944402.BackColor = System.Drawing.Color.White;
		A8944402.BorderRadius = 0;
		A8944402.BottomSahddow = true;
		A8944402.color = System.Drawing.Color.DarkViolet;
		A8944402.Controls.Add(pnlHeader);
		A8944402.LeftSahddow = false;
		A8944402.Location = new System.Drawing.Point(1, 0);
		A8944402.Name = "bunifuCards1";
		A8944402.RightSahddow = true;
		A8944402.ShadowDepth = 20;
		A8944402.Size = new System.Drawing.Size(359, 37);
		A8944402.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 266);
		base.Controls.Add(EE9732BD);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXemStoryChiDinh";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(C514B812);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		EE9732BD.ResumeLayout(false);
		EE9732BD.PerformLayout();
		plComment.ResumeLayout(false);
		plComment.PerformLayout();
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		A8944402.ResumeLayout(false);
		ResumeLayout(false);
	}
}
