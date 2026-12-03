using System.Collections.Generic;
using UnityEngine;

public class PowerupController
{
    private readonly BoxWorld world;

    private readonly float fireballSpeed;
    private readonly float fireballLifetime;
    private readonly float invincibilityDuration;

    public List<Matrix4x4> FireballPowerupMatrices { get; } =
        new List<Matrix4x4>();

    public List<Matrix4x4> ExtraLifeMatrices { get; } =
        new List<Matrix4x4>();

    public List<Matrix4x4> InvincibilityMatrices { get; } =
        new List<Matrix4x4>();

    public List<Matrix4x4> FireballMatrices { get; } =
        new List<Matrix4x4>();

    private List<Vector3> fireballPositions = new List<Vector3>();
    private List<int> fireballDirections = new List<int>();
    private List<float> fireballTimers = new List<float>();

    private Vector3 powerupSize = new Vector3(0.5f, 0.5f, 0.5f);
    private Vector3 fireballSize = new Vector3(0.5f, 0.5f, 0.5f);

    public PowerupController(
        BoxWorld world,
        float fireballSpeed,
        float fireballLifetime,
        float invincibilityDuration)
    {
        this.world = world;
        this.fireballSpeed = fireballSpeed;
        this.fireballLifetime = fireballLifetime;
        this.invincibilityDuration = invincibilityDuration;
    }

    public void CreatePowerups(
        Transform[] fireballPowerups,
        Transform[] extraLifePowerups,
        Transform[] invincibilityPowerups)
    {
        CreateObjects(fireballPowerups, FireballPowerupMatrices);
        CreateObjects(extraLifePowerups, ExtraLifeMatrices);
        CreateObjects(invincibilityPowerups, InvincibilityMatrices);
    }

    private void CreateObjects(
        Transform[] objects,
        List<Matrix4x4> matrices)
    {
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] == null) continue;

            matrices.Add(Matrix4x4.TRS(
                objects[i].position,
                Quaternion.identity,
                powerupSize
            ));
        }
    }

    public void Tick(float deltaTime, PlayerController player)
    {
        CollectPowerups(player);

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (player.UseFireball())
            {
                CreateFireball(player);
            }
        }

        MoveFireballs(deltaTime);
    }

    private void CollectPowerups(PlayerController player)
    {
        for (int i = FireballPowerupMatrices.Count - 1; i >= 0; i--)
        {
            Vector3 position = FireballPowerupMatrices[i].GetColumn(3);

            if (IsOverlapping(
                player.Position, Vector3.one,
                position, powerupSize))
            {
                player.CollectFireball();

                FireballPowerupMatrices.RemoveAt(i);
            }
        }

        for (int i = ExtraLifeMatrices.Count - 1; i >= 0; i--)
        {
            Vector3 position = ExtraLifeMatrices[i].GetColumn(3);

            if (IsOverlapping(
                player.Position, Vector3.one,
                position, powerupSize))
            {
                player.CollectExtraLife();

                ExtraLifeMatrices.RemoveAt(i);
            }
        }

        for (int i = InvincibilityMatrices.Count - 1; i >= 0; i--)
        {
            Vector3 position = InvincibilityMatrices[i].GetColumn(3);

            if (IsOverlapping(
                player.Position, Vector3.one,
                position, powerupSize))
            {
                player.ActivateInvincibility(invincibilityDuration);

                InvincibilityMatrices.RemoveAt(i);
            }
        }
    }

    private void CreateFireball(PlayerController player)
    {
        Vector3 position = player.Position;

        position.x += player.FacingDirection * 0.8f;

        fireballPositions.Add(position);
        fireballDirections.Add(player.FacingDirection);
        fireballTimers.Add(fireballLifetime);

        FireballMatrices.Add(Matrix4x4.TRS(
            position,
            Quaternion.identity,
            fireballSize
        ));
    }

    private void MoveFireballs(float deltaTime)
    {
        for (int i = FireballMatrices.Count - 1; i >= 0; i--)
        {
            fireballTimers[i] -= deltaTime;

            if (fireballTimers[i] <= 0)
            {
                RemoveFireball(i);
                continue;
            }

            Vector3 target = fireballPositions[i];

            target.x += fireballDirections[i] *
                        fireballSpeed * deltaTime;

            if (CheckFireballCollision(target))
            {
                RemoveFireball(i);
                continue;
            }

            fireballPositions[i] = target;

            FireballMatrices[i] = Matrix4x4.TRS(
                target,
                Quaternion.identity,
                fireballSize
            );
        }
    }

    private bool CheckFireballCollision(Vector3 position)
    {
        for (int i = 0; i < world.SolidMatrices.Count; i++)
        {
            Vector3 solidPosition =
                world.SolidMatrices[i].GetColumn(3);

            if (IsOverlapping(
                position, fireballSize,
                solidPosition, Vector3.one))
            {
                return true;
            }
        }

        for (int i = 0; i < world.SpikeMatrices.Count; i++)
        {
            Vector3 spikePosition =
                world.SpikeMatrices[i].GetColumn(3);

            if (IsOverlapping(
                position, fireballSize,
                spikePosition, Vector3.one))
            {
                return true;
            }
        }

        return world.CheckFireballHit(position, fireballSize);
    }

    private void RemoveFireball(int index)
    {
        fireballPositions.RemoveAt(index);
        fireballDirections.RemoveAt(index);
        fireballTimers.RemoveAt(index);
        FireballMatrices.RemoveAt(index);
    }

    private bool IsOverlapping(
        Vector3 positionA, Vector3 sizeA,
        Vector3 positionB, Vector3 sizeB)
    {
        Vector3 distance = positionA - positionB;
        Vector3 combinedSize = (sizeA + sizeB) * 0.5f;

        return Mathf.Abs(distance.x) <= combinedSize.x &&
               Mathf.Abs(distance.y) <= combinedSize.y &&
               Mathf.Abs(distance.z) <= combinedSize.z;
    }

    public void ClearFireballs()
    {
        fireballPositions.Clear();
        fireballDirections.Clear();
        fireballTimers.Clear();
        FireballMatrices.Clear();
    }

    public void ResetPowerups(
    Transform[] fireballPowerups,
    Transform[] extraLifePowerups,
    Transform[] invincibilityPowerups)
    {
        FireballPowerupMatrices.Clear();
        ExtraLifeMatrices.Clear();
        InvincibilityMatrices.Clear();

        ClearFireballs();

        CreatePowerups(
            fireballPowerups,
            extraLifePowerups,
            invincibilityPowerups
        );
    }
}