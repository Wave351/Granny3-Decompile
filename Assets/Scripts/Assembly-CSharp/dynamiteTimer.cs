using UnityEngine;
using UnityEngine.UI;

public partial class dynamiteTimer : MonoBehaviour
{
	[SerializeField]
	private Text countdownText;

	private float startTime;

	public float currentTime;

	private bool updateTime;

	public GameObject Dynamite;

	public GameObject Explosion;

	public AudioClip pipLjud;

	public bool noPip;
}
