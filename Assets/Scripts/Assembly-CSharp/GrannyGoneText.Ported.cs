// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class GrannyGoneText
{
	private void Awake()
	{
		textOnOff = true;
	}

	public virtual void Update()
	{
		if (gameObject.activeSelf)
		{
			textOnOff = true;
		}
		if (textOnOff)
		{
			float num = Time.deltaTime + timer;
			timer = num;
			if (5f < num)
			{
				textOnOff = false;
				timer = 0f;
				gameObject.SetActive(false);
			}
		}
	}
}
