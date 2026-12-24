using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class removeBeartrap : MonoBehaviour
{
	public GameObject gameController;

	public int layerMask;

	public Image removeBar;

	public bool PressButton;

	public GameObject rayHolder;

	public bool seeTrap;

	public bool playerTaken;
}
