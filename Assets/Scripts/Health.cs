using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int health = 100;

    private int MAX_HEALTH = 100;
    public string currentScene = "";

    // Update is called once per frame
 

    private void OnTriggerEnter2D(Collider2D collision)
   {
        if (collision.CompareTag("Obstacle"))
        {
            Death();
            Die();
        
        }
   }

      void Death()
   {
        if(currentScene != "")
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(currentScene);
        }
   }


    public void SetHealth1(int maxHealth, int health)
    {
        this.MAX_HEALTH = maxHealth;
        this.health = health;
    }

    public void Damage(int amount)
    {
        if(amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Cannot have negative Damage");
        }

        this.health -= amount;

        if(health <= 0)
        {
            Death();
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new System.ArgumentOutOfRangeException("Cannot have negative healing");
        }

        bool wouldBeOverMaxHealth = health + amount > MAX_HEALTH;

        if (wouldBeOverMaxHealth)
        {
            this.health = MAX_HEALTH;
        }
        else
        {
            this.health += amount;
        }
    }

    private void Die()
    {
        if(gameObject != GameObject.FindWithTag("Player"))
        {
            Destroy(gameObject);
        }        
    }

}
