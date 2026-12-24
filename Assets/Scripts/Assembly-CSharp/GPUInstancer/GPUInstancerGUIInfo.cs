using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerGUIInfo : MonoBehaviour
	{
		public bool showRenderedAmount;

		public bool showPrototypesSeparate;

		public bool showPrefabManagers;

		public bool showDetailManagers;

		public bool showTreeManagers;

		private static List<GPUInstancerRuntimeData> singlesList;

		private void OnGUI()
		{
		}

		private void OnDisable()
		{
		}

		private static void DebugOnManagerGUI(string name, List<GPUInstancerRuntimeData> runtimeDataList, bool showRenderedAmount, int startPos, int enabledCount)
		{
		}

		private static string GetRenderedAmountsGUITextFromArgs<T>(List<T> runtimeData, bool isShadow = false) where T : GPUInstancerRuntimeData
		{
			return null;
		}
	}
}
