using UnityEngine;
using UnityEngine.UI;

public partial class LockpickDoor : MonoBehaviour
{
	public int layerMask;

	public GameObject gameController;

	public Image button;

	public GameObject E_text;

	public GameObject buttonHolder;

	public GameObject buttonAnim;

	public Image lockpickBar;

	public GameObject SeeRay;

	public GameObject LockpickImage;

	public bool lockpicking;

	public bool playerTaken;

	public GameObject player;

	public GameObject joystick;

	public GameObject joystickReset;

	public GameObject crouchButton;

	public GameObject lockpickSound;

	public AudioClip unlockDoorSound;

	public float skillCheck;

	public bool haveFoundLockpick;

	public bool seeLock;

	public bool seeLockFirstTime;

	public GameObject HoldToPickLockText;
}
