// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityStandardAssets.Effects;

namespace UnityStandardAssets.SceneUtils
{
	public partial class ParticleSceneControls
	{
		private void Awake()
		{
			Select(s_SelectedIndex);
			previousButton.onClick.AddListener(new UnityAction(Previous));
			nextButton.onClick.AddListener(new UnityAction(Next));
		}

		private void OnDisable()
		{
			previousButton.onClick.RemoveListener(new UnityAction(Previous));
			nextButton.onClick.RemoveListener(new UnityAction(Next));
		}

		private void Previous()
		{
			s_SelectedIndex -= 1;
			if (s_SelectedIndex == -1)
			{
				s_SelectedIndex = demoParticles.items.Length - 1;
			}
			Select(s_SelectedIndex);
		}

		public void Next()
		{
			s_SelectedIndex += 1;
			if (s_SelectedIndex == demoParticles.items.Length)
			{
				s_SelectedIndex = 0;
			}
			Select(s_SelectedIndex);
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				Previous();
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				Next();
			}
			sceneCamera.localPosition = Vector3.SmoothDamp(sceneCamera.localPosition, Vector3.forward * -s_Selected.camOffset, ref m_CamOffsetVelocity, 1f);
			if (s_Selected.mode == Mode.Activate || CheckForGuiCollision())
			{
				return;
			}
			bool oneShotClick = Input.GetMouseButtonDown(0) && s_Selected.mode == Mode.Instantiate;
			bool repeat = Input.GetMouseButton(0) && s_Selected.mode == Mode.Trail;
			if (!oneShotClick && !repeat)
			{
				return;
			}
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out RaycastHit hit))
			{
				return;
			}
			Quaternion rotation = Quaternion.LookRotation(hit.normal);
			if (s_Selected.align == AlignMode.Up)
			{
				rotation = Quaternion.identity;
			}
			Vector3 position = hit.point + hit.normal * spawnOffset;
			if ((position - m_LastPos).magnitude > s_Selected.minDist)
			{
				if (s_Selected.mode != Mode.Trail || m_Instance == null)
				{
					m_Instance = Instantiate(s_Selected.transform, position, rotation);
					if (m_ParticleMultiplier != null)
					{
						m_Instance.GetComponent<ParticleSystemMultiplier>().multiplier = multiply;
					}
					m_CurrentParticleList.Add(m_Instance);
					if (s_Selected.maxCount > 0 && m_CurrentParticleList.Count > s_Selected.maxCount)
					{
						if (m_CurrentParticleList[0] != null)
						{
							Destroy(m_CurrentParticleList[0].gameObject);
						}
						m_CurrentParticleList.RemoveAt(0);
					}
				}
				else
				{
					m_Instance.position = position;
					m_Instance.rotation = rotation;
				}
				if (s_Selected.mode == Mode.Trail)
				{
					ParticleSystem.EmissionModule emission = m_Instance.transform.GetComponent<ParticleSystem>().emission;
					emission.enabled = false;
					m_Instance.transform.GetComponent<ParticleSystem>().Emit(1);
				}
				m_Instance.parent = hit.transform;
				m_LastPos = position;
			}
		}

		private void KeyboardInput()
		{
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				s_SelectedIndex -= 1;
				if (s_SelectedIndex == -1)
				{
					s_SelectedIndex = demoParticles.items.Length - 1;
				}
				Select(s_SelectedIndex);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				s_SelectedIndex += 1;
				if (s_SelectedIndex == demoParticles.items.Length)
				{
					s_SelectedIndex = 0;
				}
				Select(s_SelectedIndex);
			}
		}

		private bool CheckForGuiCollision()
		{
			PointerEventData pointerEventData = new PointerEventData(eventSystem);
			Vector3 mousePosition = Input.mousePosition;
			pointerEventData.pressPosition = new Vector2(mousePosition.x, mousePosition.y);
			Vector3 mousePosition2 = Input.mousePosition;
			pointerEventData.position = new Vector2(mousePosition2.x, mousePosition2.y);
			System.Collections.Generic.List<RaycastResult> list = new System.Collections.Generic.List<RaycastResult>();
			graphicRaycaster.Raycast(pointerEventData, list);
			return 0 < list.Count;
		}

		private void Select(int i)
		{
			s_Selected = demoParticles.items[i];
			m_Instance = null;
			foreach (DemoParticleSystem other in demoParticles.items)
			{
				if (other != s_Selected && other.mode == Mode.Activate)
				{
					other.transform.gameObject.SetActive(false);
				}
			}
			if (s_Selected.mode == Mode.Activate)
			{
				s_Selected.transform.gameObject.SetActive(true);
			}
			m_ParticleMultiplier = s_Selected.transform.GetComponent<ParticleSystemMultiplier>();
			multiply = 1f;
			if (clearOnChange)
			{
				while (m_CurrentParticleList.Count > 0)
				{
					Destroy(m_CurrentParticleList[0].gameObject);
					m_CurrentParticleList.RemoveAt(0);
				}
			}
			instructionText.text = s_Selected.instructionText;
			titleText.text = s_Selected.transform.name;
		}

		public ParticleSceneControls()
		{
			spawnOffset = 0.5f;
			multiply = 1f;
			m_CurrentParticleList = new System.Collections.Generic.List<Transform>();
			m_CamOffsetVelocity = Vector3.zero;
		}
	}
}
