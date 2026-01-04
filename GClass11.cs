using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GClass11 : CheckBox
{
	internal Color color_0 = Color.MediumSlateBlue;

	internal Color color_1 = Color.WhiteSmoke;

	internal Color color_2 = Color.Gray;

	internal Color B3920C88 = Color.Gainsboro;

	internal bool bool_0 = true;

	internal IContainer icontainer_0 = null;

	public Color Color_0
	{
		get
		{
			return color_0;
		}
		set
		{
			color_0 = value;
			Invalidate();
		}
	}

	public Color Color_1
	{
		get
		{
			return color_1;
		}
		set
		{
			color_1 = value;
			Invalidate();
		}
	}

	public Color D93ADCB1
	{
		get
		{
			return color_2;
		}
		set
		{
			color_2 = value;
			Invalidate();
		}
	}

	public Color Color_2
	{
		get
		{
			return B3920C88;
		}
		set
		{
			B3920C88 = value;
			Invalidate();
		}
	}

	[Browsable(false)]
	public override string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
		}
	}

	[DefaultValue(true)]
	public bool Boolean_0
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
			Invalidate();
		}
	}

	public GClass11()
	{
		MinimumSize = new Size(45, 22);
	}

	private GraphicsPath BD04F629()
	{
		int num = base.Height - 1;
		Rectangle rect = new Rectangle(0, 0, num, num);
		Rectangle rect2 = new Rectangle(base.Width - num - 2, 0, num, num);
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.StartFigure();
		graphicsPath.AddArc(rect, 90f, 180f);
		graphicsPath.AddArc(rect2, 270f, 180f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	protected override void OnPaint(PaintEventArgs DD2F972B)
	{
		int num = base.Height - 5;
		DD2F972B.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
		DD2F972B.Graphics.Clear(base.Parent.BackColor);
		if (base.Checked)
		{
			if (bool_0)
			{
				DD2F972B.Graphics.FillPath(new SolidBrush(color_0), BD04F629());
			}
			else
			{
				DD2F972B.Graphics.DrawPath(new Pen(color_0, 2f), BD04F629());
			}
			DD2F972B.Graphics.FillEllipse(new SolidBrush(color_1), new Rectangle(base.Width - base.Height + 1, 2, num, num));
		}
		else
		{
			if (bool_0)
			{
				DD2F972B.Graphics.FillPath(new SolidBrush(color_2), BD04F629());
			}
			else
			{
				DD2F972B.Graphics.DrawPath(new Pen(color_2, 2f), BD04F629());
			}
			DD2F972B.Graphics.FillEllipse(new SolidBrush(B3920C88), new Rectangle(2, 2, num, num));
		}
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void method_0()
	{
		icontainer_0 = new Container();
	}
}
