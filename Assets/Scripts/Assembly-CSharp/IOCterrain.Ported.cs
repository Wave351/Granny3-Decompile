// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class IOCterrain
{
	private void Awake()
	{
		Init();
	}

	public override void Init()
	{
		iocCam = Camera.main.GetComponent<IOCcam>();
		terrain = GetComponent<Terrain>();
		enabled = true;
	}

	private void Start()
	{
		terrain.enabled = false;
	}

	private void Update()
	{
		uint n = (uint)(Time.frameCount & -2147483645);
		if ((int)n < 0)
		{
			n = (n - 1 | 4294967292) + 1;
		}
		frameInterval = (int)n;
		if (n == 0 && !hidden)
		{
			if (iocCam.hideDelay < Time.frameCount - counter)
			{
				terrain.enabled = false;
				hidden = true;
			}
		}
	}

	public void Hide()
	{
		terrain.enabled = false;
		hidden = true;
	}

	public override void UnHide(RaycastHit hit)
	{
		counter = Time.frameCount;
		terrain.enabled = true;
		hidden = false;
	}
}
