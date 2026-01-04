using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucInputCheckbox : GControl0
{
	internal IContainer icontainer_1 = null;

	internal Panel panel3;

	internal Label lbl;

	internal CheckBox B6A02C84;

	public ucInputCheckbox()
	{
		A42AC82B();
	}

	public override void vmethod_0(string D52015A1)
	{
		base.vmethod_0(D52015A1);
		D52015A1 = D52015A1.TrimEnd(':');
		lbl.Text = (D52015A1.EndsWith("?") ? D52015A1 : (D52015A1 + ":"));
	}

	public override void C70D3C39(object EAA819BB)
	{
		base.C70D3C39(EAA819BB);
		try
		{
			B6A02C84.Checked = Convert.ToBoolean(EAA819BB);
		}
		catch (Exception)
		{
		}
	}

	public override void vmethod_1(object AB075704)
	{
		try
		{
			B6A02C84.Checked = Convert.ToBoolean(AB075704);
		}
		catch (Exception)
		{
		}
	}

	public override object ABB76E97()
	{
		return B6A02C84.Checked;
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
		return "checkbox";
	}

	private void ucInputCheckbox_Load(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool A10DB29F)
	{
		if (A10DB29F && icontainer_1 != null)
		{
			icontainer_1.Dispose();
		}
		base.Dispose(A10DB29F);
	}

	private void A42AC82B()
	{
		panel3 = new Panel();
		B6A02C84 = new CheckBox();
		lbl = new Label();
		panel3.SuspendLayout();
		SuspendLayout();
		panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		panel3.Controls.Add(B6A02C84);
		panel3.Controls.Add(lbl);
		panel3.Location = new Point(0, 0);
		panel3.Margin = new Padding(4);
		panel3.Name = "panel3";
		panel3.Size = new Size(350, 47);
		panel3.TabIndex = 31;
		B6A02C84.AutoSize = true;
		B6A02C84.Cursor = Cursors.Hand;
		B6A02C84.Location = new Point(4, 24);
		B6A02C84.Name = "ckb";
		B6A02C84.Size = new Size(15, 14);
		B6A02C84.TabIndex = 1;
		B6A02C84.UseVisualStyleBackColor = true;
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
		base.Name = "ucInputCheckbox";
		base.Size = new Size(350, 47);
		base.Load += ucInputCheckbox_Load;
		panel3.ResumeLayout(performLayout: false);
		panel3.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
