using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCopy : Form
{
	internal List<ComboBox> F19E8EAC;

	internal List<string> AD3B7185 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel EF221096;

	internal BunifuCustomLabel A6352BB1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal Label label1;

	internal BunifuDragControl B7A7C812;

	internal ComboBox cbbDinhDang1;

	internal ComboBox cbbDinhDang2;

	internal ComboBox D7173228;

	internal ComboBox cbbDinhDang4;

	internal Label A5A68524;

	internal ComboBox cbbDinhDang5;

	internal Label label13;

	internal ComboBox cbbDinhDang6;

	internal Label label12;

	internal ComboBox cbbDinhDang7;

	internal Label AAA5C4BE;

	internal Label label9;

	internal Label label10;

	internal ComboBox E3147B16;

	internal ComboBox cbbDinhDang8;

	internal Label label2;

	internal Label label3;

	internal Button E50F400E;

	internal ComboBox cbbDinhDang10;

	internal Label label4;

	public fCopy(List<string> list_0)
	{
		InitializeComponent();
		AD3B7185 = list_0;
		GClass18.smethod_3(this);
		F19E8EAC = new List<ComboBox> { cbbDinhDang1, cbbDinhDang2, D7173228, cbbDinhDang4, cbbDinhDang5, cbbDinhDang6, cbbDinhDang7, cbbDinhDang8, E3147B16, cbbDinhDang10 };
	}

	private void DC1AFE06(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0()
	{
		try
		{
			string text = "";
			for (int i = 0; i < F19E8EAC.Count; i++)
			{
				text = text + F19E8EAC[i].SelectedIndex + "|";
			}
			text = text.TrimEnd('|');
			GClass21.smethod_0("configFormat").method_6("copyFormat", text);
			GClass21.smethod_0("configFormat").method_9();
		}
		catch
		{
		}
	}

	private void method_1()
	{
		try
		{
			string text = GClass21.smethod_0("configFormat").method_1("copyFormat");
			if (text != "")
			{
				for (int i = 0; i < F19E8EAC.Count; i++)
				{
					F19E8EAC[i].SelectedIndex = Convert.ToInt32(text.Split('|')[i]);
				}
			}
		}
		catch
		{
		}
	}

	private void method_2()
	{
		try
		{
			for (int i = 0; i < F19E8EAC.Count; i++)
			{
				F19E8EAC[i].SelectedIndex = -1;
			}
		}
		catch
		{
		}
	}

	private void DC01943B(object sender, EventArgs e)
	{
		try
		{
			if (!E638E032.smethod_1())
			{
				return;
			}
			List<string> list = new List<string>();
			string text = "";
			int num = 0;
			int num2 = F19E8EAC.Count - 1;
			while (num2 >= 0)
			{
				if (F19E8EAC[num2].SelectedIndex == -1)
				{
					num2--;
					continue;
				}
				num = num2 + 1;
				break;
			}
			if (num == 0)
			{
				GClass24.A83252B5("vui lo\u0300ng cho\u0323n đi\u0323nh da\u0323ng câ\u0300n copy!", 3);
				return;
			}
			method_0();
			int num3 = 0;
			for (int i = 0; i < AD3B7185.Count; i++)
			{
				text = "";
				string[] array = AD3B7185[i].Split('|');
				for (int j = 0; j < F19E8EAC.Count; j++)
				{
					int selectedIndex = F19E8EAC[j].SelectedIndex;
					if (selectedIndex > 0 && array.Length >= selectedIndex)
					{
						text += array[selectedIndex - 1];
					}
					text += "|";
				}
				text = text.TrimEnd('|');
				for (num3 = text.Split('|').Count(); num3 < num; num3++)
				{
					text += "|";
				}
				list.Add(text);
			}
			string string_ = string.Join("\r\n", list);
			GClass6.SetTextToClipboard(string_);
			GClass24.A83252B5("Copy tha\u0300nh công!");
			Close();
		}
		catch (Exception ex)
		{
			GClass6.smethod_57(null, ex.ToString());
			GClass24.A83252B5("Có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void A496BE0B(object sender, EventArgs e)
	{
		Close();
	}

	private void E50F400E_Click(object sender, EventArgs e)
	{
		method_2();
	}

	private void DC2F6D0B(object sender, EventArgs e)
	{
		foreach (ComboBox item in F19E8EAC)
		{
			GClass6.D1088987(item, new List<string>
			{
				"", "Uid", "Pass", "Token", "Cookie", "Email", "Email full", "Pass Email", "2FA", "Useragent",
				"Proxy", "Tên", "Giới tính", "Theo dõi", "Bạn bè", "Nhóm", "Ngày sinh", "Ngày tạo", "Ghi chú", "Location",
				"Mail khôi phục", "Pass mail khôi phục", "Tương tác cuối", "Dating", "Ads", "BM", "Hometown", "Current City", "Tra\u0323ng tha\u0301i", "Refresh_token",
				"Client_id"
			});
			item.SelectedIndex = -1;
			item.DropDownWidth = 120;
		}
		method_1();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCopy));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		EF221096 = new System.Windows.Forms.Panel();
		btnMinimize = new System.Windows.Forms.Button();
		A6352BB1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		label1 = new System.Windows.Forms.Label();
		B7A7C812 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		cbbDinhDang1 = new System.Windows.Forms.ComboBox();
		cbbDinhDang2 = new System.Windows.Forms.ComboBox();
		D7173228 = new System.Windows.Forms.ComboBox();
		cbbDinhDang4 = new System.Windows.Forms.ComboBox();
		A5A68524 = new System.Windows.Forms.Label();
		cbbDinhDang5 = new System.Windows.Forms.ComboBox();
		label13 = new System.Windows.Forms.Label();
		cbbDinhDang6 = new System.Windows.Forms.ComboBox();
		label12 = new System.Windows.Forms.Label();
		cbbDinhDang7 = new System.Windows.Forms.ComboBox();
		AAA5C4BE = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		E3147B16 = new System.Windows.Forms.ComboBox();
		cbbDinhDang8 = new System.Windows.Forms.ComboBox();
		label2 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		E50F400E = new System.Windows.Forms.Button();
		cbbDinhDang10 = new System.Windows.Forms.ComboBox();
		label4 = new System.Windows.Forms.Label();
		bunifuCards1.SuspendLayout();
		EF221096.SuspendLayout();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(EF221096);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(1122, 38);
		bunifuCards1.TabIndex = 0;
		EF221096.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		EF221096.BackColor = System.Drawing.Color.White;
		EF221096.Controls.Add(btnMinimize);
		EF221096.Controls.Add(A6352BB1);
		EF221096.Location = new System.Drawing.Point(0, 5);
		EF221096.Name = "pnlHeader";
		EF221096.Size = new System.Drawing.Size(1122, 32);
		EF221096.TabIndex = 9;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(1090, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(DC1AFE06);
		A6352BB1.BackColor = System.Drawing.Color.Transparent;
		A6352BB1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		A6352BB1.Dock = System.Windows.Forms.DockStyle.Fill;
		A6352BB1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A6352BB1.ForeColor = System.Drawing.Color.Black;
		A6352BB1.Location = new System.Drawing.Point(0, 0);
		A6352BB1.Name = "bunifuCustomLabel1";
		A6352BB1.Size = new System.Drawing.Size(1122, 32);
		A6352BB1.TabIndex = 1;
		A6352BB1.Text = "Tu\u0300y cho\u0323n đi\u0323nh da\u0323ng sao che\u0301p";
		A6352BB1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(622, 124);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(A496BE0B);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(514, 124);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Xa\u0301c nhâ\u0323n";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(DC01943B);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label1.Location = new System.Drawing.Point(20, 66);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(131, 16);
		label1.TabIndex = 20;
		label1.Text = "Cho\u0323n đi\u0323nh da\u0323ng copy:";
		B7A7C812.Fixed = true;
		B7A7C812.Horizontal = true;
		B7A7C812.TargetControl = A6352BB1;
		B7A7C812.Vertical = true;
		cbbDinhDang1.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang1.FormattingEnabled = true;
		cbbDinhDang1.Location = new System.Drawing.Point(158, 65);
		cbbDinhDang1.Name = "cbbDinhDang1";
		cbbDinhDang1.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang1.TabIndex = 42;
		cbbDinhDang2.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang2.FormattingEnabled = true;
		cbbDinhDang2.Location = new System.Drawing.Point(255, 65);
		cbbDinhDang2.Name = "cbbDinhDang2";
		cbbDinhDang2.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang2.TabIndex = 43;
		D7173228.Cursor = System.Windows.Forms.Cursors.Hand;
		D7173228.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D7173228.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D7173228.FormattingEnabled = true;
		D7173228.Location = new System.Drawing.Point(352, 65);
		D7173228.Name = "cbbDinhDang3";
		D7173228.Size = new System.Drawing.Size(78, 24);
		D7173228.TabIndex = 44;
		cbbDinhDang4.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang4.FormattingEnabled = true;
		cbbDinhDang4.Location = new System.Drawing.Point(449, 65);
		cbbDinhDang4.Name = "cbbDinhDang4";
		cbbDinhDang4.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang4.TabIndex = 45;
		A5A68524.AutoSize = true;
		A5A68524.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		A5A68524.Location = new System.Drawing.Point(721, 67);
		A5A68524.Name = "label14";
		A5A68524.Size = new System.Drawing.Size(19, 19);
		A5A68524.TabIndex = 49;
		A5A68524.Text = "|";
		cbbDinhDang5.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang5.FormattingEnabled = true;
		cbbDinhDang5.Location = new System.Drawing.Point(546, 65);
		cbbDinhDang5.Name = "cbbDinhDang5";
		cbbDinhDang5.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang5.TabIndex = 46;
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label13.Location = new System.Drawing.Point(624, 67);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(19, 19);
		label13.TabIndex = 50;
		label13.Text = "|";
		cbbDinhDang6.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang6.FormattingEnabled = true;
		cbbDinhDang6.Location = new System.Drawing.Point(643, 65);
		cbbDinhDang6.Name = "cbbDinhDang6";
		cbbDinhDang6.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang6.TabIndex = 47;
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label12.Location = new System.Drawing.Point(527, 67);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(19, 19);
		label12.TabIndex = 51;
		label12.Text = "|";
		cbbDinhDang7.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang7.FormattingEnabled = true;
		cbbDinhDang7.Location = new System.Drawing.Point(740, 65);
		cbbDinhDang7.Name = "cbbDinhDang7";
		cbbDinhDang7.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang7.TabIndex = 48;
		AAA5C4BE.AutoSize = true;
		AAA5C4BE.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AAA5C4BE.Location = new System.Drawing.Point(430, 67);
		AAA5C4BE.Name = "label11";
		AAA5C4BE.Size = new System.Drawing.Size(19, 19);
		AAA5C4BE.TabIndex = 52;
		AAA5C4BE.Text = "|";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label9.Location = new System.Drawing.Point(236, 67);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(19, 19);
		label9.TabIndex = 53;
		label9.Text = "|";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label10.Location = new System.Drawing.Point(333, 67);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(19, 19);
		label10.TabIndex = 54;
		label10.Text = "|";
		E3147B16.Cursor = System.Windows.Forms.Cursors.Hand;
		E3147B16.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E3147B16.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E3147B16.FormattingEnabled = true;
		E3147B16.Location = new System.Drawing.Point(934, 65);
		E3147B16.Name = "cbbDinhDang9";
		E3147B16.Size = new System.Drawing.Size(78, 24);
		E3147B16.TabIndex = 48;
		cbbDinhDang8.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang8.FormattingEnabled = true;
		cbbDinhDang8.Location = new System.Drawing.Point(837, 65);
		cbbDinhDang8.Name = "cbbDinhDang8";
		cbbDinhDang8.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang8.TabIndex = 47;
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(818, 67);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(19, 19);
		label2.TabIndex = 50;
		label2.Text = "|";
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label3.Location = new System.Drawing.Point(915, 67);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(19, 19);
		label3.TabIndex = 49;
		label3.Text = "|";
		E50F400E.BackColor = System.Drawing.Color.DarkOrange;
		E50F400E.Cursor = System.Windows.Forms.Cursors.Hand;
		E50F400E.FlatAppearance.BorderSize = 0;
		E50F400E.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E50F400E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E50F400E.ForeColor = System.Drawing.Color.White;
		E50F400E.Location = new System.Drawing.Point(377, 124);
		E50F400E.Name = "button1";
		E50F400E.Size = new System.Drawing.Size(121, 29);
		E50F400E.TabIndex = 4;
		E50F400E.Text = "Reset định dạng";
		E50F400E.UseVisualStyleBackColor = false;
		E50F400E.Click += new System.EventHandler(E50F400E_Click);
		cbbDinhDang10.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang10.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		cbbDinhDang10.FormattingEnabled = true;
		cbbDinhDang10.Location = new System.Drawing.Point(1033, 65);
		cbbDinhDang10.Name = "cbbDinhDang10";
		cbbDinhDang10.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang10.TabIndex = 48;
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label4.Location = new System.Drawing.Point(1014, 67);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(19, 19);
		label4.TabIndex = 49;
		label4.Text = "|";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1122, 165);
		base.Controls.Add(cbbDinhDang1);
		base.Controls.Add(cbbDinhDang2);
		base.Controls.Add(D7173228);
		base.Controls.Add(cbbDinhDang4);
		base.Controls.Add(label4);
		base.Controls.Add(label3);
		base.Controls.Add(A5A68524);
		base.Controls.Add(cbbDinhDang5);
		base.Controls.Add(label2);
		base.Controls.Add(cbbDinhDang8);
		base.Controls.Add(label13);
		base.Controls.Add(cbbDinhDang6);
		base.Controls.Add(cbbDinhDang10);
		base.Controls.Add(E3147B16);
		base.Controls.Add(label12);
		base.Controls.Add(cbbDinhDang7);
		base.Controls.Add(AAA5C4BE);
		base.Controls.Add(label9);
		base.Controls.Add(label10);
		base.Controls.Add(label1);
		base.Controls.Add(E50F400E);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCopy";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(DC2F6D0B);
		bunifuCards1.ResumeLayout(false);
		EF221096.ResumeLayout(false);
		ResumeLayout(false);
		PerformLayout();
	}
}
