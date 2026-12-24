// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class explodeBalloon
{
	public virtual void explodeNow()
	{
		gameController.GetComponent<BalloonFillController>().balloonDestroyed = true;
		explosion.SetActive(true);
		parent.GetComponent<Renderer>().enabled = false;
		soundTrigger.SetActive(false);
		flameThrower.SetActive(false);
		gasValve.SetActive(false);
		gasSound.SetActive(false);
		flameCollider.SetActive(false);
	}
}
