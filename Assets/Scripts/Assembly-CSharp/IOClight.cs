using UnityEngine;

public class IOClight : IOCcomp
{
	public int Probes;

	public float ProbeRadius;

	private int probes;

	private float probeRadius;

	private GameObject go;

	private RaycastHit hit;

	private Vector3 hitPoint;

	private SphereCollider probe;

	private Vector3 center;

	private float range;

	private float angle;

	private Ray ray;

	private Vector3 rayDir;

	private int counter;

	private IOCcam iocCam;

	private int frameInterval;

	private bool hidden;

	private Transform parent;

	private int currentLayer;

	private Vector2 rndPoint;

	private GameObject prefab;

	private RaycastHit h;

	private Ray r;

	private Vector3 p;

	private void Awake()
	{
	}

	public override void Init()
	{
	}

	private void Start()
	{
	}

	public void Initialize()
	{
	}

	public void UpdateValues()
	{
	}

	public override void UnHide(RaycastHit hit)
	{
	}

	public void Hide()
	{
	}

	private void Update()
	{
	}
}
