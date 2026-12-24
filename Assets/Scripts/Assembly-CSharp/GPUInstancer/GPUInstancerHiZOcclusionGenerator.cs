using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace GPUInstancer
{
	public class GPUInstancerHiZOcclusionGenerator : MonoBehaviour
	{
		public bool debuggerEnabled;

		public bool debuggerGUIOnTop;

		[Range(0f, 0.1f)]
		public float debuggerOverlay;

		[Range(0f, 16f)]
		public int debuggerMipLevel;

		[Header("For info only, don't change:")]
		public RenderTexture hiZDepthTexture;

		public Texture unityDepthTexture;

		public Vector2 hiZTextureSize;

		[HideInInspector]
		public bool isVREnabled;

		private Camera _mainCamera;

		private bool _isInvalid;

		private GPUIOcclusionCullingType occlusionCullingType;

		private Material _depthBlitMaterial;

		private int _hiZMipLevels;

		private RenderTexture[] _hiZMipLevelTextures;

		private RenderTexture _tempDepthTextureForTex2DArray;

		private bool _isDepthTex2DArray;

		private RawImage _hiZDebugDepthTextureGUIImage;

		private GameObject _hiZOcclusionDebuggerGUI;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Initialize(Camera occlusionCamera = null)
		{
		}

		private void OnEndCameraRenderingSRP(ScriptableRenderContext context, Camera camera)
		{
		}

		private void OnEndCameraRendering(Camera camera)
		{
		}

		private void UpdateTextureWithComputeShader(int offset)
		{
		}

		private void OnEndCameraRenderingBlit(Camera camera)
		{
		}

		private Vector2 GetScreenSize()
		{
			return default;
		}

		private void CreateHiZDepthTexture()
		{
		}

		private void HandleScreenSizeChange()
		{
		}
	}
}
