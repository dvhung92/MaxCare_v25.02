using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChonThuMuc : Form
{
	internal bool AC9F47A0 = false;

	internal static List<string> list_0;

	internal static List<string> F58DD701;

	internal static bool B6B98A22;

	internal IContainer AD344D01 = null;

	internal BunifuCards bunifuCards1;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button B680840B;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal Label F037B0B5;

	internal Label CA92B71A;

	internal Label AC986C2A;

	internal Label lblCountChoose;

	internal Label A490C52F;

	internal DataGridView E38204B5;

	internal CheckBox checkBox1;

	internal DataGridViewCheckBoxColumn cChose;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn EEB7AC17;

	internal DataGridViewTextBoxColumn cThuMuc;

	internal Button button4;

	internal Button button5;

	public fChonThuMuc(bool bool_0 = false)
	{
		InitializeComponent();
		B6B98A22 = false;
		AC9F47A0 = bool_0;
		GClass18.smethod_3(this);
	}

	private void A5912293(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		B6B98A22 = true;
		if (AC9F47A0)
		{
			F58DD701 = new List<string>();
			for (int i = 0; i < E38204B5.Rows.Count; i++)
			{
				if (Convert.ToBoolean(E38204B5.Rows[i].Cells["cChose"].Value))
				{
					F58DD701.Add(GClass22.smethod_2(E38204B5, i, "cId"));
				}
			}
			if (F58DD701.Count == 0)
			{
				GClass24.A83252B5("Vui lòng chọn ít nhất 1 thư mục!", 2);
				return;
			}
		}
		else
		{
			list_0 = new List<string>();
			for (int j = 0; j < E38204B5.Rows.Count; j++)
			{
				if (Convert.ToBoolean(E38204B5.Rows[j].Cells["cChose"].Value))
				{
					list_0.Add(GClass22.smethod_2(E38204B5, j, "cId"));
				}
			}
			if (list_0.Count == 0)
			{
				GClass24.A83252B5("Vui lòng chọn ít nhất 1 thư mục!", 2);
				return;
			}
		}
		Close();
	}

	private void B680840B_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fChonThuMuc_Load(object sender, EventArgs e)
	{
		if (AC9F47A0)
		{
			if (F58DD701 == null)
			{
				F58DD701 = new List<string>();
			}
			EF3E682A(F58DD701);
		}
		else
		{
			if (list_0 == null)
			{
				list_0 = new List<string>();
			}
			EF3E682A(list_0);
		}
	}

	private void EF3E682A(List<string> list_1 = null)
	{
		try
		{
			DataTable dataTable = ((!AC9F47A0) ? C68154AC.F9B765B6() : C68154AC.F9B765B6(bool_0: false, D73C2130: true));
			if (list_1 != null && list_1.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (list_1.Contains(dataTable.Rows[i]["id"].ToString()))
					{
						E38204B5.Rows.Add(true, i + 1, dataTable.Rows[i]["id"], dataTable.Rows[i]["name"]);
					}
					else
					{
						E38204B5.Rows.Add(false, i + 1, dataTable.Rows[i]["id"], dataTable.Rows[i]["name"]);
					}
				}
			}
			else
			{
				for (int j = 0; j < dataTable.Rows.Count; j++)
				{
					E38204B5.Rows.Add(false, j + 1, dataTable.Rows[j]["id"], dataTable.Rows[j]["name"]);
				}
			}
			BA0678BC();
			CA09AE97();
			if (E5A48CBF() == E38204B5.RowCount)
			{
				checkBox1.Checked = true;
			}
			else
			{
				checkBox1.Checked = false;
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_57(exception_, "LoadListFiles");
			GClass24.A83252B5("Có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void BA0678BC()
	{
		try
		{
			lblCountChoose.Text = E5A48CBF().ToString();
		}
		catch
		{
		}
	}

	private void E38204B5_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0 && e.RowIndex > -1)
		{
			BA0678BC();
			if (E5A48CBF() == E38204B5.RowCount)
			{
				checkBox1.Checked = true;
			}
			else
			{
				checkBox1.Checked = false;
			}
		}
	}

	private void CA09AE97()
	{
		try
		{
			CA92B71A.Text = E38204B5.Rows.Count.ToString();
		}
		catch
		{
		}
	}

	private void E38204B5_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (Convert.ToBoolean(E38204B5.CurrentRow.Cells["cChose"].Value))
			{
				E38204B5.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				E38204B5.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private int E5A48CBF()
	{
		int num = 0;
		for (int i = 0; i < E38204B5.Rows.Count; i++)
		{
			if (Convert.ToBoolean(E38204B5.Rows[i].Cells["cChose"].Value))
			{
				num++;
			}
		}
		return num;
	}

	private void E38204B5_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != 0 || e.RowIndex <= -1)
		{
			return;
		}
		try
		{
			if (Convert.ToBoolean(E38204B5.CurrentRow.Cells["cChose"].Value))
			{
				E38204B5.CurrentRow.Cells["cChose"].Value = false;
			}
			else
			{
				E38204B5.CurrentRow.Cells["cChose"].Value = true;
			}
		}
		catch
		{
		}
	}

	private void checkBox1_Click(object sender, EventArgs e)
	{
		if (checkBox1.Checked)
		{
			for (int i = 0; i < E38204B5.Rows.Count; i++)
			{
				GClass22.smethod_3(E38204B5, i, "cChose", true);
			}
		}
		else
		{
			for (int j = 0; j < E38204B5.Rows.Count; j++)
			{
				GClass22.smethod_3(E38204B5, j, "cChose", false);
			}
		}
	}

	private void F51EC510(object sender, EventArgs e)
	{
		int index = E38204B5.SelectedRows[0].Index;
		if (index == 0)
		{
			return;
		}
		string text = GClass22.smethod_2(E38204B5, index - 1, "cId");
		string text2 = GClass22.smethod_2(E38204B5, index, "cId");
		if (text + text2 != "")
		{
			if (C68154AC.smethod_27(text, text2))
			{
				GClass6.DF896623(ref E38204B5, index, index - 1, 2);
				E38204B5.ClearSelection();
				E38204B5.Rows[index - 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void button4_Click(object sender, EventArgs e)
	{
		int index = E38204B5.SelectedRows[0].Index;
		if (index == E38204B5.RowCount - 1)
		{
			return;
		}
		string text = GClass22.smethod_2(E38204B5, index + 1, "cId");
		string text2 = GClass22.smethod_2(E38204B5, index, "cId");
		if (text + text2 != "")
		{
			if (C68154AC.smethod_27(text, text2))
			{
				GClass6.DF896623(ref E38204B5, index, index + 1, 2);
				E38204B5.ClearSelection();
				E38204B5.Rows[index + 1].Selected = true;
			}
			else
			{
				GClass24.A83252B5("Co\u0301 lô\u0303i xa\u0309y ra, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void B5AEFFA1(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 32)
		{
			for (int i = 0; i < E38204B5.SelectedRows.Count; i++)
			{
				int index = E38204B5.SelectedRows[i].Index;
				GClass22.smethod_3(E38204B5, index, "cChose", !Convert.ToBoolean(GClass22.smethod_2(E38204B5, index, "cChose")));
			}
			E5A48CBF();
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && AD344D01 != null)
		{
			AD344D01.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		AD344D01 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fChonThuMuc));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		B680840B = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(AD344D01);
		F037B0B5 = new System.Windows.Forms.Label();
		CA92B71A = new System.Windows.Forms.Label();
		AC986C2A = new System.Windows.Forms.Label();
		lblCountChoose = new System.Windows.Forms.Label();
		A490C52F = new System.Windows.Forms.Label();
		E38204B5 = new System.Windows.Forms.DataGridView();
		cChose = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		EEB7AC17 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cThuMuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
		checkBox1 = new System.Windows.Forms.CheckBox();
		button4 = new System.Windows.Forms.Button();
		button5 = new System.Windows.Forms.Button();
		bunifuCards1.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)E38204B5).BeginInit();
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
		bunifuCards1.Size = new System.Drawing.Size(487, 34);
		bunifuCards1.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(487, 28);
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
		btnMinimize.Location = new System.Drawing.Point(455, 0);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 28);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(A5912293);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(487, 28);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Chọn Danh sách thư mục";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		B680840B.BackColor = System.Drawing.Color.Maroon;
		B680840B.Cursor = System.Windows.Forms.Cursors.Hand;
		B680840B.FlatAppearance.BorderSize = 0;
		B680840B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		B680840B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B680840B.ForeColor = System.Drawing.Color.White;
		B680840B.Location = new System.Drawing.Point(248, 374);
		B680840B.Name = "btnCancel";
		B680840B.Size = new System.Drawing.Size(92, 29);
		B680840B.TabIndex = 4;
		B680840B.Text = "Đo\u0301ng";
		B680840B.UseVisualStyleBackColor = false;
		B680840B.Click += new System.EventHandler(B680840B_Click);
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(144, 374);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		F037B0B5.AutoSize = true;
		F037B0B5.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F037B0B5.Location = new System.Drawing.Point(263, 346);
		F037B0B5.Name = "label1";
		F037B0B5.Size = new System.Drawing.Size(58, 16);
		F037B0B5.TabIndex = 6;
		F037B0B5.Text = "Tổng số:";
		CA92B71A.AutoSize = true;
		CA92B71A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		CA92B71A.ForeColor = System.Drawing.Color.DarkRed;
		CA92B71A.Location = new System.Drawing.Point(321, 347);
		CA92B71A.Name = "lblCountTotal";
		CA92B71A.Size = new System.Drawing.Size(14, 16);
		CA92B71A.TabIndex = 6;
		CA92B71A.Text = "0";
		AC986C2A.AutoSize = true;
		AC986C2A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AC986C2A.Location = new System.Drawing.Point(128, 346);
		AC986C2A.Name = "label3";
		AC986C2A.Size = new System.Drawing.Size(59, 16);
		AC986C2A.TabIndex = 6;
		AC986C2A.Text = "Đã chọn:";
		lblCountChoose.AutoSize = true;
		lblCountChoose.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		lblCountChoose.ForeColor = System.Drawing.Color.DarkGreen;
		lblCountChoose.Location = new System.Drawing.Point(186, 347);
		lblCountChoose.Name = "lblCountChoose";
		lblCountChoose.Size = new System.Drawing.Size(14, 16);
		lblCountChoose.TabIndex = 6;
		lblCountChoose.Text = "0";
		A490C52F.AutoSize = true;
		A490C52F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A490C52F.ForeColor = System.Drawing.Color.DarkRed;
		A490C52F.Location = new System.Drawing.Point(12, 320);
		A490C52F.Name = "label2";
		A490C52F.Size = new System.Drawing.Size(177, 16);
		A490C52F.TabIndex = 6;
		A490C52F.Text = "(Click đúp vào dòng để chọn!)";
		E38204B5.AllowUserToAddRows = false;
		E38204B5.AllowUserToDeleteRows = false;
		E38204B5.AllowUserToResizeRows = false;
		E38204B5.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		E38204B5.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		E38204B5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		E38204B5.Columns.AddRange(cChose, cStt, EEB7AC17, cThuMuc);
		E38204B5.Location = new System.Drawing.Point(15, 40);
		E38204B5.Name = "dtgvAcc";
		E38204B5.ReadOnly = true;
		E38204B5.RowHeadersVisible = false;
		E38204B5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		E38204B5.Size = new System.Drawing.Size(415, 277);
		E38204B5.TabIndex = 7;
		E38204B5.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(E38204B5_CellClick);
		E38204B5.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(E38204B5_CellDoubleClick);
		E38204B5.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(E38204B5_CellValueChanged);
		E38204B5.KeyDown += new System.Windows.Forms.KeyEventHandler(B5AEFFA1);
		cChose.HeaderText = "";
		cChose.Name = "cChose";
		cChose.ReadOnly = true;
		cChose.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		cChose.Width = 30;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		cStt.DefaultCellStyle = dataGridViewCellStyle2;
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.ReadOnly = true;
		cStt.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		cStt.Width = 35;
		EEB7AC17.HeaderText = "Id";
		EEB7AC17.Name = "cId";
		EEB7AC17.ReadOnly = true;
		EEB7AC17.Visible = false;
		EEB7AC17.Width = 90;
		cThuMuc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cThuMuc.HeaderText = "Thư mục";
		cThuMuc.Name = "cThuMuc";
		cThuMuc.ReadOnly = true;
		checkBox1.AutoSize = true;
		checkBox1.Cursor = System.Windows.Forms.Cursors.Hand;
		checkBox1.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		checkBox1.Location = new System.Drawing.Point(25, 45);
		checkBox1.Name = "checkBox1";
		checkBox1.Size = new System.Drawing.Size(15, 14);
		checkBox1.TabIndex = 8;
		checkBox1.UseVisualStyleBackColor = true;
		checkBox1.Click += new System.EventHandler(checkBox1_Click);
		button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button4.Cursor = System.Windows.Forms.Cursors.Hand;
		button4.Image = B912121A.EE0D688A;
		button4.Location = new System.Drawing.Point(436, 85);
		button4.Name = "button4";
		button4.Size = new System.Drawing.Size(41, 38);
		button4.TabIndex = 81;
		button4.UseVisualStyleBackColor = true;
		button4.Click += new System.EventHandler(button4_Click);
		button5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button5.Cursor = System.Windows.Forms.Cursors.Hand;
		button5.Image = B912121A.Bitmap_148;
		button5.Location = new System.Drawing.Point(436, 40);
		button5.Name = "button5";
		button5.Size = new System.Drawing.Size(41, 38);
		button5.TabIndex = 82;
		button5.UseVisualStyleBackColor = true;
		button5.Click += new System.EventHandler(F51EC510);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(487, 415);
		base.Controls.Add(button4);
		base.Controls.Add(button5);
		base.Controls.Add(checkBox1);
		base.Controls.Add(E38204B5);
		base.Controls.Add(lblCountChoose);
		base.Controls.Add(A490C52F);
		base.Controls.Add(CA92B71A);
		base.Controls.Add(AC986C2A);
		base.Controls.Add(F037B0B5);
		base.Controls.Add(B680840B);
		base.Controls.Add(btnAdd);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fChonThuMuc";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fChonThuMuc_Load);
		bunifuCards1.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)E38204B5).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
