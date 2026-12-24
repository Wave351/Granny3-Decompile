using System;
using UnityEngine;

[Serializable]
public partial class EnemyEyeGranpa : MonoBehaviour
{
	public LayerMask layerMask;

	public Transform myTransform;

	public Transform target;

	public Transform target2;

	public bool seePlayer;

	public Transform targetR;

	public bool seePlayerR;

	public Transform targetL;

	public bool seePlayerL;

	public Camera cam;

	public GameObject granpa;

	public float seeRange;

	public float SeeAngle;

	public bool notTouchPlayer;

	public GameObject cellardoor;
}
