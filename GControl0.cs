using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

public class GControl0 : UserControl
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string DABB1804 = "";

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string E9291222 = "Nha\u0303n";

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal object object_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_0 = "";

	internal IContainer icontainer_0 = null;

	private string String_0
	{
		[CompilerGenerated]
		get
		{
			return DABB1804;
		}
		[CompilerGenerated]
		set
		{
			DABB1804 = value;
		}
	}

	private string String_1
	{
		[CompilerGenerated]
		get
		{
			return E9291222;
		}
		[CompilerGenerated]
		set
		{
			E9291222 = value;
		}
	}

	private object A515D697
	{
		[CompilerGenerated]
		get
		{
			return object_0;
		}
		[CompilerGenerated]
		set
		{
			object_0 = value;
		}
	}

	private string DA8AB226
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public GControl0()
	{
		B524EEA0();
	}

	public virtual void vmethod_0(string A93CB528)
	{
		String_1 = A93CB528;
	}

	public virtual void FF38628F(string D5AB5E88)
	{
		String_0 = D5AB5E88;
	}

	public virtual void C70D3C39(object EAA819BB)
	{
		A515D697 = EAA819BB;
	}

	public virtual void vmethod_1(object AB1E9786)
	{
	}

	public void AF387610(string string_1)
	{
		DA8AB226 = string_1;
	}

	public string method_0()
	{
		return String_1;
	}

	public string B33A272B()
	{
		return String_0;
	}

	public object method_1()
	{
		if (A515D697 == null)
		{
			return "";
		}
		if (A515D697 is string)
		{
			return (string)A515D697;
		}
		if (A515D697 is bool)
		{
			return (bool)A515D697;
		}
		if (A515D697 is int)
		{
			return (int)A515D697;
		}
		return A515D697;
	}

	public virtual string vmethod_2()
	{
		return DA8AB226;
	}

	public virtual string vmethod_3()
	{
		return "";
	}

	public virtual object ABB76E97()
	{
		return null;
	}

	public virtual string vmethod_4()
	{
		return "";
	}

	protected override void Dispose(bool A1342C8A)
	{
		if (A1342C8A && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(A1342C8A);
	}

	private void B524EEA0()
	{
		icontainer_0 = new Container();
		base.AutoScaleMode = AutoScaleMode.Font;
	}
}
