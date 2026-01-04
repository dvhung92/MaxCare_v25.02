using System;
using System.Runtime.InteropServices;

internal class Class7
{
	internal const int int_0 = 13369376;

	[DllImport("gdi32.dll")]
	public static extern bool BitBlt(IntPtr B299F891, int int_1, int int_2, int EA1433B0, int int_3, IntPtr intptr_0, int int_4, int int_5, int F49FC28A);

	[DllImport("gdi32.dll")]
	public static extern IntPtr CreateCompatibleBitmap(IntPtr intptr_0, int int_1, int int_2);

	[DllImport("gdi32.dll")]
	public static extern IntPtr CreateCompatibleDC(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	public static extern bool DeleteDC(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr intptr_0);

	[DllImport("gdi32.dll")]
	public static extern IntPtr SelectObject(IntPtr F61D9788, IntPtr intptr_0);
}
