using System;
using System.Runtime.InteropServices;
using System.Windows;

public class D21DF61C
{
	internal const int int_0 = 3;

	internal const int D830171E = 6;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern long SetParent(IntPtr intptr_0, IntPtr A736F3B0);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool MoveWindow(IntPtr intptr_0, int B3A19EB9, int int_1, int int_2, int D18EFA92, bool bool_0);

	[DllImport("user32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern bool SetForegroundWindow(IntPtr intptr_0);

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr CEA91318, ref Rect BE06D8A2);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool ShowWindow(IntPtr intptr_0, int int_1);
}
