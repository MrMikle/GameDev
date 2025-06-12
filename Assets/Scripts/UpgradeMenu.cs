using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu : MonoBehaviour
{
    public GameObject menuPanel;
    public Button openMenuButton;
    public Button upgradeSpawnButton;
    public Button upgradeSpeedButton;
    public Button closeButton;
    public GameObject blocker;

    public BoxSpawner boxSpawner;

    public ConveyorBelt mainConveyor;       
    public ConveyorBelt collectionConveyor; 

    public Camera mainCamera;  
    public float distanceFromCamera = 2f;

    private void Start()
    {
        openMenuButton.onClick.AddListener(ToggleMenu);
        closeButton.onClick.AddListener(() => CloseMenu());
        upgradeSpawnButton.onClick.AddListener(UpgradeSpawn);
        upgradeSpeedButton.onClick.AddListener(UpgradeSpeed);

        menuPanel.SetActive(false);

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        blocker.SetActive(false);
    }

    void ToggleMenu()
    {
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
        boxSpawner.spawnInterval = Mathf.Max(0.5f, boxSpawner.spawnInterval - 0.2f);
        RestartSpawner();
    }

    void UpgradeSpeed()
    {
        float delta = 0.5f;
        mainConveyor.SetSpeed(mainConveyor.GetSpeed() + delta);
        collectionConveyor.SetSpeed(collectionConveyor.GetSpeed() + delta);
    }

    void RestartSpawner()
    {
        boxSpawner.CancelInvoke(nameof(BoxSpawner.SpawnBox));
        boxSpawner.InvokeRepeating(nameof(BoxSpawner.SpawnBox), 1f, boxSpawner.spawnInterval);
    }
}
