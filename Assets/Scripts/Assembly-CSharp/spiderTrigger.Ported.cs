// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class spiderTrigger
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (!Spider.GetComponent<spiderControll>().SpiderBitePlayer)
			{
				Spider.GetComponent<spiderControll>().huntPlayer = true;
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (!Spider.GetComponent<spiderControll>().SpiderBitePlayer)
			{
				if (!Spider.GetComponent<spiderControll>().spiderInNest)
				{
					Spider.GetComponent<spiderControll>().huntPlayer = false;
					Spider.GetComponent<spiderControll>().spiderResetNow = true;
					spiderbackOfPoint.SetActive(true);
					return;
				}
			}
		}
	}
}
