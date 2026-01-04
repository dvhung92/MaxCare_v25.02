using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public static class GClass14
{
	internal static Dictionary<Control, bool> dictionary_0 = new Dictionary<Control, bool>();

	internal static Size size_0;

	public static void smethod_0(this Control control_0, bool F1890EB7)
	{
		if (F1890EB7)
		{
			if (!dictionary_0.ContainsKey(control_0))
			{
				dictionary_0.Add(control_0, value: false);
				control_0.MouseDown += smethod_1;
				control_0.MouseMove += smethod_2;
			}
		}
		else if (dictionary_0.ContainsKey(control_0))
		{
			control_0.MouseDown -= smethod_1;
			control_0.MouseMove -= smethod_2;
			dictionary_0.Remove(control_0);
		}
	}

	private static void smethod_1(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			size_0 = new Size(e.Location);
			dictionary_0[(Control)sender] = true;
			(sender as Control).BringToFront();
		}
	}

	private static void smethod_2(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left && dictionary_0[(Control)sender])
		{
			Point point = e.Location - size_0;
			((Control)sender).Left += point.X;
			((Control)sender).Top += point.Y;
		}
	}
}
