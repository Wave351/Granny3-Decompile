using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	[ExecuteInEditMode]
	public class GPUInstancerDetailManager : GPUInstancerTerrainManager
	{
		[CompilerGenerated]
		private sealed class _003CFillCellsDetailData_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerDetailManager _003C_003E4__this;

			public Terrain terrain;

			private int _003Ci_003E5__2;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFillCellsDetailData_003Ed__34(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CFillCellsDetailDataCoroutine_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public Vector4 coord;

			public GPUInstancerDetailManager _003C_003E4__this;

			private int _003CstartX_003E5__2;

			private int _003CendX_003E5__3;

			private int _003CendZ_003E5__4;

			private int _003CdetailMapSize_003E5__5;

			private int _003CheightMapSize_003E5__6;

			private int _003Cz_003E5__7;

			private int _003Cx_003E5__8;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CFillCellsDetailDataCoroutine_003Ed__36(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerDetailManager _003C_003E4__this;

			private List<GPUInstancerRuntimeData> _003CruntimeDatas_003E5__2;

			private int _003CtotalCount_003E5__3;

			private int _003Clastbreak_003E5__4;

			private int _003Cr_003E5__5;

			private GPUInstancerRuntimeData _003Crd_003E5__6;

			private int _003CstartIndex_003E5__7;

			private int _003Cc_003E5__8;

			private GPUInstancerDetailCell _003CdetailCell_003E5__9;

			private int _003Ci_003E5__10;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__24(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerDetailManager _003C_003E4__this;

			private List<GPUInstancerRuntimeData> _003CruntimeDatas_003E5__2;

			private int _003CdetailMapSize_003E5__3;

			private int _003CheightMapSize_003E5__4;

			private int _003CdetailResolution_003E5__5;

			private int _003CheightmapResolution_003E5__6;

			private Vector3 _003CterrainSize_003E5__7;

			private ComputeBuffer _003CheightMapBuffer_003E5__8;

			private ComputeBuffer _003CdetailMapBuffer_003E5__9;

			private GPUInstancerDetailCell _003CheightMapCell_003E5__10;

			private int _003CgeneratedBuffers_003E5__11;

			private List<GPUInstancerCell>.Enumerator _003C_003E7__wrap11;

			private GPUInstancerDetailCell _003Ccell_003E5__13;

			private int _003Cr_003E5__14;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__25(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CSetInstanceDataForDetailCells_003Ed__29 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData;

			public List<GPUInstancerPrototype> prototypeList;

			public int detailMapSize;

			public int heightMapSize;

			public int detailResolution;

			public int heightmapResolution;

			public Vector3 terrainSize;

			public GPUInstancerTerrainSettings terrainSettings;

			public ComputeBuffer counterBuffer;

			public int[] counterData;

			public Action callback;

			private int _003CtotalCreated_003E5__2;

			private List<GPUInstancerCell>.Enumerator _003C_003E7__wrap2;

			private GPUInstancerDetailCell _003Ccell_003E5__4;

			private int _003Ci_003E5__5;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CSetInstanceDataForDetailCells_003Ed__29(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		public int detailLayer;

		public bool runInThreads;

		private static ComputeShader _grassInstantiationComputeShader;

		private ComputeBuffer _generatingVisibilityBuffer;

		private bool _triggerEvent;

		private ComputeBuffer counterBuffer;

		private int[] counterData;

		public float[,] threadHeightMapData;

		public List<int[,]> threadDetailMapData;

		public int threadHeightResolution;

		public int threadDetailResolution;

		public override void Awake()
		{
		}

		public override void OnDisable()
		{
		}

		public override void ClearInstancingData()
		{
		}

		public override void GeneratePrototypes(bool forceNew = false)
		{
		}

		public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
		}

		public override void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
		{
		}

		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
		}

		public override void RemoveInstancesInsideBounds(Bounds bounds, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public override void RemoveInstancesInsideCollider(Collider collider, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public override void SetGlobalPositionOffset(Vector3 offsetPosition)
		{
		}

		private static int FixBounds(int value, int max, int failValue)
		{
			return 0;
		}

		public static Matrix4x4[] GetInstanceDataForDetailPrototype(GPUInstancerDetailPrototype detailPrototype, int[] detailMap, float[] heightMapData, int detailMapSize, int heightMapSize, int detailResolution, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount)
		{
			return null;
		}

		private static Matrix4x4[] GetInstanceDataForDetailPrototypeWithComputeShader(GPUInstancerDetailPrototype detailPrototype, int[] detailMap, float[] heightMapData, int detailMapSize, int heightMapSize, int detailResolution, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount, ComputeShader grassInstantiationComputeShader, GPUInstancerTerrainSettings terrainSettings, ComputeBuffer counterBuffer, int[] counterData)
		{
			return null;
		}

		private static ComputeBuffer GetComputeBufferForDetailPrototypeWithComputeShader(GPUInstancerDetailPrototype detailPrototype, int detailMapSize, int heightMapSize, int detailResolution, int heightResolution, Vector3 startPosition, Vector3 terrainSize, int instanceCount, ComputeShader grassInstantiationComputeShader, GPUInstancerTerrainSettings terrainSettings, ComputeBuffer heightMapBuffer, ComputeBuffer detailMapBuffer, ComputeBuffer counterBuffer, int[] counterData)
		{
			return null;
		}

		private static void DispatchDetailComputeShader(ComputeShader grassComputeShader, int grassInstantiationComputeKernelId, ComputeBuffer visibilityBuffer, ComputeBuffer detailMapBuffer, ComputeBuffer heightMapBuffer, Vector4 detailAndHeightMapSize, Vector3 startPosition, Vector3 terrainSize, int detailResolution, int heightResolution, Vector4 detailScale, Texture healthyDryNoiseTexture, float noiseSpread, int instanceID, float detailDensity, ComputeBuffer counterBuffer)
		{
		}

		private void StartCoroutineAlt(IEnumerator routine)
		{
		}

		public override void InitializeSpatialPartitioning()
		{
		}

		[IteratorStateMachine(typeof(_003CGenerateVisibilityBufferFromActiveCellsCoroutine_003Ed__24))]
		private IEnumerator GenerateVisibilityBufferFromActiveCellsCoroutine()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CMergeVisibilityBufferFromActiveCellsCoroutine_003Ed__25))]
		private IEnumerator MergeVisibilityBufferFromActiveCellsCoroutine()
		{
			return null;
		}

		private void GenerateCellsInstanceDataFromTerrain()
		{
		}

		public void FillCellsDetailDataCallBack()
		{
		}

		private void SetInstanceDataForDetailCellsCallback()
		{
		}

		[IteratorStateMachine(typeof(_003CSetInstanceDataForDetailCells_003Ed__29))]
		private static IEnumerator SetInstanceDataForDetailCells(GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData, List<GPUInstancerPrototype> prototypeList, int detailMapSize, int heightMapSize, int detailResolution, int heightmapResolution, Vector3 terrainSize, ComputeBuffer counterBuffer, int[] counterData, GPUInstancerTerrainSettings terrainSettings, Action callback)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CFillCellsDetailData_003Ed__34))]
		public IEnumerator FillCellsDetailData(Terrain terrain)
		{
			return null;
		}

		public void FillCellsDetailDataThread(object parameter)
		{
		}

		[IteratorStateMachine(typeof(_003CFillCellsDetailDataCoroutine_003Ed__36))]
		public IEnumerator FillCellsDetailDataCoroutine(Vector4 coord)
		{
			return null;
		}

		public void SetDetailMapData(List<int[,]> detailMapData)
		{
		}

		public int[,] GetDetailLayer(int layer)
		{
			return null;
		}

		public List<int[,]> GetDetailMapData()
		{
			return null;
		}
	}
}
