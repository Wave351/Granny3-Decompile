using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public partial class dropDownOptions : MonoBehaviour
{
	public Toggle easyDiffToggle;

	public Toggle normalDiffToggle;

	public Toggle hardDiffToggle;

	public Toggle extremeDiffToggle;

	public Toggle practiceDiffToggle;

	public bool easyModeOn;

	public bool normalModeOn;

	public bool hardModeOn;

	public bool extremeModeOn;

	public bool practiseModeOn;

	public Dropdown GrannyGrampsBothToggle;

	public GameObject ChooseEnemy;

	public GameObject granny;

	public GameObject granpa;

	public GameObject shotgunSound;
}
