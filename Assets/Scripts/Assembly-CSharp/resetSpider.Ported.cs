// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class resetSpider
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Spider")
		{
			Spider.GetComponent<spiderControll>().spiderInNest = true;
			Spider.GetComponent<spiderControll>().spiderRunToNest = false;
			Spider.GetComponent<spiderControll>().foodTime = false;
			Spider.GetComponent<spiderControll>().idle();
			SpiderTrigger1.SetActive(true);
			SpiderTrigger2.SetActive(false);
			spiderbackOfPoint.SetActive(false);
			return;
		}
	}
}
