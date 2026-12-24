// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class teddyInVagga
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "teddy")
		{
			other.gameObject.tag = "Untagged";
			other.GetComponent<teddyFades>().startFade = true;
			slendrina.SetActive(true);
			slendrina.GetComponent<EnemyAISlendrina>().teddyInVagga = true;
			slendrina.GetComponent<Rigidbody>().isKinematic = true;
			slendrinaSmoke.SetActive(true);
			player.GetComponent<playerCaught>().teddyInVagga = true;
		}
	}
}
