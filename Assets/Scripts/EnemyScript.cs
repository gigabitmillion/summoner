using UnityEngine;

[CreateAssetMenu(fileName = "EnemyScript", menuName = "ScriptableObjects/EnemyScript", order = 1)]
public class EnemyScript : ScriptableObject
{
    public float moveSpeed = 1f;
    public float directionChangeInterval = 1f; // •ûŒü‚ğ•Ï‚¦‚éŠÔŠui•bj

    public float maxX =  1.8f;
    public float minX = -1.8f;
    public float maxY =  2.2f;
    public float minY = -1.0f;
}