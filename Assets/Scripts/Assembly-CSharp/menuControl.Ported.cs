// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class menuControl
{
	private void Start()
	{
		GameObject granny2 = default;
		bool flag = default;
		granny.transform.position = grannySP.transform.position;
		granpa.transform.position = granpaSP.transform.position;
		InvokeRepeating("startLoop", 0f, 20f);
		if (PlayerPrefs.GetInt("grannygrampsboth") == 0 && PlayerPrefs.GetInt("DifficultyData") != 4)
		{
			granny2 = granny;
			flag = true;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					granpa.SetActive(false);
					granny.SetActive(true);
					return;
				}
			}
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					return;
				}
				granny.SetActive(false);
				granpa.SetActive(false);
				return;
			}
			granny2 = granny;
			flag = false;
		}
		granny2.SetActive(flag);
		granpa.SetActive(true);
	}

	public virtual void startLoop()
	{
		StartCoroutine(MenuLooping());
	}

	public virtual IEnumerator MenuLooping()
	{
		Transform transform2 = default;
		Transform slendrinaSP12 = default;
		grannyAnim.GetComponent<Animation>().CrossFade("idle");
		granpaAnim.GetComponent<Animation>().CrossFade("search");
		yield return new WaitForSeconds(6.5f);
		granpaAnim.GetComponent<Animation>()["shootGun"].speed = 0.8f;
		granpaAnim.GetComponent<Animation>().CrossFade("shootGun");
		yield return new WaitForSeconds(2f);
		grannyAnim.GetComponent<Animation>().CrossFade("Look");
		granpaAnim.GetComponent<Animation>().CrossFade("search");
		float num = (float)UnityEngine.Random.Range(1, 5);
		RandomSlendrina = num;
		if (num == 1f)
		{
			slendrina.transform.position = slendrinaSP1.transform.position;
			transform2 = slendrina.transform;
			slendrinaSP12 = slendrinaSP1;
		}
		else if (num == 2f)
		{
			slendrina.transform.position = slendrinaSP2.transform.position;
			transform2 = slendrina.transform;
			slendrinaSP12 = slendrinaSP2;
		}
		else if (num == 3f)
		{
			slendrina.transform.position = slendrinaSP3.transform.position;
			transform2 = slendrina.transform;
			slendrinaSP12 = slendrinaSP3;
		}
		else
		{
			if (num != 4f)
			{
				yield break;
			}
			slendrina.transform.position = slendrinaSP4.transform.position;
			transform2 = slendrina.transform;
			slendrinaSP12 = slendrinaSP4;
		}
		transform2.rotation = slendrinaSP12.transform.rotation;
	}
}
