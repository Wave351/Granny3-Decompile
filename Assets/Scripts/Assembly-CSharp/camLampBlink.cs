using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class camLampBlink : MonoBehaviour
{
	public bool startBlink;

	public bool soundOff;

	public Texture red;

	public Texture grey;

	public AudioClip pipljud;
}
