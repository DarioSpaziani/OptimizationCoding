using UnityEditor;
using UnityEngine;

namespace InterestPointsOptimized {
	
	public enum OverlapType { NotContained, Contained, ContainedInvalid }
	
	public class OverlappingAreaOptimized : MonoBehaviour {

		#region Variables
		
		public enum Mode { Intersect, Sum, Block }
        
		[SerializeField] private float size;
		[SerializeField] [Min(0)] private Vector2 internSize;
		[Space]
		[Tooltip("Has three possible values:\n" +
		         "Intersect -> All points inside the circle and outside the rect count as intersected\n" +
		         "Sum -> The points inside the circle and outside the rect have the bonus summed up before moltiplications\n" +
		         "Block -> The points inside the circle or the rect (see blockWithCircle) are invalid")]
		[SerializeField] public Mode overlapMode = Mode.Intersect;
		[Tooltip("true -> Blocks the points inside the circle area\n" +
		         "false -> Blocks the points inside the rect area\n" +
		         "Works only if overlapMode is set to Block")]
		[SerializeField] private bool blockWithCircle;
		[Tooltip("Summed up to the weight of the intersected points. Only works if overlapMode is set to Sum")]
		[SerializeField] private float bonusWeight;
		[Space]
		[SerializeField] private SpriteRenderer areaSprite;

		private Vector3 m_ContainsCachedTPos;
        
		public float BonusWeight => bonusWeight;

		private float m_HalfInternSizeX;
		private float m_HalfInternSizeY;
		
		#endregion
		
		private void Awake() {
			Baker.OverlappingAreas.Add(this);
			enabled = false;
            if (areaSprite != null) {
                areaSprite.size = overlapMode != Mode.Block || blockWithCircle ? new Vector2(size, size) * 2 : internSize;
            }

            m_HalfInternSizeX = internSize.x;
            m_HalfInternSizeY = internSize.y;
		}

		private void OnDestroy() {
			Baker.OverlappingAreas.Remove(this);
		}

		public void CacheTransformPositionForContains() {
			m_ContainsCachedTPos = transform.position;
		}
		
		public OverlapType Contains(in Vector3 point) {
			return overlapMode switch {
				Mode.Sum => OptimizedMath.V3Distance(m_ContainsCachedTPos, point) <= size
					? Mathf.Abs(point.x - m_ContainsCachedTPos.x) <= m_HalfInternSizeX && Mathf.Abs(point.z - m_ContainsCachedTPos.z) <= m_HalfInternSizeY ? OverlapType.ContainedInvalid : OverlapType.Contained
					: OverlapType.NotContained,
				Mode.Intersect => OptimizedMath.V3Distance(m_ContainsCachedTPos, point) <= size
					? Mathf.Abs(point.x - m_ContainsCachedTPos.x) <= m_HalfInternSizeX && Mathf.Abs(point.z - m_ContainsCachedTPos.z) <= m_HalfInternSizeY ? OverlapType.ContainedInvalid : OverlapType.Contained
					: OverlapType.NotContained,
				Mode.Block => (blockWithCircle
					? OptimizedMath.V3Distance(m_ContainsCachedTPos, point) <= size
					: Mathf.Abs(point.x - m_ContainsCachedTPos.x) <= m_HalfInternSizeX && Mathf.Abs(point.z - m_ContainsCachedTPos.z) <= m_HalfInternSizeY)
					? OverlapType.ContainedInvalid
					: OverlapType.NotContained,
				_ => OverlapType.NotContained,
			};
		}

#if UNITY_EDITOR
		private void OnDrawGizmos() {
			// Draw internal size and size
			Vector3 position = transform.position;
			Handles.DrawWireCube(position, new Vector3(internSize.x, 0, internSize.y));
			Handles.DrawWireDisc(position, Vector3.up, size);
		}
		#endif
	}

}