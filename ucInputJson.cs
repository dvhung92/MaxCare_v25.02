using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucInputJson : GControl0
{
	internal IContainer icontainer_1 = null;

	internal Panel panel3;

	internal Label lbl;

	internal RichTextBox txt;

	public ucInputJson()
	{
		InitializeComponent();
	}

	public override void vmethod_0(string A93CB528)
	{
		base.vmethod_0(A93CB528);
		lbl.Text = A93CB528.TrimEnd(':') + ":";
	}

	public override void C70D3C39(object EAA819BB)
	{
		base.C70D3C39(EAA819BB);
		txt.Text = Convert.ToString(EAA819BB);
	}

	public override void vmethod_1(object AB075704)
	{
		txt.Text = Convert.ToString(AB075704);
	}

	public override object ABB76E97()
	{
		return txt.Text;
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
		return "json";
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_1 != null)
		{
			icontainer_1.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		panel3 = new System.Windows.Forms.Panel();
		txt = new System.Windows.Forms.RichTextBox();
		lbl = new System.Windows.Forms.Label();
		panel3.SuspendLayout();
		SuspendLayout();
		panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel3.Controls.Add(txt);
		panel3.Controls.Add(lbl);
		panel3.Location = new System.Drawing.Point(0, 0);
		panel3.Margin = new System.Windows.Forms.Padding(4);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(350, 163);
		panel3.TabIndex = 31;
		txt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txt.Location = new System.Drawing.Point(4, 23);
		txt.Name = "txt";
		txt.Size = new System.Drawing.Size(343, 137);
		txt.TabIndex = 32;
		txt.Text = "";
		lbl.AutoSize = true;
		lbl.Location = new System.Drawing.Point(1, 4);
		lbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		lbl.Name = "lbl";
		lbl.Size = new System.Drawing.Size(41, 16);
		lbl.TabIndex = 0;
		lbl.Text = "Nha\u0303n:";
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(panel3);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucInputJson";
		base.Size = new System.Drawing.Size(350, 163);
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		ResumeLayout(false);
	}
}
