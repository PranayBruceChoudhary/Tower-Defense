using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeLight : MonoBehaviour
{
    private Transform nextWaypoint;
    private int wavepointIndex = 0;
    private int speed = 2;
    private Light light;
    private bool reverse = false;
    private float degree = 0f;
    private bool increase;
    private Transform lightTransform;
    public GameObject center;

    // Sets the first waypoint and finds the light component and transform.
    void Start()
    {
        nextWaypoint = LightWaypoints.points[0];
        light = GetComponent<Light>();
        lightTransform = light.transform;
    }

    //In charge of rotating and moving the light component every frame.
    void Update()
    {
       //rotation to center of the map 
       rotate();
        //Movement from one waypoint to another
        Vector3 dir = nextWaypoint.position - transform.position;
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);
        if (Vector3.Distance(transform.position, nextWaypoint.position) <= 0.7)
        {
            GetNextWaypoint();
        }
    }

    //Movement function to get to waypoints
    void GetNextWaypoint()
    {
        if (wavepointIndex >= LightWaypoints.points.Length - 1)
        {
            reverse = true;
        }
        if(wavepointIndex <= 0)
        {
            reverse = false;
        }
        if (reverse)
        {
            wavepointIndex--;
        }
        else
        {
            wavepointIndex++;
        }
        nextWaypoint = LightWaypoints.points[wavepointIndex];
    }

    //Function in charge of rotating the light towards the center of the map.
    private void rotate()
    {
        Transform target = center.transform;
        Vector3 dir = target.position - lightTransform.position;
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        Vector3 rotation = Quaternion.Lerp(lightTransform.rotation, lookRotation, Time.deltaTime).eulerAngles;
        lightTransform.rotation = Quaternion.Euler(rotation.x, rotation.y, rotation.z);
    }
    
}
