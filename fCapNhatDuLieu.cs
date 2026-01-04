using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fCapNhatDuLieu : Form
{
	[CompilerGenerated]
	private sealed class Class59
	{
		internal Label CCA58526;

		internal void method_0()
		{
			int num = Convert.ToInt32(CCA58526.Text);
			CCA58526.Text = (num + 1).ToString();
		}
	}

	[CompilerGenerated]
	private sealed class Class60
	{
		internal fCapNhatDuLieu fCapNhatDuLieu_0;

		internal string string_0;

		internal void method_0()
		{
			fCapNhatDuLieu_0.lblStatus.Text = string_0;
		}
	}

	internal static bool bool_0;

	internal List<ComboBox> list_0;

	internal JArray jarray_0 = new JArray();

	internal List<string> list_1 = new List<string>();

	internal List<string> AA26D2B3 = new List<string>();

	internal List<string> C6B97882 = new List<string>();

	internal List<string> C5178624 = new List<string>();

	internal IContainer D4222803 = null;

	internal Button btnAdd;

	internal Button btnCancel;

	internal Label E4908A1D;

	internal ComboBox BB3B8815;

	internal BunifuDragControl E00122B6;

	internal BunifuDragControl E71BE22F;

	internal RichTextBox D88992BE;

	internal BunifuCustomLabel FCADC493;

	internal Panel pnlHeader;

	internal BunifuCards CC980DBE;

	internal ContextMenuStrip ctmsAcc;

	internal ToolStripMenuItem E10EDBB5;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal ToolStripMenuItem toolStripMenuItem_3;

	internal ToolStripMenuItem toolStripMenuItem2;

	internal ToolStripMenuItem toolStripMenuItem_4;

	internal ToolStripMenuItem toolStripMenuItem_5;

	internal ToolStripMenuItem F4BE788E;

	internal Label B18C5439;

	internal Label lblSuccess;

	internal Label lblError;

	internal Label B61FA2A8;

	internal Label B9AA9132;

	internal Label CB222B08;

	internal Label lblStatus;

	internal PictureBox BEBB70B7;

	internal Button C58162A0;

	internal PictureBox FA85C704;

	internal Panel BD358E8E;

	internal Label D802090C;

	internal ComboBox cbbDinhDang1;

	internal ComboBox DE2B8224;

	internal ComboBox F299E62F;

	internal ComboBox A6A4F63C;

	internal Label FC1CBD04;

	internal ComboBox cbbDinhDang5;

	internal Label label17;

	internal ComboBox E8866311;

	internal Label label13;

	internal ComboBox cbbDinhDang6;

	internal Label F4320488;

	internal ComboBox B5B05CA7;

	internal Label A2024AB4;

	internal Label label9;

	internal Label label10;

	internal ComboBox C094122B;

	internal Label D6BBE73C;

	internal Label label5;

	internal ComboBox A72BBFA6;

	internal Label label15;

	internal ComboBox A40511B0;

	internal Label E50CE734;

	internal ComboBox C0996E3D;

	internal Label D80499B7;

	internal ComboBox cbbDinhDang12;

	public fCapNhatDuLieu()
	{
		InitializeComponent();
		list_0 = new List<ComboBox>
		{
			cbbDinhDang1, DE2B8224, F299E62F, A6A4F63C, cbbDinhDang5, cbbDinhDang6, B5B05CA7, E8866311, A72BBFA6, C0996E3D,
			A40511B0, cbbDinhDang12
		};
		bool_0 = false;
		GClass18.smethod_3(this);
	}

	private void B32E899B(object sender, EventArgs e)
	{
		Close();
	}

	private void C520561B(object sender, EventArgs e)
	{
		AA26D2B3 = new List<string>();
		C6B97882 = new List<string>();
		try
		{
			List<string> list = D88992BE.Lines.ToList();
			list = GClass6.smethod_31(list);
			if (list.Count == 0)
			{
				GClass24.A83252B5("Vui lòng nhâ\u0323p thông tin ta\u0300i khoa\u0309n!");
				D88992BE.Focus();
				return;
			}
			string text = BB3B8815.Text;
			if (BB3B8815.SelectedIndex != BB3B8815.Items.Count - 1)
			{
				goto IL_0129;
			}
			bool flag = false;
			for (int i = 0; i < list_0.Count; i++)
			{
				if (list_0[i].SelectedIndex > -1)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n đi\u0323nh da\u0323ng ta\u0300i khoa\u0309n!");
				return;
			}
			text = "Uid|";
			for (int j = 0; j < list_0.Count; j++)
			{
				text = text + list_0[j].Text + "|";
			}
			text = text.TrimEnd('|');
			goto IL_0129;
			IL_0129:
			lblSuccess.Text = "0";
			lblError.Text = "0";
			list_1 = new List<string>();
			List<string> list2 = text.Split('|').ToList();
			for (int k = 0; k < list.Count; k++)
			{
				string[] array = list[k].Split('|');
				try
				{
					string text2 = "";
					string text3 = "";
					string text4 = "";
					string text5 = "";
					string text6 = "";
					string text7 = "";
					string text8 = "";
					string text9 = "";
					string text10 = "";
					string text11 = "";
					string text12 = "";
					string text13 = "";
					string text14 = "";
					string text15 = "";
					string text16 = "";
					string text17 = "";
					string text18 = "";
					string text19 = "";
					string text20 = "";
					for (int l = 0; l < list2.Count; l++)
					{
						string text21 = list2[l];
						string text22 = text21;
						uint num = Class145.AE114F16(text22);
						if (num <= 2152741479u)
						{
							if (num <= 953496446)
							{
								if (num <= 747205759)
								{
									if (num != 339788125)
									{
										if (num != 746320690)
										{
											if (num != 747205759 || !(text22 == "Tương tác cuối"))
											{
												continue;
											}
											goto IL_0304;
										}
										if (!(text22 == "Giơ\u0301i ti\u0301nh"))
										{
											continue;
										}
										goto IL_04a5;
									}
									if (!(text22 == "Note"))
									{
										continue;
									}
								}
								else
								{
									if (num != 776692014)
									{
										if (num != 798471697)
										{
											if (num == 953496446 && text22 == "Client_id")
											{
												text20 = array[l];
											}
											continue;
										}
										if (!(text22 == "Last Interact"))
										{
											continue;
										}
										goto IL_0304;
									}
									if (!(text22 == "Ghi chú"))
									{
										continue;
									}
								}
								text17 = array[l];
								continue;
							}
							if (num <= 1335761915)
							{
								switch (num)
								{
								case 1335761915u:
									if (text22 == "Proxy" && array[l].Trim() != "")
									{
										text10 = array[l] + "*0";
									}
									break;
								case 1127555431u:
									if (text22 == "Email")
									{
										text6 = array[l];
									}
									break;
								case 976575442u:
									if (text22 == "Token")
									{
										text4 = array[l];
									}
									break;
								}
								continue;
							}
							if (num <= 1674345338)
							{
								if (num != 1439766491)
								{
									if (num != 1674345338 || !(text22 == "Friends"))
									{
										continue;
									}
									goto IL_063d;
								}
								if (!(text22 == "Email recover"))
								{
									continue;
								}
							}
							else
							{
								if (num != 1802569846)
								{
									if (num != 2152741479u || !(text22 == "Pass mail khôi phục"))
									{
										continue;
									}
									goto IL_067d;
								}
								if (!(text22 == "Mail khôi phục"))
								{
									continue;
								}
							}
							text15 = array[l];
							continue;
						}
						if (num <= 3243292492u)
						{
							if (num <= 2804681632u)
							{
								if (num == 2249983736u)
								{
									if (text22 == "2FA")
									{
										text8 = array[l];
									}
									continue;
								}
								if (num != 2589850865u)
								{
									if (num != 2804681632u || !(text22 == "Gender"))
									{
										continue;
									}
									goto IL_04a5;
								}
								if (!(text22 == "Ngày sinh"))
								{
									continue;
								}
							}
							else
							{
								if (num <= 3183131359u)
								{
									if (num != 2958674405u)
									{
										if (num == 3183131359u && text22 == "Cookie")
										{
											text5 = array[l];
										}
										continue;
									}
									if (!(text22 == "Ngày tạo"))
									{
										continue;
									}
									goto IL_05eb;
								}
								if (num == 3209957741u)
								{
									if (text22 == "Uid")
									{
										text2 = array[l];
									}
									continue;
								}
								if (num != 3243292492u || !(text22 == "Birthday"))
								{
									continue;
								}
							}
							text11 = array[l];
							continue;
						}
						if (num <= 3611366992u)
						{
							if (num != 3444637862u)
							{
								if (num != 3578917853u)
								{
									if (num == 3611366992u && text22 == "Pass Email")
									{
										text7 = array[l].Replace("'", "''");
									}
									continue;
								}
								if (!(text22 == "Date created"))
								{
									continue;
								}
								goto IL_05eb;
							}
							if (text22 == "Refresh_token")
							{
								text19 = array[l];
							}
							continue;
						}
						if (num <= 3763899592u)
						{
							if (num != 3646757383u)
							{
								if (num != 3763899592u || !(text22 == "Bạn bè"))
								{
									continue;
								}
								goto IL_063d;
							}
							if (text22 == "Useragent")
							{
								text9 = array[l];
							}
							continue;
						}
						if (num != 3797654840u)
						{
							if (num != 4067830019u || !(text22 == "Pass mail recover"))
							{
								continue;
							}
							goto IL_067d;
						}
						if (text22 == "Pass")
						{
							text3 = array[l].Replace("'", "''");
						}
						continue;
						IL_05eb:
						text14 = array[l];
						continue;
						IL_063d:
						text12 = array[l];
						continue;
						IL_04a5:
						text13 = array[l];
						continue;
						IL_067d:
						text16 = array[l];
						continue;
						IL_0304:
						text18 = array[l];
					}
					list_1.Add(text2 + "|" + text3 + "|" + text4 + "|" + text5 + "|" + text6 + "|" + text7 + "|" + text8 + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "|" + text13 + "|" + text14 + "|" + text15 + "|" + text16 + "|" + text17 + "|" + text18 + "|" + text19 + "|" + text20);
					AA26D2B3.Add(list[k]);
					JObject jObject = C68154AC.smethod_15(text2 + "|" + text3 + "|" + text4 + "|" + text5 + "|" + text6 + "|" + text7 + "|" + text8 + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "|" + text13 + "|" + text14 + "|" + text15 + "|" + text16 + "|" + text17 + "|" + text18 + "|" + text19 + "|" + text20);
					if (jObject != null)
					{
						jarray_0.Add(jObject);
						continue;
					}
					method_0(lblError);
					C6B97882.Add(list[k]);
				}
				catch
				{
					method_0(lblError);
					C6B97882.Add(list[k]);
				}
			}
			btnAdd.smethod_1(F90DCFA6: false);
			C6A44835(GClass18.EB2AF72C("Đang cập nhật dữ liệu..."));
			if (text.StartsWith("Email"))
			{
				if (C68154AC.smethod_6(jarray_0, "email"))
				{
					lblSuccess.smethod_2(jarray_0.Count.ToString());
				}
			}
			else if (C68154AC.smethod_6(jarray_0))
			{
				lblSuccess.smethod_2(jarray_0.Count.ToString());
			}
			btnAdd.smethod_1();
			C6A44835(GClass18.EB2AF72C("Cập nhật dữ liệu xong!"));
			GClass24.A83252B5("Cập nhật dữ liệu xong!");
			bool_0 = true;
		}
		catch (Exception exception_)
		{
			GClass24.A83252B5("Đa\u0303 co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!");
			GClass6.smethod_57(exception_, "UpdateAccount");
		}
	}

	private void C6A44835(string A9A76412)
	{
		Application.DoEvents();
		lblStatus.Invoke((MethodInvoker)delegate
		{
			lblStatus.Text = A9A76412;
		});
	}

	private void D88992BE_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list = D88992BE.Lines.ToList();
			list = GClass6.smethod_31(list);
			B61FA2A8.Text = list.Count.ToString();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			int num = list.Count;
			if (num > 10)
			{
				num = 10;
			}
			for (int i = 0; i < num; i++)
			{
				string string_ = list[i];
				list3 = C49C2936(string_).Split('|').ToList();
				if (list2.Count == 0)
				{
					list2 = new List<string>(list3);
				}
				else
				{
					if (list2.Count < list3.Count)
					{
						_ = list2.Count;
					}
					else
						_ = list3.Count;
					for (int j = 0; j < list2.Count; j++)
					{
						if (list2[j] == "" && list3[j] != "")
						{
							list2[j] = list3[j];
						}
					}
				}
				if (!list2.Contains(""))
				{
					break;
				}
			}
			FFAF1FAB(list2);
		}
		catch
		{
		}
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetFormatInput(byte[] byte_0);

	public static string C49C2936(string string_0)
	{
		string text = GClass6.ParseData(GetFormatInput(GClass6.C2Go(string_0)));
		if (E638E032.A1B75A85() == "VN")
		{
			text = text.Replace("Email recover", "Mail khôi phục");
		}
		return text;
	}

	private void FFAF1FAB(List<string> A60A1AA5)
	{
		A60A1AA5 = A60A1AA5.smethod_10();
		string item = string.Join("|", A60A1AA5);
		if (C5178624.Contains(item))
		{
			BB3B8815.Text = item;
			return;
		}
		if (A60A1AA5.Count > 0 && A60A1AA5[0] == "Uid")
		{
			A60A1AA5.RemoveAt(0);
		}
		BB3B8815.SelectedIndex = BB3B8815.Items.Count - 1;
		int num = ((A60A1AA5.Count < list_0.Count) ? A60A1AA5.Count : list_0.Count);
		for (int i = 0; i < num; i++)
		{
			list_0[i].Text = A60A1AA5[i];
		}
		for (int j = num; j < list_0.Count; j++)
		{
			list_0[j].Text = "";
		}
	}

	private void method_0(Label label_0)
	{
		Application.DoEvents();
		lock (label_0)
		{
			label_0.Invoke((MethodInvoker)delegate
			{
				int num = Convert.ToInt32(label_0.Text);
				label_0.Text = (num + 1).ToString();
			});
		}
	}

	private void A518FD87(object sender, EventArgs e)
	{
		BD358E8E.Visible = BB3B8815.SelectedIndex == BB3B8815.Items.Count - 1;
	}

	private void C58162A0_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CE14E589(object sender, EventArgs e)
	{
		bool visible = false;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].Text == "Proxy")
			{
				visible = true;
				break;
			}
		}
		D6BBE73C.Visible = visible;
		C094122B.Visible = visible;
	}

	private void EF2A9696(object sender, EventArgs e)
	{
		foreach (ComboBox item in list_0)
		{
			GClass6.D1088987(item, new List<string>
			{
				"", "Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy",
				"Ngày sinh", "Bạn bè", "Giơ\u0301i ti\u0301nh", "Ngày tạo", "Mail khôi phục", "Pass mail khôi phục", "Ghi chú", "Tương tác cuối"
			});
			item.SelectedIndex = 0;
			item.DropDownWidth = 100;
		}
		C094122B.SelectedIndex = 0;
		C5178624 = new List<string> { "Uid|Pass", "Uid|Pass|2FA", "Uid|Pass|Token|Cookie", "Uid|Pass|Token|Cookie|Email|Pass Email", "Uid|Pass|Token|Cookie|Email|Pass Email|2FA", "Email|Pass Email", "Email|Pass Email|Mail khôi phục", "Email|Pass Email|Mail khôi phục|Pass mail khôi phục", "Email|Refresh_token|Client_id", "Email|Pass Email|Refresh_token|Client_id" };
		B11E279A();
	}

	private void B11E279A()
	{
		BB3B8815.Items.Clear();
		for (int i = 0; i < C5178624.Count; i++)
		{
			BB3B8815.Items.Add(C5178624[i]);
		}
		BB3B8815.Items.Add("Other...");
		BB3B8815.SelectedIndex = 0;
	}

	protected override void Dispose(bool FA3C432D)
	{
		if (FA3C432D && D4222803 != null)
		{
			D4222803.Dispose();
		}
		base.Dispose(FA3C432D);
	}

	private void InitializeComponent()
	{
		D4222803 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCapNhatDuLieu));
		btnAdd = new System.Windows.Forms.Button();
		btnCancel = new System.Windows.Forms.Button();
		E4908A1D = new System.Windows.Forms.Label();
		BB3B8815 = new System.Windows.Forms.ComboBox();
		E00122B6 = new Bunifu.Framework.UI.BunifuDragControl(D4222803);
		FCADC493 = new Bunifu.Framework.UI.BunifuCustomLabel();
		E71BE22F = new Bunifu.Framework.UI.BunifuDragControl(D4222803);
		pnlHeader = new System.Windows.Forms.Panel();
		FA85C704 = new System.Windows.Forms.PictureBox();
		BEBB70B7 = new System.Windows.Forms.PictureBox();
		C58162A0 = new System.Windows.Forms.Button();
		D88992BE = new System.Windows.Forms.RichTextBox();
		CC980DBE = new Bunifu.Framework.UI.BunifuCards();
		ctmsAcc = new System.Windows.Forms.ContextMenuStrip(D4222803);
		E10EDBB5 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_3 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_4 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_5 = new System.Windows.Forms.ToolStripMenuItem();
		F4BE788E = new System.Windows.Forms.ToolStripMenuItem();
		B18C5439 = new System.Windows.Forms.Label();
		lblSuccess = new System.Windows.Forms.Label();
		lblError = new System.Windows.Forms.Label();
		B61FA2A8 = new System.Windows.Forms.Label();
		B9AA9132 = new System.Windows.Forms.Label();
		CB222B08 = new System.Windows.Forms.Label();
		lblStatus = new System.Windows.Forms.Label();
		BD358E8E = new System.Windows.Forms.Panel();
		D80499B7 = new System.Windows.Forms.Label();
		label15 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		cbbDinhDang12 = new System.Windows.Forms.ComboBox();
		A40511B0 = new System.Windows.Forms.ComboBox();
		A72BBFA6 = new System.Windows.Forms.ComboBox();
		C094122B = new System.Windows.Forms.ComboBox();
		D6BBE73C = new System.Windows.Forms.Label();
		D802090C = new System.Windows.Forms.Label();
		cbbDinhDang1 = new System.Windows.Forms.ComboBox();
		DE2B8224 = new System.Windows.Forms.ComboBox();
		F299E62F = new System.Windows.Forms.ComboBox();
		A6A4F63C = new System.Windows.Forms.ComboBox();
		FC1CBD04 = new System.Windows.Forms.Label();
		cbbDinhDang5 = new System.Windows.Forms.ComboBox();
		E50CE734 = new System.Windows.Forms.Label();
		label17 = new System.Windows.Forms.Label();
		C0996E3D = new System.Windows.Forms.ComboBox();
		E8866311 = new System.Windows.Forms.ComboBox();
		label13 = new System.Windows.Forms.Label();
		cbbDinhDang6 = new System.Windows.Forms.ComboBox();
		F4320488 = new System.Windows.Forms.Label();
		B5B05CA7 = new System.Windows.Forms.ComboBox();
		A2024AB4 = new System.Windows.Forms.Label();
		label9 = new System.Windows.Forms.Label();
		label10 = new System.Windows.Forms.Label();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FA85C704).BeginInit();
		((System.ComponentModel.ISupportInitialize)BEBB70B7).BeginInit();
		CC980DBE.SuspendLayout();
		ctmsAcc.SuspendLayout();
		BD358E8E.SuspendLayout();
		SuspendLayout();
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(482, 460);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(97, 31);
		btnAdd.TabIndex = 13;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(C520561B);
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(599, 460);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(97, 31);
		btnCancel.TabIndex = 14;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(B32E899B);
		E4908A1D.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E4908A1D.Location = new System.Drawing.Point(9, 367);
		E4908A1D.Name = "label8";
		E4908A1D.Size = new System.Drawing.Size(97, 14);
		E4908A1D.TabIndex = 39;
		E4908A1D.Text = "Chọn định dạng:";
		E4908A1D.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		BB3B8815.Cursor = System.Windows.Forms.Cursors.Hand;
		BB3B8815.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		BB3B8815.DropDownWidth = 320;
		BB3B8815.FormattingEnabled = true;
		BB3B8815.Location = new System.Drawing.Point(112, 364);
		BB3B8815.Name = "cbbDinhDangNhap";
		BB3B8815.Size = new System.Drawing.Size(269, 24);
		BB3B8815.TabIndex = 40;
		BB3B8815.SelectedIndexChanged += new System.EventHandler(A518FD87);
		E00122B6.Fixed = true;
		E00122B6.Horizontal = true;
		E00122B6.TargetControl = FCADC493;
		E00122B6.Vertical = true;
		FCADC493.BackColor = System.Drawing.Color.Transparent;
		FCADC493.Cursor = System.Windows.Forms.Cursors.SizeAll;
		FCADC493.Dock = System.Windows.Forms.DockStyle.Fill;
		FCADC493.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FCADC493.ForeColor = System.Drawing.Color.Black;
		FCADC493.Location = new System.Drawing.Point(0, 0);
		FCADC493.Name = "bunifuCustomLabel1";
		FCADC493.Size = new System.Drawing.Size(1179, 31);
		FCADC493.TabIndex = 12;
		FCADC493.Text = "Cập nhật dữ liệu";
		FCADC493.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E71BE22F.Fixed = true;
		E71BE22F.Horizontal = true;
		E71BE22F.TargetControl = pnlHeader;
		E71BE22F.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(FA85C704);
		pnlHeader.Controls.Add(BEBB70B7);
		pnlHeader.Controls.Add(C58162A0);
		pnlHeader.Controls.Add(FCADC493);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(1179, 31);
		pnlHeader.TabIndex = 9;
		FA85C704.Cursor = System.Windows.Forms.Cursors.Default;
		FA85C704.Image = B912121A.D7043492;
		FA85C704.Location = new System.Drawing.Point(2, 3);
		FA85C704.Name = "pictureBox2";
		FA85C704.Size = new System.Drawing.Size(34, 27);
		FA85C704.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		FA85C704.TabIndex = 79;
		FA85C704.TabStop = false;
		BEBB70B7.Cursor = System.Windows.Forms.Cursors.Default;
		BEBB70B7.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		BEBB70B7.Location = new System.Drawing.Point(-156, 2);
		BEBB70B7.Name = "pictureBox1";
		BEBB70B7.Size = new System.Drawing.Size(34, 27);
		BEBB70B7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		BEBB70B7.TabIndex = 78;
		BEBB70B7.TabStop = false;
		C58162A0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		C58162A0.Cursor = System.Windows.Forms.Cursors.Hand;
		C58162A0.FlatAppearance.BorderSize = 0;
		C58162A0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		C58162A0.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C58162A0.ForeColor = System.Drawing.Color.White;
		C58162A0.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		C58162A0.Location = new System.Drawing.Point(1147, 1);
		C58162A0.Name = "btnMinimize";
		C58162A0.Size = new System.Drawing.Size(30, 30);
		C58162A0.TabIndex = 77;
		C58162A0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		C58162A0.UseVisualStyleBackColor = true;
		C58162A0.Click += new System.EventHandler(C58162A0_Click);
		D88992BE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D88992BE.Location = new System.Drawing.Point(12, 77);
		D88992BE.Name = "txbAccount";
		D88992BE.Size = new System.Drawing.Size(1147, 277);
		D88992BE.TabIndex = 48;
		D88992BE.Text = "";
		D88992BE.WordWrap = false;
		D88992BE.TextChanged += new System.EventHandler(D88992BE_TextChanged);
		CC980DBE.BackColor = System.Drawing.Color.White;
		CC980DBE.BorderRadius = 0;
		CC980DBE.BottomSahddow = true;
		CC980DBE.color = System.Drawing.Color.DarkViolet;
		CC980DBE.Controls.Add(pnlHeader);
		CC980DBE.Dock = System.Windows.Forms.DockStyle.Top;
		CC980DBE.LeftSahddow = false;
		CC980DBE.Location = new System.Drawing.Point(0, 0);
		CC980DBE.Name = "bunifuCards1";
		CC980DBE.RightSahddow = true;
		CC980DBE.ShadowDepth = 20;
		CC980DBE.Size = new System.Drawing.Size(1179, 37);
		CC980DBE.TabIndex = 49;
		ctmsAcc.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ctmsAcc.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { E10EDBB5, toolStripMenuItem2, toolStripMenuItem_4, toolStripMenuItem_5, F4BE788E });
		ctmsAcc.Name = "ctmsAcc";
		ctmsAcc.Size = new System.Drawing.Size(179, 114);
		E10EDBB5.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { toolStripMenuItem_0, toolStripMenuItem_1, toolStripMenuItem_2, toolStripMenuItem_3 });
		E10EDBB5.Name = "chọnToolStripMenuItem1";
		E10EDBB5.Size = new System.Drawing.Size(178, 22);
		E10EDBB5.Text = "Chọn";
		toolStripMenuItem_0.Name = "tấtCảToolStripMenuItem1";
		toolStripMenuItem_0.Size = new System.Drawing.Size(143, 22);
		toolStripMenuItem_0.Text = "Tất cả";
		toolStripMenuItem_1.Name = "bôiĐenToolStripMenuItem1";
		toolStripMenuItem_1.Size = new System.Drawing.Size(143, 22);
		toolStripMenuItem_1.Text = "Bôi đen";
		toolStripMenuItem_2.Name = "tàiKhoản0ToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(143, 22);
		toolStripMenuItem_2.Text = "Tài khoản=0";
		toolStripMenuItem_3.Name = "tàiKhoản1ToolStripMenuItem";
		toolStripMenuItem_3.Size = new System.Drawing.Size(143, 22);
		toolStripMenuItem_3.Text = "Tài khoản=1";
		toolStripMenuItem2.Name = "toolStripMenuItem2";
		toolStripMenuItem2.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem2.Text = "Bỏ chọn tất cả";
		toolStripMenuItem_4.Name = "tạoThiếtBịToolStripMenuItem";
		toolStripMenuItem_4.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem_4.Text = "Tạo thiết bị";
		toolStripMenuItem_5.Name = "xóaThiếtBịToolStripMenuItem";
		toolStripMenuItem_5.Size = new System.Drawing.Size(178, 22);
		toolStripMenuItem_5.Text = "Xóa thiết bị";
		F4BE788E.Name = "loadDanhSachThiêtBiToolStripMenuItem1";
		F4BE788E.Size = new System.Drawing.Size(178, 22);
		F4BE788E.Text = "Làm mới danh sa\u0301ch";
		B18C5439.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		B18C5439.Location = new System.Drawing.Point(698, 58);
		B18C5439.Name = "label3";
		B18C5439.Size = new System.Drawing.Size(87, 16);
		B18C5439.TabIndex = 55;
		B18C5439.Text = "Tha\u0300nh công:";
		B18C5439.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		lblSuccess.AutoSize = true;
		lblSuccess.BackColor = System.Drawing.SystemColors.Control;
		lblSuccess.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblSuccess.ForeColor = System.Drawing.Color.FromArgb(53, 120, 229);
		lblSuccess.Location = new System.Drawing.Point(781, 55);
		lblSuccess.Name = "lblSuccess";
		lblSuccess.Size = new System.Drawing.Size(19, 19);
		lblSuccess.TabIndex = 50;
		lblSuccess.Text = "0";
		lblError.AutoSize = true;
		lblError.BackColor = System.Drawing.SystemColors.Control;
		lblError.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblError.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		lblError.Location = new System.Drawing.Point(904, 55);
		lblError.Name = "lblError";
		lblError.Size = new System.Drawing.Size(19, 19);
		lblError.TabIndex = 51;
		lblError.Text = "0";
		B61FA2A8.AutoSize = true;
		B61FA2A8.BackColor = System.Drawing.SystemColors.Control;
		B61FA2A8.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B61FA2A8.ForeColor = System.Drawing.Color.Teal;
		B61FA2A8.Location = new System.Drawing.Point(1064, 56);
		B61FA2A8.Name = "lblTotal";
		B61FA2A8.Size = new System.Drawing.Size(19, 19);
		B61FA2A8.TabIndex = 53;
		B61FA2A8.Text = "0";
		B9AA9132.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		B9AA9132.Location = new System.Drawing.Point(855, 58);
		B9AA9132.Name = "label4";
		B9AA9132.Size = new System.Drawing.Size(52, 16);
		B9AA9132.TabIndex = 56;
		B9AA9132.Text = "Lỗi:";
		B9AA9132.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		CB222B08.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		CB222B08.Location = new System.Drawing.Point(1004, 58);
		CB222B08.Name = "label7";
		CB222B08.Size = new System.Drawing.Size(63, 16);
		CB222B08.TabIndex = 59;
		CB222B08.Text = "Tô\u0309ng sô\u0301:";
		CB222B08.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		lblStatus.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatus.Location = new System.Drawing.Point(12, 44);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(227, 28);
		lblStatus.TabIndex = 60;
		lblStatus.Text = "Nhập thông tin tài khoản:";
		lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		BD358E8E.Controls.Add(D80499B7);
		BD358E8E.Controls.Add(label15);
		BD358E8E.Controls.Add(label5);
		BD358E8E.Controls.Add(cbbDinhDang12);
		BD358E8E.Controls.Add(A40511B0);
		BD358E8E.Controls.Add(A72BBFA6);
		BD358E8E.Controls.Add(C094122B);
		BD358E8E.Controls.Add(D6BBE73C);
		BD358E8E.Controls.Add(D802090C);
		BD358E8E.Controls.Add(cbbDinhDang1);
		BD358E8E.Controls.Add(DE2B8224);
		BD358E8E.Controls.Add(F299E62F);
		BD358E8E.Controls.Add(A6A4F63C);
		BD358E8E.Controls.Add(FC1CBD04);
		BD358E8E.Controls.Add(cbbDinhDang5);
		BD358E8E.Controls.Add(E50CE734);
		BD358E8E.Controls.Add(label17);
		BD358E8E.Controls.Add(C0996E3D);
		BD358E8E.Controls.Add(E8866311);
		BD358E8E.Controls.Add(label13);
		BD358E8E.Controls.Add(cbbDinhDang6);
		BD358E8E.Controls.Add(F4320488);
		BD358E8E.Controls.Add(B5B05CA7);
		BD358E8E.Controls.Add(A2024AB4);
		BD358E8E.Controls.Add(label9);
		BD358E8E.Controls.Add(label10);
		BD358E8E.Location = new System.Drawing.Point(12, 392);
		BD358E8E.Name = "plDinhDangNhap";
		BD358E8E.Size = new System.Drawing.Size(1157, 62);
		BD358E8E.TabIndex = 61;
		D80499B7.AutoSize = true;
		D80499B7.Font = new System.Drawing.Font("Tahoma", 12f);
		D80499B7.Location = new System.Drawing.Point(1057, 7);
		D80499B7.Name = "label16";
		D80499B7.Size = new System.Drawing.Size(15, 19);
		D80499B7.TabIndex = 128;
		D80499B7.Text = "|";
		label15.AutoSize = true;
		label15.Font = new System.Drawing.Font("Tahoma", 12f);
		label15.Location = new System.Drawing.Point(961, 6);
		label15.Name = "label15";
		label15.Size = new System.Drawing.Size(15, 19);
		label15.TabIndex = 128;
		label15.Text = "|";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Tahoma", 12f);
		label5.Location = new System.Drawing.Point(774, 4);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(15, 19);
		label5.TabIndex = 128;
		label5.Text = "|";
		cbbDinhDang12.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang12.FormattingEnabled = true;
		cbbDinhDang12.Location = new System.Drawing.Point(1072, 7);
		cbbDinhDang12.Name = "cbbDinhDang12";
		cbbDinhDang12.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang12.TabIndex = 127;
		A40511B0.Cursor = System.Windows.Forms.Cursors.Hand;
		A40511B0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A40511B0.FormattingEnabled = true;
		A40511B0.Location = new System.Drawing.Point(976, 6);
		A40511B0.Name = "cbbDinhDang11";
		A40511B0.Size = new System.Drawing.Size(78, 24);
		A40511B0.TabIndex = 127;
		A72BBFA6.Cursor = System.Windows.Forms.Cursors.Hand;
		A72BBFA6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A72BBFA6.FormattingEnabled = true;
		A72BBFA6.Location = new System.Drawing.Point(789, 4);
		A72BBFA6.Name = "cbbDinhDang9";
		A72BBFA6.Size = new System.Drawing.Size(78, 24);
		A72BBFA6.TabIndex = 127;
		C094122B.Cursor = System.Windows.Forms.Cursors.Hand;
		C094122B.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C094122B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C094122B.FormattingEnabled = true;
		C094122B.Items.AddRange(new object[2] { "HTTP", "Sock5" });
		C094122B.Location = new System.Drawing.Point(85, 33);
		C094122B.Name = "cbbTypeProxy";
		C094122B.Size = new System.Drawing.Size(130, 24);
		C094122B.TabIndex = 126;
		C094122B.Visible = false;
		D6BBE73C.AutoSize = true;
		D6BBE73C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D6BBE73C.Location = new System.Drawing.Point(7, 36);
		D6BBE73C.Name = "label2";
		D6BBE73C.Size = new System.Drawing.Size(70, 16);
		D6BBE73C.TabIndex = 125;
		D6BBE73C.Text = "Loại proxy:";
		D6BBE73C.Visible = false;
		D802090C.AutoSize = true;
		D802090C.Font = new System.Drawing.Font("Tahoma", 12f);
		D802090C.Location = new System.Drawing.Point(5, 3);
		D802090C.Name = "label1";
		D802090C.Size = new System.Drawing.Size(39, 19);
		D802090C.TabIndex = 42;
		D802090C.Text = "Uid|";
		cbbDinhDang1.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang1.FormattingEnabled = true;
		cbbDinhDang1.Location = new System.Drawing.Point(44, 3);
		cbbDinhDang1.Name = "cbbDinhDang1";
		cbbDinhDang1.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang1.TabIndex = 40;
		cbbDinhDang1.SelectedIndexChanged += new System.EventHandler(CE14E589);
		DE2B8224.Cursor = System.Windows.Forms.Cursors.Hand;
		DE2B8224.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DE2B8224.FormattingEnabled = true;
		DE2B8224.Location = new System.Drawing.Point(137, 3);
		DE2B8224.Name = "cbbDinhDang2";
		DE2B8224.Size = new System.Drawing.Size(78, 24);
		DE2B8224.TabIndex = 40;
		DE2B8224.SelectedIndexChanged += new System.EventHandler(CE14E589);
		F299E62F.Cursor = System.Windows.Forms.Cursors.Hand;
		F299E62F.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		F299E62F.FormattingEnabled = true;
		F299E62F.Location = new System.Drawing.Point(230, 3);
		F299E62F.Name = "cbbDinhDang3";
		F299E62F.Size = new System.Drawing.Size(78, 24);
		F299E62F.TabIndex = 40;
		F299E62F.SelectedIndexChanged += new System.EventHandler(CE14E589);
		A6A4F63C.Cursor = System.Windows.Forms.Cursors.Hand;
		A6A4F63C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A6A4F63C.FormattingEnabled = true;
		A6A4F63C.Location = new System.Drawing.Point(323, 3);
		A6A4F63C.Name = "cbbDinhDang4";
		A6A4F63C.Size = new System.Drawing.Size(78, 24);
		A6A4F63C.TabIndex = 40;
		A6A4F63C.SelectedIndexChanged += new System.EventHandler(CE14E589);
		FC1CBD04.AutoSize = true;
		FC1CBD04.Font = new System.Drawing.Font("Tahoma", 12f);
		FC1CBD04.Location = new System.Drawing.Point(587, 3);
		FC1CBD04.Name = "label14";
		FC1CBD04.Size = new System.Drawing.Size(15, 19);
		FC1CBD04.TabIndex = 41;
		FC1CBD04.Text = "|";
		cbbDinhDang5.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang5.FormattingEnabled = true;
		cbbDinhDang5.Location = new System.Drawing.Point(416, 3);
		cbbDinhDang5.Name = "cbbDinhDang5";
		cbbDinhDang5.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang5.TabIndex = 40;
		cbbDinhDang5.SelectedIndexChanged += new System.EventHandler(CE14E589);
		E50CE734.AutoSize = true;
		E50CE734.Font = new System.Drawing.Font("Tahoma", 12f);
		E50CE734.Location = new System.Drawing.Point(867, 5);
		E50CE734.Name = "label6";
		E50CE734.Size = new System.Drawing.Size(15, 19);
		E50CE734.TabIndex = 41;
		E50CE734.Text = "|";
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 12f);
		label17.Location = new System.Drawing.Point(680, 3);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(15, 19);
		label17.TabIndex = 41;
		label17.Text = "|";
		C0996E3D.Cursor = System.Windows.Forms.Cursors.Hand;
		C0996E3D.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		C0996E3D.FormattingEnabled = true;
		C0996E3D.Location = new System.Drawing.Point(882, 5);
		C0996E3D.Name = "cbbDinhDang10";
		C0996E3D.Size = new System.Drawing.Size(78, 24);
		C0996E3D.TabIndex = 40;
		C0996E3D.SelectedIndexChanged += new System.EventHandler(CE14E589);
		E8866311.Cursor = System.Windows.Forms.Cursors.Hand;
		E8866311.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E8866311.FormattingEnabled = true;
		E8866311.Location = new System.Drawing.Point(695, 3);
		E8866311.Name = "cbbDinhDang8";
		E8866311.Size = new System.Drawing.Size(78, 24);
		E8866311.TabIndex = 40;
		E8866311.SelectedIndexChanged += new System.EventHandler(CE14E589);
		label13.AutoSize = true;
		label13.Font = new System.Drawing.Font("Tahoma", 12f);
		label13.Location = new System.Drawing.Point(494, 3);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(15, 19);
		label13.TabIndex = 41;
		label13.Text = "|";
		cbbDinhDang6.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang6.FormattingEnabled = true;
		cbbDinhDang6.Location = new System.Drawing.Point(509, 3);
		cbbDinhDang6.Name = "cbbDinhDang6";
		cbbDinhDang6.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang6.TabIndex = 40;
		cbbDinhDang6.SelectedIndexChanged += new System.EventHandler(CE14E589);
		F4320488.AutoSize = true;
		F4320488.Font = new System.Drawing.Font("Tahoma", 12f);
		F4320488.Location = new System.Drawing.Point(401, 3);
		F4320488.Name = "label12";
		F4320488.Size = new System.Drawing.Size(15, 19);
		F4320488.TabIndex = 41;
		F4320488.Text = "|";
		B5B05CA7.Cursor = System.Windows.Forms.Cursors.Hand;
		B5B05CA7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		B5B05CA7.FormattingEnabled = true;
		B5B05CA7.Location = new System.Drawing.Point(602, 3);
		B5B05CA7.Name = "cbbDinhDang7";
		B5B05CA7.Size = new System.Drawing.Size(78, 24);
		B5B05CA7.TabIndex = 40;
		B5B05CA7.SelectedIndexChanged += new System.EventHandler(CE14E589);
		A2024AB4.AutoSize = true;
		A2024AB4.Font = new System.Drawing.Font("Tahoma", 12f);
		A2024AB4.Location = new System.Drawing.Point(308, 3);
		A2024AB4.Name = "label11";
		A2024AB4.Size = new System.Drawing.Size(15, 19);
		A2024AB4.TabIndex = 41;
		A2024AB4.Text = "|";
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Tahoma", 12f);
		label9.Location = new System.Drawing.Point(122, 3);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(15, 19);
		label9.TabIndex = 41;
		label9.Text = "|";
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Tahoma", 12f);
		label10.Location = new System.Drawing.Point(215, 3);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(15, 19);
		label10.TabIndex = 41;
		label10.Text = "|";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1179, 502);
		base.Controls.Add(BD358E8E);
		base.Controls.Add(lblStatus);
		base.Controls.Add(B18C5439);
		base.Controls.Add(lblSuccess);
		base.Controls.Add(lblError);
		base.Controls.Add(B61FA2A8);
		base.Controls.Add(B9AA9132);
		base.Controls.Add(CB222B08);
		base.Controls.Add(btnAdd);
		base.Controls.Add(btnCancel);
		base.Controls.Add(D88992BE);
		base.Controls.Add(CC980DBE);
		base.Controls.Add(BB3B8815);
		base.Controls.Add(E4908A1D);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCapNhatDuLieu";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Nhập tài khoản";
		base.Load += new System.EventHandler(EF2A9696);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)FA85C704).EndInit();
		((System.ComponentModel.ISupportInitialize)BEBB70B7).EndInit();
		CC980DBE.ResumeLayout(false);
		ctmsAcc.ResumeLayout(false);
		BD358E8E.ResumeLayout(false);
		BD358E8E.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}
}
