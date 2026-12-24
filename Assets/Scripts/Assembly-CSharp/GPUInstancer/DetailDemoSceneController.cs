using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	public class DetailDemoSceneController : MonoBehaviour
	{
		private enum CameraModes
		{
			FPMode = 0,
			SpaceshipMode = 1,
			MowerMode = 2
		}

		private enum QualityMode
		{
			Low = 0,
			Mid = 1,
			High = 2
		}

		public GameObject fpController;

		public GameObject spaceshipCamera;

		public GameObject grassMowerCamera;

		public GPUInstancerDetailManager detailManager;

		public bool persistRemoval;

		private GameObject _uiCanvas;

		private GameObject _spaceShipControlsText;

		private GameObject _grassMowerControlsText;

		private GameObject _loadingTerrainDetailsText;

		private Text _currentQualityModeText;

		private Transform _spaceShip;

		private Transform _grassMower;

		private GameObject _activeCameraGO;

		private CameraModes _currentCameraMode;

		private ParticleSystem _spaceShipThrusterGlow;

		private QualityMode _currentQualityMode;

		private List<int[,]> detailMapData;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void SwitchCameraMode()
		{
		}

		private void SetCameraMode(CameraModes cameraMode)
		{
		}

		private void DisableLoadingTerrainDetailsText()
		{
		}

		private void SetQualityMode(QualityMode qualityMode)
		{
		}

		private void SetPrototypesByQuality(QualityMode qualityMode)
		{
		}
	}
}
