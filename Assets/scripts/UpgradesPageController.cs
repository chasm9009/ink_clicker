using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradesPageController : MonoBehaviour
{
    public GameObject prefab;
    public GameController gameController;
    void Start()
    {
        //get all scripteble objects in upgrades
        var upgradeTemplates = Resources.LoadAll<UpgradeTemplate>("Upgrades");
        Debug.Log(upgradeTemplates);
        //for each of them create a prefab with the given info
        foreach (var template in upgradeTemplates)
        {
            var gameObject = Instantiate(prefab);
            var gameObjectInfo = gameObject.GetComponent<upgrade_info>();
            var UpgradeNameText = gameObjectInfo.header;
            UpgradeNameText.text = template.upgradeName;
            var icon = gameObjectInfo.icon;
            icon.texture = template.image;
            var priceButton = gameObjectInfo.buyButton;
            priceButton.onClick.AddListener(() =>
            {
                //buy 
                try
                {
                    gameController.removeInk(template.Cost);
                    gameController.addUpgrade(template);
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                    Debug.Log("not enough ink");
                }
            });
            var priceButtonText = gameObjectInfo.buttonText;
            priceButtonText.text = "price: " + template.Cost.ToString();
            var inkPerSec_text = gameObjectInfo.inkPerSecText;
            inkPerSec_text.text = "+" + template.inkPerSec;
            gameObject.transform.SetParent(this.transform, false);
        }
    }
}
