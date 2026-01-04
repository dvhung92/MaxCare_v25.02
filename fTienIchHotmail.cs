using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchHotmail : Form
{
	[CompilerGenerated]
	private sealed class A93C3DB0
	{
		internal string string_0;

		internal int int_0;

		internal fTienIchHotmail fTienIchHotmail_0;
	}

	[CompilerGenerated]
	private sealed class DD081B8D
	{
		internal string string_0;

		internal A93C3DB0 a93C3DB0_0;

		internal void method_0()
		{
			try
			{
				switch (a93C3DB0_0.string_0)
				{
				case "5":
				{
					string text7 = F70BFBB6.smethod_5(1, string_0.Split('|')[0], string_0.Split('|')[2] + "|" + string_0.Split('|')[3], 0);
					if (text7.Contains("fail") || text7 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|" + text7);
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text7);
					}
					break;
				}
				case "4":
				{
					string text2 = F70BFBB6.smethod_5(0, string_0.Split('|')[0], string_0.Split('|')[2] + "|" + string_0.Split('|')[3], 0);
					if (text2.Contains("fail") || text2 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|" + text2);
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text2);
					}
					break;
				}
				case "3":
				{
					string text3 = F70BFBB6.smethod_1(string_0.Split('|')[0], string_0.Split('|')[1]);
					if (text3 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|");
						break;
					}
					string text4 = F70BFBB6.smethod_3(text3);
					if (text4 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|" + text4);
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text4);
					}
					break;
				}
				case "2":
				{
					string text6 = F70BFBB6.B3A1051B(1, string_0.Split('|')[0], string_0.Split('|')[1], 0, "", "");
					if (text6.Contains("fail") || text6 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|" + text6);
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text6);
					}
					break;
				}
				case "1":
				{
					string text5 = F70BFBB6.B3A1051B(0, string_0.Split('|')[0], string_0.Split('|')[1], 0, "", "");
					if (text5.Contains("fail") || text5 == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|" + text5);
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text5);
					}
					break;
				}
				case "0":
				{
					string text = F70BFBB6.smethod_1(string_0.Split('|')[0], string_0.Split('|')[1]);
					if (text == "")
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtChuaTao, string_0 + "|");
					}
					else
					{
						a93C3DB0_0.fTienIchHotmail_0.B20625A5(a93C3DB0_0.fTienIchHotmail_0.txtDaTao, string_0 + "|" + text);
					}
					break;
				}
				}
			}
			catch (Exception object_)
			{
				GClass24.A83252B5(object_, 2);
			}
			Interlocked.Decrement(ref a93C3DB0_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class79
	{
		internal RichTextBox CC99CF09;

		internal string string_0;

		internal void C9870393()
		{
			Application.DoEvents();
			RichTextBox cC99CF = CC99CF09;
			cC99CF.Text = cC99CF.Text + string_0 + "\r\n";
		}
	}

	internal IContainer icontainer_0 = null;

	internal BunifuCards A4ACE70F;

	internal Panel B593A43F;

	internal BunifuDragControl bunifuDragControl_0;

	internal ToolTip toolTip_0;

	internal BunifuCards FC845434;

	internal Panel D725F9B1;

	internal Button B71A9AA0;

	internal PictureBox ACBCC42E;

	internal Button btnMinimize;

	internal BunifuCustomLabel lblTitle;

	internal Button btnAdd;

	internal RichTextBox txtInput;

	internal GroupBox grDaTao;

	internal RichTextBox txtDaTao;

	internal GroupBox groupBox1;

	internal ComboBox cbbFunctions;

	internal Label label1;

	internal GroupBox E72390A5;

	internal RichTextBox txtChuaTao;

	public fTienIchHotmail()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_0();
	}

	private void method_0()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("0", "Login hotmail");
		dictionary.Add("1", "Get otp Add mail");
		dictionary.Add("2", "Get otp Checkpoint");
		dictionary.Add("3", "Get OAuth2");
		dictionary.Add("4", "Get otp Add mail OAuth2");
		dictionary.Add("5", "Get otp Checkpoint OAuth2");
		GClass6.smethod_22(cbbFunctions, dictionary);
	}

	private void A488EBAE(object sender, EventArgs e)
	{
		Close();
	}

	private void EAA7C810(object sender, EventArgs e)
	{
		method_1();
	}

	private void method_1()
	{
		try
		{
			List<string> list = txtInput.smethod_9();
			string string_ = cbbFunctions.SelectedValue.ToString();
			int int_0 = 0;
			int num = 50;
			int num2 = 0;
			while (num2 < list.Count)
			{
				if (int_0 < num)
				{
					Interlocked.Increment(ref int_0);
					string string_0 = list[num2++];
					new Thread((ThreadStart)delegate
					{
						try
						{
							switch (string_)
							{
							case "5":
							{
								string text7 = F70BFBB6.smethod_5(1, string_0.Split('|')[0], string_0.Split('|')[2] + "|" + string_0.Split('|')[3], 0);
								if (text7.Contains("fail") || text7 == "")
								{
									B20625A5(txtChuaTao, string_0 + "|" + text7);
								}
								else
								{
									B20625A5(txtDaTao, string_0 + "|" + text7);
								}
								break;
							}
							case "4":
							{
								string text2 = F70BFBB6.smethod_5(0, string_0.Split('|')[0], string_0.Split('|')[2] + "|" + string_0.Split('|')[3], 0);
								if (text2.Contains("fail") || text2 == "")
								{
									B20625A5(txtChuaTao, string_0 + "|" + text2);
								}
								else
								{
									B20625A5(txtDaTao, string_0 + "|" + text2);
								}
								break;
							}
							case "3":
							{
								string text3 = F70BFBB6.smethod_1(string_0.Split('|')[0], string_0.Split('|')[1]);
								if (text3 == "")
								{
									B20625A5(txtChuaTao, string_0 + "|");
								}
								else
								{
									string text4 = F70BFBB6.smethod_3(text3);
									if (text4 == "")
									{
										B20625A5(txtChuaTao, string_0 + "|" + text4);
									}
									else
									{
										B20625A5(txtDaTao, string_0 + "|" + text4);
									}
								}
								break;
							}
							case "2":
							{
								string text6 = F70BFBB6.B3A1051B(1, string_0.Split('|')[0], string_0.Split('|')[1], 0, "", "");
								if (text6.Contains("fail") || text6 == "")
								{
									B20625A5(txtChuaTao, string_0 + "|" + text6);
								}
								else
								{
									B20625A5(txtDaTao, string_0 + "|" + text6);
								}
								break;
							}
							case "1":
							{
								string text5 = F70BFBB6.B3A1051B(0, string_0.Split('|')[0], string_0.Split('|')[1], 0, "", "");
								if (text5.Contains("fail") || text5 == "")
								{
									B20625A5(txtChuaTao, string_0 + "|" + text5);
								}
								else
								{
									B20625A5(txtDaTao, string_0 + "|" + text5);
								}
								break;
							}
							case "0":
							{
								string text = F70BFBB6.smethod_1(string_0.Split('|')[0], string_0.Split('|')[1]);
								if (text == "")
								{
									B20625A5(txtChuaTao, string_0 + "|");
								}
								else
								{
									B20625A5(txtDaTao, string_0 + "|" + text);
								}
								break;
							}
							}
						}
						catch (Exception object_)
						{
							GClass24.A83252B5(object_, 2);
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
			GClass24.A83252B5("Đã check xong!");
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void B20625A5(RichTextBox richTextBox_0, string FB9067BD)
	{
		richTextBox_0.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			RichTextBox richTextBox = richTextBox_0;
			richTextBox.Text = richTextBox.Text + FB9067BD + "\r\n";
		});
	}

	private void txtDaTao_TextChanged(object sender, EventArgs e)
	{
		GClass6.smethod_55(txtDaTao, grDaTao);
	}

	private void BEBB3114(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchHotmail_Load(object sender, EventArgs e)
	{
	}

	private void A6BF7115(object sender, EventArgs e)
	{
		try
		{
			List<string> list_ = txtChuaTao.Lines.ToList();
			list_ = GClass6.smethod_31(list_);
			E72390A5.Text = string.Format(GClass18.EB2AF72C("Die ({0})"), list_.Count.ToString());
		}
		catch
		{
		}
	}

	private void DB00FA90(object sender, EventArgs e)
	{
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
		A4ACE70F = new Bunifu.Framework.UI.BunifuCards();
		B593A43F = new System.Windows.Forms.Panel();
		cbbFunctions = new System.Windows.Forms.ComboBox();
		label1 = new System.Windows.Forms.Label();
		E72390A5 = new System.Windows.Forms.GroupBox();
		txtChuaTao = new System.Windows.Forms.RichTextBox();
		grDaTao = new System.Windows.Forms.GroupBox();
		txtDaTao = new System.Windows.Forms.RichTextBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		txtInput = new System.Windows.Forms.RichTextBox();
		btnAdd = new System.Windows.Forms.Button();
		FC845434 = new Bunifu.Framework.UI.BunifuCards();
		D725F9B1 = new System.Windows.Forms.Panel();
		B71A9AA0 = new System.Windows.Forms.Button();
		ACBCC42E = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		B593A43F.SuspendLayout();
		E72390A5.SuspendLayout();
		grDaTao.SuspendLayout();
		groupBox1.SuspendLayout();
		FC845434.SuspendLayout();
		D725F9B1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)ACBCC42E).BeginInit();
		SuspendLayout();
		A4ACE70F.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A4ACE70F.BackColor = System.Drawing.Color.White;
		A4ACE70F.BorderRadius = 5;
		A4ACE70F.BottomSahddow = true;
		A4ACE70F.color = System.Drawing.Color.SaddleBrown;
		A4ACE70F.LeftSahddow = false;
		A4ACE70F.Location = new System.Drawing.Point(0, 0);
		A4ACE70F.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		A4ACE70F.Name = "bunifuCards1";
		A4ACE70F.RightSahddow = true;
		A4ACE70F.ShadowDepth = 20;
		A4ACE70F.Size = new System.Drawing.Size(469, 47);
		A4ACE70F.TabIndex = 12;
		B593A43F.BackColor = System.Drawing.Color.White;
		B593A43F.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B593A43F.Controls.Add(cbbFunctions);
		B593A43F.Controls.Add(label1);
		B593A43F.Controls.Add(E72390A5);
		B593A43F.Controls.Add(grDaTao);
		B593A43F.Controls.Add(groupBox1);
		B593A43F.Controls.Add(btnAdd);
		B593A43F.Controls.Add(FC845434);
		B593A43F.Dock = System.Windows.Forms.DockStyle.Fill;
		B593A43F.Location = new System.Drawing.Point(0, 0);
		B593A43F.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		B593A43F.Name = "panel1";
		B593A43F.Size = new System.Drawing.Size(798, 405);
		B593A43F.TabIndex = 37;
		B593A43F.Paint += new System.Windows.Forms.PaintEventHandler(BEBB3114);
		cbbFunctions.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbFunctions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbFunctions.FormattingEnabled = true;
		cbbFunctions.Location = new System.Drawing.Point(405, 50);
		cbbFunctions.Name = "cbbFunctions";
		cbbFunctions.Size = new System.Drawing.Size(265, 24);
		cbbFunctions.TabIndex = 54;
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(339, 53);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(60, 16);
		label1.TabIndex = 53;
		label1.Text = "Function:";
		E72390A5.Controls.Add(txtChuaTao);
		E72390A5.ForeColor = System.Drawing.Color.DarkRed;
		E72390A5.Location = new System.Drawing.Point(339, 251);
		E72390A5.Name = "grChuaTao";
		E72390A5.Size = new System.Drawing.Size(448, 147);
		E72390A5.TabIndex = 51;
		E72390A5.TabStop = false;
		E72390A5.Text = "Fail (0)";
		txtChuaTao.Dock = System.Windows.Forms.DockStyle.Fill;
		txtChuaTao.Location = new System.Drawing.Point(3, 19);
		txtChuaTao.Name = "txtChuaTao";
		txtChuaTao.Size = new System.Drawing.Size(442, 125);
		txtChuaTao.TabIndex = 50;
		txtChuaTao.Text = "";
		txtChuaTao.WordWrap = false;
		txtChuaTao.TextChanged += new System.EventHandler(A6BF7115);
		grDaTao.Controls.Add(txtDaTao);
		grDaTao.ForeColor = System.Drawing.Color.DarkGreen;
		grDaTao.Location = new System.Drawing.Point(339, 91);
		grDaTao.Name = "grDaTao";
		grDaTao.Size = new System.Drawing.Size(448, 154);
		grDaTao.TabIndex = 51;
		grDaTao.TabStop = false;
		grDaTao.Text = "Success (0)";
		txtDaTao.Dock = System.Windows.Forms.DockStyle.Fill;
		txtDaTao.Location = new System.Drawing.Point(3, 19);
		txtDaTao.Name = "txtDaTao";
		txtDaTao.Size = new System.Drawing.Size(442, 132);
		txtDaTao.TabIndex = 50;
		txtDaTao.Text = "";
		txtDaTao.WordWrap = false;
		txtDaTao.TextChanged += new System.EventHandler(txtDaTao_TextChanged);
		groupBox1.Controls.Add(txtInput);
		groupBox1.Location = new System.Drawing.Point(6, 40);
		groupBox1.Name = "groupBox1";
		groupBox1.Size = new System.Drawing.Size(316, 358);
		groupBox1.TabIndex = 51;
		groupBox1.TabStop = false;
		groupBox1.Text = "Input: Email|Pass mail";
		txtInput.Location = new System.Drawing.Point(8, 22);
		txtInput.Name = "txtInput";
		txtInput.Size = new System.Drawing.Size(301, 330);
		txtInput.TabIndex = 50;
		txtInput.Text = "";
		txtInput.WordWrap = false;
		btnAdd.BackColor = System.Drawing.Color.Green;
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(676, 44);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(111, 36);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Check";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(EAA7C810);
		FC845434.BackColor = System.Drawing.Color.White;
		FC845434.BorderRadius = 0;
		FC845434.BottomSahddow = true;
		FC845434.color = System.Drawing.Color.SaddleBrown;
		FC845434.Controls.Add(D725F9B1);
		FC845434.Dock = System.Windows.Forms.DockStyle.Top;
		FC845434.LeftSahddow = false;
		FC845434.Location = new System.Drawing.Point(0, 0);
		FC845434.Name = "bunifuCards2";
		FC845434.RightSahddow = true;
		FC845434.ShadowDepth = 20;
		FC845434.Size = new System.Drawing.Size(796, 37);
		FC845434.TabIndex = 43;
		D725F9B1.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D725F9B1.BackColor = System.Drawing.Color.White;
		D725F9B1.Controls.Add(B71A9AA0);
		D725F9B1.Controls.Add(ACBCC42E);
		D725F9B1.Controls.Add(btnMinimize);
		D725F9B1.Controls.Add(lblTitle);
		D725F9B1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D725F9B1.Location = new System.Drawing.Point(0, 3);
		D725F9B1.Name = "pnlHeader";
		D725F9B1.Size = new System.Drawing.Size(796, 31);
		D725F9B1.TabIndex = 9;
		B71A9AA0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B71A9AA0.Cursor = System.Windows.Forms.Cursors.Hand;
		B71A9AA0.FlatAppearance.BorderSize = 0;
		B71A9AA0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B71A9AA0.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B71A9AA0.ForeColor = System.Drawing.Color.White;
		B71A9AA0.Image = B912121A.FF26B42E;
		B71A9AA0.Location = new System.Drawing.Point(765, 1);
		B71A9AA0.Name = "button2";
		B71A9AA0.Size = new System.Drawing.Size(30, 30);
		B71A9AA0.TabIndex = 77;
		B71A9AA0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		B71A9AA0.UseVisualStyleBackColor = true;
		B71A9AA0.Click += new System.EventHandler(A488EBAE);
		ACBCC42E.Cursor = System.Windows.Forms.Cursors.Default;
		ACBCC42E.Image = B912121A.D7043492;
		ACBCC42E.Location = new System.Drawing.Point(3, 2);
		ACBCC42E.Name = "pictureBox1";
		ACBCC42E.Size = new System.Drawing.Size(34, 27);
		ACBCC42E.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		ACBCC42E.TabIndex = 76;
		ACBCC42E.TabStop = false;
		ACBCC42E.Click += new System.EventHandler(DB00FA90);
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
		lblTitle.Size = new System.Drawing.Size(796, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Hotmail";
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
		base.ClientSize = new System.Drawing.Size(798, 405);
		base.Controls.Add(B593A43F);
		base.Controls.Add(A4ACE70F);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchHotmail";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchHotmail_Load);
		B593A43F.ResumeLayout(false);
		B593A43F.PerformLayout();
		E72390A5.ResumeLayout(false);
		grDaTao.ResumeLayout(false);
		groupBox1.ResumeLayout(false);
		FC845434.ResumeLayout(false);
		D725F9B1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)ACBCC42E).EndInit();
		ResumeLayout(false);
	}
}
