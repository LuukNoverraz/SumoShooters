using UnityEngine;

public class Death : MonoBehaviour
{
    public GameController gameController;

    void OnTriggerEnter(Collider collision)
    {
        // Players that fall off lose a life and come back above the stage
        if (collision.gameObject.tag == "Players")
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            player.Respawn();
            gameController.LifeLost(player.number);
        }
    }
}
