using UnityEngine;

public class IngredientPickup : MonoBehaviour
{
    public IngredientType ingredientType;

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory =
            other.GetComponent<PlayerInventory>();

        if (inventory != null)
        {
            inventory.AddIngredient(ingredientType);
            Destroy(gameObject);
        }
    }
}