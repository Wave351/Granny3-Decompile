// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class InventorySystem
{
	private void Start()
	{
		plankaInPlace.SetActive(false);
	}

	public virtual void CheckInventory()
	{
		if (handgatefuse)
		{
			gatefuseHand.SetActive(false);
			Transform newgatefuse2 = newgatefuse;
			handgatefuse = false;
			Transform transform2 = UnityEngine.Object.Instantiate(newgatefuse2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform2;
			Rigidbody rigidbody = transform2.GetComponent<Rigidbody>();
			objectRB = rigidbody;
			rigidbody.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handshotgun)
		{
			shotgunHand.SetActive(false);
			Transform newshotgun2 = newshotgun;
			handshotgun = false;
			Transform transform3 = UnityEngine.Object.Instantiate(newshotgun2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform3;
			Rigidbody rigidbody2 = transform3.GetComponent<Rigidbody>();
			objectRB = rigidbody2;
			rigidbody2.AddRelativeForce(Vector3.forward * dropForce);
			shotgunButton.SetActive(false);
		}
		if (handteddy)
		{
			teddyHand.SetActive(false);
			Transform newteddy2 = newteddy;
			handteddy = false;
			Transform transform4 = UnityEngine.Object.Instantiate(newteddy2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform4;
			Rigidbody rigidbody3 = transform4.GetComponent<Rigidbody>();
			objectRB = rigidbody3;
			rigidbody3.AddRelativeForce(Vector3.forward * dropForce);
			granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
			granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
		}
		if (handmatches)
		{
			matchesHand.SetActive(false);
			Transform newmatches2 = newmatches;
			handmatches = false;
			Transform transform5 = UnityEngine.Object.Instantiate(newmatches2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform5;
			Rigidbody rigidbody4 = transform5.GetComponent<Rigidbody>();
			objectRB = rigidbody4;
			rigidbody4.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handfirewood)
		{
			firewoodHand.SetActive(false);
			Transform newfirewood2 = newfirewood;
			handfirewood = false;
			Transform transform6 = UnityEngine.Object.Instantiate(newfirewood2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform6;
			Rigidbody rigidbody5 = transform6.GetComponent<Rigidbody>();
			objectRB = rigidbody5;
			rigidbody5.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handbridgecrank)
		{
			bridgecrankHand.SetActive(false);
			Transform newbridgecrank2 = newbridgecrank;
			handbridgecrank = false;
			Transform transform7 = UnityEngine.Object.Instantiate(newbridgecrank2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform7;
			Rigidbody rigidbody6 = transform7.GetComponent<Rigidbody>();
			objectRB = rigidbody6;
			rigidbody6.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handplanka)
		{
			plankaHand.SetActive(false);
			Transform newplanka2 = newplanka;
			handplanka = false;
			Transform transform8 = UnityEngine.Object.Instantiate(newplanka2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform8;
			Rigidbody rigidbody7 = transform8.GetComponent<Rigidbody>();
			objectRB = rigidbody7;
			rigidbody7.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handsafekey)
		{
			safekeyHand.SetActive(false);
			Transform newsafekey2 = newsafekey;
			handsafekey = false;
			Transform transform9 = UnityEngine.Object.Instantiate(newsafekey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform9;
			Rigidbody rigidbody8 = transform9.GetComponent<Rigidbody>();
			objectRB = rigidbody8;
			rigidbody8.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handslingshot)
		{
			slingshotHand.SetActive(false);
			Transform newslingshot2 = newslingshot;
			handslingshot = false;
			Transform transform10 = UnityEngine.Object.Instantiate(newslingshot2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform10;
			Rigidbody rigidbody9 = transform10.GetComponent<Rigidbody>();
			objectRB = rigidbody9;
			rigidbody9.AddRelativeForce(Vector3.forward * dropForce);
			slingshotButton.SetActive(false);
		}
		if (handvas)
		{
			vasHand.SetActive(false);
			Transform newvas3 = newvas;
			handvas = false;
			Transform transform11 = UnityEngine.Object.Instantiate(newvas3, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform11;
			Rigidbody rigidbody10 = transform11.GetComponent<Rigidbody>();
			objectRB = rigidbody10;
			rigidbody10.AddRelativeForce(Vector3.forward * dropForce);
			gameController.GetComponent<PedistalsController>().vas1Water = false;
		}
		if (handvas2)
		{
			vas2Hand.SetActive(false);
			Transform newvas22 = newvas2;
			handvas2 = false;
			Transform transform12 = UnityEngine.Object.Instantiate(newvas22, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform12;
			Rigidbody rigidbody11 = transform12.GetComponent<Rigidbody>();
			objectRB = rigidbody11;
			rigidbody11.AddRelativeForce(Vector3.forward * dropForce);
			gameController.GetComponent<PedistalsController>().vas2Water = false;
		}
		if (handshedkey)
		{
			shedkeyHand.SetActive(false);
			Transform newshedkey2 = newshedkey;
			handshedkey = false;
			Transform transform13 = UnityEngine.Object.Instantiate(newshedkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform13;
			Rigidbody rigidbody12 = transform13.GetComponent<Rigidbody>();
			objectRB = rigidbody12;
			rigidbody12.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handpadlockkey)
		{
			padlockkeyHand.SetActive(false);
			Transform newpadlockkey2 = newpadlockkey;
			handpadlockkey = false;
			Transform transform14 = UnityEngine.Object.Instantiate(newpadlockkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform14;
			Rigidbody rigidbody13 = transform14.GetComponent<Rigidbody>();
			objectRB = rigidbody13;
			rigidbody13.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handgencable)
		{
			gencableHand.SetActive(false);
			Transform newgencable2 = newgencable;
			handgencable = false;
			Transform transform15 = UnityEngine.Object.Instantiate(newgencable2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform15;
			Rigidbody rigidbody14 = transform15.GetComponent<Rigidbody>();
			objectRB = rigidbody14;
			rigidbody14.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcoconut)
		{
			coconutHand.SetActive(false);
			Transform newcoconut2 = newcoconut;
			handcoconut = false;
			Transform transform16 = UnityEngine.Object.Instantiate(newcoconut2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform16;
			Rigidbody rigidbody15 = transform16.GetComponent<Rigidbody>();
			objectRB = rigidbody15;
			rigidbody15.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handweaponkey)
		{
			weaponkeyHand.SetActive(false);
			Transform newweaponkey2 = newweaponkey;
			handweaponkey = false;
			Transform transform17 = UnityEngine.Object.Instantiate(newweaponkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform17;
			Rigidbody rigidbody16 = transform17.GetComponent<Rigidbody>();
			objectRB = rigidbody16;
			rigidbody16.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcoin)
		{
			coinHand.SetActive(false);
			Transform newcoin2 = newcoin;
			handcoin = false;
			Transform transform18 = UnityEngine.Object.Instantiate(newcoin2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform18;
			Rigidbody rigidbody17 = transform18.GetComponent<Rigidbody>();
			objectRB = rigidbody17;
			rigidbody17.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handelectricswitch)
		{
			electricswitchHand.SetActive(false);
			Transform newelectricswitch2 = newelectricswitch;
			handelectricswitch = false;
			Transform transform19 = UnityEngine.Object.Instantiate(newelectricswitch2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform19;
			Rigidbody rigidbody18 = transform19.GetComponent<Rigidbody>();
			objectRB = rigidbody18;
			rigidbody18.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handtrainkey)
		{
			trainkeyHand.SetActive(false);
			Transform newtrainkey2 = newtrainkey;
			handtrainkey = false;
			Transform transform20 = UnityEngine.Object.Instantiate(newtrainkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform20;
			Rigidbody rigidbody19 = transform20.GetComponent<Rigidbody>();
			objectRB = rigidbody19;
			rigidbody19.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handaccelerator)
		{
			acceleratorHand.SetActive(false);
			Transform newaccelerator2 = newaccelerator;
			handaccelerator = false;
			Transform transform21 = UnityEngine.Object.Instantiate(newaccelerator2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform21;
			Rigidbody rigidbody20 = transform21.GetComponent<Rigidbody>();
			objectRB = rigidbody20;
			rigidbody20.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handdooractivator)
		{
			dooractivatorHand.SetActive(false);
			Transform newdooractivator2 = newdooractivator;
			handdooractivator = false;
			Transform transform22 = UnityEngine.Object.Instantiate(newdooractivator2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform22;
			Rigidbody rigidbody21 = transform22.GetComponent<Rigidbody>();
			objectRB = rigidbody21;
			rigidbody21.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcrowbar)
		{
			crowbarHand.SetActive(false);
			Transform newcrowbar2 = newcrowbar;
			handcrowbar = false;
			Transform transform23 = UnityEngine.Object.Instantiate(newcrowbar2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform23;
			Rigidbody rigidbody22 = transform23.GetComponent<Rigidbody>();
			objectRB = rigidbody22;
			rigidbody22.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handgasvalve)
		{
			gasvalveHand.SetActive(false);
			Transform newgasvalve2 = newgasvalve;
			handgasvalve = false;
			Transform transform24 = UnityEngine.Object.Instantiate(newgasvalve2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform24;
			Rigidbody rigidbody23 = transform24.GetComponent<Rigidbody>();
			objectRB = rigidbody23;
			rigidbody23.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handpropane)
		{
			propaneHand.SetActive(false);
			Transform newpropane2 = newpropane;
			handpropane = false;
			Transform transform25 = UnityEngine.Object.Instantiate(newpropane2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform25;
			Rigidbody rigidbody24 = transform25.GetComponent<Rigidbody>();
			objectRB = rigidbody24;
			rigidbody24.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox1)
		{
			balloonbox1Hand.SetActive(false);
			handballoonbox1 = false;
			balloonbox1MarkPlace.SetActive(false);
			Transform transform26 = UnityEngine.Object.Instantiate(newballoonbox1, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform26;
			Rigidbody rigidbody25 = transform26.GetComponent<Rigidbody>();
			objectRB = rigidbody25;
			rigidbody25.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox2)
		{
			balloonbox2Hand.SetActive(false);
			Transform newballoonbox22 = newballoonbox2;
			handballoonbox2 = false;
			Transform transform27 = UnityEngine.Object.Instantiate(newballoonbox22, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform27;
			Rigidbody rigidbody26 = transform27.GetComponent<Rigidbody>();
			objectRB = rigidbody26;
			rigidbody26.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox3)
		{
			balloonbox3Hand.SetActive(false);
			Transform newballoonbox32 = newballoonbox3;
			handballoonbox3 = false;
			Transform transform28 = UnityEngine.Object.Instantiate(newballoonbox32, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform28;
			Rigidbody rigidbody27 = transform28.GetComponent<Rigidbody>();
			objectRB = rigidbody27;
			rigidbody27.AddRelativeForce(Vector3.forward * dropForce);
		}
	}

	public virtual void DropObject()
	{
		dropObjectButton.SetActive(false);
		if (handgatefuse)
		{
			gatefuseHand.SetActive(false);
			Transform newgatefuse2 = newgatefuse;
			handgatefuse = false;
			Transform transform2 = UnityEngine.Object.Instantiate(newgatefuse2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform2;
			Rigidbody rigidbody = transform2.GetComponent<Rigidbody>();
			objectRB = rigidbody;
			rigidbody.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handshotgun)
		{
			shotgunHand.SetActive(false);
			Transform newshotgun2 = newshotgun;
			handshotgun = false;
			Transform transform3 = UnityEngine.Object.Instantiate(newshotgun2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform3;
			Rigidbody rigidbody2 = transform3.GetComponent<Rigidbody>();
			objectRB = rigidbody2;
			rigidbody2.AddRelativeForce(Vector3.forward * dropForce);
			shotgunButton.SetActive(false);
		}
		if (handteddy)
		{
			teddyHand.SetActive(false);
			Transform newteddy2 = newteddy;
			handteddy = false;
			Transform transform4 = UnityEngine.Object.Instantiate(newteddy2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform4;
			Rigidbody rigidbody3 = transform4.GetComponent<Rigidbody>();
			objectRB = rigidbody3;
			rigidbody3.AddRelativeForce(Vector3.forward * dropForce);
			granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
			granpa.GetComponent<EnemyAIGrandpa>().playerHaveTeddy = false;
		}
		if (handmatches)
		{
			matchesHand.SetActive(false);
			Transform newmatches2 = newmatches;
			handmatches = false;
			Transform transform5 = UnityEngine.Object.Instantiate(newmatches2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform5;
			Rigidbody rigidbody4 = transform5.GetComponent<Rigidbody>();
			objectRB = rigidbody4;
			rigidbody4.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handfirewood)
		{
			firewoodHand.SetActive(false);
			Transform newfirewood2 = newfirewood;
			handfirewood = false;
			Transform transform6 = UnityEngine.Object.Instantiate(newfirewood2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform6;
			Rigidbody rigidbody5 = transform6.GetComponent<Rigidbody>();
			objectRB = rigidbody5;
			rigidbody5.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handbridgecrank)
		{
			bridgecrankHand.SetActive(false);
			Transform newbridgecrank2 = newbridgecrank;
			handbridgecrank = false;
			Transform transform7 = UnityEngine.Object.Instantiate(newbridgecrank2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform7;
			Rigidbody rigidbody6 = transform7.GetComponent<Rigidbody>();
			objectRB = rigidbody6;
			rigidbody6.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handplanka)
		{
			plankaHand.SetActive(false);
			Transform newplanka2 = newplanka;
			handplanka = false;
			Transform transform8 = UnityEngine.Object.Instantiate(newplanka2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform8;
			Rigidbody rigidbody7 = transform8.GetComponent<Rigidbody>();
			objectRB = rigidbody7;
			rigidbody7.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handsafekey)
		{
			safekeyHand.SetActive(false);
			Transform newsafekey2 = newsafekey;
			handsafekey = false;
			Transform transform9 = UnityEngine.Object.Instantiate(newsafekey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform9;
			Rigidbody rigidbody8 = transform9.GetComponent<Rigidbody>();
			objectRB = rigidbody8;
			rigidbody8.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handslingshot)
		{
			slingshotHand.SetActive(false);
			Transform newslingshot2 = newslingshot;
			handslingshot = false;
			Transform transform10 = UnityEngine.Object.Instantiate(newslingshot2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform10;
			Rigidbody rigidbody9 = transform10.GetComponent<Rigidbody>();
			objectRB = rigidbody9;
			rigidbody9.AddRelativeForce(Vector3.forward * dropForce);
			slingshotButton.SetActive(false);
		}
		if (handvas)
		{
			vasHand.SetActive(false);
			Transform newvas3 = newvas;
			handvas = false;
			Transform transform11 = UnityEngine.Object.Instantiate(newvas3, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform11;
			Rigidbody rigidbody10 = transform11.GetComponent<Rigidbody>();
			objectRB = rigidbody10;
			rigidbody10.AddRelativeForce(Vector3.forward * dropForce);
			gameController.GetComponent<PedistalsController>().vas1Water = false;
		}
		if (handvas2)
		{
			vas2Hand.SetActive(false);
			Transform newvas22 = newvas2;
			handvas2 = false;
			Transform transform12 = UnityEngine.Object.Instantiate(newvas22, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform12;
			Rigidbody rigidbody11 = transform12.GetComponent<Rigidbody>();
			objectRB = rigidbody11;
			rigidbody11.AddRelativeForce(Vector3.forward * dropForce);
			gameController.GetComponent<PedistalsController>().vas2Water = false;
		}
		if (handshedkey)
		{
			shedkeyHand.SetActive(false);
			Transform newshedkey2 = newshedkey;
			handshedkey = false;
			Transform transform13 = UnityEngine.Object.Instantiate(newshedkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform13;
			Rigidbody rigidbody12 = transform13.GetComponent<Rigidbody>();
			objectRB = rigidbody12;
			rigidbody12.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handpadlockkey)
		{
			padlockkeyHand.SetActive(false);
			Transform newpadlockkey2 = newpadlockkey;
			handpadlockkey = false;
			Transform transform14 = UnityEngine.Object.Instantiate(newpadlockkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform14;
			Rigidbody rigidbody13 = transform14.GetComponent<Rigidbody>();
			objectRB = rigidbody13;
			rigidbody13.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handgencable)
		{
			gencableHand.SetActive(false);
			Transform newgencable2 = newgencable;
			handgencable = false;
			Transform transform15 = UnityEngine.Object.Instantiate(newgencable2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform15;
			Rigidbody rigidbody14 = transform15.GetComponent<Rigidbody>();
			objectRB = rigidbody14;
			rigidbody14.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcoconut)
		{
			coconutHand.SetActive(false);
			Transform newcoconut2 = newcoconut;
			handcoconut = false;
			Transform transform16 = UnityEngine.Object.Instantiate(newcoconut2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform16;
			Rigidbody rigidbody15 = transform16.GetComponent<Rigidbody>();
			objectRB = rigidbody15;
			rigidbody15.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handweaponkey)
		{
			weaponkeyHand.SetActive(false);
			Transform newweaponkey2 = newweaponkey;
			handweaponkey = false;
			Transform transform17 = UnityEngine.Object.Instantiate(newweaponkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform17;
			Rigidbody rigidbody16 = transform17.GetComponent<Rigidbody>();
			objectRB = rigidbody16;
			rigidbody16.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcoin)
		{
			coinHand.SetActive(false);
			Transform newcoin2 = newcoin;
			handcoin = false;
			Transform transform18 = UnityEngine.Object.Instantiate(newcoin2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform18;
			Rigidbody rigidbody17 = transform18.GetComponent<Rigidbody>();
			objectRB = rigidbody17;
			rigidbody17.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handelectricswitch)
		{
			electricswitchHand.SetActive(false);
			Transform newelectricswitch2 = newelectricswitch;
			handelectricswitch = false;
			Transform transform19 = UnityEngine.Object.Instantiate(newelectricswitch2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform19;
			Rigidbody rigidbody18 = transform19.GetComponent<Rigidbody>();
			objectRB = rigidbody18;
			rigidbody18.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handtrainkey)
		{
			trainkeyHand.SetActive(false);
			Transform newtrainkey2 = newtrainkey;
			handtrainkey = false;
			Transform transform20 = UnityEngine.Object.Instantiate(newtrainkey2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform20;
			Rigidbody rigidbody19 = transform20.GetComponent<Rigidbody>();
			objectRB = rigidbody19;
			rigidbody19.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handaccelerator)
		{
			acceleratorHand.SetActive(false);
			Transform newaccelerator2 = newaccelerator;
			handaccelerator = false;
			Transform transform21 = UnityEngine.Object.Instantiate(newaccelerator2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform21;
			Rigidbody rigidbody20 = transform21.GetComponent<Rigidbody>();
			objectRB = rigidbody20;
			rigidbody20.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handdooractivator)
		{
			dooractivatorHand.SetActive(false);
			Transform newdooractivator2 = newdooractivator;
			handdooractivator = false;
			Transform transform22 = UnityEngine.Object.Instantiate(newdooractivator2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform22;
			Rigidbody rigidbody21 = transform22.GetComponent<Rigidbody>();
			objectRB = rigidbody21;
			rigidbody21.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handcrowbar)
		{
			crowbarHand.SetActive(false);
			Transform newcrowbar2 = newcrowbar;
			handcrowbar = false;
			Transform transform23 = UnityEngine.Object.Instantiate(newcrowbar2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform23;
			Rigidbody rigidbody22 = transform23.GetComponent<Rigidbody>();
			objectRB = rigidbody22;
			rigidbody22.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handgasvalve)
		{
			gasvalveHand.SetActive(false);
			Transform newgasvalve2 = newgasvalve;
			handgasvalve = false;
			Transform transform24 = UnityEngine.Object.Instantiate(newgasvalve2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform24;
			Rigidbody rigidbody23 = transform24.GetComponent<Rigidbody>();
			objectRB = rigidbody23;
			rigidbody23.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handpropane)
		{
			propaneHand.SetActive(false);
			Transform newpropane2 = newpropane;
			handpropane = false;
			Transform transform25 = UnityEngine.Object.Instantiate(newpropane2, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform25;
			Rigidbody rigidbody24 = transform25.GetComponent<Rigidbody>();
			objectRB = rigidbody24;
			rigidbody24.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox1)
		{
			balloonbox1Hand.SetActive(false);
			handballoonbox1 = false;
			balloonbox1MarkPlace.SetActive(false);
			Transform transform26 = UnityEngine.Object.Instantiate(newballoonbox1, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform26;
			Rigidbody rigidbody25 = transform26.GetComponent<Rigidbody>();
			objectRB = rigidbody25;
			rigidbody25.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox2)
		{
			balloonbox2Hand.SetActive(false);
			Transform newballoonbox22 = newballoonbox2;
			handballoonbox2 = false;
			Transform transform27 = UnityEngine.Object.Instantiate(newballoonbox22, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform27;
			Rigidbody rigidbody26 = transform27.GetComponent<Rigidbody>();
			objectRB = rigidbody26;
			rigidbody26.AddRelativeForce(Vector3.forward * dropForce);
		}
		if (handballoonbox3)
		{
			balloonbox3Hand.SetActive(false);
			Transform newballoonbox32 = newballoonbox3;
			handballoonbox3 = false;
			Transform transform28 = UnityEngine.Object.Instantiate(newballoonbox32, dropPoint.transform.position, dropPoint.transform.rotation);
			dropObject = transform28;
			Rigidbody rigidbody27 = transform28.GetComponent<Rigidbody>();
			objectRB = rigidbody27;
			rigidbody27.AddRelativeForce(Vector3.forward * dropForce);
		}
	}

	public virtual void safeUnlocked()
	{
		StartCoroutine(unlockSafe());
	}

	public virtual IEnumerator unlockSafe()
	{
		yield return new WaitForSeconds(0.5f);
		safeDoor.name = "SafedoorUnlocked";
		pickUpButton.SetActive(false);
		mittenRing.SetActive(false);
	}
}
