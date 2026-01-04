using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDDangBai : Form
{
	internal ucTuongTacProfile ucTuongTacProfile_0;

	internal ucTuongTacBaiViet ucTuongTacBaiViet_0;

	internal GClass8 gclass8_0;

	internal string string_0;

	internal string AD030117;

	internal string E52CC42F;

	internal int DC0C299F;

	internal static bool C8BEDDB8;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label label1;

	internal Button btnCancel;

	internal Button DB2B71BC;

	internal BunifuCards bunifuCards1;

	internal Panel FE856503;

	internal Button C213A7A4;

	internal PictureBox DE29CBA7;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label20;

	internal Label label15;

	internal Panel plAnh;

	internal Label DA24512D;

	internal NumericUpDown AAB7C532;

	internal Label label2;

	internal NumericUpDown BD0C9A8B;

	internal Label label10;

	internal TextBox txtPathAnh;

	internal CheckBox ckbUseAvatar;

	internal CheckBox B59A2509;

	internal CheckBox ckbAnh;

	internal CheckBox B28C4305;

	internal CheckBox F797411C;

	internal GroupBox grTuyChon;

	internal Panel B7B3FC15;

	internal Label label21;

	internal NumericUpDown nudCountPageTo;

	internal Label D4BA1285;

	internal NumericUpDown nudCountPageFrom;

	internal Panel plDangBaiLenNhom;

	internal CheckBox EA8F2226;

	internal CheckBox E310A809;

	internal LinkLabel lblTuongTacNhom;

	internal CheckBox ckbOnlyDangNhomKhongKiemDuyet;

	internal Panel panel3;

	internal Panel plTuNhap;

	internal RichTextBox txtNhomTuNhap;

	internal CheckBox B510B614;

	internal RadioButton rbTuNhap;

	internal RadioButton rbRandom;

	internal Label label12;

	internal NumericUpDown nudCountGroupTo;

	internal CheckBox ckbTuongTac;

	internal NumericUpDown nudCountGroupFrom;

	internal Label D437DE9E;

	internal Label E10BF002;

	internal CheckBox D29696B7;

	internal CheckBox E58D2197;

	internal CheckBox ckbDangBaiLenTuong;

	internal Panel F91ED007;

	internal ComboBox cbbTuyChonNoiDung;

	internal Button A4ABEFA3;

	internal RichTextBox txtNoiDung;

	internal Label AA34382D;

	internal Label C039D737;

	internal Panel plDangBaiLenTuong;

	internal Label label4;

	internal NumericUpDown nudCountWallTo;

	internal Label label5;

	internal NumericUpDown nudCountWallFrom;

	internal GroupBox A2A04500;

	internal CheckBox ckbCopyPost;

	internal Panel AF286F31;

	internal Label C8B65B28;

	internal RichTextBox txtIdPost;

	internal CheckBox ckbThemVaoCuoiNoiDung;

	internal LinkLabel D9A0E02A;

	internal RichTextBox E4A0A230;

	internal Label E1851F0B;

	internal CheckBox ckbXoaIdPostDaDung;

	internal CheckBox AD0604B4;

	internal CheckBox ckbXoaAnh;

	internal Panel C339F193;

	internal CheckBox ckbXoaHashtag;

	internal CheckBox ckbUuTienMbasic;

	internal LinkLabel lblTuongTacBaiViet;

	internal CheckBox ckbTuongTacBaiVietDaDang;

	public fHDDangBai(string string_1, int D91DB48F = 0, string string_2 = "")
	{
		InitializeComponent();
		C8BEDDB8 = false;
		string_0 = string_1;
		E52CC42F = string_2;
		DC0C299F = D91DB48F;
		string text = base.Name.Substring(1);
		string text2 = "Đăng bài";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\",\"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string string_3 = "";
		switch (D91DB48F)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_3 = dataTable2.Rows[0]["CauHinh"].ToString();
			AD030117 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			string_3 = dataTable.Rows[0]["CauHinh"].ToString();
			DB2B71BC.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
		ucTuongTacProfile_0 = new ucTuongTacProfile(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacProfile_0);
		ucTuongTacProfile_0.smethod_0(F1890EB7: true);
		ucTuongTacBaiViet_0 = new ucTuongTacBaiViet(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacBaiViet_0);
		ucTuongTacBaiViet_0.smethod_0(F1890EB7: true);
	}

	private void F710483C(object sender, EventArgs e)
	{
		method_0();
		try
		{
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			B28C4305.Checked = gclass8_0.method_5("ckbVanBan");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			cbbTuyChonNoiDung.SelectedIndex = gclass8_0.method_4("typeNganCach");
			B59A2509.Checked = gclass8_0.method_5("ckbUseBackground");
			AD0604B4.Checked = gclass8_0.method_5("ckbXoaNoiDung");
			ckbAnh.Checked = gclass8_0.method_5("ckbAnh");
			BD0C9A8B.Value = gclass8_0.method_4("nudSoLuongAnhFrom", 1);
			AAB7C532.Value = gclass8_0.method_4("nudSoLuongAnhTo", 1);
			ckbUseAvatar.Checked = gclass8_0.method_5("ckbUseAvatar");
			txtPathAnh.Text = gclass8_0.method_1("txtPathAnh");
			ckbXoaAnh.Checked = gclass8_0.method_5("ckbXoaAnh");
			ckbDangBaiLenTuong.Checked = gclass8_0.method_5("ckbDangBaiLenTuong");
			nudCountWallFrom.Value = gclass8_0.method_4("nudCountWallFrom", 1);
			nudCountWallTo.Value = gclass8_0.method_4("nudCountWallTo", 1);
			E58D2197.Checked = gclass8_0.method_5("ckbDangBaiLenNhom");
			nudCountGroupFrom.Value = gclass8_0.method_4("nudCountGroupFrom", 1);
			nudCountGroupTo.Value = gclass8_0.method_4("nudCountGroupTo", 1);
			ckbUuTienMbasic.Checked = gclass8_0.method_5("ckbUuTienMbasic");
			if (gclass8_0.method_4("typePost") == 0)
			{
				rbRandom.Checked = true;
			}
			else
			{
				rbTuNhap.Checked = true;
			}
			txtNhomTuNhap.Text = gclass8_0.method_1("lstNhomTuNhap");
			B510B614.Checked = gclass8_0.method_5("ckbChiDangNhomDaThamGia");
			F797411C.Checked = gclass8_0.method_5("ckbXoaNhomDaDang");
			ckbOnlyDangNhomKhongKiemDuyet.Checked = gclass8_0.method_5("ckbOnlyDangNhomKhongKiemDuyet");
			E310A809.Checked = gclass8_0.method_5("ckbUuTienNhomNhieuThanhVien");
			EA8F2226.Checked = gclass8_0.method_5("ckbKhongDangTrung");
			ckbTuongTac.Checked = gclass8_0.method_5("ckbTuongTac");
			ckbTuongTacBaiVietDaDang.Checked = gclass8_0.method_5("ckbTuongTacBaiVietDaDang");
			D29696B7.Checked = gclass8_0.method_5("ckbDangBaiLenPage");
			nudCountPageFrom.Value = gclass8_0.method_4("nudCountPageFrom", 1);
			nudCountPageTo.Value = gclass8_0.method_4("nudCountPageTo", 1);
			ckbCopyPost.Checked = gclass8_0.method_5("ckbCopyPost");
			txtIdPost.Text = gclass8_0.method_1("txtIdPost");
			ckbXoaIdPostDaDung.Checked = gclass8_0.method_5("ckbXoaIdPostDaDung");
			ckbXoaHashtag.Checked = gclass8_0.method_5("ckbXoaHashtag");
			ckbThemVaoCuoiNoiDung.Checked = gclass8_0.method_5("ckbThemVaoCuoiNoiDung");
			E4A0A230.Text = gclass8_0.method_1("txtNoiDungThemVaoCuoi");
		}
		catch (Exception)
		{
		}
		method_1();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDung, list_);
	}

	private void C213A7A4_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DB2B71BC_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		gclass8_0.method_6("nudDelayFrom", nudDelayFrom.Value);
		gclass8_0.method_6("nudDelayTo", nudDelayTo.Value);
		gclass8_0.method_6("ckbVanBan", B28C4305.Checked);
		gclass8_0.method_6("ckbXoaNoiDung", AD0604B4.Checked);
		gclass8_0.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gclass8_0.method_6("typeNganCach", cbbTuyChonNoiDung.SelectedIndex);
		gclass8_0.method_6("ckbUseBackground", B59A2509.Checked);
		gclass8_0.method_6("ckbAnh", ckbAnh.Checked);
		gclass8_0.method_6("nudSoLuongAnhFrom", BD0C9A8B.Value);
		gclass8_0.method_6("nudSoLuongAnhTo", AAB7C532.Value);
		gclass8_0.method_6("ckbUseAvatar", ckbUseAvatar.Checked);
		gclass8_0.method_6("txtPathAnh", txtPathAnh.Text.Trim());
		gclass8_0.method_6("ckbXoaAnh", ckbXoaAnh.Checked);
		gclass8_0.method_6("ckbDangBaiLenTuong", ckbDangBaiLenTuong.Checked);
		gclass8_0.method_6("nudCountWallFrom", nudCountWallFrom.Value);
		gclass8_0.method_6("nudCountWallTo", nudCountWallTo.Value);
		gclass8_0.method_6("ckbDangBaiLenNhom", E58D2197.Checked);
		gclass8_0.method_6("nudCountGroupFrom", nudCountGroupFrom.Value);
		gclass8_0.method_6("nudCountGroupTo", nudCountGroupTo.Value);
		gclass8_0.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		int num = 0;
		if (rbTuNhap.Checked)
		{
			num = 1;
		}
		gclass8_0.method_6("typePost", num);
		gclass8_0.method_6("lstNhomTuNhap", txtNhomTuNhap.Text);
		gclass8_0.method_6("ckbChiDangNhomDaThamGia", B510B614.Checked);
		gclass8_0.method_6("ckbXoaNhomDaDang", F797411C.Checked);
		gclass8_0.method_6("ckbOnlyDangNhomKhongKiemDuyet", ckbOnlyDangNhomKhongKiemDuyet.Checked);
		gclass8_0.method_6("ckbUuTienNhomNhieuThanhVien", E310A809.Checked);
		gclass8_0.method_6("ckbKhongDangTrung", EA8F2226.Checked);
		gclass8_0.method_6("ckbTuongTac", ckbTuongTac.Checked);
		gclass8_0.method_6("ckbTuongTacBaiVietDaDang", ckbTuongTacBaiVietDaDang.Checked);
		gclass8_0.method_6("ckbDangBaiLenPage", D29696B7.Checked);
		gclass8_0.method_6("nudCountPageFrom", nudCountPageFrom.Value);
		gclass8_0.method_6("nudCountPageTo", nudCountPageTo.Value);
		gclass8_0.method_6("ckbCopyPost", ckbCopyPost.Checked);
		gclass8_0.method_6("txtIdPost", txtIdPost.Text.Trim());
		gclass8_0.method_6("ckbXoaIdPostDaDung", ckbXoaIdPostDaDung.Checked);
		gclass8_0.method_6("ckbXoaHashtag", ckbXoaHashtag.Checked);
		gclass8_0.method_6("ckbThemVaoCuoiNoiDung", ckbThemVaoCuoiNoiDung.Checked);
		gclass8_0.method_6("txtNoiDungThemVaoCuoi", E4A0A230.Text.Trim());
		string text2 = gclass8_0.method_10();
		if (DC0C299F == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, AD030117, text2))
				{
					C8BEDDB8 = true;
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
			if (Class144.smethod_11(E52CC42F, text, text2))
			{
				C8BEDDB8 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void F22CD9B3(object sender, EventArgs e)
	{
		Close();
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

	private void method_1()
	{
		E58D2197_CheckedChanged(null, null);
		D29696B7_CheckedChanged(null, null);
		B28C4305_CheckedChanged(null, null);
		ckbAnh_CheckedChanged(null, null);
		ckbUseAvatar_CheckedChanged(null, null);
		rbTuNhap_CheckedChanged(null, null);
		ckbTuongTac_CheckedChanged(null, null);
		C9878F9F(null, null);
		A3884830(null, null);
		A52EF085(null, null);
		B826DAA9(null, null);
	}

	private void B28C4305_CheckedChanged(object sender, EventArgs e)
	{
		F91ED007.Enabled = B28C4305.Checked;
		B59A2509_CheckedChanged(null, null);
	}

	private void ckbAnh_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = ckbAnh.Checked;
		if (ckbAnh.Checked)
		{
			B59A2509.Checked = false;
		}
	}

	private void C49F5BB6(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, C039D737, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void D9A0E02A_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void A4ABEFA3_Click(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtNoiDung.Focus();
	}

	private void cbbTuyChonNoiDung_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, C039D737, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void E58D2197_CheckedChanged(object sender, EventArgs e)
	{
		plDangBaiLenNhom.Enabled = E58D2197.Checked;
	}

	private void rbTuNhap_CheckedChanged(object sender, EventArgs e)
	{
		plTuNhap.Enabled = rbTuNhap.Checked;
		if (rbTuNhap.Checked)
		{
			if (!B510B614.Checked)
			{
				ckbOnlyDangNhomKhongKiemDuyet.Checked = false;
				ckbOnlyDangNhomKhongKiemDuyet.Enabled = false;
				E310A809.Checked = false;
				E310A809.Enabled = false;
			}
		}
		else
		{
			ckbOnlyDangNhomKhongKiemDuyet.Enabled = true;
			E310A809.Enabled = true;
		}
	}

	private void txtNhomTuNhap_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(sender as RichTextBox, rbTuNhap);
	}

	private void B510B614_CheckedChanged(object sender, EventArgs e)
	{
		if (!B510B614.Checked)
		{
			ckbOnlyDangNhomKhongKiemDuyet.Checked = false;
			ckbOnlyDangNhomKhongKiemDuyet.Enabled = false;
			E310A809.Checked = false;
			E310A809.Enabled = false;
		}
		else
		{
			ckbOnlyDangNhomKhongKiemDuyet.Enabled = true;
			E310A809.Enabled = true;
		}
	}

	private void ckbTuongTac_CheckedChanged(object sender, EventArgs e)
	{
		lblTuongTacNhom.Enabled = ckbTuongTac.Checked;
	}

	private void lblTuongTacNhom_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(ucTuongTacProfile_0, this);
	}

	private void D29696B7_CheckedChanged(object sender, EventArgs e)
	{
		B7B3FC15.Enabled = D29696B7.Checked;
	}

	private void ckbUseAvatar_CheckedChanged(object sender, EventArgs e)
	{
		C339F193.Enabled = !ckbUseAvatar.Checked;
	}

	private void B59A2509_CheckedChanged(object sender, EventArgs e)
	{
		if (B28C4305.Checked && B59A2509.Checked)
		{
			ckbAnh.Checked = false;
			ckbAnh.Enabled = false;
		}
		else
		{
			ckbAnh.Enabled = true;
		}
	}

	private void A3884830(object sender, EventArgs e)
	{
		plDangBaiLenTuong.Enabled = ckbDangBaiLenTuong.Checked;
	}

	private void AC342EBC(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtIdPost, C8B65B28);
	}

	private void A52EF085(object sender, EventArgs e)
	{
		AF286F31.Enabled = ckbCopyPost.Checked;
		if (ckbCopyPost.Checked)
		{
			B28C4305.Checked = false;
			ckbAnh.Checked = false;
		}
		B28C4305.Enabled = !ckbCopyPost.Checked;
		ckbAnh.Enabled = !ckbCopyPost.Checked;
	}

	private void B826DAA9(object sender, EventArgs e)
	{
		E4A0A230.Enabled = ckbThemVaoCuoiNoiDung.Checked;
	}

	private void plAnh_Paint(object sender, PaintEventArgs e)
	{
	}

	private void EA844CBB(object sender, EventArgs e)
	{
		B59A2509.Enabled = !ckbUuTienMbasic.Checked;
		if (ckbUuTienMbasic.Checked)
		{
			B59A2509.Checked = false;
		}
	}

	private void lblTuongTacBaiViet_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(ucTuongTacBaiViet_0, this);
	}

	private void C9878F9F(object sender, EventArgs e)
	{
		lblTuongTacBaiViet.Enabled = ckbTuongTacBaiVietDaDang.Checked;
	}

	private void method_2(object sender, EventArgs e)
	{
		grTuyChon.Height = 477;
	}

	private void method_3(object sender, EventArgs e)
	{
		grTuyChon.Height = 501;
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
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDDangBai));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FE856503 = new System.Windows.Forms.Panel();
		C213A7A4 = new System.Windows.Forms.Button();
		DE29CBA7 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		A2A04500 = new System.Windows.Forms.GroupBox();
		ckbCopyPost = new System.Windows.Forms.CheckBox();
		B28C4305 = new System.Windows.Forms.CheckBox();
		AF286F31 = new System.Windows.Forms.Panel();
		ckbXoaHashtag = new System.Windows.Forms.CheckBox();
		ckbXoaIdPostDaDung = new System.Windows.Forms.CheckBox();
		ckbThemVaoCuoiNoiDung = new System.Windows.Forms.CheckBox();
		C8B65B28 = new System.Windows.Forms.Label();
		D9A0E02A = new System.Windows.Forms.LinkLabel();
		E4A0A230 = new System.Windows.Forms.RichTextBox();
		txtIdPost = new System.Windows.Forms.RichTextBox();
		E1851F0B = new System.Windows.Forms.Label();
		F91ED007 = new System.Windows.Forms.Panel();
		AD0604B4 = new System.Windows.Forms.CheckBox();
		cbbTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		A4ABEFA3 = new System.Windows.Forms.Button();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		B59A2509 = new System.Windows.Forms.CheckBox();
		AA34382D = new System.Windows.Forms.Label();
		C039D737 = new System.Windows.Forms.Label();
		ckbAnh = new System.Windows.Forms.CheckBox();
		plAnh = new System.Windows.Forms.Panel();
		C339F193 = new System.Windows.Forms.Panel();
		txtPathAnh = new System.Windows.Forms.TextBox();
		DA24512D = new System.Windows.Forms.Label();
		BD0C9A8B = new System.Windows.Forms.NumericUpDown();
		ckbXoaAnh = new System.Windows.Forms.CheckBox();
		label10 = new System.Windows.Forms.Label();
		AAB7C532 = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		ckbUseAvatar = new System.Windows.Forms.CheckBox();
		grTuyChon = new System.Windows.Forms.GroupBox();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		plDangBaiLenTuong = new System.Windows.Forms.Panel();
		label4 = new System.Windows.Forms.Label();
		nudCountWallTo = new System.Windows.Forms.NumericUpDown();
		label5 = new System.Windows.Forms.Label();
		nudCountWallFrom = new System.Windows.Forms.NumericUpDown();
		B7B3FC15 = new System.Windows.Forms.Panel();
		label21 = new System.Windows.Forms.Label();
		nudCountPageTo = new System.Windows.Forms.NumericUpDown();
		D4BA1285 = new System.Windows.Forms.Label();
		nudCountPageFrom = new System.Windows.Forms.NumericUpDown();
		plDangBaiLenNhom = new System.Windows.Forms.Panel();
		EA8F2226 = new System.Windows.Forms.CheckBox();
		E310A809 = new System.Windows.Forms.CheckBox();
		lblTuongTacBaiViet = new System.Windows.Forms.LinkLabel();
		lblTuongTacNhom = new System.Windows.Forms.LinkLabel();
		ckbOnlyDangNhomKhongKiemDuyet = new System.Windows.Forms.CheckBox();
		panel3 = new System.Windows.Forms.Panel();
		plTuNhap = new System.Windows.Forms.Panel();
		txtNhomTuNhap = new System.Windows.Forms.RichTextBox();
		B510B614 = new System.Windows.Forms.CheckBox();
		F797411C = new System.Windows.Forms.CheckBox();
		rbTuNhap = new System.Windows.Forms.RadioButton();
		rbRandom = new System.Windows.Forms.RadioButton();
		label12 = new System.Windows.Forms.Label();
		nudCountGroupTo = new System.Windows.Forms.NumericUpDown();
		ckbTuongTacBaiVietDaDang = new System.Windows.Forms.CheckBox();
		ckbTuongTac = new System.Windows.Forms.CheckBox();
		nudCountGroupFrom = new System.Windows.Forms.NumericUpDown();
		D437DE9E = new System.Windows.Forms.Label();
		E10BF002 = new System.Windows.Forms.Label();
		D29696B7 = new System.Windows.Forms.CheckBox();
		E58D2197 = new System.Windows.Forms.CheckBox();
		ckbDangBaiLenTuong = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label20 = new System.Windows.Forms.Label();
		label15 = new System.Windows.Forms.Label();
		DB2B71BC = new System.Windows.Forms.Button();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		FE856503.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DE29CBA7).BeginInit();
		panel1.SuspendLayout();
		A2A04500.SuspendLayout();
		AF286F31.SuspendLayout();
		F91ED007.SuspendLayout();
		plAnh.SuspendLayout();
		C339F193.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)BD0C9A8B).BeginInit();
		((System.ComponentModel.ISupportInitialize)AAB7C532).BeginInit();
		grTuyChon.SuspendLayout();
		plDangBaiLenTuong.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountWallTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountWallFrom).BeginInit();
		B7B3FC15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountPageTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).BeginInit();
		plDangBaiLenNhom.SuspendLayout();
		panel3.SuspendLayout();
		plTuNhap.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudCountGroupTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudCountGroupFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(978, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Đăng bài";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = FE856503;
		bunifuDragControl_1.Vertical = true;
		FE856503.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FE856503.BackColor = System.Drawing.Color.White;
		FE856503.Controls.Add(C213A7A4);
		FE856503.Controls.Add(DE29CBA7);
		FE856503.Controls.Add(bunifuCustomLabel1);
		FE856503.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FE856503.Location = new System.Drawing.Point(0, 3);
		FE856503.Name = "pnlHeader";
		FE856503.Size = new System.Drawing.Size(978, 31);
		FE856503.TabIndex = 9;
		C213A7A4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C213A7A4.Cursor = System.Windows.Forms.Cursors.Hand;
		C213A7A4.FlatAppearance.BorderSize = 0;
		C213A7A4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C213A7A4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C213A7A4.ForeColor = System.Drawing.Color.White;
		C213A7A4.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		C213A7A4.Location = new System.Drawing.Point(947, 1);
		C213A7A4.Name = "button1";
		C213A7A4.Size = new System.Drawing.Size(30, 30);
		C213A7A4.TabIndex = 0;
		C213A7A4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C213A7A4.UseVisualStyleBackColor = true;
		C213A7A4.Click += new System.EventHandler(C213A7A4_Click);
		DE29CBA7.Cursor = System.Windows.Forms.Cursors.Default;
		DE29CBA7.Image = B912121A.D7043492;
		DE29CBA7.Location = new System.Drawing.Point(3, 2);
		DE29CBA7.Name = "pictureBox1";
		DE29CBA7.Size = new System.Drawing.Size(34, 27);
		DE29CBA7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		DE29CBA7.TabIndex = 76;
		DE29CBA7.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(A2A04500);
		panel1.Controls.Add(grTuyChon);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label20);
		panel1.Controls.Add(label15);
		panel1.Controls.Add(DB2B71BC);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(981, 643);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		A2A04500.Controls.Add(ckbCopyPost);
		A2A04500.Controls.Add(B28C4305);
		A2A04500.Controls.Add(AF286F31);
		A2A04500.Controls.Add(F91ED007);
		A2A04500.Controls.Add(ckbAnh);
		A2A04500.Controls.Add(plAnh);
		A2A04500.Location = new System.Drawing.Point(30, 107);
		A2A04500.Name = "groupBox1";
		A2A04500.Size = new System.Drawing.Size(600, 477);
		A2A04500.TabIndex = 72;
		A2A04500.TabStop = false;
		A2A04500.Text = "Nội dung";
		ckbCopyPost.AutoSize = true;
		ckbCopyPost.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCopyPost.Location = new System.Drawing.Point(356, 22);
		ckbCopyPost.Name = "ckbCopyPost";
		ckbCopyPost.Size = new System.Drawing.Size(124, 20);
		ckbCopyPost.TabIndex = 66;
		ckbCopyPost.Text = "Sao chép bài viết";
		ckbCopyPost.UseVisualStyleBackColor = true;
		ckbCopyPost.CheckedChanged += new System.EventHandler(A52EF085);
		B28C4305.AutoSize = true;
		B28C4305.Cursor = System.Windows.Forms.Cursors.Hand;
		B28C4305.Location = new System.Drawing.Point(9, 22);
		B28C4305.Name = "ckbVanBan";
		B28C4305.Size = new System.Drawing.Size(76, 20);
		B28C4305.TabIndex = 66;
		B28C4305.Text = "Nội dung";
		B28C4305.UseVisualStyleBackColor = true;
		B28C4305.CheckedChanged += new System.EventHandler(B28C4305_CheckedChanged);
		AF286F31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		AF286F31.Controls.Add(ckbXoaHashtag);
		AF286F31.Controls.Add(ckbXoaIdPostDaDung);
		AF286F31.Controls.Add(ckbThemVaoCuoiNoiDung);
		AF286F31.Controls.Add(C8B65B28);
		AF286F31.Controls.Add(D9A0E02A);
		AF286F31.Controls.Add(E4A0A230);
		AF286F31.Controls.Add(txtIdPost);
		AF286F31.Controls.Add(E1851F0B);
		AF286F31.Location = new System.Drawing.Point(356, 45);
		AF286F31.Name = "plCopyPost";
		AF286F31.Size = new System.Drawing.Size(236, 422);
		AF286F31.TabIndex = 71;
		ckbXoaHashtag.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbXoaHashtag.AutoSize = true;
		ckbXoaHashtag.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaHashtag.Location = new System.Drawing.Point(6, 246);
		ckbXoaHashtag.Name = "ckbXoaHashtag";
		ckbXoaHashtag.Size = new System.Drawing.Size(201, 20);
		ckbXoaHashtag.TabIndex = 66;
		ckbXoaHashtag.Text = "Xo\u0301a hashtag co\u0301 trong nô\u0323i dung";
		ckbXoaHashtag.UseVisualStyleBackColor = true;
		ckbXoaHashtag.CheckedChanged += new System.EventHandler(B826DAA9);
		ckbXoaIdPostDaDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbXoaIdPostDaDung.AutoSize = true;
		ckbXoaIdPostDaDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaIdPostDaDung.Location = new System.Drawing.Point(6, 222);
		ckbXoaIdPostDaDung.Name = "ckbXoaIdPostDaDung";
		ckbXoaIdPostDaDung.Size = new System.Drawing.Size(158, 20);
		ckbXoaIdPostDaDung.TabIndex = 66;
		ckbXoaIdPostDaDung.Text = "Xóa Id bài viết đã dùng";
		ckbXoaIdPostDaDung.UseVisualStyleBackColor = true;
		ckbXoaIdPostDaDung.CheckedChanged += new System.EventHandler(B826DAA9);
		ckbThemVaoCuoiNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbThemVaoCuoiNoiDung.AutoSize = true;
		ckbThemVaoCuoiNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThemVaoCuoiNoiDung.Location = new System.Drawing.Point(6, 272);
		ckbThemVaoCuoiNoiDung.Name = "ckbThemVaoCuoiNoiDung";
		ckbThemVaoCuoiNoiDung.Size = new System.Drawing.Size(163, 20);
		ckbThemVaoCuoiNoiDung.TabIndex = 66;
		ckbThemVaoCuoiNoiDung.Text = "Thêm vào cuối nội dung";
		ckbThemVaoCuoiNoiDung.UseVisualStyleBackColor = true;
		ckbThemVaoCuoiNoiDung.CheckedChanged += new System.EventHandler(B826DAA9);
		C8B65B28.AutoSize = true;
		C8B65B28.Location = new System.Drawing.Point(1, 4);
		C8B65B28.Name = "lblIdPost";
		C8B65B28.Size = new System.Drawing.Size(152, 16);
		C8B65B28.TabIndex = 179;
		C8B65B28.Text = "Danh sách Id bài viết (0):";
		D9A0E02A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D9A0E02A.AutoSize = true;
		D9A0E02A.Cursor = System.Windows.Forms.Cursors.Hand;
		D9A0E02A.Location = new System.Drawing.Point(150, 401);
		D9A0E02A.Name = "linkLabel2";
		D9A0E02A.Size = new System.Drawing.Size(81, 16);
		D9A0E02A.TabIndex = 183;
		D9A0E02A.TabStop = true;
		D9A0E02A.Text = "Random icon";
		D9A0E02A.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(D9A0E02A_LinkClicked);
		E4A0A230.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E4A0A230.Location = new System.Drawing.Point(6, 294);
		E4A0A230.Name = "txtNoiDungThemVaoCuoi";
		E4A0A230.Size = new System.Drawing.Size(224, 105);
		E4A0A230.TabIndex = 180;
		E4A0A230.Text = "";
		E4A0A230.WordWrap = false;
		E4A0A230.TextChanged += new System.EventHandler(AC342EBC);
		txtIdPost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtIdPost.Location = new System.Drawing.Point(5, 24);
		txtIdPost.Name = "txtIdPost";
		txtIdPost.Size = new System.Drawing.Size(224, 192);
		txtIdPost.TabIndex = 180;
		txtIdPost.Text = "";
		txtIdPost.WordWrap = false;
		txtIdPost.TextChanged += new System.EventHandler(AC342EBC);
		E1851F0B.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		E1851F0B.AutoSize = true;
		E1851F0B.Location = new System.Drawing.Point(3, 401);
		E1851F0B.Name = "label6";
		E1851F0B.Size = new System.Drawing.Size(143, 16);
		E1851F0B.TabIndex = 178;
		E1851F0B.Text = "(Spin nội dung {a|b|c})";
		F91ED007.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F91ED007.Controls.Add(AD0604B4);
		F91ED007.Controls.Add(cbbTuyChonNoiDung);
		F91ED007.Controls.Add(A4ABEFA3);
		F91ED007.Controls.Add(txtNoiDung);
		F91ED007.Controls.Add(B59A2509);
		F91ED007.Controls.Add(AA34382D);
		F91ED007.Controls.Add(C039D737);
		F91ED007.Location = new System.Drawing.Point(26, 45);
		F91ED007.Name = "plVanBan";
		F91ED007.Size = new System.Drawing.Size(307, 286);
		F91ED007.TabIndex = 71;
		AD0604B4.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AD0604B4.AutoSize = true;
		AD0604B4.Cursor = System.Windows.Forms.Cursors.Hand;
		AD0604B4.Location = new System.Drawing.Point(6, 261);
		AD0604B4.Name = "ckbXoaNoiDung";
		AD0604B4.Size = new System.Drawing.Size(169, 20);
		AD0604B4.TabIndex = 185;
		AD0604B4.Text = "Xóa nội dung đã sử dụng";
		AD0604B4.UseVisualStyleBackColor = true;
		cbbTuyChonNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		cbbTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDung.FormattingEnabled = true;
		cbbTuyChonNoiDung.Location = new System.Drawing.Point(80, 233);
		cbbTuyChonNoiDung.Name = "cbbTuyChonNoiDung";
		cbbTuyChonNoiDung.Size = new System.Drawing.Size(190, 24);
		cbbTuyChonNoiDung.TabIndex = 184;
		cbbTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(cbbTuyChonNoiDung_SelectedIndexChanged);
		A4ABEFA3.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A4ABEFA3.Cursor = System.Windows.Forms.Cursors.Hand;
		A4ABEFA3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A4ABEFA3.Location = new System.Drawing.Point(274, 232);
		A4ABEFA3.Name = "btnHuongDanNhapNoiDung";
		A4ABEFA3.Size = new System.Drawing.Size(26, 26);
		A4ABEFA3.TabIndex = 182;
		A4ABEFA3.Text = "?";
		A4ABEFA3.UseVisualStyleBackColor = true;
		A4ABEFA3.Click += new System.EventHandler(A4ABEFA3_Click);
		txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNoiDung.Location = new System.Drawing.Point(5, 24);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(295, 202);
		txtNoiDung.TabIndex = 180;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(C49F5BB6);
		B59A2509.AutoSize = true;
		B59A2509.Cursor = System.Windows.Forms.Cursors.Hand;
		B59A2509.Location = new System.Drawing.Point(162, 3);
		B59A2509.Name = "ckbUseBackground";
		B59A2509.Size = new System.Drawing.Size(144, 20);
		B59A2509.TabIndex = 64;
		B59A2509.Text = "Sử dụng Background";
		B59A2509.UseVisualStyleBackColor = true;
		B59A2509.CheckedChanged += new System.EventHandler(B59A2509_CheckedChanged);
		AA34382D.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AA34382D.AutoSize = true;
		AA34382D.Location = new System.Drawing.Point(3, 236);
		AA34382D.Name = "label9";
		AA34382D.Size = new System.Drawing.Size(64, 16);
		AA34382D.TabIndex = 181;
		AA34382D.Text = "Tùy chọn:";
		C039D737.AutoSize = true;
		C039D737.Location = new System.Drawing.Point(1, 4);
		C039D737.Name = "lblNoiDung";
		C039D737.Size = new System.Drawing.Size(136, 16);
		C039D737.TabIndex = 179;
		C039D737.Text = "Nội dung đăng bài (0):";
		ckbAnh.AutoSize = true;
		ckbAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAnh.Location = new System.Drawing.Point(9, 338);
		ckbAnh.Name = "ckbAnh";
		ckbAnh.Size = new System.Drawing.Size(48, 20);
		ckbAnh.TabIndex = 65;
		ckbAnh.Text = "A\u0309nh";
		ckbAnh.UseVisualStyleBackColor = true;
		ckbAnh.CheckedChanged += new System.EventHandler(ckbAnh_CheckedChanged);
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(C339F193);
		plAnh.Controls.Add(ckbUseAvatar);
		plAnh.Location = new System.Drawing.Point(26, 360);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(307, 107);
		plAnh.TabIndex = 69;
		plAnh.Paint += new System.Windows.Forms.PaintEventHandler(plAnh_Paint);
		C339F193.Controls.Add(txtPathAnh);
		C339F193.Controls.Add(DA24512D);
		C339F193.Controls.Add(BD0C9A8B);
		C339F193.Controls.Add(ckbXoaAnh);
		C339F193.Controls.Add(label10);
		C339F193.Controls.Add(AAB7C532);
		C339F193.Controls.Add(label2);
		C339F193.Location = new System.Drawing.Point(-1, -1);
		C339F193.Name = "plNotUseAvatar";
		C339F193.Size = new System.Drawing.Size(307, 81);
		C339F193.TabIndex = 34;
		txtPathAnh.Location = new System.Drawing.Point(83, 5);
		txtPathAnh.Name = "txtPathAnh";
		txtPathAnh.Size = new System.Drawing.Size(218, 23);
		txtPathAnh.TabIndex = 1;
		DA24512D.AutoSize = true;
		DA24512D.Location = new System.Drawing.Point(4, 8);
		DA24512D.Name = "label3";
		DA24512D.Size = new System.Drawing.Size(73, 16);
		DA24512D.TabIndex = 0;
		DA24512D.Text = "Folder ảnh:";
		BD0C9A8B.Location = new System.Drawing.Point(83, 33);
		BD0C9A8B.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		BD0C9A8B.Name = "nudSoLuongAnhFrom";
		BD0C9A8B.Size = new System.Drawing.Size(45, 23);
		BD0C9A8B.TabIndex = 3;
		ckbXoaAnh.AutoSize = true;
		ckbXoaAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbXoaAnh.Location = new System.Drawing.Point(7, 60);
		ckbXoaAnh.Name = "ckbXoaAnh";
		ckbXoaAnh.Size = new System.Drawing.Size(141, 20);
		ckbXoaAnh.TabIndex = 33;
		ckbXoaAnh.Text = "Xóa ảnh đã sử dụng";
		ckbXoaAnh.UseVisualStyleBackColor = true;
		ckbXoaAnh.CheckedChanged += new System.EventHandler(ckbUseAvatar_CheckedChanged);
		label10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label10.Location = new System.Drawing.Point(130, 35);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(29, 16);
		label10.TabIndex = 0;
		label10.Text = ">";
		label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AAB7C532.Location = new System.Drawing.Point(161, 33);
		AAB7C532.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		AAB7C532.Name = "nudSoLuongAnhTo";
		AAB7C532.Size = new System.Drawing.Size(45, 23);
		AAB7C532.TabIndex = 3;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(4, 35);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(74, 16);
		label2.TabIndex = 0;
		label2.Text = "Sô\u0301 a\u0309nh/bài:";
		ckbUseAvatar.AutoSize = true;
		ckbUseAvatar.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUseAvatar.Location = new System.Drawing.Point(6, 82);
		ckbUseAvatar.Name = "ckbUseAvatar";
		ckbUseAvatar.Size = new System.Drawing.Size(196, 20);
		ckbUseAvatar.TabIndex = 33;
		ckbUseAvatar.Text = "Sử dụng avatar làm ảnh đăng";
		ckbUseAvatar.UseVisualStyleBackColor = true;
		ckbUseAvatar.CheckedChanged += new System.EventHandler(ckbUseAvatar_CheckedChanged);
		grTuyChon.Controls.Add(ckbUuTienMbasic);
		grTuyChon.Controls.Add(plDangBaiLenTuong);
		grTuyChon.Controls.Add(B7B3FC15);
		grTuyChon.Controls.Add(plDangBaiLenNhom);
		grTuyChon.Controls.Add(D29696B7);
		grTuyChon.Controls.Add(E58D2197);
		grTuyChon.Controls.Add(ckbDangBaiLenTuong);
		grTuyChon.Location = new System.Drawing.Point(636, 107);
		grTuyChon.Name = "grTuyChon";
		grTuyChon.Size = new System.Drawing.Size(310, 477);
		grTuyChon.TabIndex = 70;
		grTuyChon.TabStop = false;
		grTuyChon.Text = "Tùy chọn";
		ckbUuTienMbasic.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(9, 488);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 198;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		ckbUuTienMbasic.CheckedChanged += new System.EventHandler(EA844CBB);
		plDangBaiLenTuong.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plDangBaiLenTuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDangBaiLenTuong.Controls.Add(label4);
		plDangBaiLenTuong.Controls.Add(nudCountWallTo);
		plDangBaiLenTuong.Controls.Add(label5);
		plDangBaiLenTuong.Controls.Add(nudCountWallFrom);
		plDangBaiLenTuong.Location = new System.Drawing.Point(29, 44);
		plDangBaiLenTuong.Name = "plDangBaiLenTuong";
		plDangBaiLenTuong.Size = new System.Drawing.Size(270, 31);
		plDangBaiLenTuong.TabIndex = 1;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 5);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(84, 16);
		label4.TabIndex = 49;
		label4.Text = "Số lượng bài:";
		nudCountWallTo.Location = new System.Drawing.Point(187, 3);
		nudCountWallTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountWallTo.Name = "nudCountWallTo";
		nudCountWallTo.Size = new System.Drawing.Size(56, 23);
		nudCountWallTo.TabIndex = 48;
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label5.Location = new System.Drawing.Point(166, 5);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(18, 16);
		label5.TabIndex = 51;
		label5.Text = ">";
		nudCountWallFrom.Location = new System.Drawing.Point(108, 3);
		nudCountWallFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountWallFrom.Name = "nudCountWallFrom";
		nudCountWallFrom.Size = new System.Drawing.Size(56, 23);
		nudCountWallFrom.TabIndex = 47;
		B7B3FC15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B7B3FC15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B7B3FC15.Controls.Add(label21);
		B7B3FC15.Controls.Add(nudCountPageTo);
		B7B3FC15.Controls.Add(D4BA1285);
		B7B3FC15.Controls.Add(nudCountPageFrom);
		B7B3FC15.Location = new System.Drawing.Point(29, 562);
		B7B3FC15.Name = "plDangBaiLenPage";
		B7B3FC15.Size = new System.Drawing.Size(270, 27);
		B7B3FC15.TabIndex = 1;
		label21.AutoSize = true;
		label21.Location = new System.Drawing.Point(3, 3);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(95, 16);
		label21.TabIndex = 49;
		label21.Text = "Số lượng page:";
		nudCountPageTo.Location = new System.Drawing.Point(187, 1);
		nudCountPageTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountPageTo.Name = "nudCountPageTo";
		nudCountPageTo.Size = new System.Drawing.Size(56, 23);
		nudCountPageTo.TabIndex = 48;
		D4BA1285.AutoSize = true;
		D4BA1285.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D4BA1285.Location = new System.Drawing.Point(166, 3);
		D4BA1285.Name = "label23";
		D4BA1285.Size = new System.Drawing.Size(18, 16);
		D4BA1285.TabIndex = 51;
		D4BA1285.Text = ">";
		nudCountPageFrom.Location = new System.Drawing.Point(108, 1);
		nudCountPageFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountPageFrom.Name = "nudCountPageFrom";
		nudCountPageFrom.Size = new System.Drawing.Size(56, 23);
		nudCountPageFrom.TabIndex = 47;
		plDangBaiLenNhom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plDangBaiLenNhom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDangBaiLenNhom.Controls.Add(EA8F2226);
		plDangBaiLenNhom.Controls.Add(E310A809);
		plDangBaiLenNhom.Controls.Add(lblTuongTacBaiViet);
		plDangBaiLenNhom.Controls.Add(lblTuongTacNhom);
		plDangBaiLenNhom.Controls.Add(ckbOnlyDangNhomKhongKiemDuyet);
		plDangBaiLenNhom.Controls.Add(panel3);
		plDangBaiLenNhom.Controls.Add(label12);
		plDangBaiLenNhom.Controls.Add(nudCountGroupTo);
		plDangBaiLenNhom.Controls.Add(ckbTuongTacBaiVietDaDang);
		plDangBaiLenNhom.Controls.Add(ckbTuongTac);
		plDangBaiLenNhom.Controls.Add(nudCountGroupFrom);
		plDangBaiLenNhom.Controls.Add(D437DE9E);
		plDangBaiLenNhom.Controls.Add(E10BF002);
		plDangBaiLenNhom.Location = new System.Drawing.Point(29, 103);
		plDangBaiLenNhom.Name = "plDangBaiLenNhom";
		plDangBaiLenNhom.Size = new System.Drawing.Size(270, 368);
		plDangBaiLenNhom.TabIndex = 1;
		EA8F2226.AutoSize = true;
		EA8F2226.Cursor = System.Windows.Forms.Cursors.Hand;
		EA8F2226.Location = new System.Drawing.Point(6, 290);
		EA8F2226.Name = "ckbKhongDangTrung";
		EA8F2226.Size = new System.Drawing.Size(163, 20);
		EA8F2226.TabIndex = 2;
		EA8F2226.Text = "Không đăng trùng nhóm";
		EA8F2226.UseVisualStyleBackColor = true;
		E310A809.AutoSize = true;
		E310A809.Cursor = System.Windows.Forms.Cursors.Hand;
		E310A809.Location = new System.Drawing.Point(6, 264);
		E310A809.Name = "ckbUuTienNhomNhieuThanhVien";
		E310A809.Size = new System.Drawing.Size(250, 20);
		E310A809.TabIndex = 1;
		E310A809.Text = "Ưu tiên đăng nhóm có nhiều thành viên";
		E310A809.UseVisualStyleBackColor = true;
		lblTuongTacBaiViet.AutoSize = true;
		lblTuongTacBaiViet.Cursor = System.Windows.Forms.Cursors.Hand;
		lblTuongTacBaiViet.Location = new System.Drawing.Point(209, 343);
		lblTuongTacBaiViet.Name = "lblTuongTacBaiViet";
		lblTuongTacBaiViet.Size = new System.Drawing.Size(47, 16);
		lblTuongTacBaiViet.TabIndex = 183;
		lblTuongTacBaiViet.TabStop = true;
		lblTuongTacBaiViet.Text = "Cài đặt";
		lblTuongTacBaiViet.Visible = false;
		lblTuongTacBaiViet.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblTuongTacBaiViet_LinkClicked);
		lblTuongTacNhom.AutoSize = true;
		lblTuongTacNhom.Cursor = System.Windows.Forms.Cursors.Hand;
		lblTuongTacNhom.Location = new System.Drawing.Point(209, 317);
		lblTuongTacNhom.Name = "lblTuongTacNhom";
		lblTuongTacNhom.Size = new System.Drawing.Size(47, 16);
		lblTuongTacNhom.TabIndex = 183;
		lblTuongTacNhom.TabStop = true;
		lblTuongTacNhom.Text = "Cài đặt";
		lblTuongTacNhom.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblTuongTacNhom_LinkClicked);
		ckbOnlyDangNhomKhongKiemDuyet.AutoSize = true;
		ckbOnlyDangNhomKhongKiemDuyet.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbOnlyDangNhomKhongKiemDuyet.Location = new System.Drawing.Point(6, 238);
		ckbOnlyDangNhomKhongKiemDuyet.Name = "ckbOnlyDangNhomKhongKiemDuyet";
		ckbOnlyDangNhomKhongKiemDuyet.Size = new System.Drawing.Size(216, 20);
		ckbOnlyDangNhomKhongKiemDuyet.TabIndex = 0;
		ckbOnlyDangNhomKhongKiemDuyet.Text = "Chỉ đăng nhóm không kiểm duyệt";
		ckbOnlyDangNhomKhongKiemDuyet.UseVisualStyleBackColor = true;
		panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel3.Controls.Add(plTuNhap);
		panel3.Controls.Add(rbTuNhap);
		panel3.Controls.Add(rbRandom);
		panel3.Location = new System.Drawing.Point(6, 52);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(257, 182);
		panel3.TabIndex = 67;
		plTuNhap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plTuNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuNhap.Controls.Add(txtNhomTuNhap);
		plTuNhap.Controls.Add(B510B614);
		plTuNhap.Controls.Add(F797411C);
		plTuNhap.Location = new System.Drawing.Point(22, 49);
		plTuNhap.Name = "plTuNhap";
		plTuNhap.Size = new System.Drawing.Size(230, 128);
		plTuNhap.TabIndex = 193;
		txtNhomTuNhap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtNhomTuNhap.Location = new System.Drawing.Point(3, 3);
		txtNhomTuNhap.Name = "txtNhomTuNhap";
		txtNhomTuNhap.Size = new System.Drawing.Size(222, 76);
		txtNhomTuNhap.TabIndex = 34;
		txtNhomTuNhap.Text = "";
		txtNhomTuNhap.WordWrap = false;
		txtNhomTuNhap.TextChanged += new System.EventHandler(txtNhomTuNhap_TextChanged);
		B510B614.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		B510B614.AutoSize = true;
		B510B614.Cursor = System.Windows.Forms.Cursors.Hand;
		B510B614.Location = new System.Drawing.Point(3, 82);
		B510B614.Name = "ckbChiDangNhomDaThamGia";
		B510B614.Size = new System.Drawing.Size(184, 20);
		B510B614.TabIndex = 33;
		B510B614.Text = "Chỉ đăng nhóm đã tham gia";
		B510B614.UseVisualStyleBackColor = true;
		B510B614.CheckedChanged += new System.EventHandler(B510B614_CheckedChanged);
		F797411C.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		F797411C.AutoSize = true;
		F797411C.Cursor = System.Windows.Forms.Cursors.Hand;
		F797411C.Location = new System.Drawing.Point(3, 104);
		F797411C.Name = "ckbXoaNhomDaDang";
		F797411C.Size = new System.Drawing.Size(150, 20);
		F797411C.TabIndex = 33;
		F797411C.Text = "Xóa ID nhóm đã đăng";
		F797411C.UseVisualStyleBackColor = true;
		rbTuNhap.AutoSize = true;
		rbTuNhap.Cursor = System.Windows.Forms.Cursors.Hand;
		rbTuNhap.Location = new System.Drawing.Point(3, 27);
		rbTuNhap.Name = "rbTuNhap";
		rbTuNhap.Size = new System.Drawing.Size(197, 20);
		rbTuNhap.TabIndex = 1;
		rbTuNhap.Text = "Nhóm do người dùng nhập (0)";
		rbTuNhap.UseVisualStyleBackColor = true;
		rbTuNhap.CheckedChanged += new System.EventHandler(rbTuNhap_CheckedChanged);
		rbRandom.AutoSize = true;
		rbRandom.Checked = true;
		rbRandom.Cursor = System.Windows.Forms.Cursors.Hand;
		rbRandom.Location = new System.Drawing.Point(3, 3);
		rbRandom.Name = "rbRandom";
		rbRandom.Size = new System.Drawing.Size(197, 20);
		rbRandom.TabIndex = 0;
		rbRandom.TabStop = true;
		rbRandom.Text = "Ngẫu nhiên nhóm đã tham gia";
		rbRandom.UseVisualStyleBackColor = true;
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(3, 31);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(100, 16);
		label12.TabIndex = 66;
		label12.Text = "Tùy chọn nhóm:";
		nudCountGroupTo.Location = new System.Drawing.Point(187, 4);
		nudCountGroupTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountGroupTo.Name = "nudCountGroupTo";
		nudCountGroupTo.Size = new System.Drawing.Size(56, 23);
		nudCountGroupTo.TabIndex = 53;
		ckbTuongTacBaiVietDaDang.AutoSize = true;
		ckbTuongTacBaiVietDaDang.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuongTacBaiVietDaDang.Location = new System.Drawing.Point(6, 342);
		ckbTuongTacBaiVietDaDang.Name = "ckbTuongTacBaiVietDaDang";
		ckbTuongTacBaiVietDaDang.Size = new System.Drawing.Size(179, 20);
		ckbTuongTacBaiVietDaDang.TabIndex = 57;
		ckbTuongTacBaiVietDaDang.Text = "Tương tác ba\u0300i viê\u0301t đa\u0303 đăng";
		ckbTuongTacBaiVietDaDang.UseVisualStyleBackColor = true;
		ckbTuongTacBaiVietDaDang.Visible = false;
		ckbTuongTacBaiVietDaDang.CheckedChanged += new System.EventHandler(C9878F9F);
		ckbTuongTac.AutoSize = true;
		ckbTuongTac.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuongTac.Location = new System.Drawing.Point(6, 316);
		ckbTuongTac.Name = "ckbTuongTac";
		ckbTuongTac.Size = new System.Drawing.Size(206, 20);
		ckbTuongTac.TabIndex = 57;
		ckbTuongTac.Text = "Tương tác nhóm trước khi đăng";
		ckbTuongTac.UseVisualStyleBackColor = true;
		ckbTuongTac.CheckedChanged += new System.EventHandler(ckbTuongTac_CheckedChanged);
		nudCountGroupFrom.Location = new System.Drawing.Point(108, 4);
		nudCountGroupFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudCountGroupFrom.Name = "nudCountGroupFrom";
		nudCountGroupFrom.Size = new System.Drawing.Size(56, 23);
		nudCountGroupFrom.TabIndex = 52;
		D437DE9E.AutoSize = true;
		D437DE9E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D437DE9E.Location = new System.Drawing.Point(166, 6);
		D437DE9E.Name = "label24";
		D437DE9E.Size = new System.Drawing.Size(18, 16);
		D437DE9E.TabIndex = 56;
		D437DE9E.Text = ">";
		E10BF002.AutoSize = true;
		E10BF002.Location = new System.Drawing.Point(3, 6);
		E10BF002.Name = "label26";
		E10BF002.Size = new System.Drawing.Size(99, 16);
		E10BF002.TabIndex = 54;
		E10BF002.Text = "Số lượng nhóm:";
		D29696B7.AutoSize = true;
		D29696B7.Cursor = System.Windows.Forms.Cursors.Hand;
		D29696B7.Location = new System.Drawing.Point(9, 540);
		D29696B7.Name = "ckbDangBaiLenPage";
		D29696B7.Size = new System.Drawing.Size(130, 20);
		D29696B7.TabIndex = 0;
		D29696B7.Text = "Đăng bài lên page";
		D29696B7.UseVisualStyleBackColor = true;
		D29696B7.CheckedChanged += new System.EventHandler(D29696B7_CheckedChanged);
		E58D2197.AutoSize = true;
		E58D2197.Cursor = System.Windows.Forms.Cursors.Hand;
		E58D2197.Location = new System.Drawing.Point(9, 81);
		E58D2197.Name = "ckbDangBaiLenNhom";
		E58D2197.Size = new System.Drawing.Size(134, 20);
		E58D2197.TabIndex = 0;
		E58D2197.Text = "Đăng bài lên nhóm";
		E58D2197.UseVisualStyleBackColor = true;
		E58D2197.CheckedChanged += new System.EventHandler(E58D2197_CheckedChanged);
		ckbDangBaiLenTuong.AutoSize = true;
		ckbDangBaiLenTuong.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDangBaiLenTuong.Location = new System.Drawing.Point(9, 22);
		ckbDangBaiLenTuong.Name = "ckbDangBaiLenTuong";
		ckbDangBaiLenTuong.Size = new System.Drawing.Size(135, 20);
		ckbDangBaiLenTuong.TabIndex = 0;
		ckbDangBaiLenTuong.Text = "Đăng bài lên tường";
		ckbDangBaiLenTuong.UseVisualStyleBackColor = true;
		ckbDangBaiLenTuong.CheckedChanged += new System.EventHandler(A3884830);
		nudDelayTo.Location = new System.Drawing.Point(228, 78);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 58;
		nudDelayFrom.Location = new System.Drawing.Point(131, 78);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 57;
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(193, 80);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(29, 16);
		label20.TabIndex = 61;
		label20.Text = ">";
		label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label15.AutoSize = true;
		label15.Location = new System.Drawing.Point(27, 80);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(87, 16);
		label15.TabIndex = 59;
		label15.Text = "Gia\u0303n ca\u0301ch (s):";
		DB2B71BC.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		DB2B71BC.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		DB2B71BC.Cursor = System.Windows.Forms.Cursors.Hand;
		DB2B71BC.FlatAppearance.BorderSize = 0;
		DB2B71BC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DB2B71BC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DB2B71BC.ForeColor = System.Drawing.Color.White;
		DB2B71BC.Location = new System.Drawing.Point(395, 600);
		DB2B71BC.Name = "btnAdd";
		DB2B71BC.Size = new System.Drawing.Size(92, 29);
		DB2B71BC.TabIndex = 3;
		DB2B71BC.Text = "Thêm";
		DB2B71BC.UseVisualStyleBackColor = false;
		DB2B71BC.Click += new System.EventHandler(DB2B71BC_Click);
		txtTenHanhDong.Location = new System.Drawing.Point(131, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(494, 600);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F22CD9B3);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(FE856503);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(978, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(981, 643);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDDangBai";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(F710483C);
		FE856503.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)DE29CBA7).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		A2A04500.ResumeLayout(false);
		A2A04500.PerformLayout();
		AF286F31.ResumeLayout(false);
		AF286F31.PerformLayout();
		F91ED007.ResumeLayout(false);
		F91ED007.PerformLayout();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		C339F193.ResumeLayout(false);
		C339F193.PerformLayout();
		((System.ComponentModel.ISupportInitialize)BD0C9A8B).EndInit();
		((System.ComponentModel.ISupportInitialize)AAB7C532).EndInit();
		grTuyChon.ResumeLayout(false);
		grTuyChon.PerformLayout();
		plDangBaiLenTuong.ResumeLayout(false);
		plDangBaiLenTuong.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountWallTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountWallFrom).EndInit();
		B7B3FC15.ResumeLayout(false);
		B7B3FC15.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountPageTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountPageFrom).EndInit();
		plDangBaiLenNhom.ResumeLayout(false);
		plDangBaiLenNhom.PerformLayout();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		plTuNhap.ResumeLayout(false);
		plTuNhap.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudCountGroupTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudCountGroupFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
