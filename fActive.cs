using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fActive : Form
{
	internal int A7233B11 = 0;

	internal Bitmap C8250FB1 = B912121A.E1932026;

	internal Bitmap bitmap_0 = B912121A.Bitmap_181;

	internal IContainer C1A25C18 = null;

	internal BunifuCards bunifuCards1;

	internal Panel E0098E97;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal BunifuMetroTextbox txbUserName;

	internal BunifuCustomLabel bunifuCustomLabel2;

	internal BunifuCustomLabel D9017282;

	internal BunifuMetroTextbox A3390F9D;

	internal Button btnLogin;

	internal Label D484E20F;

	internal LinkLabel linkLabel1;

	internal Label EF031C27;

	internal Button EB87E501;

	internal BunifuDragControl EC16783F;

	internal PictureBox pictureBox2;

	internal BunifuCustomLabel bunifuCustomLabel8;

	internal BunifuCustomLabel BB3C5A1F;

	internal BunifuCustomLabel bunifuCustomLabel4;

	internal BunifuCustomLabel lblKey;

	internal BunifuCustomLabel bunifuCustomLabel7;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuCustomLabel bunifuCustomLabel5;

	internal BunifuCustomLabel DC1E643B;

	internal ComboBox DC8B8226;

	internal LinkLabel C38E7D00;

	internal Label FB8BD18C;

	internal PictureBox picLanguage;

	public fActive(int int_0)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		A7233B11 = int_0;
		D484E20F.Text = B8B9DC04(int_0);
		lblKey.Text = GClass6.B2080808();
		GClass6.smethod_22(DC8B8226, E638E032.C93C0136());
		picLanguage.Image = ((E638E032.A1B75A85() != "VN") ? C8250FB1 : bitmap_0);
		bunifuCustomLabel1.Text = bunifuCustomLabel1.Text.Split('-')[0] + "- " + GClass18.EB2AF72C(bunifuCustomLabel1.Text.Split('-')[1].Trim());
	}

	public fActive(string AA26371A)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		D484E20F.Text = AA26371A;
		lblKey.Text = GClass6.B2080808();
		GClass6.smethod_22(DC8B8226, E638E032.C93C0136());
		picLanguage.Image = ((E638E032.A1B75A85() != "VN") ? C8250FB1 : bitmap_0);
	}

	private void EB87E501_Click(object sender, EventArgs e)
	{
		Environment.Exit(0);
	}

	private string B8B9DC04(int int_0 = 0)
	{
		return int_0 switch
		{
			0 => "", 
			1 => GClass18.EB2AF72C("Vui lòng đăng nhập để sử dụng phần mềm!!!"), 
			2 => GClass18.EB2AF72C("Thiết bị của bạn chưa được kích hoạt!!!"), 
			3 => GClass18.EB2AF72C("Thiết bị của bạn đã hết hạn sử dụng!!!"), 
			4 => GClass18.EB2AF72C("Tài khoản hoặc mật khẩu bạn nhập không đúng!!!"), 
			5 => GClass18.EB2AF72C("Server Error!!!"), 
			_ => GClass18.EB2AF72C("Lỗi không xác định!!!"), 
		};
	}

	private void btnLogin_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			btnLogin.Invoke((MethodInvoker)delegate
			{
				btnLogin.Enabled = false;
			});
			D484E20F.Invoke((MethodInvoker)delegate
			{
				D484E20F.Text = GClass18.EB2AF72C("Đang kiểm tra đăng nhập...");
			});
			try
			{
                D484E20F.Invoke((MethodInvoker)delegate
                {
                    D484E20F.Text = GClass18.EB2AF72C("Đăng nhập thành công!");
                });
                GClass6.FE0C0783();
            }
			catch (Exception ex)
			{
				GClass24.A83252B5("Active error:\n" + ex.ToString(), 3);
				GClass6.smethod_56(null, ex, "Active error");
				GClass24.A83252B5("Lỗi không xác định!!!", 2);
			}
			btnLogin.Invoke((MethodInvoker)delegate
			{
				btnLogin.Enabled = true;
			});
		}).Start();
	}

	private void C88673A9(object sender, FormClosingEventArgs e)
	{
		Environment.Exit(0);
	}

	private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GClass6.smethod_73("https://app.minsoftware.vn/signup");
	}

	private void C63B5721(object sender, EventArgs e)
	{
		GClass6.SetTextToClipboard(lblKey.Text);
		GClass24.A83252B5("Đã copy mã thiết bị!");
	}

	private void A3390F9D_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnLogin_Click(null, null);
		}
	}

	private void BCA03AAE(object sender, EventArgs e)
	{
		if (!DC1E643B.Visible)
		{
			DC1E643B.Visible = true;
			DC8B8226.Visible = true;
			base.Height = 320;
		}
		else
		{
			DC1E643B.Visible = false;
			DC8B8226.Visible = false;
			base.Height = 275;
		}
	}

	private void fActive_Load(object sender, EventArgs e)
	{
		DC8B8226.SelectedValue = E638E032.CD1F073F();
	}

	private void EF883F0C(object sender, LinkLabelLinkClickedEventArgs e)
	{
		string text = "https://bit.ly/DieukhoanvaChinhsach";
		try
		{
			Process.Start("chrome.exe", text);
		}
		catch
		{
			Process.Start(text);
		}
	}

	private void picLanguage_Click(object sender, EventArgs e)
	{
		if (picLanguage.Image == C8250FB1)
		{
			picLanguage.Image = bitmap_0;
			E638E032.smethod_0();
			GClass24.A83252B5("Vui lòng mở lại phần mềm để cập nhật ngôn ngữ!");
		}
		else
		{
			picLanguage.Image = C8250FB1;
			E638E032.smethod_0("EN");
		}
		E638E032.A1B75A85();
		GClass18.smethod_3(this);
	}

	protected override void Dispose(bool FA0406A1)
	{
		if (FA0406A1 && C1A25C18 != null)
		{
			C1A25C18.Dispose();
		}
		base.Dispose(FA0406A1);
	}

	private void InitializeComponent()
	{
		C1A25C18 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fActive));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E0098E97 = new System.Windows.Forms.Panel();
		picLanguage = new System.Windows.Forms.PictureBox();
		EB87E501 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		txbUserName = new Bunifu.Framework.UI.BunifuMetroTextbox();
		bunifuCustomLabel2 = new Bunifu.Framework.UI.BunifuCustomLabel();
		D9017282 = new Bunifu.Framework.UI.BunifuCustomLabel();
		A3390F9D = new Bunifu.Framework.UI.BunifuMetroTextbox();
		btnLogin = new System.Windows.Forms.Button();
		D484E20F = new System.Windows.Forms.Label();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		EF031C27 = new System.Windows.Forms.Label();
		EC16783F = new Bunifu.Framework.UI.BunifuDragControl(C1A25C18);
		pictureBox2 = new System.Windows.Forms.PictureBox();
		bunifuCustomLabel8 = new Bunifu.Framework.UI.BunifuCustomLabel();
		BB3C5A1F = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuCustomLabel4 = new Bunifu.Framework.UI.BunifuCustomLabel();
		lblKey = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuCustomLabel7 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(C1A25C18);
		bunifuCustomLabel5 = new Bunifu.Framework.UI.BunifuCustomLabel();
		DC1E643B = new Bunifu.Framework.UI.BunifuCustomLabel();
		DC8B8226 = new System.Windows.Forms.ComboBox();
		C38E7D00 = new System.Windows.Forms.LinkLabel();
		FB8BD18C = new System.Windows.Forms.Label();
		bunifuCards1.SuspendLayout();
		E0098E97.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)picLanguage).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(E0098E97);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(395, 38);
		bunifuCards1.TabIndex = 11;
		E0098E97.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E0098E97.BackColor = System.Drawing.Color.White;
		E0098E97.Controls.Add(picLanguage);
		E0098E97.Controls.Add(EB87E501);
		E0098E97.Controls.Add(pictureBox1);
		E0098E97.Controls.Add(bunifuCustomLabel1);
		E0098E97.Cursor = System.Windows.Forms.Cursors.SizeAll;
		E0098E97.Location = new System.Drawing.Point(0, 5);
		E0098E97.Name = "pnlHeader";
		E0098E97.Size = new System.Drawing.Size(393, 32);
		E0098E97.TabIndex = 9;
		picLanguage.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		picLanguage.Cursor = System.Windows.Forms.Cursors.Hand;
		picLanguage.Image = B912121A.Bitmap_181;
		picLanguage.Location = new System.Drawing.Point(330, 3);
		picLanguage.Name = "picLanguage";
		picLanguage.Size = new System.Drawing.Size(25, 25);
		picLanguage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		picLanguage.TabIndex = 15;
		picLanguage.TabStop = false;
		picLanguage.Click += new System.EventHandler(picLanguage_Click);
		EB87E501.Cursor = System.Windows.Forms.Cursors.Hand;
		EB87E501.Dock = System.Windows.Forms.DockStyle.Right;
		EB87E501.FlatAppearance.BorderSize = 0;
		EB87E501.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EB87E501.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EB87E501.ForeColor = System.Drawing.Color.White;
		EB87E501.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		EB87E501.Location = new System.Drawing.Point(361, 0);
		EB87E501.Name = "btnMinimize";
		EB87E501.Size = new System.Drawing.Size(32, 32);
		EB87E501.TabIndex = 13;
		EB87E501.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		EB87E501.UseVisualStyleBackColor = true;
		EB87E501.Click += new System.EventHandler(EB87E501_Click);
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(6, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 12;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(BCA03AAE);
		bunifuCustomLabel1.AutoSize = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(42, 7);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(221, 16);
		bunifuCustomLabel1.TabIndex = 7;
		bunifuCustomLabel1.Text = "MAX CARE - Kích hoạt bản quyền";
		txbUserName.Anchor = System.Windows.Forms.AnchorStyles.Top;
		txbUserName.BorderColorFocused = System.Drawing.Color.FromArgb(192, 64, 0);
		txbUserName.BorderColorIdle = System.Drawing.Color.FromArgb(64, 64, 64);
		txbUserName.BorderColorMouseHover = System.Drawing.Color.FromArgb(192, 64, 0);
		txbUserName.BorderThickness = 3;
		txbUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
		txbUserName.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txbUserName.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
		txbUserName.isPassword = false;
		txbUserName.Location = new System.Drawing.Point(117, 46);
		txbUserName.Margin = new System.Windows.Forms.Padding(4);
		txbUserName.Name = "txbUserName";
		txbUserName.Size = new System.Drawing.Size(228, 29);
		txbUserName.TabIndex = 0;
		txbUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
		txbUserName.KeyDown += new System.Windows.Forms.KeyEventHandler(A3390F9D_KeyDown);
		bunifuCustomLabel2.Anchor = System.Windows.Forms.AnchorStyles.Top;
		bunifuCustomLabel2.AutoSize = true;
		bunifuCustomLabel2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel2.Location = new System.Drawing.Point(37, 52);
		bunifuCustomLabel2.Name = "bunifuCustomLabel2";
		bunifuCustomLabel2.Size = new System.Drawing.Size(44, 16);
		bunifuCustomLabel2.TabIndex = 13;
		bunifuCustomLabel2.Text = "Email:";
		D9017282.Anchor = System.Windows.Forms.AnchorStyles.Top;
		D9017282.AutoSize = true;
		D9017282.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D9017282.Location = new System.Drawing.Point(37, 88);
		D9017282.Name = "bunifuCustomLabel3";
		D9017282.Size = new System.Drawing.Size(72, 16);
		D9017282.TabIndex = 15;
		D9017282.Text = "Mật khẩu:";
		A3390F9D.Anchor = System.Windows.Forms.AnchorStyles.Top;
		A3390F9D.BorderColorFocused = System.Drawing.Color.FromArgb(192, 64, 0);
		A3390F9D.BorderColorIdle = System.Drawing.Color.FromArgb(64, 64, 64);
		A3390F9D.BorderColorMouseHover = System.Drawing.Color.FromArgb(192, 64, 0);
		A3390F9D.BorderThickness = 3;
		A3390F9D.Cursor = System.Windows.Forms.Cursors.IBeam;
		A3390F9D.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A3390F9D.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
		A3390F9D.isPassword = true;
		A3390F9D.Location = new System.Drawing.Point(117, 83);
		A3390F9D.Margin = new System.Windows.Forms.Padding(4);
		A3390F9D.Name = "txbPassword";
		A3390F9D.Size = new System.Drawing.Size(228, 29);
		A3390F9D.TabIndex = 1;
		A3390F9D.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
		A3390F9D.KeyDown += new System.Windows.Forms.KeyEventHandler(A3390F9D_KeyDown);
		btnLogin.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
		btnLogin.FlatAppearance.BorderSize = 0;
		btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnLogin.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnLogin.ForeColor = System.Drawing.Color.White;
		btnLogin.Location = new System.Drawing.Point(149, 178);
		btnLogin.Name = "btnLogin";
		btnLogin.Size = new System.Drawing.Size(115, 29);
		btnLogin.TabIndex = 2;
		btnLogin.Text = "Đăng nhập";
		btnLogin.UseVisualStyleBackColor = false;
		btnLogin.Click += new System.EventHandler(btnLogin_Click);
		D484E20F.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D484E20F.ForeColor = System.Drawing.Color.Red;
		D484E20F.Location = new System.Drawing.Point(10, 157);
		D484E20F.Name = "lblStatus";
		D484E20F.Size = new System.Drawing.Size(371, 18);
		D484E20F.TabIndex = 28;
		D484E20F.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		linkLabel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		linkLabel1.AutoSize = true;
		linkLabel1.Cursor = System.Windows.Forms.Cursors.Hand;
		linkLabel1.LinkColor = System.Drawing.Color.FromArgb(53, 120, 229);
		linkLabel1.Location = new System.Drawing.Point(285, 217);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(27, 16);
		linkLabel1.TabIndex = 3;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "đây";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(linkLabel1_LinkClicked);
		EF031C27.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EF031C27.AutoSize = true;
		EF031C27.Location = new System.Drawing.Point(100, 217);
		EF031C27.Name = "label1";
		EF031C27.Size = new System.Drawing.Size(187, 16);
		EF031C27.TabIndex = 30;
		EF031C27.Text = "Đăng ký tài khoản mới bấm vào";
		EF031C27.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		EC16783F.Fixed = true;
		EC16783F.Horizontal = true;
		EC16783F.TargetControl = E0098E97;
		EC16783F.Vertical = true;
		pictureBox2.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
		pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
		pictureBox2.Location = new System.Drawing.Point(357, 281);
		pictureBox2.Name = "pictureBox2";
		pictureBox2.Size = new System.Drawing.Size(20, 20);
		pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		pictureBox2.TabIndex = 42;
		pictureBox2.TabStop = false;
		pictureBox2.Click += new System.EventHandler(C63B5721);
		bunifuCustomLabel8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		bunifuCustomLabel8.AutoSize = true;
		bunifuCustomLabel8.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel8.ForeColor = System.Drawing.Color.Gray;
		bunifuCustomLabel8.Location = new System.Drawing.Point(94, 240);
		bunifuCustomLabel8.Name = "bunifuCustomLabel8";
		bunifuCustomLabel8.Size = new System.Drawing.Size(140, 13);
		bunifuCustomLabel8.TabIndex = 40;
		bunifuCustomLabel8.Text = "https://minsoftware.vn";
		BB3C5A1F.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		BB3C5A1F.AutoSize = true;
		BB3C5A1F.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BB3C5A1F.Location = new System.Drawing.Point(22, 240);
		BB3C5A1F.Name = "bunifuCustomLabel6";
		BB3C5A1F.Size = new System.Drawing.Size(56, 13);
		BB3C5A1F.TabIndex = 38;
		BB3C5A1F.Text = "Website:";
		bunifuCustomLabel4.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		bunifuCustomLabel4.AutoSize = true;
		bunifuCustomLabel4.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel4.Location = new System.Drawing.Point(22, 262);
		bunifuCustomLabel4.Name = "bunifuCustomLabel4";
		bunifuCustomLabel4.Size = new System.Drawing.Size(53, 13);
		bunifuCustomLabel4.TabIndex = 39;
		bunifuCustomLabel4.Text = "Hotline: ";
		lblKey.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		lblKey.AutoSize = true;
		lblKey.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblKey.ForeColor = System.Drawing.Color.Gray;
		lblKey.Location = new System.Drawing.Point(94, 284);
		lblKey.Name = "lblKey";
		lblKey.Size = new System.Drawing.Size(231, 13);
		lblKey.TabIndex = 37;
		lblKey.Text = "********************************";
		bunifuCustomLabel7.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		bunifuCustomLabel7.AutoSize = true;
		bunifuCustomLabel7.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel7.Location = new System.Drawing.Point(22, 284);
		bunifuCustomLabel7.Name = "bunifuCustomLabel7";
		bunifuCustomLabel7.Size = new System.Drawing.Size(70, 13);
		bunifuCustomLabel7.TabIndex = 36;
		bunifuCustomLabel7.Text = "Mã thiết bị:";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		bunifuCustomLabel5.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		bunifuCustomLabel5.AutoSize = true;
		bunifuCustomLabel5.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel5.ForeColor = System.Drawing.Color.Gray;
		bunifuCustomLabel5.Location = new System.Drawing.Point(94, 262);
		bunifuCustomLabel5.Name = "bunifuCustomLabel5";
		bunifuCustomLabel5.Size = new System.Drawing.Size(257, 13);
		bunifuCustomLabel5.TabIndex = 41;
		bunifuCustomLabel5.Text = "0969.078.803 - 0966.260.829 - 0973.363.129";
		DC1E643B.Anchor = System.Windows.Forms.AnchorStyles.Top;
		DC1E643B.AutoSize = true;
		DC1E643B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DC1E643B.Location = new System.Drawing.Point(37, 127);
		DC1E643B.Name = "lblServer";
		DC1E643B.Size = new System.Drawing.Size(56, 16);
		DC1E643B.TabIndex = 43;
		DC1E643B.Text = "Server:";
		DC8B8226.Cursor = System.Windows.Forms.Cursors.Hand;
		DC8B8226.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DC8B8226.FormattingEnabled = true;
		DC8B8226.ItemHeight = 16;
		DC8B8226.Location = new System.Drawing.Point(119, 122);
		DC8B8226.Name = "cbbServer";
		DC8B8226.Size = new System.Drawing.Size(226, 24);
		DC8B8226.TabIndex = 46;
		C38E7D00.Cursor = System.Windows.Forms.Cursors.Hand;
		C38E7D00.Location = new System.Drawing.Point(153, 419);
		C38E7D00.Name = "linkLabel2";
		C38E7D00.Size = new System.Drawing.Size(109, 16);
		C38E7D00.TabIndex = 50;
		C38E7D00.TabStop = true;
		C38E7D00.Text = "(Xem điều khoản)";
		C38E7D00.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		C38E7D00.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(EF883F0C);
		FB8BD18C.ForeColor = System.Drawing.Color.Red;
		FB8BD18C.Location = new System.Drawing.Point(0, 400);
		FB8BD18C.Name = "label2";
		FB8BD18C.Size = new System.Drawing.Size(393, 16);
		FB8BD18C.TabIndex = 49;
		FB8BD18C.Text = "Khi đăng nhập, bạn đã đồng ý với điều khoản của chúng tôi!";
		FB8BD18C.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(393, 311);
		base.Controls.Add(C38E7D00);
		base.Controls.Add(FB8BD18C);
		base.Controls.Add(DC1E643B);
		base.Controls.Add(pictureBox2);
		base.Controls.Add(bunifuCustomLabel8);
		base.Controls.Add(bunifuCustomLabel5);
		base.Controls.Add(BB3C5A1F);
		base.Controls.Add(bunifuCustomLabel4);
		base.Controls.Add(lblKey);
		base.Controls.Add(bunifuCustomLabel7);
		base.Controls.Add(linkLabel1);
		base.Controls.Add(EF031C27);
		base.Controls.Add(D484E20F);
		base.Controls.Add(btnLogin);
		base.Controls.Add(D9017282);
		base.Controls.Add(A3390F9D);
		base.Controls.Add(bunifuCustomLabel2);
		base.Controls.Add(txbUserName);
		base.Controls.Add(bunifuCards1);
		base.Controls.Add(DC8B8226);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "fActive";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "MAX CARE";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(C88673A9);
		base.Load += new System.EventHandler(fActive_Load);
		bunifuCards1.ResumeLayout(false);
		E0098E97.ResumeLayout(false);
		E0098E97.PerformLayout();
		((System.ComponentModel.ISupportInitialize)picLanguage).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
