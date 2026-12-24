// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class GrannyCloseSensor
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<Collider>().enabled = true;
			grannyEye.GetComponent<EnemyEye>().enabled = true;
			gameObject.SetActive(false);
			return;
		}
	}
}
