using UnityEngine;

public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Materials")]
    public Material playerMaterial;
    public Material solidMaterial;
    public Material spikeMaterial;
    public Material goalMaterial;
    public Material enemyMaterial;

    [Header("Powerup Materials")]
    public Material fireballPowerupMaterial;
    public Material extraLifeMaterial;
    public Material invincibilityPowerupMaterial;
    public Material fireballMaterial;
    public Material invinciblePlayerMaterial;

    [Header("Player")]
    public Transform playerSpawn;
    public float movementSpeed = 5f;
    public float gravity = 9.8f;

    [Header("Level Design")]
    public Transform[] solidObjects = new Transform[0];
    public Transform[] instakillObjects = new Transform[0];
    public Transform goalObject;

    [Header("Enemies")]
    public Transform[] enemyObjects = new Transform[0];
    public float enemySpeed = 2f;

    [Header("Powerups")]
    public Transform[] fireballPowerups = new Transform[0];
    public Transform[] extraLifePowerups = new Transform[0];
    public Transform[] invincibilityPowerups = new Transform[0];

    public float fireballSpeed = 10f;
    public float fireballLifetime = 3f;
    public float invincibilityDuration = 5f;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("UI")]
    public UIManager uiManager;

    private BoxWorld world;
    private PlayerController player;
    private EnemyController[] enemies;
    private PowerupController powerups;

    private Mesh cubeMesh;
    private Mesh spikeMesh;

    private InstancedBoxRenderer playerRenderer;
    private InstancedBoxRenderer solidRenderer;
    private InstancedBoxRenderer spikeRenderer;
    private InstancedBoxRenderer goalRenderer;
    private InstancedBoxRenderer enemyRenderer;

    private InstancedBoxRenderer fireballPowerupRenderer;
    private InstancedBoxRenderer extraLifeRenderer;
    private InstancedBoxRenderer invincibilityRenderer;
    private InstancedBoxRenderer fireballRenderer;
    private InstancedBoxRenderer invinciblePlayerRenderer;

    private bool winShown = false;

    void Start()
    {
        cubeMesh = CubeMeshBuilder.Build();
        spikeMesh = PyramidMeshBuilder.Build();

        playerRenderer = new InstancedBoxRenderer(
            cubeMesh, playerMaterial);

        solidRenderer = new InstancedBoxRenderer(
            cubeMesh, solidMaterial);

        spikeRenderer = new InstancedBoxRenderer(
            spikeMesh, spikeMaterial);

        goalRenderer = new InstancedBoxRenderer(
            cubeMesh, goalMaterial);

        enemyRenderer = new InstancedBoxRenderer(
            cubeMesh, enemyMaterial);

        fireballPowerupRenderer = new InstancedBoxRenderer(
            cubeMesh, fireballPowerupMaterial);

        extraLifeRenderer = new InstancedBoxRenderer(
            cubeMesh, extraLifeMaterial);

        invincibilityRenderer = new InstancedBoxRenderer(
            cubeMesh, invincibilityPowerupMaterial);

        fireballRenderer = new InstancedBoxRenderer(
            cubeMesh, fireballMaterial);

        invinciblePlayerRenderer = new InstancedBoxRenderer(
            cubeMesh, invinciblePlayerMaterial);

        world = new BoxWorld();

        world.CreatePlayer(playerSpawn.position);

        GenerateLevel();

        player = new PlayerController(
            world,
            cameraFollow,
            playerSpawn.position,
            movementSpeed,
            gravity
        );

        GenerateEnemies();

        powerups = new PowerupController(
            world,
            fireballSpeed,
            fireballLifetime,
            invincibilityDuration
        );

        powerups.CreatePowerups(
            fireballPowerups,
            extraLifePowerups,
            invincibilityPowerups
        );
    }

    void Update()
    {
        if (!player.HasWon)
        {
            if (player.currentHP > 0)
            {
                player.Tick(Time.deltaTime);
            }

            if (!player.HasWon && player.currentHP > 0)
            {
                powerups.Tick(Time.deltaTime, player);

                for (int i = 0; i < enemies.Length; i++)
                {
                    if (player.currentHP <= 0) break;

                    if (enemies[i] != null)
                    {
                        enemies[i].Tick(Time.deltaTime, player);
                    }
                }
            }

            if (player.currentHP <= 0)
            {
                RespawnPlayer();
            }
        }

        if (player.HasWon && !winShown)
        {
            winShown = true;

            if (uiManager != null)
            {
                uiManager.StopTimer();
                uiManager.ShowCongratulations();
            }
        }

        if (uiManager != null)
        {
            uiManager.UpdateHealth(
                player.currentHP, player.maxHP);
        }

        if (player.IsInvincible)
        {
            invinciblePlayerRenderer.Render(
                world.PlayerMatrices);
        }
        else
        {
            playerRenderer.Render(
                world.PlayerMatrices);
        }

        solidRenderer.Render(world.SolidMatrices);
        spikeRenderer.Render(world.SpikeMatrices);
        goalRenderer.Render(world.GoalMatrices);
        enemyRenderer.Render(world.EnemyMatrices);

        fireballPowerupRenderer.Render(
            powerups.FireballPowerupMatrices);

        extraLifeRenderer.Render(
            powerups.ExtraLifeMatrices);

        invincibilityRenderer.Render(
            powerups.InvincibilityMatrices);

        fireballRenderer.Render(
            powerups.FireballMatrices);
    }

    private void GenerateLevel()
    {
        for (int i = 0; i < solidObjects.Length; i++)
        {
            if (solidObjects[i] != null)
            {
                world.CreateSolid(solidObjects[i]);
            }
        }

        for (int i = 0; i < instakillObjects.Length; i++)
        {
            if (instakillObjects[i] != null)
            {
                world.CreateSpike(instakillObjects[i]);
            }
        }

        if (goalObject != null)
        {
            world.CreateGoal(goalObject);
        }
    }

    private void GenerateEnemies()
    {
        enemies = new EnemyController[enemyObjects.Length];

        for (int i = 0; i < enemyObjects.Length; i++)
        {
            if (enemyObjects[i] != null)
            {
                int id = world.CreateEnemy(enemyObjects[i]);

                enemies[i] = new EnemyController(
                    world,
                    id,
                    enemyObjects[i].position,
                    enemySpeed
                );
            }
        }
    }

    private void OnDestroy()
    {
        if (cubeMesh != null)
        {
            Destroy(cubeMesh);
        }

        if (spikeMesh != null)
        {
            Destroy(spikeMesh);
        }
    }

    private void OnDrawGizmos()
    {
        if (playerSpawn != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(
                playerSpawn.position, Vector3.one);
        }

        if (solidObjects != null)
        {
            Gizmos.color = Color.gray;

            for (int i = 0; i < solidObjects.Length; i++)
            {
                if (solidObjects[i] != null)
                {
                    Gizmos.DrawWireCube(
                        solidObjects[i].position, Vector3.one);
                }
            }
        }

        if (instakillObjects != null)
        {
            Gizmos.color = Color.red;

            for (int i = 0; i < instakillObjects.Length; i++)
            {
                if (instakillObjects[i] != null)
                {
                    DrawSpikeGizmo(
                        instakillObjects[i].position);
                }
            }
        }

        if (goalObject != null)
        {
            Gizmos.color = Color.green;

            DrawGoalGizmo(goalObject.position);
        }

        DrawObjectGizmos(enemyObjects, Color.yellow);
        DrawObjectGizmos(fireballPowerups, Color.red);
        DrawObjectGizmos(extraLifePowerups, Color.green);
        DrawObjectGizmos(invincibilityPowerups, Color.magenta);
    }

    private void DrawObjectGizmos(
        Transform[] objects, Color color)
    {
        if (objects == null) return;

        Gizmos.color = color;

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                Gizmos.DrawWireCube(
                    objects[i].position,
                    color == Color.yellow ? Vector3.one : Vector3.one * 0.5f
                );
            }
        }
    }

    private void DrawSpikeGizmo(Vector3 position)
    {
        Vector3[] vertices =
        {
            position + new Vector3(-0.5f, -0.5f, -0.5f),
            position + new Vector3( 0.5f, -0.5f, -0.5f),
            position + new Vector3(-0.5f, -0.5f,  0.5f),
            position + new Vector3( 0.5f, -0.5f,  0.5f),
            position + new Vector3(0, 0.5f, 0)
        };

        int[] edges =
        {
            0, 1, 0, 2, 1, 3, 2, 3,
            0, 4, 1, 4, 2, 4, 3, 4
        };

        for (int i = 0; i < edges.Length; i += 2)
        {
            Gizmos.DrawLine(
                vertices[edges[i]],
                vertices[edges[i + 1]]
            );
        }
    }

    private void DrawGoalGizmo(Vector3 position)
    {
        Vector3 poleCenter = position + new Vector3(0f, 5f, 0f);
        Vector3 poleSize = new Vector3(0.25f, 10f, 0.25f);

        Vector3 flagCenter = position + new Vector3(-0.75f, 9.5f, 0f);
        Vector3 flagSize = new Vector3(2f, 0.75f, 0.5f);

        Gizmos.DrawWireCube(poleCenter, poleSize);
        Gizmos.DrawWireCube(flagCenter, flagSize);
    }

    private void RespawnPlayer()
    {
        player.Respawn(playerSpawn.position);

        world.ClearEnemies();

        GenerateEnemies();

        powerups.ResetPowerups(
            fireballPowerups,
            extraLifePowerups,
            invincibilityPowerups
        );

        if (uiManager != null)
        {
            uiManager.ResetHealth();
        }
    }
}
