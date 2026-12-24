// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class MathissControls
{
	public virtual void pressHissButton()
	{
		Animation animation = default;
		string text = default;
		if (!mathissMoving)
		{
			if (!mathissNere)
			{
				if (!mathissUppe)
				{
					return;
				}
				animation = platform.GetComponent<Animation>();
				text = "MathissNer";
			}
			else
			{
				animation = platform.GetComponent<Animation>();
				text = "MathissUpp";
			}
			animation.Play(text);
			mathissMoving = true;
			mathissUppe = false;
			mathissNere = false;
		}
		else
		{
			if (playerUnderHiss)
			{
				return;
			}
			platform.GetComponent<Animation>()["MathissNer"].speed = 1f;
		}
		hissSound.SetActive(true);
	}

	public virtual void afterHit()
	{
		StartCoroutine(resetHiss());
	}

	public virtual IEnumerator resetHiss()
	{
		yield return new WaitForSeconds(10f);
		platform.GetComponent<Animation>().Play("MathissNer");
		mathissMoving = true;
	}
}
