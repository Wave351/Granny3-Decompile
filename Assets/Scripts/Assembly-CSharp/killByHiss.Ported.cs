// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class killByHiss
{
	private void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (!player.GetComponent<FPSControllerNEW>().playerCaught)
			{
				if (!player.GetComponent<FPSControllerNEW>().onElevator)
				{
					if (platform.GetComponent<Animation>().IsPlaying("MathissNer"))
					{
						platform.GetComponent<Animation>()["MathissNer"].speed = 0f;
						hissljud.SetActive(false);
						gameController.GetComponent<MathissControls>().playerUnderHiss = true;
					}
				}
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			gameController.GetComponent<MathissControls>().playerUnderHiss = false;
		}
	}
}
