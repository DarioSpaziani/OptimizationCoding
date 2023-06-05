using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
public class Character : Customizable { }
public abstract class Customizable : ScriptableObject 
{
	public RuntimeAnimatorController animator;
	public Skin baseSkin;
	public Skin[] skins;
	
#if UNITY_EDITOR
	

	public void GetPalette() {
		Texture2D spriteSheet = GetSpriteSheet();
		if (spriteSheet != null) {
			var uniqueColorsInTexture = new List<(Color32 color, float hue)>();
			Color32[] colors = spriteSheet.GetPixels32();
			for (int i = 0; i < colors.Length; i++) {
				if (colors[i].a >= 0.05f && !uniqueColorsInTexture.Exists(c => c.color.Equals(colors[i]))) {
					Color.RGBToHSV(colors[i], out float h, out float _, out float _);
					uniqueColorsInTexture.Add((colors[i], h));
				}
			}
			baseSkin.colors = uniqueColorsInTexture.OrderBy(x => x.hue).Select(y => y.color).ToArray();
			baseSkin.name = "base";
		}
		else {
			Debug.LogWarning("No available sprite sheet");
		}
	}
	private Texture2D GetSpriteSheet() {
		if (animator != null) {
			AnimationClip clip = animator.animationClips[0];
			EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip)[0];
			ObjectReferenceKeyframe keyframe = AnimationUtility.GetObjectReferenceCurve(clip, binding)[0];
			return ((Sprite)keyframe.value).texture;
		}
		return null;
	}
	
#endif
	
}