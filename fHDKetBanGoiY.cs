using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHDKetBanGoiY : Form
{
	internal GClass8 gclass8_0;

	internal string string_0;

	internal string string_1;

	internal string C020BA31;

	internal int AB3111A6;

	internal static bool D92B0B8E;

	internal IContainer E78F3CAE = null;

	internal BunifuDragControl A3A0BF9E;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel panel1;

	internal NumericUpDown A2326602;

	internal NumericUpDown DE312900;

	internal TextBox B934F7AF;

	internal Label label3;

	internal Label D12924B3;

	internal Label B8289D97;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel E38BF81F;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel F0933D35;

	internal NumericUpDown BE0F830F;

	internal NumericUpDown A6124AA2;

	internal Label label7;

	internal Label F28DBC8B;

	internal NumericUpDown nudTimesWarning;

	internal Label label9;

	internal Label label8;

	internal CheckBox ckbChiKetBanTenCoDau;

	internal CheckBox C2B516A1;

	public fHDKetBanGoiY(string EB016AB9, int F5255A00 = 0, string string_2 = "")
	{
		InitializeComponent();
		D92B0B8E = false;
		string_0 = EB016AB9;
		C020BA31 = string_2;
		AB3111A6 = F5255A00;
		string text = "";
		switch (F5255A00)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDKetBanGoiY");
			text = dataTable2.Rows[0]["CauHinh"].ToString();
			string_1 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			B934F7AF.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			text = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			B934F7AF.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		gclass8_0 = new GClass8(text, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDKetBanGoiY_Load(object sender, EventArgs e)
	{
		try
		{
			DE312900.Value = gclass8_0.method_4("nudSoLuongFrom");
			A2326602.Value = gclass8_0.method_4("nudSoLuongTo");
			A6124AA2.Value = gclass8_0.method_4("nudDelayFrom");
			BE0F830F.Value = gclass8_0.method_4("nudDelayTo");
			ckbChiKetBanTenCoDau.Checked = gclass8_0.method_5("ckbChiKetBanTenCoDau");
			C2B516A1.Checked = gclass8_0.method_5("ckbOnlyAddFriendWithMutualFriends");
			nudTimesWarning.Value = gclass8_0.method_4("nudTimesWarning", 5);
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = B934F7AF.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", DE312900.Value);
		gClass.method_6("nudSoLuongTo", A2326602.Value);
		gClass.method_6("nudDelayFrom", A6124AA2.Value);
		gClass.method_6("nudDelayTo", BE0F830F.Value);
		gClass.method_6("ckbChiKetBanTenCoDau", ckbChiKetBanTenCoDau.Checked);
		gClass.method_6("ckbOnlyAddFriendWithMutualFriends", C2B516A1.Checked);
		gClass.method_6("nudTimesWarning", nudTimesWarning.Value);
		string text2 = gClass.method_10();
		if (AB3111A6 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, string_1, text2))
				{
					D92B0B8E = true;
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
			if (Class144.smethod_11(C020BA31, text, text2))
			{
				D92B0B8E = true;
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

	protected override void Dispose(bool A580A997)
	{
		if (A580A997 && E78F3CAE != null)
		{
			E78F3CAE.Dispose();
		}
		base.Dispose(A580A997);
	}

	private void InitializeComponent()
	{
		E78F3CAE = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDKetBanGoiY));
		A3A0BF9E = new Bunifu.Framework.UI.BunifuDragControl(E78F3CAE);
		F0933D35 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(E78F3CAE);
		E38BF81F = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		C2B516A1 = new System.Windows.Forms.CheckBox();
		ckbChiKetBanTenCoDau = new System.Windows.Forms.CheckBox();
		nudTimesWarning = new System.Windows.Forms.NumericUpDown();
		BE0F830F = new System.Windows.Forms.NumericUpDown();
		A6124AA2 = new System.Windows.Forms.NumericUpDown();
		label9 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		F28DBC8B = new System.Windows.Forms.Label();
		A2326602 = new System.Windows.Forms.NumericUpDown();
		DE312900 = new System.Windows.Forms.NumericUpDown();
		B934F7AF = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		D12924B3 = new System.Windows.Forms.Label();
		B8289D97 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E38BF81F.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudTimesWarning).BeginInit();
		((System.ComponentModel.ISupportInitialize)BE0F830F).BeginInit();
		((System.ComponentModel.ISupportInitialize)A6124AA2).BeginInit();
		((System.ComponentModel.ISupportInitialize)A2326602).BeginInit();
		((System.ComponentModel.ISupportInitialize)DE312900).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		A3A0BF9E.Fixed = true;
		A3A0BF9E.Horizontal = true;
		A3A0BF9E.TargetControl = F0933D35;
		A3A0BF9E.Vertical = true;
		F0933D35.BackColor = System.Drawing.Color.Transparent;
		F0933D35.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F0933D35.Dock = System.Windows.Forms.DockStyle.Fill;
		F0933D35.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F0933D35.ForeColor = System.Drawing.Color.Black;
		F0933D35.Location = new System.Drawing.Point(0, 0);
		F0933D35.Name = "bunifuCustomLabel1";
		F0933D35.Size = new System.Drawing.Size(359, 31);
		F0933D35.TabIndex = 12;
		F0933D35.Text = "Cấu hình Kết bạn gợi ý";
		F0933D35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = E38BF81F;
		bunifuDragControl_0.Vertical = true;
		E38BF81F.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E38BF81F.BackColor = System.Drawing.Color.White;
		E38BF81F.Controls.Add(button1);
		E38BF81F.Controls.Add(pictureBox1);
		E38BF81F.Controls.Add(F0933D35);
		E38BF81F.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E38BF81F.Location = new System.Drawing.Point(0, 3);
		E38BF81F.Name = "pnlHeader";
		E38BF81F.Size = new System.Drawing.Size(359, 31);
		E38BF81F.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(328, 1);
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
		panel1.Controls.Add(C2B516A1);
		panel1.Controls.Add(ckbChiKetBanTenCoDau);
		panel1.Controls.Add(nudTimesWarning);
		panel1.Controls.Add(BE0F830F);
		panel1.Controls.Add(A6124AA2);
		panel1.Controls.Add(label9);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label8);
		panel1.Controls.Add(F28DBC8B);
		panel1.Controls.Add(A2326602);
		panel1.Controls.Add(DE312900);
		panel1.Controls.Add(B934F7AF);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(D12924B3);
		panel1.Controls.Add(B8289D97);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(bunifuCards1);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 222);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		C2B516A1.AutoSize = true;
		C2B516A1.Cursor = System.Windows.Forms.Cursors.Hand;
		C2B516A1.Location = new System.Drawing.Point(30, 297);
		C2B516A1.Name = "ckbOnlyAddFriendWithMutualFriends";
		C2B516A1.Size = new System.Drawing.Size(226, 20);
		C2B516A1.TabIndex = 47;
		C2B516A1.Text = "Chỉ kết bạn với người có bạn chung";
		C2B516A1.UseVisualStyleBackColor = true;
		ckbChiKetBanTenCoDau.AutoSize = true;
		ckbChiKetBanTenCoDau.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbChiKetBanTenCoDau.Location = new System.Drawing.Point(30, 271);
		ckbChiKetBanTenCoDau.Name = "ckbChiKetBanTenCoDau";
		ckbChiKetBanTenCoDau.Size = new System.Drawing.Size(211, 20);
		ckbChiKetBanTenCoDau.TabIndex = 47;
		ckbChiKetBanTenCoDau.Text = "Chỉ kết bạn với người có tên Việt";
		ckbChiKetBanTenCoDau.UseVisualStyleBackColor = true;
		nudTimesWarning.Location = new System.Drawing.Point(253, 137);
		nudTimesWarning.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimesWarning.Name = "nudTimesWarning";
		nudTimesWarning.Size = new System.Drawing.Size(43, 23);
		nudTimesWarning.TabIndex = 4;
		BE0F830F.Location = new System.Drawing.Point(229, 107);
		BE0F830F.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		BE0F830F.Name = "nudDelayTo";
		BE0F830F.Size = new System.Drawing.Size(56, 23);
		BE0F830F.TabIndex = 4;
		A6124AA2.Location = new System.Drawing.Point(132, 107);
		A6124AA2.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A6124AA2.Name = "nudDelayFrom";
		A6124AA2.Size = new System.Drawing.Size(56, 23);
		A6124AA2.TabIndex = 3;
		label9.AutoSize = true;
		label9.Location = new System.Drawing.Point(299, 139);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(24, 16);
		label9.TabIndex = 45;
		label9.Text = "lần";
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(27, 139);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(225, 16);
		label8.TabIndex = 44;
		label8.Text = "Dừng khi gặp cảnh báo của Facebook:";
		F28DBC8B.AutoSize = true;
		F28DBC8B.Location = new System.Drawing.Point(27, 109);
		F28DBC8B.Name = "label5";
		F28DBC8B.Size = new System.Drawing.Size(87, 16);
		F28DBC8B.TabIndex = 44;
		F28DBC8B.Text = "Gia\u0303n ca\u0301ch (s):";
		A2326602.Location = new System.Drawing.Point(229, 78);
		A2326602.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		A2326602.Name = "nudSoLuongTo";
		A2326602.Size = new System.Drawing.Size(56, 23);
		A2326602.TabIndex = 2;
		DE312900.Location = new System.Drawing.Point(132, 78);
		DE312900.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		DE312900.Name = "nudSoLuongFrom";
		DE312900.Size = new System.Drawing.Size(56, 23);
		DE312900.TabIndex = 1;
		B934F7AF.Location = new System.Drawing.Point(132, 49);
		B934F7AF.Name = "txtTenHanhDong";
		B934F7AF.Size = new System.Drawing.Size(194, 23);
		B934F7AF.TabIndex = 0;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		D12924B3.AutoSize = true;
		D12924B3.Location = new System.Drawing.Point(27, 80);
		D12924B3.Name = "label2";
		D12924B3.Size = new System.Drawing.Size(88, 16);
		D12924B3.TabIndex = 32;
		D12924B3.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		B8289D97.AutoSize = true;
		B8289D97.Location = new System.Drawing.Point(27, 52);
		B8289D97.Name = "label1";
		B8289D97.Size = new System.Drawing.Size(98, 16);
		B8289D97.TabIndex = 31;
		B8289D97.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(187, 178);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 7;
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
		btnAdd.Location = new System.Drawing.Point(80, 178);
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
		bunifuCards1.Controls.Add(E38BF81F);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(359, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 222);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDKetBanGoiY";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDKetBanGoiY_Load);
		E38BF81F.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudTimesWarning).EndInit();
		((System.ComponentModel.ISupportInitialize)BE0F830F).EndInit();
		((System.ComponentModel.ISupportInitialize)A6124AA2).EndInit();
		((System.ComponentModel.ISupportInitialize)A2326602).EndInit();
		((System.ComponentModel.ISupportInitialize)DE312900).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
