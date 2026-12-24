// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class playerInBeartrap
{
	private void Start()
	{
		bloodScreen.CrossFadeAlpha(0f, 1f, false);
	}

	public virtual void Update()
	{
		if (bloodON)
		{
			bloodScreen.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreen.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodON = false;
				bloodScreenTexture.SetActive(false);
			}
		}
		if (bloodHitON)
		{
			bloodScreenHit.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreenHit.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodHitON = false;
				bloodScreenHitTexture.SetActive(false);
			}
		}
		if (bloodBitenON)
		{
			bloodScreenBiten.CrossFadeAlpha(0f, 0.8f, false);
			if (bloodScreenBiten.canvasRenderer.GetAlpha() < 0.1f)
			{
				bloodBitenON = false;
				bloodScreenBitenTexture.SetActive(false);
			}
		}
	}

	public virtual void playerStuck()
	{
		StartCoroutine(stuckTimer());
		lockpickButtonHolder.SetActive(false);
	}

	public virtual void playerBiten()
	{
		StartCoroutine(stuckTimer());
	}

	public virtual void playerHit()
	{
		StartCoroutine(hitTimer());
		bloodScreenHit.canvasRenderer.SetAlpha(1f);
	}

	public virtual void playerGranpaHit()
	{
		StartCoroutine(hitGranpaTimer());
		bloodScreenBiten.canvasRenderer.SetAlpha(1f);
	}

	public virtual IEnumerator stuckTimer()
	{
		bloodScreenTexture.SetActive(true);
		bloodScreen.CrossFadeAlpha(1f, 0.1f, false);
		yield return new WaitForSeconds(3f);
		bloodON = true;
	}

	public virtual IEnumerator hitTimer()
	{
		yield return new WaitForSeconds(0.8f);
		bloodScreenHitTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodHitON = true;
	}

	public virtual IEnumerator hitGranpaTimer()
	{
		yield return new WaitForSeconds(0.7f);
		bloodScreenHitTexture.SetActive(true);
		yield return new WaitForSeconds(3f);
		bloodHitON = true;
	}
}
