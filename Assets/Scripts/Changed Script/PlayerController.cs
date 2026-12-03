using System.Collections.Generic;
using UnityEngine;

// Only job: read input, apply gravity, and move the player against CollisionManager.
// This is where jump (assignment requirement 1) belongs.

public class PlayerController
{
    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;

    private readonly float speed;
    private readonly float gravity;

    private Vector3 position;
    private Vector3 velocity;

    private bool isGrounded;

    [Header("Jump")]
    private float jumpForce = 19f;
    private float upwardGravity = 4f;
    private float downwardGravity = 2.5f;

    [Header("Health")]
    public int maxHP = 5;
    public int currentHP = 5;

    private float damageCooldown = 1f;
    private float damageTimer = 0f;

    [Header("PowerUps")]
    private float invincibilityTimer;
    private int fireballCount;

    public bool HasWon { get; private set; }



    public PlayerController(
        BoxWorld world,
        PlayerCameraFollow cameraFollow,
        Vector3 startPosition,
        float speed,
        float gravity)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;

        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        if (currentHP <= 0 || HasWon) return;

        if (damageTimer > 0)
        {
            damageTimer -= deltaTime;
        }

        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= deltaTime;
        }

        IsBlocked(position);

        if (currentHP <= 0 || HasWon) return;

        Jump();
        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);

        if (currentHP > 0 && !HasWon)
        {
            MoveVertical(deltaTime);
        }

        world.MovePlayer(position);

        cameraFollow?.SetPlayerPosition(position);
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpForce;
            isGrounded = false;
        }
    }

    private void ApplyGravity(float deltaTime)
    {
        if (velocity.y > 0)
        {
            velocity.y -= gravity * upwardGravity * deltaTime;
        }
        else
        {
            velocity.y -= gravity * downwardGravity * deltaTime;
        }
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0;

        if (Input.GetKey(KeyCode.A)) input -= 1;
        if (Input.GetKey(KeyCode.D)) input += 1;

        if (input < 0)
        {
            FacingDirection = -1;
        }
        else if (input > 0)
        {
            FacingDirection = 1;
        }

        float currentSpeed = speed;

        if (!isGrounded)
        {
            currentSpeed *= 0.5f;
        }

        Vector3 target = position;
        target.x += input * currentSpeed * deltaTime;

        if (!IsBlocked(target))
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        Vector3 target = position;
        target.y += velocity.y * deltaTime;

        isGrounded = false;

        if (IsBlocked(target))
        {
            if (velocity.y < 0)
            {
                isGrounded = true;
            }

            velocity.y = 0;
        }
        else
        {
            position.y = target.y;
        }
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        List<int> collidedIDs;

        CollisionManager.Instance.CheckCollision(
            world.PlayerId,
            proposedPosition,
            out collidedIDs
        );

        bool blocked = false;

        for (int i = 0; i < collidedIDs.Count; i++)
        {
            int id = collidedIDs[i];

            if (world.IsSpike(id))
            {
                if (!IsInvincible)
                {
                    KillPlayer();
                    return true;
                }

                blocked = true;
            }
            else if (world.IsGoal(id))
            {
                WinGame();
                return true;
            }
            else if (world.IsEnemy(id))
            {
                if (IsInvincible)
                {
                    world.KillEnemy(id);
                }
                else
                {
                    TakeEnemyDamage();
                    blocked = true;
                }
            }
            else
            {
                blocked = true;
            }
        }

        return blocked;
    }

    public bool IsInvincible
    {
        get { return invincibilityTimer > 0; }
    }

    public int FacingDirection { get; private set; } = 1;

    public Vector3 Position
    {
        get { return position; }
    }

    public void KillPlayer()
    {
        currentHP = 0;
        velocity = Vector3.zero;
    }

    public void WinGame()
    {
        HasWon = true;
        velocity = Vector3.zero;
    }

    public void TakeDamage(int damage)
    {
        if (IsInvincible) return;

        currentHP = Mathf.Max(0, currentHP - damage);
    }

    public void TakeEnemyDamage()
    {
        if (IsInvincible ||
            damageTimer > 0 ||
            currentHP <= 0 ||
            HasWon)
        {
            return;
        }

        TakeDamage(1);

        damageTimer = damageCooldown;
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(maxHP, currentHP + amount);
    }

    public void Respawn(Vector3 spawnPosition)
    {
        position = spawnPosition;
        velocity = Vector3.zero;
        isGrounded = false;

        currentHP = maxHP;

        invincibilityTimer = 0f;
        fireballCount = 0;
        damageTimer = 0f;

        world.MovePlayer(position);

        cameraFollow?.SetPlayerPosition(position);
    }

    public void CollectFireball()
    {
        fireballCount++;
    }

    public bool UseFireball()
    {
        if (fireballCount <= 0)
        {
            return false;
        }

        fireballCount--;

        return true;
    }

    public void CollectExtraLife()
    {
        if (currentHP == maxHP)
        {
            maxHP++;
        }

        currentHP++;
    }

    public void ActivateInvincibility(float duration)
    {
        invincibilityTimer = duration;
    }
}