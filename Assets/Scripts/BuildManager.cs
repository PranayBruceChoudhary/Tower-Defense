using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    void Awake()
    {
        if(instance != null)
        {
            Debug.LogError("More than one BuildManager in scene!");
            return;
        }
        instance = this;
    }
    public GameObject standardTurretPrefab;
    public GameObject MissleLauncherPrefab;
    private TurretBlueprint turretToBuild;
    public bool CanBuild { get { return turretToBuild != null; } }
    public bool HasMoney { get { return PlayerStats.money >= turretToBuild.cost; } }

    public void BuildTurretOn(Node node)
    {
        if(PlayerStats.money < turretToBuild.cost)
        {
            Debug.Log("You don't have enough money to purchase that");
            return;
        }
        PlayerStats.money -= turretToBuild.cost;
        PlayerStats.moneyspent += turretToBuild.cost;
        PlayerStats.turretcount++;
        GameObject turret = (GameObject) Instantiate(turretToBuild.prefab, node.getBuildPosition(), Quaternion.identity);
        node.turret = turret;
        Debug.Log("Defense Measures purchased, Money left = " + PlayerStats.money);
    }

    public void setTurretToBuild(TurretBlueprint turret)
    {
        turretToBuild = turret;
    }
}
