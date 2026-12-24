// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class checkIfLoaded
{
	private void Start()
	{
		gameController = GameObject.Find("GameController");
	}

	private void Update()
	{
		GameObject gasGlow2 = default;
		if (!gameController.GetComponent<plasmaGunChecker>().plasmaGunLoaded)
		{
			gasCylinder.SetActive(false);
			gasGlow2 = gasGlow;
		}
		else
		{
			gasCylinder.SetActive(true);
			gasGlow2 = gasGlow;
			if (1f <= gameController.GetComponent<plasmaGunChecker>().howManyShot)
			{
				gasGlow2.SetActive(true);
				return;
			}
		}
		gasGlow2.SetActive(false);
	}
}
