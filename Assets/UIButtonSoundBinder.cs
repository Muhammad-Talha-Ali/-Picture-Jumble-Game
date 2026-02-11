using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundBinder : MonoBehaviour
{
    private void OnEnable()
    {
        BindAllButtons();
    }

    public void BindAllButtons()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in buttons)
        {
            // Remove previous listener to avoid duplicates
            btn.onClick.RemoveListener(PlaySound);
            btn.onClick.AddListener(PlaySound);
        }
    }

    private void PlaySound()
    {
        UIAudioManager.Instance.PlayButtonClick();
    }
}
