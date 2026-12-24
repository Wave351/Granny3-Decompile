// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class playerWalkingWater
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<FPSControllerNEW>().walkingWater = true;
		}
		if (PlayerPrefs.GetInt("haveGuests") == 1)
		{
			if (other.gameObject.tag == "granny")
			{
				granny.GetComponent<EnemyAIGranny>().walkingWater = true;
			}
			if (other.gameObject.tag == "granpa")
			{
				granpa.GetComponent<EnemyAIGrandpa>().walkingWater = true;
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<FPSControllerNEW>().walkingWater = false;
		}
		if (PlayerPrefs.GetInt("haveGuests") == 1)
		{
			if (other.gameObject.tag == "granny")
			{
				granny.GetComponent<EnemyAIGranny>().walkingWater = false;
			}
			if (other.gameObject.tag == "granpa")
			{
				granpa.GetComponent<EnemyAIGrandpa>().walkingWater = false;
			}
		}
	}
}
