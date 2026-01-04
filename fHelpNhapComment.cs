using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fHelpNhapComment : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards CC19A719;

	internal Panel pnlHeader;

	internal BunifuCustomLabel B616748E;

	internal Button btnMinimize;

	internal Button AE381887;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox B9189EAB;

	internal Label label1;

	internal PictureBox pictureBox2;

	internal Panel C6AF31B3;

	public fHelpNhapComment()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		method_0();
	}

	private void method_0()
	{
		GClass18.smethod_0(B616748E);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(AE381887);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void AE381887_Click(object sender, EventArgs e)
	{
		Close();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHelpNhapComment));
		CC19A719 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		B9189EAB = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		B616748E = new Bunifu.Framework.UI.BunifuCustomLabel();
		AE381887 = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		label1 = new System.Windows.Forms.Label();
		pictureBox2 = new System.Windows.Forms.PictureBox();
		C6AF31B3 = new System.Windows.Forms.Panel();
		CC19A719.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)B9189EAB).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
		SuspendLayout();
		CC19A719.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		CC19A719.BackColor = System.Drawing.Color.White;
		CC19A719.BorderRadius = 0;
		CC19A719.BottomSahddow = true;
		CC19A719.color = System.Drawing.Color.SaddleBrown;
		CC19A719.Controls.Add(pnlHeader);
		CC19A719.LeftSahddow = false;
		CC19A719.Location = new System.Drawing.Point(1, 0);
		CC19A719.Name = "bunifuCards1";
		CC19A719.RightSahddow = true;
		CC19A719.ShadowDepth = 20;
		CC19A719.Size = new System.Drawing.Size(577, 38);
		CC19A719.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(B9189EAB);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(B616748E);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(577, 32);
		pnlHeader.TabIndex = 9;
		B9189EAB.Cursor = System.Windows.Forms.Cursors.Default;
		B9189EAB.Image = B912121A.D7043492;
		B9189EAB.Location = new System.Drawing.Point(3, 2);
		B9189EAB.Name = "pictureBox1";
		B9189EAB.Size = new System.Drawing.Size(34, 27);
		B9189EAB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		B9189EAB.TabIndex = 17;
		B9189EAB.TabStop = false;
		btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(544, -1);
		btnMinimize.Name = "btnMinimize";
		btnMinimize.Size = new System.Drawing.Size(32, 32);
		btnMinimize.TabIndex = 9;
		btnMinimize.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		btnMinimize.UseVisualStyleBackColor = true;
		btnMinimize.Click += new System.EventHandler(btnMinimize_Click);
		B616748E.BackColor = System.Drawing.Color.Transparent;
		B616748E.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B616748E.Dock = System.Windows.Forms.DockStyle.Fill;
		B616748E.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B616748E.ForeColor = System.Drawing.Color.Black;
		B616748E.Location = new System.Drawing.Point(0, 0);
		B616748E.Name = "bunifuCustomLabel1";
		B616748E.Size = new System.Drawing.Size(577, 32);
		B616748E.TabIndex = 1;
		B616748E.Text = "Hướng dẫn nhập Nội dung có nhiều dòng";
		B616748E.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AE381887.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		AE381887.BackColor = System.Drawing.Color.Maroon;
		AE381887.Cursor = System.Windows.Forms.Cursors.Hand;
		AE381887.FlatAppearance.BorderSize = 0;
		AE381887.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AE381887.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AE381887.ForeColor = System.Drawing.Color.White;
		AE381887.Location = new System.Drawing.Point(246, 380);
		AE381887.Name = "btnCancel";
		AE381887.Size = new System.Drawing.Size(92, 29);
		AE381887.TabIndex = 4;
		AE381887.Text = "Đo\u0301ng";
		AE381887.UseVisualStyleBackColor = false;
		AE381887.Click += new System.EventHandler(AE381887_Click);
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B616748E;
		bunifuDragControl_0.Vertical = true;
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(28, 60);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(366, 16);
		label1.TabIndex = 5;
		label1.Text = "Vui lòng nhập các nội dung ngăn cách nhau bởi dấu | như sau:";
		pictureBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
		pictureBox2.Location = new System.Drawing.Point(31, 86);
		pictureBox2.Name = "pictureBox2";
		pictureBox2.Size = new System.Drawing.Size(516, 273);
		pictureBox2.TabIndex = 6;
		pictureBox2.TabStop = false;
		C6AF31B3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C6AF31B3.Dock = System.Windows.Forms.DockStyle.Fill;
		C6AF31B3.Location = new System.Drawing.Point(0, 0);
		C6AF31B3.Name = "panel1";
		C6AF31B3.Size = new System.Drawing.Size(578, 421);
		C6AF31B3.TabIndex = 7;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(578, 421);
		base.Controls.Add(pictureBox2);
		base.Controls.Add(label1);
		base.Controls.Add(AE381887);
		base.Controls.Add(CC19A719);
		base.Controls.Add(C6AF31B3);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fHelpNhapComment";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		CC19A719.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)B9189EAB).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
