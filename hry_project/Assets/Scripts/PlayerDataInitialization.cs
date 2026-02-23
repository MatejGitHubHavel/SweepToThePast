using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataInitialization : MonoBehaviour
{
    public PlayerData playerData;

    private void Awake()
    {
        playerData.movementSpeed = playerData.originalMovementSpeed;
        playerData.jumpSpeed = playerData.originalJumpSpeed;
        playerData.isHolding = false;
    }
}
