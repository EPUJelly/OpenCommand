using System;
using UnityEngine;
using TMPro;
public class ResourceManager : MonoBehaviour
{
    public int parts = 0;
    public int energy = 0;
    [SerializeField] private int startParts;
    [SerializeField] private int startEnergy;
    [SerializeField] private int partsLimit;
    [SerializeField] private int energyLimit;
    public static Action<int> addParts;
    public static Action<int> addEnergy;
    [SerializeField] private TMP_Text partsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        parts = startParts;
        energy = startEnergy;

        addParts += addRemoveParts;
        addEnergy += addRemoveEnergy;

        partsText.text = "Parts:\r\n" + parts.ToString() + "/" + partsLimit.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void addRemoveParts(int count)
    {
        if(parts < partsLimit)
        {
            parts += count;
            partsText.text = "Parts:\r\n" + parts.ToString() + "/" + partsLimit.ToString();
        }
    }

    private void addRemoveEnergy(int count)
    {
        if (energy < energyLimit)
        {
            energy += count;
        }
    }
}
