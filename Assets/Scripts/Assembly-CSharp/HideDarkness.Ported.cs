// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class HideDarkness
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			grannyEye.GetComponent<EnemyEye>().PlayerhideShadow();
			granpaEye.GetComponent<EnemyEyeGranpa>().PlayerhideShadow();
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			grannyEye.GetComponent<EnemyEye>().PlayerUnhideShadow();
			granpaEye.GetComponent<EnemyEyeGranpa>().PlayerUnhideShadow();
		}
	}
}
