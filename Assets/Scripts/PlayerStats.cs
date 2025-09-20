using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static int money;
    public static int moneyspent;
    public static int turretcount;
    public int startMoney = 400;
    public static int Lives;
    public int startLives = 20;
    public static int rounds;
    public static int killcount;
    public static int turretSpawncount;
    public static int missleSpawnCount;
    public static int laserSpawnCount;
    public static int ScoutKillCount;
    public static int EnemyKillCount;
    public static int BossKillCount;
    public static int TankKillCount;
    public static int MiniBossKillCount;
    void Start()
    {       
        rounds = 0;
        money = startMoney;
        Lives = startLives;
    }
}
