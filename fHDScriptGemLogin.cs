using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Bunifu.Framework.UI;
using Newtonsoft.Json.Linq;

public class fHDScriptGemLogin : Form
{
	internal GClass8 D99F03BB;

	internal string string_0;

	internal string BE1ADEAC;

	internal string CE08A6B7;

	internal int int_0;

	internal static bool bool_0;

	internal Dictionary<string, JObject> E91130A3 = new Dictionary<string, JObject>();

	internal string string_1 = "";

	internal IContainer CF8CE231 = null;

	internal BunifuDragControl bunifuDragControl_0;

	internal BunifuDragControl F41BD328;

	internal Panel panel1;

	internal TextBox txtTenHanhDong;

	internal Label B7189315;

	internal Button btnCancel;

	internal Button btnAdd;

	internal BunifuCards B285B400;

	internal Panel pnlHeader;

	internal Button button1;

	internal PictureBox pictureBox1;

	internal BunifuCustomLabel B731851B;

	internal ComboBox A0AA93AE;

	internal Label B125AA97;

	internal Button btnReload;

	internal FlowLayoutPanel flowLayoutPanel;

	internal NumericUpDown nudScriptTimeout;

	internal Label label2;

	internal Label label3;

	internal NumericUpDown nudWidthChrome;

	internal NumericUpDown nudHeighChrome;

	internal Label label35;

	internal Label label5;

	public fHDScriptGemLogin(string string_2, int int_1 = 0, string string_3 = "")
	{
		InitializeComponent();
		bool_0 = false;
		string_0 = string_2;
		CE08A6B7 = string_3;
		int_0 = int_1;
		string text = base.Name.Substring(1);
		string text2 = "Script GemLogin";
		Class144.smethod_6(text, text2);
		string text3 = "";
		switch (int_1)
		{
		case 0:
		{
			DataTable dataTable2 = Class144.B6210A2D("", text);
			BE1ADEAC = dataTable2.Rows[0]["Id_TuongTac"].ToString();
			txtTenHanhDong.Text = GClass18.EB2AF72C(dataTable2.Rows[0]["MoTa"].ToString());
			break;
		}
		case 1:
		{
			DataTable dataTable = Class144.D0BE6D3D(string_3);
			text3 = dataTable.Rows[0]["CauHinh"].ToString();
			btnAdd.Text = GClass18.EB2AF72C("Câ\u0323p nhâ\u0323t");
			txtTenHanhDong.Text = dataTable.Rows[0]["TenHanhDong"].ToString();
			break;
		}
		}
		D99F03BB = new GClass8(text3, bool_0: true);
		GClass18.smethod_3(this);
	}

	private void fHDScriptGemLogin_Load(object sender, EventArgs e)
	{
		try
		{
			nudWidthChrome.Value = D99F03BB.method_4("nudWidthChrome", 500);
			nudHeighChrome.Value = D99F03BB.method_4("nudHeighChrome", 700);
			nudScriptTimeout.Value = D99F03BB.method_4("nudScriptTimeout", 600);
			A0AA93AE.Enabled = int_0 == 0;
			btnReload.Enabled = int_0 == 0;
			F79B812D();
			if (A0AA93AE.Items.Count == 0)
			{
				return;
			}
			string text = D99F03BB.method_1("cbbScripts");
			if (!E91130A3.ContainsKey(text))
			{
				text = E91130A3.First().Key;
			}
			A0AA93AE.SelectedValue = text;
			if (int_0 == 0)
			{
				txtTenHanhDong.Text = A0AA93AE.Text;
				return;
			}
			foreach (Panel control in flowLayoutPanel.Controls)
			{
				GControl0 gControl = control.Controls[0] as GControl0;
				gControl.vmethod_1(D99F03BB.method_1(gControl.B33A272B()));
			}
		}
		catch
		{
		}
	}

	private void E2BACB27(object sender, EventArgs e)
	{
		Close();
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		string text = txtTenHanhDong.Text.Trim();
		if (text == "")
		{
			GClass24.A83252B5("Vui lo\u0300ng nhâ\u0323p tên ha\u0300nh đô\u0323ng!", 3);
			return;
		}
		JObject jObject = new JObject();
		jObject["nudWidthChrome"] = (JToken)Convert.ToInt32(nudWidthChrome.Value);
		jObject["nudHeighChrome"] = (JToken)Convert.ToInt32(nudHeighChrome.Value);
		jObject["nudScriptTimeout"] = (JToken)Convert.ToInt32(nudScriptTimeout.Value);
		jObject["cbbScripts"] = (JToken)A0AA93AE.SelectedValue.ToString();
		foreach (Panel control in flowLayoutPanel.Controls)
		{
			GControl0 gControl = control.Controls[0] as GControl0;
			if (gControl.B33A272B() != "")
			{
				jObject[gControl.B33A272B()] = JToken.FromObject(gControl.ABB76E97());
			}
		}
		string text2 = jObject.ToString();
		if (int_0 == 0)
		{
			if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n thêm ha\u0300nh đô\u0323ng mơ\u0301i?") == DialogResult.Yes)
			{
				if (Class144.smethod_9(string_0, text, BE1ADEAC, text2))
				{
					bool_0 = true;
					Close();
				}
				else
				{
					GClass24.A83252B5("Thêm thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
				}
			}
		}
		else if (GClass24.smethod_0("Ba\u0323n co\u0301 muô\u0301n câ\u0323p nhâ\u0323t ha\u0300nh đô\u0323ng?") == DialogResult.Yes)
		{
			if (Class144.smethod_11(CE08A6B7, text, text2))
			{
				bool_0 = true;
				Close();
			}
			else
			{
				GClass24.A83252B5("Câ\u0323p nhâ\u0323t thâ\u0301t ba\u0323i, vui lo\u0300ng thư\u0309 la\u0323i sau!", 2);
			}
		}
	}

	private void CD25CE1E(object sender, EventArgs e)
	{
		Close();
	}

	private void panel1_Paint(object sender, PaintEventArgs e)
	{
		if (panel1.BorderStyle == BorderStyle.FixedSingle)
		{
			int num = 1;
			int num2 = 0;
			using Pen pen = new Pen(Color.DarkViolet, 1f);
			e.Graphics.DrawRectangle(pen, new Rectangle(num2, num2, panel1.ClientSize.Width - num, panel1.ClientSize.Height - num));
		}
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
	}

	private void btnReload_Click(object sender, EventArgs e)
	{
		F79B812D();
	}

	private void F79B812D()
	{
		try
		{
			string text = (A0AA93AE.SelectedValue ?? "").ToString();
			A0AA93AE.SelectedValueChanged -= A0AA93AE_SelectedValueChanged;
			E91130A3.Clear();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text2 = new GClass0().method_1("http://localhost:1010/api/scripts");
			if (text2 == "")
			{
				GClass24.A83252B5("Không thể kết nối đến GemLogin", 2);
				return;
			}
			JObject jObject = JObject.Parse(text2);
			foreach (JToken item in (IEnumerable<JToken>)(jObject["data"]!))
			{
				string key = item["id"]!.ToString();
				string value = item["name"]!.ToString();
				dictionary.Add(key, value);
				E91130A3.Add(key, (JObject)item);
			}
			GClass6.smethod_22(A0AA93AE, dictionary);
			if (E91130A3.ContainsKey(text))
			{
				A0AA93AE.SelectedValue = text;
			}
			else
			{
				A0AA93AE.SelectedIndex = -1;
			}
			A0AA93AE.SelectedValueChanged += A0AA93AE_SelectedValueChanged;
		}
		catch (Exception)
		{
		}
	}

	private void A0AA93AE_SelectedValueChanged(object sender, EventArgs e)
	{
		if (A0AA93AE.SelectedValue == null || A0AA93AE.SelectedValue.ToString() == string_1)
		{
			return;
		}
		string_1 = A0AA93AE.SelectedValue.ToString();
		try
		{
			if (int_0 == 0)
			{
				txtTenHanhDong.Text = A0AA93AE.Text;
			}
			JArray jArray = E91130A3[A0AA93AE.SelectedValue.ToString()]["parameters"] as JArray;
			flowLayoutPanel.Controls.Clear();
			foreach (JObject item in jArray)
			{
				CFAD6EB6(item);
			}
		}
		catch (Exception)
		{
		}
	}

	private void CFAD6EB6(JObject jobject_0)
	{
		try
		{
			string text = jobject_0["type"]!.ToString();
			string d5AB5E = jobject_0["name"]!.ToString();
			string a93CB = jobject_0["label"]!.ToString();
			string eAA819BB = jobject_0["defaultValue"]!.ToString();
			string text2 = jobject_0["description"]!.ToString();
			Convert.ToBoolean(jobject_0["required"]);
			int num = -1;
			GControl0 gControl = null;
			switch (text)
			{
			case "checkbox":
				gControl = new ucInputCheckbox();
				break;
			case "filepath":
				gControl = new ucInputFilePath();
				break;
			case "number":
				gControl = new ucInputNumber();
				break;
			case "json":
				gControl = new ucInputJson();
				break;
			case "string":
				gControl = new AE0A3912();
				break;
			}
			gControl.FF38628F(d5AB5E);
			gControl.vmethod_0(a93CB);
			gControl.C70D3C39(eAA819BB);
			gControl.AF387610(text2);
			Point pt = new Point(gControl.Size.Width + 2, gControl.Size.Height);
			Panel panel = new Panel();
			panel.Controls.Add(gControl);
			panel.BorderStyle = BorderStyle.FixedSingle;
			panel.Size = new Size(pt);
			flowLayoutPanel.Controls.Add(panel);
			if (num > -1)
			{
				flowLayoutPanel.Controls.SetChildIndex(panel, num);
			}
		}
		catch (Exception)
		{
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && CF8CE231 != null)
		{
			CF8CE231.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void InitializeComponent()
	{
		CF8CE231 = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fHDScriptGemLogin));
		bunifuDragControl_0 = new Bunifu.Framework.UI.BunifuDragControl(CF8CE231);
		B731851B = new Bunifu.Framework.UI.BunifuCustomLabel();
		F41BD328 = new Bunifu.Framework.UI.BunifuDragControl(CF8CE231);
		pnlHeader = new System.Windows.Forms.Panel();
		button1 = new System.Windows.Forms.Button();
		pictureBox1 = new System.Windows.Forms.PictureBox();
		panel1 = new System.Windows.Forms.Panel();
		flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
		nudScriptTimeout = new System.Windows.Forms.NumericUpDown();
		btnReload = new System.Windows.Forms.Button();
		A0AA93AE = new System.Windows.Forms.ComboBox();
		txtTenHanhDong = new System.Windows.Forms.TextBox();
		label3 = new System.Windows.Forms.Label();
		label2 = new System.Windows.Forms.Label();
		B125AA97 = new System.Windows.Forms.Label();
		B7189315 = new System.Windows.Forms.Label();
		btnCancel = new System.Windows.Forms.Button();
		btnAdd = new System.Windows.Forms.Button();
		B285B400 = new Bunifu.Framework.UI.BunifuCards();
		nudWidthChrome = new System.Windows.Forms.NumericUpDown();
		nudHeighChrome = new System.Windows.Forms.NumericUpDown();
		label35 = new System.Windows.Forms.Label();
		label5 = new System.Windows.Forms.Label();
		pnlHeader.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
		panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudScriptTimeout).BeginInit();
		B285B400.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).BeginInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).BeginInit();
		SuspendLayout();
		bunifuDragControl_0.Fixed = true;
		bunifuDragControl_0.Horizontal = true;
		bunifuDragControl_0.TargetControl = B731851B;
		bunifuDragControl_0.Vertical = true;
		B731851B.BackColor = System.Drawing.Color.Transparent;
		B731851B.Cursor = System.Windows.Forms.Cursors.SizeAll;
		B731851B.Dock = System.Windows.Forms.DockStyle.Fill;
		B731851B.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		B731851B.ForeColor = System.Drawing.Color.Black;
		B731851B.Location = new System.Drawing.Point(0, 0);
		B731851B.Name = "bunifuCustomLabel1";
		B731851B.Size = new System.Drawing.Size(554, 31);
		B731851B.TabIndex = 12;
		B731851B.Text = "Cấu hình Script GemLogin";
		B731851B.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		F41BD328.Fixed = true;
		F41BD328.Horizontal = true;
		F41BD328.TargetControl = pnlHeader;
		F41BD328.Vertical = true;
		pnlHeader.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		pnlHeader.BackColor = System.Drawing.Color.White;
		pnlHeader.Controls.Add(button1);
		pnlHeader.Controls.Add(pictureBox1);
		pnlHeader.Controls.Add(B731851B);
		pnlHeader.Cursor = System.Windows.Forms.Cursors.SizeAll;
		pnlHeader.Location = new System.Drawing.Point(0, 3);
		pnlHeader.Name = "pnlHeader";
		pnlHeader.Size = new System.Drawing.Size(554, 31);
		pnlHeader.TabIndex = 9;
		button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		button1.Cursor = System.Windows.Forms.Cursors.Hand;
		button1.FlatAppearance.BorderSize = 0;
		button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		button1.ForeColor = System.Drawing.Color.White;
		button1.Image = (System.Drawing.Image)resources.GetObject("button1.Image");
		button1.Location = new System.Drawing.Point(523, 1);
		button1.Name = "button1";
		button1.Size = new System.Drawing.Size(30, 30);
		button1.TabIndex = 77;
		button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		button1.UseVisualStyleBackColor = true;
		button1.Click += new System.EventHandler(E2BACB27);
		pictureBox1.Cursor = System.Windows.Forms.Cursors.Default;
		pictureBox1.Image = B912121A.D7043492;
		pictureBox1.Location = new System.Drawing.Point(3, 2);
		pictureBox1.Name = "pictureBox1";
		pictureBox1.Size = new System.Drawing.Size(34, 27);
		pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		pictureBox1.TabIndex = 76;
		pictureBox1.TabStop = false;
		pictureBox1.Click += new System.EventHandler(pictureBox1_Click);
		panel1.BackColor = System.Drawing.Color.White;
		panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		panel1.Controls.Add(nudWidthChrome);
		panel1.Controls.Add(nudHeighChrome);
		panel1.Controls.Add(label35);
		panel1.Controls.Add(flowLayoutPanel);
		panel1.Controls.Add(nudScriptTimeout);
		panel1.Controls.Add(btnReload);
		panel1.Controls.Add(A0AA93AE);
		panel1.Controls.Add(txtTenHanhDong);
		panel1.Controls.Add(label3);
		panel1.Controls.Add(label5);
		panel1.Controls.Add(label2);
		panel1.Controls.Add(B125AA97);
		panel1.Controls.Add(B7189315);
		panel1.Controls.Add(btnCancel);
		panel1.Controls.Add(btnAdd);
		panel1.Controls.Add(B285B400);
		panel1.Cursor = System.Windows.Forms.Cursors.Arrow;
		panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		panel1.Location = new System.Drawing.Point(0, 0);
		panel1.Name = "panel1";
		panel1.Size = new System.Drawing.Size(557, 591);
		panel1.TabIndex = 0;
		panel1.Paint += new System.Windows.Forms.PaintEventHandler(panel1_Paint);
		flowLayoutPanel.AutoScroll = true;
		flowLayoutPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
		flowLayoutPanel.Location = new System.Drawing.Point(147, 169);
		flowLayoutPanel.Name = "flowLayoutPanel";
		flowLayoutPanel.Size = new System.Drawing.Size(375, 363);
		flowLayoutPanel.TabIndex = 26;
		flowLayoutPanel.WrapContents = false;
		nudScriptTimeout.Location = new System.Drawing.Point(150, 111);
		nudScriptTimeout.Maximum = new decimal(new int[4] { 99999999, 0, 0, 0 });
		nudScriptTimeout.Minimum = new decimal(new int[4] { 60, 0, 0, 0 });
		nudScriptTimeout.Name = "nudScriptTimeout";
		nudScriptTimeout.Size = new System.Drawing.Size(352, 23);
		nudScriptTimeout.TabIndex = 35;
		nudScriptTimeout.Value = new decimal(new int[4] { 60, 0, 0, 0 });
		btnReload.Cursor = System.Windows.Forms.Cursors.Hand;
		btnReload.Location = new System.Drawing.Point(443, 80);
		btnReload.Name = "btnReload";
		btnReload.Size = new System.Drawing.Size(60, 26);
		btnReload.TabIndex = 33;
		btnReload.Text = "Reload";
		btnReload.UseVisualStyleBackColor = true;
		btnReload.Click += new System.EventHandler(btnReload_Click);
		A0AA93AE.Cursor = System.Windows.Forms.Cursors.Hand;
		A0AA93AE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		A0AA93AE.DropDownWidth = 350;
		A0AA93AE.FormattingEnabled = true;
		A0AA93AE.Location = new System.Drawing.Point(150, 81);
		A0AA93AE.Name = "cbbScripts";
		A0AA93AE.Size = new System.Drawing.Size(287, 24);
		A0AA93AE.TabIndex = 1;
		txtTenHanhDong.Location = new System.Drawing.Point(150, 52);
		txtTenHanhDong.Name = "txtTenHanhDong";
		txtTenHanhDong.Size = new System.Drawing.Size(352, 23);
		txtTenHanhDong.TabIndex = 0;
		label3.AutoSize = true;
		label3.Location = new System.Drawing.Point(30, 169);
		label3.Name = "label3";
		label3.Size = new System.Drawing.Size(92, 16);
		label3.TabIndex = 32;
		label3.Text = "Câ\u0301u hi\u0300nh cha\u0323y:";
		label2.AutoSize = true;
		label2.Location = new System.Drawing.Point(30, 113);
		label2.Name = "label2";
		label2.Size = new System.Drawing.Size(79, 16);
		label2.TabIndex = 32;
		label2.Text = "Timeout (s):";
		B125AA97.AutoSize = true;
		B125AA97.Location = new System.Drawing.Point(30, 84);
		B125AA97.Name = "label4";
		B125AA97.Size = new System.Drawing.Size(76, 16);
		B125AA97.TabIndex = 32;
		B125AA97.Text = "Cho\u0323n script:";
		B7189315.AutoSize = true;
		B7189315.Location = new System.Drawing.Point(30, 55);
		B7189315.Name = "label1";
		B7189315.Size = new System.Drawing.Size(98, 16);
		B7189315.TabIndex = 31;
		B7189315.Text = "Tên ha\u0300nh đô\u0323ng:";
		btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnCancel.BackColor = System.Drawing.Color.Maroon;
		btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
		btnCancel.FlatAppearance.BorderSize = 0;
		btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnCancel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnCancel.ForeColor = System.Drawing.Color.White;
		btnCancel.Location = new System.Drawing.Point(286, 548);
		btnCancel.Name = "btnCancel";
		btnCancel.Size = new System.Drawing.Size(92, 29);
		btnCancel.TabIndex = 10;
		btnCancel.Text = "Đóng";
		btnCancel.UseVisualStyleBackColor = false;
		btnCancel.Click += new System.EventHandler(CD25CE1E);
		btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		btnAdd.BackColor = System.Drawing.Color.FromArgb(53, 120, 229);
		btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
		btnAdd.FlatAppearance.BorderSize = 0;
		btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		btnAdd.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		btnAdd.ForeColor = System.Drawing.Color.White;
		btnAdd.Location = new System.Drawing.Point(179, 548);
		btnAdd.Name = "btnAdd";
		btnAdd.Size = new System.Drawing.Size(92, 29);
		btnAdd.TabIndex = 9;
		btnAdd.Text = "Thêm";
		btnAdd.UseVisualStyleBackColor = false;
		btnAdd.Click += new System.EventHandler(btnAdd_Click);
		B285B400.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		B285B400.BackColor = System.Drawing.Color.White;
		B285B400.BorderRadius = 0;
		B285B400.BottomSahddow = true;
		B285B400.color = System.Drawing.Color.DarkViolet;
		B285B400.Controls.Add(pnlHeader);
		B285B400.LeftSahddow = false;
		B285B400.Location = new System.Drawing.Point(1, 0);
		B285B400.Name = "bunifuCards1";
		B285B400.RightSahddow = true;
		B285B400.ShadowDepth = 20;
		B285B400.Size = new System.Drawing.Size(554, 37);
		B285B400.TabIndex = 28;
		nudWidthChrome.Location = new System.Drawing.Point(150, 140);
		nudWidthChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudWidthChrome.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudWidthChrome.Name = "nudWidthChrome";
		nudWidthChrome.Size = new System.Drawing.Size(43, 23);
		nudWidthChrome.TabIndex = 154;
		nudWidthChrome.Value = new decimal(new int[4] { 320, 0, 0, 0 });
		nudHeighChrome.Location = new System.Drawing.Point(215, 140);
		nudHeighChrome.Maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		nudHeighChrome.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		nudHeighChrome.Name = "nudHeighChrome";
		nudHeighChrome.Size = new System.Drawing.Size(43, 23);
		nudHeighChrome.TabIndex = 153;
		nudHeighChrome.Value = new decimal(new int[4] { 480, 0, 0, 0 });
		label35.AutoSize = true;
		label35.Font = new System.Drawing.Font("Tahoma", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		label35.Location = new System.Drawing.Point(193, 140);
		label35.Name = "label35";
		label35.Size = new System.Drawing.Size(23, 23);
		label35.TabIndex = 152;
		label35.Text = "X";
		label5.AutoSize = true;
		label5.Location = new System.Drawing.Point(30, 142);
		label5.Name = "label5";
		label5.Size = new System.Drawing.Size(118, 16);
		label5.TabIndex = 32;
		label5.Text = "Ki\u0301ch thươ\u0301c chrome:";
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		base.ClientSize = new System.Drawing.Size(557, 591);
		base.Controls.Add(panel1);
		Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "fHDScriptGemLogin";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Cấu hình tương tác";
		base.Load += new System.EventHandler(fHDScriptGemLogin_Load);
		pnlHeader.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
		panel1.ResumeLayout(false);
		panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)nudScriptTimeout).EndInit();
		B285B400.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)nudWidthChrome).EndInit();
		((System.ComponentModel.ISupportInitialize)nudHeighChrome).EndInit();
		ResumeLayout(false);
	}
}
