using UnityEngine;

// Plays as player 2, by giving the same kind of swipes a person does
public class ComputerPlayer : MonoBehaviour
{
    public PlayerController player;
    public float minWait = 0.6f;
    public float maxWait = 1.2f;
    public float speed = 6.5f;
    public float longestSwipe = 0.5f;
    public float aimError = 12f;

    private float nextShot;
    private int misses;     // Shots since the last hit, every miss makes the next one harder

    void Start()
    {
        enabled = Match.computer;
        nextShot = Time.time + 1.5f;
    }

    void Update()
    {
        bool falling = OverEdge(player.rb.velocity * 0.45f);
        if (Time.time < nextShot && !(falling && Time.time > nextShot - 0.4f)) return;
        nextShot = Time.time + Random.Range(minWait, maxWait);

        Vector3 here = transform.position;
        Vector3 wanted;
        GameObject powerUp = GameObject.FindGameObjectWithTag("PowerUp");

        if (falling)
        {
            // Back to the middle
            wanted = -here;
        }
        else if (powerUp && Random.value < 0.5f)
        {
            wanted = powerUp.transform.position - here;
        }
        else
        {
            wanted = player.opponent.transform.position - here;
            wanted.y = 0;
            // Go around when something in the middle is in the way
            float turn = Random.Range(-aimError, aimError);
            if (Blocked(wanted)) turn += Random.value < 0.5f ? -50f : 50f;
            wanted = Quaternion.Euler(0, turn, 0) * wanted;
        }

        wanted.y = 0;
        float power = 1f + Mathf.Min(misses, 8) * 0.125f;
        wanted = wanted.normalized * speed * (falling ? 0.5f : power);

        // The swipe that turns the current speed into the wanted speed
        Vector3 push = (wanted - player.rb.velocity) * player.rb.mass / player.Force;
        player.Shoot(Vector2.ClampMagnitude(new Vector2(push.x, push.z), longestSwipe * power));
        misses++;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Players") misses = 0;
    }

    bool Blocked(Vector3 distance)
    {
        int stage = ~(1 << gameObject.layer | 1 << player.opponent.gameObject.layer);
        return Physics.Raycast(transform.position + Vector3.up * 0.4f, distance, distance.magnitude, stage, QueryTriggerInteraction.Ignore);
    }

    // Is there no floor at this distance?
    bool OverEdge(Vector3 distance)
    {
        distance.y = 0;
        return !Physics.Raycast(transform.position + distance + Vector3.up * 2f, Vector3.down, 6f, ~(1 << gameObject.layer), QueryTriggerInteraction.Ignore);
    }
}
