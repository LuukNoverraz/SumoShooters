using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float normalForce = 0.75f;
    private const float normalMass = 0.05f;
    private const float normalSize = 0.75f;

    public int number = 1;
    public PlayerController opponent;
    public Rigidbody rb;
    public float startZ;
    public Renderer playerRenderer;
    [SerializeField] private float multiplier = 2.5f;

    public GameObject slownessParticle;
    public MeshFilter meshFilter;
    public Collider boxCollider;
    private GameController gameController;

    // Every power-up effect has its own end time, so they never cancel each other
    private float bigUntil;
    private float slowUntil;
    private float cubeUntil;
    private float powerUpUntil;
    private float force = normalForce;

    public float Force { get { return force; } }
    public bool Slow { get { return Time.time < slowUntil; } }

    void Start()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>();
        Color color = Match.GetColor(number);
        playerRenderer.material.color = color;
        gameController.SetStockColor(number, color);
        UpdatePowerUps();
    }

    void Update()
    {
        UpdatePowerUps();
    }

    void OnCollisionEnter(Collision collision)
    {
        // Multiply other players force by impact (so other players get knocked off the map easier)
        if (collision.gameObject.tag == "Players")
        {
            opponent.rb.velocity *= multiplier;
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        // One power-up at a time per player
        if (collision.gameObject.tag != "PowerUp" || Time.time < powerUpUntil) return;

        collision.enabled = false;
        ParticleSystem particle = Instantiate(gameController.powerUpDisappear, collision.transform.position, Quaternion.identity);
        Destroy(collision.gameObject, 0.5f);
        Destroy(particle.gameObject, 1.0f);

        switch (Random.Range(0, 3))
        {
            case 0:
                // Players size increases
                powerUpUntil = bigUntil = Time.time + 3.0f;
                break;
            case 1:
                // Other player gets immobilized
                powerUpUntil = opponent.slowUntil = Time.time + 4.0f;
                break;
            case 2:
                // Player gets turned into cube
                powerUpUntil = cubeUntil = Time.time + 10.0f;
                break;
        }
    }

    void UpdatePowerUps()
    {
        bool big = Time.time < bigUntil;
        bool cube = Time.time < cubeUntil;

        float mass = big ? 1.0f : normalMass;
        if (rb.mass != mass)
        {
            rb.mass = mass;
            transform.localScale = Vector3.one * (big ? 1.0f : normalSize);
        }
        force = Slow ? 0.05f : big ? 20.0f : normalForce;

        if (slownessParticle.activeSelf != Slow) slownessParticle.SetActive(Slow);
        if (boxCollider.enabled != cube)
        {
            boxCollider.enabled = cube;
            meshFilter.sharedMesh = (cube ? gameController.Cube : gameController.Sphere).sharedMesh;
        }
    }

    // A swipe over the whole height of the screen is 1
    public void Shoot(Vector2 swipe)
    {
        rb.AddForce(new Vector3(swipe.x, 0.0f, swipe.y) * force, ForceMode.Impulse);
    }

    public void Respawn()
    {
        rb.position = transform.position = new Vector3(0.0f, 2.0f, startZ);
        rb.velocity = rb.angularVelocity = Vector3.zero;
    }
}
