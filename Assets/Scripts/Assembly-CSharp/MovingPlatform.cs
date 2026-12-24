using UnityEngine;

public partial class MovingPlatform : MonoBehaviour
{
	public Vector3[] points;

	public int point_number;

	private Vector3 current_target;

	public float tolerance;

	public float speed;

	public float delay_time;

	private float delay_start;

	public bool automatic;

	public GameObject soundHolder;

	public bool soundPlaying;
}
