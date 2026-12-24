// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class playerResetFloor
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "resetfloor")
		{
			player.transform.position = playerResetPos.position;
		}
		if (other.gameObject.name == "Water")
		{
			Physics.IgnoreCollision(player.GetComponent<Collider>(), other.GetComponent<Collider>(), true);
		}
		if (other.gameObject.tag == "vallgrav")
		{
			monster.GetComponent<MoatMonsterControls>().huntPlayer = true;
			granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = true;
			granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = true;
			footstepScriptHolder.GetComponent<Footsteps>().walkWater = true;
			footstepScriptHolder.GetComponent<Footsteps>().walkConcrete = false;
			footstepScriptHolder.GetComponent<Footsteps>().walkGrus = false;
			if (!haveSplashed)
			{
				haveSplashed = true;
				soundHolder.GetComponent<soundEffects>().landInWater();
			}
		}
	}
}
