using UnityEngine;
using TMPro;

public class ResultDisplay : MonoBehaviour
{
    public TMP_Text resultText;   // TextMeshPro

    void Start()
    {
        float time = PlayerPrefs.GetFloat("ResultTime", 0f);
        resultText.text = "ƒg‚ß‚½ƒ^ƒCƒ€: " + time.ToString("F2") + " ‚Ñ‚å‚¤";
    }
}
