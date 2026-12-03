using UnityEngine;
using UnityEngine.UI;

public class HpBar : MonoBehaviour
{
    [SerializeField] Image fill;
    [SerializeField] float regenDelaySeconds = 5f;
    [SerializeField] float regenIntervalMs = 10f;
    [SerializeField] float regenAmount = 0.1f;
    [SerializeField] float smoothSpeed = 12f;

    int lastHealth = -1;
    float lastDamageTime;
    float partial;
    float displayed = -1f;

    void Awake()
    {
        if (fill != null) return;

        var images = GetComponentsInChildren<Image>(true);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].gameObject.name == "High")
            {
                fill = images[i];
                break;
            }
        }
    }

    void Update()
    {
        var pd = PlayerData.Instance;
        if (pd == null) return;

        if (lastHealth < 0)
        {
            lastHealth = pd.health;
            lastDamageTime = Time.time;
        }

        if (pd.health < lastHealth)
        {
            lastDamageTime = Time.time;
            partial = 0f;
        }

        if (pd.health >= pd.maxHealth)
        {
            partial = 0f;
        }
        else if (Time.time - lastDamageTime >= regenDelaySeconds)
        {
            float perSecond = regenAmount * 1000f / Mathf.Max(1f, regenIntervalMs);
            partial += perSecond * Time.deltaTime;
            int whole = Mathf.FloorToInt(partial);
            if (whole > 0)
            {
                pd.health = Mathf.Min(pd.maxHealth, pd.health + whole);
                partial -= whole;
            }
        }

        lastHealth = pd.health;

        float target = Mathf.Clamp01(Mathf.Min(pd.maxHealth, pd.health + partial) / Mathf.Max(1, pd.maxHealth));
        if (displayed < 0f) displayed = target;
        displayed = Mathf.Lerp(displayed, target, 1f - Mathf.Exp(-smoothSpeed * Time.unscaledDeltaTime));

        if (fill != null) fill.fillAmount = displayed;
    }
}