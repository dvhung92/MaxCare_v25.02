using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class fShowProgressBar : Form
{
	[CompilerGenerated]
	private sealed class Class76
	{
		internal int int_0;

		internal int int_1;

		internal fShowProgressBar fShowProgressBar_0;

		internal void method_0()
		{
			fShowProgressBar_0.lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), int_0, int_1);
		}
	}

	[CompilerGenerated]
	private sealed class FD3935B7
	{
		internal double double_0;

		internal Class76 class76_0;

		internal void method_0()
		{
			class76_0.fShowProgressBar_0.lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), class76_0.int_0, class76_0.int_1);
			class76_0.fShowProgressBar_0.progressBar1.Value = int.Parse(Math.Truncate(double_0).ToString());
		}
	}

	internal List<string> list_0 = new List<string>();

	internal IContainer FA2170B1 = null;

	internal Label lblproccess;

	internal ProgressBar progressBar1;

	public fShowProgressBar(List<string> D28D3313)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		list_0 = D28D3313;
	}

	private void fShowProgressBar_Load(object sender, EventArgs e)
	{
		try
		{
			new Thread((ThreadStart)delegate
			{
				string text = "";
				string text2 = "";
				int int_0 = 0;
				int int_1 = list_0.Count;
				BeginInvoke((MethodInvoker)delegate
				{
					lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), int_0, int_1);
				});
				for (int i = 0; i < list_0.Count; i++)
				{
					text = list_0[i].Split('|')[0];
					text2 = list_0[i].Split('|')[1];
					if (GClass23.EAA24221(text, text2, bool_0: true))
					{
						int num = int_0;
						int_0 = num + 1;
					}
					double double_0 = (double)int_0 * 1.0 / (double)int_1 * 100.0;
					BeginInvoke((MethodInvoker)delegate
					{
						lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), int_0, int_1);
						progressBar1.Value = int.Parse(Math.Truncate(double_0).ToString());
					});
				}
				BeginInvoke((MethodInvoker)delegate
				{
					Close();
				});
			}).Start();
		}
		catch (Exception ex)
		{
			GClass24.A83252B5("Error: " + ex.Message, 2);
			Close();
		}
	}

	protected override void Dispose(bool FD8C0929)
	{
		if (FD8C0929 && FA2170B1 != null)
		{
			FA2170B1.Dispose();
		}
		base.Dispose(FD8C0929);
	}

	private void InitializeComponent()
	{
		lblproccess = new System.Windows.Forms.Label();
		progressBar1 = new System.Windows.Forms.ProgressBar();
		SuspendLayout();
		lblproccess.AutoSize = true;
		lblproccess.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblproccess.Location = new System.Drawing.Point(34, 22);
		lblproccess.Name = "lblproccess";
		lblproccess.Size = new System.Drawing.Size(189, 16);
		lblproccess.TabIndex = 1;
		lblproccess.Text = "Đang copy, vui lo\u0300ng chơ\u0300 (0/0)...";
		progressBar1.Location = new System.Drawing.Point(37, 52);
		progressBar1.Name = "progressBar1";
		progressBar1.Size = new System.Drawing.Size(219, 23);
		progressBar1.TabIndex = 2;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		base.ClientSize = new System.Drawing.Size(294, 104);
		base.Controls.Add(progressBar1);
		base.Controls.Add(lblproccess);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fShowProgressBar";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "frm_progress";
		base.Load += new System.EventHandler(fShowProgressBar_Load);
		ResumeLayout(false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void method_0()
	{
		string text = "";
		string text2 = "";
		int int_0 = 0;
		int int_1 = list_0.Count;
		BeginInvoke((MethodInvoker)delegate
		{
			lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), int_0, int_1);
		});
		for (int i = 0; i < list_0.Count; i++)
		{
			text = list_0[i].Split('|')[0];
			text2 = list_0[i].Split('|')[1];
			if (GClass23.EAA24221(text, text2, bool_0: true))
			{
				int num = int_0;
				int_0 = num + 1;
			}
			double double_0 = (double)int_0 * 1.0 / (double)int_1 * 100.0;
			BeginInvoke((MethodInvoker)delegate
			{
				lblproccess.Text = string.Format(GClass18.EB2AF72C("Đang copy, vui lo\u0300ng chơ\u0300 ({0}/{1})..."), int_0, int_1);
				progressBar1.Value = int.Parse(Math.Truncate(double_0).ToString());
			});
		}
		BeginInvoke((MethodInvoker)delegate
		{
			Close();
		});
	}

	[CompilerGenerated]
	private void method_1()
	{
		Close();
	}
}
