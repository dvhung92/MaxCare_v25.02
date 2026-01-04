using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDTuongTacLivestream : Form
{
	internal GClass8 gclass8_0;

	internal List<CheckBox> list_0;

	internal string string_0;

	internal string string_1;

	internal string DE8E738E;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer E0AED80E = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl C2242F2E;

	internal Panel CB0B362E;

	internal NumericUpDown A7B0D1BD;

	internal NumericUpDown nudTimeFrom;

	internal TextBox EA97C321;

	internal Label label3;

	internal Label label2;

	internal Label E82B02A0;

	internal Button EB02D5B7;

	internal Button AAB6E9B2;

	internal BunifuCards bunifuCards1;

	internal Panel E00C8C9C;

	internal Button F58A6A16;

	internal PictureBox E8BFAF10;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel plComment;

	internal CheckBox B794082B;

	internal CheckBox ckbInteract;

	internal NumericUpDown nudLapLaiTuongTacDelayTo;

	internal Label D438CC1D;

	internal NumericUpDown nudLapLaiTuongTacDelayFrom;

	internal Label label6;

	internal TextBox BF92C4A9;

	internal Label label9;

	internal CheckBox F92180B6;

	internal Panel plInteract;

	internal CheckBox ckbGian;

	internal CheckBox ckbBuon;

	internal CheckBox ckbWow;

	internal CheckBox ckbHaha;

	internal CheckBox ckbThuong;

	internal CheckBox ckbTym;

	internal CheckBox ckbLike;

	internal Panel panel7;

	internal RadioButton E1324B34;

	internal RadioButton radioButton4;

	internal Label CA2108AD;

	internal RichTextBox txtComment;

	internal Label label11;

	internal Label FFB6F3A8;

	internal Panel plLapLaiTuongTac;

	internal Panel EB133A0A;

	internal RadioButton radioButton1;

	internal RadioButton radioButton2;

	internal CheckBox ckbLapLaiTuongTacInteract;

	internal CheckBox ckbLapLaiTuongTacComment;

	internal Label label4;

	internal CheckBox ckbLapLaiTuongTac;

	public fHDTuongTacLivestream(string F08260AC, int int_1 = 0, string CF34B636 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = F08260AC;
		DE8E738E = CF34B636;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Tương tác Livestream";
		if (Class144.B6210A2D("", text).Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\",\"MoTa\") VALUES ('" + text + "', '" + text2 + "');");
		}
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			text3 = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			EA97C321.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(CF34B636);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			AAB6E9B2.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			EA97C321.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
		list_0 = new List<CheckBox> { ckbLike, ckbTym, ckbThuong, ckbHaha, ckbWow, ckbBuon, ckbGian };
	}

	private void C31F1830(object sender, EventArgs e)
	{
		try
		{
			BF92C4A9.Text = gclass8_0.method_1("txtLinkVideo");
			nudTimeFrom.Value = gclass8_0.method_4("nudTimeFrom", 30);
			A7B0D1BD.Value = gclass8_0.method_4("nudTimeTo", 30);
			ckbInteract.Checked = gclass8_0.method_5("ckbInteract");
			string text = gclass8_0.method_1("typeReaction");
			new List<CheckBox> { ckbLike, ckbTym, ckbHaha, ckbWow, ckbBuon, ckbGian };
			for (int i = 0; i < list_0.Count; i++)
			{
				list_0[i].Checked = text.Split('|').Contains(i.ToString());
			}
			B794082B.Checked = gclass8_0.method_5("ckbComment");
			txtComment.Text = gclass8_0.method_1("txtComment");
			F92180B6.Checked = gclass8_0.method_5("ckbTuDongXoaNoiDung");
			ckbLapLaiTuongTac.Checked = gclass8_0.method_5("ckbLapLaiTuongTac");
			nudLapLaiTuongTacDelayFrom.Value = gclass8_0.method_4("nudLapLaiTuongTacDelayFrom", 10);
			nudLapLaiTuongTacDelayTo.Value = gclass8_0.method_4("nudLapLaiTuongTacDelayTo", 10);
			ckbLapLaiTuongTacInteract.Checked = gclass8_0.method_5("ckbLapLaiTuongTacInteract");
			ckbLapLaiTuongTacComment.Checked = gclass8_0.method_5("ckbLapLaiTuongTacComment");
		}
		catch
		{
		}
		method_0();
	}

	private void F58A6A16_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F23B718E(object sender, EventArgs e)
	{
		string text = EA97C321.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!");
			return;
		}
		if (B794082B.Checked)
		{
			List<string> list = txtComment.Lines.ToList();
			list = GClass6.smethod_31(list);
			if (list.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p nô\u0323i dung bi\u0300nh luâ\u0323n!");
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("txtLinkVideo", BF92C4A9.Text.Trim());
		gClass.method_6("nudTimeFrom", nudTimeFrom.Value);
		gClass.method_6("nudTimeTo", A7B0D1BD.Value);
		gClass.method_6("ckbInteract", ckbInteract.Checked);
		string text2 = "";
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].Checked)
			{
				text2 = text2 + i + "|";
			}
		}
		gClass.method_6("typeReaction", text2.TrimEnd('|'));
		gClass.method_6("ckbComment", B794082B.Checked);
		gClass.method_6("txtComment", txtComment.Text.Trim());
		gClass.method_6("ckbTuDongXoaNoiDung", F92180B6.Checked);
		gClass.method_6("ckbLapLaiTuongTac", ckbLapLaiTuongTac.Checked);
		gClass.method_6("nudLapLaiTuongTacDelayFrom", nudLapLaiTuongTacDelayFrom.Value);
		gClass.method_6("nudLapLaiTuongTacDelayTo", nudLapLaiTuongTacDelayTo.Value);
		gClass.method_6("ckbLapLaiTuongTacInteract", ckbLapLaiTuongTacInteract.Checked);
		gClass.method_6("ckbLapLaiTuongTacComment", ckbLapLaiTuongTacComment.Checked);
		string text3 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, text3))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!");
				}
			}
		}
		else if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?") == DialogResult.Yes)
		{
			if (Class144.smethod_11(DE8E738E, text, text3))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!");
			}
		}
	}

	private void EB02D5B7_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F6AE41BC(object sender, PaintEventArgs e)
	{
		if (CB0B362E.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, CB0B362E.ClientSize.Width - num, CB0B362E.ClientSize.Height - num));
		}
	}

	private void method_0()
	{
		ED0CB6A4(null, null);
		B794082B_CheckedChanged(null, null);
		ckbLapLaiTuongTac_CheckedChanged(null, null);
	}

	private void ED0CB6A4(object sender, EventArgs e)
	{
		plInteract.Enabled = ckbInteract.Checked;
		if (ckbInteract.Checked)
		{
			ckbLapLaiTuongTacInteract.Enabled = true;
			return;
		}
		ckbLapLaiTuongTacInteract.Checked = false;
		ckbLapLaiTuongTacInteract.Enabled = false;
	}

	private void B794082B_CheckedChanged(object sender, EventArgs e)
	{
		plComment.Enabled = B794082B.Checked;
		if (B794082B.Checked)
		{
			ckbLapLaiTuongTacComment.Enabled = true;
			return;
		}
		ckbLapLaiTuongTacComment.Checked = false;
		ckbLapLaiTuongTacComment.Enabled = false;
	}

	private void AE379592(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, FFB6F3A8);
	}

	private void ckbLapLaiTuongTac_CheckedChanged(object sender, EventArgs e)
	{
		plLapLaiTuongTac.Enabled = ckbLapLaiTuongTac.Checked;
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && E0AED80E != null)
		{
			E0AED80E.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		E0AED80E = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDTuongTacLivestream));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(E0AED80E);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		C2242F2E = new Bunifu.Framework.UI.BunifuDragControl(E0AED80E);
		E00C8C9C = new System.Windows.Forms.Panel();
		F58A6A16 = new System.Windows.Forms.Button();
		E8BFAF10 = new System.Windows.Forms.PictureBox();
		CB0B362E = new System.Windows.Forms.Panel();
		plLapLaiTuongTac = new System.Windows.Forms.Panel();
		nudLapLaiTuongTacDelayTo = new System.Windows.Forms.NumericUpDown();
		EB133A0A = new System.Windows.Forms.Panel();
		radioButton1 = new System.Windows.Forms.RadioButton();
		radioButton2 = new System.Windows.Forms.RadioButton();
		ckbLapLaiTuongTacInteract = new System.Windows.Forms.CheckBox();
		D438CC1D = new System.Windows.Forms.Label();
		ckbLapLaiTuongTacComment = new System.Windows.Forms.CheckBox();
		nudLapLaiTuongTacDelayFrom = new System.Windows.Forms.NumericUpDown();
		label4 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		plInteract = new System.Windows.Forms.Panel();
		ckbGian = new System.Windows.Forms.CheckBox();
		ckbBuon = new System.Windows.Forms.CheckBox();
		ckbWow = new System.Windows.Forms.CheckBox();
		ckbHaha = new System.Windows.Forms.CheckBox();
		ckbThuong = new System.Windows.Forms.CheckBox();
		ckbTym = new System.Windows.Forms.CheckBox();
		ckbLike = new System.Windows.Forms.CheckBox();
		panel7 = new System.Windows.Forms.Panel();
		E1324B34 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		CA2108AD = new System.Windows.Forms.Label();
		plComment = new System.Windows.Forms.Panel();
		txtComment = new System.Windows.Forms.RichTextBox();
		label11 = new System.Windows.Forms.Label();
		FFB6F3A8 = new System.Windows.Forms.Label();
		F92180B6 = new System.Windows.Forms.CheckBox();
		ckbLapLaiTuongTac = new System.Windows.Forms.CheckBox();
		B794082B = new System.Windows.Forms.CheckBox();
		ckbInteract = new System.Windows.Forms.CheckBox();
		A7B0D1BD = new System.Windows.Forms.NumericUpDown();
		nudTimeFrom = new System.Windows.Forms.NumericUpDown();
		BF92C4A9 = new System.Windows.Forms.TextBox();
		EA97C321 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		E82B02A0 = new System.Windows.Forms.Label();
		EB02D5B7 = new System.Windows.Forms.Button();
		AAB6E9B2 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E00C8C9C.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E8BFAF10).BeginInit();
		CB0B362E.SuspendLayout();
		plLapLaiTuongTac.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLapLaiTuongTacDelayTo).BeginInit();
		EB133A0A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudLapLaiTuongTacDelayFrom).BeginInit();
		plInteract.SuspendLayout();
		panel7.SuspendLayout();
		plComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A7B0D1BD).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).BeginInit();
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(388, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Tương tác Livestream";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C2242F2E.Fixed = true;
		C2242F2E.Horizontal = true;
		C2242F2E.TargetControl = E00C8C9C;
		C2242F2E.Vertical = true;
		E00C8C9C.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E00C8C9C.BackColor = System.Drawing.Color.White;
		E00C8C9C.Controls.Add(F58A6A16);
		E00C8C9C.Controls.Add(E8BFAF10);
		E00C8C9C.Controls.Add(bunifuCustomLabel1);
		E00C8C9C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E00C8C9C.Location = new System.Drawing.Point(0, 3);
		E00C8C9C.Name = "pnlHeader";
		E00C8C9C.Size = new System.Drawing.Size(388, 31);
		E00C8C9C.TabIndex = 9;
		F58A6A16.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		F58A6A16.Cursor = System.Windows.Forms.Cursors.Hand;
		F58A6A16.FlatAppearance.BorderSize = 0;
		F58A6A16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F58A6A16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F58A6A16.ForeColor = System.Drawing.Color.White;
		F58A6A16.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		F58A6A16.Location = new System.Drawing.Point(357, 1);
		F58A6A16.Name = "button1";
		F58A6A16.Size = new System.Drawing.Size(30, 30);
		F58A6A16.TabIndex = 77;
		F58A6A16.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F58A6A16.UseVisualStyleBackColor = true;
		F58A6A16.Click += new System.EventHandler(F58A6A16_Click);
		E8BFAF10.Cursor = System.Windows.Forms.Cursors.Default;
		E8BFAF10.Image = B912121A.D7043492;
		E8BFAF10.Location = new System.Drawing.Point(3, 2);
		E8BFAF10.Name = "pictureBox1";
		E8BFAF10.Size = new System.Drawing.Size(34, 27);
		E8BFAF10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		E8BFAF10.TabIndex = 76;
		E8BFAF10.TabStop = false;
		CB0B362E.BackColor = System.Drawing.Color.White;
		CB0B362E.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		CB0B362E.Controls.Add(plLapLaiTuongTac);
		CB0B362E.Controls.Add(plInteract);
		CB0B362E.Controls.Add(plComment);
		CB0B362E.Controls.Add(ckbLapLaiTuongTac);
		CB0B362E.Controls.Add(B794082B);
		CB0B362E.Controls.Add(ckbInteract);
		CB0B362E.Controls.Add(A7B0D1BD);
		CB0B362E.Controls.Add(nudTimeFrom);
		CB0B362E.Controls.Add(BF92C4A9);
		CB0B362E.Controls.Add(EA97C321);
		CB0B362E.Controls.Add(label3);
		CB0B362E.Controls.Add(label9);
		CB0B362E.Controls.Add(label2);
		CB0B362E.Controls.Add(E82B02A0);
		CB0B362E.Controls.Add(EB02D5B7);
		CB0B362E.Controls.Add(AAB6E9B2);
		CB0B362E.Controls.Add(bunifuCards1);
		CB0B362E.Cursor = System.Windows.Forms.Cursors.Arrow;
		CB0B362E.Dock = System.Windows.Forms.DockStyle.Fill;
		CB0B362E.Location = new System.Drawing.Point(0, 0);
		CB0B362E.Name = "panel1";
		CB0B362E.Size = new System.Drawing.Size(391, 544);
		CB0B362E.TabIndex = 0;
		CB0B362E.Paint += new System.Windows.Forms.PaintEventHandler(F6AE41BC);
		plLapLaiTuongTac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plLapLaiTuongTac.Controls.Add(nudLapLaiTuongTacDelayTo);
		plLapLaiTuongTac.Controls.Add(EB133A0A);
		plLapLaiTuongTac.Controls.Add(ckbLapLaiTuongTacInteract);
		plLapLaiTuongTac.Controls.Add(D438CC1D);
		plLapLaiTuongTac.Controls.Add(ckbLapLaiTuongTacComment);
		plLapLaiTuongTac.Controls.Add(nudLapLaiTuongTacDelayFrom);
		plLapLaiTuongTac.Controls.Add(label4);
		plLapLaiTuongTac.Controls.Add(label6);
		plLapLaiTuongTac.Location = new System.Drawing.Point(48, 426);
		plLapLaiTuongTac.Name = "plLapLaiTuongTac";
		plLapLaiTuongTac.Size = new System.Drawing.Size(310, 59);
		plLapLaiTuongTac.TabIndex = 180;
		nudLapLaiTuongTacDelayTo.Cursor = System.Windows.Forms.Cursors.Hand;
		nudLapLaiTuongTacDelayTo.Location = new System.Drawing.Point(185, 4);
		nudLapLaiTuongTacDelayTo.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		nudLapLaiTuongTacDelayTo.Name = "nudLapLaiTuongTacDelayTo";
		nudLapLaiTuongTacDelayTo.Size = new System.Drawing.Size(56, 23);
		nudLapLaiTuongTacDelayTo.TabIndex = 22;
		EB133A0A.Controls.Add(radioButton1);
		EB133A0A.Controls.Add(radioButton2);
		EB133A0A.Location = new System.Drawing.Point(67, 300);
		EB133A0A.Name = "panel3";
		EB133A0A.Size = new System.Drawing.Size(200, 43);
		EB133A0A.TabIndex = 43;
		radioButton1.AutoSize = true;
		radioButton1.Checked = true;
		radioButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton1.Location = new System.Drawing.Point(3, 2);
		radioButton1.Name = "radioButton1";
		radioButton1.Size = new System.Drawing.Size(201, 20);
		radioButton1.TabIndex = 3;
		radioButton1.TabStop = true;
		radioButton1.Text = "Comment theo thứ tự nội dung";
		radioButton1.UseVisualStyleBackColor = true;
		radioButton2.AutoSize = true;
		radioButton2.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton2.Location = new System.Drawing.Point(3, 23);
		radioButton2.Name = "radioButton2";
		radioButton2.Size = new System.Drawing.Size(200, 20);
		radioButton2.TabIndex = 3;
		radioButton2.Text = "Comment ngẫu nhiên nội dung";
		radioButton2.UseVisualStyleBackColor = true;
		ckbLapLaiTuongTacInteract.AutoSize = true;
		ckbLapLaiTuongTacInteract.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLapLaiTuongTacInteract.Location = new System.Drawing.Point(6, 32);
		ckbLapLaiTuongTacInteract.Name = "ckbLapLaiTuongTacInteract";
		ckbLapLaiTuongTacInteract.Size = new System.Drawing.Size(112, 20);
		ckbLapLaiTuongTacInteract.TabIndex = 5;
		ckbLapLaiTuongTacInteract.Text = "Ba\u0300y to\u0309 ca\u0309m xu\u0301c";
		ckbLapLaiTuongTacInteract.UseVisualStyleBackColor = true;
		ckbLapLaiTuongTacInteract.CheckedChanged += new System.EventHandler(ED0CB6A4);
		D438CC1D.AutoSize = true;
		D438CC1D.Location = new System.Drawing.Point(2, 6);
		D438CC1D.Name = "lblmc1";
		D438CC1D.Size = new System.Drawing.Size(92, 16);
		D438CC1D.TabIndex = 18;
		D438CC1D.Text = "Delay time (s):";
		ckbLapLaiTuongTacComment.AutoSize = true;
		ckbLapLaiTuongTacComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLapLaiTuongTacComment.Location = new System.Drawing.Point(134, 32);
		ckbLapLaiTuongTacComment.Name = "ckbLapLaiTuongTacComment";
		ckbLapLaiTuongTacComment.Size = new System.Drawing.Size(81, 20);
		ckbLapLaiTuongTacComment.TabIndex = 7;
		ckbLapLaiTuongTacComment.Text = "Comment";
		ckbLapLaiTuongTacComment.UseVisualStyleBackColor = true;
		ckbLapLaiTuongTacComment.CheckedChanged += new System.EventHandler(B794082B_CheckedChanged);
		nudLapLaiTuongTacDelayFrom.Cursor = System.Windows.Forms.Cursors.Hand;
		nudLapLaiTuongTacDelayFrom.Location = new System.Drawing.Point(94, 4);
		nudLapLaiTuongTacDelayFrom.Maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		nudLapLaiTuongTacDelayFrom.Name = "nudLapLaiTuongTacDelayFrom";
		nudLapLaiTuongTacDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudLapLaiTuongTacDelayFrom.TabIndex = 21;
		label4.AutoSize = true;
		label4.Location = new System.Drawing.Point(4, 302);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(64, 16);
		label4.TabIndex = 2;
		label4.Text = "Tùy chọn:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label6.Location = new System.Drawing.Point(159, 5);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(18, 16);
		label6.TabIndex = 20;
		label6.Text = ">";
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(ckbGian);
		plInteract.Controls.Add(ckbBuon);
		plInteract.Controls.Add(ckbWow);
		plInteract.Controls.Add(ckbHaha);
		plInteract.Controls.Add(ckbThuong);
		plInteract.Controls.Add(ckbTym);
		plInteract.Controls.Add(ckbLike);
		plInteract.Controls.Add(panel7);
		plInteract.Controls.Add(CA2108AD);
		plInteract.Location = new System.Drawing.Point(48, 159);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(310, 33);
		plInteract.TabIndex = 180;
		ckbGian.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbGian.Image = B912121A.DBAE2110;
		ckbGian.Location = new System.Drawing.Point(266, 1);
		ckbGian.Name = "ckbGian";
		ckbGian.Size = new System.Drawing.Size(40, 30);
		ckbGian.TabIndex = 179;
		ckbGian.UseVisualStyleBackColor = true;
		ckbBuon.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbBuon.Image = B912121A.Bitmap_174;
		ckbBuon.Location = new System.Drawing.Point(222, 1);
		ckbBuon.Name = "ckbBuon";
		ckbBuon.Size = new System.Drawing.Size(40, 30);
		ckbBuon.TabIndex = 178;
		ckbBuon.UseVisualStyleBackColor = true;
		ckbWow.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbWow.Image = B912121A.A10FE43A;
		ckbWow.Location = new System.Drawing.Point(178, 1);
		ckbWow.Name = "ckbWow";
		ckbWow.Size = new System.Drawing.Size(40, 30);
		ckbWow.TabIndex = 177;
		ckbWow.UseVisualStyleBackColor = true;
		ckbHaha.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbHaha.Image = B912121A.Bitmap_37;
		ckbHaha.Location = new System.Drawing.Point(134, 1);
		ckbHaha.Name = "ckbHaha";
		ckbHaha.Size = new System.Drawing.Size(40, 30);
		ckbHaha.TabIndex = 176;
		ckbHaha.UseVisualStyleBackColor = true;
		ckbThuong.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbThuong.Image = B912121A.Bitmap_12;
		ckbThuong.Location = new System.Drawing.Point(90, 1);
		ckbThuong.Name = "ckbThuong";
		ckbThuong.Size = new System.Drawing.Size(40, 30);
		ckbThuong.TabIndex = 175;
		ckbThuong.UseVisualStyleBackColor = true;
		ckbTym.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbTym.Image = B912121A.F739D11D;
		ckbTym.Location = new System.Drawing.Point(46, 1);
		ckbTym.Name = "ckbTym";
		ckbTym.Size = new System.Drawing.Size(40, 30);
		ckbTym.TabIndex = 174;
		ckbTym.UseVisualStyleBackColor = true;
		ckbLike.Checked = true;
		ckbLike.CheckState = System.Windows.Forms.CheckState.Checked;
		ckbLike.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLike.Image = B912121A.Bitmap_158;
		ckbLike.Location = new System.Drawing.Point(2, 1);
		ckbLike.Name = "ckbLike";
		ckbLike.Size = new System.Drawing.Size(40, 30);
		ckbLike.TabIndex = 173;
		ckbLike.UseVisualStyleBackColor = true;
		panel7.Controls.Add(E1324B34);
		panel7.Controls.Add(radioButton4);
		panel7.Location = new System.Drawing.Point(67, 300);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(200, 43);
		panel7.TabIndex = 43;
		E1324B34.AutoSize = true;
		E1324B34.Checked = true;
		E1324B34.Cursor = System.Windows.Forms.Cursors.Hand;
		E1324B34.Location = new System.Drawing.Point(3, 2);
		E1324B34.Name = "radioButton3";
		E1324B34.Size = new System.Drawing.Size(201, 20);
		E1324B34.TabIndex = 3;
		E1324B34.TabStop = true;
		E1324B34.Text = "Comment theo thứ tự nội dung";
		E1324B34.UseVisualStyleBackColor = true;
		radioButton4.AutoSize = true;
		radioButton4.Cursor = System.Windows.Forms.Cursors.Hand;
		radioButton4.Location = new System.Drawing.Point(3, 23);
		radioButton4.Name = "radioButton4";
		radioButton4.Size = new System.Drawing.Size(200, 20);
		radioButton4.TabIndex = 3;
		radioButton4.Text = "Comment ngẫu nhiên nội dung";
		radioButton4.UseVisualStyleBackColor = true;
		CA2108AD.AutoSize = true;
		CA2108AD.Location = new System.Drawing.Point(4, 302);
		CA2108AD.Name = "label26";
		CA2108AD.Size = new System.Drawing.Size(64, 16);
		CA2108AD.TabIndex = 2;
		CA2108AD.Text = "Tùy chọn:";
		plComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plComment.Controls.Add(txtComment);
		plComment.Controls.Add(label11);
		plComment.Controls.Add(FFB6F3A8);
		plComment.Controls.Add(F92180B6);
		plComment.Location = new System.Drawing.Point(48, 221);
		plComment.Name = "plComment";
		plComment.Size = new System.Drawing.Size(310, 176);
		plComment.TabIndex = 8;
		txtComment.Location = new System.Drawing.Point(6, 24);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(297, 102);
		txtComment.TabIndex = 199;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(AE379592);
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(4, 129);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(143, 16);
		label11.TabIndex = 197;
		label11.Text = "(Spin nội dung {a|b|c})";
		FFB6F3A8.AutoSize = true;
		FFB6F3A8.Location = new System.Drawing.Point(2, 4);
		FFB6F3A8.Name = "lblComment";
		FFB6F3A8.Size = new System.Drawing.Size(139, 16);
		FFB6F3A8.TabIndex = 198;
		FFB6F3A8.Text = "Nội dung bình luận (0):";
		F92180B6.AutoSize = true;
		F92180B6.Cursor = System.Windows.Forms.Cursors.Hand;
		F92180B6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F92180B6.Location = new System.Drawing.Point(7, 151);
		F92180B6.Name = "ckbTuDongXoaNoiDung";
		F92180B6.Size = new System.Drawing.Size(201, 20);
		F92180B6.TabIndex = 196;
		F92180B6.Text = "Tư\u0323 đô\u0323ng xo\u0301a nô\u0323i dung đa\u0303 dùng";
		F92180B6.UseVisualStyleBackColor = true;
		ckbLapLaiTuongTac.AutoSize = true;
		ckbLapLaiTuongTac.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLapLaiTuongTac.Location = new System.Drawing.Point(30, 403);
		ckbLapLaiTuongTac.Name = "ckbLapLaiTuongTac";
		ckbLapLaiTuongTac.Size = new System.Drawing.Size(121, 20);
		ckbLapLaiTuongTac.TabIndex = 7;
		ckbLapLaiTuongTac.Text = "Lặp lại tương tác";
		ckbLapLaiTuongTac.UseVisualStyleBackColor = true;
		ckbLapLaiTuongTac.CheckedChanged += new System.EventHandler(ckbLapLaiTuongTac_CheckedChanged);
		B794082B.AutoSize = true;
		B794082B.Cursor = System.Windows.Forms.Cursors.Hand;
		B794082B.Location = new System.Drawing.Point(30, 198);
		B794082B.Name = "ckbComment";
		B794082B.Size = new System.Drawing.Size(81, 20);
		B794082B.TabIndex = 7;
		B794082B.Text = "Comment";
		B794082B.UseVisualStyleBackColor = true;
		B794082B.CheckedChanged += new System.EventHandler(B794082B_CheckedChanged);
		ckbInteract.AutoSize = true;
		ckbInteract.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbInteract.Location = new System.Drawing.Point(30, 136);
		ckbInteract.Name = "ckbInteract";
		ckbInteract.Size = new System.Drawing.Size(112, 20);
		ckbInteract.TabIndex = 5;
		ckbInteract.Text = "Ba\u0300y to\u0309 ca\u0309m xu\u0301c";
		ckbInteract.UseVisualStyleBackColor = true;
		ckbInteract.CheckedChanged += new System.EventHandler(ED0CB6A4);
		A7B0D1BD.Location = new System.Drawing.Point(236, 107);
		A7B0D1BD.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A7B0D1BD.Name = "nudTimeTo";
		A7B0D1BD.Size = new System.Drawing.Size(56, 23);
		A7B0D1BD.TabIndex = 2;
		nudTimeFrom.Location = new System.Drawing.Point(143, 107);
		nudTimeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeFrom.Name = "nudTimeFrom";
		nudTimeFrom.Size = new System.Drawing.Size(56, 23);
		nudTimeFrom.TabIndex = 1;
		BF92C4A9.Location = new System.Drawing.Point(143, 78);
		BF92C4A9.Name = "txtLinkVideo";
		BF92C4A9.Size = new System.Drawing.Size(215, 23);
		BF92C4A9.TabIndex = 0;
		EA97C321.Location = new System.Drawing.Point(143, 49);
		EA97C321.Name = "txtTenHanhDong";
		EA97C321.Size = new System.Drawing.Size(215, 23);
		EA97C321.TabIndex = 0;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(203, 109);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(27, 81);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(97, 16);
		label9.TabIndex = 31;
		label9.Text = "Link livestream:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 109);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(113, 16);
		label2.TabIndex = 32;
		label2.Text = "Thời gian xem (s):";
		E82B02A0.AutoSize = true;
		E82B02A0.Location = new System.Drawing.Point(27, 52);
		E82B02A0.Name = "label1";
		E82B02A0.Size = new System.Drawing.Size(98, 16);
		E82B02A0.TabIndex = 31;
		E82B02A0.Text = "Tên ha\u0300nh đô\u0323ng:";
		EB02D5B7.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EB02D5B7.BackColor = System.Drawing.Color.Maroon;
		EB02D5B7.Cursor = System.Windows.Forms.Cursors.Hand;
		EB02D5B7.FlatAppearance.BorderSize = 0;
		EB02D5B7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EB02D5B7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EB02D5B7.ForeColor = System.Drawing.Color.White;
		EB02D5B7.Location = new System.Drawing.Point(203, 500);
		EB02D5B7.Name = "btnCancel";
		EB02D5B7.Size = new System.Drawing.Size(92, 29);
		EB02D5B7.TabIndex = 10;
		EB02D5B7.Text = "Đóng";
		EB02D5B7.UseVisualStyleBackColor = false;
		EB02D5B7.Click += new System.EventHandler(EB02D5B7_Click);
		AAB6E9B2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AAB6E9B2.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		AAB6E9B2.Cursor = System.Windows.Forms.Cursors.Hand;
		AAB6E9B2.FlatAppearance.BorderSize = 0;
		AAB6E9B2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AAB6E9B2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AAB6E9B2.ForeColor = System.Drawing.Color.White;
		AAB6E9B2.Location = new System.Drawing.Point(96, 500);
		AAB6E9B2.Name = "btnAdd";
		AAB6E9B2.Size = new System.Drawing.Size(92, 29);
		AAB6E9B2.TabIndex = 9;
		AAB6E9B2.Text = "Thêm";
		AAB6E9B2.UseVisualStyleBackColor = false;
		AAB6E9B2.Click += new System.EventHandler(F23B718E);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(E00C8C9C);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(388, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(391, 544);
		base.Controls.Add(CB0B362E);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDTuongTacLivestream";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(C31F1830);
		E00C8C9C.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)E8BFAF10).EndInit();
		CB0B362E.ResumeLayout(false);
		CB0B362E.PerformLayout();
		plLapLaiTuongTac.ResumeLayout(false);
		plLapLaiTuongTac.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLapLaiTuongTacDelayTo).EndInit();
		EB133A0A.ResumeLayout(false);
		EB133A0A.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudLapLaiTuongTacDelayFrom).EndInit();
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		plComment.ResumeLayout(false);
		plComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)A7B0D1BD).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
