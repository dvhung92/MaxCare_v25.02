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

public class fClearProfile : Form
{
	[CompilerGenerated]
	private sealed class Class96
	{
		internal int D20B4236;

		internal int ABB7EEA3;

		internal fClearProfile fClearProfile_0;

		internal int int_0;

		internal Action F9A0C5BB;

		internal void FCBE8A21()
		{
			try
			{
				if (CD035E01.D38A6B2C())
				{
					int num = 0;
					while (num < fClearProfile_0.list_0.Count)
					{
						ECAE1337 CS_0024_003C_003E8__locals0 = new ECAE1337
						{
							E0A28C89 = this
						};
						if (D20B4236 >= ABB7EEA3)
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
						Interlocked.Increment(ref D20B4236);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								CD035E01.CB3365A5(CS_0024_003C_003E8__locals0.E0A28C89.fClearProfile_0.list_0[CS_0024_003C_003E8__locals0.int_0]);
								Interlocked.Increment(ref CS_0024_003C_003E8__locals0.E0A28C89.int_0);
								CS_0024_003C_003E8__locals0.E0A28C89.fClearProfile_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), CS_0024_003C_003E8__locals0.E0A28C89.int_0, CS_0024_003C_003E8__locals0.E0A28C89.fClearProfile_0.list_0.Count));
								Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.E0A28C89.D20B4236);
							}
							catch
							{
							}
						}).Start();
					}
				}
				else
				{
					int num2 = 0;
					while (num2 < fClearProfile_0.list_0.Count)
					{
						Class97 CS_0024_003C_003E8__locals1 = new Class97
						{
							class96_0 = this
						};
						if (D20B4236 >= ABB7EEA3)
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
						Interlocked.Increment(ref D20B4236);
						CS_0024_003C_003E8__locals1.int_0 = num2++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								string path = GClass21.smethod_3() + "\\" + CS_0024_003C_003E8__locals1.class96_0.fClearProfile_0.list_0[CS_0024_003C_003E8__locals1.int_0];
								Directory.Delete(path, recursive: true);
								Interlocked.Increment(ref CS_0024_003C_003E8__locals1.class96_0.int_0);
								CS_0024_003C_003E8__locals1.class96_0.fClearProfile_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), CS_0024_003C_003E8__locals1.class96_0.int_0, CS_0024_003C_003E8__locals1.class96_0.fClearProfile_0.list_0.Count));
								Interlocked.Decrement(ref CS_0024_003C_003E8__locals1.class96_0.D20B4236);
							}
							catch
							{
							}
						}).Start();
					}
				}
				while (D20B4236 > 0)
				{
					GClass6.smethod_47(1.0);
				}
				fClearProfile_0.Invoke((Action)delegate
				{
					fClearProfile_0.Close();
					GClass24.A83252B5("Đã dọn dẹp profile xong!");
				});
			}
			catch
			{
			}
		}

		internal void A4A79800()
		{
			fClearProfile_0.Close();
			GClass24.A83252B5("Đã dọn dẹp profile xong!");
		}
	}

	[CompilerGenerated]
	private sealed class ECAE1337
	{
		internal int int_0;

		internal Class96 E0A28C89;

		internal void method_0()
		{
			try
			{
				CD035E01.CB3365A5(E0A28C89.fClearProfile_0.list_0[int_0]);
				Interlocked.Increment(ref E0A28C89.int_0);
				E0A28C89.fClearProfile_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), E0A28C89.int_0, E0A28C89.fClearProfile_0.list_0.Count));
				Interlocked.Decrement(ref E0A28C89.D20B4236);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class97
	{
		internal int int_0;

		internal Class96 class96_0;

		internal void method_0()
		{
			try
			{
				string path = GClass21.smethod_3() + "\\" + class96_0.fClearProfile_0.list_0[int_0];
				Directory.Delete(path, recursive: true);
				Interlocked.Increment(ref class96_0.int_0);
				class96_0.fClearProfile_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), class96_0.int_0, class96_0.fClearProfile_0.list_0.Count));
				Interlocked.Decrement(ref class96_0.D20B4236);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class B4100F28
	{
		internal fClearProfile fClearProfile_0;

		internal string F387F325;

		internal void method_0()
		{
			fClearProfile_0.B2960AB6.Text = F387F325;
		}
	}

	internal List<string> list_0 = new List<string>();

	internal IContainer A09C1680 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel D4AE5225;

	internal Button btnMinimize;

	internal Button E824CC8F;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuCustomLabel B2960AB6;

	internal PictureBox pictureBox1;

	public fClearProfile()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		btnAdd.Enabled = false;
		E824CC8F.Enabled = false;
		int int_0 = 0;
		method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), int_0, list_0.Count));
		int D20B4236 = 0;
		int ABB7EEA3 = 20;
		new Thread((ThreadStart)delegate
		{
			try
			{
				if (CD035E01.D38A6B2C())
				{
					int num = 0;
					while (num < list_0.Count)
					{
						if (D20B4236 >= ABB7EEA3)
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
						Interlocked.Increment(ref D20B4236);
						int int_2 = num++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								CD035E01.CB3365A5(list_0[int_2]);
								Interlocked.Increment(ref int_0);
								method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), int_0, list_0.Count));
								Interlocked.Decrement(ref D20B4236);
							}
							catch
							{
							}
						}).Start();
					}
				}
				else
				{
					int num2 = 0;
					while (num2 < list_0.Count)
					{
						if (D20B4236 >= ABB7EEA3)
						{
							Application.DoEvents();
							Thread.Sleep(200);
						}
						Interlocked.Increment(ref D20B4236);
						int int_ = num2++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								string path = GClass21.smethod_3() + "\\" + list_0[int_];
								Directory.Delete(path, recursive: true);
								Interlocked.Increment(ref int_0);
								method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp profile {0}/{1}..."), int_0, list_0.Count));
								Interlocked.Decrement(ref D20B4236);
							}
							catch
							{
							}
						}).Start();
					}
				}
				while (D20B4236 > 0)
				{
					GClass6.smethod_47(1.0);
				}
				Invoke((Action)delegate
				{
					Close();
					GClass24.A83252B5("Đã dọn dẹp profile xong!");
				});
			}
			catch
			{
			}
		}).Start();
	}

	private void E824CC8F_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B2960AB6_Click(object sender, EventArgs e)
	{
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

	private void method_1(string string_0)
	{
		Invoke((Action)delegate
		{
			B2960AB6.Text = string_0;
		});
	}

	private void fClearProfile_Load(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			try
			{
				List<string> list = method_0();
				if (CD035E01.D38A6B2C())
				{
					Dictionary<string, string> dictionary = CD035E01.smethod_2();
					foreach (KeyValuePair<string, string> item in dictionary)
					{
						if (!list.Contains(item.Key))
						{
							list_0.Add(item.Value);
						}
					}
				}
				else
				{
					List<string> list2 = Directory.GetDirectories(GClass21.smethod_3()).ToList();
					string text = "";
					for (int i = 0; i < list2.Count; i++)
					{
						text = list2[i].Substring(list2[i].LastIndexOf("\\") + 1);
						if (!list.Contains(text))
						{
							list_0.Add(text);
						}
					}
				}
				if (list_0.Count > 0)
				{
					Invoke((Action)delegate
					{
						B2960AB6.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} profile rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
						btnAdd.Visible = true;
						E824CC8F.Visible = true;
					});
				}
				else
				{
					Invoke((Action)delegate
					{
						Close();
						GClass24.A83252B5("Không có profile rác!");
					});
				}
			}
			catch (Exception)
			{
			}
		}).Start();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && A09C1680 != null)
		{
			A09C1680.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		A09C1680 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fClearProfile));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		D4AE5225 = new Bunifu.Framework.UI.BunifuCustomLabel();
		E824CC8F = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(A09C1680);
		B2960AB6 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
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
		bunifuCards1.Size = new System.Drawing.Size(396, 38);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(D4AE5225);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(396, 32);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(364, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		D4AE5225.BackColor = System.Drawing.Color.Transparent;
		D4AE5225.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D4AE5225.Dock = System.Windows.Forms.DockStyle.Fill;
		D4AE5225.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D4AE5225.ForeColor = System.Drawing.Color.Black;
		D4AE5225.Location = new System.Drawing.Point(0, 0);
		D4AE5225.Name = "bunifuCustomLabel1";
		D4AE5225.Size = new System.Drawing.Size(396, 32);
		D4AE5225.TabIndex = 1;
		D4AE5225.Text = "Dọn dẹp profile";
		D4AE5225.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E824CC8F.BackColor = System.Drawing.Color.Maroon;
		E824CC8F.Cursor = System.Windows.Forms.Cursors.Hand;
		E824CC8F.FlatAppearance.BorderSize = 0;
		E824CC8F.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E824CC8F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E824CC8F.ForeColor = System.Drawing.Color.White;
		E824CC8F.Location = new System.Drawing.Point(204, 105);
		E824CC8F.Name = "btnCancel";
		E824CC8F.Size = new System.Drawing.Size(92, 29);
		E824CC8F.TabIndex = 4;
		E824CC8F.Text = "Hủy";
		E824CC8F.UseVisualStyleBackColor = false;
		E824CC8F.Visible = false;
		E824CC8F.Click += new System.EventHandler(E824CC8F_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(100, 105);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Đồng ý";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Visible = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = D4AE5225;
		bunifuDragControl_0.Vertical = true;
		B2960AB6.BackColor = System.Drawing.Color.Transparent;
		B2960AB6.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B2960AB6.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B2960AB6.ForeColor = System.Drawing.Color.Black;
		B2960AB6.Location = new System.Drawing.Point(-1, 57);
		B2960AB6.Name = "lblStatus";
		B2960AB6.Size = new System.Drawing.Size(396, 32);
		B2960AB6.TabIndex = 21;
		B2960AB6.Text = "Đang quét profile...";
		B2960AB6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B2960AB6.Click += new System.EventHandler(B2960AB6_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(396, 145);
		base.Controls.Add(B2960AB6);
		base.Controls.Add(E824CC8F);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fClearProfile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fClearProfile_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void A0A51F20()
	{
		try
		{
			List<string> list = method_0();
			if (CD035E01.D38A6B2C())
			{
				Dictionary<string, string> dictionary = CD035E01.smethod_2();
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					if (!list.Contains(item.Key))
					{
						list_0.Add(item.Value);
					}
				}
			}
			else
			{
				List<string> list2 = Directory.GetDirectories(GClass21.smethod_3()).ToList();
				string text = "";
				for (int i = 0; i < list2.Count; i++)
				{
					text = list2[i].Substring(list2[i].LastIndexOf("\\") + 1);
					if (!list.Contains(text))
					{
						list_0.Add(text);
					}
				}
			}
			if (list_0.Count > 0)
			{
				Invoke((Action)delegate
				{
					B2960AB6.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} profile rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
					btnAdd.Visible = true;
					E824CC8F.Visible = true;
				});
			}
			else
			{
				Invoke((Action)delegate
				{
					Close();
					GClass24.A83252B5("Không có profile rác!");
				});
			}
		}
		catch (Exception)
		{
		}
	}

	[CompilerGenerated]
	private void method_2()
	{
		B2960AB6.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} profile rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
		btnAdd.Visible = true;
		E824CC8F.Visible = true;
	}

	[CompilerGenerated]
	private void method_3()
	{
		Close();
		GClass24.A83252B5("Không có profile rác!");
	}
}
