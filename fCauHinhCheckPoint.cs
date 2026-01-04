using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhCheckPoint : Form
{
	internal static bool E904B6B8;

	internal List<string> list_0 = new List<string>();

	internal List<string> list_1 = new List<string>();

	internal List<string> list_2 = new List<string>();

	internal IContainer A5B61AA6 = null;

	internal BunifuDragControl E63FAA0D;

	internal BunifuDragControl D8ABAE9B;

	internal Panel C025E9B2;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards D335B710;

	internal Panel BCA2FD27;

	internal Button button1;

	internal PictureBox F288E51B;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ABA49B0D;

	internal TextBox txtImage;

	internal CheckBox ckbImage;

	internal CheckBox A01AC21A;

	internal Panel plPhone;

	internal NumericUpDown nudTime;

	internal Label B02427AC;

	internal BackgroundWorker AD878608;

	internal Panel CF23519F;

	internal RadioButton rbWeb;

	internal RadioButton rbFolder;

	internal Panel plCaptcha;

	internal ComboBox CC3BFD0B;

	internal TextBox B5AA4084;

	internal Panel plServiceId;

	internal TextBox txtServiceId;

	internal Label CBAED80C;

	internal ComboBox A101CFB8;

	internal TextBox C2AB2C24;

	internal CheckBox C8A1B135;

	internal LinkLabel E320F130;

	internal Label label3;

	internal GroupBox C19AED9F;

	internal RadioButton rbPassTuDat;

	internal RadioButton E1B8188B;

	internal TextBox txtPass;

	internal GroupBox grCheckpoint282;

	internal Button DC940209;

	internal NumericUpDown nudLimitCountGetPhone;

	internal Label EBA1671A;

	internal Label E614D63A;

	internal NumericUpDown A197A215;

	internal CheckBox F13C1E2F;

	internal Panel plMail;

	internal Button A1BBF5AE;

	internal ComboBox CC0C61A5;

	internal Label label7;

	internal CheckBox ckbBackupAnh;

	internal CheckBox ckbChangeMD5;

	internal ComboBox FD9AC98B;

	internal CheckBox ckbDoiNgonNguSauKhiUnlock;

	internal Button FD1E229B;

	internal LinkLabel linkLabel2;

	internal CheckBox ckbXoaMailCu;

	internal TextBox txtLanguage;

	internal ComboBox E03F03AF;

	internal Button A1819E12;

	internal Panel plNhapSdt;

	internal RichTextBox A09540AC;

	internal Label lblSdt;

	internal CheckBox ckbSwitch282To956;

	internal CheckBox ckbDeleteContact;

	internal CheckBox ckbSkipRecaptcha;

	internal Panel plXuatLink956;

	internal Button C987A2A9;

	internal TextBox txtFolderLink956;

	internal NumericUpDown nudCountLink956;

	internal Label label9;

	internal Label A4BC312C;

	internal CheckBox ckbXuatLink956;

	internal TextBox txtCaptcha_4;

	internal Label B6180A14;

	internal Button button5;

	public fCauHinhCheckPoint(string string_0 = "")
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		E904B6B8 = false;
		grCheckpoint282.Enabled = string_0.Contains("282");
		ckbDeleteContact.Visible = string_0.Contains("956");
	}

	private void FF17471D(object sender, EventArgs e)
	{
		DB135306();
		method_0();
		try
		{
			if (GClass21.smethod_0("configCheckpoint").method_4("typePass", 1) == 0)
			{
				rbPassTuDat.Checked = true;
			}
			else
			{
				E1B8188B.Checked = true;
			}
			txtPass.Text = GClass21.smethod_0("configCheckpoint").method_1("txtPass");
			ABA49B0D.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbCaptcha");
			ckbSkipRecaptcha.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbSkipRecaptcha");
			int num = GClass21.smethod_0("configCheckpoint").method_4("typeCaptcha", 8);
			if (num == 4)
			{
				num = 8;
			}
			try
			{
				CC3BFD0B.SelectedValue = num.ToString();
			}
			catch
			{
			}
			txtCaptcha_4.Text = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_4");
			B5AA4084.Text = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + num);
			if (B5AA4084.Text == "")
			{
				switch (num)
				{
				case 2:
					B5AA4084.Text = GClass21.smethod_0("configCheckpoint").method_1("txtAnyCaptcha");
					break;
				case 0:
					B5AA4084.Text = GClass21.smethod_0("configCheckpoint").method_1("txt2Captcha");
					break;
				}
			}
			ckbSwitch282To956.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbSwitch282To956");
			A01AC21A.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbPhone");
			int num2 = GClass21.smethod_0("configCheckpoint").method_4("typeSim");
			try
			{
				A101CFB8.SelectedValue = num2.ToString();
			}
			catch
			{
			}
			C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num2);
			if (C2AB2C24.Text == "")
			{
				switch (num2)
				{
				case 0:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtAhaSim");
					break;
				case 2:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtSimCode");
					break;
				case 4:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtPrimeOtp");
					break;
				case 6:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtOtpfb");
					break;
				case 8:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtViotp");
					break;
				case 9:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtOtpTextnow");
					break;
				case 10:
					C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtTempCode");
					break;
				}
			}
			txtServiceId.Text = GClass21.smethod_0("configCheckpoint").method_1("txtServiceId", "fb_tn");
			nudTime.Value = GClass21.smethod_0("configCheckpoint").method_4("nudTime", 120);
			nudLimitCountGetPhone.Value = GClass21.smethod_0("configCheckpoint").method_4("nudLimitCountGetPhone", 3);
			A197A215.Value = GClass21.smethod_0("configCheckpoint").method_4("nudLimitTimeGetPhone", 100);
			C8A1B135.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbLanguage");
			txtLanguage.Text = GClass21.smethod_0("configCheckpoint").method_1("txtLanguage", "en_US,th_TH,my_MM");
			ckbDoiNgonNguSauKhiUnlock.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbDoiNgonNguSauKhiUnlock");
			FD9AC98B.Text = GClass21.smethod_0("configCheckpoint").method_1("cbbLanguageSauKhiUnlock", "en_US");
			A09540AC.Text = GClass21.smethod_0("configCheckpoint").method_1("txtSdt");
			F13C1E2F.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbAddMail");
			CC0C61A5.SelectedIndex = GClass21.smethod_0("configCheckpoint").method_4("cbbTypeMail");
			list_0 = GClass21.smethod_0("configCheckpoint").method_3("lstHotmail");
			list_1 = GClass21.smethod_0("configCheckpoint").method_3("lstMailDomain");
			list_2 = GClass21.smethod_0("configCheckpoint").method_3("lstDomain");
			ckbImage.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbImage");
			ckbBackupAnh.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbBackupAnh");
			ckbChangeMD5.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbChangeMD5");
			if (GClass21.smethod_0("configCheckpoint").method_4("typeImage") == 0)
			{
				rbFolder.Checked = true;
			}
			else
			{
				rbWeb.Checked = true;
			}
			txtImage.Text = GClass21.smethod_0("configCheckpoint").method_1("txtImage");
			E03F03AF.Text = GClass21.smethod_0("configCheckpoint").method_1("txtImageUrl", "https://thispersondoesnotexist.com/");
			ckbDeleteContact.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbDeleteContact");
			ckbXuatLink956.Checked = GClass21.smethod_0("configCheckpoint").method_5("ckbXuatLink956");
			nudCountLink956.Value = GClass21.smethod_0("configCheckpoint").method_4("nudCountLink956", 1);
			txtFolderLink956.Text = GClass21.smethod_0("configCheckpoint").method_1("txtFolderLink956");
		}
		catch
		{
		}
		CBA71EBD();
	}

	private void DB135306()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "https://2captcha.com/");
		dictionary.Add("8", "https://capsolver.com/");
		CC3BFD0B.DataSource = new BindingSource(dictionary, null);
		CC3BFD0B.DisplayMember = "Value";
		CC3BFD0B.ValueMember = "Key";
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("36", "https://usotp.xyz/");
		dictionary.Add("62", "https://sms.dichvummo.org/ -> https://globalotp.org/");
		dictionary.Add("59", "https://muasms.com/");
		dictionary.Add("56", "https://random-otp.io.vn/");
		if (E638E032.bool_0)
		{
			dictionary.Add("50", "http://mthgroup.vn");
		}
		dictionary.Add("12", "https://winmail.shop/");
		dictionary.Add("45", "https://winmail.shop/ RU");
		dictionary.Add("30", "https://ironsim.com/ VN");
		dictionary.Add("41", "https://ironsim.com/ US");
		dictionary.Add("54", "https://ironsim.com/ Canada");
		dictionary.Add("17", "https://2ndline.pro/");
		dictionary.Add("19", "http://hcotp.com/");
		dictionary.Add("13", "https://sim24.cc/ -> https://funotp.com/");
		dictionary.Add("52", "https://sim24.cc/ US -> https://funotp.com/ US");
		dictionary.Add("14", "https://codetext247.com/");
		dictionary.Add("2", "http://chothuesimcode.com/ -> https://chaycodeso3.com/");
		dictionary.Add("8", "https://viotp.com/");
		dictionary.Add("48", "https://otptextnow.com/ 500đ");
		dictionary.Add("9", "https://otptextnow.com/");
		dictionary.Add("32", "https://thuesim.app/");
		dictionary.Add("23", "https://codeotp.site/");
		dictionary.Add("16", "https://otp282.com/");
		dictionary.Add("53", "https://fastsim.online/");
		A101CFB8.DataSource = new BindingSource(dictionary, null);
		A101CFB8.DisplayMember = "Value";
		A101CFB8.ValueMember = "Key";
	}

	private void EA88AF91(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			int num = 0;
			if (E1B8188B.Checked)
			{
				num = 1;
			}
			GClass21.smethod_0("configCheckpoint").method_6("typePass", num);
			GClass21.smethod_0("configCheckpoint").method_6("txtPass", txtPass.Text);
			GClass21.smethod_0("configCheckpoint").method_6("ckbCaptcha", ABA49B0D.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("ckbSkipRecaptcha", ckbSkipRecaptcha.Checked);
			int num2 = 0;
			try
			{
				num2 = Convert.ToInt32(CC3BFD0B.SelectedValue);
			}
			catch (Exception)
			{
			}
			GClass21.smethod_0("configCheckpoint").method_6("typeCaptcha", num2);
			GClass21.smethod_0("configCheckpoint").method_6("txtCaptcha_4", txtCaptcha_4.Text);
			GClass21.smethod_0("configCheckpoint").method_6("txtCaptcha_" + num2, B5AA4084.Text);
			GClass21.smethod_0("configCheckpoint").method_6("ckbSwitch282To956", ckbSwitch282To956.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("ckbPhone", A01AC21A.Checked);
			int num3 = 0;
			try
			{
				num3 = Convert.ToInt32(A101CFB8.SelectedValue);
			}
			catch
			{
			}
			GClass21.smethod_0("configCheckpoint").method_6("typeSim", num3);
			GClass21.smethod_0("configCheckpoint").method_6("txtApiPhone_" + num3, C2AB2C24.Text);
			GClass21.smethod_0("configCheckpoint").method_6("txtServiceId", txtServiceId.Text);
			GClass21.smethod_0("configCheckpoint").method_6("nudTime", nudTime.Value);
			GClass21.smethod_0("configCheckpoint").method_6("nudLimitCountGetPhone", nudLimitCountGetPhone.Value);
			GClass21.smethod_0("configCheckpoint").method_6("nudLimitTimeGetPhone", A197A215.Value);
			GClass21.smethod_0("configCheckpoint").method_6("ckbLanguage", C8A1B135.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("txtLanguage", txtLanguage.Text);
			GClass21.smethod_0("configCheckpoint").method_6("ckbDoiNgonNguSauKhiUnlock", ckbDoiNgonNguSauKhiUnlock.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("cbbLanguageSauKhiUnlock", FD9AC98B.Text.Split('|')[0]);
			GClass21.smethod_0("configCheckpoint").method_6("txtSdt", A09540AC.Text);
			GClass21.smethod_0("configCheckpoint").method_6("ckbAddMail", F13C1E2F.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("cbbTypeMail", CC0C61A5.SelectedIndex);
			GClass21.smethod_0("configCheckpoint").method_7("lstHotmail", list_0);
			GClass21.smethod_0("configCheckpoint").method_7("lstMailDomain", list_1);
			GClass21.smethod_0("configCheckpoint").method_7("lstDomain", list_2);
			GClass21.smethod_0("configCheckpoint").method_6("ckbImage", ckbImage.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("ckbBackupAnh", ckbBackupAnh.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("ckbChangeMD5", ckbChangeMD5.Checked);
			int num4 = 0;
			if (rbWeb.Checked)
			{
				num4 = 1;
			}
			GClass21.smethod_0("configCheckpoint").method_6("typeImage", num4);
			GClass21.smethod_0("configCheckpoint").method_6("txtImage", txtImage.Text);
			GClass21.smethod_0("configCheckpoint").method_6("txtImageUrl", E03F03AF.Text);
			GClass21.smethod_0("configCheckpoint").method_6("ckbXuatLink956", ckbXuatLink956.Checked);
			GClass21.smethod_0("configCheckpoint").method_6("nudCountLink956", nudCountLink956.Value);
			GClass21.smethod_0("configCheckpoint").method_6("txtFolderLink956", txtFolderLink956.Text);
			GClass21.smethod_2("configCheckpoint");
			E904B6B8 = true;
			GClass21.smethod_0("configCheckpoint").method_6("ckbDeleteContact", ckbDeleteContact.Checked);
			Close();
		}
		catch
		{
			GClass24.A83252B5("Vui lòng thử lại sau!", 2);
		}
	}

	private void CBA71EBD()
	{
		E1064881(null, null);
		A01AC21A_CheckedChanged(null, null);
		B48A148B(null, null);
		B128069E(null, null);
		rbWeb_CheckedChanged(null, null);
		E235B504(null, null);
		F13C1E2F_CheckedChanged(null, null);
		method_1();
		ckbDoiNgonNguSauKhiUnlock_CheckedChanged(null, null);
		A101CFB8_SelectedIndexChanged(null, null);
		ED9E2FA2(null, null);
		ckbXuatLink956_CheckedChanged(null, null);
	}

	private void method_1()
	{
		switch (CC0C61A5.SelectedIndex)
		{
		case 0:
			GClass6.smethod_54(A1BBF5AE, list_0.Count);
			break;
		case 1:
			GClass6.smethod_54(A1BBF5AE, list_1.Count);
			break;
		case 2:
			GClass6.smethod_54(A1BBF5AE, list_2.Count);
			break;
		}
	}

	private void A61CCAAA(object sender, EventArgs e)
	{
		Close();
	}

	private void BE0CBA97(object sender, PaintEventArgs e)
	{
		if (C025E9B2.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, C025E9B2.ClientSize.Width - num, C025E9B2.ClientSize.Height - num));
		}
	}

	private void E1064881(object sender, EventArgs e)
	{
		plCaptcha.Enabled = ABA49B0D.Checked;
	}

	private void A01AC21A_CheckedChanged(object sender, EventArgs e)
	{
		plPhone.Enabled = A01AC21A.Checked;
	}

	private void B48A148B(object sender, EventArgs e)
	{
		CF23519F.Enabled = ckbImage.Checked;
	}

	private void B128069E(object sender, EventArgs e)
	{
		txtImage.Enabled = rbFolder.Checked;
	}

	private void CC3BFD0B_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			B5AA4084.Text = GClass21.smethod_0("configCheckpoint").method_1("txtCaptcha_" + CC3BFD0B.SelectedValue.ToString());
		}
		catch
		{
		}
	}

	private void E320F130_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		string text = "https://minsoftware.vn/tong-hop-ma-danh-sach-ngon-ngu-giai-checkpoint282-facebook/#4_Doi_ngon_ngu_khi_giai";
		try
		{
			Process.Start("chrome.exe", text);
		}
		catch
		{
			Process.Start(text);
		}
	}

	private void E235B504(object sender, EventArgs e)
	{
		txtLanguage.Enabled = C8A1B135.Checked;
	}

	private void A101CFB8_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = "0";
		try
		{
			text = A101CFB8.SelectedValue.ToString();
		}
		catch (Exception)
		{
		}
		C2AB2C24.Text = GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + text);
		plServiceId.Visible = text == "10";
		plNhapSdt.Visible = text == "37" || text == "50";
	}

	private void A0A5032B(object sender, EventArgs e)
	{
		txtPass.Enabled = rbPassTuDat.Checked;
	}

	private void DC940209_Click(object sender, EventArgs e)
	{
		string object_ = "Có thể sử dụng ký tự * để random 1 ký tự ngẫu nhiên!\r\nVí dụ: MIN****** => MINdfghta";
		GClass24.A83252B5(object_);
	}

	private void F13C1E2F_CheckedChanged(object sender, EventArgs e)
	{
		plMail.Enabled = F13C1E2F.Checked;
	}

	private void A1BBF5AE_Click(object sender, EventArgs e)
	{
		switch (CC0C61A5.SelectedIndex)
		{
		case 0:
		{
			fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_0, "Nhâ\u0323p danh sa\u0301ch hotmail (mail|pass mail)", "Danh sa\u0301ch mail|pass mail", "(Mô\u0303i nội dung 1 do\u0300ng)");
			GClass6.smethod_29(fNhapDuLieu4);
			list_0 = fNhapDuLieu4.list_0;
			GClass6.smethod_54(A1BBF5AE, list_0.Count);
			break;
		}
		case 1:
		{
			fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_1, "Nhâ\u0323p danh sa\u0301ch link mail domain", "Danh sa\u0301ch link mail domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
			GClass6.smethod_29(fNhapDuLieu4);
			list_1 = fNhapDuLieu4.list_0;
			GClass6.smethod_54(A1BBF5AE, list_1.Count);
			break;
		}
		case 2:
		{
			fNhapDuLieu1 fNhapDuLieu4 = new fNhapDuLieu1(list_2, "Nhâ\u0323p danh sa\u0301ch domain", "Danh sa\u0301ch domain", "(Mô\u0303i nội dung 1 do\u0300ng)");
			GClass6.smethod_29(fNhapDuLieu4);
			list_2 = fNhapDuLieu4.list_0;
			GClass6.smethod_54(A1BBF5AE, list_2.Count);
			break;
		}
		}
	}

	private void rbWeb_CheckedChanged(object sender, EventArgs e)
	{
		E03F03AF.Enabled = rbWeb.Checked;
	}

	private void CC0C61A5_SelectedIndexChanged(object sender, EventArgs e)
	{
		method_1();
	}

	private void ckbDoiNgonNguSauKhiUnlock_CheckedChanged(object sender, EventArgs e)
	{
		FD9AC98B.Enabled = ckbDoiNgonNguSauKhiUnlock.Checked;
	}

	private void FD1E229B_Click(object sender, EventArgs e)
	{
		int num = GClass21.smethod_0("configCheckpoint").method_4("typeSim");
		string object_ = GClass2.smethod_1(GClass21.smethod_0("configCheckpoint").method_4("typeSim"), GClass21.smethod_0("configCheckpoint").method_1("txtApiPhone_" + num), GClass21.smethod_0("configCheckpoint").method_4("nudLimitTimeGetPhone"), GClass21.smethod_0("configCheckpoint").method_1("txtServiceId"), GClass21.smethod_0("configCheckpoint").method_1("txtCustom").Split('*')[0]);
		GClass24.A83252B5(object_);
	}

	private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_73("https://s3-hcm5-r1.longvan.net/19425302-download.minsoftware.vn/download/MaxDownloadImage.zip");
	}

	private void ED81E8BC(object sender, EventArgs e)
	{
		string text = "";
		text = ((!(CC3BFD0B.Text == "https://capsolver.com/")) ? GClass6.smethod_0(CC3BFD0B.Text.ToString(), B5AA4084.Text.Trim()) : GClass6.smethod_0("https://www.capsolver.com", B5AA4084.Text.Trim()));
		GClass24.A83252B5(text);
	}

	private void ED9E2FA2(object sender, EventArgs e)
	{
		GClass6.D39C10A0(A09540AC, lblSdt);
	}

	private void C987A2A9_Click(object sender, EventArgs e)
	{
		string text = GClass6.smethod_33(txtFolderLink956.Text);
		if (text != "")
		{
			txtFolderLink956.Text = text;
		}
	}

	private void ckbXuatLink956_CheckedChanged(object sender, EventArgs e)
	{
		plXuatLink956.Enabled = ckbXuatLink956.Checked;
	}

	private void button5_Click(object sender, EventArgs e)
	{
		string object_ = GClass6.smethod_0("https://omocaptcha.com/", txtCaptcha_4.Text.Trim());
		GClass24.A83252B5(object_);
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && A5B61AA6 != null)
		{
			A5B61AA6.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		A5B61AA6 = new System.ComponentModel.Container();
		E63FAA0D = new Bunifu.Framework.UI.BunifuDragControl(A5B61AA6);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		D8ABAE9B = new Bunifu.Framework.UI.BunifuDragControl(A5B61AA6);
		BCA2FD27 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		F288E51B = new System.Windows.Forms.PictureBox();
		C025E9B2 = new System.Windows.Forms.Panel();
		plXuatLink956 = new System.Windows.Forms.Panel();
		C987A2A9 = new System.Windows.Forms.Button();
		txtFolderLink956 = new System.Windows.Forms.TextBox();
		nudCountLink956 = new System.Windows.Forms.NumericUpDown();
		label9 = new System.Windows.Forms.Label();
		A4BC312C = new System.Windows.Forms.Label();
		ckbXuatLink956 = new System.Windows.Forms.CheckBox();
		plNhapSdt = new System.Windows.Forms.Panel();
		A09540AC = new System.Windows.Forms.RichTextBox();
		lblSdt = new System.Windows.Forms.Label();
		C19AED9F = new System.Windows.Forms.GroupBox();
		DC940209 = new System.Windows.Forms.Button();
		rbPassTuDat = new System.Windows.Forms.RadioButton();
		E1B8188B = new System.Windows.Forms.RadioButton();
		txtPass = new System.Windows.Forms.TextBox();
		grCheckpoint282 = new System.Windows.Forms.GroupBox();
		linkLabel2 = new System.Windows.Forms.LinkLabel();
		FD9AC98B = new System.Windows.Forms.ComboBox();
		plPhone = new System.Windows.Forms.Panel();
		txtLanguage = new System.Windows.Forms.TextBox();
		C2AB2C24 = new System.Windows.Forms.TextBox();
		FD1E229B = new System.Windows.Forms.Button();
		E320F130 = new System.Windows.Forms.LinkLabel();
		plServiceId = new System.Windows.Forms.Panel();
		txtServiceId = new System.Windows.Forms.TextBox();
		CBAED80C = new System.Windows.Forms.Label();
		A197A215 = new System.Windows.Forms.NumericUpDown();
		nudLimitCountGetPhone = new System.Windows.Forms.NumericUpDown();
		nudTime = new System.Windows.Forms.NumericUpDown();
		E614D63A = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		EBA1671A = new System.Windows.Forms.Label();
		B02427AC = new System.Windows.Forms.Label();
		C8A1B135 = new System.Windows.Forms.CheckBox();
		A101CFB8 = new System.Windows.Forms.ComboBox();
		ckbSwitch282To956 = new System.Windows.Forms.CheckBox();
		A01AC21A = new System.Windows.Forms.CheckBox();
		F13C1E2F = new System.Windows.Forms.CheckBox();
		ckbImage = new System.Windows.Forms.CheckBox();
		plMail = new System.Windows.Forms.Panel();
		A1BBF5AE = new System.Windows.Forms.Button();
		CC0C61A5 = new System.Windows.Forms.ComboBox();
		label7 = new System.Windows.Forms.Label();
		CF23519F = new System.Windows.Forms.Panel();
		E03F03AF = new System.Windows.Forms.ComboBox();
		rbWeb = new System.Windows.Forms.RadioButton();
		rbFolder = new System.Windows.Forms.RadioButton();
		txtImage = new System.Windows.Forms.TextBox();
		ckbChangeMD5 = new System.Windows.Forms.CheckBox();
		ckbBackupAnh = new System.Windows.Forms.CheckBox();
		ckbDoiNgonNguSauKhiUnlock = new System.Windows.Forms.CheckBox();
		plCaptcha = new System.Windows.Forms.Panel();
		CC3BFD0B = new System.Windows.Forms.ComboBox();
		txtCaptcha_4 = new System.Windows.Forms.TextBox();
		B5AA4084 = new System.Windows.Forms.TextBox();
		ckbSkipRecaptcha = new System.Windows.Forms.CheckBox();
		B6180A14 = new System.Windows.Forms.Label();
		button5 = new System.Windows.Forms.Button();
		A1819E12 = new System.Windows.Forms.Button();
		ckbDeleteContact = new System.Windows.Forms.CheckBox();
		ABA49B0D = new System.Windows.Forms.CheckBox();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		D335B710 = new Bunifu.Framework.UI.BunifuCards();
		ckbXoaMailCu = new System.Windows.Forms.CheckBox();
		AD878608 = new System.ComponentModel.BackgroundWorker();
		BCA2FD27.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F288E51B).BeginInit();
		C025E9B2.SuspendLayout();
		plXuatLink956.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountLink956).BeginInit();
		plNhapSdt.SuspendLayout();
		C19AED9F.SuspendLayout();
		grCheckpoint282.SuspendLayout();
		plPhone.SuspendLayout();
		plServiceId.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A197A215).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudLimitCountGetPhone).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTime).BeginInit();
		plMail.SuspendLayout();
		CF23519F.SuspendLayout();
		plCaptcha.SuspendLayout();
		D335B710.SuspendLayout();
		SuspendLayout();
		E63FAA0D.Fixed = true;
		E63FAA0D.Horizontal = true;
		E63FAA0D.TargetControl = bunifuCustomLabel1;
		E63FAA0D.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(873, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Giải Checkpoint";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D8ABAE9B.Fixed = true;
		D8ABAE9B.Horizontal = true;
		D8ABAE9B.TargetControl = BCA2FD27;
		D8ABAE9B.Vertical = true;
		BCA2FD27.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		BCA2FD27.BackColor = System.Drawing.Color.White;
		BCA2FD27.Controls.Add(button1);
		BCA2FD27.Controls.Add(F288E51B);
		BCA2FD27.Controls.Add(bunifuCustomLabel1);
		BCA2FD27.Cursor = System.Windows.Forms.Cursors.SizeAll;
		BCA2FD27.Location = new System.Drawing.Point(0, 3);
		BCA2FD27.Name = "pnlHeader";
		BCA2FD27.Size = new System.Drawing.Size(873, 31);
		BCA2FD27.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = B912121A.ABAADE0C;
		button1.Location = new System.Drawing.Point(842, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(EA88AF91);
		F288E51B.Cursor = System.Windows.Forms.Cursors.Default;
		F288E51B.Image = B912121A.D7043492;
		F288E51B.Location = new System.Drawing.Point(3, 2);
		F288E51B.Name = "pictureBox1";
		F288E51B.Size = new System.Drawing.Size(34, 27);
		F288E51B.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		F288E51B.TabIndex = 76;
		F288E51B.TabStop = false;
		C025E9B2.BackColor = System.Drawing.Color.White;
		C025E9B2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C025E9B2.Controls.Add(plXuatLink956);
		C025E9B2.Controls.Add(ckbXuatLink956);
		C025E9B2.Controls.Add(plNhapSdt);
		C025E9B2.Controls.Add(C19AED9F);
		C025E9B2.Controls.Add(grCheckpoint282);
		C025E9B2.Controls.Add(plCaptcha);
		C025E9B2.Controls.Add(ckbDeleteContact);
		C025E9B2.Controls.Add(ABA49B0D);
		C025E9B2.Controls.Add(btnCancel);
		C025E9B2.Controls.Add(btnAdd);
		C025E9B2.Controls.Add(D335B710);
		C025E9B2.Controls.Add(ckbXoaMailCu);
		C025E9B2.Cursor = System.Windows.Forms.Cursors.Arrow;
		C025E9B2.Dock = System.Windows.Forms.DockStyle.Fill;
		C025E9B2.Location = new System.Drawing.Point(0, 0);
		C025E9B2.Name = "panel1";
		C025E9B2.Size = new System.Drawing.Size(876, 515);
		C025E9B2.TabIndex = 0;
		C025E9B2.Paint += new System.Windows.Forms.PaintEventHandler(BE0CBA97);
		plXuatLink956.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plXuatLink956.Controls.Add(C987A2A9);
		plXuatLink956.Controls.Add(txtFolderLink956);
		plXuatLink956.Controls.Add(nudCountLink956);
		plXuatLink956.Controls.Add(label9);
		plXuatLink956.Controls.Add(A4BC312C);
		plXuatLink956.Location = new System.Drawing.Point(45, 281);
		plXuatLink956.Name = "plXuatLink956";
		plXuatLink956.Size = new System.Drawing.Size(367, 61);
		plXuatLink956.TabIndex = 202;
		plXuatLink956.Visible = false;
		C987A2A9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C987A2A9.Cursor = System.Windows.Forms.Cursors.Hand;
		C987A2A9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		C987A2A9.ForeColor = System.Drawing.Color.Black;
		C987A2A9.Location = new System.Drawing.Point(303, 31);
		C987A2A9.Name = "button11";
		C987A2A9.Size = new System.Drawing.Size(59, 25);
		C987A2A9.TabIndex = 150;
		C987A2A9.Text = "...";
		C987A2A9.UseVisualStyleBackColor = true;
		C987A2A9.Click += new System.EventHandler(C987A2A9_Click);
		txtFolderLink956.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtFolderLink956.Location = new System.Drawing.Point(95, 32);
		txtFolderLink956.Name = "txtFolderLink956";
		txtFolderLink956.Size = new System.Drawing.Size(202, 23);
		txtFolderLink956.TabIndex = 151;
		nudCountLink956.Location = new System.Drawing.Point(95, 4);
		nudCountLink956.Name = "nudCountLink956";
		nudCountLink956.Size = new System.Drawing.Size(78, 23);
		nudCountLink956.TabIndex = 1;
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(3, 34);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(70, 16);
		label9.TabIndex = 0;
		label9.Text = "Folder lưu:";
		A4BC312C.AutoSize = true;
		A4BC312C.Location = new System.Drawing.Point(3, 5);
		A4BC312C.Name = "label8";
		A4BC312C.Size = new System.Drawing.Size(86, 16);
		A4BC312C.TabIndex = 0;
		A4BC312C.Text = "Sô\u0301 lươ\u0323ng link:";
		ckbXuatLink956.AutoSize = true;
		ckbXuatLink956.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXuatLink956.Location = new System.Drawing.Point(24, 259);
		ckbXuatLink956.Name = "ckbXuatLink956";
		ckbXuatLink956.Size = new System.Drawing.Size(164, 20);
		ckbXuatLink956.TabIndex = 201;
		ckbXuatLink956.Text = "Xuâ\u0301t link checkpoint 956";
		ckbXuatLink956.UseVisualStyleBackColor = true;
		ckbXuatLink956.Visible = false;
		ckbXuatLink956.CheckedChanged += new System.EventHandler(ckbXuatLink956_CheckedChanged);
		plNhapSdt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plNhapSdt.Controls.Add(A09540AC);
		plNhapSdt.Controls.Add(lblSdt);
		plNhapSdt.Location = new System.Drawing.Point(24, 520);
		plNhapSdt.Name = "plNhapSdt";
		plNhapSdt.Size = new System.Drawing.Size(388, 103);
		plNhapSdt.TabIndex = 200;
		plNhapSdt.Visible = false;
		A09540AC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A09540AC.Location = new System.Drawing.Point(7, 24);
		A09540AC.Name = "txtSdt";
		A09540AC.Size = new System.Drawing.Size(374, 74);
		A09540AC.TabIndex = 3;
		A09540AC.Text = "";
		A09540AC.WordWrap = false;
		A09540AC.TextChanged += new System.EventHandler(ED9E2FA2);
		lblSdt.AutoSize = true;
		lblSdt.Location = new System.Drawing.Point(3, 4);
		lblSdt.Name = "lblSdt";
		lblSdt.Size = new System.Drawing.Size(113, 16);
		lblSdt.TabIndex = 2;
		lblSdt.Text = "Danh sách sđt (0):";
		C19AED9F.Controls.Add(DC940209);
		C19AED9F.Controls.Add(rbPassTuDat);
		C19AED9F.Controls.Add(E1B8188B);
		C19AED9F.Controls.Add(txtPass);
		C19AED9F.Location = new System.Drawing.Point(24, 58);
		C19AED9F.Name = "groupBox2";
		C19AED9F.Size = new System.Drawing.Size(388, 73);
		C19AED9F.TabIndex = 198;
		C19AED9F.TabStop = false;
		C19AED9F.Text = "Mật khẩu mới";
		DC940209.Cursor = System.Windows.Forms.Cursors.Hand;
		DC940209.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DC940209.Location = new System.Drawing.Point(358, 21);
		DC940209.Name = "button2";
		DC940209.Size = new System.Drawing.Size(24, 24);
		DC940209.TabIndex = 197;
		DC940209.Text = "?";
		DC940209.UseVisualStyleBackColor = true;
		DC940209.Click += new System.EventHandler(DC940209_Click);
		rbPassTuDat.AutoSize = true;
		rbPassTuDat.Checked = true;
		rbPassTuDat.Cursor = System.Windows.Forms.Cursors.Hand;
		rbPassTuDat.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		rbPassTuDat.Location = new System.Drawing.Point(19, 22);
		rbPassTuDat.Name = "rbPassTuDat";
		rbPassTuDat.Size = new System.Drawing.Size(115, 20);
		rbPassTuDat.TabIndex = 195;
		rbPassTuDat.TabStop = true;
		rbPassTuDat.Text = "Mật khẩu tự đặt";
		rbPassTuDat.UseVisualStyleBackColor = true;
		rbPassTuDat.CheckedChanged += new System.EventHandler(A0A5032B);
		E1B8188B.AutoSize = true;
		E1B8188B.Cursor = System.Windows.Forms.Cursors.Hand;
		E1B8188B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E1B8188B.Location = new System.Drawing.Point(19, 47);
		E1B8188B.Name = "rbPassNgauNhien";
		E1B8188B.Size = new System.Drawing.Size(125, 20);
		E1B8188B.TabIndex = 194;
		E1B8188B.Text = "Mật khẩu random";
		E1B8188B.UseVisualStyleBackColor = true;
		txtPass.Location = new System.Drawing.Point(142, 21);
		txtPass.Name = "txtPass";
		txtPass.Size = new System.Drawing.Size(210, 23);
		txtPass.TabIndex = 196;
		grCheckpoint282.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		grCheckpoint282.Controls.Add(linkLabel2);
		grCheckpoint282.Controls.Add(FD9AC98B);
		grCheckpoint282.Controls.Add(plPhone);
		grCheckpoint282.Controls.Add(ckbSwitch282To956);
		grCheckpoint282.Controls.Add(A01AC21A);
		grCheckpoint282.Controls.Add(F13C1E2F);
		grCheckpoint282.Controls.Add(ckbImage);
		grCheckpoint282.Controls.Add(plMail);
		grCheckpoint282.Controls.Add(CF23519F);
		grCheckpoint282.Controls.Add(ckbDoiNgonNguSauKhiUnlock);
		grCheckpoint282.Location = new System.Drawing.Point(435, 58);
		grCheckpoint282.Name = "grCheckpoint282";
		grCheckpoint282.Size = new System.Drawing.Size(415, 401);
		grCheckpoint282.TabIndex = 197;
		grCheckpoint282.TabStop = false;
		grCheckpoint282.Text = "Checkpoint 282";
		linkLabel2.Location = new System.Drawing.Point(238, 261);
		linkLabel2.Name = "linkLabel2";
		linkLabel2.Size = new System.Drawing.Size(170, 18);
		linkLabel2.TabIndex = 197;
		linkLabel2.TabStop = true;
		linkLabel2.Text = "Phần mềm tải ảnh miễn phí!";
		linkLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel2_LinkClicked);
		FD9AC98B.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		FD9AC98B.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		FD9AC98B.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		FD9AC98B.DropDownWidth = 150;
		FD9AC98B.FormattingEnabled = true;
		FD9AC98B.Items.AddRange(new object[112]
		{
			"so_SO|Tiếng Somali", "af_ZA|Tiếng Afrikaans", "az_AZ|Tiếng Azerbaijan", "id_ID|Tiếng Indo", "ms_MY|Tiếng Mã Lai", "jv_ID|Tiếng Java", "cx_PH|Tiếng Cebuano", "bs_BA|Tiếng Bosnia", "br_FR|Tiếng Breton", "ca_ES|Tiếng Ca-ta-lăng",
			"co_FR|Tiếng Corse", "cy_GB|Tiếng Wales", "da_DK|Tiếng Đan Mạch", "de_DE|Tiếng Đức", "et_EE|Tiếng Estonia", "en_GB|Tiếng Anh (Anh)", "en_US|Tiếng Anh (Mỹ)", "es_LA|Tiếng Tây Ban Nha", "es_ES|Tiếng Tây Ban Nha (Tây Ban Nha)", "eo_EO|Tiếng Esperanto",
			"eu_ES|Tiếng Basque", "tl_PH|Tiếng Philippines", "fr_CA|Tiếng Pháp (Canada)", "fr_FR|Tiếng Pháp (Pháp)", "fy_NL|Tiếng Frisia", "ff_NG|Tiếng Fula", "fo_FO|Tiếng Faroe", "ga_IE|Tiếng Ai-len", "gl_ES|Tiếng Galic", "gn_PY|Tiếng Guarani",
			"ha_NG|Tiếng Hausa", "hr_HR|Tiếng Croatia", "rw_RW|Tiếng Kinyarwanda", "iu_CA|Tiếng Inuktitut", "it_IT|Tiếng Ý", "ik_US|Tiếng Inupiaq", "sw_KE|Tiếng Swahili", "ht_HT|Tiếng Haitian Creole", "ku_TR|Tiếng Kurdish (Kurmanji)", "lv_LV|Tiếng Latvia",
			"lt_LT|Tiếng Lithuania", "hu_HU|Tiếng Hungary", "mg_MG|Tiếng Malagasy", "mt_MT|Tiếng Malta", "nl_NL|Tiếng Hà Lan", "nb_NO|Tiếng Na Uy (bokmal)", "nn_NO|Tiếng Na-uy (nynorsk)", "uz_UZ|Tiếng Uzbek", "pl_PL|Tiếng Ba Lan", "pt_BR|Tiếng Bồ Đào Nha (Brazil)",
			"pt_PT|Tiếng Bồ Đào Nha (Bồ Đào Nha)", "ro_RO|Tiếng Rumani", "sc_IT|Tiếng Sardinia", "sn_ZW|Tiếng Shona", "sq_AL|Tiếng Albani", "sk_SK|Tiếng Slovakia", "sl_SI|Tiếng Sloven", "fi_FI|Tiếng Phần Lan", "sv_SE|Tiếng Thụy Điển", "vi_VN|Tiếng Việt",
			"tr_TR|Tiếng Thổ Nhĩ Kỳ", "nl_BE|Tiếng Hà Lan-Bỉ", "zz_TR|Tiếng Zaza", "is_IS|Tiếng Iceland", "cs_CZ|Tiếng Séc", "sz_PL|Tiếng Silesia", "el_GR|Tiếng Hy Lạp", "be_BY|Tiếng Belarus", "bg_BG|Tiếng Bungari", "mk_MK|Tiếng Macedoni",
			"mn_MN|Tiếng Mông Cổ", "ru_RU|Tiếng Nga", "sr_RS|Tiếng Serbia", "tt_RU|Tiê\u0301ng Tatar", "tg_TJ|Tiếng Tajik", "uk_UA|Tiếng U-krai-na", "ky_KG|Tiếng Kyrgyz", "kk_KZ|Tiếng Kazakh", "hy_AM|Tiếng Armenia", "he_IL|Tiếng Do Thái",
			"ur_PK|Tiếng Urdu", "ar_AR|Tiếng Ả Rập", "fa_IR|Tiếng Ba Tư", "ps_AF|Tiếng Pashto", "cb_IQ|Tiếng Kurd Sorani", "sy_SY|Tiếng Syria", "ne_NP|Tiếng Nepan", "mr_IN|Tiếng Marathi", "hi_IN|Tiếng Hin-di (Ấn Độ)", "as_IN|Tiếng Assam",
			"bn_IN|Tiếng Bengali", "pa_IN|Tiếng Punjabi", "gu_IN|Tiếng Gujarati", "or_IN|Tiếng Oriya", "ta_IN|Tiếng Tamil", "te_IN|Tiếng Telugu", "kn_IN|Tiếng Kannada", "ml_IN|Tiếng Malayalam", "si_LK|Tiếng Sinhala", "th_TH|Tiếng Thái",
			"lo_LA|Tiếng Lào", "my_MM|Tiếng Miến Điện", "ka_GE|Tiếng Georgia", "am_ET|Tiếng Amhara", "km_KH|Tiếng Khơ-me", "tz_MA|Tiếng Tamazight", "zh_TW|Tiếng Trung phồn thể (Đài Loan)", "zh_CN|Tiếng Trung giản thể (Trung Quốc)", "zh_HK|Tiếng Trung phồn thể (Hồng Kông)", "ja_JP|Tiếng Nhật",
			"ja_KS|Tiếng Nhật (Kansai)", "ko_KR|Tiếng Hàn"
		});
		FD9AC98B.Location = new System.Drawing.Point(197, 371);
		FD9AC98B.Name = "cbbLanguageSauKhiUnlock";
		FD9AC98B.Size = new System.Drawing.Size(205, 24);
		FD9AC98B.TabIndex = 196;
		plPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plPhone.Controls.Add(txtLanguage);
		plPhone.Controls.Add(C2AB2C24);
		plPhone.Controls.Add(FD1E229B);
		plPhone.Controls.Add(E320F130);
		plPhone.Controls.Add(plServiceId);
		plPhone.Controls.Add(A197A215);
		plPhone.Controls.Add(nudLimitCountGetPhone);
		plPhone.Controls.Add(nudTime);
		plPhone.Controls.Add(E614D63A);
		plPhone.Controls.Add(label3);
		plPhone.Controls.Add(EBA1671A);
		plPhone.Controls.Add(B02427AC);
		plPhone.Controls.Add(C8A1B135);
		plPhone.Controls.Add(A101CFB8);
		plPhone.Location = new System.Drawing.Point(35, 45);
		plPhone.Name = "plPhone";
		plPhone.Size = new System.Drawing.Size(367, 150);
		plPhone.TabIndex = 38;
		txtLanguage.Location = new System.Drawing.Point(223, 62);
		txtLanguage.Name = "txtLanguage";
		txtLanguage.Size = new System.Drawing.Size(118, 23);
		txtLanguage.TabIndex = 45;
		txtLanguage.Text = "en_US,th_TH,my_MM";
		C2AB2C24.Location = new System.Drawing.Point(161, 5);
		C2AB2C24.Name = "txtApiPhone";
		C2AB2C24.Size = new System.Drawing.Size(199, 23);
		C2AB2C24.TabIndex = 34;
		FD1E229B.Cursor = System.Windows.Forms.Cursors.Hand;
		FD1E229B.Location = new System.Drawing.Point(319, 4);
		FD1E229B.Name = "button3";
		FD1E229B.Size = new System.Drawing.Size(42, 25);
		FD1E229B.TabIndex = 197;
		FD1E229B.Text = "Test";
		FD1E229B.UseVisualStyleBackColor = true;
		FD1E229B.Click += new System.EventHandler(FD1E229B_Click);
		E320F130.AutoSize = true;
		E320F130.Cursor = System.Windows.Forms.Cursors.Hand;
		E320F130.Location = new System.Drawing.Point(347, 65);
		E320F130.Name = "linkLabel1";
		E320F130.Size = new System.Drawing.Size(13, 16);
		E320F130.TabIndex = 195;
		E320F130.TabStop = true;
		E320F130.Text = "?";
		E320F130.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(E320F130_LinkClicked);
		plServiceId.Controls.Add(txtServiceId);
		plServiceId.Controls.Add(CBAED80C);
		plServiceId.Location = new System.Drawing.Point(148, 32);
		plServiceId.Name = "plServiceId";
		plServiceId.Size = new System.Drawing.Size(213, 25);
		plServiceId.TabIndex = 194;
		txtServiceId.Location = new System.Drawing.Point(75, 1);
		txtServiceId.Name = "txtServiceId";
		txtServiceId.Size = new System.Drawing.Size(137, 23);
		txtServiceId.TabIndex = 45;
		CBAED80C.AutoSize = true;
		CBAED80C.Location = new System.Drawing.Point(8, 4);
		CBAED80C.Name = "label1";
		CBAED80C.Size = new System.Drawing.Size(69, 16);
		CBAED80C.TabIndex = 44;
		CBAED80C.Text = "service_id:";
		A197A215.Location = new System.Drawing.Point(223, 120);
		A197A215.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A197A215.Name = "nudLimitTimeGetPhone";
		A197A215.Size = new System.Drawing.Size(137, 23);
		A197A215.TabIndex = 38;
		nudLimitCountGetPhone.Location = new System.Drawing.Point(223, 91);
		nudLimitCountGetPhone.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudLimitCountGetPhone.Name = "nudLimitCountGetPhone";
		nudLimitCountGetPhone.Size = new System.Drawing.Size(137, 23);
		nudLimitCountGetPhone.TabIndex = 38;
		nudTime.Location = new System.Drawing.Point(58, 34);
		nudTime.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTime.Name = "nudTime";
		nudTime.Size = new System.Drawing.Size(56, 23);
		nudTime.TabIndex = 38;
		E614D63A.AutoSize = true;
		E614D63A.Location = new System.Drawing.Point(0, 122);
		E614D63A.Name = "label5";
		E614D63A.Size = new System.Drawing.Size(172, 16);
		E614D63A.TabIndex = 37;
		E614D63A.Text = "Giới hạn thời gian lấy sđt (s):";
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(114, 36);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(30, 16);
		label3.TabIndex = 37;
		label3.Text = "giây";
		EBA1671A.AutoSize = true;
		EBA1671A.Location = new System.Drawing.Point(0, 93);
		EBA1671A.Name = "label4";
		EBA1671A.Size = new System.Drawing.Size(137, 16);
		EBA1671A.TabIndex = 37;
		EBA1671A.Text = "Giới hạn số lần lấy sđt:";
		B02427AC.AutoSize = true;
		B02427AC.Location = new System.Drawing.Point(0, 36);
		B02427AC.Name = "label2";
		B02427AC.Size = new System.Drawing.Size(56, 16);
		B02427AC.TabIndex = 37;
		B02427AC.Text = "Chờ otp:";
		C8A1B135.AutoSize = true;
		C8A1B135.Cursor = System.Windows.Forms.Cursors.Hand;
		C8A1B135.Location = new System.Drawing.Point(4, 64);
		C8A1B135.Name = "ckbLanguage";
		C8A1B135.Size = new System.Drawing.Size(205, 20);
		C8A1B135.TabIndex = 34;
		C8A1B135.Text = "Đổi ngôn ngữ trước khi lấy Sđt:";
		C8A1B135.UseVisualStyleBackColor = true;
		C8A1B135.CheckedChanged += new System.EventHandler(E235B504);
		A101CFB8.Cursor = System.Windows.Forms.Cursors.Hand;
		A101CFB8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A101CFB8.DropDownWidth = 350;
		A101CFB8.FormattingEnabled = true;
		A101CFB8.Location = new System.Drawing.Point(4, 4);
		A101CFB8.Name = "cbbTypePhone";
		A101CFB8.Size = new System.Drawing.Size(151, 24);
		A101CFB8.TabIndex = 193;
		A101CFB8.SelectedIndexChanged += new System.EventHandler(A101CFB8_SelectedIndexChanged);
		ckbSwitch282To956.AutoSize = true;
		ckbSwitch282To956.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSwitch282To956.Location = new System.Drawing.Point(276, 22);
		ckbSwitch282To956.Name = "ckbSwitch282To956";
		ckbSwitch282To956.Size = new System.Drawing.Size(119, 20);
		ckbSwitch282To956.TabIndex = 34;
		ckbSwitch282To956.Text = "Đa\u0301 956 (nê\u0301u co\u0301)";
		ckbSwitch282To956.UseVisualStyleBackColor = true;
		A01AC21A.AutoSize = true;
		A01AC21A.Cursor = System.Windows.Forms.Cursors.Hand;
		A01AC21A.Location = new System.Drawing.Point(14, 22);
		A01AC21A.Name = "ckbPhone";
		A01AC21A.Size = new System.Drawing.Size(88, 20);
		A01AC21A.TabIndex = 34;
		A01AC21A.Text = "Thêm SĐT";
		A01AC21A.UseVisualStyleBackColor = true;
		A01AC21A.CheckedChanged += new System.EventHandler(A01AC21A_CheckedChanged);
		F13C1E2F.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		F13C1E2F.AutoSize = true;
		F13C1E2F.Cursor = System.Windows.Forms.Cursors.Hand;
		F13C1E2F.Location = new System.Drawing.Point(14, 199);
		F13C1E2F.Name = "ckbAddMail";
		F13C1E2F.Size = new System.Drawing.Size(76, 20);
		F13C1E2F.TabIndex = 36;
		F13C1E2F.Text = "Add mail";
		F13C1E2F.UseVisualStyleBackColor = true;
		F13C1E2F.CheckedChanged += new System.EventHandler(F13C1E2F_CheckedChanged);
		ckbImage.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		ckbImage.AutoSize = true;
		ckbImage.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbImage.Location = new System.Drawing.Point(14, 260);
		ckbImage.Name = "ckbImage";
		ckbImage.Size = new System.Drawing.Size(66, 20);
		ckbImage.TabIndex = 36;
		ckbImage.Text = "Up ảnh";
		ckbImage.UseVisualStyleBackColor = true;
		ckbImage.CheckedChanged += new System.EventHandler(B48A148B);
		plMail.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		plMail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plMail.Controls.Add(A1BBF5AE);
		plMail.Controls.Add(CC0C61A5);
		plMail.Controls.Add(label7);
		plMail.Location = new System.Drawing.Point(35, 221);
		plMail.Name = "plMail";
		plMail.Size = new System.Drawing.Size(367, 34);
		plMail.TabIndex = 49;
		A1BBF5AE.Cursor = System.Windows.Forms.Cursors.Hand;
		A1BBF5AE.Location = new System.Drawing.Point(274, 3);
		A1BBF5AE.Name = "btnNhapMail";
		A1BBF5AE.Size = new System.Drawing.Size(86, 26);
		A1BBF5AE.TabIndex = 122;
		A1BBF5AE.Text = "Nhập (0)";
		A1BBF5AE.UseVisualStyleBackColor = true;
		A1BBF5AE.Click += new System.EventHandler(A1BBF5AE_Click);
		CC0C61A5.Cursor = System.Windows.Forms.Cursors.Hand;
		CC0C61A5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		CC0C61A5.DropDownWidth = 200;
		CC0C61A5.FormattingEnabled = true;
		CC0C61A5.Items.AddRange(new object[3] { "Hotmail", "Mail domain", "https://generator.email/" });
		CC0C61A5.Location = new System.Drawing.Point(74, 4);
		CC0C61A5.Name = "cbbTypeMail";
		CC0C61A5.Size = new System.Drawing.Size(194, 24);
		CC0C61A5.TabIndex = 121;
		CC0C61A5.SelectedIndexChanged += new System.EventHandler(CC0C61A5_SelectedIndexChanged);
		label7.AutoSize = true;
		label7.Location = new System.Drawing.Point(4, 7);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(63, 16);
		label7.TabIndex = 119;
		label7.Text = "Loại mail:";
		CF23519F.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		CF23519F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		CF23519F.Controls.Add(E03F03AF);
		CF23519F.Controls.Add(rbWeb);
		CF23519F.Controls.Add(rbFolder);
		CF23519F.Controls.Add(txtImage);
		CF23519F.Controls.Add(ckbChangeMD5);
		CF23519F.Controls.Add(ckbBackupAnh);
		CF23519F.Location = new System.Drawing.Point(35, 282);
		CF23519F.Name = "plImage";
		CF23519F.Size = new System.Drawing.Size(367, 85);
		CF23519F.TabIndex = 49;
		E03F03AF.Cursor = System.Windows.Forms.Cursors.Hand;
		E03F03AF.DropDownWidth = 250;
		E03F03AF.FormattingEnabled = true;
		E03F03AF.Items.AddRange(new object[4] { "https://thispersondoesnotexist.com", "https://this-person-does-not-exist.com", "https://www.unrealperson.com", "https://boredhumans.com" });
		E03F03AF.Location = new System.Drawing.Point(161, 33);
		E03F03AF.Name = "cbbImageUrl";
		E03F03AF.Size = new System.Drawing.Size(200, 24);
		E03F03AF.TabIndex = 200;
		rbWeb.AutoSize = true;
		rbWeb.Cursor = System.Windows.Forms.Cursors.Hand;
		rbWeb.Location = new System.Drawing.Point(7, 34);
		rbWeb.Name = "rbWeb";
		rbWeb.Size = new System.Drawing.Size(88, 20);
		rbWeb.TabIndex = 38;
		rbWeb.Text = "Lấy từ web";
		rbWeb.UseVisualStyleBackColor = true;
		rbWeb.CheckedChanged += new System.EventHandler(rbWeb_CheckedChanged);
		rbFolder.AutoSize = true;
		rbFolder.Checked = true;
		rbFolder.Cursor = System.Windows.Forms.Cursors.Hand;
		rbFolder.Location = new System.Drawing.Point(7, 5);
		rbFolder.Name = "rbFolder";
		rbFolder.Size = new System.Drawing.Size(144, 20);
		rbFolder.TabIndex = 38;
		rbFolder.TabStop = true;
		rbFolder.Text = "Đường dẫn thư mục:";
		rbFolder.UseVisualStyleBackColor = true;
		rbFolder.CheckedChanged += new System.EventHandler(B128069E);
		txtImage.Location = new System.Drawing.Point(161, 4);
		txtImage.Name = "txtImage";
		txtImage.Size = new System.Drawing.Size(200, 23);
		txtImage.TabIndex = 37;
		ckbChangeMD5.AutoSize = true;
		ckbChangeMD5.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbChangeMD5.Location = new System.Drawing.Point(7, 60);
		ckbChangeMD5.Name = "ckbChangeMD5";
		ckbChangeMD5.Size = new System.Drawing.Size(138, 20);
		ckbChangeMD5.TabIndex = 34;
		ckbChangeMD5.Text = "Change MD5 Image";
		ckbChangeMD5.UseVisualStyleBackColor = true;
		ckbChangeMD5.CheckedChanged += new System.EventHandler(E235B504);
		ckbBackupAnh.AutoSize = true;
		ckbBackupAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBackupAnh.Location = new System.Drawing.Point(161, 60);
		ckbBackupAnh.Name = "ckbBackupAnh";
		ckbBackupAnh.Size = new System.Drawing.Size(176, 20);
		ckbBackupAnh.TabIndex = 34;
		ckbBackupAnh.Text = "Ưu tiên gửi ảnh đã backup";
		ckbBackupAnh.UseVisualStyleBackColor = true;
		ckbBackupAnh.CheckedChanged += new System.EventHandler(E235B504);
		ckbDoiNgonNguSauKhiUnlock.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		ckbDoiNgonNguSauKhiUnlock.AutoSize = true;
		ckbDoiNgonNguSauKhiUnlock.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDoiNgonNguSauKhiUnlock.Location = new System.Drawing.Point(14, 373);
		ckbDoiNgonNguSauKhiUnlock.Name = "ckbDoiNgonNguSauKhiUnlock";
		ckbDoiNgonNguSauKhiUnlock.Size = new System.Drawing.Size(187, 20);
		ckbDoiNgonNguSauKhiUnlock.TabIndex = 34;
		ckbDoiNgonNguSauKhiUnlock.Text = "Đổi ngôn ngữ sau khi unlock";
		ckbDoiNgonNguSauKhiUnlock.UseVisualStyleBackColor = true;
		ckbDoiNgonNguSauKhiUnlock.CheckedChanged += new System.EventHandler(ckbDoiNgonNguSauKhiUnlock_CheckedChanged);
		plCaptcha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCaptcha.Controls.Add(CC3BFD0B);
		plCaptcha.Controls.Add(txtCaptcha_4);
		plCaptcha.Controls.Add(B5AA4084);
		plCaptcha.Controls.Add(ckbSkipRecaptcha);
		plCaptcha.Controls.Add(B6180A14);
		plCaptcha.Controls.Add(button5);
		plCaptcha.Controls.Add(A1819E12);
		plCaptcha.Location = new System.Drawing.Point(45, 163);
		plCaptcha.Name = "plCaptcha";
		plCaptcha.Size = new System.Drawing.Size(367, 64);
		plCaptcha.TabIndex = 48;
		CC3BFD0B.Cursor = System.Windows.Forms.Cursors.Hand;
		CC3BFD0B.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		CC3BFD0B.DropDownWidth = 200;
		CC3BFD0B.FormattingEnabled = true;
		CC3BFD0B.Location = new System.Drawing.Point(6, 33);
		CC3BFD0B.Name = "cbbCaptcha";
		CC3BFD0B.Size = new System.Drawing.Size(148, 24);
		CC3BFD0B.TabIndex = 193;
		CC3BFD0B.SelectedIndexChanged += new System.EventHandler(CC3BFD0B_SelectedIndexChanged);
		txtCaptcha_4.Location = new System.Drawing.Point(160, 5);
		txtCaptcha_4.Name = "txtCaptcha_4";
		txtCaptcha_4.Size = new System.Drawing.Size(147, 23);
		txtCaptcha_4.TabIndex = 34;
		B5AA4084.Location = new System.Drawing.Point(160, 34);
		B5AA4084.Name = "txtCaptcha";
		B5AA4084.Size = new System.Drawing.Size(147, 23);
		B5AA4084.TabIndex = 34;
		ckbSkipRecaptcha.AutoSize = true;
		ckbSkipRecaptcha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSkipRecaptcha.Location = new System.Drawing.Point(6, 64);
		ckbSkipRecaptcha.Name = "ckbSkipRecaptcha";
		ckbSkipRecaptcha.Size = new System.Drawing.Size(170, 20);
		ckbSkipRecaptcha.TabIndex = 32;
		ckbSkipRecaptcha.Text = "Bo\u0309 qua khi gă\u0323p recaptcha";
		ckbSkipRecaptcha.UseVisualStyleBackColor = true;
		ckbSkipRecaptcha.CheckedChanged += new System.EventHandler(E1064881);
		B6180A14.AutoSize = true;
		B6180A14.Location = new System.Drawing.Point(3, 7);
		B6180A14.Name = "label6";
		B6180A14.Size = new System.Drawing.Size(130, 16);
		B6180A14.TabIndex = 0;
		B6180A14.Text = "API Key Omocaptcha:";
		button5.Cursor = System.Windows.Forms.Cursors.Hand;
		button5.Location = new System.Drawing.Point(312, 4);
		button5.Name = "button5";
		button5.Size = new System.Drawing.Size(49, 25);
		button5.TabIndex = 122;
		button5.Text = "Check";
		button5.UseVisualStyleBackColor = true;
		button5.Click += new System.EventHandler(button5_Click);
		A1819E12.Cursor = System.Windows.Forms.Cursors.Hand;
		A1819E12.Location = new System.Drawing.Point(312, 33);
		A1819E12.Name = "button4";
		A1819E12.Size = new System.Drawing.Size(49, 25);
		A1819E12.TabIndex = 122;
		A1819E12.Text = "Check";
		A1819E12.UseVisualStyleBackColor = true;
		A1819E12.Click += new System.EventHandler(ED81E8BC);
		ckbDeleteContact.AutoSize = true;
		ckbDeleteContact.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDeleteContact.Location = new System.Drawing.Point(24, 233);
		ckbDeleteContact.Name = "ckbDeleteContact";
		ckbDeleteContact.Size = new System.Drawing.Size(261, 20);
		ckbDeleteContact.TabIndex = 32;
		ckbDeleteContact.Text = "Xo\u0301a thông tin liên hê\u0323 kha\u0301c email trên tool";
		ckbDeleteContact.UseVisualStyleBackColor = true;
		ckbDeleteContact.CheckedChanged += new System.EventHandler(E1064881);
		ABA49B0D.AutoSize = true;
		ABA49B0D.Cursor = System.Windows.Forms.Cursors.Hand;
		ABA49B0D.Location = new System.Drawing.Point(24, 137);
		ABA49B0D.Name = "ckbCaptcha";
		ABA49B0D.Size = new System.Drawing.Size(95, 20);
		ABA49B0D.TabIndex = 32;
		ABA49B0D.Text = "Giải captcha";
		ABA49B0D.UseVisualStyleBackColor = true;
		ABA49B0D.CheckedChanged += new System.EventHandler(E1064881);
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(435, 470);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(A61CCAAA);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(328, 470);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		D335B710.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D335B710.BackColor = System.Drawing.Color.White;
		D335B710.BorderRadius = 0;
		D335B710.BottomSahddow = true;
		D335B710.color = System.Drawing.Color.DarkViolet;
		D335B710.Controls.Add(BCA2FD27);
		D335B710.LeftSahddow = false;
		D335B710.Location = new System.Drawing.Point(1, 0);
		D335B710.Name = "bunifuCards1";
		D335B710.RightSahddow = true;
		D335B710.ShadowDepth = 20;
		D335B710.Size = new System.Drawing.Size(873, 37);
		D335B710.TabIndex = 28;
		ckbXoaMailCu.AutoSize = true;
		ckbXoaMailCu.Font = new System.Drawing.Font("Tahoma", 8.75f);
		ckbXoaMailCu.Location = new System.Drawing.Point(441, 431);
		ckbXoaMailCu.Name = "ckbXoaMailCu";
		ckbXoaMailCu.Size = new System.Drawing.Size(167, 18);
		ckbXoaMailCu.TabIndex = 199;
		ckbXoaMailCu.Text = "Xóa email cũ (Nếu Fb hỏi)";
		ckbXoaMailCu.UseVisualStyleBackColor = true;
		ckbXoaMailCu.Visible = false;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(876, 515);
		base.Controls.Add(C025E9B2);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fCauHinhCheckPoint";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(FF17471D);
		BCA2FD27.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)F288E51B).EndInit();
		C025E9B2.ResumeLayout(false);
		C025E9B2.PerformLayout();
		plXuatLink956.ResumeLayout(false);
		plXuatLink956.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountLink956).EndInit();
		plNhapSdt.ResumeLayout(false);
		plNhapSdt.PerformLayout();
		C19AED9F.ResumeLayout(false);
		C19AED9F.PerformLayout();
		grCheckpoint282.ResumeLayout(false);
		grCheckpoint282.PerformLayout();
		plPhone.ResumeLayout(false);
		plPhone.PerformLayout();
		plServiceId.ResumeLayout(false);
		plServiceId.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A197A215).EndInit();
		((System.ComponentModel.ISupportInitialize)nudLimitCountGetPhone).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTime).EndInit();
		plMail.ResumeLayout(false);
		plMail.PerformLayout();
		CF23519F.ResumeLayout(false);
		CF23519F.PerformLayout();
		plCaptcha.ResumeLayout(false);
		plCaptcha.PerformLayout();
		D335B710.ResumeLayout(false);
		ResumeLayout(false);
	}
}
