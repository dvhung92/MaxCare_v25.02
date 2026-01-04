using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

public class ucContact2 : UserControl
{
	internal IContainer icontainer_0 = null;

	internal Label E090070B;

	internal Label A6A73C80;

	internal Panel C509460A;

	internal LinkLabel linkLabel1;

	internal LinkLabel F43D8203;

	internal Label label4;

	internal Label label5;

	internal Label label6;

	internal Label label11;

	internal PictureBox pictureBox2;

	internal PictureBox pictureBox1;

	internal Label label1;

	internal Label label7;

	internal Label F710438F;

	public ucContact2()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void F43D8203_Click(object sender, EventArgs e)
	{
		string text = (sender as LinkLabel).Text;
		try
		{
			Process.Start("chrome.exe", text);
		}
		catch
		{
			Process.Start(text);
		}
	}

	private void C419208D(object sender, LinkLabelLinkClickedEventArgs e)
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
		E090070B = new System.Windows.Forms.Label();
		A6A73C80 = new System.Windows.Forms.Label();
		C509460A = new System.Windows.Forms.Panel();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		F43D8203 = new System.Windows.Forms.LinkLabel();
		label4 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		label6 = new System.Windows.Forms.Label();
		F710438F = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		label1 = new System.Windows.Forms.Label();
		pictureBox2 = new System.Windows.Forms.PictureBox();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		C509460A.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		E090070B.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		E090070B.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		E090070B.ForeColor = System.Drawing.Color.Red;
		E090070B.Location = new System.Drawing.Point(214, 355);
		E090070B.Name = "label12";
		E090070B.Size = new System.Drawing.Size(489, 110);
		E090070B.TabIndex = 28;
		E090070B.Text = "Chú ý: Nghiêm cấm sử dụng phần mềm vào các mục đích xấu, vi phạm pháp luật. Nếu cố tình sẽ bị xóa khỏi hệ thống vĩnh viễn, và phải chịu hoàn toàn trách nhiệm trước pháp luật.";
		E090070B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		A6A73C80.AutoSize = true;
		A6A73C80.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		A6A73C80.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		A6A73C80.Location = new System.Drawing.Point(209, 172);
		A6A73C80.Name = "label3";
		A6A73C80.Size = new System.Drawing.Size(164, 25);
		A6A73C80.TabIndex = 27;
		A6A73C80.Text = "Hỗ trợ phần mềm:";
		C509460A.BackColor = System.Drawing.Color.WhiteSmoke;
		C509460A.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		C509460A.Controls.Add(linkLabel1);
		C509460A.Controls.Add(F43D8203);
		C509460A.Controls.Add(label4);
		C509460A.Controls.Add(label7);
		C509460A.Controls.Add(label5);
		C509460A.Controls.Add(label6);
		C509460A.Controls.Add(F710438F);
		C509460A.Controls.Add(label11);
		C509460A.Location = new System.Drawing.Point(214, 200);
		C509460A.Name = "panel2";
		C509460A.Size = new System.Drawing.Size(489, 121);
		C509460A.TabIndex = 25;
		linkLabel1.AutoSize = true;
		linkLabel1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		linkLabel1.Location = new System.Drawing.Point(94, 4);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(190, 25);
		linkLabel1.TabIndex = 9;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "https://bit.ly/43sB9Zq";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(C419208D);
		linkLabel1.Click += new System.EventHandler(F43D8203_Click);
		F43D8203.AutoSize = true;
		F43D8203.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F43D8203.Location = new System.Drawing.Point(94, 33);
		F43D8203.Name = "linkLabel2";
		F43D8203.Size = new System.Drawing.Size(190, 25);
		F43D8203.TabIndex = 9;
		F43D8203.TabStop = true;
		F43D8203.Text = "https://bit.ly/43sB9Zq";
		F43D8203.Click += new System.EventHandler(F43D8203_Click);
		label4.AutoSize = true;
		label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label4.ForeColor = System.Drawing.Color.Black;
		label4.Location = new System.Drawing.Point(3, 4);
		label4.Name = "label4";
		label4.Size = new System.Drawing.Size(83, 25);
		label4.TabIndex = 2;
		label4.Text = "Website:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.Color.Black;
		label7.Location = new System.Drawing.Point(3, 91);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(62, 25);
		label7.TabIndex = 2;
		label7.Text = "CSKH:";
		label5.AutoSize = true;
		label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label5.ForeColor = System.Drawing.Color.Black;
		label5.Location = new System.Drawing.Point(3, 64);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(77, 25);
		label5.TabIndex = 2;
		label5.Text = "Hotline:";
		label6.AutoSize = true;
		label6.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label6.ForeColor = System.Drawing.Color.Black;
		label6.Location = new System.Drawing.Point(3, 33);
		label6.Name = "label6";
		label6.Size = new System.Drawing.Size(87, 25);
		label6.TabIndex = 2;
		label6.Text = "Fanpage:";
		F710438F.AutoSize = true;
		F710438F.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F710438F.ForeColor = System.Drawing.Color.Black;
		F710438F.Location = new System.Drawing.Point(94, 91);
		F710438F.Name = "label2";
		F710438F.Size = new System.Drawing.Size(128, 25);
		F710438F.TabIndex = 2;
		F710438F.Text = "087-777-8777";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.Color.Black;
		label11.Location = new System.Drawing.Point(94, 64);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(128, 25);
		label11.TabIndex = 2;
		label11.Text = "089-999-8999";
		label1.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label1.Location = new System.Drawing.Point(33, 143);
		label1.Name = "label1";
		label1.Size = new System.Drawing.Size(653, 21);
		label1.TabIndex = 21;
		label1.Text = "PHẦN MỀM HỖ TRỢ KINH DOANH ONLINE - TỰ ĐỘNG HÓA MỌI THAO TÁC CỦA BẠN";
		label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		pictureBox2.Image = B912121A.Bitmap_8;
		pictureBox2.Location = new System.Drawing.Point(-17, 172);
		pictureBox2.Name = "pictureBox2";
		pictureBox2.Size = new System.Drawing.Size(229, 293);
		pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox2.TabIndex = 23;
		pictureBox2.TabStop = false;
		pictureBox1.Image = B912121A.Bitmap_9;
		pictureBox1.Location = new System.Drawing.Point(66, 3);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(620, 130);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		pictureBox1.TabIndex = 22;
		pictureBox1.TabStop = false;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.Controls.Add(E090070B);
		base.Controls.Add(A6A73C80);
		base.Controls.Add(C509460A);
		base.Controls.Add(pictureBox2);
		base.Controls.Add(pictureBox1);
		base.Controls.Add(label1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucContact2";
		base.Size = new System.Drawing.Size(714, 470);
		C509460A.ResumeLayout(false);
		C509460A.PerformLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
