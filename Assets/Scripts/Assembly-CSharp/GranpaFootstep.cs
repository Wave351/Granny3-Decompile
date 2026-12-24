using UnityEngine;

public partial class GranpaFootstep : MonoBehaviour
{
	public AudioClip[] footstepGranny;

	public AudioClip[] footstepGrusGranny;

	public AudioClip[] footstepWaterGranny;

	public AudioClip shotgunSound;

	public bool walkGrus;

	public bool walkFloor;

	public bool walkWater;

	public GameObject granpa;

	public bool shoot;

	public GameObject shootPoint;

	public GameObject player;

	public GameObject playerHitpoint;

	public GameObject granny;

	public float weaponRange;

	public GameObject muzzleFlash;

	public GameObject impactSound;

	public GameObject muzzleSmoke;

	public float shootHitTime;

	public bool bulletHit;

	public float Inaccuracy;

	public float hitAccMin;

	public float hitAccMax;
}
