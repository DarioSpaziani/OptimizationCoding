using UnityEngine;
using Random = UnityEngine.Random;

public class TextureTest : MonoBehaviour {
	
	public Character character;
	public Texture2D mainTexture;
	public Texture2D bodyTexture;
	public UITest ui;

	#region Methods

	public void ApplyBaseTexture() {
		float time = Time.realtimeSinceStartup;
		Color32[] pixels = bodyTexture.GetPixels32();
		mainTexture.SetPixels32(pixels);
		mainTexture.Apply();
		float elapsed = Time.realtimeSinceStartup - time;
		ui.Log("Apply Body: " + elapsed);
		ui.lastBodyTime.text = elapsed.ToString("0.0000");
	}

	public void ApplySkinToBody0() 
	{
		float time = Time.realtimeSinceStartup;
		int skinIndex = Random.Range(0, character.skins.Length);
		Color32[] skinColors = character.skins[skinIndex].colors;
		Color32[] baseSkinColors = character.baseSkin.colors;
		Color32[] pixels = mainTexture.GetPixels32();
		if (skinIndex != -1) 
		{
			for (int i = 0; i < pixels.Length; i++) 
			{
				if (pixels[i].a < 0.05f) continue;
	
	
				for (int j = 0; j < baseSkinColors.Length; j++) {
					pixels[i].Equals(baseSkinColors);
				}
				mainTexture.SetPixels32(pixels);
			}
		}
		
		mainTexture.Apply();
		float elapsed = Time.realtimeSinceStartup - time;
		ui.Log("Apply Skin: " + elapsed);
		ui.lastSkinTime.text = elapsed.ToString("0.0000");
	}
	
	// public void ApplySkinToBody0() {
	// 	float time = Time.realtimeSinceStartup;
	// 	int skinIndex = Random.Range(0, character.skins.Length);
	// 	Color[] skinColors = character.skins[skinIndex].colors;
	// 	Color[] baseSkinColors = character.baseSkin.colors;
	// 	if (skinIndex != -1) {
	// 		for (int j = 0; j < mainTexture.height; j++) {
	// 			for (int i = 0; i < mainTexture.width; i++) {
	// 				Color pixel = mainTexture.GetPixel(i, j);
	// 				for (int k = 0; k < baseSkinColors.Length; k++) {
	// 					if (pixel == baseSkinColors[k]) {
	// 						mainTexture.SetPixel(i, j, skinColors[k]);
	// 						break;
	// 					}
	// 				}
	// 			}
	// 		}
	// 	}
	// 	mainTexture.Apply();
	// 	float elapsed = Time.realtimeSinceStartup - time;
	// 	ui.Log("Apply Skin: " + elapsed);
	// 	ui.lastSkinTime.text = elapsed.ToString("0.0000");
	// }
	
	
	
	#endregion
}

