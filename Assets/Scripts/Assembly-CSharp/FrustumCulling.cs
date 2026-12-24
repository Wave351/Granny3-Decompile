using UnityEngine;

[DisallowMultipleComponent]
public partial class FrustumCulling : MonoBehaviour
{
	public bool autoCatchCamera;

	public Camera mainCam;

	public float cameraLeftPad;

	public float cameraRightPad;

	public float cameraTopPad;

	public float cameraBottomPad;

	public bool autoBuildObjects;

	public bool distanceCull;

	public float distanceToCull;

	public bool prioritizeDistance;

	public bool distanceCullOnly;

	private GameObject go;
}
