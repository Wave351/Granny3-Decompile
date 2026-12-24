// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class granpaKilledSleep
{
	public virtual void granpaHitByGun()
	{
		GameObject grannyGoneEasyShotText2 = default;
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyForceRagdoll, GranpaSoffa.transform.position, GranpaSoffa.transform.rotation);
			GranpaSoffa.SetActive(false);
			if (!player.GetComponent<FPSControllerNEW>().playerCaught)
			{
				if (PlayerPrefs.GetInt("DifficultyData") == 0)
				{
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneEasyShotText;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 1)
				{
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneNormalShotText;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 2)
				{
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneHardShotText;
				}
				else
				{
					if (PlayerPrefs.GetInt("DifficultyData") != 3)
					{
						return;
					}
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneExtremeShotText;
				}
				grannyGoneEasyShotText2.SetActive(true);
			}
		}
	}
}
