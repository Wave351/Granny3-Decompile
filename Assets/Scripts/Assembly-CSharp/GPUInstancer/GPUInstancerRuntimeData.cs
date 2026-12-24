using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerRuntimeData
	{
		public GPUInstancerPrototype prototype;

		public List<GPUInstancerPrototypeLOD> instanceLODs;

		public Bounds instanceBounds;

		public float[] lodSizes;

		public float lodBiasApplied;

		[HideInInspector]
		public Matrix4x4[] instanceDataArray;

		public int instanceCount;

		public int bufferSize;

		public ComputeBuffer transformationMatrixVisibilityBuffer;

		public ComputeBuffer argsBuffer;

		public ComputeBuffer instanceLODDataBuffer;

		public uint[] args;

		public bool hasShadowCasterBuffer;

		public Material shadowCasterMaterial;

		public ComputeBuffer shadowArgsBuffer;

		public uint[] shadowArgs;

		public bool transformDataModified;

		public GPUInstancerRuntimeData(GPUInstancerPrototype prototype)
		{
		}

		public virtual void InitializeData()
		{
		}

		public virtual void ReleaseBuffers()
		{
		}

		public virtual void AddLodAndRenderer(Mesh mesh, List<Material> materials, MaterialPropertyBlock mpb, bool castShadows, float lodSize = -1f, MaterialPropertyBlock shadowMPB = null, bool excludeBounds = false, int layer = 0)
		{
		}

		public virtual void AddLod(float screenRelativeTransitionHeight = -1f, bool excludeBounds = false)
		{
		}

		public virtual void AddRenderer(int lod, Mesh mesh, List<Material> materials, Matrix4x4 transformOffset, MaterialPropertyBlock mpb, bool castShadows, int layer = 0, MaterialPropertyBlock shadowMPB = null, Renderer rendererRef = null)
		{
		}

		public virtual void CalculateBounds()
		{
		}

		public virtual bool CreateRenderersFromGameObject(GPUInstancerPrototype prototype)
		{
			return false;
		}

		public virtual bool GenerateLODsFromLODGroup(GPUInstancerPrototype prototype)
		{
			return false;
		}

		public virtual bool CreateRenderersFromMeshRenderers(int lod, GPUInstancerPrototype prototype)
		{
			return false;
		}

		public virtual void GetMeshRenderersOfTransform(Transform objectTransform, List<MeshRenderer> meshRenderers)
		{
		}
	}
}
