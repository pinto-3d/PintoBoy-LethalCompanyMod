using PintoBoy.Assets.Scripts.LethalJumpany;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public enum PintoEnemyType
{
    Spider = 0,
    Slime = 1,
    Lootbug = 2
}

public class LJ_Enemy : NetworkBehaviour
{
    public PintoEnemyType enemyType;
    public float speed = 5f;
    float distance;
    public LethalJumpany game;
    public UnityEvent<LJ_Enemy> onDeath = new UnityEvent<LJ_Enemy>();

    public Animator animator;
    public bool paused = false;

    public bool killedPlayer = false;

    [SerializeField] public AudioClip[] movementSounds;
    float currentMovementSoundTimer = 0f;
    int currentMovementSoundIndex = 0;

    public NetworkVariable<int> parentNetworkID = new NetworkVariable<int>();

    // Start is called before the first frame update
    void Awake()
    {
        distance = 10;
        animator = this.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!game.isBeingUsed)
        {
            return;
        }

        if (killedPlayer)
        {
            if (enemyType == PintoEnemyType.Spider)
            {
                animator.enabled = false;
            }
            return;
        }

        float difference = speed * Time.deltaTime;

        this.transform.position += Vector3.left * difference;

        distance -= difference;

        if (distance < 0)
        {
            onDeath.Invoke(this);
        }


        currentMovementSoundTimer -= Time.deltaTime;
        if (currentMovementSoundTimer < 0)
        {
            game.PlaySound(movementSounds[currentMovementSoundIndex]);
            currentMovementSoundIndex++;
            if (currentMovementSoundIndex >= movementSounds.Length)
            {
                currentMovementSoundIndex = 0;
            }
            currentMovementSoundTimer = movementSounds[currentMovementSoundIndex].length;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(game != null)
            {
                game.PlayerGotHit();
            }
        }
    }

    public void Initialize(LethalJumpany game, Vector3 position, float speed)
    {
        this.game = game;
        this.transform.position += position;
        this.speed += speed;
    }
}
