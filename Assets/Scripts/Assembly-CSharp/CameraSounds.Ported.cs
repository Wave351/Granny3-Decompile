// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class CameraSounds
{
	public virtual void TurnOnCam()
	{
		AudioSource.PlayClipAtPoint(turnOnCameras, transform.position);
	}

	public virtual void SwitchCam()
	{
		AudioSource.PlayClipAtPoint(switchCam, transform.position);
	}
}
