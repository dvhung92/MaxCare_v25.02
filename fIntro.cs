using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using maxcare.Properties;

public class fIntro : Form
{
	internal IContainer E8094989;

	internal ProgressBar progressBar;

	internal Timer FD2E1B01;

	internal Timer E48F6A35;

	internal Label label7;

	internal ucContact C7003A24;

	internal ucContact2 ucContact21;

	public fIntro()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void D88B868A(object sender, EventArgs e)
	{
		FD2E1B01.Tick += FD2E1B01_Tick;
		FD2E1B01.Start();
	}

	private void FD2E1B01_Tick(object sender, EventArgs e)
	{
		if (base.Opacity >= 1.0)
		{
			FD2E1B01.Stop();
			try
			{
				string text3 = GClass6.checkLicense2("", "");
				text3 = "1|toolcodevn|toolcodevn|2050/03/01 00:00:00 AM|MIN4444444444nhhtool|9999|9999";
				if (text3.StartsWith("0|"))
				{
					Hide();
					new fActive(text3.Substring(2)).ShowDialog();
					return;
				}
				text3 = text3.Substring(2);
				Hide();
				try
				{
					new fMain(text3).ShowDialog();
				}
				catch (Exception ex)
				{
					GClass24.A83252B5(ex.ToString(), 2);
					new fActive("").ShowDialog();
				}
				try
				{
					Environment.Exit(0);
				}
				catch (Exception)
				{
					Application.Exit();
				}
			}
			catch (Exception exception_)
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng liên hê\u0323 Admin đê\u0309 đươ\u0323c hô\u0303 trơ\u0323!", 2);
				GClass6.smethod_56(null, exception_, "Run Program");
				Close();
			}
		}
		else
		{
			base.Opacity += 0.05;
		}
	}

	private void C3251390(object sender, EventArgs e)
	{
		if (base.Opacity <= 0.0)
		{
			FD2E1B01.Stop();
			Close();
		}
		else
		{
			base.Opacity -= 0.05;
		}
	}

	private void E48F6A35_Tick(object sender, EventArgs e)
	{
		if (progressBar.Value < 90)
		{
			progressBar.Value += 10;
		}
		else
		{
			E48F6A35.Stop();
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && E8094989 != null)
		{
			E8094989.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		E8094989 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fIntro));
		progressBar = new System.Windows.Forms.ProgressBar();
		FD2E1B01 = new System.Windows.Forms.Timer(E8094989);
		E48F6A35 = new System.Windows.Forms.Timer(E8094989);
		label7 = new System.Windows.Forms.Label();
		C7003A24 = new ucContact();
		ucContact21 = new ucContact2();
		SuspendLayout();
		progressBar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		progressBar.Location = new System.Drawing.Point(38, 508);
		progressBar.Name = "progressBar";
		progressBar.Size = new System.Drawing.Size(668, 23);
		progressBar.Step = 50;
		progressBar.TabIndex = 7;
		FD2E1B01.Interval = 30;
		E48F6A35.Enabled = true;
		E48F6A35.Tick += new System.EventHandler(E48F6A35_Tick);
		label7.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.Color.DarkViolet;
		label7.Location = new System.Drawing.Point(556, 488);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(154, 16);
		label7.TabIndex = 9;
		label7.Text = "Đang kiểm tra thông tin...";
		C7003A24.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C7003A24.Location = new System.Drawing.Point(13, 13);
		C7003A24.Margin = new System.Windows.Forms.Padding(4);
		C7003A24.Name = "ucContact1";
		C7003A24.Size = new System.Drawing.Size(714, 470);
		C7003A24.TabIndex = 10;
		ucContact21.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ucContact21.Location = new System.Drawing.Point(13, 13);
		ucContact21.Margin = new System.Windows.Forms.Padding(4);
		ucContact21.Name = "ucContact21";
		ucContact21.Size = new System.Drawing.Size(714, 470);
		ucContact21.TabIndex = 11;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.WhiteSmoke;
		base.ClientSize = new System.Drawing.Size(746, 543);
		base.Controls.Add(label7);
		base.Controls.Add(progressBar);
		base.Controls.Add(C7003A24);
		base.Controls.Add(ucContact21);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "fIntro";
		base.Opacity = 0.0;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Kiểm tra thông tin";
		base.Load += new System.EventHandler(D88B868A);
		ResumeLayout(false);
		PerformLayout();
	}
}
