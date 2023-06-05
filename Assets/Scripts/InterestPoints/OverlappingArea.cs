using UnityEditor;
using UnityEngine;

namespace InterestPoints {
	
	public enum OverlapType { NotContained, Contained, ContainedInvalid }
	
	public class OverlappingArea : MonoBehaviour {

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
			enabled = false;
            if (areaSprite != null) {
                areaSprite.size = overlapMode != Mode.Block || blockWithCircle ? new Vector2(size, size) * 2 : internSize;
            }
		}

        public OverlapType Contains(Vector3 position) {
	        Vector3 tPos = transform.position;
	        bool containsHorizontal = Mathf.Abs(position.x - tPos.x) <= internSize.x / 2;
	        bool containsVertical = Mathf.Abs(position.z - tPos.z) <= internSize.y / 2;
            switch (overlapMode) {
                case Mode.Sum:
                case Mode.Intersect: {
                    float distance = Vector3.Distance(transform.position, position);
                    bool intersection = distance <= size;
                    if (intersection) {
	                    if (containsHorizontal && containsVertical) {
		                    return OverlapType.ContainedInvalid;
	                    } else {
		                    return OverlapType.Contained;
	                    }
                    } else {
                        return OverlapType.NotContained;
                    }
                }
                case Mode.Block: {
                    bool intersectCircle = Vector3.Distance(tPos, position) <= size;
                    bool intersectRect = containsHorizontal && containsVertical;
                    if (blockWithCircle ? intersectCircle : intersectRect) {
                        return OverlapType.ContainedInvalid;
                    } else {
                        return OverlapType.NotContained;
                    }
                }
            }
            
            return OverlapType.NotContained;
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