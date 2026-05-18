using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    public Key[] keys;

    void Start()
    {
        keys = GameObject.FindObjectsOfType<Key>();
        int randomIndex = Random.Range(0, keys.Length);
        Destroy(keys[randomIndex].gameObject);
    }

    void Update()
    {
        
    }
}
