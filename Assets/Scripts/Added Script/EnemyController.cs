using System.Collections.Generic;
using UnityEngine;

public class EnemyController
{
    private readonly BoxWorld world;
    private readonly int enemyID;
    private readonly float speed;

    private Vector3 position;

    private int direction = -1;

    public EnemyController(
        BoxWorld world,
        int enemyID,
        Vector3 position,
        float speed)
    {
        this.world = world;
        this.enemyID = enemyID;
        this.position = position;
        this.speed = speed;
    }

    public void Tick(float deltaTime, PlayerController player)
    {
        if (!world.IsEnemy(enemyID)) return;

        Vector3 target = position;

        target.x += direction * speed * deltaTime;

        if (IsBlocked(target, player) || !HasGround(target))
        {
            direction *= -1;
            return;
        }

        position = target;

        world.MoveEnemy(enemyID, position);
    }

    private bool IsBlocked(Vector3 target, PlayerController player)
    {
        List<int> collidedIDs;

        bool collided = CollisionManager.Instance.CheckCollision(
            enemyID,
            target,
            out collidedIDs
        );

        for (int i = 0; i < collidedIDs.Count; i++)
        {
            if (collidedIDs[i] == world.PlayerId)
            {
                if (player.IsInvincible)
                {
                    world.KillEnemy(enemyID);
                    return true;
                }

                player.TakeEnemyDamage();
            }
        }

        return collided;
    }

    private bool HasGround(Vector3 target)
    {
        Vector3 groundCheck = target;

        groundCheck.x += direction * 0.5f;
        groundCheck.y -= 0.55f;

        for (int i = 0; i < world.SolidMatrices.Count; i++)
        {
            Vector3 solidPosition =
                world.SolidMatrices[i].GetColumn(3);

            if (Mathf.Abs(groundCheck.x - solidPosition.x) <= 0.5f &&
                Mathf.Abs(groundCheck.y - solidPosition.y) <= 0.5f &&
                Mathf.Abs(groundCheck.z - solidPosition.z) <= 0.5f)
            {
                return true;
            }
        }

        return false;
    }
}