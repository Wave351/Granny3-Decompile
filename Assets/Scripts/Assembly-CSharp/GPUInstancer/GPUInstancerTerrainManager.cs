using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public abstract class GPUInstancerTerrainManager : GPUInstancerManager
	{
		[SerializeField]
		private Terrain _terrain;

		[SerializeField]
		public List<Terrain> additionalTerrains;

		[NonSerialized]
		protected List<Terrain> _terrains;

		public GPUInstancerTerrainSettings terrainSettings;

		protected bool replacingInstances;

		protected bool initalizingInstances;

		protected bool _requiresTerrainUpdate;

		private Queue<Terrain> _terrainsToAdd;

		private Queue<Terrain> _terrainsToRemove;

		public Terrain terrain => null;

		public override void Awake()
		{
		}

		public override void Update()
		{
		}

		public override void OnDestroy()
		{
		}

		public override void Reset()
		{
		}

		public virtual void SetupManagerWithTerrain(Terrain terrain)
		{
		}

		public GPUInstancerTerrainProxy AddProxyToTerrain()
		{
			return null;
		}

		private GPUInstancerTerrainSettings GenerateTerrainSettings(Terrain terrain, GameObject gameObject)
		{
			return null;
		}

		private static void RemoveTerrainSettings(GPUInstancerTerrainSettings terrainSettings)
		{
		}

		public virtual void UpdateTerrains()
		{
		}

		public virtual void AddTerrain(Terrain newTerrain)
		{
		}

		public virtual void RemoveTerrain(Terrain terrainToRemove)
		{
		}

		public List<Terrain> GetTerrains()
		{
			return null;
		}
	}
}
