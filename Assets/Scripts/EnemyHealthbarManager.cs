using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthbarManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    public Transform target; // enemy head or offset
    public Vector3 offset = Vector3.up * 2f;
    public GameObject fillImage;
    Camera cam;
    public GameObject character;
    private PlayerStats stats;

    void Awake() => cam = Camera.main;

    void Start()
    {
        stats = character.GetComponentInParent<PlayerStats>();
    }
    void Update()
    {
        if (stats != null)
        {
            SetFill(stats.GetHealthNormalized());
        }
    }

    public void SetFill(float t) => fillImage.GetComponent<Image>().fillAmount = Mathf.Clamp01(t);
}
