using UnityEngine;

public static class WaveformToCurve
{
	public static AnimationCurve BuildCurve(AudioClip clip, int points, bool normalize)
	{
		if (!clip.loadState.Equals(AudioDataLoadState.Loaded))
		{
			clip.LoadAudioData();
		}
		int channels = clip.channels;
		int samples = clip.samples;
		float length = clip.length;
		float[] array = new float[samples * channels];
		clip.GetData(array, 0);
		float[] array2 = new float[points];
		float num = 0f;
		for (int i = 0; i < points; i++)
		{
			int num2 = (int)((long)i * (long)samples / points);
			int num3 = (int)((long)(i + 1) * (long)samples / points);
			if (num3 <= num2)
			{
				num3 = num2 + 1;
			}
			float num4 = 0f;
			for (int j = num2; j < num3 && j < samples; j++)
			{
				for (int k = 0; k < channels; k++)
				{
					float num5 = Mathf.Abs(array[j * channels + k]);
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
			}
			array2[i] = num4;
			if (num4 > num)
			{
				num = num4;
			}
		}
		AnimationCurve animationCurve = new AnimationCurve();
		for (int l = 0; l < points; l++)
		{
			float time = ((points > 1) ? ((float)l / (float)(points - 1) * length) : 0f);
			float num6 = array2[l];
			if (normalize && num > 0f)
			{
				num6 /= num;
			}
			animationCurve.AddKey(new Keyframe(time, num6));
		}
		for (int m = 0; m < animationCurve.length; m++)
		{
			animationCurve.SmoothTangents(m, 0f);
		}
		return animationCurve;
	}
}
