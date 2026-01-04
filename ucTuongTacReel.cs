using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucTuongTacReel : UserControl
{
	internal GClass8 gclass8_0;

	internal IContainer icontainer_0 = null;

	internal Button F9005CB8;

	internal Button btnCancel;

	internal Panel plComment;

	internal RichTextBox txtComment;

	internal Label lblComment;

	internal CheckBox A4025493;

	internal CheckBox ckbShareWall;

	internal CheckBox C73A863C;

	internal NumericUpDown nudTimeTo;

	internal NumericUpDown nudTimeFrom;

	internal Label label13;

	internal Label label14;

	internal Label label21;

	internal Label CB81BA8D;

	internal Label label11;

	internal ComboBox B612FFA9;

	internal Button EF9EAD97;

	public ucTuongTacReel(GClass8 DBBE1BB9)
	{
		InitializeComponent();
		GClass18.smethod_3(this);
		gclass8_0 = DBBE1BB9;
	}

	private void F1245B8D(object sender, EventArgs e)
	{
		Hide();
	}

	private void F9005CB8_Click(object sender, EventArgs e)
	{
		CC92DEB4();
		Hide();
	}

	private void method_0()
	{
		List<string> list_ = new List<string> { "Nội dung chỉ có 1 dòng", "Nội dung có nhiều dòng" };
		GClass6.D1088987(B612FFA9, list_);
	}

	private void A511EE2D()
	{
		try
		{
			method_0();
			nudTimeFrom.Value = gclass8_0.method_4("nudTimeFrom", 15);
			nudTimeTo.Value = gclass8_0.method_4("nudTimeTo", 30);
			C73A863C.Checked = gclass8_0.method_5("ckbInteract");
			A4025493.Checked = gclass8_0.method_5("ckbComment");
			ckbShareWall.Checked = gclass8_0.method_5("ckbShareWall");
			txtComment.Text = gclass8_0.method_1("txtComment");
			B612FFA9.SelectedIndex = gclass8_0.method_4("typeNganCachCommentReel");
			A4025493_CheckedChanged(null, null);
		}
		catch
		{
		}
	}

	private void CC92DEB4()
	{
		gclass8_0.method_6("nudTimeFrom", nudTimeFrom.Value);
		gclass8_0.method_6("nudTimeTo", nudTimeTo.Value);
		gclass8_0.method_6("ckbInteract", C73A863C.Checked);
		gclass8_0.method_6("ckbShareWall", ckbShareWall.Checked);
		gclass8_0.method_6("ckbComment", A4025493.Checked);
		gclass8_0.method_6("txtComment", txtComment.Text.Trim());
		gclass8_0.method_6("typeNganCachCommentReel", B612FFA9.SelectedIndex);
	}

	private void A50A0DA9(object sender, EventArgs e)
	{
		A511EE2D();
	}

	private void C31B6628(object sender, EventArgs e)
	{
		if (base.Visible)
		{
			A511EE2D();
		}
	}

	private void A4025493_CheckedChanged(object sender, EventArgs e)
	{
		plComment.Enabled = A4025493.Checked;
	}

	private void C31C7423(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, B612FFA9.SelectedIndex);
	}

	private void EB994529(object sender, EventArgs e)
	{
		GClass24.A83252B5(GClass18.EB2AF72C("Vui lòng nhập mỗi dòng là 1 nội dung!"));
		txtComment.Focus();
	}

	private void B08A09A2(object sender, EventArgs e)
	{
		GClass6.smethod_29(new fHelpNhapComment());
		txtComment.Focus();
	}

	private void E500119A(object sender, EventArgs e)
	{
		if (B612FFA9.SelectedIndex == 0)
		{
			GClass24.A83252B5("Vui lòng nhập mỗi dòng là 1 nội dung!");
		}
		else
		{
			GClass6.smethod_29(new fHelpNhapComment());
		}
		txtComment.Focus();
	}

	private void B612FFA9_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass6.D39C10A0(txtComment, lblComment, B612FFA9.SelectedIndex);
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
		F9005CB8 = new System.Windows.Forms.Button();
		btnCancel = new System.Windows.Forms.Button();
		plComment = new System.Windows.Forms.Panel();
		CB81BA8D = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		txtComment = new System.Windows.Forms.RichTextBox();
		lblComment = new System.Windows.Forms.Label();
		A4025493 = new System.Windows.Forms.CheckBox();
		ckbShareWall = new System.Windows.Forms.CheckBox();
		C73A863C = new System.Windows.Forms.CheckBox();
		nudTimeTo = new System.Windows.Forms.NumericUpDown();
		nudTimeFrom = new System.Windows.Forms.NumericUpDown();
		label13 = new System.Windows.Forms.Label();
		label14 = new System.Windows.Forms.Label();
		label21 = new System.Windows.Forms.Label();
		B612FFA9 = new System.Windows.Forms.ComboBox();
		EF9EAD97 = new System.Windows.Forms.Button();
		plComment.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).BeginInit();
		SuspendLayout();
		F9005CB8.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		F9005CB8.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		F9005CB8.Cursor = System.Windows.Forms.Cursors.Hand;
		F9005CB8.FlatAppearance.BorderSize = 0;
		F9005CB8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		F9005CB8.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		F9005CB8.ForeColor = System.Drawing.Color.White;
		F9005CB8.Location = new System.Drawing.Point(71, 383);
		F9005CB8.Name = "btnSave";
		F9005CB8.Size = new System.Drawing.Size(92, 29);
		F9005CB8.TabIndex = 180;
		F9005CB8.Text = "Lưu";
		F9005CB8.UseVisualStyleBackColor = false;
		F9005CB8.Click += new System.EventHandler(F9005CB8_Click);
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(181, 383);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 181;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(F1245B8D);
		plComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		plComment.Controls.Add(B612FFA9);
		plComment.Controls.Add(EF9EAD97);
		plComment.Controls.Add(CB81BA8D);
		plComment.Controls.Add(label11);
		plComment.Controls.Add(txtComment);
		plComment.Controls.Add(lblComment);
		plComment.Location = new System.Drawing.Point(37, 98);
		plComment.Name = "plComment";
		plComment.Size = new System.Drawing.Size(278, 268);
		plComment.TabIndex = 187;
		CB81BA8D.AutoSize = true;
		CB81BA8D.Location = new System.Drawing.Point(2, 240);
		CB81BA8D.Name = "label3";
		CB81BA8D.Size = new System.Drawing.Size(64, 16);
		CB81BA8D.TabIndex = 181;
		CB81BA8D.Text = "Tùy chọn:";
		label11.AutoSize = true;
		label11.Location = new System.Drawing.Point(3, 218);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(133, 16);
		label11.TabIndex = 180;
		label11.Text = "Spin nội dung {a|b|c}";
		txtComment.Location = new System.Drawing.Point(6, 24);
		txtComment.Name = "txtComment";
		txtComment.Size = new System.Drawing.Size(264, 191);
		txtComment.TabIndex = 45;
		txtComment.Text = "";
		txtComment.WordWrap = false;
		txtComment.TextChanged += new System.EventHandler(C31C7423);
		lblComment.AutoSize = true;
		lblComment.Location = new System.Drawing.Point(3, 5);
		lblComment.Name = "lblComment";
		lblComment.Size = new System.Drawing.Size(139, 16);
		lblComment.TabIndex = 0;
		lblComment.Text = "Nội dung bình luận (0):";
		A4025493.AutoSize = true;
		A4025493.Cursor = System.Windows.Forms.Cursors.Hand;
		A4025493.Location = new System.Drawing.Point(19, 72);
		A4025493.Name = "ckbComment";
		A4025493.Size = new System.Drawing.Size(81, 20);
		A4025493.TabIndex = 186;
		A4025493.Text = "Comment";
		A4025493.UseVisualStyleBackColor = true;
		A4025493.CheckedChanged += new System.EventHandler(A4025493_CheckedChanged);
		ckbShareWall.AutoSize = true;
		ckbShareWall.Cursor = System.Windows.Forms.Cursors.Hand;
		ckbShareWall.Location = new System.Drawing.Point(121, 46);
		ckbShareWall.Name = "ckbShareWall";
		ckbShareWall.Size = new System.Drawing.Size(89, 20);
		ckbShareWall.TabIndex = 185;
		ckbShareWall.Text = "Share Wall";
		ckbShareWall.UseVisualStyleBackColor = true;
		C73A863C.AutoSize = true;
		C73A863C.Cursor = System.Windows.Forms.Cursors.Hand;
		C73A863C.Location = new System.Drawing.Point(19, 46);
		C73A863C.Name = "ckbInteract";
		C73A863C.Size = new System.Drawing.Size(48, 20);
		C73A863C.TabIndex = 184;
		C73A863C.Text = "Like";
		C73A863C.UseVisualStyleBackColor = true;
		nudTimeTo.Location = new System.Drawing.Point(218, 17);
		nudTimeTo.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeTo.Name = "nudTimeTo";
		nudTimeTo.Size = new System.Drawing.Size(56, 23);
		nudTimeTo.TabIndex = 183;
		nudTimeFrom.Location = new System.Drawing.Point(121, 17);
		nudTimeFrom.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudTimeFrom.Name = "nudTimeFrom";
		nudTimeFrom.Size = new System.Drawing.Size(56, 23);
		nudTimeFrom.TabIndex = 182;
		label13.Location = new System.Drawing.Point(183, 19);
		label13.Name = "label13";
		label13.Size = new System.Drawing.Size(29, 16);
		label13.TabIndex = 190;
		label13.Text = "đê\u0301n";
		label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label14.AutoSize = true;
		label14.Location = new System.Drawing.Point(279, 19);
		label14.Name = "label14";
		label14.Size = new System.Drawing.Size(30, 16);
		label14.TabIndex = 189;
		label14.Text = "giây";
		label21.AutoSize = true;
		label21.Location = new System.Drawing.Point(16, 19);
		label21.Name = "label21";
		label21.Size = new System.Drawing.Size(93, 16);
		label21.TabIndex = 188;
		label21.Text = "Thơ\u0300i gian xem:";
		B612FFA9.Cursor = System.Windows.Forms.Cursors.Hand;
		B612FFA9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		B612FFA9.FormattingEnabled = true;
		B612FFA9.Location = new System.Drawing.Point(68, 237);
		B612FFA9.Name = "cbbTuyChonNoiDung";
		B612FFA9.Size = new System.Drawing.Size(170, 24);
		B612FFA9.TabIndex = 184;
		B612FFA9.SelectedIndexChanged += new System.EventHandler(B612FFA9_SelectedIndexChanged);
		EF9EAD97.Cursor = System.Windows.Forms.Cursors.Hand;
		EF9EAD97.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		EF9EAD97.Location = new System.Drawing.Point(244, 236);
		EF9EAD97.Name = "btnHuongDanNhapNoiDung";
		EF9EAD97.Size = new System.Drawing.Size(26, 26);
		EF9EAD97.TabIndex = 183;
		EF9EAD97.Text = "?";
		EF9EAD97.UseVisualStyleBackColor = true;
		EF9EAD97.Click += new System.EventHandler(E500119A);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		BackColor = System.Drawing.Color.White;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		base.Controls.Add(plComment);
		base.Controls.Add(A4025493);
		base.Controls.Add(ckbShareWall);
		base.Controls.Add(C73A863C);
		base.Controls.Add(nudTimeTo);
		base.Controls.Add(nudTimeFrom);
		base.Controls.Add(label13);
		base.Controls.Add(label14);
		base.Controls.Add(label21);
		base.Controls.Add(F9005CB8);
		base.Controls.Add(btnCancel);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Name = "ucTuongTacReel";
		base.Size = new System.Drawing.Size(340, 425);
		base.Load += new System.EventHandler(A50A0DA9);
		base.VisibleChanged += new System.EventHandler(C31B6628);
		plComment.ResumeLayout(false);
		plComment.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudTimeTo).EndInit();
		((System.ComponentModel.ISupportInitialize)nudTimeFrom).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
