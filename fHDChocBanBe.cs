using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fHDChocBanBe : Form
{
	internal JObject F3361D85;

	internal string F91A7D0E;

	internal string string_0;

	internal string AB2C0F0C;

	internal int int_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl B19EAEBF;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel AC2C9F9D;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown B811139C;

	internal NumericUpDown nudDelayFrom;

	internal NumericUpDown nudSoLuongFrom;

	internal TextBox FA8746A6;

	internal Label F11D43AA;

	internal Label label3;

	internal Label label5;

	internal Label label2;

	internal Label label1;

	internal Button CE9A4B19;

	internal Button btnAdd;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox AD91CD1D;

	internal BunifuCustomLabel bunifuCustomLabel1;

	public fHDChocBanBe(string string_1, int int_1 = 0, string string_2 = "")
	{
		InitializeComponent();
		bool_0 = false;
		F91A7D0E = string_1;
		AB2C0F0C = string_2;
		int_0 = int_1;
		string json = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDChocBanBe");
			json = dataTable2.Rows[0]["CauHinh"].ToString();
			string_0 = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			FA8746A6.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_2);
			json = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			FA8746A6.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F3361D85 = JObject.Parse(json);
		GClass18.smethod_3(this);
	}

	private void fHDChocBanBe_Load(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = Convert.ToInt32(F3361D85["nudSoLuongFrom"]);
			B811139C.Value = Convert.ToInt32(F3361D85["nudSoLuongTo"]);
			nudDelayFrom.Value = Convert.ToInt32(F3361D85["nudDelayFrom"]);
			nudDelayTo.Value = Convert.ToInt32(F3361D85["nudDelayTo"]);
		}
		catch
		{
		}
	}

	private void F0A86CB2(object sender, EventArgs e)
	{
		Close();
	}

	private void C1ABD7A5(object sender, EventArgs e)
	{
		string text = FA8746A6.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", B811139C.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(F91A7D0E, text, string_0, text2))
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
			if (Class144.smethod_11(AB2C0F0C, text, text2))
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

	private void C9A03F95(object sender, EventArgs e)
	{
		Close();
	}

	private void AC2C9F9D_Paint(object sender, PaintEventArgs e)
	{
		if (AC2C9F9D.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, AC2C9F9D.ClientSize.Width - num, AC2C9F9D.ClientSize.Height - num));
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDChocBanBe));
		B19EAEBF = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		AD91CD1D = new System.Windows.Forms.PictureBox();
		AC2C9F9D = new System.Windows.Forms.Panel();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		B811139C = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		FA8746A6 = new System.Windows.Forms.TextBox();
		F11D43AA = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		CE9A4B19 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)AD91CD1D).BeginInit();
		AC2C9F9D.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)B811139C).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		bunifuCards1.SuspendLayout();
		SuspendLayout();
		B19EAEBF.Fixed = true;
		B19EAEBF.Horizontal = true;
		B19EAEBF.TargetControl = bunifuCustomLabel1;
		B19EAEBF.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(318, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Cho\u0323c ba\u0323n be\u0300";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(AD91CD1D);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(318, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(287, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(F0A86CB2);
		AD91CD1D.Cursor = System.Windows.Forms.Cursors.Default;
		AD91CD1D.Image = B912121A.D7043492;
		AD91CD1D.Location = new System.Drawing.Point(3, 2);
		AD91CD1D.Name = "pictureBox1";
		AD91CD1D.Size = new System.Drawing.Size(34, 27);
		AD91CD1D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		AD91CD1D.TabIndex = 76;
		AD91CD1D.TabStop = false;
		AC2C9F9D.BackColor = System.Drawing.Color.White;
		AC2C9F9D.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		AC2C9F9D.Controls.Add(nudDelayTo);
		AC2C9F9D.Controls.Add(B811139C);
		AC2C9F9D.Controls.Add(nudDelayFrom);
		AC2C9F9D.Controls.Add(nudSoLuongFrom);
		AC2C9F9D.Controls.Add(FA8746A6);
		AC2C9F9D.Controls.Add(F11D43AA);
		AC2C9F9D.Controls.Add(label3);
		AC2C9F9D.Controls.Add(label5);
		AC2C9F9D.Controls.Add(label2);
		AC2C9F9D.Controls.Add(label1);
		AC2C9F9D.Controls.Add(CE9A4B19);
		AC2C9F9D.Controls.Add(btnAdd);
		AC2C9F9D.Controls.Add(bunifuCards1);
		AC2C9F9D.Cursor = System.Windows.Forms.Cursors.Arrow;
		AC2C9F9D.Dock = System.Windows.Forms.DockStyle.Fill;
		AC2C9F9D.Location = new System.Drawing.Point(0, 0);
		AC2C9F9D.Name = "panel1";
		AC2C9F9D.Size = new System.Drawing.Size(321, 189);
		AC2C9F9D.TabIndex = 0;
		AC2C9F9D.Paint += new System.Windows.Forms.PaintEventHandler(AC2C9F9D_Paint);
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 4;
		B811139C.Location = new System.Drawing.Point(229, 78);
		B811139C.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		B811139C.Name = "nudSoLuongTo";
		B811139C.Size = new System.Drawing.Size(56, 23);
		B811139C.TabIndex = 2;
		nudDelayFrom.Location = new System.Drawing.Point(125, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 3;
		nudSoLuongFrom.Location = new System.Drawing.Point(125, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 1;
		FA8746A6.Location = new System.Drawing.Point(125, 49);
		FA8746A6.Name = "txtTenHanhDong";
		FA8746A6.Size = new System.Drawing.Size(160, 23);
		FA8746A6.TabIndex = 0;
		F11D43AA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F11D43AA.Location = new System.Drawing.Point(191, 109);
		F11D43AA.Name = "label7";
		F11D43AA.Size = new System.Drawing.Size(29, 16);
		F11D43AA.TabIndex = 38;
		F11D43AA.Text = ">";
		F11D43AA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(191, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 37;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(27, 109);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(87, 16);
		label5.TabIndex = 34;
		label5.Text = "Gia\u0303n ca\u0301ch (s):";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(88, 16);
		label2.TabIndex = 32;
		label2.Text = "Sô\u0301 lươ\u0323ng bạn:";
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		CE9A4B19.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		CE9A4B19.BackColor = System.Drawing.Color.Maroon;
		CE9A4B19.Cursor = System.Windows.Forms.Cursors.Hand;
		CE9A4B19.FlatAppearance.BorderSize = 0;
		CE9A4B19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		CE9A4B19.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CE9A4B19.ForeColor = System.Drawing.Color.White;
		CE9A4B19.Location = new System.Drawing.Point(177, 147);
		CE9A4B19.Name = "btnCancel";
		CE9A4B19.Size = new System.Drawing.Size(92, 29);
		CE9A4B19.TabIndex = 10;
		CE9A4B19.Text = "Đóng";
		CE9A4B19.UseVisualStyleBackColor = false;
		CE9A4B19.Click += new System.EventHandler(C9A03F95);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(70, 147);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C1ABD7A5);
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
		bunifuCards1.Size = new System.Drawing.Size(318, 37);
		bunifuCards1.TabIndex = 28;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(321, 189);
		base.Controls.Add(AC2C9F9D);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDChocBanBe";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDChocBanBe_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)AD91CD1D).EndInit();
		AC2C9F9D.ResumeLayout(false);
		AC2C9F9D.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)B811139C).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		bunifuCards1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
