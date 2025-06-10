using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Economy economy;
    public TextMeshProUGUI money;
    public Button sell;
    public TextMeshProUGUI supply;

    void Start()
    {
        sell.onClick.AddListener(OnSell);
    }

    void Update()
    {
        money.text = "Деньги: " + economy.money.ToString("F2") + "$";
        supply.text = "Склад: " + economy.supply.ToString();
    }

    void OnSell()
    {
        economy.Sell();
    }
}