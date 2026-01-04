using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fImportAccount : Form
{
	internal bool B0AC8209 = false;

	internal int FE3EA5A7 = -1;

	internal bool bool_0 = false;

	internal List<ComboBox> list_0;

	internal int D7AF0C9A = 0;

	internal List<string> list_1 = new List<string>();

	internal List<Thread> list_2 = null;

	internal object object_0 = new object();

	internal List<string> list_3 = new List<string>();

	internal string F4BB9489 = GClass23.smethod_0() + "\\settings\\inputformat.txt";

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Button btnAdd;

	internal Button btnCancel;

	internal Label B327FD22;

	internal Label C71AA582;

	internal Label lblTotal;

	internal Label label3;

	internal Label EBA72123;

	internal Label label7;

	internal Label lblStatus;

	internal Label label8;

	internal ComboBox cbbDinhDangNhap;

	internal ComboBox cbbDinhDang1;

	internal Label E591C737;

	internal ComboBox A1817A80;

	internal Label label10;

	internal ComboBox DF07DF8E;

	internal Label label11;

	internal ComboBox cbbDinhDang4;

	internal Label label12;

	internal ComboBox cbbDinhDang5;

	internal Label BB21F79E;

	internal ComboBox D9A9468C;

	internal Label B127583B;

	internal ComboBox cbbDinhDang7;

	internal BunifuDragControl C934E517;

	internal BunifuDragControl bunifuDragControl_0;

	internal Panel EA098A02;

	internal PictureBox D2BAE6B0;

	internal Label C1B6C509;

	internal ComboBox cbbThuMuc;

	internal Button D608A125;

	internal RichTextBox txbAccount;

	internal Label label18;

	internal Label label17;

	internal ComboBox D39BE88D;

	internal ComboBox D8AE9D08;

	internal Button button2;

	internal Button FE049532;

	internal Label label19;

	internal Label label1;

	internal ComboBox cbbDinhDang10;

	internal ComboBox E80F8CB1;

	internal Panel B524CC20;

	internal Button btnMinimize;

	internal BunifuCustomLabel B5337004;

	internal Button metroButton1;

	internal Button AddFileAccount;

	internal Panel panel1;

	internal CheckBox E01F181E;

	public fImportAccount(string C42FC83E)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_1();
		if (C42FC83E != "" && C42FC83E != "-2" && C42FC83E != "999999")
		{
			cbbThuMuc.SelectedValue = C42FC83E;
		}
		cbbDinhDangNhap.SelectedIndex = 0;
		bool_0 = false;
		B0AC8209 = false;
		FE3EA5A7 = -1;
		method_0();
	}

	private void method_0()
	{
		list_0 = new List<ComboBox>
		{
			cbbDinhDang1, A1817A80, DF07DF8E, cbbDinhDang4, cbbDinhDang5, D9A9468C, cbbDinhDang7, D39BE88D, D8AE9D08, cbbDinhDang10,
			E80F8CB1
		};
		foreach (ComboBox item in list_0)
		{
			GClass6.D1088987(item, new List<string>
			{
				"", "Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy",
				"Birthday", "Bạn bè", "Ngày tạo", "Mail khôi phục", "Pass mail khôi phục", "Ghi chú", "Location", "Refresh_token", "Client_id"
			});
			item.SelectedIndex = -1;
			item.DropDownWidth = 100;
		}
	}

	private void method_1()
	{
		D7AF0C9A = cbbThuMuc.SelectedIndex;
		DataTable dataTable = C68154AC.F9B765B6();
		if (dataTable.Rows.Count > 0)
		{
			cbbThuMuc.DataSource = dataTable;
			cbbThuMuc.ValueMember = "id";
			cbbThuMuc.DisplayMember = "name";
			if (D7AF0C9A == -1)
			{
				D7AF0C9A = 0;
			}
			cbbThuMuc.SelectedIndex = D7AF0C9A;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void AA24241B(object sender, EventArgs e)
	{
		try
		{
			List<string> list = txbAccount.Lines.ToList();
			list = GClass6.smethod_31(list);
			if (list.Count == 0)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng nhâ\u0323p thông tin ta\u0300i khoa\u0309n!"), 3);
				txbAccount.Focus();
				return;
			}
			if (cbbThuMuc.SelectedValue == null)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng cho\u0323n thư mu\u0323c!"), 3);
				return;
			}
			string string_0 = cbbThuMuc.SelectedValue.ToString();
			bool D8B7041A = E01F181E.Checked;
			string text = cbbDinhDangNhap.Text;
			if (cbbDinhDangNhap.SelectedIndex != cbbDinhDangNhap.Items.Count - 1)
			{
				goto IL_0172;
			}
			bool flag = false;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_0[i].SelectedIndex > 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n đi\u0323nh da\u0323ng ta\u0300i khoa\u0309n!", 3);
				return;
			}
			text = "";
			for (int j = 0; j < this.list_0.Count; j++)
			{
				text = text + this.list_0[j].Text + "|";
			}
			text = text.TrimEnd('|');
			goto IL_0172;
			IL_0172:
			if (text == "")
			{
				GClass24.A83252B5("Vui lo\u0300ng cho\u0323n đi\u0323nh da\u0323ng ta\u0300i khoa\u0309n!");
				return;
			}
			int D33273AA = 100;
			if (list.Count < 100)
			{
				D33273AA = list.Count;
			}
			B327FD22.Text = "0";
			C71AA582.Text = "0";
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
					for (int l = 0; l < list2.Count; l++)
					{
						string text20 = list2[l];
						string text21 = text20;
						uint num = Class145.AE114F16(text21);
						if (num <= 2249983736u)
						{
							if (num <= 1335761915)
							{
								if (num <= 953496446)
								{
									if (num != 339788125)
									{
										if (num != 776692014)
										{
											if (num == 953496446 && text21 == "Client_id")
											{
												text19 = array[l];
											}
											continue;
										}
										if (!(text21 == "Ghi chú"))
										{
											continue;
										}
									}
									else if (!(text21 == "Note"))
									{
										continue;
									}
									text16 = array[l];
									continue;
								}
								switch (num)
								{
								case 1335761915u:
									if (text21 == "Proxy" && array[l].Trim() != "")
									{
										text10 = array[l] + "*0";
									}
									break;
								case 1127555431u:
									if (text21 == "Email")
									{
										text6 = array[l];
									}
									break;
								case 976575442u:
									if (text21 == "Token")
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
									if (num != 1539345862)
									{
										if (num != 1674345338 || !(text21 == "Friends"))
										{
											continue;
										}
										goto IL_0693;
									}
									if (text21 == "Location")
									{
										text17 = array[l];
									}
									continue;
								}
								if (!(text21 == "Email recover"))
								{
									continue;
								}
							}
							else
							{
								if (num != 1802569846)
								{
									if (num != 2152741479u)
									{
										if (num == 2249983736u && text21 == "2FA")
										{
											text8 = array[l];
										}
										continue;
									}
									if (!(text21 == "Pass mail khôi phục"))
									{
										continue;
									}
									goto IL_0658;
								}
								if (!(text21 == "Mail khôi phục"))
								{
									continue;
								}
							}
							text14 = array[l];
							continue;
						}
						if (num <= 3444637862u)
						{
							if (num <= 3183131359u)
							{
								if (num != 2589850865u)
								{
									if (num != 2958674405u)
									{
										if (num == 3183131359u && text21 == "Cookie")
										{
											text5 = array[l];
										}
										continue;
									}
									if (!(text21 == "Ngày tạo"))
									{
										continue;
									}
									goto IL_0625;
								}
								if (!(text21 == "Ngày sinh"))
								{
									continue;
								}
							}
							else
							{
								if (num == 3209957741u)
								{
									if (text21 == "Uid")
									{
										text2 = array[l];
									}
									continue;
								}
								if (num != 3243292492u)
								{
									if (num == 3444637862u && text21 == "Refresh_token")
									{
										text18 = array[l];
									}
									continue;
								}
								if (!(text21 == "Birthday"))
								{
									continue;
								}
							}
							text11 = array[l];
							continue;
						}
						if (num <= 3646757383u)
						{
							if (num != 3578917853u)
							{
								switch (num)
								{
								case 3646757383u:
									if (text21 == "Useragent")
									{
										text9 = array[l];
									}
									break;
								case 3611366992u:
									if (text21 == "Pass Email")
									{
										text7 = array[l].Replace("'", "''");
									}
									break;
								}
								continue;
							}
							if (!(text21 == "Date created"))
							{
								continue;
							}
							goto IL_0625;
						}
						if (num != 3763899592u)
						{
							if (num != 3797654840u)
							{
								if (num != 4067830019u || !(text21 == "Pass mail recover"))
								{
									continue;
								}
								goto IL_0658;
							}
							if (text21 == "Pass")
							{
								text3 = array[l].Replace("'", "''");
							}
							continue;
						}
						if (!(text21 == "Bạn bè"))
						{
							continue;
						}
						goto IL_0693;
						IL_0625:
						text13 = array[l];
						continue;
						IL_0693:
						text12 = array[l];
						continue;
						IL_0658:
						text15 = array[l];
					}
					list_1.Add(text2 + "|" + text3 + "|" + text4 + "|" + text5 + "|" + text6 + "|" + text7 + "|" + text8 + "|" + text9 + "|" + text10 + "|" + text11 + "|" + text12 + "|" + text13 + "|" + text14 + "|" + text15 + "|" + text16 + "|" + text17 + "|" + text18 + "|" + text19);
				}
				catch
				{
					method_2(C71AA582);
				}
			}
			List<string> list_0 = new List<string>();
			list_2 = new List<Thread>();
			new Thread((ThreadStart)delegate
			{
				try
				{
					btnAdd.Invoke((MethodInvoker)delegate
					{
						btnAdd.Enabled = false;
					});
					D88B0796(GClass18.EB2AF72C("Chuẩn bị thêm tài khoản..."), lblStatus);
					if (D8B7041A)
					{
						int num2 = 0;
						while (num2 < list_1.Count)
						{
							if (list_2.Count < D33273AA)
							{
								int int_0 = num2++;
								D88B0796($"Check info {int_0 + 1}/{list_1.Count}...", lblStatus);
								Thread thread = new Thread((ThreadStart)delegate
								{
									try
									{
										string text24 = list_1[int_0];
										if (text24 != "")
										{
											string text25 = A8AC6A88(string_0, text24, D8B7041A);
											if (text25 != "")
											{
												lock (list_0)
												{
													list_0.Add(text25);
												}
											}
										}
									}
									catch (Exception)
									{
									}
								});
								list_2.Add(thread);
								thread.Start();
							}
							else
							{
								for (int m = 0; m < list_2.Count; m++)
								{
									if (!list_2[m].IsAlive)
									{
										list_2.RemoveAt(m--);
									}
								}
							}
						}
						for (int n = 0; n < list_2.Count; n++)
						{
							list_2[n].Join();
						}
					}
					else
					{
						for (int num3 = 0; num3 < list_1.Count; num3++)
						{
							try
							{
								string text22 = list_1[num3];
								if (text22 != "")
								{
									string text23 = A8AC6A88(string_0, text22, D8B7041A);
									if (text23 != "")
									{
										list_0.Add(text23);
									}
								}
							}
							catch
							{
							}
						}
					}
					D88B0796(GClass18.EB2AF72C("Đang thêm tài khoản..."), lblStatus);
					if (list_0.Count >= 0)
					{
						list_0 = C68154AC.C3B4E7A8(list_0);
						for (int num4 = 0; num4 < list_0.Count; num4++)
						{
							method_2(B327FD22, Class52.D9990236(list_0[num4]));
						}
					}
					D88B0796((Convert.ToInt32(lblTotal.Text) - Convert.ToInt32(B327FD22.Text)).ToString() ?? "", C71AA582);
					btnAdd.smethod_1();
					D88B0796(GClass18.EB2AF72C("Thêm tài khoản thành công!"), lblStatus);
					GClass24.A83252B5("Thêm tài khoản thành công!");
					B0AC8209 = true;
					FE3EA5A7 = Convert.ToInt32(string_0);
				}
				catch (Exception exception_2)
				{
					GClass6.smethod_56(null, exception_2, "AddAccount");
				}
			}).Start();
		}
		catch (Exception exception_)
		{
			GClass24.A83252B5("Đa\u0303 co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			GClass6.smethod_56(null, exception_, "AddAccount");
		}
	}

	private string A8AC6A88(string string_0, string string_1, bool D2B3A80D)
	{
		try
		{
			string[] array = string_1.Split('|');
			string text = array[0];
			string string_2 = array[1];
			string string_3 = array[2];
			string text2 = array[3];
			string string_4 = array[4];
			string string_5 = array[5];
			string string_6 = array[6];
			string string_7 = array[7];
			string string_8 = array[8];
			string string_9 = array[9];
			string string_10 = array[10];
			string d0212E9B = array[11];
			string string_11 = array[12];
			string b9BFD = array[13];
			string string_12 = "";
			string e8BF1A = "";
			string string_13 = "";
			string string_14 = "unknow";
			string string_15 = array[14];
			string string_16 = array[15];
			string cEBD = (array[16] + "|" + array[17]).Trim('|');
			if (text == "")
			{
				text = Regex.Match(text2, "c_user=(\\d+)").Groups[1].Value;
			}
			if (D2B3A80D && text != "")
			{
				string text3 = ADBF772A.smethod_6(text);
				if (text3.StartsWith("0|"))
				{
					if (ADBF772A.smethod_5(text).StartsWith("0|"))
					{
						string_14 = "Die";
					}
				}
				else if (text3.StartsWith("1|"))
				{
					string[] array2 = text3.Split('|');
					string_12 = array2[1];
					string_10 = array2[2];
					d0212E9B = array2[3];
					string_14 = "Live";
				}
			}
			return C68154AC.smethod_8(text, string_2, string_3, text2, string_4, string_12, string_10, e8BF1A, string_9, string_13, string_14, string_6, string_0, string_5, string_7, string_8, d0212E9B, string_11, b9BFD, string_15, string_16, cEBD);
		}
		catch (Exception)
		{
		}
		return "";
	}

	private void D88B0796(string string_0, Label label_0)
	{
		label_0.Invoke((MethodInvoker)delegate
		{
			Application.DoEvents();
			label_0.Text = string_0;
		});
	}

	[DllImport("System", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern IntPtr GetFormatInput(byte[] DDBF361E);

	public static string smethod_0(string string_0)
	{
		string text = GClass6.ParseData(GetFormatInput(GClass6.C2Go(string_0)));
		if (E638E032.A1B75A85() == "VN")
		{
			text = text.Replace("Email recover", "Mail khôi phục");
		}
		return text;
	}

	private void txbAccount_TextChanged(object sender, EventArgs e)
	{
		try
		{
			List<string> list = txbAccount.Lines.ToList();
			list = GClass6.smethod_31(list);
			lblTotal.Text = list.Count.ToString();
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
				list3 = smethod_0(string_).Split('|').ToList();
				if (list2.Count == 0)
				{
					list2 = new List<string>(list3);
				}
				else
				{
					Math.Min(list2.Count, list3.Count);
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
			A199FF07(list2);
		}
		catch
		{
		}
	}

	private void A199FF07(List<string> list_4)
	{
		string item = string.Join("|", list_4);
		if (list_3.Contains(item))
		{
			cbbDinhDangNhap.Text = item;
			return;
		}
		cbbDinhDangNhap.SelectedIndex = cbbDinhDangNhap.Items.Count - 1;
		int num = ((list_4.Count < list_0.Count) ? list_4.Count : list_0.Count);
		for (int i = 0; i < num; i++)
		{
			list_0[i].Text = list_4[i];
		}
		for (int j = num; j < list_0.Count; j++)
		{
			list_0[j].Text = "";
		}
	}

	private void method_2(Label label_0, int D1835ABA = -1)
	{
		if (D1835ABA == -1)
		{
			label_0.Invoke((MethodInvoker)delegate
			{
				Application.DoEvents();
				label_0.Text = (Convert.ToInt32(label_0.Text) + ((D1835ABA == -1) ? 1 : D1835ABA)).ToString();
			});
		}
		else
		{
			label_0.Invoke((MethodInvoker)delegate
			{
				Application.DoEvents();
				label_0.Text = (Convert.ToInt32(label_0.Text) + D1835ABA).ToString();
			});
		}
	}

	private void cbbDinhDangNhap_SelectedIndexChanged(object sender, EventArgs e)
	{
		EA098A02.Visible = cbbDinhDangNhap.SelectedIndex == cbbDinhDangNhap.Items.Count - 1;
		if (EA098A02.Visible)
		{
			method_6();
		}
	}

	private void D608A125_Click(object sender, EventArgs e)
	{
		fAddFile form_ = new fAddFile();
		GClass6.smethod_29(form_);
		if (fAddFile.C985C38E)
		{
			method_1();
			cbbThuMuc.SelectedIndex = cbbThuMuc.Items.Count - 1;
			bool_0 = true;
		}
	}

	private bool method_3()
	{
		return false;
	}

	private void CD3CB412(object sender, EventArgs e)
	{
		if (method_3())
		{
			GClass24.A83252B5("Tu\u0300y cho\u0323n na\u0300y đa\u0303 tô\u0300n ta\u0323i, vui lo\u0300ng cho\u0323n tu\u0300y cho\u0323n kha\u0301c!", 3);
			(sender as ComboBox).SelectedIndex = -1;
		}
	}

	private void cbbThuMuc_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void button2_Click(object sender, EventArgs e)
	{
		method_4();
	}

	private void FE049532_Click(object sender, EventArgs e)
	{
		method_5();
	}

	private void method_4()
	{
		try
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				list_0[i].SelectedIndex = -1;
			}
		}
		catch
		{
		}
	}

	private void method_5()
	{
		try
		{
			string text = "";
			for (int i = 0; i < list_0.Count; i++)
			{
				text = text + list_0[i].SelectedIndex + "|";
			}
			text = text.TrimEnd('|');
			GClass21.smethod_0("configFormat").method_6("pasteFormat", text);
			GClass21.smethod_0("configFormat").method_9();
		}
		catch
		{
		}
	}

	private void method_6()
	{
		try
		{
			string text = GClass21.smethod_0("configFormat").method_1("pasteFormat");
			if (text != "")
			{
				for (int i = 0; i < list_0.Count; i++)
				{
					list_0[i].SelectedIndex = Convert.ToInt32(text.Split('|')[i]);
				}
			}
		}
		catch
		{
		}
	}

	private void AddFileAccount_Click(object sender, EventArgs e)
	{
		fImportAccountFormatInput fImportAccountFormatInput2 = new fImportAccountFormatInput();
		GClass6.smethod_29(fImportAccountFormatInput2);
		string text = fImportAccountFormatInput2.string_0.Trim();
		if (text != "" && !list_3.Contains(text))
		{
			list_3.Add(text);
			File.WriteAllLines(F4BB9489, list_3);
			method_7();
			cbbDinhDangNhap.SelectedIndex = cbbDinhDangNhap.Items.Count - 2;
		}
	}

	private void metroButton1_Click(object sender, EventArgs e)
	{
		int selectedIndex = cbbDinhDangNhap.SelectedIndex;
		if (selectedIndex == -1 || selectedIndex == cbbDinhDangNhap.Items.Count - 1)
		{
			GClass24.A83252B5("Không thể xóa định dạng này!", 3);
			return;
		}
		string text = cbbDinhDangNhap.Text;
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Ba\u0323n co\u0301 muô\u0301n xóa định dạng \"{0}\"?"), text)) == DialogResult.Yes)
		{
			list_3.Remove(text);
			File.WriteAllLines(F4BB9489, list_3);
			method_7();
			cbbDinhDangNhap.SelectedIndex = ((selectedIndex != 0 || cbbDinhDangNhap.Items.Count <= 0) ? (selectedIndex - 1) : 0);
		}
	}

	private void fImportAccount_Load(object sender, EventArgs e)
	{
		GClass6.FD97998B(F4BB9489);
		list_3 = File.ReadAllText(F4BB9489).Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
		if (list_3.Count == 0)
		{
			list_3 = new List<string> { "Uid|Pass|2FA", "Cookie", "Uid|Pass", "Uid|Pass|Token|Cookie", "Uid|Pass|Token|Cookie|Email|Pass Email", "Uid|Pass|Token|Cookie|Email|Pass Email|2FA" };
		}
		method_7();
	}

	private void method_7()
	{
		cbbDinhDangNhap.Items.Clear();
		for (int i = 0; i < list_3.Count; i++)
		{
			cbbDinhDangNhap.Items.Add(list_3[i]);
		}
		cbbDinhDangNhap.Items.Add("Other...");
		cbbDinhDangNhap.SelectedIndex = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fImportAccount));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		B524CC20 = new System.Windows.Forms.Panel();
		D2BAE6B0 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		B5337004 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnAdd = new System.Windows.Forms.Button();
		btnCancel = new System.Windows.Forms.Button();
		B327FD22 = new System.Windows.Forms.Label();
		C71AA582 = new System.Windows.Forms.Label();
		lblTotal = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		EBA72123 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		lblStatus = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		cbbDinhDangNhap = new System.Windows.Forms.ComboBox();
		cbbDinhDang1 = new System.Windows.Forms.ComboBox();
		E591C737 = new System.Windows.Forms.Label();
		A1817A80 = new System.Windows.Forms.ComboBox();
		label10 = new System.Windows.Forms.Label();
		DF07DF8E = new System.Windows.Forms.ComboBox();
		label11 = new System.Windows.Forms.Label();
		cbbDinhDang4 = new System.Windows.Forms.ComboBox();
		label12 = new System.Windows.Forms.Label();
		cbbDinhDang5 = new System.Windows.Forms.ComboBox();
		BB21F79E = new System.Windows.Forms.Label();
		D9A9468C = new System.Windows.Forms.ComboBox();
		B127583B = new System.Windows.Forms.Label();
		cbbDinhDang7 = new System.Windows.Forms.ComboBox();
		C934E517 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		EA098A02 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		FE049532 = new System.Windows.Forms.Button();
		label19 = new System.Windows.Forms.Label();
		label18 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		cbbDinhDang10 = new System.Windows.Forms.ComboBox();
		label17 = new System.Windows.Forms.Label();
		D39BE88D = new System.Windows.Forms.ComboBox();
		E80F8CB1 = new System.Windows.Forms.ComboBox();
		D8AE9D08 = new System.Windows.Forms.ComboBox();
		C1B6C509 = new System.Windows.Forms.Label();
		cbbThuMuc = new System.Windows.Forms.ComboBox();
		D608A125 = new System.Windows.Forms.Button();
		txbAccount = new System.Windows.Forms.RichTextBox();
		metroButton1 = new System.Windows.Forms.Button();
		AddFileAccount = new System.Windows.Forms.Button();
		panel1 = new System.Windows.Forms.Panel();
		E01F181E = new System.Windows.Forms.CheckBox();
		bunifuCards1.SuspendLayout();
		B524CC20.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)D2BAE6B0).BeginInit();
		EA098A02.SuspendLayout();
		panel1.SuspendLayout();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(B524CC20);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(1142, 37);
		bunifuCards1.TabIndex = 11;
		B524CC20.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B524CC20.BackColor = System.Drawing.Color.White;
		B524CC20.Controls.Add(D2BAE6B0);
		B524CC20.Controls.Add(btnMinimize);
		B524CC20.Controls.Add(B5337004);
		B524CC20.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B524CC20.Location = new System.Drawing.Point(0, 3);
		B524CC20.Name = "pnlHeader";
		B524CC20.Size = new System.Drawing.Size(1142, 31);
		B524CC20.TabIndex = 9;
		D2BAE6B0.Cursor = System.Windows.Forms.Cursors.Default;
		D2BAE6B0.Image = B912121A.D7043492;
		D2BAE6B0.Location = new System.Drawing.Point(3, 2);
		D2BAE6B0.Name = "pictureBox1";
		D2BAE6B0.Size = new System.Drawing.Size(34, 27);
		D2BAE6B0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		D2BAE6B0.TabIndex = 76;
		D2BAE6B0.TabStop = false;
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(1110, 2);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnCancel_Click);
		B5337004.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B5337004.BackColor = System.Drawing.Color.Transparent;
		B5337004.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B5337004.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B5337004.ForeColor = System.Drawing.Color.Black;
		B5337004.Location = new System.Drawing.Point(0, 0);
		B5337004.Name = "bunifuCustomLabel1";
		B5337004.Size = new System.Drawing.Size(1104, 31);
		B5337004.TabIndex = 12;
		B5337004.Text = "Nhập Tài Khoản";
		B5337004.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(459, 480);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(107, 31);
		btnAdd.TabIndex = 13;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(AA24241B);
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(573, 480);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(107, 31);
		btnCancel.TabIndex = 14;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		B327FD22.AutoSize = true;
		B327FD22.BackColor = System.Drawing.SystemColors.Control;
		B327FD22.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B327FD22.ForeColor = System.Drawing.Color.FromArgb(53, 120, 229);
		B327FD22.Location = new System.Drawing.Point(106, 51);
		B327FD22.Name = "lblSuccess";
		B327FD22.Size = new System.Drawing.Size(19, 19);
		B327FD22.TabIndex = 23;
		B327FD22.Text = "0";
		C71AA582.AutoSize = true;
		C71AA582.BackColor = System.Drawing.SystemColors.Control;
		C71AA582.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C71AA582.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		C71AA582.Location = new System.Drawing.Point(528, 51);
		C71AA582.Name = "lblError";
		C71AA582.Size = new System.Drawing.Size(19, 19);
		C71AA582.TabIndex = 24;
		C71AA582.Text = "0";
		lblTotal.AutoSize = true;
		lblTotal.BackColor = System.Drawing.SystemColors.Control;
		lblTotal.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTotal.ForeColor = System.Drawing.Color.Teal;
		lblTotal.Location = new System.Drawing.Point(910, 51);
		lblTotal.Name = "lblTotal";
		lblTotal.Size = new System.Drawing.Size(19, 19);
		lblTotal.TabIndex = 26;
		lblTotal.Text = "0";
		label3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label3.Location = new System.Drawing.Point(22, 53);
		label3.Name = "label3";
		label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
		label3.Size = new System.Drawing.Size(87, 16);
		label3.TabIndex = 34;
		label3.Text = "Tha\u0300nh công:";
		label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		EBA72123.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		EBA72123.Location = new System.Drawing.Point(480, 53);
		EBA72123.Name = "label4";
		EBA72123.RightToLeft = System.Windows.Forms.RightToLeft.No;
		EBA72123.Size = new System.Drawing.Size(52, 16);
		EBA72123.TabIndex = 35;
		EBA72123.Text = "Lỗi:";
		EBA72123.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label7.Location = new System.Drawing.Point(851, 53);
		label7.Name = "label7";
		label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
		label7.Size = new System.Drawing.Size(63, 16);
		label7.TabIndex = 38;
		label7.Text = "Tô\u0309ng sô\u0301:";
		label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		lblStatus.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatus.Location = new System.Drawing.Point(12, 86);
		lblStatus.Name = "lblStatus";
		lblStatus.Size = new System.Drawing.Size(1023, 28);
		lblStatus.TabIndex = 27;
		lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label8.AutoSize = true;
		label8.Location = new System.Drawing.Point(12, 397);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(102, 16);
		label8.TabIndex = 39;
		label8.Text = "Định dạng nhập:";
		cbbDinhDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDangNhap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDangNhap.FormattingEnabled = true;
		cbbDinhDangNhap.Items.AddRange(new object[7] { "Uid|Pass|2FA", "Cookie", "Uid|Pass", "Uid|Pass|Token|Cookie", "Uid|Pass|Token|Cookie|Email|Pass Email", "Uid|Pass|Token|Cookie|Email|Pass Email|2FA", "Other..." });
		cbbDinhDangNhap.Location = new System.Drawing.Point(115, 394);
		cbbDinhDangNhap.Name = "cbbDinhDangNhap";
		cbbDinhDangNhap.Size = new System.Drawing.Size(269, 24);
		cbbDinhDangNhap.TabIndex = 40;
		cbbDinhDangNhap.SelectedIndexChanged += new System.EventHandler(cbbDinhDangNhap_SelectedIndexChanged);
		cbbDinhDang1.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang1.DropDownWidth = 100;
		cbbDinhDang1.FormattingEnabled = true;
		cbbDinhDang1.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang1.Location = new System.Drawing.Point(3, 3);
		cbbDinhDang1.Name = "cbbDinhDang1";
		cbbDinhDang1.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang1.TabIndex = 40;
		cbbDinhDang1.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		E591C737.AutoSize = true;
		E591C737.Font = new System.Drawing.Font("Tahoma", 12f);
		E591C737.Location = new System.Drawing.Point(81, 3);
		E591C737.Name = "label9";
		E591C737.Size = new System.Drawing.Size(15, 19);
		E591C737.TabIndex = 41;
		E591C737.Text = "|";
		A1817A80.Cursor = System.Windows.Forms.Cursors.Hand;
		A1817A80.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A1817A80.DropDownWidth = 100;
		A1817A80.FormattingEnabled = true;
		A1817A80.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		A1817A80.Location = new System.Drawing.Point(96, 3);
		A1817A80.Name = "cbbDinhDang2";
		A1817A80.Size = new System.Drawing.Size(78, 24);
		A1817A80.TabIndex = 40;
		A1817A80.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		label10.AutoSize = true;
		label10.Font = new System.Drawing.Font("Tahoma", 12f);
		label10.Location = new System.Drawing.Point(174, 3);
		label10.Name = "label10";
		label10.Size = new System.Drawing.Size(15, 19);
		label10.TabIndex = 41;
		label10.Text = "|";
		DF07DF8E.Cursor = System.Windows.Forms.Cursors.Hand;
		DF07DF8E.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		DF07DF8E.DropDownWidth = 100;
		DF07DF8E.FormattingEnabled = true;
		DF07DF8E.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		DF07DF8E.Location = new System.Drawing.Point(189, 3);
		DF07DF8E.Name = "cbbDinhDang3";
		DF07DF8E.Size = new System.Drawing.Size(78, 24);
		DF07DF8E.TabIndex = 40;
		DF07DF8E.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Tahoma", 12f);
		label11.Location = new System.Drawing.Point(267, 3);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(15, 19);
		label11.TabIndex = 41;
		label11.Text = "|";
		cbbDinhDang4.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang4.DropDownWidth = 100;
		cbbDinhDang4.FormattingEnabled = true;
		cbbDinhDang4.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang4.Location = new System.Drawing.Point(282, 3);
		cbbDinhDang4.Name = "cbbDinhDang4";
		cbbDinhDang4.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang4.TabIndex = 40;
		cbbDinhDang4.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		label12.AutoSize = true;
		label12.Font = new System.Drawing.Font("Tahoma", 12f);
		label12.Location = new System.Drawing.Point(360, 3);
		label12.Name = "label12";
		label12.Size = new System.Drawing.Size(15, 19);
		label12.TabIndex = 41;
		label12.Text = "|";
		cbbDinhDang5.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang5.DropDownWidth = 100;
		cbbDinhDang5.FormattingEnabled = true;
		cbbDinhDang5.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang5.Location = new System.Drawing.Point(375, 3);
		cbbDinhDang5.Name = "cbbDinhDang5";
		cbbDinhDang5.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang5.TabIndex = 40;
		cbbDinhDang5.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		BB21F79E.AutoSize = true;
		BB21F79E.Font = new System.Drawing.Font("Tahoma", 12f);
		BB21F79E.Location = new System.Drawing.Point(453, 3);
		BB21F79E.Name = "label13";
		BB21F79E.Size = new System.Drawing.Size(15, 19);
		BB21F79E.TabIndex = 41;
		BB21F79E.Text = "|";
		D9A9468C.Cursor = System.Windows.Forms.Cursors.Hand;
		D9A9468C.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D9A9468C.DropDownWidth = 100;
		D9A9468C.FormattingEnabled = true;
		D9A9468C.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		D9A9468C.Location = new System.Drawing.Point(468, 3);
		D9A9468C.Name = "cbbDinhDang6";
		D9A9468C.Size = new System.Drawing.Size(78, 24);
		D9A9468C.TabIndex = 40;
		D9A9468C.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		B127583B.AutoSize = true;
		B127583B.Font = new System.Drawing.Font("Tahoma", 12f);
		B127583B.Location = new System.Drawing.Point(546, 3);
		B127583B.Name = "label14";
		B127583B.Size = new System.Drawing.Size(15, 19);
		B127583B.TabIndex = 41;
		B127583B.Text = "|";
		cbbDinhDang7.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang7.DropDownWidth = 100;
		cbbDinhDang7.FormattingEnabled = true;
		cbbDinhDang7.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang7.Location = new System.Drawing.Point(561, 3);
		cbbDinhDang7.Name = "cbbDinhDang7";
		cbbDinhDang7.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang7.TabIndex = 40;
		cbbDinhDang7.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		C934E517.Fixed = true;
		C934E517.Horizontal = true;
		C934E517.TargetControl = B5337004;
		C934E517.Vertical = true;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B524CC20;
		bunifuDragControl_0.Vertical = true;
		EA098A02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		EA098A02.Controls.Add(button2);
		EA098A02.Controls.Add(FE049532);
		EA098A02.Controls.Add(cbbDinhDang1);
		EA098A02.Controls.Add(A1817A80);
		EA098A02.Controls.Add(DF07DF8E);
		EA098A02.Controls.Add(cbbDinhDang4);
		EA098A02.Controls.Add(label19);
		EA098A02.Controls.Add(label18);
		EA098A02.Controls.Add(B127583B);
		EA098A02.Controls.Add(cbbDinhDang5);
		EA098A02.Controls.Add(label1);
		EA098A02.Controls.Add(cbbDinhDang10);
		EA098A02.Controls.Add(label17);
		EA098A02.Controls.Add(D39BE88D);
		EA098A02.Controls.Add(BB21F79E);
		EA098A02.Controls.Add(E80F8CB1);
		EA098A02.Controls.Add(D9A9468C);
		EA098A02.Controls.Add(D8AE9D08);
		EA098A02.Controls.Add(label12);
		EA098A02.Controls.Add(cbbDinhDang7);
		EA098A02.Controls.Add(label11);
		EA098A02.Controls.Add(E591C737);
		EA098A02.Controls.Add(label10);
		EA098A02.Location = new System.Drawing.Point(115, 420);
		EA098A02.Name = "plDinhDangNhap";
		EA098A02.Size = new System.Drawing.Size(1016, 32);
		EA098A02.TabIndex = 46;
		button2.BackColor = System.Drawing.Color.DarkOrange;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Location = new System.Drawing.Point(379, 35);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(121, 29);
		button2.TabIndex = 43;
		button2.Text = "Reset định dạng";
		button2.UseVisualStyleBackColor = false;
		button2.Click += new System.EventHandler(button2_Click);
		FE049532.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		FE049532.Cursor = System.Windows.Forms.Cursors.Hand;
		FE049532.FlatAppearance.BorderSize = 0;
		FE049532.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FE049532.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		FE049532.ForeColor = System.Drawing.Color.White;
		FE049532.Location = new System.Drawing.Point(516, 35);
		FE049532.Name = "button3";
		FE049532.Size = new System.Drawing.Size(120, 29);
		FE049532.TabIndex = 42;
		FE049532.Text = "Lưu định dạng";
		FE049532.UseVisualStyleBackColor = false;
		FE049532.Click += new System.EventHandler(FE049532_Click);
		label19.AutoSize = true;
		label19.Font = new System.Drawing.Font("Tahoma", 12f);
		label19.Location = new System.Drawing.Point(919, 3);
		label19.Name = "label19";
		label19.Size = new System.Drawing.Size(15, 19);
		label19.TabIndex = 41;
		label19.Text = "|";
		label18.AutoSize = true;
		label18.Font = new System.Drawing.Font("Tahoma", 12f);
		label18.Location = new System.Drawing.Point(732, 3);
		label18.Name = "label18";
		label18.Size = new System.Drawing.Size(15, 19);
		label18.TabIndex = 41;
		label18.Text = "|";
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 12f);
		label1.Location = new System.Drawing.Point(826, 5);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(15, 19);
		label1.TabIndex = 41;
		label1.Text = "|";
		cbbDinhDang10.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbDinhDang10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbDinhDang10.DropDownWidth = 100;
		cbbDinhDang10.FormattingEnabled = true;
		cbbDinhDang10.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		cbbDinhDang10.Location = new System.Drawing.Point(841, 3);
		cbbDinhDang10.Name = "cbbDinhDang10";
		cbbDinhDang10.Size = new System.Drawing.Size(78, 24);
		cbbDinhDang10.TabIndex = 40;
		cbbDinhDang10.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		label17.AutoSize = true;
		label17.Font = new System.Drawing.Font("Tahoma", 12f);
		label17.Location = new System.Drawing.Point(639, 3);
		label17.Name = "label17";
		label17.Size = new System.Drawing.Size(15, 19);
		label17.TabIndex = 41;
		label17.Text = "|";
		D39BE88D.Cursor = System.Windows.Forms.Cursors.Hand;
		D39BE88D.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D39BE88D.DropDownWidth = 100;
		D39BE88D.FormattingEnabled = true;
		D39BE88D.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		D39BE88D.Location = new System.Drawing.Point(654, 3);
		D39BE88D.Name = "cbbDinhDang8";
		D39BE88D.Size = new System.Drawing.Size(78, 24);
		D39BE88D.TabIndex = 40;
		D39BE88D.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		E80F8CB1.Cursor = System.Windows.Forms.Cursors.Hand;
		E80F8CB1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		E80F8CB1.DropDownWidth = 100;
		E80F8CB1.FormattingEnabled = true;
		E80F8CB1.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		E80F8CB1.Location = new System.Drawing.Point(934, 3);
		E80F8CB1.Name = "cbbDinhDang11";
		E80F8CB1.Size = new System.Drawing.Size(78, 24);
		E80F8CB1.TabIndex = 40;
		E80F8CB1.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		D8AE9D08.Cursor = System.Windows.Forms.Cursors.Hand;
		D8AE9D08.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		D8AE9D08.DropDownWidth = 100;
		D8AE9D08.FormattingEnabled = true;
		D8AE9D08.Items.AddRange(new object[13]
		{
			"Uid", "Pass", "Token", "Cookie", "Email", "Pass Email", "2FA", "Useragent", "Proxy", "Birthday",
			"Bạn bè", "Ngày tạo", "Mail khôi phục"
		});
		D8AE9D08.Location = new System.Drawing.Point(747, 3);
		D8AE9D08.Name = "cbbDinhDang9";
		D8AE9D08.Size = new System.Drawing.Size(78, 24);
		D8AE9D08.TabIndex = 40;
		D8AE9D08.SelectedIndexChanged += new System.EventHandler(CD3CB412);
		C1B6C509.AutoSize = true;
		C1B6C509.Location = new System.Drawing.Point(12, 368);
		C1B6C509.Name = "label16";
		C1B6C509.Size = new System.Drawing.Size(92, 16);
		C1B6C509.TabIndex = 39;
		C1B6C509.Text = "Cho\u0323n thư mu\u0323c:";
		cbbThuMuc.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbThuMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbThuMuc.DropDownWidth = 269;
		cbbThuMuc.FormattingEnabled = true;
		cbbThuMuc.Location = new System.Drawing.Point(115, 365);
		cbbThuMuc.Name = "cbbThuMuc";
		cbbThuMuc.Size = new System.Drawing.Size(268, 24);
		cbbThuMuc.TabIndex = 40;
		cbbThuMuc.SelectedIndexChanged += new System.EventHandler(cbbThuMuc_SelectedIndexChanged);
		D608A125.Cursor = System.Windows.Forms.Cursors.Hand;
		D608A125.Location = new System.Drawing.Point(389, 364);
		D608A125.Name = "button1";
		D608A125.Size = new System.Drawing.Size(58, 26);
		D608A125.TabIndex = 45;
		D608A125.Text = "Thêm";
		D608A125.UseVisualStyleBackColor = true;
		D608A125.Click += new System.EventHandler(D608A125_Click);
		txbAccount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txbAccount.Location = new System.Drawing.Point(13, 120);
		txbAccount.Name = "txbAccount";
		txbAccount.Size = new System.Drawing.Size(1118, 238);
		txbAccount.TabIndex = 48;
		txbAccount.Text = "";
		txbAccount.WordWrap = false;
		txbAccount.TextChanged += new System.EventHandler(txbAccount_TextChanged);
		metroButton1.BackgroundImage = B912121A.Bitmap_140;
		metroButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton1.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		metroButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		metroButton1.Location = new System.Drawing.Point(421, 393);
		metroButton1.Name = "metroButton1";
		metroButton1.Size = new System.Drawing.Size(25, 25);
		metroButton1.TabIndex = 50;
		metroButton1.Click += new System.EventHandler(metroButton1_Click);
		AddFileAccount.BackgroundImage = (System.Drawing.Image)resources.GetObject("AddFileAccount.BackgroundImage");
		AddFileAccount.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		AddFileAccount.Cursor = System.Windows.Forms.Cursors.Hand;
		AddFileAccount.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		AddFileAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AddFileAccount.Location = new System.Drawing.Point(390, 393);
		AddFileAccount.Name = "AddFileAccount";
		AddFileAccount.Size = new System.Drawing.Size(25, 25);
		AddFileAccount.TabIndex = 51;
		AddFileAccount.Click += new System.EventHandler(AddFileAccount_Click);
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(E01F181E);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(1143, 524);
		panel1.TabIndex = 52;
		E01F181E.AutoSize = true;
		E01F181E.Cursor = System.Windows.Forms.Cursors.Hand;
		E01F181E.Location = new System.Drawing.Point(12, 455);
		E01F181E.Name = "ckbCheckThongTin";
		E01F181E.Size = new System.Drawing.Size(255, 20);
		E01F181E.TabIndex = 0;
		E01F181E.Text = "Check thông tin (Tên, Bạn bè, Ngày tạo)";
		E01F181E.UseVisualStyleBackColor = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(1143, 524);
		base.Controls.Add(metroButton1);
		base.Controls.Add(AddFileAccount);
		base.Controls.Add(txbAccount);
		base.Controls.Add(EA098A02);
		base.Controls.Add(D608A125);
		base.Controls.Add(cbbThuMuc);
		base.Controls.Add(cbbDinhDangNhap);
		base.Controls.Add(C1B6C509);
		base.Controls.Add(label8);
		base.Controls.Add(label7);
		base.Controls.Add(EBA72123);
		base.Controls.Add(label3);
		base.Controls.Add(lblStatus);
		base.Controls.Add(lblTotal);
		base.Controls.Add(C71AA582);
		base.Controls.Add(B327FD22);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fImportAccount";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Nhập tài khoản";
		base.Load += new System.EventHandler(fImportAccount_Load);
		bunifuCards1.ResumeLayout(false);
		B524CC20.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)D2BAE6B0).EndInit();
		EA098A02.ResumeLayout(false);
		EA098A02.PerformLayout();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		ResumeLayout(false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void method_8()
	{
		btnAdd.Enabled = false;
	}
}
