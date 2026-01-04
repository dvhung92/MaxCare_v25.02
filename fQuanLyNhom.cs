using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fQuanLyNhom : Form
{
	internal bool D588E139 = false;

	internal List<string> list_0;

	internal List<string> AD860E27 = new List<string>();

	internal List<string> list_1 = new List<string>();

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel E03A1701;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal ContextMenuStrip ctmsAcc;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem F2B7A192;

	internal ToolStripMenuItem A9A06E11;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal ToolStripMenuItem toolStripMenuItem_3;

	internal ToolStripMenuItem CC215023;

	internal ToolStripMenuItem toolStripMenuItem_4;

	internal ToolStripMenuItem trueToolStripMenuItem;

	internal ToolStripMenuItem C9AECBBE;

	internal StatusStrip C32FDA15;

	internal ToolStripStatusLabel toolStripStatusLabel4;

	internal ToolStripStatusLabel lblCountHighline;

	internal ToolStripStatusLabel E60C2133;

	internal ToolStripStatusLabel lblCountSelect;

	internal ToolStripStatusLabel BD17419C;

	internal ToolStripStatusLabel lblCountTotal;

	internal DataGridViewTextBoxColumn cKiemDuyet;

	internal DataGridViewTextBoxColumn cThanhVien;

	internal DataGridViewTextBoxColumn cTen;

	internal DataGridViewTextBoxColumn cId;

	internal DataGridViewTextBoxColumn AA1B2A8B;

	internal DataGridViewCheckBoxColumn C596FDAB;

	internal DataGridView dtgvAcc;

	internal Label label1;

	internal ComboBox E719829E;

	public fQuanLyNhom(List<string> list_2)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		list_0 = list_2;
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void E6B4E602(object sender, EventArgs e)
	{
		method_1();
		method_0();
	}

	private void method_0()
	{
		try
		{
			list_1 = new List<string>();
			AD860E27 = new List<string>();
			string path = GClass21.smethod_0("configBackupGroup").method_1("txtFolderPath", GClass23.smethod_0()) + "\\\\backupgroup";
			List<string> list = Directory.GetFiles(path).ToList();
			if (list_0.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(list[i]);
					if (!list_0.Contains(fileNameWithoutExtension))
					{
						list.RemoveAt(i--);
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				string path2 = list[j];
				List<string> list2 = File.ReadAllText(path2).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();
				for (int k = 0; k < list2.Count; k++)
				{
					string text = list2[k].Replace(" |", " *").Replace("| ", "* ");
					if (text.Split('|').Length < 4)
					{
						for (int num = 0; num < 4 - text.Split('|').Length; num++)
						{
							text += "|";
						}
					}
					if (!list_1.Contains(text.Split('|')[0]))
					{
						list_1.Add(text.Split('|')[0]);
						AD860E27.Add(text);
					}
				}
			}
			dtgvAcc.Rows.Clear();
			for (int l = 0; l < AD860E27.Count; l++)
			{
				string text2 = AD860E27[l];
				dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text2.Split('|')[0], text2.Split('|')[1], text2.Split('|')[2], text2.Split('|')[3].ToUpper());
			}
			method_3();
		}
		catch
		{
		}
	}

	private void A11BD5A9()
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cStt", i + 1);
		}
	}

	private void method_1()
	{
		List<string> list = new List<string> { "Tất cả", "Kiểm duyệt", "Không kiểm duyệt" };
		GClass6.D1088987(E719829E, list);
	}

	private void D787EE2B(object sender, EventArgs e)
	{
		method_0();
	}

	public void method_2(int int_0, string string_0, object object_0)
	{
		GClass22.smethod_3(dtgvAcc, int_0, string_0, object_0);
	}

	public string E6A149A6(int B025333E, string C683EF26)
	{
		return GClass22.smethod_2(dtgvAcc, B025333E, C683EF26);
	}

	private void method_3()
	{
		try
		{
			lblCountTotal.Text = dtgvAcc.RowCount.ToString();
		}
		catch
		{
		}
	}

	private void method_4(int C40F5B87 = -1)
	{
		if (C40F5B87 == -1)
		{
			C40F5B87 = 0;
			for (int i = 0; i < dtgvAcc.Rows.Count; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					C40F5B87++;
				}
			}
		}
		lblCountSelect.Text = C40F5B87.ToString();
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", true);
		}
		method_4(dtgvAcc.RowCount);
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", false);
		}
		method_4(0);
	}

	private void F2B7A192_Click(object sender, EventArgs e)
	{
		DataGridViewSelectedRowCollection selectedRows = dtgvAcc.SelectedRows;
		for (int i = 0; i < selectedRows.Count; i++)
		{
			method_2(selectedRows[i].Index, "cChose", true);
		}
		method_4();
	}

	private void trueToolStripMenuItem_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", E6A149A6(i, "cKiemDuyet").ToLower() == "true");
		}
		method_4();
	}

	private void C9AECBBE_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < dtgvAcc.RowCount; i++)
		{
			method_2(i, "cChose", E6A149A6(i, "cKiemDuyet").ToLower() == "false");
		}
		method_4();
	}

	private void toolStripMenuItem_3_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			if (lblCountSelect.Text == "0")
			{
				GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng chọn những dòng muốn copy!"), 3);
				return;
			}
			for (int i = 0; i < dtgvAcc.RowCount; i++)
			{
				if (Convert.ToBoolean(dtgvAcc.Rows[i].Cells["cChose"].Value))
				{
					text = text + E6A149A6(i, "cId") + "\r\n";
				}
			}
			GClass6.SetTextToClipboard(text.TrimEnd('\r', '\n'));
		}
		catch
		{
		}
	}

	private void E719829E_SelectedIndexChanged(object sender, EventArgs e)
	{
		dtgvAcc.Rows.Clear();
		if (E719829E.SelectedIndex == 0)
		{
			for (int i = 0; i < AD860E27.Count; i++)
			{
				string text = AD860E27[i];
				dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text.Split('|')[0], text.Split('|')[1], text.Split('|')[2], text.Split('|')[3].ToUpper());
			}
		}
		else if (E719829E.SelectedIndex == 1)
		{
			for (int j = 0; j < AD860E27.Count; j++)
			{
				string text2 = AD860E27[j];
				if (text2.Split('|')[3].ToLower() == "true")
				{
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text2.Split('|')[0], text2.Split('|')[1], text2.Split('|')[2], text2.Split('|')[3].ToUpper());
				}
			}
		}
		else if (E719829E.SelectedIndex == 2)
		{
			for (int k = 0; k < AD860E27.Count; k++)
			{
				string text3 = AD860E27[k];
				if (text3.Split('|')[3].ToLower() == "false")
				{
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text3.Split('|')[0], text3.Split('|')[1], text3.Split('|')[2], text3.Split('|')[3].ToUpper());
				}
			}
		}
		method_4(0);
		method_3();
	}

	private void dtgvAcc_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			try
			{
				dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
				method_4();
			}
			catch
			{
			}
		}
	}

	private void dtgvAcc_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			dtgvAcc.CurrentRow.Cells["cChose"].Value = !Convert.ToBoolean(dtgvAcc.CurrentRow.Cells["cChose"].Value);
			method_4();
		}
		catch
		{
		}
	}

	private void dtgvAcc_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void A3B46120(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 32)
		{
			for (int i = 0; i < dtgvAcc.SelectedRows.Count; i++)
			{
				int index = dtgvAcc.SelectedRows[i].Index;
				method_2(index, "cChose", !Convert.ToBoolean(E6A149A6(index, "cChose")));
			}
			method_4();
		}
	}

	private void A8058FA9(object sender, EventArgs e)
	{
		lblCountHighline.Text = dtgvAcc.SelectedRows.Count.ToString();
	}

	private void dtgvAcc_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		List<string> list = new List<string> { "cStt", "cThanhVien" };
		if (list.Contains(e.Column.Name))
		{
			string text = "";
			text = ((e.CellValue1.ToString().Trim() == "") ? "-2" : ((!GClass6.A634CC94(e.CellValue1.ToString())) ? "-1" : e.CellValue1.ToString()));
			string text2 = "";
			text2 = ((e.CellValue2.ToString().Trim() == "") ? "-2" : ((!GClass6.A634CC94(e.CellValue2.ToString())) ? "-1" : e.CellValue2.ToString()));
			e.SortResult = int.Parse(text).CompareTo(int.Parse(text2));
			e.Handled = true;
		}
		else
		{
			e.SortResult = ((e.CellValue1.ToString() == "") ? "" : e.CellValue1.ToString()).CompareTo((e.CellValue2.ToString() == "") ? "" : e.CellValue2.ToString());
			e.Handled = true;
		}
	}

	private void CC215023_Click(object sender, EventArgs e)
	{
		try
		{
			List<string> list = new List<string>();
			DataObject dataObject = (DataObject)Clipboard.GetDataObject();
			string[] array = dataObject.GetData(DataFormats.Text).ToString().Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Split('|').Length > 1 && !list_1.Contains(text.Split('|')[0]))
				{
					list_1.Add(text.Split('|')[0]);
					AD860E27.Add(text.Split('|')[0] + "|||" + text.Split('|')[1]);
					list.Add(text.Split('|')[0] + "|||" + text.Split('|')[1]);
					dtgvAcc.Rows.Add(false, dtgvAcc.RowCount + 1, text.Split('|')[0], "", "", text.Split('|')[1].ToUpper());
				}
			}
			File.AppendAllLines("backupgroup\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt", list);
			method_3();
		}
		catch
		{
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fQuanLyNhom));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		E03A1701 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		ctmsAcc = new System.Windows.Forms.ContextMenuStrip(icontainer_0);
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		F2B7A192 = new System.Windows.Forms.ToolStripMenuItem();
		A9A06E11 = new System.Windows.Forms.ToolStripMenuItem();
		trueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		C9AECBBE = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_3 = new System.Windows.Forms.ToolStripMenuItem();
		CC215023 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_4 = new System.Windows.Forms.ToolStripMenuItem();
		C32FDA15 = new System.Windows.Forms.StatusStrip();
		toolStripStatusLabel4 = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountHighline = new System.Windows.Forms.ToolStripStatusLabel();
		E60C2133 = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountSelect = new System.Windows.Forms.ToolStripStatusLabel();
		BD17419C = new System.Windows.Forms.ToolStripStatusLabel();
		lblCountTotal = new System.Windows.Forms.ToolStripStatusLabel();
		cKiemDuyet = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cThanhVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		AA1B2A8B = new System.Windows.Forms.DataGridViewTextBoxColumn();
		C596FDAB = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		dtgvAcc = new System.Windows.Forms.DataGridView();
		label1 = new System.Windows.Forms.Label();
		E719829E = new System.Windows.Forms.ComboBox();
		bunifuCards1.SuspendLayout();
		E03A1701.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		ctmsAcc.SuspendLayout();
		C32FDA15.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).BeginInit();
		SuspendLayout();
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(E03A1701);
		bunifuCards1.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(906, 38);
		bunifuCards1.TabIndex = 0;
		E03A1701.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		E03A1701.BackColor = System.Drawing.Color.White;
		E03A1701.Controls.Add(pictureBox1);
		E03A1701.Controls.Add(btnMinimize);
		E03A1701.Controls.Add(bunifuCustomLabel1);
		E03A1701.Location = new System.Drawing.Point(0, 5);
		E03A1701.Name = "pnlHeader";
		E03A1701.Size = new System.Drawing.Size(906, 32);
		E03A1701.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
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
		btnMinimize.Location = new System.Drawing.Point(874, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(906, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Quản lý nhóm";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		ctmsAcc.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { toolStripMenuItem_0, toolStripMenuItem_2, toolStripMenuItem_3, CC215023, toolStripMenuItem_4 });
		ctmsAcc.Name = "ctmsAcc";
		ctmsAcc.Size = new System.Drawing.Size(180, 114);
		toolStripMenuItem_0.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { toolStripMenuItem_1, F2B7A192, A9A06E11 });
		toolStripMenuItem_0.Image = (System.Drawing.Image)resources.GetObject("chọnLiveToolStripMenuItem.Image");
		toolStripMenuItem_0.Name = "chọnLiveToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_0.Text = "Chọn";
		toolStripMenuItem_1.Image = (System.Drawing.Image)resources.GetObject("tấtCảToolStripMenuItem.Image");
		toolStripMenuItem_1.Name = "tấtCảToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(134, 22);
		toolStripMenuItem_1.Text = "Tất cả";
		toolStripMenuItem_1.Click += new System.EventHandler(toolStripMenuItem_1_Click);
		F2B7A192.Image = (System.Drawing.Image)resources.GetObject("liveToolStripMenuItem.Image");
		F2B7A192.Name = "liveToolStripMenuItem";
		F2B7A192.Size = new System.Drawing.Size(134, 22);
		F2B7A192.Text = "Bôi đen";
		F2B7A192.Click += new System.EventHandler(F2B7A192_Click);
		A9A06E11.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { trueToolStripMenuItem, C9AECBBE });
		A9A06E11.Image = (System.Drawing.Image)resources.GetObject("tinhTrangToolStripMenuItem.Image");
		A9A06E11.Name = "tinhTrangToolStripMenuItem";
		A9A06E11.Size = new System.Drawing.Size(134, 22);
		A9A06E11.Text = "Kiểm duyệt";
		trueToolStripMenuItem.Name = "trueToolStripMenuItem";
		trueToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
		trueToolStripMenuItem.Text = "True";
		trueToolStripMenuItem.Click += new System.EventHandler(trueToolStripMenuItem_Click);
		C9AECBBE.Name = "falseToolStripMenuItem";
		C9AECBBE.Size = new System.Drawing.Size(100, 22);
		C9AECBBE.Text = "False";
		C9AECBBE.Click += new System.EventHandler(C9AECBBE_Click);
		toolStripMenuItem_2.Image = (System.Drawing.Image)resources.GetObject("bỏChọnTấtCảToolStripMenuItem.Image");
		toolStripMenuItem_2.Name = "bỏChọnTấtCảToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_2.Text = "Bỏ chọn tất cả";
		toolStripMenuItem_2.Click += new System.EventHandler(toolStripMenuItem_2_Click);
		toolStripMenuItem_3.Image = B912121A.Bitmap_74;
		toolStripMenuItem_3.Name = "copyIDNhómToolStripMenuItem";
		toolStripMenuItem_3.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_3.Text = "Copy ID nhóm";
		toolStripMenuItem_3.Click += new System.EventHandler(toolStripMenuItem_3_Click);
		CC215023.Image = B912121A.Bitmap_79;
		CC215023.Name = "pasteIDKiểmDuyệtToolStripMenuItem";
		CC215023.Size = new System.Drawing.Size(179, 22);
		CC215023.Text = "Paste ID|Kiểm duyệt";
		CC215023.Click += new System.EventHandler(CC215023_Click);
		toolStripMenuItem_4.Image = (System.Drawing.Image)resources.GetObject("tảiLạiDanhSáchToolStripMenuItem.Image");
		toolStripMenuItem_4.Name = "tảiLạiDanhSáchToolStripMenuItem";
		toolStripMenuItem_4.Size = new System.Drawing.Size(179, 22);
		toolStripMenuItem_4.Text = "Tải lại danh sách";
		toolStripMenuItem_4.Click += new System.EventHandler(D787EE2B);
		C32FDA15.BackColor = System.Drawing.SystemColors.Control;
		C32FDA15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		C32FDA15.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { toolStripStatusLabel4, lblCountHighline, E60C2133, lblCountSelect, BD17419C, lblCountTotal });
		C32FDA15.Location = new System.Drawing.Point(0, 558);
		C32FDA15.Name = "statusStrip1";
		C32FDA15.Size = new System.Drawing.Size(906, 22);
		C32FDA15.SizingGrip = false;
		C32FDA15.TabIndex = 10;
		C32FDA15.Text = "statusStrip1";
		toolStripStatusLabel4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		toolStripStatusLabel4.Name = "toolStripStatusLabel4";
		toolStripStatusLabel4.Size = new System.Drawing.Size(59, 17);
		toolStripStatusLabel4.Text = "Bôi đen:";
		lblCountHighline.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountHighline.ForeColor = System.Drawing.Color.Blue;
		lblCountHighline.Name = "lblCountHighline";
		lblCountHighline.Size = new System.Drawing.Size(15, 17);
		lblCountHighline.Text = "0";
		E60C2133.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E60C2133.Name = "toolStripStatusLabel5";
		E60C2133.Size = new System.Drawing.Size(65, 17);
		E60C2133.Text = "Đã chọn:";
		lblCountSelect.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountSelect.ForeColor = System.Drawing.Color.FromArgb(0, 64, 0);
		lblCountSelect.Name = "lblCountSelect";
		lblCountSelect.Size = new System.Drawing.Size(15, 17);
		lblCountSelect.Text = "0";
		BD17419C.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BD17419C.Name = "toolStripStatusLabel2";
		BD17419C.Size = new System.Drawing.Size(52, 17);
		BD17419C.Text = "Tất cả:";
		lblCountTotal.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblCountTotal.ForeColor = System.Drawing.Color.Maroon;
		lblCountTotal.Name = "lblCountTotal";
		lblCountTotal.Size = new System.Drawing.Size(15, 17);
		lblCountTotal.Text = "0";
		cKiemDuyet.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cKiemDuyet.HeaderText = "Kiểm duyệt";
		cKiemDuyet.MinimumWidth = 200;
		cKiemDuyet.Name = "cKiemDuyet";
		cThanhVien.HeaderText = "Thành viên";
		cThanhVien.Name = "cThanhVien";
		cThanhVien.Width = 120;
		cTen.HeaderText = "Tên nhóm";
		cTen.Name = "cTen";
		cTen.Width = 200;
		cId.HeaderText = "ID Nhóm";
		cId.Name = "cId";
		cId.Width = 120;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		AA1B2A8B.DefaultCellStyle = dataGridViewCellStyle;
		AA1B2A8B.HeaderText = "STT";
		AA1B2A8B.Name = "cStt";
		AA1B2A8B.Width = 50;
		C596FDAB.HeaderText = "Chọn";
		C596FDAB.Name = "cChose";
		C596FDAB.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		C596FDAB.Width = 40;
		dtgvAcc.AllowUserToAddRows = false;
		dtgvAcc.AllowUserToDeleteRows = false;
		dtgvAcc.AllowUserToResizeRows = false;
		dtgvAcc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		dtgvAcc.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dtgvAcc.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		dtgvAcc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dtgvAcc.Columns.AddRange(C596FDAB, AA1B2A8B, cId, cTen, cThanhVien, cKiemDuyet);
		dtgvAcc.ContextMenuStrip = ctmsAcc;
		dtgvAcc.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dtgvAcc.Location = new System.Drawing.Point(12, 72);
		dtgvAcc.Name = "dtgvAcc";
		dtgvAcc.RowHeadersVisible = false;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dtgvAcc.RowsDefaultCellStyle = dataGridViewCellStyle3;
		dtgvAcc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dtgvAcc.Size = new System.Drawing.Size(882, 483);
		dtgvAcc.TabIndex = 5;
		dtgvAcc.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellClick);
		dtgvAcc.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellDoubleClick);
		dtgvAcc.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dtgvAcc_CellValueChanged);
		dtgvAcc.SelectionChanged += new System.EventHandler(A8058FA9);
		dtgvAcc.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dtgvAcc_SortCompare);
		dtgvAcc.KeyDown += new System.Windows.Forms.KeyEventHandler(A3B46120);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(10, 44);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(55, 16);
		label1.TabIndex = 6;
		label1.Text = "Hiển thị:";
		E719829E.Cursor = System.Windows.Forms.Cursors.Hand;
		E719829E.DropDownWidth = 350;
		E719829E.FormattingEnabled = true;
		E719829E.ItemHeight = 16;
		E719829E.Items.AddRange(new object[3] { "Toàn bộ", "Nhóm không kiểm duyệt", "Nhóm kiểm duyệt" });
		E719829E.Location = new System.Drawing.Point(71, 41);
		E719829E.Name = "cbbKiemDuyet";
		E719829E.Size = new System.Drawing.Size(184, 24);
		E719829E.TabIndex = 7;
		E719829E.SelectedIndexChanged += new System.EventHandler(E719829E_SelectedIndexChanged);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(906, 580);
		base.Controls.Add(C32FDA15);
		base.Controls.Add(E719829E);
		base.Controls.Add(label1);
		base.Controls.Add(dtgvAcc);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fQuanLyNhom";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(E6B4E602);
		bunifuCards1.ResumeLayout(false);
		E03A1701.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ctmsAcc.ResumeLayout(false);
		C32FDA15.ResumeLayout(false);
		C32FDA15.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dtgvAcc).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
