
using UnityEngine;
using UnityEngine.EventSystems;
public class Node : MonoBehaviour
{
    private Color startColor;
    public Color hoverColor;
    public Color notEnoughMoneyColor;
    [Header("Optional")]
    public GameObject turret;
    public Vector3 positionOffset;
    private Renderer rend;
    BuildManager buildManager;
    void Start()
    {
        buildManager = BuildManager.instance;
        rend = GetComponent<Renderer>();
        startColor = rend.material.color;

    }
    void OnMouseDown ()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (!buildManager.CanBuild)
        {
            return;
        }
        if(turret != null)
        {
            Debug.Log("Hey that's Illegal! you can't build here");
            return;
        }
        buildManager.BuildTurretOn(this);
        
    }


    void OnMouseEnter()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }
        if (!buildManager.CanBuild)
        {
            return;
        }
        if (buildManager.HasMoney)
        {
            rend.material.color = hoverColor;
        }
        else
        {
            rend.material.color = notEnoughMoneyColor;
        }
    }
    public Vector3 getBuildPosition()
    {
        return transform.position + positionOffset;
    }
    void OnMouseExit()
    {
       rend.material.color = startColor;
    }
}
