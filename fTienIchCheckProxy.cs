using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckProxy : Form
{
	[CompilerGenerated]
	private sealed class Class85
	{
		internal int int_0;

		internal int int_1;

		internal fTienIchCheckProxy fTienIchCheckProxy_0;
	}

	[CompilerGenerated]
	private sealed class Class86
	{
		internal string string_0;

		internal Class85 E20F6DA0;

		internal void B9033990()
		{
			if (E20F6DA0.fTienIchCheckProxy_0.method_0(string_0, E20F6DA0.int_0))
			{
				E20F6DA0.fTienIchCheckProxy_0.D6810826(E20F6DA0.fTienIchCheckProxy_0.A2088E2C, string_0);
			}
			else
			{
				E20F6DA0.fTienIchCheckProxy_0.D6810826(E20F6DA0.fTienIchCheckProxy_0.BBA9EF0B, string_0);
			}
			Interlocked.Decrement(ref E20F6DA0.int_1);
		}
	}

	[CompilerGenerated]
	private sealed class A5B2FD9B
	{
		internal RichTextBox richTextBox_0;

		internal string CEAC2919;

		internal void B007E0B1()
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + CEAC2919 + "\r\n";
		}
	}

	internal IContainer D11E8626 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F58AEA8A;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip toolTip_0;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox C933001E;

	internal Button E83B579C;

	internal BunifuCustomLabel lblTitle;

	internal Button btnAdd;

	internal RichTextBox A4256B80;

	internal GroupBox grDaTao;

	internal RichTextBox A2088E2C;

	internal GroupBox E93A21AB;

	internal GroupBox E8915A33;

	internal RichTextBox BBA9EF0B;

	internal Label DFA3CF27;

	internal ComboBox DF88A709;

	internal Label D73C2081;

	public fTienIchCheckProxy()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void A9138021()
	{
		GClass18.smethod_0(E93A21AB);
		GClass18.smethod_0(D73C2081);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			int int_0 = DF88A709.SelectedIndex;
			List<string> list = new List<string>();
			list = A4256B80.Lines.ToList();
			int int_1 = 0;
			int num = 50;
			DFA3CF27.Invoke((MethodInvoker)delegate
			{
				DFA3CF27.Visible = true;
			});
			int num2 = 0;
			while (num2 < list.Count)
			{
				if (int_1 < num)
				{
					Interlocked.Increment(ref int_1);
					string string_0 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						if (method_0(string_0, int_0))
						{
							D6810826(A2088E2C, string_0);
						}
						else
						{
							D6810826(BBA9EF0B, string_0);
						}
						Interlocked.Decrement(ref int_1);
					}).Start();
				}
				else
				{
					Application.DoEvents();
					GClass6.smethod_47(1.0);
				}
			}
			while (int_1 > 0)
			{
				GClass6.smethod_47(1.0);
			}
			DFA3CF27.Invoke((MethodInvoker)delegate
			{
				DFA3CF27.Visible = false;
			});
			GClass24.A83252B5("Đã check xong!");
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void D6810826(RichTextBox A332C783, string D322E69B)
	{
		A332C783.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = A332C783;
			richTextBox.Text = richTextBox.Text + D322E69B + "\r\n";
		});
	}

	private bool method_0(string string_0, int B59F0B8A)
	{
		try
		{
			if (GClass6.smethod_53(string_0, B59F0B8A) != "")
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private void F61D6BA9(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = A4256B80.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E93A21AB.Text = string.Format(GClass18.EB2AF72C("Nhập Proxy ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void A2088E2C_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = A2088E2C.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			grDaTao.Text = "LIVE (" + list_.Count + ")";
		}
		catch
		{
		}
	}

	private void B601771D(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchCheckProxy_Load(object sender, EventArgs e)
	{
		DF88A709.SelectedIndex = 0;
	}

	private void BBA9EF0B_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = BBA9EF0B.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E8915A33.Text = "DIE (" + list_.Count + ")";
		}
		catch
		{
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && D11E8626 != null)
		{
			D11E8626.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		D11E8626 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F58AEA8A = new System.Windows.Forms.Panel();
		DFA3CF27 = new System.Windows.Forms.Label();
		E8915A33 = new System.Windows.Forms.GroupBox();
		BBA9EF0B = new System.Windows.Forms.RichTextBox();
		grDaTao = new System.Windows.Forms.GroupBox();
		A2088E2C = new System.Windows.Forms.RichTextBox();
		E93A21AB = new System.Windows.Forms.GroupBox();
		DF88A709 = new System.Windows.Forms.ComboBox();
		D73C2081 = new System.Windows.Forms.Label();
		A4256B80 = new System.Windows.Forms.RichTextBox();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		C933001E = new System.Windows.Forms.PictureBox();
		E83B579C = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(D11E8626);
		toolTip_0 = new System.Windows.Forms.ToolTip(D11E8626);
		F58AEA8A.SuspendLayout();
		E8915A33.SuspendLayout();
		grDaTao.SuspendLayout();
		E93A21AB.SuspendLayout();
		bunifuCards2.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C933001E).BeginInit();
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
		F58AEA8A.BackColor = System.Drawing.Color.White;
		F58AEA8A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F58AEA8A.Controls.Add(DFA3CF27);
		F58AEA8A.Controls.Add(E8915A33);
		F58AEA8A.Controls.Add(grDaTao);
		F58AEA8A.Controls.Add(E93A21AB);
		F58AEA8A.Controls.Add(btnAdd);
		F58AEA8A.Controls.Add(bunifuCards2);
		F58AEA8A.Dock = System.Windows.Forms.DockStyle.Fill;
		F58AEA8A.Location = new System.Drawing.Point(0, 0);
		F58AEA8A.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F58AEA8A.Name = "panel1";
		F58AEA8A.Size = new System.Drawing.Size(750, 404);
		F58AEA8A.TabIndex = 37;
		F58AEA8A.Paint += new System.Windows.Forms.PaintEventHandler(B601771D);
		DFA3CF27.AutoSize = true;
		DFA3CF27.ForeColor = System.Drawing.Color.DarkGreen;
		DFA3CF27.Location = new System.Drawing.Point(435, 59);
		DFA3CF27.Name = "lblStatus";
		DFA3CF27.Size = new System.Drawing.Size(71, 16);
		DFA3CF27.TabIndex = 52;
		DFA3CF27.Text = "Checking...";
		DFA3CF27.Visible = false;
		E8915A33.Controls.Add(BBA9EF0B);
		E8915A33.ForeColor = System.Drawing.Color.DarkRed;
		E8915A33.Location = new System.Drawing.Point(521, 91);
		E8915A33.Name = "grChuaTao";
		E8915A33.Size = new System.Drawing.Size(221, 307);
		E8915A33.TabIndex = 51;
		E8915A33.TabStop = false;
		E8915A33.Text = "DIE (0)";
		BBA9EF0B.Dock = System.Windows.Forms.DockStyle.Fill;
		BBA9EF0B.Location = new System.Drawing.Point(3, 19);
		BBA9EF0B.Name = "txtChuaTao";
		BBA9EF0B.Size = new System.Drawing.Size(215, 285);
		BBA9EF0B.TabIndex = 50;
		BBA9EF0B.Text = "";
		BBA9EF0B.WordWrap = false;
		BBA9EF0B.TextChanged += new System.EventHandler(BBA9EF0B_TextChanged);
		grDaTao.Controls.Add(A2088E2C);
		grDaTao.ForeColor = System.Drawing.Color.DarkGreen;
		grDaTao.Location = new System.Drawing.Point(294, 91);
		grDaTao.Name = "grDaTao";
		grDaTao.Size = new System.Drawing.Size(221, 307);
		grDaTao.TabIndex = 51;
		grDaTao.TabStop = false;
		grDaTao.Text = "LIVE (0)";
		A2088E2C.Dock = System.Windows.Forms.DockStyle.Fill;
		A2088E2C.Location = new System.Drawing.Point(3, 19);
		A2088E2C.Name = "txtDaTao";
		A2088E2C.Size = new System.Drawing.Size(215, 285);
		A2088E2C.TabIndex = 50;
		A2088E2C.Text = "";
		A2088E2C.WordWrap = false;
		A2088E2C.TextChanged += new System.EventHandler(A2088E2C_TextChanged);
		E93A21AB.Controls.Add(DF88A709);
		E93A21AB.Controls.Add(D73C2081);
		E93A21AB.Controls.Add(A4256B80);
		E93A21AB.Location = new System.Drawing.Point(6, 40);
		E93A21AB.Name = "groupBox1";
		E93A21AB.Size = new System.Drawing.Size(282, 358);
		E93A21AB.TabIndex = 51;
		E93A21AB.TabStop = false;
		E93A21AB.Text = "Nhập Proxy (0)";
		DF88A709.Cursor = System.Windows.Forms.Cursors.Hand;
		DF88A709.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DF88A709.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DF88A709.FormattingEnabled = true;
		DF88A709.Items.AddRange(new object[2] { "HTTP/HTTPS", "Sock5" });
		DF88A709.Location = new System.Drawing.Point(83, 324);
		DF88A709.Name = "cbbTypeProxy";
		DF88A709.Size = new System.Drawing.Size(193, 24);
		DF88A709.TabIndex = 126;
		D73C2081.AutoSize = true;
		D73C2081.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D73C2081.Location = new System.Drawing.Point(6, 327);
		D73C2081.Name = "label3";
		D73C2081.Size = new System.Drawing.Size(71, 16);
		D73C2081.TabIndex = 125;
		D73C2081.Text = "Loa\u0323i Proxy:";
		A4256B80.Location = new System.Drawing.Point(9, 19);
		A4256B80.Name = "txtInput";
		A4256B80.Size = new System.Drawing.Size(267, 299);
		A4256B80.TabIndex = 50;
		A4256B80.Text = "";
		A4256B80.WordWrap = false;
		A4256B80.TextChanged += new System.EventHandler(F61D6BA9);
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
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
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
		pnlHeader.Controls.Add(C933001E);
		pnlHeader.Controls.Add(E83B579C);
		pnlHeader.Controls.Add(lblTitle);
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
		C933001E.Cursor = System.Windows.Forms.Cursors.Default;
		C933001E.Image = B912121A.D7043492;
		C933001E.Location = new System.Drawing.Point(3, 2);
		C933001E.Name = "pictureBox1";
		C933001E.Size = new System.Drawing.Size(34, 27);
		C933001E.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		C933001E.TabIndex = 76;
		C933001E.TabStop = false;
		E83B579C.Cursor = System.Windows.Forms.Cursors.Hand;
		E83B579C.FlatAppearance.BorderSize = 0;
		E83B579C.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E83B579C.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E83B579C.ForeColor = System.Drawing.Color.White;
		E83B579C.Location = new System.Drawing.Point(899, 1);
		E83B579C.Name = "btnMinimize";
		E83B579C.Size = new System.Drawing.Size(30, 30);
		E83B579C.TabIndex = 9;
		E83B579C.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E83B579C.UseVisualStyleBackColor = true;
		lblTitle.BackColor = System.Drawing.Color.Transparent;
		lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		lblTitle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTitle.ForeColor = System.Drawing.Color.Black;
		lblTitle.Location = new System.Drawing.Point(0, 0);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(748, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Check Proxy";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = lblTitle;
		bunifuDragControl_0.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(750, 404);
		base.Controls.Add(F58AEA8A);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchCheckProxy";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchCheckProxy_Load);
		F58AEA8A.ResumeLayout(false);
		F58AEA8A.PerformLayout();
		E8915A33.ResumeLayout(false);
		grDaTao.ResumeLayout(false);
		E93A21AB.ResumeLayout(false);
		E93A21AB.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)C933001E).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void C424AC8D()
	{
		DFA3CF27.Visible = true;
	}

	[CompilerGenerated]
	private void BB0AF39E()
	{
		DFA3CF27.Visible = false;
	}
}
