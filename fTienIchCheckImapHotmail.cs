using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckImapHotmail : Form
{
	private enum Enum1
	{
		[Description("Check Connect Hotmail")]
		const_0,
		[Description("Get Code")]
		BDA62B3E
	}

	[CompilerGenerated]
	private sealed class AEA7341F
	{
		internal fTienIchCheckImapHotmail fTienIchCheckImapHotmail_0;

		internal Enum1 enum1_0;

		internal void method_0()
		{
			fTienIchCheckImapHotmail_0.B02E0E8F.Visible = true;
		}

		internal void method_1()
		{
			fTienIchCheckImapHotmail_0.B02E0E8F.Visible = false;
		}
	}

	[CompilerGenerated]
	private sealed class Class87
	{
		internal string CF161219;

		internal int DA9E9DB2;

		internal AEA7341F aea7341F_0;
	}

	[CompilerGenerated]
	private sealed class AD29C4B6
	{
		internal string string_0;

		internal Class87 class87_0;

		internal void method_0()
		{
			try
			{
				if (class87_0.aea7341F_0.enum1_0 == Enum1.const_0)
				{
					if (class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_1(string_0))
					{
						class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_0(class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.txtDaTao, string_0);
					}
					else
					{
						class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_0(class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.txtChuaTao, string_0);
					}
				}
				else if (class87_0.aea7341F_0.enum1_0 == Enum1.BDA62B3E)
				{
					string text = class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_2(string_0, class87_0.CF161219);
					if (text.StartsWith("0|"))
					{
						class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_0(class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.txtChuaTao, string_0);
					}
					else
					{
						class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.method_0(class87_0.aea7341F_0.fTienIchCheckImapHotmail_0.txtDaTao, string_0 + "|" + text.Split('|')[1]);
					}
				}
			}
			catch (Exception object_)
			{
				GClass24.A83252B5(object_, 2);
			}
			Interlocked.Decrement(ref class87_0.DA9E9DB2);
		}
	}

	[CompilerGenerated]
	private sealed class Class88
	{
		internal RichTextBox CF3E3904;

		internal string B52D11AB;

		internal void method_0()
		{
			Application.DoEvents();
			RichTextBox cF3E = CF3E3904;
			cF3E.Text = cF3E.Text + B52D11AB + "\r\n";
		}
	}

	internal IContainer F2B7753E = null;

	internal BunifuCards C12A7F97;

	internal Panel panel1;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip A1A45833;

	internal BunifuCards D79DAA00;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel lblTitle;

	internal Button btnAdd;

	internal RichTextBox txtInput;

	internal GroupBox B8819A9E;

	internal RichTextBox txtDaTao;

	internal GroupBox A7030C2A;

	internal Button A519681C;

	internal TextBox D203C6BD;

	internal RadioButton E21B7830;

	internal RadioButton rbNhapTuFile;

	internal GroupBox grChuaTao;

	internal RichTextBox txtChuaTao;

	internal Label B02E0E8F;

	internal TextBox txtTypeGet;

	internal Button btnGetCode;

	public fTienIchCheckImapHotmail()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void E11BC886()
	{
		GClass18.smethod_0(rbNhapTuFile);
		GClass18.smethod_0(A519681C);
		GClass18.smethod_0(E21B7830);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		AB04FE01(Enum1.const_0);
	}

	private void AB04FE01(Enum1 enum1_0)
	{
		try
		{
			List<string> list = new List<string>();
			string text = D203C6BD.Text.Trim();
			if (rbNhapTuFile.Checked)
			{
				if (text.EndsWith(".txt"))
				{
					if (!File.Exists(text))
					{
						GClass24.A83252B5("File dữ liệu nhập không tồn tại!", 2);
					}
				}
				else
				{
					GClass24.A83252B5("File nhập vào chỉ hỗ trợ đối với File (.txt)!", 2);
				}
			}
			if (rbNhapTuFile.Checked)
			{
				list = File.ReadAllLines(text).ToList();
			}
			else if (E21B7830.Checked)
			{
				list = txtInput.Lines.ToList();
			}
			string CF161219 = txtTypeGet.Text.Trim();
			int DA9E9DB2 = 0;
			int num = 50;
			B02E0E8F.Invoke((MethodInvoker)delegate
			{
				B02E0E8F.Visible = true;
			});
			int num2 = 0;
			while (num2 < list.Count)
			{
				if (DA9E9DB2 < num)
				{
					Interlocked.Increment(ref DA9E9DB2);
					string string_0 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						try
						{
							if (enum1_0 == Enum1.const_0)
							{
								if (method_1(string_0))
								{
									method_0(txtDaTao, string_0);
								}
								else
								{
									method_0(txtChuaTao, string_0);
								}
							}
							else if (enum1_0 == Enum1.BDA62B3E)
							{
								string text2 = method_2(string_0, CF161219);
								if (text2.StartsWith("0|"))
								{
									method_0(txtChuaTao, string_0);
								}
								else
								{
									method_0(txtDaTao, string_0 + "|" + text2.Split('|')[1]);
								}
							}
						}
						catch (Exception object_)
						{
							GClass24.A83252B5(object_, 2);
						}
						Interlocked.Decrement(ref DA9E9DB2);
					}).Start();
				}
				else
				{
					Application.DoEvents();
					GClass6.smethod_47(1.0);
				}
			}
			while (DA9E9DB2 > 0)
			{
				GClass6.smethod_47(1.0);
			}
			B02E0E8F.Invoke((MethodInvoker)delegate
			{
				B02E0E8F.Visible = false;
			});
			GClass24.A83252B5("Đã check xong!");
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void method_0(RichTextBox richTextBox_0, string CCA3273C)
	{
		richTextBox_0.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + CCA3273C + "\r\n";
		});
	}

	private bool method_1(string string_0)
	{
		try
		{
			string[] array = string_0.Split('|');
			string text = array[0];
			string text2 = array[1];
			if (text == "" || text2 == "")
			{
				return false;
			}
			string f42BF20A = "";
			if (array.Length > 3)
			{
				f42BF20A = array[2] + "|" + array[3];
			}
			return F70BFBB6.smethod_0(text, text2, f42BF20A);
		}
		catch
		{
		}
		return false;
	}

	private string method_2(string DA060FA6, string D306871B)
	{
		try
		{
			string[] array = DA060FA6.Split('|');
			string text = array[0];
			string text2 = array[1];
			if (text == "" || text2 == "")
			{
				return "0|";
			}
			string text3 = F70BFBB6.B3A1051B(Convert.ToInt32(D306871B), text, text2, 0, "", "");
			if (text3 == "fail")
			{
				return "0|";
			}
			return "1|" + text3;
		}
		catch
		{
		}
		return "";
	}

	private void txtInput_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtInput.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E21B7830.Text = string.Format(GClass18.EB2AF72C("Tự nhập ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void rbNhapTuFile_CheckedChanged(object sender, EventArgs e)
	{
		D203C6BD.Enabled = rbNhapTuFile.Checked;
		A519681C.Enabled = rbNhapTuFile.Checked;
	}

	private void B81DE40A(object sender, EventArgs e)
	{
		txtInput.Enabled = E21B7830.Checked;
	}

	private void A519681C_Click(object sender, EventArgs e)
	{
		D203C6BD.Text = GClass6.smethod_34();
	}

	private void txtDaTao_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtDaTao.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			B8819A9E.Text = string.Format(GClass18.EB2AF72C("Live ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void CAABAB83(object sender, EventArgs e)
	{
		rbNhapTuFile_CheckedChanged(null, null);
		B81DE40A(null, null);
	}

	private void txtChuaTao_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtChuaTao.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			grChuaTao.Text = string.Format(GClass18.EB2AF72C("Die ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control)
		{
			btnGetCode.Visible = true;
			txtTypeGet.Visible = true;
		}
	}

	private void btnGetCode_Click(object sender, EventArgs e)
	{
		AB04FE01(Enum1.BDA62B3E);
	}

	protected override void Dispose(bool EB004539)
	{
		if (EB004539 && F2B7753E != null)
		{
			F2B7753E.Dispose();
		}
		base.Dispose(EB004539);
	}

	private void InitializeComponent()
	{
		F2B7753E = new System.ComponentModel.Container();
		C12A7F97 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		B02E0E8F = new System.Windows.Forms.Label();
		grChuaTao = new System.Windows.Forms.GroupBox();
		txtChuaTao = new System.Windows.Forms.RichTextBox();
		txtTypeGet = new System.Windows.Forms.TextBox();
		B8819A9E = new System.Windows.Forms.GroupBox();
		txtDaTao = new System.Windows.Forms.RichTextBox();
		A7030C2A = new System.Windows.Forms.GroupBox();
		A519681C = new System.Windows.Forms.Button();
		txtInput = new System.Windows.Forms.RichTextBox();
		D203C6BD = new System.Windows.Forms.TextBox();
		E21B7830 = new System.Windows.Forms.RadioButton();
		rbNhapTuFile = new System.Windows.Forms.RadioButton();
		btnGetCode = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		D79DAA00 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(F2B7753E);
		A1A45833 = new System.Windows.Forms.ToolTip(F2B7753E);
		panel1.SuspendLayout();
		grChuaTao.SuspendLayout();
		B8819A9E.SuspendLayout();
		A7030C2A.SuspendLayout();
		D79DAA00.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		C12A7F97.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C12A7F97.BackColor = System.Drawing.Color.White;
		C12A7F97.BorderRadius = 5;
		C12A7F97.BottomSahddow = true;
		C12A7F97.color = System.Drawing.Color.SaddleBrown;
		C12A7F97.LeftSahddow = false;
		C12A7F97.Location = new System.Drawing.Point(0, 0);
		C12A7F97.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		C12A7F97.Name = "bunifuCards1";
		C12A7F97.RightSahddow = true;
		C12A7F97.ShadowDepth = 20;
		C12A7F97.Size = new System.Drawing.Size(466, 47);
		C12A7F97.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B02E0E8F);
		panel1.Controls.Add(grChuaTao);
		panel1.Controls.Add(txtTypeGet);
		panel1.Controls.Add(B8819A9E);
		panel1.Controls.Add(A7030C2A);
		panel1.Controls.Add(btnGetCode);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(D79DAA00);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(795, 404);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		B02E0E8F.AutoSize = true;
		B02E0E8F.ForeColor = System.Drawing.Color.DarkGreen;
		B02E0E8F.Location = new System.Drawing.Point(480, 59);
		B02E0E8F.Name = "lblStatus";
		B02E0E8F.Size = new System.Drawing.Size(70, 16);
		B02E0E8F.TabIndex = 52;
		B02E0E8F.Text = "Checking...";
		B02E0E8F.Visible = false;
		grChuaTao.Controls.Add(txtChuaTao);
		grChuaTao.ForeColor = System.Drawing.Color.DarkRed;
		grChuaTao.Location = new System.Drawing.Point(566, 91);
		grChuaTao.Name = "grChuaTao";
		grChuaTao.Size = new System.Drawing.Size(221, 307);
		grChuaTao.TabIndex = 51;
		grChuaTao.TabStop = false;
		grChuaTao.Text = "Die (0)";
		txtChuaTao.Dock = System.Windows.Forms.DockStyle.Fill;
		txtChuaTao.Location = new System.Drawing.Point(3, 19);
		txtChuaTao.Name = "txtChuaTao";
		txtChuaTao.Size = new System.Drawing.Size(215, 285);
		txtChuaTao.TabIndex = 50;
		txtChuaTao.Text = "";
		txtChuaTao.WordWrap = false;
		txtChuaTao.TextChanged += new System.EventHandler(txtChuaTao_TextChanged);
		txtTypeGet.Location = new System.Drawing.Point(675, 56);
		txtTypeGet.Name = "txtTypeGet";
		txtTypeGet.Size = new System.Drawing.Size(28, 23);
		txtTypeGet.TabIndex = 1;
		txtTypeGet.Text = "1";
		txtTypeGet.Visible = false;
		B8819A9E.Controls.Add(txtDaTao);
		B8819A9E.ForeColor = System.Drawing.Color.DarkGreen;
		B8819A9E.Location = new System.Drawing.Point(339, 91);
		B8819A9E.Name = "grDaTao";
		B8819A9E.Size = new System.Drawing.Size(221, 307);
		B8819A9E.TabIndex = 51;
		B8819A9E.TabStop = false;
		B8819A9E.Text = "Live (0)";
		txtDaTao.Dock = System.Windows.Forms.DockStyle.Fill;
		txtDaTao.Location = new System.Drawing.Point(3, 19);
		txtDaTao.Name = "txtDaTao";
		txtDaTao.Size = new System.Drawing.Size(215, 285);
		txtDaTao.TabIndex = 50;
		txtDaTao.Text = "";
		txtDaTao.WordWrap = false;
		txtDaTao.TextChanged += new System.EventHandler(txtDaTao_TextChanged);
		A7030C2A.Controls.Add(A519681C);
		A7030C2A.Controls.Add(txtInput);
		A7030C2A.Controls.Add(D203C6BD);
		A7030C2A.Controls.Add(E21B7830);
		A7030C2A.Controls.Add(rbNhapTuFile);
		A7030C2A.Location = new System.Drawing.Point(6, 40);
		A7030C2A.Name = "groupBox1";
		A7030C2A.Size = new System.Drawing.Size(316, 358);
		A7030C2A.TabIndex = 51;
		A7030C2A.TabStop = false;
		A7030C2A.Text = "Input: Email|Pass mail";
		A519681C.Cursor = System.Windows.Forms.Cursors.Hand;
		A519681C.Location = new System.Drawing.Point(243, 21);
		A519681C.Name = "btnNhapTuFile";
		A519681C.Size = new System.Drawing.Size(64, 26);
		A519681C.TabIndex = 2;
		A519681C.Text = "Chọn";
		A519681C.Click += new System.EventHandler(A519681C_Click);
		txtInput.Location = new System.Drawing.Point(30, 75);
		txtInput.Name = "txtInput";
		txtInput.Size = new System.Drawing.Size(277, 277);
		txtInput.TabIndex = 50;
		txtInput.Text = "";
		txtInput.WordWrap = false;
		txtInput.TextChanged += new System.EventHandler(txtInput_TextChanged);
		D203C6BD.Location = new System.Drawing.Point(110, 22);
		D203C6BD.Name = "txtNhapTuFile";
		D203C6BD.Size = new System.Drawing.Size(127, 23);
		D203C6BD.TabIndex = 1;
		E21B7830.AutoSize = true;
		E21B7830.Checked = true;
		E21B7830.Cursor = System.Windows.Forms.Cursors.Hand;
		E21B7830.Location = new System.Drawing.Point(9, 49);
		E21B7830.Name = "rbTuNhap";
		E21B7830.Size = new System.Drawing.Size(94, 20);
		E21B7830.TabIndex = 0;
		E21B7830.TabStop = true;
		E21B7830.Text = "Tự nhập (0)";
		E21B7830.UseVisualStyleBackColor = true;
		E21B7830.CheckedChanged += new System.EventHandler(B81DE40A);
		rbNhapTuFile.AutoSize = true;
		rbNhapTuFile.Cursor = System.Windows.Forms.Cursors.Hand;
		rbNhapTuFile.Location = new System.Drawing.Point(9, 23);
		rbNhapTuFile.Name = "rbNhapTuFile";
		rbNhapTuFile.Size = new System.Drawing.Size(94, 20);
		rbNhapTuFile.TabIndex = 0;
		rbNhapTuFile.Text = "Nhập từ File";
		rbNhapTuFile.UseVisualStyleBackColor = true;
		rbNhapTuFile.CheckedChanged += new System.EventHandler(rbNhapTuFile_CheckedChanged);
		btnGetCode.BackColor = System.Drawing.Color.Green;
		btnGetCode.Cursor = System.Windows.Forms.Cursors.Hand;
		btnGetCode.FlatAppearance.BorderSize = 0;
		btnGetCode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnGetCode.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnGetCode.ForeColor = System.Drawing.Color.White;
		btnGetCode.Location = new System.Drawing.Point(709, 50);
		btnGetCode.Name = "btnGetCode";
		btnGetCode.Size = new System.Drawing.Size(75, 36);
		btnGetCode.TabIndex = 45;
		btnGetCode.Text = "Get Code";
		btnGetCode.UseVisualStyleBackColor = false;
		btnGetCode.Visible = false;
		btnGetCode.Click += new System.EventHandler(btnGetCode_Click);
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(339, 49);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(135, 36);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Check";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		D79DAA00.BackColor = System.Drawing.Color.White;
		D79DAA00.BorderRadius = 0;
		D79DAA00.BottomSahddow = true;
		D79DAA00.color = System.Drawing.Color.SaddleBrown;
		D79DAA00.Controls.Add(pnlHeader);
		D79DAA00.Dock = System.Windows.Forms.DockStyle.Top;
		D79DAA00.LeftSahddow = false;
		D79DAA00.Location = new System.Drawing.Point(0, 0);
		D79DAA00.Name = "bunifuCards2";
		D79DAA00.RightSahddow = true;
		D79DAA00.ShadowDepth = 20;
		D79DAA00.Size = new System.Drawing.Size(793, 37);
		D79DAA00.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(lblTitle);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(793, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(762, 1);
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
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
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
		lblTitle.BackColor = System.Drawing.Color.Transparent;
		lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		lblTitle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTitle.ForeColor = System.Drawing.Color.Black;
		lblTitle.Location = new System.Drawing.Point(0, 0);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(793, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Check có thể kết nối Email bằng Imap không?";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = lblTitle;
		bunifuDragControl_0.Vertical = true;
		A1A45833.AutomaticDelay = 0;
		A1A45833.AutoPopDelay = 10000;
		A1A45833.InitialDelay = 200;
		A1A45833.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(795, 404);
		base.Controls.Add(panel1);
		base.Controls.Add(C12A7F97);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchCheckImapHotmail";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(CAABAB83);
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		grChuaTao.ResumeLayout(false);
		B8819A9E.ResumeLayout(false);
		A7030C2A.ResumeLayout(false);
		A7030C2A.PerformLayout();
		D79DAA00.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
