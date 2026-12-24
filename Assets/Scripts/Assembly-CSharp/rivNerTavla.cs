using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class rivNerTavla : MonoBehaviour
{
	public float pushPower;

	public Rigidbody rb;

	public AudioClip pushSound;

	public bool havePushed;

	public GameObject noiceTrigger;
}
