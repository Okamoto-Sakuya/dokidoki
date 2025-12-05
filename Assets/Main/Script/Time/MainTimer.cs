using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainTimer : MonoBehaviour
{
    public TMP_Text timerText;      // TextMeshPro
    public float hideTime = 2.5f;   // テキストを非表示にする秒数
    public float targetTime = 7f;   // 目標の秒数
    public float tolerance = 0.05f; // 許容誤差

    private float timer = 0f;
    private bool isFinished = false;

    void Start()
    {
        timerText.gameObject.SetActive(true);
        timerText.raycastTarget = false;  // ← 最初から UI のクリックブロックを無効化
    }

    void Update()
    {
        if (isFinished) return;

        timer += Time.deltaTime;

        // 2.5秒までテキスト表示
        if (timer <= hideTime)
        {
            timerText.text = timer.ToString("F2");
        }
        else
        {
            timerText.gameObject.SetActive(false);
        }

        // 左クリックで判定
        if (Input.GetMouseButtonDown(0))
        {
            isFinished = true;

            // 記録したタイムを保存
            PlayerPrefs.SetFloat("ResultTime", timer);

            // 成功判定（7±誤差）
            if (Mathf.Abs(timer - targetTime) <= tolerance)
            {
                SceneManager.LoadScene("Clear");
            }
            else
            {
                SceneManager.LoadScene("GAMEOVER");
            }
        }
    }
}
