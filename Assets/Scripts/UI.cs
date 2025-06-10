using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Economy economy;
    public TextMeshProUGUI money;
    public Button sell;

    void Start()
    {
        sell.onClick.AddListener(OnSell);
    }

    void Update()
    {
        money.text = "Δενόγθ: " + economy.money.ToString("F2") + "$";
    }

    void OnSell()
    {
        economy.Sell();
    }
}