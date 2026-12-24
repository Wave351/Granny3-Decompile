using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerSettings : ScriptableObject
	{
		[Serializable]
		public class GPUIRenderingSettings
		{
			public GPUIPlatform platform;

			public GPUIMatrixHandlingType matrixHandlingType;

			public GPUIComputeThreadCount computeThreadCount;
		}

		public float versionNo;

		public GPUInstancerShaderBindings shaderBindings;

		public GPUInstancerBillboardAtlasBindings billboardAtlasBindings;

		public ShaderVariantCollection shaderVariantCollection;

		public bool packagesLoaded;

		public bool isHDRP;

		public bool isLWRP;

		public bool isURP;

		public bool isShaderGraphPresent;

		public int instancingBoundsSize;

		private Material _foliageHDRPTemplate;

		public float MAX_DETAIL_DISTANCE;

		public float MAX_TREE_DISTANCE;

		public float MAX_PREFAB_DISTANCE;

		public int MAX_PREFAB_EXTRA_BUFFER_SIZE;

		public bool useCustomPreviewBackgroundColor;

		public Color previewBackgroundColor;

		public bool disableAutoGenerateBillboards;

		public bool disableShaderVariantCollection;

		public bool disableInstanceCountWarning;

		public bool disableAutoShaderConversion;

		public bool disableAutoVariantHandling;

		public bool testBothEyesForVROcclusion;

		public int vrRenderingMode;

		public List<GPUInstancerSettingsExtension> extensionSettings;

		public List<GPUIRenderingSettings> renderingSettingPresets;

		public bool hasCustomRenderingSettings;

		public GPUIRenderingSettings customRenderingSettings;

		public GPUIOcclusionCullingType occlusionCullingType;

		public Material GetFoliageHDRPTemplate()
		{
			return null;
		}

		public void AddExtension(GPUInstancerSettingsExtension extension)
		{
		}

		public static GPUInstancerSettings GetDefaultGPUInstancerSettings()
		{
			return null;
		}

		public virtual void SetDefultBindings()
		{
		}

		public virtual void SetDefaultGPUInstancerShaderBindings()
		{
		}

		public static GPUInstancerShaderBindings GetDefaultGPUInstancerShaderBindings()
		{
			return null;
		}

		public virtual void SetDefaultGPUInstancerBillboardAtlasBindings()
		{
		}

		public static GPUInstancerBillboardAtlasBindings GetDefaultGPUInstancerBillboardAtlasBindings()
		{
			return null;
		}

		public virtual void SetDefaultShaderVariantCollection()
		{
		}

		public static ShaderVariantCollection GetDefaultShaderVariantCollection()
		{
			return null;
		}

		public virtual void SetDefaultShaderVariants()
		{
		}

		public virtual void AddShaderVariantToCollection(string shaderName, string extensionCode = null)
		{
		}

		public virtual void AddShaderVariantToCollection(Material material, string extensionCode = null)
		{
		}

		public GPUIMatrixHandlingType GetMatrixHandlingType(GPUIPlatform platform)
		{
			return GPUIMatrixHandlingType.Default;
		}

		public GPUIComputeThreadCount GetComputeThreadCount(GPUIPlatform platform)
		{
			return GPUIComputeThreadCount.x64;
		}

		public bool IsStandardRenderPipeline()
		{
			return false;
		}
	}
}
