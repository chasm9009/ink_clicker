using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.PlayerLoop;

public class GameController : MonoBehaviour
{
    public float currentInk;
    private Mutex mut = new();
    public float currentInkPerSec = 0;
    public Dictionary<UpgradeTemplate, int> Upgrades = new();
    public List<UpgradeTemplate> currentUpgrades;

    public UnityEvent<float> inkChanged = new();

    public void Update()
    {
        currentInk += Time.deltaTime * currentInkPerSec;
        inkChanged.Invoke(currentInk);
    }
    public void recalculateInkPerSec()
    {
        mut.WaitOne();
        currentInkPerSec = 0f;
        Parallel.ForEach(Upgrades, keyValuePair =>
        {
            UpgradeTemplate upgradeType = keyValuePair.Key;
            int amount = keyValuePair.Value;
            currentInkPerSec += amount * upgradeType.inkPerSec;
        });
        mut.ReleaseMutex();
    }
    public void addUpgrade(UpgradeTemplate upgrade)
    {
        mut.WaitOne();
        if (!Upgrades.ContainsKey(upgrade))
        {
            Upgrades.Add(upgrade, 1);
            currentInkPerSec += upgrade.inkPerSec;
        }
        else
        {
            Upgrades[upgrade]++;
            currentInkPerSec += upgrade.inkPerSec;
        }
        mut.ReleaseMutex();
    }
    public void removeInk(float amount)
    {
        mut.WaitOne();
        if (currentInk - amount < 0) throw new UnityException("not enough ink");
        else
        {
            currentInk -= amount;
            inkChanged.Invoke(currentInk);
        }
        mut.ReleaseMutex();
    }
    public void addInk(float amount)
    {
        mut.WaitOne();
        currentInk += amount;
        inkChanged.Invoke(currentInk);
        mut.ReleaseMutex();
    }
}
