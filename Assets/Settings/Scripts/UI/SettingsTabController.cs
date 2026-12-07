using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsTabController : MonoBehaviour
{
    [Serializable]
    public struct TabEntry
    {
        public string tabName;
        public Button tabButton;
        public Image tabBackgroundImage;
        public GameObject panelObject;
    }

    [SerializeField] private TabEntry[] tabs;
    [SerializeField] private Sprite activeTabSprite;
    [SerializeField] private Sprite inactiveTabSprite;
    [SerializeField] private int defaultTabIndex = 0;

    private void OnEnable()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i; // Capture loop variable for listener
            if (tabs[i].tabButton != null)
                tabs[i].tabButton.onClick.AddListener(() => SelectTab(index));
        }

        SelectTab(defaultTabIndex);
    }

    private void OnDisable()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            if (tabs[i].tabButton != null)
                tabs[i].tabButton.onClick.RemoveAllListeners();
        }
    }

    public void SelectTab(int activeIndex)
    {
        if (tabs == null || tabs.Length == 0)
            return;

        activeIndex = Mathf.Clamp(activeIndex, 0, tabs.Length - 1);

        for (int i = 0; i < tabs.Length; i++)
        {
            bool isSelected = (i == activeIndex);

            if (tabs[i].panelObject != null)
                tabs[i].panelObject.SetActive(isSelected);

            if (tabs[i].tabBackgroundImage != null)
                tabs[i].tabBackgroundImage.sprite = isSelected ? activeTabSprite : inactiveTabSprite;
        }
    }
}