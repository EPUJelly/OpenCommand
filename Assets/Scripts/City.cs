using System.ComponentModel;
using UnityEngine;

public class City : MonoBehaviour
{
    [SerializeField] private int addingPartCount;
    [SerializeField] private int addingEnergyCount;
    [SerializeField] private float addPartInterval;
    [SerializeField] private float addEnergyInterval;
    private int partI = 0;
    private int energyI = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if(partI < addPartInterval)
        {
            partI++;
        }
        else
        {
            ResourceManager.addParts(addingPartCount);
            partI = 0;
        }
        if (energyI < addEnergyInterval)
        {
            energyI++;
        }
        else
        {
            ResourceManager.addEnergy(addingEnergyCount);
            energyI = 0;
        }
    }
}
