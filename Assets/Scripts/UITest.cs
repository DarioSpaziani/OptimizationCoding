using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITest : MonoBehaviour {
	public TextMeshProUGUI debugConsole;
	public TextMeshProUGUI lastBodyTime;
	public TextMeshProUGUI lastSkinTime;

	private void Start() {
		lastBodyTime.text = string.Empty;
		lastSkinTime.text = string.Empty;
		debugConsole.text = string.Empty;
	}

	public void Log(string text) {
		debugConsole.text += $"{text}\n";
	}
}