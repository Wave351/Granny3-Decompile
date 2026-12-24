// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class Joystick
{
	public virtual void Start()
	{

	}

	static Joystick()
	{
		tapTimeDelta = 0.3f;
	}

	public Joystick()
	{
		deadZone = Vector2.zero;
		lastFingerId = -1;
		firstDeltaTime = 0.5f;
		Boundary boundary = new Boundary();
		boundary.min = Vector2.zero;
		boundary.max = Vector2.zero;
		guiBoundary = boundary;
	}
}
