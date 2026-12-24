using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerPrototypeLOD
	{
		public List<GPUInstancerRenderer> renderers;

		public ComputeBuffer transformationMatrixAppendBuffer;

		public ComputeBuffer shadowAppendBuffer;

		public bool excludeBounds;

		public RenderTexture transformationMatrixAppendTexture;

		public RenderTexture shadowAppendTexture;

		public int argsBufferOffset => 0;
	}
}
