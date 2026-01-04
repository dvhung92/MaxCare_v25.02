using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDXemStory : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string E63D9B1A;

	internal string B024C232;

	internal int int_0;

	internal static bool bool_0;

	internal List<CheckBox> list_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl E211B293;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown F2894427;

	internal NumericUpDown F9929BBA;

	internal NumericUpDown AF336A95;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox E18AB3BF;

	internal Label label7;

	internal Label label3;

	internal Label FA960E0A;

	internal Label label2;

	internal Label CF0483A2;

	internal Button btnCancel;

	internal Button F4B57083;

	internal BunifuCards E3022F31;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel E1182F2A;

	internal CheckBox ckbComment;

	internal CheckBox CE38FF84;

	internal RichTextBox txtComment;

	internal Label lblComment;

	internal Panel plInteract;

	internal Panel panel7;

	internal RadioButton A08B61B9;

	internal RadioButton radioButton4;

	internal Label label26;

	internal CheckBox ckbAngry;

	internal CheckBox ckbSad;

	internal CheckBox A5958C95;

	internal CheckBox EF11A825;

	internal CheckBox ckbCare;

	internal CheckBox ckbLove;

	internal CheckBox EDA76B3B;

	public fHDXemStory(string A8388A31, int E6A67105 = 0, string string_1 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = A8388A31;
		B024C232 = string_1;
		int_0 = E6A67105;
		string b731741D = base.Name.Substring(1);
		string string_2 = "";
		switch (E6A67105)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", b731741D);
			E63D9B1A = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			E18AB3BF.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_1);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			F4B57083.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			E18AB3BF.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
		list_0 = new List<CheckBox> { EDA76B3B, ckbLove, ckbCare, EF11A825, A5958C95, ckbSad, ckbAngry };
	}

	private void CE064C18(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = gclass8_0.method_4("nudSoLuongFrom", 1);
			F9929BBA.Value = gclass8_0.method_4("nudSoLuongTo", 3);
			AF336A95.Value = gclass8_0.method_4("nudDelayFrom", 3);
			F2894427.Value = gclass8_0.method_4("nudDelayTo", 5);
			CE38FF84.Checked = gclass8_0.method_5("ckbInteract");
			string text = gclass8_0.method_1("typeReaction", "Like");
			if (GClass6.A634CC94(text.Replace("|", "")))
			{
				if (!text.Contains("|"))
				{
					text = string.Join("|", text.ToArray());
				}
				List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
				for (int i = 0; i < list.Count; i++)
				{
					text = text.Replace(i.ToString(), list[i]);
				}
			}
			List<string> list2 = text.Split('|').ToList();
			for (int j = 0; j < list2.Count; j++)
			{
				foreach (CheckBox item in list_0)
				{
					if (item.Name.Substring(3) == list2[j])
					{
						item.Checked = true;
					}
				}
			}
			ckbComment.Checked = gclass8_0.method_5("ckbComment");
			txtComment.Text = gclass8_0.method_1("txtComment");
		}
		catch
		{
		}
		method_0();
	}

	private void B909D9B2(object sender, EventArgs e)
	{
		Close();
	}

	private void F4B57083_Click(object sender, EventArgs e)
	{
		string text = E18AB3BF.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		if (ckbComment.Checked)
		{
			List<string> list = txtComment.Lines.ToList();
			list = GClass6.smethod_31(list);
			if (list.Count == 0)
			{
				GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p nô\u0323i dung bi\u0300nh luâ\u0323n!", 3);
				return;
			}
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", F9929BBA.Value);
		gClass.method_6("nudDelayFrom", AF336A95.Value);
		gClass.method_6("nudDelayTo", F2894427.Value);
		gClass.method_6("ckbInteract", CE38FF84.Checked);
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
		string text3 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, E63D9B1A, text3))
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
			if (Class144.smethod_11(B024C232, text, text3))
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

	private void EF0ABCA3(object sender, EventArgs e)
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

	private void method_0()
	{
		CE38FF84_CheckedChanged(null, null);
		ckbComment_CheckedChanged(null, null);
	}

	private void CE38FF84_CheckedChanged(object sender, EventArgs e)
	{
		plInteract.Enabled = CE38FF84.Checked;
	}

	private void ckbComment_CheckedChanged(object sender, EventArgs e)
	{
		E1182F2A.Enabled = ckbComment.Checked;
	}

	private void txtComment_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment);
	}

	protected override void Dispose(bool BA988202)
	{
		if (BA988202 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(BA988202);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDXemStory));
		E211B293 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		E1182F2A = new System.Windows.Forms.Panel();
		ckbComment = new System.Windows.Forms.CheckBox();
		CE38FF84 = new System.Windows.Forms.CheckBox();
		F2894427 = new System.Windows.Forms.NumericUpDown();
		F9929BBA = new System.Windows.Forms.NumericUpDown();
		AF336A95 = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		E18AB3BF = new System.Windows.Forms.TextBox();
		label7 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		FA960E0A = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		CF0483A2 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		F4B57083 = new System.Windows.Forms.Button();
		E3022F31 = new Bunifu.Framework.UI.BunifuCards();
		txtComment = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		plInteract = new System.Windows.Forms.Panel();
		panel7 = new System.Windows.Forms.Panel();
		A08B61B9 = new System.Windows.Forms.RadioButton();
		radioButton4 = new System.Windows.Forms.RadioButton();
		label26 = new System.Windows.Forms.Label();
		ckbAngry = new System.Windows.Forms.CheckBox();
		ckbSad = new System.Windows.Forms.CheckBox();
		A5958C95 = new System.Windows.Forms.CheckBox();
		EF11A825 = new System.Windows.Forms.CheckBox();
		ckbCare = new System.Windows.Forms.CheckBox();
		ckbLove = new System.Windows.Forms.CheckBox();
		EDA76B3B = new System.Windows.Forms.CheckBox();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		E1182F2A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)F2894427).BeginInit();
		((System.ComponentModel.ISupportInitialize)F9929BBA).BeginInit();
		((System.ComponentModel.ISupportInitialize)AF336A95).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		E3022F31.SuspendLayout();
		plInteract.SuspendLayout();
		panel7.SuspendLayout();
		SuspendLayout();
		E211B293.Fixed = true;
		E211B293.Horizontal = true;
		E211B293.TargetControl = bunifuCustomLabel1;
		E211B293.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(391, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Xem Story";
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
		pnlHeader.Size = new System.Drawing.Size(391, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(360, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(B909D9B2);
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
		panel1.Controls.Add(plInteract);
		panel1.Controls.Add(E1182F2A);
		panel1.Controls.Add(ckbComment);
		panel1.Controls.Add(CE38FF84);
		panel1.Controls.Add(F2894427);
		panel1.Controls.Add(F9929BBA);
		panel1.Controls.Add(AF336A95);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(E18AB3BF);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(FA960E0A);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(CF0483A2);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(F4B57083);
		panel1.Controls.Add(E3022F31);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(394, 438);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		E1182F2A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E1182F2A.Controls.Add(txtComment);
		E1182F2A.Controls.Add(lblComment);
		E1182F2A.Location = new System.Drawing.Point(48, 217);
		E1182F2A.Name = "plComment";
		E1182F2A.Size = new System.Drawing.Size(310, 164);
		E1182F2A.TabIndex = 8;
		ckbComment.AutoSize = true;
		ckbComment.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbComment.Location = new System.Drawing.Point(30, 195);
		ckbComment.Name = "ckbComment";
		ckbComment.Size = new System.Drawing.Size(127, 20);
		ckbComment.TabIndex = 7;
		ckbComment.Text = "Bi\u0300nh luâ\u0323n văn bản";
		ckbComment.UseVisualStyleBackColor = true;
		ckbComment.CheckedChanged += new System.EventHandler(ckbComment_CheckedChanged);
		CE38FF84.AutoSize = true;
		CE38FF84.Cursor = System.Windows.Forms.Cursors.Hand;
		CE38FF84.Location = new System.Drawing.Point(30, 135);
		CE38FF84.Name = "ckbInteract";
		CE38FF84.Size = new System.Drawing.Size(112, 20);
		CE38FF84.TabIndex = 5;
		CE38FF84.Text = "Ba\u0300y to\u0309 ca\u0309m xu\u0301c";
		CE38FF84.UseVisualStyleBackColor = true;
		CE38FF84.CheckedChanged += new System.EventHandler(CE38FF84_CheckedChanged);
		F2894427.Location = new System.Drawing.Point(229, 107);
		F2894427.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F2894427.Name = "nudDelayTo";
		F2894427.Size = new System.Drawing.Size(56, 23);
		F2894427.TabIndex = 4;
		F9929BBA.Location = new System.Drawing.Point(229, 78);
		F9929BBA.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		F9929BBA.Name = "nudSoLuongTo";
		F9929BBA.Size = new System.Drawing.Size(56, 23);
		F9929BBA.TabIndex = 2;
		AF336A95.Location = new System.Drawing.Point(132, 107);
		AF336A95.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		AF336A95.Name = "nudDelayFrom";
		AF336A95.Size = new System.Drawing.Size(56, 23);
		AF336A95.TabIndex = 3;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		E18AB3BF.Location = new System.Drawing.Point(132, 49);
		E18AB3BF.Name = "txtTenHanhDong";
		E18AB3BF.Size = new System.Drawing.Size(153, 23);
		E18AB3BF.TabIndex = 0;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 38;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		FA960E0A.AutoSize = true;
		FA960E0A.Location = new System.Drawing.Point(27, 109);
		FA960E0A.Name = "label5";
		FA960E0A.Size = new System.Drawing.Size(87, 16);
		FA960E0A.TabIndex = 34;
		FA960E0A.Text = "Gia\u0303n ca\u0301ch (s):";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(95, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng story:";
		CF0483A2.AutoSize = true;
		CF0483A2.Location = new System.Drawing.Point(27, 52);
		CF0483A2.Name = "label1";
		CF0483A2.Size = new System.Drawing.Size(98, 16);
		CF0483A2.TabIndex = 31;
		CF0483A2.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(207, 396);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(EF0ABCA3);
		F4B57083.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F4B57083.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F4B57083.Cursor = System.Windows.Forms.Cursors.Hand;
		F4B57083.FlatAppearance.BorderSize = 0;
		F4B57083.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F4B57083.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F4B57083.ForeColor = System.Drawing.Color.White;
		F4B57083.Location = new System.Drawing.Point(100, 396);
		F4B57083.Name = "btnAdd";
		F4B57083.Size = new System.Drawing.Size(92, 29);
		F4B57083.TabIndex = 9;
		F4B57083.Text = "Thêm";
		F4B57083.UseVisualStyleBackColor = false;
		F4B57083.Click += new System.EventHandler(F4B57083_Click);
		E3022F31.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E3022F31.BackColor = System.Drawing.Color.White;
		E3022F31.BorderRadius = 0;
		E3022F31.BottomSahddow = true;
		E3022F31.color = System.Drawing.Color.DarkViolet;
		E3022F31.Controls.Add(pnlHeader);
		E3022F31.LeftSahddow = false;
		E3022F31.Location = new System.Drawing.Point(1, 0);
		E3022F31.Name = "bunifuCards1";
		E3022F31.RightSahddow = true;
		E3022F31.ShadowDepth = 20;
		E3022F31.Size = new System.Drawing.Size(391, 37);
		E3022F31.TabIndex = 28;
		txtComment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtComment.Location = new System.Drawing.Point(5, 24);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(298, 135);
		txtComment.TabIndex = 3;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(txtComment_TextChanged);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(1, 4);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 2;
		lblComment.Text = "Nội dung bình luận (0):";
		plInteract.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plInteract.Controls.Add(ckbAngry);
		plInteract.Controls.Add(ckbSad);
		plInteract.Controls.Add(A5958C95);
		plInteract.Controls.Add(EF11A825);
		plInteract.Controls.Add(ckbCare);
		plInteract.Controls.Add(ckbLove);
		plInteract.Controls.Add(EDA76B3B);
		plInteract.Controls.Add(panel7);
		plInteract.Controls.Add(label26);
		plInteract.Location = new System.Drawing.Point(48, 157);
		plInteract.Name = "plInteract";
		plInteract.Size = new System.Drawing.Size(310, 33);
		plInteract.TabIndex = 180;
		panel7.Controls.Add(A08B61B9);
		panel7.Controls.Add(radioButton4);
		panel7.Location = new System.Drawing.Point(67, 300);
		panel7.Name = "panel7";
		panel7.Size = new System.Drawing.Size(200, 43);
		panel7.TabIndex = 43;
		A08B61B9.AutoSize = true;
		A08B61B9.Checked = true;
		A08B61B9.Cursor = System.Windows.Forms.Cursors.Hand;
		A08B61B9.Location = new System.Drawing.Point(3, 2);
		A08B61B9.Name = "radioButton3";
		A08B61B9.Size = new System.Drawing.Size(201, 20);
		A08B61B9.TabIndex = 3;
		A08B61B9.TabStop = true;
		A08B61B9.Text = "Comment theo thứ tự nội dung";
		A08B61B9.UseVisualStyleBackColor = true;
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
		ckbAngry.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbAngry.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbAngry.Image = B912121A.DBAE2110;
		ckbAngry.Location = new System.Drawing.Point(266, 0);
		ckbAngry.Name = "ckbAngry";
		ckbAngry.Size = new System.Drawing.Size(40, 30);
		ckbAngry.TabIndex = 186;
		ckbAngry.Tag = "Angry";
		ckbAngry.UseVisualStyleBackColor = true;
		ckbSad.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbSad.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbSad.Image = B912121A.Bitmap_174;
		ckbSad.Location = new System.Drawing.Point(222, 0);
		ckbSad.Name = "ckbSad";
		ckbSad.Size = new System.Drawing.Size(40, 30);
		ckbSad.TabIndex = 185;
		ckbSad.Tag = "Sad";
		ckbSad.UseVisualStyleBackColor = true;
		A5958C95.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		A5958C95.Cursor = System.Windows.Forms.Cursors.Hand;
		A5958C95.Image = B912121A.A10FE43A;
		A5958C95.Location = new System.Drawing.Point(178, 0);
		A5958C95.Name = "ckbWow";
		A5958C95.Size = new System.Drawing.Size(40, 30);
		A5958C95.TabIndex = 184;
		A5958C95.Tag = "Wow";
		A5958C95.UseVisualStyleBackColor = true;
		EF11A825.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EF11A825.Cursor = System.Windows.Forms.Cursors.Hand;
		EF11A825.Image = B912121A.Bitmap_37;
		EF11A825.Location = new System.Drawing.Point(134, 0);
		EF11A825.Name = "ckbHaha";
		EF11A825.Size = new System.Drawing.Size(40, 30);
		EF11A825.TabIndex = 183;
		EF11A825.Tag = "Haha";
		EF11A825.UseVisualStyleBackColor = true;
		ckbCare.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbCare.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbCare.Image = B912121A.Bitmap_12;
		ckbCare.Location = new System.Drawing.Point(90, 0);
		ckbCare.Name = "ckbCare";
		ckbCare.Size = new System.Drawing.Size(40, 30);
		ckbCare.TabIndex = 182;
		ckbCare.Tag = "Care";
		ckbCare.UseVisualStyleBackColor = true;
		ckbLove.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		ckbLove.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbLove.Image = B912121A.F739D11D;
		ckbLove.Location = new System.Drawing.Point(46, 0);
		ckbLove.Name = "ckbLove";
		ckbLove.Size = new System.Drawing.Size(40, 30);
		ckbLove.TabIndex = 181;
		ckbLove.Tag = "Love";
		ckbLove.UseVisualStyleBackColor = true;
		EDA76B3B.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EDA76B3B.Cursor = System.Windows.Forms.Cursors.Hand;
		EDA76B3B.Image = B912121A.Bitmap_158;
		EDA76B3B.Location = new System.Drawing.Point(2, 0);
		EDA76B3B.Name = "ckbLike";
		EDA76B3B.Size = new System.Drawing.Size(40, 30);
		EDA76B3B.TabIndex = 180;
		EDA76B3B.Tag = "Like";
		EDA76B3B.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(394, 438);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDXemStory";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(CE064C18);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		E1182F2A.ResumeLayout(false);
		E1182F2A.PerformLayout();
		((System.ComponentModel.ISupportInitialize)F2894427).EndInit();
		((System.ComponentModel.ISupportInitialize)F9929BBA).EndInit();
		((System.ComponentModel.ISupportInitialize)AF336A95).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		E3022F31.ResumeLayout(false);
		plInteract.ResumeLayout(false);
		plInteract.PerformLayout();
		panel7.ResumeLayout(false);
		panel7.PerformLayout();
		ResumeLayout(false);
	}
}
