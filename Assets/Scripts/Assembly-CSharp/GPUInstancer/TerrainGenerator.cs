using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	public class TerrainGenerator : MonoBehaviour
	{
		public Texture2D groundTexture;

		public Texture2D detailTexture;

		public GameObject FpsController;

		public GameObject FixedCamera;

		private int terrainSize;

		private int terrainCounter;

		private Vector3 terrainShiftX;

		private Vector3 terrainShiftZ;

		private Terrain[] terrainArray;

		private bool isCurrentCameraFixed;

		private float[,,] alphaMap;

		private Color _healthyColor;

		private Color _dryColor;

		private float _noiseSpread;

		private float _ambientOcclusion;

		private float _gradientPower;

		private float _windIdleSway;

		private bool _windWavesOn;

		private float _windWaveTint;

		private float _windWaveSize;

		private float _windWaveSway;

		private Color _windWaveTintColor;

		private bool _isBillboard;

		private bool _useCrossQuads;

		private int _crossQuadCount;

		private float _crossQuadBillboardDistance;

		private Vector4 _scale;

		private bool _isShadowCasting;

		private bool _isFrustumCulling;

		private float _frustumOffset;

		private float _maxDistance;

		private Vector2 _windVector;

		private Image _healthyColorImage;

		private Image _dryColorImage;

		private Slider _noiseSpreadSlider;

		private Slider _ambientOcclusionSlider;

		private Slider _gradientPowerSlider;

		private Slider _windIdleSwaySlider;

		private Toggle _windWavesOnToggle;

		private Slider _windWavesTintSlider;

		private Slider _windWavesSizeSlider;

		private Slider _windWavesSwaySlider;

		private Image _windWavesTintColorImage;

		private Toggle _billboardToggle;

		private Toggle _crossQuadsToggle;

		private Slider _crossQuadsCountSlider;

		private Slider _crossQuadsBillboardDistanceSlider;

		private InputField _scaleMinWidthInput;

		private InputField _scaleMaxWidthInput;

		private InputField _scaleMinHeightInput;

		private InputField _scaleMaxHeightInput;

		private Toggle _isShadowCastingToggle;

		private Toggle _isFrustumCullingToggle;

		private Slider _frustumOffsetSlider;

		private Slider _maxDistanceSlider;

		private InputField _windVectorXInput;

		private InputField _windVectorZInput;

		private Text _helpDescriptionText;

		private Text _helpDescriptionTitleText;

		private Selectable _addTerrainButton;

		private Selectable _removeTerrainButton;

		private Canvas _uiCanvas;

		public static readonly string HELPTEXT_detailHealthyColor;

		public static readonly string HELPTEXT_detailDryColor;

		public static readonly string HELPTEXT_noiseSpread;

		public static readonly string HELPTEXT_ambientOcclusion;

		public static readonly string HELPTEXT_gradientPower;

		public static readonly string HELPTEXT_windIdleSway;

		public static readonly string HELPTEXT_windWavesOn;

		public static readonly string HELPTEXT_windWaveTintColor;

		public static readonly string HELPTEXT_windWaveSize;

		public static readonly string HELPTEXT_windWaveSway;

		public static readonly string HELPTEXT_windWaveTint;

		public static readonly string HELPTEXT_isBillboard;

		public static readonly string HELPTEXT_crossQuads;

		public static readonly string HELPTEXT_quadCount;

		public static readonly string HELPTEXT_billboardDistance;

		public static readonly string HELPTEXT_detailScale;

		public static readonly string HELPTEXT_isShadowCasting;

		public static readonly string HELPTEXT_isFrustumCulling;

		public static readonly string HELPTEXT_frustumOffset;

		public static readonly string HELPTEXT_maxDetailDistance;

		public static readonly string HELPTEXT_windVector;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void AddTerrain()
		{
		}

		public void RemoveTerrain()
		{
		}

		private void AddInstancer(Terrain terrain)
		{
		}

		private void UpdateManagers()
		{
		}

		public void ReInitializeManagers()
		{
		}

		private void SetupUI()
		{
		}

		public void UpdateDetailSettings()
		{
		}

		public void ShowHelpDescription(Text itemTitle)
		{
		}

		public void HideHelpDescription()
		{
		}

		private void ManageButtons()
		{
		}

		private void SwitchCameras()
		{
		}

		private void GenerateTerrain()
		{
		}

		private Terrain InitializeTerrainObject(Vector3 position, int terrainSize, float terrainHeight, int baseTextureResolution = 16, int detailResolutionPerPatch = 16, SplatPrototype[] splatPrototypes = null, DetailPrototype[] detailPrototypes = null)
		{
			return null;
		}

		private TerrainData CreateTerrainData(int terrainSize, float terrainHeight, int baseTextureResolution = 16, int detailResolutionPerPatch = 16, SplatPrototype[] splatPrototypes = null, DetailPrototype[] detailPrototypes = null)
		{
			return null;
		}

		private TerrainLayer[] SplatPrototypesToTerrainLayers(SplatPrototype[] splatPrototypes)
		{
			return null;
		}

		private void SetDetailMap(Terrain terrain)
		{
		}
	}
}
