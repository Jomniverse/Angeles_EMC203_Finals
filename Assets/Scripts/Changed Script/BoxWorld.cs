using System.Collections.Generic;
using UnityEngine;

// Only job: create and hold every box in the world (player, ground, random boxes),
// keeping each one's render matrix and CollisionManager entry in sync.
public class BoxWorld
{
    public List<Matrix4x4> PlayerMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> EnemyMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> SolidMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> SpikeMatrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> GoalMatrices { get; } = new List<Matrix4x4>();

    public int PlayerId { get; private set; } = -1;

    private int playerMatrixIndex = -1;

    private HashSet<int> spikeIDs = new HashSet<int>();
    private HashSet<int> goalIDs = new HashSet<int>();
    private Dictionary<int, int> enemyIDs = new Dictionary<int, int>();

    public void CreatePlayer(Vector3 position)
    {
        PlayerId = RegisterObject(position, Quaternion.identity, Vector3.one,
            Vector3.one, isPlayer: true);

        playerMatrixIndex = PlayerMatrices.Count - 1;
    }

    public void CreateSolid(Transform solid)
    {
        RegisterObject(solid.position, Quaternion.identity, Vector3.one,
            Vector3.one, isPlayer: false);
    }

    public void CreateSpike(Transform spike)
    {
        int id = RegisterObject(spike.position, Quaternion.identity, Vector3.one,
            Vector3.one, isPlayer: false, isSpike: true);

        spikeIDs.Add(id);
    }

    public void CreateGoal(Transform goal)
    {
        Vector3 poleScale = new Vector3(0.25f, 10f, 0.25f);
        Vector3 poleOffset = new Vector3(0f, 5f, 0f);

        Vector3 flagScale = new Vector3(2f, 0.75f, 0.5f);
        Vector3 flagOffset = new Vector3(-0.75f, 9.5f, 0f);

        Matrix4x4 poleMatrix = Matrix4x4.TRS(
            goal.position + poleOffset,
            Quaternion.identity,
            poleScale
        );

        Matrix4x4 flagMatrix = Matrix4x4.TRS(
            goal.position + flagOffset,
            Quaternion.identity,
            flagScale
        );

        GoalMatrices.Add(poleMatrix);
        GoalMatrices.Add(flagMatrix);

        Vector3 colliderCenter = goal.position + new Vector3(0.75f, 1.5f, 0f);
        Vector3 colliderSize = new Vector3(2f, 3f, 0.5f);

        int id = CollisionManager.Instance.RegisterCollider(
            colliderCenter, colliderSize, false
        );

        goalIDs.Add(id);
    }

    public int CreateEnemy(Transform enemy)
    {
        int id = RegisterObject(
            enemy.position,
            Quaternion.identity,
            Vector3.one,
            Vector3.one,
            isPlayer: false,
            isEnemy: true
        );

        enemyIDs.Add(id, EnemyMatrices.Count - 1);

        return id;
    }

    public void MoveEnemy(int id, Vector3 position)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(
            position,
            Quaternion.identity,
            Vector3.one
        );

        EnemyMatrices[enemyIDs[id]] = matrix;

        CollisionManager.Instance.UpdateCollider(
            id, position, Vector3.one);

        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }

    public void KillEnemy(int id)
    {
        if (!enemyIDs.ContainsKey(id)) return;

        int index = enemyIDs[id];

        Vector3 position = EnemyMatrices[index].GetColumn(3);

        EnemyMatrices[index] = Matrix4x4.TRS(
            position,
            Quaternion.identity,
            Vector3.zero
        );

        CollisionManager.Instance.RemoveCollider(id);

        enemyIDs.Remove(id);
    }

    public bool IsEnemy(int id)
    {
        return enemyIDs.ContainsKey(id);
    }

    public bool IsSpike(int id)
    {
        return spikeIDs.Contains(id);
    }

    public bool IsGoal(int id)
    {
        return goalIDs.Contains(id);
    }

    // Called every frame by PlayerController to write the player's new position back.
    public void MovePlayer(Vector3 position)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);

        PlayerMatrices[playerMatrixIndex] = matrix;

        CollisionManager.Instance.UpdateCollider(PlayerId, position, Vector3.one);

        CollisionManager.Instance.UpdateMatrix(PlayerId, matrix);
    }

    public bool CheckFireballHit(Vector3 position, Vector3 size)
    {
        AABBBounds fireballBounds = new AABBBounds(
            position, size, -1
        );

        int hitID = -1;

        foreach (KeyValuePair<int, int> enemy in enemyIDs)
        {
            Vector3 enemyPosition =
                EnemyMatrices[enemy.Value].GetColumn(3);

            AABBBounds enemyBounds = new AABBBounds(
                enemyPosition, Vector3.one, enemy.Key
            );

            if (fireballBounds.Intersects(enemyBounds))
            {
                hitID = enemy.Key;
                break;
            }
        }

        if (hitID != -1)
        {
            KillEnemy(hitID);
            return true;
        }

        return false;
    }

    private int RegisterObject(Vector3 position, Quaternion rotation, Vector3 scale,
        Vector3 colliderSize, bool isPlayer, bool isSpike = false, bool isEnemy = false)
    {
        int id = CollisionManager.Instance.RegisterCollider(
       position, colliderSize, isPlayer);

        Matrix4x4 matrix = Matrix4x4.TRS(
            position, rotation, scale);

        if (isPlayer)
        {
            PlayerMatrices.Add(matrix);
        }
        else if (isSpike)
        {
            SpikeMatrices.Add(matrix);
        }
        else if (isEnemy)
        {
            EnemyMatrices.Add(matrix);
        }
        else
        {
            SolidMatrices.Add(matrix);
        }

        CollisionManager.Instance.UpdateMatrix(id, matrix);

        return id;
    }

    public void ClearEnemies()
    {
        foreach (int id in enemyIDs.Keys)
        {
            CollisionManager.Instance.RemoveCollider(id);
        }

        enemyIDs.Clear();
        EnemyMatrices.Clear();
    }
}