using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Economy economy;
    public TextMeshProUGUI money;
    public Button sell;
    public TextMeshProUGUI supply;
    public TextMeshProUGUI demand;

    void Start()
    {
        sell.onClick.AddListener(OnSell);
    }

    void Update()
    {
        money.text = "Деньги: " + economy.money.ToString("F2") + "$";
        supply.text = "Склад: " + economy.supply.ToString();

        if (economy.supply == 0) demand.text = "Цена продажи: товар отсутствует";
        else if (economy.GetPrice() <= economy.basePrice * 0.1) demand.text = "Цена продажи: крайне низкая";
        else if (economy.GetPrice() <= economy.basePrice * 0.5) demand.text = "Цена продажи: очень низкая";
        else if (economy.GetPrice() <= economy.basePrice) demand.text = "Цена продажи: низкая";
        else if (economy.GetPrice() <= economy.basePrice * 1.5) demand.text = "Цена продажи: нормальная";
        else if (economy.GetPrice() <= economy.basePrice * 2) demand.text = "Цена продажи: хорошая";
        else if (economy.GetPrice() <= economy.basePrice * 5) demand.text = "Цена продажи: очень хорошая";
        else if (economy.GetPrice() <= economy.basePrice * 10) demand.text = "Цена продажи: отличная";
        else if (economy.GetPrice() <= economy.basePrice * 100) demand.text = "Цена продажи: очень высокая";
        else if (economy.GetPrice() <= economy.basePrice * 1000) demand.text = "Цена продажи: чересчур высокая";
    }

    void OnSell()
    {
        economy.Sell();
    }
}