using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class AE0A3912 : GControl0
{
	internal IContainer CBAB4529 = null;

	internal Panel panel3;

	internal Label D288662B;

	internal TextBox txt;

	public AE0A3912()
	{
		InitializeComponent();
	}

	public override void vmethod_0(string D9350E2D)
	{
		base.vmethod_0(D9350E2D);
		D288662B.Text = D9350E2D.TrimEnd(':') + ":";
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
		return "string";
	}

	private void AE0A3912_Load(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool B3A03B1D)
	{
		if (B3A03B1D && CBAB4529 != null)
		{
			CBAB4529.Dispose();
		}
		base.Dispose(B3A03B1D);
	}

	private void InitializeComponent()
	{
		panel3 = new System.Windows.Forms.Panel();
		D288662B = new System.Windows.Forms.Label();
		txt = new System.Windows.Forms.TextBox();
		panel3.SuspendLayout();
		SuspendLayout();
		panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		panel3.Controls.Add(D288662B);
		panel3.Controls.Add(txt);
		panel3.Location = new System.Drawing.Point(0, 0);
		panel3.Margin = new System.Windows.Forms.Padding(4);
		panel3.Name = "panel3";
		panel3.Size = new System.Drawing.Size(350, 53);
		panel3.TabIndex = 31;
		D288662B.AutoSize = true;
		D288662B.Location = new System.Drawing.Point(1, 4);
		D288662B.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
		D288662B.Name = "lbl";
		D288662B.Size = new System.Drawing.Size(41, 16);
		D288662B.TabIndex = 0;
		D288662B.Text = "Nha\u0303n:";
		txt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txt.Location = new System.Drawing.Point(4, 24);
		txt.Margin = new System.Windows.Forms.Padding(4);
		txt.Name = "txt";
		txt.Size = new System.Drawing.Size(342, 23);
		txt.TabIndex = 2;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(panel3);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucInputText";
		base.Size = new System.Drawing.Size(350, 53);
		base.Load += new System.EventHandler(AE0A3912_Load);
		panel3.ResumeLayout(false);
		panel3.PerformLayout();
		ResumeLayout(false);
	}
}
