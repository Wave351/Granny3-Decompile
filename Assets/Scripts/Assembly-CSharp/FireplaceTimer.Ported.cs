// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class FireplaceTimer
{
	private void Update()
	{
		if (fireIsStarted)
		{
			float num = Time.deltaTime + fireTimer;
			fireTimer = num;
			if (120f < num)
			{
				fireIsStarted = false;
				fireTimer = 0f;
				Fire.SetActive(false);
				if (!crowDead)
				{
					Crow.SetActive(true);
				}
			}
		}
	}
}
