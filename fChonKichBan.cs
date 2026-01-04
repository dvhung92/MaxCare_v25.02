using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChonKichBan : Form
{
	internal IContainer icontainer_0 = null;

	internal ToolTip toolTip_0;

	internal BunifuDragControl E3AD99B6;

	internal BunifuDragControl bunifuDragControl_0;

	internal GroupBox groupBox1;

	internal BunifuCards A722CB9B;

	internal Panel pnlHeader;

	internal PictureBox FC175BA1;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button E9A273AE;

	internal DataGridView dtgvKichBan;

	internal Panel A5AE0F1B;

	internal Button button2;

	internal Button button3;

	internal GroupBox groupBox2;

	internal Label label2;

	internal Button F99ECE2B;

	internal Button btnSave;

	internal Label EF1329A4;

	internal Label E599BE80;

	internal Label DC0EC63E;

	internal DataGridView dtgvKichBanChoose;

	internal DataGridViewTextBoxColumn CE8A9811;

	internal DataGridViewTextBoxColumn cIdKichBan;

	internal DataGridViewTextBoxColumn cTenKichBan;

	internal DataGridViewTextBoxColumn cSTTChoose;

	internal DataGridViewTextBoxColumn cIdKichBanChoose;

	internal DataGridViewTextBoxColumn cTenKichBanChoose;

	public fChonKichBan()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void fChonKichBan_Load(object sender, EventArgs e)
	{
		method_0();
		method_0(GClass21.smethod_0("configInteractGeneral").method_3("lstIdKichBan"));
	}

	private void method_0(List<string> list_0 = null)
	{
		try
		{
			if (list_0 != null && list_0.Count > 0)
			{
				dtgvKichBanChoose.Rows.Clear();
				for (int i = 0; i < list_0.Count; i++)
				{
					DataTable dataTable = Class144.smethod_0(list_0[i]);
					if (dataTable.Rows.Count > 0)
					{
						DataRow dataRow = dataTable.Rows[0];
						dtgvKichBanChoose.Rows.Add(dtgvKichBanChoose.RowCount + 1, dataRow["Id_KichBan"], dataRow["TenKichBan"]);
					}
				}
				return;
			}
			dtgvKichBan.Rows.Clear();
			DataTable dataTable2 = Class144.smethod_1();
			if (dataTable2.Rows.Count > 0)
			{
				for (int j = 0; j < dataTable2.Rows.Count; j++)
				{
					DataRow dataRow2 = dataTable2.Rows[j];
					dtgvKichBan.Rows.Add(j + 1, dataRow2["Id_KichBan"], dataRow2["TenKichBan"]);
				}
			}
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
		}
	}

	private void E9A273AE_Click(object sender, EventArgs e)
	{
		Close();
	}

	public void method_1(ref DataGridView dataGridView_0, int int_0, int int_1)
	{
		string text = "";
		for (int i = 1; i < dataGridView_0.Columns.Count; i++)
		{
			text = GClass22.smethod_1(dataGridView_0, int_0, i);
			GClass22.DA9B5C80(dataGridView_0, int_0, i, GClass22.smethod_1(dataGridView_0, int_1, i));
			GClass22.DA9B5C80(dataGridView_0, int_1, i, text);
		}
	}

	private void C5A8DE86(object sender, EventArgs e)
	{
		int index = dtgvKichBanChoose.SelectedRows[0].Index;
		if (index != 0)
		{
			string text = GClass22.smethod_2(dtgvKichBanChoose, index - 1, "cIdKichBanChoose");
			string text2 = GClass22.smethod_2(dtgvKichBanChoose, index, "cIdKichBanChoose");
			if (text + text2 != "")
			{
				method_1(ref dtgvKichBanChoose, index, index - 1);
				dtgvKichBanChoose.Rows[index - 1].Selected = true;
			}
		}
	}

	private void C8ADCA30(object sender, EventArgs e)
	{
		int index = dtgvKichBanChoose.SelectedRows[0].Index;
		if (index != dtgvKichBanChoose.RowCount - 1)
		{
			string text = GClass22.smethod_2(dtgvKichBanChoose, index + 1, "cIdKichBanChoose");
			string text2 = GClass22.smethod_2(dtgvKichBanChoose, index, "cIdKichBanChoose");
			if (text + text2 != "")
			{
				method_1(ref dtgvKichBanChoose, index, index + 1);
				dtgvKichBanChoose.Rows[index + 1].Selected = true;
			}
		}
	}

	private void B8B10020(object sender, PaintEventArgs e)
	{
		if (A5AE0F1B.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, A5AE0F1B.ClientSize.Width - num, A5AE0F1B.ClientSize.Height - num));
		}
	}

	private void EE3C8693(object sender, EventArgs e)
	{
		Close();
	}

	private bool E02A1B9B(string string_0)
	{
		bool result = false;
		for (int i = 0; i < dtgvKichBanChoose.RowCount; i++)
		{
			if (string_0 == dtgvKichBanChoose.Rows[i].Cells[1].Value.ToString())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void dtgvKichBan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int num = Convert.ToInt32(dtgvKichBan.SelectedRows[0].Cells[1].Value);
		string text = dtgvKichBan.SelectedRows[0].Cells[2].Value.ToString();
		if (!E02A1B9B(num.ToString()))
		{
			dtgvKichBanChoose.Rows.Add(dtgvKichBanChoose.RowCount + 1, num, text);
		}
	}

	private void dtgvKichBanChoose_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		dtgvKichBanChoose.Rows.RemoveAt(dtgvKichBanChoose.SelectedRows[0].Index);
		for (int i = 0; i < dtgvKichBanChoose.RowCount; i++)
		{
			GClass22.smethod_3(dtgvKichBanChoose, i, "cSTTChoose", i + 1);
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			for (int i = 0; i < dtgvKichBanChoose.RowCount; i++)
			{
				list.Add(GClass22.smethod_2(dtgvKichBanChoose, i, "cIdKichBanChoose"));
			}
			GClass21.smethod_0("configInteractGeneral").method_7("lstIdKichBan", list);
			GClass21.smethod_2("configInteractGeneral");
			Close();
		}
		catch (Exception exception_)
		{
			GClass6.smethod_56(null, exception_);
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 3);
		}
	}

	private void dtgvKichBanChoose_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
	{
		EF1329A4.Text = dtgvKichBanChoose.RowCount.ToString();
	}

	private void dtgvKichBanChoose_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
	{
		EF1329A4.Text = dtgvKichBanChoose.RowCount.ToString();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fChonKichBan));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		E3AD99B6 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		pnlHeader = new System.Windows.Forms.Panel();
		E9A273AE = new System.Windows.Forms.Button();
		FC175BA1 = new System.Windows.Forms.PictureBox();
		groupBox1 = new System.Windows.Forms.GroupBox();
		label2 = new System.Windows.Forms.Label();
		dtgvKichBan = new System.Windows.Forms.DataGridView();
		CE8A9811 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cIdKichBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTenKichBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
		A722CB9B = new Bunifu.Framework.UI.BunifuCards();
		A5AE0F1B = new System.Windows.Forms.Panel();
		F99ECE2B = new System.Windows.Forms.Button();
		btnSave = new System.Windows.Forms.Button();
		groupBox2 = new System.Windows.Forms.GroupBox();
		EF1329A4 = new System.Windows.Forms.Label();
		E599BE80 = new System.Windows.Forms.Label();
		DC0EC63E = new System.Windows.Forms.Label();
		button3 = new System.Windows.Forms.Button();
		dtgvKichBanChoose = new System.Windows.Forms.DataGridView();
		cSTTChoose = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cIdKichBanChoose = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTenKichBanChoose = new System.Windows.Forms.DataGridViewTextBoxColumn();
		button2 = new System.Windows.Forms.Button();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)FC175BA1).BeginInit();
		groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvKichBan).BeginInit();
		A722CB9B.SuspendLayout();
		A5AE0F1B.SuspendLayout();
		groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvKichBanChoose).BeginInit();
		SuspendLayout();
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		toolTip_0.ToolTipTitle = "Chú thích";
		E3AD99B6.Fixed = true;
		E3AD99B6.Horizontal = true;
		E3AD99B6.TargetControl = bunifuCustomLabel1;
		E3AD99B6.Vertical = true;
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(696, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Chọn danh sách kịch bản chạy";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = pnlHeader;
		bunifuDragControl_0.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(E9A273AE);
		pnlHeader.Controls.Add(FC175BA1);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(696, 31);
		pnlHeader.TabIndex = 9;
		E9A273AE.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E9A273AE.Cursor = System.Windows.Forms.Cursors.Hand;
		E9A273AE.FlatAppearance.BorderSize = 0;
		E9A273AE.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E9A273AE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E9A273AE.ForeColor = System.Drawing.Color.White;
		E9A273AE.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		E9A273AE.Location = new System.Drawing.Point(667, 2);
		E9A273AE.Name = "button1";
		E9A273AE.Size = new System.Drawing.Size(30, 30);
		E9A273AE.TabIndex = 77;
		E9A273AE.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E9A273AE.UseVisualStyleBackColor = true;
		E9A273AE.Click += new System.EventHandler(E9A273AE_Click);
		FC175BA1.Cursor = System.Windows.Forms.Cursors.Default;
		FC175BA1.Image = B912121A.D7043492;
		FC175BA1.Location = new System.Drawing.Point(3, 2);
		FC175BA1.Name = "pictureBox1";
		FC175BA1.Size = new System.Drawing.Size(34, 27);
		FC175BA1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		FC175BA1.TabIndex = 76;
		FC175BA1.TabStop = false;
		groupBox1.BackColor = System.Drawing.Color.White;
		groupBox1.Controls.Add(label2);
		groupBox1.Controls.Add(dtgvKichBan);
		groupBox1.Location = new System.Drawing.Point(12, 41);
		groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox1.Name = "groupBox1";
		groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox1.Size = new System.Drawing.Size(308, 302);
		groupBox1.TabIndex = 1;
		groupBox1.TabStop = false;
		groupBox1.Text = "Danh sách kịch bản";
		label2.AutoSize = true;
		label2.ForeColor = System.Drawing.Color.Red;
		label2.Location = new System.Drawing.Point(3, 281);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(192, 16);
		label2.TabIndex = 81;
		label2.Text = "(Click đúp vào kịch bản để chọn)";
		dtgvKichBan.AllowUserToAddRows = false;
		dtgvKichBan.AllowUserToDeleteRows = false;
		dtgvKichBan.AllowUserToResizeRows = false;
		dtgvKichBan.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvKichBan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dtgvKichBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvKichBan.Columns.AddRange(CE8A9811, cIdKichBan, cTenKichBan);
		dtgvKichBan.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvKichBan.Location = new System.Drawing.Point(6, 20);
		dtgvKichBan.MultiSelect = false;
		dtgvKichBan.Name = "dtgvKichBan";
		dtgvKichBan.RowHeadersVisible = false;
		dtgvKichBan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvKichBan.Size = new System.Drawing.Size(296, 258);
		dtgvKichBan.TabIndex = 76;
		dtgvKichBan.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvKichBan_CellDoubleClick);
		CE8A9811.HeaderText = "STT";
		CE8A9811.Name = "cStt";
		CE8A9811.Width = 35;
		cIdKichBan.HeaderText = "Id kịch bản";
		cIdKichBan.Name = "cIdKichBan";
		cIdKichBan.Visible = false;
		cTenKichBan.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cTenKichBan.HeaderText = "Tên kịch bản";
		cTenKichBan.Name = "cTenKichBan";
		cTenKichBan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		A722CB9B.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A722CB9B.BackColor = System.Drawing.Color.White;
		A722CB9B.BorderRadius = 0;
		A722CB9B.BottomSahddow = true;
		A722CB9B.color = System.Drawing.Color.DarkViolet;
		A722CB9B.Controls.Add(pnlHeader);
		A722CB9B.LeftSahddow = false;
		A722CB9B.Location = new System.Drawing.Point(1, 0);
		A722CB9B.Name = "bunifuCards1";
		A722CB9B.RightSahddow = true;
		A722CB9B.ShadowDepth = 20;
		A722CB9B.Size = new System.Drawing.Size(699, 37);
		A722CB9B.TabIndex = 12;
		A5AE0F1B.BackColor = System.Drawing.Color.White;
		A5AE0F1B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		A5AE0F1B.Controls.Add(F99ECE2B);
		A5AE0F1B.Controls.Add(btnSave);
		A5AE0F1B.Controls.Add(A722CB9B);
		A5AE0F1B.Controls.Add(groupBox2);
		A5AE0F1B.Dock = System.Windows.Forms.DockStyle.Fill;
		A5AE0F1B.Location = new System.Drawing.Point(0, 0);
		A5AE0F1B.Name = "panel1";
		A5AE0F1B.Size = new System.Drawing.Size(702, 391);
		A5AE0F1B.TabIndex = 13;
		A5AE0F1B.Paint += new System.Windows.Forms.PaintEventHandler(B8B10020);
		F99ECE2B.BackColor = System.Drawing.Color.Maroon;
		F99ECE2B.Cursor = System.Windows.Forms.Cursors.Hand;
		F99ECE2B.FlatAppearance.BorderSize = 0;
		F99ECE2B.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F99ECE2B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F99ECE2B.ForeColor = System.Drawing.Color.White;
		F99ECE2B.Location = new System.Drawing.Point(359, 350);
		F99ECE2B.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F99ECE2B.Name = "btnCancel";
		F99ECE2B.Size = new System.Drawing.Size(92, 29);
		F99ECE2B.TabIndex = 22;
		F99ECE2B.Text = "Đóng";
		F99ECE2B.UseVisualStyleBackColor = false;
		F99ECE2B.Click += new System.EventHandler(EE3C8693);
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(252, 350);
		btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 21;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(btnSave_Click);
		groupBox2.BackColor = System.Drawing.Color.White;
		groupBox2.Controls.Add(EF1329A4);
		groupBox2.Controls.Add(E599BE80);
		groupBox2.Controls.Add(DC0EC63E);
		groupBox2.Controls.Add(button3);
		groupBox2.Controls.Add(dtgvKichBanChoose);
		groupBox2.Controls.Add(button2);
		groupBox2.Location = new System.Drawing.Point(325, 40);
		groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox2.Name = "groupBox2";
		groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		groupBox2.Size = new System.Drawing.Size(363, 302);
		groupBox2.TabIndex = 1;
		groupBox2.TabStop = false;
		groupBox2.Text = "Kịch bản cần chạy";
		EF1329A4.AutoSize = true;
		EF1329A4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		EF1329A4.ForeColor = System.Drawing.Color.Blue;
		EF1329A4.Location = new System.Drawing.Point(297, 281);
		EF1329A4.Name = "lblCountAcc";
		EF1329A4.Size = new System.Drawing.Size(15, 16);
		EF1329A4.TabIndex = 82;
		EF1329A4.Text = "0";
		E599BE80.AutoSize = true;
		E599BE80.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		E599BE80.Location = new System.Drawing.Point(255, 281);
		E599BE80.Name = "label7";
		E599BE80.Size = new System.Drawing.Size(43, 16);
		E599BE80.TabIndex = 83;
		E599BE80.Text = "Tổng:";
		DC0EC63E.AutoSize = true;
		DC0EC63E.ForeColor = System.Drawing.Color.Red;
		DC0EC63E.Location = new System.Drawing.Point(4, 282);
		DC0EC63E.Name = "label1";
		DC0EC63E.Size = new System.Drawing.Size(185, 16);
		DC0EC63E.TabIndex = 81;
		DC0EC63E.Text = "(Click đúp vào kịch bản để xóa)";
		button3.Cursor = System.Windows.Forms.Cursors.Hand;
		button3.Image = B912121A.EE0D688A;
		button3.Location = new System.Drawing.Point(314, 64);
		button3.Name = "button3";
		button3.Size = new System.Drawing.Size(41, 38);
		button3.TabIndex = 78;
		button3.UseVisualStyleBackColor = true;
		button3.Click += new System.EventHandler(C8ADCA30);
		dtgvKichBanChoose.AllowUserToAddRows = false;
		dtgvKichBanChoose.AllowUserToDeleteRows = false;
		dtgvKichBanChoose.AllowUserToResizeRows = false;
		dtgvKichBanChoose.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvKichBanChoose.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		dtgvKichBanChoose.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvKichBanChoose.Columns.AddRange(cSTTChoose, cIdKichBanChoose, cTenKichBanChoose);
		dtgvKichBanChoose.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvKichBanChoose.Location = new System.Drawing.Point(6, 20);
		dtgvKichBanChoose.MultiSelect = false;
		dtgvKichBanChoose.Name = "dtgvKichBanChoose";
		dtgvKichBanChoose.RowHeadersVisible = false;
		dtgvKichBanChoose.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvKichBanChoose.Size = new System.Drawing.Size(302, 258);
		dtgvKichBanChoose.TabIndex = 76;
		dtgvKichBanChoose.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvKichBanChoose_CellDoubleClick);
		dtgvKichBanChoose.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(dtgvKichBanChoose_RowsAdded);
		dtgvKichBanChoose.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(dtgvKichBanChoose_RowsRemoved);
		cSTTChoose.HeaderText = "STT";
		cSTTChoose.Name = "cSTTChoose";
		cSTTChoose.Width = 35;
		cIdKichBanChoose.HeaderText = "Id kịch bản";
		cIdKichBanChoose.Name = "cIdKichBanChoose";
		cIdKichBanChoose.Visible = false;
		cTenKichBanChoose.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cTenKichBanChoose.HeaderText = "Tên kịch bản";
		cTenKichBanChoose.Name = "cTenKichBanChoose";
		cTenKichBanChoose.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.Image = B912121A.Bitmap_148;
		button2.Location = new System.Drawing.Point(314, 19);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(41, 38);
		button2.TabIndex = 78;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(C5A8DE86);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(702, 391);
		base.Controls.Add(groupBox1);
		base.Controls.Add(A5AE0F1B);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fChonKichBan";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fChonKichBan_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)FC175BA1).EndInit();
		groupBox1.ResumeLayout(false);
		groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dtgvKichBan).EndInit();
		A722CB9B.ResumeLayout(false);
		A5AE0F1B.ResumeLayout(false);
		groupBox2.ResumeLayout(false);
		groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dtgvKichBanChoose).EndInit();
		ResumeLayout(false);
	}
}
