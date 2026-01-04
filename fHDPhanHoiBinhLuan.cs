using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDPhanHoiBinhLuan : Form
{
	internal GClass8 DF93CE23;

	internal string F129E1BA;

	internal string D42D5998;

	internal string string_0;

	internal int int_0;

	internal static bool bool_0;

	internal List<CheckBox> list_0;

	internal IContainer CAAC0BAE = null;

	internal BunifuDragControl CCA8A410;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel E7B95324;

	internal NumericUpDown C02A2327;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label C81C4EBE;

	internal Label label5;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal CheckBox ED3E4004;

	internal Label F28D0C87;

	internal NumericUpDown nudTimeTo;

	internal NumericUpDown BFB244A3;

	internal Label label9;

	internal Label D891A709;

	internal Panel plAnh;

	internal RichTextBox DB2E4D18;

	internal CheckBox D98373B2;

	internal CheckBox ckbComment;

	internal Label BF3DC6A6;

	internal NumericUpDown nudSoLuongUidFrom;

	internal NumericUpDown C21BC815;

	internal Label label66;

	internal Panel plCommentText;

	internal CheckBox ckbAutoDeleteComment;

	internal Panel panel3;

	internal RadioButton EC84F91F;

	internal RadioButton D50C1F81;

	internal Label EA3D6231;

	internal RichTextBox txtComment;

	internal Label lblComment;

	internal ComboBox cbbTuyChonNoiDung;

	internal Button btnHuongDanNhapNoiDung;

	internal Label E8A725AA;

	internal TextBox txtAnh;

	internal Label AF836418;

	internal CheckBox F12D5984;

	internal Panel plInteract;

	internal CheckBox ckbAngry;

	internal CheckBox F4059A8B;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox ckbCare;

	internal CheckBox C206C39B;

	internal CheckBox ckbLike;

	internal Panel F49B671A;

	internal RadioButton BD19BFAF;

	internal RadioButton radioButton4;

	internal Label F3BE819C;

	internal CheckBox ckbUuTienMbasic;

	public fHDPhanHoiBinhLuan(string string_1, int int_1 = 0, string EA37A08C = "")
	{
		InitializeComponent();
		bool_0 = false;
		F129E1BA = string_1;
		string_0 = EA37A08C;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Phản hồi bình luận";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\",\"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			D42D5998 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(EA37A08C);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		DF93CE23 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
		list_0 = new List<CheckBox> { ckbLike, C206C39B, ckbCare, ckbHaha, ckbWow, F4059A8B, ckbAngry };
	}

	private void fHDPhanHoiBinhLuan_Load(object sender, EventArgs e)
	{
		method_0();
		try
		{
			BFB244A3.Value = DF93CE23.method_4("nudTimeFrom", 3);
			nudTimeTo.Value = DF93CE23.method_4("nudTimeTo", 5);
			nudDelayFrom.Value = DF93CE23.method_4("nudDelayFrom", 3);
			C02A2327.Value = DF93CE23.method_4("nudDelayTo", 5);
			nudSoLuongUidFrom.Value = DF93CE23.method_4("nudSoLuongUidFrom", 1);
			C21BC815.Value = DF93CE23.method_4("nudSoLuongUidTo", 1);
			ED3E4004.Checked = DF93CE23.method_5("ckbInteract");
			string text = DF93CE23.method_1("typeReaction", "Like");
			List<string> list = text.Split('|').ToList();
			for (int i = 0; i < list.Count; i++)
			{
				foreach (CheckBox item in list_0)
				{
					if (item.Name.Substring(3) == list[i])
					{
						item.Checked = true;
					}
				}
			}
			ckbComment.Checked = DF93CE23.method_5("ckbComment");
			txtComment.Text = DF93CE23.method_1("txtComment");
			DB2E4D18.Text = DF93CE23.method_1("txtIdPost");
			F12D5984.Checked = DF93CE23.method_5("ckbTuDongXoaUid");
			ckbUuTienMbasic.Checked = DF93CE23.method_5("ckbUuTienMbasic");
			D98373B2.Checked = DF93CE23.method_5("ckbSendAnh");
			txtAnh.Text = DF93CE23.method_1("txtAnh");
			cbbTuyChonNoiDung.SelectedIndex = DF93CE23.method_4("typeNganCach");
			if (DF93CE23.method_4("typeComment") == 1)
			{
				D50C1F81.Checked = true;
			}
			else
			{
				EC84F91F.Checked = true;
			}
			ckbAutoDeleteComment.Checked = DF93CE23.method_5("ckbAutoDeleteComment");
		}
		catch
		{
		}
		EA246A3F();
	}

	private void method_0()
	{
		List<string> list = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDung, list);
	}

	private void E3987620(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5(GClass18.EB2AF72C("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!"), 3);
			return;
		}
		List<string> list = DB2E4D18.Lines.ToList();
		list = GClass6.smethod_31(list);
		GClass8 gClass = new GClass8();
		gClass.method_6("nudTimeFrom", BFB244A3.Value);
		gClass.method_6("nudTimeTo", nudTimeTo.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", C02A2327.Value);
		gClass.method_6("nudSoLuongUidFrom", nudSoLuongUidFrom.Value);
		gClass.method_6("nudSoLuongUidTo", C21BC815.Value);
		gClass.method_6("ckbInteract", ED3E4004.Checked);
		string text2 = "";
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].Checked)
			{
				text2 = text2 + list_0[i].Name.Substring(3) + "|";
			}
		}
		gClass.method_6("typeReaction", text2.TrimEnd('|'));
		gClass.method_6("ckbComment", ckbComment.Checked);
		gClass.method_6("txtComment", txtComment.Text.Trim());
		gClass.method_6("txtIdPost", DB2E4D18.Text.Trim());
		gClass.method_6("ckbTuDongXoaUid", F12D5984.Checked);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		gClass.method_6("ckbSendAnh", D98373B2.Checked);
		gClass.method_6("txtAnh", txtAnh.Text.Trim());
		gClass.method_6("typeNganCach", cbbTuyChonNoiDung.SelectedIndex);
		int num = 0;
		if (D50C1F81.Checked)
		{
			num = 1;
		}
		gClass.method_6("typeComment", num);
		gClass.method_6("ckbAutoDeleteComment", ckbAutoDeleteComment.Checked);
		string text3 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?")) == DialogResult.Yes)
			{
				if (Class144.smethod_9(F129E1BA, text, D42D5998, text3))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5(GClass18.EB2AF72C("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
				}
			}
		}
		else if (GClass24.smethod_0(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?")) == DialogResult.Yes)
		{
			if (Class144.smethod_11(string_0, text, text3))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!"), 2);
			}
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E7B95324_Paint(object sender, PaintEventArgs e)
	{
		if (E7B95324.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, E7B95324.ClientSize.Width - num, E7B95324.ClientSize.Height - num));
		}
	}

	private void method_1(object sender, EventArgs e)
	{
		try
		{
			List<string> list = txtComment.Lines.ToList();
			list = GClass6.smethod_31(list);
			lblComment.Text = string.Format(GClass18.EB2AF72C("Nội dung bình luận ({0}):"), list.Count.ToString());
		}
		catch
		{
		}
	}

	private void EA246A3F()
	{
		DD99702C(null, null);
		ckbComment_CheckedChanged(null, null);
		method_8(null, null);
		AD191E19(null, null);
	}

	private void ckbComment_CheckedChanged(object sender, EventArgs e)
	{
		plCommentText.Enabled = ckbComment.Checked;
	}

	private void F51D8819(object sender, EventArgs e)
	{
		GClass6.D39C10A0(DB2E4D18, F28D0C87);
	}

	private void D98373B2_CheckedChanged(object sender, EventArgs e)
	{
		plAnh.Enabled = D98373B2.Checked;
	}

	private void E7B95324_Click(object sender, EventArgs e)
	{
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void F1013B29(object sender, EventArgs e)
	{
	}

	private void EA3D6231_Click(object sender, EventArgs e)
	{
	}

	private void F1943384(object sender, EventArgs e)
	{
	}

	private void method_3(object sender, EventArgs e)
	{
		plCommentText.Height = 195;
	}

	private void method_4(object sender, EventArgs e)
	{
		plCommentText.Height = 267;
	}

	private void method_5(object sender, EventArgs e)
	{
		GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng nhập mỗi dòng là 1 nội dung!"));
		txtComment.Focus();
	}

	private void method_6(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHelpNhapComment());
		txtComment.Focus();
	}

	private void txtComment_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void FAB8830A(object sender, EventArgs e)
	{
		GClass24.A83252B5(GClass18.EB2AF72C("Có thể dùng [u] để thay thế tên của người đăng bài!"));
	}

	private void method_7(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_29(new fHuongDanRandom());
	}

	private void method_8(object sender, EventArgs e)
	{
	}

	private void AD191E19(object sender, EventArgs e)
	{
	}

	private void method_9(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment);
	}

	private void FA9674A0(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, 1);
	}

	private void btnHuongDanNhapNoiDung_Click(object sender, EventArgs e)
	{
		if (cbbTuyChonNoiDung.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtComment.Focus();
	}

	private void D4844228(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void DD99702C(object sender, EventArgs e)
	{
		plInteract.Enabled = ED3E4004.Checked;
	}

	protected override void Dispose(bool F0AD83A7)
	{
		if (F0AD83A7 && CAAC0BAE != null)
		{
			CAAC0BAE.Dispose();
		}
		base.Dispose(F0AD83A7);
	}

	private void InitializeComponent()
	{
		CAAC0BAE = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDPhanHoiBinhLuan));
		CCA8A410 = new Bunifu.Framework.UI.BunifuDragControl(CAAC0BAE);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(CAAC0BAE);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E7B95324 = new System.Windows.Forms.Panel();
		F12D5984 = new System.Windows.Forms.CheckBox();
		plCommentText = new System.Windows.Forms.Panel();
		cbbTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		btnHuongDanNhapNoiDung = new System.Windows.Forms.Button();
		E8A725AA = new System.Windows.Forms.Label();
		ckbAutoDeleteComment = new System.Windows.Forms.CheckBox();
		panel3 = new System.Windows.Forms.Panel();
		EC84F91F = new System.Windows.Forms.RadioButton();
		D50C1F81 = new System.Windows.Forms.RadioButton();
		EA3D6231 = new System.Windows.Forms.Label();
		txtComment = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		BF3DC6A6 = new System.Windows.Forms.Label();
		nudSoLuongUidFrom = new System.Windows.Forms.NumericUpDown();
		C21BC815 = new System.Windows.Forms.NumericUpDown();
		label66 = new System.Windows.Forms.Label();
		plAnh = new System.Windows.Forms.Panel();
		txtAnh = new System.Windows.Forms.TextBox();
		AF836418 = new System.Windows.Forms.Label();
		DB2E4D18 = new System.Windows.Forms.RichTextBox();
		D98373B2 = new System.Windows.Forms.CheckBox();
		ckbComment = new System.Windows.Forms.CheckBox();
		F28D0C87 = new System.Windows.Forms.Label();
		ED3E4004 = new System.Windows.Forms.CheckBox();
		nudTimeTo = new System.Windows.Forms.NumericUpDown();
		C02A2327 = new System.Windows.Forms.NumericUpDown();
		BFB244A3 = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label9 = new System.Windows.Forms.Label();
		C81C4EBE = new System.Windows.Forms.Label();
		D891A709 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		plInteract = new System.Windows.Forms.Panel();
		ckbAngry = new System.Windows.Forms.CheckBox();
		F4059A8B = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		ckbCare = new System.Windows.Forms.CheckBox();
		C206C39B = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		F49B671A = new System.Windows.Forms.Panel();
		BD19BFAF = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		F3BE819C = new System.Windows.Forms.Label();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		E7B95324.SuspendLayout();
		plCommentText.SuspendLayout();
		panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)C21BC815).BeginInit();
		plAnh.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)C02A2327).BeginInit();
		((System.ComponentModel.ISupportInitialize)BFB244A3).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		plInteract.SuspendLayout();
		F49B671A.SuspendLayout();
		SuspendLayout();
		CCA8A410.Fixed = true;
		CCA8A410.Horizontal = true;
		CCA8A410.TargetControl = bunifuCustomLabel1;
		CCA8A410.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(665, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Phản hồi bình luận";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(665, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(634, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(E3987620);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		E7B95324.BackColor = System.Drawing.Color.White;
		E7B95324.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E7B95324.Controls.Add(ckbUuTienMbasic);
		E7B95324.Controls.Add(plInteract);
		E7B95324.Controls.Add(F12D5984);
		E7B95324.Controls.Add(plCommentText);
		E7B95324.Controls.Add(BF3DC6A6);
		E7B95324.Controls.Add(nudSoLuongUidFrom);
		E7B95324.Controls.Add(C21BC815);
		E7B95324.Controls.Add(label66);
		E7B95324.Controls.Add(plAnh);
		E7B95324.Controls.Add(DB2E4D18);
		E7B95324.Controls.Add(D98373B2);
		E7B95324.Controls.Add(ckbComment);
		E7B95324.Controls.Add(F28D0C87);
		E7B95324.Controls.Add(ED3E4004);
		E7B95324.Controls.Add(nudTimeTo);
		E7B95324.Controls.Add(C02A2327);
		E7B95324.Controls.Add(BFB244A3);
		E7B95324.Controls.Add(nudDelayFrom);
		E7B95324.Controls.Add(txtTenHanhDong);
		E7B95324.Controls.Add(label9);
		E7B95324.Controls.Add(C81C4EBE);
		E7B95324.Controls.Add(D891A709);
		E7B95324.Controls.Add(label5);
		E7B95324.Controls.Add(label1);
		E7B95324.Controls.Add(btnCancel);
		E7B95324.Controls.Add(btnAdd);
		E7B95324.Controls.Add(bunifuCards1);
		E7B95324.Cursor = System.Windows.Forms.Cursors.Arrow;
		E7B95324.Dock = System.Windows.Forms.DockStyle.Fill;
		E7B95324.Location = new System.Drawing.Point(0, 0);
		E7B95324.Name = "panel1";
		E7B95324.Size = new System.Drawing.Size(668, 502);
		E7B95324.TabIndex = 0;
		E7B95324.Click += new System.EventHandler(E7B95324_Click);
		E7B95324.Paint += new System.Windows.Forms.PaintEventHandler(E7B95324_Paint);
		F12D5984.AutoSize = true;
		F12D5984.Cursor = System.Windows.Forms.Cursors.Hand;
		F12D5984.Location = new System.Drawing.Point(30, 394);
		F12D5984.Name = "ckbTuDongXoaUid";
		F12D5984.Size = new System.Drawing.Size(190, 20);
		F12D5984.TabIndex = 172;
		F12D5984.Text = "Tự động xóa ID đã tương tác";
		F12D5984.UseVisualStyleBackColor = true;
		plCommentText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plCommentText.Controls.Add(cbbTuyChonNoiDung);
		plCommentText.Controls.Add(btnHuongDanNhapNoiDung);
		plCommentText.Controls.Add(E8A725AA);
		plCommentText.Controls.Add(ckbAutoDeleteComment);
		plCommentText.Controls.Add(panel3);
		plCommentText.Controls.Add(EA3D6231);
		plCommentText.Controls.Add(txtComment);
		plCommentText.Controls.Add(lblComment);
		plCommentText.Location = new System.Drawing.Point(321, 163);
		plCommentText.Name = "plCommentText";
		plCommentText.Size = new System.Drawing.Size(312, 219);
		plCommentText.TabIndex = 164;
		cbbTuyChonNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDung.FormattingEnabled = true;
		cbbTuyChonNoiDung.Location = new System.Drawing.Point(70, 169);
		cbbTuyChonNoiDung.Name = "cbbTuyChonNoiDung";
		cbbTuyChonNoiDung.Size = new System.Drawing.Size(203, 24);
		cbbTuyChonNoiDung.TabIndex = 198;
		cbbTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(D4844228);
		btnHuongDanNhapNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnHuongDanNhapNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		btnHuongDanNhapNoiDung.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnHuongDanNhapNoiDung.Location = new System.Drawing.Point(279, 168);
		btnHuongDanNhapNoiDung.Name = "btnHuongDanNhapNoiDung";
		btnHuongDanNhapNoiDung.Size = new System.Drawing.Size(26, 26);
		btnHuongDanNhapNoiDung.TabIndex = 197;
		btnHuongDanNhapNoiDung.Text = "?";
		btnHuongDanNhapNoiDung.UseVisualStyleBackColor = true;
		btnHuongDanNhapNoiDung.Click += new System.EventHandler(btnHuongDanNhapNoiDung_Click);
		E8A725AA.AutoSize = true;
		E8A725AA.Location = new System.Drawing.Point(4, 172);
		E8A725AA.Name = "label8";
		E8A725AA.Size = new System.Drawing.Size(64, 16);
		E8A725AA.TabIndex = 196;
		E8A725AA.Text = "Tùy chọn:";
		ckbAutoDeleteComment.AutoSize = true;
		ckbAutoDeleteComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAutoDeleteComment.Location = new System.Drawing.Point(8, 195);
		ckbAutoDeleteComment.Name = "ckbAutoDeleteComment";
		ckbAutoDeleteComment.Size = new System.Drawing.Size(225, 20);
		ckbAutoDeleteComment.TabIndex = 176;
		ckbAutoDeleteComment.Text = "Tự động xóa nội dung đã bình luận";
		ckbAutoDeleteComment.UseVisualStyleBackColor = true;
		panel3.Controls.Add(EC84F91F);
		panel3.Controls.Add(D50C1F81);
		panel3.Location = new System.Drawing.Point(67, 300);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(200, 43);
		panel3.TabIndex = 43;
		EC84F91F.AutoSize = true;
		EC84F91F.Checked = true;
		EC84F91F.Cursor = System.Windows.Forms.Cursors.Hand;
		EC84F91F.Location = new System.Drawing.Point(3, 2);
		EC84F91F.Name = "rbCommentTheoThuTu";
		EC84F91F.Size = new System.Drawing.Size(201, 20);
		EC84F91F.TabIndex = 3;
		EC84F91F.TabStop = true;
		EC84F91F.Text = "Comment theo thứ tự nội dung";
		EC84F91F.UseVisualStyleBackColor = true;
		EC84F91F.CheckedChanged += new System.EventHandler(F1013B29);
		D50C1F81.AutoSize = true;
		D50C1F81.Cursor = System.Windows.Forms.Cursors.Hand;
		D50C1F81.Location = new System.Drawing.Point(3, 23);
		D50C1F81.Name = "rbCommentNgauNhien";
		D50C1F81.Size = new System.Drawing.Size(200, 20);
		D50C1F81.TabIndex = 3;
		D50C1F81.Text = "Comment ngẫu nhiên nội dung";
		D50C1F81.UseVisualStyleBackColor = true;
		D50C1F81.CheckedChanged += new System.EventHandler(F1943384);
		EA3D6231.AutoSize = true;
		EA3D6231.Location = new System.Drawing.Point(4, 302);
		EA3D6231.Name = "label13";
		EA3D6231.Size = new System.Drawing.Size(64, 16);
		EA3D6231.TabIndex = 2;
		EA3D6231.Text = "Tùy chọn:";
		EA3D6231.Click += new System.EventHandler(EA3D6231_Click);
		txtComment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtComment.Location = new System.Drawing.Point(7, 25);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(298, 137);
		txtComment.TabIndex = 1;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(txtComment_TextChanged);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(3, 5);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 0;
		lblComment.Text = "Nội dung bình luận (0):";
		BF3DC6A6.AutoSize = true;
		BF3DC6A6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BF3DC6A6.Location = new System.Drawing.Point(27, 80);
		BF3DC6A6.Name = "label49";
		BF3DC6A6.Size = new System.Drawing.Size(107, 16);
		BF3DC6A6.TabIndex = 169;
		BF3DC6A6.Text = "Sô\u0301 lươ\u0323ng ID/Nick:";
		nudSoLuongUidFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidFrom.Location = new System.Drawing.Point(134, 78);
		nudSoLuongUidFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidFrom.Name = "nudSoLuongUidFrom";
		nudSoLuongUidFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidFrom.TabIndex = 167;
		nudSoLuongUidFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		C21BC815.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		C21BC815.Location = new System.Drawing.Point(231, 78);
		C21BC815.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		C21BC815.Name = "nudSoLuongUidTo";
		C21BC815.Size = new System.Drawing.Size(56, 23);
		C21BC815.TabIndex = 168;
		C21BC815.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label66.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label66.Location = new System.Drawing.Point(196, 80);
		label66.Name = "label66";
		label66.Size = new System.Drawing.Size(29, 16);
		label66.TabIndex = 171;
		label66.Text = ">";
		label66.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		plAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plAnh.Controls.Add(txtAnh);
		plAnh.Controls.Add(AF836418);
		plAnh.Enabled = false;
		plAnh.Location = new System.Drawing.Point(321, 409);
		plAnh.Name = "plAnh";
		plAnh.Size = new System.Drawing.Size(312, 31);
		plAnh.TabIndex = 166;
		txtAnh.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtAnh.Location = new System.Drawing.Point(91, 3);
		txtAnh.Name = "txtAnh";
		txtAnh.Size = new System.Drawing.Size(216, 23);
		txtAnh.TabIndex = 161;
		AF836418.AutoSize = true;
		AF836418.Location = new System.Drawing.Point(4, 6);
		AF836418.Name = "label12";
		AF836418.Size = new System.Drawing.Size(73, 16);
		AF836418.TabIndex = 160;
		AF836418.Text = "Folder ảnh:";
		DB2E4D18.Location = new System.Drawing.Point(30, 154);
		DB2E4D18.Name = "txtIdPost";
		DB2E4D18.Size = new System.Drawing.Size(257, 234);
		DB2E4D18.TabIndex = 1;
		DB2E4D18.Text = "";
		DB2E4D18.WordWrap = false;
		DB2E4D18.TextChanged += new System.EventHandler(F51D8819);
		D98373B2.AutoSize = true;
		D98373B2.Cursor = System.Windows.Forms.Cursors.Hand;
		D98373B2.Location = new System.Drawing.Point(321, 387);
		D98373B2.Name = "ckbSendAnh";
		D98373B2.Size = new System.Drawing.Size(103, 20);
		D98373B2.TabIndex = 165;
		D98373B2.Text = "Bình luận ảnh";
		D98373B2.UseVisualStyleBackColor = true;
		D98373B2.CheckedChanged += new System.EventHandler(D98373B2_CheckedChanged);
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(321, 141);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(127, 20);
		ckbComment.TabIndex = 163;
		ckbComment.Text = "Bi\u0300nh luâ\u0323n văn bản";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(ckbComment_CheckedChanged);
		F28D0C87.AutoSize = true;
		F28D0C87.Location = new System.Drawing.Point(27, 135);
		F28D0C87.Name = "label2";
		F28D0C87.Size = new System.Drawing.Size(167, 16);
		F28D0C87.TabIndex = 40;
		F28D0C87.Text = "Danh sa\u0301ch ID Comment (0):";
		ED3E4004.AutoSize = true;
		ED3E4004.Cursor = System.Windows.Forms.Cursors.Hand;
		ED3E4004.Location = new System.Drawing.Point(321, 80);
		ED3E4004.Name = "ckbInteract";
		ED3E4004.Size = new System.Drawing.Size(99, 20);
		ED3E4004.TabIndex = 5;
		ED3E4004.Text = "Thả cảm xúc";
		ED3E4004.UseVisualStyleBackColor = true;
		ED3E4004.CheckedChanged += new System.EventHandler(DD99702C);
		nudTimeTo.Location = new System.Drawing.Point(505, 50);
		nudTimeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeTo.Name = "nudTimeTo";
		nudTimeTo.Size = new System.Drawing.Size(51, 23);
		nudTimeTo.TabIndex = 4;
		C02A2327.Location = new System.Drawing.Point(231, 107);
		C02A2327.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		C02A2327.Name = "nudDelayTo";
		C02A2327.Size = new System.Drawing.Size(56, 23);
		C02A2327.TabIndex = 4;
		BFB244A3.Location = new System.Drawing.Point(427, 50);
		BFB244A3.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BFB244A3.Name = "nudTimeFrom";
		BFB244A3.Size = new System.Drawing.Size(51, 23);
		BFB244A3.TabIndex = 3;
		nudDelayFrom.Location = new System.Drawing.Point(134, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		txtTenHanhDong.Location = new System.Drawing.Point(134, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		label9.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(478, 52);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(29, 16);
		label9.TabIndex = 38;
		label9.Text = ">";
		label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C81C4EBE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C81C4EBE.Location = new System.Drawing.Point(196, 109);
		C81C4EBE.Name = "label7";
		C81C4EBE.Size = new System.Drawing.Size(29, 16);
		C81C4EBE.TabIndex = 38;
		C81C4EBE.Text = ">";
		C81C4EBE.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D891A709.AutoSize = true;
		D891A709.Location = new System.Drawing.Point(318, 52);
		D891A709.Name = "label3";
		D891A709.Size = new System.Drawing.Size(103, 16);
		D891A709.TabIndex = 34;
		D891A709.Text = "Xem bài viết (s):";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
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
		btnCancel.Location = new System.Drawing.Point(321, 457);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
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
		btnAdd.Location = new System.Drawing.Point(214, 457);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(665, 37);
		bunifuCards1.TabIndex = 28;
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(ckbAngry);
		plInteract.Controls.Add(F4059A8B);
		plInteract.Controls.Add(ckbWow);
		plInteract.Controls.Add(ckbHaha);
		plInteract.Controls.Add(ckbCare);
		plInteract.Controls.Add(C206C39B);
		plInteract.Controls.Add(ckbLike);
		plInteract.Controls.Add(F49B671A);
		plInteract.Controls.Add(F3BE819C);
		plInteract.Location = new System.Drawing.Point(321, 102);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(312, 33);
		plInteract.TabIndex = 184;
		ckbAngry.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAngry.Image = B912121A.DBAE2110;
		ckbAngry.Location = new System.Drawing.Point(266, 1);
		ckbAngry.Name = "ckbAngry";
		ckbAngry.Size = new System.Drawing.Size(40, 30);
		ckbAngry.TabIndex = 179;
		ckbAngry.Tag = "Angry";
		ckbAngry.UseVisualStyleBackColor = true;
		F4059A8B.Cursor = System.Windows.Forms.Cursors.Hand;
		F4059A8B.Image = B912121A.Bitmap_174;
		F4059A8B.Location = new System.Drawing.Point(222, 1);
		F4059A8B.Name = "ckbSad";
		F4059A8B.Size = new System.Drawing.Size(40, 30);
		F4059A8B.TabIndex = 178;
		F4059A8B.Tag = "Sad";
		F4059A8B.UseVisualStyleBackColor = true;
		ckbWow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWow.Image = B912121A.A10FE43A;
		ckbWow.Location = new System.Drawing.Point(178, 1);
		ckbWow.Name = "ckbWow";
		ckbWow.Size = new System.Drawing.Size(40, 30);
		ckbWow.TabIndex = 177;
		ckbWow.Tag = "Wow";
		ckbWow.UseVisualStyleBackColor = true;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Image = B912121A.Bitmap_37;
		ckbHaha.Location = new System.Drawing.Point(134, 1);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(40, 30);
		ckbHaha.TabIndex = 176;
		ckbHaha.Tag = "Haha";
		ckbHaha.UseVisualStyleBackColor = true;
		ckbCare.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCare.Image = B912121A.Bitmap_12;
		ckbCare.Location = new System.Drawing.Point(90, 1);
		ckbCare.Name = "ckbCare";
		ckbCare.Size = new System.Drawing.Size(40, 30);
		ckbCare.TabIndex = 175;
		ckbCare.Tag = "Care";
		ckbCare.UseVisualStyleBackColor = true;
		C206C39B.Cursor = System.Windows.Forms.Cursors.Hand;
		C206C39B.Image = B912121A.F739D11D;
		C206C39B.Location = new System.Drawing.Point(46, 1);
		C206C39B.Name = "ckbLove";
		C206C39B.Size = new System.Drawing.Size(40, 30);
		C206C39B.TabIndex = 174;
		C206C39B.Tag = "Love";
		C206C39B.UseVisualStyleBackColor = true;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Image = B912121A.Bitmap_158;
		ckbLike.Location = new System.Drawing.Point(2, 1);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(40, 30);
		ckbLike.TabIndex = 173;
		ckbLike.Tag = "Like";
		ckbLike.UseVisualStyleBackColor = true;
		F49B671A.Controls.Add(BD19BFAF);
		F49B671A.Controls.Add(radioButton4);
		F49B671A.Location = new System.Drawing.Point(67, 300);
		F49B671A.Name = "panel7";
		F49B671A.Size = new System.Drawing.Size(200, 43);
		F49B671A.TabIndex = 43;
		BD19BFAF.AutoSize = true;
		BD19BFAF.Checked = true;
		BD19BFAF.Cursor = System.Windows.Forms.Cursors.Hand;
		BD19BFAF.Location = new System.Drawing.Point(3, 2);
		BD19BFAF.Name = "radioButton3";
		BD19BFAF.Size = new System.Drawing.Size(201, 20);
		BD19BFAF.TabIndex = 3;
		BD19BFAF.TabStop = true;
		BD19BFAF.Text = "Comment theo thứ tự nội dung";
		BD19BFAF.UseVisualStyleBackColor = true;
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Location = new System.Drawing.Point(3, 23);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(200, 20);
		radioButton4.TabIndex = 3;
		radioButton4.Text = "Comment ngẫu nhiên nội dung";
		radioButton4.UseVisualStyleBackColor = true;
		F3BE819C.AutoSize = true;
		F3BE819C.Location = new System.Drawing.Point(4, 302);
		F3BE819C.Name = "label26";
		F3BE819C.Size = new System.Drawing.Size(64, 16);
		F3BE819C.TabIndex = 2;
		F3BE819C.Text = "Tùy chọn:";
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(30, 420);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 185;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(668, 502);
		base.Controls.Add(E7B95324);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDPhanHoiBinhLuan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDPhanHoiBinhLuan_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		E7B95324.ResumeLayout(false);
		E7B95324.PerformLayout();
		plCommentText.ResumeLayout(false);
		plCommentText.PerformLayout();
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)C21BC815).EndInit();
		plAnh.ResumeLayout(false);
		plAnh.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)C02A2327).EndInit();
		((System.ComponentModel.ISupportInitialize)BFB244A3).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		F49B671A.ResumeLayout(false);
		F49B671A.PerformLayout();
		ResumeLayout(false);
	}
}
