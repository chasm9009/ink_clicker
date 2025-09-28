using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject _videoPanel;
    public GameObject _mathPanel;
    public GameObject _gridPanel;
    public void SwitchToVideoPage()
    {
        hideAllExecptGivenPanel(_videoPanel);
    }
    public void SwitchToMathPanel()
    {
        hideAllExecptGivenPanel(_mathPanel);
    }
    public void SwitchToGridPanel()
    {
        hideAllExecptGivenPanel(_gridPanel);
    }
    public void hideAllExecptGivenPanel(GameObject panelNotToHide)
    {
        _videoPanel.SetActive(_videoPanel == panelNotToHide);
        _mathPanel.SetActive(_mathPanel == panelNotToHide);
        _gridPanel.SetActive(_gridPanel == panelNotToHide);
    }
}
