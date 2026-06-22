using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static TowerDefenseGamemode;

public class MainMenuScript : MonoBehaviour
{
    public static TowerDefenseGamemode gmInstance;
    public GameObject menuCamera;
    public GameObject playerCamera;
    private GameObject player;
    [SerializeField]
    private GameObject mainPage, optionsPage, pausePage, hud;
    void Start()
    {
        GameObject TowerDefenseGamemodeObject = GameObject.FindWithTag("GameController");
        gmInstance = (TowerDefenseGamemode)TowerDefenseGamemodeObject.GetComponent("TowerDefenseGamemode");
        player = gmInstance.GetPlayer();
        OpenMenu(mainPage);
    }

    void OpenMenu(GameObject menuName)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        menuCamera.SetActive(true);
        playerCamera.SetActive(false);
        player.GetComponent<FirstPersonController>().enabled = false;
        hud.SetActive(false);
        player.GetComponent<PlayerController>().DisableAttack();
        PageToggle(menuName);
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!mainPage.activeSelf)
            {
                OpenMenu(pausePage);
                GetComponent<Canvas>().enabled = true;
            }
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        gmInstance.StartGame();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        menuCamera.SetActive(false);
        playerCamera.SetActive(true);
        GetComponent<Canvas>().enabled = false;
        player.GetComponent<FirstPersonController>().enabled = true;
        hud.SetActive(true);
        player.GetComponent<PlayerController>().EnableAttack();
        mainPage.active = false;
    }


    public void OnDropdownChanged(int index)
    {
        gmInstance.SetDifficulty(index);
    }

    public void OnOptionsClicked()
    {
        mainPage.SetActive(false);
        optionsPage.SetActive(true);
    }

    public void OnBackClicked()
    {
        mainPage.SetActive(true);
        optionsPage.SetActive(false);
    }

    public void OnResumeClicked()
    {
        pausePage.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        menuCamera.SetActive(false);
        playerCamera.SetActive(true);
        GetComponent<Canvas>().enabled = false;
        player.GetComponent<FirstPersonController>().enabled = true;
        hud.SetActive(true);
        player.GetComponent<PlayerController>().EnableAttack();
    }

    private void PageToggle(GameObject menuName)
    {
        mainPage.SetActive(false);
        optionsPage.SetActive(false);
        pausePage.SetActive(false);
        menuName.SetActive(true);
    }

    public void OnWaveSettingChanged(int index)
    {
        switch (index)
        {
            case 0:
                gmInstance.SetWaves(5);
                gmInstance.SetGameLength(195f);
                break;
            case 1:
                gmInstance.SetWaves(12);
                gmInstance.SetGameLength(315f);
                break;
            case 2:
                gmInstance.SetWaves(20);
                gmInstance.SetGameLength(615f);
                break;
        }
    }

    public void OnExitToMainMenu()
    {
        SceneManager.LoadScene("MainScene");
    }
}
