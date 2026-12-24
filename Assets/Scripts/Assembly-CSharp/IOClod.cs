using UnityEngine;
using UnityEngine.Rendering;

public class IOClod : IOCcomp
{
	public bool Static;

	public bool Occludee;

	public float Lod1;

	public float Lod2;

	public float LodMargin;

	public bool LodOnly;

	private int currentLayer;

	private Vector3 hitPoint;

	private float lod_1;

	private float lod_2;

	private float lodMargin;

	private bool realtimeShadows;

	private IOCcam iocCam;

	private int counter;

	private Renderer[] rs0;

	private Renderer[] rs1;

	private Renderer[] rs2;

	private Renderer[] rs;

	private bool hidden;

	private int currentLod;

	private float prevDist;

	private float distOffset;

	private int lods;

	private float dt;

	private float hitTimeOffset;

	private float prevHitTime;

	private bool sleeping;

	private ShadowCastingMode[] originalShadowCastingMode;

	private float distanceFromCam;

	private float shadowDistance;

	private int frameInterval;

	private RaycastHit h;

	private Ray r;

	private bool visible;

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

	private void Update()
	{
	}

	public void UpdateValues()
	{
	}

	public override void UnHide(RaycastHit h)
	{
	}

	public void ShowLod(float d)
	{
	}

	public void Hide()
	{
	}

	public void HideAll()
	{
	}

	private BoundingSphere GetBoundingSphere(Renderer[] renderers)
	{
		return default;
	}

	private float GetLODmargin(Renderer[] renderers)
	{
		return 0f;
	}
}
