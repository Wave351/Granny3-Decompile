using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class placePlanka : MonoBehaviour
{
	public GameObject gameController;

	public GameObject plankaInPlace;

	public GameObject highlightPlanka;

	public bool startText;

	public GameObject PlaceButton;

	public GameObject DropButton;

	public GameObject text;

	public bool readyToPlace;

	public bool plankaIsInPlace;

	public GameObject plankaHand;
}
