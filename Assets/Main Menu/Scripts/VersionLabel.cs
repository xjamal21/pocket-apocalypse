using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class VersionLabel : MonoBehaviour
{
    [SerializeField] private string prefix = "v";

    private void Awake()
    {
        GetComponent<TMP_Text>().text = $"{prefix}{Application.version}";
    }
}