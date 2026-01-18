 // add this
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class AlarmUIController : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;
    public Image panelImage; 

    public void SetMissingPallet(bool active)
    {
        if (!active)
{
    titleText.text = "No alarm";
    bodyText.text = "System running normally.";
    panelImage.color = new Color(0.2f, 0.6f, 0.2f, 0.6f);
}
else
{
    titleText.text = "Missing pallet";
    bodyText.text = "Refill pallet supply and confirm sensor status.";
    panelImage.color = new Color(0.7f, 0.2f, 0.1f, 0.6f);
}

    }

    [ContextMenu("Test No Alarm")]
    void TestNoAlarm() => SetMissingPallet(false);

    [ContextMenu("Test Missing Pallet")]
    void TestMissingPallet() => SetMissingPallet(true);
}
