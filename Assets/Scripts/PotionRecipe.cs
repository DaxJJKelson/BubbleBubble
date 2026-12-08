
using UnityEngine;

public enum PotionEffectType
{
    HighJump,
    FireResistance,
    Shrink
}

[CreateAssetMenu(
    fileName = "New Potion Recipe",
    menuName = "Alchemy/Potion Recipe")]
public class PotionRecipe : ScriptableObject
{
    public string potionName;

    [Header("Required Ingredients")]
    public int blueRequired;
    public int yellowRequired;
    public int greenRequired;

    [Header("Potion Effect")]
    public PotionEffectType effectType;

    public float duration = 30f;

    [Header("Effect Strength")]
    public float jumpMultiplier = 2f;
    public float shrinkMultiplier = 0.5f;
}
