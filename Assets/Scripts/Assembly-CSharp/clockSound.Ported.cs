// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class clockSound
{
	public virtual void tik()
	{
		GetComponent<AudioSource>().PlayOneShot(clockLjud1);
	}

	public virtual void tak()
	{
		GetComponent<AudioSource>().PlayOneShot(clockLjud2);
	}
}
