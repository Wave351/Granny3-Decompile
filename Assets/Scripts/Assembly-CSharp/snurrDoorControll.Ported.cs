// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class snurrDoorControll
{
	private void Start()
	{

	}

	public void playerClickButton()
	{
		if (!doorSnurrar)
		{
			doorSnurrar = true;
			StartCoroutine(doorStartSnurr());
		}
	}

	public virtual IEnumerator doorStartSnurr()
	{
		snurrDoor.GetComponent<Animation>().Play("snurrDoorAnim");
		yield return new WaitForSeconds(1f);
		snurrDoorLjud.SetActive(true);
		yield return new WaitForSeconds(11f);
		doorSnurrar = false;
		snurrDoorLjud.SetActive(false);
	}
}
