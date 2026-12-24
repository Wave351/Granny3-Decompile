using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	[ExecuteInEditMode]
	public class GPUInstancerTreeManager : GPUInstancerTerrainManager
	{
		[CompilerGenerated]
		private sealed class _003CReplaceUnityTrees_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerTreeManager _003C_003E4__this;

			private Vector4[] _003CtreeScales_003E5__2;

			private int[] _003CinstanceCounts_003E5__3;

			private List<Vector4> _003CtreeDataList_003E5__4;

			private int _003CinstanceTotal_003E5__5;

			private ComputeBuffer _003CtreeDataBuffer_003E5__6;

			private ComputeBuffer _003CtreeScalesBuffer_003E5__7;

			private ComputeBuffer _003CcounterBuffer_003E5__8;

			private uint[] _003CemptyCounterData_003E5__9;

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
			public _003CReplaceUnityTrees_003Ed__9(int _003C_003E1__state)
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

		private static ComputeShader _treeInstantiationComputeShader;

		public bool initializeWithCoroutine;

		private bool _isCoroutineActive;

		public override void Awake()
		{
		}

		public override void Update()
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

		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
		}

		[IteratorStateMachine(typeof(_003CReplaceUnityTrees_003Ed__9))]
		public IEnumerator ReplaceUnityTrees()
		{
			return null;
		}
	}
}
