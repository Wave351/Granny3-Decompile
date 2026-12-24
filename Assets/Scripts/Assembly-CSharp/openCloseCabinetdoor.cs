using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public partial class openCloseCabinetdoor : MonoBehaviour
{
	public bool DoorOpen;

	public NavMeshObstacle gardedoor;

	public AudioClip doorLjud;

	public AudioClip doorLjudClose;
}
