using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerRenderer
	{
		public Mesh mesh;

		public List<Material> materials;

		public Matrix4x4 transformOffset;

		public int argsBufferOffset;

		public MaterialPropertyBlock mpb;

		public MaterialPropertyBlock shadowMPB;

		public int layer;

		public bool castShadows;

		public Renderer rendererRef;
	}
}
