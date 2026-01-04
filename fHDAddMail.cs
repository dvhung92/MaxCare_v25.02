using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDAddMail : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int B4999630;

	internal static bool bool_0;

	internal List<string> list_0 = new List<string>();

	internal List<string> list_1 = new List<string>();

	internal List<string> DF847C16 = new List<string>();

	internal List<string> D21A1405 = new List<string>();

	internal List<string> E5151D37 = new List<string>();

	internal List<string> CBA4E727 = new List<string>();

	internal List<string> list_2 = new List<string>();

	internal IContainer D69D1F1D = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl F8331D12;

	internal Panel E83DC902;

	internal TextBox txtTenHanhDong;

	internal Label EEBC6016;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button E38C8487;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel DC0ADBB1;

	internal CheckBox ckbXoaMailCu;

	internal ToolTip toolTip_0;

	internal Panel plAddMail;

	internal CheckBox D4AF9828;

	internal Panel C40FA932;

	internal Label label2;

	internal TextBox E8280607;

	internal ComboBox cbbTypeMail;

	internal ComboBox EB065FA9;

	internal ComboBox E908EEAA;

	internal Button btnNhapMail;

	internal Label CDAE9AAE;

	internal Label label4;

	internal CheckBox ckbAnMail;

	internal Button button2;

	internal NumericUpDown nudDelayOtp;

	internal Label label5;

	public fHDAddMail(string ECAA8FA3, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = ECAA8FA3;
		string_2 = string_3;
		B4999630 = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Add mail";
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
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void E39E5595(object sender, EventArgs e)
	{
		try
		{
			method_1();
			method_2();
			method_0();
			D4AF9828.Checked = gclass8_0.method_5("ckbAddMail");
			E908EEAA.SelectedValue = gclass8_0.method_1("typeAddMail", "7");
			try
			{
				cbbTypeMail.SelectedValue = gclass8_0.method_1("cbbTypeMail", "0");
			}
			catch
			{
				cbbTypeMail.SelectedIndex = 0;
			}
			list_0 = gclass8_0.method_3("lstHotmail");
			list_1 = gclass8_0.method_3("lstMailDomain");
			DF847C16 = gclass8_0.method_3("lstDomain");
			D21A1405 = gclass8_0.method_3("lstDomainUnlimitMail");
			if (D21A1405.Count == 0)
			{
				D21A1405.Add("otpgmail.com");
			}
			E5151D37 = gclass8_0.method_3("lstDomainDonglaomail");
			if (E5151D37.Count == 0)
			{
				E5151D37.Add("cristionel.com");
			}
			CBA4E727 = gclass8_0.method_3("lstDomain1secmail");
			if (CBA4E727.Count == 0)
			{
				CBA4E727.Add("1secmail.com");
			}
			list_2 = gclass8_0.method_3("lstDomainMailtm");
			if (list_2.Count == 0)
			{
				list_2.Add("starmail.net");
			}
			nudDelayOtp.Value = gclass8_0.method_4("nudDelayOtp", 60);
			ckbXoaMailCu.Checked = gclass8_0.method_5("ckbXoaMailCu");
			EB065FA9.SelectedValue = gclass8_0.method_1("typeXoaMail", "0");
			E8280607.Text = gclass8_0.method_1("txtNewPass");
			ckbAnMail.Checked = gclass8_0.method_5("ckbAnMail");
			D4AF9828_CheckedChanged(null, null);
			ckbXoaMailCu_CheckedChanged(null, null);
			method_3();
			EEAC018A();
		}
		catch
		{
		}
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Sử dụng m.fb");
		dictionary.Add("1", "Sử dụng link hacked");
		dictionary.Add("2", "Sử dụng www");
		dictionary.Add("3", "Sử dụng tut không pass");
		GClass6.smethod_22(EB065FA9, dictionary);
	}

	private void method_1()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("6", "Sư\u0309 du\u0323ng Account Center");
		dictionary.Add("7", "Tut không câ\u0300n lâ\u0301y otp tư\u0300 email cu\u0303");
		GClass6.smethod_22(E908EEAA, dictionary);
	}

	private void method_2()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Hotmail");
		dictionary.Add("2", "https://generator.email/");
		dictionary.Add("3", "https://unlimitmail.com/");
		dictionary.Add("5", "https://hotmail9.com/");
		dictionary.Add("6", "https://1secmail.com/");
		dictionary.Add("8", "https://donglaomail.com/");
		GClass6.smethod_22(cbbTypeMail, dictionary);
	}

	private void D902739E(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("ckbAddMail", D4AF9828.Checked);
		gClass.method_6("typeAddMail", E908EEAA.SelectedValue);
		gClass.method_6("cbbTypeMail", cbbTypeMail.SelectedValue);
		gClass.method_7("lstHotmail", list_0);
		gClass.method_7("lstMailDomain", list_1);
		gClass.method_7("lstDomain", DF847C16);
		gClass.method_7("lstDomainUnlimitMail", D21A1405);
		gClass.method_7("lstDomainDonglaomail", E5151D37);
		gClass.method_7("lstDomain1secmail", CBA4E727);
		gClass.method_7("lstDomainMailtm", list_2);
		gClass.method_6("nudDelayOtp", nudDelayOtp.Value);
		gClass.method_6("ckbXoaMailCu", ckbXoaMailCu.Checked);
		gClass.method_6("typeXoaMail", EB065FA9.SelectedValue);
		gClass.method_6("txtNewPass", E8280607.Text.Trim());
		gClass.method_6("ckbAnMail", ckbAnMail.Checked);
		string d9A = gClass.method_10();
		if (B4999630 == 0)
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

	private void E83DC902_Paint(object sender, PaintEventArgs e)
	{
		if (E83DC902.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, E83DC902.ClientSize.Width - num, E83DC902.ClientSize.Height - num));
		}
	}

	private void D4AF9828_CheckedChanged(object sender, EventArgs e)
	{
		plAddMail.Enabled = D4AF9828.Checked;
		method_3();
	}

	private void ckbXoaMailCu_CheckedChanged(object sender, EventArgs e)
	{
		EB065FA9.Enabled = ckbXoaMailCu.Checked;
		method_3();
	}

	private void ED0EE335(object sender, EventArgs e)
	{
	}

	private void EB065FA9_SelectedIndexChanged(object sender, EventArgs e)
	{
		method_3();
	}

	private void method_3()
	{
		C40FA932.Enabled = (E908EEAA.Enabled && E908EEAA.Text.ToLower().Contains("hacked")) || (EB065FA9.Enabled && EB065FA9.Text.ToLower().Contains("hacked"));
	}

	private void cbbTypeMail_SelectedIndexChanged(object sender, EventArgs e)
	{
		EEAC018A();
	}

	private void EEAC018A()
	{
		string text = cbbTypeMail.SelectedValue.ToString();
		string text2 = text;
		string text3 = text2;
		switch (Class145.AE114F16(text3))
		{
		case 873244444u:
			if (text3 == "1")
			{
				GClass6.smethod_54(btnNhapMail, list_1.Count);
			}
			break;
		case 856466825u:
			if (text3 == "6")
			{
				GClass6.smethod_54(btnNhapMail, CBA4E727.Count);
			}
			break;
		case 839689206u:
			if (text3 == "7")
			{
				GClass6.smethod_54(btnNhapMail, list_2.Count);
			}
			break;
		case 906799682u:
			if (text3 == "3")
			{
				GClass6.smethod_54(btnNhapMail, D21A1405.Count);
			}
			break;
		case 890022063u:
			if (text3 == "0")
			{
				GClass6.smethod_54(btnNhapMail, list_0.Count);
			}
			break;
		case 1024243015u:
			if (text3 == "8")
			{
				GClass6.smethod_54(btnNhapMail, E5151D37.Count);
			}
			break;
		case 923577301u:
			if (text3 == "2")
			{
				GClass6.smethod_54(btnNhapMail, DF847C16.Count);
			}
			break;
		}
		btnNhapMail.Enabled = text != "4" && text != "5";
	}

	private void btnNhapMail_Click(object sender, EventArgs e)
	{
		string text = cbbTypeMail.SelectedValue.ToString();
		string text2 = text;
		string text3 = text2;
		switch (Class145.AE114F16(text3))
		{
		case 873244444u:
			if (text3 == "1")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_1, "Nhâ\u0323p danh sa\u0301ch link mail domain", "Danh sa\u0301ch link mail domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_1 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, list_1.Count);
			}
			break;
		case 856466825u:
			if (text3 == "6")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(CBA4E727, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				CBA4E727 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, CBA4E727.Count);
			}
			break;
		case 839689206u:
			if (text3 == "7")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_2, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_2 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, list_2.Count);
			}
			break;
		case 906799682u:
			if (text3 == "3")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(D21A1405, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				D21A1405 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, D21A1405.Count);
			}
			break;
		case 890022063u:
			if (text3 == "0")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_0, "Nhâ\u0323p danh sa\u0301ch hotmail", "Danh sa\u0301ch email|password hoă\u0323c email|password|refresh_token|client_id", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				list_0 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, list_0.Count);
			}
			break;
		case 1024243015u:
			if (text3 == "8")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(E5151D37, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				E5151D37 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, E5151D37.Count);
			}
			break;
		case 923577301u:
			if (text3 == "2")
			{
				fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(DF847C16, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
				GClass6.smethod_29(fNhapDuLieu4);
				DF847C16 = fNhapDuLieu4.list_0;
				GClass6.smethod_54(btnNhapMail, DF847C16.Count);
			}
			break;
		}
	}

	private void D8A831A0(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		string object_ = "Có thể sử dụng ký tự * để random 1 ký tự ngẫu nhiên!\r\nVí dụ: MIN****** => MINdfghta";
		GClass24.A83252B5(object_);
	}

	private void AC076194(object sender, EventArgs e)
	{
		method_3();
	}

	private void E83DC902_ParentChanged(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool CD0DC5A1)
	{
		if (CD0DC5A1 && D69D1F1D != null)
		{
			D69D1F1D.Dispose();
		}
		base.Dispose(CD0DC5A1);
	}

	private void InitializeComponent()
	{
		D69D1F1D = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDAddMail));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(D69D1F1D);
		DC0ADBB1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		F8331D12 = new Bunifu.Framework.UI.BunifuDragControl(D69D1F1D);
		pnlHeader = new System.Windows.Forms.Panel();
		E38C8487 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E83DC902 = new System.Windows.Forms.Panel();
		plAddMail = new System.Windows.Forms.Panel();
		nudDelayOtp = new System.Windows.Forms.NumericUpDown();
		E908EEAA = new System.Windows.Forms.ComboBox();
		btnNhapMail = new System.Windows.Forms.Button();
		cbbTypeMail = new System.Windows.Forms.ComboBox();
		CDAE9AAE = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		EB065FA9 = new System.Windows.Forms.ComboBox();
		C40FA932 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		label2 = new System.Windows.Forms.Label();
		E8280607 = new System.Windows.Forms.TextBox();
		D4AF9828 = new System.Windows.Forms.CheckBox();
		ckbAnMail = new System.Windows.Forms.CheckBox();
		ckbXoaMailCu = new System.Windows.Forms.CheckBox();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		EEBC6016 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(D69D1F1D);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		E83DC902.SuspendLayout();
		plAddMail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayOtp).BeginInit();
		C40FA932.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = DC0ADBB1;
		bunifuDragControl_0.Vertical = true;
		DC0ADBB1.BackColor = System.Drawing.Color.Transparent;
		DC0ADBB1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		DC0ADBB1.Dock = System.Windows.Forms.DockStyle.Fill;
		DC0ADBB1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DC0ADBB1.ForeColor = System.Drawing.Color.Black;
		DC0ADBB1.Location = new System.Drawing.Point(0, 0);
		DC0ADBB1.Name = "bunifuCustomLabel1";
		DC0ADBB1.Size = new System.Drawing.Size(356, 31);
		DC0ADBB1.TabIndex = 12;
		DC0ADBB1.Text = "Cấu hình Add Mail";
		DC0ADBB1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F8331D12.Fixed = true;
		F8331D12.Horizontal = true;
		F8331D12.TargetControl = pnlHeader;
		F8331D12.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(E38C8487);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(DC0ADBB1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(356, 31);
		pnlHeader.TabIndex = 9;
		E38C8487.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E38C8487.Cursor = System.Windows.Forms.Cursors.Hand;
		E38C8487.FlatAppearance.BorderSize = 0;
		E38C8487.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E38C8487.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E38C8487.ForeColor = System.Drawing.Color.White;
		E38C8487.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		E38C8487.Location = new System.Drawing.Point(325, 1);
		E38C8487.Name = "button1";
		E38C8487.Size = new System.Drawing.Size(30, 30);
		E38C8487.TabIndex = 77;
		E38C8487.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E38C8487.UseVisualStyleBackColor = true;
		E38C8487.Click += new System.EventHandler(D902739E);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		E83DC902.BackColor = System.Drawing.Color.White;
		E83DC902.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E83DC902.Controls.Add(plAddMail);
		E83DC902.Controls.Add(EB065FA9);
		E83DC902.Controls.Add(C40FA932);
		E83DC902.Controls.Add(D4AF9828);
		E83DC902.Controls.Add(ckbAnMail);
		E83DC902.Controls.Add(ckbXoaMailCu);
		E83DC902.Controls.Add(txtTenHanhDong);
		E83DC902.Controls.Add(EEBC6016);
		E83DC902.Controls.Add(btnCancel);
		E83DC902.Controls.Add(btnAdd);
		E83DC902.Controls.Add(bunifuCards1);
		E83DC902.Cursor = System.Windows.Forms.Cursors.Arrow;
		E83DC902.Dock = System.Windows.Forms.DockStyle.Fill;
		E83DC902.Location = new System.Drawing.Point(0, 0);
		E83DC902.Name = "panel1";
		E83DC902.Size = new System.Drawing.Size(359, 246);
		E83DC902.TabIndex = 0;
		E83DC902.Paint += new System.Windows.Forms.PaintEventHandler(E83DC902_Paint);
		E83DC902.ParentChanged += new System.EventHandler(E83DC902_ParentChanged);
		plAddMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAddMail.Controls.Add(nudDelayOtp);
		plAddMail.Controls.Add(E908EEAA);
		plAddMail.Controls.Add(btnNhapMail);
		plAddMail.Controls.Add(cbbTypeMail);
		plAddMail.Controls.Add(CDAE9AAE);
		plAddMail.Controls.Add(label5);
		plAddMail.Controls.Add(label4);
		plAddMail.Location = new System.Drawing.Point(23, 100);
		plAddMail.Name = "plAddMail";
		plAddMail.Size = new System.Drawing.Size(311, 63);
		plAddMail.TabIndex = 115;
		nudDelayOtp.Location = new System.Drawing.Point(101, 34);
		nudDelayOtp.Maximum = new decimal(new int[4] { 99999999, 0, 0, 0 });
		nudDelayOtp.Name = "nudDelayOtp";
		nudDelayOtp.Size = new System.Drawing.Size(68, 23);
		nudDelayOtp.TabIndex = 118;
		E908EEAA.Cursor = System.Windows.Forms.Cursors.Hand;
		E908EEAA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E908EEAA.FormattingEnabled = true;
		E908EEAA.Location = new System.Drawing.Point(101, 99);
		E908EEAA.Name = "cbbAddMail";
		E908EEAA.Size = new System.Drawing.Size(205, 24);
		E908EEAA.TabIndex = 116;
		E908EEAA.SelectionChangeCommitted += new System.EventHandler(AC076194);
		E908EEAA.Click += new System.EventHandler(D8A831A0);
		btnNhapMail.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapMail.Location = new System.Drawing.Point(220, 3);
		btnNhapMail.Name = "btnNhapMail";
		btnNhapMail.Size = new System.Drawing.Size(86, 26);
		btnNhapMail.TabIndex = 117;
		btnNhapMail.Text = "Nhập (0)";
		btnNhapMail.UseVisualStyleBackColor = true;
		btnNhapMail.Click += new System.EventHandler(btnNhapMail_Click);
		cbbTypeMail.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeMail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeMail.DropDownWidth = 200;
		cbbTypeMail.FormattingEnabled = true;
		cbbTypeMail.Location = new System.Drawing.Point(101, 4);
		cbbTypeMail.Name = "cbbTypeMail";
		cbbTypeMail.Size = new System.Drawing.Size(113, 24);
		cbbTypeMail.TabIndex = 116;
		cbbTypeMail.SelectedIndexChanged += new System.EventHandler(cbbTypeMail_SelectedIndexChanged);
		CDAE9AAE.AutoSize = true;
		CDAE9AAE.Location = new System.Drawing.Point(1, 102);
		CDAE9AAE.Name = "label3";
		CDAE9AAE.Size = new System.Drawing.Size(64, 16);
		CDAE9AAE.TabIndex = 31;
		CDAE9AAE.Text = "Tùy chọn:";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(1, 36);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(96, 16);
		label5.TabIndex = 31;
		label5.Text = "Chờ lấy otp (s):";
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(1, 7);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(63, 16);
		label4.TabIndex = 31;
		label4.Text = "Loại mail:";
		EB065FA9.Cursor = System.Windows.Forms.Cursors.Hand;
		EB065FA9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		EB065FA9.FormattingEnabled = true;
		EB065FA9.Location = new System.Drawing.Point(125, 400);
		EB065FA9.Name = "cbbXoaMailCu";
		EB065FA9.Size = new System.Drawing.Size(209, 24);
		EB065FA9.TabIndex = 116;
		EB065FA9.SelectedIndexChanged += new System.EventHandler(EB065FA9_SelectedIndexChanged);
		C40FA932.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C40FA932.Controls.Add(button2);
		C40FA932.Controls.Add(label2);
		C40FA932.Controls.Add(E8280607);
		C40FA932.Location = new System.Drawing.Point(23, 430);
		C40FA932.Name = "plMatKhauMoi";
		C40FA932.Size = new System.Drawing.Size(311, 31);
		C40FA932.TabIndex = 115;
		button2.Cursor = System.Windows.Forms.Cursors.Help;
		button2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button2.Location = new System.Drawing.Point(282, 3);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(24, 24);
		button2.TabIndex = 151;
		button2.Text = "?";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(2, 6);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(89, 16);
		label2.TabIndex = 31;
		label2.Text = "Mật khẩu mới:";
		E8280607.Location = new System.Drawing.Point(101, 3);
		E8280607.Name = "txtNewPass";
		E8280607.Size = new System.Drawing.Size(178, 23);
		E8280607.TabIndex = 0;
		D4AF9828.AutoSize = true;
		D4AF9828.Cursor = System.Windows.Forms.Cursors.Hand;
		D4AF9828.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		D4AF9828.Location = new System.Drawing.Point(23, 78);
		D4AF9828.Name = "ckbAddMail";
		D4AF9828.Size = new System.Drawing.Size(75, 20);
		D4AF9828.TabIndex = 113;
		D4AF9828.Text = "Add Mail";
		D4AF9828.UseVisualStyleBackColor = true;
		D4AF9828.CheckedChanged += new System.EventHandler(D4AF9828_CheckedChanged);
		ckbAnMail.AutoSize = true;
		ckbAnMail.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAnMail.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbAnMail.Location = new System.Drawing.Point(23, 321);
		ckbAnMail.Name = "ckbAnMail";
		ckbAnMail.Size = new System.Drawing.Size(69, 20);
		ckbAnMail.TabIndex = 113;
		ckbAnMail.Text = "Ẩn mail";
		ckbAnMail.UseVisualStyleBackColor = true;
		ckbXoaMailCu.AutoSize = true;
		ckbXoaMailCu.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaMailCu.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbXoaMailCu.Location = new System.Drawing.Point(23, 169);
		ckbXoaMailCu.Name = "ckbXoaMailCu";
		ckbXoaMailCu.Size = new System.Drawing.Size(183, 20);
		ckbXoaMailCu.TabIndex = 113;
		ckbXoaMailCu.Text = "Xóa mail không co\u0301 trên tool";
		ckbXoaMailCu.UseVisualStyleBackColor = true;
		ckbXoaMailCu.CheckedChanged += new System.EventHandler(ckbXoaMailCu_CheckedChanged);
		txtTenHanhDong.Location = new System.Drawing.Point(125, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(209, 23);
		txtTenHanhDong.TabIndex = 0;
		EEBC6016.AutoSize = true;
		EEBC6016.Location = new System.Drawing.Point(20, 52);
		EEBC6016.Name = "label1";
		EEBC6016.Size = new System.Drawing.Size(98, 16);
		EEBC6016.TabIndex = 31;
		EEBC6016.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(189, 203);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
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
		btnAdd.Location = new System.Drawing.Point(82, 203);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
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
		bunifuCards1.Size = new System.Drawing.Size(356, 37);
		bunifuCards1.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(359, 246);
		base.Controls.Add(E83DC902);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDAddMail";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(E39E5595);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		E83DC902.ResumeLayout(false);
		E83DC902.PerformLayout();
		plAddMail.ResumeLayout(false);
		plAddMail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayOtp).EndInit();
		C40FA932.ResumeLayout(false);
		C40FA932.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
