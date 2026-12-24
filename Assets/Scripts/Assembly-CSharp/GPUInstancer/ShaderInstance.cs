using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public class ShaderInstance
	{
		public string name;

		public Shader instancedShader;

		public string modifiedDate;

		public bool isOriginalInstanced;

		public string extensionCode;

		public ShaderInstance(string name, Shader instancedShader, bool isOriginalInstanced, string extensionCode = null)
		{
		}

		public virtual void Regenerate()
		{
		}
	}
}
