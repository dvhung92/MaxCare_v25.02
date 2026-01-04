using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class GClass1
{
	private struct BDB0B78C
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal bool AD0F1534;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		internal string C7B26EA7;

		public bool CA28E03A
		{
			[CompilerGenerated]
			get
			{
				return AD0F1534;
			}
			[CompilerGenerated]
			set
			{
				AD0F1534 = value;
			}
		}

		public string F40B412A
		{
			[CompilerGenerated]
			get
			{
				return C7B26EA7;
			}
			[CompilerGenerated]
			set
			{
				C7B26EA7 = value;
			}
		}
	}

	private static class Class4
	{
		internal const string string_0 = "Folders|\n";

		internal const BindingFlags bindingFlags_0 = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		internal static readonly Assembly A729DD00 = typeof(FileDialog).Assembly;

		internal static readonly Type type_0 = A729DD00.GetType("System.Windows.Forms.FileDialogNative+IFileDialog");

		internal static readonly MethodInfo CD27A617 = typeof(OpenFileDialog).GetMethod("CreateVistaDialog", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		internal static readonly MethodInfo D8A37622 = typeof(OpenFileDialog).GetMethod("OnBeforeVistaDialog", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		internal static readonly MethodInfo DC3971A3 = typeof(FileDialog).GetMethod("GetOptions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		internal static readonly MethodInfo C23493A2 = type_0.GetMethod("SetOptions", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

		internal static readonly uint uint_0 = (uint)A729DD00.GetType("System.Windows.Forms.FileDialogNative+FOS").GetField("FOS_PICKFOLDERS").GetValue(null);

		internal static readonly ConstructorInfo constructorInfo_0 = A729DD00.GetType("System.Windows.Forms.FileDialog+VistaDialogEvents").GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(FileDialog) }, null);

		internal static readonly MethodInfo methodInfo_0 = type_0.GetMethod("Advise");

		internal static readonly MethodInfo methodInfo_1 = type_0.GetMethod("Unadvise");

		internal static readonly MethodInfo B43F8211 = type_0.GetMethod("Show");

		public static BDB0B78C smethod_0(IntPtr intptr_0, string string_1, string EABB4709)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				AddExtension = false,
				CheckFileExists = false,
				DereferenceLinks = true,
				Filter = "Folders|\n",
				InitialDirectory = string_1,
				Multiselect = false,
				Title = EABB4709
			};
			object obj = CD27A617.Invoke(openFileDialog, new object[0]);
			D8A37622.Invoke(openFileDialog, new object[1] { obj });
			C23493A2.Invoke(obj, new object[1] { (uint)DC3971A3.Invoke(openFileDialog, new object[0]) | uint_0 });
			object[] array = new object[2]
			{
				constructorInfo_0.Invoke(new object[1] { openFileDialog }),
				0u
			};
			methodInfo_0.Invoke(obj, array);
			try
			{
				int num = (int)B43F8211.Invoke(obj, new object[1] { intptr_0 });
				BDB0B78C result = default(BDB0B78C);
				result.CA28E03A = num == 0;
				result.F40B412A = openFileDialog.FileName;
				return result;
			}
			finally
			{
				methodInfo_1.Invoke(obj, new object[1] { array[1] });
			}
		}
	}

	private class Class5 : IWin32Window
	{
		internal readonly IntPtr intptr_0;

		public IntPtr Handle => intptr_0;

		public Class5(IntPtr intptr_1)
		{
			intptr_0 = intptr_1;
		}
	}

	internal string string_0;

	internal string string_1;

	internal string string_2 = "";

	public string FB37A5A5
	{
		get
		{
			return string.IsNullOrEmpty(string_0) ? Environment.CurrentDirectory : string_0;
		}
		set
		{
			string_0 = value;
		}
	}

	public string String_0
	{
		get
		{
			return string_1 ?? "Select a folder";
		}
		set
		{
			string_1 = value;
		}
	}

	public string String_1 => string_2;

	public bool method_0()
	{
		return method_1(IntPtr.Zero);
	}

	public bool method_1(IntPtr EC264591)
	{
		BDB0B78C bDB0B78C = ((Environment.OSVersion.Version.Major >= 6) ? Class4.smethod_0(EC264591, FB37A5A5, String_0) : smethod_0(EC264591, FB37A5A5, String_0));
		string_2 = bDB0B78C.F40B412A;
		return bDB0B78C.CA28E03A;
	}

	private static BDB0B78C smethod_0(IntPtr intptr_0, string AA0B3833, string FB0197A2)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = FB0197A2,
			SelectedPath = AA0B3833,
			ShowNewFolderButton = false
		};
		BDB0B78C result = default(BDB0B78C);
		if (folderBrowserDialog.ShowDialog(new Class5(intptr_0)) == DialogResult.OK)
		{
			result.CA28E03A = true;
			result.F40B412A = folderBrowserDialog.SelectedPath;
		}
		return result;
	}
}
