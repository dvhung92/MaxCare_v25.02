using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public class fDownloadFile : Form
{
	[CompilerGenerated]
	private sealed class F4BA5F2A
	{
		internal fDownloadFile fDownloadFile_0;

		internal Uri D9B6808C;

		internal string string_0;

		internal void method_0()
		{
			WebClient webClient = new WebClient();
			webClient.DownloadProgressChanged += fDownloadFile_0.method_2;
			webClient.DownloadFileCompleted += fDownloadFile_0.method_3;
			webClient.DownloadFileAsync(D9B6808C, string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class57
	{
		internal DownloadProgressChangedEventArgs downloadProgressChangedEventArgs_0;

		internal fDownloadFile fDownloadFile_0;

		internal void D7BB8C21()
		{
			double num = double.Parse(downloadProgressChangedEventArgs_0.BytesReceived.ToString());
			double num2 = double.Parse(downloadProgressChangedEventArgs_0.TotalBytesToReceive.ToString());
			double d = num / num2 * 100.0;
			fDownloadFile_0.lblproccess.Text = $"Downloading ({int.Parse(Math.Truncate(d).ToString())}%)...";
			fDownloadFile_0.progressBar1.Value = int.Parse(Math.Truncate(d).ToString());
		}
	}

	internal string string_0 = "";

	internal string CF956A2F = "";

	internal IContainer icontainer_0 = null;

	internal Label lblproccess;

	internal ProgressBar progressBar1;

	public fDownloadFile(string EF8F7CB3)
	{
		InitializeComponent();
		method_0();
		string_0 = EF8F7CB3;
		CF956A2F = Path.GetFileName(string_0);
	}

	private void method_0()
	{
		GClass18.smethod_0(lblproccess);
	}

	private void fDownloadFile_Load(object sender, EventArgs e)
	{
		try
		{
			ServicePointManager.Expect100Continue = true;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			if (Class58.E83881B9())
			{
				Uri eA286B = new Uri(string_0);
				GClass6.DeleteFolder("download");
				GClass6.smethod_28("download");
				B1222708(eA286B, "download\\" + CF956A2F);
			}
			else
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Không co\u0301 kê\u0301t nô\u0301i Internet, vui lo\u0300ng kiê\u0309m tra la\u0323i!"));
				Close();
			}
		}
		catch (Exception ex)
		{
			GClass24.A83252B5("Error: " + ex.Message, 2);
			Close();
		}
	}

	public void method_1(string A931419A, string string_1)
	{
		DirectoryInfo directoryInfo_ = new DirectoryInfo(A931419A);
		DirectoryInfo directoryInfo_2 = new DirectoryInfo(string_1);
		BB97B739(directoryInfo_, directoryInfo_2);
	}

	public void BB97B739(DirectoryInfo directoryInfo_0, DirectoryInfo directoryInfo_1)
	{
		Directory.CreateDirectory(directoryInfo_1.FullName);
		int num = 1;
		FileInfo[] files = directoryInfo_0.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			Application.DoEvents();
			fileInfo.CopyTo(Path.Combine(directoryInfo_1.FullName, fileInfo.Name), overwrite: true);
			num++;
		}
		DirectoryInfo[] directories = directoryInfo_0.GetDirectories();
		foreach (DirectoryInfo directoryInfo in directories)
		{
			DirectoryInfo directoryInfo_2 = directoryInfo_1.CreateSubdirectory(directoryInfo.Name);
			BB97B739(directoryInfo, directoryInfo_2);
		}
	}

	private void B1222708(Uri EA286B03, string string_1)
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			WebClient webClient = new WebClient();
			webClient.DownloadProgressChanged += method_2;
			webClient.DownloadFileCompleted += method_3;
			webClient.DownloadFileAsync(EA286B03, string_1);
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void method_2(object sender, DownloadProgressChangedEventArgs e)
	{
		BeginInvoke((MethodInvoker)delegate
		{
			double num = double.Parse(e.BytesReceived.ToString());
			double num2 = double.Parse(e.TotalBytesToReceive.ToString());
			double d = num / num2 * 100.0;
			lblproccess.Text = $"Downloading ({int.Parse(Math.Truncate(d).ToString())}%)...";
			progressBar1.Value = int.Parse(Math.Truncate(d).ToString());
		});
	}

	private void method_3(object sender, AsyncCompletedEventArgs e)
	{
		BeginInvoke((MethodInvoker)delegate
		{
			lblproccess.Text = GClass18.EB2AF72C("Unzip file...");
		});
		try
		{
			ZipFile.ExtractToDirectory("./download/" + CF956A2F, "./download/");
			GClass6.smethod_66("./download/" + CF956A2F);
			if (File.Exists("download\\driver\\win32\\chromedriver.exe"))
			{
				method_1("download\\driver\\win32", "./");
			}
			else
			{
				method_1("download", "./");
			}
			GClass6.DeleteFolder("download");
			BeginInvoke((MethodInvoker)delegate
			{
				Close();
			});
		}
		catch (Exception ex)
		{
			GClass24.A83252B5("Error: " + ex.Message, 2);
			BeginInvoke((MethodInvoker)delegate
			{
				Close();
			});
		}
	}

	protected override void Dispose(bool AF20E43D)
	{
		if (AF20E43D && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(AF20E43D);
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
		lblproccess.Size = new System.Drawing.Size(125, 16);
		lblproccess.TabIndex = 1;
		lblproccess.Text = "Downloading (0%)...";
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
		base.Name = "fDownloadFile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "frm_progress";
		base.Load += new System.EventHandler(fDownloadFile_Load);
		ResumeLayout(false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void A7845001()
	{
		lblproccess.Text = GClass18.EB2AF72C("Unzip file...");
	}

	[CompilerGenerated]
	private void method_4()
	{
		Close();
	}

	[CompilerGenerated]
	private void FA2B1F23()
	{
		Close();
	}
}
