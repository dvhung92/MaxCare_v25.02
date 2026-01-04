using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucInputFilePath : GControl0
{
	internal IContainer icontainer_1 = null;

	internal Panel panel3;

	internal Label lbl;

	internal TextBox D90DB63C;

	internal Button button1;

	public ucInputFilePath()
	{
		F225B83C();
	}

	public override void vmethod_0(string BF1F2C95)
	{
		base.vmethod_0(BF1F2C95);
		lbl.Text = BF1F2C95.TrimEnd(':') + ":";
	}

	public override void C70D3C39(object EAA819BB)
	{
		base.C70D3C39(EAA819BB);
		D90DB63C.Text = Convert.ToString(EAA819BB);
	}

	public override void vmethod_1(object AB075704)
	{
		D90DB63C.Text = Convert.ToString(AB075704);
	}

	public override object ABB76E97()
	{
		return D90DB63C.Text;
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
		return "filepath";
	}

	private void ucInputFilePath_Load(object sender, EventArgs e)
	{
	}

	private void button1_Click(object sender, EventArgs e)
	{
		string value = GClass6.smethod_34("Select file", "Custom Files (*.txt,*.xlsx)|*.txt;*.xlsx|");
		if (!string.IsNullOrEmpty(value))
		{
			D90DB63C.Text = value;
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_1 != null)
		{
			icontainer_1.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void F225B83C()
	{
		panel3 = new Panel();
		lbl = new Label();
		D90DB63C = new TextBox();
		button1 = new Button();
		panel3.SuspendLayout();
		SuspendLayout();
		panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		panel3.Controls.Add(button1);
		panel3.Controls.Add(lbl);
		panel3.Controls.Add(D90DB63C);
		panel3.Location = new Point(0, 0);
		panel3.Margin = new Padding(4);
		panel3.Name = "panel3";
		panel3.Size = new Size(350, 53);
		panel3.TabIndex = 31;
		lbl.AutoSize = true;
		lbl.Location = new Point(1, 4);
		lbl.Margin = new Padding(4, 0, 4, 0);
		lbl.Name = "lbl";
		lbl.Size = new Size(41, 16);
		lbl.TabIndex = 0;
		lbl.Text = "Nha\u0303n:";
		D90DB63C.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		D90DB63C.Location = new Point(4, 24);
		D90DB63C.Margin = new Padding(4);
		D90DB63C.Name = "txt";
		D90DB63C.Size = new Size(305, 23);
		D90DB63C.TabIndex = 2;
		button1.Cursor = Cursors.Hand;
		button1.Font = new Font("Tahoma", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
		button1.Location = new Point(316, 23);
		button1.Name = "button1";
		button1.Size = new Size(29, 25);
		button1.TabIndex = 3;
		button1.Text = "...";
		button1.UseVisualStyleBackColor = true;
		button1.Click += button1_Click;
		base.AutoScaleDimensions = new SizeF(7f, 16f);
		base.AutoScaleMode = AutoScaleMode.Font;
		base.Controls.Add(panel3);
		Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		base.Margin = new Padding(4);
		base.Name = "ucInputFilePath";
		base.Size = new Size(350, 53);
		base.Load += ucInputFilePath_Load;
		panel3.ResumeLayout(performLayout: false);
		panel3.PerformLayout();
		ResumeLayout(performLayout: false);
	}
}
