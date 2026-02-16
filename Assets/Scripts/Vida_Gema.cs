using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHearts = 3;
    public int currentHearts;

    public float invincibilityTime = 1f;
    private bool isInvincible = false;

    private PlayerRespawn respawn;

    void Start()
    {
        currentHearts = maxHearts;
        respawn = GetComponent<PlayerRespawn>();
        UIHearts.instance.UpdateHearts(currentHearts);
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHearts -= damage;
        UIHearts.instance.UpdateHearts(currentHearts);

        if (currentHearts <= 0)
        {
            respawn.Respawn();
        }
        else
        {
            StartCoroutine(Invincibility());
        }
    }

    System.Collections.IEnumerator Invincibility()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityTime);
        isInvincible = false;
    }

    public void Heal(int amount)
    {
        currentHearts = Mathf.Min(currentHearts + amount, maxHearts);
        UIHearts.instance.UpdateHearts(currentHearts);
    }
}