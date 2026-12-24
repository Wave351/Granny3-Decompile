// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SetRenderQueue
{
	protected void Awake()
	{
		Material[] materials = GetComponent<Renderer>().materials;
		int n = 16;
		int n2 = 0;
		for (; n2 < materials.Length && n2 < m_queues.Length; n2 += 1)
		{
			materials[n2].renderQueue = m_queues[n2];
			n += 4;
		}
	}

	public SetRenderQueue()
	{
		m_queues = new int[] { 3000 };
	}
}
