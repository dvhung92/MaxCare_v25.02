using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTienIchTestSpinContent : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel panel1;

	internal BunifuDragControl A314FA8E;

	internal ToolTip FB3C2DB3;

	internal BunifuCards bunifuCards2;

	internal Panel pnlHeader;

	internal Button button2;

	internal PictureBox pictureBox1;

	internal Button btnMinimize;

	internal BunifuCustomLabel lblTitle;

	internal Button CB2720B3;

	internal RichTextBox B1286810;

	internal GroupBox groupBox2;

	internal RichTextBox A036A039;

	internal GroupBox F3BB9AA3;

	public fTienIchTestSpinContent()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CB2720B3_Click(object sender, EventArgs e)
	{
		try
		{
			string string_ = B1286810.Text;
			A036A039.Text = GClass6.C61F4EB9(string_);
		}
		catch (Exception)
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void B18EC3B1(object sender, EventArgs e)
	{
	}

	private void method_0(object sender, EventArgs e)
	{
	}

	private void F317C003(object sender, EventArgs e)
	{
	}

	private void BD24BA1C(object sender, EventArgs e)
	{
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
	}

	private void fTienIchTestSpinContent_Load(object sender, EventArgs e)
	{
		method_0(null, null);
		F317C003(null, null);
	}

	protected override void Dispose(bool B3171696)
	{
		if (B3171696 && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(B3171696);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		panel1 = new System.Windows.Forms.Panel();
		groupBox2 = new System.Windows.Forms.GroupBox();
		A036A039 = new System.Windows.Forms.RichTextBox();
		F3BB9AA3 = new System.Windows.Forms.GroupBox();
		B1286810 = new System.Windows.Forms.RichTextBox();
		CB2720B3 = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		A314FA8E = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		FB3C2DB3 = new System.Windows.Forms.ToolTip(icontainer_0);
		panel1.SuspendLayout();
		groupBox2.SuspendLayout();
		F3BB9AA3.SuspendLayout();
		bunifuCards2.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 5;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(0, 0);
		bunifuCards1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(509, 47);
		bunifuCards1.TabIndex = 12;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(groupBox2);
		panel1.Controls.Add(F3BB9AA3);
		panel1.Controls.Add(CB2720B3);
		panel1.Controls.Add(bunifuCards2);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(838, 586);
		panel1.TabIndex = 37;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		groupBox2.Controls.Add(A036A039);
		groupBox2.Location = new System.Drawing.Point(469, 40);
		groupBox2.Name = "groupBox2";
		groupBox2.Size = new System.Drawing.Size(361, 539);
		groupBox2.TabIndex = 51;
		groupBox2.TabStop = false;
		groupBox2.Text = "Output";
		A036A039.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		A036A039.Location = new System.Drawing.Point(6, 22);
		A036A039.Name = "txtOutput";
		A036A039.Size = new System.Drawing.Size(349, 510);
		A036A039.TabIndex = 50;
		A036A039.Text = "";
		A036A039.WordWrap = false;
		A036A039.TextChanged += new System.EventHandler(BD24BA1C);
		F3BB9AA3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		F3BB9AA3.Controls.Add(B1286810);
		F3BB9AA3.Location = new System.Drawing.Point(6, 40);
		F3BB9AA3.Name = "groupBox1";
		F3BB9AA3.Size = new System.Drawing.Size(361, 539);
		F3BB9AA3.TabIndex = 51;
		F3BB9AA3.TabStop = false;
		F3BB9AA3.Text = "Input";
		B1286810.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B1286810.Location = new System.Drawing.Point(6, 22);
		B1286810.Name = "txtInput";
		B1286810.Size = new System.Drawing.Size(349, 510);
		B1286810.TabIndex = 50;
		B1286810.Text = "";
		B1286810.WordWrap = false;
		B1286810.TextChanged += new System.EventHandler(B18EC3B1);
		CB2720B3.BackColor = System.Drawing.Color.Green;
		CB2720B3.Cursor = System.Windows.Forms.Cursors.Hand;
		CB2720B3.FlatAppearance.BorderSize = 0;
		CB2720B3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		CB2720B3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		CB2720B3.ForeColor = System.Drawing.Color.White;
		CB2720B3.Location = new System.Drawing.Point(379, 138);
		CB2720B3.Name = "btnAdd";
		CB2720B3.Size = new System.Drawing.Size(78, 29);
		CB2720B3.TabIndex = 45;
		CB2720B3.Text = "Spin";
		CB2720B3.UseVisualStyleBackColor = false;
		CB2720B3.Click += new System.EventHandler(CB2720B3_Click);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(pnlHeader);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(836, 37);
		bunifuCards2.TabIndex = 43;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button2);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(lblTitle);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(836, 31);
		pnlHeader.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(805, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(button2_Click);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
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
		btnMinimize.Location = new System.Drawing.Point(899, 1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(30, 30);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		lblTitle.BackColor = System.Drawing.Color.Transparent;
		lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
		lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
		lblTitle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		lblTitle.ForeColor = System.Drawing.Color.Black;
		lblTitle.Location = new System.Drawing.Point(0, 0);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(836, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Test Spin Content";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A314FA8E.Fixed = true;
		A314FA8E.Horizontal = true;
		A314FA8E.TargetControl = lblTitle;
		A314FA8E.Vertical = true;
		FB3C2DB3.AutomaticDelay = 0;
		FB3C2DB3.AutoPopDelay = 10000;
		FB3C2DB3.InitialDelay = 200;
		FB3C2DB3.ReshowDelay = 40;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(838, 586);
		base.Controls.Add(panel1);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fTienIchTestSpinContent";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(fTienIchTestSpinContent_Load);
		panel1.ResumeLayout(false);
		groupBox2.ResumeLayout(false);
		F3BB9AA3.ResumeLayout(false);
		bunifuCards2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
