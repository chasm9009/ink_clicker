using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "ScriptableObjects/UpgradeData", order = 1)]
public class UpgradeTemplate : ScriptableObject
{
    public string upgradeName;
    public int Cost;
    public float inkPerSec;
    public Texture image;
}