using UnityEngine;

public class GunCollectable : MonoBehaviour
{
    public GunTypes gunType;
    public SpriteRenderer gunSr => GetComponent<SpriteRenderer>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gunType) gunSr.sprite = gunType.gunSprite;
    }

    public void GunPickedUp(GunTypes newGun)
    {
        gunType = newGun;
        gunSr.sprite = gunType.gunSprite;
    }
}
