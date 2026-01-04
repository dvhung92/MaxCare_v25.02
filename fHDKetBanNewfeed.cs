using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKetBanNewfeed : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string B0A28E3D;

	internal string AB27188C;

	internal int int_0;

	internal static bool FB8F499B;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl CDB486A7;

	internal BunifuDragControl C0178202;

	internal Panel D62D0AB8;

	internal NumericUpDown E0294AA0;

	internal NumericUpDown EB31DBBF;

	internal TextBox A5BA0F08;

	internal Label label3;

	internal Label AB1C28BA;

	internal Label EAA68C0F;

	internal Label label1;

	internal Button DBB48330;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown nudDelayFrom;

	internal Label label7;

	internal Label F4AFFC95;

	internal Label label5;

	internal NumericUpDown nudTimesWarning;

	internal Label C5874310;

	internal Label label8;

	public fHDKetBanNewfeed(string string_1, int int_1 = 0, string C2AD332F = "")
	{
		InitializeComponent();
		FB8F499B = false;
		string_0 = string_1;
		AB27188C = C2AD332F;
		int_0 = int_1;
		if (Class144.B6210A2D("", "HDKetBanNewfeed").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDKetBanNewfeed', 'Kết bạn Newfeed');");
		}
		string string_2 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanNewfeed");
			string_2 = dataTable2.Rows[0]["CauHinh"].ToString();
			B0A28E3D = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			A5BA0F08.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(C2AD332F);
			string_2 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			A5BA0F08.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(string_2, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(EAA68C0F);
		GClass18.smethod_0(label3);
		GClass18.smethod_0(AB1C28BA);
		GClass18.smethod_0(label5);
		GClass18.smethod_0(label7);
		GClass18.smethod_0(F4AFFC95);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(DBB48330);
	}

	private void AA2BECA0(object sender, EventArgs e)
	{
		try
		{
			EB31DBBF.Value = gclass8_0.method_4("nudSoLuongFrom", 3);
			E0294AA0.Value = gclass8_0.method_4("nudSoLuongTo", 5);
			nudDelayFrom.Value = gclass8_0.method_4("nudDelayFrom", 3);
			nudDelayTo.Value = gclass8_0.method_4("nudDelayTo", 5);
			nudTimesWarning.Value = gclass8_0.method_4("nudTimesWarning", 3);
		}
		catch
		{
		}
	}

	private void BE249CB5(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = A5BA0F08.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", EB31DBBF.Value);
		gClass.method_6("nudSoLuongTo", E0294AA0.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		gClass.method_6("nudTimesWarning", nudTimesWarning.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, B0A28E3D, text2))
				{
					FB8F499B = true;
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
			if (Class144.smethod_11(AB27188C, text, text2))
			{
				FB8F499B = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void DBB48330_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void D62D0AB8_Paint(object sender, PaintEventArgs e)
	{
		if (D62D0AB8.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, D62D0AB8.ClientSize.Width - num, D62D0AB8.ClientSize.Height - num));
		}
	}

	protected override void Dispose(bool A0119A01)
	{
		if (A0119A01 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A0119A01);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		CDB486A7 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		C0178202 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D62D0AB8 = new System.Windows.Forms.Panel();
		nudTimesWarning = new System.Windows.Forms.NumericUpDown();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		C5874310 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		F4AFFC95 = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		E0294AA0 = new System.Windows.Forms.NumericUpDown();
		EB31DBBF = new System.Windows.Forms.NumericUpDown();
		A5BA0F08 = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		AB1C28BA = new System.Windows.Forms.Label();
		EAA68C0F = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		DBB48330 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		D62D0AB8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudTimesWarning).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)E0294AA0).BeginInit();
		((System.ComponentModel.ISupportInitialize)EB31DBBF).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		CDB486A7.Fixed = true;
		CDB486A7.Horizontal = true;
		CDB486A7.TargetControl = bunifuCustomLabel1;
		CDB486A7.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Kết bạn Newfeed";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C0178202.Fixed = true;
		C0178202.Horizontal = true;
		C0178202.TargetControl = pnlHeader;
		C0178202.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(359, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = B912121A.FF26B42E;
		button1.Location = new System.Drawing.Point(328, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(BE249CB5);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		D62D0AB8.BackColor = System.Drawing.Color.White;
		D62D0AB8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D62D0AB8.Controls.Add(nudTimesWarning);
		D62D0AB8.Controls.Add(nudDelayTo);
		D62D0AB8.Controls.Add(nudDelayFrom);
		D62D0AB8.Controls.Add(C5874310);
		D62D0AB8.Controls.Add(label7);
		D62D0AB8.Controls.Add(F4AFFC95);
		D62D0AB8.Controls.Add(label8);
		D62D0AB8.Controls.Add(label5);
		D62D0AB8.Controls.Add(E0294AA0);
		D62D0AB8.Controls.Add(EB31DBBF);
		D62D0AB8.Controls.Add(A5BA0F08);
		D62D0AB8.Controls.Add(label3);
		D62D0AB8.Controls.Add(AB1C28BA);
		D62D0AB8.Controls.Add(EAA68C0F);
		D62D0AB8.Controls.Add(label1);
		D62D0AB8.Controls.Add(DBB48330);
		D62D0AB8.Controls.Add(btnAdd);
		D62D0AB8.Controls.Add(bunifuCards1);
		D62D0AB8.Cursor = System.Windows.Forms.Cursors.Arrow;
		D62D0AB8.Dock = System.Windows.Forms.DockStyle.Fill;
		D62D0AB8.Location = new System.Drawing.Point(0, 0);
		D62D0AB8.Name = "panel1";
		D62D0AB8.Size = new System.Drawing.Size(362, 192);
		D62D0AB8.TabIndex = 0;
		D62D0AB8.Paint += new System.Windows.Forms.PaintEventHandler(D62D0AB8_Paint);
		nudTimesWarning.Location = new System.Drawing.Point(253, 221);
		nudTimesWarning.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimesWarning.Name = "nudTimesWarning";
		nudTimesWarning.Size = new System.Drawing.Size(43, 23);
		nudTimesWarning.TabIndex = 4;
		nudDelayTo.Location = new System.Drawing.Point(229, 112);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		nudDelayFrom.Location = new System.Drawing.Point(132, 112);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		C5874310.AutoSize = true;
		C5874310.Location = new System.Drawing.Point(299, 223);
		C5874310.Name = "label9";
		C5874310.Size = new System.Drawing.Size(25, 16);
		C5874310.TabIndex = 45;
		C5874310.Text = "lần";
		label7.AutoSize = true;
		label7.Location = new System.Drawing.Point(194, 114);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = "đê\u0301n";
		F4AFFC95.AutoSize = true;
		F4AFFC95.Location = new System.Drawing.Point(290, 114);
		F4AFFC95.Name = "label6";
		F4AFFC95.Size = new System.Drawing.Size(31, 16);
		F4AFFC95.TabIndex = 45;
		F4AFFC95.Text = "giây";
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(27, 223);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(226, 16);
		label8.TabIndex = 44;
		label8.Text = "Dừng khi gặp cảnh báo của Facebook:";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 114);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(90, 16);
		label5.TabIndex = 44;
		label5.Text = "Thơ\u0300i gian chơ\u0300:";
		E0294AA0.Location = new System.Drawing.Point(229, 81);
		E0294AA0.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E0294AA0.Name = "nudSoLuongTo";
		E0294AA0.Size = new System.Drawing.Size(56, 23);
		E0294AA0.TabIndex = 2;
		EB31DBBF.Location = new System.Drawing.Point(132, 81);
		EB31DBBF.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EB31DBBF.Name = "nudSoLuongFrom";
		EB31DBBF.Size = new System.Drawing.Size(56, 23);
		EB31DBBF.TabIndex = 1;
		A5BA0F08.Location = new System.Drawing.Point(132, 49);
		A5BA0F08.Name = "txtTenHanhDong";
		A5BA0F08.Size = new System.Drawing.Size(194, 23);
		A5BA0F08.TabIndex = 0;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(194, 83);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = "đê\u0301n";
		AB1C28BA.AutoSize = true;
		AB1C28BA.Location = new System.Drawing.Point(290, 83);
		AB1C28BA.Name = "label4";
		AB1C28BA.Size = new System.Drawing.Size(29, 16);
		AB1C28BA.TabIndex = 35;
		AB1C28BA.Text = "ba\u0323n";
		EAA68C0F.AutoSize = true;
		EAA68C0F.Location = new System.Drawing.Point(27, 83);
		EAA68C0F.Name = "label2";
		EAA68C0F.Size = new System.Drawing.Size(89, 16);
		EAA68C0F.TabIndex = 32;
		EAA68C0F.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(99, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		DBB48330.BackColor = System.Drawing.Color.Maroon;
		DBB48330.Cursor = System.Windows.Forms.Cursors.Hand;
		DBB48330.FlatAppearance.BorderSize = 0;
		DBB48330.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DBB48330.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DBB48330.ForeColor = System.Drawing.Color.White;
		DBB48330.Location = new System.Drawing.Point(191, 148);
		DBB48330.Name = "btnCancel";
		DBB48330.Size = new System.Drawing.Size(92, 29);
		DBB48330.TabIndex = 7;
		DBB48330.Text = "Đóng";
		DBB48330.UseVisualStyleBackColor = false;
		DBB48330.Click += new System.EventHandler(DBB48330_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(84, 148);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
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
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 192);
		base.Controls.Add(D62D0AB8);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKetBanNewfeed";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(AA2BECA0);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		D62D0AB8.ResumeLayout(false);
		D62D0AB8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudTimesWarning).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)E0294AA0).EndInit();
		((System.ComponentModel.ISupportInitialize)EB31DBBF).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
