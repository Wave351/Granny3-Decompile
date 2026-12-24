// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class TrainHitGateTrigger
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "Subway_Train")
		{
			gameObject.GetComponent<Animation>().Play("SubwayGatesOpen");
			Crash_Gnistor.SetActive(true);
			return;
		}
	}
}
