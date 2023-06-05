using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;
using Random = UnityEngine.Random;

namespace InterestPointsOptimized {

public class InterestPointsFactoryOptimized : MonoBehaviour {
	
	#region Helper Structs

	/// <summary>
	///  Possible interest points that needs to be checked
	/// </summary>
	private struct PossiblePoint {
		public Vector3 position;
		public float baseWeight;
		public int intersections;
		public bool invalid;

		public PossiblePoint(Vector3 position, float baseWeight) {
			this.position = position;
			this.baseWeight = baseWeight;
			intersections = 0;
			invalid = false;
		}
	}

	/// <summary>
	///  Groups of points that have all the same weight
	/// </summary>
	private struct PointsGroup {
		public float weight;
		public List<Vector3> positions;

		public float TotalWeight {
			get => weight * positions.Count;
		}

		public PointsGroup(float weight) : this() {
			this.weight = weight;
			positions = new List<Vector3>();
		}
	}

	#endregion

	#region Variables
	[SerializeField] private float baseWeight;
	[SerializeField] private float intersectionMultiplier;
	[SerializeField] [Min(0.5f)] private float density = 2f;

	[Header("Gizmos")] [SerializeField] private bool drawGizmos;
	[SerializeField] private float lerpMaxValue;
	[SerializeField] private Color lerpMinColor = Color.red;
	[SerializeField] private Color lerpMaxColor = Color.green;

	private List<PointsGroup> m_PointsGroups = new List<PointsGroup>(256);
	private float m_TotalWeight;
	private PointsGroup tmpPointGroup = new PointsGroup(0);
	#endregion

	public void Bake(int width, int height, OverlappingAreaOptimized[] areas) {
		Profiler.BeginSample("Interest Points Bake");
		m_TotalWeight = 0;
		
		// Profiler.BeginSample("Transform Cache");
		for (int i = 0; i < areas.Length; i++) {
			areas[i].CacheTransformPositionForContains();
		}
		// Profiler.EndSample();

		float xTiles = Mathf.FloorToInt(width / density);
		float yTiles = Mathf.FloorToInt(height / density);
		int totalPoints = (int) (xTiles * yTiles);
		var pointsArray = new PossiblePoint[totalPoints];

		m_PointsGroups.Clear();
		
		// Profiler.BeginSample("Overlap Checks");
		Vector3 checkedPos = Vector3.zero;
		var tmpPoint = new PossiblePoint(Vector3.zero, baseWeight);
		int areasAmount = areas.Length;
		for (int i = 0; i < totalPoints; i++) {
			checkedPos.x = i / xTiles * density + 0.5f;
			checkedPos.z = i % xTiles * density + 0.5f;
			tmpPoint.position = checkedPos;
			PossiblePoint checkedPoint = tmpPoint;
			for (int j = 0; j < areasAmount; j++) {
				OverlapType containResult = areas[j].Contains(checkedPoint.position);
				if (containResult == OverlapType.ContainedInvalid) {
					break;
				}
				
				switch (containResult) {
				case OverlapType.Contained:
					switch (areas[j].overlapMode) {
					case OverlappingAreaOptimized.Mode.Intersect:
						checkedPoint.intersections++;
						break;
					case OverlappingAreaOptimized.Mode.Sum:
						checkedPoint.baseWeight += areas[j].BonusWeight;
						break;
					}
					break;
				}

				pointsArray[i] = checkedPoint;
			}

			if (checkedPoint.intersections > 0 && !checkedPoint.invalid) {
				AddPointToGroup(pointsArray[i].position, pointsArray[i].baseWeight * pointsArray[i].intersections * intersectionMultiplier);
			}
		}
		// Profiler.EndSample();
		
		m_TotalWeight = 0;
		int totalGroups = m_PointsGroups.Count;
		for (int i = 0; i < totalGroups; i++) {
			m_TotalWeight += m_PointsGroups[i].TotalWeight;
		}
		Profiler.EndSample();
	}
	
	private void AddPointToGroup(in Vector3 position, in float weight) {
		m_TotalWeight += weight;
		int count = m_PointsGroups.Count;
		for (int k = 0; k < count; k++) {
			if (m_PointsGroups[k].weight != weight)
				continue;
				
			m_PointsGroups[k].positions.Add(position);
			return;
		}

		tmpPointGroup.weight = weight;
		m_PointsGroups.Add(tmpPointGroup);
		m_PointsGroups[m_PointsGroups.Count - 1].positions.Add(position);
	}

	public Vector3 GetRandomPoint() {
		float random = Random.Range(0, m_TotalWeight);
		float currentTotal = 0;
		int randomGroup = -1;
		for (int i = 0; i < m_PointsGroups.Count; i++) {
			currentTotal += m_PointsGroups[i].TotalWeight;
			if (random < currentTotal) {
				randomGroup = i;
				break;
			}
		}

		int randomPosition = Random.Range(0, m_PointsGroups[randomGroup].positions.Count);
		return m_PointsGroups[randomGroup].positions[randomPosition];
	}

	public Vector3 GetRandomPointInRange(Vector3 center, float size) {
		var pointsCopy = new PointsGroup[m_PointsGroups.Count];
		for (int i = 0; i < pointsCopy.Length; i++) {
			pointsCopy[i] = m_PointsGroups[i];
			pointsCopy[i].positions = new List<Vector3>(m_PointsGroups[i].positions);
		}

		for (int i = 0; i < pointsCopy.Length; i++) {
			for (int j = 0; j < pointsCopy[i].positions.Count; j++) {
				if (Vector3.Distance(center, pointsCopy[i].positions[j]) >= size) {
					pointsCopy[i].positions.RemoveAt(j);
					j--;
				}
			}
		}

		float localTotalWeight = 0;
		for (int i = 0; i < pointsCopy.Length; i++) {
			localTotalWeight += pointsCopy[i].TotalWeight;
		}

		float random = Random.Range(0, localTotalWeight);
		float currentTotal = 0;
		int randomGroup = -1;
		for (int i = 0; i < pointsCopy.Length; i++) {
			currentTotal += pointsCopy[i].TotalWeight;
			if (random < currentTotal) {
				randomGroup = i;
				break;
			}
		}

		if (randomGroup < 0) {
			return GetRandomPoint();
		}

		int randomPosition = Random.Range(0, pointsCopy[randomGroup].positions.Count);
		Vector3 point = pointsCopy[randomGroup].positions[randomPosition];
		return point;
	}

#if UNITY_EDITOR
	private void OnDrawGizmos() {
		if (drawGizmos) {
			// Draw points of interest
			if (m_PointsGroups != null) {
				for (int i = 0; i < m_PointsGroups.Count; i++) {
					Handles.color = Color.Lerp(lerpMinColor, lerpMaxColor, m_PointsGroups[i].weight / lerpMaxValue);
					for (int j = 0; j < m_PointsGroups[i].positions.Count; j++) {
						Handles.DrawWireDisc(m_PointsGroups[i].positions[j], Vector3.up, 0.25f);
					}
				}
			}
		}
	}
	
	private void OnGUI() {
		Camera currentCamera = Camera.main;
		var style = new GUIStyle("label") {
			alignment = TextAnchor.MiddleCenter,
			normal = {
				textColor = Color.black,
			},
			fontSize = 16,
		};
		for (int i = 0; i < m_PointsGroups.Count; i++) {
			for (int j = 0; j < m_PointsGroups[i].positions.Count; j++) {
				Vector3 labelPos = currentCamera.WorldToScreenPoint(m_PointsGroups[i].positions[j]);
				var labelRect = new Rect(labelPos.x - 25, Screen.height - labelPos.y - 10, 50, 20);
				GUI.Label(labelRect, $"{m_PointsGroups[i].weight}", style);
			}
		}
	}
#endif
}

}