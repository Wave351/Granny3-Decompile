using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	public class PrefabsWithoutGameObjects : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CUpdateColors_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PrefabsWithoutGameObjects _003C_003E4__this;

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
			public _003CUpdateColors_003Ed__20(int _003C_003E1__state)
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
		private sealed class _003CUpdatePositions_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PrefabsWithoutGameObjects _003C_003E4__this;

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
			public _003CUpdatePositions_003Ed__18(int _003C_003E1__state)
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
		private sealed class _003CUpdateScale_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PrefabsWithoutGameObjects _003C_003E4__this;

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
			public _003CUpdateScale_003Ed__19(int _003C_003E1__state)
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

		public GPUInstancerPrefabManager prefabManager;

		public GPUInstancerPrefab prefab;

		public int bufferSize;

		public Button addSphere;

		public Button removeSphere;

		public Button clearSphere;

		public Text sphereCountText;

		public Text positionUpdateFrequencyText;

		public Text scaleUpdateFrequencyText;

		public Text colorUpdateFrequencyText;

		public string bufferName;

		private Matrix4x4[] _matrix4x4Array;

		private int sphereCount;

		private float positionUpdateFrequency;

		private float scaleUpdateFrequency;

		private float colorUpdateFrequency;

		private Vector4[] variationData;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CUpdatePositions_003Ed__18))]
		private IEnumerator UpdatePositions()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CUpdateScale_003Ed__19))]
		private IEnumerator UpdateScale()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CUpdateColors_003Ed__20))]
		private IEnumerator UpdateColors()
		{
			return null;
		}

		private void AddMatrix4x4ToArray(int instanceCount)
		{
		}

		private void RemoveMatrix4x4FromArray(int instanceCount)
		{
		}

		private void CheckButtonsAvailablity()
		{
		}

		public void SetPositionUpdateFrequency(float updateInterval)
		{
		}

		public void SetScaleUpdateFrequency(float updateInterval)
		{
		}

		public void SetColorUpdateFrequency(float updateInterval)
		{
		}

		public void AddSpheres()
		{
		}

		public void RemoveSpheres()
		{
		}

		public void ClearSpheres()
		{
		}
	}
}
