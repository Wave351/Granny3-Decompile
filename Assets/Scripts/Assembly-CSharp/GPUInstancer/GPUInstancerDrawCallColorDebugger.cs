using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerDrawCallColorDebugger : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CColorLODs_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GPUInstancerDrawCallColorDebugger _003C_003E4__this;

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
			public _003CColorLODs_003Ed__8(int _003C_003E1__state)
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

		public GPUInstancerManager gPUIManager;

		public List<Color> drawCallColors;

		public bool removeMainTextureWhenColored;

		private Dictionary<Material, Color> _previousColors;

		private Dictionary<Material, Texture> _previousTextures;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Reset()
		{
		}

		[IteratorStateMachine(typeof(_003CColorLODs_003Ed__8))]
		private IEnumerator ColorLODs()
		{
			return null;
		}

		public void ChangeDrawCallColors()
		{
		}

		private void ResetColors()
		{
		}
	}
}
