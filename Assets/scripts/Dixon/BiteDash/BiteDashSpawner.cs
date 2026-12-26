using System.Collections.Generic;
using UnityEngine;

public class BiteDashSpawner : MonoBehaviour
{
    public List<BiteDashUpgrade> upgrades;
    public Transform contentParent;
    public BiteDashCard cardPrefab;

    private void Start()
    {
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        foreach (var upg in upgrades)
        {
            if (upg == null) continue;
            BiteDashCard card = Instantiate(cardPrefab, contentParent);
            card.Setup(upg);
        }
    }
}