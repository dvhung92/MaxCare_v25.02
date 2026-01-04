using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhDomainGenerator : Form
{
	internal static bool B3ABE506;

	internal IContainer icontainer_0 = null;

	internal Button DF3A8E1A;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuCards bunifuCards1;

	internal Button DF193A32;

	internal PictureBox AC0D1896;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Panel panel2;

	internal RichTextBox D285C081;

	internal Label lblTitle;

	public fCauHinhDomainGenerator()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		B3ABE506 = false;
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		List<string> first = D285C081.smethod_9();
		first = first.Except(new List<string> { "hotmail.com", "outlook.com" }).ToList();
		GClass21.smethod_0("configGeneral").method_7("txtGeneratorDomain", first);
		GClass21.smethod_2("configGeneral");
		B3ABE506 = true;
		Close();
	}

	private void DF3A8E1A_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void AE02BEA4(object sender, EventArgs e)
	{
		D285C081.Text = GClass21.smethod_0("configGeneral").method_1("txtGeneratorDomain");
		BDAC541B(null, null);
	}

	private void BDAC541B(object sender, EventArgs e)
	{
	}

	private void CF2E4718(object sender, EventArgs e)
	{
		Close();
	}

	private void D285C081_TextChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(D285C081, lblTitle);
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
		DF3A8E1A = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		DF193A32 = new System.Windows.Forms.Button();
		AC0D1896 = new System.Windows.Forms.PictureBox();
		panel2 = new System.Windows.Forms.Panel();
		D285C081 = new System.Windows.Forms.RichTextBox();
		lblTitle = new System.Windows.Forms.Label();
		bunifuCards1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)AC0D1896).BeginInit();
		panel2.SuspendLayout();
		SuspendLayout();
		DF3A8E1A.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		DF3A8E1A.BackColor = System.Drawing.Color.Maroon;
		DF3A8E1A.Cursor = System.Windows.Forms.Cursors.Hand;
		DF3A8E1A.FlatAppearance.BorderSize = 0;
		DF3A8E1A.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DF3A8E1A.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		DF3A8E1A.ForeColor = System.Drawing.Color.White;
		DF3A8E1A.Location = new System.Drawing.Point(172, 251);
		DF3A8E1A.Name = "btnCancel";
		DF3A8E1A.Size = new System.Drawing.Size(92, 29);
		DF3A8E1A.TabIndex = 4;
		DF3A8E1A.Text = "Đo\u0301ng";
		DF3A8E1A.UseVisualStyleBackColor = false;
		DF3A8E1A.Click += new System.EventHandler(DF3A8E1A_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(68, 251);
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
		bunifuCustomLabel1.BackColor = System.Drawing.Color.Transparent;
		bunifuCustomLabel1.Cursor = System.Windows.Forms.Cursors.SizeAll;
		bunifuCustomLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
		bunifuCustomLabel1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		bunifuCustomLabel1.ForeColor = System.Drawing.Color.Black;
		bunifuCustomLabel1.Location = new System.Drawing.Point(0, 0);
		bunifuCustomLabel1.Name = "bunifuCustomLabel1";
		bunifuCustomLabel1.Size = new System.Drawing.Size(330, 38);
		bunifuCustomLabel1.TabIndex = 12;
		bunifuCustomLabel1.Text = "Cấu hình Domain Generator";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		bunifuCards1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		bunifuCards1.BackColor = System.Drawing.Color.White;
		bunifuCards1.BorderRadius = 0;
		bunifuCards1.BottomSahddow = true;
		bunifuCards1.color = System.Drawing.Color.DarkViolet;
		bunifuCards1.Controls.Add(DF193A32);
		bunifuCards1.Controls.Add(AC0D1896);
		bunifuCards1.Controls.Add(bunifuCustomLabel1);
		bunifuCards1.LeftSahddow = false;
		bunifuCards1.Location = new System.Drawing.Point(1, 0);
		bunifuCards1.Name = "bunifuCards1";
		bunifuCards1.RightSahddow = true;
		bunifuCards1.ShadowDepth = 20;
		bunifuCards1.Size = new System.Drawing.Size(330, 38);
		bunifuCards1.TabIndex = 29;
		DF193A32.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		DF193A32.Cursor = System.Windows.Forms.Cursors.Hand;
		DF193A32.FlatAppearance.BorderSize = 0;
		DF193A32.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		DF193A32.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		DF193A32.ForeColor = System.Drawing.Color.White;
		DF193A32.Image = B912121A.ABAADE0C;
		DF193A32.Location = new System.Drawing.Point(298, 5);
		DF193A32.Name = "btnClose";
		DF193A32.Size = new System.Drawing.Size(30, 30);
		DF193A32.TabIndex = 77;
		DF193A32.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		DF193A32.UseVisualStyleBackColor = true;
		DF193A32.Click += new System.EventHandler(CF2E4718);
		AC0D1896.Cursor = System.Windows.Forms.Cursors.Default;
		AC0D1896.Image = B912121A.D7043492;
		AC0D1896.Location = new System.Drawing.Point(2, 6);
		AC0D1896.Name = "pictureBox1";
		AC0D1896.Size = new System.Drawing.Size(34, 27);
		AC0D1896.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		AC0D1896.TabIndex = 76;
		AC0D1896.TabStop = false;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(D285C081);
		panel2.Controls.Add(lblTitle);
		panel2.Controls.Add(bunifuCards1);
		panel2.Dock = System.Windows.Forms.DockStyle.Fill;
		panel2.Location = new System.Drawing.Point(0, 0);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(332, 292);
		panel2.TabIndex = 30;
		D285C081.Location = new System.Drawing.Point(34, 69);
		D285C081.Name = "txtPass";
		D285C081.Size = new System.Drawing.Size(267, 170);
		D285C081.TabIndex = 31;
		D285C081.Text = "";
		D285C081.WordWrap = false;
		D285C081.TextChanged += new System.EventHandler(D285C081_TextChanged);
		lblTitle.AutoSize = true;
		lblTitle.Location = new System.Drawing.Point(31, 50);
		lblTitle.Name = "lblTitle";
		lblTitle.Size = new System.Drawing.Size(138, 16);
		lblTitle.TabIndex = 30;
		lblTitle.Text = "Danh sách domain (0):";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(332, 292);
		base.Controls.Add(DF3A8E1A);
		base.Controls.Add(btnAdd);
		base.Controls.Add(panel2);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhDomainGenerator";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(AE02BEA4);
		bunifuCards1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)AC0D1896).EndInit();
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		ResumeLayout(false);
	}
}
