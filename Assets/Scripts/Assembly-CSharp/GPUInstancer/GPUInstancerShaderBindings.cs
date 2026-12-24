using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerShaderBindings : ScriptableObject
	{
		public List<ShaderInstance> shaderInstances;

		private static readonly List<string> _standardUnityShaders;

		private static readonly List<string> _standardUnityShadersGPUI;

		private static readonly List<string> _extraGPUIShaders;

		public List<GPUInstancerShaderBindingsExtension> shaderBindingsExtensions;

		public virtual bool HasExtension(string extensionCode)
		{
			return false;
		}

		public virtual void AddExtension(GPUInstancerShaderBindingsExtension extension)
		{
		}

		public virtual GPUInstancerShaderBindingsExtension GetExtension(string extensionCode)
		{
			return null;
		}

		public virtual Shader GetInstancedShader(string shaderName, string extensionCode = null)
		{
			return null;
		}

		public virtual Material GetInstancedMaterial(Material originalMaterial, string extensionCode = null)
		{
			return null;
		}

		public virtual void ResetShaderInstances()
		{
		}

		public virtual void ClearEmptyShaderInstances()
		{
		}

		public virtual void AddShaderInstance(string name, Shader instancedShader, bool isOriginalInstanced = false, string extensionCode = null)
		{
		}

		public virtual bool IsShadersInstancedVersionExists(string shaderName, string extensionCode = null)
		{
			return false;
		}
	}
}
