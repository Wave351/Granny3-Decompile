// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class firstDayTrigger
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().enabled = true;
			granny.GetComponent<EnemyAIGranny>().timer = 20f;
			granpa.GetComponent<EnemyAIGrandpa>().enabled = true;
			granpa.GetComponent<EnemyAIGrandpa>().timer = 20f;
			gameObject.SetActive(false);
			return;
		}
	}
}
