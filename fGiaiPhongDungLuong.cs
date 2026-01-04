using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fGiaiPhongDungLuong : Form
{
	[CompilerGenerated]
	private sealed class Class62
	{
		internal Label label_0;

		internal string string_0;

		internal void method_0()
		{
			label_0.Text = string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class63
	{
		internal Label E7A1D4A1;

		internal void D0322526()
		{
			E7A1D4A1.Visible = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class64
	{
		internal bool bool_0;

		internal Label FD3E10BE;

		internal void F6BBED15()
		{
			if (bool_0)
			{
				FD3E10BE.Font = new Font("Tahoma", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			}
			else
			{
				FD3E10BE.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class65
	{
		internal List<string> D1AAA7A2;

		internal fGiaiPhongDungLuong fGiaiPhongDungLuong_0;
	}

	[CompilerGenerated]
	private sealed class Class66
	{
		internal int int_0;

		internal int F3B03C99;

		internal Class65 E1949306;
	}

	[CompilerGenerated]
	private sealed class D4AE5EA0
	{
		internal int int_0;

		internal Class66 AF1C643C;

		internal void method_0()
		{
			try
			{
				string fB3E = GClass21.smethod_3() + "\\" + AF1C643C.E1949306.D1AAA7A2[int_0];
				GClass6.DeleteFolder(fB3E);
				Interlocked.Increment(ref AF1C643C.int_0);
				AF1C643C.E1949306.fGiaiPhongDungLuong_0.method_1(AF1C643C.E1949306.fGiaiPhongDungLuong_0.lblStatusDonDepProfileRac, GClass18.EB2AF72C("Đang chạy") + $" {AF1C643C.int_0}/{AF1C643C.E1949306.D1AAA7A2.Count}...");
				Interlocked.Decrement(ref AF1C643C.F3B03C99);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class FC195014
	{
		internal int C01B7D36;

		internal List<string> B8B9C71E;

		internal int F7806B39;

		internal fGiaiPhongDungLuong fGiaiPhongDungLuong_0;
	}

	[CompilerGenerated]
	private sealed class Class67
	{
		internal string string_0;

		internal FC195014 A031413C;

		internal void method_0()
		{
			try
			{
				string fF2AE09C = GClass21.smethod_3() + "\\" + string_0;
				GClass6.DeleteCacheProfile(fF2AE09C);
				Interlocked.Increment(ref A031413C.C01B7D36);
				A031413C.fGiaiPhongDungLuong_0.method_1(A031413C.fGiaiPhongDungLuong_0.lblStatusXoaCacheProfile, GClass18.EB2AF72C("Đang chạy") + $" {A031413C.C01B7D36}/{A031413C.B8B9C71E.Count}...");
				Interlocked.Decrement(ref A031413C.F7806B39);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class68
	{
		internal List<string> DA32F4B1;

		internal int D1ADD714;

		internal int int_0;

		internal fGiaiPhongDungLuong EBA24F89;
	}

	[CompilerGenerated]
	private sealed class Class69
	{
		internal int A58AEC06;

		internal Class68 class68_0;

		internal void method_0()
		{
			try
			{
				GClass6.DeleteFolder(class68_0.DA32F4B1[A58AEC06]);
				Interlocked.Increment(ref class68_0.D1ADD714);
				class68_0.EBA24F89.method_1(class68_0.EBA24F89.lblStatusXoaTemp, GClass18.EB2AF72C("Đang chạy") + $" {class68_0.D1ADD714}/{class68_0.DA32F4B1.Count}...");
				Interlocked.Decrement(ref class68_0.int_0);
			}
			catch
			{
			}
		}
	}

	internal bool F5896EB7 = false;

	internal bool BA21A6BE = false;

	internal IContainer A68B2584 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button F6BD4B22;

	internal BunifuDragControl DF17D195;

	internal PictureBox A9BB362C;

	internal Label B613FCAA;

	internal Label C2A14A0A;

	internal Label EE8E532C;

	internal Label lblStatusXoaFileRac;

	internal Label lblStatusDonDepProfileRac;

	internal Label lblStatusXoaCacheProfile;

	internal Label lblStatusXoaTemp;

	internal Label lblXoaTemp;

	public fGiaiPhongDungLuong(bool F821A8BB = false)
	{
		InitializeComponent();
		F5896EB7 = F821A8BB;
		GClass18.smethod_3(this);
	}

	private void EA1B91BC(object sender, EventArgs e)
	{
		Close();
	}

	private void F6BD4B22_Click(object sender, EventArgs e)
	{
		F6BD4B22.Invoke((Action)delegate
		{
			F6BD4B22.Enabled = false;
		});
		BA21A6BE = true;
	}

	private List<string> method_0()
	{
		List<string> list = new List<string>();
		try
		{
			DataTable dataTable = C68154AC.EA237FB6();
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				list.Add(dataTable.Rows[i]["uid"].ToString());
			}
		}
		catch
		{
		}
		return list;
	}

	private void method_1(Label label_0, string E0221BB3)
	{
		try
		{
			Invoke((Action)delegate
			{
				label_0.Text = E0221BB3;
			});
		}
		catch
		{
		}
	}

	private void CF9BB98F(Label label_0)
	{
		try
		{
			Invoke((Action)delegate
			{
				label_0.Visible = true;
			});
		}
		catch
		{
		}
	}

	private void C4BD3594(Label label_0, bool bool_0 = true)
	{
		try
		{
			Invoke((Action)delegate
			{
				if (bool_0)
				{
					label_0.Font = new Font("Tahoma", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
				}
				else
				{
					label_0.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
				}
			});
		}
		catch
		{
		}
	}

	private void A798AE0F(object sender, EventArgs e)
	{
		GClass6.KillProcess("chromedriver");
		new Thread((ThreadStart)delegate
		{
			try
			{
				C4BD3594(B613FCAA);
				method_1(lblStatusXoaFileRac, GClass18.EB2AF72C("Đang chạy") + "...");
				CF9BB98F(lblStatusXoaFileRac);
				GClass6.DeleteFolder("log");
				GClass6.DeleteFolder("log_capture");
				GClass6.DeleteFolder("Plugins");
				GClass6.DeleteFolder("golike");
				GClass6.smethod_66("logJob.txt");
				if (!BA21A6BE)
				{
					method_1(lblStatusXoaFileRac, GClass18.EB2AF72C("Hoàn thành!"));
					C4BD3594(B613FCAA, bool_0: false);
					C4BD3594(C2A14A0A);
					method_1(lblStatusDonDepProfileRac, "");
					CF9BB98F(lblStatusDonDepProfileRac);
					int num = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
					List<string> list = Directory.GetDirectories(GClass21.smethod_3()).ToList();
					List<string> list2 = method_0();
					List<string> D1AAA7A2 = new List<string>();
					string text = "";
					for (int i = 0; i < list.Count; i++)
					{
						text = list[i].Substring(list[i].LastIndexOf("\\") + 1);
						if (!list2.Contains(text))
						{
							D1AAA7A2.Add(text);
						}
					}
					try
					{
						int F3B03C99 = 0;
						int int_2 = 0;
						int num2 = 0;
						while (num2 < D1AAA7A2.Count && !BA21A6BE)
						{
							if (F3B03C99 < num)
							{
								Interlocked.Increment(ref F3B03C99);
								int int_ = num2++;
								new Thread((ThreadStart)delegate
								{
									try
									{
										string fB3E = GClass21.smethod_3() + "\\" + D1AAA7A2[int_];
										GClass6.DeleteFolder(fB3E);
										Interlocked.Increment(ref int_2);
										method_1(lblStatusDonDepProfileRac, GClass18.EB2AF72C("Đang chạy") + $" {int_2}/{D1AAA7A2.Count}...");
										Interlocked.Decrement(ref F3B03C99);
									}
									catch
									{
									}
								}).Start();
							}
							else
							{
								Application.DoEvents();
								Thread.Sleep(200);
							}
						}
						while (F3B03C99 > 0)
						{
							GClass6.smethod_47(1.0);
						}
					}
					catch
					{
					}
					if (!BA21A6BE)
					{
						method_1(lblStatusDonDepProfileRac, GClass18.EB2AF72C("Hoàn thành!"));
						C4BD3594(C2A14A0A, bool_0: false);
						C4BD3594(EE8E532C);
						method_1(lblStatusXoaCacheProfile, "");
						CF9BB98F(lblStatusXoaCacheProfile);
						int F7806B39 = 0;
						int C01B7D36 = 0;
						List<string> B8B9C71E = method_0();
						int num3 = 0;
						while (num3 < B8B9C71E.Count && !BA21A6BE)
						{
							if (F7806B39 < num)
							{
								Interlocked.Increment(ref F7806B39);
								string string_0 = B8B9C71E[num3++];
								new Thread((ThreadStart)delegate
								{
									try
									{
										string fF2AE09C = GClass21.smethod_3() + "\\" + string_0;
										GClass6.DeleteCacheProfile(fF2AE09C);
										Interlocked.Increment(ref C01B7D36);
										method_1(lblStatusXoaCacheProfile, GClass18.EB2AF72C("Đang chạy") + $" {C01B7D36}/{B8B9C71E.Count}...");
										Interlocked.Decrement(ref F7806B39);
									}
									catch
									{
									}
								}).Start();
							}
							else
							{
								Application.DoEvents();
								Thread.Sleep(200);
							}
						}
						while (F7806B39 > 0)
						{
							GClass6.smethod_47(1.0);
						}
						if (!BA21A6BE)
						{
							method_1(lblStatusXoaCacheProfile, GClass18.EB2AF72C("Hoàn thành!"));
							C4BD3594(EE8E532C, bool_0: false);
							C4BD3594(lblXoaTemp);
							method_1(lblStatusXoaTemp, "");
							CF9BB98F(lblStatusXoaTemp);
							try
							{
								int int_0 = 0;
								int D1ADD714 = 0;
								List<string> DA32F4B1 = Directory.GetDirectories(Path.GetTempPath()).ToList();
								int num4 = 0;
								while (num4 < DA32F4B1.Count && !BA21A6BE)
								{
									if (int_0 < num)
									{
										Interlocked.Increment(ref int_0);
										int A58AEC6 = num4++;
										new Thread((ThreadStart)delegate
										{
											try
											{
												GClass6.DeleteFolder(DA32F4B1[A58AEC6]);
												Interlocked.Increment(ref D1ADD714);
												method_1(lblStatusXoaTemp, GClass18.EB2AF72C("Đang chạy") + $" {D1ADD714}/{DA32F4B1.Count}...");
												Interlocked.Decrement(ref int_0);
											}
											catch
											{
											}
										}).Start();
									}
									else
									{
										Application.DoEvents();
										Thread.Sleep(200);
									}
								}
								while (int_0 > 0)
								{
									GClass6.smethod_47(1.0);
								}
							}
							catch
							{
							}
							GClass6.DeleteTempFile();
						}
					}
				}
				if (F5896EB7 && !BA21A6BE)
				{
					GClass6.smethod_21();
				}
				Invoke((Action)delegate
				{
					Close();
				});
			}
			catch (Exception ex)
			{
				GClass24.A83252B5("Error:\n" + ex.ToString());
			}
		}).Start();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && A68B2584 != null)
		{
			A68B2584.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		A68B2584 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		A9BB362C = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		F6BD4B22 = new System.Windows.Forms.Button();
		DF17D195 = new Bunifu.Framework.UI.BunifuDragControl(A68B2584);
		B613FCAA = new System.Windows.Forms.Label();
		C2A14A0A = new System.Windows.Forms.Label();
		EE8E532C = new System.Windows.Forms.Label();
		lblStatusXoaFileRac = new System.Windows.Forms.Label();
		lblStatusDonDepProfileRac = new System.Windows.Forms.Label();
		lblStatusXoaCacheProfile = new System.Windows.Forms.Label();
		lblStatusXoaTemp = new System.Windows.Forms.Label();
		lblXoaTemp = new System.Windows.Forms.Label();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)A9BB362C).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(pnlHeader);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(373, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(A9BB362C);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(373, 32);
		pnlHeader.TabIndex = 9;
		A9BB362C.Cursor = System.Windows.Forms.Cursors.Default;
		A9BB362C.Image = B912121A.D7043492;
		A9BB362C.Location = new System.Drawing.Point(3, 2);
		A9BB362C.Name = "pictureBox1";
		A9BB362C.Size = new System.Drawing.Size(34, 27);
		A9BB362C.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		A9BB362C.TabIndex = 17;
		A9BB362C.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.Enabled = false;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = B912121A.FF26B42E;
		btnMinimize.Location = new System.Drawing.Point(341, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(EA1B91BC);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(373, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Giải phóng dung lượng";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F6BD4B22.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F6BD4B22.BackColor = System.Drawing.Color.Maroon;
		F6BD4B22.Cursor = System.Windows.Forms.Cursors.Hand;
		F6BD4B22.FlatAppearance.BorderSize = 0;
		F6BD4B22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F6BD4B22.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F6BD4B22.ForeColor = System.Drawing.Color.White;
		F6BD4B22.Location = new System.Drawing.Point(142, 191);
		F6BD4B22.Name = "btnCancel";
		F6BD4B22.Size = new System.Drawing.Size(92, 29);
		F6BD4B22.TabIndex = 4;
		F6BD4B22.Text = "Dừng";
		F6BD4B22.UseVisualStyleBackColor = false;
		F6BD4B22.Click += new System.EventHandler(F6BD4B22_Click);
		DF17D195.Fixed = true;
		DF17D195.Horizontal = true;
		DF17D195.TargetControl = bunifuCustomLabel1;
		DF17D195.Vertical = true;
		B613FCAA.AutoSize = true;
		B613FCAA.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B613FCAA.Location = new System.Drawing.Point(35, 71);
		B613FCAA.Name = "lblXoaFileRac";
		B613FCAA.Size = new System.Drawing.Size(90, 16);
		B613FCAA.TabIndex = 5;
		B613FCAA.Text = "1. Xóa File rác";
		C2A14A0A.AutoSize = true;
		C2A14A0A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C2A14A0A.Location = new System.Drawing.Point(35, 95);
		C2A14A0A.Name = "lblDonDepProfileRac";
		C2A14A0A.Size = new System.Drawing.Size(131, 16);
		C2A14A0A.TabIndex = 5;
		C2A14A0A.Text = "2. Dọn dẹp profile rác";
		EE8E532C.AutoSize = true;
		EE8E532C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EE8E532C.Location = new System.Drawing.Point(35, 119);
		EE8E532C.Name = "lblXoaCacheProfile";
		EE8E532C.Size = new System.Drawing.Size(123, 16);
		EE8E532C.TabIndex = 5;
		EE8E532C.Text = "3. Xóa Cache profile";
		lblStatusXoaFileRac.AutoSize = true;
		lblStatusXoaFileRac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatusXoaFileRac.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatusXoaFileRac.Location = new System.Drawing.Point(200, 71);
		lblStatusXoaFileRac.Name = "lblStatusXoaFileRac";
		lblStatusXoaFileRac.Size = new System.Drawing.Size(79, 16);
		lblStatusXoaFileRac.TabIndex = 5;
		lblStatusXoaFileRac.Text = "Đang chạy...";
		lblStatusXoaFileRac.Visible = false;
		lblStatusDonDepProfileRac.AutoSize = true;
		lblStatusDonDepProfileRac.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatusDonDepProfileRac.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatusDonDepProfileRac.Location = new System.Drawing.Point(200, 95);
		lblStatusDonDepProfileRac.Name = "lblStatusDonDepProfileRac";
		lblStatusDonDepProfileRac.Size = new System.Drawing.Size(102, 16);
		lblStatusDonDepProfileRac.TabIndex = 5;
		lblStatusDonDepProfileRac.Text = "Đang chạy 0/0...";
		lblStatusDonDepProfileRac.Visible = false;
		lblStatusXoaCacheProfile.AutoSize = true;
		lblStatusXoaCacheProfile.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatusXoaCacheProfile.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatusXoaCacheProfile.Location = new System.Drawing.Point(200, 119);
		lblStatusXoaCacheProfile.Name = "lblStatusXoaCacheProfile";
		lblStatusXoaCacheProfile.Size = new System.Drawing.Size(102, 16);
		lblStatusXoaCacheProfile.TabIndex = 5;
		lblStatusXoaCacheProfile.Text = "Đang chạy 0/0...";
		lblStatusXoaCacheProfile.Visible = false;
		lblStatusXoaTemp.AutoSize = true;
		lblStatusXoaTemp.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblStatusXoaTemp.ForeColor = System.Drawing.Color.DarkGreen;
		lblStatusXoaTemp.Location = new System.Drawing.Point(200, 144);
		lblStatusXoaTemp.Name = "lblStatusXoaTemp";
		lblStatusXoaTemp.Size = new System.Drawing.Size(102, 16);
		lblStatusXoaTemp.TabIndex = 5;
		lblStatusXoaTemp.Text = "Đang chạy 0/0...";
		lblStatusXoaTemp.Visible = false;
		lblXoaTemp.AutoSize = true;
		lblXoaTemp.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblXoaTemp.Location = new System.Drawing.Point(35, 144);
		lblXoaTemp.Name = "lblXoaTemp";
		lblXoaTemp.Size = new System.Drawing.Size(81, 16);
		lblXoaTemp.TabIndex = 5;
		lblXoaTemp.Text = "4. Xóa Temp";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(373, 232);
		base.Controls.Add(lblXoaTemp);
		base.Controls.Add(EE8E532C);
		base.Controls.Add(lblStatusXoaTemp);
		base.Controls.Add(C2A14A0A);
		base.Controls.Add(lblStatusXoaCacheProfile);
		base.Controls.Add(lblStatusDonDepProfileRac);
		base.Controls.Add(lblStatusXoaFileRac);
		base.Controls.Add(B613FCAA);
		base.Controls.Add(F6BD4B22);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fGiaiPhongDungLuong";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(A798AE0F);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)A9BB362C).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}

	[CompilerGenerated]
	private void DEA5BF87()
	{
		F6BD4B22.Enabled = false;
	}

	[CompilerGenerated]
	private void method_2()
	{
		try
		{
			C4BD3594(B613FCAA);
			method_1(lblStatusXoaFileRac, GClass18.EB2AF72C("Đang chạy") + "...");
			CF9BB98F(lblStatusXoaFileRac);
			GClass6.DeleteFolder("log");
			GClass6.DeleteFolder("log_capture");
			GClass6.DeleteFolder("Plugins");
			GClass6.DeleteFolder("golike");
			GClass6.smethod_66("logJob.txt");
			if (!BA21A6BE)
			{
				method_1(lblStatusXoaFileRac, GClass18.EB2AF72C("Hoàn thành!"));
				C4BD3594(B613FCAA, bool_0: false);
				C4BD3594(C2A14A0A);
				method_1(lblStatusDonDepProfileRac, "");
				CF9BB98F(lblStatusDonDepProfileRac);
				int num = GClass21.smethod_0("configGeneral").method_4("nudHideThread", 10);
				List<string> list = Directory.GetDirectories(GClass21.smethod_3()).ToList();
				List<string> list2 = method_0();
				List<string> D1AAA7A2 = new List<string>();
				string text = "";
				for (int i = 0; i < list.Count; i++)
				{
					text = list[i].Substring(list[i].LastIndexOf("\\") + 1);
					if (!list2.Contains(text))
					{
						D1AAA7A2.Add(text);
					}
				}
				try
				{
					int F3B03C99 = 0;
					int int_2 = 0;
					int num2 = 0;
					while (num2 < D1AAA7A2.Count && !BA21A6BE)
					{
						if (F3B03C99 < num)
						{
							Interlocked.Increment(ref F3B03C99);
							int int_ = num2++;
							new Thread((ThreadStart)delegate
							{
								try
								{
									string fB3E = GClass21.smethod_3() + "\\" + D1AAA7A2[int_];
									GClass6.DeleteFolder(fB3E);
									Interlocked.Increment(ref int_2);
									method_1(lblStatusDonDepProfileRac, GClass18.EB2AF72C("Đang chạy") + $" {int_2}/{D1AAA7A2.Count}...");
									Interlocked.Decrement(ref F3B03C99);
								}
								catch
								{
								}
							}).Start();
						}
						else
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
					}
					while (F3B03C99 > 0)
					{
						GClass6.smethod_47(1.0);
					}
				}
				catch
				{
				}
				if (!BA21A6BE)
				{
					method_1(lblStatusDonDepProfileRac, GClass18.EB2AF72C("Hoàn thành!"));
					C4BD3594(C2A14A0A, bool_0: false);
					C4BD3594(EE8E532C);
					method_1(lblStatusXoaCacheProfile, "");
					CF9BB98F(lblStatusXoaCacheProfile);
					int F7806B39 = 0;
					int C01B7D36 = 0;
					List<string> B8B9C71E = method_0();
					int num3 = 0;
					while (num3 < B8B9C71E.Count && !BA21A6BE)
					{
						if (F7806B39 < num)
						{
							Interlocked.Increment(ref F7806B39);
							string string_0 = B8B9C71E[num3++];
							new Thread((ThreadStart)delegate
							{
								try
								{
									string fF2AE09C = GClass21.smethod_3() + "\\" + string_0;
									GClass6.DeleteCacheProfile(fF2AE09C);
									Interlocked.Increment(ref C01B7D36);
									method_1(lblStatusXoaCacheProfile, GClass18.EB2AF72C("Đang chạy") + $" {C01B7D36}/{B8B9C71E.Count}...");
									Interlocked.Decrement(ref F7806B39);
								}
								catch
								{
								}
							}).Start();
						}
						else
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
					}
					while (F7806B39 > 0)
					{
						GClass6.smethod_47(1.0);
					}
					if (!BA21A6BE)
					{
						method_1(lblStatusXoaCacheProfile, GClass18.EB2AF72C("Hoàn thành!"));
						C4BD3594(EE8E532C, bool_0: false);
						C4BD3594(lblXoaTemp);
						method_1(lblStatusXoaTemp, "");
						CF9BB98F(lblStatusXoaTemp);
						try
						{
							int int_0 = 0;
							int D1ADD714 = 0;
							List<string> DA32F4B1 = Directory.GetDirectories(Path.GetTempPath()).ToList();
							int num4 = 0;
							while (num4 < DA32F4B1.Count && !BA21A6BE)
							{
								if (int_0 < num)
								{
									Interlocked.Increment(ref int_0);
									int A58AEC6 = num4++;
									new Thread((ThreadStart)delegate
									{
										try
										{
											GClass6.DeleteFolder(DA32F4B1[A58AEC6]);
											Interlocked.Increment(ref D1ADD714);
											method_1(lblStatusXoaTemp, GClass18.EB2AF72C("Đang chạy") + $" {D1ADD714}/{DA32F4B1.Count}...");
											Interlocked.Decrement(ref int_0);
										}
										catch
										{
										}
									}).Start();
								}
								else
								{
									Application.DoEvents();
									Thread.Sleep(200);
								}
							}
							while (int_0 > 0)
							{
								GClass6.smethod_47(1.0);
							}
						}
						catch
						{
						}
						GClass6.DeleteTempFile();
					}
				}
			}
			if (F5896EB7 && !BA21A6BE)
			{
				GClass6.smethod_21();
			}
			Invoke((Action)delegate
			{
				Close();
			});
		}
		catch (Exception ex)
		{
			GClass24.A83252B5("Error:\n" + ex.ToString());
		}
	}

	[CompilerGenerated]
	private void A70A6B83()
	{
		Close();
	}
}
