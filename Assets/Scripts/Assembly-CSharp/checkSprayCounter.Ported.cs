// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class checkSprayCounter
{
	private void Start()
	{

	}

	public virtual void Update()
	{
		if (textTimerOnOff)
		{
			float num = Time.deltaTime + textTimer;
			textTimer = num;
			if (3f < num)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				sprayEmptyText.SetActive(false);
			}
		}
	}

	public virtual void checkingSpray()
	{
		textTimer = 0f;
		sprayEmptyText.SetActive(true);
		textTimerOnOff = true;
	}

	public checkSprayCounter()
	{
		sprayCounter = 5f;
	}
}
