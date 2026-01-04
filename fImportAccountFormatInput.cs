using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fImportAccountFormatInput : Form
{
	internal List<ComboBox> A4297D13;

	internal string string_0 = "";

	internal IContainer C9946B0F = null;

	internal BunifuCards B2BEFC8A;

	internal Panel CD83FD29;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button F79EA804;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl C92ED0BF;

	internal PictureBox pictureBox1;

	internal Panel B7139FBD;

	internal Panel plDinhDangNhap;

	internal ComboBox cbbDinhDang1;

	internal ComboBox A71B51AE;

	internal ComboBox D8137516;

	internal ComboBox cbbDinhDang4;

	internal Label label19;

	internal Label label18;

	internal Label label14;

	internal ComboBox cbbDinhDang5;

	internal Label D2A56B05;

	internal ComboBox E528F912;

	internal Label label17;

	internal ComboBox B0836C86;

	internal Label label13;

	internal ComboBox cbbDinhDang11;

	internal ComboBox BD0F0415;

	internal ComboBox F90CFC3D;

	internal Label label12;

	internal ComboBox cbbDinhDang7;

	internal Label B8AA5305;

	internal Label label9;

	internal Label label10;

	public fImportAccountFormatInput()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_0();
	}

	private void method_0()
	{
		A4297D13 = new List<ComboBox>
		{
			cbbDinhDang1, A71B51AE, D8137516, cbbDinhDang4, cbbDinhDang5, BD0F0415, cbbDinhDang7, B0836C86, F90CFC3D, E528F912,
			cbbDinhDang11
		};
		foreach (ComboBox item in A4297D13)
		{
			GClass6.D1088987(item, new List<string>
			{
				"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
				"Bạn bè", "Ngày tạo", "Mail khôi phục"
			});
			item.SelectedIndex = -1;
			item.DropDownWidth = 100;
		}
	}

	private void E102929E(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < A4297D13.Count; i++)
		{
			string_0 = string_0 + A4297D13[i].Text + "|";
		}
		string_0 = string_0.TrimEnd('|');
		if (string_0 == "")
		{
			GClass24.A83252B5("Vui lòng chọn định dạng tài khoản!", 3);
		}
		else
		{
			Close();
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && C9946B0F != null)
		{
			C9946B0F.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		C9946B0F = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fImportAccountFormatInput));
		B2BEFC8A = new Bunifu.Framework.UI.BunifuCards();
		CD83FD29 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		F79EA804 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		C92ED0BF = new Bunifu.Framework.UI.BunifuDragControl(C9946B0F);
		B7139FBD = new System.Windows.Forms.Panel();
		plDinhDangNhap = new System.Windows.Forms.Panel();
		cbbDinhDang1 = new System.Windows.Forms.ComboBox();
		A71B51AE = new System.Windows.Forms.ComboBox();
		D8137516 = new System.Windows.Forms.ComboBox();
		cbbDinhDang4 = new System.Windows.Forms.ComboBox();
		label19 = new System.Windows.Forms.Label();
		label18 = new System.Windows.Forms.Label();
		label14 = new System.Windows.Forms.Label();
		cbbDinhDang5 = new System.Windows.Forms.ComboBox();
		D2A56B05 = new System.Windows.Forms.Label();
		E528F912 = new System.Windows.Forms.ComboBox();
		label17 = new System.Windows.Forms.Label();
		B0836C86 = new System.Windows.Forms.ComboBox();
		label13 = new System.Windows.Forms.Label();
		cbbDinhDang11 = new System.Windows.Forms.ComboBox();
		BD0F0415 = new System.Windows.Forms.ComboBox();
		F90CFC3D = new System.Windows.Forms.ComboBox();
		label12 = new System.Windows.Forms.Label();
		cbbDinhDang7 = new System.Windows.Forms.ComboBox();
		B8AA5305 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		B2BEFC8A.SuspendLayout();
		CD83FD29.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		B7139FBD.SuspendLayout();
		plDinhDangNhap.SuspendLayout();
		SuspendLayout();
		B2BEFC8A.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B2BEFC8A.BackColor = System.Drawing.Color.White;
		B2BEFC8A.BorderRadius = 0;
		B2BEFC8A.BottomSahddow = true;
		B2BEFC8A.color = System.Drawing.Color.SaddleBrown;
		B2BEFC8A.Controls.Add(CD83FD29);
		B2BEFC8A.LeftSahddow = false;
		B2BEFC8A.Location = new System.Drawing.Point(1, 0);
		B2BEFC8A.Name = "bunifuCards1";
		B2BEFC8A.RightSahddow = true;
		B2BEFC8A.ShadowDepth = 20;
		B2BEFC8A.Size = new System.Drawing.Size(1044, 38);
		B2BEFC8A.TabIndex = 0;
		CD83FD29.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CD83FD29.BackColor = System.Drawing.Color.White;
		CD83FD29.Controls.Add(pictureBox1);
		CD83FD29.Controls.Add(F79EA804);
		CD83FD29.Controls.Add(bunifuCustomLabel1);
		CD83FD29.Location = new System.Drawing.Point(0, 5);
		CD83FD29.Name = "pnlHeader";
		CD83FD29.Size = new System.Drawing.Size(1043, 32);
		CD83FD29.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 77;
		pictureBox1.TabStop = false;
		F79EA804.Cursor = System.Windows.Forms.Cursors.Hand;
		F79EA804.Dock = System.Windows.Forms.DockStyle.Right;
		F79EA804.FlatAppearance.BorderSize = 0;
		F79EA804.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F79EA804.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F79EA804.ForeColor = System.Drawing.Color.White;
		F79EA804.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		F79EA804.Location = new System.Drawing.Point(1011, 0);
		F79EA804.Name = "btnMinimize";
		F79EA804.Size = new System.Drawing.Size(32, 32);
		F79EA804.TabIndex = 9;
		F79EA804.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		F79EA804.UseVisualStyleBackColor = true;
		F79EA804.Click += new System.EventHandler(E102929E);
		bunifuCustomLabel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(1043, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Thêm Định dạng nhập tài khoản";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(528, 106);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Hủy";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(424, 106);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		C92ED0BF.Fixed = true;
		C92ED0BF.Horizontal = true;
		C92ED0BF.TargetControl = bunifuCustomLabel1;
		C92ED0BF.Vertical = true;
		B7139FBD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		B7139FBD.Controls.Add(plDinhDangNhap);
		B7139FBD.Dock = System.Windows.Forms.DockStyle.Fill;
		B7139FBD.Location = new System.Drawing.Point(0, 0);
		B7139FBD.Name = "panel1";
		B7139FBD.Size = new System.Drawing.Size(1045, 146);
		B7139FBD.TabIndex = 48;
		plDinhDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plDinhDangNhap.Controls.Add(cbbDinhDang1);
		plDinhDangNhap.Controls.Add(A71B51AE);
		plDinhDangNhap.Controls.Add(D8137516);
		plDinhDangNhap.Controls.Add(cbbDinhDang4);
		plDinhDangNhap.Controls.Add(label19);
		plDinhDangNhap.Controls.Add(label18);
		plDinhDangNhap.Controls.Add(label14);
		plDinhDangNhap.Controls.Add(cbbDinhDang5);
		plDinhDangNhap.Controls.Add(D2A56B05);
		plDinhDangNhap.Controls.Add(E528F912);
		plDinhDangNhap.Controls.Add(label17);
		plDinhDangNhap.Controls.Add(B0836C86);
		plDinhDangNhap.Controls.Add(label13);
		plDinhDangNhap.Controls.Add(cbbDinhDang11);
		plDinhDangNhap.Controls.Add(BD0F0415);
		plDinhDangNhap.Controls.Add(F90CFC3D);
		plDinhDangNhap.Controls.Add(label12);
		plDinhDangNhap.Controls.Add(cbbDinhDang7);
		plDinhDangNhap.Controls.Add(B8AA5305);
		plDinhDangNhap.Controls.Add(label9);
		plDinhDangNhap.Controls.Add(label10);
		plDinhDangNhap.Location = new System.Drawing.Point(11, 52);
		plDinhDangNhap.Name = "plDinhDangNhap";
		plDinhDangNhap.Size = new System.Drawing.Size(1019, 36);
		plDinhDangNhap.TabIndex = 47;
		cbbDinhDang1.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang1.DropDownWidth = 100;
		cbbDinhDang1.FormattingEnabled = true;
		cbbDinhDang1.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang1.Location = new System.Drawing.Point(4, 5);
		cbbDinhDang1.Name = "cbbDinhDang1";
		cbbDinhDang1.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang1.TabIndex = 40;
		A71B51AE.Cursor = System.Windows.Forms.Cursors.Hand;
		A71B51AE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A71B51AE.DropDownWidth = 100;
		A71B51AE.FormattingEnabled = true;
		A71B51AE.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		A71B51AE.Location = new System.Drawing.Point(97, 5);
		A71B51AE.Name = "cbbDinhDang2";
		A71B51AE.Size = new System.Drawing.Size(78, 24);
		A71B51AE.TabIndex = 40;
		D8137516.Cursor = System.Windows.Forms.Cursors.Hand;
		D8137516.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D8137516.DropDownWidth = 100;
		D8137516.FormattingEnabled = true;
		D8137516.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		D8137516.Location = new System.Drawing.Point(190, 5);
		D8137516.Name = "cbbDinhDang3";
		D8137516.Size = new System.Drawing.Size(78, 24);
		D8137516.TabIndex = 40;
		cbbDinhDang4.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang4.DropDownWidth = 100;
		cbbDinhDang4.FormattingEnabled = true;
		cbbDinhDang4.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang4.Location = new System.Drawing.Point(283, 5);
		cbbDinhDang4.Name = "cbbDinhDang4";
		cbbDinhDang4.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang4.TabIndex = 40;
		label19.AutoSize = true;
		label19.Font = new System.Drawing.Font("Tahoma", 12f);
		label19.Location = new System.Drawing.Point(920, 5);
		label19.Name = "label19";
		label19.Size = new System.Drawing.Size(15, 19);
		label19.TabIndex = 41;
		label19.Text = "|";
		label18.AutoSize = true;
		label18.Font = new System.Drawing.Font("Tahoma", 12f);
		label18.Location = new System.Drawing.Point(733, 5);
		label18.Name = "label18";
		label18.Size = new System.Drawing.Size(15, 19);
		label18.TabIndex = 41;
		label18.Text = "|";
		label14.AutoSize = true;
		label14.Font = new System.Drawing.Font("Tahoma", 12f);
		label14.Location = new System.Drawing.Point(547, 5);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(15, 19);
		label14.TabIndex = 41;
		label14.Text = "|";
		cbbDinhDang5.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang5.DropDownWidth = 100;
		cbbDinhDang5.FormattingEnabled = true;
		cbbDinhDang5.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang5.Location = new System.Drawing.Point(376, 5);
		cbbDinhDang5.Name = "cbbDinhDang5";
		cbbDinhDang5.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang5.TabIndex = 40;
		D2A56B05.AutoSize = true;
		D2A56B05.Font = new System.Drawing.Font("Tahoma", 12f);
		D2A56B05.Location = new System.Drawing.Point(827, 7);
		D2A56B05.Name = "label1";
		D2A56B05.Size = new System.Drawing.Size(15, 19);
		D2A56B05.TabIndex = 41;
		D2A56B05.Text = "|";
		E528F912.Cursor = System.Windows.Forms.Cursors.Hand;
		E528F912.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E528F912.DropDownWidth = 100;
		E528F912.FormattingEnabled = true;
		E528F912.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		E528F912.Location = new System.Drawing.Point(842, 5);
		E528F912.Name = "cbbDinhDang10";
		E528F912.Size = new System.Drawing.Size(78, 24);
		E528F912.TabIndex = 40;
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 12f);
		label17.Location = new System.Drawing.Point(640, 5);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(15, 19);
		label17.TabIndex = 41;
		label17.Text = "|";
		B0836C86.Cursor = System.Windows.Forms.Cursors.Hand;
		B0836C86.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		B0836C86.DropDownWidth = 100;
		B0836C86.FormattingEnabled = true;
		B0836C86.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		B0836C86.Location = new System.Drawing.Point(655, 5);
		B0836C86.Name = "cbbDinhDang8";
		B0836C86.Size = new System.Drawing.Size(78, 24);
		B0836C86.TabIndex = 40;
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Tahoma", 12f);
		label13.Location = new System.Drawing.Point(454, 5);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(15, 19);
		label13.TabIndex = 41;
		label13.Text = "|";
		cbbDinhDang11.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang11.DropDownWidth = 100;
		cbbDinhDang11.FormattingEnabled = true;
		cbbDinhDang11.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang11.Location = new System.Drawing.Point(935, 5);
		cbbDinhDang11.Name = "cbbDinhDang11";
		cbbDinhDang11.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang11.TabIndex = 40;
		BD0F0415.Cursor = System.Windows.Forms.Cursors.Hand;
		BD0F0415.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		BD0F0415.DropDownWidth = 100;
		BD0F0415.FormattingEnabled = true;
		BD0F0415.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		BD0F0415.Location = new System.Drawing.Point(469, 5);
		BD0F0415.Name = "cbbDinhDang6";
		BD0F0415.Size = new System.Drawing.Size(78, 24);
		BD0F0415.TabIndex = 40;
		F90CFC3D.Cursor = System.Windows.Forms.Cursors.Hand;
		F90CFC3D.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		F90CFC3D.DropDownWidth = 100;
		F90CFC3D.FormattingEnabled = true;
		F90CFC3D.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		F90CFC3D.Location = new System.Drawing.Point(748, 5);
		F90CFC3D.Name = "cbbDinhDang9";
		F90CFC3D.Size = new System.Drawing.Size(78, 24);
		F90CFC3D.TabIndex = 40;
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Tahoma", 12f);
		label12.Location = new System.Drawing.Point(361, 5);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(15, 19);
		label12.TabIndex = 41;
		label12.Text = "|";
		cbbDinhDang7.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang7.DropDownWidth = 100;
		cbbDinhDang7.FormattingEnabled = true;
		cbbDinhDang7.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang7.Location = new System.Drawing.Point(562, 5);
		cbbDinhDang7.Name = "cbbDinhDang7";
		cbbDinhDang7.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang7.TabIndex = 40;
		B8AA5305.AutoSize = true;
		B8AA5305.Font = new System.Drawing.Font("Tahoma", 12f);
		B8AA5305.Location = new System.Drawing.Point(268, 5);
		B8AA5305.Name = "label11";
		B8AA5305.Size = new System.Drawing.Size(15, 19);
		B8AA5305.TabIndex = 41;
		B8AA5305.Text = "|";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Tahoma", 12f);
		label9.Location = new System.Drawing.Point(82, 5);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(15, 19);
		label9.TabIndex = 41;
		label9.Text = "|";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Tahoma", 12f);
		label10.Location = new System.Drawing.Point(175, 5);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(15, 19);
		label10.TabIndex = 41;
		label10.Text = "|";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1045, 146);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(B2BEFC8A);
		base.Controls.Add(B7139FBD);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fImportAccountFormatInput";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		B2BEFC8A.ResumeLayout(false);
		CD83FD29.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		B7139FBD.ResumeLayout(false);
		plDinhDangNhap.ResumeLayout(false);
		plDinhDangNhap.PerformLayout();
		ResumeLayout(false);
	}
}
