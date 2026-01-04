using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckLiveUid : Form
{
	[CompilerGenerated]
	private sealed class Class80
	{
		internal int int_0;

		internal fTienIchCheckLiveUid fTienIchCheckLiveUid_0;
	}

	[CompilerGenerated]
	private sealed class Class81
	{
		internal string C09AD5B2;

		internal Class80 class80_0;

		internal void method_0()
		{
			string text = ADBF772A.smethod_5(C09AD5B2);
			if (text.StartsWith("0|"))
			{
				class80_0.fTienIchCheckLiveUid_0.method_1(class80_0.fTienIchCheckLiveUid_0.txtDie, C09AD5B2);
			}
			else if (text.StartsWith("1|"))
			{
				class80_0.fTienIchCheckLiveUid_0.method_1(class80_0.fTienIchCheckLiveUid_0.B433CE8F, C09AD5B2);
			}
			else
			{
				class80_0.fTienIchCheckLiveUid_0.method_1(class80_0.fTienIchCheckLiveUid_0.txtKhongCheckDuoc, C09AD5B2);
			}
			Interlocked.Decrement(ref class80_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class82
	{
		internal RichTextBox ABB5A4AA;

		internal string string_0;

		internal void method_0()
		{
			Application.DoEvents();
			RichTextBox aBB5A4AA = ABB5A4AA;
			aBB5A4AA.Text = aBB5A4AA.Text + string_0 + "\r\n";
		}
	}

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip toolTip_0;

	internal BunifuCards A82340BA;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel lblTitle;

	internal Button btnAdd;

	internal RichTextBox B8AAE3AF;

	internal GroupBox CC151986;

	internal RichTextBox B433CE8F;

	internal GroupBox groupBox1;

	internal GroupBox grChuaTao;

	internal RichTextBox txtDie;

	internal Label lblStatus;

	internal GroupBox grKhongCheckDuoc;

	internal RichTextBox txtKhongCheckDuoc;

	internal NumericUpDown nudThread;

	internal Label label2;

	public fTienIchCheckLiveUid()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(groupBox1);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			list = B8AAE3AF.Lines.ToList();
			int int_0 = 0;
			int num = Convert.ToInt32(nudThread.Value);
			if (num == 0)
			{
				GClass24.A83252B5("Số luồng phải >0, vui lòng nhập lại!", 3);
				return;
			}
			if (list.Count < num)
			{
				num = list.Count;
			}
			lblStatus.Invoke((MethodInvoker)delegate
			{
				lblStatus.Visible = true;
			});
			int num2 = 0;
			while (num2 < list.Count)
			{
				if (int_0 < num)
				{
					Interlocked.Increment(ref int_0);
					string C09AD5B2 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						string text = ADBF772A.smethod_5(C09AD5B2);
						if (text.StartsWith("0|"))
						{
							method_1(txtDie, C09AD5B2);
						}
						else if (text.StartsWith("1|"))
						{
							method_1(B433CE8F, C09AD5B2);
						}
						else
						{
							method_1(txtKhongCheckDuoc, C09AD5B2);
						}
						Interlocked.Decrement(ref int_0);
					}).Start();
				}
				else
				{
					Application.DoEvents();
					GClass6.smethod_47(1.0);
				}
			}
			while (int_0 > 0)
			{
				GClass6.smethod_47(1.0);
			}
			lblStatus.Invoke((MethodInvoker)delegate
			{
				lblStatus.Visible = false;
			});
			GClass24.A83252B5("Đã check xong!");
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void method_1(RichTextBox E1A18E15, string string_0)
	{
		E1A18E15.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = E1A18E15;
			richTextBox.Text = richTextBox.Text + string_0 + "\r\n";
		});
	}

	private void B8AAE3AF_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(B8AAE3AF, groupBox1);
	}

	private void B433CE8F_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(B433CE8F, CC151986);
	}

	private void A7044094(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchCheckLiveUid_Load(object sender, EventArgs e)
	{
	}

	private void txtDie_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtDie, grChuaTao);
	}

	private void txtKhongCheckDuoc_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtKhongCheckDuoc, grKhongCheckDuoc);
	}

	protected override void Dispose(bool FE8034B1)
	{
		if (FE8034B1 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(FE8034B1);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		nudThread = new System.Windows.Forms.NumericUpDown();
		label2 = new System.Windows.Forms.Label();
		lblStatus = new System.Windows.Forms.Label();
		grKhongCheckDuoc = new System.Windows.Forms.GroupBox();
		txtKhongCheckDuoc = new System.Windows.Forms.RichTextBox();
		grChuaTao = new System.Windows.Forms.GroupBox();
		txtDie = new System.Windows.Forms.RichTextBox();
		CC151986 = new System.Windows.Forms.GroupBox();
		B433CE8F = new System.Windows.Forms.RichTextBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		B8AAE3AF = new System.Windows.Forms.RichTextBox();
		btnAdd = new System.Windows.Forms.Button();
		A82340BA = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudThread).BeginInit();
		grKhongCheckDuoc.SuspendLayout();
		grChuaTao.SuspendLayout();
		CC151986.SuspendLayout();
		groupBox1.SuspendLayout();
		A82340BA.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(649, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(nudThread);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(lblStatus);
		panel1.Controls.Add(grKhongCheckDuoc);
		panel1.Controls.Add(grChuaTao);
		panel1.Controls.Add(CC151986);
		panel1.Controls.Add(groupBox1);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(A82340BA);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(978, 407);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(A7044094);
		nudThread.Location = new System.Drawing.Point(360, 60);
		nudThread.Maximum = new decimal(new int[4] { 999999999, 0, 0, 0 });
		nudThread.Name = "nudThread";
		nudThread.Size = new System.Drawing.Size(69, 23);
		nudThread.TabIndex = 54;
		nudThread.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(294, 62);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(59, 16);
		label2.TabIndex = 53;
		label2.Text = "Threads:";
		lblStatus.AutoSize = true;
		lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatus.Location = new System.Drawing.Point(617, 62);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(70, 16);
		lblStatus.TabIndex = 52;
		lblStatus.Text = "Checking...";
		lblStatus.Visible = false;
		grKhongCheckDuoc.Controls.Add(txtKhongCheckDuoc);
		grKhongCheckDuoc.ForeColor = System.Drawing.Color.Red;
		grKhongCheckDuoc.Location = new System.Drawing.Point(748, 91);
		grKhongCheckDuoc.Name = "grKhongCheckDuoc";
		grKhongCheckDuoc.Size = new System.Drawing.Size(221, 307);
		grKhongCheckDuoc.TabIndex = 51;
		grKhongCheckDuoc.TabStop = false;
		grKhongCheckDuoc.Text = "Can't check (0)";
		txtKhongCheckDuoc.Dock = System.Windows.Forms.DockStyle.Fill;
		txtKhongCheckDuoc.Location = new System.Drawing.Point(3, 19);
		txtKhongCheckDuoc.Name = "txtKhongCheckDuoc";
		txtKhongCheckDuoc.Size = new System.Drawing.Size(215, 285);
		txtKhongCheckDuoc.TabIndex = 50;
		txtKhongCheckDuoc.Text = "";
		txtKhongCheckDuoc.WordWrap = false;
		txtKhongCheckDuoc.TextChanged += new System.EventHandler(txtKhongCheckDuoc_TextChanged);
		grChuaTao.Controls.Add(txtDie);
		grChuaTao.ForeColor = System.Drawing.Color.DarkRed;
		grChuaTao.Location = new System.Drawing.Point(521, 91);
		grChuaTao.Name = "grChuaTao";
		grChuaTao.Size = new System.Drawing.Size(221, 307);
		grChuaTao.TabIndex = 51;
		grChuaTao.TabStop = false;
		grChuaTao.Text = "DIE (0)";
		txtDie.Dock = System.Windows.Forms.DockStyle.Fill;
		txtDie.Location = new System.Drawing.Point(3, 19);
		txtDie.Name = "txtDie";
		txtDie.Size = new System.Drawing.Size(215, 285);
		txtDie.TabIndex = 50;
		txtDie.Text = "";
		txtDie.WordWrap = false;
		txtDie.TextChanged += new System.EventHandler(txtDie_TextChanged);
		CC151986.Controls.Add(B433CE8F);
		CC151986.ForeColor = System.Drawing.Color.DarkGreen;
		CC151986.Location = new System.Drawing.Point(294, 91);
		CC151986.Name = "grDaTao";
		CC151986.Size = new System.Drawing.Size(221, 307);
		CC151986.TabIndex = 51;
		CC151986.TabStop = false;
		CC151986.Text = "LIVE (0)";
		B433CE8F.Dock = System.Windows.Forms.DockStyle.Fill;
		B433CE8F.Location = new System.Drawing.Point(3, 19);
		B433CE8F.Name = "txtLive";
		B433CE8F.Size = new System.Drawing.Size(215, 285);
		B433CE8F.TabIndex = 50;
		B433CE8F.Text = "";
		B433CE8F.WordWrap = false;
		B433CE8F.TextChanged += new System.EventHandler(B433CE8F_TextChanged);
		groupBox1.Controls.Add(B8AAE3AF);
		groupBox1.Location = new System.Drawing.Point(6, 40);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(282, 358);
		groupBox1.TabIndex = 51;
		groupBox1.TabStop = false;
		groupBox1.Text = "Nhập Uid (0)";
		B8AAE3AF.Location = new System.Drawing.Point(9, 19);
		B8AAE3AF.Name = "txtInput";
		B8AAE3AF.Size = new System.Drawing.Size(267, 336);
		B8AAE3AF.TabIndex = 50;
		B8AAE3AF.Text = "";
		B8AAE3AF.WordWrap = false;
		B8AAE3AF.TextChanged += new System.EventHandler(B8AAE3AF_TextChanged);
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(476, 52);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(135, 36);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Check";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		A82340BA.BackColor = System.Drawing.Color.White;
		A82340BA.BorderRadius = 0;
		A82340BA.BottomSahddow = true;
		A82340BA.color = System.Drawing.Color.SaddleBrown;
		A82340BA.Controls.Add(pnlHeader);
		A82340BA.Dock = System.Windows.Forms.DockStyle.Top;
		A82340BA.LeftSahddow = false;
		A82340BA.Location = new System.Drawing.Point(0, 0);
		A82340BA.Name = "bunifuCards2";
		A82340BA.RightSahddow = true;
		A82340BA.ShadowDepth = 20;
		A82340BA.Size = new System.Drawing.Size(976, 37);
		A82340BA.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(lblTitle);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(976, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(945, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		lblTitle.BackColor = System.Drawing.Color.Transparent;
		lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		lblTitle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTitle.ForeColor = System.Drawing.Color.Black;
		lblTitle.Location = new System.Drawing.Point(0, 0);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(976, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Check Live Uid";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = lblTitle;
		bunifuDragControl_0.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(978, 407);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchCheckLiveUid";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchCheckLiveUid_Load);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudThread).EndInit();
		grKhongCheckDuoc.ResumeLayout(false);
		grChuaTao.ResumeLayout(false);
		CC151986.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		A82340BA.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void FD3750BF()
	{
		lblStatus.Visible = true;
	}

	[CompilerGenerated]
	private void method_2()
	{
		lblStatus.Visible = false;
	}
}
