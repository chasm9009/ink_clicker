using System;
using TMPro;
using UnityEngine;

public class ClickerPanelController : MonoBehaviour
{
    public GameController gameController;
    public TextMeshProUGUI currentink;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameController.inkChanged.AddListener(UpdateInkCounter);
    }

    private void UpdateInkCounter(float newNumber)
    {
        currentink.text = Math.Round(newNumber, 0, MidpointRounding.ToEven).ToString();
    }
}
