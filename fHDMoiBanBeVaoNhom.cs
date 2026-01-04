using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDMoiBanBeVaoNhom : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	internal int int_0;

	internal static bool F4BE3D91;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel BF0B6A21;

	internal NumericUpDown EC87A80A;

	internal NumericUpDown AFB2FB92;

	internal TextBox txtTenHanhDong;

	internal Label A32E398C;

	internal Label label2;

	internal Label label1;

	internal Button btnCancel;

	internal Button F3915005;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button D5919DB0;

	internal PictureBox F0A70331;

	internal BunifuCustomLabel B0ADDD14;

	internal Label E49E41BD;

	internal RichTextBox txtUid;

	internal ToolTip toolTip_0;

	internal Label label5;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown F63869B5;

	internal Label F9899118;

	internal Label label6;

	internal ComboBox E300C42E;

	public fHDMoiBanBeVaoNhom(string D68FE7AE, int int_1 = 0, string D00AD5B0 = "")
	{
		InitializeComponent();
		F4BE3D91 = false;
		string_0 = D68FE7AE;
		string_2 = D00AD5B0;
		int_0 = int_1;
		string text = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDMoiBanBeVaoNhom");
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(D00AD5B0);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			F3915005.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void A92018A5(object sender, EventArgs e)
	{
		F336880C();
		try
		{
			AFB2FB92.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			EC87A80A.Value = gclass8_0.method_4("nudSoLuongTo", 1);
			F63869B5.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			E300C42E.SelectedIndex = gclass8_0.method_4("typeInvite");
			txtUid.Text = gclass8_0.method_1("txtUid");
		}
		catch
		{
		}
	}

	private void F336880C()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Mời ngẫu nhiên");
		dictionary.Add("1", "Gợi ý của Facebook");
		GClass6.smethod_22(E300C42E, dictionary);
	}

	private void D5919DB0_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E01CFB0A(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = txtUid.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sách uid nhóm!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", AFB2FB92.Value);
		gClass.method_6("nudSoLuongTo", EC87A80A.Value);
		gClass.method_6("nudDelayFrom", F63869B5.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("txtUid", txtUid.Text.Trim());
		gClass.method_6("typeInvite", E300C42E.SelectedIndex);
		string d9A = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, d9A))
				{
					F4BE3D91 = true;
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
				F4BE3D91 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void CD1279B8(object sender, EventArgs e)
	{
		Close();
	}

	private void E99B892A(object sender, PaintEventArgs e)
	{
		if (BF0B6A21.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, BF0B6A21.ClientSize.Width - num, BF0B6A21.ClientSize.Height - num));
		}
	}

	private void txtUid_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, E49E41BD);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDMoiBanBeVaoNhom));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		B0ADDD14 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		D5919DB0 = new System.Windows.Forms.Button();
		F0A70331 = new System.Windows.Forms.PictureBox();
		BF0B6A21 = new System.Windows.Forms.Panel();
		E300C42E = new System.Windows.Forms.ComboBox();
		txtUid = new System.Windows.Forms.RichTextBox();
		label5 = new System.Windows.Forms.Label();
		E49E41BD = new System.Windows.Forms.Label();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		EC87A80A = new System.Windows.Forms.NumericUpDown();
		F63869B5 = new System.Windows.Forms.NumericUpDown();
		AFB2FB92 = new System.Windows.Forms.NumericUpDown();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		F9899118 = new System.Windows.Forms.Label();
		A32E398C = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		F3915005 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F0A70331).BeginInit();
		BF0B6A21.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)EC87A80A).BeginInit();
		((System.ComponentModel.ISupportInitialize)F63869B5).BeginInit();
		((System.ComponentModel.ISupportInitialize)AFB2FB92).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B0ADDD14;
		bunifuDragControl_0.Vertical = true;
		B0ADDD14.BackColor = System.Drawing.Color.Transparent;
		B0ADDD14.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B0ADDD14.Dock = System.Windows.Forms.DockStyle.Fill;
		B0ADDD14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B0ADDD14.ForeColor = System.Drawing.Color.Black;
		B0ADDD14.Location = new System.Drawing.Point(0, 0);
		B0ADDD14.Name = "bunifuCustomLabel1";
		B0ADDD14.Size = new System.Drawing.Size(314, 31);
		B0ADDD14.TabIndex = 12;
		B0ADDD14.Text = "Cấu hình Mời bạn bè vào nhóm";
		B0ADDD14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = pnlHeader;
		bunifuDragControl_1.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(D5919DB0);
		pnlHeader.Controls.Add(F0A70331);
		pnlHeader.Controls.Add(B0ADDD14);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(314, 31);
		pnlHeader.TabIndex = 9;
		D5919DB0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		D5919DB0.Cursor = System.Windows.Forms.Cursors.Hand;
		D5919DB0.FlatAppearance.BorderSize = 0;
		D5919DB0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D5919DB0.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D5919DB0.ForeColor = System.Drawing.Color.White;
		D5919DB0.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		D5919DB0.Location = new System.Drawing.Point(283, 1);
		D5919DB0.Name = "button1";
		D5919DB0.Size = new System.Drawing.Size(30, 30);
		D5919DB0.TabIndex = 77;
		D5919DB0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D5919DB0.UseVisualStyleBackColor = true;
		D5919DB0.Click += new System.EventHandler(D5919DB0_Click);
		F0A70331.Cursor = System.Windows.Forms.Cursors.Default;
		F0A70331.Image = B912121A.D7043492;
		F0A70331.Location = new System.Drawing.Point(3, 2);
		F0A70331.Name = "pictureBox1";
		F0A70331.Size = new System.Drawing.Size(34, 27);
		F0A70331.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		F0A70331.TabIndex = 76;
		F0A70331.TabStop = false;
		BF0B6A21.BackColor = System.Drawing.Color.White;
		BF0B6A21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		BF0B6A21.Controls.Add(E300C42E);
		BF0B6A21.Controls.Add(txtUid);
		BF0B6A21.Controls.Add(label5);
		BF0B6A21.Controls.Add(E49E41BD);
		BF0B6A21.Controls.Add(nudDelayTo);
		BF0B6A21.Controls.Add(EC87A80A);
		BF0B6A21.Controls.Add(F63869B5);
		BF0B6A21.Controls.Add(AFB2FB92);
		BF0B6A21.Controls.Add(txtTenHanhDong);
		BF0B6A21.Controls.Add(F9899118);
		BF0B6A21.Controls.Add(A32E398C);
		BF0B6A21.Controls.Add(label6);
		BF0B6A21.Controls.Add(label2);
		BF0B6A21.Controls.Add(label1);
		BF0B6A21.Controls.Add(btnCancel);
		BF0B6A21.Controls.Add(F3915005);
		BF0B6A21.Controls.Add(bunifuCards1);
		BF0B6A21.Cursor = System.Windows.Forms.Cursors.Arrow;
		BF0B6A21.Dock = System.Windows.Forms.DockStyle.Fill;
		BF0B6A21.Location = new System.Drawing.Point(0, 0);
		BF0B6A21.Name = "panel1";
		BF0B6A21.Size = new System.Drawing.Size(317, 371);
		BF0B6A21.TabIndex = 0;
		BF0B6A21.Paint += new System.Windows.Forms.PaintEventHandler(E99B892A);
		E300C42E.Cursor = System.Windows.Forms.Cursors.Hand;
		E300C42E.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E300C42E.FormattingEnabled = true;
		E300C42E.Location = new System.Drawing.Point(132, 135);
		E300C42E.Name = "cbbTuyChonMoi";
		E300C42E.Size = new System.Drawing.Size(153, 24);
		E300C42E.TabIndex = 116;
		txtUid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtUid.Location = new System.Drawing.Point(31, 184);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(254, 136);
		txtUid.TabIndex = 114;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(txtUid_TextChanged);
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 138);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(89, 16);
		label5.TabIndex = 0;
		label5.Text = "Tùy chọn mời:";
		E49E41BD.AutoSize = true;
		E49E41BD.Location = new System.Drawing.Point(27, 164);
		E49E41BD.Name = "lblUid";
		E49E41BD.Size = new System.Drawing.Size(143, 16);
		E49E41BD.TabIndex = 0;
		E49E41BD.Text = "Danh sa\u0301ch Id nhóm (0):";
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 2;
		EC87A80A.Location = new System.Drawing.Point(229, 78);
		EC87A80A.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EC87A80A.Name = "nudSoLuongTo";
		EC87A80A.Size = new System.Drawing.Size(56, 23);
		EC87A80A.TabIndex = 2;
		F63869B5.Location = new System.Drawing.Point(132, 107);
		F63869B5.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F63869B5.Name = "nudDelayFrom";
		F63869B5.Size = new System.Drawing.Size(56, 23);
		F63869B5.TabIndex = 1;
		AFB2FB92.Location = new System.Drawing.Point(132, 78);
		AFB2FB92.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AFB2FB92.Name = "nudSoLuongFrom";
		AFB2FB92.Size = new System.Drawing.Size(56, 23);
		AFB2FB92.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(132, 49);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(153, 23);
		txtTenHanhDong.TabIndex = 0;
		F9899118.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F9899118.Location = new System.Drawing.Point(194, 109);
		F9899118.Name = "label9";
		F9899118.Size = new System.Drawing.Size(29, 16);
		F9899118.TabIndex = 37;
		F9899118.Text = ">";
		F9899118.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A32E398C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A32E398C.Location = new System.Drawing.Point(194, 80);
		A32E398C.Name = "label3";
		A32E398C.Size = new System.Drawing.Size(29, 16);
		A32E398C.TabIndex = 37;
		A32E398C.Text = ">";
		A32E398C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(27, 109);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(87, 16);
		label6.TabIndex = 32;
		label6.Text = "Gia\u0303n ca\u0301ch (s):";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(100, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng/nho\u0301m:";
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
		btnCancel.Location = new System.Drawing.Point(168, 331);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(CD1279B8);
		F3915005.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F3915005.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F3915005.Cursor = System.Windows.Forms.Cursors.Hand;
		F3915005.FlatAppearance.BorderSize = 0;
		F3915005.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F3915005.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F3915005.ForeColor = System.Drawing.Color.White;
		F3915005.Location = new System.Drawing.Point(57, 331);
		F3915005.Name = "btnAdd";
		F3915005.Size = new System.Drawing.Size(92, 29);
		F3915005.TabIndex = 6;
		F3915005.Text = "Thêm";
		F3915005.UseVisualStyleBackColor = false;
		F3915005.Click += new System.EventHandler(E01CFB0A);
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
		bunifuCards1.Size = new System.Drawing.Size(314, 37);
		bunifuCards1.TabIndex = 28;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 0;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 0;
		toolTip_0.ShowAlways = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(317, 371);
		base.Controls.Add(BF0B6A21);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDMoiBanBeVaoNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(A92018A5);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)F0A70331).EndInit();
		BF0B6A21.ResumeLayout(false);
		BF0B6A21.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)EC87A80A).EndInit();
		((System.ComponentModel.ISupportInitialize)F63869B5).EndInit();
		((System.ComponentModel.ISupportInitialize)AFB2FB92).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
