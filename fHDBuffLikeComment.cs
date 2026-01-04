using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBuffLikeComment : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string CAB77A31;

	internal string string_1;

	internal int int_0;

	internal static bool bool_0;

	internal List<CheckBox> E91CE790;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl DAADC802;

	internal Panel panel1;

	internal NumericUpDown AD226B10;

	internal NumericUpDown nudDelayFrom;

	internal TextBox B1046D25;

	internal Label BDA2B229;

	internal Label label5;

	internal Label label1;

	internal Button btnCancel;

	internal Button EC336738;

	internal BunifuCards F2A0D33E;

	internal Panel pnlHeader;

	internal Button B4B15621;

	internal PictureBox D52CE93C;

	internal BunifuCustomLabel B4850B3E;

	internal CheckBox ckbShareWall;

	internal Label label2;

	internal NumericUpDown nudTimeTo;

	internal NumericUpDown nudTimeFrom;

	internal Label F5A56495;

	internal Label label3;

	internal Panel plCommentText;

	internal RichTextBox txtComment;

	internal Label lblComment;

	internal Panel D59E429A;

	internal TextBox txtAnh;

	internal RichTextBox txtIdPost;

	internal CheckBox ckbSendAnh;

	internal CheckBox ckbComment;

	internal Label label12;

	internal Label EC06D72D;

	internal NumericUpDown nudSoLuongUidFrom;

	internal NumericUpDown nudSoLuongUidTo;

	internal Label F506D7B9;

	internal RadioButton rbCommentNgauNhien;

	internal RadioButton FC870C00;

	internal Label label13;

	internal Button FC39A91C;

	internal Button BD80E4A7;

	internal Panel AFA6D22C;

	internal CheckBox B217DEAD;

	internal Panel plTag;

	internal NumericUpDown E317703C;

	internal Label CDA04A0B;

	internal NumericUpDown F335310D;

	internal Label label14;

	internal CheckBox DE2E1AB3;

	internal CheckBox F015AC3A;

	internal ComboBox FB1F3239;

	internal Button btnHuongDanNhapNoiDung;

	internal Label A0335302;

	internal CheckBox ckbTuDongXoa;

	internal Panel panel2;

	internal Panel B8A07F99;

	internal CheckBox F58BEB03;

	internal CheckBox F4174794;

	internal CheckBox B7172198;

	internal CheckBox ckbHaha;

	internal CheckBox C5225609;

	internal CheckBox ckbLove;

	internal CheckBox C70BC7B9;

	internal Panel A235811B;

	internal RadioButton radioButton3;

	internal RadioButton radioButton4;

	internal Label D60908B7;

	internal CheckBox BD091B29;

	internal Panel plContentShare;

	internal ComboBox AC149AA4;

	internal Button E3A0A5A2;

	internal Label label15;

	internal CheckBox CE35C682;

	internal Panel panel6;

	internal RadioButton E8B6611C;

	internal RadioButton D6891038;

	internal Label label17;

	internal RichTextBox txtContentShare;

	internal Label lblContentShare;

	internal CheckBox ckbRunAPI;

	internal Panel FF9B56B8;

	internal ComboBox cbbTuyChonNoiDungEdit;

	internal Button button3;

	internal Label label4;

	internal RichTextBox B73D183A;

	internal Label lblCommentEdit;

	internal Label label6;

	internal Label A0972892;

	internal NumericUpDown nudDelayEditFrom;

	internal NumericUpDown nudDelayEditTo;

	internal CheckBox ckbEditComment;

	internal CheckBox ckbUuTienMbasic;

	internal Panel B03E341A;

	internal Panel D2A7958E;

	internal RadioButton radioButton5;

	internal RadioButton radioButton6;

	internal Label B78D7793;

	internal RichTextBox txtContentShareMess;

	internal Label DB83BBB1;

	internal CheckBox ckbShareMess;

	internal Label CBABDD01;

	internal Label CD8082BD;

	internal Label label20;

	internal NumericUpDown nudDelayMessFrom;

	internal NumericUpDown nudDelayMessTo;

	internal Label label21;

	internal NumericUpDown E2082296;

	internal NumericUpDown FF2768AA;

	internal ComboBox cbbTuyChonNoiDungShareMess;

	internal Button button4;

	internal Label label23;

	internal CheckBox ckbAutoDeleteContentShareMess;

	internal Panel plDeleteComment;

	internal Label label25;

	internal Label label27;

	internal NumericUpDown nudDelayDeleteFrom;

	internal NumericUpDown EAB7FE8B;

	internal CheckBox ckbDeleteComment;

	public fHDBuffLikeComment(string string_2, int D20BDD9C = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		string_1 = string_3;
		int_0 = D20BDD9C;
		string text = base.Name.Substring(1);
		string text2 = "Tương ta\u0301c ba\u0300i viê\u0301t";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (D20BDD9C)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			CAB77A31 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			B1046D25.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			EC336738.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			B1046D25.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
		E91CE790 = new List<CheckBox> { C70BC7B9, ckbLove, C5225609, ckbHaha, B7172198, F4174794, F58BEB03 };
	}

	private void fHDBuffLikeComment_Load(object sender, EventArgs e)
	{
		method_0();
		C5AB92A8();
		method_1();
		A68904A9();
		try
		{
			nudSoLuongUidFrom.Value = gclass8_0.method_4("nudSoLuongUidFrom", 1);
			nudSoLuongUidTo.Value = gclass8_0.method_4("nudSoLuongUidTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			AD226B10.Value = gclass8_0.method_4("nudDelayTo", 5);
			txtIdPost.Text = gclass8_0.method_1("txtIdPost");
			ckbTuDongXoa.Checked = gclass8_0.method_5("ckbTuDongXoa");
			ckbUuTienMbasic.Checked = gclass8_0.method_5("ckbUuTienMbasic");
			nudTimeFrom.Value = gclass8_0.method_4("nudTimeFrom", 3);
			nudTimeTo.Value = gclass8_0.method_4("nudTimeTo", 5);
			BD091B29.Checked = gclass8_0.method_5("ckbInteract");
			string text = gclass8_0.method_1("typeReaction", "Like");
			if (GClass6.A634CC94(text.Replace("|", "")))
			{
				List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
				for (int i = 0; i < list.Count; i++)
				{
					text = text.Replace(i.ToString(), list[i]);
				}
			}
			List<string> list2 = text.Split('|').ToList();
			for (int j = 0; j < list2.Count; j++)
			{
				foreach (CheckBox item in E91CE790)
				{
					if (item.Name.Substring(3) == list2[j])
					{
						item.Checked = true;
					}
				}
			}
			ckbComment.Checked = gclass8_0.method_5("ckbComment");
			txtComment.Text = gclass8_0.method_1("txtComment");
			FB1F3239.SelectedIndex = gclass8_0.method_4("typeNganCach");
			B217DEAD.Checked = gclass8_0.method_5("ckbAutoDeleteComment");
			ckbRunAPI.Checked = gclass8_0.method_5("ckbRunAPI");
			DE2E1AB3.Checked = gclass8_0.method_5("ckbTag");
			F335310D.Value = gclass8_0.method_4("nudSoLuongTagFrom", 3);
			E317703C.Value = gclass8_0.method_4("nudSoLuongTagTo", 5);
			F015AC3A.Checked = gclass8_0.method_5("ckbChiTagTenViet");
			ckbSendAnh.Checked = gclass8_0.method_5("ckbSendAnh");
			txtAnh.Text = gclass8_0.method_1("txtAnh");
			if (gclass8_0.method_4("typeComment") == 1)
			{
				rbCommentNgauNhien.Checked = true;
			}
			else
			{
				FC870C00.Checked = true;
			}
			ckbShareWall.Checked = gclass8_0.method_5("ckbShareWall");
			txtContentShare.Text = gclass8_0.method_1("txtContentShare");
			AC149AA4.SelectedIndex = gclass8_0.method_4("cbbTuyChonNoiDungShare");
			CE35C682.Checked = gclass8_0.method_5("ckbAutoDeleteContentShare");
			ckbShareMess.Checked = gclass8_0.method_5("ckbShareMess");
			FF2768AA.Value = gclass8_0.method_4("nudSoLuongMessFrom", 1);
			E2082296.Value = gclass8_0.method_4("nudSoLuongMessTo", 1);
			nudDelayMessFrom.Value = gclass8_0.method_4("nudDelayMessFrom", 3);
			nudDelayMessTo.Value = gclass8_0.method_4("nudDelayMessTo", 5);
			txtContentShareMess.Text = gclass8_0.method_1("txtContentShareMess");
			cbbTuyChonNoiDungShareMess.SelectedIndex = gclass8_0.method_4("cbbTuyChonNoiDungShareMess");
			ckbAutoDeleteContentShareMess.Checked = gclass8_0.method_5("ckbAutoDeleteContentShareMess");
			ckbDeleteComment.Checked = gclass8_0.method_5("ckbDeleteComment");
			nudDelayDeleteFrom.Value = gclass8_0.method_4("nudDelayDeleteFrom", 1);
			EAB7FE8B.Value = gclass8_0.method_4("nudDelayDeleteTo", 1);
			ckbEditComment.Checked = gclass8_0.method_5("ckbEditComment");
			nudDelayEditFrom.Value = gclass8_0.method_4("nudDelayEditFrom", 1);
			nudDelayEditTo.Value = gclass8_0.method_4("nudDelayEditTo", 1);
			B73D183A.Text = gclass8_0.method_1("txtCommentEdit");
			cbbTuyChonNoiDungEdit.SelectedIndex = gclass8_0.method_4("cbbTuyChonNoiDungEdit");
		}
		catch
		{
		}
		method_2();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(FB1F3239, list_);
	}

	private void C5AB92A8()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDungEdit, list_);
	}

	private void method_1()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(AC149AA4, list_);
	}

	private void A68904A9()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDungShareMess, list_);
	}

	private void B4B15621_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F5AAD196(object sender, EventArgs e)
	{
		string text = B1046D25.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongUidFrom", nudSoLuongUidFrom.Value);
		gClass.method_6("nudSoLuongUidTo", nudSoLuongUidTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", AD226B10.Value);
		gClass.method_6("txtIdPost", txtIdPost.Text.Trim());
		gClass.method_6("ckbTuDongXoa", ckbTuDongXoa.Checked);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		gClass.method_6("nudTimeFrom", nudTimeFrom.Value);
		gClass.method_6("nudTimeTo", nudTimeTo.Value);
		gClass.method_6("ckbInteract", BD091B29.Checked);
		string text2 = "";
		for (int i = 0; i < E91CE790.Count; i++)
		{
			if (E91CE790[i].Checked)
			{
				text2 = text2 + E91CE790[i].Name.Substring(3) + "|";
			}
		}
		gClass.method_6("typeReaction", text2.TrimEnd('|'));
		gClass.method_6("ckbComment", ckbComment.Checked);
		gClass.method_6("txtComment", txtComment.Text.Trim());
		gClass.method_6("typeNganCach", FB1F3239.SelectedIndex);
		gClass.method_6("ckbAutoDeleteComment", B217DEAD.Checked);
		gClass.method_6("ckbRunAPI", ckbRunAPI.Checked);
		gClass.method_6("ckbTag", DE2E1AB3.Checked);
		gClass.method_6("nudSoLuongTagFrom", F335310D.Value);
		gClass.method_6("nudSoLuongTagTo", E317703C.Value);
		gClass.method_6("ckbChiTagTenViet", F015AC3A.Checked);
		gClass.method_6("ckbSendAnh", ckbSendAnh.Checked);
		gClass.method_6("txtAnh", txtAnh.Text.Trim());
		int num = 0;
		if (rbCommentNgauNhien.Checked)
		{
			num = 1;
		}
		gClass.method_6("typeComment", num);
		gClass.method_6("ckbShareWall", ckbShareWall.Checked);
		gClass.method_6("txtContentShare", txtContentShare.Text.Trim());
		gClass.method_6("cbbTuyChonNoiDungShare", AC149AA4.SelectedIndex);
		gClass.method_6("ckbAutoDeleteContentShare", CE35C682.Checked);
		gClass.method_6("ckbShareMess", ckbShareMess.Checked);
		gClass.method_6("nudSoLuongMessFrom", FF2768AA.Value);
		gClass.method_6("nudSoLuongMessTo", E2082296.Value);
		gClass.method_6("nudDelayMessFrom", nudDelayMessFrom.Value);
		gClass.method_6("nudDelayMessTo", nudDelayMessTo.Value);
		gClass.method_6("txtContentShareMess", txtContentShareMess.Text.Trim());
		gClass.method_6("cbbTuyChonNoiDungShareMess", cbbTuyChonNoiDungShareMess.SelectedIndex);
		gClass.method_6("ckbAutoDeleteContentShareMess", ckbAutoDeleteContentShareMess.Checked);
		gClass.method_6("ckbDeleteComment", ckbDeleteComment.Checked);
		gClass.method_6("nudDelayDeleteFrom", nudDelayDeleteFrom.Value);
		gClass.method_6("nudDelayDeleteTo", EAB7FE8B.Value);
		gClass.method_6("ckbEditComment", ckbEditComment.Checked);
		gClass.method_6("nudDelayEditFrom", nudDelayEditFrom.Value);
		gClass.method_6("nudDelayEditTo", nudDelayEditTo.Value);
		gClass.method_6("txtCommentEdit", B73D183A.Text.Trim());
		gClass.method_6("cbbTuyChonNoiDungEdit", cbbTuyChonNoiDungEdit.SelectedIndex);
		string text3 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, CAB77A31, text3))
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
			if (Class144.smethod_11(string_1, text, text3))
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

	private void CD97543D(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void txtComment_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, FB1F3239.SelectedIndex);
	}

	private void method_2()
	{
		BD091B29_CheckedChanged(null, null);
		ckbComment_CheckedChanged(null, null);
		BF25B09C(null, null);
		txtComment_TextChanged(null, null);
		A4132281(null, null);
		ckbShareWall_CheckedChanged(null, null);
		C8B7B493(null, null);
		ckbShareMess_CheckedChanged(null, null);
		ckbDeleteComment_CheckedChanged(null, null);
	}

	private void BD091B29_CheckedChanged(object sender, EventArgs e)
	{
		B8A07F99.Enabled = BD091B29.Checked;
	}

	private void ckbComment_CheckedChanged(object sender, EventArgs e)
	{
		plCommentText.Enabled = ckbComment.Checked;
	}

	private void B526AA01(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtIdPost, label2);
	}

	private void ckbSendAnh_CheckedChanged(object sender, EventArgs e)
	{
		D59E429A.Enabled = ckbSendAnh.Checked;
	}

	private void panel1_Click(object sender, EventArgs e)
	{
	}

	private void D52CE93C_Click(object sender, EventArgs e)
	{
	}

	private void label12_Click(object sender, EventArgs e)
	{
	}

	private void E8B6611C_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void label17_Click(object sender, EventArgs e)
	{
	}

	private void D6891038_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void BD80E4A7_Click(object sender, EventArgs e)
	{
		plCommentText.Height = 276;
	}

	private void FC39A91C_Click(object sender, EventArgs e)
	{
		plCommentText.Height = 358;
		ckbEditComment.Visible = false;
		FF9B56B8.Visible = false;
	}

	private void BF25B09C(object sender, EventArgs e)
	{
		plTag.Enabled = DE2E1AB3.Checked;
	}

	private void A207DC8A(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, FB1F3239.SelectedIndex);
	}

	private void btnHuongDanNhapNoiDung_Click(object sender, EventArgs e)
	{
		if (FB1F3239.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtComment.Focus();
	}

	private void A4132281(object sender, EventArgs e)
	{
		ckbSendAnh.Enabled = !ckbRunAPI.Checked;
		DE2E1AB3.Enabled = !ckbRunAPI.Checked;
		if (ckbRunAPI.Checked)
		{
			ckbSendAnh.Checked = false;
			DE2E1AB3.Checked = false;
		}
	}

	private void E3A0A5A2_Click(object sender, EventArgs e)
	{
		if (AC149AA4.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtContentShare.Focus();
	}

	private void txtContentShare_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtContentShare, lblContentShare, AC149AA4.SelectedIndex);
	}

	private void ckbShareWall_CheckedChanged(object sender, EventArgs e)
	{
		plContentShare.Enabled = ckbShareWall.Checked;
	}

	private void AC149AA4_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtContentShare, lblContentShare, AC149AA4.SelectedIndex);
	}

	private void C8B7B493(object sender, EventArgs e)
	{
		FF9B56B8.Enabled = ckbEditComment.Checked;
	}

	private void FD39FF12(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B73D183A, lblCommentEdit, cbbTuyChonNoiDungEdit.SelectedIndex);
	}

	private void A01437BE(object sender, EventArgs e)
	{
		GClass6.D39C10A0(B73D183A, lblCommentEdit, cbbTuyChonNoiDungEdit.SelectedIndex);
	}

	private void BC1CF691(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDungEdit.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		B73D183A.Focus();
	}

	private void ckbShareMess_CheckedChanged(object sender, EventArgs e)
	{
		B03E341A.Enabled = ckbShareMess.Checked;
	}

	private void txtContentShareMess_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtContentShareMess, DB83BBB1, cbbTuyChonNoiDungShareMess.SelectedIndex);
	}

	private void A69D4D24(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDungShareMess.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtContentShareMess.Focus();
	}

	private void AF264F05(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtContentShareMess, DB83BBB1, cbbTuyChonNoiDungShareMess.SelectedIndex);
	}

	private void ckbDeleteComment_CheckedChanged(object sender, EventArgs e)
	{
		plDeleteComment.Enabled = ckbDeleteComment.Checked;
	}

	private void plCommentText_Paint(object sender, PaintEventArgs e)
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBuffLikeComment));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		B4850B3E = new Bunifu.Framework.UI.BunifuCustomLabel();
		DAADC802 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		B4B15621 = new System.Windows.Forms.Button();
		D52CE93C = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		B8A07F99 = new System.Windows.Forms.Panel();
		F58BEB03 = new System.Windows.Forms.CheckBox();
		F4174794 = new System.Windows.Forms.CheckBox();
		B7172198 = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		C5225609 = new System.Windows.Forms.CheckBox();
		ckbLove = new System.Windows.Forms.CheckBox();
		C70BC7B9 = new System.Windows.Forms.CheckBox();
		A235811B = new System.Windows.Forms.Panel();
		radioButton3 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		D60908B7 = new System.Windows.Forms.Label();
		plCommentText = new System.Windows.Forms.Panel();
		FF9B56B8 = new System.Windows.Forms.Panel();
		cbbTuyChonNoiDungEdit = new System.Windows.Forms.ComboBox();
		button3 = new System.Windows.Forms.Button();
		label4 = new System.Windows.Forms.Label();
		B73D183A = new System.Windows.Forms.RichTextBox();
		lblCommentEdit = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		A0972892 = new System.Windows.Forms.Label();
		nudDelayEditFrom = new System.Windows.Forms.NumericUpDown();
		nudDelayEditTo = new System.Windows.Forms.NumericUpDown();
		ckbEditComment = new System.Windows.Forms.CheckBox();
		FB1F3239 = new System.Windows.Forms.ComboBox();
		btnHuongDanNhapNoiDung = new System.Windows.Forms.Button();
		plTag = new System.Windows.Forms.Panel();
		F015AC3A = new System.Windows.Forms.CheckBox();
		E317703C = new System.Windows.Forms.NumericUpDown();
		CDA04A0B = new System.Windows.Forms.Label();
		F335310D = new System.Windows.Forms.NumericUpDown();
		label14 = new System.Windows.Forms.Label();
		A0335302 = new System.Windows.Forms.Label();
		DE2E1AB3 = new System.Windows.Forms.CheckBox();
		B217DEAD = new System.Windows.Forms.CheckBox();
		FC39A91C = new System.Windows.Forms.Button();
		BD80E4A7 = new System.Windows.Forms.Button();
		txtComment = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		AFA6D22C = new System.Windows.Forms.Panel();
		FC870C00 = new System.Windows.Forms.RadioButton();
		rbCommentNgauNhien = new System.Windows.Forms.RadioButton();
		label13 = new System.Windows.Forms.Label();
		plDeleteComment = new System.Windows.Forms.Panel();
		label25 = new System.Windows.Forms.Label();
		label27 = new System.Windows.Forms.Label();
		nudDelayDeleteFrom = new System.Windows.Forms.NumericUpDown();
		EAB7FE8B = new System.Windows.Forms.NumericUpDown();
		ckbDeleteComment = new System.Windows.Forms.CheckBox();
		BD091B29 = new System.Windows.Forms.CheckBox();
		ckbRunAPI = new System.Windows.Forms.CheckBox();
		ckbSendAnh = new System.Windows.Forms.CheckBox();
		panel2 = new System.Windows.Forms.Panel();
		label2 = new System.Windows.Forms.Label();
		txtIdPost = new System.Windows.Forms.RichTextBox();
		ckbTuDongXoa = new System.Windows.Forms.CheckBox();
		D59E429A = new System.Windows.Forms.Panel();
		txtAnh = new System.Windows.Forms.TextBox();
		label12 = new System.Windows.Forms.Label();
		EC06D72D = new System.Windows.Forms.Label();
		nudSoLuongUidFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongUidTo = new System.Windows.Forms.NumericUpDown();
		F506D7B9 = new System.Windows.Forms.Label();
		ckbComment = new System.Windows.Forms.CheckBox();
		nudTimeTo = new System.Windows.Forms.NumericUpDown();
		AD226B10 = new System.Windows.Forms.NumericUpDown();
		nudTimeFrom = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		B1046D25 = new System.Windows.Forms.TextBox();
		F5A56495 = new System.Windows.Forms.Label();
		BDA2B229 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		EC336738 = new System.Windows.Forms.Button();
		F2A0D33E = new Bunifu.Framework.UI.BunifuCards();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		plContentShare = new System.Windows.Forms.Panel();
		AC149AA4 = new System.Windows.Forms.ComboBox();
		E3A0A5A2 = new System.Windows.Forms.Button();
		label15 = new System.Windows.Forms.Label();
		CE35C682 = new System.Windows.Forms.CheckBox();
		panel6 = new System.Windows.Forms.Panel();
		E8B6611C = new System.Windows.Forms.RadioButton();
		D6891038 = new System.Windows.Forms.RadioButton();
		label17 = new System.Windows.Forms.Label();
		txtContentShare = new System.Windows.Forms.RichTextBox();
		lblContentShare = new System.Windows.Forms.Label();
		B03E341A = new System.Windows.Forms.Panel();
		cbbTuyChonNoiDungShareMess = new System.Windows.Forms.ComboBox();
		button4 = new System.Windows.Forms.Button();
		label23 = new System.Windows.Forms.Label();
		ckbAutoDeleteContentShareMess = new System.Windows.Forms.CheckBox();
		D2A7958E = new System.Windows.Forms.Panel();
		radioButton5 = new System.Windows.Forms.RadioButton();
		radioButton6 = new System.Windows.Forms.RadioButton();
		B78D7793 = new System.Windows.Forms.Label();
		txtContentShareMess = new System.Windows.Forms.RichTextBox();
		DB83BBB1 = new System.Windows.Forms.Label();
		CBABDD01 = new System.Windows.Forms.Label();
		CD8082BD = new System.Windows.Forms.Label();
		FF2768AA = new System.Windows.Forms.NumericUpDown();
		E2082296 = new System.Windows.Forms.NumericUpDown();
		label20 = new System.Windows.Forms.Label();
		label21 = new System.Windows.Forms.Label();
		nudDelayMessTo = new System.Windows.Forms.NumericUpDown();
		nudDelayMessFrom = new System.Windows.Forms.NumericUpDown();
		ckbShareWall = new System.Windows.Forms.CheckBox();
		ckbShareMess = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D52CE93C).BeginInit();
		panel1.SuspendLayout();
		B8A07F99.SuspendLayout();
		A235811B.SuspendLayout();
		plCommentText.SuspendLayout();
		FF9B56B8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayEditFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayEditTo).BeginInit();
		plTag.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E317703C).BeginInit();
		((System.ComponentModel.ISupportInitialize)F335310D).BeginInit();
		AFA6D22C.SuspendLayout();
		plDeleteComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayDeleteFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)EAB7FE8B).BeginInit();
		panel2.SuspendLayout();
		D59E429A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)AD226B10).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		F2A0D33E.SuspendLayout();
		plContentShare.SuspendLayout();
		panel6.SuspendLayout();
		B03E341A.SuspendLayout();
		D2A7958E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FF2768AA).BeginInit();
		((System.ComponentModel.ISupportInitialize)E2082296).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayMessTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayMessFrom).BeginInit();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B4850B3E;
		bunifuDragControl_0.Vertical = true;
		B4850B3E.BackColor = System.Drawing.Color.Transparent;
		B4850B3E.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B4850B3E.Dock = System.Windows.Forms.DockStyle.Fill;
		B4850B3E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B4850B3E.ForeColor = System.Drawing.Color.Black;
		B4850B3E.Location = new System.Drawing.Point(0, 0);
		B4850B3E.Name = "bunifuCustomLabel1";
		B4850B3E.Size = new System.Drawing.Size(1000, 31);
		B4850B3E.TabIndex = 12;
		B4850B3E.Text = "Câ\u0301u hi\u0300nh Tương ta\u0301c ba\u0300i viê\u0301t chi\u0309 đi\u0323nh";
		B4850B3E.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		DAADC802.Fixed = true;
		DAADC802.Horizontal = true;
		DAADC802.TargetControl = pnlHeader;
		DAADC802.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(B4B15621);
		pnlHeader.Controls.Add(D52CE93C);
		pnlHeader.Controls.Add(B4850B3E);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(1000, 31);
		pnlHeader.TabIndex = 9;
		B4B15621.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B4B15621.Cursor = System.Windows.Forms.Cursors.Hand;
		B4B15621.FlatAppearance.BorderSize = 0;
		B4B15621.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B4B15621.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B4B15621.ForeColor = System.Drawing.Color.White;
		B4B15621.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		B4B15621.Location = new System.Drawing.Point(969, 1);
		B4B15621.Name = "button1";
		B4B15621.Size = new System.Drawing.Size(30, 30);
		B4B15621.TabIndex = 77;
		B4B15621.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		B4B15621.UseVisualStyleBackColor = true;
		B4B15621.Click += new System.EventHandler(B4B15621_Click);
		D52CE93C.Cursor = System.Windows.Forms.Cursors.Default;
		D52CE93C.Image = B912121A.D7043492;
		D52CE93C.Location = new System.Drawing.Point(3, 2);
		D52CE93C.Name = "pictureBox1";
		D52CE93C.Size = new System.Drawing.Size(34, 27);
		D52CE93C.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D52CE93C.TabIndex = 76;
		D52CE93C.TabStop = false;
		D52CE93C.Click += new System.EventHandler(D52CE93C_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B8A07F99);
		panel1.Controls.Add(plCommentText);
		panel1.Controls.Add(BD091B29);
		panel1.Controls.Add(ckbRunAPI);
		panel1.Controls.Add(ckbSendAnh);
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(D59E429A);
		panel1.Controls.Add(EC06D72D);
		panel1.Controls.Add(nudSoLuongUidFrom);
		panel1.Controls.Add(nudSoLuongUidTo);
		panel1.Controls.Add(F506D7B9);
		panel1.Controls.Add(ckbComment);
		panel1.Controls.Add(nudTimeTo);
		panel1.Controls.Add(AD226B10);
		panel1.Controls.Add(nudTimeFrom);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(B1046D25);
		panel1.Controls.Add(F5A56495);
		panel1.Controls.Add(BDA2B229);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(EC336738);
		panel1.Controls.Add(F2A0D33E);
		panel1.Controls.Add(ckbUuTienMbasic);
		panel1.Controls.Add(plContentShare);
		panel1.Controls.Add(B03E341A);
		panel1.Controls.Add(ckbShareWall);
		panel1.Controls.Add(ckbShareMess);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(1003, 490);
		panel1.TabIndex = 0;
		panel1.Click += new System.EventHandler(panel1_Click);
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(CD97543D);
		B8A07F99.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B8A07F99.Controls.Add(F58BEB03);
		B8A07F99.Controls.Add(F4174794);
		B8A07F99.Controls.Add(B7172198);
		B8A07F99.Controls.Add(ckbHaha);
		B8A07F99.Controls.Add(C5225609);
		B8A07F99.Controls.Add(ckbLove);
		B8A07F99.Controls.Add(C70BC7B9);
		B8A07F99.Controls.Add(A235811B);
		B8A07F99.Controls.Add(D60908B7);
		B8A07F99.Location = new System.Drawing.Point(317, 99);
		B8A07F99.Name = "plInteract";
		B8A07F99.Size = new System.Drawing.Size(312, 33);
		B8A07F99.TabIndex = 182;
		F58BEB03.Cursor = System.Windows.Forms.Cursors.Hand;
		F58BEB03.Image = B912121A.DBAE2110;
		F58BEB03.Location = new System.Drawing.Point(266, 1);
		F58BEB03.Name = "ckbAngry";
		F58BEB03.Size = new System.Drawing.Size(40, 30);
		F58BEB03.TabIndex = 179;
		F58BEB03.Tag = "Angry";
		F58BEB03.UseVisualStyleBackColor = true;
		F4174794.Cursor = System.Windows.Forms.Cursors.Hand;
		F4174794.Image = B912121A.Bitmap_174;
		F4174794.Location = new System.Drawing.Point(222, 1);
		F4174794.Name = "ckbSad";
		F4174794.Size = new System.Drawing.Size(40, 30);
		F4174794.TabIndex = 178;
		F4174794.Tag = "Sad";
		F4174794.UseVisualStyleBackColor = true;
		B7172198.Cursor = System.Windows.Forms.Cursors.Hand;
		B7172198.Image = B912121A.A10FE43A;
		B7172198.Location = new System.Drawing.Point(178, 1);
		B7172198.Name = "ckbWow";
		B7172198.Size = new System.Drawing.Size(40, 30);
		B7172198.TabIndex = 177;
		B7172198.Tag = "Wow";
		B7172198.UseVisualStyleBackColor = true;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Image = B912121A.Bitmap_37;
		ckbHaha.Location = new System.Drawing.Point(134, 1);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(40, 30);
		ckbHaha.TabIndex = 176;
		ckbHaha.Tag = "Haha";
		ckbHaha.UseVisualStyleBackColor = true;
		C5225609.Cursor = System.Windows.Forms.Cursors.Hand;
		C5225609.Image = B912121A.Bitmap_12;
		C5225609.Location = new System.Drawing.Point(90, 1);
		C5225609.Name = "ckbCare";
		C5225609.Size = new System.Drawing.Size(40, 30);
		C5225609.TabIndex = 175;
		C5225609.Tag = "Care";
		C5225609.UseVisualStyleBackColor = true;
		ckbLove.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLove.Image = B912121A.F739D11D;
		ckbLove.Location = new System.Drawing.Point(46, 1);
		ckbLove.Name = "ckbLove";
		ckbLove.Size = new System.Drawing.Size(40, 30);
		ckbLove.TabIndex = 174;
		ckbLove.Tag = "Love";
		ckbLove.UseVisualStyleBackColor = true;
		C70BC7B9.Cursor = System.Windows.Forms.Cursors.Hand;
		C70BC7B9.Image = B912121A.Bitmap_158;
		C70BC7B9.Location = new System.Drawing.Point(2, 1);
		C70BC7B9.Name = "ckbLike";
		C70BC7B9.Size = new System.Drawing.Size(40, 30);
		C70BC7B9.TabIndex = 173;
		C70BC7B9.Tag = "Like";
		C70BC7B9.UseVisualStyleBackColor = true;
		A235811B.Controls.Add(radioButton3);
		A235811B.Controls.Add(radioButton4);
		A235811B.Location = new System.Drawing.Point(67, 300);
		A235811B.Name = "panel7";
		A235811B.Size = new System.Drawing.Size(200, 43);
		A235811B.TabIndex = 43;
		radioButton3.AutoSize = true;
		radioButton3.Checked = true;
		radioButton3.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton3.Location = new System.Drawing.Point(3, 2);
		radioButton3.Name = "radioButton3";
		radioButton3.Size = new System.Drawing.Size(201, 20);
		radioButton3.TabIndex = 3;
		radioButton3.TabStop = true;
		radioButton3.Text = "Comment theo thứ tự nội dung";
		radioButton3.UseVisualStyleBackColor = true;
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Location = new System.Drawing.Point(3, 23);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(200, 20);
		radioButton4.TabIndex = 3;
		radioButton4.Text = "Comment ngẫu nhiên nội dung";
		radioButton4.UseVisualStyleBackColor = true;
		D60908B7.AutoSize = true;
		D60908B7.Location = new System.Drawing.Point(4, 302);
		D60908B7.Name = "label26";
		D60908B7.Size = new System.Drawing.Size(64, 16);
		D60908B7.TabIndex = 2;
		D60908B7.Text = "Tùy chọn:";
		plCommentText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentText.Controls.Add(FF9B56B8);
		plCommentText.Controls.Add(ckbEditComment);
		plCommentText.Controls.Add(FB1F3239);
		plCommentText.Controls.Add(btnHuongDanNhapNoiDung);
		plCommentText.Controls.Add(plTag);
		plCommentText.Controls.Add(A0335302);
		plCommentText.Controls.Add(DE2E1AB3);
		plCommentText.Controls.Add(B217DEAD);
		plCommentText.Controls.Add(FC39A91C);
		plCommentText.Controls.Add(BD80E4A7);
		plCommentText.Controls.Add(txtComment);
		plCommentText.Controls.Add(lblComment);
		plCommentText.Controls.Add(AFA6D22C);
		plCommentText.Controls.Add(label13);
		plCommentText.Controls.Add(plDeleteComment);
		plCommentText.Controls.Add(ckbDeleteComment);
		plCommentText.Location = new System.Drawing.Point(661, 99);
		plCommentText.Name = "plCommentText";
		plCommentText.Size = new System.Drawing.Size(311, 276);
		plCommentText.TabIndex = 164;
		plCommentText.Paint += new System.Windows.Forms.PaintEventHandler(plCommentText_Paint);
		FF9B56B8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		FF9B56B8.Controls.Add(cbbTuyChonNoiDungEdit);
		FF9B56B8.Controls.Add(button3);
		FF9B56B8.Controls.Add(label4);
		FF9B56B8.Controls.Add(B73D183A);
		FF9B56B8.Controls.Add(lblCommentEdit);
		FF9B56B8.Controls.Add(label6);
		FF9B56B8.Controls.Add(A0972892);
		FF9B56B8.Controls.Add(nudDelayEditFrom);
		FF9B56B8.Controls.Add(nudDelayEditTo);
		FF9B56B8.Location = new System.Drawing.Point(6, 298);
		FF9B56B8.Name = "plEditComment";
		FF9B56B8.Size = new System.Drawing.Size(298, 218);
		FF9B56B8.TabIndex = 198;
		cbbTuyChonNoiDungEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDungEdit.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDungEdit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDungEdit.FormattingEnabled = true;
		cbbTuyChonNoiDungEdit.Location = new System.Drawing.Point(69, 186);
		cbbTuyChonNoiDungEdit.Name = "cbbTuyChonNoiDungEdit";
		cbbTuyChonNoiDungEdit.Size = new System.Drawing.Size(189, 24);
		cbbTuyChonNoiDungEdit.TabIndex = 195;
		cbbTuyChonNoiDungEdit.SelectedIndexChanged += new System.EventHandler(A01437BE);
		button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		button3.Cursor = System.Windows.Forms.Cursors.Hand;
		button3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button3.Location = new System.Drawing.Point(264, 185);
		button3.Name = "button3";
		button3.Size = new System.Drawing.Size(26, 26);
		button3.TabIndex = 194;
		button3.Text = "?";
		button3.UseVisualStyleBackColor = true;
		button3.Click += new System.EventHandler(BC1CF691);
		label4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 189);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(64, 16);
		label4.TabIndex = 193;
		label4.Text = "Tùy chọn:";
		B73D183A.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B73D183A.Location = new System.Drawing.Point(7, 53);
		B73D183A.Name = "txtCommentEdit";
		B73D183A.Size = new System.Drawing.Size(283, 128);
		B73D183A.TabIndex = 1;
		B73D183A.Text = "";
		B73D183A.WordWrap = false;
		B73D183A.TextChanged += new System.EventHandler(FD39FF12);
		lblCommentEdit.AutoSize = true;
		lblCommentEdit.Location = new System.Drawing.Point(4, 32);
		lblCommentEdit.Name = "lblCommentEdit";
		lblCommentEdit.Size = new System.Drawing.Size(139, 16);
		lblCommentEdit.TabIndex = 0;
		lblCommentEdit.Text = "Nội dung bình luận (0):";
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(4, 6);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(92, 16);
		label6.TabIndex = 34;
		label6.Text = "Delay time (s):";
		A0972892.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A0972892.Location = new System.Drawing.Point(170, 6);
		A0972892.Name = "label10";
		A0972892.Size = new System.Drawing.Size(29, 16);
		A0972892.TabIndex = 38;
		A0972892.Text = ">";
		A0972892.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudDelayEditFrom.Location = new System.Drawing.Point(102, 4);
		nudDelayEditFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayEditFrom.Name = "nudDelayEditFrom";
		nudDelayEditFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayEditFrom.TabIndex = 5;
		nudDelayEditTo.Location = new System.Drawing.Point(209, 4);
		nudDelayEditTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayEditTo.Name = "nudDelayEditTo";
		nudDelayEditTo.Size = new System.Drawing.Size(56, 23);
		nudDelayEditTo.TabIndex = 6;
		ckbEditComment.AutoSize = true;
		ckbEditComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbEditComment.Location = new System.Drawing.Point(6, 276);
		ckbEditComment.Name = "ckbEditComment";
		ckbEditComment.Size = new System.Drawing.Size(159, 20);
		ckbEditComment.TabIndex = 197;
		ckbEditComment.Text = "Sửa nội dung comment";
		ckbEditComment.UseVisualStyleBackColor = true;
		ckbEditComment.CheckedChanged += new System.EventHandler(C8B7B493);
		FB1F3239.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FB1F3239.Cursor = System.Windows.Forms.Cursors.Hand;
		FB1F3239.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		FB1F3239.FormattingEnabled = true;
		FB1F3239.Location = new System.Drawing.Point(69, 223);
		FB1F3239.Name = "cbbTuyChonNoiDung";
		FB1F3239.Size = new System.Drawing.Size(202, 24);
		FB1F3239.TabIndex = 180;
		FB1F3239.SelectedIndexChanged += new System.EventHandler(A207DC8A);
		btnHuongDanNhapNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnHuongDanNhapNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuongDanNhapNoiDung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuongDanNhapNoiDung.Location = new System.Drawing.Point(277, 222);
		btnHuongDanNhapNoiDung.Name = "btnHuongDanNhapNoiDung";
		btnHuongDanNhapNoiDung.Size = new System.Drawing.Size(26, 26);
		btnHuongDanNhapNoiDung.TabIndex = 179;
		btnHuongDanNhapNoiDung.Text = "?";
		btnHuongDanNhapNoiDung.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Click += new System.EventHandler(btnHuongDanNhapNoiDung_Click);
		plTag.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		plTag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTag.Controls.Add(F015AC3A);
		plTag.Controls.Add(E317703C);
		plTag.Controls.Add(CDA04A0B);
		plTag.Controls.Add(F335310D);
		plTag.Controls.Add(label14);
		plTag.Location = new System.Drawing.Point(25, 298);
		plTag.Name = "plTag";
		plTag.Size = new System.Drawing.Size(275, 54);
		plTag.TabIndex = 167;
		F015AC3A.AutoSize = true;
		F015AC3A.Cursor = System.Windows.Forms.Cursors.Hand;
		F015AC3A.Location = new System.Drawing.Point(6, 31);
		F015AC3A.Name = "ckbChiTagTenViet";
		F015AC3A.Size = new System.Drawing.Size(112, 20);
		F015AC3A.TabIndex = 168;
		F015AC3A.Text = "Chỉ tag tên việt";
		F015AC3A.UseVisualStyleBackColor = true;
		E317703C.Location = new System.Drawing.Point(156, 4);
		E317703C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E317703C.Name = "nudSoLuongTagTo";
		E317703C.Size = new System.Drawing.Size(51, 23);
		E317703C.TabIndex = 174;
		CDA04A0B.AutoSize = true;
		CDA04A0B.Location = new System.Drawing.Point(3, 6);
		CDA04A0B.Name = "label16";
		CDA04A0B.Size = new System.Drawing.Size(63, 16);
		CDA04A0B.TabIndex = 175;
		CDA04A0B.Text = "Số lượng:";
		F335310D.Location = new System.Drawing.Point(70, 4);
		F335310D.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F335310D.Name = "nudSoLuongTagFrom";
		F335310D.Size = new System.Drawing.Size(51, 23);
		F335310D.TabIndex = 173;
		label14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label14.Location = new System.Drawing.Point(125, 6);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(29, 16);
		label14.TabIndex = 177;
		label14.Text = ">";
		label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A0335302.AutoSize = true;
		A0335302.Location = new System.Drawing.Point(3, 226);
		A0335302.Name = "label8";
		A0335302.Size = new System.Drawing.Size(64, 16);
		A0335302.TabIndex = 178;
		A0335302.Text = "Tùy chọn:";
		DE2E1AB3.AutoSize = true;
		DE2E1AB3.Cursor = System.Windows.Forms.Cursors.Hand;
		DE2E1AB3.Location = new System.Drawing.Point(6, 276);
		DE2E1AB3.Name = "ckbTag";
		DE2E1AB3.Size = new System.Drawing.Size(91, 20);
		DE2E1AB3.TabIndex = 166;
		DE2E1AB3.Text = "Tag bạn bè";
		DE2E1AB3.UseVisualStyleBackColor = true;
		DE2E1AB3.CheckedChanged += new System.EventHandler(BF25B09C);
		B217DEAD.AutoSize = true;
		B217DEAD.Cursor = System.Windows.Forms.Cursors.Hand;
		B217DEAD.Location = new System.Drawing.Point(6, 250);
		B217DEAD.Name = "ckbAutoDeleteComment";
		B217DEAD.Size = new System.Drawing.Size(169, 20);
		B217DEAD.TabIndex = 176;
		B217DEAD.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		B217DEAD.UseVisualStyleBackColor = true;
		FC39A91C.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		FC39A91C.BackgroundImage = B912121A.E62D088D;
		FC39A91C.Cursor = System.Windows.Forms.Cursors.Hand;
		FC39A91C.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		FC39A91C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FC39A91C.Location = new System.Drawing.Point(254, -1);
		FC39A91C.Name = "btnDown";
		FC39A91C.Size = new System.Drawing.Size(25, 25);
		FC39A91C.TabIndex = 40;
		FC39A91C.Click += new System.EventHandler(FC39A91C_Click);
		BD80E4A7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		BD80E4A7.BackgroundImage = B912121A.Bitmap_71;
		BD80E4A7.Cursor = System.Windows.Forms.Cursors.Hand;
		BD80E4A7.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		BD80E4A7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BD80E4A7.Location = new System.Drawing.Point(285, -1);
		BD80E4A7.Name = "btnUp";
		BD80E4A7.Size = new System.Drawing.Size(25, 25);
		BD80E4A7.TabIndex = 41;
		BD80E4A7.Click += new System.EventHandler(BD80E4A7_Click);
		txtComment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtComment.Location = new System.Drawing.Point(6, 25);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(297, 191);
		txtComment.TabIndex = 1;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(txtComment_TextChanged);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(2, 5);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 0;
		lblComment.Text = "Nội dung bình luận (0):";
		AFA6D22C.Controls.Add(FC870C00);
		AFA6D22C.Controls.Add(rbCommentNgauNhien);
		AFA6D22C.Location = new System.Drawing.Point(75, 108);
		AFA6D22C.Name = "panel3";
		AFA6D22C.Size = new System.Drawing.Size(200, 43);
		AFA6D22C.TabIndex = 43;
		FC870C00.AutoSize = true;
		FC870C00.Checked = true;
		FC870C00.Cursor = System.Windows.Forms.Cursors.Hand;
		FC870C00.Location = new System.Drawing.Point(3, 2);
		FC870C00.Name = "rbCommentTheoThuTu";
		FC870C00.Size = new System.Drawing.Size(201, 20);
		FC870C00.TabIndex = 3;
		FC870C00.TabStop = true;
		FC870C00.Text = "Comment theo thứ tự nội dung";
		FC870C00.UseVisualStyleBackColor = true;
		FC870C00.CheckedChanged += new System.EventHandler(E8B6611C_CheckedChanged);
		rbCommentNgauNhien.AutoSize = true;
		rbCommentNgauNhien.Cursor = System.Windows.Forms.Cursors.Hand;
		rbCommentNgauNhien.Location = new System.Drawing.Point(3, 23);
		rbCommentNgauNhien.Name = "rbCommentNgauNhien";
		rbCommentNgauNhien.Size = new System.Drawing.Size(200, 20);
		rbCommentNgauNhien.TabIndex = 3;
		rbCommentNgauNhien.Text = "Comment ngẫu nhiên nội dung";
		rbCommentNgauNhien.UseVisualStyleBackColor = true;
		rbCommentNgauNhien.CheckedChanged += new System.EventHandler(D6891038_CheckedChanged);
		label13.AutoSize = true;
		label13.Location = new System.Drawing.Point(12, 110);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(64, 16);
		label13.TabIndex = 2;
		label13.Text = "Tùy chọn:";
		label13.Click += new System.EventHandler(label17_Click);
		plDeleteComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDeleteComment.Controls.Add(label25);
		plDeleteComment.Controls.Add(label27);
		plDeleteComment.Controls.Add(nudDelayDeleteFrom);
		plDeleteComment.Controls.Add(EAB7FE8B);
		plDeleteComment.Location = new System.Drawing.Point(10, 49);
		plDeleteComment.Name = "plDeleteComment";
		plDeleteComment.Size = new System.Drawing.Size(287, 32);
		plDeleteComment.TabIndex = 200;
		label25.AutoSize = true;
		label25.Location = new System.Drawing.Point(4, 6);
		label25.Name = "label25";
		label25.Size = new System.Drawing.Size(92, 16);
		label25.TabIndex = 34;
		label25.Text = "Delay time (s):";
		label27.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label27.Location = new System.Drawing.Point(170, 6);
		label27.Name = "label27";
		label27.Size = new System.Drawing.Size(29, 16);
		label27.TabIndex = 38;
		label27.Text = ">";
		label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudDelayDeleteFrom.Location = new System.Drawing.Point(102, 4);
		nudDelayDeleteFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayDeleteFrom.Name = "nudDelayDeleteFrom";
		nudDelayDeleteFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayDeleteFrom.TabIndex = 5;
		EAB7FE8B.Location = new System.Drawing.Point(209, 4);
		EAB7FE8B.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		EAB7FE8B.Name = "nudDelayDeleteTo";
		EAB7FE8B.Size = new System.Drawing.Size(56, 23);
		EAB7FE8B.TabIndex = 6;
		ckbDeleteComment.AutoSize = true;
		ckbDeleteComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDeleteComment.Location = new System.Drawing.Point(10, 27);
		ckbDeleteComment.Name = "ckbDeleteComment";
		ckbDeleteComment.Size = new System.Drawing.Size(105, 20);
		ckbDeleteComment.TabIndex = 199;
		ckbDeleteComment.Text = "Xo\u0301a comment";
		ckbDeleteComment.UseVisualStyleBackColor = true;
		ckbDeleteComment.CheckedChanged += new System.EventHandler(ckbDeleteComment_CheckedChanged);
		BD091B29.AutoSize = true;
		BD091B29.Cursor = System.Windows.Forms.Cursors.Hand;
		BD091B29.Location = new System.Drawing.Point(317, 77);
		BD091B29.Name = "ckbInteract";
		BD091B29.Size = new System.Drawing.Size(99, 20);
		BD091B29.TabIndex = 181;
		BD091B29.Text = "Thả cảm xúc";
		BD091B29.UseVisualStyleBackColor = true;
		BD091B29.CheckedChanged += new System.EventHandler(BD091B29_CheckedChanged);
		ckbRunAPI.AutoSize = true;
		ckbRunAPI.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbRunAPI.Location = new System.Drawing.Point(565, 136);
		ckbRunAPI.Name = "ckbRunAPI";
		ckbRunAPI.Size = new System.Drawing.Size(99, 20);
		ckbRunAPI.TabIndex = 176;
		ckbRunAPI.Text = "Run API (ẩn)";
		ckbRunAPI.UseVisualStyleBackColor = true;
		ckbRunAPI.CheckedChanged += new System.EventHandler(A4132281);
		ckbSendAnh.AutoSize = true;
		ckbSendAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSendAnh.Location = new System.Drawing.Point(661, 381);
		ckbSendAnh.Name = "ckbSendAnh";
		ckbSendAnh.Size = new System.Drawing.Size(103, 20);
		ckbSendAnh.TabIndex = 165;
		ckbSendAnh.Text = "Bi\u0300nh luâ\u0323n a\u0309nh";
		ckbSendAnh.UseVisualStyleBackColor = true;
		ckbSendAnh.CheckedChanged += new System.EventHandler(ckbSendAnh_CheckedChanged);
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(label2);
		panel2.Controls.Add(txtIdPost);
		panel2.Controls.Add(ckbTuDongXoa);
		panel2.Location = new System.Drawing.Point(30, 135);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(252, 299);
		panel2.TabIndex = 181;
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(3, 4);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(176, 16);
		label2.TabIndex = 40;
		label2.Text = "Nhâ\u0323p Id hoă\u0323c link ba\u0300i viê\u0301t (0):";
		txtIdPost.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtIdPost.Location = new System.Drawing.Point(6, 24);
		txtIdPost.Name = "txtIdPost";
		txtIdPost.Size = new System.Drawing.Size(238, 246);
		txtIdPost.TabIndex = 1;
		txtIdPost.Text = "";
		txtIdPost.WordWrap = false;
		txtIdPost.TextChanged += new System.EventHandler(B526AA01);
		ckbTuDongXoa.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbTuDongXoa.AutoSize = true;
		ckbTuDongXoa.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoa.Location = new System.Drawing.Point(6, 273);
		ckbTuDongXoa.Name = "ckbTuDongXoa";
		ckbTuDongXoa.Size = new System.Drawing.Size(192, 20);
		ckbTuDongXoa.TabIndex = 176;
		ckbTuDongXoa.Text = "Xóa link ba\u0300i viê\u0301t đã tương tác";
		ckbTuDongXoa.UseVisualStyleBackColor = true;
		D59E429A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D59E429A.Controls.Add(txtAnh);
		D59E429A.Controls.Add(label12);
		D59E429A.Enabled = false;
		D59E429A.Location = new System.Drawing.Point(661, 403);
		D59E429A.Name = "plAnh";
		D59E429A.Size = new System.Drawing.Size(311, 31);
		D59E429A.TabIndex = 166;
		txtAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtAnh.Location = new System.Drawing.Point(86, 3);
		txtAnh.Name = "txtAnh";
		txtAnh.Size = new System.Drawing.Size(220, 23);
		txtAnh.TabIndex = 155;
		label12.AutoSize = true;
		label12.Location = new System.Drawing.Point(3, 6);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(73, 16);
		label12.TabIndex = 39;
		label12.Text = "Folder ảnh:";
		label12.Click += new System.EventHandler(label12_Click);
		EC06D72D.AutoSize = true;
		EC06D72D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		EC06D72D.Location = new System.Drawing.Point(27, 79);
		EC06D72D.Name = "label49";
		EC06D72D.Size = new System.Drawing.Size(84, 16);
		EC06D72D.TabIndex = 169;
		EC06D72D.Text = "Sô\u0301 lươ\u0323ng ba\u0300i:";
		nudSoLuongUidFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidFrom.Location = new System.Drawing.Point(129, 77);
		nudSoLuongUidFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidFrom.Name = "nudSoLuongUidFrom";
		nudSoLuongUidFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidFrom.TabIndex = 167;
		nudSoLuongUidFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		nudSoLuongUidTo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidTo.Location = new System.Drawing.Point(226, 77);
		nudSoLuongUidTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidTo.Name = "nudSoLuongUidTo";
		nudSoLuongUidTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidTo.TabIndex = 168;
		nudSoLuongUidTo.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		F506D7B9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		F506D7B9.Location = new System.Drawing.Point(191, 79);
		F506D7B9.Name = "label66";
		F506D7B9.Size = new System.Drawing.Size(29, 16);
		F506D7B9.TabIndex = 171;
		F506D7B9.Text = ">";
		F506D7B9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(661, 77);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(127, 20);
		ckbComment.TabIndex = 163;
		ckbComment.Text = "Bi\u0300nh luâ\u0323n văn bản";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(ckbComment_CheckedChanged);
		nudTimeTo.Location = new System.Drawing.Point(498, 50);
		nudTimeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeTo.Name = "nudTimeTo";
		nudTimeTo.Size = new System.Drawing.Size(51, 23);
		nudTimeTo.TabIndex = 4;
		AD226B10.Location = new System.Drawing.Point(226, 106);
		AD226B10.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AD226B10.Name = "nudDelayTo";
		AD226B10.Size = new System.Drawing.Size(56, 23);
		AD226B10.TabIndex = 4;
		nudTimeFrom.Location = new System.Drawing.Point(420, 50);
		nudTimeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeFrom.Name = "nudTimeFrom";
		nudTimeFrom.Size = new System.Drawing.Size(51, 23);
		nudTimeFrom.TabIndex = 3;
		nudDelayFrom.Location = new System.Drawing.Point(129, 106);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		B1046D25.Location = new System.Drawing.Point(129, 49);
		B1046D25.Name = "txtTenHanhDong";
		B1046D25.Size = new System.Drawing.Size(153, 23);
		B1046D25.TabIndex = 0;
		F5A56495.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F5A56495.Location = new System.Drawing.Point(471, 52);
		F5A56495.Name = "label9";
		F5A56495.Size = new System.Drawing.Size(29, 16);
		F5A56495.TabIndex = 38;
		F5A56495.Text = ">";
		F5A56495.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BDA2B229.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BDA2B229.Location = new System.Drawing.Point(191, 108);
		BDA2B229.Name = "label7";
		BDA2B229.Size = new System.Drawing.Size(29, 16);
		BDA2B229.TabIndex = 38;
		BDA2B229.Text = ">";
		BDA2B229.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(314, 52);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(103, 16);
		label3.TabIndex = 34;
		label3.Text = "Xem bài viết (s):";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 108);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 34;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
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
		btnCancel.Location = new System.Drawing.Point(508, 448);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		EC336738.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EC336738.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		EC336738.Cursor = System.Windows.Forms.Cursors.Hand;
		EC336738.FlatAppearance.BorderSize = 0;
		EC336738.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EC336738.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EC336738.ForeColor = System.Drawing.Color.White;
		EC336738.Location = new System.Drawing.Point(401, 448);
		EC336738.Name = "btnAdd";
		EC336738.Size = new System.Drawing.Size(92, 29);
		EC336738.TabIndex = 9;
		EC336738.Text = "Thêm";
		EC336738.UseVisualStyleBackColor = false;
		EC336738.Click += new System.EventHandler(F5AAD196);
		F2A0D33E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F2A0D33E.BackColor = System.Drawing.Color.White;
		F2A0D33E.BorderRadius = 0;
		F2A0D33E.BottomSahddow = true;
		F2A0D33E.color = System.Drawing.Color.DarkViolet;
		F2A0D33E.Controls.Add(pnlHeader);
		F2A0D33E.LeftSahddow = false;
		F2A0D33E.Location = new System.Drawing.Point(1, 0);
		F2A0D33E.Name = "bunifuCards1";
		F2A0D33E.RightSahddow = true;
		F2A0D33E.ShadowDepth = 20;
		F2A0D33E.Size = new System.Drawing.Size(1000, 37);
		F2A0D33E.TabIndex = 28;
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(30, 414);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 176;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		plContentShare.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plContentShare.Controls.Add(AC149AA4);
		plContentShare.Controls.Add(E3A0A5A2);
		plContentShare.Controls.Add(label15);
		plContentShare.Controls.Add(CE35C682);
		plContentShare.Controls.Add(panel6);
		plContentShare.Controls.Add(label17);
		plContentShare.Controls.Add(txtContentShare);
		plContentShare.Controls.Add(lblContentShare);
		plContentShare.Location = new System.Drawing.Point(317, 159);
		plContentShare.Name = "plContentShare";
		plContentShare.Size = new System.Drawing.Size(312, 275);
		plContentShare.TabIndex = 164;
		AC149AA4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AC149AA4.Cursor = System.Windows.Forms.Cursors.Hand;
		AC149AA4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		AC149AA4.FormattingEnabled = true;
		AC149AA4.Location = new System.Drawing.Point(69, 225);
		AC149AA4.Name = "cbbTuyChonNoiDungShare";
		AC149AA4.Size = new System.Drawing.Size(203, 24);
		AC149AA4.TabIndex = 180;
		AC149AA4.SelectedIndexChanged += new System.EventHandler(AC149AA4_SelectedIndexChanged);
		E3A0A5A2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E3A0A5A2.Cursor = System.Windows.Forms.Cursors.Hand;
		E3A0A5A2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E3A0A5A2.Location = new System.Drawing.Point(278, 224);
		E3A0A5A2.Name = "button2";
		E3A0A5A2.Size = new System.Drawing.Size(26, 26);
		E3A0A5A2.TabIndex = 179;
		E3A0A5A2.Text = "?";
		E3A0A5A2.UseVisualStyleBackColor = true;
		E3A0A5A2.Click += new System.EventHandler(E3A0A5A2_Click);
		label15.AutoSize = true;
		label15.Location = new System.Drawing.Point(3, 228);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(64, 16);
		label15.TabIndex = 178;
		label15.Text = "Tùy chọn:";
		CE35C682.AutoSize = true;
		CE35C682.Cursor = System.Windows.Forms.Cursors.Hand;
		CE35C682.Location = new System.Drawing.Point(6, 252);
		CE35C682.Name = "ckbAutoDeleteContentShare";
		CE35C682.Size = new System.Drawing.Size(169, 20);
		CE35C682.TabIndex = 176;
		CE35C682.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		CE35C682.UseVisualStyleBackColor = true;
		panel6.Controls.Add(E8B6611C);
		panel6.Controls.Add(D6891038);
		panel6.Location = new System.Drawing.Point(67, 383);
		panel6.Name = "panel6";
		panel6.Size = new System.Drawing.Size(200, 43);
		panel6.TabIndex = 43;
		E8B6611C.AutoSize = true;
		E8B6611C.Checked = true;
		E8B6611C.Cursor = System.Windows.Forms.Cursors.Hand;
		E8B6611C.Location = new System.Drawing.Point(3, 2);
		E8B6611C.Name = "radioButton1";
		E8B6611C.Size = new System.Drawing.Size(201, 20);
		E8B6611C.TabIndex = 3;
		E8B6611C.TabStop = true;
		E8B6611C.Text = "Comment theo thứ tự nội dung";
		E8B6611C.UseVisualStyleBackColor = true;
		E8B6611C.CheckedChanged += new System.EventHandler(E8B6611C_CheckedChanged);
		D6891038.AutoSize = true;
		D6891038.Cursor = System.Windows.Forms.Cursors.Hand;
		D6891038.Location = new System.Drawing.Point(3, 23);
		D6891038.Name = "radioButton2";
		D6891038.Size = new System.Drawing.Size(200, 20);
		D6891038.TabIndex = 3;
		D6891038.Text = "Comment ngẫu nhiên nội dung";
		D6891038.UseVisualStyleBackColor = true;
		D6891038.CheckedChanged += new System.EventHandler(D6891038_CheckedChanged);
		label17.AutoSize = true;
		label17.Location = new System.Drawing.Point(4, 385);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(64, 16);
		label17.TabIndex = 2;
		label17.Text = "Tùy chọn:";
		label17.Click += new System.EventHandler(label17_Click);
		txtContentShare.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtContentShare.Location = new System.Drawing.Point(6, 25);
		txtContentShare.Name = "txtContentShare";
		txtContentShare.Size = new System.Drawing.Size(298, 194);
		txtContentShare.TabIndex = 1;
		txtContentShare.Text = "";
		txtContentShare.WordWrap = false;
		txtContentShare.TextChanged += new System.EventHandler(txtContentShare_TextChanged);
		lblContentShare.AutoSize = true;
		lblContentShare.Location = new System.Drawing.Point(2, 5);
		lblContentShare.Name = "lblContentShare";
		lblContentShare.Size = new System.Drawing.Size(119, 16);
		lblContentShare.TabIndex = 0;
		lblContentShare.Text = "Nội dung share (0):";
		B03E341A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B03E341A.Controls.Add(cbbTuyChonNoiDungShareMess);
		B03E341A.Controls.Add(button4);
		B03E341A.Controls.Add(label23);
		B03E341A.Controls.Add(ckbAutoDeleteContentShareMess);
		B03E341A.Controls.Add(D2A7958E);
		B03E341A.Controls.Add(B78D7793);
		B03E341A.Controls.Add(txtContentShareMess);
		B03E341A.Controls.Add(DB83BBB1);
		B03E341A.Controls.Add(CBABDD01);
		B03E341A.Controls.Add(CD8082BD);
		B03E341A.Controls.Add(FF2768AA);
		B03E341A.Controls.Add(E2082296);
		B03E341A.Controls.Add(label20);
		B03E341A.Controls.Add(label21);
		B03E341A.Controls.Add(nudDelayMessTo);
		B03E341A.Controls.Add(nudDelayMessFrom);
		B03E341A.Location = new System.Drawing.Point(317, 159);
		B03E341A.Name = "plShareMess";
		B03E341A.Size = new System.Drawing.Size(312, 275);
		B03E341A.TabIndex = 182;
		cbbTuyChonNoiDungShareMess.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDungShareMess.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDungShareMess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDungShareMess.FormattingEnabled = true;
		cbbTuyChonNoiDungShareMess.Location = new System.Drawing.Point(72, 221);
		cbbTuyChonNoiDungShareMess.Name = "cbbTuyChonNoiDungShareMess";
		cbbTuyChonNoiDungShareMess.Size = new System.Drawing.Size(202, 24);
		cbbTuyChonNoiDungShareMess.TabIndex = 184;
		cbbTuyChonNoiDungShareMess.SelectedIndexChanged += new System.EventHandler(AF264F05);
		button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button4.Location = new System.Drawing.Point(280, 220);
		button4.Name = "button4";
		button4.Size = new System.Drawing.Size(26, 26);
		button4.TabIndex = 183;
		button4.Text = "?";
		button4.UseVisualStyleBackColor = true;
		button4.Click += new System.EventHandler(A69D4D24);
		label23.AutoSize = true;
		label23.Location = new System.Drawing.Point(6, 224);
		label23.Name = "label23";
		label23.Size = new System.Drawing.Size(64, 16);
		label23.TabIndex = 182;
		label23.Text = "Tùy chọn:";
		ckbAutoDeleteContentShareMess.AutoSize = true;
		ckbAutoDeleteContentShareMess.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoDeleteContentShareMess.Location = new System.Drawing.Point(9, 249);
		ckbAutoDeleteContentShareMess.Name = "ckbAutoDeleteContentShareMess";
		ckbAutoDeleteContentShareMess.Size = new System.Drawing.Size(169, 20);
		ckbAutoDeleteContentShareMess.TabIndex = 181;
		ckbAutoDeleteContentShareMess.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		ckbAutoDeleteContentShareMess.UseVisualStyleBackColor = true;
		D2A7958E.Controls.Add(radioButton5);
		D2A7958E.Controls.Add(radioButton6);
		D2A7958E.Location = new System.Drawing.Point(67, 383);
		D2A7958E.Name = "panel5";
		D2A7958E.Size = new System.Drawing.Size(200, 43);
		D2A7958E.TabIndex = 43;
		radioButton5.AutoSize = true;
		radioButton5.Checked = true;
		radioButton5.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton5.Location = new System.Drawing.Point(3, 2);
		radioButton5.Name = "radioButton5";
		radioButton5.Size = new System.Drawing.Size(201, 20);
		radioButton5.TabIndex = 3;
		radioButton5.TabStop = true;
		radioButton5.Text = "Comment theo thứ tự nội dung";
		radioButton5.UseVisualStyleBackColor = true;
		radioButton6.AutoSize = true;
		radioButton6.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton6.Location = new System.Drawing.Point(3, 23);
		radioButton6.Name = "radioButton6";
		radioButton6.Size = new System.Drawing.Size(200, 20);
		radioButton6.TabIndex = 3;
		radioButton6.Text = "Comment ngẫu nhiên nội dung";
		radioButton6.UseVisualStyleBackColor = true;
		B78D7793.AutoSize = true;
		B78D7793.Location = new System.Drawing.Point(4, 385);
		B78D7793.Name = "label18";
		B78D7793.Size = new System.Drawing.Size(64, 16);
		B78D7793.TabIndex = 2;
		B78D7793.Text = "Tùy chọn:";
		txtContentShareMess.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtContentShareMess.Location = new System.Drawing.Point(8, 82);
		txtContentShareMess.Name = "txtContentShareMess";
		txtContentShareMess.Size = new System.Drawing.Size(298, 134);
		txtContentShareMess.TabIndex = 1;
		txtContentShareMess.Text = "";
		txtContentShareMess.WordWrap = false;
		txtContentShareMess.TextChanged += new System.EventHandler(txtContentShareMess_TextChanged);
		DB83BBB1.AutoSize = true;
		DB83BBB1.Location = new System.Drawing.Point(6, 62);
		DB83BBB1.Name = "lblContentShareMess";
		DB83BBB1.Size = new System.Drawing.Size(119, 16);
		DB83BBB1.TabIndex = 0;
		DB83BBB1.Text = "Nội dung share (0):";
		CBABDD01.AutoSize = true;
		CBABDD01.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		CBABDD01.Location = new System.Drawing.Point(6, 7);
		CBABDD01.Name = "label22";
		CBABDD01.Size = new System.Drawing.Size(63, 16);
		CBABDD01.TabIndex = 169;
		CBABDD01.Text = "Sô\u0301 lươ\u0323ng:";
		CD8082BD.AutoSize = true;
		CD8082BD.Location = new System.Drawing.Point(6, 36);
		CD8082BD.Name = "label11";
		CD8082BD.Size = new System.Drawing.Size(87, 16);
		CD8082BD.TabIndex = 34;
		CD8082BD.Text = "Gia\u0303n ca\u0301ch (s):";
		FF2768AA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		FF2768AA.Location = new System.Drawing.Point(108, 5);
		FF2768AA.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		FF2768AA.Name = "nudSoLuongMessFrom";
		FF2768AA.Size = new System.Drawing.Size(56, 23);
		FF2768AA.TabIndex = 167;
		FF2768AA.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		E2082296.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E2082296.Location = new System.Drawing.Point(205, 5);
		E2082296.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		E2082296.Name = "nudSoLuongMessTo";
		E2082296.Size = new System.Drawing.Size(56, 23);
		E2082296.TabIndex = 168;
		E2082296.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label20.Location = new System.Drawing.Point(170, 36);
		label20.Name = "label20";
		label20.Size = new System.Drawing.Size(29, 16);
		label20.TabIndex = 38;
		label20.Text = ">";
		label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label21.Location = new System.Drawing.Point(170, 7);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(29, 16);
		label21.TabIndex = 171;
		label21.Text = ">";
		label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudDelayMessTo.Location = new System.Drawing.Point(205, 34);
		nudDelayMessTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayMessTo.Name = "nudDelayMessTo";
		nudDelayMessTo.Size = new System.Drawing.Size(56, 23);
		nudDelayMessTo.TabIndex = 4;
		nudDelayMessFrom.Location = new System.Drawing.Point(108, 34);
		nudDelayMessFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayMessFrom.Name = "nudDelayMessFrom";
		nudDelayMessFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayMessFrom.TabIndex = 3;
		ckbShareWall.AutoSize = true;
		ckbShareWall.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbShareWall.Location = new System.Drawing.Point(317, 137);
		ckbShareWall.Name = "ckbShareWall";
		ckbShareWall.Size = new System.Drawing.Size(87, 20);
		ckbShareWall.TabIndex = 6;
		ckbShareWall.Text = "Share wall";
		ckbShareWall.UseVisualStyleBackColor = true;
		ckbShareWall.CheckedChanged += new System.EventHandler(ckbShareWall_CheckedChanged);
		ckbShareMess.AutoSize = true;
		ckbShareMess.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbShareMess.Location = new System.Drawing.Point(317, 137);
		ckbShareMess.Name = "ckbShareMess";
		ckbShareMess.Size = new System.Drawing.Size(94, 20);
		ckbShareMess.TabIndex = 181;
		ckbShareMess.Text = "Share mess";
		ckbShareMess.UseVisualStyleBackColor = true;
		ckbShareMess.CheckedChanged += new System.EventHandler(ckbShareMess_CheckedChanged);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1003, 490);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBuffLikeComment";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBuffLikeComment_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D52CE93C).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		B8A07F99.ResumeLayout(false);
		B8A07F99.PerformLayout();
		A235811B.ResumeLayout(false);
		A235811B.PerformLayout();
		plCommentText.ResumeLayout(false);
		plCommentText.PerformLayout();
		FF9B56B8.ResumeLayout(false);
		FF9B56B8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayEditFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayEditTo).EndInit();
		plTag.ResumeLayout(false);
		plTag.PerformLayout();
		((System.ComponentModel.ISupportInitialize)E317703C).EndInit();
		((System.ComponentModel.ISupportInitialize)F335310D).EndInit();
		AFA6D22C.ResumeLayout(false);
		AFA6D22C.PerformLayout();
		plDeleteComment.ResumeLayout(false);
		plDeleteComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayDeleteFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)EAB7FE8B).EndInit();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		D59E429A.ResumeLayout(false);
		D59E429A.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)AD226B10).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		F2A0D33E.ResumeLayout(false);
		plContentShare.ResumeLayout(false);
		plContentShare.PerformLayout();
		panel6.ResumeLayout(false);
		panel6.PerformLayout();
		B03E341A.ResumeLayout(false);
		B03E341A.PerformLayout();
		D2A7958E.ResumeLayout(false);
		D2A7958E.PerformLayout();
		((System.ComponentModel.ISupportInitialize)FF2768AA).EndInit();
		((System.ComponentModel.ISupportInitialize)E2082296).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayMessTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayMessFrom).EndInit();
		ResumeLayout(false);
	}
}
