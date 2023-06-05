using System.Runtime.CompilerServices;
using UnityEngine;

namespace InterestPoints {

	public static class OptimMath {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double Vector3Distance(Vector3 a, Vector3 b) {
			float num1 = a.x - b.x;
			float num2 = a.y - b.y;
			float num3 = a.z - b.z;
			return Mathf.Sqrt(num1 * num1 + num2 * num2 + num3 * num3);
		}
	}

}