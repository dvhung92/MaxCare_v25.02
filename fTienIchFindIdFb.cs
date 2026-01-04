using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchFindIdFb : Form
{
	[CompilerGenerated]
	private sealed class Class83
	{
		internal int int_0;

		internal fTienIchFindIdFb fTienIchFindIdFb_0;
	}

	[CompilerGenerated]
	private sealed class Class84
	{
		internal string F62D3733;

		internal Class83 class83_0;

		internal void E82CAF1D()
		{
			string text = GClass6.smethod_83(F62D3733);
			class83_0.fTienIchFindIdFb_0.method_0(class83_0.fTienIchFindIdFb_0.txtOutput1, text);
			class83_0.fTienIchFindIdFb_0.method_0(class83_0.fTienIchFindIdFb_0.txtOutput2, F62D3733 + "|" + text);
			Interlocked.Decrement(ref class83_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class E0AB0B10
	{
		internal RichTextBox richTextBox_0;

		internal string string_0;

		internal void method_0()
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + string_0 + "\r\n";
		}
	}

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F9969E06;

	internal BunifuDragControl CE31B5B4;

	internal ToolTip toolTip_0;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel DFB57A3C;

	internal Button btnAdd;

	internal RichTextBox txtInput;

	internal GroupBox grOutput1;

	internal RichTextBox txtOutput1;

	internal GroupBox grInput;

	internal GroupBox grOutput2;

	internal RichTextBox txtOutput2;

	internal Label lblStatus;

	public fTienIchFindIdFb()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void F82FCD0C(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			list = txtInput.Text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			if (list.Count == 0)
			{
				return;
			}
			txtOutput1.Clear();
			txtOutput2.Clear();
			int int_0 = 0;
			int num = 50;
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
					string F62D3733 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						string text = GClass6.smethod_83(F62D3733);
						method_0(txtOutput1, text);
						method_0(txtOutput2, F62D3733 + "|" + text);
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

	private void method_0(RichTextBox richTextBox_0, string string_0)
	{
		richTextBox_0.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + string_0 + "\r\n";
		});
	}

	private void txtInput_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtInput, grInput);
	}

	private void txtOutput1_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtOutput1, grOutput1);
	}

	private void BD0CF8BD(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchFindIdFb_Load(object sender, EventArgs e)
	{
	}

	private void txtOutput2_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtOutput2, grOutput2);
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
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F9969E06 = new System.Windows.Forms.Panel();
		lblStatus = new System.Windows.Forms.Label();
		grOutput2 = new System.Windows.Forms.GroupBox();
		txtOutput2 = new System.Windows.Forms.RichTextBox();
		grOutput1 = new System.Windows.Forms.GroupBox();
		txtOutput1 = new System.Windows.Forms.RichTextBox();
		grInput = new System.Windows.Forms.GroupBox();
		txtInput = new System.Windows.Forms.RichTextBox();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		DFB57A3C = new Bunifu.Framework.UI.BunifuCustomLabel();
		CE31B5B4 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		F9969E06.SuspendLayout();
		grOutput2.SuspendLayout();
		grOutput1.SuspendLayout();
		grInput.SuspendLayout();
		bunifuCards2.SuspendLayout();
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
		bunifuCards1.Size = new System.Drawing.Size(421, 47);
		bunifuCards1.TabIndex = 12;
		F9969E06.BackColor = System.Drawing.Color.White;
		F9969E06.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F9969E06.Controls.Add(lblStatus);
		F9969E06.Controls.Add(grOutput2);
		F9969E06.Controls.Add(grOutput1);
		F9969E06.Controls.Add(grInput);
		F9969E06.Controls.Add(btnAdd);
		F9969E06.Controls.Add(bunifuCards2);
		F9969E06.Dock = System.Windows.Forms.DockStyle.Fill;
		F9969E06.Location = new System.Drawing.Point(0, 0);
		F9969E06.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F9969E06.Name = "panel1";
		F9969E06.Size = new System.Drawing.Size(750, 404);
		F9969E06.TabIndex = 37;
		F9969E06.Paint += new System.Windows.Forms.PaintEventHandler(BD0CF8BD);
		lblStatus.AutoSize = true;
		lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatus.Location = new System.Drawing.Point(435, 59);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(70, 16);
		lblStatus.TabIndex = 52;
		lblStatus.Text = "Checking...";
		lblStatus.Visible = false;
		grOutput2.Controls.Add(txtOutput2);
		grOutput2.ForeColor = System.Drawing.SystemColors.ControlText;
		grOutput2.Location = new System.Drawing.Point(521, 91);
		grOutput2.Name = "grOutput2";
		grOutput2.Size = new System.Drawing.Size(221, 307);
		grOutput2.TabIndex = 51;
		grOutput2.TabStop = false;
		grOutput2.Text = "Link|Id (0)";
		txtOutput2.Dock = System.Windows.Forms.DockStyle.Fill;
		txtOutput2.Location = new System.Drawing.Point(3, 19);
		txtOutput2.Name = "txtOutput2";
		txtOutput2.Size = new System.Drawing.Size(215, 285);
		txtOutput2.TabIndex = 50;
		txtOutput2.Text = "";
		txtOutput2.WordWrap = false;
		txtOutput2.TextChanged += new System.EventHandler(txtOutput2_TextChanged);
		grOutput1.Controls.Add(txtOutput1);
		grOutput1.ForeColor = System.Drawing.SystemColors.ControlText;
		grOutput1.Location = new System.Drawing.Point(294, 91);
		grOutput1.Name = "grOutput1";
		grOutput1.Size = new System.Drawing.Size(221, 307);
		grOutput1.TabIndex = 51;
		grOutput1.TabStop = false;
		grOutput1.Text = "Id (0)";
		txtOutput1.Dock = System.Windows.Forms.DockStyle.Fill;
		txtOutput1.Location = new System.Drawing.Point(3, 19);
		txtOutput1.Name = "txtOutput1";
		txtOutput1.Size = new System.Drawing.Size(215, 285);
		txtOutput1.TabIndex = 50;
		txtOutput1.Text = "";
		txtOutput1.WordWrap = false;
		txtOutput1.TextChanged += new System.EventHandler(txtOutput1_TextChanged);
		grInput.Controls.Add(txtInput);
		grInput.Location = new System.Drawing.Point(6, 40);
		grInput.Name = "grInput";
		grInput.Size = new System.Drawing.Size(282, 358);
		grInput.TabIndex = 51;
		grInput.TabStop = false;
		grInput.Text = "Nhập link Fb (0)";
		txtInput.Location = new System.Drawing.Point(9, 19);
		txtInput.Name = "txtInput";
		txtInput.Size = new System.Drawing.Size(267, 332);
		txtInput.TabIndex = 50;
		txtInput.Text = "";
		txtInput.WordWrap = false;
		txtInput.TextChanged += new System.EventHandler(txtInput_TextChanged);
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(294, 49);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(135, 36);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Check";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(F82FCD0C);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(pnlHeader);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(748, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(DFB57A3C);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(748, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(717, 1);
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
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Location = new System.Drawing.Point(899, 1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		DFB57A3C.BackColor = System.Drawing.Color.Transparent;
		DFB57A3C.Cursor = System.Windows.Forms.Cursors.SizeAll;
		DFB57A3C.Dock = System.Windows.Forms.DockStyle.Fill;
		DFB57A3C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DFB57A3C.ForeColor = System.Drawing.Color.Black;
		DFB57A3C.Location = new System.Drawing.Point(0, 0);
		DFB57A3C.Name = "lblTitle";
		DFB57A3C.Size = new System.Drawing.Size(748, 31);
		DFB57A3C.TabIndex = 12;
		DFB57A3C.Text = "Find Id Facebook";
		DFB57A3C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		CE31B5B4.Fixed = true;
		CE31B5B4.Horizontal = true;
		CE31B5B4.TargetControl = DFB57A3C;
		CE31B5B4.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(750, 404);
		base.Controls.Add(F9969E06);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchFindIdFb";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchFindIdFb_Load);
		F9969E06.ResumeLayout(false);
		F9969E06.PerformLayout();
		grOutput2.ResumeLayout(false);
		grOutput1.ResumeLayout(false);
		grInput.ResumeLayout(false);
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void F92A2C86()
	{
		lblStatus.Visible = true;
	}

	[CompilerGenerated]
	private void method_1()
	{
		lblStatus.Visible = false;
	}
}
