using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhChung : Form
{
	internal string string_0 = "";

	internal string A70BC2A1 = "";

	internal GClass8 EE2DC92C = new GClass8();

	internal List<CheckBox> list_0 = null;

	internal string string_1 = "";

	internal IContainer A50D6437 = null;

	internal BunifuCards bunifuCards1;

	internal Label F50A3131;

	internal NumericUpDown nudInteractThread;

	internal Label F41B65A4;

	internal Label EA2BC0BF;

	internal NumericUpDown nudHideThread;

	internal Label label6;

	internal Label label9;

	internal TextBox txbPathProfile;

	internal Panel EF295226;

	internal GroupBox grCauHinhChung;

	internal CheckBox EE3511A8;

	internal ComboBox cbbHostpot;

	internal Panel plNordVPN;

	internal Label label14;

	internal TextBox CF8CD485;

	internal Button A433790C;

	internal RadioButton rbSSH;

	internal RadioButton rbExpressVPN;

	internal RadioButton EDBFA922;

	internal RadioButton rbHotspot;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip toolTip_0;

	internal Button btnCancel;

	internal Button btnSave;

	internal BunifuCards BB893DAC;

	internal Panel pnlHeader;

	internal PictureBox EAB42E91;

	internal BunifuCustomLabel C21A6B80;

	internal Button C73F4A3B;

	internal ComboBox cbbRowChrome;

	internal ComboBox CF950830;

	internal Label label10;

	internal Label CF279DB8;

	internal Panel panel2;

	internal Label label12;

	internal TextBox textBox1;

	internal RadioButton C38EA803;

	internal RadioButton radioButton4;

	internal RadioButton radioButton3;

	internal RadioButton B48F5CAF;

	internal GroupBox grCauHinhChrome;

	internal TextBox txtLinkToOtherBrowser;

	internal Label E009ADAA;

	internal NumericUpDown nudDelayOpenChromeTo;

	internal Label label20;

	internal GroupBox grCauHinhKhac;

	internal Label label23;

	internal NumericUpDown nudDelayOpenChromeFrom;

	internal Label A404160C;

	internal NumericUpDown nudDelayCloseChromeFrom;

	internal NumericUpDown E99F4C8A;

	internal ComboBox cbbSizeChrome;

	internal Label E693499B;

	internal Button F2B6AEAC;

	internal Panel EA28EBA0;

	internal Label D83C8828;

	internal NumericUpDown nudHeighChrome;

	internal NumericUpDown nudWidthChrome;

	internal CheckBox ckbAddChromeIntoForm;

	internal Label label35;

	internal Panel AE1101A6;

	internal Panel plSapXepCuaSoChrome;

	internal Panel plUsePortable;

	internal Label lblFileZip;

	internal CheckBox C3B580B2;

	internal TextBox txtPathToPortableZip;

	internal Panel plVitech;

	internal RichTextBox D234DA88;

	internal RadioButton radioButton9;

	internal RadioButton radioButton10;

	internal Label BB0E1F3C;

	internal Label BC03D30B;

	internal Label label42;

	internal NumericUpDown nudLuongPerIPVitech;

	internal Label C6242327;

	internal TextBox txtApiVitech;

	internal RadioButton rbVitech;

	internal CheckBox E3B4A81A;

	internal GroupBox groupBox3;

	internal TabControl EA0BE88D;

	internal TabPage tabDcom;

	internal Panel F696879D;

	internal Button button4;

	internal TextBox E98C4705;

	internal TextBox C401249D;

	internal RadioButton rbDcomHilink;

	internal Label D0949B83;

	internal RadioButton rbDcomThuong;

	internal TabPage tabXProxy;

	internal Panel plXproxy;

	internal TabPage tabObcProxy;

	internal Panel A71BC601;

	internal Label label54;

	internal RadioButton A4A64337;

	internal RadioButton rbObcHttpProxy;

	internal Label DC0294BC;

	internal RichTextBox F2867B27;

	internal Label F1316730;

	internal Label F70E3633;

	internal NumericUpDown nudLuongPerIPObcProxy;

	internal Label label71;

	internal TextBox txtLinkWebObcProxy;

	internal TabPage EE0475AD;

	internal Panel panel16;

	internal TabPage tabMinProxy;

	internal Panel E48B9E2A;

	internal RadioButton C1311199;

	internal RadioButton rbProxyDong;

	internal Button button10;

	internal RichTextBox txtApiKeyMinProxy;

	internal Label label49;

	internal Label label50;

	internal NumericUpDown nudLuongPerIPMinProxy;

	internal Label label37;

	internal NumericUpDown nudDelayCheckIP;

	internal Panel DD195421;

	internal Button button5;

	internal Label label26;

	internal NumericUpDown D787C08C;

	internal Label DA137937;

	internal CheckBox ckbKhongCheckIP;

	internal Label BE9A433F;

	internal CheckBox ckbWaitDoneAllXproxy;

	internal RichTextBox F793BE84;

	internal RadioButton rbSock5Proxy;

	internal RadioButton rbHttpProxy;

	internal Label label16;

	internal Label label17;

	internal Label label18;

	internal NumericUpDown EE3BEE86;

	internal Label label13;

	internal TextBox txtServiceURLXProxy;

	internal Panel panel3;

	internal Panel plDelayCloseChrome;

	internal Label label2;

	internal CheckBox AC1A4A1C;

	internal ComboBox B51EB8B2;

	internal Button DA27329B;

	internal Button F13D191A;

	internal ComboBox F59F03B2;

	internal Button metroButton2;

	internal Button metroButton1;

	internal ComboBox cbbChangeIP;

	internal ComboBox A73B308C;

	internal ComboBox cbbTypeRunObcProxy;

	internal ComboBox cbbTypeProxyMin;

	internal Label label21;

	internal Label label15;

	internal Panel plTypeProxy;

	internal Panel C5BC2026;

	internal CheckBox ckbUseExtensionProxy;

	internal Panel B380BEAA;

	internal Label label22;

	internal TextBox txtPathMaxCare;

	internal CheckBox ckbDongBoMaxCare;

	internal TabPage B23D69A3;

	internal ComboBox AC1ABBA4;

	internal RichTextBox txtProxy;

	internal Label CF377BA6;

	internal Label DE929AB9;

	internal Panel plTuyChonProxy;

	internal Button button6;

	internal Button button9;

	internal TextBox txtTokenDonglaomail;

	internal Label C3B29117;

	internal CheckBox ckbHideBrowser;

	internal LinkLabel lblSelectBackupDB;

	internal CheckBox D4B78B1F;

	internal CheckBox ckbGologin;

	internal Panel plGologin;

	internal Label label51;

	internal TextBox txtOrbitaPath;

	internal LinkLabel linkLabel1;

	internal GroupBox grEmailConfigs;

	internal Label CABF1113;

	internal Panel E1BD762C;

	internal CheckBox ckbGetOtpHotmailChrome;

	internal Label label60;

	internal Panel F7382618;

	internal Label C8AFEC95;

	internal Label label52;

	internal TextBox BE3498B1;

	internal CheckBox C786EA89;

	internal Label F2A162A3;

	internal Panel panel7;

	internal Label label57;

	internal TextBox txtTokenUnlimitMail;

	internal TabPage F63A6638;

	internal RichTextBox txtApiKeyProxy;

	internal Label E492DA9B;

	internal Label label65;

	internal NumericUpDown nudLuongPerIP;

	internal Panel plGpmLogin;

	internal Button F628CD24;

	internal TextBox txtGpmApiUrl;

	internal Label F682472E;

	internal CheckBox ckbGpmLogin;

	internal ComboBox CDB75EB0;

	internal Label label68;

	internal NumericUpDown F292F988;

	internal Label lblChromeScale;

	internal Panel ACA2E389;

	internal Button button11;

	internal TextBox txtGemApiUrl;

	internal Label label62;

	internal CheckBox DE0F0283;

	internal Label label38;

	internal ComboBox DA2E5181;

	internal Label label45;

	internal GroupBox F833F53D;

	internal TextBox A21C0F12;

	internal Button button1;

	internal Label label1;

	public fCauHinhChung()
	{
		InitializeComponent();
		grEmailConfigs.Height = (E638E032.bool_0 ? 134 : 166);
		GClass18.smethod_3(this);
	}

	public fCauHinhChung(ref GClass8 F3BC5D1F)
	{
		InitializeComponent();
		grEmailConfigs.Height = (E638E032.bool_0 ? 134 : 166);
		GClass18.smethod_3(this);
		EE2DC92C = F3BC5D1F;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhChung_Load(object sender, EventArgs e)
	{
		list_0 = new List<CheckBox> { ckbGologin, ckbGpmLogin, DE0F0283 };
		method_0();
		method_2();
		C02B7B01();
		method_3();
		FAB35D11();
		method_1();
		D701628A();
		nudInteractThread.Value = GClass21.smethod_0("configGeneral").method_4("nudInteractThread", 3);
		nudHideThread.Value = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 5);
		txbPathProfile.Text = GClass21.smethod_3();
		if (!Directory.Exists(txbPathProfile.Text) || txbPathProfile.Text.Trim() == "profiles")
		{
			txbPathProfile.Text = GClass23.smethod_0() + "\\profiles";
		}
		GClass21.smethod_0("configGeneral").method_6("txbPathProfile", txbPathProfile.Text);
		EE3511A8.Checked = GClass21.smethod_0("configGeneral").method_5("ckbShowImageInteract");
		ckbUseExtensionProxy.Checked = GClass21.smethod_0("configGeneral").method_5("ckbUseExtensionProxy");
		ckbDongBoMaxCare.Checked = GClass21.smethod_0("configGeneral").method_5("ckbDongBoMaxCare");
		txtPathMaxCare.Text = GClass21.smethod_0("configGeneral").method_1("txtPathMaxCare");
		string_0 = (ckbDongBoMaxCare.Checked ? txtPathMaxCare.Text : "");
		ckbHideBrowser.Checked = GClass21.smethod_0("configGeneral").method_5("ckbHideBrowser");
		ckbAddChromeIntoForm.Checked = GClass21.smethod_0("configGeneral").method_5("ckbAddChromeIntoForm");
		nudWidthChrome.Value = GClass21.smethod_0("configGeneral").method_4("nudWidthChrome", 320);
		nudHeighChrome.Value = GClass21.smethod_0("configGeneral").method_4("nudHeighChrome", 480);
		nudDelayOpenChromeFrom.Value = GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeFrom", 1);
		nudDelayOpenChromeTo.Value = GClass21.smethod_0("configGeneral").method_4("nudDelayOpenChromeTo", 1);
		nudDelayCloseChromeFrom.Value = GClass21.smethod_0("configGeneral").method_4("nudDelayCloseChromeFrom");
		E99F4C8A.Value = GClass21.smethod_0("configGeneral").method_4("nudDelayCloseChromeTo");
		AC1A4A1C.Checked = GClass21.smethod_0("configGeneral").method_5("ckbDelayCloseChrome");
		CF950830.Text = ((GClass21.smethod_0("configGeneral").method_1("cbbColumnChrome") == "") ? "3" : GClass21.smethod_0("configGeneral").method_1("cbbColumnChrome"));
		cbbRowChrome.Text = ((GClass21.smethod_0("configGeneral").method_1("cbbRowChrome") == "") ? "2" : GClass21.smethod_0("configGeneral").method_1("cbbRowChrome"));
		txtLinkToOtherBrowser.Text = GClass21.smethod_0("configGeneral").method_1("txtLinkToOtherBrowser");
		C3B580B2.Checked = GClass21.smethod_0("configGeneral").method_5("ckbUsePortable");
		txtPathToPortableZip.Text = GClass21.smethod_0("configGeneral").method_1("txtPathToPortableZip");
		cbbSizeChrome.SelectedValue = GClass21.smethod_0("configGeneral").method_1("sizeChrome", "default").ToString();
		if (cbbSizeChrome.SelectedValue == null)
		{
			cbbSizeChrome.SelectedValue = "default";
		}
		F292F988.Value = GClass21.smethod_0("configGeneral").method_4("nudChromeScale", 100);
		B51EB8B2.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("tocDoGoVanBan");
		ckbGologin.Checked = GClass21.smethod_0("configGeneral").method_5("ckbGologin");
		txtOrbitaPath.Text = GClass21.smethod_0("configGeneral").method_1("txtOrbitaPath");
		ckbGpmLogin.Checked = GClass21.smethod_0("configGeneral").method_5("ckbGpmLogin");
		txtGpmApiUrl.Text = GClass21.smethod_0("configGeneral").method_1("txtGpmApiUrl");
		CDB75EB0.Text = GClass21.smethod_0("configGeneral").method_1("cbbBrowserVersion", "129.0.6533.73");
		DE0F0283.Checked = GClass21.smethod_0("configGeneral").method_5("ckbGemLogin");
		txtGemApiUrl.Text = GClass21.smethod_0("configGeneral").method_1("txtGemApiUrl");
		ckbKhongCheckIP.Checked = GClass21.smethod_0("configGeneral").method_5("ckbKhongCheckIP");
		D787C08C.Value = GClass21.smethod_0("configGeneral").method_4("ip_nudChangeIpCount", 1);
		nudDelayCheckIP.Value = GClass21.smethod_0("configGeneral").method_4("nudDelayCheckIP");
		cbbChangeIP.SelectedValue = GClass21.smethod_0("configGeneral").method_1("ip_iTypeChangeIp");
		if (GClass21.smethod_0("configGeneral").method_4("typeDcom") == 0)
		{
			rbDcomThuong.Checked = true;
		}
		else
		{
			rbDcomHilink.Checked = true;
		}
		C401249D.Text = GClass21.smethod_0("configGeneral").method_1("ip_txtProfileNameDcom");
		E98C4705.Text = GClass21.smethod_0("configGeneral").method_1("txtUrlHilink", "http://192.168.1.1/html/home.html");
		CF8CD485.Text = GClass21.smethod_0("configGeneral").method_1("ip_txtNordVPN");
		cbbHostpot.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("ip_cbbHostpot");
		txtServiceURLXProxy.Text = GClass21.smethod_0("configGeneral").method_1("txtServiceURLXProxy");
		if (GClass21.smethod_0("configGeneral").method_4("typeProxy") == 0)
		{
			rbHttpProxy.Checked = true;
		}
		else
		{
			rbSock5Proxy.Checked = true;
		}
		F793BE84.Text = GClass21.smethod_0("configGeneral").method_1("txtListProxy");
		EE3BEE86.Value = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPXProxy");
		ckbWaitDoneAllXproxy.Checked = GClass21.smethod_0("configGeneral").method_5("ckbWaitDoneAllXproxy");
		A73B308C.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("typeRunXproxy");
		AC1ABBA4.SelectedValue = GClass21.smethod_0("configGeneral").method_1("cbbProxy", "0");
		txtProxy.Text = GClass21.smethod_0("configGeneral").method_1("txtProxy");
		DA2E5181.SelectedValue = GClass21.smethod_0("configGeneral").method_1("cbbProxyType", "0");
		if (GClass21.smethod_0("configGeneral").method_4("typeMin") == 0)
		{
			rbProxyDong.Checked = true;
		}
		else
		{
			C1311199.Checked = true;
		}
		cbbTypeProxyMin.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("typeProxyMin");
		txtApiKeyMinProxy.Text = GClass21.smethod_0("configGeneral").method_1("txtApiKeyMinProxy");
		nudLuongPerIPMinProxy.Value = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPMinProxy");
		txtLinkWebObcProxy.Text = GClass21.smethod_0("configGeneral").method_1("txtLinkWebObcProxy");
		F2867B27.Text = GClass21.smethod_0("configGeneral").method_1("txtListObcProxy");
		nudLuongPerIPObcProxy.Value = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPObcProxy", 1);
		cbbTypeRunObcProxy.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("typeRunObcProxy");
		A121A59D();
		ckbGetOtpHotmailChrome.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGetOtpHotmailChrome");
		D4B78B1F.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbBackupDB", E09B8081: true);
		string_1 = GClass21.smethod_0("configInteractGeneral").method_1("txtBackupDBPath");
		GClass6.smethod_28(string_1);
		if (!Directory.Exists(string_1))
		{
			string_1 = Environment.GetEnvironmentVariable("LocalAppData") + "\\database";
			GClass6.smethod_28(string_1);
		}
		F59F03B2.SelectedIndex = GClass21.smethod_0("configGeneral").method_4("typePhanBietMau");
		E3B4A81A.Checked = GClass21.smethod_0("configGeneral").method_5("ckbLuuTrangThai");
		txtTokenUnlimitMail.Text = GClass21.smethod_0("configGeneral").method_1("txtTokenUnlimitMail");
		txtTokenDonglaomail.Text = GClass21.smethod_0("configGeneral").method_1("txtTokenDonglaomail");
		C786EA89.Checked = GClass21.smethod_0("configGeneral").method_5("ckbMysqlServer");
		BE3498B1.Text = GClass21.smethod_0("configGeneral").method_1("txtMysqlServer");
		A70BC2A1 = (C786EA89.Checked ? BE3498B1.Text : "");
		A21C0F12.Text = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4");
		method_4();
	}

	private void A121A59D()
	{
		int num = 0;
		try
		{
			num = Convert.ToInt32(cbbChangeIP.SelectedValue);
		}
		catch (Exception)
		{
		}
		if (num == 0 || num == 1 || num == 2 || num == 8 || num == 9 || num == 13 || num == 14)
		{
			return;
		}
		List<string> values = GClass21.smethod_0("configGeneral").method_3("txtApiKey_" + num);
		int num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIP_" + num, -1);
		if (num2 == -1)
		{
			switch (num)
			{
			case 7:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPTinsoft", 1);
				break;
			case 10:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyTMProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPTMProxy", 1);
				break;
			case 11:
				values = GClass21.smethod_0("configGeneral").method_3("txtListProxyv6");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPProxyv6", 1);
				break;
			case 12:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiShopLike");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPShopLike", 1);
				break;
			default:
				num2 = 1;
				break;
			case 15:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyProxyFb");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPProxyFb", 1);
				break;
			case 16:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyWWProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPWWProxy", 1);
				break;
			case 17:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyKiotProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPKiotProxy", 1);
				break;
			case 18:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyFProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPFProxy", 1);
				break;
			case 19:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyNetProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPNetProxy", 1);
				break;
			case 20:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyRaiProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPRaiProxy", 1);
				break;
			case 21:
				values = GClass21.smethod_0("configGeneral").method_3("txtApiKeyNortonProxy");
				num2 = GClass21.smethod_0("configGeneral").method_4("nudLuongPerIPNortonProxy", 1);
				break;
			}
		}
		txtApiKeyProxy.Text = string.Join("\n", values);
		nudLuongPerIP.Value = num2;
	}

	private void method_0()
	{
		List<string> list = new List<string> { "Chậm", "Bình thường", "Nhanh" };
		GClass6.D1088987(B51EB8B2, list);
	}

	private void method_1()
	{
		List<string> list = new List<string> { "Đổi màu nền dòng", "Đổi màu chữ" };
		GClass6.D1088987(F59F03B2, list);
	}

	private void method_2()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Không đổi IP");
		dictionary.Add("2", "Dcom");
		dictionary.Add("1", "HMA");
		dictionary.Add("9", "Proxy");
		dictionary.Add("13", "https://minproxy.vn/");
		dictionary.Add("19", "https://netproxy.io/");
		dictionary.Add("20", "https://raiproxy.com/");
		dictionary.Add("22", "https://fproxy.vn/");
		dictionary.Add("21", "https://nortonproxy.com/");
		dictionary.Add("17", "https://kiotproxy.com/");
		dictionary.Add("18", "https://fproxy.me/");
		dictionary.Add("16", "https://wwproxy.com/");
		dictionary.Add("15", "https://proxyfb.com/");
		dictionary.Add("7", "https://tinsoftproxy.com/");
		dictionary.Add("12", "http://proxy.shoplike.vn/");
		dictionary.Add("11", "https://proxyv6.net/");
		dictionary.Add("10", "https://tmproxy.com/");
		dictionary.Add("8", "Xproxy, Mobi, Eager, S Proxy, OBC, Proxy Machine");
		dictionary.Add("14", "OBC Proxy");
		GClass6.smethod_22(cbbChangeIP, dictionary);
		cbbChangeIP.SelectedIndexChanged += C127B307;
	}

	private void D701628A()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("129.0.6533.73", "129.0.6533.73");
		dictionary.Add("127.0.6533.73", "127.0.6533.73");
		dictionary.Add("124.0.6367.29", "124.0.6367.29");
		dictionary.Add("121.0.6167.140", "121.0.6167.140");
		dictionary.Add("119.0.6045.124", "119.0.6045.124");
		GClass6.smethod_22(CDB75EB0, dictionary);
	}

	private void C02B7B01()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Đã gán vào mỗi tài khoản");
		dictionary.Add("1", "Ngẫu nhiên trong danh sách");
		GClass6.smethod_22(AC1ABBA4, dictionary);
	}

	private void method_3()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Http");
		dictionary.Add("1", "Sock5");
		GClass6.smethod_22(DA2E5181, dictionary);
	}

	private void F71D5CAD(object sender, EventArgs e)
	{
		try
		{
			GClass21.smethod_0("configGeneral").method_6("nudInteractThread", nudInteractThread.Value);
			GClass21.smethod_0("configGeneral").method_6("nudHideThread", nudHideThread.Value);
			GClass21.smethod_0("configGeneral").method_6("txbPathProfile", txbPathProfile.Text);
			GClass21.smethod_0("configGeneral").method_6("ckbShowImageInteract", EE3511A8.Checked);
			GClass21.smethod_0("configGeneral").method_6("ckbUseExtensionProxy", ckbUseExtensionProxy.Checked);
			GClass21.smethod_0("configGeneral").method_6("ckbDongBoMaxCare", ckbDongBoMaxCare.Checked);
			string text = txtPathMaxCare.Text.Trim();
			if (ckbDongBoMaxCare.Checked && !File.Exists(text + "\\database\\db_maxcare.sqlite"))
			{
				GClass24.A83252B5("Đươ\u0300ng dâ\u0303n MaxCare không hơ\u0323p lê\u0323!", 3);
				return;
			}
			GClass21.smethod_0("configGeneral").method_6("txtPathMaxCare", text);
			if (!ckbDongBoMaxCare.Checked)
			{
				text = "";
			}
			GClass21.smethod_0("configGeneral").method_6("ckbHideBrowser", ckbHideBrowser.Checked);
			GClass21.smethod_0("configGeneral").method_6("ckbAddChromeIntoForm", ckbAddChromeIntoForm.Checked);
			GClass21.smethod_0("configGeneral").method_6("nudWidthChrome", nudWidthChrome.Value);
			GClass21.smethod_0("configGeneral").method_6("nudHeighChrome", nudHeighChrome.Value);
			GClass21.smethod_0("configGeneral").method_6("nudDelayOpenChromeFrom", nudDelayOpenChromeFrom.Value);
			GClass21.smethod_0("configGeneral").method_6("nudDelayOpenChromeTo", nudDelayOpenChromeTo.Value);
			GClass21.smethod_0("configGeneral").method_6("nudDelayCloseChromeFrom", nudDelayCloseChromeFrom.Value);
			GClass21.smethod_0("configGeneral").method_6("nudDelayCloseChromeTo", E99F4C8A.Value);
			GClass21.smethod_0("configGeneral").method_6("ckbDelayCloseChrome", AC1A4A1C.Checked);
			GClass21.smethod_0("configGeneral").method_6("cbbColumnChrome", CF950830.Text);
			GClass21.smethod_0("configGeneral").method_6("cbbRowChrome", cbbRowChrome.Text);
			GClass21.smethod_0("configGeneral").method_6("txtLinkToOtherBrowser", txtLinkToOtherBrowser.Text.Trim());
			GClass21.smethod_0("configGeneral").method_6("ckbUsePortable", C3B580B2.Checked);
			GClass21.smethod_0("configGeneral").method_6("txtPathToPortableZip", txtPathToPortableZip.Text.Trim());
			if (cbbSizeChrome.Items.Count > 0 && cbbSizeChrome.SelectedValue.ToString() != "")
			{
				GClass21.smethod_0("configGeneral").method_6("sizeChrome", cbbSizeChrome.SelectedValue.ToString());
			}
			GClass21.smethod_0("configGeneral").method_6("nudChromeScale", F292F988.Value);
			GClass21.smethod_0("configGeneral").method_6("tocDoGoVanBan", B51EB8B2.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("ckbGologin", ckbGologin.Checked);
			GClass21.smethod_0("configGeneral").method_6("txtOrbitaPath", txtOrbitaPath.Text.Trim());
			GClass21.smethod_0("configGeneral").method_6("ckbGpmLogin", ckbGpmLogin.Checked);
			GClass21.smethod_0("configGeneral").method_6("txtGpmApiUrl", txtGpmApiUrl.Text.Trim());
			GClass21.smethod_0("configGeneral").method_6("cbbBrowserVersion", CDB75EB0.Text);
			GClass21.smethod_0("configGeneral").method_6("ckbGemLogin", DE0F0283.Checked);
			GClass21.smethod_0("configGeneral").method_6("txtGemApiUrl", txtGemApiUrl.Text.Trim());
			GClass21.smethod_0("configGeneral").method_6("ckbKhongCheckIP", ckbKhongCheckIP.Checked);
			GClass21.smethod_0("configGeneral").method_6("ip_nudChangeIpCount", D787C08C.Value);
			GClass21.smethod_0("configGeneral").method_6("nudDelayCheckIP", nudDelayCheckIP.Value);
			GClass21.smethod_0("configGeneral").method_6("ip_iTypeChangeIp", cbbChangeIP.SelectedValue);
			if (rbDcomThuong.Checked)
			{
				GClass21.smethod_0("configGeneral").method_6("typeDcom", 0);
			}
			else
			{
				GClass21.smethod_0("configGeneral").method_6("typeDcom", 1);
			}
			GClass21.smethod_0("configGeneral").method_6("txtUrlHilink", E98C4705.Text);
			GClass21.smethod_0("configGeneral").method_6("ip_txtProfileNameDcom", C401249D.Text);
			GClass21.smethod_0("configGeneral").method_6("ip_txtNordVPN", CF8CD485.Text);
			GClass21.smethod_0("configGeneral").method_6("ip_cbbHostpot", cbbHostpot.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("txtServiceURLXProxy", txtServiceURLXProxy.Text);
			int num = 0;
			if (rbSock5Proxy.Checked)
			{
				num = 1;
			}
			GClass21.smethod_0("configGeneral").method_6("typeProxy", num);
			GClass21.smethod_0("configGeneral").method_6("txtListProxy", F793BE84.Text);
			GClass21.smethod_0("configGeneral").method_6("nudLuongPerIPXProxy", EE3BEE86.Value);
			GClass21.smethod_0("configGeneral").method_6("ckbWaitDoneAllXproxy", ckbWaitDoneAllXproxy.Checked);
			GClass21.smethod_0("configGeneral").method_6("typeRunXproxy", A73B308C.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("cbbProxy", AC1ABBA4.SelectedValue);
			GClass21.smethod_0("configGeneral").method_6("txtProxy", txtProxy.Text);
			GClass21.smethod_0("configGeneral").method_6("cbbProxyType", DA2E5181.SelectedValue);
			int num2 = 0;
			if (C1311199.Checked)
			{
				num2 = 1;
			}
			GClass21.smethod_0("configGeneral").method_6("typeMin", A73B308C.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("typeMin", num2);
			GClass21.smethod_0("configGeneral").method_6("typeProxyMin", cbbTypeProxyMin.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("txtApiKeyMinProxy", txtApiKeyMinProxy.Text);
			GClass21.smethod_0("configGeneral").method_6("nudLuongPerIPMinProxy", nudLuongPerIPMinProxy.Value);
			GClass21.smethod_0("configGeneral").method_6("txtLinkWebObcProxy", txtLinkWebObcProxy.Text);
			GClass21.smethod_0("configGeneral").method_6("txtListObcProxy", F2867B27.Text);
			GClass21.smethod_0("configGeneral").method_6("nudLuongPerIPObcProxy", nudLuongPerIPObcProxy.Value);
			GClass21.smethod_0("configGeneral").method_6("typeRunObcProxy", cbbTypeRunObcProxy.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("txtApiKey_" + cbbChangeIP.SelectedValue, txtApiKeyProxy.Text);
			GClass21.smethod_0("configGeneral").method_6("nudLuongPerIP_" + cbbChangeIP.SelectedValue, nudLuongPerIP.Value);
			GClass21.smethod_0("configInteractGeneral").method_6("ckbGetOtpHotmailChrome", ckbGetOtpHotmailChrome.Checked);
			GClass21.smethod_0("configInteractGeneral").method_6("ckbBackupDB", D4B78B1F.Checked);
			GClass21.smethod_0("configInteractGeneral").method_6("txtBackupDBPath", string_1);
			GClass21.smethod_0("configInteractGeneral").method_9();
			GClass21.smethod_0("configGeneral").method_6("typePhanBietMau", F59F03B2.SelectedIndex);
			GClass21.smethod_0("configGeneral").method_6("ckbLuuTrangThai", E3B4A81A.Checked);
			Class78.bool_0 = E3B4A81A.Checked;
			GClass21.smethod_0("configGeneral").method_6("txtTokenUnlimitMail", txtTokenUnlimitMail.Text);
			GClass21.smethod_0("configGeneral").method_6("txtTokenDonglaomail", txtTokenDonglaomail.Text);
			GClass21.smethod_0("configGeneral").method_6("ckbMysqlServer", C786EA89.Checked);
			string text2 = BE3498B1.Text.Trim();
			if (C786EA89.Checked && BE3498B1.Text.Trim() == "")
			{
				GClass24.A83252B5("Vui lòng nhập MysqlServer!", 3);
				return;
			}
			GClass21.smethod_0("configGeneral").method_6("txtMysqlServer", text2);
			if (!C786EA89.Checked)
			{
				text2 = "";
			}
			GClass21.smethod_2("configGeneral");
			GClass21.smethod_0("configCheckpoint").method_6("txtCaptcha_4", A21C0F12.Text);
			GClass21.smethod_2("configCheckpoint");
			if (GClass24.smethod_0("Lưu thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
			{
				Close();
			}
			if (string_0 != text || A70BC2A1 != text2)
			{
				E638E032.string_0 = E638E032.C00E8D0D();
				EE2DC92C.method_6("isChangePathDatabase", true);
			}
		}
		catch
		{
			GClass24.A83252B5("Lỗi!");
		}
	}

	private void button5_Click(object sender, EventArgs e)
	{
		if (Convert.ToInt32(cbbChangeIP.SelectedValue) == 0)
		{
			GClass24.A83252B5("Vui lòng chọn loại đổi IP", 3);
			return;
		}
		int cC9DF5BA = 0;
		if (rbDcomHilink.Checked)
		{
			cC9DF5BA = 1;
		}
		if (GClass6.smethod_60(Convert.ToInt32(cbbChangeIP.SelectedValue), cC9DF5BA, C401249D.Text.Trim(), E98C4705.Text.Trim(), cbbHostpot.SelectedIndex, CF8CD485.Text.Trim()))
		{
			GClass24.A83252B5("Đổi IP thành công!");
		}
		else
		{
			GClass24.A83252B5("Đổi IP thất bại!", 2);
		}
	}

	private void A433790C_Click(object sender, EventArgs e)
	{
		Process.Start("changeip\\ssh.txt");
	}

	private void EE91580A(object sender, EventArgs e)
	{
		panel2.Enabled = EDBFA922.Checked;
	}

	private void method_4()
	{
		ckbAddChromeIntoForm_CheckedChanged(null, null);
		C3B580B2_CheckedChanged(null, null);
		BD817600(null, null);
		rbDcomThuong_CheckedChanged(null, null);
		AC1A4A1C_CheckedChanged(null, null);
		C60D5919(null, null);
		B521AA1E(null, null);
		F52BD216(null, null);
		ckbGologin_CheckedChanged(null, null);
		D991008C(null, null);
		A61A9513(null, null);
		F0129902(null, null);
		txtApiKeyMinProxy_TextChanged(null, null);
		E2BDA6AC(null, null);
		FEA0AB8C(null, null);
		txtApiKeyProxy_TextChanged(null, null);
		ckbGpmLogin_CheckedChanged(null, null);
		B2ABC02B(null, null);
	}

	private void button4_Click(object sender, EventArgs e)
	{
		try
		{
			ProcessStartInfo startInfo = new ProcessStartInfo("rasdial.exe")
			{
				UseShellExecute = false,
				RedirectStandardOutput = true,
				CreateNoWindow = true
			};
			Process process = Process.Start(startInfo);
			string text = process.StandardOutput.ReadToEnd();
			if (text.Split('\n').Length <= 3)
			{
				GClass24.A83252B5("Vui lòng kết nối Dcom trước!", 2);
				return;
			}
			C401249D.Text = text.Split('\n').ToList()[1];
			GClass24.A83252B5("Lấy tên cấu hình Dcom thành công!");
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "change ip dcom");
			GClass24.A83252B5("Có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void EAB42E91_Click(object sender, EventArgs e)
	{
		if (((e as MouseEventArgs).Button != MouseButtons.Right || Control.ModifierKeys != Keys.Control) && (e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Alt)
		{
			EA28EBA0.Visible = false;
		}
	}

	private void plXproxy_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Control)
		{
			ckbWaitDoneAllXproxy.Visible = true;
		}
	}

	private void F2B6AEAC_Click(object sender, EventArgs e)
	{
	}

	private void FAB35D11()
	{
	}

	private void A61A9513(object sender, EventArgs e)
	{
		try
		{
			List<string> list = F793BE84.Lines.ToList();
			list = GClass6.smethod_31(list);
			label17.Text = string.Format(GClass18.EB2AF72C("Nhập Proxy ({0}):"), list.Count.ToString());
		}
		catch
		{
		}
	}

	private void txtPathToPortableZip_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			Process.Start(txbPathProfile.Text.Trim());
		}
	}

	private void ckbAddChromeIntoForm_CheckedChanged(object sender, EventArgs e)
	{
		AE1101A6.Enabled = ckbAddChromeIntoForm.Checked;
		plSapXepCuaSoChrome.Enabled = !ckbAddChromeIntoForm.Checked;
	}

	private void plUsePortable_Paint(object sender, PaintEventArgs e)
	{
	}

	private void C3B580B2_CheckedChanged(object sender, EventArgs e)
	{
		lblFileZip.Enabled = C3B580B2.Checked;
		txtPathToPortableZip.Enabled = C3B580B2.Checked;
	}

	private void panel3_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			plUsePortable.BringToFront();
		}
	}

	private void rbDcomThuong_CheckedChanged(object sender, EventArgs e)
	{
		button4.Enabled = rbDcomThuong.Checked;
		C401249D.Enabled = rbDcomThuong.Checked;
	}

	private void BD817600(object sender, EventArgs e)
	{
		D0949B83.Enabled = rbDcomHilink.Checked;
		E98C4705.Enabled = rbDcomHilink.Checked;
	}

	private void E2BDA6AC(object sender, EventArgs e)
	{
	}

	private void D234DA88_TextChanged(object sender, EventArgs e)
	{
		List<string> list = D234DA88.Lines.ToList();
		list = GClass6.smethod_31(list);
		BC03D30B.Text = string.Format(GClass18.EB2AF72C("Nhập Proxy ({0}):"), list.Count.ToString());
	}

	private void EF295226_Paint(object sender, PaintEventArgs e)
	{
	}

	private void E032BD98(object sender, EventArgs e)
	{
	}

	private void txtApiKeyMinProxy_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtApiKeyMinProxy, label49);
	}

	private void button10_Click(object sender, EventArgs e)
	{
		List<string> list = new List<string>();
		List<string> list2 = txtApiKeyMinProxy.Lines.ToList();
		list2 = GClass6.smethod_31(list2);
		int cA = 0;
		if (C1311199.Checked)
		{
			cA = 1;
		}
		foreach (string item in list2)
		{
			if (GClass4.AC92EA82(cA, item))
			{
				list.Add(item);
			}
		}
		txtApiKeyMinProxy.Lines = list.ToArray();
		if (list.Count > 0)
		{
			GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Đang có {0} proxy khả dụng!"), list.Count));
		}
		else
		{
			GClass24.A83252B5("Không có proxy khả dụng!", 2);
		}
	}

	private void F0129902(object sender, EventArgs e)
	{
		GClass6.D39C10A0(F2867B27, F1316730);
	}

	private void B521AA1E(object sender, EventArgs e)
	{
		plTypeProxy.Enabled = C1311199.Checked;
	}

	private void AC1A4A1C_CheckedChanged(object sender, EventArgs e)
	{
		plDelayCloseChrome.Enabled = AC1A4A1C.Checked;
	}

	private void DA27329B_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			ckbHideBrowser.Visible = true;
			lblChromeScale.Visible = true;
			F292F988.Visible = true;
		}
		grCauHinhChrome.Height = 309;
	}

	private void F13D191A_Click(object sender, EventArgs e)
	{
		grCauHinhChrome.Height = 137;
	}

	private void CD892118(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			grCauHinhChung.Height = 159;
		}
		else
		{
			grCauHinhChung.Height = 111;
		}
	}

	private void F7BC0022(object sender, EventArgs e)
	{
		grCauHinhChung.Height = 53;
	}

	private void method_5(object sender, EventArgs e)
	{
		C5BC2026.Visible = true;
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			button6.Visible = true;
		}
	}

	private void C127B307(object sender, EventArgs e)
	{
		if (cbbChangeIP.SelectedValue == null)
		{
			return;
		}
		object selectedValue = cbbChangeIP.SelectedValue;
		object obj = selectedValue;
		string text = obj as string;
		if (text != null)
		{
			uint num = Class145.AE114F16(text);
			if (num <= 873244444)
			{
				if (num != 401286136)
				{
					if (num != 518729469)
					{
						if (num == 873244444 && text == "1")
						{
							goto IL_0116;
						}
					}
					else if (text == "13")
					{
						EA0BE88D.SelectedTab = tabMinProxy;
						goto IL_0194;
					}
				}
				else if (text == "14")
				{
					EA0BE88D.SelectedTab = tabObcProxy;
					goto IL_0194;
				}
			}
			else
			{
				if (num > 923577301)
				{
					if (num != 1007465396)
					{
						if (num != 1024243015 || !(text == "8"))
						{
							goto IL_017d;
						}
						EA0BE88D.SelectedTab = tabXProxy;
					}
					else
					{
						if (!(text == "9"))
						{
							goto IL_017d;
						}
						EA0BE88D.SelectedTab = B23D69A3;
					}
					goto IL_0194;
				}
				if (num != 890022063)
				{
					if (num == 923577301 && text == "2")
					{
						EA0BE88D.SelectedTab = tabDcom;
						goto IL_0194;
					}
				}
				else if (text == "0")
				{
					goto IL_0116;
				}
			}
		}
		goto IL_017d;
		IL_0116:
		EA0BE88D.SelectedTab = EE0475AD;
		goto IL_0194;
		IL_017d:
		EA0BE88D.SelectedTab = F63A6638;
		A121A59D();
		goto IL_0194;
		IL_0194:
		DD195421.Enabled = cbbChangeIP.SelectedValue.ToString() == "1" || cbbChangeIP.SelectedValue.ToString() == "2";
	}

	private void C60D5919(object sender, EventArgs e)
	{
		B380BEAA.Enabled = ckbDongBoMaxCare.Checked;
	}

	private void A3917A15(object sender, EventArgs e)
	{
		try
		{
			if (AC1ABBA4.SelectedValue != null)
			{
				plTuyChonProxy.Enabled = AC1ABBA4.SelectedValue.ToString() == "1";
			}
		}
		catch (Exception)
		{
		}
	}

	private void FEA0AB8C(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtProxy, DE929AB9);
	}

	private void button6_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fCauHinhDomainGenerator());
	}

	private void button9_Click(object sender, EventArgs e)
	{
		if (GClass24.smethod_0("Bạn có muốn cập nhật ChromeDriver không?") != DialogResult.Yes)
		{
			return;
		}
		try
		{
			GClass6.KillProcess("chromedriver");
			string text = GClass6.C19BDDB9();
			if (!(text == ""))
			{
				string text2 = "";
				string input = new D182BC38().DEA5CE91("https://api.nuget.org/v3-flatcontainer/Selenium.WebDriver.ChromeDriver/index.json");
				foreach (Match item in Regex.Matches(input, "\"(\\d+\\.0\\.\\d+\\.\\d+)\""))
				{
					if (item.Groups[1].Value == text || item.Groups[1].Value.StartsWith(text.Split('.')[0]))
					{
						text2 = item.Groups[1].Value;
						break;
					}
				}
				if (!(text2 == ""))
				{
					GClass6.smethod_66(GClass23.smethod_0() + "\\chromedriver.exe");
					string text3 = "https://api.nuget.org/v3-flatcontainer/Selenium.WebDriver.ChromeDriver/" + text2 + "/selenium.webdriver.chromedriver." + text2 + ".nupkg";
					GClass6.smethod_14(text3);
					GClass24.A83252B5("Cập nhật ChromeDriver thành công!");
					return;
				}
			}
		}
		catch
		{
		}
		GClass24.A83252B5("Cập nhật ChromeDriver thất bại!", 2);
	}

	private void lblSelectBackupDB_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		string text = GClass6.smethod_33(string_1);
		if (text != "")
		{
			string_1 = text;
		}
	}

	private void F52BD216(object sender, EventArgs e)
	{
		lblSelectBackupDB.Enabled = D4B78B1F.Checked;
	}

	private void ckbGologin_CheckedChanged(object sender, EventArgs e)
	{
		plGologin.Enabled = ckbGologin.Checked;
		D412B791(sender as CheckBox);
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_14("https://s3-hcm5-r1.longvan.net/19425302-download.minsoftware.vn/download/gologin.zip");
		if (File.Exists(GClass23.smethod_0() + "\\orbita-browser\\chrome.exe"))
		{
			txtOrbitaPath.Text = GClass23.smethod_0() + "\\orbita-browser\\chrome.exe";
		}
	}

	private void D991008C(object sender, EventArgs e)
	{
		BE3498B1.Enabled = C786EA89.Checked;
		if (C786EA89.Checked)
		{
			D4B78B1F.Checked = false;
			D4B78B1F.Enabled = false;
		}
		else
		{
			D4B78B1F.Enabled = true;
		}
	}

	private void txtApiKeyProxy_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtApiKeyProxy, E492DA9B);
	}

	private void ckbGpmLogin_CheckedChanged(object sender, EventArgs e)
	{
		plGpmLogin.Enabled = ckbGpmLogin.Checked;
		D412B791(sender as CheckBox);
	}

	private void D412B791(CheckBox checkBox_0)
	{
		if (checkBox_0 == null || !checkBox_0.Checked)
		{
			return;
		}
		foreach (CheckBox item in list_0)
		{
			if (item != checkBox_0)
			{
				item.Checked = false;
			}
		}
	}

	private void F628CD24_Click(object sender, EventArgs e)
	{
		bool flag = false;
		try
		{
			string text = txtGpmApiUrl.Text.Trim();
			string text2 = new D182BC38().DEA5CE91(text.TrimEnd('/') + "/api/v3/profiles");
			if (text2 != "")
			{
				flag = true;
			}
		}
		catch (Exception)
		{
		}
		GClass24.A83252B5("Connect " + (flag ? "Success" : "Fail") + "!", flag ? 1 : 2);
	}

	private void button11_Click(object sender, EventArgs e)
	{
		bool flag = false;
		try
		{
			string text = txtGemApiUrl.Text.Trim();
			string text2 = new D182BC38().DEA5CE91(text.TrimEnd('/') + "/api/profiles");
			if (text2 != "")
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			GClass24.A83252B5(ex.ToString());
		}
		GClass24.A83252B5("Connect " + (flag ? "Success" : "Fail") + "!", flag ? 1 : 2);
	}

	private void B2ABC02B(object sender, EventArgs e)
	{
		ACA2E389.Enabled = DE0F0283.Checked;
		D412B791(sender as CheckBox);
	}

	private void E53E3F29(object sender, EventArgs e)
	{
		string object_ = GClass6.smethod_0("https://omocaptcha.com/", A21C0F12.Text.Trim());
		GClass24.A83252B5(object_);
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && A50D6437 != null)
		{
			A50D6437.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		A50D6437 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhChung));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F50A3131 = new System.Windows.Forms.Label();
		nudInteractThread = new System.Windows.Forms.NumericUpDown();
		F41B65A4 = new System.Windows.Forms.Label();
		EA2BC0BF = new System.Windows.Forms.Label();
		nudHideThread = new System.Windows.Forms.NumericUpDown();
		label6 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		txbPathProfile = new System.Windows.Forms.TextBox();
		EF295226 = new System.Windows.Forms.Panel();
		grCauHinhChrome = new System.Windows.Forms.GroupBox();
		ACA2E389 = new System.Windows.Forms.Panel();
		button11 = new System.Windows.Forms.Button();
		txtGemApiUrl = new System.Windows.Forms.TextBox();
		label62 = new System.Windows.Forms.Label();
		DE0F0283 = new System.Windows.Forms.CheckBox();
		plGpmLogin = new System.Windows.Forms.Panel();
		F628CD24 = new System.Windows.Forms.Button();
		txtGpmApiUrl = new System.Windows.Forms.TextBox();
		F682472E = new System.Windows.Forms.Label();
		CDB75EB0 = new System.Windows.Forms.ComboBox();
		label68 = new System.Windows.Forms.Label();
		ckbGpmLogin = new System.Windows.Forms.CheckBox();
		plGologin = new System.Windows.Forms.Panel();
		txtOrbitaPath = new System.Windows.Forms.TextBox();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		label51 = new System.Windows.Forms.Label();
		button9 = new System.Windows.Forms.Button();
		EA28EBA0 = new System.Windows.Forms.Panel();
		nudDelayOpenChromeTo = new System.Windows.Forms.NumericUpDown();
		nudDelayOpenChromeFrom = new System.Windows.Forms.NumericUpDown();
		label20 = new System.Windows.Forms.Label();
		plDelayCloseChrome = new System.Windows.Forms.Panel();
		E99F4C8A = new System.Windows.Forms.NumericUpDown();
		nudDelayCloseChromeFrom = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		A404160C = new System.Windows.Forms.Label();
		AC1A4A1C = new System.Windows.Forms.CheckBox();
		DA27329B = new System.Windows.Forms.Button();
		F13D191A = new System.Windows.Forms.Button();
		B51EB8B2 = new System.Windows.Forms.ComboBox();
		D83C8828 = new System.Windows.Forms.Label();
		plSapXepCuaSoChrome = new System.Windows.Forms.Panel();
		CF950830 = new System.Windows.Forms.ComboBox();
		label10 = new System.Windows.Forms.Label();
		cbbRowChrome = new System.Windows.Forms.ComboBox();
		CF279DB8 = new System.Windows.Forms.Label();
		F292F988 = new System.Windows.Forms.NumericUpDown();
		AE1101A6 = new System.Windows.Forms.Panel();
		nudWidthChrome = new System.Windows.Forms.NumericUpDown();
		nudHeighChrome = new System.Windows.Forms.NumericUpDown();
		label35 = new System.Windows.Forms.Label();
		lblChromeScale = new System.Windows.Forms.Label();
		F2B6AEAC = new System.Windows.Forms.Button();
		ckbGologin = new System.Windows.Forms.CheckBox();
		ckbUseExtensionProxy = new System.Windows.Forms.CheckBox();
		ckbHideBrowser = new System.Windows.Forms.CheckBox();
		EE3511A8 = new System.Windows.Forms.CheckBox();
		ckbAddChromeIntoForm = new System.Windows.Forms.CheckBox();
		cbbSizeChrome = new System.Windows.Forms.ComboBox();
		E693499B = new System.Windows.Forms.Label();
		panel3 = new System.Windows.Forms.Panel();
		E009ADAA = new System.Windows.Forms.Label();
		txtLinkToOtherBrowser = new System.Windows.Forms.TextBox();
		plUsePortable = new System.Windows.Forms.Panel();
		txtPathToPortableZip = new System.Windows.Forms.TextBox();
		lblFileZip = new System.Windows.Forms.Label();
		C3B580B2 = new System.Windows.Forms.CheckBox();
		F833F53D = new System.Windows.Forms.GroupBox();
		A21C0F12 = new System.Windows.Forms.TextBox();
		button1 = new System.Windows.Forms.Button();
		label1 = new System.Windows.Forms.Label();
		groupBox3 = new System.Windows.Forms.GroupBox();
		EA0BE88D = new System.Windows.Forms.TabControl();
		EE0475AD = new System.Windows.Forms.TabPage();
		panel16 = new System.Windows.Forms.Panel();
		B23D69A3 = new System.Windows.Forms.TabPage();
		plTuyChonProxy = new System.Windows.Forms.Panel();
		DA2E5181 = new System.Windows.Forms.ComboBox();
		label45 = new System.Windows.Forms.Label();
		DE929AB9 = new System.Windows.Forms.Label();
		txtProxy = new System.Windows.Forms.RichTextBox();
		AC1ABBA4 = new System.Windows.Forms.ComboBox();
		CF377BA6 = new System.Windows.Forms.Label();
		tabDcom = new System.Windows.Forms.TabPage();
		F696879D = new System.Windows.Forms.Panel();
		button4 = new System.Windows.Forms.Button();
		E98C4705 = new System.Windows.Forms.TextBox();
		C401249D = new System.Windows.Forms.TextBox();
		rbDcomHilink = new System.Windows.Forms.RadioButton();
		D0949B83 = new System.Windows.Forms.Label();
		rbDcomThuong = new System.Windows.Forms.RadioButton();
		tabXProxy = new System.Windows.Forms.TabPage();
		plXproxy = new System.Windows.Forms.Panel();
		BE9A433F = new System.Windows.Forms.Label();
		ckbWaitDoneAllXproxy = new System.Windows.Forms.CheckBox();
		A73B308C = new System.Windows.Forms.ComboBox();
		F793BE84 = new System.Windows.Forms.RichTextBox();
		rbSock5Proxy = new System.Windows.Forms.RadioButton();
		rbHttpProxy = new System.Windows.Forms.RadioButton();
		label16 = new System.Windows.Forms.Label();
		label17 = new System.Windows.Forms.Label();
		label18 = new System.Windows.Forms.Label();
		EE3BEE86 = new System.Windows.Forms.NumericUpDown();
		label13 = new System.Windows.Forms.Label();
		txtServiceURLXProxy = new System.Windows.Forms.TextBox();
		tabObcProxy = new System.Windows.Forms.TabPage();
		A71BC601 = new System.Windows.Forms.Panel();
		cbbTypeRunObcProxy = new System.Windows.Forms.ComboBox();
		label54 = new System.Windows.Forms.Label();
		A4A64337 = new System.Windows.Forms.RadioButton();
		rbObcHttpProxy = new System.Windows.Forms.RadioButton();
		DC0294BC = new System.Windows.Forms.Label();
		F2867B27 = new System.Windows.Forms.RichTextBox();
		F1316730 = new System.Windows.Forms.Label();
		F70E3633 = new System.Windows.Forms.Label();
		nudLuongPerIPObcProxy = new System.Windows.Forms.NumericUpDown();
		label71 = new System.Windows.Forms.Label();
		txtLinkWebObcProxy = new System.Windows.Forms.TextBox();
		tabMinProxy = new System.Windows.Forms.TabPage();
		E48B9E2A = new System.Windows.Forms.Panel();
		C1311199 = new System.Windows.Forms.RadioButton();
		rbProxyDong = new System.Windows.Forms.RadioButton();
		button10 = new System.Windows.Forms.Button();
		txtApiKeyMinProxy = new System.Windows.Forms.RichTextBox();
		label49 = new System.Windows.Forms.Label();
		label50 = new System.Windows.Forms.Label();
		plTypeProxy = new System.Windows.Forms.Panel();
		cbbTypeProxyMin = new System.Windows.Forms.ComboBox();
		label21 = new System.Windows.Forms.Label();
		nudLuongPerIPMinProxy = new System.Windows.Forms.NumericUpDown();
		F63A6638 = new System.Windows.Forms.TabPage();
		txtApiKeyProxy = new System.Windows.Forms.RichTextBox();
		E492DA9B = new System.Windows.Forms.Label();
		label65 = new System.Windows.Forms.Label();
		nudLuongPerIP = new System.Windows.Forms.NumericUpDown();
		cbbChangeIP = new System.Windows.Forms.ComboBox();
		label15 = new System.Windows.Forms.Label();
		label37 = new System.Windows.Forms.Label();
		nudDelayCheckIP = new System.Windows.Forms.NumericUpDown();
		label38 = new System.Windows.Forms.Label();
		DD195421 = new System.Windows.Forms.Panel();
		button5 = new System.Windows.Forms.Button();
		label26 = new System.Windows.Forms.Label();
		D787C08C = new System.Windows.Forms.NumericUpDown();
		DA137937 = new System.Windows.Forms.Label();
		ckbKhongCheckIP = new System.Windows.Forms.CheckBox();
		grCauHinhChung = new System.Windows.Forms.GroupBox();
		B380BEAA = new System.Windows.Forms.Panel();
		label22 = new System.Windows.Forms.Label();
		txtPathMaxCare = new System.Windows.Forms.TextBox();
		ckbDongBoMaxCare = new System.Windows.Forms.CheckBox();
		metroButton2 = new System.Windows.Forms.Button();
		metroButton1 = new System.Windows.Forms.Button();
		grEmailConfigs = new System.Windows.Forms.GroupBox();
		F2A162A3 = new System.Windows.Forms.Label();
		panel7 = new System.Windows.Forms.Panel();
		label57 = new System.Windows.Forms.Label();
		txtTokenUnlimitMail = new System.Windows.Forms.TextBox();
		CABF1113 = new System.Windows.Forms.Label();
		label60 = new System.Windows.Forms.Label();
		C3B29117 = new System.Windows.Forms.Label();
		E1BD762C = new System.Windows.Forms.Panel();
		ckbGetOtpHotmailChrome = new System.Windows.Forms.CheckBox();
		F7382618 = new System.Windows.Forms.Panel();
		C8AFEC95 = new System.Windows.Forms.Label();
		button6 = new System.Windows.Forms.Button();
		C5BC2026 = new System.Windows.Forms.Panel();
		label52 = new System.Windows.Forms.Label();
		txtTokenDonglaomail = new System.Windows.Forms.TextBox();
		BE3498B1 = new System.Windows.Forms.TextBox();
		grCauHinhKhac = new System.Windows.Forms.GroupBox();
		lblSelectBackupDB = new System.Windows.Forms.LinkLabel();
		D4B78B1F = new System.Windows.Forms.CheckBox();
		E3B4A81A = new System.Windows.Forms.CheckBox();
		F59F03B2 = new System.Windows.Forms.ComboBox();
		label23 = new System.Windows.Forms.Label();
		plVitech = new System.Windows.Forms.Panel();
		D234DA88 = new System.Windows.Forms.RichTextBox();
		radioButton9 = new System.Windows.Forms.RadioButton();
		radioButton10 = new System.Windows.Forms.RadioButton();
		BB0E1F3C = new System.Windows.Forms.Label();
		BC03D30B = new System.Windows.Forms.Label();
		label42 = new System.Windows.Forms.Label();
		nudLuongPerIPVitech = new System.Windows.Forms.NumericUpDown();
		C6242327 = new System.Windows.Forms.Label();
		txtApiVitech = new System.Windows.Forms.TextBox();
		cbbHostpot = new System.Windows.Forms.ComboBox();
		C786EA89 = new System.Windows.Forms.CheckBox();
		rbVitech = new System.Windows.Forms.RadioButton();
		BB893DAC = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		C73F4A3B = new System.Windows.Forms.Button();
		EAB42E91 = new System.Windows.Forms.PictureBox();
		C21A6B80 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		panel2 = new System.Windows.Forms.Panel();
		label12 = new System.Windows.Forms.Label();
		textBox1 = new System.Windows.Forms.TextBox();
		btnSave = new System.Windows.Forms.Button();
		plNordVPN = new System.Windows.Forms.Panel();
		label14 = new System.Windows.Forms.Label();
		CF8CD485 = new System.Windows.Forms.TextBox();
		A433790C = new System.Windows.Forms.Button();
		radioButton4 = new System.Windows.Forms.RadioButton();
		rbHotspot = new System.Windows.Forms.RadioButton();
		C38EA803 = new System.Windows.Forms.RadioButton();
		EDBFA922 = new System.Windows.Forms.RadioButton();
		B48F5CAF = new System.Windows.Forms.RadioButton();
		rbSSH = new System.Windows.Forms.RadioButton();
		radioButton3 = new System.Windows.Forms.RadioButton();
		rbExpressVPN = new System.Windows.Forms.RadioButton();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(A50D6437);
		toolTip_0 = new System.Windows.Forms.ToolTip(A50D6437);
		((System.ComponentModel.ISupportInitialize)nudInteractThread).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudHideThread).BeginInit();
		EF295226.SuspendLayout();
		grCauHinhChrome.SuspendLayout();
		ACA2E389.SuspendLayout();
		plGpmLogin.SuspendLayout();
		plGologin.SuspendLayout();
		EA28EBA0.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayOpenChromeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayOpenChromeFrom).BeginInit();
		plDelayCloseChrome.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E99F4C8A).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayCloseChromeFrom).BeginInit();
		plSapXepCuaSoChrome.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F292F988).BeginInit();
		AE1101A6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).BeginInit();
		panel3.SuspendLayout();
		plUsePortable.SuspendLayout();
		F833F53D.SuspendLayout();
		groupBox3.SuspendLayout();
		EA0BE88D.SuspendLayout();
		EE0475AD.SuspendLayout();
		B23D69A3.SuspendLayout();
		plTuyChonProxy.SuspendLayout();
		tabDcom.SuspendLayout();
		F696879D.SuspendLayout();
		tabXProxy.SuspendLayout();
		plXproxy.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)EE3BEE86).BeginInit();
		tabObcProxy.SuspendLayout();
		A71BC601.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPObcProxy).BeginInit();
		tabMinProxy.SuspendLayout();
		E48B9E2A.SuspendLayout();
		plTypeProxy.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPMinProxy).BeginInit();
		F63A6638.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIP).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayCheckIP).BeginInit();
		DD195421.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D787C08C).BeginInit();
		grCauHinhChung.SuspendLayout();
		B380BEAA.SuspendLayout();
		grEmailConfigs.SuspendLayout();
		panel7.SuspendLayout();
		E1BD762C.SuspendLayout();
		F7382618.SuspendLayout();
		C5BC2026.SuspendLayout();
		grCauHinhKhac.SuspendLayout();
		plVitech.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPVitech).BeginInit();
		BB893DAC.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)EAB42E91).BeginInit();
		panel2.SuspendLayout();
		plNordVPN.SuspendLayout();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(476, 38);
		bunifuCards1.TabIndex = 12;
		F50A3131.AutoSize = true;
		F50A3131.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F50A3131.Location = new System.Drawing.Point(32, 26);
		F50A3131.Name = "label3";
		F50A3131.Size = new System.Drawing.Size(111, 16);
		F50A3131.TabIndex = 23;
		F50A3131.Text = "Số luồng Chrome:";
		nudInteractThread.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		nudInteractThread.Location = new System.Drawing.Point(173, 24);
		nudInteractThread.Maximum = new decimal(new int[4] { 1410065407, 2, 0, 0 });
		nudInteractThread.Name = "nudInteractThread";
		nudInteractThread.Size = new System.Drawing.Size(89, 23);
		nudInteractThread.TabIndex = 24;
		F41B65A4.AutoSize = true;
		F41B65A4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F41B65A4.Location = new System.Drawing.Point(265, 26);
		F41B65A4.Name = "label4";
		F41B65A4.Size = new System.Drawing.Size(41, 16);
		F41B65A4.TabIndex = 25;
		F41B65A4.Text = "Luồng";
		EA2BC0BF.AutoSize = true;
		EA2BC0BF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EA2BC0BF.Location = new System.Drawing.Point(265, 55);
		EA2BC0BF.Name = "label5";
		EA2BC0BF.Size = new System.Drawing.Size(41, 16);
		EA2BC0BF.TabIndex = 28;
		EA2BC0BF.Text = "Luồng";
		nudHideThread.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		nudHideThread.Location = new System.Drawing.Point(173, 53);
		nudHideThread.Maximum = new decimal(new int[4] { 1410065407, 2, 0, 0 });
		nudHideThread.Name = "nudHideThread";
		nudHideThread.Size = new System.Drawing.Size(89, 23);
		nudHideThread.TabIndex = 27;
		label6.AutoSize = true;
		label6.Cursor = System.Windows.Forms.Cursors.Help;
		label6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.Location = new System.Drawing.Point(32, 55);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(125, 16);
		label6.TabIndex = 26;
		label6.Text = "Số luồng Check info:";
		toolTip_0.SetToolTip(label6, "La\u0300 sô\u0301 luô\u0300ng khi cha\u0323y ca\u0301c chư\u0301c năng không liên quan gi\u0300 đê\u0301n tri\u0300nh duyê\u0323t.\r\nVi\u0301 du\u0323 như: Check wall, Check Avatar,...\r\n(Khuyê\u0301n ca\u0301o nên đê\u0309 10 luô\u0300ng)");
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(32, 85);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(94, 16);
		label9.TabIndex = 33;
		label9.Text = "Folder profiles:";
		txbPathProfile.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txbPathProfile.Location = new System.Drawing.Point(173, 82);
		txbPathProfile.Name = "txbPathProfile";
		txbPathProfile.Size = new System.Drawing.Size(386, 23);
		txbPathProfile.TabIndex = 32;
		txbPathProfile.Click += new System.EventHandler(txtPathToPortableZip_Click);
		txbPathProfile.TextChanged += new System.EventHandler(E032BD98);
		EF295226.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		EF295226.Controls.Add(grCauHinhChung);
		EF295226.Controls.Add(grCauHinhChrome);
		EF295226.Controls.Add(F833F53D);
		EF295226.Controls.Add(groupBox3);
		EF295226.Controls.Add(grEmailConfigs);
		EF295226.Controls.Add(BE3498B1);
		EF295226.Controls.Add(grCauHinhKhac);
		EF295226.Controls.Add(plVitech);
		EF295226.Controls.Add(cbbHostpot);
		EF295226.Controls.Add(C786EA89);
		EF295226.Controls.Add(rbVitech);
		EF295226.Controls.Add(BB893DAC);
		EF295226.Controls.Add(btnCancel);
		EF295226.Controls.Add(panel2);
		EF295226.Controls.Add(btnSave);
		EF295226.Controls.Add(plNordVPN);
		EF295226.Controls.Add(A433790C);
		EF295226.Controls.Add(radioButton4);
		EF295226.Controls.Add(rbHotspot);
		EF295226.Controls.Add(C38EA803);
		EF295226.Controls.Add(EDBFA922);
		EF295226.Controls.Add(B48F5CAF);
		EF295226.Controls.Add(rbSSH);
		EF295226.Controls.Add(radioButton3);
		EF295226.Controls.Add(rbExpressVPN);
		EF295226.Dock = System.Windows.Forms.DockStyle.Fill;
		EF295226.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EF295226.Location = new System.Drawing.Point(0, 0);
		EF295226.Name = "panel1";
		EF295226.Size = new System.Drawing.Size(1059, 522);
		EF295226.TabIndex = 37;
		EF295226.Paint += new System.Windows.Forms.PaintEventHandler(EF295226_Paint);
		grCauHinhChrome.Controls.Add(ACA2E389);
		grCauHinhChrome.Controls.Add(DE0F0283);
		grCauHinhChrome.Controls.Add(plGpmLogin);
		grCauHinhChrome.Controls.Add(ckbGpmLogin);
		grCauHinhChrome.Controls.Add(plGologin);
		grCauHinhChrome.Controls.Add(button9);
		grCauHinhChrome.Controls.Add(EA28EBA0);
		grCauHinhChrome.Controls.Add(DA27329B);
		grCauHinhChrome.Controls.Add(F13D191A);
		grCauHinhChrome.Controls.Add(B51EB8B2);
		grCauHinhChrome.Controls.Add(D83C8828);
		grCauHinhChrome.Controls.Add(plSapXepCuaSoChrome);
		grCauHinhChrome.Controls.Add(F292F988);
		grCauHinhChrome.Controls.Add(AE1101A6);
		grCauHinhChrome.Controls.Add(lblChromeScale);
		grCauHinhChrome.Controls.Add(F2B6AEAC);
		grCauHinhChrome.Controls.Add(ckbGologin);
		grCauHinhChrome.Controls.Add(ckbUseExtensionProxy);
		grCauHinhChrome.Controls.Add(ckbHideBrowser);
		grCauHinhChrome.Controls.Add(EE3511A8);
		grCauHinhChrome.Controls.Add(ckbAddChromeIntoForm);
		grCauHinhChrome.Controls.Add(cbbSizeChrome);
		grCauHinhChrome.Controls.Add(E693499B);
		grCauHinhChrome.Controls.Add(panel3);
		grCauHinhChrome.Controls.Add(plUsePortable);
		grCauHinhChrome.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		grCauHinhChrome.Location = new System.Drawing.Point(7, 98);
		grCauHinhChrome.Name = "grCauHinhChrome";
		grCauHinhChrome.Size = new System.Drawing.Size(568, 137);
		grCauHinhChrome.TabIndex = 38;
		grCauHinhChrome.TabStop = false;
		grCauHinhChrome.Text = "Cấu hình chrome";
		ACA2E389.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		ACA2E389.Controls.Add(button11);
		ACA2E389.Controls.Add(txtGemApiUrl);
		ACA2E389.Controls.Add(label62);
		ACA2E389.Location = new System.Drawing.Point(173, 198);
		ACA2E389.Name = "plGemLogin";
		ACA2E389.Size = new System.Drawing.Size(390, 33);
		ACA2E389.TabIndex = 164;
		button11.Cursor = System.Windows.Forms.Cursors.Hand;
		button11.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		button11.ForeColor = System.Drawing.Color.Black;
		button11.Location = new System.Drawing.Point(326, 3);
		button11.Name = "button11";
		button11.Size = new System.Drawing.Size(59, 25);
		button11.TabIndex = 143;
		button11.Text = "Check";
		button11.UseVisualStyleBackColor = true;
		button11.Click += new System.EventHandler(button11_Click);
		txtGemApiUrl.Location = new System.Drawing.Point(116, 4);
		txtGemApiUrl.Name = "txtGemApiUrl";
		txtGemApiUrl.Size = new System.Drawing.Size(204, 23);
		txtGemApiUrl.TabIndex = 149;
		label62.AutoSize = true;
		label62.Location = new System.Drawing.Point(5, 8);
		label62.Name = "label62";
		label62.Size = new System.Drawing.Size(57, 16);
		label62.TabIndex = 148;
		label62.Text = "API URL:";
		DE0F0283.AutoSize = true;
		DE0F0283.Cursor = System.Windows.Forms.Cursors.Hand;
		DE0F0283.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DE0F0283.Location = new System.Drawing.Point(32, 205);
		DE0F0283.Name = "ckbGemLogin";
		DE0F0283.Size = new System.Drawing.Size(137, 20);
		DE0F0283.TabIndex = 163;
		DE0F0283.Text = "Sư\u0309 du\u0323ng GEM Login";
		DE0F0283.UseVisualStyleBackColor = true;
		DE0F0283.CheckedChanged += new System.EventHandler(B2ABC02B);
		plGpmLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plGpmLogin.Controls.Add(F628CD24);
		plGpmLogin.Controls.Add(txtGpmApiUrl);
		plGpmLogin.Controls.Add(F682472E);
		plGpmLogin.Controls.Add(CDB75EB0);
		plGpmLogin.Controls.Add(label68);
		plGpmLogin.Location = new System.Drawing.Point(173, 237);
		plGpmLogin.Name = "plGpmLogin";
		plGpmLogin.Size = new System.Drawing.Size(390, 64);
		plGpmLogin.TabIndex = 162;
		F628CD24.Cursor = System.Windows.Forms.Cursors.Hand;
		F628CD24.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F628CD24.ForeColor = System.Drawing.Color.Black;
		F628CD24.Location = new System.Drawing.Point(326, 3);
		F628CD24.Name = "button12";
		F628CD24.Size = new System.Drawing.Size(59, 25);
		F628CD24.TabIndex = 143;
		F628CD24.Text = "Check";
		F628CD24.UseVisualStyleBackColor = true;
		F628CD24.Click += new System.EventHandler(F628CD24_Click);
		txtGpmApiUrl.Location = new System.Drawing.Point(116, 4);
		txtGpmApiUrl.Name = "txtGpmApiUrl";
		txtGpmApiUrl.Size = new System.Drawing.Size(204, 23);
		txtGpmApiUrl.TabIndex = 149;
		F682472E.AutoSize = true;
		F682472E.Location = new System.Drawing.Point(5, 8);
		F682472E.Name = "label66";
		F682472E.Size = new System.Drawing.Size(57, 16);
		F682472E.TabIndex = 148;
		F682472E.Text = "API URL:";
		CDB75EB0.Cursor = System.Windows.Forms.Cursors.Hand;
		CDB75EB0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		CDB75EB0.FormattingEnabled = true;
		CDB75EB0.Location = new System.Drawing.Point(116, 33);
		CDB75EB0.Name = "cbbBrowserVersion";
		CDB75EB0.Size = new System.Drawing.Size(204, 24);
		CDB75EB0.TabIndex = 34;
		label68.AutoSize = true;
		label68.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label68.Location = new System.Drawing.Point(5, 36);
		label68.Name = "label68";
		label68.Size = new System.Drawing.Size(106, 16);
		label68.TabIndex = 33;
		label68.Text = "Browser Version:";
		ckbGpmLogin.AutoSize = true;
		ckbGpmLogin.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGpmLogin.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbGpmLogin.Location = new System.Drawing.Point(32, 244);
		ckbGpmLogin.Name = "ckbGpmLogin";
		ckbGpmLogin.Size = new System.Drawing.Size(137, 20);
		ckbGpmLogin.TabIndex = 161;
		ckbGpmLogin.Text = "Sư\u0309 du\u0323ng GPM Login";
		ckbGpmLogin.UseVisualStyleBackColor = true;
		ckbGpmLogin.CheckedChanged += new System.EventHandler(ckbGpmLogin_CheckedChanged);
		plGologin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plGologin.Controls.Add(txtOrbitaPath);
		plGologin.Controls.Add(linkLabel1);
		plGologin.Controls.Add(label51);
		plGologin.Location = new System.Drawing.Point(173, 165);
		plGologin.Name = "plGologin";
		plGologin.Size = new System.Drawing.Size(390, 27);
		plGologin.TabIndex = 156;
		plGologin.Click += new System.EventHandler(panel3_Click);
		txtOrbitaPath.Location = new System.Drawing.Point(116, 1);
		txtOrbitaPath.Name = "txtOrbitaPath";
		txtOrbitaPath.Size = new System.Drawing.Size(204, 23);
		txtOrbitaPath.TabIndex = 149;
		linkLabel1.AutoSize = true;
		linkLabel1.Location = new System.Drawing.Point(322, 4);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(62, 16);
		linkLabel1.TabIndex = 150;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "download";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
		label51.AutoSize = true;
		label51.Location = new System.Drawing.Point(-1, 5);
		label51.Name = "label51";
		label51.Size = new System.Drawing.Size(118, 16);
		label51.TabIndex = 148;
		label51.Text = "Orbita chrome.exe:";
		button9.Cursor = System.Windows.Forms.Cursors.Hand;
		button9.Location = new System.Drawing.Point(429, 107);
		button9.Name = "button9";
		button9.Size = new System.Drawing.Size(137, 26);
		button9.TabIndex = 160;
		button9.Text = "Update Chromedriver";
		button9.UseVisualStyleBackColor = true;
		button9.Click += new System.EventHandler(button9_Click);
		EA28EBA0.Controls.Add(nudDelayOpenChromeTo);
		EA28EBA0.Controls.Add(nudDelayOpenChromeFrom);
		EA28EBA0.Controls.Add(label20);
		EA28EBA0.Controls.Add(plDelayCloseChrome);
		EA28EBA0.Controls.Add(A404160C);
		EA28EBA0.Controls.Add(AC1A4A1C);
		EA28EBA0.Location = new System.Drawing.Point(31, 77);
		EA28EBA0.Name = "plSizeChrome";
		EA28EBA0.Size = new System.Drawing.Size(535, 25);
		EA28EBA0.TabIndex = 155;
		nudDelayOpenChromeTo.Location = new System.Drawing.Point(204, 1);
		nudDelayOpenChromeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayOpenChromeTo.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudDelayOpenChromeTo.Name = "nudDelayOpenChromeTo";
		nudDelayOpenChromeTo.Size = new System.Drawing.Size(41, 23);
		nudDelayOpenChromeTo.TabIndex = 151;
		nudDelayOpenChromeTo.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudDelayOpenChromeFrom.Location = new System.Drawing.Point(142, 1);
		nudDelayOpenChromeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayOpenChromeFrom.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudDelayOpenChromeFrom.Name = "nudDelayOpenChromeFrom";
		nudDelayOpenChromeFrom.Size = new System.Drawing.Size(41, 23);
		nudDelayOpenChromeFrom.TabIndex = 151;
		nudDelayOpenChromeFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label20.AutoSize = true;
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(-3, 3);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(144, 16);
		label20.TabIndex = 33;
		label20.Text = "Delay Open chrome (s):";
		plDelayCloseChrome.Controls.Add(E99F4C8A);
		plDelayCloseChrome.Controls.Add(nudDelayCloseChromeFrom);
		plDelayCloseChrome.Controls.Add(label2);
		plDelayCloseChrome.Location = new System.Drawing.Point(425, 0);
		plDelayCloseChrome.Name = "plDelayCloseChrome";
		plDelayCloseChrome.Size = new System.Drawing.Size(111, 24);
		plDelayCloseChrome.TabIndex = 159;
		E99F4C8A.Location = new System.Drawing.Point(66, 1);
		E99F4C8A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E99F4C8A.Name = "nudDelayCloseChromeTo";
		E99F4C8A.Size = new System.Drawing.Size(43, 23);
		E99F4C8A.TabIndex = 151;
		nudDelayCloseChromeFrom.Location = new System.Drawing.Point(1, 1);
		nudDelayCloseChromeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayCloseChromeFrom.Name = "nudDelayCloseChromeFrom";
		nudDelayCloseChromeFrom.Size = new System.Drawing.Size(44, 23);
		nudDelayCloseChromeFrom.TabIndex = 151;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(44, 4);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(23, 16);
		label2.TabIndex = 33;
		label2.Text = ">";
		label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A404160C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A404160C.Location = new System.Drawing.Point(182, 4);
		A404160C.Name = "label29";
		A404160C.Size = new System.Drawing.Size(23, 16);
		A404160C.TabIndex = 33;
		A404160C.Text = ">";
		A404160C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AC1A4A1C.AutoSize = true;
		AC1A4A1C.Cursor = System.Windows.Forms.Cursors.Hand;
		AC1A4A1C.Location = new System.Drawing.Point(264, 2);
		AC1A4A1C.Name = "ckbDelayCloseChrome";
		AC1A4A1C.Size = new System.Drawing.Size(166, 20);
		AC1A4A1C.TabIndex = 158;
		AC1A4A1C.Text = "Delay Close Chrome (s):";
		AC1A4A1C.UseVisualStyleBackColor = true;
		AC1A4A1C.CheckedChanged += new System.EventHandler(AC1A4A1C_CheckedChanged);
		DA27329B.BackgroundImage = B912121A.E62D088D;
		DA27329B.Cursor = System.Windows.Forms.Cursors.Hand;
		DA27329B.Location = new System.Drawing.Point(512, 8);
		DA27329B.Name = "btnDown";
		DA27329B.Size = new System.Drawing.Size(25, 25);
		DA27329B.TabIndex = 158;
		DA27329B.Click += new System.EventHandler(DA27329B_Click);
		F13D191A.BackgroundImage = B912121A.Bitmap_71;
		F13D191A.Cursor = System.Windows.Forms.Cursors.Hand;
		F13D191A.Location = new System.Drawing.Point(543, 8);
		F13D191A.Name = "btnUp";
		F13D191A.Size = new System.Drawing.Size(25, 25);
		F13D191A.TabIndex = 159;
		F13D191A.Click += new System.EventHandler(F13D191A_Click);
		B51EB8B2.Cursor = System.Windows.Forms.Cursors.Hand;
		B51EB8B2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		B51EB8B2.FormattingEnabled = true;
		B51EB8B2.Items.AddRange(new object[3] { "Chậm", "Bình thường", "Nhanh" });
		B51EB8B2.Location = new System.Drawing.Point(173, 107);
		B51EB8B2.Name = "cbbTocDoGoVanBan";
		B51EB8B2.Size = new System.Drawing.Size(102, 24);
		B51EB8B2.TabIndex = 34;
		D83C8828.AutoSize = true;
		D83C8828.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D83C8828.Location = new System.Drawing.Point(28, 110);
		D83C8828.Name = "label30";
		D83C8828.Size = new System.Drawing.Size(118, 16);
		D83C8828.TabIndex = 33;
		D83C8828.Text = "Tốc độ gõ văn bản:";
		plSapXepCuaSoChrome.Controls.Add(CF950830);
		plSapXepCuaSoChrome.Controls.Add(label10);
		plSapXepCuaSoChrome.Controls.Add(cbbRowChrome);
		plSapXepCuaSoChrome.Controls.Add(CF279DB8);
		plSapXepCuaSoChrome.Location = new System.Drawing.Point(25, 44);
		plSapXepCuaSoChrome.Name = "plSapXepCuaSoChrome";
		plSapXepCuaSoChrome.Size = new System.Drawing.Size(251, 29);
		plSapXepCuaSoChrome.TabIndex = 157;
		CF950830.Cursor = System.Windows.Forms.Cursors.Hand;
		CF950830.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		CF950830.FormattingEnabled = true;
		CF950830.Items.AddRange(new object[10] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
		CF950830.Location = new System.Drawing.Point(148, 2);
		CF950830.Name = "cbbColumnChrome";
		CF950830.Size = new System.Drawing.Size(40, 24);
		CF950830.TabIndex = 145;
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label10.Location = new System.Drawing.Point(3, 5);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(147, 16);
		label10.TabIndex = 33;
		label10.Text = "Sắp xếp cửa sổ chrome:";
		cbbRowChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbRowChrome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbRowChrome.FormattingEnabled = true;
		cbbRowChrome.Items.AddRange(new object[5] { "1", "2", "3", "4", "5" });
		cbbRowChrome.Location = new System.Drawing.Point(210, 2);
		cbbRowChrome.Name = "cbbRowChrome";
		cbbRowChrome.Size = new System.Drawing.Size(40, 24);
		cbbRowChrome.TabIndex = 145;
		CF279DB8.AutoSize = true;
		CF279DB8.Font = new System.Drawing.Font("Tahoma", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CF279DB8.Location = new System.Drawing.Point(188, 2);
		CF279DB8.Name = "label11";
		CF279DB8.Size = new System.Drawing.Size(23, 23);
		CF279DB8.TabIndex = 33;
		CF279DB8.Text = "X";
		F292F988.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F292F988.Location = new System.Drawing.Point(378, 108);
		F292F988.Minimum = new decimal(new int[4] { 10, 0, 0, 0 });
		F292F988.Name = "nudChromeScale";
		F292F988.Size = new System.Drawing.Size(45, 23);
		F292F988.TabIndex = 24;
		F292F988.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		F292F988.Visible = false;
		AE1101A6.Controls.Add(nudWidthChrome);
		AE1101A6.Controls.Add(nudHeighChrome);
		AE1101A6.Controls.Add(label35);
		AE1101A6.Location = new System.Drawing.Point(456, 45);
		AE1101A6.Name = "plAddChromeVaoFormView";
		AE1101A6.Size = new System.Drawing.Size(110, 27);
		AE1101A6.TabIndex = 156;
		nudWidthChrome.Location = new System.Drawing.Point(1, 2);
		nudWidthChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudWidthChrome.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudWidthChrome.Name = "nudWidthChrome";
		nudWidthChrome.Size = new System.Drawing.Size(43, 23);
		nudWidthChrome.TabIndex = 151;
		nudWidthChrome.Value = new decimal(new int[4] { 320, 0, 0, 0 });
		nudHeighChrome.Location = new System.Drawing.Point(66, 2);
		nudHeighChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudHeighChrome.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudHeighChrome.Name = "nudHeighChrome";
		nudHeighChrome.Size = new System.Drawing.Size(43, 23);
		nudHeighChrome.TabIndex = 151;
		nudHeighChrome.Value = new decimal(new int[4] { 480, 0, 0, 0 });
		label35.AutoSize = true;
		label35.Font = new System.Drawing.Font("Tahoma", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label35.Location = new System.Drawing.Point(44, 2);
		label35.Name = "label35";
		label35.Size = new System.Drawing.Size(23, 23);
		label35.TabIndex = 33;
		label35.Text = "X";
		lblChromeScale.AutoSize = true;
		lblChromeScale.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblChromeScale.Location = new System.Drawing.Point(292, 110);
		lblChromeScale.Name = "lblChromeScale";
		lblChromeScale.Size = new System.Drawing.Size(86, 16);
		lblChromeScale.TabIndex = 23;
		lblChromeScale.Text = "Ty\u0309 lê\u0323 hiê\u0309n thi\u0323:";
		lblChromeScale.Visible = false;
		F2B6AEAC.BackgroundImage = B912121A.Bitmap_111;
		F2B6AEAC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		F2B6AEAC.Cursor = System.Windows.Forms.Cursors.Hand;
		F2B6AEAC.Location = new System.Drawing.Point(414, 77);
		F2B6AEAC.Name = "AddFileAccount";
		F2B6AEAC.Size = new System.Drawing.Size(25, 25);
		F2B6AEAC.TabIndex = 154;
		F2B6AEAC.Click += new System.EventHandler(F2B6AEAC_Click);
		ckbGologin.AutoSize = true;
		ckbGologin.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGologin.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbGologin.Location = new System.Drawing.Point(32, 169);
		ckbGologin.Name = "ckbGologin";
		ckbGologin.Size = new System.Drawing.Size(120, 20);
		ckbGologin.TabIndex = 112;
		ckbGologin.Text = "Sư\u0309 du\u0323ng Gologin";
		ckbGologin.UseVisualStyleBackColor = true;
		ckbGologin.CheckedChanged += new System.EventHandler(ckbGologin_CheckedChanged);
		ckbUseExtensionProxy.AutoSize = true;
		ckbUseExtensionProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUseExtensionProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbUseExtensionProxy.Location = new System.Drawing.Point(32, 324);
		ckbUseExtensionProxy.Name = "ckbUseExtensionProxy";
		ckbUseExtensionProxy.Size = new System.Drawing.Size(140, 20);
		ckbUseExtensionProxy.TabIndex = 112;
		ckbUseExtensionProxy.Text = "Use extension proxy";
		ckbUseExtensionProxy.UseVisualStyleBackColor = true;
		ckbHideBrowser.AutoSize = true;
		ckbHideBrowser.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHideBrowser.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbHideBrowser.Location = new System.Drawing.Point(295, 22);
		ckbHideBrowser.Name = "ckbHideBrowser";
		ckbHideBrowser.Size = new System.Drawing.Size(88, 20);
		ckbHideBrowser.TabIndex = 112;
		ckbHideBrowser.Text = "Ẩn chrome";
		ckbHideBrowser.UseVisualStyleBackColor = true;
		ckbHideBrowser.Visible = false;
		EE3511A8.AutoSize = true;
		EE3511A8.Cursor = System.Windows.Forms.Cursors.Hand;
		EE3511A8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EE3511A8.Location = new System.Drawing.Point(32, 22);
		EE3511A8.Name = "ckbShowImageInteract";
		EE3511A8.Size = new System.Drawing.Size(183, 20);
		EE3511A8.TabIndex = 112;
		EE3511A8.Text = "Hiê\u0323n a\u0309nh khi mơ\u0309 tri\u0300nh duyê\u0323t";
		EE3511A8.UseVisualStyleBackColor = true;
		ckbAddChromeIntoForm.AutoSize = true;
		ckbAddChromeIntoForm.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAddChromeIntoForm.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbAddChromeIntoForm.Location = new System.Drawing.Point(295, 48);
		ckbAddChromeIntoForm.Name = "ckbAddChromeIntoForm";
		ckbAddChromeIntoForm.Size = new System.Drawing.Size(163, 20);
		ckbAddChromeIntoForm.TabIndex = 112;
		ckbAddChromeIntoForm.Text = "Add Chrome Form View";
		ckbAddChromeIntoForm.UseVisualStyleBackColor = true;
		ckbAddChromeIntoForm.CheckedChanged += new System.EventHandler(ckbAddChromeIntoForm_CheckedChanged);
		cbbSizeChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbSizeChrome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbSizeChrome.DropDownWidth = 200;
		cbbSizeChrome.FormattingEnabled = true;
		cbbSizeChrome.Location = new System.Drawing.Point(225, 78);
		cbbSizeChrome.Name = "cbbSizeChrome";
		cbbSizeChrome.Size = new System.Drawing.Size(183, 24);
		cbbSizeChrome.TabIndex = 145;
		E693499B.AutoSize = true;
		E693499B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E693499B.Location = new System.Drawing.Point(28, 83);
		E693499B.Name = "label34";
		E693499B.Size = new System.Drawing.Size(160, 16);
		E693499B.TabIndex = 33;
		E693499B.Text = "Kích thước cửa số chrome:";
		panel3.Controls.Add(E009ADAA);
		panel3.Controls.Add(txtLinkToOtherBrowser);
		panel3.Location = new System.Drawing.Point(30, 136);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(535, 25);
		panel3.TabIndex = 156;
		panel3.Click += new System.EventHandler(panel3_Click);
		E009ADAA.AutoSize = true;
		E009ADAA.Location = new System.Drawing.Point(-3, 4);
		E009ADAA.Name = "label19";
		E009ADAA.Size = new System.Drawing.Size(108, 16);
		E009ADAA.TabIndex = 148;
		E009ADAA.Text = "Path chrome.exe:";
		txtLinkToOtherBrowser.Location = new System.Drawing.Point(143, 1);
		txtLinkToOtherBrowser.Name = "txtLinkToOtherBrowser";
		txtLinkToOtherBrowser.Size = new System.Drawing.Size(390, 23);
		txtLinkToOtherBrowser.TabIndex = 149;
		plUsePortable.Controls.Add(txtPathToPortableZip);
		plUsePortable.Controls.Add(lblFileZip);
		plUsePortable.Controls.Add(C3B580B2);
		plUsePortable.Location = new System.Drawing.Point(30, 136);
		plUsePortable.Name = "plUsePortable";
		plUsePortable.Size = new System.Drawing.Size(502, 25);
		plUsePortable.TabIndex = 155;
		plUsePortable.Paint += new System.Windows.Forms.PaintEventHandler(plUsePortable_Paint);
		txtPathToPortableZip.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txtPathToPortableZip.Location = new System.Drawing.Point(194, 1);
		txtPathToPortableZip.Name = "txtPathToPortableZip";
		txtPathToPortableZip.Size = new System.Drawing.Size(305, 23);
		txtPathToPortableZip.TabIndex = 32;
		txtPathToPortableZip.Click += new System.EventHandler(txtPathToPortableZip_Click);
		lblFileZip.AutoSize = true;
		lblFileZip.Location = new System.Drawing.Point(139, 4);
		lblFileZip.Name = "lblFileZip";
		lblFileZip.Size = new System.Drawing.Size(52, 16);
		lblFileZip.TabIndex = 113;
		lblFileZip.Text = "File zip:";
		C3B580B2.AutoSize = true;
		C3B580B2.Cursor = System.Windows.Forms.Cursors.Hand;
		C3B580B2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C3B580B2.Location = new System.Drawing.Point(0, 3);
		C3B580B2.Name = "ckbUsePortable";
		C3B580B2.Size = new System.Drawing.Size(125, 20);
		C3B580B2.TabIndex = 112;
		C3B580B2.Text = "Sử dụng Portable";
		C3B580B2.UseVisualStyleBackColor = true;
		C3B580B2.CheckedChanged += new System.EventHandler(C3B580B2_CheckedChanged);
		F833F53D.Controls.Add(A21C0F12);
		F833F53D.Controls.Add(button1);
		F833F53D.Controls.Add(label1);
		F833F53D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F833F53D.Location = new System.Drawing.Point(7, 241);
		F833F53D.Name = "groupBox2";
		F833F53D.Size = new System.Drawing.Size(568, 52);
		F833F53D.TabIndex = 165;
		F833F53D.TabStop = false;
		F833F53D.Text = "Cấu hình captcha";
		A21C0F12.Location = new System.Drawing.Point(187, 20);
		A21C0F12.Name = "txtCaptcha_4";
		A21C0F12.Size = new System.Drawing.Size(294, 23);
		A21C0F12.TabIndex = 173;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.Location = new System.Drawing.Point(486, 18);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(76, 27);
		button1.TabIndex = 171;
		button1.Text = "Check";
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(E53E3F29);
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(29, 23);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(130, 16);
		label1.TabIndex = 172;
		label1.Text = "API Key Omocaptcha:";
		groupBox3.Controls.Add(EA0BE88D);
		groupBox3.Controls.Add(cbbChangeIP);
		groupBox3.Controls.Add(label15);
		groupBox3.Controls.Add(label37);
		groupBox3.Controls.Add(nudDelayCheckIP);
		groupBox3.Controls.Add(label38);
		groupBox3.Controls.Add(DD195421);
		groupBox3.Controls.Add(ckbKhongCheckIP);
		groupBox3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		groupBox3.Location = new System.Drawing.Point(580, 38);
		groupBox3.Name = "groupBox3";
		groupBox3.Size = new System.Drawing.Size(471, 290);
		groupBox3.TabIndex = 39;
		groupBox3.TabStop = false;
		groupBox3.Text = "Cấu hình đổi IP";
		EA0BE88D.Alignment = System.Windows.Forms.TabAlignment.Bottom;
		EA0BE88D.Controls.Add(EE0475AD);
		EA0BE88D.Controls.Add(B23D69A3);
		EA0BE88D.Controls.Add(tabDcom);
		EA0BE88D.Controls.Add(tabXProxy);
		EA0BE88D.Controls.Add(tabObcProxy);
		EA0BE88D.Controls.Add(tabMinProxy);
		EA0BE88D.Controls.Add(F63A6638);
		EA0BE88D.Cursor = System.Windows.Forms.Cursors.Hand;
		EA0BE88D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EA0BE88D.Location = new System.Drawing.Point(30, 107);
		EA0BE88D.Name = "tabChangeIP";
		EA0BE88D.SelectedIndex = 0;
		EA0BE88D.Size = new System.Drawing.Size(440, 206);
		EA0BE88D.TabIndex = 146;
		EE0475AD.Controls.Add(panel16);
		EE0475AD.Location = new System.Drawing.Point(4, 4);
		EE0475AD.Name = "tabNone";
		EE0475AD.Padding = new System.Windows.Forms.Padding(3);
		EE0475AD.Size = new System.Drawing.Size(432, 177);
		EE0475AD.TabIndex = 7;
		EE0475AD.Text = "tabNone";
		EE0475AD.UseVisualStyleBackColor = true;
		panel16.Dock = System.Windows.Forms.DockStyle.Fill;
		panel16.Location = new System.Drawing.Point(3, 3);
		panel16.Name = "panel16";
		panel16.Size = new System.Drawing.Size(426, 171);
		panel16.TabIndex = 0;
		B23D69A3.Controls.Add(plTuyChonProxy);
		B23D69A3.Controls.Add(AC1ABBA4);
		B23D69A3.Controls.Add(CF377BA6);
		B23D69A3.Location = new System.Drawing.Point(4, 4);
		B23D69A3.Name = "tabProxy";
		B23D69A3.Size = new System.Drawing.Size(432, 177);
		B23D69A3.TabIndex = 10;
		B23D69A3.Text = "tabProxy";
		B23D69A3.UseVisualStyleBackColor = true;
		plTuyChonProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuyChonProxy.Controls.Add(DA2E5181);
		plTuyChonProxy.Controls.Add(label45);
		plTuyChonProxy.Controls.Add(DE929AB9);
		plTuyChonProxy.Controls.Add(txtProxy);
		plTuyChonProxy.Location = new System.Drawing.Point(70, 46);
		plTuyChonProxy.Name = "plTuyChonProxy";
		plTuyChonProxy.Size = new System.Drawing.Size(304, 116);
		plTuyChonProxy.TabIndex = 161;
		DA2E5181.Anchor = System.Windows.Forms.AnchorStyles.None;
		DA2E5181.Cursor = System.Windows.Forms.Cursors.Hand;
		DA2E5181.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DA2E5181.DropDownWidth = 150;
		DA2E5181.FormattingEnabled = true;
		DA2E5181.Items.AddRange(new object[2] { "Http", "Sock5" });
		DA2E5181.Location = new System.Drawing.Point(215, 3);
		DA2E5181.Name = "cbbProxyType";
		DA2E5181.Size = new System.Drawing.Size(84, 24);
		DA2E5181.TabIndex = 162;
		label45.Anchor = System.Windows.Forms.AnchorStyles.None;
		label45.AutoSize = true;
		label45.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label45.Location = new System.Drawing.Point(142, 6);
		label45.Name = "label45";
		label45.Size = new System.Drawing.Size(70, 16);
		label45.TabIndex = 161;
		label45.Text = "Loại Proxy:";
		DE929AB9.Anchor = System.Windows.Forms.AnchorStyles.None;
		DE929AB9.AutoSize = true;
		DE929AB9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		DE929AB9.Location = new System.Drawing.Point(3, 6);
		DE929AB9.Name = "label33";
		DE929AB9.Size = new System.Drawing.Size(97, 16);
		DE929AB9.TabIndex = 147;
		DE929AB9.Text = "Nhập Proxy (0):";
		txtProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		txtProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtProxy.Location = new System.Drawing.Point(6, 30);
		txtProxy.Name = "txtProxy";
		txtProxy.Size = new System.Drawing.Size(294, 82);
		txtProxy.TabIndex = 148;
		txtProxy.Text = "";
		txtProxy.WordWrap = false;
		txtProxy.TextChanged += new System.EventHandler(FEA0AB8C);
		AC1ABBA4.Anchor = System.Windows.Forms.AnchorStyles.None;
		AC1ABBA4.Cursor = System.Windows.Forms.Cursors.Hand;
		AC1ABBA4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		AC1ABBA4.DropDownWidth = 150;
		AC1ABBA4.FormattingEnabled = true;
		AC1ABBA4.Location = new System.Drawing.Point(137, 16);
		AC1ABBA4.Name = "cbbProxy";
		AC1ABBA4.Size = new System.Drawing.Size(237, 24);
		AC1ABBA4.TabIndex = 160;
		AC1ABBA4.SelectedIndexChanged += new System.EventHandler(A3917A15);
		CF377BA6.Anchor = System.Windows.Forms.AnchorStyles.None;
		CF377BA6.AutoSize = true;
		CF377BA6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		CF377BA6.Location = new System.Drawing.Point(67, 19);
		CF377BA6.Name = "label39";
		CF377BA6.Size = new System.Drawing.Size(64, 16);
		CF377BA6.TabIndex = 159;
		CF377BA6.Text = "Tùy chọn:";
		tabDcom.Controls.Add(F696879D);
		tabDcom.Location = new System.Drawing.Point(4, 4);
		tabDcom.Name = "tabDcom";
		tabDcom.Padding = new System.Windows.Forms.Padding(3);
		tabDcom.Size = new System.Drawing.Size(432, 177);
		tabDcom.TabIndex = 0;
		tabDcom.Text = "Dcom";
		tabDcom.UseVisualStyleBackColor = true;
		F696879D.Controls.Add(button4);
		F696879D.Controls.Add(E98C4705);
		F696879D.Controls.Add(C401249D);
		F696879D.Controls.Add(rbDcomHilink);
		F696879D.Controls.Add(D0949B83);
		F696879D.Controls.Add(rbDcomThuong);
		F696879D.Dock = System.Windows.Forms.DockStyle.Fill;
		F696879D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F696879D.Location = new System.Drawing.Point(3, 3);
		F696879D.Name = "plDcom";
		F696879D.Size = new System.Drawing.Size(426, 171);
		F696879D.TabIndex = 131;
		button4.Anchor = System.Windows.Forms.AnchorStyles.None;
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		button4.ForeColor = System.Drawing.Color.Black;
		button4.Location = new System.Drawing.Point(279, 57);
		button4.Name = "button4";
		button4.Size = new System.Drawing.Size(93, 25);
		button4.TabIndex = 143;
		button4.Text = "Lâ\u0301y tên Dcom";
		toolTip_0.SetToolTip(button4, "Lâ\u0301y tên dcom");
		button4.UseVisualStyleBackColor = true;
		button4.Click += new System.EventHandler(button4_Click);
		E98C4705.Anchor = System.Windows.Forms.AnchorStyles.None;
		E98C4705.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E98C4705.ForeColor = System.Drawing.Color.Black;
		E98C4705.Location = new System.Drawing.Point(151, 106);
		E98C4705.Name = "txtUrlHilink";
		E98C4705.Size = new System.Drawing.Size(221, 23);
		E98C4705.TabIndex = 81;
		C401249D.Anchor = System.Windows.Forms.AnchorStyles.None;
		C401249D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C401249D.ForeColor = System.Drawing.Color.Black;
		C401249D.Location = new System.Drawing.Point(87, 58);
		C401249D.Name = "txtProfileNameDcom";
		C401249D.Size = new System.Drawing.Size(186, 23);
		C401249D.TabIndex = 81;
		rbDcomHilink.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbDcomHilink.AutoSize = true;
		rbDcomHilink.Cursor = System.Windows.Forms.Cursors.Hand;
		rbDcomHilink.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbDcomHilink.Location = new System.Drawing.Point(68, 85);
		rbDcomHilink.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbDcomHilink.Name = "rbDcomHilink";
		rbDcomHilink.Size = new System.Drawing.Size(55, 20);
		rbDcomHilink.TabIndex = 136;
		rbDcomHilink.Text = "Hilink";
		rbDcomHilink.UseVisualStyleBackColor = true;
		rbDcomHilink.CheckedChanged += new System.EventHandler(BD817600);
		D0949B83.Anchor = System.Windows.Forms.AnchorStyles.None;
		D0949B83.AutoSize = true;
		D0949B83.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		D0949B83.Location = new System.Drawing.Point(84, 109);
		D0949B83.Name = "label36";
		D0949B83.Size = new System.Drawing.Size(64, 16);
		D0949B83.TabIndex = 79;
		D0949B83.Text = "Link Web:";
		rbDcomThuong.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbDcomThuong.AutoSize = true;
		rbDcomThuong.Cursor = System.Windows.Forms.Cursors.Hand;
		rbDcomThuong.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbDcomThuong.Location = new System.Drawing.Point(68, 34);
		rbDcomThuong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbDcomThuong.Name = "rbDcomThuong";
		rbDcomThuong.Size = new System.Drawing.Size(69, 20);
		rbDcomThuong.TabIndex = 136;
		rbDcomThuong.Text = "Thươ\u0300ng";
		rbDcomThuong.UseVisualStyleBackColor = true;
		rbDcomThuong.CheckedChanged += new System.EventHandler(rbDcomThuong_CheckedChanged);
		tabXProxy.Controls.Add(plXproxy);
		tabXProxy.Location = new System.Drawing.Point(4, 4);
		tabXProxy.Name = "tabXProxy";
		tabXProxy.Padding = new System.Windows.Forms.Padding(3);
		tabXProxy.Size = new System.Drawing.Size(432, 177);
		tabXProxy.TabIndex = 2;
		tabXProxy.Text = "Xproxy";
		tabXProxy.UseVisualStyleBackColor = true;
		plXproxy.Controls.Add(BE9A433F);
		plXproxy.Controls.Add(ckbWaitDoneAllXproxy);
		plXproxy.Controls.Add(A73B308C);
		plXproxy.Controls.Add(F793BE84);
		plXproxy.Controls.Add(rbSock5Proxy);
		plXproxy.Controls.Add(rbHttpProxy);
		plXproxy.Controls.Add(label16);
		plXproxy.Controls.Add(label17);
		plXproxy.Controls.Add(label18);
		plXproxy.Controls.Add(EE3BEE86);
		plXproxy.Controls.Add(label13);
		plXproxy.Controls.Add(txtServiceURLXProxy);
		plXproxy.Dock = System.Windows.Forms.DockStyle.Fill;
		plXproxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plXproxy.Location = new System.Drawing.Point(3, 3);
		plXproxy.Name = "plXproxy";
		plXproxy.Size = new System.Drawing.Size(426, 171);
		plXproxy.TabIndex = 142;
		plXproxy.Click += new System.EventHandler(plXproxy_Click);
		BE9A433F.Anchor = System.Windows.Forms.AnchorStyles.None;
		BE9A433F.AutoSize = true;
		BE9A433F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BE9A433F.Location = new System.Drawing.Point(244, 139);
		BE9A433F.Name = "label53";
		BE9A433F.Size = new System.Drawing.Size(82, 16);
		BE9A433F.TabIndex = 155;
		BE9A433F.Text = "Chế độ chạy:";
		ckbWaitDoneAllXproxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		ckbWaitDoneAllXproxy.AutoSize = true;
		ckbWaitDoneAllXproxy.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWaitDoneAllXproxy.Location = new System.Drawing.Point(115, 60);
		ckbWaitDoneAllXproxy.Name = "ckbWaitDoneAllXproxy";
		ckbWaitDoneAllXproxy.Size = new System.Drawing.Size(128, 20);
		ckbWaitDoneAllXproxy.TabIndex = 145;
		ckbWaitDoneAllXproxy.Text = "Đợi chạy xong hết";
		ckbWaitDoneAllXproxy.UseVisualStyleBackColor = true;
		ckbWaitDoneAllXproxy.Visible = false;
		A73B308C.Anchor = System.Windows.Forms.AnchorStyles.None;
		A73B308C.Cursor = System.Windows.Forms.Cursors.Hand;
		A73B308C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A73B308C.DropDownWidth = 150;
		A73B308C.FormattingEnabled = true;
		A73B308C.Items.AddRange(new object[2] { "Reset từng proxy", "Reset tất cả proxy" });
		A73B308C.Location = new System.Drawing.Point(332, 135);
		A73B308C.Name = "cbbTypeRunXproxy";
		A73B308C.Size = new System.Drawing.Size(84, 24);
		A73B308C.TabIndex = 34;
		F793BE84.Anchor = System.Windows.Forms.AnchorStyles.None;
		F793BE84.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F793BE84.Location = new System.Drawing.Point(9, 82);
		F793BE84.Name = "txtListProxy";
		F793BE84.Size = new System.Drawing.Size(229, 78);
		F793BE84.TabIndex = 144;
		F793BE84.Text = "";
		F793BE84.WordWrap = false;
		F793BE84.TextChanged += new System.EventHandler(A61A9513);
		rbSock5Proxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbSock5Proxy.AutoSize = true;
		rbSock5Proxy.Cursor = System.Windows.Forms.Cursors.Hand;
		rbSock5Proxy.Location = new System.Drawing.Point(156, 36);
		rbSock5Proxy.Name = "rbSock5Proxy";
		rbSock5Proxy.Size = new System.Drawing.Size(59, 20);
		rbSock5Proxy.TabIndex = 82;
		rbSock5Proxy.Text = "Sock5";
		rbSock5Proxy.UseVisualStyleBackColor = true;
		rbHttpProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbHttpProxy.AutoSize = true;
		rbHttpProxy.Checked = true;
		rbHttpProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		rbHttpProxy.Location = new System.Drawing.Point(93, 36);
		rbHttpProxy.Name = "rbHttpProxy";
		rbHttpProxy.Size = new System.Drawing.Size(48, 20);
		rbHttpProxy.TabIndex = 82;
		rbHttpProxy.TabStop = true;
		rbHttpProxy.Text = "Http";
		rbHttpProxy.UseVisualStyleBackColor = true;
		label16.Anchor = System.Windows.Forms.AnchorStyles.None;
		label16.AutoSize = true;
		label16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label16.Location = new System.Drawing.Point(6, 36);
		label16.Name = "label16";
		label16.Size = new System.Drawing.Size(70, 16);
		label16.TabIndex = 79;
		label16.Text = "Loại Proxy:";
		label17.Anchor = System.Windows.Forms.AnchorStyles.None;
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label17.Location = new System.Drawing.Point(6, 61);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(97, 16);
		label17.TabIndex = 79;
		label17.Text = "Nhập Proxy (0):";
		label18.Anchor = System.Windows.Forms.AnchorStyles.None;
		label18.AutoSize = true;
		label18.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label18.Location = new System.Drawing.Point(244, 108);
		label18.Name = "label18";
		label18.Size = new System.Drawing.Size(78, 16);
		label18.TabIndex = 139;
		label18.Text = "Số luồng/IP:";
		EE3BEE86.Anchor = System.Windows.Forms.AnchorStyles.None;
		EE3BEE86.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		EE3BEE86.Location = new System.Drawing.Point(332, 106);
		EE3BEE86.Name = "nudLuongPerIPXProxy";
		EE3BEE86.Size = new System.Drawing.Size(84, 23);
		EE3BEE86.TabIndex = 140;
		EE3BEE86.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label13.Anchor = System.Windows.Forms.AnchorStyles.None;
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label13.Location = new System.Drawing.Point(6, 12);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(80, 16);
		label13.TabIndex = 79;
		label13.Text = "Service URL:";
		txtServiceURLXProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		txtServiceURLXProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		txtServiceURLXProxy.ForeColor = System.Drawing.Color.Black;
		txtServiceURLXProxy.Location = new System.Drawing.Point(93, 9);
		txtServiceURLXProxy.Name = "txtServiceURLXProxy";
		txtServiceURLXProxy.Size = new System.Drawing.Size(327, 23);
		txtServiceURLXProxy.TabIndex = 81;
		tabObcProxy.Controls.Add(A71BC601);
		tabObcProxy.Location = new System.Drawing.Point(4, 4);
		tabObcProxy.Name = "tabObcProxy";
		tabObcProxy.Padding = new System.Windows.Forms.Padding(3);
		tabObcProxy.Size = new System.Drawing.Size(432, 177);
		tabObcProxy.TabIndex = 3;
		tabObcProxy.Text = "OBC";
		tabObcProxy.UseVisualStyleBackColor = true;
		A71BC601.Controls.Add(cbbTypeRunObcProxy);
		A71BC601.Controls.Add(label54);
		A71BC601.Controls.Add(A4A64337);
		A71BC601.Controls.Add(rbObcHttpProxy);
		A71BC601.Controls.Add(DC0294BC);
		A71BC601.Controls.Add(F2867B27);
		A71BC601.Controls.Add(F1316730);
		A71BC601.Controls.Add(F70E3633);
		A71BC601.Controls.Add(nudLuongPerIPObcProxy);
		A71BC601.Controls.Add(label71);
		A71BC601.Controls.Add(txtLinkWebObcProxy);
		A71BC601.Dock = System.Windows.Forms.DockStyle.Fill;
		A71BC601.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A71BC601.Location = new System.Drawing.Point(3, 3);
		A71BC601.Name = "plObcProxy";
		A71BC601.Size = new System.Drawing.Size(426, 171);
		A71BC601.TabIndex = 142;
		cbbTypeRunObcProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		cbbTypeRunObcProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeRunObcProxy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeRunObcProxy.DropDownWidth = 150;
		cbbTypeRunObcProxy.FormattingEnabled = true;
		cbbTypeRunObcProxy.Items.AddRange(new object[2] { "Reset từng IP", "Reset cả dải IP" });
		cbbTypeRunObcProxy.Location = new System.Drawing.Point(336, 136);
		cbbTypeRunObcProxy.Name = "cbbTypeRunObcProxy";
		cbbTypeRunObcProxy.Size = new System.Drawing.Size(84, 24);
		cbbTypeRunObcProxy.TabIndex = 157;
		label54.Anchor = System.Windows.Forms.AnchorStyles.None;
		label54.AutoSize = true;
		label54.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label54.Location = new System.Drawing.Point(244, 139);
		label54.Name = "label54";
		label54.Size = new System.Drawing.Size(82, 16);
		label54.TabIndex = 155;
		label54.Text = "Chế độ chạy:";
		A4A64337.Anchor = System.Windows.Forms.AnchorStyles.None;
		A4A64337.AutoSize = true;
		A4A64337.Cursor = System.Windows.Forms.Cursors.Hand;
		A4A64337.Enabled = false;
		A4A64337.Location = new System.Drawing.Point(156, 37);
		A4A64337.Name = "rbObcSock5Proxy";
		A4A64337.Size = new System.Drawing.Size(59, 20);
		A4A64337.TabIndex = 154;
		A4A64337.Text = "Sock5";
		A4A64337.UseVisualStyleBackColor = true;
		rbObcHttpProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbObcHttpProxy.AutoSize = true;
		rbObcHttpProxy.Checked = true;
		rbObcHttpProxy.Cursor = System.Windows.Forms.Cursors.Hand;
		rbObcHttpProxy.Location = new System.Drawing.Point(93, 37);
		rbObcHttpProxy.Name = "rbObcHttpProxy";
		rbObcHttpProxy.Size = new System.Drawing.Size(48, 20);
		rbObcHttpProxy.TabIndex = 155;
		rbObcHttpProxy.TabStop = true;
		rbObcHttpProxy.Text = "Http";
		rbObcHttpProxy.UseVisualStyleBackColor = true;
		DC0294BC.Anchor = System.Windows.Forms.AnchorStyles.None;
		DC0294BC.AutoSize = true;
		DC0294BC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		DC0294BC.Location = new System.Drawing.Point(6, 37);
		DC0294BC.Name = "label55";
		DC0294BC.Size = new System.Drawing.Size(70, 16);
		DC0294BC.TabIndex = 153;
		DC0294BC.Text = "Loại Proxy:";
		F2867B27.Anchor = System.Windows.Forms.AnchorStyles.None;
		F2867B27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F2867B27.Location = new System.Drawing.Point(9, 77);
		F2867B27.Name = "txtListObcProxy";
		F2867B27.Size = new System.Drawing.Size(229, 81);
		F2867B27.TabIndex = 144;
		F2867B27.Text = "";
		F2867B27.WordWrap = false;
		F2867B27.TextChanged += new System.EventHandler(F0129902);
		F1316730.Anchor = System.Windows.Forms.AnchorStyles.None;
		F1316730.AutoSize = true;
		F1316730.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F1316730.Location = new System.Drawing.Point(6, 58);
		F1316730.Name = "label67";
		F1316730.Size = new System.Drawing.Size(97, 16);
		F1316730.TabIndex = 79;
		F1316730.Text = "Nhập Proxy (0):";
		F70E3633.Anchor = System.Windows.Forms.AnchorStyles.None;
		F70E3633.AutoSize = true;
		F70E3633.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F70E3633.Location = new System.Drawing.Point(246, 108);
		F70E3633.Name = "label69";
		F70E3633.Size = new System.Drawing.Size(78, 16);
		F70E3633.TabIndex = 139;
		F70E3633.Text = "Số luồng/IP:";
		nudLuongPerIPObcProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudLuongPerIPObcProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudLuongPerIPObcProxy.Location = new System.Drawing.Point(336, 107);
		nudLuongPerIPObcProxy.Name = "nudLuongPerIPObcProxy";
		nudLuongPerIPObcProxy.Size = new System.Drawing.Size(84, 23);
		nudLuongPerIPObcProxy.TabIndex = 140;
		nudLuongPerIPObcProxy.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		label71.Anchor = System.Windows.Forms.AnchorStyles.None;
		label71.AutoSize = true;
		label71.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label71.Location = new System.Drawing.Point(6, 15);
		label71.Name = "label71";
		label71.Size = new System.Drawing.Size(64, 16);
		label71.TabIndex = 79;
		label71.Text = "Link Web:";
		txtLinkWebObcProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		txtLinkWebObcProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		txtLinkWebObcProxy.ForeColor = System.Drawing.Color.Black;
		txtLinkWebObcProxy.Location = new System.Drawing.Point(93, 12);
		txtLinkWebObcProxy.Name = "txtLinkWebObcProxy";
		txtLinkWebObcProxy.Size = new System.Drawing.Size(326, 23);
		txtLinkWebObcProxy.TabIndex = 81;
		tabMinProxy.Controls.Add(E48B9E2A);
		tabMinProxy.Location = new System.Drawing.Point(4, 4);
		tabMinProxy.Name = "tabMinProxy";
		tabMinProxy.Padding = new System.Windows.Forms.Padding(3);
		tabMinProxy.Size = new System.Drawing.Size(432, 177);
		tabMinProxy.TabIndex = 8;
		tabMinProxy.Text = "minproxy";
		tabMinProxy.UseVisualStyleBackColor = true;
		E48B9E2A.Controls.Add(C1311199);
		E48B9E2A.Controls.Add(rbProxyDong);
		E48B9E2A.Controls.Add(button10);
		E48B9E2A.Controls.Add(txtApiKeyMinProxy);
		E48B9E2A.Controls.Add(label49);
		E48B9E2A.Controls.Add(label50);
		E48B9E2A.Controls.Add(plTypeProxy);
		E48B9E2A.Controls.Add(nudLuongPerIPMinProxy);
		E48B9E2A.Dock = System.Windows.Forms.DockStyle.Fill;
		E48B9E2A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E48B9E2A.Location = new System.Drawing.Point(3, 3);
		E48B9E2A.Name = "panel5";
		E48B9E2A.Size = new System.Drawing.Size(426, 171);
		E48B9E2A.TabIndex = 153;
		C1311199.Anchor = System.Windows.Forms.AnchorStyles.None;
		C1311199.AutoSize = true;
		C1311199.Cursor = System.Windows.Forms.Cursors.Hand;
		C1311199.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C1311199.Location = new System.Drawing.Point(211, 8);
		C1311199.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		C1311199.Name = "rbProxyDanCu";
		C1311199.Size = new System.Drawing.Size(99, 20);
		C1311199.TabIndex = 154;
		C1311199.Text = "Proxy dân cư";
		C1311199.UseVisualStyleBackColor = true;
		C1311199.CheckedChanged += new System.EventHandler(B521AA1E);
		rbProxyDong.Anchor = System.Windows.Forms.AnchorStyles.None;
		rbProxyDong.AutoSize = true;
		rbProxyDong.Checked = true;
		rbProxyDong.Cursor = System.Windows.Forms.Cursors.Hand;
		rbProxyDong.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbProxyDong.Location = new System.Drawing.Point(92, 8);
		rbProxyDong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbProxyDong.Name = "rbProxyDong";
		rbProxyDong.Size = new System.Drawing.Size(107, 20);
		rbProxyDong.TabIndex = 153;
		rbProxyDong.TabStop = true;
		rbProxyDong.Text = "Proxy V6 động";
		rbProxyDong.UseVisualStyleBackColor = true;
		button10.Anchor = System.Windows.Forms.AnchorStyles.None;
		button10.Cursor = System.Windows.Forms.Cursors.Hand;
		button10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		button10.ForeColor = System.Drawing.Color.Black;
		button10.Location = new System.Drawing.Point(310, 136);
		button10.Name = "button10";
		button10.Size = new System.Drawing.Size(52, 27);
		button10.TabIndex = 145;
		button10.Text = "Check";
		button10.UseVisualStyleBackColor = true;
		button10.Click += new System.EventHandler(button10_Click);
		txtApiKeyMinProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		txtApiKeyMinProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtApiKeyMinProxy.Location = new System.Drawing.Point(92, 59);
		txtApiKeyMinProxy.Name = "txtApiKeyMinProxy";
		txtApiKeyMinProxy.Size = new System.Drawing.Size(270, 76);
		txtApiKeyMinProxy.TabIndex = 144;
		txtApiKeyMinProxy.Text = "";
		txtApiKeyMinProxy.WordWrap = false;
		txtApiKeyMinProxy.TextChanged += new System.EventHandler(txtApiKeyMinProxy_TextChanged);
		label49.Anchor = System.Windows.Forms.AnchorStyles.None;
		label49.AutoSize = true;
		label49.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label49.Location = new System.Drawing.Point(89, 35);
		label49.Name = "label49";
		label49.Size = new System.Drawing.Size(110, 16);
		label49.TabIndex = 79;
		label49.Text = "Nhập API KEY (0):";
		label50.Anchor = System.Windows.Forms.AnchorStyles.None;
		label50.AutoSize = true;
		label50.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label50.Location = new System.Drawing.Point(89, 141);
		label50.Name = "label50";
		label50.Size = new System.Drawing.Size(78, 16);
		label50.TabIndex = 139;
		label50.Text = "Số luồng/IP:";
		plTypeProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		plTypeProxy.Controls.Add(cbbTypeProxyMin);
		plTypeProxy.Controls.Add(label21);
		plTypeProxy.Location = new System.Drawing.Point(202, 32);
		plTypeProxy.Name = "plTypeProxy";
		plTypeProxy.Size = new System.Drawing.Size(164, 25);
		plTypeProxy.TabIndex = 146;
		cbbTypeProxyMin.Anchor = System.Windows.Forms.AnchorStyles.None;
		cbbTypeProxyMin.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeProxyMin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeProxyMin.DropDownWidth = 150;
		cbbTypeProxyMin.FormattingEnabled = true;
		cbbTypeProxyMin.Items.AddRange(new object[4] { "Http Ipv4", "Http Ipv6", "Sock Ipv4", "Sock Ipv6" });
		cbbTypeProxyMin.Location = new System.Drawing.Point(75, 1);
		cbbTypeProxyMin.Name = "cbbTypeProxyMin";
		cbbTypeProxyMin.Size = new System.Drawing.Size(84, 24);
		cbbTypeProxyMin.TabIndex = 160;
		label21.Anchor = System.Windows.Forms.AnchorStyles.None;
		label21.AutoSize = true;
		label21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label21.Location = new System.Drawing.Point(2, 4);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(70, 16);
		label21.TabIndex = 159;
		label21.Text = "Loại Proxy:";
		nudLuongPerIPMinProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudLuongPerIPMinProxy.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudLuongPerIPMinProxy.Location = new System.Drawing.Point(174, 139);
		nudLuongPerIPMinProxy.Name = "nudLuongPerIPMinProxy";
		nudLuongPerIPMinProxy.Size = new System.Drawing.Size(67, 23);
		nudLuongPerIPMinProxy.TabIndex = 140;
		nudLuongPerIPMinProxy.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		F63A6638.Controls.Add(txtApiKeyProxy);
		F63A6638.Controls.Add(E492DA9B);
		F63A6638.Controls.Add(label65);
		F63A6638.Controls.Add(nudLuongPerIP);
		F63A6638.Location = new System.Drawing.Point(4, 4);
		F63A6638.Name = "tabProxyWeb";
		F63A6638.Padding = new System.Windows.Forms.Padding(3);
		F63A6638.Size = new System.Drawing.Size(432, 177);
		F63A6638.TabIndex = 14;
		F63A6638.Text = "tabProxyWeb";
		F63A6638.UseVisualStyleBackColor = true;
		txtApiKeyProxy.Anchor = System.Windows.Forms.AnchorStyles.None;
		txtApiKeyProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtApiKeyProxy.Location = new System.Drawing.Point(63, 34);
		txtApiKeyProxy.Name = "txtApiKeyProxy";
		txtApiKeyProxy.Size = new System.Drawing.Size(310, 101);
		txtApiKeyProxy.TabIndex = 166;
		txtApiKeyProxy.Text = "";
		txtApiKeyProxy.WordWrap = false;
		txtApiKeyProxy.TextChanged += new System.EventHandler(txtApiKeyProxy_TextChanged);
		E492DA9B.Anchor = System.Windows.Forms.AnchorStyles.None;
		E492DA9B.AutoSize = true;
		E492DA9B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E492DA9B.Location = new System.Drawing.Point(60, 13);
		E492DA9B.Name = "lblApiKeyProxy";
		E492DA9B.Size = new System.Drawing.Size(110, 16);
		E492DA9B.TabIndex = 163;
		E492DA9B.Text = "Nhập API KEY (0):";
		label65.Anchor = System.Windows.Forms.AnchorStyles.None;
		label65.AutoSize = true;
		label65.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label65.Location = new System.Drawing.Point(60, 142);
		label65.Name = "label65";
		label65.Size = new System.Drawing.Size(78, 16);
		label65.TabIndex = 164;
		label65.Text = "Số luồng/IP:";
		nudLuongPerIP.Anchor = System.Windows.Forms.AnchorStyles.None;
		nudLuongPerIP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudLuongPerIP.Location = new System.Drawing.Point(142, 140);
		nudLuongPerIP.Name = "nudLuongPerIP";
		nudLuongPerIP.Size = new System.Drawing.Size(67, 23);
		nudLuongPerIP.TabIndex = 165;
		nudLuongPerIP.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		cbbChangeIP.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbChangeIP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbChangeIP.FormattingEnabled = true;
		cbbChangeIP.Location = new System.Drawing.Point(167, 79);
		cbbChangeIP.Name = "cbbChangeIP";
		cbbChangeIP.Size = new System.Drawing.Size(299, 24);
		cbbChangeIP.TabIndex = 34;
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label15.Location = new System.Drawing.Point(27, 82);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(126, 16);
		label15.TabIndex = 139;
		label15.Text = "Tùy chọn Change IP:";
		label37.AutoSize = true;
		label37.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label37.Location = new System.Drawing.Point(27, 51);
		label37.Name = "label37";
		label37.Size = new System.Drawing.Size(123, 16);
		label37.TabIndex = 139;
		label37.Text = "Delay sau khi đô\u0309i IP:";
		nudDelayCheckIP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudDelayCheckIP.Location = new System.Drawing.Point(167, 49);
		nudDelayCheckIP.Maximum = new decimal(new int[4] { 99999999, 0, 0, 0 });
		nudDelayCheckIP.Name = "nudDelayCheckIP";
		nudDelayCheckIP.Size = new System.Drawing.Size(36, 23);
		nudDelayCheckIP.TabIndex = 140;
		label38.AutoSize = true;
		label38.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label38.Location = new System.Drawing.Point(202, 51);
		label38.Name = "label38";
		label38.Size = new System.Drawing.Size(13, 16);
		label38.TabIndex = 141;
		label38.Text = "s";
		DD195421.Controls.Add(button5);
		DD195421.Controls.Add(label26);
		DD195421.Controls.Add(D787C08C);
		DD195421.Controls.Add(DA137937);
		DD195421.Enabled = false;
		DD195421.Location = new System.Drawing.Point(233, 46);
		DD195421.Name = "plCheckDoiIP";
		DD195421.Size = new System.Drawing.Size(237, 27);
		DD195421.TabIndex = 146;
		button5.Cursor = System.Windows.Forms.Cursors.Hand;
		button5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		button5.ForeColor = System.Drawing.Color.Black;
		button5.Location = new System.Drawing.Point(183, 0);
		button5.Name = "button5";
		button5.Size = new System.Drawing.Size(50, 27);
		button5.TabIndex = 143;
		button5.Text = "Test";
		button5.UseVisualStyleBackColor = true;
		button5.Click += new System.EventHandler(button5_Click);
		label26.AutoSize = true;
		label26.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label26.Location = new System.Drawing.Point(3, 5);
		label26.Name = "label26";
		label26.Size = new System.Drawing.Size(100, 16);
		label26.TabIndex = 139;
		label26.Text = "Thay đổi IP sau:";
		D787C08C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		D787C08C.Location = new System.Drawing.Point(104, 3);
		D787C08C.Name = "nudChangeIpCount";
		D787C08C.Size = new System.Drawing.Size(46, 23);
		D787C08C.TabIndex = 140;
		D787C08C.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		DA137937.AutoSize = true;
		DA137937.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		DA137937.Location = new System.Drawing.Point(152, 5);
		DA137937.Name = "label27";
		DA137937.Size = new System.Drawing.Size(29, 16);
		DA137937.TabIndex = 141;
		DA137937.Text = "lượt";
		ckbKhongCheckIP.AutoSize = true;
		ckbKhongCheckIP.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhongCheckIP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbKhongCheckIP.Location = new System.Drawing.Point(30, 25);
		ckbKhongCheckIP.Name = "ckbKhongCheckIP";
		ckbKhongCheckIP.Size = new System.Drawing.Size(198, 20);
		ckbKhongCheckIP.TabIndex = 112;
		ckbKhongCheckIP.Text = "Không Check IP trước khi chạy";
		ckbKhongCheckIP.UseVisualStyleBackColor = true;
		grCauHinhChung.Controls.Add(B380BEAA);
		grCauHinhChung.Controls.Add(ckbDongBoMaxCare);
		grCauHinhChung.Controls.Add(metroButton2);
		grCauHinhChung.Controls.Add(EA2BC0BF);
		grCauHinhChung.Controls.Add(metroButton1);
		grCauHinhChung.Controls.Add(nudHideThread);
		grCauHinhChung.Controls.Add(label6);
		grCauHinhChung.Controls.Add(label9);
		grCauHinhChung.Controls.Add(txbPathProfile);
		grCauHinhChung.Controls.Add(F41B65A4);
		grCauHinhChung.Controls.Add(nudInteractThread);
		grCauHinhChung.Controls.Add(F50A3131);
		grCauHinhChung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		grCauHinhChung.Location = new System.Drawing.Point(7, 39);
		grCauHinhChung.Name = "grCauHinhChung";
		grCauHinhChung.Size = new System.Drawing.Size(568, 53);
		grCauHinhChung.TabIndex = 38;
		grCauHinhChung.TabStop = false;
		grCauHinhChung.Text = "Cấu hình chung";
		B380BEAA.Controls.Add(label22);
		B380BEAA.Controls.Add(txtPathMaxCare);
		B380BEAA.Location = new System.Drawing.Point(48, 129);
		B380BEAA.Name = "plDongBoMaxCare";
		B380BEAA.Size = new System.Drawing.Size(517, 23);
		B380BEAA.TabIndex = 168;
		label22.AutoSize = true;
		label22.Location = new System.Drawing.Point(3, 3);
		label22.Name = "label22";
		label22.Size = new System.Drawing.Size(102, 16);
		label22.TabIndex = 158;
		label22.Text = "Folder MaxCare:";
		txtPathMaxCare.Location = new System.Drawing.Point(125, 0);
		txtPathMaxCare.Name = "txtPathMaxCare";
		txtPathMaxCare.Size = new System.Drawing.Size(386, 23);
		txtPathMaxCare.TabIndex = 159;
		ckbDongBoMaxCare.AutoSize = true;
		ckbDongBoMaxCare.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDongBoMaxCare.Location = new System.Drawing.Point(35, 108);
		ckbDongBoMaxCare.Name = "ckbDongBoMaxCare";
		ckbDongBoMaxCare.Size = new System.Drawing.Size(191, 20);
		ckbDongBoMaxCare.TabIndex = 167;
		ckbDongBoMaxCare.Text = "Đô\u0300ng bô\u0323 dư\u0303 liê\u0323u vơ\u0301i MaxCare";
		ckbDongBoMaxCare.UseVisualStyleBackColor = true;
		ckbDongBoMaxCare.CheckedChanged += new System.EventHandler(C60D5919);
		metroButton2.BackgroundImage = B912121A.E62D088D;
		metroButton2.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton2.Location = new System.Drawing.Point(512, 8);
		metroButton2.Name = "metroButton2";
		metroButton2.Size = new System.Drawing.Size(25, 25);
		metroButton2.TabIndex = 158;
		metroButton2.Click += new System.EventHandler(CD892118);
		metroButton1.BackgroundImage = B912121A.Bitmap_71;
		metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton1.Location = new System.Drawing.Point(543, 8);
		metroButton1.Name = "metroButton1";
		metroButton1.Size = new System.Drawing.Size(25, 25);
		metroButton1.TabIndex = 159;
		metroButton1.Click += new System.EventHandler(F7BC0022);
		grEmailConfigs.Controls.Add(F2A162A3);
		grEmailConfigs.Controls.Add(panel7);
		grEmailConfigs.Controls.Add(CABF1113);
		grEmailConfigs.Controls.Add(label60);
		grEmailConfigs.Controls.Add(C3B29117);
		grEmailConfigs.Controls.Add(E1BD762C);
		grEmailConfigs.Controls.Add(F7382618);
		grEmailConfigs.Controls.Add(C5BC2026);
		grEmailConfigs.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		grEmailConfigs.Location = new System.Drawing.Point(7, 299);
		grEmailConfigs.Name = "grEmailConfigs";
		grEmailConfigs.Size = new System.Drawing.Size(568, 168);
		grEmailConfigs.TabIndex = 38;
		grEmailConfigs.TabStop = false;
		grEmailConfigs.Text = "Cấu hình email";
		F2A162A3.AutoSize = true;
		F2A162A3.Location = new System.Drawing.Point(29, 61);
		F2A162A3.Name = "label31";
		F2A162A3.Size = new System.Drawing.Size(145, 16);
		F2A162A3.TabIndex = 153;
		F2A162A3.Text = "https://unlimitmail.com/";
		panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel7.Controls.Add(label57);
		panel7.Controls.Add(txtTokenUnlimitMail);
		panel7.Location = new System.Drawing.Point(187, 56);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(375, 31);
		panel7.TabIndex = 154;
		label57.AutoSize = true;
		label57.Location = new System.Drawing.Point(-1, 6);
		label57.Name = "label57";
		label57.Size = new System.Drawing.Size(76, 16);
		label57.TabIndex = 46;
		label57.Text = "Nhập token:";
		txtTokenUnlimitMail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtTokenUnlimitMail.Location = new System.Drawing.Point(86, 3);
		txtTokenUnlimitMail.Name = "txtTokenUnlimitMail";
		txtTokenUnlimitMail.Size = new System.Drawing.Size(284, 23);
		txtTokenUnlimitMail.TabIndex = 47;
		CABF1113.AutoSize = true;
		CABF1113.Location = new System.Drawing.Point(29, 135);
		CABF1113.Name = "label58";
		CABF1113.Size = new System.Drawing.Size(55, 16);
		CABF1113.TabIndex = 46;
		CABF1113.Text = "Hotmail:";
		label60.AutoSize = true;
		label60.Location = new System.Drawing.Point(29, 24);
		label60.Name = "label60";
		label60.Size = new System.Drawing.Size(140, 16);
		label60.TabIndex = 46;
		label60.Text = "http://generator.email/";
		C3B29117.AutoSize = true;
		C3B29117.Location = new System.Drawing.Point(29, 98);
		C3B29117.Name = "label56";
		C3B29117.Size = new System.Drawing.Size(152, 16);
		C3B29117.TabIndex = 46;
		C3B29117.Text = "https://donglaomail.com/";
		E1BD762C.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E1BD762C.Controls.Add(ckbGetOtpHotmailChrome);
		E1BD762C.Location = new System.Drawing.Point(187, 130);
		E1BD762C.Name = "panel4";
		E1BD762C.Size = new System.Drawing.Size(375, 31);
		E1BD762C.TabIndex = 152;
		ckbGetOtpHotmailChrome.AutoSize = true;
		ckbGetOtpHotmailChrome.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGetOtpHotmailChrome.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbGetOtpHotmailChrome.Location = new System.Drawing.Point(2, 5);
		ckbGetOtpHotmailChrome.Name = "ckbGetOtpHotmailChrome";
		ckbGetOtpHotmailChrome.Size = new System.Drawing.Size(310, 20);
		ckbGetOtpHotmailChrome.TabIndex = 157;
		ckbGetOtpHotmailChrome.Text = "Mở chrome để lấy otp nếu không thể kết nối Imap";
		ckbGetOtpHotmailChrome.UseVisualStyleBackColor = true;
		F7382618.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F7382618.Controls.Add(C8AFEC95);
		F7382618.Controls.Add(button6);
		F7382618.Location = new System.Drawing.Point(187, 19);
		F7382618.Name = "panel6";
		F7382618.Size = new System.Drawing.Size(375, 31);
		F7382618.TabIndex = 152;
		C8AFEC95.AutoSize = true;
		C8AFEC95.Location = new System.Drawing.Point(-1, 6);
		C8AFEC95.Name = "label59";
		C8AFEC95.Size = new System.Drawing.Size(87, 16);
		C8AFEC95.TabIndex = 46;
		C8AFEC95.Text = "Nhập domain:";
		button6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		button6.Cursor = System.Windows.Forms.Cursors.Hand;
		button6.Location = new System.Drawing.Point(86, 2);
		button6.Name = "button6";
		button6.Size = new System.Drawing.Size(285, 25);
		button6.TabIndex = 35;
		button6.Text = "Nhập";
		button6.UseVisualStyleBackColor = true;
		button6.Click += new System.EventHandler(button6_Click);
		C5BC2026.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C5BC2026.Controls.Add(label52);
		C5BC2026.Controls.Add(txtTokenDonglaomail);
		C5BC2026.Location = new System.Drawing.Point(187, 93);
		C5BC2026.Name = "plGetCode2FA";
		C5BC2026.Size = new System.Drawing.Size(375, 31);
		C5BC2026.TabIndex = 152;
		label52.AutoSize = true;
		label52.Location = new System.Drawing.Point(-1, 6);
		label52.Name = "label52";
		label52.Size = new System.Drawing.Size(76, 16);
		label52.TabIndex = 46;
		label52.Text = "Nhập token:";
		txtTokenDonglaomail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtTokenDonglaomail.Location = new System.Drawing.Point(86, 3);
		txtTokenDonglaomail.Name = "txtTokenDonglaomail";
		txtTokenDonglaomail.Size = new System.Drawing.Size(284, 23);
		txtTokenDonglaomail.TabIndex = 47;
		BE3498B1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		BE3498B1.Location = new System.Drawing.Point(194, 379);
		BE3498B1.Name = "txtMysqlServer";
		BE3498B1.Size = new System.Drawing.Size(375, 23);
		BE3498B1.TabIndex = 47;
		grCauHinhKhac.Controls.Add(lblSelectBackupDB);
		grCauHinhKhac.Controls.Add(D4B78B1F);
		grCauHinhKhac.Controls.Add(E3B4A81A);
		grCauHinhKhac.Controls.Add(F59F03B2);
		grCauHinhKhac.Controls.Add(label23);
		grCauHinhKhac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		grCauHinhKhac.Location = new System.Drawing.Point(580, 332);
		grCauHinhKhac.Name = "grCauHinhKhac";
		grCauHinhKhac.Size = new System.Drawing.Size(470, 75);
		grCauHinhKhac.TabIndex = 38;
		grCauHinhKhac.TabStop = false;
		grCauHinhKhac.Text = "Cấu hình khác";
		lblSelectBackupDB.AutoSize = true;
		lblSelectBackupDB.Location = new System.Drawing.Point(351, 50);
		lblSelectBackupDB.Name = "lblSelectBackupDB";
		lblSelectBackupDB.Size = new System.Drawing.Size(42, 16);
		lblSelectBackupDB.TabIndex = 153;
		lblSelectBackupDB.TabStop = true;
		lblSelectBackupDB.Text = "Select";
		lblSelectBackupDB.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblSelectBackupDB_LinkClicked);
		D4B78B1F.AutoSize = true;
		D4B78B1F.Cursor = System.Windows.Forms.Cursors.Hand;
		D4B78B1F.Location = new System.Drawing.Point(229, 49);
		D4B78B1F.Name = "ckbBackupDB";
		D4B78B1F.Size = new System.Drawing.Size(127, 20);
		D4B78B1F.TabIndex = 152;
		D4B78B1F.Text = "Backup Database ";
		D4B78B1F.UseVisualStyleBackColor = true;
		D4B78B1F.CheckedChanged += new System.EventHandler(F52BD216);
		E3B4A81A.AutoSize = true;
		E3B4A81A.Cursor = System.Windows.Forms.Cursors.Hand;
		E3B4A81A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E3B4A81A.Location = new System.Drawing.Point(32, 49);
		E3B4A81A.Name = "ckbLuuTrangThai";
		E3B4A81A.Size = new System.Drawing.Size(184, 20);
		E3B4A81A.TabIndex = 157;
		E3B4A81A.Text = "Lưu dư\u0303 liê\u0323u cô\u0323t [Tra\u0323ng tha\u0301i]";
		E3B4A81A.UseVisualStyleBackColor = true;
		F59F03B2.Cursor = System.Windows.Forms.Cursors.Hand;
		F59F03B2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		F59F03B2.FormattingEnabled = true;
		F59F03B2.Location = new System.Drawing.Point(229, 19);
		F59F03B2.Name = "cbbTypePhanBietMau";
		F59F03B2.Size = new System.Drawing.Size(161, 24);
		F59F03B2.TabIndex = 34;
		label23.AutoSize = true;
		label23.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label23.Location = new System.Drawing.Point(29, 22);
		label23.Name = "label23";
		label23.Size = new System.Drawing.Size(194, 16);
		label23.TabIndex = 33;
		label23.Text = "Phân biệt [Tình trạng tài khoản]:";
		plVitech.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plVitech.Controls.Add(D234DA88);
		plVitech.Controls.Add(radioButton9);
		plVitech.Controls.Add(radioButton10);
		plVitech.Controls.Add(BB0E1F3C);
		plVitech.Controls.Add(BC03D30B);
		plVitech.Controls.Add(label42);
		plVitech.Controls.Add(nudLuongPerIPVitech);
		plVitech.Controls.Add(C6242327);
		plVitech.Controls.Add(txtApiVitech);
		plVitech.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plVitech.Location = new System.Drawing.Point(11, 909);
		plVitech.Name = "plVitech";
		plVitech.Size = new System.Drawing.Size(266, 170);
		plVitech.TabIndex = 151;
		plVitech.Visible = false;
		D234DA88.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D234DA88.Location = new System.Drawing.Point(6, 71);
		D234DA88.Name = "txtListProxyVitech";
		D234DA88.Size = new System.Drawing.Size(255, 68);
		D234DA88.TabIndex = 144;
		D234DA88.Text = "";
		D234DA88.WordWrap = false;
		D234DA88.TextChanged += new System.EventHandler(D234DA88_TextChanged);
		radioButton9.AutoSize = true;
		radioButton9.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton9.Enabled = false;
		radioButton9.Location = new System.Drawing.Point(137, 28);
		radioButton9.Name = "radioButton9";
		radioButton9.Size = new System.Drawing.Size(59, 20);
		radioButton9.TabIndex = 82;
		radioButton9.Text = "Sock5";
		radioButton9.UseVisualStyleBackColor = true;
		radioButton10.AutoSize = true;
		radioButton10.Checked = true;
		radioButton10.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton10.Location = new System.Drawing.Point(74, 28);
		radioButton10.Name = "radioButton10";
		radioButton10.Size = new System.Drawing.Size(48, 20);
		radioButton10.TabIndex = 82;
		radioButton10.TabStop = true;
		radioButton10.Text = "Http";
		radioButton10.UseVisualStyleBackColor = true;
		BB0E1F3C.AutoSize = true;
		BB0E1F3C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BB0E1F3C.Location = new System.Drawing.Point(3, 28);
		BB0E1F3C.Name = "label40";
		BB0E1F3C.Size = new System.Drawing.Size(70, 16);
		BB0E1F3C.TabIndex = 79;
		BB0E1F3C.Text = "Loại Proxy:";
		BC03D30B.AutoSize = true;
		BC03D30B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BC03D30B.Location = new System.Drawing.Point(3, 50);
		BC03D30B.Name = "label41";
		BC03D30B.Size = new System.Drawing.Size(97, 16);
		BC03D30B.TabIndex = 79;
		BC03D30B.Text = "Nhập Proxy (0):";
		label42.AutoSize = true;
		label42.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label42.Location = new System.Drawing.Point(5, 143);
		label42.Name = "label42";
		label42.Size = new System.Drawing.Size(78, 16);
		label42.TabIndex = 139;
		label42.Text = "Số luồng/IP:";
		nudLuongPerIPVitech.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudLuongPerIPVitech.Location = new System.Drawing.Point(90, 142);
		nudLuongPerIPVitech.Name = "nudLuongPerIPVitech";
		nudLuongPerIPVitech.Size = new System.Drawing.Size(67, 23);
		nudLuongPerIPVitech.TabIndex = 140;
		nudLuongPerIPVitech.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		C6242327.AutoSize = true;
		C6242327.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C6242327.Location = new System.Drawing.Point(3, 5);
		C6242327.Name = "label46";
		C6242327.Size = new System.Drawing.Size(55, 16);
		C6242327.TabIndex = 79;
		C6242327.Text = "API Key:";
		txtApiVitech.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		txtApiVitech.ForeColor = System.Drawing.Color.Black;
		txtApiVitech.Location = new System.Drawing.Point(74, 2);
		txtApiVitech.Name = "txtApiVitech";
		txtApiVitech.Size = new System.Drawing.Size(187, 23);
		txtApiVitech.TabIndex = 81;
		cbbHostpot.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbHostpot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbHostpot.Enabled = false;
		cbbHostpot.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		cbbHostpot.ForeColor = System.Drawing.Color.Black;
		cbbHostpot.FormattingEnabled = true;
		cbbHostpot.Items.AddRange(new object[2] { "Chi\u0309 trong quô\u0301c gia đang cho\u0323n", "Toa\u0300n bô\u0323 quô\u0301c gia" });
		cbbHostpot.Location = new System.Drawing.Point(1177, 563);
		cbbHostpot.Name = "cbbHostpot";
		cbbHostpot.Size = new System.Drawing.Size(229, 24);
		cbbHostpot.TabIndex = 144;
		C786EA89.AutoSize = true;
		C786EA89.Cursor = System.Windows.Forms.Cursors.Hand;
		C786EA89.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C786EA89.Location = new System.Drawing.Point(37, 381);
		C786EA89.Name = "ckbMysqlServer";
		C786EA89.Size = new System.Drawing.Size(110, 20);
		C786EA89.TabIndex = 112;
		C786EA89.Text = "MySQL server:";
		C786EA89.UseVisualStyleBackColor = true;
		C786EA89.CheckedChanged += new System.EventHandler(D991008C);
		rbVitech.AutoSize = true;
		rbVitech.Cursor = System.Windows.Forms.Cursors.Hand;
		rbVitech.Enabled = false;
		rbVitech.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbVitech.Location = new System.Drawing.Point(11, 885);
		rbVitech.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbVitech.Name = "rbVitech";
		rbVitech.Size = new System.Drawing.Size(145, 20);
		rbVitech.TabIndex = 150;
		rbVitech.Text = "VitechCheap(Sắp có)";
		rbVitech.UseVisualStyleBackColor = true;
		rbVitech.Visible = false;
		BB893DAC.BackColor = System.Drawing.Color.White;
		BB893DAC.BorderRadius = 0;
		BB893DAC.BottomSahddow = true;
		BB893DAC.color = System.Drawing.Color.SaddleBrown;
		BB893DAC.Controls.Add(pnlHeader);
		BB893DAC.Dock = System.Windows.Forms.DockStyle.Top;
		BB893DAC.LeftSahddow = false;
		BB893DAC.Location = new System.Drawing.Point(0, 0);
		BB893DAC.Name = "bunifuCards2";
		BB893DAC.RightSahddow = true;
		BB893DAC.ShadowDepth = 20;
		BB893DAC.Size = new System.Drawing.Size(1057, 37);
		BB893DAC.TabIndex = 40;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(C73F4A3B);
		pnlHeader.Controls.Add(EAB42E91);
		pnlHeader.Controls.Add(C21A6B80);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(1057, 31);
		pnlHeader.TabIndex = 9;
		C73F4A3B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C73F4A3B.Cursor = System.Windows.Forms.Cursors.Hand;
		C73F4A3B.FlatAppearance.BorderSize = 0;
		C73F4A3B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C73F4A3B.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C73F4A3B.ForeColor = System.Drawing.Color.White;
		C73F4A3B.Image = (System.Drawing.Image)resources.GetObject("button2.Image");
		C73F4A3B.Location = new System.Drawing.Point(1026, 1);
		C73F4A3B.Name = "button2";
		C73F4A3B.Size = new System.Drawing.Size(30, 30);
		C73F4A3B.TabIndex = 77;
		C73F4A3B.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C73F4A3B.UseVisualStyleBackColor = true;
		C73F4A3B.Click += new System.EventHandler(btnCancel_Click);
		EAB42E91.Cursor = System.Windows.Forms.Cursors.Default;
		EAB42E91.Image = B912121A.D7043492;
		EAB42E91.Location = new System.Drawing.Point(3, 2);
		EAB42E91.Name = "pictureBox1";
		EAB42E91.Size = new System.Drawing.Size(34, 27);
		EAB42E91.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		EAB42E91.TabIndex = 76;
		EAB42E91.TabStop = false;
		EAB42E91.Click += new System.EventHandler(EAB42E91_Click);
		C21A6B80.BackColor = System.Drawing.Color.Transparent;
		C21A6B80.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C21A6B80.Dock = System.Windows.Forms.DockStyle.Fill;
		C21A6B80.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C21A6B80.ForeColor = System.Drawing.Color.Black;
		C21A6B80.Location = new System.Drawing.Point(0, 0);
		C21A6B80.Name = "bunifuCustomLabel1";
		C21A6B80.Size = new System.Drawing.Size(1057, 31);
		C21A6B80.TabIndex = 12;
		C21A6B80.Text = "Câ\u0301u hi\u0300nh chung";
		C21A6B80.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(580, 479);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 20;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(label12);
		panel2.Controls.Add(textBox1);
		panel2.Enabled = false;
		panel2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		panel2.Location = new System.Drawing.Point(1176, 475);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(232, 30);
		panel2.TabIndex = 142;
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label12.Location = new System.Drawing.Point(3, 5);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(75, 16);
		label12.TabIndex = 82;
		label12.Text = "Đường dẫn:";
		textBox1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		textBox1.ForeColor = System.Drawing.Color.Black;
		textBox1.Location = new System.Drawing.Point(87, 2);
		textBox1.Name = "textBox1";
		textBox1.Size = new System.Drawing.Size(142, 23);
		textBox1.TabIndex = 83;
		btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(483, 479);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 19;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(F71D5CAD);
		plNordVPN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plNordVPN.Controls.Add(label14);
		plNordVPN.Controls.Add(CF8CD485);
		plNordVPN.Enabled = false;
		plNordVPN.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plNordVPN.Location = new System.Drawing.Point(1176, 475);
		plNordVPN.Name = "plNordVPN";
		plNordVPN.Size = new System.Drawing.Size(232, 30);
		plNordVPN.TabIndex = 142;
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label14.Location = new System.Drawing.Point(3, 5);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(75, 16);
		label14.TabIndex = 82;
		label14.Text = "Đường dẫn:";
		CF8CD485.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		CF8CD485.ForeColor = System.Drawing.Color.Black;
		CF8CD485.Location = new System.Drawing.Point(87, 2);
		CF8CD485.Name = "txtNordVPN";
		CF8CD485.Size = new System.Drawing.Size(142, 23);
		CF8CD485.TabIndex = 83;
		A433790C.Cursor = System.Windows.Forms.Cursors.Hand;
		A433790C.Enabled = false;
		A433790C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A433790C.ForeColor = System.Drawing.Color.Black;
		A433790C.Location = new System.Drawing.Point(1263, 508);
		A433790C.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		A433790C.Name = "btnSSH";
		A433790C.Size = new System.Drawing.Size(106, 26);
		A433790C.TabIndex = 130;
		A433790C.Text = "Nhập IP SSH";
		A433790C.UseVisualStyleBackColor = true;
		A433790C.Click += new System.EventHandler(A433790C_Click);
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Enabled = false;
		radioButton4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		radioButton4.Location = new System.Drawing.Point(1162, 426);
		radioButton4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(130, 20);
		radioButton4.TabIndex = 133;
		radioButton4.Text = "Đổi IP ExpressVPN";
		radioButton4.UseVisualStyleBackColor = true;
		rbHotspot.AutoSize = true;
		rbHotspot.Enabled = false;
		rbHotspot.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbHotspot.Location = new System.Drawing.Point(1162, 539);
		rbHotspot.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbHotspot.Name = "rbHotspot";
		rbHotspot.Size = new System.Drawing.Size(145, 20);
		rbHotspot.TabIndex = 135;
		rbHotspot.Text = "Đổi IP Hotspot Shield";
		rbHotspot.UseVisualStyleBackColor = true;
		C38EA803.AutoSize = true;
		C38EA803.Cursor = System.Windows.Forms.Cursors.Hand;
		C38EA803.Enabled = false;
		C38EA803.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C38EA803.Location = new System.Drawing.Point(1162, 511);
		C38EA803.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		C38EA803.Name = "radioButton5";
		C38EA803.Size = new System.Drawing.Size(87, 20);
		C38EA803.TabIndex = 132;
		C38EA803.Text = "Đổi IP SSH";
		C38EA803.UseVisualStyleBackColor = true;
		EDBFA922.AutoSize = true;
		EDBFA922.Enabled = false;
		EDBFA922.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		EDBFA922.Location = new System.Drawing.Point(1162, 451);
		EDBFA922.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		EDBFA922.Name = "rbNordVPN";
		EDBFA922.Size = new System.Drawing.Size(113, 20);
		EDBFA922.TabIndex = 134;
		EDBFA922.Text = "Đổi IP NordVPN";
		EDBFA922.UseVisualStyleBackColor = true;
		EDBFA922.CheckedChanged += new System.EventHandler(EE91580A);
		B48F5CAF.AutoSize = true;
		B48F5CAF.Cursor = System.Windows.Forms.Cursors.Hand;
		B48F5CAF.Enabled = false;
		B48F5CAF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B48F5CAF.Location = new System.Drawing.Point(1162, 539);
		B48F5CAF.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		B48F5CAF.Name = "radioButton2";
		B48F5CAF.Size = new System.Drawing.Size(145, 20);
		B48F5CAF.TabIndex = 135;
		B48F5CAF.Text = "Đổi IP Hotspot Shield";
		B48F5CAF.UseVisualStyleBackColor = true;
		rbSSH.AutoSize = true;
		rbSSH.Enabled = false;
		rbSSH.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbSSH.Location = new System.Drawing.Point(1162, 511);
		rbSSH.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbSSH.Name = "rbSSH";
		rbSSH.Size = new System.Drawing.Size(87, 20);
		rbSSH.TabIndex = 132;
		rbSSH.Text = "Đổi IP SSH";
		rbSSH.UseVisualStyleBackColor = true;
		radioButton3.AutoSize = true;
		radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton3.Enabled = false;
		radioButton3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		radioButton3.Location = new System.Drawing.Point(1162, 451);
		radioButton3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		radioButton3.Name = "radioButton3";
		radioButton3.Size = new System.Drawing.Size(113, 20);
		radioButton3.TabIndex = 134;
		radioButton3.Text = "Đổi IP NordVPN";
		radioButton3.UseVisualStyleBackColor = true;
		radioButton3.CheckedChanged += new System.EventHandler(EE91580A);
		rbExpressVPN.AutoSize = true;
		rbExpressVPN.Enabled = false;
		rbExpressVPN.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		rbExpressVPN.Location = new System.Drawing.Point(1162, 426);
		rbExpressVPN.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		rbExpressVPN.Name = "rbExpressVPN";
		rbExpressVPN.Size = new System.Drawing.Size(130, 20);
		rbExpressVPN.TabIndex = 133;
		rbExpressVPN.Text = "Đổi IP ExpressVPN";
		rbExpressVPN.UseVisualStyleBackColor = true;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = C21A6B80;
		bunifuDragControl_0.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1059, 522);
		base.Controls.Add(EF295226);
		base.Controls.Add(bunifuCards1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhChung";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fCauHinhChung_Load);
		((System.ComponentModel.ISupportInitialize)nudInteractThread).EndInit();
		((System.ComponentModel.ISupportInitialize)nudHideThread).EndInit();
		EF295226.ResumeLayout(false);
		EF295226.PerformLayout();
		grCauHinhChrome.ResumeLayout(false);
		grCauHinhChrome.PerformLayout();
		ACA2E389.ResumeLayout(false);
		ACA2E389.PerformLayout();
		plGpmLogin.ResumeLayout(false);
		plGpmLogin.PerformLayout();
		plGologin.ResumeLayout(false);
		plGologin.PerformLayout();
		EA28EBA0.ResumeLayout(false);
		EA28EBA0.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayOpenChromeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayOpenChromeFrom).EndInit();
		plDelayCloseChrome.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)E99F4C8A).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayCloseChromeFrom).EndInit();
		plSapXepCuaSoChrome.ResumeLayout(false);
		plSapXepCuaSoChrome.PerformLayout();
		((System.ComponentModel.ISupportInitialize)F292F988).EndInit();
		AE1101A6.ResumeLayout(false);
		AE1101A6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).EndInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).EndInit();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		plUsePortable.ResumeLayout(false);
		plUsePortable.PerformLayout();
		F833F53D.ResumeLayout(false);
		F833F53D.PerformLayout();
		groupBox3.ResumeLayout(false);
		groupBox3.PerformLayout();
		EA0BE88D.ResumeLayout(false);
		EE0475AD.ResumeLayout(false);
		B23D69A3.ResumeLayout(false);
		B23D69A3.PerformLayout();
		plTuyChonProxy.ResumeLayout(false);
		plTuyChonProxy.PerformLayout();
		tabDcom.ResumeLayout(false);
		F696879D.ResumeLayout(false);
		F696879D.PerformLayout();
		tabXProxy.ResumeLayout(false);
		plXproxy.ResumeLayout(false);
		plXproxy.PerformLayout();
		((System.ComponentModel.ISupportInitialize)EE3BEE86).EndInit();
		tabObcProxy.ResumeLayout(false);
		A71BC601.ResumeLayout(false);
		A71BC601.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPObcProxy).EndInit();
		tabMinProxy.ResumeLayout(false);
		E48B9E2A.ResumeLayout(false);
		E48B9E2A.PerformLayout();
		plTypeProxy.ResumeLayout(false);
		plTypeProxy.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPMinProxy).EndInit();
		F63A6638.ResumeLayout(false);
		F63A6638.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIP).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayCheckIP).EndInit();
		DD195421.ResumeLayout(false);
		DD195421.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D787C08C).EndInit();
		grCauHinhChung.ResumeLayout(false);
		grCauHinhChung.PerformLayout();
		B380BEAA.ResumeLayout(false);
		B380BEAA.PerformLayout();
		grEmailConfigs.ResumeLayout(false);
		grEmailConfigs.PerformLayout();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		E1BD762C.ResumeLayout(false);
		E1BD762C.PerformLayout();
		F7382618.ResumeLayout(false);
		F7382618.PerformLayout();
		C5BC2026.ResumeLayout(false);
		C5BC2026.PerformLayout();
		grCauHinhKhac.ResumeLayout(false);
		grCauHinhKhac.PerformLayout();
		plVitech.ResumeLayout(false);
		plVitech.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLuongPerIPVitech).EndInit();
		BB893DAC.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)EAB42E91).EndInit();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		plNordVPN.ResumeLayout(false);
		plNordVPN.PerformLayout();
		ResumeLayout(false);
	}
}
