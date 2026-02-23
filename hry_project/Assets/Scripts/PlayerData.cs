using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Player Data")]
public class PlayerData : ScriptableObject
{
    public float movementSpeed = 5.0f;
    public float originalMovementSpeed = 5.0f;
    public float jumpSpeed = 5.0f;
    public float originalJumpSpeed = 5.0f;
    public float originalMass = 1f;
    public bool facingRight = true;
    public bool isHolding = false;

}
