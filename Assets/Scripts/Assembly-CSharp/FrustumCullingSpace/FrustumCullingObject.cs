using UnityEngine;

namespace FrustumCullingSpace
{
	public partial class FrustumCullingObject : MonoBehaviour
	{
		private bool turnedOff;

		private int frames;

		private int distanceFrames;

		private bool distanceOk;

		public GameObject mainObject { get; set; }

		public float cameraLeftPad { get; set; }

		public float cameraRightPad { get; set; }

		public float cameraTopPad { get; set; }

		public float cameraBottomPad { get; set; }

		public bool distanceCull { get; set; }

		public float distanceToCull { get; set; }

		public bool prioritizeDistance { get; set; }

		public bool distanceCullOnly { get; set; }

		public bool autoCatchCamera { get; set; }

		public Camera mainCam { get; set; }
	}
}
