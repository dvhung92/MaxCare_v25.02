using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDSpamBaiViet : Form
{
	internal GClass8 D71D75BC;

	internal string C6A05CA9;

	internal string string_0;

	internal string F3A7D8AB;

	internal int int_0;

	internal static bool DD9A3D2F;

	internal List<CheckBox> B29E842F;

	internal IContainer FE819A84 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown D63B3C90;

	internal NumericUpDown DA162605;

	internal NumericUpDown E9A1EAAD;

	internal TextBox FE243321;

	internal Label D0983E91;

	internal Label label3;

	internal Label label5;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel E8390020;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel E53AC4A9;

	internal Panel AD2A6737;

	internal Label lblComment;

	internal CheckBox ckbComment;

	internal CheckBox ckbInteract;

	internal CheckBox ckbShareWall;

	internal Label A2B7C9AB;

	internal NumericUpDown E114A79C;

	internal Label B7A773B6;

	internal NumericUpDown nudSoLuongUidTo;

	internal Label label66;

	internal RichTextBox F7998D84;

	internal Panel plAnh;

	internal CheckBox ckbSendAnh;

	internal RichTextBox EE22D20A;

	internal CheckBox ckbTuDongXoaUid;

	internal TextBox txtAnh;

	internal Label FB1C0DB1;

	internal CheckBox E5925F32;

	internal Button B83394B4;

	internal Button B589D13A;

	internal Panel panel2;

	internal NumericUpDown nudBoQuaTo;

	internal NumericUpDown A59A1FB6;

	internal Label D1209DA8;

	internal Label D58FBE86;

	internal CheckBox B43E8ABE;

	internal CheckBox ckbTuDongThamGiaNhom;

	internal CheckBox ckbKhongCommentTrungBaiCu;

	internal Panel B33342A4;

	internal CheckBox A5B4F62F;

	internal CheckBox ckbBuon;

	internal CheckBox F8B1CD93;

	internal CheckBox A218A119;

	internal CheckBox ckbThuong;

	internal CheckBox A7A73189;

	internal CheckBox FD20B385;

	internal Panel panel7;

	internal RadioButton E29176A8;

	internal RadioButton radioButton4;

	internal Label label26;

	internal Label C6AF9419;

	internal Label lblUid;

	internal ComboBox CEA67431;

	internal Button A6B8F183;

	internal Label DC10079E;

	internal ComboBox A08A0E86;

	internal CheckBox A7A6C9B3;

	internal Panel plEditComment;

	internal ComboBox cbbTuyChonNoiDungEdit;

	internal Button button2;

	internal Label label4;

	internal RichTextBox txtCommentEdit;

	internal Label lblCommentEdit;

	internal Label D816C00A;

	internal Label label13;

	internal NumericUpDown nudDelayEditFrom;

	internal NumericUpDown C61CC40A;

	internal CheckBox ckbEditComment;

	internal CheckBox ckbUuTienMbasic;

	public fHDSpamBaiViet(string string_1, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		DD9A3D2F = false;
		C6A05CA9 = string_1;
		F3A7D8AB = string_2;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Spam bài viết";
		Class144.smethod_6(text, text2);
		string string_3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			FE243321.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			string_3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			FE243321.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		D71D75BC = new GClass8(string_3, bool_0: true);
		GClass18.smethod_3(this);
		B29E842F = new List<CheckBox> { FD20B385, A7A73189, ckbThuong, A218A119, F8B1CD93, ckbBuon, A5B4F62F };
	}

	private void fHDSpamBaiViet_Load(object sender, EventArgs e)
	{
		A4999396();
		method_0();
		try
		{
			E114A79C.Value = D71D75BC.method_4("nudSoLuongUidFrom", 1);
			nudSoLuongUidTo.Value = D71D75BC.method_4("nudSoLuongUidTo", 1);
			E9A1EAAD.Value = D71D75BC.method_4("nudSoLuongBaiVietFrom", 1);
			D63B3C90.Value = D71D75BC.method_4("nudSoLuongBaiVietTo", 1);
			DA162605.Value = D71D75BC.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = D71D75BC.method_4("nudDelayTo", 5);
			A08A0E86.SelectedIndex = D71D75BC.method_4("typeID", 1);
			F7998D84.Text = D71D75BC.method_1("txtUid");
			ckbInteract.Checked = D71D75BC.method_5("ckbInteract");
			string text = D71D75BC.method_1("typeReaction", "0");
			for (int i = 0; i < B29E842F.Count; i++)
			{
				B29E842F[i].Checked = text.Split('|').Contains(i.ToString());
			}
			ckbShareWall.Checked = D71D75BC.method_5("ckbShareWall");
			A7A6C9B3.Checked = D71D75BC.method_5("ckbRunAPI");
			ckbComment.Checked = D71D75BC.method_5("ckbComment");
			EE22D20A.Text = D71D75BC.method_1("txtComment");
			E5925F32.Checked = D71D75BC.method_5("ckbAutoDeleteComment");
			ckbSendAnh.Checked = D71D75BC.method_5("ckbSendAnh");
			txtAnh.Text = D71D75BC.method_1("txtAnh");
			ckbTuDongXoaUid.Checked = D71D75BC.method_5("ckbTuDongXoaUid");
			ckbKhongCommentTrungBaiCu.Checked = D71D75BC.method_5("ckbKhongCommentTrungBaiCu");
			B43E8ABE.Checked = D71D75BC.method_5("ckbBoQua");
			A59A1FB6.Value = D71D75BC.method_4("nudBoQuaFrom", 1);
			nudBoQuaTo.Value = D71D75BC.method_4("nudBoQuaTo", 1);
			ckbTuDongThamGiaNhom.Checked = D71D75BC.method_5("ckbTuDongThamGiaNhom");
			CEA67431.SelectedIndex = D71D75BC.method_4("typeNganCach");
			ckbEditComment.Checked = D71D75BC.method_5("ckbEditComment");
			nudDelayEditFrom.Value = D71D75BC.method_4("nudDelayEditFrom", 1);
			C61CC40A.Value = D71D75BC.method_4("nudDelayEditTo", 1);
			txtCommentEdit.Text = D71D75BC.method_1("txtCommentEdit");
			cbbTuyChonNoiDungEdit.SelectedIndex = D71D75BC.method_4("cbbTuyChonNoiDungEdit");
			ckbUuTienMbasic.Checked = D71D75BC.method_5("ckbUuTienMbasic");
		}
		catch
		{
		}
		method_1();
	}

	private void A4999396()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(CEA67431, list_);
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDungEdit, list_);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FE029A3E(object sender, EventArgs e)
	{
		string text = FE243321.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongUidFrom", E114A79C.Value);
		gClass.method_6("nudSoLuongUidTo", nudSoLuongUidTo.Value);
		gClass.method_6("nudSoLuongBaiVietFrom", E9A1EAAD.Value);
		gClass.method_6("nudSoLuongBaiVietTo", D63B3C90.Value);
		gClass.method_6("nudDelayFrom", DA162605.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("typeListUid", 0);
		gClass.method_6("typeID", A08A0E86.SelectedIndex);
		gClass.method_6("txtUid", F7998D84.Text.Trim());
		gClass.method_6("ckbInteract", ckbInteract.Checked);
		string text2 = "";
		for (int i = 0; i < B29E842F.Count; i++)
		{
			if (B29E842F[i].Checked)
			{
				text2 = text2 + i + "|";
			}
		}
		gClass.method_6("typeReaction", text2.TrimEnd('|'));
		gClass.method_6("ckbShareWall", ckbShareWall.Checked);
		gClass.method_6("ckbRunAPI", A7A6C9B3.Checked);
		gClass.method_6("ckbComment", ckbComment.Checked);
		gClass.method_6("txtComment", EE22D20A.Text.Trim());
		gClass.method_6("ckbAutoDeleteComment", E5925F32.Checked);
		gClass.method_6("ckbSendAnh", ckbSendAnh.Checked);
		gClass.method_6("txtAnh", txtAnh.Text.Trim());
		gClass.method_6("ckbTuDongXoaUid", ckbTuDongXoaUid.Checked);
		gClass.method_6("ckbKhongCommentTrungBaiCu", ckbKhongCommentTrungBaiCu.Checked);
		gClass.method_6("ckbBoQua", B43E8ABE.Checked);
		gClass.method_6("nudBoQuaFrom", A59A1FB6.Value);
		gClass.method_6("nudBoQuaTo", nudBoQuaTo.Value);
		gClass.method_6("ckbTuDongThamGiaNhom", ckbTuDongThamGiaNhom.Checked);
		gClass.method_6("typeNganCach", CEA67431.SelectedIndex);
		gClass.method_6("ckbEditComment", ckbEditComment.Checked);
		gClass.method_6("nudDelayEditFrom", nudDelayEditFrom.Value);
		gClass.method_6("nudDelayEditTo", C61CC40A.Value);
		gClass.method_6("txtCommentEdit", txtCommentEdit.Text.Trim());
		gClass.method_6("cbbTuyChonNoiDungEdit", cbbTuyChonNoiDungEdit.SelectedIndex);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		string text3 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(C6A05CA9, text, string_0, text3))
				{
					DD9A3D2F = true;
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
			if (Class144.smethod_11(F3A7D8AB, text, text3))
			{
				DD9A3D2F = true;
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

	private void EBB1550B(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void EBAE9AB9(object sender, EventArgs e)
	{
		GClass6.D39C10A0(EE22D20A, lblComment, CEA67431.SelectedIndex);
	}

	private void method_1()
	{
		E1003394(null, null);
		A526DC28(null, null);
		B43E8ABE_CheckedChanged(null, null);
		A7A6C9B3_CheckedChanged(null, null);
		F33F9C16(null, null);
	}

	private void A526DC28(object sender, EventArgs e)
	{
		AD2A6737.Enabled = ckbComment.Checked;
	}

	private void F7998D84_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(F7998D84, lblUid);
	}

	private void ckbSendAnh_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = ckbSendAnh.Checked;
	}

	private void E98DDE84(object sender, EventArgs e)
	{
		AD2A6737.Height = 436;
		base.Height = 657;
	}

	private void E3BAAF07(object sender, EventArgs e)
	{
		AD2A6737.Height = 189;
		base.Height = 491;
	}

	private void B43E8ABE_CheckedChanged(object sender, EventArgs e)
	{
		panel2.Enabled = B43E8ABE.Checked;
	}

	private void E1003394(object sender, EventArgs e)
	{
		B33342A4.Enabled = ckbInteract.Checked;
	}

	private void CEA67431_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(EE22D20A, lblComment, CEA67431.SelectedIndex);
	}

	private void E2B25283(object sender, EventArgs e)
	{
		if (CEA67431.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		EE22D20A.Focus();
	}

	private void A7A6C9B3_CheckedChanged(object sender, EventArgs e)
	{
		ckbInteract.Enabled = !A7A6C9B3.Checked;
		ckbSendAnh.Enabled = !A7A6C9B3.Checked;
		if (A7A6C9B3.Checked)
		{
			ckbInteract.Checked = false;
			ckbSendAnh.Checked = false;
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDungEdit.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtCommentEdit.Focus();
	}

	private void D681FA94(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtCommentEdit, lblCommentEdit, cbbTuyChonNoiDungEdit.SelectedIndex);
	}

	private void cbbTuyChonNoiDungEdit_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtCommentEdit, lblCommentEdit, cbbTuyChonNoiDungEdit.SelectedIndex);
	}

	private void F33F9C16(object sender, EventArgs e)
	{
		plEditComment.Enabled = ckbEditComment.Checked;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && FE819A84 != null)
		{
			FE819A84.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		FE819A84 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDSpamBaiViet));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(FE819A84);
		E53AC4A9 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(FE819A84);
		E8390020 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		AD2A6737 = new System.Windows.Forms.Panel();
		plEditComment = new System.Windows.Forms.Panel();
		cbbTuyChonNoiDungEdit = new System.Windows.Forms.ComboBox();
		button2 = new System.Windows.Forms.Button();
		label4 = new System.Windows.Forms.Label();
		txtCommentEdit = new System.Windows.Forms.RichTextBox();
		lblCommentEdit = new System.Windows.Forms.Label();
		D816C00A = new System.Windows.Forms.Label();
		label13 = new System.Windows.Forms.Label();
		nudDelayEditFrom = new System.Windows.Forms.NumericUpDown();
		C61CC40A = new System.Windows.Forms.NumericUpDown();
		CEA67431 = new System.Windows.Forms.ComboBox();
		A6B8F183 = new System.Windows.Forms.Button();
		DC10079E = new System.Windows.Forms.Label();
		B83394B4 = new System.Windows.Forms.Button();
		B589D13A = new System.Windows.Forms.Button();
		EE22D20A = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		ckbEditComment = new System.Windows.Forms.CheckBox();
		E5925F32 = new System.Windows.Forms.CheckBox();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		A7A6C9B3 = new System.Windows.Forms.CheckBox();
		A08A0E86 = new System.Windows.Forms.ComboBox();
		C6AF9419 = new System.Windows.Forms.Label();
		lblUid = new System.Windows.Forms.Label();
		B33342A4 = new System.Windows.Forms.Panel();
		A5B4F62F = new System.Windows.Forms.CheckBox();
		ckbBuon = new System.Windows.Forms.CheckBox();
		F8B1CD93 = new System.Windows.Forms.CheckBox();
		A218A119 = new System.Windows.Forms.CheckBox();
		ckbThuong = new System.Windows.Forms.CheckBox();
		A7A73189 = new System.Windows.Forms.CheckBox();
		FD20B385 = new System.Windows.Forms.CheckBox();
		panel7 = new System.Windows.Forms.Panel();
		E29176A8 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		label26 = new System.Windows.Forms.Label();
		ckbTuDongThamGiaNhom = new System.Windows.Forms.CheckBox();
		panel2 = new System.Windows.Forms.Panel();
		nudBoQuaTo = new System.Windows.Forms.NumericUpDown();
		A59A1FB6 = new System.Windows.Forms.NumericUpDown();
		D1209DA8 = new System.Windows.Forms.Label();
		D58FBE86 = new System.Windows.Forms.Label();
		B43E8ABE = new System.Windows.Forms.CheckBox();
		plAnh = new System.Windows.Forms.Panel();
		txtAnh = new System.Windows.Forms.TextBox();
		FB1C0DB1 = new System.Windows.Forms.Label();
		ckbSendAnh = new System.Windows.Forms.CheckBox();
		F7998D84 = new System.Windows.Forms.RichTextBox();
		A2B7C9AB = new System.Windows.Forms.Label();
		E114A79C = new System.Windows.Forms.NumericUpDown();
		B7A773B6 = new System.Windows.Forms.Label();
		nudSoLuongUidTo = new System.Windows.Forms.NumericUpDown();
		label66 = new System.Windows.Forms.Label();
		ckbComment = new System.Windows.Forms.CheckBox();
		ckbKhongCommentTrungBaiCu = new System.Windows.Forms.CheckBox();
		ckbTuDongXoaUid = new System.Windows.Forms.CheckBox();
		ckbShareWall = new System.Windows.Forms.CheckBox();
		ckbInteract = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		D63B3C90 = new System.Windows.Forms.NumericUpDown();
		DA162605 = new System.Windows.Forms.NumericUpDown();
		E9A1EAAD = new System.Windows.Forms.NumericUpDown();
		FE243321 = new System.Windows.Forms.TextBox();
		D0983E91 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E8390020.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		AD2A6737.SuspendLayout();
		plEditComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayEditFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)C61CC40A).BeginInit();
		B33342A4.SuspendLayout();
		panel7.SuspendLayout();
		panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudBoQuaTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)A59A1FB6).BeginInit();
		plAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E114A79C).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)D63B3C90).BeginInit();
		((System.ComponentModel.ISupportInitialize)DA162605).BeginInit();
		((System.ComponentModel.ISupportInitialize)E9A1EAAD).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = E53AC4A9;
		bunifuDragControl_0.Vertical = true;
		E53AC4A9.BackColor = System.Drawing.Color.Transparent;
		E53AC4A9.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E53AC4A9.Dock = System.Windows.Forms.DockStyle.Fill;
		E53AC4A9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E53AC4A9.ForeColor = System.Drawing.Color.Black;
		E53AC4A9.Location = new System.Drawing.Point(0, 0);
		E53AC4A9.Name = "bunifuCustomLabel1";
		E53AC4A9.Size = new System.Drawing.Size(663, 31);
		E53AC4A9.TabIndex = 12;
		E53AC4A9.Text = "Cấu hình Spam bài viết";
		E53AC4A9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = E8390020;
		bunifuDragControl_1.Vertical = true;
		E8390020.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E8390020.BackColor = System.Drawing.Color.White;
		E8390020.Controls.Add(button1);
		E8390020.Controls.Add(pictureBox1);
		E8390020.Controls.Add(E53AC4A9);
		E8390020.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E8390020.Location = new System.Drawing.Point(0, 3);
		E8390020.Name = "pnlHeader";
		E8390020.Size = new System.Drawing.Size(663, 31);
		E8390020.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(632, 1);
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
		panel1.Controls.Add(AD2A6737);
		panel1.Controls.Add(ckbUuTienMbasic);
		panel1.Controls.Add(A7A6C9B3);
		panel1.Controls.Add(A08A0E86);
		panel1.Controls.Add(C6AF9419);
		panel1.Controls.Add(lblUid);
		panel1.Controls.Add(B33342A4);
		panel1.Controls.Add(ckbTuDongThamGiaNhom);
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(B43E8ABE);
		panel1.Controls.Add(plAnh);
		panel1.Controls.Add(ckbSendAnh);
		panel1.Controls.Add(F7998D84);
		panel1.Controls.Add(A2B7C9AB);
		panel1.Controls.Add(E114A79C);
		panel1.Controls.Add(B7A773B6);
		panel1.Controls.Add(nudSoLuongUidTo);
		panel1.Controls.Add(label66);
		panel1.Controls.Add(ckbComment);
		panel1.Controls.Add(ckbKhongCommentTrungBaiCu);
		panel1.Controls.Add(ckbTuDongXoaUid);
		panel1.Controls.Add(ckbShareWall);
		panel1.Controls.Add(ckbInteract);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(D63B3C90);
		panel1.Controls.Add(DA162605);
		panel1.Controls.Add(E9A1EAAD);
		panel1.Controls.Add(FE243321);
		panel1.Controls.Add(D0983E91);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(666, 518);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(EBB1550B);
		AD2A6737.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		AD2A6737.Controls.Add(plEditComment);
		AD2A6737.Controls.Add(CEA67431);
		AD2A6737.Controls.Add(A6B8F183);
		AD2A6737.Controls.Add(DC10079E);
		AD2A6737.Controls.Add(B83394B4);
		AD2A6737.Controls.Add(B589D13A);
		AD2A6737.Controls.Add(EE22D20A);
		AD2A6737.Controls.Add(lblComment);
		AD2A6737.Controls.Add(ckbEditComment);
		AD2A6737.Controls.Add(E5925F32);
		AD2A6737.Location = new System.Drawing.Point(320, 163);
		AD2A6737.Name = "plComment";
		AD2A6737.Size = new System.Drawing.Size(313, 216);
		AD2A6737.TabIndex = 10;
		plEditComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plEditComment.Controls.Add(cbbTuyChonNoiDungEdit);
		plEditComment.Controls.Add(button2);
		plEditComment.Controls.Add(label4);
		plEditComment.Controls.Add(txtCommentEdit);
		plEditComment.Controls.Add(lblCommentEdit);
		plEditComment.Controls.Add(D816C00A);
		plEditComment.Controls.Add(label13);
		plEditComment.Controls.Add(nudDelayEditFrom);
		plEditComment.Controls.Add(C61CC40A);
		plEditComment.Location = new System.Drawing.Point(7, 254);
		plEditComment.Name = "plEditComment";
		plEditComment.Size = new System.Drawing.Size(298, 218);
		plEditComment.TabIndex = 196;
		cbbTuyChonNoiDungEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDungEdit.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDungEdit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDungEdit.FormattingEnabled = true;
		cbbTuyChonNoiDungEdit.Location = new System.Drawing.Point(69, 186);
		cbbTuyChonNoiDungEdit.Name = "cbbTuyChonNoiDungEdit";
		cbbTuyChonNoiDungEdit.Size = new System.Drawing.Size(189, 24);
		cbbTuyChonNoiDungEdit.TabIndex = 195;
		cbbTuyChonNoiDungEdit.SelectedIndexChanged += new System.EventHandler(cbbTuyChonNoiDungEdit_SelectedIndexChanged);
		button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button2.Location = new System.Drawing.Point(264, 185);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(26, 26);
		button2.TabIndex = 194;
		button2.Text = "?";
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		label4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(3, 189);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(64, 16);
		label4.TabIndex = 193;
		label4.Text = "Tùy chọn:";
		txtCommentEdit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtCommentEdit.Location = new System.Drawing.Point(7, 53);
		txtCommentEdit.Name = "txtCommentEdit";
		txtCommentEdit.Size = new System.Drawing.Size(283, 128);
		txtCommentEdit.TabIndex = 1;
		txtCommentEdit.Text = "";
		txtCommentEdit.WordWrap = false;
		txtCommentEdit.TextChanged += new System.EventHandler(D681FA94);
		lblCommentEdit.AutoSize = true;
		lblCommentEdit.Location = new System.Drawing.Point(4, 32);
		lblCommentEdit.Name = "lblCommentEdit";
		lblCommentEdit.Size = new System.Drawing.Size(139, 16);
		lblCommentEdit.TabIndex = 0;
		lblCommentEdit.Text = "Nội dung bình luận (0):";
		D816C00A.AutoSize = true;
		D816C00A.Location = new System.Drawing.Point(4, 6);
		D816C00A.Name = "label9";
		D816C00A.Size = new System.Drawing.Size(92, 16);
		D816C00A.TabIndex = 34;
		D816C00A.Text = "Delay time (s):";
		label13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label13.Location = new System.Drawing.Point(170, 6);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(29, 16);
		label13.TabIndex = 38;
		label13.Text = ">";
		label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudDelayEditFrom.Location = new System.Drawing.Point(102, 4);
		nudDelayEditFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayEditFrom.Name = "nudDelayEditFrom";
		nudDelayEditFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayEditFrom.TabIndex = 5;
		C61CC40A.Location = new System.Drawing.Point(209, 4);
		C61CC40A.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		C61CC40A.Name = "nudDelayEditTo";
		C61CC40A.Size = new System.Drawing.Size(56, 23);
		C61CC40A.TabIndex = 6;
		CEA67431.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CEA67431.Cursor = System.Windows.Forms.Cursors.Hand;
		CEA67431.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		CEA67431.FormattingEnabled = true;
		CEA67431.Location = new System.Drawing.Point(69, 158);
		CEA67431.Name = "cbbTuyChonNoiDung";
		CEA67431.Size = new System.Drawing.Size(204, 24);
		CEA67431.TabIndex = 195;
		CEA67431.SelectedIndexChanged += new System.EventHandler(CEA67431_SelectedIndexChanged);
		A6B8F183.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		A6B8F183.Cursor = System.Windows.Forms.Cursors.Hand;
		A6B8F183.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A6B8F183.Location = new System.Drawing.Point(279, 157);
		A6B8F183.Name = "btnHuongDanNhapNoiDung";
		A6B8F183.Size = new System.Drawing.Size(26, 26);
		A6B8F183.TabIndex = 194;
		A6B8F183.Text = "?";
		A6B8F183.UseVisualStyleBackColor = true;
		A6B8F183.Click += new System.EventHandler(E2B25283);
		DC10079E.AutoSize = true;
		DC10079E.Location = new System.Drawing.Point(3, 161);
		DC10079E.Name = "label2";
		DC10079E.Size = new System.Drawing.Size(64, 16);
		DC10079E.TabIndex = 193;
		DC10079E.Text = "Tùy chọn:";
		B83394B4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B83394B4.BackgroundImage = B912121A.E62D088D;
		B83394B4.Cursor = System.Windows.Forms.Cursors.Hand;
		B83394B4.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		B83394B4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B83394B4.Location = new System.Drawing.Point(256, -1);
		B83394B4.Name = "btnDown";
		B83394B4.Size = new System.Drawing.Size(25, 25);
		B83394B4.TabIndex = 191;
		B83394B4.Visible = false;
		B83394B4.Click += new System.EventHandler(E98DDE84);
		B589D13A.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B589D13A.BackgroundImage = B912121A.Bitmap_71;
		B589D13A.Cursor = System.Windows.Forms.Cursors.Hand;
		B589D13A.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		B589D13A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B589D13A.Location = new System.Drawing.Point(287, -1);
		B589D13A.Name = "btnUp";
		B589D13A.Size = new System.Drawing.Size(25, 25);
		B589D13A.TabIndex = 192;
		B589D13A.Visible = false;
		B589D13A.Click += new System.EventHandler(E3BAAF07);
		EE22D20A.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EE22D20A.Location = new System.Drawing.Point(7, 25);
		EE22D20A.Name = "txtComment";
		EE22D20A.Size = new System.Drawing.Size(298, 128);
		EE22D20A.TabIndex = 1;
		EE22D20A.Text = "";
		EE22D20A.WordWrap = false;
		EE22D20A.TextChanged += new System.EventHandler(EBAE9AB9);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(3, 5);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 0;
		lblComment.Text = "Nội dung bình luận (0):";
		ckbEditComment.AutoSize = true;
		ckbEditComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbEditComment.Location = new System.Drawing.Point(7, 232);
		ckbEditComment.Name = "ckbEditComment";
		ckbEditComment.Size = new System.Drawing.Size(159, 20);
		ckbEditComment.TabIndex = 8;
		ckbEditComment.Text = "Sửa nội dung comment";
		ckbEditComment.UseVisualStyleBackColor = true;
		ckbEditComment.CheckedChanged += new System.EventHandler(F33F9C16);
		E5925F32.AutoSize = true;
		E5925F32.Cursor = System.Windows.Forms.Cursors.Hand;
		E5925F32.Location = new System.Drawing.Point(7, 188);
		E5925F32.Name = "ckbAutoDeleteComment";
		E5925F32.Size = new System.Drawing.Size(169, 20);
		E5925F32.TabIndex = 8;
		E5925F32.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		E5925F32.UseVisualStyleBackColor = true;
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(320, 445);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 197;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		A7A6C9B3.AutoSize = true;
		A7A6C9B3.Cursor = System.Windows.Forms.Cursors.Hand;
		A7A6C9B3.Location = new System.Drawing.Point(448, 141);
		A7A6C9B3.Name = "ckbRunAPI";
		A7A6C9B3.Size = new System.Drawing.Size(99, 20);
		A7A6C9B3.TabIndex = 196;
		A7A6C9B3.Text = "Run API (ẩn)";
		A7A6C9B3.UseVisualStyleBackColor = true;
		A7A6C9B3.CheckedChanged += new System.EventHandler(A7A6C9B3_CheckedChanged);
		A08A0E86.Cursor = System.Windows.Forms.Cursors.Hand;
		A08A0E86.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A08A0E86.FormattingEnabled = true;
		A08A0E86.Items.AddRange(new object[3] { "Profile", "Group", "Page" });
		A08A0E86.Location = new System.Drawing.Point(135, 166);
		A08A0E86.Name = "cbbLoaiDoiTuong";
		A08A0E86.Size = new System.Drawing.Size(153, 24);
		A08A0E86.TabIndex = 195;
		C6AF9419.AutoSize = true;
		C6AF9419.Location = new System.Drawing.Point(27, 169);
		C6AF9419.Name = "label10";
		C6AF9419.Size = new System.Drawing.Size(93, 16);
		C6AF9419.TabIndex = 186;
		C6AF9419.Text = "Loại đối tượng:";
		lblUid.AutoSize = true;
		lblUid.Location = new System.Drawing.Point(27, 193);
		lblUid.Name = "lblUid";
		lblUid.Size = new System.Drawing.Size(140, 16);
		lblUid.TabIndex = 182;
		lblUid.Text = "Nhập danh sách ID (0):";
		B33342A4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B33342A4.Controls.Add(A5B4F62F);
		B33342A4.Controls.Add(ckbBuon);
		B33342A4.Controls.Add(F8B1CD93);
		B33342A4.Controls.Add(A218A119);
		B33342A4.Controls.Add(ckbThuong);
		B33342A4.Controls.Add(A7A73189);
		B33342A4.Controls.Add(FD20B385);
		B33342A4.Controls.Add(panel7);
		B33342A4.Controls.Add(label26);
		B33342A4.Location = new System.Drawing.Point(320, 102);
		B33342A4.Name = "plInteract";
		B33342A4.Size = new System.Drawing.Size(312, 33);
		B33342A4.TabIndex = 181;
		A5B4F62F.Cursor = System.Windows.Forms.Cursors.Hand;
		A5B4F62F.Image = B912121A.DBAE2110;
		A5B4F62F.Location = new System.Drawing.Point(266, 1);
		A5B4F62F.Name = "ckbGian";
		A5B4F62F.Size = new System.Drawing.Size(40, 30);
		A5B4F62F.TabIndex = 179;
		A5B4F62F.UseVisualStyleBackColor = true;
		ckbBuon.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBuon.Image = B912121A.Bitmap_174;
		ckbBuon.Location = new System.Drawing.Point(222, 1);
		ckbBuon.Name = "ckbBuon";
		ckbBuon.Size = new System.Drawing.Size(40, 30);
		ckbBuon.TabIndex = 178;
		ckbBuon.UseVisualStyleBackColor = true;
		F8B1CD93.Cursor = System.Windows.Forms.Cursors.Hand;
		F8B1CD93.Image = B912121A.A10FE43A;
		F8B1CD93.Location = new System.Drawing.Point(178, 1);
		F8B1CD93.Name = "ckbWow";
		F8B1CD93.Size = new System.Drawing.Size(40, 30);
		F8B1CD93.TabIndex = 177;
		F8B1CD93.UseVisualStyleBackColor = true;
		A218A119.Cursor = System.Windows.Forms.Cursors.Hand;
		A218A119.Image = B912121A.Bitmap_37;
		A218A119.Location = new System.Drawing.Point(134, 1);
		A218A119.Name = "ckbHaha";
		A218A119.Size = new System.Drawing.Size(40, 30);
		A218A119.TabIndex = 176;
		A218A119.UseVisualStyleBackColor = true;
		ckbThuong.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThuong.Image = B912121A.Bitmap_12;
		ckbThuong.Location = new System.Drawing.Point(90, 1);
		ckbThuong.Name = "ckbThuong";
		ckbThuong.Size = new System.Drawing.Size(40, 30);
		ckbThuong.TabIndex = 175;
		ckbThuong.UseVisualStyleBackColor = true;
		A7A73189.Cursor = System.Windows.Forms.Cursors.Hand;
		A7A73189.Image = B912121A.F739D11D;
		A7A73189.Location = new System.Drawing.Point(46, 1);
		A7A73189.Name = "ckbTym";
		A7A73189.Size = new System.Drawing.Size(40, 30);
		A7A73189.TabIndex = 174;
		A7A73189.UseVisualStyleBackColor = true;
		FD20B385.Checked = true;
		FD20B385.CheckState = System.Windows.Forms.CheckState.Checked;
		FD20B385.Cursor = System.Windows.Forms.Cursors.Hand;
		FD20B385.Image = B912121A.Bitmap_158;
		FD20B385.Location = new System.Drawing.Point(2, 1);
		FD20B385.Name = "ckbLike";
		FD20B385.Size = new System.Drawing.Size(40, 30);
		FD20B385.TabIndex = 173;
		FD20B385.UseVisualStyleBackColor = true;
		panel7.Controls.Add(E29176A8);
		panel7.Controls.Add(radioButton4);
		panel7.Location = new System.Drawing.Point(67, 300);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(200, 43);
		panel7.TabIndex = 43;
		E29176A8.AutoSize = true;
		E29176A8.Checked = true;
		E29176A8.Cursor = System.Windows.Forms.Cursors.Hand;
		E29176A8.Location = new System.Drawing.Point(3, 2);
		E29176A8.Name = "radioButton3";
		E29176A8.Size = new System.Drawing.Size(201, 20);
		E29176A8.TabIndex = 3;
		E29176A8.TabStop = true;
		E29176A8.Text = "Comment theo thứ tự nội dung";
		E29176A8.UseVisualStyleBackColor = true;
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Location = new System.Drawing.Point(3, 23);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(200, 20);
		radioButton4.TabIndex = 3;
		radioButton4.Text = "Comment ngẫu nhiên nội dung";
		radioButton4.UseVisualStyleBackColor = true;
		label26.AutoSize = true;
		label26.Location = new System.Drawing.Point(4, 302);
		label26.Name = "label26";
		label26.Size = new System.Drawing.Size(64, 16);
		label26.TabIndex = 2;
		label26.Text = "Tùy chọn:";
		ckbTuDongThamGiaNhom.AutoSize = true;
		ckbTuDongThamGiaNhom.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongThamGiaNhom.Location = new System.Drawing.Point(320, 445);
		ckbTuDongThamGiaNhom.Name = "ckbTuDongThamGiaNhom";
		ckbTuDongThamGiaNhom.Size = new System.Drawing.Size(286, 20);
		ckbTuDongThamGiaNhom.TabIndex = 167;
		ckbTuDongThamGiaNhom.Text = "Tự động tham gia nhóm (Nếu chưa tham gia)";
		ckbTuDongThamGiaNhom.UseVisualStyleBackColor = true;
		ckbTuDongThamGiaNhom.Visible = false;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(nudBoQuaTo);
		panel2.Controls.Add(A59A1FB6);
		panel2.Controls.Add(D1209DA8);
		panel2.Controls.Add(D58FBE86);
		panel2.Location = new System.Drawing.Point(97, 410);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(191, 29);
		panel2.TabIndex = 166;
		nudBoQuaTo.Location = new System.Drawing.Point(72, 2);
		nudBoQuaTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudBoQuaTo.Name = "nudBoQuaTo";
		nudBoQuaTo.Size = new System.Drawing.Size(35, 23);
		nudBoQuaTo.TabIndex = 40;
		A59A1FB6.Location = new System.Drawing.Point(2, 2);
		A59A1FB6.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		A59A1FB6.Name = "nudBoQuaFrom";
		A59A1FB6.Size = new System.Drawing.Size(35, 23);
		A59A1FB6.TabIndex = 39;
		D1209DA8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D1209DA8.Location = new System.Drawing.Point(39, 4);
		D1209DA8.Name = "label8";
		D1209DA8.Size = new System.Drawing.Size(29, 16);
		D1209DA8.TabIndex = 42;
		D1209DA8.Text = ">";
		D1209DA8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D58FBE86.AutoSize = true;
		D58FBE86.Location = new System.Drawing.Point(113, 4);
		D58FBE86.Name = "label11";
		D58FBE86.Size = new System.Drawing.Size(73, 16);
		D58FBE86.TabIndex = 41;
		D58FBE86.Text = "bài viết đầu";
		B43E8ABE.AutoSize = true;
		B43E8ABE.Cursor = System.Windows.Forms.Cursors.Hand;
		B43E8ABE.Location = new System.Drawing.Point(31, 414);
		B43E8ABE.Name = "ckbBoQua";
		B43E8ABE.Size = new System.Drawing.Size(70, 20);
		B43E8ABE.TabIndex = 164;
		B43E8ABE.Text = "Bỏ qua:";
		B43E8ABE.UseVisualStyleBackColor = true;
		B43E8ABE.CheckedChanged += new System.EventHandler(B43E8ABE_CheckedChanged);
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(txtAnh);
		plAnh.Controls.Add(FB1C0DB1);
		plAnh.Enabled = false;
		plAnh.Location = new System.Drawing.Point(320, 408);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(313, 31);
		plAnh.TabIndex = 162;
		txtAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtAnh.Location = new System.Drawing.Point(90, 3);
		txtAnh.Name = "txtAnh";
		txtAnh.Size = new System.Drawing.Size(218, 23);
		txtAnh.TabIndex = 159;
		FB1C0DB1.AutoSize = true;
		FB1C0DB1.Location = new System.Drawing.Point(3, 6);
		FB1C0DB1.Name = "label12";
		FB1C0DB1.Size = new System.Drawing.Size(73, 16);
		FB1C0DB1.TabIndex = 158;
		FB1C0DB1.Text = "Folder ảnh:";
		ckbSendAnh.AutoSize = true;
		ckbSendAnh.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSendAnh.Location = new System.Drawing.Point(320, 385);
		ckbSendAnh.Name = "ckbSendAnh";
		ckbSendAnh.Size = new System.Drawing.Size(103, 20);
		ckbSendAnh.TabIndex = 161;
		ckbSendAnh.Text = "Bình luận ảnh";
		ckbSendAnh.UseVisualStyleBackColor = true;
		ckbSendAnh.CheckedChanged += new System.EventHandler(ckbSendAnh_CheckedChanged);
		F7998D84.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F7998D84.Location = new System.Drawing.Point(31, 212);
		F7998D84.Name = "txtUid";
		F7998D84.Size = new System.Drawing.Size(257, 167);
		F7998D84.TabIndex = 117;
		F7998D84.Text = "";
		F7998D84.WordWrap = false;
		F7998D84.TextChanged += new System.EventHandler(F7998D84_TextChanged);
		A2B7C9AB.AutoSize = true;
		A2B7C9AB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		A2B7C9AB.Location = new System.Drawing.Point(27, 81);
		A2B7C9AB.Name = "label49";
		A2B7C9AB.Size = new System.Drawing.Size(79, 16);
		A2B7C9AB.TabIndex = 92;
		A2B7C9AB.Text = "Sô\u0301 lươ\u0323ng ID:";
		E114A79C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E114A79C.Location = new System.Drawing.Point(135, 79);
		E114A79C.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		E114A79C.Name = "nudSoLuongUidFrom";
		E114A79C.Size = new System.Drawing.Size(56, 23);
		E114A79C.TabIndex = 1;
		E114A79C.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		B7A773B6.AutoSize = true;
		B7A773B6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B7A773B6.Location = new System.Drawing.Point(27, 110);
		B7A773B6.Name = "label19";
		B7A773B6.Size = new System.Drawing.Size(89, 16);
		B7A773B6.TabIndex = 101;
		B7A773B6.Text = "Sô\u0301 ba\u0300i viết/ID:";
		nudSoLuongUidTo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidTo.Location = new System.Drawing.Point(232, 79);
		nudSoLuongUidTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidTo.Name = "nudSoLuongUidTo";
		nudSoLuongUidTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidTo.TabIndex = 2;
		nudSoLuongUidTo.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label66.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label66.Location = new System.Drawing.Point(197, 81);
		label66.Name = "label66";
		label66.Size = new System.Drawing.Size(29, 16);
		label66.TabIndex = 105;
		label66.Text = ">";
		label66.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(320, 141);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(127, 20);
		ckbComment.TabIndex = 9;
		ckbComment.Text = "Bi\u0300nh luâ\u0323n văn bản";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(A526DC28);
		ckbKhongCommentTrungBaiCu.AutoSize = true;
		ckbKhongCommentTrungBaiCu.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbKhongCommentTrungBaiCu.Location = new System.Drawing.Point(31, 445);
		ckbKhongCommentTrungBaiCu.Name = "ckbKhongCommentTrungBaiCu";
		ckbKhongCommentTrungBaiCu.Size = new System.Drawing.Size(190, 20);
		ckbKhongCommentTrungBaiCu.TabIndex = 8;
		ckbKhongCommentTrungBaiCu.Text = "Không comment trùng bài cũ";
		ckbKhongCommentTrungBaiCu.UseVisualStyleBackColor = true;
		ckbTuDongXoaUid.AutoSize = true;
		ckbTuDongXoaUid.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoaUid.Location = new System.Drawing.Point(31, 386);
		ckbTuDongXoaUid.Name = "ckbTuDongXoaUid";
		ckbTuDongXoaUid.Size = new System.Drawing.Size(190, 20);
		ckbTuDongXoaUid.TabIndex = 8;
		ckbTuDongXoaUid.Text = "Tự động xóa ID đã tương tác";
		ckbTuDongXoaUid.UseVisualStyleBackColor = true;
		ckbShareWall.AutoSize = true;
		ckbShareWall.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbShareWall.Location = new System.Drawing.Point(553, 141);
		ckbShareWall.Name = "ckbShareWall";
		ckbShareWall.Size = new System.Drawing.Size(87, 20);
		ckbShareWall.TabIndex = 8;
		ckbShareWall.Text = "Share wall";
		ckbShareWall.UseVisualStyleBackColor = true;
		ckbInteract.AutoSize = true;
		ckbInteract.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbInteract.Location = new System.Drawing.Point(321, 80);
		ckbInteract.Name = "ckbInteract";
		ckbInteract.Size = new System.Drawing.Size(99, 20);
		ckbInteract.TabIndex = 7;
		ckbInteract.Text = "Thả cảm xúc";
		ckbInteract.UseVisualStyleBackColor = true;
		ckbInteract.CheckedChanged += new System.EventHandler(E1003394);
		nudDelayTo.Location = new System.Drawing.Point(232, 137);
		nudDelayTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 6;
		D63B3C90.Location = new System.Drawing.Point(232, 108);
		D63B3C90.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		D63B3C90.Name = "nudSoLuongBaiVietTo";
		D63B3C90.Size = new System.Drawing.Size(56, 23);
		D63B3C90.TabIndex = 4;
		DA162605.Location = new System.Drawing.Point(135, 137);
		DA162605.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		DA162605.Name = "nudDelayFrom";
		DA162605.Size = new System.Drawing.Size(56, 23);
		DA162605.TabIndex = 5;
		E9A1EAAD.Location = new System.Drawing.Point(135, 108);
		E9A1EAAD.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		E9A1EAAD.Name = "nudSoLuongBaiVietFrom";
		E9A1EAAD.Size = new System.Drawing.Size(56, 23);
		E9A1EAAD.TabIndex = 3;
		FE243321.Location = new System.Drawing.Point(135, 50);
		FE243321.Name = "txtTenHanhDong";
		FE243321.Size = new System.Drawing.Size(153, 23);
		FE243321.TabIndex = 0;
		D0983E91.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D0983E91.Location = new System.Drawing.Point(197, 139);
		D0983E91.Name = "label7";
		D0983E91.Size = new System.Drawing.Size(29, 16);
		D0983E91.TabIndex = 38;
		D0983E91.Text = ">";
		D0983E91.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(197, 110);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 139);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 34;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 53);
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
		btnCancel.Location = new System.Drawing.Point(310, 476);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 12;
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
		btnAdd.Location = new System.Drawing.Point(203, 476);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(FE029A3E);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(E8390020);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(663, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(666, 518);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDSpamBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDSpamBaiViet_Load);
		E8390020.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		AD2A6737.ResumeLayout(false);
		AD2A6737.PerformLayout();
		plEditComment.ResumeLayout(false);
		plEditComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayEditFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)C61CC40A).EndInit();
		B33342A4.ResumeLayout(false);
		B33342A4.PerformLayout();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudBoQuaTo).EndInit();
		((System.ComponentModel.ISupportInitialize)A59A1FB6).EndInit();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)E114A79C).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)D63B3C90).EndInit();
		((System.ComponentModel.ISupportInitialize)DA162605).EndInit();
		((System.ComponentModel.ISupportInitialize)E9A1EAAD).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
