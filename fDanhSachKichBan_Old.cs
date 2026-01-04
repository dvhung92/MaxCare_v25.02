using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fDanhSachKichBan_Old : Form
{
	internal string string_0 = "";

	internal IContainer D180AC94 = null;

	internal ToolTip D5AAE60C;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl B19F4C99;

	internal GroupBox groupBox1;

	internal BunifuCards bunifuCards1;

	internal Panel D3830A3C;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button C68F2409;

	internal GroupBox groupBox2;

	internal DataGridView dtgvKichBan;

	internal DataGridView BA3065A4;

	internal ContextMenuStrip BDBDACAD;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal ToolStripMenuItem FC99632A;

	internal ContextMenuStrip EE3D03B7;

	internal ToolStripMenuItem A083C89B;

	internal ToolStripMenuItem FE2E3AA2;

	internal ToolStripMenuItem toolStripMenuItem4;

	internal ToolStripMenuItem EA27E315;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	internal DataGridViewTextBoxColumn C2B9052A;

	internal DataGridViewTextBoxColumn cTenHanhDong;

	internal DataGridViewTextBoxColumn cTheLoai;

	internal Panel panel1;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn A1810886;

	internal DataGridViewTextBoxColumn cTenKichBan;

	internal SplitContainer splitContainer1;

	internal GroupBox groupBox3;

	internal Label label1;

	internal Panel plCountAction;

	internal NumericUpDown nudCountActionTo;

	internal NumericUpDown nudCountActionFrom;

	internal Label label2;

	internal Button button8;

	internal Button B336ADA4;

	internal Button F7A60019;

	internal Button button5;

	internal Button button4;

	internal Button btnQuanLyKichBan;

	internal Button A3A68097;

	internal Button button10;

	internal Button E43C8A00;

	internal Button button12;

	internal Button EA826437;

	internal Button button14;

	internal ComboBox FB818529;

	internal Label label3;

	internal CheckBox ckbRandomAction;

	internal Button btnSave;

	public fDanhSachKichBan_Old(string string_1)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		GClass18.EC91E286(BDBDACAD);
		GClass18.EC91E286(EE3D03B7);
		string_0 = string_1;
	}

	private void A4B0EB1B(object sender, EventArgs e)
	{
		A20C9B9C();
		method_7(string_0);
	}

	private void C68F2409_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D813470F(object sender, EventArgs e)
	{
		E30E963D();
	}

	private void D00BAD35(object sender, EventArgs e)
	{
		method_8();
	}

	private void toolStripMenuItem4_Click(object sender, EventArgs e)
	{
		method_4();
	}

	public void BD2ADF26(ref DataGridView dataGridView_0, int int_0, int DCA7B6BE)
	{
		string text = "";
		for (int i = 1; i < dataGridView_0.Columns.Count; i++)
		{
			text = GClass22.smethod_1(dataGridView_0, int_0, i);
			GClass22.DA9B5C80(dataGridView_0, int_0, i, GClass22.smethod_1(dataGridView_0, DCA7B6BE, i));
			GClass22.DA9B5C80(dataGridView_0, DCA7B6BE, i, text);
		}
	}

	private void method_0(object sender, EventArgs e)
	{
		int index = BA3065A4.SelectedRows[0].Index;
		if (index == 0)
		{
			return;
		}
		string text = GClass22.smethod_2(BA3065A4, index - 1, "cId_HanhDong");
		string text2 = GClass22.smethod_2(BA3065A4, index, "cId_HanhDong");
		if (text + text2 != "")
		{
			if (Class144.B49FCA94(text, text2))
			{
				BD2ADF26(ref BA3065A4, index, index - 1);
				BA3065A4.Rows[index - 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void method_1(object sender, EventArgs e)
	{
		int index = BA3065A4.SelectedRows[0].Index;
		if (index == BA3065A4.RowCount - 1)
		{
			return;
		}
		string text = GClass22.smethod_2(BA3065A4, index + 1, "cId_HanhDong");
		string text2 = GClass22.smethod_2(BA3065A4, index, "cId_HanhDong");
		if (text + text2 != "")
		{
			if (Class144.B49FCA94(text, text2))
			{
				BD2ADF26(ref BA3065A4, index, index + 1);
				BA3065A4.Rows[index + 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		method_9();
	}

	private void A083C89B_Click(object sender, EventArgs e)
	{
		method_5();
	}

	private void FC99632A_Click(object sender, EventArgs e)
	{
		method_10();
	}

	private void A18BBF8F(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex > -1)
		{
			method_3();
		}
	}

	private void F1BAC69E(object sender, EventArgs e)
	{
		method_6();
	}

	private void EA27E315_Click(object sender, EventArgs e)
	{
		method_2();
	}

	private void E1B61C88(object sender, KeyEventArgs e)
	{
		switch (e.KeyCode)
		{
		case Keys.Delete:
			method_4();
			break;
		case Keys.Insert:
		case Keys.F1:
			method_5();
			break;
		case Keys.F2:
			method_6();
			break;
		case Keys.F5:
			method_3();
			break;
		case Keys.D:
			if (e.Modifiers == Keys.Control)
			{
				method_2();
			}
			break;
		}
	}

	private void method_2()
	{
		try
		{
			if (BA3065A4.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm hành động trước!", 3);
				return;
			}
			DataGridViewRow dataGridViewRow = BA3065A4.SelectedRows[0];
			string text = dataGridViewRow.Cells["cId_HanhDong"].Value.ToString();
			string text2 = dataGridViewRow.Cells["cTenHanhDong"].Value.ToString();
			string c015EE9C = text2 + " - Copy";
			int num = 2;
			while (Class144.F1B1BE9F(c015EE9C))
			{
				c015EE9C = text2 + $" - Copy ({num++})";
			}
			if (Class144.smethod_10(text, c015EE9C))
			{
				DataTable dataTable = Class144.smethod_8();
				BA3065A4.Rows.Add(BA3065A4.RowCount + 1, dataTable.Rows[0]["Id_HanhDong"], dataTable.Rows[0]["TenHanhDong"], dataTable.Rows[0]["MoTa"]);
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
		catch
		{
		}
	}

	private void method_3()
	{
		try
		{
			BA3065A4.Rows.Clear();
			if (dtgvKichBan.RowCount != 0)
			{
				DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
				string bE2CC = dataGridViewRow.Cells["cId_KichBan"].Value.ToString();
				DataTable dataTable = Class144.smethod_7(bE2CC);
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					BA3065A4.Rows.Add(BA3065A4.RowCount + 1, dataTable.Rows[i]["Id_HanhDong"], dataTable.Rows[i]["TenHanhDong"], dataTable.Rows[i]["MoTa"]);
				}
				string string_ = Class144.CF03F09A(bE2CC);
				GClass8 gClass = new GClass8(string_, bool_0: true);
				FB818529.SelectedIndex = gClass.method_4("cbbCountAction");
				nudCountActionFrom.Value = gClass.method_4("nudCountActionFrom", 1);
				nudCountActionTo.Value = gClass.method_4("nudCountActionTo", 1);
				ckbRandomAction.Checked = gClass.method_5("ckbRandomAction");
				FB818529_SelectedIndexChanged(null, null);
			}
		}
		catch
		{
		}
	}

	private void method_4()
	{
		try
		{
			if (BA3065A4.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm hành động trước!", 3);
			}
			else
			{
				if (GClass24.smethod_0("Bạn có chắc muốn xóa hoạt động này?") != DialogResult.Yes)
				{
					return;
				}
				DataGridViewRow dataGridViewRow = BA3065A4.SelectedRows[0];
				if (Class144.smethod_13(dataGridViewRow.Cells["cId_HanhDong"].Value.ToString()))
				{
					int index = dataGridViewRow.Index;
					for (int i = index; i < BA3065A4.Rows.Count - 1; i++)
					{
						BD2ADF26(ref BA3065A4, i, i + 1);
					}
					BA3065A4.Rows.RemoveAt(BA3065A4.Rows.Count - 1);
				}
				else
				{
					GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
				return;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void method_5()
	{
		try
		{
			if (dtgvKichBan.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm kịch bản trước!", 3);
				return;
			}
			DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
			string cAA2C23E = dataGridViewRow.Cells["cId_KichBan"].Value.ToString();
			int count = Class144.smethod_7(cAA2C23E).Rows.Count;
			GClass6.smethod_29(new fThemHanhDong(cAA2C23E));
			DataTable dataTable = Class144.smethod_7(cAA2C23E);
			int count2 = dataTable.Rows.Count;
			if (count2 > count)
			{
				BA3065A4.Rows.Add(BA3065A4.RowCount + 1, dataTable.Rows[count2 - 1]["Id_HanhDong"], dataTable.Rows[count2 - 1]["TenHanhDong"], dataTable.Rows[count2 - 1]["MoTa"]);
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void method_6()
	{
		try
		{
			if (BA3065A4.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm hành động trước!", 3);
				return;
			}
			DataGridViewRow dataGridViewRow = BA3065A4.SelectedRows[0];
			string text = dataGridViewRow.Cells["cId_HanhDong"].Value.ToString();
			DataTable dataTable = Class144.D0BE6D3D(text);
			Form form = null;
			string text2 = dataTable.Rows[0]["TenTuongTac"].ToString();
			string text3 = text2;
			string text4 = text3;
			switch (Class145.AE114F16(text4))
			{
			case 152310871u:
				if (text4 == "HDUpCover")
				{
					form = new fHDUpCover("", 1, text);
				}
				break;
			case 80860474u:
				if (text4 == "HDUnlockProfile")
				{
					form = new CFBEDABF("", 1, text);
				}
				break;
			case 271171672u:
				if (text4 == "HDTruyCapWebsite")
				{
					form = new fHDTruyCapWebsite("", 1, text);
				}
				break;
			case 170588456u:
				if (text4 == "HDShareBai")
				{
					form = new fHDShareBai("", 1, text);
				}
				break;
			case 167896116u:
				if (text4 == "HDTuongTacBaiVietTuKhoa")
				{
					form = new fHDTuongTacBaiVietTuKhoa("", 1, text);
				}
				break;
			case 327820411u:
				if (text4 == "HDBuffTinNhanProfile")
				{
					form = new fHDBuffTinNhanProfile("", 1, text);
				}
				break;
			case 311671696u:
				if (text4 == "HDKetBanGoiY")
				{
					form = new fHDKetBanGoiY("", 1, text);
				}
				break;
			case 582938346u:
				if (text4 == "HDXemStory")
				{
					form = new fHDXemStory("", 1, text);
				}
				break;
			case 532292684u:
				if (text4 == "HDBuffLikeComment")
				{
					form = new fHDBuffLikeComment("", 1, text);
				}
				break;
			case 516966741u:
				if (text4 == "HDDangReel")
				{
					form = new fHDDangReel("", 1, text);
				}
				break;
			case 786238800u:
				if (text4 == "HDXemWatch")
				{
					form = new fHDXemWatch("", 1, text);
				}
				break;
			case 614517095u:
				if (text4 == "HDReport")
				{
					form = new fHDReport("", 1, text);
				}
				break;
			case 1005065709u:
				if (text4 == "HDLoginMail")
				{
					form = new fHDLoginMail("", 1, text);
				}
				break;
			case 935513960u:
				if (text4 == "HDMoiLikePage")
				{
					form = new fHDMoiLikePage("", 1, text);
				}
				break;
			case 852508141u:
				if (text4 == "HDKetBanTepUid")
				{
					form = new fHDKetBanTepUid("", 1, text);
				}
				break;
			case 1411668073u:
				if (text4 == "HDChangeSoThich")
				{
					form = new fHDChangeSoThich("", 1, text);
				}
				break;
			case 1340375996u:
				if (text4 == "HDBatCheDoChuyenNghiep")
				{
					form = new fHDBatCheDoChuyenNghiep("", 1, text);
				}
				break;
			case 1529746060u:
				if (text4 == "HDReportPage")
				{
					form = new fHDReportPage("", 1, text);
				}
				break;
			case 1470935067u:
				if (text4 == "HDDangStatus")
				{
					form = new fHDDangStatus("", 1, text);
				}
				break;
			case 1467610808u:
				if (text4 == "HDLinkToInstagram")
				{
					form = new fHDLinkToInstagram("", 1, text);
				}
				break;
			case 1640113110u:
				if (text4 == "HDKetBanVoiBanCuaBanBe")
				{
					form = new fHDKetBanVoiBanCuaBanBe("", 1, text);
				}
				break;
			case 1591506910u:
				if (text4 == "HDTuongTacNhomv2")
				{
					form = new fHDTuongTacNhomv2("", 1, text);
				}
				break;
			case 1723758688u:
				if (text4 == "HDXoaBaiTuong")
				{
					form = new fHDXoaBaiTuong("", 1, text);
				}
				break;
			case 1697418988u:
				if (text4 == "HDTimKiemGoogle")
				{
					form = new fHDTimKiemGoogle("", 1, text);
				}
				break;
			case 1653385921u:
				if (text4 == "HDNghiGiaiLao")
				{
					form = new fHDNghiGiaiLao("", 1, text);
				}
				break;
			case 1823818229u:
				if (text4 == "HDUpAvatar")
				{
					form = new fHDUpAvatar("", 1, text);
				}
				break;
			case 1742384383u:
				if (text4 == "HDChangeTenPhu")
				{
					form = new fHDChangeTenPhu("", 1, text);
				}
				break;
			case 1952866892u:
				if (text4 == "HDKetBanTheoTuKhoa")
				{
					form = new fHDKetBanTheoTuKhoa("", 1, text);
				}
				break;
			case 1906272025u:
				if (text4 == "HDKetBanVoiBanBeCuaUid")
				{
					form = new fHDKetBanVoiBanBeCuaUid("", 1, text);
				}
				break;
			case 1884305945u:
				if (text4 == "HDDocThongBao")
				{
					form = new fHDDocThongBao("", 1, text);
				}
				break;
			case 1999692336u:
				if (text4 == "HDVerify")
				{
					form = new fHDVerify("", 1, text);
				}
				break;
			case 1984335833u:
				if (text4 == "HDBaiVietBanBe")
				{
					form = new fHDBaiVietBanBe("", 1, text);
				}
				break;
			case 2065195933u:
				if (text4 == "HDBuffFollowLikePage")
				{
					form = new fHDBuffFollowLikePage("", 1, text);
				}
				break;
			case 2030328732u:
				if (text4 == "HDOnOff2FA")
				{
					form = new fHDOnOff2FA("", 1, text);
				}
				break;
			case 2004466602u:
				if (text4 == "HDDoiTen")
				{
					form = new fHDDoiTen("", 1, text);
				}
				break;
			case 2081285240u:
				if (text4 == "HDChocBanBe")
				{
					form = new fHDChocBanBe("", 1, text);
				}
				break;
			case 2079252553u:
				if (text4 == "HDPhanHoiBinhLuan")
				{
					form = new fHDPhanHoiBinhLuan("", 1, text);
				}
				break;
			case 2255824322u:
				if (text4 == "HDXoaNhatKyHoatDong")
				{
					form = new fHDXoaNhatKyHoatDong("", 1, text);
				}
				break;
			case 2230339588u:
				if (text4 == "HDBuffFollowCaNhan")
				{
					form = new fHDBuffFollowCaNhan("", 1, text);
				}
				break;
			case 2117563667u:
				if (text4 == "HDKhangSpam")
				{
					form = new fHDKhangSpam("", 1, text);
				}
				break;
			case 2416405417u:
				if (text4 == "HDHuyLikePage")
				{
					form = new fHDHuyLikePage("", 1, text);
				}
				break;
			case 2277183375u:
				if (text4 == "HDRoiNhom")
				{
					form = new fHDRoiNhom("", 1, text);
				}
				break;
			case 2483578584u:
				if (text4 == "HDBuffViewVideo")
				{
					form = new fHDBuffViewVideo("", 1, text);
				}
				break;
			case 2421286761u:
				if (text4 == "HDBaiVietNhom")
				{
					form = new fHDBaiVietNhom("", 1, text);
				}
				break;
			case 2553440797u:
				if (text4 == "HDCapNhatThongTin")
				{
					form = new fHDCapNhatThongTin("", 1, text);
				}
				break;
			case 2540878680u:
				if (text4 == "HDThamGiaNhomTuKhoa")
				{
					form = new fHDThamGiaNhomTuKhoa("", 1, text);
				}
				break;
			case 2703861858u:
				if (text4 == "HDChucMungSinhNhat")
				{
					form = new fHDChucMungSinhNhat("", 1, text);
				}
				break;
			case 2680847194u:
				if (text4 == "HDScriptGemLogin")
				{
					form = new fHDScriptGemLogin("", 1, text);
				}
				break;
			case 2653710823u:
				if (text4 == "HDSharePage")
				{
					form = new fHDSharePage("", 1, text);
				}
				break;
			case 2837141903u:
				if (text4 == "HDBaiVietFanpage")
				{
					form = new fHDBaiVietFanpage("", 1, text);
				}
				break;
			case 2821037716u:
				if (text4 == "HDHuyKetBan")
				{
					form = new fHDHuyKetBan("", 1, text);
				}
				break;
			case 2924758840u:
				if (text4 == "HDMoiBanBeVaoNhom")
				{
					form = new fHDMoiBanBeVaoNhom("", 1, text);
				}
				break;
			case 2922412940u:
				if (text4 == "HDTaoPage")
				{
					form = new fHDTaoPage("", 1, text);
				}
				break;
			case 2837258301u:
				if (text4 == "HDKichHoatPageVhh")
				{
					form = new fHDKichHoatPageVhh("", 1, text);
				}
				break;
			case 3099572506u:
				if (text4 == "HDDangXuatThietBiCu")
				{
					form = new fHDDangXuatThietBiCu("", 1, text);
				}
				break;
			case 2944435598u:
				if (text4 == "HDThamGiaNhomUid")
				{
					form = new fHDThamGiaNhomUid("", 1, text);
				}
				break;
			case 3372854657u:
				if (text4 == "HDGiaiCheckpoint")
				{
					form = new fHDGiaiCheckpoint("", 1, text);
				}
				break;
			case 3255732838u:
				if (text4 == "HDDoiMatKhau")
				{
					form = new fHDDoiMatKhau("", 1, text);
				}
				break;
			case 3169819074u:
				if (text4 == "HDCongKhaiBaiVietGanThe")
				{
					form = new fHDCongKhaiBaiVietGanThe("", 1, text);
				}
				break;
			case 3427768725u:
				if (text4 == "HDBaiVietTrenTuong")
				{
					form = new fHDBaiVietTrenTuong("", 1, text);
				}
				break;
			case 3375859832u:
				if (text4 == "HDDanhGiaPage")
				{
					form = new fHDDanhGiaPage("", 1, text);
				}
				break;
			case 3656368709u:
				if (text4 == "HDUptopBaiViet")
				{
					form = new fHDUptopBaiViet("", 1, text);
				}
				break;
			case 3609367991u:
				if (text4 == "HDAddMail")
				{
					form = new fHDAddMail("", 1, text);
				}
				break;
			case 3598280146u:
				if (text4 == "HDKetBanNewfeed")
				{
					form = new fHDKetBanNewfeed("", 1, text);
				}
				break;
			case 3677432718u:
				if (text4 == "HDDangStory")
				{
					form = new fHDDangStory("", 1, text);
				}
				break;
			case 3671364376u:
				if (text4 == "HDThamGiaNhomGoiY")
				{
					form = new fHDThamGiaNhomGoiY("", 1, text);
				}
				break;
			case 3850864715u:
				if (text4 == "HDDangBai")
				{
					form = new fHDDangBai("", 1, text);
				}
				break;
			case 3742679556u:
				if (text4 == "HDBaiVietNewsfeed")
				{
					form = new fHDBaiVietNewsfeed("", 1, text);
				}
				break;
			case 3732058847u:
				if (text4 == "HDDangStatusV2")
				{
					form = new fHDDangStatusV2("", 1, text);
				}
				break;
			case 3917587807u:
				if (text4 == "HDHuyLoiMoiKetBan")
				{
					form = new fHDHuyLoiMoiKetBan("", 1, text);
				}
				break;
			case 3877387086u:
				if (text4 == "HDTuongTacLivestream")
				{
					form = new fHDTuongTacLivestream("", 1, text);
				}
				break;
			case 4062736188u:
				if (text4 == "HDXoaSdt")
				{
					form = new fHDXoaSdt("", 1, text);
				}
				break;
			case 4054725761u:
				if (text4 == "HDXemStoryChiDinh")
				{
					form = new fHDXemStoryChiDinh("", 1, text);
				}
				break;
			case 3921961843u:
				if (text4 == "HDXoaTinNhan")
				{
					form = new fHDXoaTinNhan("", 1, text);
				}
				break;
			case 4167715081u:
				if (text4 == "HDHuyLienKetInstagram")
				{
					form = new fHDHuyLienKetInstagram("", 1, text);
				}
				break;
			case 4095834327u:
				if (text4 == "HDXacNhanKetBan")
				{
					form = new fHDXacNhanKetBan("", 1, text);
				}
				break;
			case 4226158249u:
				if (text4 == "HDKetBanThanhVienNhom")
				{
					form = new fHDKetBanThanhVienNhom("", 1, text);
				}
				break;
			case 4198930712u:
				if (text4 == "HDXoaThietBiTinCay")
				{
					form = new fHDXoaThietBiTinCay("", 1, text);
				}
				break;
			case 4189681400u:
				if (text4 == "HDSpamBaiViet")
				{
					form = new fHDSpamBaiViet("", 1, text);
				}
				break;
			}
			if (form != null)
			{
				GClass6.smethod_29(form);
			}
			dataTable = Class144.D0BE6D3D(text);
			GClass22.smethod_3(BA3065A4, dataGridViewRow.Index, "cTenHanhDong", dataTable.Rows[0]["TenHanhDong"].ToString());
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void D4B1452C(object sender, KeyEventArgs e)
	{
		switch (e.KeyCode)
		{
		case Keys.Delete:
			method_8();
			break;
		case Keys.Insert:
		case Keys.F1:
			method_9();
			break;
		case Keys.F2:
			E30E963D();
			break;
		case Keys.F5:
			method_7();
			break;
		case Keys.D:
			if (e.Modifiers == Keys.Control)
			{
				method_10();
			}
			break;
		}
	}

	private void method_7(string D492E711 = "")
	{
		try
		{
			dtgvKichBan.Rows.Clear();
			DataTable dataTable = Class144.smethod_1();
			if (dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					dtgvKichBan.Rows.Add(i + 1, dataRow["Id_KichBan"], dataRow["TenKichBan"]);
				}
			}
			if (D492E711 != "")
			{
				for (int j = 0; j < dtgvKichBan.RowCount; j++)
				{
					if (GClass22.smethod_2(dtgvKichBan, j, "cId_KichBan") == D492E711)
					{
						dtgvKichBan.Rows[j].Selected = true;
						break;
					}
				}
			}
			method_3();
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
		}
	}

	private void method_8()
	{
		try
		{
			if (dtgvKichBan.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm kịch bản trước!", 3);
			}
			else
			{
				if (GClass24.smethod_0("Bạn có chắc muốn xóa kịch bản này?") != DialogResult.Yes)
				{
					return;
				}
				DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
				if (Class144.BD2BB924(dataGridViewRow.Cells["cId_KichBan"].Value.ToString()))
				{
					int index = dataGridViewRow.Index;
					for (int i = index; i < dtgvKichBan.Rows.Count - 1; i++)
					{
						BD2ADF26(ref dtgvKichBan, i, i + 1);
					}
					dtgvKichBan.Rows.RemoveAt(dtgvKichBan.Rows.Count - 1);
					method_3();
				}
				else
				{
					GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
				return;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void E30E963D()
	{
		try
		{
			if (dtgvKichBan.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm kịch bản trước!", 3);
				return;
			}
			DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
			string string_ = dataGridViewRow.Cells["cId_KichBan"].Value.ToString();
			GClass6.smethod_29(new fThemKichBan(1, string_));
			string fA112E = Class144.smethod_0(string_).Rows[0]["TenKichBan"].ToString();
			GClass22.smethod_3(dtgvKichBan, dataGridViewRow.Index, "cTenKichBan", fA112E);
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void method_9()
	{
		try
		{
			string text = "";
			try
			{
				text = Class144.smethod_2().Rows[0]["Id_KichBan"].ToString();
			}
			catch
			{
			}
			GClass6.smethod_29(new fThemKichBan(0));
			DataTable dataTable = Class144.smethod_2();
			string text2 = "";
			try
			{
				text2 = dataTable.Rows[0]["Id_KichBan"].ToString();
			}
			catch
			{
			}
			if (text != text2)
			{
				dtgvKichBan.Rows.Add(dtgvKichBan.RowCount + 1, dataTable.Rows[0]["Id_KichBan"], dataTable.Rows[0]["TenKichBan"]);
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
		}
	}

	private void method_10()
	{
		try
		{
			if (dtgvKichBan.RowCount == 0)
			{
				GClass24.A83252B5("Vui lòng thêm kịch bản trước!", 3);
				return;
			}
			DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
			string text = dataGridViewRow.Cells["cId_KichBan"].Value.ToString();
			string text2 = dataGridViewRow.Cells["cTenKichBan"].Value.ToString();
			string text3 = text2 + " - Copy";
			int num = 2;
			while (Class144.smethod_3(text3))
			{
				text3 = text2 + $" - Copy ({num++})";
			}
			if (Class144.smethod_5(text, text3))
			{
				DataTable dataTable = Class144.smethod_2();
				dtgvKichBan.Rows.Add(dtgvKichBan.RowCount + 1, dataTable.Rows[0]["Id_KichBan"], dataTable.Rows[0]["TenKichBan"]);
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
		catch
		{
		}
	}

	private void dtgvKichBan_KeyUp(object sender, KeyEventArgs e)
	{
		Keys keyCode = e.KeyCode;
		Keys keys = keyCode;
		if (keys == Keys.Up || keys == Keys.Down)
		{
			method_3();
		}
	}

	private void fDanhSachKichBan_Old_Paint(object sender, PaintEventArgs e)
	{
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void B50C8A93(object sender, EventArgs e)
	{
		method_9();
	}

	private void button4_Click(object sender, EventArgs e)
	{
		E30E963D();
	}

	private void AEBA6702(object sender, EventArgs e)
	{
		method_8();
	}

	private void F7A60019_Click(object sender, EventArgs e)
	{
		method_10();
	}

	private void C5BEDD9E(object sender, EventArgs e)
	{
		method_5();
	}

	private void EA826437_Click(object sender, EventArgs e)
	{
		method_6();
	}

	private void button12_Click(object sender, EventArgs e)
	{
		method_4();
	}

	private void F5852B95(object sender, EventArgs e)
	{
		method_2();
	}

	private void button10_Click(object sender, EventArgs e)
	{
		int index = BA3065A4.SelectedRows[0].Index;
		if (index == 0)
		{
			return;
		}
		string text = GClass22.smethod_2(BA3065A4, index - 1, "cId_HanhDong");
		string text2 = GClass22.smethod_2(BA3065A4, index, "cId_HanhDong");
		if (text + text2 != "")
		{
			if (Class144.B49FCA94(text, text2))
			{
				BD2ADF26(ref BA3065A4, index, index - 1);
				BA3065A4.Rows[index - 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void DB374221(object sender, EventArgs e)
	{
		int index = BA3065A4.SelectedRows[0].Index;
		if (index == BA3065A4.RowCount - 1)
		{
			return;
		}
		string text = GClass22.smethod_2(BA3065A4, index + 1, "cId_HanhDong");
		string text2 = GClass22.smethod_2(BA3065A4, index, "cId_HanhDong");
		if (text + text2 != "")
		{
			if (Class144.B49FCA94(text, text2))
			{
				BD2ADF26(ref BA3065A4, index, index + 1);
				BA3065A4.Rows[index + 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void D38F0725(object sender, EventArgs e)
	{
		int index = dtgvKichBan.SelectedRows[0].Index;
		if (index == 0)
		{
			return;
		}
		string text = GClass22.smethod_2(dtgvKichBan, index - 1, "cId_KichBan");
		string text2 = GClass22.smethod_2(dtgvKichBan, index, "cId_KichBan");
		if (text + text2 != "")
		{
			if (Class144.smethod_12(text, text2))
			{
				GClass6.DF896623(ref dtgvKichBan, index, index - 1);
				dtgvKichBan.Rows[index - 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void button8_Click(object sender, EventArgs e)
	{
		int index = dtgvKichBan.SelectedRows[0].Index;
		if (index == dtgvKichBan.RowCount - 1)
		{
			return;
		}
		string text = GClass22.smethod_2(dtgvKichBan, index + 1, "cId_KichBan");
		string text2 = GClass22.smethod_2(dtgvKichBan, index, "cId_KichBan");
		if (text + text2 != "")
		{
			if (Class144.smethod_12(text, text2))
			{
				GClass6.DF896623(ref dtgvKichBan, index, index + 1);
				dtgvKichBan.Rows[index + 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void FB818529_SelectedIndexChanged(object sender, EventArgs e)
	{
		plCountAction.Visible = FB818529.SelectedValue.ToString() == "1";
	}

	private void A20C9B9C()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Tâ\u0301t ca\u0309");
		dictionary.Add("1", "Tu\u0300y chi\u0309nh");
		FB818529.DataSource = new BindingSource(dictionary, null);
		FB818529.DisplayMember = "Value";
		FB818529.ValueMember = "Key";
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			GClass8 gClass = new GClass8();
			gClass.method_6("cbbCountAction", FB818529.SelectedIndex);
			gClass.method_6("nudCountActionFrom", nudCountActionFrom.Value);
			gClass.method_6("nudCountActionTo", nudCountActionTo.Value);
			gClass.method_6("ckbRandomAction", ckbRandomAction.Checked);
			DataGridViewRow dataGridViewRow = dtgvKichBan.SelectedRows[0];
			string text = dataGridViewRow.Cells["cId_KichBan"].Value.ToString();
			Class144.D3833C37(text, gClass.method_10());
			GClass24.A83252B5("Lưu thành công!");
		}
		catch (Exception ex)
		{
			GClass24.A83252B5("Lỗi Lưu cấu hình kịch bản!\r\n" + ex.ToString(), 2);
		}
	}

	protected override void Dispose(bool ECB6449E)
	{
		if (ECB6449E && D180AC94 != null)
		{
			D180AC94.Dispose();
		}
		base.Dispose(ECB6449E);
	}

	private void InitializeComponent()
	{
		D180AC94 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fDanhSachKichBan_Old));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		D5AAE60C = new System.Windows.Forms.ToolTip(D180AC94);
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(D180AC94);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		B19F4C99 = new Bunifu.Framework.UI.BunifuDragControl(D180AC94);
		D3830A3C = new System.Windows.Forms.Panel();
		C68F2409 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		button8 = new System.Windows.Forms.Button();
		B336ADA4 = new System.Windows.Forms.Button();
		F7A60019 = new System.Windows.Forms.Button();
		button5 = new System.Windows.Forms.Button();
		button4 = new System.Windows.Forms.Button();
		btnQuanLyKichBan = new System.Windows.Forms.Button();
		dtgvKichBan = new System.Windows.Forms.DataGridView();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		A1810886 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTenKichBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
		BDBDACAD = new System.Windows.Forms.ContextMenuStrip(D180AC94);
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		FC99632A = new System.Windows.Forms.ToolStripMenuItem();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		groupBox2 = new System.Windows.Forms.GroupBox();
		A3A68097 = new System.Windows.Forms.Button();
		button10 = new System.Windows.Forms.Button();
		E43C8A00 = new System.Windows.Forms.Button();
		button12 = new System.Windows.Forms.Button();
		EA826437 = new System.Windows.Forms.Button();
		button14 = new System.Windows.Forms.Button();
		groupBox3 = new System.Windows.Forms.GroupBox();
		label1 = new System.Windows.Forms.Label();
		plCountAction = new System.Windows.Forms.Panel();
		nudCountActionTo = new System.Windows.Forms.NumericUpDown();
		nudCountActionFrom = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		BA3065A4 = new System.Windows.Forms.DataGridView();
		dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		C2B9052A = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTenHanhDong = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTheLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
		EE3D03B7 = new System.Windows.Forms.ContextMenuStrip(D180AC94);
		A083C89B = new System.Windows.Forms.ToolStripMenuItem();
		FE2E3AA2 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		EA27E315 = new System.Windows.Forms.ToolStripMenuItem();
		panel1 = new System.Windows.Forms.Panel();
		splitContainer1 = new System.Windows.Forms.SplitContainer();
		FB818529 = new System.Windows.Forms.ComboBox();
		label3 = new System.Windows.Forms.Label();
		ckbRandomAction = new System.Windows.Forms.CheckBox();
		btnSave = new System.Windows.Forms.Button();
		D3830A3C.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvKichBan).BeginInit();
		BDBDACAD.SuspendLayout();
		bunifuCards1.SuspendLayout();
		groupBox2.SuspendLayout();
		groupBox3.SuspendLayout();
		plCountAction.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountActionTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountActionFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)BA3065A4).BeginInit();
		EE3D03B7.SuspendLayout();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
		splitContainer1.Panel1.SuspendLayout();
		splitContainer1.Panel2.SuspendLayout();
		splitContainer1.SuspendLayout();
		SuspendLayout();
		D5AAE60C.AutomaticDelay = 0;
		D5AAE60C.AutoPopDelay = 10000;
		D5AAE60C.InitialDelay = 200;
		D5AAE60C.ReshowDelay = 40;
		D5AAE60C.ToolTipTitle = "Chú thích";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(951, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Qua\u0309n ly\u0301 ki\u0323ch ba\u0309n";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B19F4C99.Fixed = true;
		B19F4C99.Horizontal = true;
		B19F4C99.TargetControl = D3830A3C;
		B19F4C99.Vertical = true;
		D3830A3C.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D3830A3C.BackColor = System.Drawing.Color.White;
		D3830A3C.Controls.Add(C68F2409);
		D3830A3C.Controls.Add(pictureBox1);
		D3830A3C.Controls.Add(bunifuCustomLabel1);
		D3830A3C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D3830A3C.Location = new System.Drawing.Point(0, 3);
		D3830A3C.Name = "pnlHeader";
		D3830A3C.Size = new System.Drawing.Size(986, 31);
		D3830A3C.TabIndex = 9;
		C68F2409.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C68F2409.Cursor = System.Windows.Forms.Cursors.Hand;
		C68F2409.FlatAppearance.BorderSize = 0;
		C68F2409.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C68F2409.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C68F2409.ForeColor = System.Drawing.Color.White;
		C68F2409.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		C68F2409.Location = new System.Drawing.Point(957, 2);
		C68F2409.Name = "button1";
		C68F2409.Size = new System.Drawing.Size(30, 30);
		C68F2409.TabIndex = 77;
		C68F2409.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C68F2409.UseVisualStyleBackColor = true;
		C68F2409.Click += new System.EventHandler(C68F2409_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		groupBox1.BackColor = System.Drawing.Color.White;
		groupBox1.Controls.Add(button8);
		groupBox1.Controls.Add(B336ADA4);
		groupBox1.Controls.Add(F7A60019);
		groupBox1.Controls.Add(button5);
		groupBox1.Controls.Add(button4);
		groupBox1.Controls.Add(btnQuanLyKichBan);
		groupBox1.Controls.Add(dtgvKichBan);
		groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		groupBox1.Location = new System.Drawing.Point(0, 0);
		groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox1.Name = "groupBox1";
		groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox1.Size = new System.Drawing.Size(330, 517);
		groupBox1.TabIndex = 1;
		groupBox1.TabStop = false;
		groupBox1.Text = "Danh sách kịch bản";
		button8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button8.Cursor = System.Windows.Forms.Cursors.Hand;
		button8.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button8.Image = B912121A.Bitmap_84;
		button8.Location = new System.Drawing.Point(297, 15);
		button8.Name = "button8";
		button8.Padding = new System.Windows.Forms.Padding(3);
		button8.Size = new System.Drawing.Size(27, 27);
		button8.TabIndex = 77;
		button8.Click += new System.EventHandler(button8_Click);
		B336ADA4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B336ADA4.Cursor = System.Windows.Forms.Cursors.Hand;
		B336ADA4.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		B336ADA4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B336ADA4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B336ADA4.Image = B912121A.A01ED897;
		B336ADA4.Location = new System.Drawing.Point(265, 15);
		B336ADA4.Name = "button7";
		B336ADA4.Padding = new System.Windows.Forms.Padding(3);
		B336ADA4.Size = new System.Drawing.Size(27, 27);
		B336ADA4.TabIndex = 77;
		B336ADA4.Click += new System.EventHandler(D38F0725);
		F7A60019.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F7A60019.Cursor = System.Windows.Forms.Cursors.Hand;
		F7A60019.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		F7A60019.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F7A60019.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F7A60019.Image = B912121A.Bitmap_75;
		F7A60019.Location = new System.Drawing.Point(232, 15);
		F7A60019.Name = "button6";
		F7A60019.Padding = new System.Windows.Forms.Padding(3);
		F7A60019.Size = new System.Drawing.Size(27, 27);
		F7A60019.TabIndex = 77;
		F7A60019.Click += new System.EventHandler(F7A60019_Click);
		button5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button5.Cursor = System.Windows.Forms.Cursors.Hand;
		button5.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button5.Image = B912121A.Bitmap_82;
		button5.Location = new System.Drawing.Point(199, 15);
		button5.Name = "button5";
		button5.Padding = new System.Windows.Forms.Padding(3);
		button5.Size = new System.Drawing.Size(27, 27);
		button5.TabIndex = 77;
		button5.Click += new System.EventHandler(AEBA6702);
		button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button4.Image = B912121A.Bitmap_86;
		button4.Location = new System.Drawing.Point(166, 15);
		button4.Name = "button4";
		button4.Padding = new System.Windows.Forms.Padding(3);
		button4.Size = new System.Drawing.Size(27, 27);
		button4.TabIndex = 77;
		button4.Click += new System.EventHandler(button4_Click);
		btnQuanLyKichBan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnQuanLyKichBan.Cursor = System.Windows.Forms.Cursors.Hand;
		btnQuanLyKichBan.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnQuanLyKichBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnQuanLyKichBan.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnQuanLyKichBan.Image = B912121A.Bitmap_56;
		btnQuanLyKichBan.Location = new System.Drawing.Point(133, 15);
		btnQuanLyKichBan.Name = "btnQuanLyKichBan";
		btnQuanLyKichBan.Padding = new System.Windows.Forms.Padding(3);
		btnQuanLyKichBan.Size = new System.Drawing.Size(27, 27);
		btnQuanLyKichBan.TabIndex = 77;
		btnQuanLyKichBan.Click += new System.EventHandler(B50C8A93);
		dtgvKichBan.AllowUserToAddRows = false;
		dtgvKichBan.AllowUserToDeleteRows = false;
		dtgvKichBan.AllowUserToResizeRows = false;
		dtgvKichBan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		dtgvKichBan.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvKichBan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgvKichBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvKichBan.Columns.AddRange(cStt, A1810886, cTenKichBan);
		dtgvKichBan.ContextMenuStrip = BDBDACAD;
		dtgvKichBan.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvKichBan.Location = new System.Drawing.Point(6, 48);
		dtgvKichBan.MultiSelect = false;
		dtgvKichBan.Name = "dtgvKichBan";
		dtgvKichBan.RowHeadersVisible = false;
		dtgvKichBan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvKichBan.Size = new System.Drawing.Size(318, 462);
		dtgvKichBan.TabIndex = 76;
		dtgvKichBan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(A18BBF8F);
		dtgvKichBan.KeyDown += new System.Windows.Forms.KeyEventHandler(D4B1452C);
		dtgvKichBan.KeyUp += new System.Windows.Forms.KeyEventHandler(dtgvKichBan_KeyUp);
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.Width = 35;
		A1810886.HeaderText = "Column1";
		A1810886.Name = "cId_KichBan";
		A1810886.Visible = false;
		cTenKichBan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cTenKichBan.HeaderText = "Tên kịch bản";
		cTenKichBan.Name = "cTenKichBan";
		cTenKichBan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		BDBDACAD.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, FC99632A });
		BDBDACAD.Name = "contextMenuStrip1";
		BDBDACAD.Size = new System.Drawing.Size(162, 92);
		toolStripMenuItem_0.Image = B912121A.Bitmap_56;
		toolStripMenuItem_0.Name = "thêmMớiToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(161, 22);
		toolStripMenuItem_0.Text = "Thêm ki\u0323ch ba\u0309n";
		toolStripMenuItem_0.Click += new System.EventHandler(toolStripMenuItem_0_Click);
		toolStripMenuItem_1.Image = B912121A.Bitmap_86;
		toolStripMenuItem_1.Name = "sửaToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(161, 22);
		toolStripMenuItem_1.Text = "Sửa tên ki\u0323ch ba\u0309n";
		toolStripMenuItem_1.Click += new System.EventHandler(D813470F);
		toolStripMenuItem_2.Image = B912121A.Bitmap_82;
		toolStripMenuItem_2.Name = "xóaToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(161, 22);
		toolStripMenuItem_2.Text = "Xóa ki\u0323ch ba\u0309n";
		toolStripMenuItem_2.Click += new System.EventHandler(D00BAD35);
		FC99632A.Image = B912121A.Bitmap_75;
		FC99632A.Name = "nhânBảnToolStripMenuItem";
		FC99632A.Size = new System.Drawing.Size(161, 22);
		FC99632A.Text = "Nhân bản";
		FC99632A.Click += new System.EventHandler(FC99632A_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(D3830A3C);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(989, 37);
		bunifuCards1.TabIndex = 12;
		groupBox2.BackColor = System.Drawing.Color.White;
		groupBox2.Controls.Add(A3A68097);
		groupBox2.Controls.Add(button10);
		groupBox2.Controls.Add(E43C8A00);
		groupBox2.Controls.Add(button12);
		groupBox2.Controls.Add(EA826437);
		groupBox2.Controls.Add(button14);
		groupBox2.Controls.Add(groupBox3);
		groupBox2.Controls.Add(BA3065A4);
		groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
		groupBox2.Location = new System.Drawing.Point(0, 0);
		groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox2.Name = "groupBox2";
		groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox2.Size = new System.Drawing.Size(639, 517);
		groupBox2.TabIndex = 1;
		groupBox2.TabStop = false;
		groupBox2.Text = "Danh sách hành động";
		A3A68097.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		A3A68097.Cursor = System.Windows.Forms.Cursors.Hand;
		A3A68097.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		A3A68097.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A3A68097.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A3A68097.Image = B912121A.Bitmap_85;
		A3A68097.Location = new System.Drawing.Point(606, 15);
		A3A68097.Name = "button9";
		A3A68097.Padding = new System.Windows.Forms.Padding(3);
		A3A68097.Size = new System.Drawing.Size(27, 27);
		A3A68097.TabIndex = 84;
		A3A68097.Click += new System.EventHandler(DB374221);
		button10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button10.Cursor = System.Windows.Forms.Cursors.Hand;
		button10.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button10.Image = B912121A.Bitmap_147;
		button10.Location = new System.Drawing.Point(574, 15);
		button10.Name = "button10";
		button10.Padding = new System.Windows.Forms.Padding(3);
		button10.Size = new System.Drawing.Size(27, 27);
		button10.TabIndex = 85;
		button10.Click += new System.EventHandler(button10_Click);
		E43C8A00.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E43C8A00.Cursor = System.Windows.Forms.Cursors.Hand;
		E43C8A00.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		E43C8A00.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E43C8A00.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E43C8A00.Image = B912121A.Bitmap_74;
		E43C8A00.Location = new System.Drawing.Point(541, 15);
		E43C8A00.Name = "button11";
		E43C8A00.Padding = new System.Windows.Forms.Padding(3);
		E43C8A00.Size = new System.Drawing.Size(27, 27);
		E43C8A00.TabIndex = 86;
		E43C8A00.Click += new System.EventHandler(F5852B95);
		button12.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button12.Cursor = System.Windows.Forms.Cursors.Hand;
		button12.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button12.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button12.Image = B912121A.Bitmap_81;
		button12.Location = new System.Drawing.Point(508, 15);
		button12.Name = "button12";
		button12.Padding = new System.Windows.Forms.Padding(3);
		button12.Size = new System.Drawing.Size(27, 27);
		button12.TabIndex = 87;
		button12.Click += new System.EventHandler(button12_Click);
		EA826437.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		EA826437.Cursor = System.Windows.Forms.Cursors.Hand;
		EA826437.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		EA826437.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EA826437.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EA826437.Image = B912121A.A28C9810;
		EA826437.Location = new System.Drawing.Point(475, 15);
		EA826437.Name = "button13";
		EA826437.Padding = new System.Windows.Forms.Padding(3);
		EA826437.Size = new System.Drawing.Size(27, 27);
		EA826437.TabIndex = 88;
		EA826437.Click += new System.EventHandler(EA826437_Click);
		button14.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button14.Cursor = System.Windows.Forms.Cursors.Hand;
		button14.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button14.Image = B912121A.Bitmap_55;
		button14.Location = new System.Drawing.Point(442, 15);
		button14.Name = "button14";
		button14.Padding = new System.Windows.Forms.Padding(3);
		button14.Size = new System.Drawing.Size(27, 27);
		button14.TabIndex = 89;
		button14.Click += new System.EventHandler(C5BEDD9E);
		groupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		groupBox3.Controls.Add(ckbRandomAction);
		groupBox3.Controls.Add(FB818529);
		groupBox3.Controls.Add(label1);
		groupBox3.Controls.Add(plCountAction);
		groupBox3.Controls.Add(btnSave);
		groupBox3.Location = new System.Drawing.Point(6, 432);
		groupBox3.Name = "groupBox3";
		groupBox3.Size = new System.Drawing.Size(627, 78);
		groupBox3.TabIndex = 83;
		groupBox3.TabStop = false;
		groupBox3.Text = "Cấu hình kịch bản";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(6, 23);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(121, 16);
		label1.TabIndex = 79;
		label1.Text = "Sô\u0301 ha\u0300nh đô\u0323ng cha\u0323y:";
		plCountAction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCountAction.Controls.Add(nudCountActionTo);
		plCountAction.Controls.Add(nudCountActionFrom);
		plCountAction.Controls.Add(label3);
		plCountAction.Controls.Add(label2);
		plCountAction.Location = new System.Drawing.Point(311, 17);
		plCountAction.Name = "plCountAction";
		plCountAction.Size = new System.Drawing.Size(188, 31);
		plCountAction.TabIndex = 81;
		nudCountActionTo.Location = new System.Drawing.Point(71, 3);
		nudCountActionTo.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		nudCountActionTo.Name = "nudCountActionTo";
		nudCountActionTo.Size = new System.Drawing.Size(43, 23);
		nudCountActionTo.TabIndex = 0;
		nudCountActionFrom.Location = new System.Drawing.Point(2, 3);
		nudCountActionFrom.Maximum = new decimal(new int[4] { 9999999, 0, 0, 0 });
		nudCountActionFrom.Name = "nudCountActionFrom";
		nudCountActionFrom.Size = new System.Drawing.Size(43, 23);
		nudCountActionFrom.TabIndex = 0;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(49, 5);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(18, 16);
		label2.TabIndex = 79;
		label2.Text = ">";
		BA3065A4.AllowUserToAddRows = false;
		BA3065A4.AllowUserToDeleteRows = false;
		BA3065A4.AllowUserToResizeRows = false;
		BA3065A4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		BA3065A4.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		BA3065A4.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		BA3065A4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		BA3065A4.Columns.AddRange(dataGridViewTextBoxColumn1, C2B9052A, cTenHanhDong, cTheLoai);
		BA3065A4.ContextMenuStrip = EE3D03B7;
		BA3065A4.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		BA3065A4.Location = new System.Drawing.Point(6, 48);
		BA3065A4.MultiSelect = false;
		BA3065A4.Name = "dtgvHanhDong";
		BA3065A4.RowHeadersVisible = false;
		BA3065A4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		BA3065A4.Size = new System.Drawing.Size(627, 378);
		BA3065A4.TabIndex = 77;
		BA3065A4.KeyDown += new System.Windows.Forms.KeyEventHandler(E1B61C88);
		dataGridViewTextBoxColumn1.HeaderText = "STT";
		dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		dataGridViewTextBoxColumn1.Width = 35;
		C2B9052A.HeaderText = "Column1";
		C2B9052A.Name = "cId_HanhDong";
		C2B9052A.Visible = false;
		cTenHanhDong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cTenHanhDong.HeaderText = "Tên hành động";
		cTenHanhDong.Name = "cTenHanhDong";
		cTenHanhDong.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cTheLoai.HeaderText = "Loại tương tác";
		cTheLoai.Name = "cTheLoai";
		cTheLoai.Width = 175;
		EE3D03B7.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { A083C89B, FE2E3AA2, toolStripMenuItem4, EA27E315 });
		EE3D03B7.Name = "contextMenuStrip1";
		EE3D03B7.Size = new System.Drawing.Size(166, 92);
		A083C89B.Image = B912121A.Bitmap_55;
		A083C89B.Name = "toolStripMenuItem1";
		A083C89B.Size = new System.Drawing.Size(165, 22);
		A083C89B.Text = "Thêm ha\u0300nh đô\u0323ng";
		A083C89B.Click += new System.EventHandler(A083C89B_Click);
		FE2E3AA2.Image = B912121A.A28C9810;
		FE2E3AA2.Name = "toolStripMenuItem3";
		FE2E3AA2.Size = new System.Drawing.Size(165, 22);
		FE2E3AA2.Text = "Sửa ha\u0300nh đô\u0323ng";
		FE2E3AA2.Click += new System.EventHandler(F1BAC69E);
		toolStripMenuItem4.Image = B912121A.Bitmap_81;
		toolStripMenuItem4.Name = "toolStripMenuItem4";
		toolStripMenuItem4.Size = new System.Drawing.Size(165, 22);
		toolStripMenuItem4.Text = "Xóa ha\u0300nh đô\u0323ng";
		toolStripMenuItem4.Click += new System.EventHandler(toolStripMenuItem4_Click);
		EA27E315.Image = B912121A.Bitmap_74;
		EA27E315.Name = "toolStripMenuItem2";
		EA27E315.Size = new System.Drawing.Size(165, 22);
		EA27E315.Text = "Nhân bản";
		EA27E315.Click += new System.EventHandler(EA27E315_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(splitContainer1);
		panel1.Controls.Add(bunifuCards1);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(992, 565);
		panel1.TabIndex = 13;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		splitContainer1.Location = new System.Drawing.Point(4, 40);
		splitContainer1.Name = "splitContainer1";
		splitContainer1.Panel1.Controls.Add(groupBox1);
		splitContainer1.Panel2.Controls.Add(groupBox2);
		splitContainer1.Size = new System.Drawing.Size(984, 517);
		splitContainer1.SplitterDistance = 330;
		splitContainer1.SplitterWidth = 15;
		splitContainer1.TabIndex = 13;
		FB818529.Cursor = System.Windows.Forms.Cursors.Hand;
		FB818529.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		FB818529.FormattingEnabled = true;
		FB818529.Location = new System.Drawing.Point(133, 20);
		FB818529.Name = "cbbCountAction";
		FB818529.Size = new System.Drawing.Size(172, 24);
		FB818529.TabIndex = 82;
		FB818529.SelectedIndexChanged += new System.EventHandler(FB818529_SelectedIndexChanged);
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(117, 6);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(67, 16);
		label3.TabIndex = 79;
		label3.Text = "hành động";
		ckbRandomAction.AutoSize = true;
		ckbRandomAction.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbRandomAction.Location = new System.Drawing.Point(9, 51);
		ckbRandomAction.Name = "ckbRandomAction";
		ckbRandomAction.Size = new System.Drawing.Size(178, 20);
		ckbRandomAction.TabIndex = 83;
		ckbRandomAction.Text = "Xáo trộn thứ tự hành động";
		ckbRandomAction.UseVisualStyleBackColor = true;
		btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.Location = new System.Drawing.Point(523, 17);
		btnSave.Name = "btnSave";
		btnSave.Padding = new System.Windows.Forms.Padding(3);
		btnSave.Size = new System.Drawing.Size(98, 54);
		btnSave.TabIndex = 77;
		btnSave.Text = "Lưu";
		btnSave.Click += new System.EventHandler(btnSave_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(992, 565);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fDanhSachKichBan_Old";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(A4B0EB1B);
		base.Paint += new System.Windows.Forms.PaintEventHandler(fDanhSachKichBan_Old_Paint);
		D3830A3C.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)dtgvKichBan).EndInit();
		BDBDACAD.ResumeLayout(false);
		bunifuCards1.ResumeLayout(false);
		groupBox2.ResumeLayout(false);
		groupBox3.ResumeLayout(false);
		groupBox3.PerformLayout();
		plCountAction.ResumeLayout(false);
		plCountAction.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountActionTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountActionFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)BA3065A4).EndInit();
		EE3D03B7.ResumeLayout(false);
		panel1.ResumeLayout(false);
		splitContainer1.Panel1.ResumeLayout(false);
		splitContainer1.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
		splitContainer1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
