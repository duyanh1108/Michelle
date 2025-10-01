using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerManager : MonoBehaviour, IGameManager
{
    public ManagerStatus status { get; private set; }

    public int oxygen { get; private set; }
    public int maxOxygen { get; private set; }

    public int health { get; private set; }
    public int maxHealth { get; private set; }

    [Header("UI References")]
    public GameObject gameOverPage;


    private bool isDead = false;

    public void Startup()
    {
        Debug.Log("Player manager starting...");

        oxygen = 100;
        maxOxygen = 100;

        health = 100;
        maxHealth = 100;

        status = ManagerStatus.Started;
        isDead = false;
    }

    public void ChangeOxygen(int value)
    {
        if (isDead) return;

        oxygen += value;

        if (oxygen > maxOxygen) oxygen = maxOxygen;
        if (oxygen <= 0)
        {
            oxygen = 0;
            Die();
        }

        Debug.Log($"Oxygen: {oxygen}/{maxOxygen}");
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            health = 0;
            Die();
        }

        Debug.Log($"Health: {health}/{maxHealth}");
    }

    private void Die()
    {
        if (gameOverPage != null)
        {
            gameOverPage.SetActive(true);
        }
        else
        {
            Debug.LogWarning("GameOverPage is not assigned!");
        }


    }

    public bool IsDead()
    {
        return isDead;
    }

    public void Kill()
    {
        if (!isDead)
            Die();
    }


}
