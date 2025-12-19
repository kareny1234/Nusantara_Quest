using UnityEngine;

public class UiPopUpEffect : MonoBehaviour
{
    [Header("Settings")]
    public float animTime = 0.5f;
    public iTween.EaseType openEase = iTween.EaseType.easeOutBack;
    public iTween.EaseType closeEase = iTween.EaseType.easeInBack;

    public void Open()
    {
        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;

        try
        {
            iTween.Stop(gameObject);
            iTween.ScaleTo(gameObject, iTween.Hash(
                "scale", Vector3.one,
                "time", animTime,
                "easetype", openEase,
                "ignoretimescale", true
            ));
        }
        catch
        {
            transform.localScale = Vector3.one;
        }
    }

    public void Close()
    {
        try
        {
            iTween.Stop(gameObject);
            iTween.ScaleTo(gameObject, iTween.Hash(
                "scale", Vector3.zero,
                "time", animTime * 0.7f,
                "easetype", closeEase,
                "ignoretimescale", true,
                "oncomplete", "OnCloseComplete",
                "oncompletetarget", gameObject
            ));
        }
        catch
        {
            gameObject.SetActive(false);
        }
    }

    void OnCloseComplete()
    {
        gameObject.SetActive(false);
        transform.localScale = Vector3.one;
    }
}
