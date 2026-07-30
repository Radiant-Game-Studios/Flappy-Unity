using UnityEngine;

public class PipeController : MonoBehaviour
{
    // При столкновении с игроком (коллайдеры труб)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
    }

    // При входе в триггер (между трубами)
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore();
        }
    }
}