using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public class GPUInstancerCameraData
	{
		public Camera mainCamera;

		public GPUInstancerHiZOcclusionGenerator hiZOcclusionGenerator;

		public float[] mvpMatrixFloats;

		public float[] mvpMatrix2Floats;

		public Vector3 cameraPosition;

		public bool hasOcclusionGenerator;

		public float halfAngle;

		public bool renderOnlySelectedCamera;

		public GPUInstancerCameraData()
		{
		}

		public GPUInstancerCameraData(Camera mainCamera)
		{
		}

		public void SetCamera(Camera mainCamera)
		{
		}

		public void CalculateCameraData()
		{
		}

		public void CalculateHalfAngle()
		{
		}

		public Camera GetRenderingCamera()
		{
			return null;
		}
	}
}
