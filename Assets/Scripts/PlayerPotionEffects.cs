
using UnityEngine;

public class PlayerPotionEffects : MonoBehaviour
{
    [Header("Current Effects")]
    public float jumpMultiplier = 1f;
    public bool fireResistance = false;

    private float effectTimer = 0f;

    private Vector3 originalScale;
    private float shrinkOffset = 0f;
    private bool isShrunk = false;

    private CapsuleCollider capsuleCollider;
    private SphereCollider sphereCollider;

    private float originalCapsuleHeight;
    private float originalCapsuleRadius;
    private Vector3 originalCapsuleCenter;

    private float originalSphereRadius;
    private Vector3 originalSphereCenter;

    private void Awake()
    {
        originalScale = transform.localScale;

        capsuleCollider = GetComponent<CapsuleCollider>();
        sphereCollider = GetComponent<SphereCollider>();

        if (capsuleCollider != null)
        {
            originalCapsuleHeight = capsuleCollider.height;
            originalCapsuleRadius = capsuleCollider.radius;
            originalCapsuleCenter = capsuleCollider.center;
        }

        if (sphereCollider != null)
        {
            originalSphereRadius = sphereCollider.radius;
            originalSphereCenter = sphereCollider.center;
        }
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
                ApplyShrink(potion.shrinkMultiplier);
                break;
        }

        Debug.Log("Applied potion: " + potion.potionName);
    }

    private void ApplyShrink(float multiplier)
    {
        if (multiplier <= 0f)
            return;

        transform.localScale = originalScale * multiplier;

        // Keep the bottom of the player near the ground.
        shrinkOffset =
            originalScale.y * (1f - multiplier) * 0.5f;

        transform.position -= Vector3.up * shrinkOffset;

        if (capsuleCollider != null)
        {
            capsuleCollider.height =
                originalCapsuleHeight * multiplier;

            capsuleCollider.radius =
                originalCapsuleRadius * multiplier;

            capsuleCollider.center =
                originalCapsuleCenter * multiplier;
        }

        if (sphereCollider != null)
        {
            sphereCollider.radius =
                originalSphereRadius * multiplier;

            sphereCollider.center =
                originalSphereCenter * multiplier;
        }

        isShrunk = true;
    }

    public void ClearEffects()
    {
        jumpMultiplier = 1f;
        fireResistance = false;

        if (isShrunk)
        {
            transform.localScale = originalScale;

            transform.position += Vector3.up * shrinkOffset;

            if (capsuleCollider != null)
            {
                capsuleCollider.height = originalCapsuleHeight;
                capsuleCollider.radius = originalCapsuleRadius;
                capsuleCollider.center = originalCapsuleCenter;
            }

            if (sphereCollider != null)
            {
                sphereCollider.radius = originalSphereRadius;
                sphereCollider.center = originalSphereCenter;
            }

            isShrunk = false;
            shrinkOffset = 0f;
        }

        effectTimer = 0f;

        Debug.Log("Potion effects expired.");
    }

    public bool HasFireResistance()
    {
        return fireResistance;
    }
}
