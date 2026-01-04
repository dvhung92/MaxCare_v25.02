using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

public class D49647B7
{
	[CompilerGenerated]
	private sealed class BBA90DA4
	{
		internal D49647B7 CE21E41B;

		internal int int_0;

		internal void E71028B3()
		{
			try
			{
				while (Environment.TickCount - CE21E41B.D80DDE99 < int_0 * 1000 && CE21E41B.Thread_0.IsAlive)
				{
					Thread.Sleep(1000);
				}
				CE21E41B.Thread_0.Abort();
				while (CE21E41B.Thread_0.IsAlive)
				{
					Thread.Sleep(1000);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Thread thread_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int int_0;

	private Thread Thread_0
	{
		[CompilerGenerated]
		get
		{
			return thread_0;
		}
		[CompilerGenerated]
		set
		{
			thread_0 = value;
		}
	}

	private int D80DDE99
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public D49647B7(Thread thread_1, int C3BA2A8E = 0)
	{
		D49647B7 CE21E41B = this;
		Thread_0 = thread_1;
		D80DDE99 = Environment.TickCount;
		if (C3BA2A8E <= 0)
		{
			return;
		}
		new Thread((ThreadStart)delegate
		{
			try
			{
				while (Environment.TickCount - CE21E41B.D80DDE99 < C3BA2A8E * 1000 && CE21E41B.Thread_0.IsAlive)
				{
					Thread.Sleep(1000);
				}
				CE21E41B.Thread_0.Abort();
				while (CE21E41B.Thread_0.IsAlive)
				{
					Thread.Sleep(1000);
				}
			}
			catch (Exception)
			{
			}
		}).Start();
	}

	public string method_0()
	{
		return GClass6.F7BA1116((Environment.TickCount - D80DDE99) / 1000);
	}
}
