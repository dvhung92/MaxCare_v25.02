using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fConfirmPassword : Form
{
	internal string BEB16CAA = "";

	internal IContainer icontainer_0 = null;

	internal BunifuCards B090BF2A;

	internal Panel ABA4A304;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button AD043106;

	internal Button btnAdd;

	internal Label label1;

	internal BunifuDragControl bunifuDragControl_0;

	internal TextBox A8A744BC;

	public fConfirmPassword()
	{
		InitializeComponent();
		method_0();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void method_0()
	{
		GClass18.smethod_0(bunifuCustomLabel1);
		GClass18.smethod_0(label1);
		GClass18.smethod_0(btnAdd);
		GClass18.smethod_0(AD043106);
	}

	private void B1AB5526(object sender, EventArgs e)
	{
		BEB16CAA = A8A744BC.Text.Trim();
		if (BEB16CAA == "")
		{
			GClass24.A83252B5("Mật khẩu không được để trống!", 3);
		}
		else
		{
			Close();
		}
	}

	private void C5A28535(object sender, EventArgs e)
	{
		Close();
	}

	protected override void Dispose(bool E63FB6BD)
	{
		if (E63FB6BD && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(E63FB6BD);
	}

	private void InitializeComponent()
	{
		icontainer_0 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fConfirmPassword));
		B090BF2A = new Bunifu.Framework.UI.BunifuCards();
		ABA4A304 = new System.Windows.Forms.Panel();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		AD043106 = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		label1 = new System.Windows.Forms.Label();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		A8A744BC = new System.Windows.Forms.TextBox();
		B090BF2A.SuspendLayout();
		ABA4A304.SuspendLayout();
		SuspendLayout();
		B090BF2A.BackColor = System.Drawing.Color.White;
		B090BF2A.BorderRadius = 0;
		B090BF2A.BottomSahddow = true;
		B090BF2A.color = System.Drawing.Color.SaddleBrown;
		B090BF2A.Controls.Add(ABA4A304);
		B090BF2A.Dock = System.Windows.Forms.DockStyle.Top;
		B090BF2A.LeftSahddow = false;
		B090BF2A.Location = new System.Drawing.Point(0, 0);
		B090BF2A.Name = "bunifuCards1";
		B090BF2A.RightSahddow = true;
		B090BF2A.ShadowDepth = 20;
		B090BF2A.Size = new System.Drawing.Size(353, 38);
		B090BF2A.TabIndex = 0;
		ABA4A304.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		ABA4A304.BackColor = System.Drawing.Color.White;
		ABA4A304.Controls.Add(btnMinimize);
		ABA4A304.Controls.Add(bunifuCustomLabel1);
		ABA4A304.Location = new System.Drawing.Point(0, 5);
		ABA4A304.Name = "pnlHeader";
		ABA4A304.Size = new System.Drawing.Size(353, 32);
		ABA4A304.TabIndex = 9;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(321, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(353, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Vui lòng nhập mật khẩu!";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		AD043106.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		AD043106.BackColor = System.Drawing.Color.Maroon;
		AD043106.Cursor = System.Windows.Forms.Cursors.Hand;
		AD043106.FlatAppearance.BorderSize = 0;
		AD043106.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		AD043106.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		AD043106.ForeColor = System.Drawing.Color.White;
		AD043106.Location = new System.Drawing.Point(183, 104);
		AD043106.Name = "btnCancel";
		AD043106.Size = new System.Drawing.Size(92, 29);
		AD043106.TabIndex = 4;
		AD043106.Text = "Đo\u0301ng";
		AD043106.UseVisualStyleBackColor = false;
		AD043106.Click += new System.EventHandler(C5A28535);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(75, 104);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 3;
		btnAdd.Text = "Xa\u0301c nhâ\u0323n";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(B1AB5526);
		label1.AutoSize = true;
		label1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		label1.Location = new System.Drawing.Point(20, 66);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(98, 16);
		label1.TabIndex = 20;
		label1.Text = "Nhập mật khẩu:";
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = bunifuCustomLabel1;
		bunifuDragControl_0.Vertical = true;
		A8A744BC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A8A744BC.Location = new System.Drawing.Point(120, 63);
		A8A744BC.Name = "txtPassword";
		A8A744BC.Size = new System.Drawing.Size(208, 23);
		A8A744BC.TabIndex = 21;
		A8A744BC.UseSystemPasswordChar = true;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(353, 145);
		base.Controls.Add(A8A744BC);
		base.Controls.Add(label1);
		base.Controls.Add(AD043106);
		base.Controls.Add(btnAdd);
		base.Controls.Add(B090BF2A);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fConfirmPassword";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "`";
		B090BF2A.ResumeLayout(false);
		ABA4A304.ResumeLayout(false);
		ResumeLayout(false);
		PerformLayout();
	}
}
