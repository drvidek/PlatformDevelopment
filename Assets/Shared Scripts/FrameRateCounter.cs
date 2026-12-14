using UnityEngine;
using TMPro;

public class FrameRateCounter : MonoBehaviour
{
    public TextMeshProUGUI label;

    private void Update()
    {
        label.text = Mathf.Round(1f / Time.unscaledDeltaTime).ToString();
    }
}