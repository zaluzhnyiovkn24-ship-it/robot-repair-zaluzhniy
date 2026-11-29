using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed;
    public bool vertical;
    public float changeTime = 3.0f;
    public int damage = 1;
    // ворог, що час від часу випадково міняє вісь руху (галочка вимкнена за замовчуванням)
    public bool randomAxis = false;

    Rigidbody2D rigidbody2d;
    Animator animator;
    float timer;
    int direction = 1;
    bool broken = true;

    public bool isBroken { get { return broken; } }

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        timer = changeTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer < 0)
        {
            direction = -direction;
            if (randomAxis && Random.value < 0.5f)
            {
                vertical = !vertical;
            }
            timer = changeTime;
        }
    }

    void FixedUpdate()
    {
        if (!broken)
        {
            return;
        }

        Vector2 position = rigidbody2d.position;

        if (vertical)
        {
            position.y = position.y
                + speed * direction * Time.deltaTime;
            animator.SetFloat("Move X", 0);
            animator.SetFloat("Move Y", direction);
        }
        else
        {
            position.x = position.x
                + speed * direction * Time.deltaTime;
            animator.SetFloat("Move X", direction);
            animator.SetFloat("Move Y", 0);
        }

        rigidbody2d.MovePosition(position);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.gameObject.GetComponent<PlayerController>();

        if (player != null)
        {
            player.ChangeHealth(-damage);
        }
    }

    public AudioClip fixSound;

    public void Fix()
    {
        if (fixSound != null)
        {
            AudioSource.PlayClipAtPoint(fixSound, transform.position);
        }
        broken = false;
        rigidbody2d.simulated = false;
        animator.SetTrigger("Fixed");
        UIHandler.instance.EnemyFixed();
    }
}
