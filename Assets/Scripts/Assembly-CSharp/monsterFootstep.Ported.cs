// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class monsterFootstep
{
	private void Start()
	{

	}

	public virtual void step()
	{
		int n = UnityEngine.Random.Range(0, footstepMonster.Length);
		GetComponent<AudioSource>().PlayOneShot(footstepMonster[n]);
	}
}
