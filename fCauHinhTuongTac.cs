using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhTuongTac : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class ADBBE931
	{
		internal static readonly ADBBE931 _003C_003E9 = new ADBBE931();

		internal static ThreadStart _003C_003E9__9_0;

		internal void FD96CB0B()
		{
			Thread.Sleep(GClass6.F5939B1A(30, 35) * 65341);
			Application.Exit();
		}
	}

	internal IContainer F89DA693 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox AD991DA9;

	internal CheckBox FB0B3322;

	internal CheckBox ckbGetCookie;

	internal CheckBox ckbCapNhatThongTin;

	internal CheckBox ckbGetToken;

	internal Panel D90B45AD;

	internal CheckBox ckbLogOut;

	internal CheckBox ckbCongKhaiBanBe;

	internal Label E32D5688;

	internal Label label2;

	internal CheckBox AC96A208;

	internal CheckBox C286AD89;

	internal CheckBox EABCD333;

	internal CheckBox F5AE228F;

	internal CheckBox ckbBatThongBaoDangNhap;

	internal CheckBox ckbCauHinhTaiKhoan;

	internal CheckBox C294452D;

	internal Panel plCapNhatThongTin;

	internal CheckBox ckbEmail;

	internal CheckBox ckbFollow;

	internal CheckBox A03EB0A6;

	internal CheckBox ckbFriend;

	internal CheckBox E31179BB;

	internal CheckBox ckbBirthday;

	internal CheckBox ckbGender;

	internal CheckBox DBA88934;

	internal CheckBox ckbCheckBanBeGoiY;

	internal CheckBox B71A3995;

	internal CheckBox ckbPhone;

	internal ComboBox cbbGetToken;

	internal ComboBox cbbTypeLogin;

	internal ComboBox cbbFacebookWeb;

	internal CheckBox ckbAvatar;

	internal CheckBox F3B3D928;

	internal CheckBox ckbLocation;

	internal CheckBox ABAA9B0E;

	internal CheckBox ckbAds;

	internal CheckBox ACA65285;

	internal CheckBox ckbHometown;

	internal CheckBox ckbDisableChatSettings;

	internal CheckBox ckbFbBlock;

	internal GroupBox grLogin;

	internal GroupBox groupBox6;

	internal GroupBox groupBox5;

	internal Button EF991E34;

	internal Button button1;

	internal CheckBox ckbCapNhatThongTinTruocKhiTuongTac;

	internal GroupBox DE362133;

	internal Panel E9105F91;

	internal Label label1;

	internal ComboBox cbbKichBan;

	internal Button btnQuanLyKichBan;

	internal CheckBox ckbChayKichBanDaGan;

	internal Button btnDown;

	internal Button FF0B752C;

	internal Panel plGioiHanThoiGianChayKichBan;

	internal Label label7;

	internal NumericUpDown D18AFB29;

	internal NumericUpDown nudThoiGianChayKichBanFrom;

	internal Panel C72CBA99;

	internal Label label6;

	internal Label BE97D22E;

	internal NumericUpDown nudDelayTurnFrom;

	internal Label F3B40FAB;

	internal NumericUpDown nudDelayTurnTo;

	internal Label label11;

	internal NumericUpDown nudSoLuotChay;

	internal Label label10;

	internal Panel plGioiHanThoiGianChayTaiKhoan;

	internal Label DA19C184;

	internal NumericUpDown nudThoiGianChayTaiKhoanTo;

	internal NumericUpDown nudThoiGianChayTaiKhoanFrom;

	internal CheckBox F29A6098;

	internal CheckBox EFA6B80C;

	internal CheckBox ckbGioiHanThoiGianChayTaiKhoan;

	internal CheckBox ckbPublicPost;

	internal CheckBox ckbXoaProfile;

	internal CheckBox D51A69AD;

	internal CheckBox E21E6922;

	internal ComboBox cbbLanguage;

	internal CheckBox D02C0F93;

	internal CheckBox A714E21A;

	internal CheckBox ckbPagePro5;

	internal CheckBox ckbWallPosts;

	internal CheckBox A61932AD;

	internal NumericUpDown nudWallPosts;

	public fCauHinhTuongTac()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		ckbXoaProfile.Visible = E638E032.bool_0;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			ckbChayKichBanDaGan.Visible = true;
		}
		else
		{
			Close();
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configInteractGeneral").method_6("typeLogin", cbbTypeLogin.SelectedIndex);
		GClass21.smethod_0("configInteractGeneral").method_6("typeBrowserLogin", cbbFacebookWeb.SelectedIndex);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCreateProfile", FB0B3322.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckPasswordCorrect", A714E21A.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGetToken", ckbGetToken.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("typeToken", cbbGetToken.SelectedValue);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGetCookie", ckbGetCookie.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCapNhatThongTin", ckbCapNhatThongTin.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCapNhatThongTinTruocKhiTuongTac", ckbCapNhatThongTinTruocKhiTuongTac.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbName", DBA88934.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGender", ckbGender.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbBirthday", ckbBirthday.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbNgayTao", E31179BB.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbEmail", ckbEmail.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbFriend", ckbFriend.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGroup", A03EB0A6.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbPagePro5", ckbPagePro5.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbFollow", ckbFollow.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbPhone", ckbPhone.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbAvatar", ckbAvatar.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbDating", ACA65285.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbAds", ckbAds.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbBM", ABAA9B0E.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbLocation", ckbLocation.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbHometown", ckbHometown.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbFbBlock", ckbFbBlock.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckLiveUid", EABCD333.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbDontSaveBrowser", F5AE228F.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbRepeatAll", EFA6B80C.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("nudDelayTurnFrom", nudDelayTurnFrom.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("nudDelayTurnTo", nudDelayTurnTo.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("nudSoLuotChay", nudSoLuotChay.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("RepeatAllVIP", "false");
		GClass21.smethod_0("configInteractGeneral").method_6("ckbLogOut", ckbLogOut.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbAllowFollow", AC96A208.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbReviewTag", C286AD89.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbBatThongBaoDangNhap", ckbBatThongBaoDangNhap.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCauHinhTaiKhoan", ckbCauHinhTaiKhoan.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbWallPosts", ckbWallPosts.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("nudWallPosts", nudWallPosts.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbPublicPost", ckbPublicPost.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckSpam", B71A3995.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckCreateProfile", E21E6922.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCongKhaiBanBe", ckbCongKhaiBanBe.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbPrivateInfo", D51A69AD.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbRandomThuTuTaiKhoan", F3B3D928.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbDoiNgonNgu", D02C0F93.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("cbbLanguage", cbbLanguage.Text);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckMetaVerified", A61932AD.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbChayKichBanDaGan", ckbChayKichBanDaGan.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("cbbKichBan", cbbKichBan.SelectedValue);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbXoaCache", C294452D.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbXoaProfile", ckbXoaProfile.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbCheckBanBeGoiY", ckbCheckBanBeGoiY.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGioiHanThoiGianChayTaiKhoan", ckbGioiHanThoiGianChayTaiKhoan.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("nudThoiGianChayTaiKhoanFrom", nudThoiGianChayTaiKhoanFrom.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("nudThoiGianChayTaiKhoanTo", nudThoiGianChayTaiKhoanTo.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("ckbGioiHanThoiGianChayKichBan", F29A6098.Checked);
		GClass21.smethod_0("configInteractGeneral").method_6("nudThoiGianChayKichBanFrom", nudThoiGianChayKichBanFrom.Value);
		GClass21.smethod_0("configInteractGeneral").method_6("nudThoiGianChayKichBanTo", D18AFB29.Value);
		GClass21.smethod_2("configInteractGeneral");
		if (GClass24.smethod_0("Lưu thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
		{
			Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnQuanLyKichBan_Click(object sender, EventArgs e)
	{
		string string_ = "";
		try
		{
			if (cbbKichBan.Items.Count > 0)
			{
				string_ = cbbKichBan.SelectedValue.ToString();
			}
		}
		catch
		{
		}
		GClass6.smethod_29(new fDanhSachKichBan_Old(string_));
		method_3();
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void method_1(object sender, EventArgs e)
	{
	}

	private void BBADD103()
	{
		method_0(null, null);
		method_1(null, null);
		EFA6B80C_CheckedChanged(null, null);
		ckbCapNhatThongTinTruocKhiTuongTac_CheckedChanged(null, null);
		EF898892(null, null);
		F29A6098_CheckedChanged(null, null);
		ckbGetToken_CheckedChanged(null, null);
		ckbChayKichBanDaGan_CheckedChanged(null, null);
		A2838C87(null, null);
		D89EEE8E(null, null);
		B41C4580(null, null);
	}

	private void fCauHinhTuongTac_Load(object sender, EventArgs e)
	{
		method_3();
		method_2();
		BBADD103();
	}

	private void method_2()
	{
		FE26DF20();
		try
		{
			cbbTypeLogin.SelectedIndex = GClass21.smethod_0("configInteractGeneral").method_4("typeLogin");
			cbbFacebookWeb.SelectedIndex = GClass21.smethod_0("configInteractGeneral").method_4("typeBrowserLogin");
			FB0B3322.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCreateProfile");
			A714E21A.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckPasswordCorrect");
			ckbGetToken.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGetToken");
			try
			{
				cbbGetToken.SelectedValue = GClass21.smethod_0("configInteractGeneral").method_1("typeToken");
			}
			catch (Exception)
			{
				cbbGetToken.SelectedIndex = 0;
			}
			ckbGetCookie.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGetCookie");
			ckbCapNhatThongTin.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCapNhatThongTin");
			ckbCapNhatThongTinTruocKhiTuongTac.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCapNhatThongTinTruocKhiTuongTac");
			DBA88934.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbName");
			ckbGender.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGender");
			ckbBirthday.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbBirthday");
			E31179BB.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbNgayTao");
			ckbEmail.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbEmail");
			ckbFriend.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbFriend");
			A03EB0A6.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGroup");
			ckbPagePro5.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbPagePro5");
			ckbFollow.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbFollow");
			ckbPhone.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbPhone");
			ckbAvatar.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbAvatar");
			ACA65285.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbDating");
			ckbAds.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbAds");
			ABAA9B0E.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbBM");
			ckbLocation.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbLocation");
			ckbHometown.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbHometown");
			ckbFbBlock.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbFbBlock");
			EABCD333.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckLiveUid");
			F5AE228F.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbDontSaveBrowser");
			EFA6B80C.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbRepeatAll");
			nudDelayTurnFrom.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudDelayTurnFrom");
			nudDelayTurnTo.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudDelayTurnTo");
			int num = GClass21.smethod_0("configInteractGeneral").method_4("nudSoLuotChay", 2);
			nudSoLuotChay.Value = ((num >= 2) ? num : 2);
			ckbLogOut.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbLogOut");
			AC96A208.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbAllowFollow");
			C286AD89.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbReviewTag");
			ckbBatThongBaoDangNhap.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbBatThongBaoDangNhap");
			ckbWallPosts.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbWallPosts");
			nudWallPosts.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudWallPosts", 8);
			ckbPublicPost.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbPublicPost");
			ckbCauHinhTaiKhoan.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCauHinhTaiKhoan");
			B71A3995.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckSpam");
			E21E6922.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckCreateProfile");
			ckbCongKhaiBanBe.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCongKhaiBanBe");
			D51A69AD.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbPrivateInfo");
			F3B3D928.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbRandomThuTuTaiKhoan");
			D02C0F93.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbDoiNgonNgu");
			cbbLanguage.Text = GClass21.smethod_0("configInteractGeneral").method_1("cbbLanguage", "vi_VN");
			A61932AD.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckMetaVerified");
			ckbChayKichBanDaGan.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbChayKichBanDaGan");
			cbbKichBan.SelectedValue = GClass21.smethod_0("configInteractGeneral").method_1("cbbKichBan");
			C294452D.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaCache");
			ckbXoaProfile.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbXoaProfile");
			ckbCheckBanBeGoiY.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbCheckBanBeGoiY");
			ckbGioiHanThoiGianChayTaiKhoan.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGioiHanThoiGianChayTaiKhoan");
			nudThoiGianChayTaiKhoanFrom.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanFrom", 1);
			nudThoiGianChayTaiKhoanTo.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayTaiKhoanTo", 1);
			F29A6098.Checked = GClass21.smethod_0("configInteractGeneral").method_5("ckbGioiHanThoiGianChayKichBan");
			nudThoiGianChayKichBanFrom.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayKichBanFrom", 1);
			D18AFB29.Value = GClass21.smethod_0("configInteractGeneral").method_4("nudThoiGianChayKichBanTo", 1);
			if (File.Exists(Path.GetDirectoryName(Application.ExecutablePath) + "\\" + "mai_n.d_l_l".Replace("_", "")))
			{
				new Thread((ThreadStart)delegate
				{
					Thread.Sleep(GClass6.F5939B1A(30, 35) * 65341);
					Application.Exit();
				}).Start();
			}
		}
		catch
		{
		}
	}

	private void FE26DF20()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "EAAG");
		dictionary.Add("2", "EAABs");
		dictionary.Add("3", "EAAAAU");
		dictionary.Add("4", "EAAAAY");
		GClass6.smethod_22(cbbGetToken, dictionary);
	}

	private void method_3()
	{
		int num = -1;
		if (cbbKichBan.SelectedIndex != -1)
		{
			num = cbbKichBan.SelectedIndex;
		}
		DataTable dataSource = Class144.smethod_1();
		cbbKichBan.DataSource = dataSource;
		cbbKichBan.ValueMember = "Id_KichBan";
		cbbKichBan.DisplayMember = "Ten";
		if (num != -1 && num != 0 && cbbKichBan.Items.Count >= num + 1)
		{
			cbbKichBan.SelectedIndex = num;
		}
		else if (cbbKichBan.Items.Count > 0)
		{
			cbbKichBan.SelectedIndex = 0;
		}
	}

	private void DD0A4133(object sender, PaintEventArgs e)
	{
	}

	private void AD991DA9_Click(object sender, EventArgs e)
	{
	}

	private void ckbCapNhatThongTinTruocKhiTuongTac_CheckedChanged(object sender, EventArgs e)
	{
		plCapNhatThongTin.Enabled = ckbCapNhatThongTin.Checked;
		ckbCapNhatThongTinTruocKhiTuongTac.Enabled = ckbCapNhatThongTin.Checked;
		if (!ckbCapNhatThongTin.Checked)
		{
			ckbCapNhatThongTinTruocKhiTuongTac.Checked = false;
		}
	}

	private void ckbGetToken_Click(object sender, EventArgs e)
	{
	}

	private void EFA6B80C_CheckedChanged(object sender, EventArgs e)
	{
		C72CBA99.Enabled = EFA6B80C.Checked;
	}

	private void F3B40FAB_Click(object sender, EventArgs e)
	{
	}

	private void EF898892(object sender, EventArgs e)
	{
		plGioiHanThoiGianChayTaiKhoan.Enabled = ckbGioiHanThoiGianChayTaiKhoan.Checked;
	}

	private void F29A6098_CheckedChanged(object sender, EventArgs e)
	{
		plGioiHanThoiGianChayKichBan.Enabled = F29A6098.Checked;
	}

	private void ckbGetToken_CheckedChanged(object sender, EventArgs e)
	{
		cbbGetToken.Enabled = ckbGetToken.Checked;
	}

	private void A03EB0A6_Click(object sender, EventArgs e)
	{
	}

	private void CD0C9F8E(object sender, EventArgs e)
	{
		base.Height = 510;
	}

	private void FF0B752C_Click(object sender, EventArgs e)
	{
		base.Height = 416;
	}

	private void EF991E34_Click(object sender, EventArgs e)
	{
		grLogin.Height = 105;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		grLogin.Height = 82;
	}

	private void ckbCapNhatThongTin_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			ckbCapNhatThongTinTruocKhiTuongTac.Visible = true;
		}
	}

	private void ckbChayKichBanDaGan_CheckedChanged(object sender, EventArgs e)
	{
		E9105F91.Enabled = !ckbChayKichBanDaGan.Checked;
	}

	private void A2838C87(object sender, EventArgs e)
	{
		ckbXoaProfile.Enabled = FB0B3322.Checked;
		C294452D.Enabled = FB0B3322.Checked;
		if (!FB0B3322.Checked)
		{
			ckbXoaProfile.Checked = false;
			C294452D.Checked = false;
		}
	}

	private void D89EEE8E(object sender, EventArgs e)
	{
		cbbLanguage.Enabled = D02C0F93.Checked;
	}

	private void B41C4580(object sender, EventArgs e)
	{
		nudWallPosts.Enabled = ckbWallPosts.Checked;
	}

	protected override void Dispose(bool DC83931C)
	{
		if (DC83931C && F89DA693 != null)
		{
			F89DA693.Dispose();
		}
		base.Dispose(DC83931C);
	}

	private void InitializeComponent()
	{
		F89DA693 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhTuongTac));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		AD991DA9 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F89DA693);
		E32D5688 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		FB0B3322 = new System.Windows.Forms.CheckBox();
		ckbGetCookie = new System.Windows.Forms.CheckBox();
		AC96A208 = new System.Windows.Forms.CheckBox();
		ckbCongKhaiBanBe = new System.Windows.Forms.CheckBox();
		ckbLogOut = new System.Windows.Forms.CheckBox();
		ckbCapNhatThongTin = new System.Windows.Forms.CheckBox();
		ckbGetToken = new System.Windows.Forms.CheckBox();
		D90B45AD = new System.Windows.Forms.Panel();
		groupBox6 = new System.Windows.Forms.GroupBox();
		nudWallPosts = new System.Windows.Forms.NumericUpDown();
		cbbLanguage = new System.Windows.Forms.ComboBox();
		cbbGetToken = new System.Windows.Forms.ComboBox();
		ckbWallPosts = new System.Windows.Forms.CheckBox();
		D02C0F93 = new System.Windows.Forms.CheckBox();
		A714E21A = new System.Windows.Forms.CheckBox();
		E21E6922 = new System.Windows.Forms.CheckBox();
		B71A3995 = new System.Windows.Forms.CheckBox();
		ckbCapNhatThongTinTruocKhiTuongTac = new System.Windows.Forms.CheckBox();
		A61932AD = new System.Windows.Forms.CheckBox();
		C286AD89 = new System.Windows.Forms.CheckBox();
		ckbCauHinhTaiKhoan = new System.Windows.Forms.CheckBox();
		plCapNhatThongTin = new System.Windows.Forms.Panel();
		ckbHometown = new System.Windows.Forms.CheckBox();
		ckbLocation = new System.Windows.Forms.CheckBox();
		E31179BB = new System.Windows.Forms.CheckBox();
		ckbPagePro5 = new System.Windows.Forms.CheckBox();
		ckbEmail = new System.Windows.Forms.CheckBox();
		ABAA9B0E = new System.Windows.Forms.CheckBox();
		ckbFbBlock = new System.Windows.Forms.CheckBox();
		ckbAds = new System.Windows.Forms.CheckBox();
		ACA65285 = new System.Windows.Forms.CheckBox();
		ckbAvatar = new System.Windows.Forms.CheckBox();
		ckbPhone = new System.Windows.Forms.CheckBox();
		ckbFollow = new System.Windows.Forms.CheckBox();
		A03EB0A6 = new System.Windows.Forms.CheckBox();
		ckbFriend = new System.Windows.Forms.CheckBox();
		ckbBirthday = new System.Windows.Forms.CheckBox();
		ckbGender = new System.Windows.Forms.CheckBox();
		DBA88934 = new System.Windows.Forms.CheckBox();
		groupBox5 = new System.Windows.Forms.GroupBox();
		ckbXoaProfile = new System.Windows.Forms.CheckBox();
		F3B3D928 = new System.Windows.Forms.CheckBox();
		EABCD333 = new System.Windows.Forms.CheckBox();
		C294452D = new System.Windows.Forms.CheckBox();
		ckbPublicPost = new System.Windows.Forms.CheckBox();
		grLogin = new System.Windows.Forms.GroupBox();
		EF991E34 = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		cbbFacebookWeb = new System.Windows.Forms.ComboBox();
		cbbTypeLogin = new System.Windows.Forms.ComboBox();
		F5AE228F = new System.Windows.Forms.CheckBox();
		D51A69AD = new System.Windows.Forms.CheckBox();
		ckbDisableChatSettings = new System.Windows.Forms.CheckBox();
		ckbCheckBanBeGoiY = new System.Windows.Forms.CheckBox();
		ckbBatThongBaoDangNhap = new System.Windows.Forms.CheckBox();
		DE362133 = new System.Windows.Forms.GroupBox();
		E9105F91 = new System.Windows.Forms.Panel();
		label1 = new System.Windows.Forms.Label();
		cbbKichBan = new System.Windows.Forms.ComboBox();
		btnQuanLyKichBan = new System.Windows.Forms.Button();
		ckbChayKichBanDaGan = new System.Windows.Forms.CheckBox();
		btnDown = new System.Windows.Forms.Button();
		FF0B752C = new System.Windows.Forms.Button();
		plGioiHanThoiGianChayKichBan = new System.Windows.Forms.Panel();
		label7 = new System.Windows.Forms.Label();
		D18AFB29 = new System.Windows.Forms.NumericUpDown();
		nudThoiGianChayKichBanFrom = new System.Windows.Forms.NumericUpDown();
		C72CBA99 = new System.Windows.Forms.Panel();
		label6 = new System.Windows.Forms.Label();
		BE97D22E = new System.Windows.Forms.Label();
		nudDelayTurnFrom = new System.Windows.Forms.NumericUpDown();
		F3B40FAB = new System.Windows.Forms.Label();
		nudDelayTurnTo = new System.Windows.Forms.NumericUpDown();
		label11 = new System.Windows.Forms.Label();
		nudSoLuotChay = new System.Windows.Forms.NumericUpDown();
		label10 = new System.Windows.Forms.Label();
		plGioiHanThoiGianChayTaiKhoan = new System.Windows.Forms.Panel();
		DA19C184 = new System.Windows.Forms.Label();
		nudThoiGianChayTaiKhoanTo = new System.Windows.Forms.NumericUpDown();
		nudThoiGianChayTaiKhoanFrom = new System.Windows.Forms.NumericUpDown();
		F29A6098 = new System.Windows.Forms.CheckBox();
		EFA6B80C = new System.Windows.Forms.CheckBox();
		ckbGioiHanThoiGianChayTaiKhoan = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)AD991DA9).BeginInit();
		D90B45AD.SuspendLayout();
		groupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudWallPosts).BeginInit();
		plCapNhatThongTin.SuspendLayout();
		groupBox5.SuspendLayout();
		grLogin.SuspendLayout();
		DE362133.SuspendLayout();
		E9105F91.SuspendLayout();
		plGioiHanThoiGianChayKichBan.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D18AFB29).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayKichBanFrom).BeginInit();
		C72CBA99.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTurnFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTurnTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuotChay).BeginInit();
		plGioiHanThoiGianChayTaiKhoan.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayTaiKhoanTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayTaiKhoanFrom).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.FromArgb(24, 119, 242);
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(2, 1);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(818, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(AD991DA9);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(818, 32);
		pnlHeader.TabIndex = 9;
		AD991DA9.Cursor = System.Windows.Forms.Cursors.Default;
		AD991DA9.Image = B912121A.D7043492;
		AD991DA9.Location = new System.Drawing.Point(3, 1);
		AD991DA9.Name = "pictureBox1";
		AD991DA9.Size = new System.Drawing.Size(34, 27);
		AD991DA9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		AD991DA9.TabIndex = 78;
		AD991DA9.TabStop = false;
		AD991DA9.Click += new System.EventHandler(AD991DA9_Click);
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(784, -2);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(818, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Cấu hình Tương tác";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(414, 374);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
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
		btnAdd.Location = new System.Drawing.Point(316, 374);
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
		E32D5688.AutoSize = true;
		E32D5688.Location = new System.Drawing.Point(10, 54);
		E32D5688.Name = "label3";
		E32D5688.Size = new System.Drawing.Size(102, 16);
		E32D5688.TabIndex = 3;
		E32D5688.Text = "Web đăng nhâ\u0323p:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(9, 24);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(100, 16);
		label2.TabIndex = 3;
		label2.Text = "Kiểu đăng nhâ\u0323p:";
		FB0B3322.AutoSize = true;
		FB0B3322.Cursor = System.Windows.Forms.Cursors.Hand;
		FB0B3322.Location = new System.Drawing.Point(13, 22);
		FB0B3322.Name = "ckbCreateProfile";
		FB0B3322.Size = new System.Drawing.Size(161, 20);
		FB0B3322.TabIndex = 2;
		FB0B3322.Text = "Sử dụng profile chrome";
		FB0B3322.UseVisualStyleBackColor = true;
		FB0B3322.CheckedChanged += new System.EventHandler(A2838C87);
		ckbGetCookie.AutoSize = true;
		ckbGetCookie.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGetCookie.Location = new System.Drawing.Point(21, 22);
		ckbGetCookie.Name = "ckbGetCookie";
		ckbGetCookie.Size = new System.Drawing.Size(134, 20);
		ckbGetCookie.TabIndex = 2;
		ckbGetCookie.Text = "Tự động lấy cookie";
		ckbGetCookie.UseVisualStyleBackColor = true;
		AC96A208.AutoSize = true;
		AC96A208.Cursor = System.Windows.Forms.Cursors.Hand;
		AC96A208.Location = new System.Drawing.Point(21, 235);
		AC96A208.Name = "ckbAllowFollow";
		AC96A208.Size = new System.Drawing.Size(187, 20);
		AC96A208.TabIndex = 2;
		AC96A208.Text = "Cho phe\u0301p ngươ\u0300i kha\u0301c Follow";
		AC96A208.UseVisualStyleBackColor = true;
		ckbCongKhaiBanBe.AutoSize = true;
		ckbCongKhaiBanBe.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCongKhaiBanBe.Location = new System.Drawing.Point(21, 183);
		ckbCongKhaiBanBe.Name = "ckbCongKhaiBanBe";
		ckbCongKhaiBanBe.Size = new System.Drawing.Size(187, 20);
		ckbCongKhaiBanBe.TabIndex = 2;
		ckbCongKhaiBanBe.Text = "Công khai danh sách bạn bè";
		ckbCongKhaiBanBe.UseVisualStyleBackColor = true;
		ckbLogOut.AutoSize = true;
		ckbLogOut.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLogOut.Location = new System.Drawing.Point(238, 287);
		ckbLogOut.Name = "ckbLogOut";
		ckbLogOut.Size = new System.Drawing.Size(140, 20);
		ckbLogOut.TabIndex = 2;
		ckbLogOut.Text = "Đăng xuất tài khoản";
		ckbLogOut.UseVisualStyleBackColor = true;
		ckbCapNhatThongTin.AutoSize = true;
		ckbCapNhatThongTin.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCapNhatThongTin.Location = new System.Drawing.Point(21, 48);
		ckbCapNhatThongTin.Name = "ckbCapNhatThongTin";
		ckbCapNhatThongTin.Size = new System.Drawing.Size(181, 20);
		ckbCapNhatThongTin.TabIndex = 2;
		ckbCapNhatThongTin.Text = "Tự động cập nhật thông tin";
		ckbCapNhatThongTin.UseVisualStyleBackColor = true;
		ckbCapNhatThongTin.CheckedChanged += new System.EventHandler(ckbCapNhatThongTinTruocKhiTuongTac_CheckedChanged);
		ckbCapNhatThongTin.Click += new System.EventHandler(ckbCapNhatThongTin_Click);
		ckbGetToken.AutoSize = true;
		ckbGetToken.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGetToken.Location = new System.Drawing.Point(166, 22);
		ckbGetToken.Name = "ckbGetToken";
		ckbGetToken.Size = new System.Drawing.Size(129, 20);
		ckbGetToken.TabIndex = 2;
		ckbGetToken.Text = "Tự động lấy token";
		ckbGetToken.UseVisualStyleBackColor = true;
		ckbGetToken.CheckedChanged += new System.EventHandler(ckbGetToken_CheckedChanged);
		ckbGetToken.Click += new System.EventHandler(ckbGetToken_Click);
		D90B45AD.BackColor = System.Drawing.Color.White;
		D90B45AD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D90B45AD.Controls.Add(groupBox6);
		D90B45AD.Controls.Add(groupBox5);
		D90B45AD.Controls.Add(ckbPublicPost);
		D90B45AD.Controls.Add(grLogin);
		D90B45AD.Controls.Add(btnAdd);
		D90B45AD.Controls.Add(D51A69AD);
		D90B45AD.Controls.Add(ckbDisableChatSettings);
		D90B45AD.Controls.Add(btnCancel);
		D90B45AD.Controls.Add(ckbCheckBanBeGoiY);
		D90B45AD.Controls.Add(ckbBatThongBaoDangNhap);
		D90B45AD.Controls.Add(DE362133);
		D90B45AD.Dock = System.Windows.Forms.DockStyle.Fill;
		D90B45AD.Location = new System.Drawing.Point(0, 0);
		D90B45AD.Name = "panel1";
		D90B45AD.Size = new System.Drawing.Size(820, 416);
		D90B45AD.TabIndex = 8;
		D90B45AD.Paint += new System.Windows.Forms.PaintEventHandler(DD0A4133);
		groupBox6.Controls.Add(nudWallPosts);
		groupBox6.Controls.Add(cbbLanguage);
		groupBox6.Controls.Add(cbbGetToken);
		groupBox6.Controls.Add(ckbWallPosts);
		groupBox6.Controls.Add(ckbCongKhaiBanBe);
		groupBox6.Controls.Add(AC96A208);
		groupBox6.Controls.Add(D02C0F93);
		groupBox6.Controls.Add(A714E21A);
		groupBox6.Controls.Add(E21E6922);
		groupBox6.Controls.Add(B71A3995);
		groupBox6.Controls.Add(ckbCapNhatThongTinTruocKhiTuongTac);
		groupBox6.Controls.Add(A61932AD);
		groupBox6.Controls.Add(ckbLogOut);
		groupBox6.Controls.Add(ckbCapNhatThongTin);
		groupBox6.Controls.Add(C286AD89);
		groupBox6.Controls.Add(ckbCauHinhTaiKhoan);
		groupBox6.Controls.Add(plCapNhatThongTin);
		groupBox6.Controls.Add(ckbGetCookie);
		groupBox6.Controls.Add(ckbGetToken);
		groupBox6.Location = new System.Drawing.Point(414, 44);
		groupBox6.Name = "groupBox6";
		groupBox6.Size = new System.Drawing.Size(394, 318);
		groupBox6.TabIndex = 13;
		groupBox6.TabStop = false;
		groupBox6.Text = "Sau khi tương tác";
		nudWallPosts.Location = new System.Drawing.Point(244, 260);
		nudWallPosts.Maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		nudWallPosts.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudWallPosts.Name = "nudWallPosts";
		nudWallPosts.Size = new System.Drawing.Size(51, 23);
		nudWallPosts.TabIndex = 156;
		nudWallPosts.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		cbbLanguage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
		cbbLanguage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		cbbLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbLanguage.DropDownWidth = 200;
		cbbLanguage.FormattingEnabled = true;
		cbbLanguage.Items.AddRange(new object[112]
		{
			"vi_VN|Tiếng Việt", "en_US|Tiếng Anh (Mỹ)", "af_ZA|Tiếng Afrikaans", "am_ET|Tiếng Amhara", "ar_AR|Tiếng Ả Rập", "as_IN|Tiếng Assam", "az_AZ|Tiếng Azerbaijan", "be_BY|Tiếng Belarus", "bg_BG|Tiếng Bungari", "bn_IN|Tiếng Bengali",
			"br_FR|Tiếng Breton", "bs_BA|Tiếng Bosnia", "ca_ES|Tiếng Ca-ta-lăng", "cb_IQ|Tiếng Kurd Sorani", "co_FR|Tiếng Corse", "cs_CZ|Tiếng Séc", "cx_PH|Tiếng Cebuano", "cy_GB|Tiếng Wales", "da_DK|Tiếng Đan Mạch", "de_DE|Tiếng Đức",
			"el_GR|Tiếng Hy Lạp", "en_GB|Tiếng Anh (Anh)", "eo_EO|Tiếng Esperanto", "es_ES|Tiếng Tây Ban Nha (Tây Ban Nha)", "es_LA|Tiếng Tây Ban Nha", "et_EE|Tiếng Estonia", "eu_ES|Tiếng Basque", "fa_IR|Tiếng Ba Tư", "ff_NG|Tiếng Fula", "fi_FI|Tiếng Phần Lan",
			"fo_FO|Tiếng Faroe", "fr_CA|Tiếng Pháp (Canada)", "fr_FR|Tiếng Pháp (Pháp)", "fy_NL|Tiếng Frisia", "ga_IE|Tiếng Ai-len", "gl_ES|Tiếng Galic", "gn_PY|Tiếng Guarani", "gu_IN|Tiếng Gujarati", "ha_NG|Tiếng Hausa", "he_IL|Tiếng Do Thái",
			"hi_IN|Tiếng Hin-di (Ấn Độ)", "hr_HR|Tiếng Croatia", "ht_HT|Tiếng Haitian Creole", "hu_HU|Tiếng Hungary", "hy_AM|Tiếng Armenia", "id_ID|Tiếng Indo", "ik_US|Tiếng Inupiaq", "is_IS|Tiếng Iceland", "it_IT|Tiếng Ý", "iu_CA|Tiếng Inuktitut",
			"ja_JP|Tiếng Nhật", "ja_KS|Tiếng Nhật (Kansai)", "jv_ID|Tiếng Java", "ka_GE|Tiếng Georgia", "kk_KZ|Tiếng Kazakh", "km_KH|Tiếng Khơ-me", "kn_IN|Tiếng Kannada", "ko_KR|Tiếng Hàn", "ku_TR|Tiếng Kurdish (Kurmanji)", "ky_KG|Tiếng Kyrgyz",
			"lo_LA|Tiếng Lào", "lt_LT|Tiếng Lithuania", "lv_LV|Tiếng Latvia", "mg_MG|Tiếng Malagasy", "mk_MK|Tiếng Macedoni", "ml_IN|Tiếng Malayalam", "mn_MN|Tiếng Mông Cổ", "mr_IN|Tiếng Marathi", "ms_MY|Tiếng Mã Lai", "mt_MT|Tiếng Malta",
			"my_MM|Tiếng Miến Điện", "nb_NO|Tiếng Na Uy (bokmal)", "ne_NP|Tiếng Nepan", "nl_BE|Tiếng Hà Lan-Bỉ", "nl_NL|Tiếng Hà Lan", "nn_NO|Tiếng Na-uy (nynorsk)", "or_IN|Tiếng Oriya", "pa_IN|Tiếng Punjabi", "pl_PL|Tiếng Ba Lan", "ps_AF|Tiếng Pashto",
			"pt_BR|Tiếng Bồ Đào Nha (Brazil)", "pt_PT|Tiếng Bồ Đào Nha (Bồ Đào Nha)", "ro_RO|Tiếng Rumani", "ru_RU|Tiếng Nga", "rw_RW|Tiếng Kinyarwanda", "sc_IT|Tiếng Sardinia", "si_LK|Tiếng Sinhala", "sk_SK|Tiếng Slovakia", "sl_SI|Tiếng Sloven", "sn_ZW|Tiếng Shona",
			"so_SO|Tiếng Somali", "sq_AL|Tiếng Albani", "sr_RS|Tiếng Serbia", "sv_SE|Tiếng Thụy Điển", "sw_KE|Tiếng Swahili", "sy_SY|Tiếng Syria", "sz_PL|Tiếng Silesia", "ta_IN|Tiếng Tamil", "te_IN|Tiếng Telugu", "tg_TJ|Tiếng Tajik",
			"th_TH|Tiếng Thái", "tl_PH|Tiếng Philippines", "tr_TR|Tiếng Thổ Nhĩ Kỳ", "tt_RU|Tiê\u0301ng Tatar", "tz_MA|Tiếng Tamazight", "uk_UA|Tiếng U-krai-na", "ur_PK|Tiếng Urdu", "uz_UZ|Tiếng Uzbek", "zh_CN|Tiếng Trung giản thể (Trung Quốc)", "zh_HK|Tiếng Trung phồn thể (Hồng Kông)",
			"zh_TW|Tiếng Trung phồn thể (Đài Loan)", "zz_TR|Tiếng Zaza"
		});
		cbbLanguage.Location = new System.Drawing.Point(146, 285);
		cbbLanguage.Name = "cbbLanguage";
		cbbLanguage.Size = new System.Drawing.Size(49, 24);
		cbbLanguage.TabIndex = 155;
		cbbGetToken.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbGetToken.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbGetToken.DropDownWidth = 120;
		cbbGetToken.FormattingEnabled = true;
		cbbGetToken.Location = new System.Drawing.Point(291, 20);
		cbbGetToken.Name = "cbbGetToken";
		cbbGetToken.Size = new System.Drawing.Size(96, 24);
		cbbGetToken.TabIndex = 10;
		ckbWallPosts.AutoSize = true;
		ckbWallPosts.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWallPosts.Location = new System.Drawing.Point(21, 261);
		ckbWallPosts.Name = "ckbWallPosts";
		ckbWallPosts.Size = new System.Drawing.Size(225, 20);
		ckbWallPosts.TabIndex = 0;
		ckbWallPosts.Text = "Đếm số bài viết trên tường (tô\u0301i đa)";
		ckbWallPosts.UseVisualStyleBackColor = true;
		ckbWallPosts.CheckedChanged += new System.EventHandler(B41C4580);
		D02C0F93.AutoSize = true;
		D02C0F93.Cursor = System.Windows.Forms.Cursors.Hand;
		D02C0F93.Location = new System.Drawing.Point(21, 287);
		D02C0F93.Name = "ckbDoiNgonNgu";
		D02C0F93.Size = new System.Drawing.Size(103, 20);
		D02C0F93.TabIndex = 2;
		D02C0F93.Text = "Đô\u0309i ngôn ngư\u0303";
		D02C0F93.UseVisualStyleBackColor = true;
		D02C0F93.CheckedChanged += new System.EventHandler(D89EEE8E);
		A714E21A.AutoSize = true;
		A714E21A.Cursor = System.Windows.Forms.Cursors.Hand;
		A714E21A.Location = new System.Drawing.Point(238, 209);
		A714E21A.Name = "ckbCheckPasswordCorrect";
		A714E21A.Size = new System.Drawing.Size(133, 20);
		A714E21A.TabIndex = 2;
		A714E21A.Text = "Kiê\u0309m tra password";
		A714E21A.UseVisualStyleBackColor = true;
		E21E6922.AutoSize = true;
		E21E6922.Cursor = System.Windows.Forms.Cursors.Hand;
		E21E6922.Location = new System.Drawing.Point(238, 183);
		E21E6922.Name = "ckbCheckCreateProfile";
		E21E6922.Size = new System.Drawing.Size(140, 20);
		E21E6922.TabIndex = 2;
		E21E6922.Text = "Check create profile";
		E21E6922.UseVisualStyleBackColor = true;
		B71A3995.AutoSize = true;
		B71A3995.Cursor = System.Windows.Forms.Cursors.Hand;
		B71A3995.Location = new System.Drawing.Point(137, 344);
		B71A3995.Name = "ckbCheckSpam";
		B71A3995.Size = new System.Drawing.Size(95, 20);
		B71A3995.TabIndex = 2;
		B71A3995.Text = "Check spam";
		B71A3995.UseVisualStyleBackColor = true;
		ckbCapNhatThongTinTruocKhiTuongTac.AutoSize = true;
		ckbCapNhatThongTinTruocKhiTuongTac.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCapNhatThongTinTruocKhiTuongTac.Location = new System.Drawing.Point(255, 48);
		ckbCapNhatThongTinTruocKhiTuongTac.Name = "ckbCapNhatThongTinTruocKhiTuongTac";
		ckbCapNhatThongTinTruocKhiTuongTac.Size = new System.Drawing.Size(138, 20);
		ckbCapNhatThongTinTruocKhiTuongTac.TabIndex = 2;
		ckbCapNhatThongTinTruocKhiTuongTac.Text = "Trươ\u0301c khi tương ta\u0301c";
		ckbCapNhatThongTinTruocKhiTuongTac.UseVisualStyleBackColor = true;
		ckbCapNhatThongTinTruocKhiTuongTac.Visible = false;
		ckbCapNhatThongTinTruocKhiTuongTac.CheckedChanged += new System.EventHandler(ckbCapNhatThongTinTruocKhiTuongTac_CheckedChanged);
		A61932AD.AutoSize = true;
		A61932AD.Cursor = System.Windows.Forms.Cursors.Hand;
		A61932AD.Location = new System.Drawing.Point(238, 235);
		A61932AD.Name = "ckbCheckMetaVerified";
		A61932AD.Size = new System.Drawing.Size(140, 20);
		A61932AD.TabIndex = 2;
		A61932AD.Text = "Check Meta Verified";
		A61932AD.UseVisualStyleBackColor = true;
		C286AD89.AutoSize = true;
		C286AD89.Cursor = System.Windows.Forms.Cursors.Hand;
		C286AD89.Location = new System.Drawing.Point(21, 209);
		C286AD89.Name = "ckbReviewTag";
		C286AD89.Size = new System.Drawing.Size(188, 20);
		C286AD89.TabIndex = 2;
		C286AD89.Text = "Bật duyệt bài viết trên tường";
		C286AD89.UseVisualStyleBackColor = true;
		ckbCauHinhTaiKhoan.AutoSize = true;
		ckbCauHinhTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCauHinhTaiKhoan.Location = new System.Drawing.Point(238, 338);
		ckbCauHinhTaiKhoan.Name = "ckbCauHinhTaiKhoan";
		ckbCauHinhTaiKhoan.Size = new System.Drawing.Size(132, 20);
		ckbCauHinhTaiKhoan.TabIndex = 8;
		ckbCauHinhTaiKhoan.Text = "Cấu hình tài khoản";
		ckbCauHinhTaiKhoan.UseVisualStyleBackColor = true;
		plCapNhatThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCapNhatThongTin.Controls.Add(ckbHometown);
		plCapNhatThongTin.Controls.Add(ckbLocation);
		plCapNhatThongTin.Controls.Add(E31179BB);
		plCapNhatThongTin.Controls.Add(ckbPagePro5);
		plCapNhatThongTin.Controls.Add(ckbEmail);
		plCapNhatThongTin.Controls.Add(ABAA9B0E);
		plCapNhatThongTin.Controls.Add(ckbFbBlock);
		plCapNhatThongTin.Controls.Add(ckbAds);
		plCapNhatThongTin.Controls.Add(ACA65285);
		plCapNhatThongTin.Controls.Add(ckbAvatar);
		plCapNhatThongTin.Controls.Add(ckbPhone);
		plCapNhatThongTin.Controls.Add(ckbFollow);
		plCapNhatThongTin.Controls.Add(A03EB0A6);
		plCapNhatThongTin.Controls.Add(ckbFriend);
		plCapNhatThongTin.Controls.Add(ckbBirthday);
		plCapNhatThongTin.Controls.Add(ckbGender);
		plCapNhatThongTin.Controls.Add(DBA88934);
		plCapNhatThongTin.Location = new System.Drawing.Point(21, 70);
		plCapNhatThongTin.Name = "plCapNhatThongTin";
		plCapNhatThongTin.Size = new System.Drawing.Size(366, 107);
		plCapNhatThongTin.TabIndex = 14;
		ckbHometown.AutoSize = true;
		ckbHometown.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHometown.Location = new System.Drawing.Point(95, 82);
		ckbHometown.Name = "ckbHometown";
		ckbHometown.Size = new System.Drawing.Size(163, 20);
		ckbHometown.TabIndex = 0;
		ckbHometown.Text = "Hometown, Current City";
		ckbHometown.UseVisualStyleBackColor = true;
		ckbLocation.AutoSize = true;
		ckbLocation.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLocation.Location = new System.Drawing.Point(4, 82);
		ckbLocation.Name = "ckbLocation";
		ckbLocation.Size = new System.Drawing.Size(73, 20);
		ckbLocation.TabIndex = 0;
		ckbLocation.Text = "Location";
		ckbLocation.UseVisualStyleBackColor = true;
		E31179BB.AutoSize = true;
		E31179BB.Cursor = System.Windows.Forms.Cursors.Hand;
		E31179BB.Location = new System.Drawing.Point(282, 4);
		E31179BB.Name = "ckbNgayTao";
		E31179BB.Size = new System.Drawing.Size(76, 20);
		E31179BB.TabIndex = 0;
		E31179BB.Text = "Ngày tạo";
		E31179BB.UseVisualStyleBackColor = true;
		ckbPagePro5.AutoSize = true;
		ckbPagePro5.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbPagePro5.Location = new System.Drawing.Point(4, 56);
		ckbPagePro5.Name = "ckbPagePro5";
		ckbPagePro5.Size = new System.Drawing.Size(54, 20);
		ckbPagePro5.TabIndex = 1;
		ckbPagePro5.Text = "Page";
		ckbPagePro5.UseVisualStyleBackColor = true;
		ckbEmail.AutoSize = true;
		ckbEmail.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbEmail.Location = new System.Drawing.Point(216, 4);
		ckbEmail.Name = "ckbEmail";
		ckbEmail.Size = new System.Drawing.Size(57, 20);
		ckbEmail.TabIndex = 1;
		ckbEmail.Text = "Email";
		ckbEmail.UseVisualStyleBackColor = true;
		ABAA9B0E.AutoSize = true;
		ABAA9B0E.Cursor = System.Windows.Forms.Cursors.Hand;
		ABAA9B0E.Location = new System.Drawing.Point(67, 56);
		ABAA9B0E.Name = "ckbBM";
		ABAA9B0E.Size = new System.Drawing.Size(43, 20);
		ABAA9B0E.TabIndex = 0;
		ABAA9B0E.Text = "BM";
		ABAA9B0E.UseVisualStyleBackColor = true;
		ckbFbBlock.AutoSize = true;
		ckbFbBlock.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFbBlock.Location = new System.Drawing.Point(282, 82);
		ckbFbBlock.Name = "ckbFbBlock";
		ckbFbBlock.Size = new System.Drawing.Size(73, 20);
		ckbFbBlock.TabIndex = 0;
		ckbFbBlock.Text = "Fb Block";
		ckbFbBlock.UseVisualStyleBackColor = true;
		ckbAds.AutoSize = true;
		ckbAds.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAds.Location = new System.Drawing.Point(216, 56);
		ckbAds.Name = "ckbAds";
		ckbAds.Size = new System.Drawing.Size(47, 20);
		ckbAds.TabIndex = 0;
		ckbAds.Text = "Ads";
		ckbAds.UseVisualStyleBackColor = true;
		ACA65285.AutoSize = true;
		ACA65285.Cursor = System.Windows.Forms.Cursors.Hand;
		ACA65285.Location = new System.Drawing.Point(140, 56);
		ACA65285.Name = "ckbDating";
		ACA65285.Size = new System.Drawing.Size(62, 20);
		ACA65285.TabIndex = 0;
		ACA65285.Text = "Dating";
		ACA65285.UseVisualStyleBackColor = true;
		ckbAvatar.AutoSize = true;
		ckbAvatar.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAvatar.Location = new System.Drawing.Point(282, 30);
		ckbAvatar.Name = "ckbAvatar";
		ckbAvatar.Size = new System.Drawing.Size(63, 20);
		ckbAvatar.TabIndex = 0;
		ckbAvatar.Text = "Avatar";
		ckbAvatar.UseVisualStyleBackColor = true;
		ckbPhone.AutoSize = true;
		ckbPhone.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbPhone.Location = new System.Drawing.Point(216, 30);
		ckbPhone.Name = "ckbPhone";
		ckbPhone.Size = new System.Drawing.Size(61, 20);
		ckbPhone.TabIndex = 0;
		ckbPhone.Text = "Phone";
		ckbPhone.UseVisualStyleBackColor = true;
		ckbFollow.AutoSize = true;
		ckbFollow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFollow.Location = new System.Drawing.Point(140, 30);
		ckbFollow.Name = "ckbFollow";
		ckbFollow.Size = new System.Drawing.Size(63, 20);
		ckbFollow.TabIndex = 0;
		ckbFollow.Text = "Follow";
		ckbFollow.UseVisualStyleBackColor = true;
		A03EB0A6.AutoSize = true;
		A03EB0A6.Cursor = System.Windows.Forms.Cursors.Hand;
		A03EB0A6.Location = new System.Drawing.Point(67, 30);
		A03EB0A6.Name = "ckbGroup";
		A03EB0A6.Size = new System.Drawing.Size(60, 20);
		A03EB0A6.TabIndex = 0;
		A03EB0A6.Text = "Group";
		A03EB0A6.UseVisualStyleBackColor = true;
		A03EB0A6.Click += new System.EventHandler(A03EB0A6_Click);
		ckbFriend.AutoSize = true;
		ckbFriend.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFriend.Location = new System.Drawing.Point(4, 30);
		ckbFriend.Name = "ckbFriend";
		ckbFriend.Size = new System.Drawing.Size(62, 20);
		ckbFriend.TabIndex = 0;
		ckbFriend.Text = "Friend";
		ckbFriend.UseVisualStyleBackColor = true;
		ckbBirthday.AutoSize = true;
		ckbBirthday.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBirthday.Location = new System.Drawing.Point(140, 4);
		ckbBirthday.Name = "ckbBirthday";
		ckbBirthday.Size = new System.Drawing.Size(72, 20);
		ckbBirthday.TabIndex = 0;
		ckbBirthday.Text = "Birthday";
		ckbBirthday.UseVisualStyleBackColor = true;
		ckbGender.AutoSize = true;
		ckbGender.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGender.Location = new System.Drawing.Point(67, 4);
		ckbGender.Name = "ckbGender";
		ckbGender.Size = new System.Drawing.Size(72, 20);
		ckbGender.TabIndex = 0;
		ckbGender.Text = "Giới tính";
		ckbGender.UseVisualStyleBackColor = true;
		DBA88934.AutoSize = true;
		DBA88934.Cursor = System.Windows.Forms.Cursors.Hand;
		DBA88934.Location = new System.Drawing.Point(4, 4);
		DBA88934.Name = "ckbName";
		DBA88934.Size = new System.Drawing.Size(59, 20);
		DBA88934.TabIndex = 0;
		DBA88934.Text = "Name";
		DBA88934.UseVisualStyleBackColor = true;
		groupBox5.Controls.Add(ckbXoaProfile);
		groupBox5.Controls.Add(F3B3D928);
		groupBox5.Controls.Add(FB0B3322);
		groupBox5.Controls.Add(EABCD333);
		groupBox5.Controls.Add(C294452D);
		groupBox5.Location = new System.Drawing.Point(11, 44);
		groupBox5.Name = "groupBox5";
		groupBox5.Size = new System.Drawing.Size(397, 72);
		groupBox5.TabIndex = 13;
		groupBox5.TabStop = false;
		groupBox5.Text = "Trước khi chạy";
		ckbXoaProfile.AutoSize = true;
		ckbXoaProfile.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaProfile.Location = new System.Drawing.Point(224, 22);
		ckbXoaProfile.Name = "ckbXoaProfile";
		ckbXoaProfile.Size = new System.Drawing.Size(135, 20);
		ckbXoaProfile.TabIndex = 16;
		ckbXoaProfile.Text = "Xoá profile chrome";
		ckbXoaProfile.UseVisualStyleBackColor = true;
		F3B3D928.AutoSize = true;
		F3B3D928.Cursor = System.Windows.Forms.Cursors.Hand;
		F3B3D928.Location = new System.Drawing.Point(224, 46);
		F3B3D928.Name = "ckbRandomThuTuTaiKhoan";
		F3B3D928.Size = new System.Drawing.Size(170, 20);
		F3B3D928.TabIndex = 15;
		F3B3D928.Text = "Xáo trộn thứ tự tài khoản";
		F3B3D928.UseVisualStyleBackColor = true;
		EABCD333.AutoSize = true;
		EABCD333.Cursor = System.Windows.Forms.Cursors.Hand;
		EABCD333.Location = new System.Drawing.Point(13, 46);
		EABCD333.Name = "ckbCheckLiveUid";
		EABCD333.Size = new System.Drawing.Size(135, 20);
		EABCD333.TabIndex = 2;
		EABCD333.Text = "Check wall account";
		EABCD333.UseVisualStyleBackColor = true;
		C294452D.AutoSize = true;
		C294452D.Cursor = System.Windows.Forms.Cursors.Hand;
		C294452D.Location = new System.Drawing.Point(224, 22);
		C294452D.Name = "ckbXoaCache";
		C294452D.Size = new System.Drawing.Size(132, 20);
		C294452D.TabIndex = 9;
		C294452D.Text = "Xoá cache chrome";
		C294452D.UseVisualStyleBackColor = true;
		ckbPublicPost.AutoSize = true;
		ckbPublicPost.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbPublicPost.Location = new System.Drawing.Point(512, 388);
		ckbPublicPost.Name = "ckbPublicPost";
		ckbPublicPost.Size = new System.Drawing.Size(247, 20);
		ckbPublicPost.TabIndex = 0;
		ckbPublicPost.Text = "Đặt chế độ công khai khi đăng bài (ẩn)";
		ckbPublicPost.UseVisualStyleBackColor = true;
		grLogin.Controls.Add(EF991E34);
		grLogin.Controls.Add(label2);
		grLogin.Controls.Add(button1);
		grLogin.Controls.Add(cbbFacebookWeb);
		grLogin.Controls.Add(E32D5688);
		grLogin.Controls.Add(cbbTypeLogin);
		grLogin.Controls.Add(F5AE228F);
		grLogin.Location = new System.Drawing.Point(11, 122);
		grLogin.Name = "grLogin";
		grLogin.Size = new System.Drawing.Size(397, 82);
		grLogin.TabIndex = 12;
		grLogin.TabStop = false;
		grLogin.Text = "Đăng nhập";
		EF991E34.BackColor = System.Drawing.Color.White;
		EF991E34.BackgroundImage = (System.Drawing.Image)resources.GetObject("button2.BackgroundImage");
		EF991E34.Cursor = System.Windows.Forms.Cursors.Hand;
		EF991E34.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		EF991E34.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EF991E34.Location = new System.Drawing.Point(341, 8);
		EF991E34.Name = "button2";
		EF991E34.Size = new System.Drawing.Size(25, 25);
		EF991E34.TabIndex = 160;
		EF991E34.UseVisualStyleBackColor = false;
		EF991E34.Click += new System.EventHandler(EF991E34_Click);
		button1.BackColor = System.Drawing.Color.White;
		button1.BackgroundImage = (System.Drawing.Image)resources.GetObject("button1.BackgroundImage");
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Location = new System.Drawing.Point(372, 8);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(25, 25);
		button1.TabIndex = 161;
		button1.UseVisualStyleBackColor = false;
		button1.Click += new System.EventHandler(button1_Click);
		cbbFacebookWeb.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbFacebookWeb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbFacebookWeb.DropDownWidth = 120;
		cbbFacebookWeb.FormattingEnabled = true;
		cbbFacebookWeb.Items.AddRange(new object[4] { "m.fb", "www", "mbasic", "www->m.fb" });
		cbbFacebookWeb.Location = new System.Drawing.Point(118, 51);
		cbbFacebookWeb.Name = "cbbFacebookWeb";
		cbbFacebookWeb.Size = new System.Drawing.Size(181, 24);
		cbbFacebookWeb.TabIndex = 10;
		cbbTypeLogin.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeLogin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeLogin.DropDownWidth = 120;
		cbbTypeLogin.FormattingEnabled = true;
		cbbTypeLogin.Items.AddRange(new object[4] { "Uid|Pass", "Email|Pass", "Cookie", "Cookie>Pass" });
		cbbTypeLogin.Location = new System.Drawing.Point(118, 21);
		cbbTypeLogin.Name = "cbbTypeLogin";
		cbbTypeLogin.Size = new System.Drawing.Size(181, 24);
		cbbTypeLogin.TabIndex = 10;
		F5AE228F.AutoSize = true;
		F5AE228F.Cursor = System.Windows.Forms.Cursors.Hand;
		F5AE228F.Location = new System.Drawing.Point(12, 81);
		F5AE228F.Name = "ckbDontSaveBrowser";
		F5AE228F.Size = new System.Drawing.Size(244, 20);
		F5AE228F.TabIndex = 2;
		F5AE228F.Text = "Không lưu trình duyệt khi facebook hỏi";
		F5AE228F.UseVisualStyleBackColor = true;
		D51A69AD.AutoSize = true;
		D51A69AD.Cursor = System.Windows.Forms.Cursors.Hand;
		D51A69AD.Location = new System.Drawing.Point(652, 365);
		D51A69AD.Name = "ckbPrivateInfo";
		D51A69AD.Size = new System.Drawing.Size(149, 20);
		D51A69AD.TabIndex = 2;
		D51A69AD.Text = "Â\u0309n thông tin nick (ẩn)";
		D51A69AD.UseVisualStyleBackColor = true;
		ckbDisableChatSettings.AutoSize = true;
		ckbDisableChatSettings.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDisableChatSettings.Location = new System.Drawing.Point(512, 365);
		ckbDisableChatSettings.Name = "ckbDisableChatSettings";
		ckbDisableChatSettings.Size = new System.Drawing.Size(140, 20);
		ckbDisableChatSettings.TabIndex = 2;
		ckbDisableChatSettings.Text = "Tắt Popup chat (ẩn)";
		ckbDisableChatSettings.UseVisualStyleBackColor = true;
		ckbCheckBanBeGoiY.AutoSize = true;
		ckbCheckBanBeGoiY.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCheckBanBeGoiY.Location = new System.Drawing.Point(1028, 643);
		ckbCheckBanBeGoiY.Name = "ckbCheckBanBeGoiY";
		ckbCheckBanBeGoiY.Size = new System.Drawing.Size(134, 20);
		ckbCheckBanBeGoiY.TabIndex = 9;
		ckbCheckBanBeGoiY.Text = "Check bạn bè gợi ý";
		ckbCheckBanBeGoiY.UseVisualStyleBackColor = true;
		ckbCheckBanBeGoiY.Visible = false;
		ckbBatThongBaoDangNhap.AutoSize = true;
		ckbBatThongBaoDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBatThongBaoDangNhap.Location = new System.Drawing.Point(1028, 614);
		ckbBatThongBaoDangNhap.Name = "ckbBatThongBaoDangNhap";
		ckbBatThongBaoDangNhap.Size = new System.Drawing.Size(169, 20);
		ckbBatThongBaoDangNhap.TabIndex = 7;
		ckbBatThongBaoDangNhap.Text = "Bật thông báo đăng nhập";
		ckbBatThongBaoDangNhap.UseVisualStyleBackColor = true;
		ckbBatThongBaoDangNhap.Visible = false;
		DE362133.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		DE362133.Controls.Add(E9105F91);
		DE362133.Controls.Add(ckbChayKichBanDaGan);
		DE362133.Controls.Add(btnDown);
		DE362133.Controls.Add(FF0B752C);
		DE362133.Controls.Add(plGioiHanThoiGianChayKichBan);
		DE362133.Controls.Add(C72CBA99);
		DE362133.Controls.Add(plGioiHanThoiGianChayTaiKhoan);
		DE362133.Controls.Add(F29A6098);
		DE362133.Controls.Add(EFA6B80C);
		DE362133.Controls.Add(ckbGioiHanThoiGianChayTaiKhoan);
		DE362133.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DE362133.Location = new System.Drawing.Point(11, 210);
		DE362133.Name = "groupBox2";
		DE362133.Size = new System.Drawing.Size(397, 152);
		DE362133.TabIndex = 7;
		DE362133.TabStop = false;
		DE362133.Text = "Tương tác";
		E9105F91.Controls.Add(label1);
		E9105F91.Controls.Add(cbbKichBan);
		E9105F91.Controls.Add(btnQuanLyKichBan);
		E9105F91.Location = new System.Drawing.Point(7, 41);
		E9105F91.Name = "plChonKichBan";
		E9105F91.Size = new System.Drawing.Size(387, 26);
		E9105F91.TabIndex = 14;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(3, 4);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(92, 16);
		label1.TabIndex = 0;
		label1.Text = "Chọn kịch bản:";
		cbbKichBan.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbKichBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbKichBan.DropDownWidth = 300;
		cbbKichBan.FormattingEnabled = true;
		cbbKichBan.Location = new System.Drawing.Point(102, 1);
		cbbKichBan.Name = "cbbKichBan";
		cbbKichBan.Size = new System.Drawing.Size(164, 24);
		cbbKichBan.TabIndex = 1;
		btnQuanLyKichBan.Cursor = System.Windows.Forms.Cursors.Hand;
		btnQuanLyKichBan.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnQuanLyKichBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnQuanLyKichBan.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnQuanLyKichBan.Location = new System.Drawing.Point(272, 1);
		btnQuanLyKichBan.Name = "btnQuanLyKichBan";
		btnQuanLyKichBan.Size = new System.Drawing.Size(112, 24);
		btnQuanLyKichBan.TabIndex = 1;
		btnQuanLyKichBan.Text = "Quản lý kịch bản";
		btnQuanLyKichBan.Click += new System.EventHandler(btnQuanLyKichBan_Click);
		ckbChayKichBanDaGan.AutoSize = true;
		ckbChayKichBanDaGan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbChayKichBanDaGan.Location = new System.Drawing.Point(12, 17);
		ckbChayKichBanDaGan.Name = "ckbChayKichBanDaGan";
		ckbChayKichBanDaGan.Size = new System.Drawing.Size(234, 20);
		ckbChayKichBanDaGan.TabIndex = 162;
		ckbChayKichBanDaGan.Text = "Chạy kịch bản đã gán từng tài khoản";
		ckbChayKichBanDaGan.UseVisualStyleBackColor = true;
		ckbChayKichBanDaGan.Visible = false;
		ckbChayKichBanDaGan.CheckedChanged += new System.EventHandler(ckbChayKichBanDaGan_CheckedChanged);
		btnDown.BackColor = System.Drawing.Color.White;
		btnDown.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnDown.BackgroundImage");
		btnDown.Cursor = System.Windows.Forms.Cursors.Hand;
		btnDown.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnDown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnDown.Location = new System.Drawing.Point(341, 8);
		btnDown.Name = "btnDown";
		btnDown.Size = new System.Drawing.Size(25, 25);
		btnDown.TabIndex = 160;
		btnDown.UseVisualStyleBackColor = false;
		btnDown.Click += new System.EventHandler(CD0C9F8E);
		FF0B752C.BackColor = System.Drawing.Color.White;
		FF0B752C.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnUp.BackgroundImage");
		FF0B752C.Cursor = System.Windows.Forms.Cursors.Hand;
		FF0B752C.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		FF0B752C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FF0B752C.Location = new System.Drawing.Point(372, 8);
		FF0B752C.Name = "btnUp";
		FF0B752C.Size = new System.Drawing.Size(25, 25);
		FF0B752C.TabIndex = 161;
		FF0B752C.UseVisualStyleBackColor = false;
		FF0B752C.Click += new System.EventHandler(FF0B752C_Click);
		plGioiHanThoiGianChayKichBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plGioiHanThoiGianChayKichBan.Controls.Add(label7);
		plGioiHanThoiGianChayKichBan.Controls.Add(D18AFB29);
		plGioiHanThoiGianChayKichBan.Controls.Add(nudThoiGianChayKichBanFrom);
		plGioiHanThoiGianChayKichBan.Location = new System.Drawing.Point(269, 118);
		plGioiHanThoiGianChayKichBan.Name = "plGioiHanThoiGianChayKichBan";
		plGioiHanThoiGianChayKichBan.Size = new System.Drawing.Size(121, 27);
		plGioiHanThoiGianChayKichBan.TabIndex = 17;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(50, 4);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(18, 16);
		label7.TabIndex = 4;
		label7.Text = ">";
		D18AFB29.Location = new System.Drawing.Point(69, 1);
		D18AFB29.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		D18AFB29.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		D18AFB29.Name = "nudThoiGianChayKichBanTo";
		D18AFB29.Size = new System.Drawing.Size(48, 23);
		D18AFB29.TabIndex = 3;
		D18AFB29.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudThoiGianChayKichBanFrom.Location = new System.Drawing.Point(1, 1);
		nudThoiGianChayKichBanFrom.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudThoiGianChayKichBanFrom.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudThoiGianChayKichBanFrom.Name = "nudThoiGianChayKichBanFrom";
		nudThoiGianChayKichBanFrom.Size = new System.Drawing.Size(48, 23);
		nudThoiGianChayKichBanFrom.TabIndex = 3;
		nudThoiGianChayKichBanFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		C72CBA99.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C72CBA99.Controls.Add(label6);
		C72CBA99.Controls.Add(BE97D22E);
		C72CBA99.Controls.Add(nudDelayTurnFrom);
		C72CBA99.Controls.Add(F3B40FAB);
		C72CBA99.Controls.Add(nudDelayTurnTo);
		C72CBA99.Controls.Add(label11);
		C72CBA99.Controls.Add(nudSoLuotChay);
		C72CBA99.Controls.Add(label10);
		C72CBA99.Location = new System.Drawing.Point(32, 173);
		C72CBA99.Name = "plRepeatAll";
		C72CBA99.Size = new System.Drawing.Size(358, 64);
		C72CBA99.TabIndex = 13;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(3, 8);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(83, 16);
		label6.TabIndex = 5;
		label6.Text = "Sô\u0301 lươ\u0323t cha\u0323y:";
		BE97D22E.AutoSize = true;
		BE97D22E.Location = new System.Drawing.Point(3, 36);
		BE97D22E.Name = "label4";
		BE97D22E.Size = new System.Drawing.Size(144, 16);
		BE97D22E.TabIndex = 6;
		BE97D22E.Text = "Chờ cha\u0323y lươ\u0323t tiê\u0301p theo:";
		nudDelayTurnFrom.Location = new System.Drawing.Point(154, 34);
		nudDelayTurnFrom.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudDelayTurnFrom.Name = "nudDelayTurnFrom";
		nudDelayTurnFrom.Size = new System.Drawing.Size(65, 23);
		nudDelayTurnFrom.TabIndex = 9;
		F3B40FAB.Location = new System.Drawing.Point(222, 9);
		F3B40FAB.Name = "label5";
		F3B40FAB.Size = new System.Drawing.Size(30, 16);
		F3B40FAB.TabIndex = 10;
		F3B40FAB.Text = "lươ\u0323t";
		F3B40FAB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F3B40FAB.Click += new System.EventHandler(F3B40FAB_Click);
		nudDelayTurnTo.Location = new System.Drawing.Point(244, 34);
		nudDelayTurnTo.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudDelayTurnTo.Name = "nudDelayTurnTo";
		nudDelayTurnTo.Size = new System.Drawing.Size(65, 23);
		nudDelayTurnTo.TabIndex = 8;
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(310, 37);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(32, 16);
		label11.TabIndex = 11;
		label11.Text = "phút";
		nudSoLuotChay.Location = new System.Drawing.Point(154, 6);
		nudSoLuotChay.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudSoLuotChay.Minimum = new decimal(new int[4] { 2, 0, 0, 0 });
		nudSoLuotChay.Name = "nudSoLuotChay";
		nudSoLuotChay.Size = new System.Drawing.Size(65, 23);
		nudSoLuotChay.TabIndex = 7;
		nudSoLuotChay.Value = new decimal(new int[4] { 2, 0, 0, 0 });
		label10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label10.Location = new System.Drawing.Point(219, 37);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(24, 16);
		label10.TabIndex = 12;
		label10.Text = ">";
		label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		plGioiHanThoiGianChayTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plGioiHanThoiGianChayTaiKhoan.Controls.Add(DA19C184);
		plGioiHanThoiGianChayTaiKhoan.Controls.Add(nudThoiGianChayTaiKhoanTo);
		plGioiHanThoiGianChayTaiKhoan.Controls.Add(nudThoiGianChayTaiKhoanFrom);
		plGioiHanThoiGianChayTaiKhoan.Location = new System.Drawing.Point(269, 82);
		plGioiHanThoiGianChayTaiKhoan.Name = "plGioiHanThoiGianChayTaiKhoan";
		plGioiHanThoiGianChayTaiKhoan.Size = new System.Drawing.Size(121, 27);
		plGioiHanThoiGianChayTaiKhoan.TabIndex = 18;
		DA19C184.AutoSize = true;
		DA19C184.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DA19C184.Location = new System.Drawing.Point(50, 4);
		DA19C184.Name = "label13";
		DA19C184.Size = new System.Drawing.Size(18, 16);
		DA19C184.TabIndex = 4;
		DA19C184.Text = ">";
		nudThoiGianChayTaiKhoanTo.Location = new System.Drawing.Point(69, 1);
		nudThoiGianChayTaiKhoanTo.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudThoiGianChayTaiKhoanTo.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudThoiGianChayTaiKhoanTo.Name = "nudThoiGianChayTaiKhoanTo";
		nudThoiGianChayTaiKhoanTo.Size = new System.Drawing.Size(48, 23);
		nudThoiGianChayTaiKhoanTo.TabIndex = 3;
		nudThoiGianChayTaiKhoanTo.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		nudThoiGianChayTaiKhoanFrom.Location = new System.Drawing.Point(1, 1);
		nudThoiGianChayTaiKhoanFrom.Maximum = new decimal(new int[4] { 276447231, 23283, 0, 0 });
		nudThoiGianChayTaiKhoanFrom.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudThoiGianChayTaiKhoanFrom.Name = "nudThoiGianChayTaiKhoanFrom";
		nudThoiGianChayTaiKhoanFrom.Size = new System.Drawing.Size(48, 23);
		nudThoiGianChayTaiKhoanFrom.TabIndex = 3;
		nudThoiGianChayTaiKhoanFrom.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		F29A6098.AutoSize = true;
		F29A6098.Cursor = System.Windows.Forms.Cursors.Hand;
		F29A6098.Location = new System.Drawing.Point(12, 122);
		F29A6098.Name = "ckbGioiHanThoiGianChayKichBan";
		F29A6098.Size = new System.Drawing.Size(246, 20);
		F29A6098.TabIndex = 15;
		F29A6098.Text = "Giới hạn thời gian chạy/kịch bản (phút)";
		F29A6098.UseVisualStyleBackColor = true;
		F29A6098.CheckedChanged += new System.EventHandler(F29A6098_CheckedChanged);
		EFA6B80C.AutoSize = true;
		EFA6B80C.Cursor = System.Windows.Forms.Cursors.Hand;
		EFA6B80C.Location = new System.Drawing.Point(12, 151);
		EFA6B80C.Name = "ckbRepeatAll";
		EFA6B80C.Size = new System.Drawing.Size(344, 20);
		EFA6B80C.TabIndex = 2;
		EFA6B80C.Text = "Chạy tương tác lại toàn bộ tài khoản sau khi hoàn thành";
		EFA6B80C.UseVisualStyleBackColor = true;
		EFA6B80C.CheckedChanged += new System.EventHandler(EFA6B80C_CheckedChanged);
		ckbGioiHanThoiGianChayTaiKhoan.AutoSize = true;
		ckbGioiHanThoiGianChayTaiKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGioiHanThoiGianChayTaiKhoan.Location = new System.Drawing.Point(12, 85);
		ckbGioiHanThoiGianChayTaiKhoan.Name = "ckbGioiHanThoiGianChayTaiKhoan";
		ckbGioiHanThoiGianChayTaiKhoan.Size = new System.Drawing.Size(249, 20);
		ckbGioiHanThoiGianChayTaiKhoan.TabIndex = 16;
		ckbGioiHanThoiGianChayTaiKhoan.Text = "Giới hạn thời gian chạy/tài khoản (giây)";
		ckbGioiHanThoiGianChayTaiKhoan.UseVisualStyleBackColor = true;
		ckbGioiHanThoiGianChayTaiKhoan.CheckedChanged += new System.EventHandler(EF898892);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(820, 416);
		base.Controls.Add(bunifuCards1);
		base.Controls.Add(D90B45AD);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhTuongTac";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhTuongTac_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)AD991DA9).EndInit();
		D90B45AD.ResumeLayout(false);
		D90B45AD.PerformLayout();
		groupBox6.ResumeLayout(false);
		groupBox6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudWallPosts).EndInit();
		plCapNhatThongTin.ResumeLayout(false);
		plCapNhatThongTin.PerformLayout();
		groupBox5.ResumeLayout(false);
		groupBox5.PerformLayout();
		grLogin.ResumeLayout(false);
		grLogin.PerformLayout();
		DE362133.ResumeLayout(false);
		DE362133.PerformLayout();
		E9105F91.ResumeLayout(false);
		E9105F91.PerformLayout();
		plGioiHanThoiGianChayKichBan.ResumeLayout(false);
		plGioiHanThoiGianChayKichBan.PerformLayout();
		((System.ComponentModel.ISupportInitialize)D18AFB29).EndInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayKichBanFrom).EndInit();
		C72CBA99.ResumeLayout(false);
		C72CBA99.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTurnFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTurnTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuotChay).EndInit();
		plGioiHanThoiGianChayTaiKhoan.ResumeLayout(false);
		plGioiHanThoiGianChayTaiKhoan.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayTaiKhoanTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudThoiGianChayTaiKhoanFrom).EndInit();
		ResumeLayout(false);
	}
}
