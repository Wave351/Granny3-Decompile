// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class playerStartPosNotTouch
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (granny.GetComponent<EnemyAIGranny>().playerHaveTeddy)
		{
			if (granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy)
			{
				grannyEye.GetComponent<EnemyEye>().notTouchPlayer = false;
				granpaEye.GetComponent<EnemyEyeGranpa>().notTouchPlayer = false;
				return;
			}
		}
		if (other.gameObject.tag == "Player")
		{
			if (door.tag == "innerdoorlocked")
			{
				grannyEye.GetComponent<EnemyEye>().notTouchPlayer = true;
				granpaEye.GetComponent<EnemyEyeGranpa>().notTouchPlayer = true;
				return;
			}
		}
		if (door.tag == "innerdoorlocked")
		{
			return;
		}
		grannyEye.GetComponent<EnemyEye>().notTouchPlayer = false;
		granpaEye.GetComponent<EnemyEyeGranpa>().notTouchPlayer = false;
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			grannyEye.GetComponent<EnemyEye>().notTouchPlayer = false;
			granpaEye.GetComponent<EnemyEyeGranpa>().notTouchPlayer = false;
		}
	}
}
