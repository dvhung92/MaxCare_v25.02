using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

public class EE99AB18
{
	public delegate bool CCAE209D(IntPtr intptr_0, IntPtr intptr_1);

	private delegate bool F1285B25(IntPtr intptr_0, IntPtr intptr_1);

	[Flags]
	public enum GEnum1 : uint
	{
		flag_0 = 0x2u,
		flag_1 = 0x4u,
		flag_2 = 0x20u,
		flag_3 = 0x40u,
		flag_4 = 0x1u,
		flag_5 = 0x8000u,
		D5BA3F93 = 0x8u,
		FC81FE84 = 0x10u,
		flag_8 = 0x800u,
		E4A2A93F = 0x80u,
		flag_10 = 0x100u,
		C4A8A28F = 0x1u,
		B90FBB92 = 0x2u
	}

	private struct Struct0
	{
		internal int int_0;

		internal int D09BBD99;

		internal int int_1;

		internal int int_2;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class ED9C709E
	{
		internal static readonly ED9C709E _003C_003E9 = new ED9C709E();

		internal static Func<Process, bool> _003C_003E9__25_0;

		internal static Func<Process, bool> _003C_003E9__26_0;

		internal static F1285B25 _003C_003E9__30_0;

		internal bool E922C01A(Process process_0)
		{
			return process_0.MainWindowHandle != IntPtr.Zero;
		}

		internal bool method_0(Process process_0)
		{
			return process_0.MainWindowHandle != IntPtr.Zero;
		}

		internal bool method_1(IntPtr intptr_0, IntPtr intptr_1)
		{
			GCHandle gCHandle = GCHandle.FromIntPtr(intptr_1);
			if (gCHandle.Target == null)
			{
				return false;
			}
			List<IntPtr> list = gCHandle.Target as List<IntPtr>;
			list.Add(intptr_0);
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class F5A4090B
	{
		internal string string_0;

		internal string string_1;

		internal bool A4238D84(IntPtr intptr_0)
		{
			string text = D014BC19(intptr_0);
			string text2 = smethod_25(intptr_0);
			return text == string_0 || text2 == string_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class6
	{
		internal string string_0;

		internal string FA8C3417;

		internal bool method_0(IntPtr intptr_0)
		{
			string text = D014BC19(intptr_0);
			string text2 = smethod_25(intptr_0);
			return text == string_0 || text2 == FA8C3417;
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr FindWindow(string string_0, string string_1);

	[DllImport("User32.dll")]
	public static extern bool EnumChildWindows(IntPtr intptr_0, CCAE209D EF26573E, IntPtr F8823390);

	[DllImport("User32.dll")]
	public static extern int GetWindowText(IntPtr intptr_0, StringBuilder A88BE22D, int int_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern int GetClassName(IntPtr C22E872E, StringBuilder stringBuilder_0, int FC0EDD95);

	[DllImport("user32.dll", EntryPoint = "FindWindow", SetLastError = true)]
	private static extern IntPtr FindWindow_1(IntPtr CD999989, string string_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr B0049B23, uint uint_0, IntPtr D3A66981, IntPtr intptr_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessage")]
	private static extern IntPtr SendMessage_1(IntPtr E3A40491, int F916BF16, int int_0, IntPtr ABBF4D01);

	[DllImport("user32.dll", EntryPoint = "SendMessage")]
	private static extern IntPtr SendMessage_2(IntPtr A6BEB384, int int_0, IntPtr B90FEE2A, IntPtr E9176710);

	[DllImport("user32.dll", EntryPoint = "SendMessage")]
	private static extern IntPtr SendMessage_3(IntPtr intptr_0, int int_0, IntPtr A72BC83C, string C5A66835);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessage")]
	public static extern int SendMessage_4(IntPtr A39CA298, int CC2471AC, int A22EC99C, string string_0);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDlgItem(IntPtr intptr_0, int int_0);

	[DllImport("user32.dll")]
	private static extern bool SetDlgItemTextA(IntPtr intptr_0, int C124502B, string string_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr FindWindowEx(IntPtr A89A19A5, IntPtr EC15319A, string string_0, string string_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool PostMessage(IntPtr intptr_0, int AE29FF9A, IntPtr intptr_1, IntPtr intptr_2);

	[DllImport("user32.dll", EntryPoint = "PostMessage")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool PostMessage_1(IntPtr A234C12E, int int_0, IntPtr BA8E4600, string string_0);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr intptr_0);

	[DllImport("user32", EntryPoint = "EnumChildWindows")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool EnumChildWindows_1(IntPtr FF9DFDAB, F1285B25 f1285B25_0, IntPtr intptr_0);

	[DllImport("user32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Auto)]
	public static extern void mouse_event(uint D53C4118, int B8177486, int int_0, int BF393F05, UIntPtr uintptr_0);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool MoveWindow(IntPtr CA811E8E, int int_0, int int_1, int int_2, int int_3, bool bool_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint SendInput(uint uint_0, GStruct1[] gstruct1_0, int int_0);

	public static IntPtr smethod_0(string F3ABF802, string string_0 = null)
	{
		IntPtr intPtr = FindWindow(F3ABF802, string_0);
		SetForegroundWindow(intPtr);
		return intPtr;
	}

	public static IntPtr F5068F01(IntPtr intptr_0)
	{
		SetForegroundWindow(intptr_0);
		return intptr_0;
	}

	public static bool B704D581(IntPtr DC948CBB)
	{
		return IsWindowVisible(DC948CBB);
	}

	public static IntPtr E62C6312(string string_0, string FCAE7A37)
	{
		return FindWindow(string_0, FCAE7A37);
	}

	[DllImport("User32.dll")]
	public static extern bool ShowWindow(IntPtr intptr_0, int int_0);

	public static List<IntPtr> smethod_1(string string_0, string DF0BC735, int int_0 = 1)
	{
		Process[] processes = Process.GetProcesses();
		List<IntPtr> list = new List<IntPtr>();
		int num = 0;
		foreach (Process item in processes.Where((Process process_0) => process_0.MainWindowHandle != IntPtr.Zero))
		{
			IntPtr mainWindowHandle = item.MainWindowHandle;
			string text = D014BC19(mainWindowHandle);
			string text2 = smethod_25(mainWindowHandle);
			if (text == string_0 || text2 == DF0BC735)
			{
				list.Add(mainWindowHandle);
				if (num >= int_0)
				{
					break;
				}
				num++;
			}
		}
		return list;
	}

	public static IntPtr smethod_2(string string_0, string string_1)
	{
		Process[] processes = Process.GetProcesses();
		IntPtr result = IntPtr.Zero;
		foreach (Process item in processes.Where((Process process_0) => process_0.MainWindowHandle != IntPtr.Zero))
		{
			IntPtr mainWindowHandle = item.MainWindowHandle;
			string text = D014BC19(mainWindowHandle);
			string text2 = smethod_25(mainWindowHandle);
			Console.WriteLine("className2: " + text);
			Console.WriteLine("text: " + text2);
			Console.WriteLine("=========================");
			if (text == string_0 || text2 == string_1)
			{
				result = mainWindowHandle;
				break;
			}
		}
		return result;
	}

	public static IntPtr DF3D7334(IntPtr intptr_0, string string_0, string AE913B07)
	{
		return FindWindowEx(intptr_0, IntPtr.Zero, AE913B07, string_0);
	}

	private static IntPtr smethod_3(IntPtr intptr_0, int int_0)
	{
		if (int_0 == 0)
		{
			return intptr_0;
		}
		int num = 0;
		IntPtr intPtr = IntPtr.Zero;
		do
		{
			intPtr = FindWindowEx(intptr_0, intPtr, "Button", null);
			if (intPtr != IntPtr.Zero)
			{
				num++;
			}
		}
		while (num < int_0 && intPtr != IntPtr.Zero);
		return intPtr;
	}

	public static IntPtr smethod_4(IntPtr intptr_0, int int_0)
	{
		return GetDlgItem(intptr_0, int_0);
	}

	public static List<IntPtr> smethod_5(IntPtr F306F621)
	{
		List<IntPtr> list = new List<IntPtr>();
		GCHandle value = GCHandle.Alloc(list);
		IntPtr intptr_2 = GCHandle.ToIntPtr(value);
		try
		{
			F1285B25 f1285B25_ = delegate(IntPtr intptr_0, IntPtr intptr_1)
			{
				GCHandle gCHandle = GCHandle.FromIntPtr(intptr_1);
				if (gCHandle.Target == null)
				{
					return false;
				}
				List<IntPtr> list2 = gCHandle.Target as List<IntPtr>;
				list2.Add(intptr_0);
				return true;
			};
			EnumChildWindows_1(F306F621, f1285B25_, intptr_2);
		}
		finally
		{
			value.Free();
		}
		return list;
	}

	[DllImport("user32.dll")]
	public static extern bool ShowWindowAsync(HandleRef handleRef_0, int int_0);

	public static IntPtr C209B316(List<IntPtr> list_0, string string_0, string BEBE6F27)
	{
		return list_0.Find(delegate(IntPtr intptr_0)
		{
			string text = D014BC19(intptr_0);
			string text2 = smethod_25(intptr_0);
			return text == string_0 || text2 == BEBE6F27;
		});
	}

	public static List<IntPtr> C21F728B(List<IntPtr> list_0, string string_0, string string_1)
	{
		new List<IntPtr>();
		IEnumerable<IntPtr> source = list_0.Where(delegate(IntPtr intptr_0)
		{
			string text = D014BC19(intptr_0);
			string text2 = smethod_25(intptr_0);
			return text == string_0 || text2 == string_1;
		});
		return source.ToList();
	}

	public static IntPtr smethod_6(IntPtr intptr_0, string string_0, string string_1)
	{
		return C209B316(smethod_5(intptr_0), string_0, string_1);
	}

	public static List<IntPtr> CA0CA226(IntPtr intptr_0, string C3ABB530, string F48CB79F)
	{
		return C21F728B(smethod_5(intptr_0), C3ABB530, F48CB79F);
	}

	public static bool CC268D0B(IntPtr intptr_0, IntPtr intptr_1)
	{
		string text = smethod_25(intptr_0);
		string text2 = D014BC19(intptr_0);
		if (text == "&Options >>" && text2.StartsWith("ToolbarWindow32"))
		{
			SendMessage_2(intptr_0, 0, IntPtr.Zero, IntPtr.Zero);
			return false;
		}
		return true;
	}

	public static void smethod_7(IntPtr intptr_0, int int_0)
	{
		IntPtr dlgItem = GetDlgItem(intptr_0, int_0);
		int int_ = 0 | (int_0 & 0xFFFF);
		SendMessage_1(intptr_0, 273, int_, dlgItem);
	}

	public static void smethod_8(IntPtr AB0D51B5)
	{
		SendMessage_2(AB0D51B5, 513, IntPtr.Zero, IntPtr.Zero);
		SendMessage_2(AB0D51B5, 514, IntPtr.Zero, IntPtr.Zero);
	}

	public static void C91B3D3B(IntPtr intptr_0, int int_0, int int_1, F5331210 f5331210_0 = F5331210.const_0, int int_2 = 1)
	{
		int aE29FF9A = 0;
		int aE29FF9A2 = 0;
		if (f5331210_0 == F5331210.const_0)
		{
			aE29FF9A = 513;
			aE29FF9A2 = 514;
		}
		if (f5331210_0 == F5331210.const_1)
		{
			aE29FF9A = 516;
			aE29FF9A2 = 517;
		}
		IntPtr intptr_ = smethod_27(int_0, int_1);
		if (f5331210_0 == F5331210.const_0 || f5331210_0 == F5331210.const_1)
		{
			for (int i = 0; i < int_2; i++)
			{
				PostMessage(intptr_0, 6, new IntPtr(1), intptr_);
				PostMessage(intptr_0, aE29FF9A, new IntPtr(1), intptr_);
				PostMessage(intptr_0, aE29FF9A2, new IntPtr(0), intptr_);
			}
			return;
		}
		if (f5331210_0 == F5331210.const_2)
		{
			aE29FF9A = 515;
			aE29FF9A2 = 514;
		}
		if (f5331210_0 == F5331210.const_3)
		{
			aE29FF9A = 518;
			aE29FF9A2 = 517;
		}
		PostMessage(intptr_0, aE29FF9A, new IntPtr(1), intptr_);
		PostMessage(intptr_0, aE29FF9A2, new IntPtr(0), intptr_);
	}

	public static void smethod_9(IntPtr intptr_0, int int_0, int int_1, int EE3DCCAE, int int_2, int D925568F = 10, int B2AF9B0A = 10, double double_0 = 0.05)
	{
		int aE29FF9A = 513;
		int aE29FF9A2 = 514;
		IntPtr intptr_ = smethod_27(int_0, int_1);
		IntPtr intptr_2 = smethod_27(EE3DCCAE, int_2);
		if (EE3DCCAE < int_0)
		{
			D925568F *= -1;
		}
		if (int_2 < int_1)
		{
			B2AF9B0A *= -1;
		}
		PostMessage(intptr_0, 6, new IntPtr(1), intptr_);
		PostMessage(intptr_0, aE29FF9A, new IntPtr(1), intptr_);
		bool flag = false;
		bool flag2 = false;
		while (true)
		{
			PostMessage(intptr_0, 512, new IntPtr(1), smethod_27(int_0, int_1));
			if (D925568F <= 0)
			{
				if (int_0 > EE3DCCAE)
				{
					int_0 += D925568F;
				}
				else
				{
					flag = true;
				}
			}
			else if (int_0 < EE3DCCAE)
			{
				int_0 += D925568F;
			}
			else
			{
				flag = true;
			}
			if (B2AF9B0A > 0)
			{
				if (int_1 < int_2)
				{
					int_1 += B2AF9B0A;
				}
				else
				{
					flag2 = true;
				}
			}
			else if (int_1 > int_2)
			{
				int_1 += B2AF9B0A;
			}
			else
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				break;
			}
			Thread.Sleep(TimeSpan.FromSeconds(double_0));
		}
		PostMessage(intptr_0, aE29FF9A2, new IntPtr(0), intptr_2);
	}

	public static void smethod_10(IntPtr E9975AA9, int int_0, int int_1, F5331210 F7BF1211 = F5331210.const_0, int int_2 = 1)
	{
		int aE29FF9A = 0;
		if (F7BF1211 == F5331210.const_0)
		{
			aE29FF9A = 513;
		}
		if (F7BF1211 == F5331210.const_1)
		{
			aE29FF9A = 516;
		}
		IntPtr intptr_ = smethod_27(int_0, int_1);
		for (int i = 0; i < int_2; i++)
		{
			PostMessage(E9975AA9, 6, new IntPtr(1), intptr_);
			PostMessage(E9975AA9, aE29FF9A, new IntPtr(1), intptr_);
		}
	}

	public static void B4270720(IntPtr intptr_0, int A2B37B86, int int_0, F5331210 f5331210_0 = F5331210.const_0, int int_1 = 1)
	{
		int int_2 = 0;
		if (f5331210_0 == F5331210.const_0)
		{
			int_2 = 514;
		}
		if (f5331210_0 == F5331210.const_1)
		{
			int_2 = 517;
		}
		IntPtr intPtr = smethod_27(A2B37B86, int_0);
		for (int i = 0; i < int_1; i++)
		{
			PostMessage(intptr_0, 6, new IntPtr(1), intPtr);
			SendMessage_2(intptr_0, int_2, new IntPtr(0), intPtr);
		}
	}

	public static void D23AF52F(IntPtr B51C6691, string string_0)
	{
		SendMessage_4(B51C6691, 12, 0, string_0);
	}

	public static void A219F2A6(IntPtr intptr_0, A404F783 E60BF2A3)
	{
		PostMessage(intptr_0, 6, new IntPtr(1), new IntPtr(0));
		PostMessage(intptr_0, 256, new IntPtr((int)E60BF2A3), new IntPtr(1));
		PostMessage(intptr_0, 257, new IntPtr((int)E60BF2A3), new IntPtr(0));
	}

	public static void F38FBAB5(IntPtr FFB0CF8F, string string_0, float float_0 = 0.1f)
	{
		string text = string_0.ToLower();
		foreach (char c in text)
		{
			A404F783 e60BF2A = A404F783.const_31;
			char c2 = c;
			switch (c2)
			{
			default:
				switch (c2)
				{
				case 'a':
					e60BF2A = A404F783.const_41;
					break;
				case 'b':
					e60BF2A = A404F783.EF8F4F98;
					break;
				case 'c':
					e60BF2A = A404F783.const_62;
					break;
				case 'd':
					e60BF2A = A404F783.const_44;
					break;
				case 'e':
					e60BF2A = A404F783.CE89A6BB;
					break;
				case 'f':
					e60BF2A = A404F783.const_46;
					break;
				case 'g':
					e60BF2A = A404F783.const_47;
					break;
				case 'h':
					e60BF2A = A404F783.A88F2F2B;
					break;
				case 'i':
					e60BF2A = A404F783.FE97618B;
					break;
				case 'j':
					e60BF2A = A404F783.const_50;
					break;
				case 'k':
					e60BF2A = A404F783.const_51;
					break;
				case 'l':
					e60BF2A = A404F783.BDB0F025;
					break;
				case 'm':
					e60BF2A = A404F783.const_53;
					break;
				case 'n':
					e60BF2A = A404F783.const_54;
					break;
				case 'o':
					e60BF2A = A404F783.const_55;
					break;
				case 'p':
					e60BF2A = A404F783.const_56;
					break;
				case 'q':
					e60BF2A = A404F783.const_57;
					break;
				case 'r':
					e60BF2A = A404F783.const_58;
					break;
				case 's':
					e60BF2A = A404F783.const_59;
					break;
				case 't':
					e60BF2A = A404F783.C130F5A1;
					break;
				case 'u':
					e60BF2A = A404F783.B01E9486;
					break;
				case 'v':
					e60BF2A = A404F783.const_62;
					break;
				case 'w':
					e60BF2A = A404F783.const_63;
					break;
				case 'x':
					e60BF2A = A404F783.const_64;
					break;
				case 'y':
					e60BF2A = A404F783.C4B9C63A;
					break;
				case 'z':
					e60BF2A = A404F783.B083FCA4;
					break;
				}
				break;
			case '0':
				e60BF2A = A404F783.const_31;
				break;
			case '1':
				e60BF2A = A404F783.C29C4E07;
				break;
			case '2':
				e60BF2A = A404F783.const_33;
				break;
			case '3':
				e60BF2A = A404F783.const_34;
				break;
			case '4':
				e60BF2A = A404F783.E425379A;
				break;
			case '5':
				e60BF2A = A404F783.const_36;
				break;
			case '6':
				e60BF2A = A404F783.D92E4009;
				break;
			case '7':
				e60BF2A = A404F783.const_38;
				break;
			case '8':
				e60BF2A = A404F783.DA815913;
				break;
			case '9':
				e60BF2A = A404F783.const_40;
				break;
			}
			A219F2A6(FFB0CF8F, e60BF2A);
			Thread.Sleep(TimeSpan.FromSeconds(float_0));
		}
	}

	public static void smethod_11(IntPtr intptr_0, A404F783 F10A5225)
	{
		PostMessage(intptr_0, 6, new IntPtr(1), new IntPtr(0));
		PostMessage(intptr_0, 257, new IntPtr((int)F10A5225), new IntPtr(0));
	}

	public static void smethod_12(IntPtr EA8E05BD, A404F783 a404F783_0)
	{
		PostMessage(EA8E05BD, 6, new IntPtr(1), new IntPtr(0));
		PostMessage(EA8E05BD, 258, new IntPtr((int)a404F783_0), new IntPtr(0));
	}

	public static void smethod_13(IntPtr intptr_0, int int_0)
	{
		PostMessage(intptr_0, 6, new IntPtr(1), new IntPtr(0));
		PostMessage(intptr_0, 258, new IntPtr(int_0), new IntPtr(0));
	}

	public static void smethod_14(IntPtr FE30272B, A404F783 a404F783_0)
	{
		PostMessage(FE30272B, 6, new IntPtr(1), new IntPtr(0));
		PostMessage(FE30272B, 256, new IntPtr((int)a404F783_0), new IntPtr(0));
	}

	public static void smethod_15(IntPtr intptr_0, string string_0, float float_0 = 0.1f)
	{
		string text = string_0.ToLower();
		foreach (char int_ in text)
		{
			smethod_13(intptr_0, int_);
		}
	}

	public static void smethod_16(GEnum0 B62C0BB1)
	{
		smethod_19(B62C0BB1);
	}

	public static void smethod_17(GEnum0[] C00AFF8C)
	{
		foreach (GEnum0 genum0_ in C00AFF8C)
		{
			smethod_21(genum0_);
		}
		foreach (GEnum0 bC1AB92C in C00AFF8C)
		{
			BE943FB9(bC1AB92C);
		}
	}

	public static void smethod_18(string C0993E2E)
	{
		Clipboard.SetText(C0993E2E);
		smethod_17(new GEnum0[2]
		{
			GEnum0.FD2AD029,
			GEnum0.const_94
		});
	}

	public static void smethod_19(GEnum0 D50C9C09)
	{
		GStruct1 gStruct = default(GStruct1);
		gStruct.D10741A6 = 1u;
		GStruct1 gStruct2 = gStruct;
		ref F3B57DBB f3B57DBB_ = ref gStruct2.f3B57DBB_0;
		B08151A7 b08151A7_ = new B08151A7
		{
			ushort_0 = (ushort)D50C9C09,
			ushort_1 = 0,
			C5A09DB9 = 0u,
			uint_0 = 0u,
			intptr_0 = IntPtr.Zero
		};
		f3B57DBB_.b08151A7_0 = b08151A7_;
		gStruct = default(GStruct1);
		gStruct.D10741A6 = 1u;
		GStruct1 gStruct3 = gStruct;
		ref F3B57DBB f3B57DBB_2 = ref gStruct3.f3B57DBB_0;
		b08151A7_ = new B08151A7
		{
			ushort_0 = (ushort)D50C9C09,
			ushort_1 = 0,
			C5A09DB9 = 2u,
			uint_0 = 0u,
			intptr_0 = IntPtr.Zero
		};
		f3B57DBB_2.b08151A7_0 = b08151A7_;
		GStruct1[] gstruct1_ = new GStruct1[2] { gStruct2, gStruct3 };
		if (SendInput(2u, gstruct1_, Marshal.SizeOf(typeof(GStruct1))) == 0)
		{
			throw new Exception();
		}
	}

	public static void smethod_20(string string_0, double double_0 = 0.5)
	{
		for (int i = 0; i < string_0.Length; i++)
		{
			switch (string_0[i])
			{
			case '0':
				smethod_19(GEnum0.A2847821);
				break;
			case '1':
				smethod_19(GEnum0.CC816581);
				break;
			case '2':
				smethod_19(GEnum0.B8B12202);
				break;
			case '3':
				smethod_19(GEnum0.const_66);
				break;
			case '4':
				smethod_19(GEnum0.const_67);
				break;
			case '5':
				smethod_19(GEnum0.const_68);
				break;
			case '6':
				smethod_19(GEnum0.A93CF905);
				break;
			case '7':
				smethod_19(GEnum0.DA3A943C);
				break;
			case '8':
				smethod_19(GEnum0.const_71);
				break;
			case '9':
				smethod_19(GEnum0.FE21B218);
				break;
			}
			Thread.Sleep(TimeSpan.FromSeconds(double_0));
		}
	}

	public static void smethod_21(GEnum0 genum0_0)
	{
		GStruct1 gStruct = default(GStruct1);
		gStruct.D10741A6 = 1u;
		GStruct1 gStruct2 = gStruct;
		gStruct2.f3B57DBB_0.b08151A7_0 = default(B08151A7);
		gStruct2.f3B57DBB_0.b08151A7_0.ushort_0 = (ushort)genum0_0;
		gStruct2.f3B57DBB_0.b08151A7_0.ushort_1 = 0;
		gStruct2.f3B57DBB_0.b08151A7_0.C5A09DB9 = 0u;
		gStruct2.f3B57DBB_0.b08151A7_0.uint_0 = 0u;
		gStruct2.f3B57DBB_0.b08151A7_0.intptr_0 = IntPtr.Zero;
		GStruct1[] gstruct1_ = new GStruct1[1] { gStruct2 };
		if (SendInput(1u, gstruct1_, Marshal.SizeOf(typeof(GStruct1))) == 0)
		{
			throw new Exception();
		}
	}

	public static void BE943FB9(GEnum0 BC1AB92C)
	{
		GStruct1 gStruct = default(GStruct1);
		gStruct.D10741A6 = 1u;
		GStruct1 gStruct2 = gStruct;
		gStruct2.f3B57DBB_0.b08151A7_0 = default(B08151A7);
		gStruct2.f3B57DBB_0.b08151A7_0.ushort_0 = (ushort)BC1AB92C;
		gStruct2.f3B57DBB_0.b08151A7_0.ushort_1 = 0;
		gStruct2.f3B57DBB_0.b08151A7_0.C5A09DB9 = 2u;
		gStruct2.f3B57DBB_0.b08151A7_0.uint_0 = 0u;
		gStruct2.f3B57DBB_0.b08151A7_0.intptr_0 = IntPtr.Zero;
		GStruct1[] gstruct1_ = new GStruct1[1] { gStruct2 };
		if (SendInput(1u, gstruct1_, Marshal.SizeOf(typeof(GStruct1))) == 0)
		{
			throw new Exception();
		}
	}

	public static void F18A27BD(int int_0, int E920611B, F5331210 f5331210_0 = F5331210.const_0)
	{
		Cursor.Position = new Point(int_0, E920611B);
		smethod_24(f5331210_0);
	}

	public static void smethod_22(Point D333073F, int int_0, bool F89C640C = false)
	{
		Cursor.Position = D333073F;
		mouse_event(2u, 0, 0, 0, UIntPtr.Zero);
		for (int i = 0; i < int_0; i++)
		{
			if (!F89C640C)
			{
				mouse_event(1u, 1, 0, 0, UIntPtr.Zero);
			}
			else
			{
				mouse_event(1u, -1, 0, 0, UIntPtr.Zero);
			}
		}
		mouse_event(32772u, 0, 0, 0, UIntPtr.Zero);
	}

	public static void smethod_23(Point point_0, int int_0, bool bool_0 = false)
	{
		Cursor.Position = point_0;
		mouse_event(2u, 0, 0, 0, UIntPtr.Zero);
		for (int i = 0; i < int_0; i++)
		{
			if (!bool_0)
			{
				mouse_event(1u, 0, 1, 0, UIntPtr.Zero);
			}
			else
			{
				mouse_event(1u, 0, -1, 0, UIntPtr.Zero);
			}
		}
		mouse_event(32772u, 0, 0, 0, UIntPtr.Zero);
	}

	public static void B393A43B(Point point_0, int BA08F916, bool A3AC2EAD = false)
	{
		Cursor.Position = point_0;
		mouse_event(2048u, 0, 0, BA08F916, UIntPtr.Zero);
	}

	public static void B611229A(Point F889E500, F5331210 f5331210_0 = F5331210.const_0)
	{
		Cursor.Position = F889E500;
		smethod_24(f5331210_0);
	}

	public static void smethod_24(F5331210 f5331210_0 = F5331210.const_0)
	{
		switch (f5331210_0)
		{
		case F5331210.const_0:
			mouse_event(32774u, 0, 0, 0, UIntPtr.Zero);
			break;
		case F5331210.const_1:
			mouse_event(32792u, 0, 0, 0, UIntPtr.Zero);
			break;
		case F5331210.const_2:
			mouse_event(32774u, 0, 0, 0, UIntPtr.Zero);
			mouse_event(32774u, 0, 0, 0, UIntPtr.Zero);
			break;
		case F5331210.const_3:
			mouse_event(32792u, 0, 0, 0, UIntPtr.Zero);
			mouse_event(32792u, 0, 0, 0, UIntPtr.Zero);
			break;
		}
	}

	public static string smethod_25(IntPtr D0AA619E)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		GetWindowText(D0AA619E, stringBuilder, 256);
		return stringBuilder.ToString().Trim();
	}

	public static string D014BC19(IntPtr intptr_0)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		GetClassName(intptr_0, stringBuilder, 256);
		return stringBuilder.ToString().Trim();
	}

	public static IntPtr smethod_26(int int_0, int B50C6624)
	{
		return (IntPtr)((B50C6624 << 16) | (int_0 & 0xFFFF));
	}

	public static IntPtr smethod_27(int int_0, int int_1)
	{
		return (IntPtr)((int_1 << 16) | int_0);
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PrintWindow(IntPtr B83BE21D, IntPtr E7943929, uint uint_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool GetWindowRect(IntPtr intptr_0, out Struct0 struct0_0);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool IsWindowVisible(IntPtr AF821591);

	[DllImport("gdi32.dll", SetLastError = true)]
	private static extern bool BitBlt(IntPtr intptr_0, int DE923289, int FD1BEE21, int int_0, int int_1, IntPtr FBBE9385, int int_2, int F20F9A96, CopyPixelOperation copyPixelOperation_0);

	[DllImport("user32.dll")]
	private static extern IntPtr GetDC(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleDC(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	private static extern IntPtr CreateCompatibleBitmap(IntPtr intptr_0, int C1A6D6A8, int D90C0701);

	[DllImport("gdi32.dll")]
	private static extern IntPtr SelectObject(IntPtr intptr_0, IntPtr intptr_1);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(IntPtr intptr_0);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(IntPtr intptr_0, IntPtr intptr_1);

	public static Bitmap FC20A09C(IntPtr intptr_0)
	{
		GetWindowRect(intptr_0, out var struct0_);
		int num = struct0_.int_1 - struct0_.int_0;
		int num2 = struct0_.int_2 - struct0_.D09BBD99;
		Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format32bppArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			IntPtr hdc = graphics.GetHdc();
			IntPtr dC = GetDC(intptr_0);
			BitBlt(hdc, 0, 0, num, num2, dC, 0, 0, (CopyPixelOperation)1087111200);
			graphics.ReleaseHdc(hdc);
			ReleaseDC(intptr_0, dC);
		}
		return bitmap;
	}
}
