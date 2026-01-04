using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using WindowsFormsControlLibrary1;

public class fTaiKhoanDaXoa : Form
{
	[CompilerGenerated]
	private sealed class Class45
	{
		internal fTaiKhoanDaXoa fTaiKhoanDaXoa_0;

		internal List<string> list_0;

		internal void method_0()
		{
			try
			{
				string text = "";
				for (int i = 0; i < fTaiKhoanDaXoa_0.dtgvAcc.RowCount; i++)
				{
					text = fTaiKhoanDaXoa_0.F4A83D1C(i, "cGhiChu");
					if (text != "")
					{
						string value = Regex.Match(text, "\\((.*?)\\)", RegexOptions.Singleline).Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						value = Regex.Match(text, "\\[(.*?)\\]").Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						if (text.StartsWith("282-") && text.Split('-').Length > 1)
						{
							text = text.Split('-')[0] + "-" + text.Split('-')[1];
						}
						if (text != "" && !list_0.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class46
	{
		internal fTaiKhoanDaXoa fTaiKhoanDaXoa_0;

		internal List<string> list_0;

		internal void method_0()
		{
			try
			{
				string text = "";
				string text2 = "";
				for (int i = 0; i < fTaiKhoanDaXoa_0.dtgvAcc.RowCount; i++)
				{
					text = fTaiKhoanDaXoa_0.F4A83D1C(i, "cStatus").Trim();
					if (text != "")
					{
						text2 = Regex.Match(text, "\\(IP: (.*?)\\)", RegexOptions.Singleline).Value;
						if (text2 != "")
						{
							text = text.Replace(text2, "").Trim();
						}
						text2 = Regex.Match(text, "\\[(.*?)\\]").Value;
						if (text2 != "")
						{
							text = text.Replace(text2, "").Trim();
						}
						if (text != "" && !list_0.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		internal void method_1()
		{
			try
			{
				string text = "";
				for (int i = 0; i < fTaiKhoanDaXoa_0.dtgvAcc.RowCount; i++)
				{
					text = fTaiKhoanDaXoa_0.F4A83D1C(i, "cInfo");
					if (!text.Equals("") && !list_0.Contains(text))
					{
						list_0.Add(text);
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class A93AB3A2
	{
		internal string string_0;

		internal fTaiKhoanDaXoa CBB7B027;

		internal void method_0()
		{
			try
			{
				if (string_0 == "start")
				{
					CBB7B027.plQuanLyThuMuc.Enabled = false;
					CBB7B027.FE9B6498();
				}
				else if (string_0 == "stop")
				{
					CBB7B027.plQuanLyThuMuc.Enabled = true;
					CBB7B027.method_11();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class47
	{
		internal fTaiKhoanDaXoa BAA9B589;

		internal int int_0;

		internal int int_1;

		internal int A7A31122;

		internal bool bool_0;

		internal void A3303BBB()
		{
			BAA9B589.method_13("start");
			int num = 0;
			while (num < BAA9B589.dtgvAcc.Rows.Count && !BAA9B589.bool_0)
			{
				if (Convert.ToBoolean(BAA9B589.dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < int_1)
					{
						D21FF213 CS_0024_003C_003E8__locals0 = new D21FF213
						{
							class47_0 = this
						};
						Interlocked.Increment(ref int_0);
						CS_0024_003C_003E8__locals0.EF98B4A7 = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_29(CS_0024_003C_003E8__locals0.EF98B4A7, GClass18.EB2AF72C("Đang kiểm tra..."));
							switch (CS_0024_003C_003E8__locals0.class47_0.A7A31122)
							{
							case 0:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_18(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 1:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.AD0B13B3(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 2:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_19(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 3:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_20(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 4:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_16(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 5:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.F39E660B(CS_0024_003C_003E8__locals0.EF98B4A7, CS_0024_003C_003E8__locals0.class47_0.bool_0);
								break;
							case 6:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.D799603C(CS_0024_003C_003E8__locals0.EF98B4A7, CS_0024_003C_003E8__locals0.class47_0.bool_0);
								break;
							case 7:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_17(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							case 8:
								CS_0024_003C_003E8__locals0.class47_0.BAA9B589.method_12(CS_0024_003C_003E8__locals0.EF98B4A7);
								break;
							}
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.class47_0.int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (int_0 > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			BAA9B589.method_13("stop");
		}
	}

	[CompilerGenerated]
	private sealed class D21FF213
	{
		internal int EF98B4A7;

		internal Class47 class47_0;

		internal void method_0()
		{
			class47_0.BAA9B589.method_29(EF98B4A7, GClass18.EB2AF72C("Đang kiểm tra..."));
			switch (class47_0.A7A31122)
			{
			case 0:
				class47_0.BAA9B589.method_18(EF98B4A7);
				break;
			case 1:
				class47_0.BAA9B589.AD0B13B3(EF98B4A7);
				break;
			case 2:
				class47_0.BAA9B589.method_19(EF98B4A7);
				break;
			case 3:
				class47_0.BAA9B589.method_20(EF98B4A7);
				break;
			case 4:
				class47_0.BAA9B589.method_16(EF98B4A7);
				break;
			case 5:
				class47_0.BAA9B589.F39E660B(EF98B4A7, class47_0.bool_0);
				break;
			case 6:
				class47_0.BAA9B589.D799603C(EF98B4A7, class47_0.bool_0);
				break;
			case 7:
				class47_0.BAA9B589.method_17(EF98B4A7);
				break;
			case 8:
				class47_0.BAA9B589.method_12(EF98B4A7);
				break;
			}
			Interlocked.Decrement(ref class47_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class E293A02C
	{
		internal fTaiKhoanDaXoa fTaiKhoanDaXoa_0;

		internal int int_0;

		internal int int_1;

		internal void C381B42E()
		{
			fTaiKhoanDaXoa_0.method_13("start");
			int num = 0;
			while (num < fTaiKhoanDaXoa_0.dtgvAcc.Rows.Count)
			{
				Application.DoEvents();
				if (fTaiKhoanDaXoa_0.bool_0)
				{
					break;
				}
				if (Convert.ToBoolean(fTaiKhoanDaXoa_0.dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < int_1)
					{
						D5362B9D CS_0024_003C_003E8__locals0 = new D5362B9D
						{
							e293A02C_0 = this
						};
						Interlocked.Increment(ref int_0);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.e293A02C_0.fTaiKhoanDaXoa_0.method_29(CS_0024_003C_003E8__locals0.int_0, GClass18.EB2AF72C("Đang kiểm tra..."));
							CS_0024_003C_003E8__locals0.e293A02C_0.fTaiKhoanDaXoa_0.method_23(CS_0024_003C_003E8__locals0.int_0);
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.e293A02C_0.int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (int_0 > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			fTaiKhoanDaXoa_0.method_13("stop");
		}
	}

	[CompilerGenerated]
	private sealed class D5362B9D
	{
		internal int int_0;

		internal E293A02C e293A02C_0;

		internal void method_0()
		{
			e293A02C_0.fTaiKhoanDaXoa_0.method_29(int_0, GClass18.EB2AF72C("Đang kiểm tra..."));
			e293A02C_0.fTaiKhoanDaXoa_0.method_23(int_0);
			Interlocked.Decrement(ref e293A02C_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class C9B42521
	{
		internal int int_0;

		internal int F70AB931;

		internal fTaiKhoanDaXoa D489C094;

		internal void method_0()
		{
			int num = 0;
			while (num < D489C094.dtgvAcc.Rows.Count)
			{
				if (Convert.ToBoolean(D489C094.dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < F70AB931)
					{
						Class48 CS_0024_003C_003E8__locals0 = new Class48
						{
							c9B42521_0 = this
						};
						Interlocked.Increment(ref int_0);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.c9B42521_0.D489C094.method_29(CS_0024_003C_003E8__locals0.int_0, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
							CS_0024_003C_003E8__locals0.c9B42521_0.D489C094.method_24(CS_0024_003C_003E8__locals0.int_0);
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.c9B42521_0.int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class48
	{
		internal int int_0;

		internal C9B42521 c9B42521_0;

		internal void CF13A181()
		{
			c9B42521_0.D489C094.method_29(int_0, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
			c9B42521_0.D489C094.method_24(int_0);
			Interlocked.Decrement(ref c9B42521_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class49
	{
		internal fTaiKhoanDaXoa B0A77828;

		internal int int_0;

		internal int int_1;

		internal string D6810BA4;

		internal void method_0()
		{
			int num = 0;
			while (num < B0A77828.dtgvAcc.RowCount)
			{
				if (Convert.ToBoolean(B0A77828.F4A83D1C(num, "cChose")))
				{
					if (int_0 < int_1)
					{
						A23B8982 CS_0024_003C_003E8__locals0 = new A23B8982
						{
							class49_0 = this
						};
						Interlocked.Increment(ref int_0);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.class49_0.B0A77828.method_29(CS_0024_003C_003E8__locals0.int_0, "Check profile...");
							CS_0024_003C_003E8__locals0.class49_0.B0A77828.B3939E82(CS_0024_003C_003E8__locals0.int_0, CS_0024_003C_003E8__locals0.class49_0.D6810BA4);
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.class49_0.int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class A23B8982
	{
		internal int int_0;

		internal Class49 class49_0;

		internal void DA834E0B()
		{
			class49_0.B0A77828.method_29(int_0, "Check profile...");
			class49_0.B0A77828.B3939E82(int_0, class49_0.D6810BA4);
			Interlocked.Decrement(ref class49_0.int_0);
		}
	}

	[CompilerGenerated]
	private sealed class F9A649AB
	{
		internal fTaiKhoanDaXoa AE98E6A8;

		internal int AF2CF893;

		internal int E7B9663C;

		internal void method_0()
		{
			AE98E6A8.method_13("start");
			int num = 0;
			while (num < AE98E6A8.dtgvAcc.Rows.Count)
			{
				Application.DoEvents();
				if (AE98E6A8.bool_0)
				{
					break;
				}
				if (Convert.ToBoolean(AE98E6A8.dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (AF2CF893 < E7B9663C)
					{
						Class50 CS_0024_003C_003E8__locals0 = new Class50
						{
							EF0E3511 = this
						};
						Interlocked.Increment(ref AF2CF893);
						CS_0024_003C_003E8__locals0.EF2DC8BC = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.EF0E3511.AE98E6A8.method_29(CS_0024_003C_003E8__locals0.EF2DC8BC, GClass18.EB2AF72C("Đang kiểm tra..."));
							CS_0024_003C_003E8__locals0.EF0E3511.AE98E6A8.method_25(CS_0024_003C_003E8__locals0.EF2DC8BC);
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.EF0E3511.AF2CF893);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (AF2CF893 > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			AE98E6A8.method_13("stop");
		}
	}

	[CompilerGenerated]
	private sealed class Class50
	{
		internal int EF2DC8BC;

		internal F9A649AB EF0E3511;

		internal void method_0()
		{
			EF0E3511.AE98E6A8.method_29(EF2DC8BC, GClass18.EB2AF72C("Đang kiểm tra..."));
			EF0E3511.AE98E6A8.method_25(EF2DC8BC);
			Interlocked.Decrement(ref EF0E3511.AF2CF893);
		}
	}

	[CompilerGenerated]
	private sealed class Class51
	{
		internal int B4A4F722;

		internal int EE30928E;

		internal fTaiKhoanDaXoa C1A45099;

		internal void E5BF5605()
		{
			int num = 0;
			while (num < C1A45099.dtgvAcc.Rows.Count)
			{
				if (Convert.ToBoolean(C1A45099.dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (B4A4F722 < EE30928E)
					{
						B33C0192 CS_0024_003C_003E8__locals0 = new B33C0192
						{
							class51_0 = this
						};
						Interlocked.Increment(ref B4A4F722);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							CS_0024_003C_003E8__locals0.class51_0.C1A45099.method_29(CS_0024_003C_003E8__locals0.int_0, GClass18.EB2AF72C("Đang xo\u0301a Cache Profile..."));
							CS_0024_003C_003E8__locals0.class51_0.C1A45099.method_28(CS_0024_003C_003E8__locals0.int_0);
							Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.class51_0.B4A4F722);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class B33C0192
	{
		internal int int_0;

		internal Class51 class51_0;

		internal void A71094B0()
		{
			class51_0.C1A45099.method_29(int_0, GClass18.EB2AF72C("Đang xo\u0301a Cache Profile..."));
			class51_0.C1A45099.method_28(int_0);
			Interlocked.Decrement(ref class51_0.B4A4F722);
		}
	}

	internal bool bool_0;

	internal int EE1A50AC = 0;

	internal object object_0 = new object();

	internal int int_0 = -1;

	internal bool D60087B6 = true;

	internal object object_1 = new object();

	internal int int_1 = -1;

	internal bool bool_1 = true;

	internal bool bool_2 = false;

	internal bool E49A1E09 = false;

	internal int E21A7118 = 0;

	internal IContainer icontainer_0 = null;

	internal static string DEBAAC14 = "";

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuCards C7825BB4;

	internal Panel pnlHeader;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal Button A20EBA84;

	internal Button btnClose;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal MenuStrip C7AE6699;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ContextMenuStrip ctmsAcc;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem BD81720E;

	internal ToolStripMenuItem copyToolStripMenuItem;

	internal ToolStripMenuItem tokenToolStripMenuItem;

	internal ToolStripMenuItem cookieToolStripMenuItem;

	internal ToolStripMenuItem uidPassToolStripMenuItem;

	internal ToolStripMenuItem uidPassTokenCookieToolStripMenuItem;

	internal ToolStripMenuItem checkCookieToolStripMenuItem;

	internal ToolStripMenuItem E4B83A36;

	internal ToolStripMenuItem D828E62A;

	internal ToolStripMenuItem passToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal ToolStripMenuItem toolStripMenuItem_3;

	internal ToolStripMenuItem toolStripMenuItem_4;

	internal ToolStripMenuItem mnuChucNang;

	internal ToolStripMenuItem mailPassMailToolStripMenuItem;

	internal ToolStripMenuItem D88739B9;

	internal ToolStripMenuItem ED9EB421;

	internal ToolStripMenuItem toolStripMenuItem_5;

	internal ToolStripMenuItem toolStripMenuItem_6;

	internal ToolStripMenuItem mailToolStripMenuItem;

	internal ToolStripMenuItem B9BDFBA7;

	internal ToolStripMenuItem C43BECBD;

	internal ToolStripMenuItem A484C492;

	internal ToolStripMenuItem fAToolStripMenuItem;

	internal ToolStripMenuItem A980A214;

	internal ToolStripMenuItem locTrungToolStripMenuItem;

	internal ToolStripMenuItem uidPass2FaToolStripMenuItem;

	internal BunifuDragControl AEB26831;

	internal ToolTip toolTip_0;

	internal ToolStripMenuItem E71E1610;

	internal ToolStripMenuItem toolStripMenuItem_7;

	internal ToolStripMenuItem donDepProfileToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_8;

	internal ToolStripMenuItem B3097589;

	internal ToolStripMenuItem proxyToolStripMenuItem1;

	internal ToolStripMenuItem toolStripMenuItem_9;

	internal ToolStripMenuItem uidToolStripMenuItem;

	internal ToolStripMenuItem checkAvatarToolStripMenuItem;

	internal ToolStripMenuItem checkProxyToolStripMenuItem;

	internal ToolStripMenuItem checkProfileToolStripMenuItem1;

	internal ToolStripMenuItem E80B998C;

	internal ToolStripMenuItem D39C843C;

	internal ToolStripMenuItem FAB154AA;

	internal ToolStripMenuItem toolStripMenuItem_10;

	internal ToolStripMenuItem ADB0FC80;

	internal ToolStripMenuItem checkHotmailToolStripMenuItem;

	internal ToolStripMenuItem checkProxyToolStripMenuItem1;

	internal ToolStripMenuItem lToolStripMenuItem;

	internal ToolStripMenuItem E3B3D008;

	internal ToolStripMenuItem toolStripMenuItem_11;

	internal ToolStripMenuItem emailPassMailMailKpToolStripMenuItem;

	internal StatusStrip C882F7BB;

	internal ToolStripStatusLabel toolStripStatusLabel4;

	internal ToolStripStatusLabel lblCountHighline;

	internal ToolStripStatusLabel toolStripStatusLabel5;

	internal ToolStripStatusLabel lblCountSelect;

	internal ToolStripStatusLabel toolStripStatusLabel7;

	internal ToolStripStatusLabel C2BC041B;

	internal Panel panel2;

	internal Button FA1CBB87;

	internal ComboBox cbbSearch;

	internal BunifuCustomTextbox txbSearch;

	internal Panel plQuanLyThuMuc;

	internal Label label1;

	internal Label label2;

	internal ComboBox cbbThuMuc;

	internal ComboBox cbbTinhTrang;

	internal Panel panel1;

	internal StatusStrip statusStrip1;

	internal DataGridView dtgvAcc;

	internal ToolStripMenuItem EE0B37A3;

	internal ToolStripMenuItem toolStripMenuItem_12;

	internal ToolStripMenuItem toolStripMenuItem_13;

	internal ToolStripMenuItem D21E843A;

	internal ToolStripMenuItem D4055D36;

	internal ToolStripMenuItem getTokenEAAAAUBToolStripMenuItem;

	internal ToolStripMenuItem toolStripMenuItem_14;

	internal ToolStripMenuItem CBB156BF;

	internal ToolStripMenuItem toolStripMenuItem_15;

	internal ToolStripMenuItem toolStripMenuItem_16;

	internal Button E7BF120D;

	internal Button B393CA02;

	internal Button E10D1E3D;

	internal ToolStripMenuItem E09B2735;

	internal ToolStripMenuItem A3AA6989;

	internal ToolStripMenuItem B9B48F3C;

	internal ToolStripMenuItem CE014D94;

	internal DataGridViewCheckBoxColumn cChose;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn cId;

	internal DataGridViewTextBoxColumn FDAEB209;

	internal DataGridViewTextBoxColumn cToken;

	internal DataGridViewTextBoxColumn C0A5E39D;

	internal DataGridViewTextBoxColumn FD971820;

	internal DataGridViewTextBoxColumn cPhone;

	internal DataGridViewTextBoxColumn cName;

	internal DataGridViewTextBoxColumn cFollow;

	internal DataGridViewTextBoxColumn cFriend;

	internal DataGridViewTextBoxColumn cGroup;

	internal DataGridViewTextBoxColumn cPage;

	internal DataGridViewTextBoxColumn cPagePro5;

	internal DataGridViewTextBoxColumn cBirthday;

	internal DataGridViewTextBoxColumn A2B51C8A;

	internal DataGridViewTextBoxColumn AF2CED05;

	internal DataGridViewTextBoxColumn F923DB39;

	internal DataGridViewTextBoxColumn cPassMail;

	internal DataGridViewTextBoxColumn D5202DB6;

	internal DataGridViewTextBoxColumn cFa2;

	internal DataGridViewTextBoxColumn A430FC08;

	internal DataGridViewTextBoxColumn cProxy;

	internal DataGridViewTextBoxColumn cDateCreateAcc;

	internal DataGridViewTextBoxColumn cAvatar;

	internal DataGridViewTextBoxColumn cProfile;

	internal DataGridViewTextBoxColumn AEB1560F;

	internal DataGridViewTextBoxColumn D90F51AD;

	internal DataGridViewTextBoxColumn E5918781;

	internal DataGridViewTextBoxColumn cGhiChu;

	internal DataGridViewTextBoxColumn F200E10A;

	internal DataGridViewTextBoxColumn cHometown;

	internal DataGridViewTextBoxColumn cCurrentCity;

	internal DataGridViewTextBoxColumn B69588B6;

	internal DataGridViewTextBoxColumn ED014A3C;

	internal DataGridViewTextBoxColumn cBM;

	internal DataGridViewTextBoxColumn AF952E2E;

	internal DataGridViewTextBoxColumn cFbBlock;

	internal DataGridViewTextBoxColumn D2939617;

	internal DataGridViewTextBoxColumn cDateDelete;

	internal DataGridViewTextBoxColumn FD25ED0D;

	public fTaiKhoanDaXoa()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		GClass18.EC91E286(ctmsAcc);
		txbSearch.smethod_4();
	}

	protected override void OnLoad(EventArgs e)
	{
		Application.Idle += method_0;
	}

	private void method_0(object sender, EventArgs e)
	{
		Application.Idle -= method_0;
		method_1();
		method_34();
		B736E595(1);
		method_2();
		C7AE6699.Cursor = Cursors.Hand;
	}

	private void method_1()
	{
		Dictionary<string, string> dataSource = new Dictionary<string, string>
		{
			{ "cUid", "UID" },
			{
				"cPassword",
				GClass18.EB2AF72C("Mật khẩu")
			},
			{
				"cName",
				GClass18.EB2AF72C("Tên")
			},
			{
				"cBirthday",
				GClass18.EB2AF72C("Ngày sinh")
			},
			{
				"cGender",
				GClass18.EB2AF72C("Giới tính")
			},
			{ "cToken", "Token" },
			{ "cCookies", "Cookie" },
			{ "cEmail", "Email" },
			{ "cPassMail", "Pass email" },
			{ "cFa2", "2FA" },
			{
				"cGhiChu",
				GClass18.EB2AF72C("Ghi chu\u0301")
			},
			{
				"cInteractEnd",
				GClass18.EB2AF72C("Tương ta\u0301c cuô\u0301i")
			}
		};
		cbbSearch.DataSource = new BindingSource(dataSource, null);
		cbbSearch.ValueMember = "Key";
		cbbSearch.DisplayMember = "Value";
	}

	private void B736E595(int int_2 = -1)
	{
		D60087B6 = false;
		DataTable dataSource = C68154AC.F9B765B6(bool_0: true, D73C2130: true);
		cbbThuMuc.DataSource = dataSource;
		cbbThuMuc.ValueMember = "id";
		cbbThuMuc.DisplayMember = "name";
		if (int_2 != -1 && cbbThuMuc.Items.Count >= int_2)
		{
			cbbThuMuc.SelectedIndex = int_2;
		}
		else if (cbbThuMuc.Items.Count == 2)
		{
			cbbThuMuc.SelectedIndex = -1;
		}
		D60087B6 = true;
	}

	private void method_2(List<string> list_0 = null)
	{
		try
		{
			DataTable dataSource = C68154AC.smethod_7(list_0, E435D8BF: false);
			cbbTinhTrang.DataSource = dataSource;
			cbbTinhTrang.ValueMember = "id";
			cbbTinhTrang.DisplayMember = "name";
		}
		catch
		{
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void A20EBA84_Click(object sender, EventArgs e)
	{
		this.B0B068A6();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		base.WindowState = FormWindowState.Minimized;
	}

	public void C43CE69D(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (cbbThuMuc.SelectedValue != null)
			{
				text = cbbThuMuc.SelectedValue.ToString();
			}
			B736E595();
			if (text != "999999" && text != "-2")
			{
				int_0 = -1;
				cbbThuMuc.SelectedValue = text;
				return;
			}
			D60087B6 = false;
			cbbThuMuc.SelectedValue = text;
			D60087B6 = true;
			method_2(fChonThuMuc.list_0);
		}
		catch (Exception)
		{
		}
	}

	private List<string> method_3()
	{
		List<string> result = null;
		try
		{
			string text = cbbThuMuc.SelectedValue.ToString();
			string text2 = text;
			if (!(text2 == "-2"))
			{
				result = ((text2 == "999999") ? AF9ED70D.smethod_1(fChonThuMuc.list_0) : new List<string> { cbbThuMuc.SelectedValue.ToString() });
			}
		}
		catch
		{
		}
		return result;
	}

	private void CF12CB93(List<string> list_0 = null, string string_0 = "")
	{
		try
		{
			dtgvAcc.Rows.Clear();
			if (string_0 == "[Tất cả tình trạng]" || string_0 == GClass18.EB2AF72C("[Tất cả tình trạng]"))
			{
				string_0 = "";
			}
			DataTable dataTable_ = C68154AC.smethod_12(list_0, string_0, bool_0: false);
			method_4(dataTable_);
		}
		catch (Exception)
		{
		}
	}

	private void method_4(DataTable dataTable_0)
	{
		GClass22.DD9E992D(dtgvAcc, dataTable_0, FA960F88: true);
		E1100F16(0);
		F9371B96();
		method_14();
	}

	private void DF274BA4(string string_0)
	{
		switch (string_0)
		{
		case "ToggleCheck":
		{
			for (int k = 0; k < dtgvAcc.SelectedRows.Count; k++)
			{
				int index = dtgvAcc.SelectedRows[k].Index;
				EA2D7718(index, "cChose", !Convert.ToBoolean(F4A83D1C(index, "cChose")));
			}
			E1100F16();
			break;
		}
		case "SelectHighline":
		{
			DataGridViewSelectedRowCollection selectedRows = dtgvAcc.SelectedRows;
			for (int j = 0; j < selectedRows.Count; j++)
			{
				EA2D7718(selectedRows[j].Index, "cChose", true);
			}
			E1100F16();
			break;
		}
		case "UnAll":
		{
			for (int l = 0; l < dtgvAcc.RowCount; l++)
			{
				EA2D7718(l, "cChose", false);
			}
			E1100F16(0);
			break;
		}
		case "All":
		{
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				EA2D7718(i, "cChose", true);
			}
			E1100F16(dtgvAcc.RowCount);
			break;
		}
		}
	}

	private void method_5(string C3387A1D)
	{
		if (method_27())
		{
			try
			{
				List<string> values = method_6(C3387A1D);
				GClass6.SetTextToClipboard(string.Join("\r\n", values));
			}
			catch
			{
			}
		}
	}

	private List<string> method_6(string BD138C8A)
	{
		List<string> list = new List<string>();
		try
		{
			List<string> list2 = BD138C8A.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				if (!Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					continue;
				}
				List<string> list3 = new List<string>();
				for (int j = 0; j < list2.Count; j++)
				{
					string text = F4A83D1C(i, list2[j]);
					if (list2[j] == "cProxy" && text.Length > 2)
					{
						if (text[text.Length - 2].ToString() == "*")
						{
							text = text.Substring(0, text.Length - 2);
						}
					}
					else if (list2[j] == "cMa2Fa")
					{
						text = GClass6.smethod_62(F4A83D1C(i, "cFa2"));
					}
					list3.Add(text);
				}
				list.Add(string.Join("|", list3));
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private void FA0CDEB4(object sender, EventArgs e)
	{
		DF274BA4("All");
	}

	private void BD81720E_Click(object sender, EventArgs e)
	{
		DF274BA4("SelectHighline");
	}

	private void D828E62A_Click(object sender, EventArgs e)
	{
		DF274BA4("UnAll");
	}

	private void FF1CFE0A(object sender, EventArgs e)
	{
		method_5("cToken");
	}

	private void A5BEC126(object sender, EventArgs e)
	{
		method_5("cCookies");
	}

	private void B3101290(object sender, EventArgs e)
	{
		method_5("cUid");
	}

	private void passToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cPassword");
	}

	private void uidPassToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cUid|cPassword");
	}

	private void uidPassTokenCookieToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cUid|cPassword|cToken|cCookies");
	}

	private void method_7(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fAddFile());
		if (fAddFile.C985C38E)
		{
			B736E595();
			cbbThuMuc.SelectedIndex = cbbThuMuc.Items.Count - 2;
		}
	}

	private void AB33F22F(object sender, CancelEventArgs e)
	{
		toolStripMenuItem_5.DropDownItems.Clear();
		List<string> list_0 = new List<string>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text2 = "";
				string text3 = "";
				for (int l = 0; l < dtgvAcc.RowCount; l++)
				{
					text2 = F4A83D1C(l, "cStatus").Trim();
					if (text2 != "")
					{
						text3 = Regex.Match(text2, "\\(IP: (.*?)\\)", RegexOptions.Singleline).Value;
						if (text3 != "")
						{
							text2 = text2.Replace(text3, "").Trim();
						}
						text3 = Regex.Match(text2, "\\[(.*?)\\]").Value;
						if (text3 != "")
						{
							text2 = text2.Replace(text3, "").Trim();
						}
						if (text2 != "" && !list_0.Contains(text2))
						{
							list_0.Add(text2);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(5000))
		{
			thread.Abort();
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			toolStripMenuItem_5.DropDownItems.Add(list_0[i]);
			toolStripMenuItem_5.DropDownItems[i].Click += method_8;
		}
		A980A214.DropDownItems.Clear();
		list_0 = new List<string>();
		thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text = "";
				for (int k = 0; k < dtgvAcc.RowCount; k++)
				{
					text = F4A83D1C(k, "cInfo");
					if (!text.Equals("") && !list_0.Contains(text))
					{
						list_0.Add(text);
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(5000))
		{
			thread.Abort();
		}
		for (int j = 0; j < list_0.Count; j++)
		{
			A980A214.DropDownItems.Add(list_0[j]);
			A980A214.DropDownItems[j].Click += C03418BC;
		}
		toolStripMenuItem_14.DropDownItems.Clear();
		E49A1E09 = true;
	}

	private void C03418BC(object sender, EventArgs e)
	{
		method_9("cInfo", (sender as ToolStripMenuItem).Text);
	}

	private void method_8(object sender, EventArgs e)
	{
		method_9("cStatus", (sender as ToolStripMenuItem).Text);
	}

	private void method_9(string string_0, string string_1)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			dtgvAcc.Rows[i].Cells["cChose"].Value = F4A83D1C(i, string_0).Contains(string_1);
		}
		E1100F16();
	}

	private void method_10(string string_0)
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					list.Add(dtgvAcc.Rows[i].Cells["cId"].Value.ToString());
				}
			}
			if (C68154AC.smethod_10(list, "idfile", string_0))
			{
				for (int j = 0; j < dtgvAcc.RowCount; j++)
				{
					if (Convert.ToBoolean(dtgvAcc.Rows[j].Cells["cChose"].Value))
					{
						dtgvAcc.Rows.RemoveAt(j--);
					}
				}
				F9371B96();
				method_21();
				E1100F16(0);
				method_14();
				GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Chuyển thành công {0} tài khoản!"), list.Count));
			}
			else
			{
				GClass24.A83252B5("Chuyển thất bại, vui lòng thử lại sau!", 2);
			}
		}
		catch
		{
		}
	}

	private void FE9B6498()
	{
		try
		{
			dtgvAcc.Invoke((MethodInvoker)delegate
			{
				foreach (DataGridViewColumn column in dtgvAcc.Columns)
				{
					column.SortMode = DataGridViewColumnSortMode.NotSortable;
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private void method_11()
	{
		try
		{
			dtgvAcc.Invoke((MethodInvoker)delegate
			{
				foreach (DataGridViewColumn column in dtgvAcc.Columns)
				{
					column.SortMode = DataGridViewColumnSortMode.Automatic;
				}
			});
		}
		catch
		{
		}
	}

	private void E603A931(int D39D0A8F, string FD1F86BB, string string_0, string string_1, int int_2)
	{
		try
		{
			D182BC38 d182BC = new D182BC38(string_0, "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36", string_1, int_2);
			string text = d182BC.DEA5CE91("https://d.facebook.com/");
			string text2 = d182BC.method_4();
			if (text2.Contains("checkpoint/disabled"))
			{
				method_29(D39D0A8F, FD1F86BB + "Vô hiệu hóa!");
				D38723BE(D39D0A8F, "Checkpoint: vhh");
				method_33(D39D0A8F, 1);
			}
			else if (text2.Contains("828281030927956"))
			{
				string text3 = "956";
				if (GClass6.smethod_85(text))
				{
					text3 += "-Bắt đầu";
				}
				else if (GClass6.smethod_84(text))
				{
					text3 += "-Tìm hiểu thêm";
				}
				method_29(D39D0A8F, FD1F86BB + "Checkpoint " + text3 + "!");
				D38723BE(D39D0A8F, "Checkpoint: " + text3);
				method_33(D39D0A8F, 1);
			}
			else if (text2.Contains("1501092823525282"))
			{
				D38723BE(D39D0A8F, "Checkpoint: 282");
				method_29(D39D0A8F, FD1F86BB + "Checkpoint 282!");
			}
			else if (text.Contains("facebook.com/login.php") || text.Contains("name=\"login\"") || text.Contains("/login/device-based/validate-pin/"))
			{
				method_29(D39D0A8F, FD1F86BB + "No login!");
				method_33(D39D0A8F, 2);
			}
			else if (text2.Contains("facebook.com/gettingstarted") || (text.Contains("href=\"/menu/bookmarks/") && text.Contains("id=\"mbasic_logout_button\"")) || (text.Contains("id=\"MComposer\"") && text.Contains("id=\"MBackNavBar\"")))
			{
				D38723BE(D39D0A8F, "Live");
				method_29(D39D0A8F, "Tài khoản live!");
				method_33(D39D0A8F, 2);
			}
			else if (text.Contains("confirmation") && !text.Contains("preconfirmation"))
			{
				method_29(D39D0A8F, FD1F86BB + "Novery Live!");
				method_33(D39D0A8F, 2);
			}
			else
			{
				method_29(D39D0A8F, FD1F86BB + "Dạng Checkpoint khác!");
				method_33(D39D0A8F, 1);
			}
		}
		catch (Exception)
		{
			method_29(D39D0A8F, FD1F86BB + "Không check được!");
		}
	}

	private void method_12(int int_2)
	{
		string text = F4A83D1C(int_2, "cCookies");
		if (text.Trim() == "")
		{
			method_29(int_2, GClass18.EB2AF72C("Cookie trô\u0301ng!"));
			return;
		}
		F4A83D1C(int_2, "cUseragent").Trim();
		string text2 = "";
		int num = 0;
		if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
		{
			text2 = F4A83D1C(int_2, "cProxy");
			num = (text2.EndsWith("*1") ? 1 : 0);
			if (text2.EndsWith("*0") || text2.EndsWith("*1"))
			{
				text2 = text2.Substring(0, text2.Length - 2);
			}
		}
		method_29(int_2, GClass18.EB2AF72C("Checking..."));
		try
		{
			D182BC38 d182BC = new D182BC38(text, "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36", text2, num);
			string input = d182BC.DEA5CE91("https://d.facebook.com/");
			string value = Regex.Match(text, "c_user=(\\d+)").Groups[1].Value;
			string value2 = Regex.Match(input, "name=\"fb_dtsg\" value=\"(.*?)\"").Groups[1].Value;
			string value3 = Regex.Match(input, "name=\"lsd\" value=\"(.*?)\"").Groups[1].Value;
			string text3 = "av=" + value + "&__user=" + value + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + value2 + "&jazoest=22037&lsd=" + value3 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern";
			string string_ = "https://www.facebook.com/api/graphql/";
			string string_2 = text3 + "&fb_api_req_friendly_name=useUFACSubmitActionMutation&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%221%22%2C%22actor_id%22%3A%22" + value + "%22%2C%22action%22%3A%22APPEAL_HACKED_DISABLED_OPTIONS_MENU%22%2C%22enrollment_id%22%3Anull%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=6666461530033597";
			input = d182BC.method_0(string_, string_2);
			method_29(int_2, "Done!");
		}
		catch (Exception)
		{
			method_29(int_2, "Fail!");
		}
	}

	private void method_13(string string_0)
	{
		Invoke((MethodInvoker)delegate
		{
			try
			{
				if (string_0 == "start")
				{
					plQuanLyThuMuc.Enabled = false;
					FE9B6498();
				}
				else if (string_0 == "stop")
				{
					plQuanLyThuMuc.Enabled = true;
					method_11();
				}
			}
			catch (Exception)
			{
			}
		});
	}

	private void D4BD9180(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 32)
		{
			DF274BA4("ToggleCheck");
		}
	}

	private void B192A196(object sender, EventArgs e)
	{
		C43CE69D(null, null);
	}

	private void cbbThuMuc_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!D60087B6 || cbbThuMuc.SelectedValue == null || !GClass25.smethod_0(cbbThuMuc.SelectedValue.ToString()) || (cbbThuMuc.SelectedValue.ToString() != "999999" && int_0 == cbbThuMuc.SelectedIndex))
		{
			return;
		}
		string text = cbbThuMuc.SelectedValue.ToString();
		string text2 = text;
		if (!(text2 == "-2"))
		{
			if (!(text2 == "999999"))
			{
				method_2(method_3());
			}
			else
			{
				GClass6.smethod_29(new fChonThuMuc(bool_0: true));
				if (!fChonThuMuc.B6B98A22 || fChonThuMuc.F58DD701 == null || fChonThuMuc.F58DD701.Count == 0)
				{
					D60087B6 = false;
					cbbThuMuc.SelectedIndex = ((int_0 == -1) ? 1 : int_0);
					D60087B6 = true;
				}
				else
				{
					method_2(fChonThuMuc.F58DD701);
				}
			}
		}
		else
		{
			method_2();
		}
		int_0 = cbbThuMuc.SelectedIndex;
	}

	private void mailPassMailToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cEmail|cPassMail");
	}

	private void D88739B9_Click(object sender, EventArgs e)
	{
		method_5("cUid|cPassword|cToken|cCookies|cEmail|cPassMail");
	}

	private void method_14()
	{
		try
		{
			C2BC041B.Text = dtgvAcc.Rows.Count.ToString();
		}
		catch
		{
		}
	}

	private void E1100F16(int int_2 = -1)
	{
		if (int_2 == -1)
		{
			int_2 = 0;
			for (int i = 0; i < dtgvAcc.Rows.Count; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					int_2++;
				}
			}
		}
		lblCountSelect.Text = int_2.ToString();
	}

	private void method_15(int int_2, bool bool_3 = false)
	{
		int int_3 = 0;
		int int_4 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		GClass21.smethod_0("configGeneral").method_1("token");
		bool_0 = false;
		new Thread((ThreadStart)delegate
		{
			method_13("start");
			int num = 0;
			while (num < dtgvAcc.Rows.Count && !bool_0)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_3 < int_4)
					{
						Interlocked.Increment(ref int_3);
						int EF98B4A7 = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(EF98B4A7, GClass18.EB2AF72C("Đang kiểm tra..."));
							switch (int_2)
							{
							case 0:
								method_18(EF98B4A7);
								break;
							case 1:
								AD0B13B3(EF98B4A7);
								break;
							case 2:
								method_19(EF98B4A7);
								break;
							case 3:
								method_20(EF98B4A7);
								break;
							case 4:
								method_16(EF98B4A7);
								break;
							case 5:
								F39E660B(EF98B4A7, bool_3);
								break;
							case 6:
								D799603C(EF98B4A7, bool_3);
								break;
							case 7:
								method_17(EF98B4A7);
								break;
							case 8:
								method_12(EF98B4A7);
								break;
							}
							Interlocked.Decrement(ref int_3);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (int_3 > 0 && Environment.TickCount - tickCount <= 60000)
			{
				GClass6.smethod_47(1.0);
			}
			method_13("stop");
		}).Start();
	}

	private void F39E660B(int int_2, bool bool_3)
	{
		try
		{
			string string_ = F4A83D1C(int_2, "cId");
			string string_2 = F4A83D1C(int_2, "cUid");
			string text = "";
			int a72E3CB = 0;
			if (bool_3)
			{
				text = F4A83D1C(int_2, "cProxy");
				a72E3CB = (text.EndsWith("*1") ? 1 : 0);
				if (text.EndsWith("*0") || text.EndsWith("*1"))
				{
					text = text.Substring(0, text.Length - 2);
				}
			}
			string text2 = "";
			string text3 = ADBF772A.smethod_6(string_2, text, a72E3CB);
			if (text3.StartsWith("0|"))
			{
				if (ADBF772A.smethod_5(string_2).StartsWith("0|"))
				{
					method_29(int_2, GClass18.EB2AF72C("Tài khoản Die!"));
					D38723BE(int_2, "Die");
				}
				else
				{
					method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
				}
			}
			else if (text3.StartsWith("1|"))
			{
				string[] array = text3.Split('|');
				string text4 = array[1];
				string text5 = array[2];
				string text6 = array[3];
				C68154AC.AA08090C(string_, "name|friends|dateCreateAcc", text4 + "|" + text5 + "|" + text6);
				EA2D7718(int_2, "cName", text4);
				EA2D7718(int_2, "cFriend", text5);
				EA2D7718(int_2, "cDateCreateAcc", text6);
				D38723BE(int_2, "Live");
				text2 = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t thông tin tha\u0300nh công!");
				method_29(int_2, text2);
			}
			else
			{
				method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
			}
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void method_16(int int_2)
	{
		try
		{
			string text = F4A83D1C(int_2, "cEmail");
			string text2 = F4A83D1C(int_2, "cPassMail");
			string f42BF20A = F4A83D1C(int_2, "cOAuth2");
			if (text == "" || text2 == "")
			{
				method_29(int_2, GClass18.EB2AF72C("Không tìm thấy mail!"));
			}
			else if (F70BFBB6.smethod_0(text, text2, f42BF20A))
			{
				method_29(int_2, GClass18.EB2AF72C("Success!"));
				method_33(int_2, 2);
			}
			else
			{
				method_29(int_2, GClass18.EB2AF72C("Fail!"));
				method_33(int_2, 1);
			}
		}
		catch (Exception)
		{
			method_29(int_2, GClass18.EB2AF72C("Lỗi!"));
		}
	}

	private void method_17(int int_2)
	{
		try
		{
			string text = F4A83D1C(int_2, "cName");
			string text2 = "";
			text2 = ((text.Trim() == "") ? GClass18.EB2AF72C("Không tìm thấy tên!") : ((!GClass6.smethod_63(text)) ? GClass18.EB2AF72C("No") : GClass18.EB2AF72C("Yes")));
			method_29(int_2, text2);
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void method_18(int int_2)
	{
		try
		{
			F4A83D1C(int_2, "cId");
			string string_ = F4A83D1C(int_2, "cUid");
			string text = "";
			string text2 = "";
			string text3 = ADBF772A.smethod_5(string_);
			if (text3.StartsWith("0|"))
			{
				text = "Die";
				text2 = "Wall die";
			}
			else if (text3.StartsWith("1|"))
			{
				text = "Live";
				text2 = "Wall live";
			}
			else
			{
				text2 = GClass18.EB2AF72C("Không check được!");
			}
			method_29(int_2, text2);
			if (text != "")
			{
				D38723BE(int_2, text);
			}
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void AD0B13B3(int FA92058C)
	{
		try
		{
			string text = "";
			F4A83D1C(FA92058C, "cId");
			string e929A = F4A83D1C(FA92058C, "cCookies");
			string text2 = F4A83D1C(FA92058C, "cToken");
			if (text2.Trim() == "")
			{
				method_29(FA92058C, GClass18.EB2AF72C("Token trô\u0301ng!"));
				return;
			}
			string string_ = F4A83D1C(FA92058C, "cUseragent").Trim();
			string text3 = "";
			int num = 0;
			if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
			{
				text3 = F4A83D1C(FA92058C, "cProxy");
				num = (text3.EndsWith("*1") ? 1 : 0);
				if (text3.EndsWith("*0") || text3.EndsWith("*1"))
				{
					text3 = text3.Substring(0, text3.Length - 2);
				}
			}
			string text4 = "";
			if (!ADBF772A.smethod_7(e929A, text2, string_, text3, num))
			{
				text4 = "Token die";
			}
			else
			{
				text = "Live";
				text4 = "Token live";
			}
			method_29(FA92058C, text4);
			if (text != "")
			{
				D38723BE(FA92058C, text);
			}
		}
		catch
		{
			method_29(FA92058C, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void method_19(int int_2)
	{
		try
		{
			string text = "";
			F4A83D1C(int_2, "cId");
			string text2 = F4A83D1C(int_2, "cCookies");
			if (text2.Trim() == "")
			{
				method_29(int_2, GClass18.EB2AF72C("Cookie trô\u0301ng!"));
				return;
			}
			string bBA674AD = F4A83D1C(int_2, "cUseragent").Trim();
			string text3 = "";
			int num = 0;
			if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
			{
				text3 = F4A83D1C(int_2, "cProxy");
				num = (text3.EndsWith("*1") ? 1 : 0);
				if (text3.EndsWith("*0") || text3.EndsWith("*1"))
				{
					text3 = text3.Substring(0, text3.Length - 2);
				}
			}
			string text4 = "";
			if (!ADBF772A.smethod_0(text2, bBA674AD, text3, num).StartsWith("1|"))
			{
				text4 = "Cookie die";
			}
			else
			{
				text = "Live";
				text4 = "Cookie live";
			}
			method_29(int_2, text4);
			if (text != "")
			{
				D38723BE(int_2, text);
			}
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Không check đươ\u0323c!"));
		}
	}

	private void method_20(int E5AD869B)
	{
		dtgvAcc.Rows[E5AD869B].Cells["cId"].Value.ToString();
		string text = F4A83D1C(E5AD869B, "cCookies");
		if (text.Trim() == "")
		{
			method_29(E5AD869B, GClass18.EB2AF72C("Cookie trô\u0301ng!"));
			return;
		}
		F4A83D1C(E5AD869B, "cUseragent").Trim();
		string text2 = "";
		int int_ = 0;
		if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
		{
			text2 = F4A83D1C(E5AD869B, "cProxy");
			int_ = (text2.EndsWith("*1") ? 1 : 0);
			if (text2.EndsWith("*0") || text2.EndsWith("*1"))
			{
				text2 = text2.Substring(0, text2.Length - 2);
			}
		}
		method_29(E5AD869B, GClass18.EB2AF72C("Checking..."));
		E603A931(E5AD869B, "", text, text2, int_);
	}

	private void toolStripMenuItem_6_Click(object sender, EventArgs e)
	{
		method_15(0);
	}

	private void E889CBB0(object sender, EventArgs e)
	{
		if (GClass24.smethod_0("Tính năng này có thể khiến tài khoản bị khóa, bạn vẫn muốn sử dụng?") == DialogResult.Yes)
		{
			method_15(1);
		}
	}

	private void FC19223F(object sender, EventArgs e)
	{
		method_15(3);
	}

	private void mailToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cEmail");
	}

	private void FA1CBB87_Click(object sender, EventArgs e)
	{
		try
		{
			if (cbbSearch.SelectedIndex == -1)
			{
				GClass24.A83252B5("Vui lòng chọn kiểu tìm kiếm!", 3);
				return;
			}
			string columnName = cbbSearch.SelectedValue.ToString();
			string text = txbSearch.Text.Trim();
			if (text == "")
			{
				GClass24.A83252B5("Vui lòng nhập nội dung tìm kiếm!", 3);
				return;
			}
			List<int> list = new List<int>();
			text = GClass6.smethod_65(text.ToLower());
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				string text2 = dtgvAcc.Rows[i].Cells[columnName].Value.ToString();
				text2 = GClass6.smethod_65(text2.ToLower());
				text = GClass6.smethod_65(text.ToLower());
				if (text2.Contains(text))
				{
					list.Add(i);
				}
			}
			int index = 0;
			int num = -1;
			try
			{
				num = dtgvAcc.CurrentRow.Index;
			}
			catch
			{
				num = -1;
			}
			if (list.Count <= 0)
			{
				return;
			}
			if (num >= list[list.Count - 1])
			{
				index = 0;
			}
			else
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (num < list[j])
					{
						index = j;
						break;
					}
				}
			}
			int index2 = list[index];
			dtgvAcc.CurrentCell = dtgvAcc.Rows[index2].Cells[columnName];
			dtgvAcc.ClearSelection();
			dtgvAcc.Rows[index2].Selected = true;
		}
		catch (Exception)
		{
		}
	}

	private void A0BFFAAA(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			method_5("cUid|cPassword|cToken|cCookies|cEmail|cPassMail|cFa2");
		}
	}

	private void method_21()
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			EA2D7718(i, "cSTT", i + 1);
		}
	}

	private void fAToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			method_5("cFa2");
		}
	}

	private void D6A1C0A4(object sender, EventArgs e)
	{
		method_15(6);
	}

	private void D799603C(int BE9F9C31, bool B526A7A2)
	{
		try
		{
			string text = "";
			int b6385AA = 0;
			if (B526A7A2)
			{
				text = F4A83D1C(BE9F9C31, "cProxy");
				b6385AA = (text.EndsWith("*1") ? 1 : 0);
				if (text.EndsWith("*0") || text.EndsWith("*1"))
				{
					text = text.Substring(0, text.Length - 2);
				}
			}
			string b737991D = dtgvAcc.Rows[BE9F9C31].Cells["cUid"].Value.ToString();
			switch (ADBF772A.E19745A2(b737991D, text, b6385AA))
			{
			case "2":
				method_29(BE9F9C31, GClass18.EB2AF72C("Không check được!"));
				break;
			case "1":
				method_29(BE9F9C31, GClass18.EB2AF72C("Đa\u0303 co\u0301 avatar!"));
				method_31(BE9F9C31, "cAvatar", "Yes", "avatar");
				break;
			case "0":
				method_29(BE9F9C31, GClass18.EB2AF72C("Không co\u0301 avatar!"));
				method_31(BE9F9C31, "cAvatar", "No", "avatar");
				break;
			}
		}
		catch
		{
			method_29(BE9F9C31, "Lỗi!");
		}
	}

	private void method_22(object sender, EventArgs e)
	{
		int int_0 = 0;
		int int_1 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		bool_0 = false;
		new Thread((ThreadStart)delegate
		{
			method_13("start");
			int num = 0;
			while (num < dtgvAcc.Rows.Count)
			{
				Application.DoEvents();
				if (bool_0)
				{
					break;
				}
				if (Convert.ToBoolean(dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < int_1)
					{
						Interlocked.Increment(ref int_0);
						int int_2 = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(int_2, GClass18.EB2AF72C("Đang kiểm tra..."));
							method_23(int_2);
							Interlocked.Decrement(ref int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (int_0 > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			method_13("stop");
		}).Start();
	}

	private void method_23(int int_2)
	{
		string text = dtgvAcc.Rows[int_2].Cells["cCookies"].Value.ToString();
		dtgvAcc.Rows[int_2].Cells["cId"].Value.ToString();
		string bBA674AD = F4A83D1C(int_2, "cUseragent").Trim();
		string text2 = "";
		int num = 0;
		if (GClass21.smethod_0("configGeneral").method_4("ip_iTypeChangeIp") == 9)
		{
			text2 = F4A83D1C(int_2, "cProxy");
			num = (text2.EndsWith("*1") ? 1 : 0);
			if (text2.EndsWith("*0") || text2.EndsWith("*1"))
			{
				text2 = text2.Substring(0, text2.Length - 2);
			}
		}
		string text3 = "";
		if (text == "")
		{
			text3 = "Cookie trống!";
		}
		else
		{
			string text4 = ADBF772A.smethod_0(text, bBA674AD, text2, num);
			if (text4.Split('|')[0] == "1")
			{
				text3 = ((!(text4.Split('|')[1] == "1")) ? (text3 + GClass18.EB2AF72C("Chưa veri!")) : (text3 + GClass18.EB2AF72C("Đa\u0303 veri!")));
			}
			else if (text4.Split('|')[0] == "0")
			{
				text3 += "Cookie Die!";
			}
			else if (text4.Split('|')[0] == "2")
			{
				text3 += GClass18.EB2AF72C("Lô\u0303i khi check!");
			}
		}
		method_29(int_2, text3);
	}

	private void EA99A032(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					string item = F4A83D1C(i, "cUid");
					if (list2.Contains(item))
					{
						list.Add(item);
					}
					else
					{
						list2.Add(item);
					}
				}
			}
			if (list.Count == 0)
			{
				GClass24.A83252B5("Không có tài khoản trùng nhau!");
				return;
			}
			List<string> e2B = GClass6.FF1E10BB(list);
			DataTable dataTable = C68154AC.F933BC34(e2B, F1A2ECB3: false);
			dataTable.DefaultView.Sort = "uid ASC";
			dataTable = dataTable.DefaultView.ToTable();
			dtgvAcc.Rows.Clear();
			method_4(dataTable);
		}
		catch (Exception)
		{
		}
	}

	private void DC3D4C18(object sender, EventArgs e)
	{
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có chắc muốn xóa Profile của {0} tài khoản?"), method_26())) != DialogResult.Yes)
		{
			return;
		}
		int int_0 = 0;
		int F70AB931 = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < dtgvAcc.Rows.Count)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (int_0 < F70AB931)
					{
						Interlocked.Increment(ref int_0);
						int int_ = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(int_, GClass18.EB2AF72C("Đang xo\u0301a profile..."));
							method_24(int_);
							Interlocked.Decrement(ref int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}).Start();
	}

	private void method_24(int int_2)
	{
		try
		{
			string f = dtgvAcc.Rows[int_2].Cells["cId"].Value.ToString();
			string text = dtgvAcc.Rows[int_2].Cells["cUid"].Value.ToString();
			if (text.Trim() == "")
			{
				method_29(int_2, GClass18.EB2AF72C("Chưa tạo profile!"));
				return;
			}
			string path = GClass21.smethod_3() + "\\" + text;
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
				method_29(int_2, GClass18.EB2AF72C("Xóa profile thành công!"));
				EA2D7718(int_2, "cProfile", "No");
				C68154AC.smethod_9(f, "profile", "No");
			}
			else
			{
				method_29(int_2, GClass18.EB2AF72C("Chưa tạo profile!"));
			}
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Xóa profile thất bại!"));
		}
	}

	private void A484C492_Click(object sender, EventArgs e)
	{
		int int_0 = 0;
		int int_1 = 10;
		string D6810BA4 = GClass21.smethod_3();
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < dtgvAcc.RowCount)
			{
				if (Convert.ToBoolean(F4A83D1C(num, "cChose")))
				{
					if (int_0 < int_1)
					{
						Interlocked.Increment(ref int_0);
						int int_2 = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(int_2, "Check profile...");
							B3939E82(int_2, D6810BA4);
							Interlocked.Decrement(ref int_0);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}).Start();
	}

	private void B3939E82(int CD15E481, string B38587A1)
	{
		try
		{
			string f = F4A83D1C(CD15E481, "cId");
			string text = F4A83D1C(CD15E481, "cUid");
			B38587A1 = B38587A1 + "\\" + text;
			if (Directory.Exists(B38587A1))
			{
				method_29(CD15E481, GClass18.EB2AF72C("Đã có profile!"));
				EA2D7718(CD15E481, "cProfile", "Yes");
				C68154AC.smethod_9(f, "profile", "Yes");
			}
			else
			{
				method_29(CD15E481, GClass18.EB2AF72C("Chưa tạo profile!"));
				EA2D7718(CD15E481, "cProfile", "No");
				C68154AC.smethod_9(f, "profile", "No");
			}
		}
		catch
		{
		}
	}

	private void donDepProfileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			GClass6.smethod_29(new fClearProfile());
		}
		catch (Exception ex)
		{
			GClass24.A83252B5(ex.ToString(), 3);
		}
	}

	private void pictureBox1_DoubleClick(object sender, EventArgs e)
	{
		GClass6.KillProcess("chrome");
	}

	private void EC846233(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void uidPass2FaToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (E638E032.smethod_1())
		{
			method_5("cUid|cPassword|cFa2");
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		GClass8 F3BC5D1F = new GClass8();
		GClass6.smethod_29(new fCauHinhChung(ref F3BC5D1F));
		if (F3BC5D1F.method_5("isChangePathDatabase"))
		{
			B736E595();
			int_0 = -1;
			cbbThuMuc.SelectedIndex = -1;
			cbbThuMuc.SelectedIndex = 0;
		}
	}

	private void F29A3093(object sender, EventArgs e)
	{
		try
		{
			List<string> list = method_6("cUid|cPassword|cToken|cCookies|cEmail|cEmail2|cPassMail|cFa2|cUseragent|cProxy|cName|cGender|cFollow|cFriend|cGroup|cBirthday|cDateCreateAcc|cGhiChu|cLocation|cMailRecovery|cInteractEnd|cDating|cAds|cBM");
			if (list.Count <= 0)
			{
				GClass24.A83252B5("Vui lòng chọn danh sách tài khoản muốn copy thông tin!", 3);
			}
			else
			{
				GClass6.smethod_29(new fCopy(list));
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_, "Error Copy");
		}
	}

	private void toolStripMenuItem_7_Click(object sender, EventArgs e)
	{
		method_5("cMa2Fa");
	}

	private void toolStripMenuItem_5_Click(object sender, EventArgs e)
	{
	}

	private void dtgvAcc_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		GClass22.A99DAB37(e);
	}

	private void toolStripMenuItem_8_Click(object sender, EventArgs e)
	{
		string text = GClass21.smethod_0("configDatagridview").method_10();
		GClass6.smethod_29(new fCauHinhHienThi());
		if (GClass21.smethod_0("configDatagridview").method_10() != text)
		{
			method_34();
		}
	}

	private void CC01A728(object sender, EventArgs e)
	{
		int AF2CF893 = 0;
		int E7B9663C = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		bool_0 = false;
		new Thread((ThreadStart)delegate
		{
			method_13("start");
			int num = 0;
			while (num < dtgvAcc.Rows.Count)
			{
				Application.DoEvents();
				if (bool_0)
				{
					break;
				}
				if (Convert.ToBoolean(dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (AF2CF893 < E7B9663C)
					{
						Interlocked.Increment(ref AF2CF893);
						int EF2DC8BC = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(EF2DC8BC, GClass18.EB2AF72C("Đang kiểm tra..."));
							method_25(EF2DC8BC);
							Interlocked.Decrement(ref AF2CF893);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
			int tickCount = Environment.TickCount;
			while (AF2CF893 > 0 && Environment.TickCount - tickCount <= 30000)
			{
				Application.DoEvents();
				Thread.Sleep(300);
			}
			method_13("stop");
		}).Start();
	}

	private void method_25(int int_2)
	{
		try
		{
			string text = dtgvAcc.Rows[int_2].Cells["cProxy"].Value.ToString();
			int int_3 = 0;
			if (text.EndsWith("*1"))
			{
				int_3 = 1;
			}
			text = text.Substring(0, text.Length - 2);
			int num = 0;
			int num2 = 0;
			string text2 = "";
			bool flag = false;
			for (int i = 0; i < 10; i++)
			{
				text2 = GClass6.smethod_53(text, int_3);
				if (text2 != "")
				{
					num++;
					if (num == 3)
					{
						flag = true;
						break;
					}
				}
				else
				{
					num2++;
					if (num2 == 3)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				method_29(int_2, "Proxy Die!");
			}
			else
			{
				method_29(int_2, "Proxy Live!");
			}
		}
		catch
		{
			method_29(int_2, "Lỗi!");
		}
	}

	private void B3097589_Click(object sender, EventArgs e)
	{
		method_5("cUseragent");
	}

	private void FB36EFBD(object sender, EventArgs e)
	{
		method_5("cProxy");
	}

	private void C582BCA5(object sender, EventArgs e)
	{
		if ((e as MouseEventArgs).Button == MouseButtons.Right && Control.ModifierKeys == Keys.Alt)
		{
			try
			{
				Process.Start(GClass23.smethod_0());
			}
			catch
			{
			}
		}
	}

	private void CA0BD9A2(object sender, EventArgs e)
	{
		if (!bool_1 || cbbTinhTrang.SelectedValue == null || !GClass25.smethod_0(cbbTinhTrang.SelectedValue.ToString()) || (cbbTinhTrang.SelectedValue.ToString() != "-1" && int_1 == cbbTinhTrang.SelectedIndex))
		{
			return;
		}
		string text = cbbThuMuc.SelectedValue.ToString();
		string text2 = text;
		if (!(text2 == "-2"))
		{
			if (!(text2 == "999999"))
			{
				CF12CB93(method_3(), cbbTinhTrang.Text);
			}
			else
			{
				CF12CB93(fChonThuMuc.F58DD701, cbbTinhTrang.Text);
			}
		}
		else
		{
			CF12CB93(null, cbbTinhTrang.Text);
		}
		int_1 = cbbTinhTrang.SelectedIndex;
	}

	private void toolStripMenuItem_9_Click(object sender, EventArgs e)
	{
		method_15(4);
	}

	public int method_26()
	{
		int result = 0;
		try
		{
			result = Convert.ToInt32(lblCountSelect.Text);
		}
		catch
		{
		}
		return result;
	}

	private bool method_27()
	{
		if (method_26() == 0)
		{
			GClass24.A83252B5("Vui lòng chọn tài khoản muốn sử dụng chức năng này!", 3);
			return false;
		}
		return true;
	}

	private void D39C843C_Click(object sender, EventArgs e)
	{
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có chắc muốn xóa Cache Profile của {0} tài khoản?"), method_26())) != DialogResult.Yes)
		{
			return;
		}
		int B4A4F722 = 0;
		int EE30928E = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
		new Thread((ThreadStart)delegate
		{
			int num = 0;
			while (num < dtgvAcc.Rows.Count)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[num].Cells["cChose"].Value))
				{
					if (B4A4F722 < EE30928E)
					{
						Interlocked.Increment(ref B4A4F722);
						int int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							method_29(int_0, GClass18.EB2AF72C("Đang xo\u0301a Cache Profile..."));
							method_28(int_0);
							Interlocked.Decrement(ref B4A4F722);
						}).Start();
					}
					else
					{
						Application.DoEvents();
						Thread.Sleep(200);
					}
				}
				else
				{
					num++;
				}
			}
		}).Start();
	}

	private void method_28(int int_2)
	{
		try
		{
			dtgvAcc.Rows[int_2].Cells["cId"].Value.ToString();
			string text = dtgvAcc.Rows[int_2].Cells["cUid"].Value.ToString();
			if (text.Trim() == "")
			{
				method_29(int_2, GClass18.EB2AF72C("Chưa tạo profile!"));
				return;
			}
			string text2 = GClass21.smethod_3() + "\\" + text;
			if (Directory.Exists(text2))
			{
				GClass6.DeleteFolder(text2 + "\\Default\\Cache");
				GClass6.DeleteFolder(text2 + "\\Default\\Code Cache");
				GClass6.DeleteFolder(text2 + "\\OptimizationGuidePredictionModels");
				GClass6.DeleteFolder(text2 + "\\Default\\optimization_guide_prediction_model_downloads");
				GClass6.DeleteFolder(text2 + "\\SwReporter");
				GClass6.DeleteFolder(text2 + "\\pnacl");
				method_29(int_2, GClass18.EB2AF72C("Xóa Cache Profile thành công!"));
			}
			else
			{
				method_29(int_2, GClass18.EB2AF72C("Chưa tạo profile!"));
			}
		}
		catch
		{
			method_29(int_2, GClass18.EB2AF72C("Xóa Cache Profile thất bại!"));
		}
	}

	private void toolStripMenuItem_10_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchLocTrung());
	}

	private void DA2E8996(object sender, EventArgs e)
	{
		try
		{
			Process.Start("chrome.exe", "https://app.minsoftware.vn/textfree.html");
		}
		catch
		{
			Process.Start("https://app.minsoftware.vn/textfree.html");
		}
	}

	private void A40DAB86(object sender, EventArgs e)
	{
	}

	private void checkHotmailToolStripMenuItem_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckImapHotmail());
	}

	private void dtgvAcc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (e.RowIndex > -1)
			{
				dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
				E1100F16();
			}
		}
		catch
		{
		}
	}

	private void ACB92E29(object sender, EventArgs e)
	{
		List<string> list = method_3();
		if (list != null && list.Count == 1)
		{
			fEditFile fEditFile2 = new fEditFile(list[0], cbbThuMuc.Text);
			fEditFile2.ShowInTaskbar = false;
			fEditFile2.ShowDialog();
			int selectedIndex = cbbThuMuc.SelectedIndex;
			if (fEditFile2.bool_0)
			{
				B736E595();
				int_0 = -1;
				cbbThuMuc.SelectedIndex = selectedIndex;
			}
		}
	}

	private void checkProxyToolStripMenuItem1_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckProxy());
	}

	private void lToolStripMenuItem_Click(object sender, EventArgs e)
	{
		fLocTheoDanhSachUid fLocTheoDanhSachUid2 = new fLocTheoDanhSachUid();
		GClass6.smethod_29(fLocTheoDanhSachUid2);
		if (fLocTheoDanhSachUid2.list_0.Count > 0)
		{
			List<string> e2B = GClass6.FF1E10BB(fLocTheoDanhSachUid2.list_0);
			DataTable dataTable_ = C68154AC.F933BC34(e2B, F1A2ECB3: false);
			dtgvAcc.Rows.Clear();
			method_4(dataTable_);
		}
	}

	public void method_29(int A602AC85, string FB89459E, int int_2 = -1)
	{
		switch (int_2)
		{
		default:
			GClass22.DDB93EB4(dtgvAcc, A602AC85, "cStatus", int_2, FB89459E);
			break;
		case -1:
			GClass22.smethod_3(dtgvAcc, A602AC85, "cStatus", FB89459E);
			break;
		case 0:
			break;
		}
	}

	public void AF90C307(int int_2, string A29A6127, int int_3, int int_4)
	{
		int int_5 = E638E032.random_0.Next(int_3, int_4 + 1);
		method_29(int_2, A29A6127, int_5);
	}

	public void D38723BE(int int_2, string C2103FA9)
	{
		GClass22.smethod_3(dtgvAcc, int_2, "cInfo", C2103FA9);
		F9371B96(int_2);
		C68154AC.smethod_9(F4A83D1C(int_2, "cId"), "info", C2103FA9);
	}

	public void EA2D7718(int int_2, string string_0, object EE10C80B, bool bool_3 = true)
	{
		if ((!(string_0 == "cUid") || !(EE10C80B.ToString().Trim() == "")) && (bool_3 || !(EE10C80B.ToString().Trim() == "")))
		{
			GClass22.smethod_3(dtgvAcc, int_2, string_0, EE10C80B);
		}
	}

	public void method_30(string string_0, string string_1, int int_2, string string_2, string AE2DF325, bool bool_3 = true)
	{
		if ((bool_3 || !(AE2DF325.ToString().Trim() == "")) && !(AE2DF325 == "-2"))
		{
			GClass22.smethod_3(dtgvAcc, int_2, string_2, AE2DF325);
			C68154AC.smethod_9(string_0, string_1, AE2DF325);
		}
	}

	public void method_31(int CE30BF02, string string_0, string B5817F2B, string AF135320, bool bool_3 = true)
	{
		method_30(F4A83D1C(CE30BF02, "cId"), AF135320, CE30BF02, string_0, B5817F2B, bool_3);
	}

	public string method_32(int int_2)
	{
		return GClass22.smethod_2(dtgvAcc, int_2, "cInfo");
	}

	public string F4A83D1C(int int_2, string AC9E429C)
	{
		return GClass22.smethod_2(dtgvAcc, int_2, AC9E429C);
	}

	private void F9371B96(int int_2 = -1)
	{
		GClass22.smethod_0(dtgvAcc, int_2);
	}

	private void method_33(int D53C30AD, int int_2)
	{
		GClass22.BFA62E00(dtgvAcc, D53C30AD, int_2);
	}

	private void method_34()
	{
		dtgvAcc.Columns["cToken"].Visible = GClass21.smethod_0("configDatagridview").method_5("cToken");
		dtgvAcc.Columns["cCookies"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbCookie");
		dtgvAcc.Columns["cEmail"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbEmail");
		dtgvAcc.Columns["cName"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbTen");
		dtgvAcc.Columns["cFriend"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbBanBe");
		dtgvAcc.Columns["cGroup"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNhom");
		dtgvAcc.Columns["cPage"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPage");
		dtgvAcc.Columns["cPagePro5"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPagePro5");
		dtgvAcc.Columns["cBirthday"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNgaySinh");
		dtgvAcc.Columns["cGender"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbGioiTinh");
		dtgvAcc.Columns["cPassword"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhau");
		dtgvAcc.Columns["cPassMail"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMatKhauMail");
		dtgvAcc.Columns["cOAuth2"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbOAuth2");
		dtgvAcc.Columns["cFa2"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMa2FA");
		dtgvAcc.Columns["cUseragent"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbUseragent");
		dtgvAcc.Columns["cProxy"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbProxy");
		dtgvAcc.Columns["cDateCreateAcc"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbNgayTao");
		dtgvAcc.Columns["cAvatar"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbAvatar");
		dtgvAcc.Columns["cProfile"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbProfile");
		dtgvAcc.Columns["cInfo"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbTinhTrang");
		dtgvAcc.Columns["cThuMuc"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbThuMuc");
		dtgvAcc.Columns["cGhiChu"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbGhiChu");
		dtgvAcc.Columns["cFollow"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbFollow");
		dtgvAcc.Columns["cInteractEnd"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbInteractEnd");
		dtgvAcc.Columns["cMailRecovery"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbMailRecovery");
		dtgvAcc.Columns["cPhone"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbPhone");
		dtgvAcc.Columns["cHometown"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbHometown");
		dtgvAcc.Columns["cCurrentCity"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbCurrentCity");
		dtgvAcc.Columns["cJob"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbJob");
		dtgvAcc.Columns["cLocation"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbLocation");
		dtgvAcc.Columns["cDating"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbDating");
		dtgvAcc.Columns["cAds"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbAds");
		dtgvAcc.Columns["cBM"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbBM");
		dtgvAcc.Columns["cWallPosts"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbWallPosts");
		dtgvAcc.Columns["cFbBlock"].Visible = GClass21.smethod_0("configDatagridview").method_5("ckbFbBlock");
	}

	private void B53F27B5(object sender, DataGridViewCellEventArgs e)
	{
		if (bool_2 && e.ColumnIndex == 0)
		{
			E1100F16();
		}
	}

	private void method_35(string F7006804)
	{
		GClass6.smethod_29(new fSelectFolder());
		string b5083C8C = fSelectFolder.B5083C8C;
		if (b5083C8C == "")
		{
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < dtgvAcc.Rows.Count; i++)
		{
			try
			{
				if (Convert.ToBoolean(F4A83D1C(i, "cChose")))
				{
					string text = F4A83D1C(i, "cUid");
					list.Add(F7006804 + "\\" + text + "|" + b5083C8C + "\\" + text);
				}
			}
			catch
			{
			}
		}
		if (list.Count > 0)
		{
			GClass6.smethod_29(new fShowProgressBar(list));
			GClass24.A83252B5("Đa\u0303 copy dư\u0303 liê\u0323u xong!");
		}
	}

	private void D918A6B2(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckLiveUid());
	}

	private void toolStripMenuItem_11_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fContact());
	}

	private void dtgvAcc_SelectionChanged(object sender, EventArgs e)
	{
		lblCountHighline.Text = dtgvAcc.SelectedRows.Count.ToString();
	}

	private void AB800183(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0 && e.RowIndex > -1)
		{
			try
			{
				dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
				E1100F16();
			}
			catch
			{
			}
		}
	}

	private void method_36(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
			{
				dtgvAcc.Rows.RemoveAt(i--);
			}
		}
		method_21();
		method_14();
		E1100F16(0);
	}

	private void emailPassMailMailKpToolStripMenuItem_Click(object sender, EventArgs e)
	{
		method_5("cEmail|cPassMail|cMailRecovery");
	}

	private void F9B7DCA6(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			FA1CBB87_Click(null, null);
		}
	}

	private void EE0B37A3_Click(object sender, EventArgs e)
	{
		method_15(5);
	}

	private void EE929181(object sender, EventArgs e)
	{
		method_15(5, bool_3: true);
	}

	private void B593AA38(object sender, EventArgs e)
	{
		fLocTheoDanhSachUid fLocTheoDanhSachUid2 = new fLocTheoDanhSachUid();
		GClass6.smethod_29(fLocTheoDanhSachUid2);
		List<string> list = GClass6.FF1E10BB(fLocTheoDanhSachUid2.list_0);
		if (list.Count <= 0)
		{
			return;
		}
		if (list[0].StartsWith("@"))
		{
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				string text = F4A83D1C(i, "cEmail");
				if (text != "" && text.Contains("@"))
				{
					text = text.Substring(text.IndexOf('@'));
					EA2D7718(i, "cChose", list.Contains(text));
				}
			}
		}
		else
		{
			for (int j = 0; j < dtgvAcc.RowCount; j++)
			{
				string item = F4A83D1C(j, "cUid");
				string item2 = F4A83D1C(j, "cEmail");
				EA2D7718(j, "cChose", list.Contains(item) || list.Contains(item2));
			}
		}
		E1100F16();
	}

	private void E72DAFA9(object sender, EventArgs e)
	{
		this.B0B068A6();
	}

	private void A5AD683D(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchTestSpinContent());
	}

	private void B013001D(object sender, EventArgs e)
	{
		if (!E49A1E09)
		{
			return;
		}
		E49A1E09 = false;
		toolStripMenuItem_14.DropDownItems.Clear();
		List<string> list_0 = new List<string>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				string text = "";
				for (int j = 0; j < dtgvAcc.RowCount; j++)
				{
					text = F4A83D1C(j, "cGhiChu");
					if (text != "")
					{
						string value = Regex.Match(text, "\\((.*?)\\)", RegexOptions.Singleline).Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						value = Regex.Match(text, "\\[(.*?)\\]").Value;
						if (value != "")
						{
							text = text.Replace(value, "").Trim();
						}
						if (text.StartsWith("282-") && text.Split('-').Length > 1)
						{
							text = text.Split('-')[0] + "-" + text.Split('-')[1];
						}
						if (text != "" && !list_0.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		});
		thread.Start();
		if (!thread.Join(5000))
		{
			thread.Abort();
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			toolStripMenuItem_14.DropDownItems.Add(list_0[i]);
			toolStripMenuItem_14.DropDownItems[i].Click += method_37;
		}
	}

	private void method_37(object sender, EventArgs e)
	{
		method_9("cGhiChu", (sender as ToolStripMenuItem).Text);
	}

	private void DCBA359E(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fTienIchCheckStatusXProxy());
	}

	private void toolStripMenuItem_16_Click(object sender, EventArgs e)
	{
		method_15(6, bool_3: true);
	}

	private void bunifuCustomLabel1_DoubleClick(object sender, EventArgs e)
	{
		E21A7118++;
		if (E21A7118 >= 3)
		{
			E21A7118 = 0;
			new fCauHinhDebug().ShowDialog();
		}
	}

	private void E10D1E3D_Click(object sender, EventArgs e)
	{
		C887DF2D();
	}

	private void C887DF2D()
	{
		if (!method_27())
		{
			return;
		}
		GClass6.smethod_29(new fCauHinhKhoiPhucTaiKhoan());
		if (fCauHinhKhoiPhucTaiKhoan.D49B241C)
		{
			try
			{
				if (fCauHinhKhoiPhucTaiKhoan.int_0 == 0)
				{
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					for (int i = 0; i < dtgvAcc.RowCount; i++)
					{
						if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
						{
							string text = GClass22.smethod_2(dtgvAcc, i, "cId");
							string item = C68154AC.smethod_16(text);
							list.Add(text);
							list2.Add(item);
							dtgvAcc.Rows.RemoveAt(i--);
						}
					}
					method_21();
					C68154AC.smethod_11(list2, "active", "1");
					if (C68154AC.smethod_10(list, "active", "1"))
					{
						GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Đa\u0303 khôi phu\u0323c tha\u0300nh công {0} ta\u0300i khoa\u0309n!"), list.Count));
					}
					else
					{
						GClass24.A83252B5("Lô\u0303i khôi phu\u0323c ta\u0300i khoa\u0309n, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
					}
				}
				else
				{
					string string_ = fCauHinhKhoiPhucTaiKhoan.string_0;
					List<string> list3 = new List<string>();
					for (int j = 0; j < dtgvAcc.RowCount; j++)
					{
						if (Convert.ToBoolean(dtgvAcc.Rows[j].Cells["cChose"].Value))
						{
							string item2 = GClass22.smethod_2(dtgvAcc, j, "cId");
							list3.Add(item2);
							dtgvAcc.Rows.RemoveAt(j--);
						}
					}
					method_21();
					if (C68154AC.smethod_10(list3, "idFile", string_) && C68154AC.smethod_10(list3, "active", "1"))
					{
						GClass24.A83252B5(string.Format(GClass18.EB2AF72C("Đa\u0303 khôi phu\u0323c tha\u0300nh công {0} ta\u0300i khoa\u0309n!"), list3.Count));
					}
					else
					{
						GClass24.A83252B5("Lô\u0303i khôi phu\u0323c ta\u0300i khoa\u0309n, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
					}
				}
			}
			catch (Exception exception_)
			{
				GClass6.smethod_56(null, exception_, "Khoi Phuc Tai Khoan");
			}
		}
		method_14();
		E1100F16();
	}

	private void method_38()
	{
		if (!method_27())
		{
			return;
		}
		List<string> list = new List<string>();
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
			{
				list.Add(dtgvAcc.Rows[i].Cells["cId"].Value.ToString());
			}
		}
		if (list.Count == 0)
		{
			GClass24.A83252B5("Vui lòng chọn tài khoản cần xóa!", 3);
			return;
		}
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có thực sự muốn xóa {0} tài khoản đã chọn?"), list.Count) + "\r\n\r\n" + GClass18.EB2AF72C("Chu\u0301 y\u0301: Ta\u0300i khoa\u0309n đa\u0303 xo\u0301a thi\u0300 không thê\u0309 khôi phu\u0323c la\u0323i đươ\u0323c nư\u0303a!")) == DialogResult.Yes)
		{
			if (!C68154AC.smethod_14(list, D116A50A: true))
			{
				GClass24.A83252B5("Xóa thất bại, vui lòng thử lại sau!", 2);
				return;
			}
			for (int j = 0; j < dtgvAcc.RowCount; j++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[j].Cells["cChose"].Value))
				{
					dtgvAcc.Rows.RemoveAt(j--);
				}
			}
			C68154AC.D8BC6401();
			method_21();
		}
		method_14();
		E1100F16();
	}

	private void A50B8F9B(object sender, EventArgs e)
	{
		method_38();
	}

	private void D20833A6(object sender, EventArgs e)
	{
		C887DF2D();
	}

	private void A3AA6989_Click(object sender, EventArgs e)
	{
		method_38();
	}

	private void B3018229(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
			{
				dtgvAcc.Rows.RemoveAt(i--);
			}
		}
		method_21();
		method_14();
		E1100F16(0);
	}

	private void D72F8598(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			if (!Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
			{
				dtgvAcc.Rows.RemoveAt(i--);
			}
		}
		method_21();
		method_14();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fTaiKhoanDaXoa));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		ctmsAcc = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		E4B83A36 = new System.Windows.Forms.ToolStripMenuItem();
		BD81720E = new System.Windows.Forms.ToolStripMenuItem();
		A980A214 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_5 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_13 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_14 = new System.Windows.Forms.ToolStripMenuItem();
		D828E62A = new System.Windows.Forms.ToolStripMenuItem();
		B9B48F3C = new System.Windows.Forms.ToolStripMenuItem();
		CE014D94 = new System.Windows.Forms.ToolStripMenuItem();
		E09B2735 = new System.Windows.Forms.ToolStripMenuItem();
		A3AA6989 = new System.Windows.Forms.ToolStripMenuItem();
		copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		uidToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		passToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		tokenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		cookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		mailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		fAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_7 = new System.Windows.Forms.ToolStripMenuItem();
		uidPassToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		uidPass2FaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		mailPassMailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		emailPassMailMailKpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		uidPassTokenCookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		D88739B9 = new System.Windows.Forms.ToolStripMenuItem();
		B9BDFBA7 = new System.Windows.Forms.ToolStripMenuItem();
		B3097589 = new System.Windows.Forms.ToolStripMenuItem();
		proxyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		E71E1610 = new System.Windows.Forms.ToolStripMenuItem();
		checkCookieToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_6 = new System.Windows.Forms.ToolStripMenuItem();
		E80B998C = new System.Windows.Forms.ToolStripMenuItem();
		EE0B37A3 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_12 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_3 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		checkAvatarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_15 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_16 = new System.Windows.Forms.ToolStripMenuItem();
		checkProfileToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_9 = new System.Windows.Forms.ToolStripMenuItem();
		checkProxyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
		lToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		locTrungToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		ED9EB421 = new System.Windows.Forms.ToolStripMenuItem();
		A484C492 = new System.Windows.Forms.ToolStripMenuItem();
		C43BECBD = new System.Windows.Forms.ToolStripMenuItem();
		donDepProfileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		D39C843C = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_4 = new System.Windows.Forms.ToolStripMenuItem();
		D4055D36 = new System.Windows.Forms.ToolStripMenuItem();
		getTokenEAAAAUBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		A20EBA84 = new System.Windows.Forms.Button();
		btnClose = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		C7825BB4 = new Bunifu.Framework.UI.BunifuCards();
		C7AE6699 = new System.Windows.Forms.MenuStrip();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_8 = new System.Windows.Forms.ToolStripMenuItem();
		FAB154AA = new System.Windows.Forms.ToolStripMenuItem();
		E3B3D008 = new System.Windows.Forms.ToolStripMenuItem();
		checkProxyToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		checkHotmailToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_10 = new System.Windows.Forms.ToolStripMenuItem();
		ADB0FC80 = new System.Windows.Forms.ToolStripMenuItem();
		CBB156BF = new System.Windows.Forms.ToolStripMenuItem();
		D21E843A = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_11 = new System.Windows.Forms.ToolStripMenuItem();
		AEB26831 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		E7BF120D = new System.Windows.Forms.Button();
		C882F7BB = new System.Windows.Forms.StatusStrip();
		toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountHighline = new System.Windows.Forms.ToolStripStatusLabel();
		toolStripStatusLabel5 = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountSelect = new System.Windows.Forms.ToolStripStatusLabel();
		toolStripStatusLabel7 = new System.Windows.Forms.ToolStripStatusLabel();
		C2BC041B = new System.Windows.Forms.ToolStripStatusLabel();
		panel2 = new System.Windows.Forms.Panel();
		FA1CBB87 = new System.Windows.Forms.Button();
		cbbSearch = new System.Windows.Forms.ComboBox();
		txbSearch = new WindowsFormsControlLibrary1.BunifuCustomTextbox();
		plQuanLyThuMuc = new System.Windows.Forms.Panel();
		cbbTinhTrang = new System.Windows.Forms.ComboBox();
		label1 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		cbbThuMuc = new System.Windows.Forms.ComboBox();
		panel1 = new System.Windows.Forms.Panel();
		B393CA02 = new System.Windows.Forms.Button();
		E10D1E3D = new System.Windows.Forms.Button();
		statusStrip1 = new System.Windows.Forms.StatusStrip();
		dtgvAcc = new System.Windows.Forms.DataGridView();
		cChose = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		FDAEB209 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cToken = new System.Windows.Forms.DataGridViewTextBoxColumn();
		C0A5E39D = new System.Windows.Forms.DataGridViewTextBoxColumn();
		FD971820 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cFollow = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cFriend = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cGroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cPage = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cPagePro5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cBirthday = new System.Windows.Forms.DataGridViewTextBoxColumn();
		A2B51C8A = new System.Windows.Forms.DataGridViewTextBoxColumn();
		AF2CED05 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		F923DB39 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cPassMail = new System.Windows.Forms.DataGridViewTextBoxColumn();
		D5202DB6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cFa2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		A430FC08 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cProxy = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cDateCreateAcc = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cAvatar = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cProfile = new System.Windows.Forms.DataGridViewTextBoxColumn();
		AEB1560F = new System.Windows.Forms.DataGridViewTextBoxColumn();
		D90F51AD = new System.Windows.Forms.DataGridViewTextBoxColumn();
		E5918781 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
		F200E10A = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cHometown = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cCurrentCity = new System.Windows.Forms.DataGridViewTextBoxColumn();
		B69588B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		ED014A3C = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cBM = new System.Windows.Forms.DataGridViewTextBoxColumn();
		AF952E2E = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cFbBlock = new System.Windows.Forms.DataGridViewTextBoxColumn();
		D2939617 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cDateDelete = new System.Windows.Forms.DataGridViewTextBoxColumn();
		FD25ED0D = new System.Windows.Forms.DataGridViewTextBoxColumn();
		ctmsAcc.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		C7825BB4.SuspendLayout();
		C7AE6699.SuspendLayout();
		panel2.SuspendLayout();
		plQuanLyThuMuc.SuspendLayout();
		panel1.SuspendLayout();
		statusStrip1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).BeginInit();
		SuspendLayout();
		ctmsAcc.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			toolStripMenuItem_1, D828E62A, B9B48F3C, CE014D94, E09B2735, A3AA6989, copyToolStripMenuItem, checkCookieToolStripMenuItem, mnuChucNang, ED9EB421,
			toolStripMenuItem_4
		});
		ctmsAcc.Name = "ctmsAcc";
		ctmsAcc.Size = new System.Drawing.Size(198, 246);
		ctmsAcc.Opening += new System.ComponentModel.CancelEventHandler(AB33F22F);
		toolStripMenuItem_1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[6] { E4B83A36, BD81720E, A980A214, toolStripMenuItem_5, toolStripMenuItem_13, toolStripMenuItem_14 });
		toolStripMenuItem_1.Image = (System.Drawing.Image)resources.GetObject("chọnLiveToolStripMenuItem.Image");
		toolStripMenuItem_1.Name = "chọnLiveToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(197, 22);
		toolStripMenuItem_1.Text = "Chọn";
		E4B83A36.Image = (System.Drawing.Image)resources.GetObject("tấtCảToolStripMenuItem.Image");
		E4B83A36.Name = "tấtCảToolStripMenuItem";
		E4B83A36.Size = new System.Drawing.Size(128, 22);
		E4B83A36.Text = "Tất cả";
		E4B83A36.Click += new System.EventHandler(FA0CDEB4);
		BD81720E.Image = (System.Drawing.Image)resources.GetObject("liveToolStripMenuItem.Image");
		BD81720E.Name = "liveToolStripMenuItem";
		BD81720E.Size = new System.Drawing.Size(128, 22);
		BD81720E.Text = "Bôi đen";
		BD81720E.Click += new System.EventHandler(BD81720E_Click);
		A980A214.Image = (System.Drawing.Image)resources.GetObject("tinhTrangToolStripMenuItem.Image");
		A980A214.Name = "tinhTrangToolStripMenuItem";
		A980A214.Size = new System.Drawing.Size(128, 22);
		A980A214.Text = "Ti\u0300nh tra\u0323ng";
		toolStripMenuItem_5.Image = (System.Drawing.Image)resources.GetObject("trạngTháiToolStripMenuItem.Image");
		toolStripMenuItem_5.Name = "trạngTháiToolStripMenuItem";
		toolStripMenuItem_5.Size = new System.Drawing.Size(128, 22);
		toolStripMenuItem_5.Text = "Trạng thái";
		toolStripMenuItem_5.Click += new System.EventHandler(toolStripMenuItem_5_Click);
		toolStripMenuItem_13.Image = B912121A.Bitmap_16;
		toolStripMenuItem_13.Name = "chDanhSáchTheoUIDEmailToolStripMenuItem";
		toolStripMenuItem_13.Size = new System.Drawing.Size(128, 22);
		toolStripMenuItem_13.Text = "Theo Uid";
		toolStripMenuItem_13.Click += new System.EventHandler(B593AA38);
		toolStripMenuItem_14.Image = (System.Drawing.Image)resources.GetObject("ghiChúToolStripMenuItem.Image");
		toolStripMenuItem_14.Name = "ghiChúToolStripMenuItem";
		toolStripMenuItem_14.Size = new System.Drawing.Size(128, 22);
		toolStripMenuItem_14.Text = "Ghi chu\u0301";
		toolStripMenuItem_14.MouseEnter += new System.EventHandler(B013001D);
		D828E62A.Image = (System.Drawing.Image)resources.GetObject("bỏChọnTấtCảToolStripMenuItem.Image");
		D828E62A.Name = "bỏChọnTấtCảToolStripMenuItem";
		D828E62A.Size = new System.Drawing.Size(197, 22);
		D828E62A.Text = "Bỏ chọn tất cả";
		D828E62A.Click += new System.EventHandler(D828E62A_Click);
		B9B48F3C.Image = B912121A.B6BC02BB;
		B9B48F3C.Name = "toolStripMenuItem1";
		B9B48F3C.Size = new System.Drawing.Size(197, 22);
		B9B48F3C.Text = "Ẩn dòng tích chọn";
		B9B48F3C.Click += new System.EventHandler(B3018229);
		CE014D94.Image = B912121A.B6BC02BB;
		CE014D94.Name = "toolStripMenuItem2";
		CE014D94.Size = new System.Drawing.Size(197, 22);
		CE014D94.Text = "Ẩn dòng không tích";
		CE014D94.Click += new System.EventHandler(D72F8598);
		E09B2735.Image = B912121A.Bitmap_141;
		E09B2735.Name = "khôiPhucTaiKhoanToolStripMenuItem";
		E09B2735.Size = new System.Drawing.Size(197, 22);
		E09B2735.Text = "Khôi phu\u0323c ta\u0300i khoa\u0309n";
		E09B2735.Click += new System.EventHandler(D20833A6);
		A3AA6989.Image = B912121A.D19EA326;
		A3AA6989.Name = "xóaTàiKhoảnToolStripMenuItem";
		A3AA6989.Size = new System.Drawing.Size(197, 22);
		A3AA6989.Text = "Xóa ta\u0300i khoa\u0309n vi\u0303nh viê\u0303n";
		A3AA6989.Click += new System.EventHandler(A3AA6989_Click);
		copyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[17]
		{
			uidToolStripMenuItem, passToolStripMenuItem, tokenToolStripMenuItem, cookieToolStripMenuItem, mailToolStripMenuItem, fAToolStripMenuItem, toolStripMenuItem_7, uidPassToolStripMenuItem, uidPass2FaToolStripMenuItem, mailPassMailToolStripMenuItem,
			emailPassMailMailKpToolStripMenuItem, uidPassTokenCookieToolStripMenuItem, D88739B9, B9BDFBA7, B3097589, proxyToolStripMenuItem1, E71E1610
		});
		copyToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("copyToolStripMenuItem.Image");
		copyToolStripMenuItem.Name = "copyToolStripMenuItem";
		copyToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
		copyToolStripMenuItem.Text = "Copy";
		uidToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("uidToolStripMenuItem.Image");
		uidToolStripMenuItem.Name = "uidToolStripMenuItem";
		uidToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		uidToolStripMenuItem.Text = "Uid";
		uidToolStripMenuItem.Click += new System.EventHandler(B3101290);
		passToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("passToolStripMenuItem.Image");
		passToolStripMenuItem.Name = "passToolStripMenuItem";
		passToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		passToolStripMenuItem.Text = "Pass";
		passToolStripMenuItem.Click += new System.EventHandler(passToolStripMenuItem_Click);
		tokenToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("tokenToolStripMenuItem.Image");
		tokenToolStripMenuItem.Name = "tokenToolStripMenuItem";
		tokenToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		tokenToolStripMenuItem.Text = "Token";
		tokenToolStripMenuItem.Click += new System.EventHandler(FF1CFE0A);
		cookieToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("cookieToolStripMenuItem.Image");
		cookieToolStripMenuItem.Name = "cookieToolStripMenuItem";
		cookieToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		cookieToolStripMenuItem.Text = "Cookie";
		cookieToolStripMenuItem.Click += new System.EventHandler(A5BEC126);
		mailToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("mailToolStripMenuItem.Image");
		mailToolStripMenuItem.Name = "mailToolStripMenuItem";
		mailToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		mailToolStripMenuItem.Text = "Email";
		mailToolStripMenuItem.Click += new System.EventHandler(mailToolStripMenuItem_Click);
		fAToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("fAToolStripMenuItem.Image");
		fAToolStripMenuItem.Name = "fAToolStripMenuItem";
		fAToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		fAToolStripMenuItem.Text = "2FA";
		fAToolStripMenuItem.Click += new System.EventHandler(fAToolStripMenuItem_Click);
		toolStripMenuItem_7.Image = (System.Drawing.Image)resources.GetObject("maBaoMât6SôToolStripMenuItem.Image");
		toolStripMenuItem_7.Name = "maBaoMât6SôToolStripMenuItem";
		toolStripMenuItem_7.Size = new System.Drawing.Size(289, 22);
		toolStripMenuItem_7.Text = "Ma\u0303 ba\u0309o mâ\u0323t 6 sô\u0301 từ 2FA";
		toolStripMenuItem_7.Click += new System.EventHandler(toolStripMenuItem_7_Click);
		uidPassToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("uidPassToolStripMenuItem.Image");
		uidPassToolStripMenuItem.Name = "uidPassToolStripMenuItem";
		uidPassToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		uidPassToolStripMenuItem.Text = "Uid|Pass";
		uidPassToolStripMenuItem.Click += new System.EventHandler(uidPassToolStripMenuItem_Click);
		uidPass2FaToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("uidPass2FaToolStripMenuItem.Image");
		uidPass2FaToolStripMenuItem.Name = "uidPass2FaToolStripMenuItem";
		uidPass2FaToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		uidPass2FaToolStripMenuItem.Text = "Uid|Pass|2Fa";
		uidPass2FaToolStripMenuItem.Click += new System.EventHandler(uidPass2FaToolStripMenuItem_Click);
		mailPassMailToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("mailPassMailToolStripMenuItem.Image");
		mailPassMailToolStripMenuItem.Name = "mailPassMailToolStripMenuItem";
		mailPassMailToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		mailPassMailToolStripMenuItem.Text = "Mail|Pass mail";
		mailPassMailToolStripMenuItem.Click += new System.EventHandler(mailPassMailToolStripMenuItem_Click);
		emailPassMailMailKpToolStripMenuItem.Image = B912121A.C01F30BD;
		emailPassMailMailKpToolStripMenuItem.Name = "emailPassMailMailKpToolStripMenuItem";
		emailPassMailMailKpToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		emailPassMailMailKpToolStripMenuItem.Text = "Email|PassMail|MailKp";
		emailPassMailMailKpToolStripMenuItem.Click += new System.EventHandler(emailPassMailMailKpToolStripMenuItem_Click);
		uidPassTokenCookieToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("uidPassTokenCookieToolStripMenuItem.Image");
		uidPassTokenCookieToolStripMenuItem.Name = "uidPassTokenCookieToolStripMenuItem";
		uidPassTokenCookieToolStripMenuItem.Size = new System.Drawing.Size(289, 22);
		uidPassTokenCookieToolStripMenuItem.Text = "Uid|Pass|Token|Cookie";
		uidPassTokenCookieToolStripMenuItem.Click += new System.EventHandler(uidPassTokenCookieToolStripMenuItem_Click);
		D88739B9.Image = (System.Drawing.Image)resources.GetObject("uidPassTokenCookieMailPassMailToolStripMenuItem.Image");
		D88739B9.Name = "uidPassTokenCookieMailPassMailToolStripMenuItem";
		D88739B9.Size = new System.Drawing.Size(289, 22);
		D88739B9.Text = "Uid|Pass|Token|Cookie|Mail|Pass mail";
		D88739B9.Click += new System.EventHandler(D88739B9_Click);
		B9BDFBA7.Image = (System.Drawing.Image)resources.GetObject("uidPassTokenCookieMailPassMail2faToolStripMenuItem.Image");
		B9BDFBA7.Name = "uidPassTokenCookieMailPassMail2faToolStripMenuItem";
		B9BDFBA7.Size = new System.Drawing.Size(289, 22);
		B9BDFBA7.Text = "Uid|Pass|Token|Cookie|Mail|Pass mail|2fa";
		B9BDFBA7.Click += new System.EventHandler(A0BFFAAA);
		B3097589.Image = (System.Drawing.Image)resources.GetObject("useragentToolStripMenuItem1.Image");
		B3097589.Name = "useragentToolStripMenuItem1";
		B3097589.Size = new System.Drawing.Size(289, 22);
		B3097589.Text = "Useragent";
		B3097589.Click += new System.EventHandler(B3097589_Click);
		proxyToolStripMenuItem1.Image = (System.Drawing.Image)resources.GetObject("proxyToolStripMenuItem1.Image");
		proxyToolStripMenuItem1.Name = "proxyToolStripMenuItem1";
		proxyToolStripMenuItem1.Size = new System.Drawing.Size(289, 22);
		proxyToolStripMenuItem1.Text = "Proxy";
		proxyToolStripMenuItem1.Click += new System.EventHandler(FB36EFBD);
		E71E1610.Image = (System.Drawing.Image)resources.GetObject("đinhDangKhacToolStripMenuItem.Image");
		E71E1610.Name = "đinhDangKhacToolStripMenuItem";
		E71E1610.Size = new System.Drawing.Size(289, 22);
		E71E1610.Text = "Other...";
		E71E1610.Click += new System.EventHandler(F29A3093);
		checkCookieToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { toolStripMenuItem_6, E80B998C, toolStripMenuItem_3, toolStripMenuItem_2, checkAvatarToolStripMenuItem, checkProfileToolStripMenuItem1, toolStripMenuItem_9, checkProxyToolStripMenuItem });
		checkCookieToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("checkCookieToolStripMenuItem.Image");
		checkCookieToolStripMenuItem.Name = "checkCookieToolStripMenuItem";
		checkCookieToolStripMenuItem.Size = new System.Drawing.Size(197, 22);
		checkCookieToolStripMenuItem.Text = "Kiểm tra tài khoản";
		checkCookieToolStripMenuItem.Click += new System.EventHandler(A40DAB86);
		toolStripMenuItem_6.Name = "kiểmTraWallToolStripMenuItem";
		toolStripMenuItem_6.Size = new System.Drawing.Size(199, 22);
		toolStripMenuItem_6.Text = "Check Wall";
		toolStripMenuItem_6.ToolTipText = "Không cần dùng token";
		toolStripMenuItem_6.Click += new System.EventHandler(toolStripMenuItem_6_Click);
		E80B998C.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { EE0B37A3, toolStripMenuItem_12 });
		E80B998C.Name = "checkInfoUIDToolStripMenuItem";
		E80B998C.Size = new System.Drawing.Size(199, 22);
		E80B998C.Text = "Check Info Uid";
		E80B998C.ToolTipText = "Không cần dùng token\r\nCâ\u0323p nhâ\u0323t thông tin: Ho\u0323 tên, Giớ\u0301i ti\u0301nh, [Email], [Ba\u0323n be\u0300], [Nho\u0301m], [Nga\u0300y sinh]";
		EE0B37A3.Name = "sửDụngIPMáyToolStripMenuItem";
		EE0B37A3.Size = new System.Drawing.Size(190, 22);
		EE0B37A3.Text = "Không đổi IP";
		EE0B37A3.Click += new System.EventHandler(EE0B37A3_Click);
		toolStripMenuItem_12.Name = "sửDụngProxyĐãGánToolStripMenuItem";
		toolStripMenuItem_12.Size = new System.Drawing.Size(190, 22);
		toolStripMenuItem_12.Text = "Sử dụng proxy đã gán";
		toolStripMenuItem_12.Click += new System.EventHandler(EE929181);
		toolStripMenuItem_3.Name = "kiểmTraTokenToolStripMenuItem";
		toolStripMenuItem_3.Size = new System.Drawing.Size(199, 22);
		toolStripMenuItem_3.Text = "Check Token";
		toolStripMenuItem_3.Click += new System.EventHandler(E889CBB0);
		toolStripMenuItem_2.Name = "kiểmTraCookieToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(199, 22);
		toolStripMenuItem_2.Text = "Check Cookie";
		toolStripMenuItem_2.Click += new System.EventHandler(FC19223F);
		checkAvatarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { toolStripMenuItem_15, toolStripMenuItem_16 });
		checkAvatarToolStripMenuItem.Name = "checkAvatarToolStripMenuItem";
		checkAvatarToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
		checkAvatarToolStripMenuItem.Text = "Check Avatar";
		toolStripMenuItem_15.Name = "khôngĐổiIPToolStripMenuItem";
		toolStripMenuItem_15.Size = new System.Drawing.Size(190, 22);
		toolStripMenuItem_15.Text = "Không đổi IP";
		toolStripMenuItem_15.Click += new System.EventHandler(D6A1C0A4);
		toolStripMenuItem_16.Name = "sửDụngProxyĐãGánToolStripMenuItem1";
		toolStripMenuItem_16.Size = new System.Drawing.Size(190, 22);
		toolStripMenuItem_16.Text = "Sử dụng proxy đã gán";
		toolStripMenuItem_16.Click += new System.EventHandler(toolStripMenuItem_16_Click);
		checkProfileToolStripMenuItem1.Name = "checkProfileToolStripMenuItem1";
		checkProfileToolStripMenuItem1.Size = new System.Drawing.Size(199, 22);
		checkProfileToolStripMenuItem1.Text = "Check Profile";
		checkProfileToolStripMenuItem1.Click += new System.EventHandler(A484C492_Click);
		toolStripMenuItem_9.Name = "kiểmTraMailpassMailToolStripMenuItem";
		toolStripMenuItem_9.Size = new System.Drawing.Size(199, 22);
		toolStripMenuItem_9.Text = "Check Connect hotmail";
		toolStripMenuItem_9.Click += new System.EventHandler(toolStripMenuItem_9_Click);
		checkProxyToolStripMenuItem.Name = "checkProxyToolStripMenuItem";
		checkProxyToolStripMenuItem.Size = new System.Drawing.Size(199, 22);
		checkProxyToolStripMenuItem.Text = "Check Proxy";
		checkProxyToolStripMenuItem.Click += new System.EventHandler(CC01A728);
		mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { lToolStripMenuItem, locTrungToolStripMenuItem });
		mnuChucNang.Image = (System.Drawing.Image)resources.GetObject("mnuChucNang.Image");
		mnuChucNang.Name = "mnuChucNang";
		mnuChucNang.Size = new System.Drawing.Size(197, 22);
		mnuChucNang.Text = "Chức năng";
		lToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("lToolStripMenuItem.Image");
		lToolStripMenuItem.Name = "lToolStripMenuItem";
		lToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
		lToolStripMenuItem.Text = "Lọc tài khoản theo Uid";
		lToolStripMenuItem.Click += new System.EventHandler(lToolStripMenuItem_Click);
		locTrungToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("locTrungToolStripMenuItem.Image");
		locTrungToolStripMenuItem.Name = "locTrungToolStripMenuItem";
		locTrungToolStripMenuItem.Size = new System.Drawing.Size(207, 22);
		locTrungToolStripMenuItem.Text = "Lọc tài khoản trùng nhau";
		locTrungToolStripMenuItem.Click += new System.EventHandler(EA99A032);
		ED9EB421.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { A484C492, C43BECBD, donDepProfileToolStripMenuItem, D39C843C });
		ED9EB421.Image = (System.Drawing.Image)resources.GetObject("profileToolStripMenuItem.Image");
		ED9EB421.Name = "profileToolStripMenuItem";
		ED9EB421.Size = new System.Drawing.Size(197, 22);
		ED9EB421.Text = "Profile Chrome";
		A484C492.Image = (System.Drawing.Image)resources.GetObject("checkProfileToolStripMenuItem.Image");
		A484C492.Name = "checkProfileToolStripMenuItem";
		A484C492.Size = new System.Drawing.Size(167, 22);
		A484C492.Text = "Check profile";
		A484C492.Click += new System.EventHandler(A484C492_Click);
		C43BECBD.Image = (System.Drawing.Image)resources.GetObject("xóaProfileToolStripMenuItem.Image");
		C43BECBD.Name = "xóaProfileToolStripMenuItem";
		C43BECBD.Size = new System.Drawing.Size(167, 22);
		C43BECBD.Text = "Xóa profile";
		C43BECBD.Click += new System.EventHandler(DC3D4C18);
		donDepProfileToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("donDepProfileToolStripMenuItem.Image");
		donDepProfileToolStripMenuItem.Name = "donDepProfileToolStripMenuItem";
		donDepProfileToolStripMenuItem.Size = new System.Drawing.Size(167, 22);
		donDepProfileToolStripMenuItem.Text = "Do\u0323n de\u0323p profile";
		donDepProfileToolStripMenuItem.Click += new System.EventHandler(donDepProfileToolStripMenuItem_Click);
		D39C843C.Image = (System.Drawing.Image)resources.GetObject("xóaCacheToolStripMenuItem.Image");
		D39C843C.Name = "xóaCacheToolStripMenuItem";
		D39C843C.Size = new System.Drawing.Size(167, 22);
		D39C843C.Text = "Xóa Cache Profile";
		D39C843C.Click += new System.EventHandler(D39C843C_Click);
		toolStripMenuItem_4.Image = (System.Drawing.Image)resources.GetObject("tảiLạiDanhSáchToolStripMenuItem.Image");
		toolStripMenuItem_4.Name = "tảiLạiDanhSáchToolStripMenuItem";
		toolStripMenuItem_4.Size = new System.Drawing.Size(197, 22);
		toolStripMenuItem_4.Text = "Tải lại danh sách";
		toolStripMenuItem_4.Click += new System.EventHandler(B192A196);
		D4055D36.Name = "getTokenEAAAAUToolStripMenuItem";
		D4055D36.Size = new System.Drawing.Size(253, 22);
		D4055D36.Text = "Get Token EAAAAU";
		getTokenEAAAAUBToolStripMenuItem.Name = "getTokenEAAAAUBToolStripMenuItem";
		getTokenEAAAAUBToolStripMenuItem.Size = new System.Drawing.Size(253, 22);
		getTokenEAAAAUBToolStripMenuItem.Text = "Get Token EAAAAU + Bật 2FA";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(A20EBA84);
		pnlHeader.Controls.Add(btnClose);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(2, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(1220, 29);
		pnlHeader.TabIndex = 0;
		pnlHeader.DoubleClick += new System.EventHandler(E72DAFA9);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Arrow;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(6, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 12;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(C582BCA5);
		pictureBox1.DoubleClick += new System.EventHandler(pictureBox1_DoubleClick);
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(1124, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 29);
		btnMinimize.TabIndex = 0;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		A20EBA84.Cursor = System.Windows.Forms.Cursors.Hand;
		A20EBA84.Dock = System.Windows.Forms.DockStyle.Right;
		A20EBA84.FlatAppearance.BorderSize = 0;
		A20EBA84.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		A20EBA84.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A20EBA84.ForeColor = System.Drawing.Color.White;
		A20EBA84.Image = (System.Drawing.Image)resources.GetObject("btnMaximize.Image");
		A20EBA84.Location = new System.Drawing.Point(1156, 0);
		A20EBA84.Name = "btnMaximize";
		A20EBA84.Size = new System.Drawing.Size(32, 29);
		A20EBA84.TabIndex = 1;
		A20EBA84.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		A20EBA84.UseVisualStyleBackColor = true;
		A20EBA84.Click += new System.EventHandler(A20EBA84_Click);
		btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
		btnClose.Dock = System.Windows.Forms.DockStyle.Right;
		btnClose.FlatAppearance.BorderSize = 0;
		btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnClose.ForeColor = System.Drawing.Color.White;
		btnClose.Image = (System.Drawing.Image)resources.GetObject("btnClose.Image");
		btnClose.Location = new System.Drawing.Point(1188, 0);
		btnClose.Name = "btnClose";
		btnClose.Size = new System.Drawing.Size(32, 29);
		btnClose.TabIndex = 2;
		btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnClose.UseVisualStyleBackColor = true;
		btnClose.Click += new System.EventHandler(btnClose_Click);
		bunifuCustomLabel1.AutoSize = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(43, 6);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(185, 16);
		bunifuCustomLabel1.TabIndex = 3;
		bunifuCustomLabel1.Text = "Danh sách tài khoản đã xóa";
		bunifuCustomLabel1.DoubleClick += new System.EventHandler(bunifuCustomLabel1_DoubleClick);
		C7825BB4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C7825BB4.BackColor = System.Drawing.Color.White;
		C7825BB4.BorderRadius = 0;
		C7825BB4.BottomSahddow = true;
		C7825BB4.color = System.Drawing.Color.DarkRed;
		C7825BB4.Controls.Add(pnlHeader);
		C7825BB4.LeftSahddow = false;
		C7825BB4.Location = new System.Drawing.Point(1, 0);
		C7825BB4.Name = "bunifuCards1";
		C7825BB4.RightSahddow = true;
		C7825BB4.ShadowDepth = 20;
		C7825BB4.Size = new System.Drawing.Size(1223, 38);
		C7825BB4.TabIndex = 0;
		C7AE6699.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C7AE6699.AutoSize = false;
		C7AE6699.Dock = System.Windows.Forms.DockStyle.None;
		C7AE6699.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C7AE6699.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { toolStripMenuItem_0, toolStripMenuItem_8, FAB154AA, toolStripMenuItem_11 });
		C7AE6699.Location = new System.Drawing.Point(1, 37);
		C7AE6699.Name = "menuStrip1";
		C7AE6699.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		C7AE6699.Size = new System.Drawing.Size(1221, 25);
		C7AE6699.Stretch = false;
		C7AE6699.TabIndex = 1;
		C7AE6699.Text = "menuStrip1";
		toolStripMenuItem_0.Image = (System.Drawing.Image)resources.GetObject("hệThốngToolStripMenuItem.Image");
		toolStripMenuItem_0.Name = "hệThốngToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(123, 21);
		toolStripMenuItem_0.Text = "Câ\u0301u hi\u0300nh chung";
		toolStripMenuItem_0.Click += new System.EventHandler(toolStripMenuItem_0_Click);
		toolStripMenuItem_8.Image = (System.Drawing.Image)resources.GetObject("thoátToolStripMenuItem.Image");
		toolStripMenuItem_8.Name = "thoátToolStripMenuItem";
		toolStripMenuItem_8.Size = new System.Drawing.Size(131, 21);
		toolStripMenuItem_8.Text = "Câ\u0301u hi\u0300nh hiê\u0309n thi\u0323";
		toolStripMenuItem_8.Click += new System.EventHandler(toolStripMenuItem_8_Click);
		FAB154AA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[7] { E3B3D008, checkProxyToolStripMenuItem1, checkHotmailToolStripMenuItem, toolStripMenuItem_10, ADB0FC80, CBB156BF, D21E843A });
		FAB154AA.Image = (System.Drawing.Image)resources.GetObject("tiệnÍchToolStripMenuItem.Image");
		FAB154AA.Name = "tiệnÍchToolStripMenuItem";
		FAB154AA.Size = new System.Drawing.Size(80, 21);
		FAB154AA.Text = "Tiện ích";
		E3B3D008.Image = (System.Drawing.Image)resources.GetObject("checkLiveUidToolStripMenuItem.Image");
		E3B3D008.Name = "checkLiveUidToolStripMenuItem";
		E3B3D008.Size = new System.Drawing.Size(204, 22);
		E3B3D008.Text = "Check Live Uid";
		E3B3D008.Click += new System.EventHandler(D918A6B2);
		checkProxyToolStripMenuItem1.Image = (System.Drawing.Image)resources.GetObject("checkProxyToolStripMenuItem1.Image");
		checkProxyToolStripMenuItem1.Name = "checkProxyToolStripMenuItem1";
		checkProxyToolStripMenuItem1.Size = new System.Drawing.Size(204, 22);
		checkProxyToolStripMenuItem1.Text = "Check Proxy";
		checkProxyToolStripMenuItem1.Click += new System.EventHandler(checkProxyToolStripMenuItem1_Click);
		checkHotmailToolStripMenuItem.Image = (System.Drawing.Image)resources.GetObject("checkHotmailToolStripMenuItem.Image");
		checkHotmailToolStripMenuItem.Name = "checkHotmailToolStripMenuItem";
		checkHotmailToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
		checkHotmailToolStripMenuItem.Text = "Check Connect hotmail";
		checkHotmailToolStripMenuItem.Click += new System.EventHandler(checkHotmailToolStripMenuItem_Click);
		toolStripMenuItem_10.Image = (System.Drawing.Image)resources.GetObject("lọcTrùngDữLiệuToolStripMenuItem.Image");
		toolStripMenuItem_10.Name = "lọcTrùngDữLiệuToolStripMenuItem";
		toolStripMenuItem_10.Size = new System.Drawing.Size(204, 22);
		toolStripMenuItem_10.Text = "Lọc trùng dữ liệu";
		toolStripMenuItem_10.Click += new System.EventHandler(toolStripMenuItem_10_Click);
		ADB0FC80.Image = (System.Drawing.Image)resources.GetObject("xửLýChuỗiOnlineToolStripMenuItem.Image");
		ADB0FC80.Name = "xửLýChuỗiOnlineToolStripMenuItem";
		ADB0FC80.Size = new System.Drawing.Size(204, 22);
		ADB0FC80.Text = "Xử lý chuỗi cơ bản";
		ADB0FC80.Click += new System.EventHandler(DA2E8996);
		CBB156BF.Image = B912121A.FD31CDAC;
		CBB156BF.Name = "checkStatusXproxyToolStripMenuItem";
		CBB156BF.Size = new System.Drawing.Size(204, 22);
		CBB156BF.Text = "Check Xproxy";
		CBB156BF.Click += new System.EventHandler(DCBA359E);
		D21E843A.Image = B912121A.C9970E26;
		D21E843A.Name = "testSpinTextToolStripMenuItem";
		D21E843A.Size = new System.Drawing.Size(204, 22);
		D21E843A.Text = "Test Spin Content";
		D21E843A.Click += new System.EventHandler(A5AD683D);
		toolStripMenuItem_11.Image = (System.Drawing.Image)resources.GetObject("liênHệToolStripMenuItem.Image");
		toolStripMenuItem_11.Name = "liênHệToolStripMenuItem";
		toolStripMenuItem_11.Size = new System.Drawing.Size(76, 21);
		toolStripMenuItem_11.Text = "Liên hệ";
		toolStripMenuItem_11.Click += new System.EventHandler(toolStripMenuItem_11_Click);
		AEB26831.Fixed = true;
		AEB26831.Horizontal = true;
		AEB26831.TargetControl = bunifuCustomLabel1;
		AEB26831.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 30000;
		toolTip_0.InitialDelay = 0;
		toolTip_0.ReshowDelay = 40;
		E7BF120D.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnLoadAcc.BackgroundImage");
		E7BF120D.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		E7BF120D.Cursor = System.Windows.Forms.Cursors.Hand;
		E7BF120D.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		E7BF120D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E7BF120D.Location = new System.Drawing.Point(395, 2);
		E7BF120D.Name = "btnLoadAcc";
		E7BF120D.Size = new System.Drawing.Size(25, 25);
		E7BF120D.TabIndex = 6;
		toolTip_0.SetToolTip(E7BF120D, "Load lại danh sách");
		E7BF120D.Click += new System.EventHandler(C43CE69D);
		C882F7BB.AccessibleName = "New item selection";
		C882F7BB.AccessibleRole = System.Windows.Forms.AccessibleRole.ButtonDropDown;
		C882F7BB.AutoSize = false;
		C882F7BB.BackColor = System.Drawing.SystemColors.Control;
		C882F7BB.Dock = System.Windows.Forms.DockStyle.None;
		C882F7BB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C882F7BB.Location = new System.Drawing.Point(0, 0);
		C882F7BB.Name = "miniToolStrip";
		C882F7BB.Size = new System.Drawing.Size(1222, 22);
		C882F7BB.SizingGrip = false;
		C882F7BB.TabIndex = 9;
		toolStripStatusLabel4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel4.Name = "toolStripStatusLabel4";
		toolStripStatusLabel4.Size = new System.Drawing.Size(59, 17);
		toolStripStatusLabel4.Text = "Bôi đen:";
		lblCountHighline.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountHighline.ForeColor = System.Drawing.Color.Blue;
		lblCountHighline.Name = "lblCountHighline";
		lblCountHighline.Size = new System.Drawing.Size(15, 17);
		lblCountHighline.Text = "0";
		toolStripStatusLabel5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel5.Name = "toolStripStatusLabel5";
		toolStripStatusLabel5.Size = new System.Drawing.Size(65, 17);
		toolStripStatusLabel5.Text = "Đã chọn:";
		lblCountSelect.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountSelect.ForeColor = System.Drawing.Color.FromArgb(0, 64, 0);
		lblCountSelect.Name = "lblCountSelect";
		lblCountSelect.Size = new System.Drawing.Size(15, 17);
		lblCountSelect.Text = "0";
		toolStripStatusLabel7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel7.Name = "toolStripStatusLabel7";
		toolStripStatusLabel7.Size = new System.Drawing.Size(52, 17);
		toolStripStatusLabel7.Text = "Tất cả:";
		C2BC041B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		C2BC041B.ForeColor = System.Drawing.Color.Maroon;
		C2BC041B.Name = "lblCountTotal";
		C2BC041B.Size = new System.Drawing.Size(15, 17);
		C2BC041B.Text = "0";
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(FA1CBB87);
		panel2.Controls.Add(cbbSearch);
		panel2.Controls.Add(txbSearch);
		panel2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		panel2.Location = new System.Drawing.Point(8, 71);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(269, 31);
		panel2.TabIndex = 10;
		FA1CBB87.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		FA1CBB87.BackgroundImage = B912121A.E4305680;
		FA1CBB87.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		FA1CBB87.Cursor = System.Windows.Forms.Cursors.Hand;
		FA1CBB87.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		FA1CBB87.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		FA1CBB87.Location = new System.Drawing.Point(240, 3);
		FA1CBB87.Name = "BtnSearch";
		FA1CBB87.Size = new System.Drawing.Size(24, 23);
		FA1CBB87.TabIndex = 3;
		FA1CBB87.Click += new System.EventHandler(FA1CBB87_Click);
		cbbSearch.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbSearch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbSearch.DropDownWidth = 100;
		cbbSearch.FormattingEnabled = true;
		cbbSearch.Location = new System.Drawing.Point(3, 3);
		cbbSearch.Name = "cbbSearch";
		cbbSearch.Size = new System.Drawing.Size(86, 24);
		cbbSearch.TabIndex = 0;
		txbSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txbSearch.BorderColor = System.Drawing.Color.SeaGreen;
		txbSearch.ForeColor = System.Drawing.SystemColors.WindowText;
		txbSearch.Location = new System.Drawing.Point(95, 3);
		txbSearch.Name = "txbSearch";
		txbSearch.Size = new System.Drawing.Size(139, 23);
		txbSearch.TabIndex = 1;
		txbSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(F9B7DCA6);
		plQuanLyThuMuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plQuanLyThuMuc.Controls.Add(cbbTinhTrang);
		plQuanLyThuMuc.Controls.Add(E7BF120D);
		plQuanLyThuMuc.Controls.Add(label1);
		plQuanLyThuMuc.Controls.Add(label2);
		plQuanLyThuMuc.Controls.Add(cbbThuMuc);
		plQuanLyThuMuc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		plQuanLyThuMuc.Location = new System.Drawing.Point(283, 71);
		plQuanLyThuMuc.Name = "plQuanLyThuMuc";
		plQuanLyThuMuc.Size = new System.Drawing.Size(424, 31);
		plQuanLyThuMuc.TabIndex = 10;
		cbbTinhTrang.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbTinhTrang.DropDownWidth = 300;
		cbbTinhTrang.FormattingEnabled = true;
		cbbTinhTrang.ItemHeight = 16;
		cbbTinhTrang.Items.AddRange(new object[1] { "[Tất cả tình trạng]" });
		cbbTinhTrang.Location = new System.Drawing.Point(268, 3);
		cbbTinhTrang.Name = "cbbTinhTrang";
		cbbTinhTrang.Size = new System.Drawing.Size(121, 24);
		cbbTinhTrang.TabIndex = 3;
		cbbTinhTrang.SelectedIndexChanged += new System.EventHandler(CA0BD9A2);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(-1, 6);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(63, 16);
		label1.TabIndex = 0;
		label1.Text = "Thư mục:";
		label2.AutoSize = true;
		label2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label2.Location = new System.Drawing.Point(232, 5);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(31, 16);
		label2.TabIndex = 2;
		label2.Text = "Lọc:";
		cbbThuMuc.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbThuMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbThuMuc.DropDownWidth = 350;
		cbbThuMuc.FormattingEnabled = true;
		cbbThuMuc.ItemHeight = 16;
		cbbThuMuc.Location = new System.Drawing.Point(63, 3);
		cbbThuMuc.Name = "cbbThuMuc";
		cbbThuMuc.Size = new System.Drawing.Size(167, 24);
		cbbThuMuc.TabIndex = 1;
		cbbThuMuc.SelectedIndexChanged += new System.EventHandler(cbbThuMuc_SelectedIndexChanged);
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(B393CA02);
		panel1.Controls.Add(E10D1E3D);
		panel1.Controls.Add(plQuanLyThuMuc);
		panel1.Controls.Add(panel2);
		panel1.Controls.Add(statusStrip1);
		panel1.Controls.Add(dtgvAcc);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(1224, 610);
		panel1.TabIndex = 11;
		B393CA02.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		B393CA02.BackColor = System.Drawing.Color.White;
		B393CA02.Cursor = System.Windows.Forms.Cursors.Hand;
		B393CA02.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		B393CA02.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B393CA02.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B393CA02.Image = B912121A.D19EA326;
		B393CA02.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		B393CA02.Location = new System.Drawing.Point(1011, 70);
		B393CA02.Name = "button3";
		B393CA02.Size = new System.Drawing.Size(201, 32);
		B393CA02.TabIndex = 13;
		B393CA02.Text = "Xo\u0301a ta\u0300i khoa\u0309n vi\u0303nh viê\u0303n";
		B393CA02.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		B393CA02.UseVisualStyleBackColor = true;
		B393CA02.Click += new System.EventHandler(A50B8F9B);
		E10D1E3D.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E10D1E3D.BackColor = System.Drawing.Color.White;
		E10D1E3D.Cursor = System.Windows.Forms.Cursors.Hand;
		E10D1E3D.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		E10D1E3D.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E10D1E3D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E10D1E3D.Image = B912121A.Bitmap_141;
		E10D1E3D.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		E10D1E3D.Location = new System.Drawing.Point(847, 70);
		E10D1E3D.Name = "button9";
		E10D1E3D.Size = new System.Drawing.Size(158, 32);
		E10D1E3D.TabIndex = 14;
		E10D1E3D.Text = "Khôi phu\u0323c ta\u0300i khoa\u0309n";
		E10D1E3D.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		E10D1E3D.UseVisualStyleBackColor = true;
		E10D1E3D.Click += new System.EventHandler(E10D1E3D_Click);
		statusStrip1.BackColor = System.Drawing.SystemColors.Control;
		statusStrip1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { toolStripStatusLabel4, lblCountHighline, toolStripStatusLabel5, lblCountSelect, toolStripStatusLabel7, C2BC041B });
		statusStrip1.Location = new System.Drawing.Point(0, 586);
		statusStrip1.Name = "statusStrip1";
		statusStrip1.Size = new System.Drawing.Size(1222, 22);
		statusStrip1.SizingGrip = false;
		statusStrip1.TabIndex = 9;
		statusStrip1.Text = "statusStrip1";
		statusStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(EC846233);
		dtgvAcc.AllowUserToAddRows = false;
		dtgvAcc.AllowUserToDeleteRows = false;
		dtgvAcc.AllowUserToResizeRows = false;
		dtgvAcc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		dtgvAcc.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dtgvAcc.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvAcc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgvAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvAcc.Columns.AddRange(cChose, cStt, cId, FDAEB209, cToken, C0A5E39D, FD971820, cPhone, cName, cFollow, cFriend, cGroup, cPage, cPagePro5, cBirthday, A2B51C8A, AF2CED05, F923DB39, cPassMail, D5202DB6, cFa2, A430FC08, cProxy, cDateCreateAcc, cAvatar, cProfile, AEB1560F, D90F51AD, E5918781, cGhiChu, F200E10A, cHometown, cCurrentCity, B69588B6, ED014A3C, cBM, AF952E2E, cFbBlock, D2939617, cDateDelete, FD25ED0D);
		dtgvAcc.ContextMenuStrip = ctmsAcc;
		dtgvAcc.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvAcc.Location = new System.Drawing.Point(8, 108);
		dtgvAcc.Name = "dtgvAcc";
		dtgvAcc.RowHeadersVisible = false;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dtgvAcc.RowsDefaultCellStyle = dataGridViewCellStyle2;
		dtgvAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvAcc.Size = new System.Drawing.Size(1204, 475);
		dtgvAcc.TabIndex = 0;
		dtgvAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(AB800183);
		dtgvAcc.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellDoubleClick);
		dtgvAcc.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(B53F27B5);
		dtgvAcc.SelectionChanged += new System.EventHandler(dtgvAcc_SelectionChanged);
		dtgvAcc.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dtgvAcc_SortCompare);
		dtgvAcc.KeyDown += new System.Windows.Forms.KeyEventHandler(D4BD9180);
		cChose.HeaderText = "Chọn";
		cChose.Name = "cChose";
		cChose.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		cChose.Width = 40;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		cStt.DefaultCellStyle = dataGridViewCellStyle3;
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.Width = 35;
		cId.HeaderText = "Id";
		cId.Name = "cId";
		cId.Visible = false;
		cId.Width = 90;
		FDAEB209.HeaderText = "UID";
		FDAEB209.Name = "cUid";
		FDAEB209.Width = 80;
		cToken.HeaderText = "Token";
		cToken.Name = "cToken";
		cToken.Width = 70;
		C0A5E39D.HeaderText = "Cookie";
		C0A5E39D.Name = "cCookies";
		C0A5E39D.Width = 70;
		FD971820.HeaderText = "Email";
		FD971820.Name = "cEmail";
		FD971820.Width = 60;
		cPhone.HeaderText = "Phone";
		cPhone.Name = "cPhone";
		cPhone.Visible = false;
		cPhone.Width = 90;
		cName.HeaderText = "Tên";
		cName.Name = "cName";
		cName.Width = 70;
		cFollow.HeaderText = "Theo do\u0303i";
		cFollow.Name = "cFollow";
		cFollow.Visible = false;
		cFollow.Width = 85;
		cFriend.HeaderText = "Ba\u0323n be\u0300";
		cFriend.Name = "cFriend";
		cFriend.Width = 75;
		cGroup.HeaderText = "Nho\u0301m";
		cGroup.Name = "cGroup";
		cGroup.Visible = false;
		cGroup.Width = 60;
		cPage.HeaderText = "Page";
		cPage.Name = "cPage";
		cPage.Visible = false;
		cPage.Width = 60;
		cPagePro5.HeaderText = "Page pro5";
		cPagePro5.Name = "cPagePro5";
		cPagePro5.Visible = false;
		cBirthday.HeaderText = "Nga\u0300y sinh";
		cBirthday.Name = "cBirthday";
		cBirthday.Width = 90;
		A2B51C8A.HeaderText = "Giới Tính";
		A2B51C8A.Name = "cGender";
		A2B51C8A.Width = 82;
		AF2CED05.HeaderText = "Mật khẩu";
		AF2CED05.Name = "cPassword";
		AF2CED05.Visible = false;
		AF2CED05.Width = 85;
		F923DB39.HeaderText = "Email khôi phục";
		F923DB39.Name = "cMailRecovery";
		F923DB39.Visible = false;
		F923DB39.Width = 125;
		cPassMail.HeaderText = "Mật khẩu mail";
		cPassMail.Name = "cPassMail";
		cPassMail.Visible = false;
		cPassMail.Width = 120;
		D5202DB6.HeaderText = "OAuth2";
		D5202DB6.Name = "cOAuth2";
		D5202DB6.Visible = false;
		D5202DB6.Width = 70;
		cFa2.HeaderText = "Mã 2FA";
		cFa2.Name = "cFa2";
		cFa2.Width = 80;
		A430FC08.HeaderText = "Useragent";
		A430FC08.Name = "cUseragent";
		A430FC08.Visible = false;
		A430FC08.Width = 70;
		cProxy.HeaderText = "Proxy";
		cProxy.Name = "cProxy";
		cProxy.Visible = false;
		cProxy.Width = 55;
		cDateCreateAcc.HeaderText = "Nga\u0300y ta\u0323o";
		cDateCreateAcc.Name = "cDateCreateAcc";
		cDateCreateAcc.Visible = false;
		cDateCreateAcc.Width = 85;
		cAvatar.HeaderText = "Avatar";
		cAvatar.Name = "cAvatar";
		cAvatar.Visible = false;
		cAvatar.Width = 50;
		cProfile.HeaderText = "Profile";
		cProfile.Name = "cProfile";
		cProfile.Visible = false;
		cProfile.Width = 50;
		AEB1560F.HeaderText = "Thư mục";
		AEB1560F.Name = "cThuMuc";
		AEB1560F.Visible = false;
		D90F51AD.HeaderText = "Lâ\u0300n tương ta\u0301c cuô\u0301i";
		D90F51AD.Name = "cInteractEnd";
		D90F51AD.Visible = false;
		D90F51AD.Width = 160;
		E5918781.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		E5918781.HeaderText = "Tình Trạng";
		E5918781.Name = "cInfo";
		E5918781.Visible = false;
		cGhiChu.HeaderText = "Ghi Chú";
		cGhiChu.Name = "cGhiChu";
		cGhiChu.Visible = false;
		cGhiChu.Width = 90;
		F200E10A.HeaderText = "Location";
		F200E10A.Name = "cLocation";
		F200E10A.Visible = false;
		F200E10A.Width = 80;
		cHometown.HeaderText = "Hometown";
		cHometown.Name = "cHometown";
		cHometown.Visible = false;
		cHometown.Width = 90;
		cCurrentCity.HeaderText = "Current City";
		cCurrentCity.Name = "cCurrentCity";
		cCurrentCity.Visible = false;
		B69588B6.HeaderText = "Dating";
		B69588B6.Name = "cDating";
		B69588B6.Visible = false;
		ED014A3C.HeaderText = "Ads";
		ED014A3C.Name = "cAds";
		ED014A3C.Visible = false;
		cBM.HeaderText = "BM";
		cBM.Name = "cBM";
		cBM.Visible = false;
		AF952E2E.HeaderText = "Wall Posts";
		AF952E2E.Name = "cWallPosts";
		AF952E2E.Visible = false;
		cFbBlock.HeaderText = "Fb Block";
		cFbBlock.Name = "cFbBlock";
		cFbBlock.Visible = false;
		D2939617.HeaderText = "Job";
		D2939617.Name = "cJob";
		D2939617.Visible = false;
		cDateDelete.HeaderText = "Thơ\u0300i gian xo\u0301a";
		cDateDelete.Name = "cDateDelete";
		cDateDelete.Width = 115;
		FD25ED0D.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		FD25ED0D.HeaderText = "Trạng Thái";
		FD25ED0D.MinimumWidth = 200;
		FD25ED0D.Name = "cStatus";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(1224, 610);
		base.Controls.Add(C7825BB4);
		base.Controls.Add(C7AE6699);
		base.Controls.Add(panel1);
		DoubleBuffered = true;
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = C7AE6699;
		base.Name = "fTaiKhoanDaXoa";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "MAX CARE";
		ctmsAcc.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		pnlHeader.PerformLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		C7825BB4.ResumeLayout(false);
		C7AE6699.ResumeLayout(false);
		C7AE6699.PerformLayout();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		plQuanLyThuMuc.ResumeLayout(false);
		plQuanLyThuMuc.PerformLayout();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		statusStrip1.ResumeLayout(false);
		statusStrip1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void method_39()
	{
		foreach (DataGridViewColumn column in dtgvAcc.Columns)
		{
			column.SortMode = DataGridViewColumnSortMode.NotSortable;
		}
	}

	[CompilerGenerated]
	private void method_40()
	{
		foreach (DataGridViewColumn column in dtgvAcc.Columns)
		{
			column.SortMode = DataGridViewColumnSortMode.Automatic;
		}
	}
}
