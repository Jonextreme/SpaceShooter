using UnityEngine;
using UnityEngine.UI;

public class Records : MonoBehaviour
{
    [SerializeField] private Text _numberRecordText; // UI Text to display the record
    public int Record; // Current record value

    public static Records Instance { get; private set; } // Singleton instance

    private void Awake()
    {
        if (Instance != null && Instance != this) // Ensure only one instance exists
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
            Record = PlayerPrefs.GetInt("Record"); // Load saved record from PlayerPrefs
        }
    }
    private void Update() => _numberRecordText.text = Record.ToString(); // Update UI text with current record
    public void UpdateRecord()
    {
        if (ManagerLevel.Instance.Pontos > Record) // If current points exceed the record
        {
            Record = ManagerLevel.Instance.Pontos; // Update record
            PlayerPrefs.SetInt("Record", Record); // Save new record in PlayerPrefs
        }
    }
}
