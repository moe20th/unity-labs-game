using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public int health = 3;
    public int lives = 3;
    public static int score = 0; //made it static cause the coin will increase it

    private float flickerTime = 0f;
    public float flickerDuration = 0.1f;
    private SpriteRenderer sr;
    public bool isImmune = false;
    private float immunityTime = 0f;
    public float immunityDuration = 1.5f;

    public TextMeshProUGUI scoreUI;

    public Image healthBar;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if(isImmune == true){
            SpriteFlicker();
            immunityTime= immunityTime + Time.deltaTime;
            if(immunityTime >= immunityDuration){
                isImmune = false;
                sr.enabled = true;
            }
        }

        scoreUI.text = " " + score;

    }

    void SpriteFlicker(){

        if(flickerTime < flickerDuration){
            flickerTime = flickerTime + Time.deltaTime;
        }
        else if(flickerTime >= flickerDuration){
            sr.enabled = !(sr.enabled);
            flickerTime = 0;
        }

    }

    public void TakeDamage(int damage){
        if(isImmune == false){
            health = health  - damage;

            healthBar.fillAmount = this.health / 3f; //for health bar



            if(health < 0)
                health = 0;
            if(lives > 0 && health == 0){
                FindObjectOfType<LevelManager>().RespawnPlayer();
                health = 3;

                healthBar.fillAmount = this.health / 3f;  //for health bar
                
                lives--;
            }
            else if(lives == 0 && health ==0){
                Debug.Log("Gameover");
                Destroy(this.gameObject);
            }
            Debug.Log("Health: " + health.ToString());
            Debug.Log("Lives: " + lives.ToString());
        }
        isImmune = true;
        immunityTime = 0f;
    }







}
