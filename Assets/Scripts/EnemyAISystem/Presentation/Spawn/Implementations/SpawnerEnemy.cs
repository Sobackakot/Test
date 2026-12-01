using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.EnemyAI.Presentation.Spawn
{

public class SpawnerEnemy : MonoBehaviour
{
    private List<Transform> points = new List<Transform>();
    private readonly Dictionary<int, EnemyHP> _healthById = new Dictionary<int, EnemyHP>();
    public GameObject enemyPrefab;
    private Vector3 point;
    private Quaternion direction;
    public int enemyAmount = 10;
    private void Awake()
    {
        points.AddRange(GetComponentsInChildren<Transform>());
    }
    private void Start()
    {
        for(int i =0; i < enemyAmount; i++)
        {
            Spawning();
        }
    }
    private void Spawning()
    {
        SetPoint();
        GameObject newEnemy = Instantiate(enemyPrefab, point, direction);
        EnemyHP health = newEnemy.GetComponent<EnemyHP>();
            //sif (health != null) _healthById[newEnemy.GetInstanceID()] = health;
            Debug.LogError("id");
    }
    private void SetPoint()
    {
        int index = Random.Range(0, points.Count);
        point = points[index].position;
        direction = points[index].rotation;
    }
    //Spawn enemies that were disabled after their hit points reached 0
    private void RespawnEnemy()
    {
        foreach (KeyValuePair<int, EnemyHP> pair in _healthById)
        {
            EnemyHP hp = pair.Value;
            if (hp != null && hp.isDead)
            {
                hp.ResetEnemy();
                SetPoint();
                hp.transform.position = point;
            }
        }
    }
    // call from  class EnemyH after the enemy was turned off
    public IEnumerator WaitTimeForSpawn()
    {
        yield return new WaitForSeconds(3);
        RespawnEnemy();
    }
}
}
