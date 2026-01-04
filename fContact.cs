using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fContact : Form
{
	internal IContainer icontainer_0 = null;

	internal BunifuCards FE3760B2;

	internal Panel pnlHeader;

	internal BunifuCustomLabel D43FB93F;

	internal Button D7B761AC;

	internal BunifuDragControl AF8CF08C;

	internal PictureBox pictureBox1;

	internal Panel panel1;

	internal ucContact ucContact1;

	internal ucContact2 B00D9C34;

	public fContact()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void FEB5022F(object sender, EventArgs e)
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fContact));
		FE3760B2 = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		D7B761AC = new System.Windows.Forms.Button();
		D43FB93F = new Bunifu.Framework.UI.BunifuCustomLabel();
		AF8CF08C = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		panel1 = new System.Windows.Forms.Panel();
		ucContact1 = new ucContact();
		B00D9C34 = new ucContact2();
		FE3760B2.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		SuspendLayout();
		FE3760B2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		FE3760B2.BackColor = System.Drawing.Color.White;
		FE3760B2.BorderRadius = 0;
		FE3760B2.BottomSahddow = true;
		FE3760B2.color = System.Drawing.Color.SaddleBrown;
		FE3760B2.Controls.Add(pnlHeader);
		FE3760B2.LeftSahddow = false;
		FE3760B2.Location = new System.Drawing.Point(1, 0);
		FE3760B2.Name = "bunifuCards1";
		FE3760B2.RightSahddow = true;
		FE3760B2.ShadowDepth = 20;
		FE3760B2.Size = new System.Drawing.Size(742, 38);
		FE3760B2.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(D7B761AC);
		pnlHeader.Controls.Add(D43FB93F);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(742, 32);
		pnlHeader.TabIndex = 9;
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 17;
		pictureBox1.TabStop = false;
		D7B761AC.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		D7B761AC.Cursor = System.Windows.Forms.Cursors.Hand;
		D7B761AC.FlatAppearance.BorderSize = 0;
		D7B761AC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		D7B761AC.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D7B761AC.ForeColor = System.Drawing.Color.White;
		D7B761AC.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		D7B761AC.Location = new System.Drawing.Point(709, -1);
		D7B761AC.Name = "btnMinimize";
		D7B761AC.Size = new System.Drawing.Size(32, 32);
		D7B761AC.TabIndex = 9;
		D7B761AC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		D7B761AC.UseVisualStyleBackColor = true;
		D7B761AC.Click += new System.EventHandler(FEB5022F);
		D43FB93F.BackColor = System.Drawing.Color.Transparent;
		D43FB93F.Cursor = System.Windows.Forms.Cursors.SizeAll;
		D43FB93F.Dock = System.Windows.Forms.DockStyle.Fill;
		D43FB93F.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D43FB93F.ForeColor = System.Drawing.Color.Black;
		D43FB93F.Location = new System.Drawing.Point(0, 0);
		D43FB93F.Name = "bunifuCustomLabel1";
		D43FB93F.Size = new System.Drawing.Size(742, 32);
		D43FB93F.TabIndex = 1;
		D43FB93F.Text = "Thông tin liên hệ";
		D43FB93F.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AF8CF08C.Fixed = true;
		AF8CF08C.Horizontal = true;
		AF8CF08C.TargetControl = D43FB93F;
		AF8CF08C.Vertical = true;
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(ucContact1);
		panel1.Controls.Add(B00D9C34);
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(743, 531);
		panel1.TabIndex = 5;
		ucContact1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		ucContact1.Location = new System.Drawing.Point(12, 44);
		ucContact1.Margin = new System.Windows.Forms.Padding(4);
		ucContact1.Name = "ucContact1";
		ucContact1.Size = new System.Drawing.Size(714, 470);
		ucContact1.TabIndex = 0;
		B00D9C34.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		B00D9C34.Location = new System.Drawing.Point(12, 44);
		B00D9C34.Margin = new System.Windows.Forms.Padding(4);
		B00D9C34.Name = "ucContact21";
		B00D9C34.Size = new System.Drawing.Size(714, 470);
		B00D9C34.TabIndex = 1;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(743, 531);
		base.Controls.Add(FE3760B2);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fContact";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		FE3760B2.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		ResumeLayout(false);
	}
}
