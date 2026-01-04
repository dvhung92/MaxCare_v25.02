using System.Windows.Forms;

public class GClass24
{
	public static void A83252B5(object object_0, int int_0 = 1)
	{
		MessageBoxIcon icon = MessageBoxIcon.None;
		switch (int_0)
		{
		case 1:
			icon = MessageBoxIcon.Asterisk;
			break;
		case 2:
			icon = MessageBoxIcon.Hand;
			break;
		case 3:
			icon = MessageBoxIcon.Exclamation;
			break;
		case 4:
			icon = MessageBoxIcon.Exclamation;
			break;
		}
		MessageBox.Show(GClass18.EB2AF72C(object_0.ToString()), "MINSoftware", MessageBoxButtons.OK, icon);
	}

	public static DialogResult smethod_0(string EA37FD0D)
	{
		return MessageBox.Show(GClass18.EB2AF72C(EA37FD0D), "MINSoftware", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
	}
}
