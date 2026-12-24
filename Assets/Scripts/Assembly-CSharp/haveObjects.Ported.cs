// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class haveObjects
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		Vector3 position = default;
		float n = default;
		float num = default;
		if (!handleOK || !ironKlumpOK)
		{
			Vector3 position2 = ironKlumpBild.transform.position;
			ironKlumpBild.transform.position = new Vector3(0.5f, position2.y, position2.z);
			position = handleBild.transform.position;
			n = 0.5f;
			num = position.y;
		}
		else
		{
			Vector3 position3 = ironKlumpBild.transform.position;
			ironKlumpBild.transform.position = new Vector3(0.44f, position3.y, position3.z);
			position = handleBild.transform.position;
			n = 0.56f;
			num = position.y;
		}
		handleBild.transform.position = new Vector3(n, num, position.z);
		if (brakedPlanka1 && brakedPlanka2)
		{
			doorTag();
		}
	}

	public virtual void doorTag()
	{
		if (!plankaDoorTag)
		{
			plankaDoorTag = true;
			plankaDoorHolder.tag = "doorClosed";
			crowbarBild.SetActive(false);
		}
	}
}
