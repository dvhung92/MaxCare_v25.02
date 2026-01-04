using System.Runtime.CompilerServices;

[CompilerGenerated]
internal sealed class Class145
{
	internal static uint AE114F16(string s)
	{
        uint hash = 0u;
        if (s != null)
        {
            hash = 2166136261u;
            for (int i = 0; i < s.Length; i++)
            {
                hash = (s[i] ^ hash) * 16777619;
            }
        }
        return hash;
    }
}
