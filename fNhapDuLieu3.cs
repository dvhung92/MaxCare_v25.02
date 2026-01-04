using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Bunifu.Framework.UI;

public class fNhapDuLieu3 : Form
{
	internal string string_0 = "";

	internal string string_1 = "";

	internal string string_2 = "";

	internal int int_0 = 0;

	internal IContainer icontainer_0 = null;

	internal BunifuCards bunifuCards1;

	internal Panel F93D5534;

	internal BunifuDragControl EE8EAB80;

	internal ToolTip toolTip_0;

	internal BunifuCards bunifuCards2;

	internal Panel AA93C296;

	internal Button button2;

	internal PictureBox DC2AACA7;

	internal Button btnMinimize;

	internal BunifuCustomLabel lblTitle;

	internal Label CC05EBBE;

	internal Button btnCancel;

	internal Button btnAdd;

	internal Label lblFooter;

	internal RichTextBox txtComment;

	internal Button button3;

	internal Button D7A5C72D;

	internal RadioButton rbNganCachKyTu;

	internal RadioButton C932B92C;

	internal Label FF99D397;

	public fNhapDuLieu3(string FD36F928, string EA965E2A = "Nhập danh sách Uid cần clone", string C3024D9B = "Danh sách Uid", string string_3 = "(Mỗi nội dung 1 dòng, spin nội dung {a|b|c})", List<string> list_0 = null)
	{
		InitializeComponent();
		GClass6.FD97998B(FD36F928);
		string_0 = FD36F928;
		string_1 = C3024D9B;
		lblTitle.Text = EA965E2A;
		CC05EBBE.Text = C3024D9B + " (0):";
		lblFooter.Text = string_3;
		if (list_0 != null)
		{
			File.WriteAllLines(FD36F928, list_0);
			txtComment.Lines = list_0.ToArray();
		}
		else
		{
			txtComment.Lines = File.ReadAllLines(FD36F928);
		}
		txtComment_TextChanged(null, null);
		GClass18.smethod_3(this);
	}

	public fNhapDuLieu3(string EC34573C, int int_1, string string_3 = "Nhập danh sách Uid cần clone", string C51BB03B = "Danh sách Uid", string string_4 = "(Spin nội dung {a|b|c})")
	{
		InitializeComponent();
		string_2 = EC34573C;
		int_0 = int_1;
		string_1 = C51BB03B;
		lblTitle.Text = string_3;
		CC05EBBE.Text = C51BB03B + " (0):";
		lblFooter.Text = string_4;
		GClass18.smethod_3(this);
	}

	private void DB86B085(object sender, EventArgs e)
	{
		if (int_0 == 0)
		{
			C932B92C.Checked = true;
		}
		else
		{
			rbNganCachKyTu.Checked = true;
		}
		if (string_0 != "")
		{
			txtComment.Lines = File.ReadAllLines(string_0);
		}
		else
		{
			txtComment.Text = string_2;
		}
	}

	private void E4AE641E(object sender, PaintEventArgs e)
	{
	}

	private void BA1A6B3E(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		try
		{
			if (string_0 != "")
			{
				File.WriteAllText(string_0, txtComment.Text.Trim());
			}
			else
			{
				string_2 = txtComment.Text;
				int_0 = ((!C932B92C.Checked) ? 1 : 0);
			}
			if (GClass24.smethod_0("Lưu thành công, ba\u0323n co\u0301 muô\u0301n đo\u0301ng cư\u0309a sô\u0309?") == DialogResult.Yes)
			{
				Close();
			}
		}
		catch
		{
			GClass24.A83252B5("Đã có lỗi xảy ra, vui lòng thử lại sau!", 2);
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void txtComment_TextChanged(object sender, EventArgs e)
	{
		int e12031BC = ((!C932B92C.Checked) ? 1 : 0);
		GClass6.D39C10A0(txtComment, CC05EBBE, e12031BC);
	}

	private void F0291B09(object sender, EventArgs e)
	{
		GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng nhập mỗi dòng là 1 nội dung!"));
	}

	private void B509079F(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHelpNhapComment());
	}

	private void C932B92C_CheckedChanged(object sender, EventArgs e)
	{
		txtComment_TextChanged(null, null);
	}

	private void E82B790E(object sender, EventArgs e)
	{
		txtComment_TextChanged(null, null);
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
		bunifuCards1 = new Bunifu.Framework.UI.BunifuCards();
		F93D5534 = new System.Windows.Forms.Panel();
		button3 = new System.Windows.Forms.Button();
		D7A5C72D = new System.Windows.Forms.Button();
		rbNganCachKyTu = new System.Windows.Forms.RadioButton();
		C932B92C = new System.Windows.Forms.RadioButton();
		FF99D397 = new System.Windows.Forms.Label();
		txtComment = new System.Windows.Forms.RichTextBox();
		lblFooter = new System.Windows.Forms.Label();
		CC05EBBE = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		bunifuCards2 = new Bunifu.Framework.UI.BunifuCards();
		AA93C296 = new System.Windows.Forms.Panel();
		button2 = new System.Windows.Forms.Button();
		DC2AACA7 = new System.Windows.Forms.PictureBox();
		btnMinimize = new System.Windows.Forms.Button();
		lblTitle = new Bunifu.Framework.UI.BunifuCustomLabel();
		EE8EAB80 = new Bunifu.Framework.UI.BunifuDragControl(icontainer_0);
		toolTip_0 = new System.Windows.Forms.ToolTip(icontainer_0);
		F93D5534.SuspendLayout();
		bunifuCards2.SuspendLayout();
		AA93C296.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)DC2AACA7).BeginInit();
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
		bunifuCards1.Size = new System.Drawing.Size(234, 47);
		bunifuCards1.TabIndex = 12;
		F93D5534.BackColor = System.Drawing.Color.White;
		F93D5534.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		F93D5534.Controls.Add(button3);
		F93D5534.Controls.Add(D7A5C72D);
		F93D5534.Controls.Add(rbNganCachKyTu);
		F93D5534.Controls.Add(C932B92C);
		F93D5534.Controls.Add(FF99D397);
		F93D5534.Controls.Add(txtComment);
		F93D5534.Controls.Add(lblFooter);
		F93D5534.Controls.Add(CC05EBBE);
		F93D5534.Controls.Add(btnCancel);
		F93D5534.Controls.Add(btnAdd);
		F93D5534.Controls.Add(bunifuCards2);
		F93D5534.Dock = System.Windows.Forms.DockStyle.Fill;
		F93D5534.Location = new System.Drawing.Point(0, 0);
		F93D5534.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		F93D5534.Name = "panel1";
		F93D5534.Size = new System.Drawing.Size(563, 355);
		F93D5534.TabIndex = 37;
		F93D5534.Paint += new System.Windows.Forms.PaintEventHandler(E4AE641E);
		button3.Cursor = System.Windows.Forms.Cursors.Help;
		button3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		button3.Location = new System.Drawing.Point(237, 274);
		button3.Name = "button3";
		button3.Size = new System.Drawing.Size(21, 23);
		button3.TabIndex = 198;
		button3.Text = "?";
		button3.UseVisualStyleBackColor = true;
		button3.Click += new System.EventHandler(B509079F);
		D7A5C72D.Cursor = System.Windows.Forms.Cursors.Help;
		D7A5C72D.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		D7A5C72D.Location = new System.Drawing.Point(237, 251);
		D7A5C72D.Name = "button1";
		D7A5C72D.Size = new System.Drawing.Size(21, 23);
		D7A5C72D.TabIndex = 199;
		D7A5C72D.Text = "?";
		D7A5C72D.UseVisualStyleBackColor = true;
		D7A5C72D.Click += new System.EventHandler(F0291B09);
		rbNganCachKyTu.AutoSize = true;
		rbNganCachKyTu.Cursor = System.Windows.Forms.Cursors.Hand;
		rbNganCachKyTu.Location = new System.Drawing.Point(78, 275);
		rbNganCachKyTu.Name = "rbNganCachKyTu";
		rbNganCachKyTu.Size = new System.Drawing.Size(159, 20);
		rbNganCachKyTu.TabIndex = 197;
		rbNganCachKyTu.Text = "Nội dung có nhiều dòng";
		rbNganCachKyTu.UseVisualStyleBackColor = true;
		rbNganCachKyTu.CheckedChanged += new System.EventHandler(E82B790E);
		C932B92C.AutoSize = true;
		C932B92C.Checked = true;
		C932B92C.Cursor = System.Windows.Forms.Cursors.Hand;
		C932B92C.Location = new System.Drawing.Point(78, 253);
		C932B92C.Name = "rbNganCachMoiDong";
		C932B92C.Size = new System.Drawing.Size(155, 20);
		C932B92C.TabIndex = 196;
		C932B92C.TabStop = true;
		C932B92C.Text = "Nội dung chỉ có 1 dòng";
		C932B92C.UseVisualStyleBackColor = true;
		C932B92C.CheckedChanged += new System.EventHandler(C932B92C_CheckedChanged);
		FF99D397.AutoSize = true;
		FF99D397.Location = new System.Drawing.Point(13, 253);
		FF99D397.Name = "label9";
		FF99D397.Size = new System.Drawing.Size(64, 16);
		FF99D397.TabIndex = 195;
		FF99D397.Text = "Tùy chọn:";
		txtComment.Location = new System.Drawing.Point(16, 64);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(528, 186);
		txtComment.TabIndex = 50;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(txtComment_TextChanged);
		lblFooter.AutoSize = true;
		lblFooter.Location = new System.Drawing.Point(404, 253);
		lblFooter.Name = "lblFooter";
		lblFooter.Size = new System.Drawing.Size(143, 16);
		lblFooter.TabIndex = 49;
		lblFooter.Text = "(Spin nội dung {a|b|c})";
		CC05EBBE.AutoSize = true;
		CC05EBBE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 163);
		CC05EBBE.Location = new System.Drawing.Point(13, 45);
		CC05EBBE.Name = "lblStatus";
		CC05EBBE.Size = new System.Drawing.Size(139, 16);
		CC05EBBE.TabIndex = 47;
		CC05EBBE.Text = "Nội dung bình luận (0):";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(287, 313);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 46;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(btnCancel_Click);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(183, 313);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 45;
		btnAdd.Text = "Lưu";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		bunifuCards2.BackColor = System.Drawing.Color.White;
		bunifuCards2.BorderRadius = 0;
		bunifuCards2.BottomSahddow = true;
		bunifuCards2.color = System.Drawing.Color.SaddleBrown;
		bunifuCards2.Controls.Add(AA93C296);
		bunifuCards2.Dock = System.Windows.Forms.DockStyle.Top;
		bunifuCards2.LeftSahddow = false;
		bunifuCards2.Location = new System.Drawing.Point(0, 0);
		bunifuCards2.Name = "bunifuCards2";
		bunifuCards2.RightSahddow = true;
		bunifuCards2.ShadowDepth = 20;
		bunifuCards2.Size = new System.Drawing.Size(561, 37);
		bunifuCards2.TabIndex = 43;
		AA93C296.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		AA93C296.BackColor = System.Drawing.Color.White;
		AA93C296.Controls.Add(button2);
		AA93C296.Controls.Add(DC2AACA7);
		AA93C296.Controls.Add(btnMinimize);
		AA93C296.Controls.Add(lblTitle);
		AA93C296.Cursor = System.Windows.Forms.Cursors.SizeAll;
		AA93C296.Location = new System.Drawing.Point(0, 3);
		AA93C296.Name = "pnlHeader";
		AA93C296.Size = new System.Drawing.Size(561, 31);
		AA93C296.TabIndex = 9;
		button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button2.Cursor = System.Windows.Forms.Cursors.Hand;
		button2.FlatAppearance.BorderSize = 0;
		button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button2.ForeColor = System.Drawing.Color.White;
		button2.Image = B912121A.FF26B42E;
		button2.Location = new System.Drawing.Point(530, 1);
		button2.Name = "button2";
		button2.Size = new System.Drawing.Size(30, 30);
		button2.TabIndex = 77;
		button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button2.UseVisualStyleBackColor = true;
		button2.Click += new System.EventHandler(BA1A6B3E);
		DC2AACA7.Cursor = System.Windows.Forms.Cursors.Default;
		DC2AACA7.Image = B912121A.D7043492;
		DC2AACA7.Location = new System.Drawing.Point(3, 2);
		DC2AACA7.Name = "pictureBox1";
		DC2AACA7.Size = new System.Drawing.Size(34, 27);
		DC2AACA7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		DC2AACA7.TabIndex = 76;
		DC2AACA7.TabStop = false;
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
		lblTitle.Size = new System.Drawing.Size(561, 31);
		lblTitle.TabIndex = 12;
		lblTitle.Text = "Nhập nội dung comment";
		lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		EE8EAB80.Fixed = true;
		EE8EAB80.Horizontal = true;
		EE8EAB80.TargetControl = lblTitle;
		EE8EAB80.Vertical = true;
		toolTip_0.AutomaticDelay = 0;
		toolTip_0.AutoPopDelay = 10000;
		toolTip_0.InitialDelay = 200;
		toolTip_0.ReshowDelay = 40;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(563, 355);
		base.Controls.Add(F93D5534);
		base.Controls.Add(bunifuCards1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fNhapDuLieu3";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình chung";
		base.Load += new System.EventHandler(DB86B085);
		F93D5534.ResumeLayout(false);
		F93D5534.PerformLayout();
		bunifuCards2.ResumeLayout(false);
		AA93C296.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)DC2AACA7).EndInit();
		ResumeLayout(false);
	}
}
