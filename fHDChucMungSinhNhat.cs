using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fHDChucMungSinhNhat : Form
{
	internal JObject F3124624;

	internal string string_0;

	internal string E4B9E23C;

	internal string F51DCEBF;

	internal int int_0;

	internal static bool E398CB31;

	internal IContainer icontainer_0 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl bunifuDragControl_1;

	internal Panel panel1;

	internal TextBox AB354E01;

	internal Label label1;

	internal Button C39E5E20;

	internal Button btnAdd;

	internal BunifuCards B33DCE23;

	internal Panel CC296A15;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel B388FC34;

	internal NumericUpDown nudDelayTo;

	internal NumericUpDown EE0F9C12;

	internal NumericUpDown nudDelayFrom;

	internal NumericUpDown nudSoLuongFrom;

	internal Label label7;

	internal Label label3;

	internal Label CD980685;

	internal Label label2;

	public fHDChucMungSinhNhat(string E61F8D9A, int F7970199 = 0, string string_1 = "")
	{
		InitializeComponent();
		E398CB31 = false;
		string_0 = E61F8D9A;
		F51DCEBF = string_1;
		int_0 = F7970199;
		string json = "";
		switch (F7970199)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", "HDChucMungSinhNhat");
			json = dataTable2.Rows[0]["CauHinh"].ToString();
			E4B9E23C = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			AB354E01.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_1);
			json = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			AB354E01.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		F3124624 = JObject.Parse(json);
		GClass18.smethod_3(this);
	}

	private void CF29733D(object sender, EventArgs e)
	{
		try
		{
			nudSoLuongFrom.Value = Convert.ToInt32(F3124624["nudSoLuongFrom"]);
			EE0F9C12.Value = Convert.ToInt32(F3124624["nudSoLuongTo"]);
			nudDelayFrom.Value = Convert.ToInt32(F3124624["nudDelayFrom"]);
			nudDelayTo.Value = Convert.ToInt32(F3124624["nudDelayTo"]);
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
		string text = AB354E01.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		GClass8 gClass = new GClass8();
		gClass.method_6("nudSoLuongFrom", nudSoLuongFrom.Value);
		gClass.method_6("nudSoLuongTo", EE0F9C12.Value);
		gClass.method_6("nudDelayFrom", nudDelayFrom.Value);
		gClass.method_6("nudDelayTo", nudDelayTo.Value);
		string text2 = gClass.method_10();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, E4B9E23C, text2))
				{
					E398CB31 = true;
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
			if (Class144.smethod_11(F51DCEBF, text, text2))
			{
				E398CB31 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void B73AE53B(object sender, EventArgs e)
	{
		Close();
	}

	private void E80FA503(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	protected override void Dispose(bool EA151E3D)
	{
		if (EA151E3D && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(EA151E3D);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDChucMungSinhNhat));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		B388FC34 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_1 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		CC296A15 = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		AB354E01 = new System.Windows.Forms.TextBox();
		label1 = new System.Windows.Forms.Label();
		C39E5E20 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		B33DCE23 = new Bunifu.Framework.UI.BunifuCards();
		nudDelayTo = new System.Windows.Forms.NumericUpDown();
		EE0F9C12 = new System.Windows.Forms.NumericUpDown();
		nudDelayFrom = new System.Windows.Forms.NumericUpDown();
		nudSoLuongFrom = new System.Windows.Forms.NumericUpDown();
		label7 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		CD980685 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		CC296A15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		B33DCE23.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudDelayTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)EE0F9C12).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).BeginInit();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B388FC34;
		bunifuDragControl_0.Vertical = true;
		B388FC34.BackColor = System.Drawing.Color.Transparent;
		B388FC34.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B388FC34.Dock = System.Windows.Forms.DockStyle.Fill;
		B388FC34.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B388FC34.ForeColor = System.Drawing.Color.Black;
		B388FC34.Location = new System.Drawing.Point(0, 0);
		B388FC34.Name = "bunifuCustomLabel1";
		B388FC34.Size = new System.Drawing.Size(359, 31);
		B388FC34.TabIndex = 12;
		B388FC34.Text = "Cấu hình Chúc mừng sinh nhật";
		B388FC34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_1.Fixed = true;
		bunifuDragControl_1.Horizontal = true;
		bunifuDragControl_1.TargetControl = CC296A15;
		bunifuDragControl_1.Vertical = true;
		CC296A15.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CC296A15.BackColor = System.Drawing.Color.White;
		CC296A15.Controls.Add(button1);
		CC296A15.Controls.Add(pictureBox1);
		CC296A15.Controls.Add(B388FC34);
		CC296A15.Cursor = System.Windows.Forms.Cursors.SizeAll;
		CC296A15.Location = new System.Drawing.Point(0, 3);
		CC296A15.Name = "pnlHeader";
		CC296A15.Size = new System.Drawing.Size(359, 31);
		CC296A15.TabIndex = 9;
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
		panel1.Controls.Add(nudDelayTo);
		panel1.Controls.Add(EE0F9C12);
		panel1.Controls.Add(nudDelayFrom);
		panel1.Controls.Add(nudSoLuongFrom);
		panel1.Controls.Add(label7);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(CD980685);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(AB354E01);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(C39E5E20);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(B33DCE23);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(362, 192);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(E80FA503);
		AB354E01.Location = new System.Drawing.Point(132, 49);
		AB354E01.Name = "txtTenHanhDong";
		AB354E01.Size = new System.Drawing.Size(194, 23);
		AB354E01.TabIndex = 0;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(27, 52);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 31;
		label1.Text = "Tên ha\u0300nh đô\u0323ng:";
		C39E5E20.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		C39E5E20.BackColor = System.Drawing.Color.Maroon;
		C39E5E20.Cursor = System.Windows.Forms.Cursors.Hand;
		C39E5E20.FlatAppearance.BorderSize = 0;
		C39E5E20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C39E5E20.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C39E5E20.ForeColor = System.Drawing.Color.White;
		C39E5E20.Location = new System.Drawing.Point(185, 147);
		C39E5E20.Name = "btnCancel";
		C39E5E20.Size = new System.Drawing.Size(92, 29);
		C39E5E20.TabIndex = 7;
		C39E5E20.Text = "Đóng";
		C39E5E20.UseVisualStyleBackColor = false;
		C39E5E20.Click += new System.EventHandler(B73AE53B);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(78, 147);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 6;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		B33DCE23.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B33DCE23.BackColor = System.Drawing.Color.White;
		B33DCE23.BorderRadius = 0;
		B33DCE23.BottomSahddow = true;
		B33DCE23.color = System.Drawing.Color.DarkViolet;
		B33DCE23.Controls.Add(CC296A15);
		B33DCE23.LeftSahddow = false;
		B33DCE23.Location = new System.Drawing.Point(1, 0);
		B33DCE23.Name = "bunifuCards1";
		B33DCE23.RightSahddow = true;
		B33DCE23.ShadowDepth = 20;
		B33DCE23.Size = new System.Drawing.Size(359, 37);
		B33DCE23.TabIndex = 28;
		nudDelayTo.Location = new System.Drawing.Point(229, 107);
		nudDelayTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayTo.Name = "nudDelayTo";
		nudDelayTo.Size = new System.Drawing.Size(56, 23);
		nudDelayTo.TabIndex = 42;
		EE0F9C12.Location = new System.Drawing.Point(229, 78);
		EE0F9C12.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		EE0F9C12.Name = "nudSoLuongTo";
		EE0F9C12.Size = new System.Drawing.Size(56, 23);
		EE0F9C12.TabIndex = 40;
		nudDelayFrom.Location = new System.Drawing.Point(132, 107);
		nudDelayFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudDelayFrom.Name = "nudDelayFrom";
		nudDelayFrom.Size = new System.Drawing.Size(56, 23);
		nudDelayFrom.TabIndex = 41;
		nudSoLuongFrom.Location = new System.Drawing.Point(132, 78);
		nudSoLuongFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudSoLuongFrom.Name = "nudSoLuongFrom";
		nudSoLuongFrom.Size = new System.Drawing.Size(56, 23);
		nudSoLuongFrom.TabIndex = 39;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label7.Location = new System.Drawing.Point(194, 109);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(29, 16);
		label7.TabIndex = 46;
		label7.Text = ">";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(194, 80);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(29, 16);
		label3.TabIndex = 45;
		label3.Text = ">";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CD980685.AutoSize = true;
		CD980685.Location = new System.Drawing.Point(27, 109);
		CD980685.Name = "label5";
		CD980685.Size = new System.Drawing.Size(87, 16);
		CD980685.TabIndex = 44;
		CD980685.Text = "Gia\u0303n ca\u0301ch (s):";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(27, 80);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(88, 16);
		label2.TabIndex = 43;
		label2.Text = "Sô\u0301 lươ\u0323ng ba\u0323n:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(362, 192);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDChucMungSinhNhat";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(CF29733D);
		CC296A15.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		B33DCE23.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)nudDelayTo).EndInit();
		((System.ComponentModel.ISupportInitialize)EE0F9C12).EndInit();
		((System.ComponentModel.ISupportInitialize)nudDelayFrom).EndInit();
		((System.ComponentModel.ISupportInitialize)nudSoLuongFrom).EndInit();
		ResumeLayout(false);
	}
}
