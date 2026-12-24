// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class RotateCamera
{
	private void Start()
	{

	}

	private void Update()
	{
		transform.Rotate(-(Time.deltaTime * (MouseRotateSpeed * Input.GetAxis("Mouse Y"))), Time.deltaTime * MouseRotateSpeed * Input.GetAxis("Mouse X"), 0f);
		Vector3 eulerAngles = Camera.main.transform.eulerAngles;
		transform.eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, 0f);
	}

	public RotateCamera()
	{
		MouseRotateSpeed = 80f;
	}
}
