using UnityEngine;

public class Economy : MonoBehaviour
{
    public float money = 100f;
    public float supply = 10f;
    public float demand = 5f;
    public float basePrice = 10f;

    public float GetPrice()
    {
        return basePrice * (demand / Mathf.Max(supply, 1));
    }

    public void Sell()
    {
        if (supply > 0)
        {
            float price = GetPrice();
            money += price;
            supply -= 1f;
            demand += 0.5f;
        }
    }
}