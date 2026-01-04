using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fChonKichBan2 : Form
{
	internal string string_0 = "";

	internal IContainer icontainer_0 = null;

	internal BunifuCards A2B7CAAC;

	internal Panel B22F8C0F;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal ComboBox A89BEB89;

	internal Button BFA6C1BF;

	internal Label label1;

	internal Panel panel1;

	public fChonKichBan2()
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
		if (GClass24.smethod_0(string.Format(GClass18.EB2AF72C("Bạn có thực sự muốn chọn kịch bản [{0}] không?"), A89BEB89.Text)) == DialogResult.Yes)
		{
			string_0 = A89BEB89.SelectedValue.ToString();
			Close();
		}
	}

	private void D2935201(object sender, EventArgs e)
	{
		Close();
	}

	private void BFA6C1BF_Click(object sender, EventArgs e)
	{
		string string_ = "";
		try
		{
			if (A89BEB89.Items.Count > 0)
			{
				string_ = A89BEB89.SelectedValue.ToString();
			}
		}
		catch
		{
		}
		GClass6.smethod_29(new fDanhSachKichBan_Old(string_));
		method_1();
	}

	private void FA9C9716(object sender, EventArgs e)
	{
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void D017223D()
	{
		FA9C9716(null, null);
		method_0(null, null);
		E02F4481(null, null);
		method_2(null, null);
		method_3(null, null);
		method_4(null, null);
		F330E983(null, null);
	}

	private void fChonKichBan2_Load(object sender, EventArgs e)
	{
		method_1();
		D017223D();
	}

	private void method_1()
	{
		int num = -1;
		if (A89BEB89.SelectedIndex != -1)
		{
			num = A89BEB89.SelectedIndex;
		}
		DataTable dataSource = Class144.smethod_1();
		A89BEB89.DataSource = dataSource;
		A89BEB89.ValueMember = "Id_KichBan";
		A89BEB89.DisplayMember = "Ten";
		if (num != -1 && num != 0 && A89BEB89.Items.Count >= num + 1)
		{
			A89BEB89.SelectedIndex = num;
		}
		else if (A89BEB89.Items.Count > 0)
		{
			A89BEB89.SelectedIndex = 0;
		}
	}

	private void BB854329(object sender, PaintEventArgs e)
	{
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void method_2(object sender, EventArgs e)
	{
	}

	private void E02F4481(object sender, EventArgs e)
	{
	}

	private void method_3(object sender, EventArgs e)
	{
	}

	private void method_4(object sender, EventArgs e)
	{
	}

	private void F330E983(object sender, EventArgs e)
	{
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fChonKichBan2));
		A2B7CAAC = new Bunifu.Framework.UI.BunifuCards();
		B22F8C0F = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		label1 = new System.Windows.Forms.Label();
		BFA6C1BF = new System.Windows.Forms.Button();
		A89BEB89 = new System.Windows.Forms.ComboBox();
		panel1 = new System.Windows.Forms.Panel();
		A2B7CAAC.SuspendLayout();
		B22F8C0F.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		SuspendLayout();
		A2B7CAAC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A2B7CAAC.BackColor = System.Drawing.Color.White;
		A2B7CAAC.BorderRadius = 0;
		A2B7CAAC.BottomSahddow = true;
		A2B7CAAC.color = System.Drawing.Color.FromArgb(24, 119, 242);
		A2B7CAAC.Controls.Add(B22F8C0F);
		A2B7CAAC.LeftSahddow = false;
		A2B7CAAC.Location = new System.Drawing.Point(2, 1);
		A2B7CAAC.Name = "bunifuCards1";
		A2B7CAAC.RightSahddow = true;
		A2B7CAAC.ShadowDepth = 20;
		A2B7CAAC.Size = new System.Drawing.Size(434, 38);
		A2B7CAAC.TabIndex = 0;
		B22F8C0F.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B22F8C0F.BackColor = System.Drawing.Color.White;
		B22F8C0F.Controls.Add(pictureBox1);
		B22F8C0F.Controls.Add(btnMinimize);
		B22F8C0F.Controls.Add(bunifuCustomLabel1);
		B22F8C0F.Location = new System.Drawing.Point(0, 5);
		B22F8C0F.Name = "pnlHeader";
		B22F8C0F.Size = new System.Drawing.Size(434, 32);
		B22F8C0F.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 1);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 78;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(400, -2);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(434, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Chọn kịch bản";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(222, 96);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(D2935201);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(124, 96);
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
		label1.AutoSize = true;
		label1.Location = new System.Drawing.Point(25, 59);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(92, 16);
		label1.TabIndex = 0;
		label1.Text = "Chọn kịch bản:";
		BFA6C1BF.Cursor = System.Windows.Forms.Cursors.Hand;
		BFA6C1BF.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
		BFA6C1BF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		BFA6C1BF.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		BFA6C1BF.Location = new System.Drawing.Point(294, 56);
		BFA6C1BF.Name = "btnQuanLyKichBan";
		BFA6C1BF.Size = new System.Drawing.Size(112, 24);
		BFA6C1BF.TabIndex = 1;
		BFA6C1BF.Text = "Quản lý kịch bản";
		BFA6C1BF.Click += new System.EventHandler(BFA6C1BF_Click);
		A89BEB89.Cursor = System.Windows.Forms.Cursors.Hand;
		A89BEB89.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A89BEB89.DropDownWidth = 300;
		A89BEB89.FormattingEnabled = true;
		A89BEB89.Location = new System.Drawing.Point(124, 56);
		A89BEB89.Name = "cbbKichBan";
		A89BEB89.Size = new System.Drawing.Size(164, 24);
		A89BEB89.TabIndex = 1;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(label1);
		panel1.Controls.Add(A89BEB89);
		panel1.Controls.Add(BFA6C1BF);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(436, 138);
		panel1.TabIndex = 8;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(BB854329);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(436, 138);
		base.Controls.Add(A2B7CAAC);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fChonKichBan2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fChonKichBan2_Load);
		A2B7CAAC.ResumeLayout(false);
		B22F8C0F.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		ResumeLayout(false);
	}
}
