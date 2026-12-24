using System;
using UnityEngine;

[Serializable]
public partial class Footsteps : MonoBehaviour
{
	public AudioClip[] footstepConcreteSticky;

	public AudioClip[] footstepConcrete;

	public AudioClip[] footstepWater;

	public AudioClip[] footstepGrus;

	public AudioClip[] footstepMatta;

	public bool isWalking;

	public bool walkConcrete;

	public bool walkGrus;

	public bool walkWater;

	public GameObject headBob;

	public bool hurt;

	public bool morehurt;

	public bool playerNotMoving;

	public bool playerCrouching;

	public AudioClip PCaught;

	public AudioClip playerHit;
}
