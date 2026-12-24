using System;
using UnityEngine;

[Serializable]
public partial class EnemyEye : MonoBehaviour
{
	public LayerMask layerMask;

	public Transform myTransform;

	public Transform target;

	public bool seePlayer;

	public Transform targetR;

	public bool seePlayerR;

	public Transform targetL;

	public bool seePlayerL;

	public Camera cam;

	public GameObject granny;

	public float seeRange;

	public float SeeAngle;

	public bool notTouchPlayer;

	public GameObject cellardoor;
}
