// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class openCloseWindow
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (GetComponent<Animation>().IsPlaying("windowOpenClose"))
		{
			WindowMoving = true;
			StartCoroutine(timerDooropenClose());
		}
	}

	public virtual IEnumerator timerDooropenClose()
	{
		yield return new WaitForSeconds(1.7f);
		WindowMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!WindowMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			return;
		}
	}
}
