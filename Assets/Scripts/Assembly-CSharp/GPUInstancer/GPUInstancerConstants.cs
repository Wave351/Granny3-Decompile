using UnityEngine;

namespace GPUInstancer
{
	public static class GPUInstancerConstants
	{
		public static class BufferToTextureKernelPoperties
		{
			public static readonly int TRANSFORMATION_MATRIX_TEXTURE;
		}

		public static class VisibilityKernelPoperties
		{
			public static readonly int TRANSFORMATION_MATRIX_BUFFER;

			public static readonly int INSTANCE_LOD_BUFFER;

			public static readonly int[] TRANSFORMATION_MATRIX_APPEND_BUFFERS;

			public static readonly int INSTANCE_DATA_BUFFER;

			public static readonly int RENDERER_TRANSFORM_OFFSET;

			public static readonly int BUFFER_PARAMETER_MVP_MATRIX;

			public static readonly int BUFFER_PARAMETER_MVP_MATRIX2;

			public static readonly int BUFFER_PARAMETER_BOUNDS_CENTER;

			public static readonly int BUFFER_PARAMETER_BOUNDS_EXTENTS;

			public static readonly int BUFFER_PARAMETER_FRUSTUM_CULL_SWITCH;

			public static readonly int BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_SIZE;

			public static readonly int BUFFER_PARAMETER_FRUSTUM_OFFSET;

			public static readonly int BUFFER_PARAMETER_MIN_VIEW_DISTANCE;

			public static readonly int BUFFER_PARAMETER_MAX_VIEW_DISTANCE;

			public static readonly int BUFFER_PARAMETER_CAMERA_POSITION;

			public static readonly int BUFFER_PARAMETER_BUFFER_SIZE;

			public static readonly int BUFFER_PARAMETER_OCCLUSION_OFFSET;

			public static readonly int BUFFER_PARAMETER_OCCLUSION_ACCURACY;

			public static readonly int BUFFER_PARAMETER_SHADOW_DISTANCE;

			public static readonly int BUFFER_PARAMETER_LOD_SIZES;

			public static readonly int BUFFER_PARAMETER_LOD_SHIFT;

			public static readonly int BUFFER_PARAMETER_LOD_APPEND_INDEX;

			public static readonly int BUFFER_PARAMETER_LOD_COUNT;

			public static readonly int BUFFER_PARAMETER_LOD_LEVEL;

			public static readonly int BUFFER_PARAMETER_HALF_ANGLE;

			public static readonly int BUFFER_PARAMETER_ANIMATE_CROSS_FADE;

			public static readonly int BUFFER_PARAMETER_DELTA_TIME;

			public static readonly int BUFFER_PARAMETER_FADE_LEVEL_MULTIPLIER;

			public static readonly int BUFFER_PARAMETER_OCCLUSION_CULL_SWITCH;

			public static readonly int BUFFER_PARAMETER_HIERARCHICAL_Z_TEXTURE_MAP;

			public static readonly int BUFFER_PARAMETER_MIN_CULLING_DISTANCE;

			public static readonly int BUFFER_PARAMETER_SHADOW_LOD_MAP;

			public static readonly int BUFFER_PARAMETER_CULL_SHADOW;
		}

		public static class SetDataKernelProperties
		{
			public static readonly int BUFFER_PARAMETER_MANAGED_BUFFER_DATA;

			public static readonly int BUFFER_PARAMETER_COMPUTE_BUFFER_START_INDEX;

			public static readonly int BUFFER_PARAMETER_COUNT;

			public static readonly int BUFFER_PARAMETER_DATA_TO_SET;
		}

		public static class CopyTextureKernelProperties
		{
			public static readonly int SOURCE_TEXTURE;

			public static readonly int DESTINATION_TEXTURE;

			public static readonly int OFFSET_X;

			public static readonly int SOURCE_SIZE_X;

			public static readonly int SOURCE_SIZE_Y;

			public static readonly int DESTINATION_SIZE_X;

			public static readonly int DESTINATION_SIZE_Y;

			public static readonly int REVERSE_Z;
		}

		public static class GrassKernelProperties
		{
			public static readonly int DETAIL_MAP_DATA_BUFFER;

			public static readonly int HEIGHT_MAP_DATA_BUFFER;

			public static readonly int COUNTER_BUFFER;

			public static readonly int TERRAIN_DETAIL_RESOLUTION_DATA;

			public static readonly int TERRAIN_HEIGHT_RESOLUTION_DATA;

			public static readonly int GRASS_START_POSITION_DATA;

			public static readonly int TERRAIN_SIZE_DATA;

			public static readonly int DETAIL_SCALE_DATA;

			public static readonly int DETAIL_AND_HEIGHT_MAP_SIZE_DATA;

			public static readonly int HEALTHY_DRY_NOISE_TEXTURE;

			public static readonly int NOISE_SPREAD;

			public static readonly int DETAIL_UNIQUE_VALUE;

			public static readonly int DETAIL_DENSITY;
		}

		public static class TreeKernelProperties
		{
			public static readonly int TREE_DATA;

			public static readonly int TREE_SCALES;

			public static readonly int TERRAIN_POSITION;

			public static readonly int IS_APPLY_ROTATION;

			public static readonly int IS_APPLY_TERRAIN_HEIGHT;

			public static readonly int PROTOTYPE_INDEX;
		}

		public static class RuntimeModificationKernelProperties
		{
			public static readonly int BUFFER_PARAMETER_POSITION_OFFSET;

			public static readonly int BUFFER_PARAMETER_MODIFIER_TRANSFORM;

			public static readonly int BUFFER_PARAMETER_MODIFIER_RADIUS;

			public static readonly int BUFFER_PARAMETER_MODIFIER_HEIGHT;

			public static readonly int BUFFER_PARAMETER_MODIFIER_AXIS;
		}

		private static GPUInstancerSettings _gpuiSettings;

		public static readonly Matrix4x4 zeroMatrix;

		public static readonly int STRIDE_SIZE_MATRIX4X4;

		public static readonly int STRIDE_SIZE_BOOL;

		public static readonly int STRIDE_SIZE_INT;

		public static readonly int STRIDE_SIZE_FLOAT;

		public static readonly int STRIDE_SIZE_FLOAT4;

		public static float COMPUTE_SHADER_THREAD_COUNT;

		public static float COMPUTE_SHADER_THREAD_COUNT_2D;

		public static int COMPUTE_MAX_LOD_BUFFER;

		public static int TEXTURE_MAX_SIZE;

		public static bool DETAIL_STORE_INSTANCE_DATA;

		public static readonly string GUID_COMPUTE_PLATFORM_DEFINES;

		public static readonly string GUID_CGINC_PLATFORM_DEPENDENT;

		public static readonly string[] CAMERA_COMPUTE_KERNELS;

		public static readonly string[] VISIBILITY_COMPUTE_KERNELS;

		public static readonly string CAMERA_COMPUTE_RESOURCE_PATH;

		public static readonly string CAMERA_VR_COMPUTE_RESOURCE_PATH;

		public static readonly string VISIBILITY_COMPUTE_RESOURCE_PATH;

		public static readonly string VISIBILITY_COMPUTE_RESOURCE_PATH_VULKAN;

		public static readonly string BUFFER_TO_TEXTURE_COMPUTE_RESOURCE_PATH;

		public static readonly string BUFFER_TO_TEXTURE_KERNEL;

		public static readonly int BUFFER_COROUTINE_STEP_NUMBER;

		public static int DETAIL_BUFFER_MERGE_FRAME_LIMIT;

		public static readonly string COMPUTE_SET_DATA_PARTIAL_RESOURCE_PATH;

		public static readonly string COMPUTE_SET_DATA_PARTIAL_KERNEL;

		public static readonly string COMPUTE_SET_DATA_SINGLE_KERNEL;

		public static ComputeShader computeBufferSetDataPartial;

		public static int computeBufferSetDataPartialKernelId;

		public static int computeBufferSetDataSingleKernelId;

		public static readonly string COMPUTE_BILLBOARD_RESOURCE_PATH;

		public static readonly string COMPUTE_BILLBOARD_DILATION_KERNEL;

		public static readonly string COMPUTE_TEXTURE_UTILS_PATH;

		public static readonly string COMPUTE_COPY_TEXTURE_KERNEL;

		public static ComputeShader computeTextureUtils;

		public static int computeTextureUtilsCopyTextureId;

		public static readonly string GRASS_INSTANTIATION_KERNEL;

		public static readonly string GRASS_INSTANTIATION_RESOURCE_PATH;

		public static readonly string TREE_INSTANTIATION_KERNEL;

		public static readonly string TREE_INSTANTIATION_RESOURCE_PATH;

		public static readonly string COMPUTE_RUNTIME_MODIFICATION_RESOURCE_PATH;

		public static readonly string COMPUTE_TRANSFORM_OFFSET_KERNEL;

		public static readonly string COMPUTE_REMOVE_INSIDE_BOUNDS_KERNEL;

		public static readonly string COMPUTE_REMOVE_INSIDE_BOX_KERNEL;

		public static readonly string COMPUTE_REMOVE_INSIDE_SPHERE_KERNEL;

		public static readonly string COMPUTE_REMOVE_INSIDE_CAPSULE_KERNEL;

		public static ComputeShader computeRuntimeModification;

		public static int computeBufferTransformOffsetId;

		public static int computeRemoveInsideBoundsId;

		public static int computeRemoveInsideBoxId;

		public static int computeRemoveInsideSphereId;

		public static int computeRemoveInsideCapsuleId;

		public static readonly string SHADER_UNITY_STANDARD;

		public static readonly string SHADER_UNITY_STANDARD_SPECULAR;

		public static readonly string SHADER_UNITY_STANDARD_ROUGHNESS;

		public static readonly string SHADER_UNITY_VERTEXLIT;

		public static readonly string SHADER_UNITY_SPEED_TREE;

		public static readonly string SHADER_UNITY_SPEED_TREE_URP;

		public static readonly string SHADER_UNITY_SPEED_TREE_8;

		public static readonly string SHADER_UNITY_SPEED_TREE_8_URP;

		public static readonly string SHADER_UNITY_TREE_CREATOR_BARK;

		public static readonly string SHADER_UNITY_TREE_CREATOR_BARK_OPTIMIZED;

		public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES;

		public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_OPTIMIZED;

		public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_FAST;

		public static readonly string SHADER_UNITY_TREE_CREATOR_LEAVES_FAST_OPTIMIZED;

		public static readonly string SHADER_UNITY_TREE_SOFT_OCCLUSION_BARK;

		public static readonly string SHADER_UNITY_TREE_SOFT_OCCLUSION_LEAVES;

		public static readonly string SHADER_UNITY_INTERNAL_ERROR;

		public static readonly string SHADER_GPUI_STANDARD;

		public static readonly string SHADER_GPUI_STANDARD_SPECULAR;

		public static readonly string SHADER_GPUI_STANDARD_ROUGHNESS;

		public static readonly string SHADER_GPUI_VERTEXLIT;

		public static readonly string SHADER_GPUI_FOLIAGE;

		public static readonly string SHADER_GPUI_FOLIAGE_LWRP;

		public static readonly string SHADER_GPUI_FOLIAGE_HDRP;

		public static readonly string SHADER_GPUI_FOLIAGE_URP;

		public static readonly string SHADER_GPUI_SHADOWS_ONLY;

		public static readonly string SHADER_GPUI_HIZ_OCCLUSION_GENERATOR;

		public static readonly string SHADER_GPUI_HIZ_OCCLUSION_DEBUGGER;

		public static readonly string SHADER_GPUI_SPEED_TREE;

		public static readonly string SHADER_GPUI_SPEED_TREE_8;

		public static readonly string SHADER_GPUI_TREE_PROXY;

		public static readonly string SHADER_GPUI_TREE_CREATOR_BARK;

		public static readonly string SHADER_GPUI_TREE_CREATOR_BARK_OPTIMIZED;

		public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES;

		public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_OPTIMIZED;

		public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_FAST;

		public static readonly string SHADER_GPUI_TREE_CREATOR_LEAVES_FAST_OPTIMIZED;

		public static readonly string SHADER_GPUI_TREE_SOFT_OCCLUSION_BARK;

		public static readonly string SHADER_GPUI_TREE_SOFT_OCCLUSION_LEAVES;

		public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_TREE;

		public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_TREECREATOR;

		public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_SOFTOCCLUSION;

		public static readonly string SHADER_GPUI_BILLBOARD_2D_RENDERER_STANDARD;

		public static readonly string SHADER_GPUI_BILLBOARD_ALBEDO_BAKER;

		public static readonly string SHADER_GPUI_BILLBOARD_NORMAL_BAKER;

		public static readonly string DEFAULT_PATH_GUID;

		public static readonly string RESOURCES_PATH;

		public static readonly string SETTINGS_PATH;

		public static readonly string SHADERS_PATH;

		public static readonly string EDITOR_TEXTURES_PATH;

		public static readonly string NOISE_TEXTURES_PATH;

		public static readonly string GPUI_SETTINGS_DEFAULT_NAME;

		public static readonly string SHADER_BINDINGS_DEFAULT_NAME;

		public static readonly string BILLBOARD_ATLAS_BINDINGS_DEFAULT_NAME;

		public static readonly string SHADER_VARIANT_COLLECTION_DEFAULT_NAME;

		public static readonly string PROTOTYPES_TERRAIN_PATH;

		public static readonly string PROTOTYPES_PREFAB_PATH;

		public static readonly string PROTOTYPES_BILLBOARD_TEXTURES_PATH;

		public static readonly string PROTOTYPES_SHADERS_PATH;

		public static readonly string PROTOTYPES_SERIALIZED_PATH;

		public static readonly string FOLIAGE_SHADER_LWRP_PACKAGE_PATH;

		public static readonly string FOLIAGE_SHADER_URP_PACKAGE_PATH;

		public static readonly string FOLIAGE_SHADER_HDRP_PACKAGE_PATH;

		public static readonly string FOLIAGE_SHADER_HDRP_TEMPLATE_MATERIAL_PATH;

		private static string _defaultPath;

		public static readonly string DEFAULT_HEALTHY_DRY_NOISE;

		public static readonly string DEFAULT_WIND_WAVE_NOISE;

		public static readonly string TEXT_PREFAB_TYPE_WARNING_TITLE;

		public static readonly string TEXT_PREFAB_TYPE_WARNING;

		public static readonly string TEXT_TREE_PREFAB_TYPE_WARNING;

		public static readonly string TEXT_PREFAB_TYPE_WARNING_3D;

		public static readonly string TEXT_OK;

		public static readonly string TEXT_deleteConfirmation;

		public static readonly string TEXT_deleteBillboard;

		public static readonly string TEXT_keepTextures;

		public static readonly string TEXT_delete;

		public static readonly string ERRORTEXT_cameraNotFound;

		public static readonly int DEBUG_INFO_SIZE;

		public static readonly string ERRORTEXT_shaderGraph;

		public static GPUInstancerSettings gpuiSettings
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static void SetupComputeSetDataPartial()
		{
		}

		public static void SetupComputeTextureUtils()
		{
		}

		public static void SetupComputeRuntimeModification()
		{
		}

		public static string GetDefaultPath()
		{
			return null;
		}
	}
}
