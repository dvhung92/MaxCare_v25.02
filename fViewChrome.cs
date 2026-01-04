using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

public class fViewChrome : Form
{
	[CompilerGenerated]
	private sealed class Class72
	{
		internal IntPtr intptr_0;

		internal fViewChrome fViewChrome_0;

		internal int E6919937;

		internal int int_0;

		internal int int_1;

		internal int E239EF0E;

		internal int int_2;

		internal void method_0()
		{
			D21DF61C.SetParent(intptr_0, (from Control D7B29B2C in fViewChrome_0.panelListDevice.Controls
				where D7B29B2C.Tag.Equals(E6919937)
				select D7B29B2C).FirstOrDefault().Handle);
			D21DF61C.MoveWindow(intptr_0, int_0, int_1, E239EF0E, int_2, bool_0: true);
		}

		internal bool CA97122B(Control D7B29B2C)
		{
			return D7B29B2C.Tag.Equals(E6919937);
		}
	}

	[CompilerGenerated]
	private sealed class Class73
	{
		internal fViewChrome fViewChrome_0;

		internal Control control_0;

		internal void DF26ABA9()
		{
			fViewChrome_0.panelListDevice.Controls.Remove(control_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class74
	{
		internal fViewChrome fViewChrome_0;

		internal Panel panel_0;

		internal void DD87DA8D()
		{
			fViewChrome_0.panelListDevice.Controls.Add(panel_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class75
	{
		internal fViewChrome D30B11AB;

		internal int int_0;

		internal void method_0()
		{
			D30B11AB.Text = D30B11AB.Text.Replace(Regex.Match(D30B11AB.Text, "\\((.*?)\\)").Value, "(" + int_0 + ")");
		}
	}

	internal fMain E336AB86 = null;

	internal static fViewChrome A43A6387;

	internal IContainer B60BF730 = null;

	internal FlowLayoutPanel panelListDevice;

	public fViewChrome()
	{
		InitializeComponent();
		A43A6387 = this;
		GClass18.smethod_3(this);
	}

	public fViewChrome(fMain fMain_0)
	{
		InitializeComponent();
		A43A6387 = this;
		E336AB86 = fMain_0;
		GClass18.smethod_3(this);
	}

	public void method_0(IntPtr intptr_0, int int_0, int AE908BA1, int B387ED3F, int int_1 = -10, int D9B04EA3 = -30)
	{
		Invoke((MethodInvoker)delegate
		{
			D21DF61C.SetParent(intptr_0, (from Control D7B29B2C in panelListDevice.Controls
				where D7B29B2C.Tag.Equals(int_0)
				select D7B29B2C).FirstOrDefault().Handle);
			D21DF61C.MoveWindow(intptr_0, int_1, D9B04EA3, AE908BA1, B387ED3F, bool_0: true);
		});
		AF3EBD93();
	}

	public void CE1BB2BA(int int_0)
	{
		Control control_0 = panelListDevice.Controls["dv" + int_0];
		panelListDevice.Invoke((MethodInvoker)delegate
		{
			panelListDevice.Controls.Remove(control_0);
		});
		AF3EBD93();
	}

	public void F5911319(int int_0, int int_1, int int_2)
	{
		Panel panel_0 = new Panel();
		panel_0.Name = "dv" + int_0;
		panel_0.Tag = int_0;
		panel_0.Size = new Size(int_1, int_2);
		panel_0.BackColor = Color.White;
		panel_0.BorderStyle = BorderStyle.FixedSingle;
		Invoke((MethodInvoker)delegate
		{
			panelListDevice.Controls.Add(panel_0);
		});
		for (int i = 0; i < 10; i++)
		{
			if (panelListDevice.Controls["dv" + int_0] != null)
			{
				break;
			}
			Thread.Sleep(1000);
		}
	}

	private void F608CFB9(object sender, EventArgs e)
	{
		CE1BB2BA(Convert.ToInt32((sender as PictureBox).Name.Replace("pic", "")));
	}

	public void AF3EBD93()
	{
		int int_0 = panelListDevice.Controls.Count;
		Invoke((MethodInvoker)delegate
		{
			Text = Text.Replace(Regex.Match(Text, "\\((.*?)\\)").Value, "(" + int_0 + ")");
		});
		if (E336AB86 != null)
		{
			E336AB86.method_146(int_0);
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && B60BF730 != null)
		{
			B60BF730.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fViewChrome));
		panelListDevice = new System.Windows.Forms.FlowLayoutPanel();
		SuspendLayout();
		panelListDevice.AutoScroll = true;
		panelListDevice.BackColor = System.Drawing.Color.White;
		panelListDevice.Dock = System.Windows.Forms.DockStyle.Fill;
		panelListDevice.Location = new System.Drawing.Point(0, 0);
		panelListDevice.Name = "panelListDevice";
		panelListDevice.Padding = new System.Windows.Forms.Padding(10);
		panelListDevice.Size = new System.Drawing.Size(933, 554);
		panelListDevice.TabIndex = 1;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(933, 554);
		base.Controls.Add(panelListDevice);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fViewChrome";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "MaxCare - Form View Chrome (0)";
		ResumeLayout(false);
	}
}
