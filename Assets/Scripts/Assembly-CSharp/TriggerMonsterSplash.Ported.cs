// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class TriggerMonsterSplash
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !monsterSplash)
		{
			monster.transform.position = MonsterPosition.transform.position;
			monsterSplash = true;
			monster.SetActive(true);
			monsterAnim.GetComponent<Animation>().Play("idle");
			monsterSplashSound.SetActive(true);
		}
	}
}
