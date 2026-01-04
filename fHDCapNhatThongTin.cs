using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDCapNhatThongTin : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class E7188B2B
	{
		internal static readonly E7188B2B _003C_003E9 = new E7188B2B();

		internal static Func<string, string> _003C_003E9__25_0;

		internal static Func<string, string> _003C_003E9__25_1;

		internal string method_0(string string_0)
		{
			return string_0.Split('|')[0];
		}

		internal string method_1(string string_0)
		{
			return string_0.Split('|')[0];
		}
	}

	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int BC052ABD;

	internal static bool bool_0;

	internal string string_3 = "";

	internal int int_0 = 0;

	internal List<string> list_0 = new List<string>();

	internal List<string> list_1 = new List<string>();

	internal List<string> list_2 = new List<string>();

	internal List<string> A9B61287 = new List<string>();

	internal List<string> list_3 = new List<string>();

	internal List<string> EE38683A = new List<string>();

	internal List<string> BA04D23D = new List<string>();

	internal List<string> list_4 = new List<string>();

	internal List<string> list_5 = new List<string>();

	internal List<string> E6835C13 = new List<string>
	{
		"1|Single", "2|In a relationship", "5|Engaged", "4|Married", "10|In a civil union", "11|In a domestic partnership", "3|In an open relationship", "6|It's complicated", "8|Separated", "9|Divorced",
		"7|Widowed"
	};

	internal List<string> list_6 = new List<string> { "1|Female", "2|Male" };

	internal IContainer F19EF928 = null;

	internal BunifuDragControl DFB981B7;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel EA0E1BBC;

	internal Button A80735A8;

	internal CheckBox ckbRelationship;

	internal CheckBox F78BF62E;

	internal CheckBox F8A0E6B3;

	internal CheckBox B132FE94;

	internal CheckBox B09CE23F;

	internal Button btnNhapCurrentCity;

	internal Button btnNhapCollege;

	internal Button DA8073B1;

	internal CheckBox ckbBio;

	internal ComboBox cbbRelationship;

	internal CheckBox F89C8289;

	internal Button btnNhapHometown;

	internal ComboBox cbbGender;

	internal CheckBox CDBE94AC;

	internal CheckBox ckbBirthday;

	internal Button CFA2F33C;

	internal Button BB38523E;

	internal Button btnDay;

	internal CheckBox ckbNickname;

	internal Button btnNickname;

	internal Panel D5B5BC1D;

	internal ComboBox cbbIfHaveWork;

	internal Label label3;

	internal Label EC1B939C;

	internal Panel FDB48704;

	internal ComboBox cbbIfHaveCollege;

	internal Label C388690A;

	internal Label label7;

	internal Panel F5BB3321;

	internal ComboBox cbbIfHaveHighSchool;

	internal Label label4;

	internal Label label5;

	internal Button btnNhapHighSchool;

	public fHDCapNhatThongTin(string string_4, int int_1 = 0, string string_5 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_4;
		string_2 = string_5;
		BC052ABD = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Cập nhật thông tin";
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
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_5);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDCapNhatThongTin_Load(object sender, EventArgs e)
	{
		E0AE4D8B();
		method_0();
		B2BE0A12(cbbIfHaveWork);
		B2BE0A12(cbbIfHaveHighSchool);
		B2BE0A12(cbbIfHaveCollege);
		try
		{
			ckbBio.Checked = gclass8_0.method_5("ckbBio");
			B09CE23F.Checked = gclass8_0.method_5("ckbWork");
			cbbIfHaveWork.SelectedIndex = gclass8_0.method_4("cbbIfHaveWork");
			B132FE94.Checked = gclass8_0.method_5("ckbHighSchool");
			cbbIfHaveHighSchool.SelectedIndex = gclass8_0.method_4("cbbIfHaveHighSchool");
			F8A0E6B3.Checked = gclass8_0.method_5("ckbCollege");
			cbbIfHaveCollege.SelectedIndex = gclass8_0.method_4("cbbIfHaveCollege");
			F78BF62E.Checked = gclass8_0.method_5("ckbCurrentCity");
			F89C8289.Checked = gclass8_0.method_5("ckbHometown");
			ckbRelationship.Checked = gclass8_0.method_5("ckbRelationship");
			CDBE94AC.Checked = gclass8_0.method_5("ckbGender");
			ckbBirthday.Checked = gclass8_0.method_5("ckbBirthday");
			ckbNickname.Checked = gclass8_0.method_5("ckbNickname");
			string_3 = gclass8_0.method_1("txtBio");
			int_0 = gclass8_0.method_4("typeSplitBio");
			list_0 = gclass8_0.method_3("lstWork");
			list_1 = gclass8_0.method_3("lstHighSchool");
			list_2 = gclass8_0.method_3("lstCollege");
			A9B61287 = gclass8_0.method_3("lstCurrentCity");
			list_3 = gclass8_0.method_3("lstHometown");
			cbbRelationship.SelectedValue = ((gclass8_0.method_1("cbbRelationship", "-1").Split('|').Length == 1) ? gclass8_0.method_1("cbbRelationship", "-1") : "-1");
			cbbGender.SelectedValue = ((gclass8_0.method_1("cbbGender", "-1").Split('|').Length == 1) ? gclass8_0.method_1("cbbGender", "-1") : "-1");
			EE38683A = gclass8_0.method_3("lstDay");
			BA04D23D = gclass8_0.method_3("lstMonth");
			list_4 = gclass8_0.method_3("lstYear");
			list_5 = gclass8_0.method_3("lstNickname");
			D8AE2E8B(null, null);
			B09CE23F_CheckedChanged(null, null);
			B132FE94_CheckedChanged(null, null);
			FEB19F24(null, null);
			F78BF62E_CheckedChanged(null, null);
			F89C8289_CheckedChanged(null, null);
			CBB4A28F(null, null);
			ECAAC19D(null, null);
			ckbBirthday_CheckedChanged(null, null);
			EFBC7781(null, null);
			GClass6.smethod_54(btnNhapCurrentCity, A9B61287.Count);
			GClass6.smethod_54(btnNhapHometown, list_3.Count);
			GClass6.smethod_54(btnNhapCollege, list_2.Count);
			GClass6.smethod_54(btnNhapHighSchool, list_1.Count);
			GClass6.smethod_54(DA8073B1, list_0.Count);
			GClass6.smethod_54(A80735A8, string_3.Split(new string[1] { (int_0 == 0) ? "\n" : "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).Length);
			GClass6.smethod_54(btnNickname, list_5.Count);
		}
		catch
		{
		}
	}

	private void B2BE0A12(ComboBox comboBox_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Tiê\u0301p tu\u0323c thêm thông tin");
		dictionary.Add("1", "Không thêm thông tin nư\u0303a");
		dictionary.Add("2", "Xo\u0301a thông tin cu\u0303");
		GClass6.smethod_22(comboBox_0, dictionary);
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < list_6.Count; i++)
		{
			dictionary.Add(list_6[i].Split('|')[0], list_6[i].Split('|')[1]);
		}
		dictionary.Add("-1", "Random");
		cbbGender.DataSource = new BindingSource(dictionary, null);
		cbbGender.DisplayMember = "Value";
		cbbGender.ValueMember = "Key";
	}

	private void E0AE4D8B()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < E6835C13.Count; i++)
		{
			dictionary.Add(E6835C13[i].Split('|')[0], E6835C13[i].Split('|')[1]);
		}
		dictionary.Add("-1", "Random");
		cbbRelationship.DataSource = new BindingSource(dictionary, null);
		cbbRelationship.DisplayMember = "Value";
		cbbRelationship.ValueMember = "Key";
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5(GClass18.EB2AF72C("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!"), 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("ckbBio", ckbBio.Checked);
		gClass.method_6("ckbWork", B09CE23F.Checked);
		gClass.method_6("cbbIfHaveWork", cbbIfHaveWork.SelectedIndex);
		gClass.method_6("ckbHighSchool", B132FE94.Checked);
		gClass.method_6("cbbIfHaveHighSchool", cbbIfHaveHighSchool.SelectedIndex);
		gClass.method_6("ckbCollege", F8A0E6B3.Checked);
		gClass.method_6("cbbIfHaveCollege", cbbIfHaveCollege.SelectedIndex);
		gClass.method_6("ckbCurrentCity", F78BF62E.Checked);
		gClass.method_6("ckbHometown", F89C8289.Checked);
		gClass.method_6("ckbRelationship", ckbRelationship.Checked);
		gClass.method_6("ckbGender", CDBE94AC.Checked);
		gClass.method_6("ckbBirthday", ckbBirthday.Checked);
		gClass.method_6("ckbNickname", ckbNickname.Checked);
		gClass.method_6("txtBio", string_3);
		gClass.method_6("typeSplitBio", int_0);
		gClass.method_7("lstWork", list_0);
		gClass.method_7("lstHighSchool", list_1);
		gClass.method_7("lstCollege", list_2);
		gClass.method_7("lstCurrentCity", A9B61287);
		gClass.method_7("lstHometown", list_3);
		string text2 = cbbRelationship.SelectedValue.ToString();
		text2 = ((text2 == "-1") ? string.Join("|", E6835C13.Select((string string_0) => string_0.Split('|')[0])) : text2);
		gClass.method_6("cbbRelationship", text2);
		string text3 = cbbGender.SelectedValue.ToString();
		text3 = ((text3 == "-1") ? string.Join("|", list_6.Select((string string_0) => string_0.Split('|')[0])) : text3);
		gClass.method_6("cbbGender", text3);
		gClass.method_7("lstDay", EE38683A);
		gClass.method_7("lstMonth", BA04D23D);
		gClass.method_7("lstYear", list_4);
		gClass.method_7("lstNickname", list_5);
		string d9A = gClass.method_10();
		if (BC052ABD == 0)
		{
			if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?")) == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5(GClass18.EB2AF72C("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
				}
			}
		}
		else if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?")) == DialogResult.Yes)
		{
			if (Class144.smethod_11(string_2, text, d9A))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
			}
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void BB3A5497(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void D8AE2E8B(object sender, EventArgs e)
	{
		A80735A8.Enabled = ckbBio.Checked;
	}

	private void B09CE23F_CheckedChanged(object sender, EventArgs e)
	{
		D5B5BC1D.Enabled = B09CE23F.Checked;
	}

	private void B132FE94_CheckedChanged(object sender, EventArgs e)
	{
		F5BB3321.Enabled = B132FE94.Checked;
	}

	private void FEB19F24(object sender, EventArgs e)
	{
		FDB48704.Enabled = F8A0E6B3.Checked;
	}

	private void F78BF62E_CheckedChanged(object sender, EventArgs e)
	{
		btnNhapCurrentCity.Enabled = F78BF62E.Checked;
	}

	private void CBB4A28F(object sender, EventArgs e)
	{
		cbbRelationship.Enabled = ckbRelationship.Checked;
	}

	private void A80735A8_Click(object sender, EventArgs e)
	{
		fNhapDuLieu3 fNhapDuLieu4 = new fNhapDuLieu3(string_3, int_0, GClass18.EB2AF72C("Nhâ\u0323p danh sa\u0301ch Bio"), GClass18.EB2AF72C("Danh sa\u0301ch Bio"));
		GClass6.smethod_29(fNhapDuLieu4);
		string_3 = fNhapDuLieu4.string_2;
		int_0 = fNhapDuLieu4.int_0;
		GClass6.smethod_54(A80735A8, string_3.Split(new string[1] { (int_0 == 0) ? "\n" : "\n|\n" }, StringSplitOptions.RemoveEmptyEntries).Length);
	}

	private void E42B838E(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_0, "Nhâ\u0323p danh sa\u0301ch Work", "Danh sa\u0301ch Work", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_0 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(DA8073B1, list_0.Count);
	}

	private void btnNhapHighSchool_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_1, "Nhâ\u0323p danh sa\u0301ch High School", "Danh sa\u0301ch High School", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_1 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(btnNhapHighSchool, list_1.Count);
	}

	private void btnNhapCollege_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_2, "Nhâ\u0323p danh sa\u0301ch College", "Danh sa\u0301ch College", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_2 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(btnNhapCollege, list_2.Count);
	}

	private void btnNhapCurrentCity_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(A9B61287, "Nhâ\u0323p danh sa\u0301ch Current City", "Danh sa\u0301ch Current City", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		A9B61287 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(btnNhapCurrentCity, A9B61287.Count);
	}

	private void F89C8289_CheckedChanged(object sender, EventArgs e)
	{
		btnNhapHometown.Enabled = F89C8289.Checked;
	}

	private void B53FACAC(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_3, "Nhâ\u0323p danh sa\u0301ch Hometown", "Danh sa\u0301ch Hometown", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_3 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(btnNhapHometown, list_3.Count);
	}

	private void btnDay_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(EE38683A, "Nhâ\u0323p danh sa\u0301ch ngày", "Danh sa\u0301ch ngày", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		EE38683A = fNhapDuLieu4.list_0;
	}

	private void BB38523E_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(BA04D23D, "Nhâ\u0323p danh sa\u0301ch tháng", "Danh sa\u0301ch tháng", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		BA04D23D = fNhapDuLieu4.list_0;
	}

	private void CFA2F33C_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_4, "Nhâ\u0323p danh sa\u0301ch năm", "Danh sa\u0301ch năm", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_4 = fNhapDuLieu4.list_0;
	}

	private void ECAAC19D(object sender, EventArgs e)
	{
		cbbGender.Enabled = CDBE94AC.Checked;
	}

	private void ckbBirthday_CheckedChanged(object sender, EventArgs e)
	{
		btnDay.Enabled = ckbBirthday.Checked;
		BB38523E.Enabled = ckbBirthday.Checked;
		CFA2F33C.Enabled = ckbBirthday.Checked;
	}

	private void btnNickname_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_5, "Nhâ\u0323p danh sa\u0301ch Nickname", "Danh sa\u0301ch Nickname", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		list_5 = fNhapDuLieu4.list_0;
		GClass6.smethod_54(btnNickname, list_5.Count);
	}

	private void EFBC7781(object sender, EventArgs e)
	{
		btnNickname.Enabled = ckbNickname.Checked;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && F19EF928 != null)
		{
			F19EF928.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		F19EF928 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDCapNhatThongTin));
		DFB981B7 = new Bunifu.Framework.UI.BunifuDragControl(F19EF928);
		EA0E1BBC = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F19EF928);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		FDB48704 = new System.Windows.Forms.Panel();
		cbbIfHaveCollege = new System.Windows.Forms.ComboBox();
		C388690A = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		btnNhapCollege = new System.Windows.Forms.Button();
		F5BB3321 = new System.Windows.Forms.Panel();
		cbbIfHaveHighSchool = new System.Windows.Forms.ComboBox();
		label4 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		btnNhapHighSchool = new System.Windows.Forms.Button();
		D5B5BC1D = new System.Windows.Forms.Panel();
		cbbIfHaveWork = new System.Windows.Forms.ComboBox();
		DA8073B1 = new System.Windows.Forms.Button();
		label3 = new System.Windows.Forms.Label();
		EC1B939C = new System.Windows.Forms.Label();
		CFA2F33C = new System.Windows.Forms.Button();
		BB38523E = new System.Windows.Forms.Button();
		btnDay = new System.Windows.Forms.Button();
		cbbGender = new System.Windows.Forms.ComboBox();
		ckbNickname = new System.Windows.Forms.CheckBox();
		ckbBirthday = new System.Windows.Forms.CheckBox();
		cbbRelationship = new System.Windows.Forms.ComboBox();
		CDBE94AC = new System.Windows.Forms.CheckBox();
		ckbRelationship = new System.Windows.Forms.CheckBox();
		F89C8289 = new System.Windows.Forms.CheckBox();
		F78BF62E = new System.Windows.Forms.CheckBox();
		F8A0E6B3 = new System.Windows.Forms.CheckBox();
		B132FE94 = new System.Windows.Forms.CheckBox();
		B09CE23F = new System.Windows.Forms.CheckBox();
		btnNhapHometown = new System.Windows.Forms.Button();
		btnNhapCurrentCity = new System.Windows.Forms.Button();
		ckbBio = new System.Windows.Forms.CheckBox();
		btnNickname = new System.Windows.Forms.Button();
		A80735A8 = new System.Windows.Forms.Button();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		FDB48704.SuspendLayout();
		F5BB3321.SuspendLayout();
		D5B5BC1D.SuspendLayout();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		DFB981B7.Fixed = true;
		DFB981B7.Horizontal = true;
		DFB981B7.TargetControl = EA0E1BBC;
		DFB981B7.Vertical = true;
		EA0E1BBC.BackColor = System.Drawing.Color.Transparent;
		EA0E1BBC.Cursor = System.Windows.Forms.Cursors.SizeAll;
		EA0E1BBC.Dock = System.Windows.Forms.DockStyle.Fill;
		EA0E1BBC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EA0E1BBC.ForeColor = System.Drawing.Color.Black;
		EA0E1BBC.Location = new System.Drawing.Point(0, 0);
		EA0E1BBC.Name = "bunifuCustomLabel1";
		EA0E1BBC.Size = new System.Drawing.Size(837, 31);
		EA0E1BBC.TabIndex = 12;
		EA0E1BBC.Text = "Cấu hình Cập nhật thông tin";
		EA0E1BBC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(EA0E1BBC);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(837, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(806, 1);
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
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(FDB48704);
		panel1.Controls.Add(F5BB3321);
		panel1.Controls.Add(D5B5BC1D);
		panel1.Controls.Add(CFA2F33C);
		panel1.Controls.Add(BB38523E);
		panel1.Controls.Add(btnDay);
		panel1.Controls.Add(cbbGender);
		panel1.Controls.Add(ckbNickname);
		panel1.Controls.Add(ckbBirthday);
		panel1.Controls.Add(cbbRelationship);
		panel1.Controls.Add(CDBE94AC);
		panel1.Controls.Add(ckbRelationship);
		panel1.Controls.Add(F89C8289);
		panel1.Controls.Add(F78BF62E);
		panel1.Controls.Add(F8A0E6B3);
		panel1.Controls.Add(B132FE94);
		panel1.Controls.Add(B09CE23F);
		panel1.Controls.Add(btnNhapHometown);
		panel1.Controls.Add(btnNhapCurrentCity);
		panel1.Controls.Add(ckbBio);
		panel1.Controls.Add(btnNickname);
		panel1.Controls.Add(A80735A8);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(840, 425);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(BB3A5497);
		FDB48704.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FDB48704.Controls.Add(cbbIfHaveCollege);
		FDB48704.Controls.Add(C388690A);
		FDB48704.Controls.Add(label7);
		FDB48704.Controls.Add(btnNhapCollege);
		FDB48704.Location = new System.Drawing.Point(29, 299);
		FDB48704.Name = "plCollege";
		FDB48704.Size = new System.Drawing.Size(322, 66);
		FDB48704.TabIndex = 129;
		cbbIfHaveCollege.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbIfHaveCollege.FormattingEnabled = true;
		cbbIfHaveCollege.Location = new System.Drawing.Point(130, 36);
		cbbIfHaveCollege.Name = "cbbIfHaveCollege";
		cbbIfHaveCollege.Size = new System.Drawing.Size(185, 24);
		cbbIfHaveCollege.TabIndex = 125;
		C388690A.AutoSize = true;
		C388690A.Location = new System.Drawing.Point(3, 39);
		C388690A.Name = "label6";
		C388690A.Size = new System.Drawing.Size(123, 16);
		C388690A.TabIndex = 31;
		C388690A.Text = "Nê\u0301u đa\u0303 co\u0301 thông tin:";
		label7.AutoSize = true;
		label7.Location = new System.Drawing.Point(3, 9);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(84, 16);
		label7.TabIndex = 31;
		label7.Text = "Nhâ\u0323p dư\u0303 liê\u0323u:";
		btnNhapCollege.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapCollege.Location = new System.Drawing.Point(129, 4);
		btnNhapCollege.Name = "btnNhapCollege";
		btnNhapCollege.Size = new System.Drawing.Size(187, 27);
		btnNhapCollege.TabIndex = 124;
		btnNhapCollege.Text = "Nhập (0)";
		btnNhapCollege.UseVisualStyleBackColor = true;
		btnNhapCollege.Click += new System.EventHandler(btnNhapCollege_Click);
		F5BB3321.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F5BB3321.Controls.Add(cbbIfHaveHighSchool);
		F5BB3321.Controls.Add(label4);
		F5BB3321.Controls.Add(label5);
		F5BB3321.Controls.Add(btnNhapHighSchool);
		F5BB3321.Location = new System.Drawing.Point(29, 205);
		F5BB3321.Name = "plHighSchool";
		F5BB3321.Size = new System.Drawing.Size(322, 66);
		F5BB3321.TabIndex = 129;
		cbbIfHaveHighSchool.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbIfHaveHighSchool.FormattingEnabled = true;
		cbbIfHaveHighSchool.Location = new System.Drawing.Point(130, 36);
		cbbIfHaveHighSchool.Name = "cbbIfHaveHighSchool";
		cbbIfHaveHighSchool.Size = new System.Drawing.Size(185, 24);
		cbbIfHaveHighSchool.TabIndex = 125;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 39);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(123, 16);
		label4.TabIndex = 31;
		label4.Text = "Nê\u0301u đa\u0303 co\u0301 thông tin:";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(3, 9);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(84, 16);
		label5.TabIndex = 31;
		label5.Text = "Nhâ\u0323p dư\u0303 liê\u0323u:";
		btnNhapHighSchool.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapHighSchool.Location = new System.Drawing.Point(129, 4);
		btnNhapHighSchool.Name = "btnNhapHighSchool";
		btnNhapHighSchool.Size = new System.Drawing.Size(187, 27);
		btnNhapHighSchool.TabIndex = 124;
		btnNhapHighSchool.Text = "Nhập (0)";
		btnNhapHighSchool.UseVisualStyleBackColor = true;
		btnNhapHighSchool.Click += new System.EventHandler(btnNhapHighSchool_Click);
		D5B5BC1D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D5B5BC1D.Controls.Add(cbbIfHaveWork);
		D5B5BC1D.Controls.Add(DA8073B1);
		D5B5BC1D.Controls.Add(label3);
		D5B5BC1D.Controls.Add(EC1B939C);
		D5B5BC1D.Location = new System.Drawing.Point(29, 110);
		D5B5BC1D.Name = "plWork";
		D5B5BC1D.Size = new System.Drawing.Size(322, 67);
		D5B5BC1D.TabIndex = 129;
		cbbIfHaveWork.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbIfHaveWork.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbIfHaveWork.FormattingEnabled = true;
		cbbIfHaveWork.Location = new System.Drawing.Point(130, 36);
		cbbIfHaveWork.Name = "cbbIfHaveWork";
		cbbIfHaveWork.Size = new System.Drawing.Size(185, 24);
		cbbIfHaveWork.TabIndex = 125;
		DA8073B1.Cursor = System.Windows.Forms.Cursors.Hand;
		DA8073B1.Location = new System.Drawing.Point(129, 4);
		DA8073B1.Name = "btnNhapWork";
		DA8073B1.Size = new System.Drawing.Size(187, 27);
		DA8073B1.TabIndex = 124;
		DA8073B1.Text = "Nhập (0)";
		DA8073B1.UseVisualStyleBackColor = true;
		DA8073B1.Click += new System.EventHandler(E42B838E);
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(3, 39);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(123, 16);
		label3.TabIndex = 31;
		label3.Text = "Nê\u0301u đa\u0303 co\u0301 thông tin:";
		EC1B939C.AutoSize = true;
		EC1B939C.Location = new System.Drawing.Point(3, 9);
		EC1B939C.Name = "label2";
		EC1B939C.Size = new System.Drawing.Size(84, 16);
		EC1B939C.TabIndex = 31;
		EC1B939C.Text = "Nhâ\u0323p dư\u0303 liê\u0323u:";
		CFA2F33C.Cursor = System.Windows.Forms.Cursors.Hand;
		CFA2F33C.Location = new System.Drawing.Point(744, 244);
		CFA2F33C.Name = "btnYear";
		CFA2F33C.Size = new System.Drawing.Size(61, 25);
		CFA2F33C.TabIndex = 128;
		CFA2F33C.Text = "Năm";
		CFA2F33C.UseVisualStyleBackColor = true;
		CFA2F33C.Click += new System.EventHandler(CFA2F33C_Click);
		BB38523E.Cursor = System.Windows.Forms.Cursors.Hand;
		BB38523E.Location = new System.Drawing.Point(676, 244);
		BB38523E.Name = "btnMonth";
		BB38523E.Size = new System.Drawing.Size(61, 25);
		BB38523E.TabIndex = 128;
		BB38523E.Text = "Tháng";
		BB38523E.UseVisualStyleBackColor = true;
		BB38523E.Click += new System.EventHandler(BB38523E_Click);
		btnDay.Cursor = System.Windows.Forms.Cursors.Hand;
		btnDay.Location = new System.Drawing.Point(609, 244);
		btnDay.Name = "btnDay";
		btnDay.Size = new System.Drawing.Size(61, 25);
		btnDay.TabIndex = 128;
		btnDay.Text = "Ngày";
		btnDay.UseVisualStyleBackColor = true;
		btnDay.Click += new System.EventHandler(btnDay_Click);
		cbbGender.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbGender.FormattingEnabled = true;
		cbbGender.Location = new System.Drawing.Point(609, 215);
		cbbGender.Name = "cbbGender";
		cbbGender.Size = new System.Drawing.Size(195, 24);
		cbbGender.TabIndex = 126;
		ckbNickname.AutoSize = true;
		ckbNickname.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbNickname.Location = new System.Drawing.Point(388, 279);
		ckbNickname.Name = "ckbNickname";
		ckbNickname.Size = new System.Drawing.Size(81, 20);
		ckbNickname.TabIndex = 125;
		ckbNickname.Text = "Nickname";
		ckbNickname.UseVisualStyleBackColor = true;
		ckbNickname.CheckedChanged += new System.EventHandler(EFBC7781);
		ckbBirthday.AutoSize = true;
		ckbBirthday.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBirthday.Location = new System.Drawing.Point(388, 247);
		ckbBirthday.Name = "ckbBirthday";
		ckbBirthday.Size = new System.Drawing.Size(141, 20);
		ckbBirthday.TabIndex = 125;
		ckbBirthday.Text = "Ngày sinh (Birthday)";
		ckbBirthday.UseVisualStyleBackColor = true;
		ckbBirthday.CheckedChanged += new System.EventHandler(ckbBirthday_CheckedChanged);
		cbbRelationship.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbRelationship.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbRelationship.FormattingEnabled = true;
		cbbRelationship.Location = new System.Drawing.Point(609, 185);
		cbbRelationship.Name = "cbbRelationship";
		cbbRelationship.Size = new System.Drawing.Size(195, 24);
		cbbRelationship.TabIndex = 126;
		CDBE94AC.AutoSize = true;
		CDBE94AC.Cursor = System.Windows.Forms.Cursors.Hand;
		CDBE94AC.Location = new System.Drawing.Point(388, 217);
		CDBE94AC.Name = "ckbGender";
		CDBE94AC.Size = new System.Drawing.Size(127, 20);
		CDBE94AC.TabIndex = 125;
		CDBE94AC.Text = "Giới tính (Gender)";
		CDBE94AC.UseVisualStyleBackColor = true;
		CDBE94AC.CheckedChanged += new System.EventHandler(ECAAC19D);
		ckbRelationship.AutoSize = true;
		ckbRelationship.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbRelationship.Location = new System.Drawing.Point(388, 187);
		ckbRelationship.Name = "ckbRelationship";
		ckbRelationship.Size = new System.Drawing.Size(218, 20);
		ckbRelationship.TabIndex = 125;
		ckbRelationship.Text = "Tình trạng quan hệ (Relationship)";
		ckbRelationship.UseVisualStyleBackColor = true;
		ckbRelationship.CheckedChanged += new System.EventHandler(CBB4A28F);
		F89C8289.AutoSize = true;
		F89C8289.Cursor = System.Windows.Forms.Cursors.Hand;
		F89C8289.Location = new System.Drawing.Point(388, 154);
		F89C8289.Name = "ckbHometown";
		F89C8289.Size = new System.Drawing.Size(156, 20);
		F89C8289.TabIndex = 125;
		F89C8289.Text = "Quê quán (Hometown)";
		F89C8289.UseVisualStyleBackColor = true;
		F89C8289.CheckedChanged += new System.EventHandler(F89C8289_CheckedChanged);
		F78BF62E.AutoSize = true;
		F78BF62E.Cursor = System.Windows.Forms.Cursors.Hand;
		F78BF62E.Location = new System.Drawing.Point(388, 121);
		F78BF62E.Name = "ckbCurrentCity";
		F78BF62E.Size = new System.Drawing.Size(215, 20);
		F78BF62E.TabIndex = 125;
		F78BF62E.Text = "Thành phố hiện tại (Current City)";
		F78BF62E.UseVisualStyleBackColor = true;
		F78BF62E.CheckedChanged += new System.EventHandler(F78BF62E_CheckedChanged);
		F8A0E6B3.AutoSize = true;
		F8A0E6B3.Cursor = System.Windows.Forms.Cursors.Hand;
		F8A0E6B3.Location = new System.Drawing.Point(29, 277);
		F8A0E6B3.Name = "ckbCollege";
		F8A0E6B3.Size = new System.Drawing.Size(169, 20);
		F8A0E6B3.TabIndex = 125;
		F8A0E6B3.Text = "Trường đại học (College)";
		F8A0E6B3.UseVisualStyleBackColor = true;
		F8A0E6B3.CheckedChanged += new System.EventHandler(FEB19F24);
		B132FE94.AutoSize = true;
		B132FE94.Cursor = System.Windows.Forms.Cursors.Hand;
		B132FE94.Location = new System.Drawing.Point(29, 183);
		B132FE94.Name = "ckbHighSchool";
		B132FE94.Size = new System.Drawing.Size(207, 20);
		B132FE94.TabIndex = 125;
		B132FE94.Text = "Trường trung học (High School)";
		B132FE94.UseVisualStyleBackColor = true;
		B132FE94.CheckedChanged += new System.EventHandler(B132FE94_CheckedChanged);
		B09CE23F.AutoSize = true;
		B09CE23F.Cursor = System.Windows.Forms.Cursors.Hand;
		B09CE23F.Location = new System.Drawing.Point(29, 88);
		B09CE23F.Name = "ckbWork";
		B09CE23F.Size = new System.Drawing.Size(125, 20);
		B09CE23F.TabIndex = 125;
		B09CE23F.Text = "Công việc (Work)";
		B09CE23F.UseVisualStyleBackColor = true;
		B09CE23F.CheckedChanged += new System.EventHandler(B09CE23F_CheckedChanged);
		btnNhapHometown.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapHometown.Location = new System.Drawing.Point(609, 150);
		btnNhapHometown.Name = "btnNhapHometown";
		btnNhapHometown.Size = new System.Drawing.Size(195, 27);
		btnNhapHometown.TabIndex = 124;
		btnNhapHometown.Text = "Nhập (0)";
		btnNhapHometown.UseVisualStyleBackColor = true;
		btnNhapHometown.Click += new System.EventHandler(B53FACAC);
		btnNhapCurrentCity.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapCurrentCity.Location = new System.Drawing.Point(609, 117);
		btnNhapCurrentCity.Name = "btnNhapCurrentCity";
		btnNhapCurrentCity.Size = new System.Drawing.Size(195, 27);
		btnNhapCurrentCity.TabIndex = 124;
		btnNhapCurrentCity.Text = "Nhập (0)";
		btnNhapCurrentCity.UseVisualStyleBackColor = true;
		btnNhapCurrentCity.Click += new System.EventHandler(btnNhapCurrentCity_Click);
		ckbBio.AutoSize = true;
		ckbBio.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBio.Location = new System.Drawing.Point(388, 88);
		ckbBio.Name = "ckbBio";
		ckbBio.Size = new System.Drawing.Size(191, 20);
		ckbBio.TabIndex = 125;
		ckbBio.Text = "Tiểu sử mô tả bản thân (Bio)";
		ckbBio.UseVisualStyleBackColor = true;
		ckbBio.CheckedChanged += new System.EventHandler(D8AE2E8B);
		btnNickname.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNickname.Location = new System.Drawing.Point(609, 275);
		btnNickname.Name = "btnNickname";
		btnNickname.Size = new System.Drawing.Size(195, 27);
		btnNickname.TabIndex = 124;
		btnNickname.Text = "Nhập (0)";
		btnNickname.UseVisualStyleBackColor = true;
		btnNickname.Click += new System.EventHandler(btnNickname_Click);
		A80735A8.Cursor = System.Windows.Forms.Cursors.Hand;
		A80735A8.Location = new System.Drawing.Point(609, 84);
		A80735A8.Name = "btnNhapBio";
		A80735A8.Size = new System.Drawing.Size(101, 27);
		A80735A8.TabIndex = 124;
		A80735A8.Text = "Nhập (0)";
		A80735A8.UseVisualStyleBackColor = true;
		A80735A8.Click += new System.EventHandler(A80735A8_Click);
		txtTenHanhDong.Location = new System.Drawing.Point(125, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(226, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(26, 52);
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
		btnCancel.Location = new System.Drawing.Point(427, 380);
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
		btnAdd.Location = new System.Drawing.Point(320, 380);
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
		bunifuCards1.Size = new System.Drawing.Size(837, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(840, 425);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDCapNhatThongTin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDCapNhatThongTin_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		FDB48704.ResumeLayout(false);
		FDB48704.PerformLayout();
		F5BB3321.ResumeLayout(false);
		F5BB3321.PerformLayout();
		D5B5BC1D.ResumeLayout(false);
		D5B5BC1D.PerformLayout();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
