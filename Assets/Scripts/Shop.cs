
using UnityEngine;

public class Shop : MonoBehaviour
{
    BuildManager manager;
    public TurretBlueprint standardTurret;
    public TurretBlueprint laserBeamer;
    public TurretBlueprint missleLauncher;
    void Start()
    {
        manager = BuildManager.instance;
    }
    public void PurchaseStandardTurret()
    {
        Debug.Log("Standard Turret Selected");
        manager.setTurretToBuild(standardTurret);
        PlayerStats.turretSpawncount++;
    }

    public void PurchaseMissleLauncher()
    {
        Debug.Log("Missle Launcher Selected");
        manager.setTurretToBuild(missleLauncher);
        PlayerStats.missleSpawnCount++;

    }

    public void PurchaseLaserBeamer()
    {
        Debug.Log("Laser Beamer Selected");
        manager.setTurretToBuild(laserBeamer);
        PlayerStats.laserSpawnCount++;

    }
}
