using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "TD/Enemy Data")]
public class EnemyData : ScriptableObject
{

    
    [Header("Basic Info")]
    public string displayName;
    public GameObject prefab;
    public GameObject Prefab => prefab;

    [Header("Stats")]
    public int maxHealth;
    public float moveSpeed = 2f;

    [Header("Rewards")]
    public int reward;
    public int livesDamage = 1;

    
    //maxHealth = Mathf.RoundToInt(maxHealth * Mathf.Pow(1.5f, cwn - 1));
   // reward = Mathf.RoundToInt(reward * Mathf.Pow(1.5f, cwn - 1));
    
}