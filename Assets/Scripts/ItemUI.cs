using UnityEngine;
using UnityEngine.UI;
using TMPro; 

public class ItemUI : MonoBehaviour
{
    public TMP_Text nameText;   
    public TMP_Text dataText;   
    public Button editButton;
    public Button deleteButton;

    private DataItem dataItem;
    private UIManager manager;
    public string GetId()
    {
        return dataItem.id;
    }

    public void Initialize(DataItem item, UIManager ui)
    {
        dataItem = item;
        manager = ui;
        nameText.text = item.name;
        dataText.text = item.data;

        editButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();
        editButton.onClick.AddListener(OnEdit);
        deleteButton.onClick.AddListener(OnDelete);
    }

    void OnEdit() => manager.BeginEdit(dataItem, this);
    void OnDelete() => manager.RequestDelete(dataItem.id, this);
}
