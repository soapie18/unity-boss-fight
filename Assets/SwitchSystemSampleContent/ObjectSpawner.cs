using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;



public class ObjectSpawner : MonoBehaviour
{
    [Header("Spawner Details")]

    [SerializeField] protected bool active = true;

    [Tooltip("Object to spawn. Must have Rigidbody component to be sensed by killzone")][SerializeField] protected GameObject objectToPool;
    [Tooltip("Number of objects in the spawning pool.")][SerializeField] protected int initialPoolLimit;
    protected List<GameObject> pool = new();
    protected int index = 0;

    [Tooltip("Objects will spawn this many seconds apart, also acts as initial delay.")][SerializeField] protected float spawnDelay = 5;
    protected float spawnCountdown;

    public BoxCollider killzone;


    virtual protected void Awake()
    {
        if (killzone == null)
        {
            Debug.Log("Warning: Killzone property not set in object spawner : " + this);
        }

        if(objectToPool == null)
        {
            Debug.Log("Warning: ObjectToPool property not set in object spawner : " + this);
        }

        for (int i = 0; i < initialPoolLimit; i++)
        {
            CreateObjectInPool();
        }

        spawnCountdown = spawnDelay;
    }

    public void TurnOffSpawner()
    {
        active = false;
    }

    public void TurnOnSpawner()
    {
        active = true;
    }

    public void DisableAllInPool()
    {
        foreach (GameObject obj in pool)
        {
            obj.SetActive(false);
        }
    }

    protected GameObject CreateObjectInPool()
    {
        if(objectToPool == null)
        {
            Debug.Log("Warning: ObjectToPool property not set in object spawner : " + this + " created null object.");
            return null;
        }

        //Instantiate() returns a reference to what it creates so we can pass this value back out.
        GameObject objectCreated = Instantiate(objectToPool, transform);
        objectCreated.SetActive(false);
        pool.Add(objectCreated);
        return objectCreated;
    }

    protected GameObject EnableObjectFromPool()
    {
        //Cycle through list from whatever current point in it is ('index'), back to said starting point, looking
        //for a disabled object that we can enable. 
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[index] == null)
            {
                Debug.Log("Warning: Object to enable was null");
                continue;
            }

            if (pool[index].activeInHierarchy == false)
            {
                //Enabling object found.
                pool[index].transform.position = this.transform.position;
                pool[index].SetActive(true);

                return pool[index];
            }

            index++;

            //If full array is cycled through, reset index.
            if (index >= pool.Count)
            {
                index = 0;
            }
        }

        GameObject newObject;

        //Creating an object in pool because no objects were available.
        newObject = CreateObjectInPool();
        if (newObject != null)
        {
            newObject.transform.position = this.transform.position;
            newObject.SetActive(true);
        }
        else
        {
            Debug.Log("Warning: Object to enable was null");
        }

            return newObject;
    }

    protected void OnTriggerEnter(Collider other)
    {
        Debug.Log("Killzone sensed object");
        if (pool.Contains(other.gameObject))
        {
            other.gameObject.SetActive(false);
        }
    }

    virtual protected void Update()
    {
        spawnCountdown -= Time.deltaTime;

        if (spawnCountdown <= 0 && active)
        {
            EnableObjectFromPool();
            spawnCountdown = spawnDelay;
        }
    }

}
