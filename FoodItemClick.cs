
using UnityEngine;

public class FoodItemClick : MonoBehaviour
{
    public ZombieOrderManager.FoodType foodType;

    public ZombieOrderManager orderManager;

    void OnMouseDown()
    {
        if (orderManager != null)
        {
            orderManager.ChooseFood(foodType);
        }
    }
}
