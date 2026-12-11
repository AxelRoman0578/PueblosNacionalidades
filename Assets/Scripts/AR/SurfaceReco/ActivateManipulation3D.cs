
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivateManipulation3D : MonoBehaviour
{
    public Toggle toggle;
    public Collider manipulationMapCollider;
    public RayCast_Touch rc;
    void Update()
    {
        if (toggle.isOn)
        {
            manipulationMapCollider.enabled = true;
            rc.enabled = false;
        }
        else if (!toggle.isOn)
        {
            manipulationMapCollider.enabled = false;
            rc.enabled = true;
        }
    }
}