// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class shootSpiderButton
{
	public virtual void Start()
	{

	}

	public virtual void closeSpiderlucka()
	{
		GameObject spiderTrigger22 = default;
		if (!buttonShot)
		{
			if (!spider.GetComponent<spiderControll>().spiderInNest)
			{
				if (spider.GetComponent<spiderControll>().SpiderBitePlayer)
				{
					return;
				}
				buttonShot = true;
				luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
				luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
				spiderNestpos.transform.localPosition = new Vector3(20.28f, 91.04f, -17.06f);
				spiderStartpos.transform.localPosition = new Vector3(22.68f, 90.5774f, -9.64f);
				spider.GetComponent<spiderControll>().huntPlayer = true;
				spider.GetComponent<spiderControll>().foodTime = false;
				spiderTrigger1.SetActive(false);
				spiderTrigger22 = spiderTrigger2;
			}
			else
			{
				buttonShot = true;
				luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
				luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
				spider.SetActive(false);
				spiderTrigger1.SetActive(false);
				spiderTrigger2.SetActive(false);
				leaveTrigger.SetActive(false);
				foodPos.SetActive(false);
				spiderNestpos.SetActive(false);
				spiderTrigger22 = shootbutton;
			}
			spiderTrigger22.SetActive(false);
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		GameObject leaveTrigger2 = default;
		if (!buttonShot)
		{
			if (other.gameObject.tag == "arrow")
			{
				if (!spider.GetComponent<spiderControll>().spiderInNest)
				{
					if (spider.GetComponent<spiderControll>().SpiderBitePlayer)
					{
						return;
					}
					buttonShot = true;
					luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
					luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
					spiderNestpos.transform.localPosition = new Vector3(20.28f, 91.04f, -17.06f);
					spiderStartpos.transform.localPosition = new Vector3(22.68f, 90.5774f, -9.64f);
					spider.GetComponent<spiderControll>().huntPlayer = true;
					spider.GetComponent<spiderControll>().foodTime = false;
					spiderTrigger1.SetActive(false);
					spiderTrigger2.SetActive(false);
					leaveTrigger2 = leaveTrigger;
				}
				else
				{
					buttonShot = true;
					luckaAnim.GetComponent<Animation>().Play("SpiderLuckaClose");
					luckaAnim.GetComponent<AudioSource>().PlayOneShot(luckaFaller);
					spider.SetActive(false);
					spiderTrigger1.SetActive(false);
					spiderTrigger2.SetActive(false);
					leaveTrigger.SetActive(false);
					foodPos.SetActive(false);
					spiderNestpos.SetActive(false);
					leaveTrigger2 = shootbutton;
				}
				leaveTrigger2.SetActive(false);
			}
		}
	}
}
