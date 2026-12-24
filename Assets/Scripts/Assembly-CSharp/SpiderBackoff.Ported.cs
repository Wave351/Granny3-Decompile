// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SpiderBackoff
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
			Spider.GetComponent<spiderControll>().spiderResetNow = false;
			Spider.GetComponent<spiderControll>().spiderBackoff = true;
			Spider.GetComponent<spiderControll>().foodTime = false;
			Spider.GetComponent<spiderControll>().idle();
			gameObject.SetActive(false);
			return;
		}
	}
}
