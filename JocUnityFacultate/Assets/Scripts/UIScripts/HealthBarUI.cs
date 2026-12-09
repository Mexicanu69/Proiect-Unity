using UnityEngine;
using UnityEngine.UI; 

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] Health health;
    [SerializeField] Slider healthSlider;
    [SerializeField] bool facesCamera;
    [SerializeField] Canvas bar;
    [SerializeField] bool hideUntilDamaged;
    private CanvasGroup barGroup;
    private Transform cam;

    void OnEnable()
    {
        health.OnDamaged += ShowBar;
        //activam bara doar la primul hit si doar in cazul inamicilor cu hideuntilDamaged==true
        //deci setam transparenta la 0 la inceput
        if(bar) barGroup = bar.GetComponent<CanvasGroup>();
        if (hideUntilDamaged && barGroup) barGroup.alpha = 0f;
        
        health.OnHealthChange += UpdateBar;
        UpdateBar(health.CurrentHealth, health.MaxHealth);
        
    }
    void OnDisable()
    {
        health.OnDamaged -= ShowBar;
        health.OnHealthChange -= UpdateBar;
    }
    void ShowBar(float amt)
    {
        health.OnDamaged -= ShowBar;
        if(barGroup)
            barGroup.alpha = 1f;
    }

    void UpdateBar(float currentHealth, float maxHealth)
    {
        healthSlider.value = maxHealth > 0f ? currentHealth / maxHealth : 0f;

    }
    void Awake()
    {
        if (Camera.main) cam = Camera.main.transform;
    }
    void LateUpdate()
    {
        //daca field ul facesCamera e false, nu aplicam rotirea, daca e true, anulam rotirea mostenita prin rotirea camerei
        if (facesCamera && bar && cam)
            bar.transform.rotation = cam.rotation;
    }
    void Start()
    {
        UpdateBar(health.CurrentHealth, health.MaxHealth);
    }
}
