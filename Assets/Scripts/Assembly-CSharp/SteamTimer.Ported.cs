// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SteamTimer
{
	private void OnEnable()
	{
		steamTimer = 0f;
	}

	private void Update()
	{
		if (gameObject.activeSelf)
		{
			float num = Time.deltaTime + steamTimer;
			steamTimer = num;
			if (30f <= num)
			{
				steamTimer = 0f;
				gameObject.SetActive(false);
			}
		}
	}
}
