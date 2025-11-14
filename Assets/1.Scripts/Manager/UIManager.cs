using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text itemText;

    public void UpdateItemText(int current, int target)
    {
        itemText.text = $"Progress {current}/{target}";
    }
}
