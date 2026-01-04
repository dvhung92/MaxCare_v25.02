using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDThamGiaNhomUid : Form
{
	internal GClass8 gclass8_0;

	internal string E2BBD9BE;

	internal string string_0;

	internal string DB884190;

	internal int BAB60B06;

	internal static bool BBBC498B;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown C021CFA4;

	internal NumericUpDown EE921E3E;

	internal TextBox C03358B8;

	internal Label label3;

	internal Label label2;

	internal Label D9A4F20F;

	internal Button btnCancel;

	internal Button C7A7F43D;

	internal BunifuCards F53A9A08;

	internal Panel A9B04500;

	internal Button button1;

	internal PictureBox F803CA34;

	internal BunifuCustomLabel F4023102;

	internal Label lblUid;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown E9197609;

	internal Label label7;

	internal Label label5;

	internal RichTextBox F8A70199;

	internal CheckBox B8ABADAF;

	internal ToolTip B82D2F98;

	internal Panel plTuongTac;

	internal CheckBox ckbTuDongTraLoiCauHoi;

	internal Label AF9218A2;

	internal RichTextBox txtCauTraLoi;

	internal Label label8;

	internal ComboBox cbbCauTraLoi;

	internal Panel panel2;

	internal CheckBox ckbUuTienMbasic;

	public fHDThamGiaNhomUid(string string_1, int int_0 = 0, string BB225C8B = "")
	{
		InitializeComponent();
		BBBC498B = false;
		E2BBD9BE = string_1;
		DB884190 = BB225C8B;
		BAB60B06 = int_0;
		string text = base.Name.Substring(1);
		string text2 = "Tham gia nhóm chi\u0309 đi\u0323nh";
		Class144.smethod_6(text, text2);
		string string_2 = "";
		switch (int_0)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			C03358B8.Text = dataTable2.Rows[0]["MoTa"].ToString();
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(BB225C8B);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			C7A7F43D.Text = "Câ\u0323p nhâ\u0323t";
			C03358B8.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void D1206494(object sender, EventArgs e)
	{
		A8A17789();
		try
		{
			EE921E3E.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			C021CFA4.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			E9197609.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			F8A70199.Text = gclass8_0.method_1("txtUid");
			ckbTuDongTraLoiCauHoi.Checked = gclass8_0.method_5("ckbTuDongTraLoiCauHoi");
			B8ABADAF.Checked = gclass8_0.method_5("ckbTuDongXoaUid");
			txtCauTraLoi.Text = gclass8_0.method_1("txtCauTraLoi");
			cbbCauTraLoi.SelectedIndex = gclass8_0.method_4("cbbCauTraLoi", 1);
			ckbUuTienMbasic.Checked = gclass8_0.method_5("ckbUuTienMbasic");
		}
		catch
		{
		}
		B688DE26();
	}

	private void B688DE26()
	{
		ckbTuDongTraLoiCauHoi_CheckedChanged(null, null);
	}

	private void F5B5492E(object sender, EventArgs e)
	{
		Close();
	}

	private void C7A7F43D_Click(object sender, EventArgs e)
	{
		string text = C03358B8.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = F8A70199.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách uid nhóm!", 3);
			return;
		}
		if (ckbTuDongTraLoiCauHoi.Checked)
		{
			list_ = txtCauTraLoi.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			if (list_.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách câu trả lời!", 3);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", EE921E3E.Value);
		gClass.method_6("nudSoLuongTo", C021CFA4.Value);
		gClass.method_6("nudDelayFrom", E9197609.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtUid", F8A70199.Text.Trim());
		gClass.method_6("ckbTuDongTraLoiCauHoi", ckbTuDongTraLoiCauHoi.Checked);
		gClass.method_6("ckbTuDongXoaUid", B8ABADAF.Checked);
		gClass.method_6("txtCauTraLoi", txtCauTraLoi.Text.Trim());
		gClass.method_6("cbbCauTraLoi", cbbCauTraLoi.SelectedIndex);
		gClass.method_6("ckbUuTienMbasic", ckbUuTienMbasic.Checked);
		string text2 = gClass.method_10();
		if (BAB60B06 == 0)
		{
			if (MessageBox.Show("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?", "Thông ba\u0301o", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				if (Class144.smethod_9(E2BBD9BE, text, string_0, text2))
				{
					BBBC498B = true;
					Close();
				}
				else
				{
					GClass24.A83252B5("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
			}
		}
		else if (MessageBox.Show("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?", "Thông ba\u0301o", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			if (Class144.smethod_11(DB884190, text, text2))
			{
				BBBC498B = true;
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

	private void method_0(object sender, EventArgs e)
	{
	}

	private void F8A70199_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(F8A70199, lblUid);
	}

	private void ckbTuDongTraLoiCauHoi_CheckedChanged(object sender, EventArgs e)
	{
		plTuongTac.Enabled = ckbTuDongTraLoiCauHoi.Checked;
	}

	private void lblUid_Click(object sender, EventArgs e)
	{
	}

	private void D31CAA80(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtCauTraLoi, AF9218A2);
	}

	private void A8A17789()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Random câu trả lời");
		dictionary.Add("1", "Trả lời theo thứ tự");
		GClass6.smethod_22(cbbCauTraLoi, dictionary);
	}

	protected override void Dispose(bool A327222B)
	{
		if (A327222B && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A327222B);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDThamGiaNhomUid));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		F4023102 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		A9B04500 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		F803CA34 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		ckbUuTienMbasic = new System.Windows.Forms.CheckBox();
		panel2 = new System.Windows.Forms.Panel();
		lblUid = new System.Windows.Forms.Label();
		B8ABADAF = new System.Windows.Forms.CheckBox();
		F8A70199 = new System.Windows.Forms.RichTextBox();
		plTuongTac = new System.Windows.Forms.Panel();
		cbbCauTraLoi = new System.Windows.Forms.ComboBox();
		label8 = new System.Windows.Forms.Label();
		txtCauTraLoi = new System.Windows.Forms.RichTextBox();
		AF9218A2 = new System.Windows.Forms.Label();
		ckbTuDongTraLoiCauHoi = new System.Windows.Forms.CheckBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		E9197609 = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		C021CFA4 = new System.Windows.Forms.NumericUpDown();
		EE921E3E = new System.Windows.Forms.NumericUpDown();
		C03358B8 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		D9A4F20F = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		C7A7F43D = new System.Windows.Forms.Button();
		F53A9A08 = new Bunifu.Framework.UI.BunifuCards();
		B82D2F98 = new System.Windows.Forms.ToolTip(icontainer_0);
		A9B04500.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F803CA34).BeginInit();
		panel1.SuspendLayout();
		panel2.SuspendLayout();
		plTuongTac.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)E9197609).BeginInit();
		((System.ComponentModel.ISupportInitialize)C021CFA4).BeginInit();
		((System.ComponentModel.ISupportInitialize)EE921E3E).BeginInit();
		F53A9A08.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = F4023102;
		bunifuDragControl_0.Vertical = true;
		F4023102.BackColor = System.Drawing.Color.Transparent;
		F4023102.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F4023102.Dock = System.Windows.Forms.DockStyle.Fill;
		F4023102.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F4023102.ForeColor = System.Drawing.Color.Black;
		F4023102.Location = new System.Drawing.Point(0, 0);
		F4023102.Name = "bunifuCustomLabel1";
		F4023102.Size = new System.Drawing.Size(557, 31);
		F4023102.TabIndex = 12;
		F4023102.Text = "Cấu hình Tham gia nhóm chi\u0309 đi\u0323nh";
		F4023102.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = A9B04500;
		bunifuDragControl_1.Vertical = true;
		A9B04500.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A9B04500.BackColor = System.Drawing.Color.White;
		A9B04500.Controls.Add(button1);
		A9B04500.Controls.Add(F803CA34);
		A9B04500.Controls.Add(F4023102);
		A9B04500.Cursor = System.Windows.Forms.Cursors.SizeAll;
		A9B04500.Location = new System.Drawing.Point(0, 3);
		A9B04500.Name = "pnlHeader";
		A9B04500.Size = new System.Drawing.Size(557, 31);
		A9B04500.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(526, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(F5B5492E);
		F803CA34.Cursor = System.Windows.Forms.Cursors.Default;
		F803CA34.Image = B912121A.D7043492;
		F803CA34.Location = new System.Drawing.Point(3, 2);
		F803CA34.Name = "pictureBox1";
		F803CA34.Size = new System.Drawing.Size(34, 27);
		F803CA34.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		F803CA34.TabIndex = 76;
		F803CA34.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(plTuongTac);
		panel1.Controls.Add(ckbTuDongTraLoiCauHoi);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(E9197609);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(C021CFA4);
		panel1.Controls.Add(EE921E3E);
		panel1.Controls.Add(C03358B8);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(D9A4F20F);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(C7A7F43D);
		panel1.Controls.Add(F53A9A08);
		panel1.Controls.Add(ckbUuTienMbasic);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(560, 369);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		ckbUuTienMbasic.AutoSize = true;
		ckbUuTienMbasic.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbUuTienMbasic.Location = new System.Drawing.Point(290, 291);
		ckbUuTienMbasic.Name = "ckbUuTienMbasic";
		ckbUuTienMbasic.Size = new System.Drawing.Size(173, 20);
		ckbUuTienMbasic.TabIndex = 199;
		ckbUuTienMbasic.Text = "Ưu tiên chạy bằng mbasic";
		ckbUuTienMbasic.UseVisualStyleBackColor = true;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(lblUid);
		panel2.Controls.Add(B8ABADAF);
		panel2.Controls.Add(F8A70199);
		panel2.Location = new System.Drawing.Point(290, 49);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(234, 262);
		panel2.TabIndex = 117;
		lblUid.AutoSize = true;
		lblUid.Location = new System.Drawing.Point(1, 3);
		lblUid.Name = "lblUid";
		lblUid.Size = new System.Drawing.Size(113, 16);
		lblUid.TabIndex = 0;
		lblUid.Text = "Nhâ\u0323p Id nho\u0301m (0):";
		lblUid.Click += new System.EventHandler(lblUid_Click);
		B8ABADAF.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		B8ABADAF.AutoSize = true;
		B8ABADAF.Cursor = System.Windows.Forms.Cursors.Hand;
		B8ABADAF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		B8ABADAF.Location = new System.Drawing.Point(4, 237);
		B8ABADAF.Name = "ckbTuDongXoaUid";
		B8ABADAF.Size = new System.Drawing.Size(167, 20);
		B8ABADAF.TabIndex = 113;
		B8ABADAF.Text = "Xo\u0301a Id nho\u0301m đa\u0303 sư\u0309 du\u0323ng";
		B8ABADAF.UseVisualStyleBackColor = true;
		F8A70199.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		F8A70199.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F8A70199.Location = new System.Drawing.Point(4, 23);
		F8A70199.Name = "txtUid";
		F8A70199.Size = new System.Drawing.Size(224, 213);
		F8A70199.TabIndex = 114;
		F8A70199.Text = "";
		F8A70199.WordWrap = false;
		F8A70199.TextChanged += new System.EventHandler(F8A70199_TextChanged);
		plTuongTac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTac.Controls.Add(cbbCauTraLoi);
		plTuongTac.Controls.Add(label8);
		plTuongTac.Controls.Add(txtCauTraLoi);
		plTuongTac.Controls.Add(AF9218A2);
		plTuongTac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plTuongTac.Location = new System.Drawing.Point(30, 156);
		plTuongTac.Name = "plTuongTac";
		plTuongTac.Size = new System.Drawing.Size(244, 155);
		plTuongTac.TabIndex = 116;
		cbbCauTraLoi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		cbbCauTraLoi.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbCauTraLoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbCauTraLoi.FormattingEnabled = true;
		cbbCauTraLoi.Location = new System.Drawing.Point(73, 159);
		cbbCauTraLoi.Name = "cbbCauTraLoi";
		cbbCauTraLoi.Size = new System.Drawing.Size(164, 24);
		cbbCauTraLoi.TabIndex = 4;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(3, 152);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(64, 16);
		label8.TabIndex = 3;
		label8.Text = "Tùy chọn:";
		txtCauTraLoi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtCauTraLoi.Location = new System.Drawing.Point(4, 22);
		txtCauTraLoi.Name = "txtCauTraLoi";
		txtCauTraLoi.Size = new System.Drawing.Size(235, 128);
		txtCauTraLoi.TabIndex = 2;
		txtCauTraLoi.Text = "";
		txtCauTraLoi.WordWrap = false;
		txtCauTraLoi.TextChanged += new System.EventHandler(D31CAA80);
		AF9218A2.AutoSize = true;
		AF9218A2.Location = new System.Drawing.Point(1, 3);
		AF9218A2.Name = "lblCauTraLoi";
		AF9218A2.Size = new System.Drawing.Size(153, 16);
		AF9218A2.TabIndex = 0;
		AF9218A2.Text = "Danh sách câu trả lời (0):";
		ckbTuDongTraLoiCauHoi.AutoSize = true;
		ckbTuDongTraLoiCauHoi.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongTraLoiCauHoi.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongTraLoiCauHoi.Location = new System.Drawing.Point(30, 134);
		ckbTuDongTraLoiCauHoi.Name = "ckbTuDongTraLoiCauHoi";
		ckbTuDongTraLoiCauHoi.Size = new System.Drawing.Size(156, 20);
		ckbTuDongTraLoiCauHoi.TabIndex = 115;
		ckbTuDongTraLoiCauHoi.Text = "Tự động trả lời câu hỏi";
		ckbTuDongTraLoiCauHoi.UseVisualStyleBackColor = true;
		ckbTuDongTraLoiCauHoi.CheckedChanged += new System.EventHandler(ckbTuDongTraLoiCauHoi_CheckedChanged);
		nudDelayTo.Location = new System.Drawing.Point(218, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		E9197609.Location = new System.Drawing.Point(132, 107);
		E9197609.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E9197609.Name = "nudDelayFrom";
		E9197609.Size = new System.Drawing.Size(56, 23);
		E9197609.TabIndex = 3;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(18, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 44;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		C021CFA4.Location = new System.Drawing.Point(218, 78);
		C021CFA4.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		C021CFA4.Name = "nudSoLuongTo";
		C021CFA4.Size = new System.Drawing.Size(56, 23);
		C021CFA4.TabIndex = 2;
		EE921E3E.Location = new System.Drawing.Point(132, 78);
		EE921E3E.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EE921E3E.Name = "nudSoLuongFrom";
		EE921E3E.Size = new System.Drawing.Size(56, 23);
		EE921E3E.TabIndex = 1;
		C03358B8.Location = new System.Drawing.Point(132, 49);
		C03358B8.Name = "txtTenHanhDong";
		C03358B8.Size = new System.Drawing.Size(142, 23);
		C03358B8.TabIndex = 0;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(18, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(99, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng nho\u0301m:";
		D9A4F20F.AutoSize = true;
		D9A4F20F.Location = new System.Drawing.Point(27, 52);
		D9A4F20F.Name = "label1";
		D9A4F20F.Size = new System.Drawing.Size(98, 16);
		D9A4F20F.TabIndex = 31;
		D9A4F20F.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(290, 326);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		C7A7F43D.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C7A7F43D.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		C7A7F43D.Cursor = System.Windows.Forms.Cursors.Hand;
		C7A7F43D.FlatAppearance.BorderSize = 0;
		C7A7F43D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C7A7F43D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C7A7F43D.ForeColor = System.Drawing.Color.White;
		C7A7F43D.Location = new System.Drawing.Point(183, 326);
		C7A7F43D.Name = "btnAdd";
		C7A7F43D.Size = new System.Drawing.Size(92, 29);
		C7A7F43D.TabIndex = 6;
		C7A7F43D.Text = "Thêm";
		C7A7F43D.UseVisualStyleBackColor = false;
		C7A7F43D.Click += new System.EventHandler(C7A7F43D_Click);
		F53A9A08.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F53A9A08.BackColor = System.Drawing.Color.White;
		F53A9A08.BorderRadius = 0;
		F53A9A08.BottomSahddow = true;
		F53A9A08.color = System.Drawing.Color.DarkViolet;
		F53A9A08.Controls.Add(A9B04500);
		F53A9A08.LeftSahddow = false;
		F53A9A08.Location = new System.Drawing.Point(1, 0);
		F53A9A08.Name = "bunifuCards1";
		F53A9A08.RightSahddow = true;
		F53A9A08.ShadowDepth = 20;
		F53A9A08.Size = new System.Drawing.Size(557, 37);
		F53A9A08.TabIndex = 28;
		B82D2F98.AutomaticDelay = 0;
		B82D2F98.AutoPopDelay = 0;
		B82D2F98.InitialDelay = 0;
		B82D2F98.ReshowDelay = 0;
		B82D2F98.ShowAlways = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(560, 369);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDThamGiaNhomUid";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(D1206494);
		A9B04500.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)F803CA34).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		plTuongTac.ResumeLayout(false);
		plTuongTac.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)E9197609).EndInit();
		((System.ComponentModel.ISupportInitialize)C021CFA4).EndInit();
		((System.ComponentModel.ISupportInitialize)EE921E3E).EndInit();
		F53A9A08.ResumeLayout(false);
		ResumeLayout(false);
	}
}
