using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucInputNumber : GControl0
{
	internal IContainer icontainer_1 = null;

	internal Panel panel3;

	internal Label lbl;

	internal NumericUpDown nud;

	public ucInputNumber()
	{
		CA053D0B();
	}

	public override void vmethod_0(string A93CB528)
	{
		base.vmethod_0(A93CB528);
		lbl.Text = A93CB528.TrimEnd(':') + ":";
	}

	public override void C70D3C39(object EAA819BB)
	{
		base.C70D3C39(EAA819BB);
		try
		{
			nud.Value = Convert.ToInt32(method_1());
		}
		catch (Exception)
		{
		}
	}

	public override void vmethod_1(object AF360E83)
	{
		try
		{
			nud.Value = Convert.ToInt32(AF360E83);
		}
		catch (Exception)
		{
		}
	}

	public override object ABB76E97()
	{
		return Convert.ToInt32(nud.Value);
	}

	public override string vmethod_3()
	{
		GClass8 gClass = new GClass8();
		gClass.method_6("type", vmethod_4());
		gClass.method_6("name", B33A272B());
		gClass.method_6("label", method_0());
		gClass.method_6("defaultValue", method_1());
		gClass.method_6("value", ABB76E97());
		gClass.method_6("description", vmethod_2());
		return gClass.method_10();
	}

	public override string vmethod_4()
	{
		return "number";
	}

	protected override void Dispose(bool AFAF0D14)
	{
		if (AFAF0D14 && icontainer_1 != null)
		{
			icontainer_1.Dispose();
		}
		base.Dispose(AFAF0D14);
	}

	private void CA053D0B()
	{
		panel3 = new Panel();
		nud = new NumericUpDown();
		lbl = new Label();
		panel3.SuspendLayout();
		((ISupportInitialize)nud).BeginInit();
		SuspendLayout();
		panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		panel3.Controls.Add(nud);
		panel3.Controls.Add(lbl);
		panel3.Location = new Point(0, 0);
		panel3.Margin = new Padding(4);
		panel3.Name = "panel3";
		panel3.Size = new Size(350, 53);
		panel3.TabIndex = 31;
		nud.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		nud.Location = new Point(4, 24);
		nud.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		nud.Name = "nud";
		nud.Size = new Size(342, 23);
		nud.TabIndex = 2;
		lbl.AutoSize = true;
		lbl.Location = new Point(1, 4);
		lbl.Margin = new Padding(4, 0, 4, 0);
		lbl.Name = "lbl";
		lbl.Size = new Size(41, 16);
		lbl.TabIndex = 0;
		lbl.Text = "Nha\u0303n:";
		base.AutoScaleDimensions = new SizeF(7f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(panel3);
		Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		base.Margin = new Padding(4);
		base.Name = "ucInputNumber";
		base.Size = new Size(350, 53);
		panel3.ResumeLayout(performLayout: false);
		panel3.PerformLayout();
		((ISupportInitialize)nud).EndInit();
		ResumeLayout(performLayout: false);
	}
}
