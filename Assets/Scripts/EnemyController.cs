using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public bool isDead;
    public Animator anim;
    public SpriteRenderer renderer;
    public Color OriginalColor;
    public Image HPBar;
    public TMP_Text HPText;

    public GameObject VictoryPanel;
    public GameObject ButtonPanel;
    public Transform AttackVFXTransform;
    void Start()
    {
        health = maxHealth;
        OriginalColor = renderer.color;
        VictoryPanel.SetActive(false);
    }

    void Update()
    {
        UpdateHPUI();
    }
    public void Hurt(float damage)
    {
        health -= damage;
        renderer.color = Color.red;
        if (health <= 0)
        {
            Death();
        }
        else
        {
            anim.Play("Hurt");
        }
    }
    public void Death()
    {
        health = 0;
        anim.Play("Death");
        isDead = true;
        Destroy(gameObject, 1f);
    }
    public void ReturnToIdle()
    {
        renderer.color = OriginalColor;
        anim.Play("Idle");
    }
    public void UpdateHPUI()
    {
            HPBar.fillAmount = health / maxHealth;
            HPText.text = health.ToString();
    }
    public void SetVictoryScreen()
    {
        VictoryPanel.SetActive(true);
        ButtonPanel.SetActive(true);
    }
}
