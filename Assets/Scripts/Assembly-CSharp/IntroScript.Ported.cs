// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class IntroScript
{
	private void Start()
	{
		Brygga.transform.localRotation = Quaternion.Euler(-0.983f, 0f, 0f);
	}

	private void Update()
	{

	}

	public virtual void startWalkSound()
	{
		playerWalkSound.SetActive(true);
		introMusic.SetActive(true);
	}

	public virtual void openGrind()
	{
		Grind.GetComponent<Animation>().Play("IntroGrindOpen");
		gateOpenSound.SetActive(true);
	}

	public virtual void closeGrind()
	{
		Grind.GetComponent<Animation>().Play("IntroGrindClose");
		GrindLock.GetComponent<Animation>().Play("GrindLocked");
		gateCloseSound.SetActive(true);
		gateOpenSound.SetActive(false);
	}

	public virtual void bryggaUp()
	{
		Brygga.GetComponent<Animation>().Play("BryggaUpp");
		BryggaUppSound.SetActive(true);
	}

	public virtual void granpaJumpScare()
	{
		GetComponent<AudioSource>().PlayOneShot(granpaJumpscareSound);
	}

	public virtual void granpaStandBehind()
	{
		granpa.SetActive(false);
		granpa.transform.position = granpaPos.position;
		granpa.transform.rotation = granpaPos.rotation;
		granpa.SetActive(true);
		granpaAnim.GetComponent<Animation>().Play("idle");
	}

	public virtual void granpaShoot()
	{
		granpaAnim.GetComponent<Animation>()["shootGun"].speed = 1f;
		granpaAnim.GetComponent<Animation>().CrossFade("shootGun");
	}

	public virtual void playerGetShot()
	{
		playerCamEye.SetActive(false);
		UnityEngine.Object.Instantiate(playerRagdoll, playerRagdollPos.transform.position, playerRagdollPos.transform.rotation);
	}
}
