using UnityEngine;

// Runs before all other scripts: puts the player back and notes where they are. It needs its own file: Unity ignores the execution order of
// nested classes. See SmoothFrames.
[DefaultExecutionOrder(-32000)]
public class SmoothFramesStepStart : MonoBehaviour
{
	private void Update()
	{
		SmoothFrames.PutBack();
	}

	private void FixedUpdate()
	{
		SmoothFrames.PutBack();
		SmoothFrames.RememberStart();
	}
}
