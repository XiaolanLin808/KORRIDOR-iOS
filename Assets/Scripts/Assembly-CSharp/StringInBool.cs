using System;

[Serializable]
public class StringInBool
{
	public string str;

	public bool n;

	public StringInBool(string key, bool value)
	{
		str = key;
		n = value;
	}
}
