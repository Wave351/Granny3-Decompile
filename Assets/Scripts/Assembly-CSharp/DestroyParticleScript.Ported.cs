// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class DestroyParticleScript
{
	private void Start()
	{
		ParticleSystem.MainModule main = GetComponent<ParticleSystem>().main;
		UnityEngine.Object.Destroy(gameObject, main.duration + main.startLifetime.constantMax);
	}
}
