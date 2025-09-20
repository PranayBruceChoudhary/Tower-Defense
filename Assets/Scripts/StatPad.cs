using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StatPad : MonoBehaviour
{
    public Text statsText;

    private int tipOrFact;
    private int tipOrFactNumber;
    private int[] killCounts = { PlayerStats.EnemyKillCount, PlayerStats.TankKillCount, PlayerStats.ScoutKillCount, PlayerStats.MiniBossKillCount, PlayerStats.BossKillCount };
    private int[] turretCounts = { PlayerStats.turretSpawncount, PlayerStats.missleSpawnCount, PlayerStats.laserSpawnCount };
    private string[] enemyNames = {"Enemy", "Tank", "Scout", "MiniBoss", "Boss"};
    private string[] turretNames = { " Standard Turret", "Laser Beam", "Missle Launcher" };
    private System.Random numberGenerator = new System.Random();

    void OnEnable()
    {
        if (GameManager.gameEnded)
        {
            tipOrFact = numberGenerator.Next(1, 3);
            if (tipOrFact == 1)
            {
                tipOrFactNumber = numberGenerator.Next(1, 5);
                if (tipOrFactNumber == 1)
                {
                    statsText.text = "Your total enemy kill count was " + PlayerStats.killcount;
                    return;
                }
                else if (tipOrFactNumber == 2)
                {
                    tipOrFactNumber = numberGenerator.Next(0, 4);
                    statsText.text = "Your " + enemyNames[tipOrFactNumber] + " kill count was " + killCounts[tipOrFactNumber];
                    return;
                }
                else if (tipOrFactNumber == 3)
                {
                    statsText.text = "Your most commonly used turret was the " + compareTurretCounts();
                    return;
                }
                else if (tipOrFactNumber == 4)
                {
                    statsText.text = "Your total spending on turrets was " + PlayerStats.moneyspent + " dollars";
                    return;
                }
                else if (tipOrFactNumber == 5)
                {
                    statsText.text = "In total you placed " + PlayerStats.turretcount + " turrets";
                    return;
                }
            }
            else
            {
                tipOrFactNumber = numberGenerator.Next(1, 5);
                if (tipOrFactNumber == 1)
                {
                    statsText.text = "Tip: Consider making a kill zone with standard turrets during the first few rounds";
                    return;
                }
                else if (tipOrFactNumber == 2)
                {
                    statsText.text = "Tip: Scouts are fast, Missles are faster";
                    return;
                }
                else if (tipOrFactNumber == 3)
                {
                    statsText.text = "Tip: In later rounds consider covering the enemy spawn points with missle launchers to thin enemy numbers";
                    return;
                }
                else if (tipOrFactNumber == 4)
                {
                    statsText.text = "Fact: Use lasers to help create kill zone and keep enemys in there";
                    return;
                }
                else if (tipOrFactNumber == 5)
                {
                    statsText.text = "Missle Launchers have insane range, put them in junction points in the map for them to cover more ground";
                    return;
                }
            }
        }
    }
      
    
    public string compareTurretCounts()
    {
        int index = 0;
        for(int i = 0; i < turretCounts.Length; i++)
        {
            if (killCounts[i] >= turretCounts[index])
            {
                index = i;
            }
        }
        return turretNames[index];

    }
}
