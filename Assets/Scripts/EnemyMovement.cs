using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMovement : MonoBehaviour
{
    private Transform target;
    private int wavepointIndex = 0;
    private Enemy enemy;
    void Start()
    {
        target = Waypoints.points[0];
        enemy = GetComponent<Enemy>();
    }
    void Update()
    {
        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * enemy.speed * Time.deltaTime, Space.World);
        if (Vector3.Distance(transform.position, target.position) <= 0.7)
        {
            GetNextWaypoint();
        }
        enemy.speed = enemy.startSpeed;
    }

    void GetNextWaypoint()
    {
        if (wavepointIndex >= Waypoints.points.Length - 2)
        {
            Destroy(gameObject);
            PlayerStats.Lives -= enemy.LivesValue;
            PlayerStats.money += 50;
            Debug.Log("Enemy has reached Home");
            return;
        }
        wavepointIndex++;
        target = Waypoints.points[wavepointIndex];
    }
}
