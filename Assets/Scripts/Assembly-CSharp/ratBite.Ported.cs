// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ratBite
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			playerAnim.GetComponent<Animation>().Play("playerLand");
			gameController.GetComponent<playerInBeartrap>().playerBiten();
			gameController.GetComponent<playerRatBite>().playerIsBitten = true;
			gameController.GetComponent<playerRatBite>().timer = 0f;
			UnityEngine.Object.Instantiate(noiseobject, noiseDropPoint.position, noiseDropPoint.rotation);
			ratController.GetComponent<ratController>().Waittimer = 100f;
			GetComponent<AudioSource>().PlayOneShot(ratNoise);
			return;
		}
		if (other.gameObject.tag != "arrow")
		{
			if (other.gameObject.tag != "granny")
			{
				if (other.gameObject.tag != "granpa")
				{
					return;
				}
			}
		}
		ratController.GetComponent<ratController>().Waittimer = 100f;
		GetComponent<AudioSource>().PlayOneShot(ratNoise2);
	}
}
