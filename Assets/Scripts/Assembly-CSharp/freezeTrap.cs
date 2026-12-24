using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class freezeTrap : MonoBehaviour
{
	public Transform spawnObject;

	public GameObject Granny;

	public GameObject gameController;

	public bool trapActivated;

	public bool GrannyFreeze;

	public GameObject steam;

	public Texture red;

	public Texture green;

	public Renderer rend;

	public AudioClip freezeSound;
}
