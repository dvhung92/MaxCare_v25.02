using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GClass12 : Button
{
	internal int int_0 = 30;

	public GClass12()
	{
		BackColor = Color.OrangeRed;
		base.FlatStyle = FlatStyle.Flat;
		base.FlatAppearance.BorderColor = Color.Black;
		base.FlatAppearance.BorderSize = 1;
		base.Width = 140;
		base.Height = 45;
	}

	private GraphicsPath method_0(RectangleF rectangleF_0, int int_1)
	{
		float num = (float)int_1 / 2f;
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(rectangleF_0.X, rectangleF_0.Y, int_1, int_1, 180f, 90f);
		graphicsPath.AddLine(rectangleF_0.X + num, rectangleF_0.Y, rectangleF_0.Width - num, rectangleF_0.Y);
		graphicsPath.AddArc(rectangleF_0.X + rectangleF_0.Width - (float)int_1, rectangleF_0.Y, int_1, int_1, 270f, 90f);
		graphicsPath.AddLine(rectangleF_0.Width, rectangleF_0.Y + num, rectangleF_0.Width, rectangleF_0.Height - num);
		graphicsPath.AddArc(rectangleF_0.X + rectangleF_0.Width - (float)int_1, rectangleF_0.Y + rectangleF_0.Height - (float)int_1, int_1, int_1, 0f, 90f);
		graphicsPath.AddLine(rectangleF_0.Width - num, rectangleF_0.Height, rectangleF_0.X + num, rectangleF_0.Height);
		graphicsPath.AddArc(rectangleF_0.X, rectangleF_0.Y + rectangleF_0.Height - (float)int_1, int_1, int_1, 90f, 90f);
		graphicsPath.AddLine(rectangleF_0.X, rectangleF_0.Height - num, rectangleF_0.X, rectangleF_0.Y + num);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void OnPaint(PaintEventArgs DD2F972B)
	{
		base.OnPaint(DD2F972B);
		RectangleF rectangleF_ = new RectangleF(0f, 0f, base.Width, base.Height);
		using GraphicsPath path = method_0(rectangleF_, int_0);
		base.Region = new Region(path);
		using Pen pen = new Pen(Color.CadetBlue, 1.75f);
		pen.Alignment = PenAlignment.Inset;
		DD2F972B.Graphics.DrawPath(pen, path);
	}
}
