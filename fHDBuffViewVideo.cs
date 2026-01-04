using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDBuffViewVideo : Form
{
	internal GClass8 gclass8_0;

	internal string C42ADA84;

	internal string string_0;

	internal string string_1;

	internal int FA13B43B;

	internal static bool bool_0;

	internal IContainer E12410A9 = null;

	internal BunifuDragControl A0AF01B3;

	internal BunifuDragControl A0829A94;

	internal Panel panel1;

	internal NumericUpDown FA2CC939;

	internal NumericUpDown E88D3085;

	internal TextBox DBBC852E;

	internal Label C40BE914;

	internal Label label6;

	internal Label label5;

	internal Label label1;

	internal Button btnCancel;

	internal Button DC020109;

	internal BunifuCards bunifuCards1;

	internal Panel E28BCC1D;

	internal Button button1;

	internal PictureBox AC84FEA4;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label EF00E899;

	internal RichTextBox txtUid;

	public fHDBuffViewVideo(string string_2, int CF95E684 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		C42ADA84 = string_2;
		string_1 = string_3;
		FA13B43B = CF95E684;
		if (Class144.B6210A2D("", "HDBuffViewVideo").Rows.Count == 0)
		{
			GClass28.GClass28_0.method_2("INSERT INTO \"main\".\"Tuong_Tac\" (\"TenTuongTac\", \"MoTa\") VALUES ('HDBuffViewVideo', 'Buff View Video');");
		}
		string text = "";
		switch (CF95E684)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDBuffViewVideo");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			DBBC852E.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			DC020109.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			DBBC852E.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void E7AA0F1E(object sender, EventArgs e)
	{
		try
		{
			E88D3085.Value = gclass8_0.method_4("nudTimeFrom", 30);
			FA2CC939.Value = gclass8_0.method_4("nudTimeTo", 30);
			txtUid.Text = gclass8_0.method_1("txtUid");
		}
		catch
		{
		}
	}

	private void BF1FB583(object sender, EventArgs e)
	{
		Close();
	}

	private void DC020109_Click(object sender, EventArgs e)
	{
		string text = DBBC852E.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		List<string> list_ = txtUid.Lines.ToList();
		list_ = GClass6.smethod_31(list_);
		if (list_.Count == 0)
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p danh sa\u0301ch Uid ca\u0301 nhân!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudTimeFrom", E88D3085.Value);
		gClass.method_6("nudTimeTo", FA2CC939.Value);
		gClass.method_6("txtUid", txtUid.Text.Trim());
		string text2 = gClass.method_10();
		if (FA13B43B == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(C42ADA84, text, string_0, text2))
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
			if (Class144.smethod_11(string_1, text, text2))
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

	private void AD1C6C91(object sender, EventArgs e)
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
		try
		{
			List<string> list_ = txtUid.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			EF00E899.Text = string.Format(GClass18.EB2AF72C("Nhập danh sách ID Video ({0}):"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void C22CA408(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtUid, EF00E899);
	}

	protected override void Dispose(bool D7BFCBAA)
	{
		if (D7BFCBAA && E12410A9 != null)
		{
			E12410A9.Dispose();
		}
		base.Dispose(D7BFCBAA);
	}

	private void InitializeComponent()
	{
		E12410A9 = new System.ComponentModel.Container();
		A0AF01B3 = new Bunifu.Framework.UI.BunifuDragControl(E12410A9);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		A0829A94 = new Bunifu.Framework.UI.BunifuDragControl(E12410A9);
		E28BCC1D = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		AC84FEA4 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		EF00E899 = new System.Windows.Forms.Label();
		FA2CC939 = new System.Windows.Forms.NumericUpDown();
		E88D3085 = new System.Windows.Forms.NumericUpDown();
		DBBC852E = new System.Windows.Forms.TextBox();
		C40BE914 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		DC020109 = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		txtUid = new System.Windows.Forms.RichTextBox();
		E28BCC1D.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)AC84FEA4).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FA2CC939).BeginInit();
		((System.ComponentModel.ISupportInitialize)E88D3085).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		A0AF01B3.Fixed = true;
		A0AF01B3.Horizontal = true;
		A0AF01B3.TargetControl = bunifuCustomLabel1;
		A0AF01B3.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(359, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Buff View Video";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A0829A94.Fixed = true;
		A0829A94.Horizontal = true;
		A0829A94.TargetControl = E28BCC1D;
		A0829A94.Vertical = true;
		E28BCC1D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E28BCC1D.BackColor = System.Drawing.Color.White;
		E28BCC1D.Controls.Add(button1);
		E28BCC1D.Controls.Add(AC84FEA4);
		E28BCC1D.Controls.Add(bunifuCustomLabel1);
		E28BCC1D.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E28BCC1D.Location = new System.Drawing.Point(0, 3);
		E28BCC1D.Name = "pnlHeader";
		E28BCC1D.Size = new System.Drawing.Size(359, 31);
		E28BCC1D.TabIndex = 9;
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
		button1.Click += new System.EventHandler(BF1FB583);
		AC84FEA4.Cursor = System.Windows.Forms.Cursors.Default;
		AC84FEA4.Image = B912121A.D7043492;
		AC84FEA4.Location = new System.Drawing.Point(3, 2);
		AC84FEA4.Name = "pictureBox1";
		AC84FEA4.Size = new System.Drawing.Size(34, 27);
		AC84FEA4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		AC84FEA4.TabIndex = 76;
		AC84FEA4.TabStop = false;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(txtUid);
		panel1.Controls.Add(EF00E899);
		panel1.Controls.Add(FA2CC939);
		panel1.Controls.Add(E88D3085);
		panel1.Controls.Add(DBBC852E);
		panel1.Controls.Add(C40BE914);
		panel1.Controls.Add(label6);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(DC020109);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 392);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		EF00E899.AutoSize = true;
		EF00E899.Location = new System.Drawing.Point(27, 105);
		EF00E899.Name = "label2";
		EF00E899.Size = new System.Drawing.Size(203, 16);
		EF00E899.TabIndex = 40;
		EF00E899.Text = "Nhập danh sách ID/Link Video (0):";
		FA2CC939.Location = new System.Drawing.Point(231, 78);
		FA2CC939.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		FA2CC939.Name = "nudTimeTo";
		FA2CC939.Size = new System.Drawing.Size(56, 23);
		FA2CC939.TabIndex = 4;
		E88D3085.Location = new System.Drawing.Point(134, 78);
		E88D3085.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		E88D3085.Name = "nudTimeFrom";
		E88D3085.Size = new System.Drawing.Size(56, 23);
		E88D3085.TabIndex = 3;
		DBBC852E.Location = new System.Drawing.Point(134, 49);
		DBBC852E.Name = "txtTenHanhDong";
		DBBC852E.Size = new System.Drawing.Size(194, 23);
		DBBC852E.TabIndex = 0;
		C40BE914.Location = new System.Drawing.Point(196, 80);
		C40BE914.Name = "label7";
		C40BE914.Size = new System.Drawing.Size(29, 16);
		C40BE914.TabIndex = 38;
		C40BE914.Text = "đê\u0301n";
		C40BE914.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label6.AutoSize = true;
		label6.Location = new System.Drawing.Point(289, 80);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(30, 16);
		label6.TabIndex = 36;
		label6.Text = "giây";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 80);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(93, 16);
		label5.TabIndex = 34;
		label5.Text = "Thời gian xem:";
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
		btnCancel.Location = new System.Drawing.Point(188, 350);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(AD1C6C91);
		DC020109.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		DC020109.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		DC020109.Cursor = System.Windows.Forms.Cursors.Hand;
		DC020109.FlatAppearance.BorderSize = 0;
		DC020109.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DC020109.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DC020109.ForeColor = System.Drawing.Color.White;
		DC020109.Location = new System.Drawing.Point(81, 350);
		DC020109.Name = "btnAdd";
		DC020109.Size = new System.Drawing.Size(92, 29);
		DC020109.TabIndex = 9;
		DC020109.Text = "Thêm";
		DC020109.UseVisualStyleBackColor = false;
		DC020109.Click += new System.EventHandler(DC020109_Click);
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(E28BCC1D);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		txtUid.Location = new System.Drawing.Point(31, 125);
		txtUid.Name = "txtUid";
		txtUid.Size = new System.Drawing.Size(297, 216);
		txtUid.TabIndex = 41;
		txtUid.Text = "";
		txtUid.WordWrap = false;
		txtUid.TextChanged += new System.EventHandler(C22CA408);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 392);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDBuffViewVideo";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(E7AA0F1E);
		E28BCC1D.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)AC84FEA4).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)FA2CC939).EndInit();
		((System.ComponentModel.ISupportInitialize)E88D3085).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
