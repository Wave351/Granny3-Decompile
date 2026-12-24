// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class TrainHitGrannyAndGranpa
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "granny")
		{
			if (gameController.GetComponent<CheckExitDoors>().trainEscapeIsOn)
			{
				granny.GetComponent<EnemyAIGranny>().hitByGun = true;
			}
		}
		if (other.gameObject.name == "granpa")
		{
			if (gameController.GetComponent<CheckExitDoors>().trainEscapeIsOn)
			{
				granpa.GetComponent<EnemyAIGrandpa>().hitByGun = true;
			}
		}
	}
}
