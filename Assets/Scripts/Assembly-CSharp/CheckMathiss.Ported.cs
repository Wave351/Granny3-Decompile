// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class CheckMathiss
{
	public virtual void mathissUppe()
	{
		gameController.GetComponent<MathissControls>().mathissUppe = true;
		gameController.GetComponent<MathissControls>().mathissMoving = false;
		hissSound.SetActive(false);
	}

	public virtual void mathissNere()
	{
		gameController.GetComponent<MathissControls>().mathissNere = true;
		gameController.GetComponent<MathissControls>().mathissMoving = false;
		hissSound.SetActive(false);
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!player.GetComponent<FPSControllerNEW>().playerCaught)
		{
			if (other.gameObject.tag == "Player")
			{
				player.GetComponent<FPSControllerNEW>().onElevator = true;
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<FPSControllerNEW>().onElevator = false;
		}
	}
}
