using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

[Serializable]
public partial class RagdollShotFade : MonoBehaviour
{
	public GameObject gameController;

	public bool ragdollFade;

	public Shader shader1;

	public Renderer rend;

	public GameObject ragdollTexture;

	public GameObject weapon;

	public float fadeStartTime;

	public float timerCount;

	public bool checkFadeEarly;
}
