using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.EnemyAI.Presentation.Spawn
{

public class EnemyHP : MonoBehaviour
{
    public bool isDead;
    public bool inActive;
    private SpawnerEnemy spawner;
    private EntityAIBase _entity;
    private void Awake()
    {
        spawner = FindObjectOfType<SpawnerEnemy>();
        _entity = GetComponent<EntityAIBase>();
    }
    public void ResetEnemy()
    {
        inActive = false;
        isDead = false;
    } 
 
    public void Update()
    {
        if (inActive)
        {
            inActive = false;
            isDead = true;
            _entity?.ViewModel?.SetDead(true);
            StartCoroutine(spawner.WaitTimeForSpawn()); 
        }
    } 
}
}
