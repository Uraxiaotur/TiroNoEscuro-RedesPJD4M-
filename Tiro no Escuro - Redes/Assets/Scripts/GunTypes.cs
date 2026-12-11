using UnityEngine;

[CreateAssetMenu(fileName = "GunTypes", menuName = "Scriptable Objects/GunTypes")]
public class GunTypes : ScriptableObject
{
    public Sprite gunSprite;
    public float gunFireRate;
    public string gunName;
    public int gunID;
}
