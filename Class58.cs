using System.Runtime.InteropServices;

internal class Class58
{
	[DllImport("wininet.dll")]
	private static extern bool InternetGetConnectedState(out int F205BF25, int int_0);

	public static bool E83881B9()
	{
		int F205BF;
		return InternetGetConnectedState(out F205BF, 0);
	}
}
