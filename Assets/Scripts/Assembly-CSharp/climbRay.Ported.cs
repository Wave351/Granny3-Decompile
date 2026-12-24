// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class climbRay
{
	private void Start()
	{
		CharacterController characterController = player.GetComponent<CharacterController>();
		if (characterController == null)
		{
			character = null;
		}
		else
		{
			character = characterController;
		}
	}

	private void Update()
	{
		RaycastHit hit = default;
		if (Physics.Raycast(SeeRay.transform.position, SeeRay.transform.TransformDirection(Vector3.forward), out hit, 0.6f, layerMask))
		{
			if (hit.collider.gameObject.tag == "tiltwall")
			{
				if (!player.GetComponent<FPSControllerNEW>().playerCrouch)
				{
					character.slopeLimit = 90f;
					character.stepOffset = 2.54f;
					crouchButton.SetActive(false);
					return;
				}
			}
			else if (hit.collider.gameObject.tag == "Untagged")
			{
				character.slopeLimit = 50f;
				character.stepOffset = 0.09f;
				return;
			}
		}
		else
		{
			character.slopeLimit = 50f;
			character.stepOffset = 0.09f;
			if (!player.GetComponent<FPSControllerNEW>().NotStand)
			{
				crouchButton.SetActive(true);
			}
		}
	}

	public climbRay()
	{
		layerMask = 256;
	}
}
