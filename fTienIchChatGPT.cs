using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchChatGPT : Form
{
	[CompilerGenerated]
	private sealed class Class95
	{
		internal fTienIchChatGPT A6ABFB1F;

		internal string string_0;

		internal string EB839CB0;

		internal void method_0()
		{
			E9126228 CS_0024_003C_003E8__locals0 = new E9126228
			{
				class95_0 = this
			};
			A6ABFB1F.DD08C98B(bool_1: true);
			CS_0024_003C_003E8__locals0.string_0 = "";
			try
			{
				string_0 = string_0.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"")
					.Replace("'", "\\'");
				CS_0024_003C_003E8__locals0.string_0 = GClass6.A6980434("ChatGPT('" + EB839CB0 + "', '" + string_0 + "')");
			}
			catch
			{
			}
			A6ABFB1F.DD08C98B(bool_1: false);
			A6ABFB1F.DC141FA1.Invoke((MethodInvoker)delegate
			{
				CS_0024_003C_003E8__locals0.class95_0.A6ABFB1F.DC141FA1.Text = CS_0024_003C_003E8__locals0.string_0;
			});
		}
	}

	[CompilerGenerated]
	private sealed class E9126228
	{
		internal string string_0;

		internal Class95 class95_0;

		internal void DD23703A()
		{
			class95_0.A6ABFB1F.DC141FA1.Text = string_0;
		}
	}

	[CompilerGenerated]
	private sealed class D4164589
	{
		internal fTienIchChatGPT fTienIchChatGPT_0;

		internal bool A1127A8D;

		internal void method_0()
		{
			fTienIchChatGPT_0.progressBar.Visible = A1127A8D;
		}
	}

	internal static List<string> D13D0E3B;

	internal static List<string> list_0;

	internal static bool bool_0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards BC98F130;

	internal Panel DF29C615;

	internal BunifuCustomLabel CC228E25;

	internal Button E4AB8929;

	internal BunifuDragControl E1A63238;

	internal PictureBox pictureBox1;

	internal RichTextBox txtContent;

	internal Label label17;

	internal Label E2B904AC;

	internal Button btnCheck;

	internal Label BC2F53BB;

	internal TextBox txtApiKey;

	internal RichTextBox DC141FA1;

	internal ProgressBar progressBar;

	internal LinkLabel linkLabel1;

	internal CheckBox B33DE18A;

	public fTienIchChatGPT()
	{
		InitializeComponent();
		bool_0 = false;
		GClass18.smethod_3(this);
		txtApiKey.Text = GClass21.smethod_0("configChatGPT").method_1("apiKey");
	}

	private void E4AB8929_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void DC141FA1_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtContent, label17);
	}

	private void btnCheck_Click(object sender, EventArgs e)
	{
		if (txtApiKey.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lòng nhập API Key!", 3);
			txtApiKey.Focus();
			return;
		}
		GClass21.smethod_0("configChatGPT").method_6("apiKey", txtApiKey.Text.Trim());
		GClass21.smethod_2("configChatGPT");
		if (txtContent.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lòng nhập nội dung!", 3);
			txtContent.Focus();
			return;
		}
		string EB839CB0 = txtApiKey.Text.Trim();
		string string_0 = txtContent.Text.Trim();
		Thread thread = new Thread((ThreadStart)delegate
		{
			DD08C98B(bool_1: true);
			string string_ = "";
			try
			{
				string_0 = string_0.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"")
					.Replace("'", "\\'");
				string_ = GClass6.A6980434("ChatGPT('" + EB839CB0 + "', '" + string_0 + "')");
			}
			catch
			{
			}
			DD08C98B(bool_1: false);
			DC141FA1.Invoke((MethodInvoker)delegate
			{
				DC141FA1.Text = string_;
			});
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void DD08C98B(bool bool_1)
	{
		progressBar.Invoke((MethodInvoker)delegate
		{
			progressBar.Visible = bool_1;
		});
	}

	private void B03B3510(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.FE8B6798("https://www.youtube.com/watch?v=alxMQWAaS2M");
	}

	private void B33DE18A_CheckedChanged(object sender, EventArgs e)
	{
		DC141FA1.WordWrap = B33DE18A.Checked;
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
		BC98F130 = new Bunifu.Framework.UI.BunifuCards();
		DF29C615 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E4AB8929 = new System.Windows.Forms.Button();
		CC228E25 = new Bunifu.Framework.UI.BunifuCustomLabel();
		E1A63238 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		txtContent = new System.Windows.Forms.RichTextBox();
		label17 = new System.Windows.Forms.Label();
		E2B904AC = new System.Windows.Forms.Label();
		btnCheck = new System.Windows.Forms.Button();
		BC2F53BB = new System.Windows.Forms.Label();
		txtApiKey = new System.Windows.Forms.TextBox();
		DC141FA1 = new System.Windows.Forms.RichTextBox();
		progressBar = new System.Windows.Forms.ProgressBar();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		B33DE18A = new System.Windows.Forms.CheckBox();
		BC98F130.SuspendLayout();
		DF29C615.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		BC98F130.BackColor = System.Drawing.Color.White;
		BC98F130.BorderRadius = 0;
		BC98F130.BottomSahddow = true;
		BC98F130.color = System.Drawing.Color.SaddleBrown;
		BC98F130.Controls.Add(DF29C615);
		BC98F130.Dock = System.Windows.Forms.DockStyle.Top;
		BC98F130.LeftSahddow = false;
		BC98F130.Location = new System.Drawing.Point(0, 0);
		BC98F130.Name = "bunifuCards1";
		BC98F130.RightSahddow = true;
		BC98F130.ShadowDepth = 20;
		BC98F130.Size = new System.Drawing.Size(840, 34);
		BC98F130.TabIndex = 0;
		DF29C615.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		DF29C615.BackColor = System.Drawing.Color.White;
		DF29C615.Controls.Add(pictureBox1);
		DF29C615.Controls.Add(E4AB8929);
		DF29C615.Controls.Add(CC228E25);
		DF29C615.Location = new System.Drawing.Point(0, 3);
		DF29C615.Name = "pnlHeader";
		DF29C615.Size = new System.Drawing.Size(840, 28);
		DF29C615.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		E4AB8929.Cursor = System.Windows.Forms.Cursors.Hand;
		E4AB8929.Dock = System.Windows.Forms.DockStyle.Right;
		E4AB8929.FlatAppearance.BorderSize = 0;
		E4AB8929.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E4AB8929.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E4AB8929.ForeColor = System.Drawing.Color.White;
		E4AB8929.Image = B912121A.FF26B42E;
		E4AB8929.Location = new System.Drawing.Point(808, 0);
		E4AB8929.Name = "btnMinimize";
		E4AB8929.Size = new System.Drawing.Size(32, 28);
		E4AB8929.TabIndex = 9;
		E4AB8929.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E4AB8929.UseVisualStyleBackColor = true;
		E4AB8929.Click += new System.EventHandler(E4AB8929_Click);
		CC228E25.BackColor = System.Drawing.Color.Transparent;
		CC228E25.Cursor = System.Windows.Forms.Cursors.SizeAll;
		CC228E25.Dock = System.Windows.Forms.DockStyle.Fill;
		CC228E25.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CC228E25.ForeColor = System.Drawing.Color.Black;
		CC228E25.Location = new System.Drawing.Point(0, 0);
		CC228E25.Name = "bunifuCustomLabel1";
		CC228E25.Size = new System.Drawing.Size(840, 28);
		CC228E25.TabIndex = 1;
		CC228E25.Text = "ChatGPT";
		CC228E25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E1A63238.Fixed = true;
		E1A63238.Horizontal = true;
		E1A63238.TargetControl = CC228E25;
		E1A63238.Vertical = true;
		txtContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtContent.Font = new System.Drawing.Font("Tahoma", 9.75f);
		txtContent.Location = new System.Drawing.Point(13, 92);
		txtContent.Name = "txtContent";
		txtContent.Size = new System.Drawing.Size(813, 121);
		txtContent.TabIndex = 146;
		txtContent.Text = "";
		txtContent.WordWrap = false;
		txtContent.TextChanged += new System.EventHandler(DC141FA1_TextChanged);
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label17.Location = new System.Drawing.Point(10, 73);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(94, 16);
		label17.TabIndex = 145;
		label17.Text = "Nhập nội dung:";
		E2B904AC.AutoSize = true;
		E2B904AC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		E2B904AC.Location = new System.Drawing.Point(10, 277);
		E2B904AC.Name = "label1";
		E2B904AC.Size = new System.Drawing.Size(55, 16);
		E2B904AC.TabIndex = 145;
		E2B904AC.Text = "Kết quả:";
		btnCheck.BackColor = System.Drawing.Color.Green;
		btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCheck.FlatAppearance.BorderSize = 0;
		btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCheck.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCheck.ForeColor = System.Drawing.Color.White;
		btnCheck.Location = new System.Drawing.Point(364, 230);
		btnCheck.Name = "btnCheck";
		btnCheck.Size = new System.Drawing.Size(118, 33);
		btnCheck.TabIndex = 147;
		btnCheck.Text = "Start";
		btnCheck.UseVisualStyleBackColor = false;
		btnCheck.Click += new System.EventHandler(btnCheck_Click);
		BC2F53BB.AutoSize = true;
		BC2F53BB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		BC2F53BB.Location = new System.Drawing.Point(10, 50);
		BC2F53BB.Name = "label2";
		BC2F53BB.Size = new System.Drawing.Size(55, 16);
		BC2F53BB.TabIndex = 145;
		BC2F53BB.Text = "API Key:";
		txtApiKey.Font = new System.Drawing.Font("Tahoma", 9.75f);
		txtApiKey.Location = new System.Drawing.Point(71, 47);
		txtApiKey.Name = "txtApiKey";
		txtApiKey.Size = new System.Drawing.Size(755, 23);
		txtApiKey.TabIndex = 148;
		DC141FA1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		DC141FA1.Font = new System.Drawing.Font("Tahoma", 9.75f);
		DC141FA1.Location = new System.Drawing.Point(13, 296);
		DC141FA1.Name = "txtResult";
		DC141FA1.Size = new System.Drawing.Size(813, 293);
		DC141FA1.TabIndex = 146;
		DC141FA1.Text = "";
		DC141FA1.WordWrap = false;
		DC141FA1.TextChanged += new System.EventHandler(DC141FA1_TextChanged);
		progressBar.Location = new System.Drawing.Point(521, 235);
		progressBar.Name = "progressBar";
		progressBar.Size = new System.Drawing.Size(258, 23);
		progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
		progressBar.TabIndex = 149;
		progressBar.Visible = false;
		linkLabel1.AutoSize = true;
		linkLabel1.Location = new System.Drawing.Point(12, 238);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(288, 16);
		linkLabel1.TabIndex = 150;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "Hướng dẫn tạo tài khoản ChatGPT và lấy API Key!";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(B03B3510);
		B33DE18A.AutoSize = true;
		B33DE18A.Cursor = System.Windows.Forms.Cursors.Hand;
		B33DE18A.Location = new System.Drawing.Point(743, 276);
		B33DE18A.Name = "ckbWordWap";
		B33DE18A.Size = new System.Drawing.Size(88, 20);
		B33DE18A.TabIndex = 151;
		B33DE18A.Text = "WordWrap";
		B33DE18A.UseVisualStyleBackColor = true;
		B33DE18A.CheckedChanged += new System.EventHandler(B33DE18A_CheckedChanged);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(840, 601);
		base.Controls.Add(B33DE18A);
		base.Controls.Add(linkLabel1);
		base.Controls.Add(progressBar);
		base.Controls.Add(txtApiKey);
		base.Controls.Add(btnCheck);
		base.Controls.Add(DC141FA1);
		base.Controls.Add(txtContent);
		base.Controls.Add(BC2F53BB);
		base.Controls.Add(E2B904AC);
		base.Controls.Add(label17);
		base.Controls.Add(BC98F130);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fTienIchChatGPT";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		BC98F130.ResumeLayout(false);
		DF29C615.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
