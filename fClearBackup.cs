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

public class fClearBackup : Form
{
	[CompilerGenerated]
	private sealed class A9BBDCA6
	{
		internal int C91EDA1C;

		internal int int_0;

		internal string D782692F;

		internal fClearBackup fClearBackup_0;

		internal int int_1;

		internal Action action_0;

		internal void method_0()
		{
			try
			{
				int num = 0;
				while (num < fClearBackup_0.list_0.Count)
				{
					if (C91EDA1C < int_0)
					{
						C895B12B CS_0024_003C_003E8__locals0 = new C895B12B
						{
							a9BBDCA6_0 = this
						};
						Interlocked.Increment(ref C91EDA1C);
						CS_0024_003C_003E8__locals0.int_0 = num++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								string path = CS_0024_003C_003E8__locals0.a9BBDCA6_0.D782692F + "\\" + CS_0024_003C_003E8__locals0.a9BBDCA6_0.fClearBackup_0.list_0[CS_0024_003C_003E8__locals0.int_0];
								Directory.Delete(path, recursive: true);
								Interlocked.Increment(ref CS_0024_003C_003E8__locals0.a9BBDCA6_0.int_1);
								CS_0024_003C_003E8__locals0.a9BBDCA6_0.fClearBackup_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp backup {0}/{1}..."), CS_0024_003C_003E8__locals0.a9BBDCA6_0.int_1, CS_0024_003C_003E8__locals0.a9BBDCA6_0.fClearBackup_0.list_0.Count));
								Interlocked.Decrement(ref CS_0024_003C_003E8__locals0.a9BBDCA6_0.C91EDA1C);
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
				while (C91EDA1C > 0)
				{
					GClass6.smethod_47(1.0);
				}
				fClearBackup_0.Invoke((Action)delegate
				{
					fClearBackup_0.Close();
					GClass24.A83252B5("Đã dọn dẹp file backup xong!");
				});
			}
			catch
			{
			}
		}

		internal void D5341313()
		{
			fClearBackup_0.Close();
			GClass24.A83252B5("Đã dọn dẹp file backup xong!");
		}
	}

	[CompilerGenerated]
	private sealed class C895B12B
	{
		internal int int_0;

		internal A9BBDCA6 a9BBDCA6_0;

		internal void method_0()
		{
			try
			{
				string path = a9BBDCA6_0.D782692F + "\\" + a9BBDCA6_0.fClearBackup_0.list_0[int_0];
				Directory.Delete(path, recursive: true);
				Interlocked.Increment(ref a9BBDCA6_0.int_1);
				a9BBDCA6_0.fClearBackup_0.method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp backup {0}/{1}..."), a9BBDCA6_0.int_1, a9BBDCA6_0.fClearBackup_0.list_0.Count));
				Interlocked.Decrement(ref a9BBDCA6_0.C91EDA1C);
			}
			catch
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class61
	{
		internal fClearBackup B31E3888;

		internal string string_0;

		internal void method_0()
		{
			B31E3888.F8B1DB2A.Text = string_0;
		}
	}

	internal List<string> list_0 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards A496C797;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuCustomLabel F8B1DB2A;

	internal PictureBox pictureBox1;

	public fClearBackup()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(F8B1DB2A);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(btnCancel);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		btnAdd.Enabled = false;
		btnCancel.Enabled = false;
		method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp backup {0}/{1}..."), 0, list_0.Count));
		int C91EDA1C = 0;
		int int_0 = 20;
		int int_1 = 0;
		string D782692F = GClass23.smethod_0() + "\\backup";
		new Thread((ThreadStart)delegate
		{
			try
			{
				int num = 0;
				while (num < list_0.Count)
				{
					if (C91EDA1C < int_0)
					{
						Interlocked.Increment(ref C91EDA1C);
						int int_2 = num++;
						new Thread((ThreadStart)delegate
						{
							try
							{
								string path = D782692F + "\\" + list_0[int_2];
								Directory.Delete(path, recursive: true);
								Interlocked.Increment(ref int_1);
								method_1(string.Format(GClass18.EB2AF72C("Đang dọn dẹp backup {0}/{1}..."), int_1, list_0.Count));
								Interlocked.Decrement(ref C91EDA1C);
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
				while (C91EDA1C > 0)
				{
					GClass6.smethod_47(1.0);
				}
				Invoke((Action)delegate
				{
					Close();
					GClass24.A83252B5("Đã dọn dẹp file backup xong!");
				});
			}
			catch
			{
			}
		}).Start();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CFB026A3(object sender, EventArgs e)
	{
	}

	private List<string> A5836619()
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
			F8B1DB2A.Text = string_0;
		});
	}

	private void fClearBackup_Load(object sender, EventArgs e)
	{
		new Thread((ThreadStart)delegate
		{
			try
			{
				List<string> list = Directory.GetDirectories(GClass23.smethod_0() + "\\backup").ToList();
				List<string> list2 = A5836619();
				string text = "";
				for (int i = 0; i < list.Count; i++)
				{
					text = list[i].Substring(list[i].LastIndexOf("\\") + 1);
					if (!list2.Contains(text))
					{
						list_0.Add(text);
					}
				}
				if (list_0.Count > 0)
				{
					Invoke((Action)delegate
					{
						F8B1DB2A.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} file backup rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
						btnAdd.Visible = true;
						btnCancel.Visible = true;
					});
				}
				else
				{
					Invoke((Action)delegate
					{
						Close();
						GClass24.A83252B5("Không có file backup rác!");
					});
				}
			}
			catch
			{
			}
		}).Start();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fClearBackup));
		A496C797 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		F8B1DB2A = new Bunifu.Framework.UI.BunifuCustomLabel();
		A496C797.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		A496C797.BackColor = System.Drawing.Color.White;
		A496C797.BorderRadius = 0;
		A496C797.BottomSahddow = true;
		A496C797.color = System.Drawing.Color.SaddleBrown;
		A496C797.Controls.Add(pnlHeader);
		A496C797.Dock = System.Windows.Forms.DockStyle.Top;
		A496C797.LeftSahddow = false;
		A496C797.Location = new System.Drawing.Point(0, 0);
		A496C797.Name = "bunifuCards1";
		A496C797.RightSahddow = true;
		A496C797.ShadowDepth = 20;
		A496C797.Size = new System.Drawing.Size(396, 38);
		A496C797.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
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
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(396, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Dọn dẹp backup";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(204, 105);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Hủy";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Visible = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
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
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		F8B1DB2A.BackColor = System.Drawing.Color.Transparent;
		F8B1DB2A.Cursor = System.Windows.Forms.Cursors.SizeAll;
		F8B1DB2A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F8B1DB2A.ForeColor = System.Drawing.Color.Black;
		F8B1DB2A.Location = new System.Drawing.Point(-1, 57);
		F8B1DB2A.Name = "lblStatus";
		F8B1DB2A.Size = new System.Drawing.Size(396, 32);
		F8B1DB2A.TabIndex = 21;
		F8B1DB2A.Text = "Đang quét file backup...";
		F8B1DB2A.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F8B1DB2A.Click += new System.EventHandler(CFB026A3);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(396, 145);
		base.Controls.Add(F8B1DB2A);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(A496C797);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fClearBackup";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fClearBackup_Load);
		A496C797.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}

	[CompilerGenerated]
	private void BD23B98C()
	{
		try
		{
			List<string> list = Directory.GetDirectories(GClass23.smethod_0() + "\\backup").ToList();
			List<string> list2 = A5836619();
			string text = "";
			for (int i = 0; i < list.Count; i++)
			{
				text = list[i].Substring(list[i].LastIndexOf("\\") + 1);
				if (!list2.Contains(text))
				{
					list_0.Add(text);
				}
			}
			if (list_0.Count > 0)
			{
				Invoke((Action)delegate
				{
					F8B1DB2A.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} file backup rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
					btnAdd.Visible = true;
					btnCancel.Visible = true;
				});
			}
			else
			{
				Invoke((Action)delegate
				{
					Close();
					GClass24.A83252B5("Không có file backup rác!");
				});
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private void method_2()
	{
		F8B1DB2A.Text = string.Format(GClass18.EB2AF72C("Tìm thấy {0} file backup rác!"), list_0.Count) + "\r\n" + GClass18.EB2AF72C("Bạn có muốn dọn dẹp?");
		btnAdd.Visible = true;
		btnCancel.Visible = true;
	}

	[CompilerGenerated]
	private void F22AA1BC()
	{
		Close();
		GClass24.A83252B5("Không có file backup rác!");
	}
}
