using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDRoiNhom : Form
{
	internal GClass8 BC82EE89;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int FA1B16A6;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl EF826685;

	internal BunifuDragControl E104210C;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown B3B91D33;

	internal TextBox B5A262A3;

	internal Label label3;

	internal Label label4;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards CAAE8621;

	internal Panel D43FA59D;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label C38EFC0F;

	internal Label label5;

	internal Label E391F00F;

	internal Panel AB0076BD;

	internal Label label10;

	internal Label lblTuKhoa;

	internal Panel plDieuKienTuKhoa;

	internal CheckBox CFB8C680;

	internal CheckBox ckbDieuKienThanhVien;

	internal NumericUpDown nudThanhVienToiDa;

	internal RichTextBox D71E5B25;

	internal Label lblIDNhomGiuLai;

	internal Panel BB9946AF;

	internal Label lblIdNhomRoi;

	internal Label CBB34E08;

	internal CheckBox ckbDieuKienID;

	internal RichTextBox txtTuKhoa;

	internal RichTextBox E2A0C30F;

	internal ComboBox cbbTypeRoiNhom;

	public fHDRoiNhom(string B8A91FB9, int int_0 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = B8A91FB9;
		string_2 = string_3;
		FA1B16A6 = int_0;
		string text = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDRoiNhom");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			B5A262A3.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			B5A262A3.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		BC82EE89 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(label2);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(label4);
		GClass18.smethod_0(label5);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(C38EFC0F);
		GClass18.smethod_0(E391F00F);
		GClass18.smethod_0(ckbDieuKienThanhVien);
		GClass18.smethod_0(CFB8C680);
		GClass18.smethod_0(lblTuKhoa);
		GClass18.smethod_0(label10);
		GClass18.smethod_0(lblIDNhomGiuLai);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void fHDRoiNhom_Load(object sender, EventArgs e)
	{
		method_1();
		try
		{
			B3B91D33.Value = BC82EE89.method_4("nudSoLuongFrom", 1);
			nudSoLuongTo.Value = BC82EE89.method_4("nudSoLuongTo", 1);
			nudDelayFrom.Value = BC82EE89.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = BC82EE89.method_4("nudDelayTo", 5);
			cbbTypeRoiNhom.SelectedIndex = BC82EE89.method_4("typeRoiNhom");
			ckbDieuKienThanhVien.Checked = BC82EE89.method_5("ckbDieuKienThanhVien");
			nudThanhVienToiDa.Value = BC82EE89.method_4("nudThanhVienToiDa");
			CFB8C680.Checked = BC82EE89.method_5("ckbDieuKienTuKhoa");
			txtTuKhoa.Text = BC82EE89.method_1("txtTuKhoa");
			D71E5B25.Text = BC82EE89.method_1("txtIDNhomGiuLai");
			ckbDieuKienID.Checked = BC82EE89.method_5("ckbDieuKienID");
			E2A0C30F.Text = BC82EE89.method_1("txtIdNhomRoi");
		}
		catch
		{
		}
		method_2();
	}

	private void method_1()
	{
		List<string> list_ = new List<string> { "Ngẫu nhiên danh sách nhóm", "Rời nhóm kiểm duyệt bài viết", "Rời nhóm theo điều kiện" };
		GClass6.D1088987(cbbTypeRoiNhom, list_);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FA31D737(object sender, EventArgs e)
	{
		string text = B5A262A3.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (cbbTypeRoiNhom.SelectedIndex == 2)
		{
			if (!ckbDieuKienThanhVien.Checked && !CFB8C680.Checked && !ckbDieuKienID.Checked)
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n i\u0301t nhâ\u0301t mô\u0323t điê\u0300u kiê\u0323n rơ\u0300i nho\u0301m!", 3);
				return;
			}
			if (CFB8C680.Checked)
			{
				List<string> list_ = txtTuKhoa.Lines.ToList();
				list_ = GClass6.smethod_31(list_);
				if (list_.Count == 0)
				{
					GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sa\u0301ch tư\u0300 kho\u0301a!", 3);
					return;
				}
			}
			else if (ckbDieuKienID.Checked)
			{
				List<string> list_2 = E2A0C30F.Lines.ToList();
				list_2 = GClass6.smethod_31(list_2);
				if (list_2.Count == 0)
				{
					GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sa\u0301ch nhóm cần rời!", 3);
					return;
				}
			}
		}
		BC82EE89.method_6("nudSoLuongFrom", B3B91D33.Value);
		BC82EE89.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		BC82EE89.method_6("nudDelayFrom", nudDelayFrom.Value);
		BC82EE89.method_6("nudDelayTo", nudDelayTo.Value);
		BC82EE89.method_6("typeRoiNhom", cbbTypeRoiNhom.SelectedIndex);
		BC82EE89.method_6("ckbDieuKienThanhVien", ckbDieuKienThanhVien.Checked);
		BC82EE89.method_6("nudThanhVienToiDa", nudThanhVienToiDa.Value);
		BC82EE89.method_6("ckbDieuKienTuKhoa", CFB8C680.Checked);
		BC82EE89.method_6("txtTuKhoa", txtTuKhoa.Text.Trim());
		BC82EE89.method_6("txtIDNhomGiuLai", D71E5B25.Text);
		BC82EE89.method_6("ckbDieuKienID", ckbDieuKienID.Checked);
		BC82EE89.method_6("txtIdNhomRoi", E2A0C30F.Text.Trim());
		string d9A = BC82EE89.method_10();
		if (FA1B16A6 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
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
			if (Class144.smethod_11(string_2, text, d9A))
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

	private void BEADD20D(object sender, EventArgs e)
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

	private void method_2()
	{
		ckbDieuKienThanhVien_CheckedChanged(null, null);
		CFB8C680_CheckedChanged(null, null);
		method_3(null, null);
		ckbDieuKienID_CheckedChanged(null, null);
	}

	private void ckbDieuKienThanhVien_CheckedChanged(object sender, EventArgs e)
	{
		nudThanhVienToiDa.Enabled = ckbDieuKienThanhVien.Checked;
	}

	private void CFB8C680_CheckedChanged(object sender, EventArgs e)
	{
		plDieuKienTuKhoa.Enabled = CFB8C680.Checked;
	}

	private void CB99220D(object sender, EventArgs e)
	{
	}

	private void CC2A25BC(object sender, EventArgs e)
	{
		GClass6.D39C10A0(D71E5B25, lblIDNhomGiuLai);
	}

	private void method_3(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = E2A0C30F.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			lblIdNhomRoi.Text = string.Format(GClass18.EB2AF72C("Danh sách ID nhóm ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void ckbDieuKienID_CheckedChanged(object sender, EventArgs e)
	{
		BB9946AF.Enabled = ckbDieuKienID.Checked;
	}

	private void C6A13805(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtTuKhoa, lblTuKhoa);
	}

	private void E2A0C30F_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(E2A0C30F, lblIdNhomRoi);
	}

	private void CF9A831A(object sender, EventArgs e)
	{
		AB0076BD.Enabled = cbbTypeRoiNhom.SelectedIndex == 2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDRoiNhom));
		EF826685 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		E104210C = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		D43FA59D = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		cbbTypeRoiNhom = new System.Windows.Forms.ComboBox();
		D71E5B25 = new System.Windows.Forms.RichTextBox();
		lblIDNhomGiuLai = new System.Windows.Forms.Label();
		AB0076BD = new System.Windows.Forms.Panel();
		BB9946AF = new System.Windows.Forms.Panel();
		E2A0C30F = new System.Windows.Forms.RichTextBox();
		lblIdNhomRoi = new System.Windows.Forms.Label();
		CBB34E08 = new System.Windows.Forms.Label();
		ckbDieuKienID = new System.Windows.Forms.CheckBox();
		plDieuKienTuKhoa = new System.Windows.Forms.Panel();
		txtTuKhoa = new System.Windows.Forms.RichTextBox();
		lblTuKhoa = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		CFB8C680 = new System.Windows.Forms.CheckBox();
		ckbDieuKienThanhVien = new System.Windows.Forms.CheckBox();
		nudThanhVienToiDa = new System.Windows.Forms.NumericUpDown();
		E391F00F = new System.Windows.Forms.Label();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		C38EFC0F = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		B3B91D33 = new System.Windows.Forms.NumericUpDown();
		B5A262A3 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		CAAE8621 = new Bunifu.Framework.UI.BunifuCards();
		D43FA59D.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		AB0076BD.SuspendLayout();
		BB9946AF.SuspendLayout();
		plDieuKienTuKhoa.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThanhVienToiDa).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)B3B91D33).BeginInit();
		CAAE8621.SuspendLayout();
		SuspendLayout();
		EF826685.Fixed = true;
		EF826685.Horizontal = true;
		EF826685.TargetControl = bunifuCustomLabel1;
		EF826685.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(676, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Rơ\u0300i nho\u0301m";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E104210C.Fixed = true;
		E104210C.Horizontal = true;
		E104210C.TargetControl = D43FA59D;
		E104210C.Vertical = true;
		D43FA59D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D43FA59D.BackColor = System.Drawing.Color.White;
		D43FA59D.Controls.Add(button1);
		D43FA59D.Controls.Add(pictureBox1);
		D43FA59D.Controls.Add(bunifuCustomLabel1);
		D43FA59D.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D43FA59D.Location = new System.Drawing.Point(0, 3);
		D43FA59D.Name = "pnlHeader";
		D43FA59D.Size = new System.Drawing.Size(676, 31);
		D43FA59D.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(645, 1);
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
		panel1.Controls.Add(cbbTypeRoiNhom);
		panel1.Controls.Add(D71E5B25);
		panel1.Controls.Add(lblIDNhomGiuLai);
		panel1.Controls.Add(AB0076BD);
		panel1.Controls.Add(E391F00F);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(C38EFC0F);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(B3B91D33);
		panel1.Controls.Add(B5A262A3);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(CAAE8621);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(679, 575);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		cbbTypeRoiNhom.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeRoiNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeRoiNhom.FormattingEnabled = true;
		cbbTypeRoiNhom.Location = new System.Drawing.Point(420, 79);
		cbbTypeRoiNhom.Name = "cbbTypeRoiNhom";
		cbbTypeRoiNhom.Size = new System.Drawing.Size(229, 24);
		cbbTypeRoiNhom.TabIndex = 121;
		cbbTypeRoiNhom.SelectedIndexChanged += new System.EventHandler(CF9A831A);
		D71E5B25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D71E5B25.Location = new System.Drawing.Point(30, 158);
		D71E5B25.Name = "txtIDNhomGiuLai";
		D71E5B25.Size = new System.Drawing.Size(296, 361);
		D71E5B25.TabIndex = 120;
		D71E5B25.Text = "";
		D71E5B25.WordWrap = false;
		D71E5B25.TextChanged += new System.EventHandler(CC2A25BC);
		lblIDNhomGiuLai.AutoSize = true;
		lblIDNhomGiuLai.Location = new System.Drawing.Point(27, 139);
		lblIDNhomGiuLai.Name = "lblIDNhomGiuLai";
		lblIDNhomGiuLai.Size = new System.Drawing.Size(207, 16);
		lblIDNhomGiuLai.TabIndex = 118;
		lblIDNhomGiuLai.Text = "Danh sách ID nhóm cần giữ lại (0):";
		lblIDNhomGiuLai.Click += new System.EventHandler(CB99220D);
		AB0076BD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		AB0076BD.Controls.Add(BB9946AF);
		AB0076BD.Controls.Add(ckbDieuKienID);
		AB0076BD.Controls.Add(plDieuKienTuKhoa);
		AB0076BD.Controls.Add(CFB8C680);
		AB0076BD.Controls.Add(ckbDieuKienThanhVien);
		AB0076BD.Controls.Add(nudThanhVienToiDa);
		AB0076BD.Location = new System.Drawing.Point(354, 111);
		AB0076BD.Name = "plUidChiDinh";
		AB0076BD.Size = new System.Drawing.Size(295, 408);
		AB0076BD.TabIndex = 49;
		BB9946AF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BB9946AF.Controls.Add(E2A0C30F);
		BB9946AF.Controls.Add(lblIdNhomRoi);
		BB9946AF.Controls.Add(CBB34E08);
		BB9946AF.Location = new System.Drawing.Point(20, 241);
		BB9946AF.Name = "panel2";
		BB9946AF.Size = new System.Drawing.Size(269, 160);
		BB9946AF.TabIndex = 52;
		E2A0C30F.Location = new System.Drawing.Point(6, 22);
		E2A0C30F.Name = "txtIdNhomRoi";
		E2A0C30F.Size = new System.Drawing.Size(258, 114);
		E2A0C30F.TabIndex = 1;
		E2A0C30F.Text = "";
		E2A0C30F.WordWrap = false;
		E2A0C30F.TextChanged += new System.EventHandler(E2A0C30F_TextChanged);
		lblIdNhomRoi.AutoSize = true;
		lblIdNhomRoi.Location = new System.Drawing.Point(3, 3);
		lblIdNhomRoi.Name = "lblIdNhomRoi";
		lblIdNhomRoi.Size = new System.Drawing.Size(144, 16);
		lblIdNhomRoi.TabIndex = 0;
		lblIdNhomRoi.Text = "Danh sách ID nhóm (0):";
		CBB34E08.AutoSize = true;
		CBB34E08.Location = new System.Drawing.Point(3, 138);
		CBB34E08.Name = "label13";
		CBB34E08.Size = new System.Drawing.Size(132, 16);
		CBB34E08.TabIndex = 0;
		CBB34E08.Text = "(Mỗi ID nhóm 1 dòng)";
		ckbDieuKienID.AutoSize = true;
		ckbDieuKienID.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDieuKienID.Location = new System.Drawing.Point(6, 218);
		ckbDieuKienID.Name = "ckbDieuKienID";
		ckbDieuKienID.Size = new System.Drawing.Size(125, 20);
		ckbDieuKienID.TabIndex = 51;
		ckbDieuKienID.Text = "Rời theo ID nhóm";
		ckbDieuKienID.UseVisualStyleBackColor = true;
		ckbDieuKienID.CheckedChanged += new System.EventHandler(ckbDieuKienID_CheckedChanged);
		plDieuKienTuKhoa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDieuKienTuKhoa.Controls.Add(txtTuKhoa);
		plDieuKienTuKhoa.Controls.Add(lblTuKhoa);
		plDieuKienTuKhoa.Controls.Add(label10);
		plDieuKienTuKhoa.Location = new System.Drawing.Point(24, 55);
		plDieuKienTuKhoa.Name = "plDieuKienTuKhoa";
		plDieuKienTuKhoa.Size = new System.Drawing.Size(265, 160);
		plDieuKienTuKhoa.TabIndex = 50;
		txtTuKhoa.Location = new System.Drawing.Point(6, 22);
		txtTuKhoa.Name = "txtTuKhoa";
		txtTuKhoa.Size = new System.Drawing.Size(254, 114);
		txtTuKhoa.TabIndex = 1;
		txtTuKhoa.Text = "";
		txtTuKhoa.WordWrap = false;
		txtTuKhoa.TextChanged += new System.EventHandler(C6A13805);
		lblTuKhoa.AutoSize = true;
		lblTuKhoa.Location = new System.Drawing.Point(3, 3);
		lblTuKhoa.Name = "lblTuKhoa";
		lblTuKhoa.Size = new System.Drawing.Size(139, 16);
		lblTuKhoa.TabIndex = 0;
		lblTuKhoa.Text = "Danh sách tư\u0300 kho\u0301a (0):";
		label10.AutoSize = true;
		label10.Location = new System.Drawing.Point(4, 139);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(127, 16);
		label10.TabIndex = 0;
		label10.Text = "(Mỗi tư\u0300 kho\u0301a 1 dòng)";
		CFB8C680.AutoSize = true;
		CFB8C680.Cursor = System.Windows.Forms.Cursors.Hand;
		CFB8C680.Location = new System.Drawing.Point(6, 29);
		CFB8C680.Name = "ckbDieuKienTuKhoa";
		CFB8C680.Size = new System.Drawing.Size(209, 20);
		CFB8C680.TabIndex = 2;
		CFB8C680.Text = "Tên nho\u0301m co\u0301 chư\u0301a tư\u0300 kho\u0301a sau:";
		CFB8C680.UseVisualStyleBackColor = true;
		CFB8C680.CheckedChanged += new System.EventHandler(CFB8C680_CheckedChanged);
		ckbDieuKienThanhVien.AutoSize = true;
		ckbDieuKienThanhVien.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbDieuKienThanhVien.Location = new System.Drawing.Point(6, 3);
		ckbDieuKienThanhVien.Name = "ckbDieuKienThanhVien";
		ckbDieuKienThanhVien.Size = new System.Drawing.Size(181, 20);
		ckbDieuKienThanhVien.TabIndex = 2;
		ckbDieuKienThanhVien.Text = "Sô\u0301 lươ\u0323ng tha\u0300nh viên i\u0301t hơn:";
		ckbDieuKienThanhVien.UseVisualStyleBackColor = true;
		ckbDieuKienThanhVien.CheckedChanged += new System.EventHandler(ckbDieuKienThanhVien_CheckedChanged);
		nudThanhVienToiDa.Location = new System.Drawing.Point(197, 2);
		nudThanhVienToiDa.Maximum = new decimal(new int[4] { 999999999, 0, 0, 0 });
		nudThanhVienToiDa.Name = "nudThanhVienToiDa";
		nudThanhVienToiDa.Size = new System.Drawing.Size(92, 23);
		nudThanhVienToiDa.TabIndex = 1;
		E391F00F.AutoSize = true;
		E391F00F.Location = new System.Drawing.Point(351, 82);
		E391F00F.Name = "label9";
		E391F00F.Size = new System.Drawing.Size(64, 16);
		E391F00F.TabIndex = 47;
		E391F00F.Text = "Tùy chọn:";
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C38EFC0F.AutoSize = true;
		C38EFC0F.Location = new System.Drawing.Point(287, 109);
		C38EFC0F.Name = "label6";
		C38EFC0F.Size = new System.Drawing.Size(30, 16);
		C38EFC0F.TabIndex = 45;
		C38EFC0F.Text = "giây";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		nudSoLuongTo.Location = new System.Drawing.Point(229, 78);
		nudSoLuongTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongTo.Name = "nudSoLuongTo";
		nudSoLuongTo.Size = new System.Drawing.Size(56, 23);
		nudSoLuongTo.TabIndex = 2;
		B3B91D33.Location = new System.Drawing.Point(132, 78);
		B3B91D33.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B3B91D33.Name = "nudSoLuongFrom";
		B3B91D33.Size = new System.Drawing.Size(56, 23);
		B3B91D33.TabIndex = 1;
		B5A262A3.Location = new System.Drawing.Point(132, 49);
		B5A262A3.Name = "txtTenHanhDong";
		B5A262A3.Size = new System.Drawing.Size(194, 23);
		B5A262A3.TabIndex = 0;
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = "đê\u0301n";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(287, 80);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(39, 16);
		label4.TabIndex = 35;
		label4.Text = "nho\u0301m";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(99, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng nhóm:";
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
		btnCancel.Location = new System.Drawing.Point(347, 533);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(BEADD20D);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(242, 533);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(FA31D737);
		CAAE8621.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CAAE8621.BackColor = System.Drawing.Color.White;
		CAAE8621.BorderRadius = 0;
		CAAE8621.BottomSahddow = true;
		CAAE8621.color = System.Drawing.Color.DarkViolet;
		CAAE8621.Controls.Add(D43FA59D);
		CAAE8621.LeftSahddow = false;
		CAAE8621.Location = new System.Drawing.Point(1, 0);
		CAAE8621.Name = "bunifuCards1";
		CAAE8621.RightSahddow = true;
		CAAE8621.ShadowDepth = 20;
		CAAE8621.Size = new System.Drawing.Size(676, 37);
		CAAE8621.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(679, 575);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDRoiNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDRoiNhom_Load);
		D43FA59D.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		AB0076BD.ResumeLayout(false);
		AB0076BD.PerformLayout();
		BB9946AF.ResumeLayout(false);
		BB9946AF.PerformLayout();
		plDieuKienTuKhoa.ResumeLayout(false);
		plDieuKienTuKhoa.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThanhVienToiDa).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)B3B91D33).EndInit();
		CAAE8621.ResumeLayout(false);
		ResumeLayout(false);
	}
}
