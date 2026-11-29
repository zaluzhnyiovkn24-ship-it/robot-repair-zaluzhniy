using UnityEngine;

// Зона повільного лікування: поки робот стоїть у ній, раз на healInterval секунд додає amount здоров'я.
public class HealZone : MonoBehaviour
{
    public int amount = 1;
    public float healInterval = 2.0f;

    float timer;

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerController controller =
            other.GetComponent<PlayerController>();

        if (controller == null || controller.health >= controller.maxHealth)
        {
            return;
        }

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f)
        {
            controller.ChangeHealth(amount);
            timer = healInterval;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            timer = 0f;
        }
    }
}
