using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class ucContact : UserControl
{
	internal IContainer FBBDE43F = null;

	internal Label D73D3125;

	internal Label label3;

	internal Panel panel2;

	internal LinkLabel linkLabel1;

	internal LinkLabel linkLabel2;

	internal Label AC139299;

	internal Label label11;

	internal PictureBox pictureBox2;

	internal PictureBox pictureBox1;

	internal Label E30EBA93;

	internal Label label9;

	internal Label label7;

	internal Label label8;

	internal Label F400BAA7;

	internal PictureBox E7A1341D;

	public ucContact()
	{
		InitializeComponent();
		GClass18.smethod_3(this);
	}

	private void A50A0524(object sender, EventArgs e)
	{
		string f9AA = (sender as LinkLabel).Text;
		GClass6.FE8B6798(f9AA);
	}

	private void A70C8336(object sender, LinkLabelLinkClickedEventArgs e)
	{
	}

	private void E71817A4(object sender, LinkLabelLinkClickedEventArgs e)
	{
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && FBBDE43F != null)
		{
			FBBDE43F.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucContact));
		D73D3125 = new System.Windows.Forms.Label();
		label3 = new System.Windows.Forms.Label();
		panel2 = new System.Windows.Forms.Panel();
		linkLabel1 = new System.Windows.Forms.LinkLabel();
		linkLabel2 = new System.Windows.Forms.LinkLabel();
		label9 = new System.Windows.Forms.Label();
		label7 = new System.Windows.Forms.Label();
		AC139299 = new System.Windows.Forms.Label();
		label8 = new System.Windows.Forms.Label();
		F400BAA7 = new System.Windows.Forms.Label();
		label11 = new System.Windows.Forms.Label();
		E30EBA93 = new System.Windows.Forms.Label();
		E7A1341D = new System.Windows.Forms.PictureBox();
		pictureBox2 = new System.Windows.Forms.PictureBox();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)E7A1341D).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		SuspendLayout();
		D73D3125.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		D73D3125.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		D73D3125.ForeColor = System.Drawing.Color.Red;
		D73D3125.Location = new System.Drawing.Point(214, 355);
		D73D3125.Name = "label12";
		D73D3125.Size = new System.Drawing.Size(489, 110);
		D73D3125.TabIndex = 28;
		D73D3125.Text = "Chú ý: Nghiêm cấm sử dụng phần mềm vào các mục đích xấu, vi phạm pháp luật. Nếu cố tình sẽ bị xóa khỏi hệ thống vĩnh viễn, và phải chịu hoàn toàn trách nhiệm trước pháp luật.";
		D73D3125.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		label3.AutoSize = true;
		label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label3.ForeColor = System.Drawing.Color.FromArgb(192, 64, 0);
		label3.Location = new System.Drawing.Point(209, 172);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(164, 25);
		label3.TabIndex = 27;
		label3.Text = "Hỗ trợ phần mềm:";
		panel2.BackColor = System.Drawing.Color.WhiteSmoke;
		panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel2.Controls.Add(E7A1341D);
		panel2.Controls.Add(linkLabel1);
		panel2.Controls.Add(linkLabel2);
		panel2.Controls.Add(label9);
		panel2.Controls.Add(label7);
		panel2.Controls.Add(AC139299);
		panel2.Controls.Add(label8);
		panel2.Controls.Add(F400BAA7);
		panel2.Controls.Add(label11);
		panel2.Location = new System.Drawing.Point(214, 198);
		panel2.Name = "panel2";
		panel2.Size = new System.Drawing.Size(489, 147);
		panel2.TabIndex = 25;
		linkLabel1.AutoSize = true;
		linkLabel1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		linkLabel1.Location = new System.Drawing.Point(3, 7);
		linkLabel1.Name = "linkLabel1";
		linkLabel1.Size = new System.Drawing.Size(207, 25);
		linkLabel1.TabIndex = 9;
		linkLabel1.TabStop = true;
		linkLabel1.Text = "https://minsoftware.vn/";
		linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(E71817A4);
		linkLabel1.Click += new System.EventHandler(A50A0524);
		linkLabel2.AutoSize = true;
		linkLabel2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		linkLabel2.Location = new System.Drawing.Point(3, 36);
		linkLabel2.Name = "linkLabel2";
		linkLabel2.Size = new System.Drawing.Size(310, 25);
		linkLabel2.TabIndex = 9;
		linkLabel2.TabStop = true;
		linkLabel2.Text = "https://fb.com/MINSoftwareofficial/";
		linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(A70C8336);
		linkLabel2.Click += new System.EventHandler(A50A0524);
		label9.AutoSize = true;
		label9.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label9.ForeColor = System.Drawing.Color.Black;
		label9.Location = new System.Drawing.Point(3, 118);
		label9.Name = "label9";
		label9.Size = new System.Drawing.Size(95, 25);
		label9.TabIndex = 2;
		label9.Text = "Khiếu nại:";
		label7.AutoSize = true;
		label7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label7.ForeColor = System.Drawing.Color.Black;
		label7.Location = new System.Drawing.Point(3, 91);
		label7.Name = "label7";
		label7.Size = new System.Drawing.Size(62, 25);
		label7.TabIndex = 2;
		label7.Text = "CSKH:";
		AC139299.AutoSize = true;
		AC139299.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		AC139299.ForeColor = System.Drawing.Color.Black;
		AC139299.Location = new System.Drawing.Point(3, 64);
		AC139299.Name = "label5";
		AC139299.Size = new System.Drawing.Size(77, 25);
		AC139299.TabIndex = 2;
		AC139299.Text = "Hotline:";
		label8.AutoSize = true;
		label8.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label8.ForeColor = System.Drawing.Color.Black;
		label8.Location = new System.Drawing.Point(94, 118);
		label8.Name = "label8";
		label8.Size = new System.Drawing.Size(120, 25);
		label8.TabIndex = 2;
		label8.Text = "0353.686.355";
		F400BAA7.AutoSize = true;
		F400BAA7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		F400BAA7.ForeColor = System.Drawing.Color.Black;
		F400BAA7.Location = new System.Drawing.Point(94, 91);
		F400BAA7.Name = "label2";
		F400BAA7.Size = new System.Drawing.Size(120, 25);
		F400BAA7.TabIndex = 2;
		F400BAA7.Text = "0966.260.829";
		label11.AutoSize = true;
		label11.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		label11.ForeColor = System.Drawing.Color.Black;
		label11.Location = new System.Drawing.Point(94, 64);
		label11.Name = "label11";
		label11.Size = new System.Drawing.Size(120, 25);
		label11.TabIndex = 2;
		label11.Text = "0969.078.803";
		E30EBA93.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		E30EBA93.Location = new System.Drawing.Point(33, 143);
		E30EBA93.Name = "label1";
		E30EBA93.Size = new System.Drawing.Size(653, 21);
		E30EBA93.TabIndex = 21;
		E30EBA93.Text = "PHẦN MỀM HỖ TRỢ KINH DOANH ONLINE - TỰ ĐỘNG HÓA MỌI THAO TÁC CỦA BẠN";
		E30EBA93.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		E7A1341D.Image = B912121A.Bitmap_3;
		E7A1341D.Location = new System.Drawing.Point(340, -3);
		E7A1341D.Name = "pictureBox3";
		E7A1341D.Size = new System.Drawing.Size(150, 150);
		E7A1341D.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		E7A1341D.TabIndex = 11;
		E7A1341D.TabStop = false;
		pictureBox2.Image = B912121A.Bitmap_4;
		pictureBox2.Location = new System.Drawing.Point(-17, 172);
		pictureBox2.Name = "pictureBox2";
		pictureBox2.Size = new System.Drawing.Size(229, 293);
		pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox2.TabIndex = 23;
		pictureBox2.TabStop = false;
		pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		pictureBox1.Location = new System.Drawing.Point(66, 3);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(620, 130);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		pictureBox1.TabIndex = 22;
		pictureBox1.TabStop = false;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.Controls.Add(D73D3125);
		base.Controls.Add(label3);
		base.Controls.Add(panel2);
		base.Controls.Add(pictureBox2);
		base.Controls.Add(pictureBox1);
		base.Controls.Add(E30EBA93);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Margin = new System.Windows.Forms.Padding(4);
		base.Name = "ucContact";
		base.Size = new System.Drawing.Size(714, 470);
		panel2.ResumeLayout(false);
		panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)E7A1341D).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		ResumeLayout(false);
		PerformLayout();
	}
}
