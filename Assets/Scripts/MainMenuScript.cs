using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static TowerDefenseGamemode;

public class MainMenuScript : MonoBehaviour
{
    public static TowerDefenseGamemode TowerDefenseGamemodeInstance;
    private Difficulty difficulty = Difficulty.Medium;
    public GameObject menuCamera;
    public GameObject playerCamera;
    private GameObject player;
    private Dropdown dropdown;

    [SerializeField]
    private GameObject mainPage, optionsPage, hud;
    void Start()
    {
        GameObject TowerDefenseGamemodeObject = GameObject.FindWithTag("GameController");
        TowerDefenseGamemodeInstance = (TowerDefenseGamemode)TowerDefenseGamemodeObject.GetComponent("TowerDefenseGamemode");
        player = TowerDefenseGamemodeInstance.GetPlayer();
        OpenMenu();
    }

    void OpenMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
        menuCamera.SetActive(true);
        playerCamera.SetActive(false);
        player.GetComponent<FirstPersonController>().enabled = false;
        hud.SetActive(false);
        player.GetComponent<PlayerController>().DisableAttack();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenMenu();
            GetComponent<Canvas>().enabled = true;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartGame()
    {
        TowerDefenseGamemodeInstance.StartGame();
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

    
    public void OnDropdownChanged(int index)
    {
        TowerDefenseGamemodeInstance.SetDifficulty(index);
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
}
