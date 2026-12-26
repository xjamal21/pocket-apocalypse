using UnityEngine;
using TMPro;

public class DpsTextToggle : MonoBehaviour
{
    [Tooltip("Drag every DPS text object from your dummies here")]
    [SerializeField] private GameObject[] dpsTexts;
    [SerializeField] private KeyCode toggleKey = KeyCode.F2;

    private bool isVisible = true;

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            isVisible = !isVisible;
            for (int i = 0; i < dpsTexts.Length; i++)
            {
                if (dpsTexts[i] != null)
                    dpsTexts[i].SetActive(isVisible);
            }
        }
    }
}