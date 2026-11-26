using System;

[Serializable]
public class StringIntPair
{
	public string str;

	public int n;

	public StringIntPair(string key, int value)
	{
		str = key;
		n = value;
	}
}
