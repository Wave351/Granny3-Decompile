// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class SlendrinaLookAtPlayer
{
	private void OnEnable()
	{
		StartCoroutine(startSlendrinaHead());
	}

	public virtual IEnumerator startSlendrinaHead()
	{
		Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
		slendrinaTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color.r, color.g, color.b, 0f));
		Color color2 = slendrinaHairTexture.GetComponent<Renderer>().material.color;
		slendrinaHairTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color2.r, color2.g, color2.b, 0f));
		SlendrinaAppear = true;
		fadeUpDown = false;
		yield return new WaitForSeconds(5f);
		fadeUpDown = true;
		yield return new WaitForSeconds(4f);
		fadeUpDown = false;
		yield return new WaitForSeconds(4f);
		fadeUpDown = true;
		yield return new WaitForSeconds(5f);
		fadeUpDown = false;
		yield return new WaitForSeconds(4f);
		fadeUpDown = true;
		yield return new WaitForSeconds(3f);
		fadeUpDown = false;
		yield return new WaitForSeconds(5f);
		fadeUpDown = true;
		yield return new WaitForSeconds(8.5f);
		SlendrinaAppear = false;
		ParentHead.SetActive(false);
	}

	private void Update()
	{
		transform.LookAt(target);
		transform.LookAt(target, Vector3.up);
		if (SlendrinaAppear)
		{
			if (!fadeUpDown)
			{
				Color color = slendrinaTexture.GetComponent<Renderer>().material.color;
				slendrinaTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color.r, color.g, color.b, Time.deltaTime * 0.05f * fadeSpeed + color.a));
				Color color2 = slendrinaHairTexture.GetComponent<Renderer>().material.color;
				slendrinaHairTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color2.r, color2.g, color2.b, Time.deltaTime * 0.05f * fadeSpeed + color2.a));
				if (!fadeUpDown)
				{
					return;
				}
			}
			Color color3 = slendrinaTexture.GetComponent<Renderer>().material.color;
			slendrinaTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color3.r, color3.g, color3.b, color3.a - Time.deltaTime * 0.05f * fadeSpeed));
			Color color4 = slendrinaHairTexture.GetComponent<Renderer>().material.color;
			slendrinaHairTexture.GetComponent<Renderer>().material.SetColor("_Color", new Color(color4.r, color4.g, color4.b, color4.a - Time.deltaTime * 0.05f * fadeSpeed));
		}
	}
}
