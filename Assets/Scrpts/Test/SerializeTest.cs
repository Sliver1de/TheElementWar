using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SerializeTest : MonoBehaviour
{
    public int hp = 100;
    private int mp = 30;

    [SerializeField] private bool isGround;

    public static float PI = 3.14f;
    
    public List<int> list = new List<int>();

    public void DotP()
    {
        Vector3 forward = new Vector3(0, 0, 1);
    }

    public bool FindPlayer(Transform enemy, Transform player)
    {
        Vector3 toPlayer = player.position - enemy.position;
        
        float distance = toPlayer.magnitude;

        Vector3 dirToPlayer = toPlayer.normalized;

        float dot = Vector3.Dot(enemy.forward, dirToPlayer);

        if (dot > 0.5f && distance < 10f)
        {
            //发现玩家
            return true;
        }
        return false;
    }

    private void Start()
    {
        // Singleton.Instance.Test();
    }
}
