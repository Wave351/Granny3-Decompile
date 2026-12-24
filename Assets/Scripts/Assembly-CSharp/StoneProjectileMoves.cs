using UnityEngine;

public partial class StoneProjectileMoves : MonoBehaviour
{
	public float speed;

	public float castRadius;

	public GameObject hitPrefab;

	public LayerMask hitMask;

	private Rigidbody rb;

	private Vector3 previousPosition;

	private bool hasHit;
}
