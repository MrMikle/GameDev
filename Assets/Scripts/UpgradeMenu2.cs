using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu2 : MonoBehaviour
{
    public GameObject menuPanel;
    public Button openMenuButton;
    public Button upgradeSpawnButton;
    public Button upgradeSpeedButton;
    public Button closeButton;
    public GameObject blocker;

    public TextMeshProUGUI speedPriceText;
    public TextMeshProUGUI frequencyPriceText;

    public SecondBoxSpawner boxSpawner;
    public SecondConveyorBelt mainConveyor;

    public GameObject placeholderConveyor; 
    public GameObject workingConveyorPrefab;
    public Transform conveyorSpawnPoint;

    public Camera mainCamera;
    public float distanceFromCamera = 2f;

    public Economy economy;
    public float speedPrice = 100f;
    public float frequencyPrice = 100f;
    public int countSpeedUpgrates = 0;
    public int countFrequencyUpgrates = 0;

    public Button largeBoxButton;
    private bool largeBoxUnlocked = false;
    private bool isUnlocked = false;

    public GameObject largeBoxPrefab;

    public void UnlockSecondConveyor()
    {
        if (isUnlocked) return;

        isUnlocked = true;
        openMenuButton.interactable = true;

        if (placeholderConveyor != null)
        {
            Destroy(placeholderConveyor);
        }

        GameObject newConveyor = Instantiate(workingConveyorPrefab, conveyorSpawnPoint.position, conveyorSpawnPoint.rotation);
        mainConveyor = newConveyor.GetComponent<SecondConveyorBelt>();

        boxSpawner.StartSpawning();
    }



    private void Start()
    {
        openMenuButton.onClick.AddListener(ToggleMenu);
        closeButton.onClick.AddListener(() => CloseMenu());
        upgradeSpawnButton.onClick.AddListener(UpgradeSpawn);
        upgradeSpeedButton.onClick.AddListener(UpgradeSpeed);

        menuPanel.SetActive(false);
        openMenuButton.interactable = false; 

        if (mainCamera == null)
            mainCamera = Camera.main;

        speedPriceText.text = $"Speed: {speedPrice.ToString("F2")}$";
        frequencyPriceText.text = $"Frequency: ${frequencyPrice.ToString("F2")}$";

        largeBoxButton.gameObject.SetActive(false);
        largeBoxButton.onClick.AddListener(EnableLargeBox);
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        blocker.SetActive(false);
    }

    void ToggleMenu()
    {
        if (!isUnlocked) return;

        if (!menuPanel.activeSelf)
        {
            PositionPanelInFrontOfCamera();
            menuPanel.SetActive(true);
            blocker.SetActive(true);
        }
        else
        {
            menuPanel.SetActive(false);
            blocker.SetActive(false);
        }
    }

    void PositionPanelInFrontOfCamera()
    {
        Vector3 forward = mainCamera.transform.forward;
        Vector3 cameraPos = mainCamera.transform.position;

        Vector3 panelPos = cameraPos + forward * distanceFromCamera;
        menuPanel.transform.position = panelPos;
        menuPanel.transform.rotation = Quaternion.LookRotation(forward);

        blocker.transform.position = panelPos;
        blocker.transform.rotation = Quaternion.LookRotation(forward);

        float height = 2f * mainCamera.orthographicSize;
        float width = height * mainCamera.aspect;

        blocker.transform.localScale = new Vector3(width, height, 1f);
    }

    void UpgradeSpawn()
    {
        if (economy.money >= frequencyPrice && countFrequencyUpgrates < 10)
        {
            boxSpawner.spawnInterval = Mathf.Max(0.5f, boxSpawner.spawnInterval - 0.75f);
            RestartSpawner();
            economy.money -= frequencyPrice;
            frequencyPrice *= 1.25f;
            frequencyPriceText.text = $"Frequency: ${frequencyPrice.ToString("F2")}$";
            countFrequencyUpgrates++;

            if (countFrequencyUpgrates == 10)
            {
                frequencyPriceText.text = $"Frequency: MAX";
            }

            CheckForLargeBoxUnlock();
        }
    }

    void UpgradeSpeed()
    {
        if (economy.money >= speedPrice && countSpeedUpgrates < 5)
        {
            float delta = 0.5f;
            mainConveyor.SetSpeed(mainConveyor.GetSpeed() + delta);
            economy.money -= speedPrice;
            speedPrice *= 1.25f;
            speedPriceText.text = $"Speed: {speedPrice.ToString("F2")}$";
            countSpeedUpgrates++;

            if (countSpeedUpgrates == 5)
            {
                speedPriceText.text = $"Speed: MAX";
            }

            CheckForLargeBoxUnlock();
        }
    }

    void RestartSpawner()
    {
        boxSpawner.CancelInvoke(nameof(SecondBoxSpawner.SpawnBox));
        boxSpawner.InvokeRepeating(nameof(SecondBoxSpawner.SpawnBox), 1f, boxSpawner.spawnInterval);
    }

    void CheckForLargeBoxUnlock()
    {
        if (!largeBoxUnlocked && countSpeedUpgrates >= 5 && countFrequencyUpgrates >= 10)
        {
            largeBoxUnlocked = true;
            largeBoxButton.gameObject.SetActive(true);
            upgradeSpeedButton.gameObject.SetActive(false);
            upgradeSpawnButton.gameObject.SetActive(false);
        }
    }

    void EnableLargeBox()
    {
        if (economy.money >= 5000f)
        {
            boxSpawner.boxPrefab = largeBoxPrefab;
            largeBoxButton.GetComponentInChildren<TextMeshProUGUI>().text = "Large Box: ENABLED (x2 price)";
            largeBoxButton.interactable = false;

            economy.basePrice *= 2f;
            economy.money -= 5000f;
            economy.demand /= 2f;
        }
    }


}
