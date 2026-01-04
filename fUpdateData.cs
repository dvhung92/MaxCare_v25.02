using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fUpdateData : Form
{
	internal fMain fMain_0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F113EB0E;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal ComboBox cbbTypeUpdate;

	internal Label label1;

	internal TextBox txbData;

	internal Label BDAD230D;

	internal Button C1ADBF01;

	internal Button btnAdd;

	internal PictureBox pictureBox1;

	internal Label label3;

	internal ComboBox C70C4429;

	internal ComboBox D32BB096;

	internal CheckBox ckbFbBlock;

	public fUpdateData(fMain fMain_1, string FAA7A6B6)
	{
		InitializeComponent();
		fMain_0 = fMain_1;
		cbbTypeUpdate.Text = FAA7A6B6;
		C70C4429.SelectedIndex = 0;
		GClass18.smethod_3(this);
	}

	private void A88F31B7(object sender, EventArgs e)
	{
		Close();
	}

	private void AC952A1B(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			bool flag = false;
			if (cbbTypeUpdate.Text != "Tình trạng" && cbbTypeUpdate.Text != "Fb Block" && (txbData.Text.Equals("") || txbData.Text.Equals(" |")))
			{
				if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Ba\u0323n co\u0301 chă\u0301c muô\u0301n xo\u0301a dư\u0303 liê\u0323u của {0} tài khoản?"), fMain_0.method_119())) == DialogResult.Yes)
				{
					flag = true;
				}
			}
			else if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Ba\u0323n co\u0301 chă\u0301c muô\u0301n câ\u0323p nhâ\u0323t dư\u0303 liê\u0323u của {0} tài khoản?"), fMain_0.method_119())) == DialogResult.Yes)
			{
				flag = true;
			}
			if (!flag)
			{
				return;
			}
			List<string> list = new List<string>();
			string text = txbData.Text;
			for (int i = 0; i < fMain_0.E2353C8F.Rows.Count; i++)
			{
				if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[i].Cells["cChose"].Value))
				{
					list.Add(fMain_0.method_132(i, "cId"));
				}
			}
			string text2 = cbbTypeUpdate.Text;
			string text3 = text2;
			switch (Class145.AE114F16(text3))
			{
			case 267393898u:
			{
				if (!(text3 == "Notes") || !C68154AC.smethod_10(list, "ghiChu", text))
				{
					break;
				}
				for (int l = 0; l < fMain_0.E2353C8F.Rows.Count; l++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[l].Cells["cChose"].Value))
					{
						fMain_0.method_127(l, "cGhiChu", text);
					}
				}
				break;
			}
			case 96026087u:
			{
				if (!(text3 == "Mail|pass"))
				{
					break;
				}
				if (text.Split('|').Length != 2)
				{
					GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p la\u0323i đi\u0323nh da\u0323ng Mail|Pass Mail!", 3);
					return;
				}
				if (!C68154AC.A5AFA0B7(list, "email|passmail", text))
				{
					break;
				}
				for (int num11 = 0; num11 < fMain_0.E2353C8F.Rows.Count; num11++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num11].Cells["cChose"].Value))
					{
						fMain_0.method_127(num11, "cEmail", text.Split('|')[0]);
						fMain_0.method_127(num11, "cPassMail", text.Split('|')[1]);
					}
				}
				break;
			}
			case 976575442u:
			{
				if (!(text3 == "Token") || !C68154AC.smethod_10(list, "token", text))
				{
					break;
				}
				for (int num10 = 0; num10 < fMain_0.E2353C8F.Rows.Count; num10++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num10].Cells["cChose"].Value))
					{
						fMain_0.method_127(num10, "cToken", text);
					}
				}
				break;
			}
			case 750979128u:
			{
				if (!(text3 == "Password") || !C68154AC.smethod_10(list, "pass", text))
				{
					break;
				}
				for (int num6 = 0; num6 < fMain_0.E2353C8F.Rows.Count; num6++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num6].Cells["cChose"].Value))
					{
						fMain_0.method_127(num6, "cPassword", text);
					}
				}
				break;
			}
			case 1335761915u:
			{
				if (!(text3 == "Proxy"))
				{
					break;
				}
				int selectedIndex = C70C4429.SelectedIndex;
				string text5 = ((text == "") ? "" : (text + "*" + selectedIndex));
				if (!C68154AC.smethod_10(list, "proxy", text5))
				{
					break;
				}
				for (int num13 = 0; num13 < fMain_0.E2353C8F.Rows.Count; num13++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num13].Cells["cChose"].Value))
					{
						fMain_0.method_127(num13, "cProxy", text5);
					}
				}
				break;
			}
			case 1227920463u:
			{
				if (!(text3 == "Phone") || !C68154AC.A5AFA0B7(list, "phone", text))
				{
					break;
				}
				for (int num2 = 0; num2 < fMain_0.E2353C8F.Rows.Count; num2++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num2].Cells["cChose"].Value))
					{
						fMain_0.method_127(num2, "cPhone", text.Split('|')[0]);
					}
				}
				break;
			}
			case 1802569846u:
			{
				if (!(text3 == "Mail khôi phục") || !C68154AC.A5AFA0B7(list, "mailrecovery", text))
				{
					break;
				}
				for (int num7 = 0; num7 < fMain_0.E2353C8F.Rows.Count; num7++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num7].Cells["cChose"].Value))
					{
						fMain_0.method_127(num7, "cMailRecovery", text.Split('|')[0]);
					}
				}
				break;
			}
			case 1687876407u:
			{
				if (!(text3 == "Status 282") || !C68154AC.A5AFA0B7(list, "status282", text))
				{
					break;
				}
				for (int num = 0; num < fMain_0.E2353C8F.Rows.Count; num++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num].Cells["cChose"].Value))
					{
						fMain_0.method_127(num, "cStatus282", text);
					}
				}
				break;
			}
			case 1669390511u:
			{
				if (!(text3 == "PassMail") || !C68154AC.A5AFA0B7(list, "PassMail", text))
				{
					break;
				}
				for (int num9 = 0; num9 < fMain_0.E2353C8F.Rows.Count; num9++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num9].Cells["cChose"].Value))
					{
						fMain_0.method_127(num9, "cPassMail", text);
					}
				}
				break;
			}
			case 2249983736u:
			{
				if (!(text3 == "2FA") || !C68154AC.smethod_10(list, "fa2", text))
				{
					break;
				}
				for (int num3 = 0; num3 < fMain_0.E2353C8F.Rows.Count; num3++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num3].Cells["cChose"].Value))
					{
						fMain_0.method_127(num3, "cFa2", text);
					}
				}
				break;
			}
			case 2152741479u:
			{
				if (!(text3 == "Pass mail khôi phục") || !C68154AC.A5AFA0B7(list, "passmailrecovery", text))
				{
					break;
				}
				for (int k = 0; k < fMain_0.E2353C8F.Rows.Count; k++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[k].Cells["cChose"].Value))
					{
						fMain_0.method_127(k, "cPassMailRecovery", text.Split('|')[0]);
					}
				}
				break;
			}
			case 2776932076u:
			{
				if (!(text3 == "Fb Block"))
				{
					break;
				}
				text = (ckbFbBlock.Checked ? "Yes" : "");
				if (!C68154AC.A5AFA0B7(list, "fbBlock", text))
				{
					break;
				}
				for (int num5 = 0; num5 < fMain_0.E2353C8F.Rows.Count; num5++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num5].Cells["cChose"].Value))
					{
						fMain_0.method_127(num5, "cFbBlock", text);
					}
				}
				break;
			}
			case 2422763473u:
			{
				if (!(text3 == "Tình trạng"))
				{
					break;
				}
				string text4 = D32BB096.Text;
				if (!C68154AC.smethod_10(list, "info", text4))
				{
					break;
				}
				for (int m = 0; m < fMain_0.E2353C8F.Rows.Count; m++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[m].Cells["cChose"].Value))
					{
						fMain_0.method_127(m, "cInfo", text4);
					}
				}
				break;
			}
			case 3183131359u:
			{
				if (!(text3 == "Cookie") || !C68154AC.smethod_10(list, "cookie1", text))
				{
					break;
				}
				for (int num12 = 0; num12 < fMain_0.E2353C8F.Rows.Count; num12++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num12].Cells["cChose"].Value))
					{
						fMain_0.method_127(num12, "cCookies", text);
					}
				}
				break;
			}
			case 3083160018u:
			{
				if (!(text3 == "OAuth2") || !C68154AC.A5AFA0B7(list, "backup", text))
				{
					break;
				}
				for (int num8 = 0; num8 < fMain_0.E2353C8F.Rows.Count; num8++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num8].Cells["cChose"].Value))
					{
						fMain_0.method_127(num8, "cOAuth2", text.Split('|')[0]);
					}
				}
				break;
			}
			case 4192210162u:
			{
				if (!(text3 == "Email|Mail khôi phục") || !C68154AC.A5AFA0B7(list, "email|mailrecovery", text))
				{
					break;
				}
				for (int num4 = 0; num4 < fMain_0.E2353C8F.Rows.Count; num4++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[num4].Cells["cChose"].Value))
					{
						fMain_0.method_127(num4, "cEmail", text.Split('|')[0]);
						fMain_0.method_127(num4, "cMailRecovery", text.Split('|')[1]);
					}
				}
				break;
			}
			case 3646757383u:
			{
				if (!(text3 == "Useragent") || !C68154AC.smethod_10(list, "useragent", text))
				{
					break;
				}
				for (int n = 0; n < fMain_0.E2353C8F.Rows.Count; n++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[n].Cells["cChose"].Value))
					{
						fMain_0.method_127(n, "cUseragent", text);
					}
				}
				break;
			}
			case 3243292492u:
			{
				if (!(text3 == "Birthday") || !C68154AC.smethod_10(list, "birthday", text))
				{
					break;
				}
				for (int j = 0; j < fMain_0.E2353C8F.Rows.Count; j++)
				{
					if (Convert.ToBoolean(fMain_0.E2353C8F.Rows[j].Cells["cChose"].Value))
					{
						fMain_0.method_127(j, "cBirthday", text);
					}
				}
				break;
			}
			}
			Close();
		}
		catch
		{
			GClass24.A83252B5("Vui lòng thử lại sau!", 2);
		}
	}

	private void BD31DC8A(object sender, EventArgs e)
	{
		label3.Visible = cbbTypeUpdate.Text == "Proxy";
		C70C4429.Visible = cbbTypeUpdate.Text == "Proxy";
		D32BB096.Visible = cbbTypeUpdate.Text == "Tình trạng";
		D32BB096.SelectedIndex = 0;
		ckbFbBlock.Visible = cbbTypeUpdate.Text == "Fb Block";
		txbData.Visible = cbbTypeUpdate.Text != "Tình trạng" && cbbTypeUpdate.Text != "Fb Block";
	}

	protected override void Dispose(bool EE1B1B89)
	{
		if (EE1B1B89 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(EE1B1B89);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fUpdateData));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F113EB0E = new System.Windows.Forms.Panel();
		btnMinimize = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		cbbTypeUpdate = new System.Windows.Forms.ComboBox();
		label1 = new System.Windows.Forms.Label();
		txbData = new System.Windows.Forms.TextBox();
		BDAD230D = new System.Windows.Forms.Label();
		C1ADBF01 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		label3 = new System.Windows.Forms.Label();
		C70C4429 = new System.Windows.Forms.ComboBox();
		D32BB096 = new System.Windows.Forms.ComboBox();
		ckbFbBlock = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		F113EB0E.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(F113EB0E);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(416, 38);
		bunifuCards1.TabIndex = 12;
		F113EB0E.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F113EB0E.BackColor = System.Drawing.Color.White;
		F113EB0E.Controls.Add(btnMinimize);
		F113EB0E.Controls.Add(pictureBox1);
		F113EB0E.Controls.Add(bunifuCustomLabel1);
		F113EB0E.Location = new System.Drawing.Point(0, 5);
		F113EB0E.Name = "pnlHeader";
		F113EB0E.Size = new System.Drawing.Size(416, 32);
		F113EB0E.TabIndex = 9;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(382, -1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(A88F31B7);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 79;
		pictureBox1.TabStop = false;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(416, 32);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cập nhật dữ liệu";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		cbbTypeUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTypeUpdate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTypeUpdate.FormattingEnabled = true;
		cbbTypeUpdate.ItemHeight = 16;
		cbbTypeUpdate.Items.AddRange(new object[18]
		{
			"Token", "Cookie", "Password", "Mail|pass", "PassMail", "2FA", "Birthday", "Useragent", "Proxy", "Notes",
			"Email|Mail khôi phục", "Pass mail khôi phục", "Mail khôi phục", "Phone", "Fb Block", "Tình trạng", "Status 282", "OAuth2"
		});
		cbbTypeUpdate.Location = new System.Drawing.Point(146, 45);
		cbbTypeUpdate.Name = "cbbTypeUpdate";
		cbbTypeUpdate.Size = new System.Drawing.Size(238, 24);
		cbbTypeUpdate.TabIndex = 13;
		cbbTypeUpdate.SelectedIndexChanged += new System.EventHandler(BD31DC8A);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(34, 48);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(105, 16);
		label1.TabIndex = 14;
		label1.Text = "Dữ liệu cập nhật:";
		txbData.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		txbData.Location = new System.Drawing.Point(146, 75);
		txbData.Name = "txbData";
		txbData.Size = new System.Drawing.Size(238, 23);
		txbData.TabIndex = 15;
		txbData.Visible = false;
		BDAD230D.AutoSize = true;
		BDAD230D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		BDAD230D.Location = new System.Drawing.Point(34, 78);
		BDAD230D.Name = "label2";
		BDAD230D.Size = new System.Drawing.Size(84, 16);
		BDAD230D.TabIndex = 16;
		BDAD230D.Text = "Nhập dữ liệu:";
		C1ADBF01.BackColor = System.Drawing.Color.Maroon;
		C1ADBF01.Cursor = System.Windows.Forms.Cursors.Hand;
		C1ADBF01.FlatAppearance.BorderSize = 0;
		C1ADBF01.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C1ADBF01.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C1ADBF01.ForeColor = System.Drawing.Color.White;
		C1ADBF01.Location = new System.Drawing.Point(209, 141);
		C1ADBF01.Name = "btnCancel";
		C1ADBF01.Size = new System.Drawing.Size(92, 29);
		C1ADBF01.TabIndex = 18;
		C1ADBF01.Text = "Đóng";
		C1ADBF01.UseVisualStyleBackColor = false;
		C1ADBF01.Click += new System.EventHandler(AC952A1B);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(111, 141);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 17;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(34, 107);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(70, 16);
		label3.TabIndex = 16;
		label3.Text = "Loại proxy:";
		C70C4429.Cursor = System.Windows.Forms.Cursors.Hand;
		C70C4429.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C70C4429.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C70C4429.FormattingEnabled = true;
		C70C4429.Items.AddRange(new object[2] { "HTTP", "Sock5" });
		C70C4429.Location = new System.Drawing.Point(146, 104);
		C70C4429.Name = "cbbTypeProxy";
		C70C4429.Size = new System.Drawing.Size(130, 24);
		C70C4429.TabIndex = 124;
		D32BB096.Cursor = System.Windows.Forms.Cursors.Hand;
		D32BB096.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D32BB096.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D32BB096.FormattingEnabled = true;
		D32BB096.Items.AddRange(new object[4] { "Live", "Die", "Checkpoint", "Changed pass" });
		D32BB096.Location = new System.Drawing.Point(146, 75);
		D32BB096.Name = "cbbTinhTrang";
		D32BB096.Size = new System.Drawing.Size(238, 24);
		D32BB096.TabIndex = 127;
		D32BB096.Visible = false;
		ckbFbBlock.AutoSize = true;
		ckbFbBlock.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbFbBlock.Location = new System.Drawing.Point(146, 78);
		ckbFbBlock.Name = "ckbFbBlock";
		ckbFbBlock.Size = new System.Drawing.Size(73, 20);
		ckbFbBlock.TabIndex = 128;
		ckbFbBlock.Text = "Fb Block";
		ckbFbBlock.UseVisualStyleBackColor = true;
		ckbFbBlock.Visible = false;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(416, 180);
		base.Controls.Add(ckbFbBlock);
		base.Controls.Add(D32BB096);
		base.Controls.Add(C70C4429);
		base.Controls.Add(C1ADBF01);
		base.Controls.Add(btnAdd);
		base.Controls.Add(label3);
		base.Controls.Add(BDAD230D);
		base.Controls.Add(txbData);
		base.Controls.Add(label1);
		base.Controls.Add(cbbTypeUpdate);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fUpdateData";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fUpdateData";
		bunifuCards1.ResumeLayout(false);
		F113EB0E.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
