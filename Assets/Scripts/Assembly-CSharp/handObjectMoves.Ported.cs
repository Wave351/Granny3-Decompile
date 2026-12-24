// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class handObjectMoves
{
	private void Start()
	{
		Vector3 position = transform.position;
		Vector3 position2 = goFollow.transform.position;
		vectOffset = position - position2;
	}

	private void Update()
	{
		transform.position = goFollow.transform.position + vectOffset;
		transform.rotation = Quaternion.Slerp(transform.rotation, goFollow.transform.rotation, Time.deltaTime * speed);
	}

	public handObjectMoves()
	{
		speed = 3f;
	}
}
