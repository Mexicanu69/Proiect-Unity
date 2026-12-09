using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Projectile")]
public class ProjectileData : ScriptableObject
{
    public Projectile prefab;
    public float speed;
    public float damage;
    public float timeToRelease = 10;
    public float lifetime = 2f;
}
