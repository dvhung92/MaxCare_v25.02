using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

public class fAutoChrome : Form
{
	[CompilerGenerated]
	private sealed class Class54
	{
		internal fAutoChrome fAutoChrome_0;

		internal string A10B72A4;

		internal void method_0()
		{
			try
			{
				fAutoChrome_0.E41D16B0.smethod_1(F90DCFA6: false);
				fAutoChrome_0.D31835BD.smethod_1();
				fAutoChrome_0.CDACA887.smethod_2("Running...");
				string text = new A00DA00E
				{
					Int32_2 = fAutoChrome_0.int_0,
					B8B6E42B = fAutoChrome_0.string_0,
					Boolean_5 = false
				}.RunCodeChrome(A10B72A4);
				fAutoChrome_0.CDACA887.smethod_2(string.IsNullOrEmpty(text) ? "Empty" : text);
				fAutoChrome_0.E41D16B0.smethod_1();
			}
			catch (Exception)
			{
			}
		}
	}

	internal int int_0;

	internal string string_0;

	internal IContainer icontainer_0 = null;

	internal RichTextBox txtCode;

	internal Button E41D16B0;

	internal RichTextBox CDACA887;

	internal PictureBox pictureBox1;

	internal Button A0309D3E;

	internal Button D31835BD;

	public fAutoChrome(int D3A1A73D, string B92A4704)
	{
		InitializeComponent();
		int_0 = D3A1A73D;
		string_0 = B92A4704;
	}

	private void E41D16B0_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configGeneral").method_6("txtCode", txtCode.Text);
		GClass21.smethod_0("configGeneral").method_9();
		string A10B72A4 = txtCode.SelectedText.Trim();
		if (A10B72A4 == "")
		{
			A10B72A4 = txtCode.Text.Trim();
		}
		if (File.Exists(A10B72A4))
		{
			A10B72A4 = File.ReadAllText(A10B72A4).Trim();
			if (A10B72A4.Contains("#region"))
			{
				A10B72A4 = Regex.Match(A10B72A4, "\\/\\/\\#region(.*?)\\/\\/\\#endregion", RegexOptions.Singleline).Groups[1].Value.Trim();
			}
		}
		if (string.IsNullOrEmpty(A10B72A4))
		{
			return;
		}
		new Thread((ThreadStart)delegate
		{
			try
			{
				E41D16B0.smethod_1(F90DCFA6: false);
				D31835BD.smethod_1();
				CDACA887.smethod_2("Running...");
				string text = new A00DA00E
				{
					Int32_2 = int_0,
					B8B6E42B = string_0,
					Boolean_5 = false
				}.RunCodeChrome(A10B72A4);
				CDACA887.smethod_2(string.IsNullOrEmpty(text) ? "Empty" : text);
				E41D16B0.smethod_1();
			}
			catch (Exception)
			{
			}
		}).Start();
	}

	private void E626461B(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F5)
		{
			E41D16B0_Click(null, null);
		}
	}

	private void fAutoChrome_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.F5)
		{
			E41D16B0_Click(null, null);
		}
	}

	private void E32EA03E(object sender, EventArgs e)
	{
		txtCode.Text = GClass21.smethod_0("configGeneral").method_1("txtCode");
	}

	private void A0309D3E_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			string text = new A00DA00E
			{
				Int32_2 = int_0,
				B8B6E42B = string_0
			}.EC39B39B("ScreenshotToBase64");
			if (!(text == ""))
			{
				byte[] buffer = Convert.FromBase64String(text);
				using MemoryStream stream = new MemoryStream(buffer);
				pictureBox1.Image = Image.FromStream(stream);
			}
		}).Start();
	}

	private void D31835BD_Click(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			try
			{
				D31835BD.smethod_1(F90DCFA6: false);
				A00DA00E a00DA00E = new A00DA00E();
				a00DA00E.Int32_2 = int_0;
				a00DA00E.B8B6E42B = string_0;
				a00DA00E.Boolean_5 = false;
				a00DA00E.method_58();
			}
			catch (Exception)
			{
			}
		}).Start();
	}

	protected override void Dispose(bool F8894C24)
	{
		if (F8894C24 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(F8894C24);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fAutoChrome));
		txtCode = new System.Windows.Forms.RichTextBox();
		E41D16B0 = new System.Windows.Forms.Button();
		CDACA887 = new System.Windows.Forms.RichTextBox();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		A0309D3E = new System.Windows.Forms.Button();
		D31835BD = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		txtCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtCode.Location = new System.Drawing.Point(13, 13);
		txtCode.Name = "txtCode";
		txtCode.Size = new System.Drawing.Size(614, 28);
		txtCode.TabIndex = 0;
		txtCode.Text = "";
		txtCode.WordWrap = false;
		txtCode.KeyDown += new System.Windows.Forms.KeyEventHandler(E626461B);
		E41D16B0.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E41D16B0.Location = new System.Drawing.Point(263, 47);
		E41D16B0.Name = "btnRun";
		E41D16B0.Size = new System.Drawing.Size(261, 35);
		E41D16B0.TabIndex = 1;
		E41D16B0.Text = "Run (F5)";
		E41D16B0.UseVisualStyleBackColor = true;
		E41D16B0.Click += new System.EventHandler(E41D16B0_Click);
		CDACA887.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CDACA887.Location = new System.Drawing.Point(263, 88);
		CDACA887.Name = "txtResult";
		CDACA887.Size = new System.Drawing.Size(364, 260);
		CDACA887.TabIndex = 0;
		CDACA887.Text = "";
		CDACA887.WordWrap = false;
		pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		pictureBox1.Location = new System.Drawing.Point(13, 47);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(244, 260);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 2;
		pictureBox1.TabStop = false;
		A0309D3E.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		A0309D3E.Location = new System.Drawing.Point(12, 313);
		A0309D3E.Name = "button1";
		A0309D3E.Size = new System.Drawing.Size(245, 35);
		A0309D3E.TabIndex = 1;
		A0309D3E.Text = "Capture";
		A0309D3E.UseVisualStyleBackColor = true;
		A0309D3E.Click += new System.EventHandler(A0309D3E_Click);
		D31835BD.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		D31835BD.Location = new System.Drawing.Point(530, 47);
		D31835BD.Name = "btnStop";
		D31835BD.Size = new System.Drawing.Size(97, 35);
		D31835BD.TabIndex = 1;
		D31835BD.Text = "Stop";
		D31835BD.UseVisualStyleBackColor = true;
		D31835BD.Click += new System.EventHandler(D31835BD_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(640, 358);
		base.Controls.Add(pictureBox1);
		base.Controls.Add(A0309D3E);
		base.Controls.Add(D31835BD);
		base.Controls.Add(E41D16B0);
		base.Controls.Add(CDACA887);
		base.Controls.Add(txtCode);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "fAutoChrome";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Auto Chrome";
		base.Load += new System.EventHandler(E32EA03E);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(fAutoChrome_KeyDown);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void method_0()
	{
		string text = new A00DA00E
		{
			Int32_2 = int_0,
			B8B6E42B = string_0
		}.EC39B39B("ScreenshotToBase64");
		if (!(text == ""))
		{
			byte[] buffer = Convert.FromBase64String(text);
			using MemoryStream stream = new MemoryStream(buffer);
			pictureBox1.Image = Image.FromStream(stream);
		}
	}

	[CompilerGenerated]
	private void A63B3805()
	{
		try
		{
			D31835BD.smethod_1(F90DCFA6: false);
			A00DA00E a00DA00E = new A00DA00E();
			a00DA00E.Int32_2 = int_0;
			a00DA00E.B8B6E42B = string_0;
			a00DA00E.Boolean_5 = false;
			a00DA00E.method_58();
		}
		catch (Exception)
		{
		}
	}
}
