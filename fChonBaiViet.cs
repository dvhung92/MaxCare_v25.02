using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChonBaiViet : Form
{
	internal bool bool_0 = false;

	internal List<string> list_0 = new List<string>();

	internal IContainer ED9AA8B5 = null;

	internal BunifuCards F5A2EE18;

	internal Panel DB335EB3;

	internal BunifuDragControl D213953F;

	internal ToolTip B5ABF53B;

	internal Button E0BBD089;

	internal Button btnSave;

	internal GroupBox groupBox2;

	internal GroupBox F49B3495;

	internal DataGridView C594562C;

	internal Button metroButton1;

	internal Label label1;

	internal ComboBox cbbChuDe;

	internal Label lblCountAcc;

	internal Label label7;

	internal BunifuCards bunifuCards2;

	internal Panel C1174219;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Label label2;

	internal DataGridView dgvBaiVietDaChon;

	internal ContextMenuStrip contextMenuStrip1;

	internal ToolStripMenuItem A9128313;

	internal ToolStripMenuItem toolStripMenuItem_0;

	internal ToolStripMenuItem F62A7EAD;

	internal ToolStripMenuItem E010C827;

	internal ToolStripMenuItem toolStripMenuItem_1;

	internal ToolStripMenuItem toolStripMenuItem_2;

	internal Label label3;

	internal DataGridViewTextBoxColumn F688743B;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	internal DataGridViewTextBoxColumn cId;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	internal DataGridViewTextBoxColumn Column1;

	internal DataGridViewTextBoxColumn cStt;

	internal DataGridViewTextBoxColumn cChuDe;

	internal DataGridViewTextBoxColumn C0181E92;

	internal DataGridViewTextBoxColumn cTieuDe;

	internal DataGridViewTextBoxColumn cAnh;

	internal DataGridViewTextBoxColumn E4241CB6;

	public fChonBaiViet(ref List<string> list_1)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_1();
		list_0 = list_1;
		method_0();
	}

	private void method_0()
	{
		if (list_0.Count <= 0)
		{
			return;
		}
		dgvBaiVietDaChon.Rows.Clear();
		for (int i = 0; i < list_0.Count; i++)
		{
			try
			{
				F6970D08 f6970D = F19E7C87(list_0[i]);
				dgvBaiVietDaChon.Rows.Add(i + 1, f6970D.String_0, f6970D.AEB64C30, f6970D.F0BE8C03, f6970D.E087CA09.Split('|').Length - 1, f6970D.String_1.Split('|').Length - 1);
			}
			catch
			{
				list_0.RemoveAt(i--);
			}
		}
	}

	private F6970D08 F19E7C87(string string_0)
	{
		F6970D08 result = new F6970D08();
		try
		{
			result = C68154AC.C5A15FB2(string_0)[0];
		}
		catch
		{
		}
		return result;
	}

	private void method_1(bool bool_1 = false)
	{
		int selectedIndex = cbbChuDe.SelectedIndex;
		cbbChuDe.Items.Clear();
		List<string> list = C68154AC.A514A039();
		for (int i = 0; i < list.Count; i++)
		{
			cbbChuDe.Items.Add(list[i]);
		}
		if (cbbChuDe.Items.Count == 0)
		{
			cbbChuDe.SelectedIndex = -1;
		}
		else if (cbbChuDe.Items.Count == 1)
		{
			cbbChuDe.SelectedIndex = 0;
		}
		else if (selectedIndex == -1)
		{
			cbbChuDe.SelectedIndex = 0;
		}
		else if (cbbChuDe.Items.Count - 1 < selectedIndex)
		{
			cbbChuDe.SelectedIndex = cbbChuDe.Items.Count - 1;
		}
		else
		{
			cbbChuDe.SelectedIndex = selectedIndex;
		}
		method_2(bool_1);
		method_0();
	}

	private void method_2(bool C72685B8 = true)
	{
		try
		{
			C594562C.Rows.Clear();
			List<F6970D08> list = new List<F6970D08>();
			list = (C72685B8 ? C68154AC.B824B007() : C68154AC.B824B007(cbbChuDe.SelectedItem.ToString()));
			F6970D08 f6970D = new F6970D08();
			for (int i = 0; i < list.Count; i++)
			{
				f6970D = list[i];
				C594562C.Rows.Add(i + 1, f6970D.String_0, f6970D.AEB64C30, f6970D.F0BE8C03, f6970D.E087CA09.Split('|').Length - 1, f6970D.String_1.Split('|').Length - 1);
			}
		}
		catch
		{
		}
	}

	private void E0BBD089_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fChonBaiViet_Load(object sender, EventArgs e)
	{
	}

	private void B723118E(object sender, EventArgs e)
	{
		list_0.Clear();
		for (int i = 0; i < dgvBaiVietDaChon.RowCount; i++)
		{
			list_0.Add(dgvBaiVietDaChon.Rows[i].Cells["cId"].Value.ToString());
		}
		if (GClass24.smethod_0("Lưu thành công, bạn có muốn đóng cửa sổ?") == DialogResult.Yes)
		{
			Close();
		}
	}

	private void DB335EB3_Paint(object sender, PaintEventArgs e)
	{
	}

	private void D1943281(object sender, EventArgs e)
	{
		Close();
	}

	private void metroButton1_Click(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fDanhSachChuDe());
		method_1(bool_0);
	}

	private void D0A89086(object sender, EventArgs e)
	{
		try
		{
			int count = C68154AC.B824B007().Count;
			GClass6.smethod_29(new fThemBaiViet(cbbChuDe.SelectedIndex));
			int count2 = C68154AC.B824B007().Count;
			if (count2 > count)
			{
				F6970D08 f6970D = C68154AC.smethod_22()[0];
				C594562C.Rows.Add(C594562C.RowCount + 1, f6970D.String_0, f6970D.AEB64C30, f6970D.F0BE8C03, f6970D.E087CA09.Split('|').Length - 1, f6970D.String_1.Split('|').Length - 1);
			}
		}
		catch
		{
		}
	}

	private void toolStripMenuItem_0_Click(object sender, EventArgs e)
	{
		try
		{
			DataGridViewRow dataGridViewRow = C594562C.SelectedRows[0];
			int c7252EB = Convert.ToInt32(dataGridViewRow.Cells[2].Value);
			GClass6.smethod_29(new fSuaBaiViet(c7252EB));
			F6970D08 f6970D = C68154AC.C5A15FB2(c7252EB.ToString())[0];
			GClass6.B7BB0C36(C594562C, dataGridViewRow.Index, "cTieuDe", f6970D.F0BE8C03);
			GClass6.B7BB0C36(C594562C, dataGridViewRow.Index, "cAnh", f6970D.E087CA09.Split('|').Length - 1);
			GClass6.B7BB0C36(C594562C, dataGridViewRow.Index, "cVideo", f6970D.String_1.Split('|').Length - 1);
			method_0();
		}
		catch
		{
		}
	}

	private bool method_3(string string_0)
	{
		bool result = false;
		for (int i = 0; i < dgvBaiVietDaChon.Rows.Count; i++)
		{
			if (string_0 == dgvBaiVietDaChon.Rows[i].Cells[2].Value.ToString())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void F41F5B2D(object sender, DataGridViewCellEventArgs e)
	{
		int num = Convert.ToInt32(C594562C.SelectedRows[0].Cells[2].Value);
		List<F6970D08> list = C68154AC.C5A15FB2(num.ToString());
		F6970D08 f6970D = new F6970D08();
		for (int i = 0; i < list.Count; i++)
		{
			if (method_3(num.ToString()))
			{
				break;
			}
			f6970D = list[i];
			dgvBaiVietDaChon.Rows.Add(dgvBaiVietDaChon.Rows.Count + 1, f6970D.String_0, f6970D.AEB64C30, f6970D.F0BE8C03, f6970D.E087CA09.Split('|').Length - 1, f6970D.String_1.Split('|').Length - 1);
			list_0.Add(f6970D.AEB64C30.ToString());
		}
		lblCountAcc.Text = dgvBaiVietDaChon.Rows.Count.ToString();
	}

	private void toolStripMenuItem_1_Click(object sender, EventArgs e)
	{
		try
		{
			int int_ = Convert.ToInt32(C594562C.SelectedRows[0].Cells[2].Value);
			fChiTietBaiViet fChiTietBaiViet2 = new fChiTietBaiViet(int_);
			fChiTietBaiViet2.Show();
		}
		catch
		{
		}
	}

	private void FA1963B4()
	{
		for (int i = 0; i < dgvBaiVietDaChon.RowCount; i++)
		{
			GClass6.B7BB0C36(dgvBaiVietDaChon, i, "cStt1", i + 1);
		}
	}

	private void method_4(object sender, EventArgs e)
	{
		C594562C.Rows.Clear();
		List<F6970D08> list = C68154AC.B824B007(cbbChuDe.SelectedItem.ToString());
		F6970D08 f6970D = new F6970D08();
		for (int i = 0; i < list.Count; i++)
		{
			try
			{
				f6970D = list[i];
				C594562C.Rows.Add(i + 1, f6970D.String_0, f6970D.AEB64C30, f6970D.F0BE8C03, f6970D.E087CA09.Split('|').Length - 1, f6970D.String_1.Split('|').Length - 1);
			}
			catch
			{
			}
		}
	}

	private void E010C827_Click(object sender, EventArgs e)
	{
		method_2(bool_0);
	}

	private void method_5(object sender, EventArgs e)
	{
	}

	private void toolStripMenuItem_2_Click(object sender, EventArgs e)
	{
		bool_0 = true;
		C594562C.Rows.Clear();
		method_2(bool_0);
	}

	private void E194D733(object sender, EventArgs e)
	{
	}

	private void D6A235B3(object sender, DataGridViewCellEventArgs e)
	{
		foreach (DataGridViewRow selectedRow in dgvBaiVietDaChon.SelectedRows)
		{
			dgvBaiVietDaChon.Rows.RemoveAt(selectedRow.Index);
		}
		lblCountAcc.Text = dgvBaiVietDaChon.Rows.Count.ToString();
	}

	private void F62A7EAD_Click(object sender, EventArgs e)
	{
		try
		{
			DataGridViewRow dataGridViewRow = C594562C.SelectedRows[0];
			if (dataGridViewRow != null && GClass24.smethod_0("Bạn có muốn xóa bài viết này không?") == DialogResult.Yes)
			{
				int int_ = Convert.ToInt32(dataGridViewRow.Cells[2].Value);
				C68154AC.smethod_19(int_);
				C594562C.Rows.Remove(dataGridViewRow);
				method_0();
			}
		}
		catch
		{
		}
	}

	private void B08F3D97(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
	{
	}

	private void dgvBaiVietDaChon_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
	{
		FA1963B4();
		lblCountAcc.Text = dgvBaiVietDaChon.Rows.Count.ToString();
	}

	private void dgvBaiVietDaChon_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
	{
		FA1963B4();
		lblCountAcc.Text = dgvBaiVietDaChon.Rows.Count.ToString();
	}

	private void cbbChuDe_SelectedIndexChanged(object sender, EventArgs e)
	{
		bool_0 = false;
		method_2(bool_0);
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && ED9AA8B5 != null)
		{
			ED9AA8B5.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		ED9AA8B5 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fChonBaiViet));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		F5A2EE18 = new Bunifu.Framework.UI.BunifuCards();
		DB335EB3 = new System.Windows.Forms.Panel();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		C1174219 = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		groupBox2 = new System.Windows.Forms.GroupBox();
		label3 = new System.Windows.Forms.Label();
		lblCountAcc = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		dgvBaiVietDaChon = new System.Windows.Forms.DataGridView();
		F688743B = new System.Windows.Forms.DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		F49B3495 = new System.Windows.Forms.GroupBox();
		label2 = new System.Windows.Forms.Label();
		metroButton1 = new System.Windows.Forms.Button();
		label1 = new System.Windows.Forms.Label();
		cbbChuDe = new System.Windows.Forms.ComboBox();
		C594562C = new System.Windows.Forms.DataGridView();
		cStt = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cChuDe = new System.Windows.Forms.DataGridViewTextBoxColumn();
		C0181E92 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cTieuDe = new System.Windows.Forms.DataGridViewTextBoxColumn();
		cAnh = new System.Windows.Forms.DataGridViewTextBoxColumn();
		E4241CB6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(ED9AA8B5);
		A9128313 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_0 = new System.Windows.Forms.ToolStripMenuItem();
		F62A7EAD = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_1 = new System.Windows.Forms.ToolStripMenuItem();
		E010C827 = new System.Windows.Forms.ToolStripMenuItem();
		toolStripMenuItem_2 = new System.Windows.Forms.ToolStripMenuItem();
		E0BBD089 = new System.Windows.Forms.Button();
		btnSave = new System.Windows.Forms.Button();
		D213953F = new Bunifu.Framework.UI.BunifuDragControl(ED9AA8B5);
		B5ABF53B = new System.Windows.Forms.ToolTip(ED9AA8B5);
		DB335EB3.SuspendLayout();
		bunifuCards2.SuspendLayout();
		C1174219.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)dgvBaiVietDaChon).BeginInit();
		F49B3495.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)C594562C).BeginInit();
		contextMenuStrip1.SuspendLayout();
		SuspendLayout();
		F5A2EE18.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		F5A2EE18.BackColor = System.Drawing.Color.White;
		F5A2EE18.BorderRadius = 5;
		F5A2EE18.BottomSahddow = true;
		F5A2EE18.color = System.Drawing.Color.SaddleBrown;
		F5A2EE18.LeftSahddow = false;
		F5A2EE18.Location = new System.Drawing.Point(0, 0);
		F5A2EE18.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F5A2EE18.Name = "bunifuCards1";
		F5A2EE18.RightSahddow = true;
		F5A2EE18.ShadowDepth = 20;
		F5A2EE18.Size = new System.Drawing.Size(270, 47);
		F5A2EE18.TabIndex = 12;
		DB335EB3.BackColor = System.Drawing.Color.White;
		DB335EB3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		DB335EB3.Controls.Add(bunifuCards2);
		DB335EB3.Controls.Add(groupBox2);
		DB335EB3.Controls.Add(F49B3495);
		DB335EB3.Controls.Add(E0BBD089);
		DB335EB3.Controls.Add(btnSave);
		DB335EB3.Dock = System.Windows.Forms.DockStyle.Fill;
		DB335EB3.Location = new System.Drawing.Point(0, 0);
		DB335EB3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		DB335EB3.Name = "panel1";
		DB335EB3.Size = new System.Drawing.Size(927, 517);
		DB335EB3.TabIndex = 37;
		DB335EB3.Paint += new System.Windows.Forms.PaintEventHandler(DB335EB3_Paint);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(C1174219);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(925, 37);
		bunifuCards2.TabIndex = 43;
		C1174219.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C1174219.BackColor = System.Drawing.Color.White;
		C1174219.Controls.Add(pictureBox1);
		C1174219.Controls.Add(btnMinimize);
		C1174219.Controls.Add(bunifuCustomLabel1);
		C1174219.Cursor = System.Windows.Forms.Cursors.SizeAll;
		C1174219.Location = new System.Drawing.Point(0, 3);
		C1174219.Name = "pnlHeader";
		C1174219.Size = new System.Drawing.Size(925, 31);
		C1174219.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(0, 4);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(896, 3);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(E0BBD089_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(925, 31);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Chọn bình luận";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		groupBox2.BackColor = System.Drawing.Color.White;
		groupBox2.Controls.Add(label3);
		groupBox2.Controls.Add(lblCountAcc);
		groupBox2.Controls.Add(label7);
		groupBox2.Controls.Add(dgvBaiVietDaChon);
		groupBox2.Location = new System.Drawing.Point(465, 40);
		groupBox2.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
		groupBox2.Name = "groupBox2";
		groupBox2.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
		groupBox2.Size = new System.Drawing.Size(454, 423);
		groupBox2.TabIndex = 41;
		groupBox2.TabStop = false;
		groupBox2.Text = "Bình luận cần sử dụng";
		label3.AutoSize = true;
		label3.ForeColor = System.Drawing.Color.Red;
		label3.Location = new System.Drawing.Point(6, 401);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(166, 16);
		label3.TabIndex = 80;
		label3.Text = "(Click đúp vào dòng để xóa)";
		lblCountAcc.AutoSize = true;
		lblCountAcc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		lblCountAcc.ForeColor = System.Drawing.Color.Blue;
		lblCountAcc.Location = new System.Drawing.Point(349, 401);
		lblCountAcc.Name = "lblCountAcc";
		lblCountAcc.Size = new System.Drawing.Size(15, 16);
		lblCountAcc.TabIndex = 78;
		lblCountAcc.Text = "0";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 163);
		label7.Location = new System.Drawing.Point(307, 401);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(43, 16);
		label7.TabIndex = 79;
		label7.Text = "Tổng:";
		dgvBaiVietDaChon.AllowUserToAddRows = false;
		dgvBaiVietDaChon.AllowUserToDeleteRows = false;
		dgvBaiVietDaChon.AllowUserToResizeRows = false;
		dgvBaiVietDaChon.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		dgvBaiVietDaChon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		dgvBaiVietDaChon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dgvBaiVietDaChon.Columns.AddRange(F688743B, dataGridViewTextBoxColumn2, cId, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, Column1);
		dgvBaiVietDaChon.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		dgvBaiVietDaChon.Location = new System.Drawing.Point(6, 52);
		dgvBaiVietDaChon.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		dgvBaiVietDaChon.MultiSelect = false;
		dgvBaiVietDaChon.Name = "dgvBaiVietDaChon";
		dgvBaiVietDaChon.RowHeadersVisible = false;
		dgvBaiVietDaChon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		dgvBaiVietDaChon.Size = new System.Drawing.Size(444, 345);
		dgvBaiVietDaChon.TabIndex = 76;
		dgvBaiVietDaChon.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(D6A235B3);
		dgvBaiVietDaChon.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(dgvBaiVietDaChon_RowsAdded);
		dgvBaiVietDaChon.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(dgvBaiVietDaChon_RowsRemoved);
		F688743B.HeaderText = "STT";
		F688743B.Name = "cStt1";
		F688743B.Width = 35;
		dataGridViewTextBoxColumn2.HeaderText = "Chủ đề";
		dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		cId.HeaderText = "ID Bài viết";
		cId.Name = "cId";
		cId.Visible = false;
		cId.Width = 90;
		dataGridViewTextBoxColumn4.HeaderText = "Tiêu đề";
		dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		dataGridViewTextBoxColumn4.Width = 230;
		dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewTextBoxColumn5.HeaderText = "Ảnh";
		dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		Column1.HeaderText = "Video";
		Column1.Name = "Column1";
		Column1.Visible = false;
		Column1.Width = 50;
		F49B3495.BackColor = System.Drawing.Color.White;
		F49B3495.Controls.Add(label2);
		F49B3495.Controls.Add(metroButton1);
		F49B3495.Controls.Add(label1);
		F49B3495.Controls.Add(cbbChuDe);
		F49B3495.Controls.Add(C594562C);
		F49B3495.Location = new System.Drawing.Point(3, 39);
		F49B3495.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
		F49B3495.Name = "groupBox1";
		F49B3495.Padding = new System.Windows.Forms.Padding(3, 5, 3, 5);
		F49B3495.Size = new System.Drawing.Size(456, 423);
		F49B3495.TabIndex = 42;
		F49B3495.TabStop = false;
		F49B3495.Text = "Danh sách bình luận";
		label2.AutoSize = true;
		label2.ForeColor = System.Drawing.Color.Red;
		label2.Location = new System.Drawing.Point(7, 401);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(173, 16);
		label2.TabIndex = 80;
		label2.Text = "(Click đúp vào dòng để chọn)";
		metroButton1.Cursor = System.Windows.Forms.Cursors.Hand;
		metroButton1.Location = new System.Drawing.Point(341, 23);
		metroButton1.Name = "metroButton1";
		metroButton1.Size = new System.Drawing.Size(109, 25);
		metroButton1.TabIndex = 79;
		metroButton1.Text = "Quản lý chủ đề";
		metroButton1.Click += new System.EventHandler(metroButton1_Click);
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(8, 27);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(52, 16);
		label1.TabIndex = 78;
		label1.Text = "Chủ đề:";
		cbbChuDe.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbChuDe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbChuDe.FormattingEnabled = true;
		cbbChuDe.Location = new System.Drawing.Point(64, 23);
		cbbChuDe.Name = "cbbChuDe";
		cbbChuDe.Size = new System.Drawing.Size(271, 24);
		cbbChuDe.TabIndex = 77;
		cbbChuDe.SelectedIndexChanged += new System.EventHandler(cbbChuDe_SelectedIndexChanged);
		C594562C.AllowUserToAddRows = false;
		C594562C.AllowUserToDeleteRows = false;
		C594562C.AllowUserToResizeRows = false;
		C594562C.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Teal;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		C594562C.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
		C594562C.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		C594562C.Columns.AddRange(cStt, cChuDe, C0181E92, cTieuDe, cAnh, E4241CB6);
		C594562C.ContextMenuStrip = contextMenuStrip1;
		C594562C.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		C594562C.Location = new System.Drawing.Point(10, 54);
		C594562C.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		C594562C.MultiSelect = false;
		C594562C.Name = "dgvDSBaiViet";
		C594562C.RowHeadersVisible = false;
		C594562C.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		C594562C.Size = new System.Drawing.Size(440, 343);
		C594562C.TabIndex = 76;
		C594562C.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(B08F3D97);
		C594562C.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(F41F5B2D);
		cStt.HeaderText = "STT";
		cStt.Name = "cStt";
		cStt.Width = 35;
		cChuDe.HeaderText = "Chủ đề";
		cChuDe.Name = "cChuDe";
		C0181E92.HeaderText = "ID Bài viết";
		C0181E92.Name = "cIdBaiViet";
		C0181E92.Visible = false;
		C0181E92.Width = 90;
		cTieuDe.HeaderText = "Tiêu đề";
		cTieuDe.Name = "cTieuDe";
		cTieuDe.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		cTieuDe.Width = 230;
		cAnh.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		cAnh.HeaderText = "Ảnh";
		cAnh.Name = "cAnh";
		E4241CB6.HeaderText = "Video";
		E4241CB6.Name = "cVideo";
		E4241CB6.Visible = false;
		E4241CB6.Width = 50;
		contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { A9128313, toolStripMenuItem_0, F62A7EAD, toolStripMenuItem_1, E010C827, toolStripMenuItem_2 });
		contextMenuStrip1.Name = "contextMenuStrip1";
		contextMenuStrip1.Size = new System.Drawing.Size(202, 136);
		contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip1_Opening);
		A9128313.Name = "thêmBàiViếtToolStripMenuItem";
		A9128313.Size = new System.Drawing.Size(201, 22);
		A9128313.Text = "Thêm bình luận";
		A9128313.Click += new System.EventHandler(D0A89086);
		toolStripMenuItem_0.Name = "sửaBàiViếtToolStripMenuItem";
		toolStripMenuItem_0.Size = new System.Drawing.Size(201, 22);
		toolStripMenuItem_0.Text = "Sửa bình luận";
		toolStripMenuItem_0.Click += new System.EventHandler(toolStripMenuItem_0_Click);
		F62A7EAD.Name = "xóaBàiViếtToolStripMenuItem";
		F62A7EAD.Size = new System.Drawing.Size(201, 22);
		F62A7EAD.Text = "Xóa bình luận";
		F62A7EAD.Click += new System.EventHandler(F62A7EAD_Click);
		toolStripMenuItem_1.Name = "chiTiếtBàiViếtToolStripMenuItem";
		toolStripMenuItem_1.Size = new System.Drawing.Size(201, 22);
		toolStripMenuItem_1.Text = "Chi tiết bình luận";
		toolStripMenuItem_1.Click += new System.EventHandler(toolStripMenuItem_1_Click);
		E010C827.Name = "làmMớiDanhSáchToolStripMenuItem";
		E010C827.Size = new System.Drawing.Size(201, 22);
		E010C827.Text = "Làm mới danh sách";
		E010C827.Click += new System.EventHandler(E010C827_Click);
		toolStripMenuItem_2.Name = "hiểnThịTấtCảBàiViếtToolStripMenuItem";
		toolStripMenuItem_2.Size = new System.Drawing.Size(201, 22);
		toolStripMenuItem_2.Text = "Hiển thị tất cả bình luận";
		toolStripMenuItem_2.Click += new System.EventHandler(toolStripMenuItem_2_Click);
		E0BBD089.BackColor = System.Drawing.Color.Maroon;
		E0BBD089.Cursor = System.Windows.Forms.Cursors.Hand;
		E0BBD089.FlatAppearance.BorderSize = 0;
		E0BBD089.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E0BBD089.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E0BBD089.ForeColor = System.Drawing.Color.White;
		E0BBD089.Location = new System.Drawing.Point(468, 473);
		E0BBD089.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		E0BBD089.Name = "btnCancel";
		E0BBD089.Size = new System.Drawing.Size(92, 29);
		E0BBD089.TabIndex = 20;
		E0BBD089.Text = "Đóng";
		E0BBD089.UseVisualStyleBackColor = false;
		E0BBD089.Click += new System.EventHandler(E0BBD089_Click);
		btnSave.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
		btnSave.FlatAppearance.BorderSize = 0;
		btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnSave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnSave.ForeColor = System.Drawing.Color.White;
		btnSave.Location = new System.Drawing.Point(361, 473);
		btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		btnSave.Name = "btnSave";
		btnSave.Size = new System.Drawing.Size(92, 29);
		btnSave.TabIndex = 19;
		btnSave.Text = "Lưu";
		btnSave.UseVisualStyleBackColor = false;
		btnSave.Click += new System.EventHandler(B723118E);
		D213953F.Fixed = true;
		D213953F.Horizontal = true;
		D213953F.TargetControl = bunifuCustomLabel1;
		D213953F.Vertical = true;
		B5ABF53B.AutomaticDelay = 0;
		B5ABF53B.AutoPopDelay = 10000;
		B5ABF53B.InitialDelay = 200;
		B5ABF53B.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(927, 517);
		base.Controls.Add(DB335EB3);
		base.Controls.Add(F5A2EE18);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fChonBaiViet";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fChonBaiViet_Load);
		DB335EB3.ResumeLayout(false);
		bunifuCards2.ResumeLayout(false);
		C1174219.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		groupBox2.ResumeLayout(false);
		groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)dgvBaiVietDaChon).EndInit();
		F49B3495.ResumeLayout(false);
		F49B3495.PerformLayout();
		((System.ComponentModel.ISupportInitialize)C594562C).EndInit();
		contextMenuStrip1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
