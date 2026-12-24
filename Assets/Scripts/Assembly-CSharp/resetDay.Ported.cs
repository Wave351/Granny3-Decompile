// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class resetDay
{
	private void Start()
	{
		if (!electricityLuckaOK)
		{
			electricityLuckaOK = true;
			electricityLucka.transform.rotation = Quaternion.Euler(-84.288f, -45.05f, 41.934f);
			robot.transform.position = robotStartPos.transform.position;
		}
	}

	public virtual void resetDays()
	{
		cellardoor1.GetComponent<Animation>().Play("HouseDoorClose");
		cellardoor2.GetComponent<Animation>().Play("HouseDoorClose");
		door1.GetComponent<Animation>().Play("HouseDoorClose");
		door2.GetComponent<Animation>().Play("HouseDoorClose");
		door3.GetComponent<Animation>().Play("HouseDoorClose");
		door4.GetComponent<Animation>().Play("HouseDoorClose");
		door5.GetComponent<Animation>().Play("HouseDoorClose");
		door6.GetComponent<Animation>().Play("HouseDoorClose");
		door7.GetComponent<Animation>().Play("HouseDoorClose");
		door8.GetComponent<Animation>().Play("HouseDoorClose");
		door9.GetComponent<Animation>().Play("HouseDoorClose");
		door10.GetComponent<Animation>().Play("HouseDoorClose");
		door11.GetComponent<Animation>().Play("HouseDoorClose");
		door12.GetComponent<Animation>().Play("HouseDoorClose");
		loda1.GetComponent<Animation>().Play("litenLodaIn");
		loda2.GetComponent<Animation>().Play("litenLodaIn");
		loda3.GetComponent<Animation>().Play("litenLodaIn");
		loda4.GetComponent<Animation>().Play("lodaHallIn");
		loda5.GetComponent<Animation>().Play("lodaHallIn");
		loda6.GetComponent<Animation>().Play("lodaIn");
		loda7.GetComponent<Animation>().Play("lodaIn");
		loda8.GetComponent<Animation>().Play("lodaIn");
		loda9.GetComponent<Animation>().Play("lodaIn");
		loda10.GetComponent<Animation>().Play("lodaIn");
		loda11.GetComponent<Animation>().Play("lodaIn");
		loda12.GetComponent<Animation>().Play("lodaOldIn");
		loda13.GetComponent<Animation>().Play("lodaOldIn");
		loda14.GetComponent<Animation>().Play("lodaOldIn");
		loda15.GetComponent<Animation>().Play("lodaOldIn");
		garderob1.GetComponent<Animation>().Play("closeGardedoor");
		garderob2.GetComponent<Animation>().Play("closeGardedoor");
		closetDoor1.GetComponent<Animation>().Play("luckaLclose");
		closetDoor2.GetComponent<Animation>().Play("luckaLclose");
		closetDoor3.GetComponent<Animation>().Play("luckaLclose");
		closetDoor4.GetComponent<Animation>().Play("luckaLclose");
		closetDoor5.GetComponent<Animation>().Play("luckaLclose");
		closetDoor6.GetComponent<Animation>().Play("luckaLclose");
		closetDoor7.GetComponent<Animation>().Play("luckaLclose");
		closetDoor8.GetComponent<Animation>().Play("luckaLclose");
		closetDoor9.GetComponent<Animation>().Play("closeGardedoor");
		closetDoor10.GetComponent<Animation>().Play("luckaLclose");
		closetDoor11.GetComponent<Animation>().Play("luckaRclose");
		StartCoroutine(SetTagDoors());
	}

	public virtual void buttonClick()
	{

	}

	public virtual IEnumerator SetTagDoors()
	{
		yield return new WaitForSeconds(2f);
		cellardoor1.tag = "innerdoorlocked";
		lockpickCollider1.SetActive(true);
		cellardoor2.tag = "innerdoorlocked";
		lockpickCollider3.SetActive(true);
	}
}
