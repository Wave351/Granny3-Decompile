using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	public class AddRuntimeCreatedGameObjects : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CAddRemoveAtRuntime_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AddRuntimeCreatedGameObjects _003C_003E4__this;

			private IEnumerator _003C_003E7__wrap1;

			private PrimitiveType _003CprimitiveType_003E5__3;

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
			public _003CAddRemoveAtRuntime_003Ed__6(int _003C_003E1__state)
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

		public GPUInstancerPrefabManager prefabManager;

		public Material material;

		private List<GameObject> instanceList;

		private GPUInstancerPrefabPrototype prototype;

		private GameObject prototypeGameObject;

		private void Start()
		{
		}

		[IteratorStateMachine(typeof(_003CAddRemoveAtRuntime_003Ed__6))]
		private IEnumerator AddRemoveAtRuntime()
		{
			return null;
		}

		public void ClearInstances()
		{
		}

		public void SetMaterial()
		{
		}
	}
}
