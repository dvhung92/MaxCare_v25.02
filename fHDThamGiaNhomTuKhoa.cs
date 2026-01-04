using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDThamGiaNhomTuKhoa : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string F89F0F3F;

	internal string C43B10B9;

	internal int FAB14E84;

	internal static bool B8BB6A02;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal NumericUpDown nudSoLuongTo;

	internal NumericUpDown D21CF9BA;

	internal TextBox txtTenHanhDong;

	internal Label label3;

	internal Label label4;

	internal Label label2;

	internal Label E9101424;

	internal Button D090A0A6;

	internal Button btnAdd;

	internal BunifuCards EA80B72E;

	internal Panel pnlHeader;

	internal Button E6A05A25;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label lblTuKhoa;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown B0B9DA9B;

	internal Label A22717AD;

	internal Label label6;

	internal Label label5;

	internal RichTextBox D68FB69E;

	internal ToolTip B396BC1D;

	internal Panel plTuongTac;

	internal CheckBox ckbTuDongTraLoiCauHoi;

	internal Label lblCauTraLoi;

	internal RichTextBox txtCauTraLoi;

	internal Panel plGroupId;

	internal RichTextBox txtGroupId;

	internal Label lblGroupId;

	internal CheckBox ckbGroupId;

	public fHDThamGiaNhomTuKhoa(string string_1, int C70761A5 = 0, string F9965186 = "")
	{
		InitializeComponent();
		B8BB6A02 = false;
		string_0 = string_1;
		C43B10B9 = F9965186;
		FAB14E84 = C70761A5;
		string string_2 = "";
		switch (C70761A5)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDThamGiaNhomTuKhoa");
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			F89F0F3F = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(F9965186);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDThamGiaNhomTuKhoa_Load(object sender, EventArgs e)
	{
		try
		{
			D21CF9BA.Value = gclass8_0.method_4("nudSoLuongFrom", 3);
			nudSoLuongTo.Value = gclass8_0.method_4("nudSoLuongTo", 3);
			B0B9DA9B.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			D68FB69E.Text = gclass8_0.method_1("txtTuKhoa");
			ckbTuDongTraLoiCauHoi.Checked = gclass8_0.method_5("ckbTuDongTraLoiCauHoi");
			txtCauTraLoi.Text = gclass8_0.method_1("txtCauTraLoi");
			ckbGroupId.Checked = gclass8_0.method_5("ckbGroupId");
			txtGroupId.Text = gclass8_0.method_1("txtGroupId");
		}
		catch
		{
		}
		BDAA1A89();
	}

	private void BDAA1A89()
	{
		E301459B(null, null);
		ckbGroupId_CheckedChanged(null, null);
	}

	private void E6A05A25_Click(object sender, EventArgs e)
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
		List<string> list_ = D68FB69E.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách từ khóa!", 3);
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
		gClass.method_6("nudSoLuongFrom", D21CF9BA.Value);
		gClass.method_6("nudSoLuongTo", nudSoLuongTo.Value);
		gClass.method_6("nudDelayFrom", B0B9DA9B.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtTuKhoa", D68FB69E.Text.Trim());
		gClass.method_6("ckbTuDongTraLoiCauHoi", ckbTuDongTraLoiCauHoi.Checked);
		gClass.method_6("txtCauTraLoi", txtCauTraLoi.Text.Trim());
		gClass.method_6("ckbGroupId", ckbGroupId.Checked);
		gClass.method_6("txtGroupId", txtGroupId.Text.Trim());
		string text2 = gClass.method_10();
		if (FAB14E84 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, F89F0F3F, text2))
				{
					B8BB6A02 = true;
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
			if (Class144.smethod_11(C43B10B9, text, text2))
			{
				B8BB6A02 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void A6240233(object sender, EventArgs e)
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

	private void E92115A2(object sender, EventArgs e)
	{
		GClass6.D39C10A0(sender as RichTextBox, lblTuKhoa);
	}

	private void E301459B(object sender, EventArgs e)
	{
		plTuongTac.Enabled = ckbTuDongTraLoiCauHoi.Checked;
	}

	private void txtCauTraLoi_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(sender as RichTextBox, lblCauTraLoi);
	}

	private void txtGroupId_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(sender as RichTextBox, lblGroupId);
	}

	private void ckbGroupId_CheckedChanged(object sender, EventArgs e)
	{
		plGroupId.Enabled = ckbGroupId.Checked;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDThamGiaNhomTuKhoa));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		E6A05A25 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		plGroupId = new System.Windows.Forms.Panel();
		txtGroupId = new System.Windows.Forms.RichTextBox();
		lblGroupId = new System.Windows.Forms.Label();
		plTuongTac = new System.Windows.Forms.Panel();
		txtCauTraLoi = new System.Windows.Forms.RichTextBox();
		lblCauTraLoi = new System.Windows.Forms.Label();
		ckbGroupId = new System.Windows.Forms.CheckBox();
		ckbTuDongTraLoiCauHoi = new System.Windows.Forms.CheckBox();
		D68FB69E = new System.Windows.Forms.RichTextBox();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		lblTuKhoa = new System.Windows.Forms.Label();
		B0B9DA9B = new System.Windows.Forms.NumericUpDown();
		A22717AD = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		nudSoLuongTo = new System.Windows.Forms.NumericUpDown();
		D21CF9BA = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label4 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		E9101424 = new System.Windows.Forms.Label();
		D090A0A6 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		EA80B72E = new Bunifu.Framework.UI.BunifuCards();
		B396BC1D = new System.Windows.Forms.ToolTip(icontainer_0);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		plGroupId.SuspendLayout();
		plTuongTac.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)B0B9DA9B).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)D21CF9BA).BeginInit();
		EA80B72E.SuspendLayout();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(352, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Tham gia nhóm theo từ khóa";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(E6A05A25);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(352, 31);
		pnlHeader.TabIndex = 9;
		E6A05A25.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E6A05A25.Cursor = System.Windows.Forms.Cursors.Hand;
		E6A05A25.FlatAppearance.BorderSize = 0;
		E6A05A25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E6A05A25.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E6A05A25.ForeColor = System.Drawing.Color.White;
		E6A05A25.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		E6A05A25.Location = new System.Drawing.Point(321, 1);
		E6A05A25.Name = "button1";
		E6A05A25.Size = new System.Drawing.Size(30, 30);
		E6A05A25.TabIndex = 77;
		E6A05A25.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E6A05A25.UseVisualStyleBackColor = true;
		E6A05A25.Click += new System.EventHandler(E6A05A25_Click);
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
		panel1.Controls.Add(plGroupId);
		panel1.Controls.Add(plTuongTac);
		panel1.Controls.Add(ckbGroupId);
		panel1.Controls.Add(ckbTuDongTraLoiCauHoi);
		panel1.Controls.Add(D68FB69E);
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(lblTuKhoa);
		panel1.Controls.Add(B0B9DA9B);
		panel1.Controls.Add(A22717AD);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(nudSoLuongTo);
		panel1.Controls.Add(D21CF9BA);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label4);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(E9101424);
		panel1.Controls.Add(D090A0A6);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(EA80B72E);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(355, 532);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		plGroupId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plGroupId.Controls.Add(txtGroupId);
		plGroupId.Controls.Add(lblGroupId);
		plGroupId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plGroupId.Location = new System.Drawing.Point(365, 159);
		plGroupId.Name = "plGroupId";
		plGroupId.Size = new System.Drawing.Size(278, 306);
		plGroupId.TabIndex = 116;
		txtGroupId.Location = new System.Drawing.Point(6, 23);
		txtGroupId.Name = "txtGroupId";
		txtGroupId.Size = new System.Drawing.Size(266, 278);
		txtGroupId.TabIndex = 117;
		txtGroupId.Text = "";
		txtGroupId.WordWrap = false;
		txtGroupId.TextChanged += new System.EventHandler(txtGroupId_TextChanged);
		lblGroupId.AutoSize = true;
		lblGroupId.Location = new System.Drawing.Point(3, 4);
		lblGroupId.Name = "lblGroupId";
		lblGroupId.Size = new System.Drawing.Size(143, 16);
		lblGroupId.TabIndex = 0;
		lblGroupId.Text = "Danh sách Id nhóm (0):";
		plTuongTac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plTuongTac.Controls.Add(txtCauTraLoi);
		plTuongTac.Controls.Add(lblCauTraLoi);
		plTuongTac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		plTuongTac.Location = new System.Drawing.Point(30, 324);
		plTuongTac.Name = "plTuongTac";
		plTuongTac.Size = new System.Drawing.Size(296, 141);
		plTuongTac.TabIndex = 116;
		txtCauTraLoi.Location = new System.Drawing.Point(6, 23);
		txtCauTraLoi.Name = "txtCauTraLoi";
		txtCauTraLoi.Size = new System.Drawing.Size(266, 113);
		txtCauTraLoi.TabIndex = 117;
		txtCauTraLoi.Text = "";
		txtCauTraLoi.WordWrap = false;
		txtCauTraLoi.TextChanged += new System.EventHandler(txtCauTraLoi_TextChanged);
		lblCauTraLoi.AutoSize = true;
		lblCauTraLoi.Location = new System.Drawing.Point(3, 4);
		lblCauTraLoi.Name = "lblCauTraLoi";
		lblCauTraLoi.Size = new System.Drawing.Size(153, 16);
		lblCauTraLoi.TabIndex = 0;
		lblCauTraLoi.Text = "Danh sách câu trả lời (0):";
		ckbGroupId.AutoSize = true;
		ckbGroupId.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGroupId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbGroupId.Location = new System.Drawing.Point(365, 138);
		ckbGroupId.Name = "ckbGroupId";
		ckbGroupId.Size = new System.Drawing.Size(260, 20);
		ckbGroupId.TabIndex = 115;
		ckbGroupId.Text = "Chỉ tham gia nhóm thuộc danh sách sau:";
		ckbGroupId.UseVisualStyleBackColor = true;
		ckbGroupId.CheckedChanged += new System.EventHandler(ckbGroupId_CheckedChanged);
		ckbTuDongTraLoiCauHoi.AutoSize = true;
		ckbTuDongTraLoiCauHoi.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTuDongTraLoiCauHoi.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		ckbTuDongTraLoiCauHoi.Location = new System.Drawing.Point(30, 302);
		ckbTuDongTraLoiCauHoi.Name = "ckbTuDongTraLoiCauHoi";
		ckbTuDongTraLoiCauHoi.Size = new System.Drawing.Size(156, 20);
		ckbTuDongTraLoiCauHoi.TabIndex = 115;
		ckbTuDongTraLoiCauHoi.Text = "Tự động trả lời câu hỏi";
		ckbTuDongTraLoiCauHoi.UseVisualStyleBackColor = true;
		ckbTuDongTraLoiCauHoi.CheckedChanged += new System.EventHandler(E301459B);
		D68FB69E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D68FB69E.Location = new System.Drawing.Point(31, 159);
		D68FB69E.Name = "txtTuKhoa";
		D68FB69E.Size = new System.Drawing.Size(295, 136);
		D68FB69E.TabIndex = 114;
		D68FB69E.Text = "";
		D68FB69E.WordWrap = false;
		D68FB69E.TextChanged += new System.EventHandler(E92115A2);
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		lblTuKhoa.AutoSize = true;
		lblTuKhoa.Location = new System.Drawing.Point(27, 139);
		lblTuKhoa.Name = "lblTuKhoa";
		lblTuKhoa.Size = new System.Drawing.Size(139, 16);
		lblTuKhoa.TabIndex = 0;
		lblTuKhoa.Text = "Danh sa\u0301ch từ khóa (0):";
		B0B9DA9B.Location = new System.Drawing.Point(132, 107);
		B0B9DA9B.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B0B9DA9B.Name = "nudDelayFrom";
		B0B9DA9B.Size = new System.Drawing.Size(56, 23);
		B0B9DA9B.TabIndex = 3;
		A22717AD.Location = new System.Drawing.Point(194, 109);
		A22717AD.Name = "label7";
		A22717AD.Size = new System.Drawing.Size(29, 16);
		A22717AD.TabIndex = 46;
		A22717AD.Text = "đê\u0301n";
		A22717AD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(287, 109);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 45;
		label6.Text = "giây";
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
		D21CF9BA.Location = new System.Drawing.Point(132, 78);
		D21CF9BA.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		D21CF9BA.Name = "nudSoLuongFrom";
		D21CF9BA.Size = new System.Drawing.Size(56, 23);
		D21CF9BA.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(194, 23);
		txtTenHanhDong.TabIndex = 0;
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
		label4.Text = "nhóm";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(63, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng:";
		E9101424.AutoSize = true;
		E9101424.Location = new System.Drawing.Point(27, 52);
		E9101424.Name = "label1";
		E9101424.Size = new System.Drawing.Size(98, 16);
		E9101424.TabIndex = 31;
		E9101424.Text = "Tên ha\u0300nh đô\u0323ng:";
		D090A0A6.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		D090A0A6.BackColor = System.Drawing.Color.Maroon;
		D090A0A6.Cursor = System.Windows.Forms.Cursors.Hand;
		D090A0A6.FlatAppearance.BorderSize = 0;
		D090A0A6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D090A0A6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D090A0A6.ForeColor = System.Drawing.Color.White;
		D090A0A6.Location = new System.Drawing.Point(186, 486);
		D090A0A6.Name = "btnCancel";
		D090A0A6.Size = new System.Drawing.Size(92, 29);
		D090A0A6.TabIndex = 7;
		D090A0A6.Text = "Đóng";
		D090A0A6.UseVisualStyleBackColor = false;
		D090A0A6.Click += new System.EventHandler(A6240233);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(79, 486);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		EA80B72E.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EA80B72E.BackColor = System.Drawing.Color.White;
		EA80B72E.BorderRadius = 0;
		EA80B72E.BottomSahddow = true;
		EA80B72E.color = System.Drawing.Color.DarkViolet;
		EA80B72E.Controls.Add(pnlHeader);
		EA80B72E.LeftSahddow = false;
		EA80B72E.Location = new System.Drawing.Point(1, 0);
		EA80B72E.Name = "bunifuCards1";
		EA80B72E.RightSahddow = true;
		EA80B72E.ShadowDepth = 20;
		EA80B72E.Size = new System.Drawing.Size(352, 37);
		EA80B72E.TabIndex = 28;
		B396BC1D.AutomaticDelay = 0;
		B396BC1D.AutoPopDelay = 0;
		B396BC1D.InitialDelay = 0;
		B396BC1D.ReshowDelay = 0;
		B396BC1D.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(355, 532);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDThamGiaNhomTuKhoa";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDThamGiaNhomTuKhoa_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		plGroupId.ResumeLayout(false);
		plGroupId.PerformLayout();
		plTuongTac.ResumeLayout(false);
		plTuongTac.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)B0B9DA9B).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongTo).EndInit();
		((System.ComponentModel.ISupportInitialize)D21CF9BA).EndInit();
		EA80B72E.ResumeLayout(false);
		ResumeLayout(false);
	}
}
