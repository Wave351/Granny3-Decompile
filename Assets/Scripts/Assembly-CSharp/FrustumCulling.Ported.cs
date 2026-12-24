// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using FrustumCullingSpace;
using UnityEngine;

public partial class FrustumCulling
{
	private void Awake()
	{
		if (autoCatchCamera)
		{
			mainCam = Camera.main;
		}
		if (autoBuildObjects)
		{
			BuildObjects();
		}
	}

	public void BuildObjects()
	{
		GameObject gameObject2 = new GameObject();
		go = gameObject2;
		gameObject2.name = "FrustumCullingObject";
		go.transform.position = transform.position;
		if (go.GetComponent<FrustumCullingObject>() == null)
		{
			go.AddComponent<FrustumCullingObject>();
		}
		FrustumCullingObject frustumCullingObject = go.GetComponent<FrustumCullingObject>();
		frustumCullingObject.mainObject = gameObject;
		frustumCullingObject.cameraLeftPad = cameraLeftPad;
		frustumCullingObject.cameraRightPad = cameraRightPad;
		frustumCullingObject.cameraTopPad = cameraTopPad;
		frustumCullingObject.cameraBottomPad = cameraBottomPad;
		frustumCullingObject.distanceCull = distanceCull;
		frustumCullingObject.prioritizeDistance = prioritizeDistance;
		frustumCullingObject.distanceToCull = distanceToCull;
		frustumCullingObject.distanceCullOnly = distanceCullOnly;
		frustumCullingObject.autoCatchCamera = autoCatchCamera;
		if (mainCam != null)
		{
			frustumCullingObject.mainCam = mainCam;
		}
	}

	public FrustumCulling()
	{
		autoCatchCamera = true;
		cameraLeftPad = -0.3f;
		cameraRightPad = 1.3f;
		cameraTopPad = -0.3f;
		cameraBottomPad = 1.3f;
		autoBuildObjects = true;
	}
}
