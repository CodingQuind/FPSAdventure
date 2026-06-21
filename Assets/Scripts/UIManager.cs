using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private Image manaFill;
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private TMP_Text goldCountText;

    private float healthVelocity;
    private float manaVelocity;

    public void SetHealth(float normalized) { 
        if (this.gameObject.active) 
        {
            StartCoroutine(AnimateFill(healthFill, normalized));
        } 
    }
    public void SetMana(float normalized)
    {
        if (this.gameObject.active)
        {
            StartCoroutine(AnimateFill(manaFill, normalized));
        }
    }

    public void SetGold(int gold)
    {
        if (this.gameObject.active)
        {
            goldCountText.text = gold.ToString() + " Gold";
        }
    }
    

    private System.Collections.IEnumerator AnimateFill(Image img, float target)
    {
        float start = img.fillAmount;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(smoothTime, 0.001f);
            img.fillAmount = Mathf.Lerp(start, Mathf.Clamp01(target), t);
            yield return null;
        }
        img.fillAmount = Mathf.Clamp01(target);
    }
}

