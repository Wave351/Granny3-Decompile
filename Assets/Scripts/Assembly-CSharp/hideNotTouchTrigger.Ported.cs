// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class hideNotTouchTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().playerHiding = true;
			granpa.GetComponent<EnemyAIGrandpa>().playerHiding = true;
			granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = true;
			granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().playerHiding = false;
			granpa.GetComponent<EnemyAIGrandpa>().playerHiding = false;
			granny.GetComponent<EnemyAIGranny>().playerHidingNotTouch = false;
			granpa.GetComponent<EnemyAIGrandpa>().playerHidingNotTouch = false;
		}
	}
}
