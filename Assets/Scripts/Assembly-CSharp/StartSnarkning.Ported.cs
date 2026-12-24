// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class StartSnarkning
{
	private void OnEnable()
	{
		snarkLjud.SetActive(true);
		zzzzzzz.SetActive(true);
		if (gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon)
		{
			shotgun.SetActive(true);
		}
	}
}
