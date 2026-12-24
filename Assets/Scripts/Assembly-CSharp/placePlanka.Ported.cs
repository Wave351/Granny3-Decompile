// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class placePlanka
{
	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			if (!gameController.GetComponent<StartNewDay>().menuEnabled && readyToPlace && !plankaIsInPlace)
			{
				plankaInPlace.SetActive(true);
				gameController.GetComponent<InventorySystem>().handplanka = false;
				plankaHand.SetActive(false);
				highlightPlanka.SetActive(false);
				PlaceButton.SetActive(false);
				DropButton.SetActive(false);
				readyToPlace = false;
				plankaIsInPlace = true;
			}
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!plankaIsInPlace)
		{
			if (other.gameObject.tag == "Player")
			{
				if (gameController.GetComponent<InventorySystem>().handplanka)
				{
					highlightPlanka.SetActive(true);
					PlaceButton.SetActive(true);
					readyToPlace = true;
					return;
				}
				highlightPlanka.SetActive(false);
				PlaceButton.SetActive(false);
				readyToPlace = false;
				if (!startText)
				{
					startText = true;
				}
			}
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (!plankaIsInPlace)
		{
			if (other.gameObject.tag == "Player")
			{
				if (gameController.GetComponent<InventorySystem>().handplanka)
				{
					highlightPlanka.SetActive(true);
					PlaceButton.SetActive(true);
					readyToPlace = true;
					return;
				}
				highlightPlanka.SetActive(false);
				PlaceButton.SetActive(false);
				readyToPlace = false;
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			highlightPlanka.SetActive(false);
			PlaceButton.SetActive(false);
			readyToPlace = false;
		}
	}

	public virtual IEnumerator textTimer()
	{
		yield return new WaitForSeconds(3f);
		if (!plankaIsInPlace)
		{
			text.SetActive(true);
		}
		yield return new WaitForSeconds(3f);
		text.SetActive(false);
	}
}
