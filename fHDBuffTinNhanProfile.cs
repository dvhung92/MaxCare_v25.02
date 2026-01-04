using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBuffTinNhanProfile : Form
{
	internal ucTuongTacProfile ucTuongTacProfile_0;

	internal GClass8 gclass8_0;

	internal string F00C2F29;

	internal string B993772E;

	internal string string_0;

	internal int E88E6C0C;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl CA331114;

	internal Panel panel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal TextBox txtTenHanhDong;

	internal Label label7;

	internal Label FCB7328C;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards AAAD0AA1;

	internal Panel B1B9EE3C;

	internal Button E027D429;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel A629942E;

	internal Label lblNoiDung;

	internal CheckBox ckbNhanTinVanBan;

	internal Label label49;

	internal NumericUpDown nudSoLuongUidFrom;

	internal NumericUpDown nudSoLuongUidTo;

	internal Label label66;

	internal RichTextBox txtUid;

	internal Panel C6AEA52B;

	internal CheckBox DF22AA11;

	internal CheckBox ckbTuDongXoaUid;

	internal ToolTip toolTip_0;

	internal Label label3;

	internal Label AF9C541E;

	internal NumericUpDown nudSoLuongAnhFrom;

	internal NumericUpDown nudSoLuongAnhTo;

	internal Label A9152205;

	internal Panel B59F7224;

	internal CheckBox D6BEE72C;

	internal Label label10;

	internal TextBox txtAnh;

	internal RichTextBox txtNoiDung;

	internal ComboBox cbbTuyChonNoiDung;

	internal Button B3305813;

	internal ComboBox cbbDoiTuongNhanTin;

	internal Label B02646AC;

	internal Panel plUid;

	internal Label F4A3D999;

	internal ComboBox cbbTuongTac;

	internal LinkLabel lblTuongTacNhom;

	internal CheckBox F4B1880E;

	public fHDBuffTinNhanProfile(string F886F637, int int_0 = 0, string C70B419A = "")
	{
		InitializeComponent();
		bool_0 = false;
		F00C2F29 = F886F637;
		string_0 = C70B419A;
		E88E6C0C = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Nhắn tin";
		Class144.smethod_6(text, text2);
		string string_ = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			B993772E = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(C70B419A);
			string_ = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_, bool_0: true);
		GClass18.smethod_3(this);
		ucTuongTacProfile_0 = new ucTuongTacProfile(gclass8_0)
		{
			Visible = false
		};
		base.Controls.Add(ucTuongTacProfile_0);
		ucTuongTacProfile_0.smethod_0(F1890EB7: true);
	}

	private void fHDBuffTinNhanProfile_Load(object sender, EventArgs e)
	{
		AD084D31();
		method_0();
		method_1();
		try
		{
			nudSoLuongUidFrom.Value = gclass8_0.method_4("nudSoLuongUidFrom", 1);
			nudSoLuongUidTo.Value = gclass8_0.method_4("nudSoLuongUidTo", 1);
			nudSoLuongAnhFrom.Value = gclass8_0.method_4("nudSoLuongAnhFrom", 1);
			nudSoLuongAnhTo.Value = gclass8_0.method_4("nudSoLuongAnhTo", 1);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			txtUid.Text = gclass8_0.method_1("txtUid");
			ckbNhanTinVanBan.Checked = gclass8_0.method_5("ckbNhanTinVanBan");
			txtNoiDung.Text = gclass8_0.method_1("txtNoiDung");
			F4B1880E.Checked = gclass8_0.method_5("ckbAutoDeleteComment");
			DF22AA11.Checked = gclass8_0.method_5("ckbSendAnh");
			txtAnh.Text = gclass8_0.method_1("txtAnh");
			D6BEE72C.Checked = gclass8_0.method_5("ckbTuongTacKhiNhanTin");
			cbbTuongTac.SelectedIndex = gclass8_0.method_4("typeTuongTacKhiNhanTin");
			ckbTuDongXoaUid.Checked = gclass8_0.method_5("ckbTuDongXoaUid");
			cbbTuyChonNoiDung.SelectedIndex = gclass8_0.method_4("typeNganCach");
			cbbDoiTuongNhanTin.SelectedValue = gclass8_0.method_1("typeDoiTuong", "0");
		}
		catch
		{
		}
		E23D3597();
	}

	private void AD084D31()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "UID chỉ định");
		dictionary.Add("1", "Ngẫu nhiên danh sách bạn");
		dictionary.Add("5", "Ngẫu nhiên trong hộp thư");
		dictionary.Add("4", "Tin nhắn Chờ");
		dictionary.Add("3", "Tin nhắn Spam");
		GClass6.smethod_22(cbbDoiTuongNhanTin, dictionary);
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(cbbTuyChonNoiDung, list_);
	}

	private void method_1()
	{
		List<string> list_ = new List<string> { "Tương ta\u0301c trươ\u0301c khi nhă\u0301n tin", "Tương ta\u0301c sau khi nhă\u0301n tin" };
		GClass6.D1088987(cbbTuongTac, list_);
	}

	private void D4810208(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		gclass8_0.method_6("nudSoLuongUidFrom", nudSoLuongUidFrom.Value);
		gclass8_0.method_6("nudSoLuongUidTo", nudSoLuongUidTo.Value);
		gclass8_0.method_6("nudSoLuongAnhFrom", nudSoLuongAnhFrom.Value);
		gclass8_0.method_6("nudSoLuongAnhTo", nudSoLuongAnhTo.Value);
		gclass8_0.method_6("nudDelayFrom", nudDelayFrom.Value);
		gclass8_0.method_6("nudDelayTo", nudDelayTo.Value);
		gclass8_0.method_6("txtUid", txtUid.Text.Trim());
		gclass8_0.method_6("ckbNhanTinVanBan", ckbNhanTinVanBan.Checked);
		gclass8_0.method_6("txtNoiDung", txtNoiDung.Text.Trim());
		gclass8_0.method_6("ckbAutoDeleteComment", F4B1880E.Checked);
		gclass8_0.method_6("ckbSendAnh", DF22AA11.Checked);
		gclass8_0.method_6("txtAnh", txtAnh.Text.Trim());
		gclass8_0.method_6("ckbTuDongXoaUid", ckbTuDongXoaUid.Checked);
		gclass8_0.method_6("ckbTuongTacKhiNhanTin", D6BEE72C.Checked);
		gclass8_0.method_6("typeTuongTacKhiNhanTin", cbbTuongTac.SelectedIndex);
		gclass8_0.method_6("typeNganCach", cbbTuyChonNoiDung.SelectedIndex);
		gclass8_0.method_6("typeDoiTuong", cbbDoiTuongNhanTin.SelectedValue);
		string text2 = gclass8_0.method_10();
		if (E88E6C0C == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(F00C2F29, text, B993772E, text2))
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
			if (Class144.smethod_11(string_0, text, text2))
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

	private void D9046385(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void E23D3597()
	{
		method_2(null, null);
		F911FE26(null, null);
		D6BEE72C_CheckedChanged(null, null);
		cbbDoiTuongNhanTin_SelectedIndexChanged(null, null);
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void F911FE26(object sender, EventArgs e)
	{
		A629942E.Enabled = ckbNhanTinVanBan.Checked;
	}

	private void ADA9B619(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, F4A3D999);
	}

	private void DF22AA11_CheckedChanged(object sender, EventArgs e)
	{
		C6AEA52B.Enabled = DF22AA11.Checked;
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void D6BEE72C_CheckedChanged(object sender, EventArgs e)
	{
		B59F7224.Enabled = D6BEE72C.Checked;
	}

	private void B3305813_Click(object sender, EventArgs e)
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
		GClass6.D39C10A0(txtNoiDung, lblNoiDung, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void txtNoiDung_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtNoiDung, lblNoiDung, cbbTuyChonNoiDung.SelectedIndex);
	}

	private void cbbDoiTuongNhanTin_SelectedIndexChanged(object sender, EventArgs e)
	{
		plUid.Enabled = cbbDoiTuongNhanTin.SelectedValue.ToString() == "0";
		if (new List<string> { "0", "1", "2" }.Contains(cbbDoiTuongNhanTin.SelectedValue.ToString()))
		{
			D6BEE72C.Enabled = true;
			return;
		}
		D6BEE72C.Enabled = false;
		D6BEE72C.Checked = false;
	}

	private void A09F098C(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_23(ucTuongTacProfile_0, this);
	}

	private void cbbTuongTac_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool E40A0609)
	{
		if (E40A0609 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(E40A0609);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDBuffTinNhanProfile));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		CA331114 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		B1B9EE3C = new System.Windows.Forms.Panel();
		E027D429 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		plUid = new System.Windows.Forms.Panel();
		F4A3D999 = new System.Windows.Forms.Label();
		txtUid = new System.Windows.Forms.RichTextBox();
		ckbTuDongXoaUid = new System.Windows.Forms.CheckBox();
		cbbDoiTuongNhanTin = new System.Windows.Forms.ComboBox();
		B02646AC = new System.Windows.Forms.Label();
		B59F7224 = new System.Windows.Forms.Panel();
		lblTuongTacNhom = new System.Windows.Forms.LinkLabel();
		cbbTuongTac = new System.Windows.Forms.ComboBox();
		A629942E = new System.Windows.Forms.Panel();
		F4B1880E = new System.Windows.Forms.CheckBox();
		cbbTuyChonNoiDung = new System.Windows.Forms.ComboBox();
		B3305813 = new System.Windows.Forms.Button();
		txtNoiDung = new System.Windows.Forms.RichTextBox();
		A9152205 = new System.Windows.Forms.Label();
		lblNoiDung = new System.Windows.Forms.Label();
		C6AEA52B = new System.Windows.Forms.Panel();
		AF9C541E = new System.Windows.Forms.Label();
		nudSoLuongAnhFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongAnhTo = new System.Windows.Forms.NumericUpDown();
		label10 = new System.Windows.Forms.Label();
		txtAnh = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		DF22AA11 = new System.Windows.Forms.CheckBox();
		label49 = new System.Windows.Forms.Label();
		nudSoLuongUidFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongUidTo = new System.Windows.Forms.NumericUpDown();
		label66 = new System.Windows.Forms.Label();
		D6BEE72C = new System.Windows.Forms.CheckBox();
		ckbNhanTinVanBan = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label7 = new System.Windows.Forms.Label();
		FCB7328C = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		AAAD0AA1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		B1B9EE3C.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plUid.SuspendLayout();
		B59F7224.SuspendLayout();
		A629942E.SuspendLayout();
		C6AEA52B.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		AAAD0AA1.SuspendLayout();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(638, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Nhắn tin";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CA331114.Fixed = true;
		CA331114.Horizontal = true;
		CA331114.TargetControl = B1B9EE3C;
		CA331114.Vertical = true;
		B1B9EE3C.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B1B9EE3C.BackColor = System.Drawing.Color.White;
		B1B9EE3C.Controls.Add(E027D429);
		B1B9EE3C.Controls.Add(pictureBox1);
		B1B9EE3C.Controls.Add(bunifuCustomLabel1);
		B1B9EE3C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B1B9EE3C.Location = new System.Drawing.Point(0, 3);
		B1B9EE3C.Name = "pnlHeader";
		B1B9EE3C.Size = new System.Drawing.Size(638, 31);
		B1B9EE3C.TabIndex = 9;
		E027D429.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E027D429.Cursor = System.Windows.Forms.Cursors.Hand;
		E027D429.FlatAppearance.BorderSize = 0;
		E027D429.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E027D429.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E027D429.ForeColor = System.Drawing.Color.White;
		E027D429.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		E027D429.Location = new System.Drawing.Point(607, 1);
		E027D429.Name = "button1";
		E027D429.Size = new System.Drawing.Size(30, 30);
		E027D429.TabIndex = 77;
		E027D429.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E027D429.UseVisualStyleBackColor = true;
		E027D429.Click += new System.EventHandler(D4810208);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(plUid);
		panel1.Controls.Add(cbbDoiTuongNhanTin);
		panel1.Controls.Add(B02646AC);
		panel1.Controls.Add(B59F7224);
		panel1.Controls.Add(A629942E);
		panel1.Controls.Add(C6AEA52B);
		panel1.Controls.Add(DF22AA11);
		panel1.Controls.Add(label49);
		panel1.Controls.Add(nudSoLuongUidFrom);
		panel1.Controls.Add(nudSoLuongUidTo);
		panel1.Controls.Add(label66);
		panel1.Controls.Add(D6BEE72C);
		panel1.Controls.Add(ckbNhanTinVanBan);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(FCB7328C);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(AAAD0AA1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(641, 495);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(D9046385);
		plUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plUid.Controls.Add(F4A3D999);
		plUid.Controls.Add(txtUid);
		plUid.Controls.Add(ckbTuDongXoaUid);
		plUid.Location = new System.Drawing.Point(30, 167);
		plUid.Name = "plUid";
		plUid.Size = new System.Drawing.Size(265, 209);
		plUid.TabIndex = 194;
		F4A3D999.AutoSize = true;
		F4A3D999.Location = new System.Drawing.Point(0, 3);
		F4A3D999.Name = "lblUid";
		F4A3D999.Size = new System.Drawing.Size(114, 16);
		F4A3D999.TabIndex = 0;
		F4A3D999.Text = "Danh sách Uid (0):";
		txtUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUid.Location = new System.Drawing.Point(3, 22);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(257, 160);
		txtUid.TabIndex = 117;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(ADA9B619);
		ckbTuDongXoaUid.AutoSize = true;
		ckbTuDongXoaUid.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongXoaUid.Location = new System.Drawing.Point(3, 184);
		ckbTuDongXoaUid.Name = "ckbTuDongXoaUid";
		ckbTuDongXoaUid.Size = new System.Drawing.Size(188, 20);
		ckbTuDongXoaUid.TabIndex = 8;
		ckbTuDongXoaUid.Text = "Tự động xóa Uid đã nhắn tin";
		ckbTuDongXoaUid.UseVisualStyleBackColor = true;
		cbbDoiTuongNhanTin.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDoiTuongNhanTin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDoiTuongNhanTin.DropDownWidth = 200;
		cbbDoiTuongNhanTin.FormattingEnabled = true;
		cbbDoiTuongNhanTin.Location = new System.Drawing.Point(131, 137);
		cbbDoiTuongNhanTin.Name = "cbbDoiTuongNhanTin";
		cbbDoiTuongNhanTin.Size = new System.Drawing.Size(164, 24);
		cbbDoiTuongNhanTin.TabIndex = 193;
		cbbDoiTuongNhanTin.SelectedIndexChanged += new System.EventHandler(cbbDoiTuongNhanTin_SelectedIndexChanged);
		B02646AC.AutoSize = true;
		B02646AC.Location = new System.Drawing.Point(27, 140);
		B02646AC.Name = "label2";
		B02646AC.Size = new System.Drawing.Size(64, 16);
		B02646AC.TabIndex = 192;
		B02646AC.Text = "Tùy chọn:";
		B59F7224.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B59F7224.Controls.Add(lblTuongTacNhom);
		B59F7224.Controls.Add(cbbTuongTac);
		B59F7224.Enabled = false;
		B59F7224.Location = new System.Drawing.Point(30, 403);
		B59F7224.Name = "plTuongTacTruocKhiNhanTin";
		B59F7224.Size = new System.Drawing.Size(265, 32);
		B59F7224.TabIndex = 163;
		lblTuongTacNhom.AutoSize = true;
		lblTuongTacNhom.Cursor = System.Windows.Forms.Cursors.Hand;
		lblTuongTacNhom.Location = new System.Drawing.Point(212, 6);
		lblTuongTacNhom.Name = "lblTuongTacNhom";
		lblTuongTacNhom.Size = new System.Drawing.Size(47, 16);
		lblTuongTacNhom.TabIndex = 184;
		lblTuongTacNhom.TabStop = true;
		lblTuongTacNhom.Text = "Cài đặt";
		lblTuongTacNhom.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(A09F098C);
		cbbTuongTac.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuongTac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuongTac.FormattingEnabled = true;
		cbbTuongTac.Location = new System.Drawing.Point(3, 3);
		cbbTuongTac.Name = "cbbTuongTac";
		cbbTuongTac.Size = new System.Drawing.Size(203, 24);
		cbbTuongTac.TabIndex = 107;
		cbbTuongTac.SelectedIndexChanged += new System.EventHandler(cbbTuongTac_SelectedIndexChanged);
		A629942E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		A629942E.Controls.Add(F4B1880E);
		A629942E.Controls.Add(cbbTuyChonNoiDung);
		A629942E.Controls.Add(B3305813);
		A629942E.Controls.Add(txtNoiDung);
		A629942E.Controls.Add(A9152205);
		A629942E.Controls.Add(lblNoiDung);
		A629942E.Location = new System.Drawing.Point(328, 73);
		A629942E.Name = "plComment";
		A629942E.Size = new System.Drawing.Size(281, 274);
		A629942E.TabIndex = 10;
		F4B1880E.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F4B1880E.AutoSize = true;
		F4B1880E.Cursor = System.Windows.Forms.Cursors.Hand;
		F4B1880E.Location = new System.Drawing.Point(5, 248);
		F4B1880E.Name = "ckbAutoDeleteComment";
		F4B1880E.Size = new System.Drawing.Size(169, 20);
		F4B1880E.TabIndex = 198;
		F4B1880E.Text = "Xóa nội dung đã sư\u0309 du\u0323ng";
		F4B1880E.UseVisualStyleBackColor = true;
		cbbTuyChonNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		cbbTuyChonNoiDung.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTuyChonNoiDung.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTuyChonNoiDung.FormattingEnabled = true;
		cbbTuyChonNoiDung.Location = new System.Drawing.Point(68, 219);
		cbbTuyChonNoiDung.Name = "cbbTuyChonNoiDung";
		cbbTuyChonNoiDung.Size = new System.Drawing.Size(174, 24);
		cbbTuyChonNoiDung.TabIndex = 197;
		cbbTuyChonNoiDung.SelectedIndexChanged += new System.EventHandler(cbbTuyChonNoiDung_SelectedIndexChanged);
		B3305813.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		B3305813.Cursor = System.Windows.Forms.Cursors.Hand;
		B3305813.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B3305813.Location = new System.Drawing.Point(248, 218);
		B3305813.Name = "btnHuongDanNhapNoiDung";
		B3305813.Size = new System.Drawing.Size(26, 26);
		B3305813.TabIndex = 196;
		B3305813.Text = "?";
		B3305813.UseVisualStyleBackColor = true;
		B3305813.Click += new System.EventHandler(B3305813_Click);
		txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		txtNoiDung.Location = new System.Drawing.Point(6, 23);
		txtNoiDung.Name = "txtNoiDung";
		txtNoiDung.Size = new System.Drawing.Size(269, 190);
		txtNoiDung.TabIndex = 165;
		txtNoiDung.Text = "";
		txtNoiDung.WordWrap = false;
		txtNoiDung.TextChanged += new System.EventHandler(txtNoiDung_TextChanged);
		A9152205.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A9152205.AutoSize = true;
		A9152205.Location = new System.Drawing.Point(2, 222);
		A9152205.Name = "label11";
		A9152205.Size = new System.Drawing.Size(64, 16);
		A9152205.TabIndex = 8;
		A9152205.Text = "Tùy chọn:";
		lblNoiDung.AutoSize = true;
		lblNoiDung.Location = new System.Drawing.Point(2, 4);
		lblNoiDung.Name = "lblNoiDung";
		lblNoiDung.Size = new System.Drawing.Size(133, 16);
		lblNoiDung.TabIndex = 0;
		lblNoiDung.Text = "Nội dung tin nhắn (0):";
		C6AEA52B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C6AEA52B.Controls.Add(AF9C541E);
		C6AEA52B.Controls.Add(nudSoLuongAnhFrom);
		C6AEA52B.Controls.Add(nudSoLuongAnhTo);
		C6AEA52B.Controls.Add(label10);
		C6AEA52B.Controls.Add(txtAnh);
		C6AEA52B.Controls.Add(label3);
		C6AEA52B.Enabled = false;
		C6AEA52B.Location = new System.Drawing.Point(328, 375);
		C6AEA52B.Name = "plAnh";
		C6AEA52B.Size = new System.Drawing.Size(281, 61);
		C6AEA52B.TabIndex = 162;
		AF9C541E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AF9C541E.Location = new System.Drawing.Point(152, 34);
		AF9C541E.Name = "label9";
		AF9C541E.Size = new System.Drawing.Size(29, 16);
		AF9C541E.TabIndex = 38;
		AF9C541E.Text = ">";
		AF9C541E.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		nudSoLuongAnhFrom.Location = new System.Drawing.Point(106, 32);
		nudSoLuongAnhFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhFrom.Name = "nudSoLuongAnhFrom";
		nudSoLuongAnhFrom.Size = new System.Drawing.Size(43, 23);
		nudSoLuongAnhFrom.TabIndex = 5;
		nudSoLuongAnhTo.Location = new System.Drawing.Point(183, 32);
		nudSoLuongAnhTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongAnhTo.Name = "nudSoLuongAnhTo";
		nudSoLuongAnhTo.Size = new System.Drawing.Size(43, 23);
		nudSoLuongAnhTo.TabIndex = 6;
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(3, 7);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(73, 16);
		label10.TabIndex = 159;
		label10.Text = "Folder ảnh:";
		txtAnh.Location = new System.Drawing.Point(106, 4);
		txtAnh.Name = "txtAnh";
		txtAnh.Size = new System.Drawing.Size(169, 23);
		txtAnh.TabIndex = 158;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(3, 34);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(103, 16);
		label3.TabIndex = 34;
		label3.Text = "Số ảnh/tin nhắn:";
		DF22AA11.AutoSize = true;
		DF22AA11.Cursor = System.Windows.Forms.Cursors.Hand;
		DF22AA11.Location = new System.Drawing.Point(328, 353);
		DF22AA11.Name = "ckbSendAnh";
		DF22AA11.Size = new System.Drawing.Size(70, 20);
		DF22AA11.TabIndex = 161;
		DF22AA11.Text = "Gửi ảnh";
		DF22AA11.UseVisualStyleBackColor = true;
		DF22AA11.CheckedChanged += new System.EventHandler(DF22AA11_CheckedChanged);
		label49.AutoSize = true;
		label49.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label49.Location = new System.Drawing.Point(27, 81);
		label49.Name = "label49";
		label49.Size = new System.Drawing.Size(85, 16);
		label49.TabIndex = 92;
		label49.Text = "Sô\u0301 lươ\u0323ng Uid:";
		toolTip_0.SetToolTip(label49, "Mỗi tài khoản chỉ nhắn tin được tối đa 50 người tại 1 thời điểm!");
		nudSoLuongUidFrom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidFrom.Location = new System.Drawing.Point(131, 79);
		nudSoLuongUidFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidFrom.Name = "nudSoLuongUidFrom";
		nudSoLuongUidFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidFrom.TabIndex = 1;
		nudSoLuongUidFrom.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		nudSoLuongUidTo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		nudSoLuongUidTo.Location = new System.Drawing.Point(239, 79);
		nudSoLuongUidTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudSoLuongUidTo.Name = "nudSoLuongUidTo";
		nudSoLuongUidTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongUidTo.TabIndex = 2;
		nudSoLuongUidTo.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		label66.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label66.Location = new System.Drawing.Point(199, 81);
		label66.Name = "label66";
		label66.Size = new System.Drawing.Size(29, 16);
		label66.TabIndex = 105;
		label66.Text = ">";
		label66.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D6BEE72C.AutoSize = true;
		D6BEE72C.Cursor = System.Windows.Forms.Cursors.Hand;
		D6BEE72C.Location = new System.Drawing.Point(30, 380);
		D6BEE72C.Name = "ckbTuongTacKhiNhanTin";
		D6BEE72C.Size = new System.Drawing.Size(154, 20);
		D6BEE72C.TabIndex = 9;
		D6BEE72C.Text = "Tương tác khi nhắn tin";
		D6BEE72C.UseVisualStyleBackColor = true;
		D6BEE72C.CheckedChanged += new System.EventHandler(D6BEE72C_CheckedChanged);
		ckbNhanTinVanBan.AutoSize = true;
		ckbNhanTinVanBan.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbNhanTinVanBan.Location = new System.Drawing.Point(328, 51);
		ckbNhanTinVanBan.Name = "ckbNhanTinVanBan";
		ckbNhanTinVanBan.Size = new System.Drawing.Size(122, 20);
		ckbNhanTinVanBan.TabIndex = 9;
		ckbNhanTinVanBan.Text = "Nhắn tin văn bản";
		ckbNhanTinVanBan.UseVisualStyleBackColor = true;
		ckbNhanTinVanBan.CheckedChanged += new System.EventHandler(F911FE26);
		nudDelayTo.Location = new System.Drawing.Point(239, 108);
		nudDelayTo.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 6;
		nudDelayFrom.Location = new System.Drawing.Point(131, 108);
		nudDelayFrom.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 5;
		txtTenHanhDong.Location = new System.Drawing.Point(131, 50);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(164, 23);
		txtTenHanhDong.TabIndex = 0;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(199, 110);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 38;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FCB7328C.AutoSize = true;
		FCB7328C.Location = new System.Drawing.Point(27, 110);
		FCB7328C.Name = "label5";
		FCB7328C.Size = new System.Drawing.Size(87, 16);
		FCB7328C.TabIndex = 34;
		FCB7328C.Text = "Gia\u0303n ca\u0301ch (s):";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 53);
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
		btnCancel.Location = new System.Drawing.Point(319, 453);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 12;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(212, 453);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 11;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		AAAD0AA1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AAAD0AA1.BackColor = System.Drawing.Color.White;
		AAAD0AA1.BorderRadius = 0;
		AAAD0AA1.BottomSahddow = true;
		AAAD0AA1.color = System.Drawing.Color.DarkViolet;
		AAAD0AA1.Controls.Add(B1B9EE3C);
		AAAD0AA1.LeftSahddow = false;
		AAAD0AA1.Location = new System.Drawing.Point(1, 0);
		AAAD0AA1.Name = "bunifuCards1";
		AAAD0AA1.RightSahddow = true;
		AAAD0AA1.ShadowDepth = 20;
		AAAD0AA1.Size = new System.Drawing.Size(638, 37);
		AAAD0AA1.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 20000;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ToolTipTitle = "Chú ý";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(641, 495);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBuffTinNhanProfile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDBuffTinNhanProfile_Load);
		B1B9EE3C.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plUid.ResumeLayout(false);
		plUid.PerformLayout();
		B59F7224.ResumeLayout(false);
		B59F7224.PerformLayout();
		A629942E.ResumeLayout(false);
		A629942E.PerformLayout();
		C6AEA52B.ResumeLayout(false);
		C6AEA52B.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongAnhTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongUidTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		AAAD0AA1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
