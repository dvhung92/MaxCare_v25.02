using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucThemHanhDong : UserControl
{
	internal fThemHanhDong fThemHanhDong_0;

	internal string string_0;

	internal IContainer icontainer_0 = null;

	internal GroupBox groupBox5;

	internal PictureBox pictureBox5;

	internal Panel panel6;

	internal Button metroButton2;

	internal Button A8B078A7;

	internal Button metroButton11;

	internal Button metroButton10;

	internal Button EC2A12A0;

	internal Button E1A30BAE;

	internal Button metroButton72;

	internal Button EF8ADC3F;

	internal Button metroButton3;

	internal Button btnAddMail;

	internal Button AE074739;

	internal Button metroButton46;

	internal GroupBox groupBox6;

	internal PictureBox B7109790;

	internal Panel B8ABAF86;

	internal Button metroButton75;

	internal Button metroButton60;

	internal Button B5804527;

	internal Button F837DCA4;

	internal Button button6;

	internal Button F80CC9AD;

	internal Button C3B15424;

	internal Button metroButton30;

	internal Button metroButton57;

	internal Button button1;

	internal Button metroButton32;

	internal Button E385942F;

	internal Button metroButton28;

	internal GroupBox groupBox4;

	internal Panel AFBCB32E;

	internal Button BF27E498;

	internal Button metroButton23;

	internal Button metroButton14;

	internal Button BFB4C83C;

	internal Button ADBE04AB;

	internal Button E43763BA;

	internal Button AB2E5424;

	internal Button C39047BF;

	internal Button B09FB384;

	internal Button E3376A09;

	internal Button B7035D91;

	internal Button D52DE8BC;

	internal PictureBox pictureBox4;

	internal GroupBox groupBox3;

	internal PictureBox pictureBox6;

	internal Panel E817C43E;

	internal Button metroButton26;

	internal Button E407F30F;

	internal Button metroButton48;

	internal Button metroButton25;

	internal Button EDA5093B;

	internal Button metroButton70;

	internal Button A8982538;

	internal Button A5B4FAB0;

	internal Button metroButton37;

	internal Button metroButton24;

	internal Button A51536AB;

	internal Button BA26B29F;

	internal GroupBox FCA66A0B;

	internal Panel panel4;

	internal Button metroButton59;

	internal Button metroButton8;

	internal Button metroButton7;

	internal Button metroButton5;

	internal Button metroButton35;

	internal Button DB804108;

	internal Button metroButton66;

	internal PictureBox E133E985;

	internal GroupBox groupBox2;

	internal Panel panel3;

	internal Button metroButton78;

	internal Button metroButton61;

	internal Button metroButton62;

	internal Button metroButton76;

	internal Button A7BF5AAE;

	internal Button FAB5FE12;

	internal Button metroButton77;

	internal Button button4;

	internal Button button2;

	internal Button A593C785;

	internal PictureBox pictureBox2;

	internal Button btnKichHoatPageVhh;

	internal Button btnShareAdminPage;

	internal Button button10;

	internal Button button11;

	internal Button button7;

	internal Button B513A703;

	internal Button C818BD3D;

	internal Button btnChayJobKiemTien;

	public ucThemHanhDong(fThemHanhDong F09C4125)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		fThemHanhDong_0 = F09C4125;
		string_0 = F09C4125.string_0;
		btnShareAdminPage.Visible = E638E032.bool_0;
		button6.Visible = !E638E032.bool_0;
	}

	private void metroButton61_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDocThongBao(string_0));
		if (fHDDocThongBao.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void EBA949A2(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXemStory(string_0));
		if (fHDXemStory.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C3B0C212(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXemWatch(string_0));
		if (fHDXemWatch.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void DE370604(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDChocBanBe(string_0));
		if (fHDChocBanBe.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton78_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDChucMungSinhNhat(string_0));
		if (fHDChucMungSinhNhat.E398CB31)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C4AA3493(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangStatus(string_0));
		if (fHDDangStatus.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton77_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangStory(string_0));
		if (fHDDangStory.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton8_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBaiVietNewsfeed(string_0));
		if (fHDBaiVietNewsfeed.E13E5AA7)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton7_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBaiVietBanBe(string_0));
		if (fHDBaiVietBanBe.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void DB804108_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBaiVietNhom(string_0));
		if (fHDBaiVietNhom.DE1F0C0D)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton5_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBaiVietFanpage(string_0));
		if (fHDBaiVietFanpage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void CCA48F2E(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBaiVietTrenTuong(string_0));
		if (fHDBaiVietTrenTuong.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton35_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDNghiGiaiLao(string_0));
		if (fHDNghiGiaiLao.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void B513A703_Click(object sender, EventArgs e)
	{
	}

	private void metroButton14_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanTheoTuKhoa(string_0));
		if (fHDKetBanTheoTuKhoa.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E43763BA_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanGoiY(string_0));
		if (fHDKetBanGoiY.D92B0B8E)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void AB2E5424_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXacNhanKetBan(string_0));
		if (fHDXacNhanKetBan.B41029AF)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void FE19402F(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanTepUid(string_0));
		if (fHDKetBanTepUid.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void A917AA84(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDHuyLoiMoiKetBan(string_0));
		if (fHDHuyLoiMoiKetBan.E324C68A)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C39047BF_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDHuyKetBan(string_0));
		if (fHDHuyKetBan.B92F8A25)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void B00179BF(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanThanhVienNhom(string_0));
		if (fHDKetBanThanhVienNhom.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void ECB2A6AB(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanVoiBanCuaBanBe(string_0));
		if (fHDKetBanVoiBanCuaBanBe.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E3376A09_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKetBanVoiBanBeCuaUid(string_0));
		if (fHDKetBanVoiBanBeCuaUid.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void BF27E498_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDThamGiaNhomGoiY(string_0));
		if (fHDThamGiaNhomGoiY.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton23_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDThamGiaNhomTuKhoa(string_0));
		if (fHDThamGiaNhomTuKhoa.B8BB6A02)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void BFB4C83C_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDThamGiaNhomUid(string_0));
		if (fHDThamGiaNhomUid.BBBC498B)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton26_Click(object sender, EventArgs e)
	{
		try
		{
			GClass6.smethod_29(new fHDBuffLikeComment(string_0));
			if (fHDBuffLikeComment.bool_0)
			{
				fThemHanhDong_0.Close();
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_57(exception_, "metroButton26_Click");
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng liên hệ Admin!", 2);
		}
	}

	private void metroButton25_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBuffFollowCaNhan(string_0));
		if (fHDBuffFollowCaNhan.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void B92140AB(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBuffFollowLikePage(string_0));
		if (fHDBuffFollowLikePage.F00E2518)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void A51536AB_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBuffTinNhanProfile(string_0));
		if (fHDBuffTinNhanProfile.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton24_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDSpamBaiViet(string_0));
		if (fHDSpamBaiViet.DD9A3D2F)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void A8982538_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangBai(string_0));
		if (fHDDangBai.C8BEDDB8)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void BDAFB236(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDShareBai(string_0));
		if (fHDShareBai.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton70_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDPhanHoiBinhLuan(string_0));
		if (fHDPhanHoiBinhLuan.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E407F30F_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangStatusV2(string_0));
		if (fHDDangStatusV2.CA0F5832)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void F03FC68F(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTuongTacLivestream(string_0));
		if (fHDTuongTacLivestream.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void FD17E113(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDMoiLikePage(string_0));
		if (fHDMoiLikePage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void D90C3684(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDMoiBanBeVaoNhom(string_0));
		if (fHDMoiBanBeVaoNhom.F4BE3D91)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton2_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDoiMatKhau(string_0));
		if (fHDDoiMatKhau.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void AE074739_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXoaSdt(string_0));
		if (fHDXoaSdt.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void btnAddMail_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDAddMail(string_0));
		if (fHDAddMail.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C4A48C8A(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDoiTen(string_0));
		if (fHDDoiTen.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton10_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDUpAvatar(string_0));
		if (fHDUpAvatar.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton11_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDUpCover(string_0));
		if (fHDUpCover.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void F4BBDD9E(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDOnOff2FA(string_0));
		if (fHDOnOff2FA.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C4050691(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDCapNhatThongTin(string_0));
		if (fHDCapNhatThongTin.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void B907C925(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXoaThietBiTinCay(string_0));
		if (fHDXoaThietBiTinCay.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E1A30BAE_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangXuatThietBiCu(string_0));
		if (fHDDangXuatThietBiCu.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void EC2A12A0_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDRoiNhom(string_0));
		if (fHDRoiNhom.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton32_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTimKiemGoogle(string_0));
		if (fHDTimKiemGoogle.C2359127)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E385942F_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTruyCapWebsite(string_0));
		if (fHDTruyCapWebsite.B8912227)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton57_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDHuyLikePage(string_0));
		if (fHDHuyLikePage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void B8BDD8A4(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDLinkToInstagram(string_0));
		if (fHDLinkToInstagram.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void EE2F1985(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDHuyLienKetInstagram(string_0));
		if (fHDHuyLienKetInstagram.DC1A0E15)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void A026A41F(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDXoaBaiTuong(string_0));
		if (fHDXoaBaiTuong.B0B6C630)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void metroButton75_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKhangSpam(string_0));
		if (fHDKhangSpam.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void F88E0591(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDBatCheDoChuyenNghiep(string_0));
		if (fHDBatCheDoChuyenNghiep.B90ED639)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void D709481F(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTaoPage(string_0));
		if (fHDTaoPage.EA9BFD11)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void BEB4CC21(object sender, EventArgs e)
	{
		GClass6.smethod_29(new CFBEDABF(string_0));
		if (CFBEDABF.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void F7964A29(object sender, LinkLabelLinkClickedEventArgs e)
	{
		fThemHanhDong_0.Width = 1372;
		base.Width += 198;
		(sender as Control).Visible = false;
	}

	private void metroButton46_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTuongTacNhomv2(string_0));
		if (fHDTuongTacNhomv2.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void D2974634(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDKichHoatPageVhh(string_0));
		if (fHDKichHoatPageVhh.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void AA963584(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDangReel(string_0));
		if (fHDDangReel.A03E0035)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void E31F4B23(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDSharePage(string_0));
		if (fHDSharePage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void DB25452D(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDTuongTacBaiVietTuKhoa(string_0));
		if (fHDTuongTacBaiVietTuKhoa.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void AA1F3BB5(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDDanhGiaPage(string_0));
		if (fHDDanhGiaPage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void F12EC739(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDReportPage(string_0));
		if (fHDReportPage.bool_0)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void C191C727(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDUptopBaiViet(string_0));
		if (fHDUptopBaiViet.DE342396)
		{
			fThemHanhDong_0.Close();
		}
	}

	private void btnChayJobKiemTien_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHDScriptGemLogin(string_0));
		if (fHDScriptGemLogin.bool_0)
		{
			fThemHanhDong_0.Close();
		}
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
		groupBox5 = new System.Windows.Forms.GroupBox();
		pictureBox5 = new System.Windows.Forms.PictureBox();
		panel6 = new System.Windows.Forms.Panel();
		metroButton2 = new System.Windows.Forms.Button();
		A8B078A7 = new System.Windows.Forms.Button();
		metroButton11 = new System.Windows.Forms.Button();
		metroButton10 = new System.Windows.Forms.Button();
		EC2A12A0 = new System.Windows.Forms.Button();
		E1A30BAE = new System.Windows.Forms.Button();
		metroButton72 = new System.Windows.Forms.Button();
		EF8ADC3F = new System.Windows.Forms.Button();
		metroButton3 = new System.Windows.Forms.Button();
		btnAddMail = new System.Windows.Forms.Button();
		AE074739 = new System.Windows.Forms.Button();
		metroButton46 = new System.Windows.Forms.Button();
		groupBox6 = new System.Windows.Forms.GroupBox();
		B7109790 = new System.Windows.Forms.PictureBox();
		B8ABAF86 = new System.Windows.Forms.Panel();
		metroButton75 = new System.Windows.Forms.Button();
		metroButton60 = new System.Windows.Forms.Button();
		B5804527 = new System.Windows.Forms.Button();
		F80CC9AD = new System.Windows.Forms.Button();
		C3B15424 = new System.Windows.Forms.Button();
		metroButton30 = new System.Windows.Forms.Button();
		metroButton57 = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		metroButton32 = new System.Windows.Forms.Button();
		E385942F = new System.Windows.Forms.Button();
		metroButton28 = new System.Windows.Forms.Button();
		F837DCA4 = new System.Windows.Forms.Button();
		btnShareAdminPage = new System.Windows.Forms.Button();
		button7 = new System.Windows.Forms.Button();
		button6 = new System.Windows.Forms.Button();
		btnKichHoatPageVhh = new System.Windows.Forms.Button();
		groupBox4 = new System.Windows.Forms.GroupBox();
		AFBCB32E = new System.Windows.Forms.Panel();
		BF27E498 = new System.Windows.Forms.Button();
		metroButton23 = new System.Windows.Forms.Button();
		metroButton14 = new System.Windows.Forms.Button();
		BFB4C83C = new System.Windows.Forms.Button();
		ADBE04AB = new System.Windows.Forms.Button();
		E43763BA = new System.Windows.Forms.Button();
		AB2E5424 = new System.Windows.Forms.Button();
		C39047BF = new System.Windows.Forms.Button();
		B09FB384 = new System.Windows.Forms.Button();
		E3376A09 = new System.Windows.Forms.Button();
		B7035D91 = new System.Windows.Forms.Button();
		D52DE8BC = new System.Windows.Forms.Button();
		pictureBox4 = new System.Windows.Forms.PictureBox();
		groupBox3 = new System.Windows.Forms.GroupBox();
		pictureBox6 = new System.Windows.Forms.PictureBox();
		E817C43E = new System.Windows.Forms.Panel();
		button10 = new System.Windows.Forms.Button();
		metroButton48 = new System.Windows.Forms.Button();
		metroButton25 = new System.Windows.Forms.Button();
		metroButton26 = new System.Windows.Forms.Button();
		button11 = new System.Windows.Forms.Button();
		EDA5093B = new System.Windows.Forms.Button();
		metroButton70 = new System.Windows.Forms.Button();
		A8982538 = new System.Windows.Forms.Button();
		A5B4FAB0 = new System.Windows.Forms.Button();
		metroButton37 = new System.Windows.Forms.Button();
		metroButton24 = new System.Windows.Forms.Button();
		A51536AB = new System.Windows.Forms.Button();
		BA26B29F = new System.Windows.Forms.Button();
		E407F30F = new System.Windows.Forms.Button();
		FCA66A0B = new System.Windows.Forms.GroupBox();
		panel4 = new System.Windows.Forms.Panel();
		btnChayJobKiemTien = new System.Windows.Forms.Button();
		metroButton59 = new System.Windows.Forms.Button();
		metroButton8 = new System.Windows.Forms.Button();
		metroButton7 = new System.Windows.Forms.Button();
		metroButton5 = new System.Windows.Forms.Button();
		DB804108 = new System.Windows.Forms.Button();
		metroButton35 = new System.Windows.Forms.Button();
		metroButton66 = new System.Windows.Forms.Button();
		B513A703 = new System.Windows.Forms.Button();
		C818BD3D = new System.Windows.Forms.Button();
		E133E985 = new System.Windows.Forms.PictureBox();
		groupBox2 = new System.Windows.Forms.GroupBox();
		panel3 = new System.Windows.Forms.Panel();
		metroButton78 = new System.Windows.Forms.Button();
		metroButton61 = new System.Windows.Forms.Button();
		metroButton62 = new System.Windows.Forms.Button();
		A7BF5AAE = new System.Windows.Forms.Button();
		FAB5FE12 = new System.Windows.Forms.Button();
		metroButton77 = new System.Windows.Forms.Button();
		A593C785 = new System.Windows.Forms.Button();
		metroButton76 = new System.Windows.Forms.Button();
		button4 = new System.Windows.Forms.Button();
		button2 = new System.Windows.Forms.Button();
		pictureBox2 = new System.Windows.Forms.PictureBox();
		groupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
		panel6.SuspendLayout();
		groupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B7109790).BeginInit();
		B8ABAF86.SuspendLayout();
		groupBox4.SuspendLayout();
		AFBCB32E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
		groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
		E817C43E.SuspendLayout();
		FCA66A0B.SuspendLayout();
		panel4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E133E985).BeginInit();
		groupBox2.SuspendLayout();
		panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
		SuspendLayout();
		groupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox5.Controls.Add(pictureBox5);
		groupBox5.Controls.Add(panel6);
		groupBox5.Location = new System.Drawing.Point(784, 3);
		groupBox5.Name = "groupBox5";
		groupBox5.Size = new System.Drawing.Size(189, 472);
		groupBox5.TabIndex = 8;
		groupBox5.TabStop = false;
		groupBox5.Text = "Chức năng Đổi thông tin";
		pictureBox5.Image = B912121A.Bitmap_10;
		pictureBox5.Location = new System.Drawing.Point(18, 22);
		pictureBox5.Name = "pictureBox5";
		pictureBox5.Size = new System.Drawing.Size(151, 83);
		pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		pictureBox5.TabIndex = 1;
		pictureBox5.TabStop = false;
		panel6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel6.AutoScroll = true;
		panel6.Controls.Add(metroButton2);
		panel6.Controls.Add(A8B078A7);
		panel6.Controls.Add(metroButton11);
		panel6.Controls.Add(metroButton10);
		panel6.Controls.Add(EC2A12A0);
		panel6.Controls.Add(E1A30BAE);
		panel6.Controls.Add(metroButton72);
		panel6.Controls.Add(EF8ADC3F);
		panel6.Controls.Add(metroButton3);
		panel6.Controls.Add(btnAddMail);
		panel6.Controls.Add(AE074739);
		panel6.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		panel6.Location = new System.Drawing.Point(1, 120);
		panel6.Name = "panel6";
		panel6.Size = new System.Drawing.Size(187, 347);
		panel6.TabIndex = 14;
		metroButton2.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton2.Location = new System.Drawing.Point(12, 0);
		metroButton2.Name = "metroButton2";
		metroButton2.Size = new System.Drawing.Size(162, 26);
		metroButton2.TabIndex = 8;
		metroButton2.Text = "Đổi mật khẩu";
		metroButton2.Click += new System.EventHandler(metroButton2_Click);
		A8B078A7.Cursor = System.Windows.Forms.Cursors.Hand;
		A8B078A7.Location = new System.Drawing.Point(12, 174);
		A8B078A7.Name = "metroButton12";
		A8B078A7.Size = new System.Drawing.Size(162, 26);
		A8B078A7.TabIndex = 8;
		A8B078A7.Text = "Bật - Tắt 2FA";
		A8B078A7.Click += new System.EventHandler(F4BBDD9E);
		metroButton11.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton11.Location = new System.Drawing.Point(12, 145);
		metroButton11.Name = "metroButton11";
		metroButton11.Size = new System.Drawing.Size(162, 26);
		metroButton11.TabIndex = 8;
		metroButton11.Text = "Up Cover";
		metroButton11.Click += new System.EventHandler(metroButton11_Click);
		metroButton10.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton10.Location = new System.Drawing.Point(12, 116);
		metroButton10.Name = "metroButton10";
		metroButton10.Size = new System.Drawing.Size(162, 26);
		metroButton10.TabIndex = 8;
		metroButton10.Text = "Up Avatar";
		metroButton10.Click += new System.EventHandler(metroButton10_Click);
		EC2A12A0.Cursor = System.Windows.Forms.Cursors.Hand;
		EC2A12A0.Location = new System.Drawing.Point(12, 290);
		EC2A12A0.Name = "metroButton22";
		EC2A12A0.Size = new System.Drawing.Size(162, 26);
		EC2A12A0.TabIndex = 2;
		EC2A12A0.Text = "Rời nhóm";
		EC2A12A0.Click += new System.EventHandler(EC2A12A0_Click);
		E1A30BAE.Cursor = System.Windows.Forms.Cursors.Hand;
		E1A30BAE.Location = new System.Drawing.Point(12, 261);
		E1A30BAE.Name = "metroButton73";
		E1A30BAE.Size = new System.Drawing.Size(162, 26);
		E1A30BAE.TabIndex = 8;
		E1A30BAE.Text = "Đăng xuất thiết bị cũ";
		E1A30BAE.Click += new System.EventHandler(E1A30BAE_Click);
		metroButton72.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton72.Location = new System.Drawing.Point(12, 232);
		metroButton72.Name = "metroButton72";
		metroButton72.Size = new System.Drawing.Size(162, 26);
		metroButton72.TabIndex = 8;
		metroButton72.Text = "Xóa thiết bị tin cậy";
		metroButton72.Click += new System.EventHandler(B907C925);
		EF8ADC3F.Cursor = System.Windows.Forms.Cursors.Hand;
		EF8ADC3F.Location = new System.Drawing.Point(12, 203);
		EF8ADC3F.Name = "metroButton4";
		EF8ADC3F.Size = new System.Drawing.Size(162, 26);
		EF8ADC3F.TabIndex = 8;
		EF8ADC3F.Text = "Cập nhật thông tin";
		EF8ADC3F.Click += new System.EventHandler(C4050691);
		metroButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton3.Location = new System.Drawing.Point(12, 87);
		metroButton3.Name = "metroButton3";
		metroButton3.Size = new System.Drawing.Size(162, 26);
		metroButton3.TabIndex = 8;
		metroButton3.Text = "Đổi tên";
		metroButton3.Click += new System.EventHandler(C4A48C8A);
		btnAddMail.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAddMail.Location = new System.Drawing.Point(12, 58);
		btnAddMail.Name = "btnAddMail";
		btnAddMail.Size = new System.Drawing.Size(162, 26);
		btnAddMail.TabIndex = 8;
		btnAddMail.Text = "Add Mail";
		btnAddMail.Click += new System.EventHandler(btnAddMail_Click);
		AE074739.Cursor = System.Windows.Forms.Cursors.Hand;
		AE074739.Location = new System.Drawing.Point(12, 29);
		AE074739.Name = "metroButton49";
		AE074739.Size = new System.Drawing.Size(162, 26);
		AE074739.TabIndex = 8;
		AE074739.Text = "Xóa Sđt";
		AE074739.Click += new System.EventHandler(AE074739_Click);
		metroButton46.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton46.Location = new System.Drawing.Point(12, 87);
		metroButton46.Name = "metroButton46";
		metroButton46.Size = new System.Drawing.Size(165, 26);
		metroButton46.TabIndex = 9;
		metroButton46.Text = "Bài viết Nhóm (www)";
		metroButton46.Click += new System.EventHandler(metroButton46_Click);
		groupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox6.Controls.Add(B7109790);
		groupBox6.Controls.Add(B8ABAF86);
		groupBox6.Location = new System.Drawing.Point(979, 3);
		groupBox6.Name = "groupBox6";
		groupBox6.Size = new System.Drawing.Size(189, 472);
		groupBox6.TabIndex = 10;
		groupBox6.TabStop = false;
		groupBox6.Text = "Chư\u0301c năng kha\u0301c";
		B7109790.Image = B912121A.Bitmap_5;
		B7109790.Location = new System.Drawing.Point(18, 22);
		B7109790.Name = "pictureBox7";
		B7109790.Size = new System.Drawing.Size(151, 83);
		B7109790.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		B7109790.TabIndex = 1;
		B7109790.TabStop = false;
		B8ABAF86.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B8ABAF86.AutoScroll = true;
		B8ABAF86.Controls.Add(metroButton75);
		B8ABAF86.Controls.Add(metroButton60);
		B8ABAF86.Controls.Add(B5804527);
		B8ABAF86.Controls.Add(F80CC9AD);
		B8ABAF86.Controls.Add(C3B15424);
		B8ABAF86.Controls.Add(metroButton30);
		B8ABAF86.Controls.Add(metroButton57);
		B8ABAF86.Controls.Add(button1);
		B8ABAF86.Controls.Add(metroButton32);
		B8ABAF86.Controls.Add(E385942F);
		B8ABAF86.Controls.Add(metroButton28);
		B8ABAF86.Controls.Add(F837DCA4);
		B8ABAF86.Controls.Add(button6);
		B8ABAF86.Controls.Add(btnKichHoatPageVhh);
		B8ABAF86.Controls.Add(btnShareAdminPage);
		B8ABAF86.Controls.Add(button7);
		B8ABAF86.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B8ABAF86.Location = new System.Drawing.Point(1, 120);
		B8ABAF86.Name = "panel8";
		B8ABAF86.Size = new System.Drawing.Size(187, 347);
		B8ABAF86.TabIndex = 14;
		metroButton75.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton75.Location = new System.Drawing.Point(12, 174);
		metroButton75.Name = "metroButton75";
		metroButton75.Size = new System.Drawing.Size(162, 26);
		metroButton75.TabIndex = 13;
		metroButton75.Text = "Kháng spam";
		metroButton75.Click += new System.EventHandler(metroButton75_Click);
		metroButton60.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton60.Location = new System.Drawing.Point(12, 203);
		metroButton60.Name = "metroButton60";
		metroButton60.Size = new System.Drawing.Size(162, 26);
		metroButton60.TabIndex = 7;
		metroButton60.Text = "Chế độ chuyên nghiệp";
		metroButton60.Click += new System.EventHandler(F88E0591);
		B5804527.Cursor = System.Windows.Forms.Cursors.Hand;
		B5804527.Location = new System.Drawing.Point(12, 174);
		B5804527.Name = "metroButton71";
		B5804527.Size = new System.Drawing.Size(162, 26);
		B5804527.TabIndex = 7;
		B5804527.Text = "Report";
		B5804527.Visible = false;
		F80CC9AD.Cursor = System.Windows.Forms.Cursors.Hand;
		F80CC9AD.Location = new System.Drawing.Point(12, 116);
		F80CC9AD.Name = "button9";
		F80CC9AD.Size = new System.Drawing.Size(162, 26);
		F80CC9AD.TabIndex = 10;
		F80CC9AD.Text = "Hủy liên kết Instagram";
		F80CC9AD.Click += new System.EventHandler(EE2F1985);
		C3B15424.Cursor = System.Windows.Forms.Cursors.Hand;
		C3B15424.Location = new System.Drawing.Point(12, 87);
		C3B15424.Name = "metroButton63";
		C3B15424.Size = new System.Drawing.Size(162, 26);
		C3B15424.TabIndex = 10;
		C3B15424.Text = "Liên kết Instagram";
		C3B15424.Click += new System.EventHandler(B8BDD8A4);
		metroButton30.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton30.Location = new System.Drawing.Point(12, 145);
		metroButton30.Name = "metroButton30";
		metroButton30.Size = new System.Drawing.Size(162, 26);
		metroButton30.TabIndex = 3;
		metroButton30.Text = "Xóa bài trên tường";
		metroButton30.Click += new System.EventHandler(A026A41F);
		metroButton57.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton57.Location = new System.Drawing.Point(12, 58);
		metroButton57.Name = "metroButton57";
		metroButton57.Size = new System.Drawing.Size(162, 26);
		metroButton57.TabIndex = 6;
		metroButton57.Text = "Hủy like page";
		metroButton57.Click += new System.EventHandler(metroButton57_Click);
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.Location = new System.Drawing.Point(12, 174);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(162, 26);
		button1.TabIndex = 8;
		button1.Text = "Kết bạn vip";
		metroButton32.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton32.Location = new System.Drawing.Point(12, 0);
		metroButton32.Name = "metroButton32";
		metroButton32.Size = new System.Drawing.Size(162, 26);
		metroButton32.TabIndex = 0;
		metroButton32.Text = "Ti\u0300m kiê\u0301m Google";
		metroButton32.Click += new System.EventHandler(metroButton32_Click);
		E385942F.Cursor = System.Windows.Forms.Cursors.Hand;
		E385942F.Location = new System.Drawing.Point(12, 29);
		E385942F.Name = "metroButton33";
		E385942F.Size = new System.Drawing.Size(162, 26);
		E385942F.TabIndex = 0;
		E385942F.Text = "Truy cập Website";
		E385942F.Click += new System.EventHandler(E385942F_Click);
		metroButton28.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton28.Location = new System.Drawing.Point(12, 0);
		metroButton28.Name = "metroButton28";
		metroButton28.Size = new System.Drawing.Size(162, 26);
		metroButton28.TabIndex = 2;
		metroButton28.Text = "Backup dư\u0303 liê\u0323u";
		F837DCA4.Cursor = System.Windows.Forms.Cursors.Hand;
		F837DCA4.Location = new System.Drawing.Point(12, 232);
		F837DCA4.Name = "button3";
		F837DCA4.Size = new System.Drawing.Size(162, 26);
		F837DCA4.TabIndex = 7;
		F837DCA4.Text = "Tạo page";
		F837DCA4.Click += new System.EventHandler(D709481F);
		btnShareAdminPage.Cursor = System.Windows.Forms.Cursors.Hand;
		btnShareAdminPage.Location = new System.Drawing.Point(12, 261);
		btnShareAdminPage.Name = "btnShareAdminPage";
		btnShareAdminPage.Size = new System.Drawing.Size(162, 26);
		btnShareAdminPage.TabIndex = 10;
		btnShareAdminPage.Text = "Share Admin Page";
		btnShareAdminPage.Visible = false;
		btnShareAdminPage.Click += new System.EventHandler(E31F4B23);
		button7.Cursor = System.Windows.Forms.Cursors.Hand;
		button7.Location = new System.Drawing.Point(12, 261);
		button7.Name = "button7";
		button7.Size = new System.Drawing.Size(162, 26);
		button7.TabIndex = 2;
		button7.Text = "Report page";
		button7.Visible = false;
		button7.Click += new System.EventHandler(F12EC739);
		button6.Cursor = System.Windows.Forms.Cursors.Hand;
		button6.Location = new System.Drawing.Point(12, 261);
		button6.Name = "button6";
		button6.Size = new System.Drawing.Size(162, 26);
		button6.TabIndex = 10;
		button6.Text = "Unlock profile";
		button6.Click += new System.EventHandler(BEB4CC21);
		btnKichHoatPageVhh.Cursor = System.Windows.Forms.Cursors.Hand;
		btnKichHoatPageVhh.Location = new System.Drawing.Point(12, 261);
		btnKichHoatPageVhh.Name = "btnKichHoatPageVhh";
		btnKichHoatPageVhh.Size = new System.Drawing.Size(162, 26);
		btnKichHoatPageVhh.TabIndex = 7;
		btnKichHoatPageVhh.Text = "Ki\u0301ch hoa\u0323t page vhh";
		btnKichHoatPageVhh.Click += new System.EventHandler(D2974634);
		groupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox4.Controls.Add(AFBCB32E);
		groupBox4.Controls.Add(pictureBox4);
		groupBox4.Location = new System.Drawing.Point(395, 3);
		groupBox4.Name = "groupBox4";
		groupBox4.Size = new System.Drawing.Size(189, 472);
		groupBox4.TabIndex = 7;
		groupBox4.TabStop = false;
		groupBox4.Text = "Chức năng Bạn bè - Nhóm";
		AFBCB32E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AFBCB32E.AutoScroll = true;
		AFBCB32E.Controls.Add(BF27E498);
		AFBCB32E.Controls.Add(metroButton23);
		AFBCB32E.Controls.Add(metroButton14);
		AFBCB32E.Controls.Add(BFB4C83C);
		AFBCB32E.Controls.Add(ADBE04AB);
		AFBCB32E.Controls.Add(E43763BA);
		AFBCB32E.Controls.Add(AB2E5424);
		AFBCB32E.Controls.Add(C39047BF);
		AFBCB32E.Controls.Add(B09FB384);
		AFBCB32E.Controls.Add(E3376A09);
		AFBCB32E.Controls.Add(B7035D91);
		AFBCB32E.Controls.Add(D52DE8BC);
		AFBCB32E.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AFBCB32E.Location = new System.Drawing.Point(1, 120);
		AFBCB32E.Name = "panel5";
		AFBCB32E.Size = new System.Drawing.Size(187, 347);
		AFBCB32E.TabIndex = 14;
		BF27E498.Cursor = System.Windows.Forms.Cursors.Hand;
		BF27E498.Location = new System.Drawing.Point(12, 261);
		BF27E498.Name = "metroButton38";
		BF27E498.Size = new System.Drawing.Size(162, 26);
		BF27E498.TabIndex = 3;
		BF27E498.Text = "Tham gia nhóm theo gợi ý";
		BF27E498.Click += new System.EventHandler(BF27E498_Click);
		metroButton23.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton23.Location = new System.Drawing.Point(12, 290);
		metroButton23.Name = "metroButton23";
		metroButton23.Size = new System.Drawing.Size(162, 26);
		metroButton23.TabIndex = 0;
		metroButton23.Text = "Tham gia nhóm từ khóa";
		metroButton23.Click += new System.EventHandler(metroButton23_Click);
		metroButton14.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton14.Location = new System.Drawing.Point(12, 0);
		metroButton14.Name = "metroButton14";
		metroButton14.Size = new System.Drawing.Size(162, 26);
		metroButton14.TabIndex = 0;
		metroButton14.Text = "Kết bạn theo từ khóa";
		metroButton14.Click += new System.EventHandler(metroButton14_Click);
		BFB4C83C.Cursor = System.Windows.Forms.Cursors.Hand;
		BFB4C83C.Location = new System.Drawing.Point(12, 319);
		BFB4C83C.Name = "metroButton21";
		BFB4C83C.Size = new System.Drawing.Size(162, 26);
		BFB4C83C.TabIndex = 1;
		BFB4C83C.Text = "Tham gia nhóm chi\u0309 đi\u0323nh";
		BFB4C83C.Click += new System.EventHandler(BFB4C83C_Click);
		ADBE04AB.Cursor = System.Windows.Forms.Cursors.Hand;
		ADBE04AB.Location = new System.Drawing.Point(12, 116);
		ADBE04AB.Name = "metroButton15";
		ADBE04AB.Size = new System.Drawing.Size(162, 26);
		ADBE04AB.TabIndex = 5;
		ADBE04AB.Text = "Hủy lời mời đã gửi";
		ADBE04AB.Click += new System.EventHandler(A917AA84);
		E43763BA.Cursor = System.Windows.Forms.Cursors.Hand;
		E43763BA.Location = new System.Drawing.Point(12, 29);
		E43763BA.Name = "metroButton13";
		E43763BA.Size = new System.Drawing.Size(162, 26);
		E43763BA.TabIndex = 1;
		E43763BA.Text = "Kết bạn theo gợi ý";
		E43763BA.Click += new System.EventHandler(E43763BA_Click);
		AB2E5424.Cursor = System.Windows.Forms.Cursors.Hand;
		AB2E5424.Location = new System.Drawing.Point(12, 58);
		AB2E5424.Name = "metroButton18";
		AB2E5424.Size = new System.Drawing.Size(162, 26);
		AB2E5424.TabIndex = 2;
		AB2E5424.Text = "Xác nhận kết bạn";
		AB2E5424.Click += new System.EventHandler(AB2E5424_Click);
		C39047BF.Cursor = System.Windows.Forms.Cursors.Hand;
		C39047BF.Location = new System.Drawing.Point(12, 145);
		C39047BF.Name = "metroButton17";
		C39047BF.Size = new System.Drawing.Size(162, 26);
		C39047BF.TabIndex = 6;
		C39047BF.Text = "Hủy kết bạn";
		C39047BF.Click += new System.EventHandler(C39047BF_Click);
		B09FB384.Cursor = System.Windows.Forms.Cursors.Hand;
		B09FB384.Location = new System.Drawing.Point(12, 174);
		B09FB384.Name = "metroButton16";
		B09FB384.Size = new System.Drawing.Size(162, 26);
		B09FB384.TabIndex = 3;
		B09FB384.Text = "Kết bạn thành viên nhóm";
		B09FB384.Click += new System.EventHandler(B00179BF);
		E3376A09.Cursor = System.Windows.Forms.Cursors.Hand;
		E3376A09.Location = new System.Drawing.Point(12, 232);
		E3376A09.Name = "metroButton39";
		E3376A09.Size = new System.Drawing.Size(162, 26);
		E3376A09.TabIndex = 6;
		E3376A09.Text = "Kết bạn với bạn bè của UID";
		E3376A09.Click += new System.EventHandler(E3376A09_Click);
		B7035D91.Cursor = System.Windows.Forms.Cursors.Hand;
		B7035D91.Location = new System.Drawing.Point(12, 87);
		B7035D91.Name = "metroButton9";
		B7035D91.Size = new System.Drawing.Size(162, 26);
		B7035D91.TabIndex = 4;
		B7035D91.Text = "Kết bạn theo tệp UID";
		B7035D91.Click += new System.EventHandler(FE19402F);
		D52DE8BC.Cursor = System.Windows.Forms.Cursors.Hand;
		D52DE8BC.Location = new System.Drawing.Point(12, 203);
		D52DE8BC.Name = "metroButton41";
		D52DE8BC.Size = new System.Drawing.Size(162, 26);
		D52DE8BC.TabIndex = 6;
		D52DE8BC.Text = "Kết bạn với bạn của bạn bè";
		D52DE8BC.Click += new System.EventHandler(ECB2A6AB);
		pictureBox4.Image = B912121A.Bitmap_32;
		pictureBox4.Location = new System.Drawing.Point(18, 22);
		pictureBox4.Name = "pictureBox4";
		pictureBox4.Size = new System.Drawing.Size(151, 83);
		pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		pictureBox4.TabIndex = 1;
		pictureBox4.TabStop = false;
		groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox3.Controls.Add(pictureBox6);
		groupBox3.Controls.Add(E817C43E);
		groupBox3.Location = new System.Drawing.Point(590, 3);
		groupBox3.Name = "groupBox3";
		groupBox3.Size = new System.Drawing.Size(189, 472);
		groupBox3.TabIndex = 11;
		groupBox3.TabStop = false;
		groupBox3.Text = "Chư\u0301c năng Seeding";
		pictureBox6.Image = B912121A.Bitmap_175;
		pictureBox6.Location = new System.Drawing.Point(18, 22);
		pictureBox6.Name = "pictureBox6";
		pictureBox6.Size = new System.Drawing.Size(151, 83);
		pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		pictureBox6.TabIndex = 1;
		pictureBox6.TabStop = false;
		E817C43E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E817C43E.AutoScroll = true;
		E817C43E.Controls.Add(button10);
		E817C43E.Controls.Add(metroButton48);
		E817C43E.Controls.Add(metroButton25);
		E817C43E.Controls.Add(metroButton26);
		E817C43E.Controls.Add(button11);
		E817C43E.Controls.Add(EDA5093B);
		E817C43E.Controls.Add(metroButton70);
		E817C43E.Controls.Add(A8982538);
		E817C43E.Controls.Add(A5B4FAB0);
		E817C43E.Controls.Add(metroButton37);
		E817C43E.Controls.Add(metroButton24);
		E817C43E.Controls.Add(A51536AB);
		E817C43E.Controls.Add(BA26B29F);
		E817C43E.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E817C43E.Location = new System.Drawing.Point(1, 120);
		E817C43E.Name = "panel7";
		E817C43E.Size = new System.Drawing.Size(187, 347);
		E817C43E.TabIndex = 14;
		button10.Cursor = System.Windows.Forms.Cursors.Hand;
		button10.Location = new System.Drawing.Point(11, 232);
		button10.Name = "button10";
		button10.Size = new System.Drawing.Size(165, 26);
		button10.TabIndex = 0;
		button10.Text = "Tương tác bài viết từ khóa";
		button10.Click += new System.EventHandler(DB25452D);
		metroButton48.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton48.Location = new System.Drawing.Point(11, 261);
		metroButton48.Name = "metroButton48";
		metroButton48.Size = new System.Drawing.Size(165, 26);
		metroButton48.TabIndex = 8;
		metroButton48.Text = "Tương tác Livestream";
		metroButton48.Click += new System.EventHandler(F03FC68F);
		metroButton25.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton25.Location = new System.Drawing.Point(11, 116);
		metroButton25.Name = "metroButton25";
		metroButton25.Size = new System.Drawing.Size(78, 26);
		metroButton25.TabIndex = 1;
		metroButton25.Text = "Follow";
		metroButton25.Click += new System.EventHandler(metroButton25_Click);
		metroButton26.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton26.Location = new System.Drawing.Point(11, 203);
		metroButton26.Name = "metroButton26";
		metroButton26.Size = new System.Drawing.Size(165, 26);
		metroButton26.TabIndex = 0;
		metroButton26.Text = "Tương ta\u0301c ba\u0300i viê\u0301t chi\u0309 đi\u0323nh";
		metroButton26.Click += new System.EventHandler(metroButton26_Click);
		button11.Cursor = System.Windows.Forms.Cursors.Hand;
		button11.Location = new System.Drawing.Point(11, 145);
		button11.Name = "button11";
		button11.Size = new System.Drawing.Size(165, 26);
		button11.TabIndex = 1;
		button11.Text = "Đánh giá Page";
		button11.Click += new System.EventHandler(AA1F3BB5);
		EDA5093B.Cursor = System.Windows.Forms.Cursors.Hand;
		EDA5093B.Location = new System.Drawing.Point(93, 116);
		EDA5093B.Name = "metroButton31";
		EDA5093B.Size = new System.Drawing.Size(83, 26);
		EDA5093B.TabIndex = 1;
		EDA5093B.Text = "Like page";
		EDA5093B.Click += new System.EventHandler(B92140AB);
		metroButton70.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton70.Location = new System.Drawing.Point(11, 174);
		metroButton70.Name = "metroButton70";
		metroButton70.Size = new System.Drawing.Size(165, 26);
		metroButton70.TabIndex = 6;
		metroButton70.Text = "Phản hồi bình luận";
		metroButton70.Click += new System.EventHandler(metroButton70_Click);
		A8982538.Cursor = System.Windows.Forms.Cursors.Hand;
		A8982538.Location = new System.Drawing.Point(11, 0);
		A8982538.Name = "metroButton36";
		A8982538.Size = new System.Drawing.Size(165, 26);
		A8982538.TabIndex = 2;
		A8982538.Text = "Đăng bài";
		A8982538.Click += new System.EventHandler(A8982538_Click);
		A5B4FAB0.Cursor = System.Windows.Forms.Cursors.Hand;
		A5B4FAB0.Location = new System.Drawing.Point(11, 319);
		A5B4FAB0.Name = "metroButton20";
		A5B4FAB0.Size = new System.Drawing.Size(165, 26);
		A5B4FAB0.TabIndex = 3;
		A5B4FAB0.Text = "Mời bạn bè vào nhóm";
		A5B4FAB0.Click += new System.EventHandler(D90C3684);
		metroButton37.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton37.Location = new System.Drawing.Point(11, 29);
		metroButton37.Name = "metroButton37";
		metroButton37.Size = new System.Drawing.Size(165, 26);
		metroButton37.TabIndex = 2;
		metroButton37.Text = "Share bài";
		metroButton37.Click += new System.EventHandler(BDAFB236);
		metroButton24.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton24.Location = new System.Drawing.Point(11, 87);
		metroButton24.Name = "metroButton24";
		metroButton24.Size = new System.Drawing.Size(165, 26);
		metroButton24.TabIndex = 3;
		metroButton24.Text = "Spam bài viết";
		metroButton24.Click += new System.EventHandler(metroButton24_Click);
		A51536AB.Cursor = System.Windows.Forms.Cursors.Hand;
		A51536AB.Location = new System.Drawing.Point(11, 58);
		A51536AB.Name = "metroButton27";
		A51536AB.Size = new System.Drawing.Size(165, 26);
		A51536AB.TabIndex = 3;
		A51536AB.Text = "Nhắn tin";
		A51536AB.Click += new System.EventHandler(A51536AB_Click);
		BA26B29F.Cursor = System.Windows.Forms.Cursors.Hand;
		BA26B29F.Location = new System.Drawing.Point(11, 290);
		BA26B29F.Name = "metroButton56";
		BA26B29F.Size = new System.Drawing.Size(165, 26);
		BA26B29F.TabIndex = 3;
		BA26B29F.Text = "Mời bạn bè like page";
		BA26B29F.Click += new System.EventHandler(FD17E113);
		E407F30F.Cursor = System.Windows.Forms.Cursors.Hand;
		E407F30F.Location = new System.Drawing.Point(12, 174);
		E407F30F.Name = "metroButton45";
		E407F30F.Size = new System.Drawing.Size(162, 26);
		E407F30F.TabIndex = 8;
		E407F30F.Text = "Đăng status";
		E407F30F.Click += new System.EventHandler(E407F30F_Click);
		FCA66A0B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		FCA66A0B.Controls.Add(panel4);
		FCA66A0B.Controls.Add(E133E985);
		FCA66A0B.Location = new System.Drawing.Point(197, 3);
		FCA66A0B.Name = "groupBox1";
		FCA66A0B.Size = new System.Drawing.Size(192, 472);
		FCA66A0B.TabIndex = 6;
		FCA66A0B.TabStop = false;
		FCA66A0B.Text = "Tương tác bài viết";
		panel4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel4.AutoScroll = true;
		panel4.Controls.Add(btnChayJobKiemTien);
		panel4.Controls.Add(metroButton59);
		panel4.Controls.Add(metroButton46);
		panel4.Controls.Add(metroButton8);
		panel4.Controls.Add(metroButton7);
		panel4.Controls.Add(metroButton5);
		panel4.Controls.Add(DB804108);
		panel4.Controls.Add(metroButton35);
		panel4.Controls.Add(metroButton66);
		panel4.Controls.Add(B513A703);
		panel4.Controls.Add(C818BD3D);
		panel4.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		panel4.Location = new System.Drawing.Point(1, 120);
		panel4.Name = "panel4";
		panel4.Size = new System.Drawing.Size(190, 347);
		panel4.TabIndex = 14;
		btnChayJobKiemTien.BackColor = System.Drawing.Color.DeepSkyBlue;
		btnChayJobKiemTien.Cursor = System.Windows.Forms.Cursors.Hand;
		btnChayJobKiemTien.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		btnChayJobKiemTien.ForeColor = System.Drawing.Color.Black;
		btnChayJobKiemTien.Location = new System.Drawing.Point(12, 232);
		btnChayJobKiemTien.Name = "btnChayJobKiemTien";
		btnChayJobKiemTien.Size = new System.Drawing.Size(165, 26);
		btnChayJobKiemTien.TabIndex = 14;
		btnChayJobKiemTien.Text = "Script GemLogin";
		btnChayJobKiemTien.UseVisualStyleBackColor = false;
		btnChayJobKiemTien.Click += new System.EventHandler(btnChayJobKiemTien_Click);
		metroButton59.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton59.Location = new System.Drawing.Point(12, 145);
		metroButton59.Name = "metroButton59";
		metroButton59.Size = new System.Drawing.Size(165, 26);
		metroButton59.TabIndex = 4;
		metroButton59.Text = "Bài viết trên tường";
		metroButton59.Click += new System.EventHandler(CCA48F2E);
		metroButton8.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton8.Location = new System.Drawing.Point(12, 0);
		metroButton8.Name = "metroButton8";
		metroButton8.Size = new System.Drawing.Size(165, 26);
		metroButton8.TabIndex = 0;
		metroButton8.Text = "Bài viết Newsfeed";
		metroButton8.Click += new System.EventHandler(metroButton8_Click);
		metroButton7.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton7.Location = new System.Drawing.Point(12, 29);
		metroButton7.Name = "metroButton7";
		metroButton7.Size = new System.Drawing.Size(165, 26);
		metroButton7.TabIndex = 1;
		metroButton7.Text = "Bài viết Bạn bè";
		metroButton7.Click += new System.EventHandler(metroButton7_Click);
		metroButton5.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton5.Location = new System.Drawing.Point(12, 116);
		metroButton5.Name = "metroButton5";
		metroButton5.Size = new System.Drawing.Size(165, 26);
		metroButton5.TabIndex = 3;
		metroButton5.Text = "Bài viết Fanpage";
		metroButton5.Click += new System.EventHandler(metroButton5_Click);
		DB804108.Cursor = System.Windows.Forms.Cursors.Hand;
		DB804108.Location = new System.Drawing.Point(12, 58);
		DB804108.Name = "metroButton6";
		DB804108.Size = new System.Drawing.Size(165, 26);
		DB804108.TabIndex = 2;
		DB804108.Text = "Bài viết Nhóm";
		DB804108.Click += new System.EventHandler(DB804108_Click);
		metroButton35.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton35.Location = new System.Drawing.Point(12, 174);
		metroButton35.Name = "metroButton35";
		metroButton35.Size = new System.Drawing.Size(165, 26);
		metroButton35.TabIndex = 0;
		metroButton35.Text = "Nghỉ giải lao";
		metroButton35.Click += new System.EventHandler(metroButton35_Click);
		metroButton66.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton66.Location = new System.Drawing.Point(12, 175);
		metroButton66.Name = "metroButton66";
		metroButton66.Size = new System.Drawing.Size(165, 26);
		metroButton66.TabIndex = 13;
		metroButton66.Text = "Công khai bài gắn thẻ (ẩn)";
		metroButton66.Visible = false;
		B513A703.Cursor = System.Windows.Forms.Cursors.Hand;
		B513A703.Location = new System.Drawing.Point(12, 174);
		B513A703.Name = "button8";
		B513A703.Size = new System.Drawing.Size(165, 26);
		B513A703.TabIndex = 13;
		B513A703.Text = "Kiếm tiền Golike";
		B513A703.Click += new System.EventHandler(B513A703_Click);
		C818BD3D.Cursor = System.Windows.Forms.Cursors.Hand;
		C818BD3D.Location = new System.Drawing.Point(12, 145);
		C818BD3D.Name = "button5";
		C818BD3D.Size = new System.Drawing.Size(165, 26);
		C818BD3D.TabIndex = 4;
		C818BD3D.Text = "Uptop ba\u0300i viê\u0301t";
		C818BD3D.Click += new System.EventHandler(C191C727);
		E133E985.Image = B912121A.Bitmap_1;
		E133E985.Location = new System.Drawing.Point(18, 22);
		E133E985.Name = "pictureBox3";
		E133E985.Size = new System.Drawing.Size(151, 83);
		E133E985.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		E133E985.TabIndex = 1;
		E133E985.TabStop = false;
		groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox2.Controls.Add(panel3);
		groupBox2.Controls.Add(pictureBox2);
		groupBox2.Location = new System.Drawing.Point(3, 4);
		groupBox2.Name = "groupBox2";
		groupBox2.Size = new System.Drawing.Size(189, 472);
		groupBox2.TabIndex = 5;
		groupBox2.TabStop = false;
		groupBox2.Text = "Tương tác cá nhân";
		panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel3.AutoScroll = true;
		panel3.Controls.Add(metroButton78);
		panel3.Controls.Add(E407F30F);
		panel3.Controls.Add(metroButton61);
		panel3.Controls.Add(metroButton62);
		panel3.Controls.Add(A7BF5AAE);
		panel3.Controls.Add(FAB5FE12);
		panel3.Controls.Add(metroButton77);
		panel3.Controls.Add(A593C785);
		panel3.Controls.Add(metroButton76);
		panel3.Controls.Add(button4);
		panel3.Controls.Add(button2);
		panel3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		panel3.Location = new System.Drawing.Point(1, 120);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(187, 347);
		panel3.TabIndex = 14;
		metroButton78.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton78.Location = new System.Drawing.Point(12, 115);
		metroButton78.Name = "metroButton78";
		metroButton78.Size = new System.Drawing.Size(162, 26);
		metroButton78.TabIndex = 5;
		metroButton78.Text = "Chúc mừng sinh nhật";
		metroButton78.Click += new System.EventHandler(metroButton78_Click);
		metroButton61.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton61.Location = new System.Drawing.Point(12, 0);
		metroButton61.Name = "metroButton61";
		metroButton61.Size = new System.Drawing.Size(162, 26);
		metroButton61.TabIndex = 0;
		metroButton61.Text = "Đọc thông báo";
		metroButton61.Click += new System.EventHandler(metroButton61_Click);
		metroButton62.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton62.Location = new System.Drawing.Point(12, 29);
		metroButton62.Name = "metroButton62";
		metroButton62.Size = new System.Drawing.Size(162, 26);
		metroButton62.TabIndex = 1;
		metroButton62.Text = "Xem Story";
		metroButton62.Click += new System.EventHandler(EBA949A2);
		A7BF5AAE.Cursor = System.Windows.Forms.Cursors.Hand;
		A7BF5AAE.Location = new System.Drawing.Point(12, 58);
		A7BF5AAE.Name = "metroButton65";
		A7BF5AAE.Size = new System.Drawing.Size(162, 26);
		A7BF5AAE.TabIndex = 2;
		A7BF5AAE.Text = "Xem Watch";
		A7BF5AAE.Click += new System.EventHandler(C3B0C212);
		FAB5FE12.Cursor = System.Windows.Forms.Cursors.Hand;
		FAB5FE12.Location = new System.Drawing.Point(12, 86);
		FAB5FE12.Name = "metroButton69";
		FAB5FE12.Size = new System.Drawing.Size(162, 26);
		FAB5FE12.TabIndex = 4;
		FAB5FE12.Text = "Chọc bạn bè";
		FAB5FE12.Click += new System.EventHandler(DE370604);
		metroButton77.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton77.Location = new System.Drawing.Point(12, 144);
		metroButton77.Name = "metroButton77";
		metroButton77.Size = new System.Drawing.Size(162, 26);
		metroButton77.TabIndex = 2;
		metroButton77.Text = "Đăng story";
		metroButton77.Click += new System.EventHandler(metroButton77_Click);
		A593C785.Cursor = System.Windows.Forms.Cursors.Hand;
		A593C785.Location = new System.Drawing.Point(12, 232);
		A593C785.Name = "btnDangReel";
		A593C785.Size = new System.Drawing.Size(162, 26);
		A593C785.TabIndex = 2;
		A593C785.Text = "Đăng reel";
		A593C785.Click += new System.EventHandler(AA963584);
		metroButton76.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton76.Location = new System.Drawing.Point(12, 203);
		metroButton76.Name = "metroButton76";
		metroButton76.Size = new System.Drawing.Size(162, 26);
		metroButton76.TabIndex = 2;
		metroButton76.Text = "Đăng status mfb";
		metroButton76.Click += new System.EventHandler(C4AA3493);
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.Location = new System.Drawing.Point(12, 173);
		button4.Name = "button4";
		button4.Size = new System.Drawing.Size(162, 26);
		button4.TabIndex = 7;
		button4.Text = "Share page (ẩn)";
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Location = new System.Drawing.Point(12, 173);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(162, 26);
		button2.TabIndex = 7;
		button2.Text = "Uptop Post (ẩn)";
		pictureBox2.Image = B912121A.C91A87BB;
		pictureBox2.Location = new System.Drawing.Point(18, 22);
		pictureBox2.Name = "pictureBox2";
		pictureBox2.Size = new System.Drawing.Size(151, 83);
		pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		pictureBox2.TabIndex = 1;
		pictureBox2.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(groupBox5);
		base.Controls.Add(groupBox6);
		base.Controls.Add(groupBox4);
		base.Controls.Add(groupBox3);
		base.Controls.Add(FCA66A0B);
		base.Controls.Add(groupBox2);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucThemHanhDong";
		base.Size = new System.Drawing.Size(1174, 476);
		groupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
		panel6.ResumeLayout(false);
		groupBox6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B7109790).EndInit();
		B8ABAF86.ResumeLayout(false);
		groupBox4.ResumeLayout(false);
		AFBCB32E.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
		groupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
		E817C43E.ResumeLayout(false);
		FCA66A0B.ResumeLayout(false);
		panel4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)E133E985).EndInit();
		groupBox2.ResumeLayout(false);
		panel3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
		ResumeLayout(false);
	}
}
