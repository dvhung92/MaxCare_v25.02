using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fCauHinhGetPageProfile : Form
{
	internal bool bool_0 = false;

	internal IContainer icontainer_0 = null;

	internal BunifuCards F438B80E;

	internal Panel pnlHeader;

	internal BunifuCustomLabel bunifuCustomLabel1;

	internal Button btnMinimize;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuDragControl bunifuDragControl_0;

	internal PictureBox ABB3E9B0;

	internal ComboBox cbbGetToken;

	internal Label C517DC0A;

	public fCauHinhGetPageProfile()
	{
		InitializeComponent();
		bool_0 = false;
		GClass18.smethod_3(this);
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		GClass21.smethod_0("configGetPageProfile").method_6("cbbGetToken", cbbGetToken.SelectedIndex);
		GClass21.smethod_2("configGetPageProfile");
		bool_0 = true;
		Close();
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void fCauHinhGetPageProfile_Load(object sender, EventArgs e)
	{
		cbbGetToken.SelectedIndex = GClass21.smethod_0("configGetPageProfile").method_4("cbbGetToken");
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fCauHinhGetPageProfile));
		F438B80E = new Bunifu.Framework.UI.BunifuCards();
		pnlHeader = new System.Windows.Forms.Panel();
		ABB3E9B0 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		bunifuCustomLabel1 = new Bunifu.Framework.UI.BunifuCustomLabel();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		cbbGetToken = new System.Windows.Forms.ComboBox();
		C517DC0A = new System.Windows.Forms.Label();
		F438B80E.SuspendLayout();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)ABB3E9B0).BeginInit();
		SuspendLayout();
		F438B80E.BackColor = System.Drawing.Color.White;
		F438B80E.BorderRadius = 0;
		F438B80E.BottomSahddow = true;
		F438B80E.color = System.Drawing.Color.SaddleBrown;
		F438B80E.Controls.Add(pnlHeader);
		F438B80E.Dock = System.Windows.Forms.DockStyle.Top;
		F438B80E.LeftSahddow = false;
		F438B80E.Location = new System.Drawing.Point(0, 0);
		F438B80E.Name = "bunifuCards1";
		F438B80E.RightSahddow = true;
		F438B80E.ShadowDepth = 20;
		F438B80E.Size = new System.Drawing.Size(304, 38);
		F438B80E.TabIndex = 0;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(ABB3E9B0);
		pnlHeader.Controls.Add(btnMinimize);
		pnlHeader.Controls.Add(bunifuCustomLabel1);
		pnlHeader.Location = new System.Drawing.Point(0, 5);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(304, 32);
		pnlHeader.TabIndex = 9;
		ABB3E9B0.Cursor = System.Windows.Forms.Cursors.Default;
		ABB3E9B0.Image = B912121A.D7043492;
		ABB3E9B0.Location = new System.Drawing.Point(3, 2);
		ABB3E9B0.Name = "pictureBox1";
		ABB3E9B0.Size = new System.Drawing.Size(34, 27);
		ABB3E9B0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		ABB3E9B0.TabIndex = 17;
		ABB3E9B0.TabStop = false;
		btnMinimize.Cursor = System.Windows.Forms.Cursors.Hand;
		btnMinimize.Dock = System.Windows.Forms.DockStyle.Right;
		btnMinimize.FlatAppearance.BorderSize = 0;
		btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		btnMinimize.ForeColor = System.Drawing.Color.White;
		btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		btnMinimize.Location = new System.Drawing.Point(272, 0);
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
		bunifuCustomLabel1.Size = new System.Drawing.Size(304, 32);
		bunifuCustomLabel1.TabIndex = 1;
		bunifuCustomLabel1.Text = "Câ\u0301u hi\u0300nh Get Page Profile";
		bunifuCustomLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(160, 100);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 4;
		btnCancel.Text = "Đo\u0301ng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(56, 100);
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
		cbbGetToken.Cursor = System.Windows.Forms.Cursors.Hand;
		cbbGetToken.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		cbbGetToken.FormattingEnabled = true;
		cbbGetToken.Items.AddRange(new object[2] { "EAAG", "EAAAAU" });
		cbbGetToken.Location = new System.Drawing.Point(126, 54);
		cbbGetToken.Name = "cbbGetToken";
		cbbGetToken.Size = new System.Drawing.Size(131, 24);
		cbbGetToken.TabIndex = 6;
		C517DC0A.AutoSize = true;
		C517DC0A.Location = new System.Drawing.Point(50, 57);
		C517DC0A.Name = "label1";
		C517DC0A.Size = new System.Drawing.Size(70, 16);
		C517DC0A.TabIndex = 7;
		C517DC0A.Text = "Loa\u0323i token:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(304, 142);
		base.Controls.Add(C517DC0A);
		base.Controls.Add(cbbGetToken);
		base.Controls.Add(btnCancel);
		base.Controls.Add(btnAdd);
		base.Controls.Add(F438B80E);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "fCauHinhGetPageProfile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "fAddFile";
		base.Load += new System.EventHandler(fCauHinhGetPageProfile_Load);
		F438B80E.ResumeLayout(false);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)ABB3E9B0).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
