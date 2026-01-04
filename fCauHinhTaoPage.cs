using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhTaoPage : Form
{
	internal bool bool_0 = false;

	internal List<string> list_0 = new List<string>();

	internal List<string> list_1 = new List<string>();

	internal List<string> list_2 = new List<string>();

	internal List<string> B1273BAA = new List<string>();

	internal List<string> list_3 = new List<string>();

	internal List<string> list_4 = new List<string>();

	internal List<string> FE907484 = new List<string>();

	internal List<string> list_5 = new List<string>();

	internal List<string> list_6 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button A8281D8C;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox B4A8EDB8;

	internal CheckBox FF1257A1;

	internal Panel B016ED3F;

	internal NumericUpDown D1351592;

	internal Label label1;

	internal CheckBox ckbFollow;

	internal Panel plFollow;

	internal TextBox txtId;

	internal Label label2;

	internal CheckBox C3045129;

	internal Panel plCapNhatThongTin;

	internal Button button5;

	internal Button button3;

	internal Button D5AF0409;

	internal Button F3A19525;

	internal Button button4;

	internal Button button2;

	internal Button button1;

	internal CheckBox A0925884;

	internal Button DD1DAB9B;

	internal Label label3;

	internal CheckBox ckbLikePage;

	internal Panel D015571C;

	internal TextBox txtPageId;

	internal Label label4;

	internal CheckBox ckbJoinGroup;

	internal Panel plJoinGroup;

	internal TextBox txtGroupId;

	internal Label label5;

	internal CheckBox ckbRandomTen;

	internal Button button9;

	internal Label BC25C632;

	public fCauHinhTaoPage()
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
		GClass21.smethod_0("configTaoPage").method_6("ckbGetToken", C3045129.Checked);
		GClass21.smethod_0("configTaoPage").method_6("ckbTaoPage", FF1257A1.Checked);
		GClass21.smethod_0("configTaoPage").method_6("nudSoLuongPage", D1351592.Value);
		GClass21.smethod_0("configTaoPage").method_6("ckbCapNhatThongTin", A0925884.Checked);
		GClass21.smethod_0("configTaoPage").method_6("ckbRandomTen", ckbRandomTen.Checked);
		GClass21.smethod_0("configTaoPage").method_7("lstTenPage", list_0);
		GClass21.smethod_0("configTaoPage").method_7("lstDanhMuc", list_1);
		GClass21.smethod_0("configTaoPage").method_7("lstBio", list_2);
		GClass21.smethod_0("configTaoPage").method_7("lstZip", B1273BAA);
		GClass21.smethod_0("configTaoPage").method_7("lstWebsite", list_3);
		GClass21.smethod_0("configTaoPage").method_7("lstStreet", list_4);
		GClass21.smethod_0("configTaoPage").method_7("lstPhone", FE907484);
		GClass21.smethod_0("configTaoPage").method_7("lstEmail", list_5);
		GClass21.smethod_0("configTaoPage").method_7("lstCity", list_6);
		GClass21.smethod_0("configTaoPage").method_6("ckbFollow", ckbFollow.Checked);
		GClass21.smethod_0("configTaoPage").method_6("txtId", txtId.Text.Trim());
		GClass21.smethod_0("configTaoPage").method_6("ckbLikePage", ckbLikePage.Checked);
		GClass21.smethod_0("configTaoPage").method_6("txtPageId", txtPageId.Text.Trim());
		GClass21.smethod_0("configTaoPage").method_6("ckbJoinGroup", ckbJoinGroup.Checked);
		GClass21.smethod_0("configTaoPage").method_6("txtGroupId", txtGroupId.Text.Trim());
		GClass21.smethod_2("configTaoPage");
		bool_0 = true;
		Close();
	}

	private void BD33B1BF(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhTaoPage_Load(object sender, EventArgs e)
	{
		C3045129.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbGetToken");
		FF1257A1.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbTaoPage");
		D1351592.Value = GClass21.smethod_0("configTaoPage").method_4("nudSoLuongPage", 5);
		A0925884.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbCapNhatThongTin");
		ckbRandomTen.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbRandomTen", E09B8081: true);
		list_0 = GClass21.smethod_0("configTaoPage").method_3("lstTenPage");
		list_1 = GClass21.smethod_0("configTaoPage").method_3("lstDanhMuc");
		list_2 = GClass21.smethod_0("configTaoPage").method_3("lstBio");
		B1273BAA = GClass21.smethod_0("configTaoPage").method_3("lstZip");
		list_3 = GClass21.smethod_0("configTaoPage").method_3("lstWebsite");
		list_4 = GClass21.smethod_0("configTaoPage").method_3("lstStreet");
		FE907484 = GClass21.smethod_0("configTaoPage").method_3("lstPhone");
		list_5 = GClass21.smethod_0("configTaoPage").method_3("lstEmail");
		list_6 = GClass21.smethod_0("configTaoPage").method_3("lstCity");
		ckbFollow.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbFollow");
		txtId.Text = GClass21.smethod_0("configTaoPage").method_1("txtId");
		ckbLikePage.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbLikePage");
		txtPageId.Text = GClass21.smethod_0("configTaoPage").method_1("txtPageId");
		ckbJoinGroup.Checked = GClass21.smethod_0("configTaoPage").method_5("ckbJoinGroup");
		txtGroupId.Text = GClass21.smethod_0("configTaoPage").method_1("txtGroupId");
		if (list_0.Count == 0)
		{
			list_0.Add("MaxPhoneFarm *****");
		}
		if (list_1.Count == 0)
		{
			list_1.Add("2347428775505624");
		}
		if (list_2.Count == 0)
		{
			list_2.Add("Phần mềm nuôi Facebook tự động - Hotline/zalo: 0975 337 854 - 085.226.1234");
		}
		if (B1273BAA.Count == 0)
		{
			B1273BAA.Add("100000");
		}
		if (list_3.Count == 0)
		{
			list_3.Add("maxphonefarm.com");
		}
		if (list_4.Count == 0)
		{
			list_4.Add("58 Trương Công Giai, Dịch Vọng, Cầu Giấy");
		}
		if (FE907484.Count == 0)
		{
			FE907484.Add("097 533 78 54");
		}
		if (list_5.Count == 0)
		{
			list_5.Add("hotro@maxphonefarm.com");
		}
		if (list_6.Count == 0)
		{
			list_6.Add("106388046062960");
		}
		C3045129_CheckedChanged(null, null);
		ckbFollow_CheckedChanged(null, null);
		A0925884_CheckedChanged(null, null);
		ckbLikePage_CheckedChanged(null, null);
		ckbJoinGroup_CheckedChanged(null, null);
		ckbRandomTen_CheckedChanged(null, null);
	}

	private void C3045129_CheckedChanged(object sender, EventArgs e)
	{
		B016ED3F.Enabled = FF1257A1.Checked;
	}

	private void ckbFollow_CheckedChanged(object sender, EventArgs e)
	{
		plFollow.Enabled = ckbFollow.Checked;
	}

	private void A0925884_CheckedChanged(object sender, EventArgs e)
	{
		plCapNhatThongTin.Enabled = A0925884.Checked;
	}

	private void method_0(string string_0)
	{
		switch (Class145.AE114F16(string_0))
		{
		case 898528047u:
			if (string_0 == "tenPage")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_0, "Nhâ\u0323p danh sa\u0301ch tên page", "Danh sa\u0301ch tên page", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_0 = fNhapDuLieu4.list_0;
			}
			break;
		case 230981954u:
			if (string_0 == "city")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_6, "Nhâ\u0323p danh sa\u0301ch id thành phố", "Danh sa\u0301ch id thành phố", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_6 = fNhapDuLieu4.list_0;
			}
			break;
		case 1986331710u:
			if (string_0 == "street")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_4, "Nhâ\u0323p danh sa\u0301ch street", "Danh sa\u0301ch street", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_4 = fNhapDuLieu4.list_0;
			}
			break;
		case 1540020817u:
			if (string_0 == "bio")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_2, "Nhâ\u0323p danh sa\u0301ch bio", "Danh sa\u0301ch bio", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_2 = fNhapDuLieu4.list_0;
			}
			break;
		case 2324124615u:
			if (string_0 == "email")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_5, "Nhâ\u0323p danh sa\u0301ch email", "Danh sa\u0301ch email", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_5 = fNhapDuLieu4.list_0;
			}
			break;
		case 2000032175u:
			if (string_0 == "phone")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(FE907484, "Nhâ\u0323p danh sa\u0301ch phone", "Danh sa\u0301ch phone", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				FE907484 = fNhapDuLieu4.list_0;
			}
			break;
		case 4243573962u:
			if (string_0 == "website")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_3, "Nhâ\u0323p danh sa\u0301ch website", "Danh sa\u0301ch website", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_3 = fNhapDuLieu4.list_0;
			}
			break;
		case 3255466783u:
			if (string_0 == "danhMuc")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_1, "Nhâ\u0323p danh sa\u0301ch id danh mục", "Danh sa\u0301ch id danh mục", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_1 = fNhapDuLieu4.list_0;
			}
			break;
		case 2877453236u:
			if (string_0 == "zip")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(B1273BAA, "Nhâ\u0323p danh sa\u0301ch zip", "Danh sa\u0301ch zip", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				B1273BAA = fNhapDuLieu4.list_0;
			}
			break;
		}
	}

	private void B485DEA6(object sender, EventArgs e)
	{
		method_0("bio");
	}

	private void DD1DAB9B_Click(object sender, EventArgs e)
	{
		method_0("danhMuc");
	}

	private void D42E1B90(object sender, EventArgs e)
	{
		method_0("website");
	}

	private void B8B1CBAF(object sender, EventArgs e)
	{
		method_0("street");
	}

	private void E4BED014(object sender, EventArgs e)
	{
		method_0("zip");
	}

	private void F00EAF3A(object sender, EventArgs e)
	{
		method_0("phone");
	}

	private void F3A19525_Click(object sender, EventArgs e)
	{
		method_0("city");
	}

	private void D5AF0409_Click(object sender, EventArgs e)
	{
		method_0("email");
	}

	private void ckbLikePage_CheckedChanged(object sender, EventArgs e)
	{
		D015571C.Enabled = ckbLikePage.Checked;
	}

	private void ckbJoinGroup_CheckedChanged(object sender, EventArgs e)
	{
		plJoinGroup.Enabled = ckbJoinGroup.Checked;
	}

	private void C0AE6BBF(object sender, EventArgs e)
	{
		method_0("tenPage");
	}

	private void ckbRandomTen_CheckedChanged(object sender, EventArgs e)
	{
		button9.Enabled = !ckbRandomTen.Checked;
	}

	protected override void Dispose(bool FA88712A)
	{
		if (FA88712A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(FA88712A);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhTaoPage));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		B4A8EDB8 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		A8281D8C = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FF1257A1 = new System.Windows.Forms.CheckBox();
		B016ED3F = new System.Windows.Forms.Panel();
		ckbRandomTen = new System.Windows.Forms.CheckBox();
		button9 = new System.Windows.Forms.Button();
		DD1DAB9B = new System.Windows.Forms.Button();
		plCapNhatThongTin = new System.Windows.Forms.Panel();
		button5 = new System.Windows.Forms.Button();
		button3 = new System.Windows.Forms.Button();
		D5AF0409 = new System.Windows.Forms.Button();
		F3A19525 = new System.Windows.Forms.Button();
		button4 = new System.Windows.Forms.Button();
		button2 = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		A0925884 = new System.Windows.Forms.CheckBox();
		BC25C632 = new System.Windows.Forms.Label();
		D1351592 = new System.Windows.Forms.NumericUpDown();
		label3 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		ckbFollow = new System.Windows.Forms.CheckBox();
		plFollow = new System.Windows.Forms.Panel();
		txtId = new System.Windows.Forms.TextBox();
		label2 = new System.Windows.Forms.Label();
		C3045129 = new System.Windows.Forms.CheckBox();
		ckbLikePage = new System.Windows.Forms.CheckBox();
		D015571C = new System.Windows.Forms.Panel();
		txtPageId = new System.Windows.Forms.TextBox();
		label4 = new System.Windows.Forms.Label();
		ckbJoinGroup = new System.Windows.Forms.CheckBox();
		plJoinGroup = new System.Windows.Forms.Panel();
		txtGroupId = new System.Windows.Forms.TextBox();
		label5 = new System.Windows.Forms.Label();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B4A8EDB8).BeginInit();
		B016ED3F.SuspendLayout();
		plCapNhatThongTin.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D1351592).BeginInit();
		plFollow.SuspendLayout();
		D015571C.SuspendLayout();
		plJoinGroup.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(714, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(B4A8EDB8);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(714, 32);
		pnlHeader.TabIndex = 9;
		B4A8EDB8.Cursor = System.Windows.Forms.Cursors.Default;
		B4A8EDB8.Image = B912121A.D7043492;
		B4A8EDB8.Location = new System.Drawing.Point(3, 2);
		B4A8EDB8.Name = "pictureBox1";
		B4A8EDB8.Size = new System.Drawing.Size(34, 27);
		B4A8EDB8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B4A8EDB8.TabIndex = 17;
		B4A8EDB8.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(682, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(714, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Ta\u0323o page";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A8281D8C.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A8281D8C.BackColor = System.Drawing.Color.Maroon;
		A8281D8C.Cursor = System.Windows.Forms.Cursors.Hand;
		A8281D8C.FlatAppearance.BorderSize = 0;
		A8281D8C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A8281D8C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A8281D8C.ForeColor = System.Drawing.Color.White;
		A8281D8C.Location = new System.Drawing.Point(365, 237);
		A8281D8C.Name = "btnCancel";
		A8281D8C.Size = new System.Drawing.Size(92, 29);
		A8281D8C.TabIndex = 4;
		A8281D8C.Text = "Đo\u0301ng";
		A8281D8C.UseVisualStyleBackColor = false;
		A8281D8C.Click += new System.EventHandler(BD33B1BF);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(261, 237);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		FF1257A1.AutoSize = true;
		FF1257A1.Cursor = System.Windows.Forms.Cursors.Hand;
		FF1257A1.Location = new System.Drawing.Point(30, 87);
		FF1257A1.Name = "ckbTaoPage";
		FF1257A1.Size = new System.Drawing.Size(80, 20);
		FF1257A1.TabIndex = 5;
		FF1257A1.Text = "Ta\u0323o page";
		FF1257A1.UseVisualStyleBackColor = true;
		FF1257A1.CheckedChanged += new System.EventHandler(C3045129_CheckedChanged);
		B016ED3F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B016ED3F.Controls.Add(ckbRandomTen);
		B016ED3F.Controls.Add(button9);
		B016ED3F.Controls.Add(DD1DAB9B);
		B016ED3F.Controls.Add(plCapNhatThongTin);
		B016ED3F.Controls.Add(A0925884);
		B016ED3F.Controls.Add(BC25C632);
		B016ED3F.Controls.Add(D1351592);
		B016ED3F.Controls.Add(label3);
		B016ED3F.Controls.Add(label1);
		B016ED3F.Location = new System.Drawing.Point(30, 108);
		B016ED3F.Name = "plTaoPage";
		B016ED3F.Size = new System.Drawing.Size(351, 95);
		B016ED3F.TabIndex = 6;
		ckbRandomTen.AutoSize = true;
		ckbRandomTen.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbRandomTen.Location = new System.Drawing.Point(73, 37);
		ckbRandomTen.Name = "ckbRandomTen";
		ckbRandomTen.Size = new System.Drawing.Size(73, 20);
		ckbRandomTen.TabIndex = 4;
		ckbRandomTen.Text = "Random";
		ckbRandomTen.UseVisualStyleBackColor = true;
		ckbRandomTen.CheckedChanged += new System.EventHandler(ckbRandomTen_CheckedChanged);
		button9.Cursor = System.Windows.Forms.Cursors.Hand;
		button9.Location = new System.Drawing.Point(152, 34);
		button9.Name = "button9";
		button9.Size = new System.Drawing.Size(192, 25);
		button9.TabIndex = 0;
		button9.Text = "Nhập";
		button9.UseVisualStyleBackColor = true;
		button9.Click += new System.EventHandler(C0AE6BBF);
		DD1DAB9B.Cursor = System.Windows.Forms.Cursors.Hand;
		DD1DAB9B.Location = new System.Drawing.Point(72, 63);
		DD1DAB9B.Name = "button8";
		DD1DAB9B.Size = new System.Drawing.Size(272, 25);
		DD1DAB9B.TabIndex = 0;
		DD1DAB9B.Text = "Nhập";
		DD1DAB9B.UseVisualStyleBackColor = true;
		DD1DAB9B.Click += new System.EventHandler(DD1DAB9B_Click);
		plCapNhatThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCapNhatThongTin.Controls.Add(button5);
		plCapNhatThongTin.Controls.Add(button3);
		plCapNhatThongTin.Controls.Add(D5AF0409);
		plCapNhatThongTin.Controls.Add(F3A19525);
		plCapNhatThongTin.Controls.Add(button4);
		plCapNhatThongTin.Controls.Add(button2);
		plCapNhatThongTin.Controls.Add(button1);
		plCapNhatThongTin.Location = new System.Drawing.Point(6, 114);
		plCapNhatThongTin.Name = "plCapNhatThongTin";
		plCapNhatThongTin.Size = new System.Drawing.Size(338, 97);
		plCapNhatThongTin.TabIndex = 3;
		button5.Cursor = System.Windows.Forms.Cursors.Hand;
		button5.Location = new System.Drawing.Point(4, 5);
		button5.Name = "button5";
		button5.Size = new System.Drawing.Size(118, 25);
		button5.TabIndex = 0;
		button5.Text = "Giới thiệu (Bio)";
		button5.UseVisualStyleBackColor = true;
		button5.Click += new System.EventHandler(B485DEA6);
		button3.Cursor = System.Windows.Forms.Cursors.Hand;
		button3.Location = new System.Drawing.Point(232, 5);
		button3.Name = "button3";
		button3.Size = new System.Drawing.Size(98, 25);
		button3.TabIndex = 0;
		button3.Text = "Địa chỉ";
		button3.UseVisualStyleBackColor = true;
		button3.Click += new System.EventHandler(B8B1CBAF);
		D5AF0409.Cursor = System.Windows.Forms.Cursors.Hand;
		D5AF0409.Location = new System.Drawing.Point(128, 67);
		D5AF0409.Name = "button7";
		D5AF0409.Size = new System.Drawing.Size(98, 25);
		D5AF0409.TabIndex = 0;
		D5AF0409.Text = "Email";
		D5AF0409.UseVisualStyleBackColor = true;
		D5AF0409.Click += new System.EventHandler(D5AF0409_Click);
		F3A19525.Cursor = System.Windows.Forms.Cursors.Hand;
		F3A19525.Location = new System.Drawing.Point(232, 36);
		F3A19525.Name = "button6";
		F3A19525.Size = new System.Drawing.Size(98, 25);
		F3A19525.TabIndex = 0;
		F3A19525.Text = "Thành phố";
		F3A19525.UseVisualStyleBackColor = true;
		F3A19525.Click += new System.EventHandler(F3A19525_Click);
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.Location = new System.Drawing.Point(128, 36);
		button4.Name = "button4";
		button4.Size = new System.Drawing.Size(98, 25);
		button4.TabIndex = 0;
		button4.Text = "Số điện thoại";
		button4.UseVisualStyleBackColor = true;
		button4.Click += new System.EventHandler(F00EAF3A);
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Location = new System.Drawing.Point(128, 5);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(98, 25);
		button2.TabIndex = 0;
		button2.Text = "Website";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(D42E1B90);
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.Location = new System.Drawing.Point(4, 36);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(118, 25);
		button1.TabIndex = 0;
		button1.Text = "Mã Zip";
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(E4BED014);
		A0925884.AutoSize = true;
		A0925884.Cursor = System.Windows.Forms.Cursors.Hand;
		A0925884.Location = new System.Drawing.Point(6, 92);
		A0925884.Name = "ckbCapNhatThongTin";
		A0925884.Size = new System.Drawing.Size(131, 20);
		A0925884.TabIndex = 2;
		A0925884.Text = "Cập nhật thông tin";
		A0925884.UseVisualStyleBackColor = true;
		A0925884.CheckedChanged += new System.EventHandler(A0925884_CheckedChanged);
		BC25C632.AutoSize = true;
		BC25C632.Location = new System.Drawing.Point(3, 38);
		BC25C632.Name = "label6";
		BC25C632.Size = new System.Drawing.Size(66, 16);
		BC25C632.TabIndex = 0;
		BC25C632.Text = "Tên page:";
		D1351592.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D1351592.Location = new System.Drawing.Point(72, 5);
		D1351592.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		D1351592.Name = "nudSoLuongPage";
		D1351592.Size = new System.Drawing.Size(272, 23);
		D1351592.TabIndex = 1;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(3, 67);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(69, 16);
		label3.TabIndex = 0;
		label3.Text = "Danh mục:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(3, 7);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(63, 16);
		label1.TabIndex = 0;
		label1.Text = "Sô\u0301 lươ\u0323ng:";
		ckbFollow.AutoSize = true;
		ckbFollow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFollow.Location = new System.Drawing.Point(413, 64);
		ckbFollow.Name = "ckbFollow";
		ckbFollow.Size = new System.Drawing.Size(63, 20);
		ckbFollow.TabIndex = 5;
		ckbFollow.Text = "Follow";
		ckbFollow.UseVisualStyleBackColor = true;
		ckbFollow.CheckedChanged += new System.EventHandler(ckbFollow_CheckedChanged);
		plFollow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plFollow.Controls.Add(txtId);
		plFollow.Controls.Add(label2);
		plFollow.Location = new System.Drawing.Point(413, 85);
		plFollow.Name = "plFollow";
		plFollow.Size = new System.Drawing.Size(274, 31);
		plFollow.TabIndex = 6;
		txtId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtId.Location = new System.Drawing.Point(58, 3);
		txtId.Name = "txtId";
		txtId.Size = new System.Drawing.Size(211, 23);
		txtId.TabIndex = 1;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(5, 6);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(56, 16);
		label2.TabIndex = 0;
		label2.Text = "Nhâ\u0323p Id:";
		C3045129.AutoSize = true;
		C3045129.Cursor = System.Windows.Forms.Cursors.Hand;
		C3045129.Location = new System.Drawing.Point(30, 64);
		C3045129.Name = "ckbGetToken";
		C3045129.Size = new System.Drawing.Size(131, 20);
		C3045129.TabIndex = 5;
		C3045129.Text = "Get token EAAAAU";
		C3045129.UseVisualStyleBackColor = true;
		C3045129.CheckedChanged += new System.EventHandler(C3045129_CheckedChanged);
		ckbLikePage.AutoSize = true;
		ckbLikePage.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLikePage.Location = new System.Drawing.Point(412, 118);
		ckbLikePage.Name = "ckbLikePage";
		ckbLikePage.Size = new System.Drawing.Size(80, 20);
		ckbLikePage.TabIndex = 5;
		ckbLikePage.Text = "Like page";
		ckbLikePage.UseVisualStyleBackColor = true;
		ckbLikePage.CheckedChanged += new System.EventHandler(ckbLikePage_CheckedChanged);
		D015571C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D015571C.Controls.Add(txtPageId);
		D015571C.Controls.Add(label4);
		D015571C.Location = new System.Drawing.Point(412, 139);
		D015571C.Name = "plLikePage";
		D015571C.Size = new System.Drawing.Size(274, 31);
		D015571C.TabIndex = 6;
		txtPageId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtPageId.Location = new System.Drawing.Point(58, 3);
		txtPageId.Name = "txtPageId";
		txtPageId.Size = new System.Drawing.Size(211, 23);
		txtPageId.TabIndex = 1;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(5, 6);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(56, 16);
		label4.TabIndex = 0;
		label4.Text = "Nhâ\u0323p Id:";
		ckbJoinGroup.AutoSize = true;
		ckbJoinGroup.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbJoinGroup.Location = new System.Drawing.Point(411, 172);
		ckbJoinGroup.Name = "ckbJoinGroup";
		ckbJoinGroup.Size = new System.Drawing.Size(85, 20);
		ckbJoinGroup.TabIndex = 5;
		ckbJoinGroup.Text = "Join group";
		ckbJoinGroup.UseVisualStyleBackColor = true;
		ckbJoinGroup.CheckedChanged += new System.EventHandler(ckbJoinGroup_CheckedChanged);
		plJoinGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plJoinGroup.Controls.Add(txtGroupId);
		plJoinGroup.Controls.Add(label5);
		plJoinGroup.Location = new System.Drawing.Point(411, 193);
		plJoinGroup.Name = "plJoinGroup";
		plJoinGroup.Size = new System.Drawing.Size(274, 31);
		plJoinGroup.TabIndex = 6;
		txtGroupId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtGroupId.Location = new System.Drawing.Point(58, 3);
		txtGroupId.Name = "txtGroupId";
		txtGroupId.Size = new System.Drawing.Size(211, 23);
		txtGroupId.TabIndex = 1;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(5, 6);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(56, 16);
		label5.TabIndex = 0;
		label5.Text = "Nhâ\u0323p Id:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(714, 279);
		base.Controls.Add(plJoinGroup);
		base.Controls.Add(D015571C);
		base.Controls.Add(plFollow);
		base.Controls.Add(B016ED3F);
		base.Controls.Add(ckbJoinGroup);
		base.Controls.Add(ckbLikePage);
		base.Controls.Add(ckbFollow);
		base.Controls.Add(C3045129);
		base.Controls.Add(FF1257A1);
		base.Controls.Add(A8281D8C);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhTaoPage";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhTaoPage_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B4A8EDB8).EndInit();
		B016ED3F.ResumeLayout(false);
		B016ED3F.PerformLayout();
		plCapNhatThongTin.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D1351592).EndInit();
		plFollow.ResumeLayout(false);
		plFollow.PerformLayout();
		D015571C.ResumeLayout(false);
		D015571C.PerformLayout();
		plJoinGroup.ResumeLayout(false);
		plJoinGroup.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}
}
