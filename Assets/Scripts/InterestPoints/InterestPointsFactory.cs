#if UNITY_EDITOR
#endif
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

namespace InterestPoints {

	public class InterestPointsFactory : MonoBehaviour {

		#region Helper Structs

		/// <summary>
		///  Possible interest points that needs to be checked
		/// </summary>
		private struct PossiblePoint {
			public Vector3 position;
			public float baseWeight;
			public int intersections;
			public bool invalid;

			public bool Eligible => intersections > 0 && !invalid;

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

		private float totalWeight;

		private List<PointsGroup> pointsGroups = new List<PointsGroup>();

		#endregion


		public void Bake(int width, int height, OverlappingArea[] areas) {
			
			int xTiles = Mathf.FloorToInt(width / density);
			int yTiles = Mathf.FloorToInt(height / density);
			int totalPoints = xTiles * yTiles;
			var pointsArray = new PossiblePoint[totalPoints];

			// Creates positions
			Profiler.BeginSample("Create Positions");
			for (int x = 0; x < xTiles; x++) {
				for (int z = 0; z < yTiles; z++) {
					float posX = x * density + 0.5f;
					float posY = z * density + 0.5f;
					var position = new Vector3(posX, 0, posY);
					pointsArray[x * yTiles + z] = new PossiblePoint(position, baseWeight);
				}
			}
			Profiler.EndSample();

			// Points groups add function
			pointsGroups.Clear();

			for (int i = 0; i < totalPoints; i++) {
				for (int j = 0; j < areas.Length; j++) {
					if (!pointsArray[i].invalid) {
						OverlapType positionOverlapType = areas[j].Contains(pointsArray[i].position);
						switch (positionOverlapType) {
							case OverlapType.Contained:
								switch (areas[j].overlapMode) {
									case OverlappingArea.Mode.Intersect:
										pointsArray[i].intersections++;
										break;
									case OverlappingArea.Mode.Sum:
										pointsArray[i].baseWeight += areas[j].BonusWeight;
										break;
								}
								break;
							case OverlapType.ContainedInvalid:
								pointsArray[i].invalid = true;
								break;
						}
					}
					else {
						break;
					}
				}
			}

			for (int i = 0; i < totalPoints; i++) {
				if (pointsArray[i].Eligible) {
					AddPointToGroup(pointsArray[i].position, pointsArray[i].baseWeight * pointsArray[i].intersections * intersectionMultiplier);
				}
			}

			totalWeight = 0;
			for (int i = 0; i < pointsGroups.Count; i++) {
				totalWeight += pointsGroups[i].TotalWeight;
			}
		}

		private void AddPointToGroup(Vector3 position, float weight) {
			bool found = false;
			for (int j = 0; j < pointsGroups.Count; j++) {
				if (pointsGroups[j].weight == weight) {
					pointsGroups[j].positions.Add(position);
					found = true;
				}
			}

			if (!found) {
				var group = new PointsGroup(weight);
				group.positions.Add(position);
				pointsGroups.Add(group);
			}
		}

		public Vector3 GetRandomPoint() {
			float random = Random.Range(0, totalWeight);
			float currentTotal = 0;
			int randomGroup = -1;
			for (int i = 0; i < pointsGroups.Count; i++) {
				currentTotal += pointsGroups[i].TotalWeight;
				if (random < currentTotal) {
					randomGroup = i;
					break;
				}
			}

			int totalPositions = pointsGroups[randomGroup].positions.Count;
			int randomPosition = Random.Range(0, totalPositions);
			return pointsGroups[randomGroup].positions[randomPosition];
		}

		public Vector3 GetRandomPointInRange(Vector3 center, float size) {
			var pointsCopy = new PointsGroup[pointsGroups.Count];
			for (int i = 0; i < pointsCopy.Length; i++) {
				pointsCopy[i] = pointsGroups[i];
				pointsCopy[i].positions = new List<Vector3>(pointsGroups[i].positions);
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
				if (pointsGroups != null) {
					for (int i = 0; i < pointsGroups.Count; i++) {
						Handles.color = Color.Lerp(lerpMinColor, lerpMaxColor, pointsGroups[i].weight / lerpMaxValue);
						for (int j = 0; j < pointsGroups[i].positions.Count; j++) {
							Handles.DrawWireDisc(pointsGroups[i].positions[j], Vector3.up, 0.25f);
						}
					}
				}
			}
		}

		private void OnGUI() {
			Camera currentCamera = Camera.main;
			var style = new GUIStyle("label")
			{
				alignment = TextAnchor.MiddleCenter,
				normal =
				{
					textColor = Color.black,
				},
				fontSize = 16,
			};
			for (int i = 0; i < pointsGroups.Count; i++) {
				for (int j = 0; j < pointsGroups[i].positions.Count; j++) {
					Vector3 labelPos = currentCamera.WorldToScreenPoint(pointsGroups[i].positions[j]);
					var labelRect = new Rect(labelPos.x - 25, Screen.height - labelPos.y - 10, 50, 20);
					GUI.Label(labelRect, $"{pointsGroups[i].weight}", style);
				}
			}
		}
#endif
	}

}