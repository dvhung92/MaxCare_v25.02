using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fTemplateForm : Form
{
	internal IContainer DB011697 = null;

	internal BunifuCards bunifuCards1;

	internal Panel C2B23C9A;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button E2A167BF;

	internal Button EC932823;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox pictureBox1;

	internal Panel panel1;

	public fTemplateForm()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(EC932823);
	}

	private void E2A167BF_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void B994682F(object sender, EventArgs e)
	{
		Close();
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && DB011697 != null)
		{
			DB011697.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		DB011697 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fTemplateForm));
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		C2B23C9A = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		E2A167BF = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		EC932823 = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(DB011697);
		panel1 = new System.Windows.Forms.Panel();
		bunifuCards1.SuspendLayout();
		C2B23C9A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.SaddleBrown;
		bunifuCards1.Controls.Add(C2B23C9A);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(832, 38);
		bunifuCards1.TabIndex = 0;
		C2B23C9A.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		C2B23C9A.BackColor = System.Drawing.Color.White;
		C2B23C9A.Controls.Add(pictureBox1);
		C2B23C9A.Controls.Add(E2A167BF);
		C2B23C9A.Controls.Add(bunifuCustomLabel1);
		C2B23C9A.Location = new System.Drawing.Point(0, 5);
		C2B23C9A.Name = "pnlHeader";
		C2B23C9A.Size = new System.Drawing.Size(832, 32);
		C2B23C9A.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		E2A167BF.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		E2A167BF.Cursor = System.Windows.Forms.Cursors.Hand;
		E2A167BF.FlatAppearance.BorderSize = 0;
		E2A167BF.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		E2A167BF.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E2A167BF.ForeColor = System.Drawing.Color.White;
		E2A167BF.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		E2A167BF.Location = new System.Drawing.Point(799, -1);
		E2A167BF.Name = "btnMinimize";
		E2A167BF.Size = new System.Drawing.Size(32, 32);
		E2A167BF.TabIndex = 9;
		E2A167BF.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		E2A167BF.UseVisualStyleBackColor = true;
		E2A167BF.Click += new System.EventHandler(E2A167BF_Click);
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(832, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Hướng dẫn nhập Nội dung có nhiều dòng";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EC932823.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		EC932823.BackColor = System.Drawing.Color.Maroon;
		EC932823.Cursor = System.Windows.Forms.Cursors.Hand;
		EC932823.FlatAppearance.BorderSize = 0;
		EC932823.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		EC932823.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EC932823.ForeColor = System.Drawing.Color.White;
		EC932823.Location = new System.Drawing.Point(370, 501);
		EC932823.Name = "btnCancel";
		EC932823.Size = new System.Drawing.Size(92, 29);
		EC932823.TabIndex = 4;
		EC932823.Text = "Đo\u0301ng";
		EC932823.UseVisualStyleBackColor = false;
		EC932823.Click += new System.EventHandler(B994682F);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(833, 542);
		panel1.TabIndex = 5;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(833, 542);
		base.Controls.Add(EC932823);
		base.Controls.Add(bunifuCards1);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fTemplateForm";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		bunifuCards1.ResumeLayout(false);
		C2B23C9A.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
	}
}
