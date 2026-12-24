using UnityEngine;

public class IOCcam : MonoBehaviour
{
	public string tags;

	public LayerMask layerMsk;

	public int occludeeLayer;

	public int samples;

	public float raysFov;

	public bool preCullCheck;

	public float viewDistance;

	public int hideDelay;

	public bool realtimeShadows;

	public float lod1Distance;

	public float lod2Distance;

	public int lightProbes;

	public float probeRadius;

	private RaycastHit hit;

	private Ray r;

	private int layerMask;

	private IOCcomp iocComp;

	private int haltonIndex;

	private float[] hx;

	private float[] hy;

	private int pixels;

	private Camera cam;

	private Camera rayCaster;

	private CullingGroup cGroup;

	private BoundingSphere[] spheres;

	private int boundingSphereCounter;

	private int currentSphereIndex;

	private int[] sphereIndices;

	private void Awake()
	{
	}

	private void OnApplicationQuit()
	{
	}

	public void AddBoundingSphere(BoundingSphere sphere)
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Unhide(Transform t, RaycastHit hit)
	{
	}

	private float HaltonSequence(int index, int b)
	{
		return 0f;
	}
}
