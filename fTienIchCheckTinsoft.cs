using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchCheckTinsoft : Form
{
	internal bool bool_0 = false;

	internal static List<string> list_0;

	internal static List<string> list_1;

	internal static bool bool_1;

	internal IContainer A52DA1B8 = null;

	internal BunifuCards bunifuCards1;

	internal Panel C685BD26;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button EBAF63A0;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal DataGridView dtgv;

	internal RichTextBox txtListProxy;

	internal Label D4287E8B;

	internal Label F486F18F;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn cProxy;

	internal DataGridViewTextBoxColumn cStatus;

	internal Button btnCheck;

	internal Button button1;

	internal Button ABAD1301;

	public fTienIchCheckTinsoft(bool bool_2 = false)
	{
		InitializeComponent();
		bool_1 = false;
		bool_0 = bool_2;
		GClass18.smethod_3(this);
	}

	private void EBAF63A0_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0(object sender, EventArgs e)
	{
		bool_1 = true;
		if (bool_0)
		{
			list_1 = new List<string>();
			for (int i = 0; i < dtgv.Rows.Count; i++)
			{
				if (Convert.ToBoolean(dtgv.Rows[i].Cells["cChose"].Value))
				{
					list_1.Add(GClass22.smethod_2(dtgv, i, "cId"));
				}
			}
			if (list_1.Count == 0)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng chọn ít nhất 1 thư mục!"), 2);
				return;
			}
		}
		else
		{
			list_0 = new List<string>();
			for (int j = 0; j < dtgv.Rows.Count; j++)
			{
				if (Convert.ToBoolean(dtgv.Rows[j].Cells["cChose"].Value))
				{
					list_0.Add(GClass22.smethod_2(dtgv, j, "cId"));
				}
			}
			if (list_0.Count == 0)
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng chọn ít nhất 1 thư mục!"), 2);
				return;
			}
		}
		Close();
	}

	private void dtgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (Convert.ToBoolean(dtgv.CurrentRow.Cells["cChose"].Value))
			{
				dtgv.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				dtgv.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private int method_1()
	{
		int num = 0;
		for (int i = 0; i < dtgv.Rows.Count; i++)
		{
			if (Convert.ToBoolean(dtgv.Rows[i].Cells["cChose"].Value))
			{
				num++;
			}
		}
		return num;
	}

	private void D3917492(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != 0)
		{
			return;
		}
		try
		{
			if (Convert.ToBoolean(dtgv.CurrentRow.Cells["cChose"].Value))
			{
				dtgv.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				dtgv.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private void txtListProxy_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtListProxy, D4287E8B);
	}

	private void F80F2EA7(int A8809B2E)
	{
		if (txtListProxy.Text.Trim() == "")
		{
			GClass24.A83252B5("Vui lòng nhập proxy trước!", 3);
			txtListProxy.Focus();
			return;
		}
		List<string> list = txtListProxy.Lines.ToList();
		list = GClass6.smethod_31(list);
		dtgv.Rows.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			dtgv.Rows.Add(i + 1, list[i], "Đang check...");
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				for (int j = 0; j < dtgv.RowCount; j++)
				{
					int int_0 = j;
					Thread thread2 = new Thread((ThreadStart)delegate
					{
						try
						{
							string text = dtgv.Rows[int_0].Cells["cProxy"].Value.ToString();
							string fA112E = "";
							switch (A8809B2E)
							{
							case 0:
								fA112E = new MaxCareLibPro.RequestXNet().RequestGet("http://proxy.tinsoftsv.com/api/getKeyInfo.php?key=" + text);
								break;
							case 1:
								fA112E = new MaxCareLibPro.RequestXNet().RequestGet("http://proxy.tinsoftsv.com/api/getProxy.php?key=" + text);
								break;
							case 2:
								fA112E = new MaxCareLibPro.RequestXNet().RequestGet("http://proxy.tinsoftsv.com/api/changeProxy.php?key=" + text + "&location=0");
								break;
							}
							GClass22.smethod_3(dtgv, int_0, "cStatus", fA112E);
						}
						catch
						{
						}
					});
					thread2.IsBackground = true;
					thread2.Start();
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void ABB9283F(object sender, EventArgs e)
	{
		F80F2EA7(0);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		F80F2EA7(1);
	}

	private void ABAD1301_Click(object sender, EventArgs e)
	{
		F80F2EA7(2);
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && A52DA1B8 != null)
		{
			A52DA1B8.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		A52DA1B8 = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C685BD26 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		EBAF63A0 = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(A52DA1B8);
		dtgv = new System.Windows.Forms.DataGridView();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cProxy = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
		txtListProxy = new System.Windows.Forms.RichTextBox();
		D4287E8B = new System.Windows.Forms.Label();
		F486F18F = new System.Windows.Forms.Label();
		btnCheck = new System.Windows.Forms.Button();
		button1 = new System.Windows.Forms.Button();
		ABAD1301 = new System.Windows.Forms.Button();
		bunifuCards1.SuspendLayout();
		C685BD26.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)dtgv).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(C685BD26);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(675, 34);
		bunifuCards1.TabIndex = 0;
		C685BD26.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C685BD26.BackColor = System.Drawing.Color.White;
		C685BD26.Controls.Add(pictureBox1);
		C685BD26.Controls.Add(EBAF63A0);
		C685BD26.Controls.Add(bunifuCustomLabel1);
		C685BD26.Location = new System.Drawing.Point(0, 3);
		C685BD26.Name = "pnlHeader";
		C685BD26.Size = new System.Drawing.Size(675, 28);
		C685BD26.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		EBAF63A0.Cursor = System.Windows.Forms.Cursors.Hand;
		EBAF63A0.Dock = System.Windows.Forms.DockStyle.Right;
		EBAF63A0.FlatAppearance.BorderSize = 0;
		EBAF63A0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EBAF63A0.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		EBAF63A0.ForeColor = System.Drawing.Color.White;
		EBAF63A0.Image = B912121A.FF26B42E;
		EBAF63A0.Location = new System.Drawing.Point(643, 0);
		EBAF63A0.Name = "btnMinimize";
		EBAF63A0.Size = new System.Drawing.Size(32, 28);
		EBAF63A0.TabIndex = 9;
		EBAF63A0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		EBAF63A0.UseVisualStyleBackColor = true;
		EBAF63A0.Click += new System.EventHandler(EBAF63A0_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(675, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Check status Tinsoft";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		dtgv.AllowUserToAddRows = false;
		dtgv.AllowUserToDeleteRows = false;
		dtgv.AllowUserToResizeRows = false;
		dtgv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		dtgv.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgv.Columns.AddRange(cStt, cProxy, cStatus);
		dtgv.Location = new System.Drawing.Point(15, 318);
		dtgv.Name = "dtgv";
		dtgv.ReadOnly = true;
		dtgv.RowHeadersVisible = false;
		dtgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgv.Size = new System.Drawing.Size(644, 211);
		dtgv.TabIndex = 7;
		dtgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(D3917492);
		dtgv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgv_CellDoubleClick);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		cStt.DefaultCellStyle = dataGridViewCellStyle2;
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.ReadOnly = true;
		cStt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		cStt.Width = 35;
		cProxy.HeaderText = "Proxy";
		cProxy.Name = "cProxy";
		cProxy.ReadOnly = true;
		cProxy.Width = 90;
		cStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cStatus.HeaderText = "Status";
		cStatus.Name = "cStatus";
		cStatus.ReadOnly = true;
		txtListProxy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		txtListProxy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		txtListProxy.Font = new System.Drawing.Font("Tahoma", 9.75f);
		txtListProxy.Location = new System.Drawing.Point(15, 68);
		txtListProxy.Name = "txtListProxy";
		txtListProxy.Size = new System.Drawing.Size(644, 182);
		txtListProxy.TabIndex = 146;
		txtListProxy.Text = "";
		txtListProxy.WordWrap = false;
		txtListProxy.TextChanged += new System.EventHandler(txtListProxy_TextChanged);
		D4287E8B.AutoSize = true;
		D4287E8B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		D4287E8B.Location = new System.Drawing.Point(12, 49);
		D4287E8B.Name = "label17";
		D4287E8B.Size = new System.Drawing.Size(103, 16);
		D4287E8B.TabIndex = 145;
		D4287E8B.Text = "Nhập Apikey (0):";
		F486F18F.AutoSize = true;
		F486F18F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		F486F18F.Location = new System.Drawing.Point(12, 299);
		F486F18F.Name = "label1";
		F486F18F.Size = new System.Drawing.Size(55, 16);
		F486F18F.TabIndex = 145;
		F486F18F.Text = "Kết quả:";
		btnCheck.BackColor = System.Drawing.Color.Green;
		btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCheck.FlatAppearance.BorderSize = 0;
		btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCheck.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCheck.ForeColor = System.Drawing.Color.White;
		btnCheck.Location = new System.Drawing.Point(147, 256);
		btnCheck.Name = "btnCheck";
		btnCheck.Size = new System.Drawing.Size(114, 33);
		btnCheck.TabIndex = 147;
		btnCheck.Text = "Get key info";
		btnCheck.UseVisualStyleBackColor = false;
		btnCheck.Click += new System.EventHandler(ABB9283F);
		button1.BackColor = System.Drawing.Color.Green;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Location = new System.Drawing.Point(283, 256);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(104, 33);
		button1.TabIndex = 147;
		button1.Text = "Get proxy";
		button1.UseVisualStyleBackColor = false;
		button1.Click += new System.EventHandler(button1_Click);
		ABAD1301.BackColor = System.Drawing.Color.Green;
		ABAD1301.Cursor = System.Windows.Forms.Cursors.Hand;
		ABAD1301.FlatAppearance.BorderSize = 0;
		ABAD1301.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		ABAD1301.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		ABAD1301.ForeColor = System.Drawing.Color.White;
		ABAD1301.Location = new System.Drawing.Point(407, 256);
		ABAD1301.Name = "button2";
		ABAD1301.Size = new System.Drawing.Size(108, 33);
		ABAD1301.TabIndex = 147;
		ABAD1301.Text = "Change proxy";
		ABAD1301.UseVisualStyleBackColor = false;
		ABAD1301.Click += new System.EventHandler(ABAD1301_Click);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(675, 547);
		base.Controls.Add(ABAD1301);
		base.Controls.Add(button1);
		base.Controls.Add(btnCheck);
		base.Controls.Add(txtListProxy);
		base.Controls.Add(F486F18F);
		base.Controls.Add(D4287E8B);
		base.Controls.Add(dtgv);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fTienIchCheckTinsoft";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		bunifuCards1.ResumeLayout(false);
		C685BD26.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)dtgv).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
