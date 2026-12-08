using UnityEngine;

public class PlayerPotionEffects : MonoBehaviour
{
    [Header("Current Effects")]
    public float jumpMultiplier = 1f;
    public bool fireResistance = false;

    private float effectTimer = 0f;
    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        if (effectTimer > 0f)
        {
            effectTimer -= Time.deltaTime;

            if (effectTimer <= 0f)
            {
                ClearEffects();
            }
        }
    }

    public void ApplyPotion(PotionRecipe potion)
    {
        if (potion == null)
            return;

        // Clear any existing potion effect first.
        ClearEffects();

        effectTimer = potion.duration;

        switch (potion.effectType)
        {
            case PotionEffectType.HighJump:
                jumpMultiplier = potion.jumpMultiplier;
                break;

            case PotionEffectType.FireResistance:
                fireResistance = true;
                break;

            case PotionEffectType.Shrink:
                transform.localScale =
                    originalScale * potion.shrinkMultiplier;
                break;
        }

        Debug.Log("Applied potion: " + potion.potionName);
    }

    public void ClearEffects()
    {
        jumpMultiplier = 1f;
        fireResistance = false;

        transform.localScale = originalScale;

        effectTimer = 0f;

        Debug.Log("Potion effects expired.");
    }

    public bool HasFireResistance()
    {
        return fireResistance;
    }
}