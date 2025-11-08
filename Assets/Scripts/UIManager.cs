using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    private ApiManager api;

    [Header("References")]
    public Transform contentParent;
    public GameObject itemPrefab;
    public Button refreshButton;
    public Button addButton;
    public Button sendButton;
    public TMP_InputField nameInput;
    public TMP_InputField dataInput;
    public TMP_Text statusText;

    private bool editing = false;
    private ItemUI editingUI = null;

    void Start()
    {
        api = Object.FindFirstObjectByType<ApiManager>();

        refreshButton.onClick.AddListener(() => StartCoroutine(LoadAll()));
        addButton.onClick.AddListener(ClearInputs);
        sendButton.onClick.AddListener(Send);

        StartCoroutine(LoadAll());
    }

    private void ClearInputs()
    {
        nameInput.text = "";
        dataInput.text = "";
        editing = false;
        editingUI = null;
        statusText.text = "Ready to add new item.";
    }

    private IEnumerator LoadAll()
    {
        statusText.text = "Loading...";
        foreach (Transform child in contentParent)
            Destroy(child.gameObject);

        yield return StartCoroutine(api.GetAll(items =>
        {
            foreach (var item in items)
            {
                var go = Instantiate(itemPrefab, contentParent);
                go.transform.localScale = Vector3.one;
                go.transform.localPosition = Vector3.zero;

                var rect = go.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0, 1);
                rect.anchorMax = new Vector2(1, 1);
                rect.pivot = new Vector2(0.5f, 1);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = new Vector2(0, 100);

                var ui = go.GetComponent<ItemUI>();
                ui.Initialize(item, this);
            }

            statusText.text = "Loaded " + items.Length + " items.";
        }));
    }

    public void BeginEdit(ItemUI ui)
    {
        editing = true;
        editingUI = ui;

        nameInput.text = ui.nameText.text;
        dataInput.text = ui.dataText.text;
        statusText.text = $"Editing item (local only)";
    }

    private void Send()
    {
        if (editing && editingUI != null)
        {
            // LOCAL EDIT: update UI immediately
            editingUI.nameText.text = nameInput.text;
            editingUI.dataText.text = dataInput.text;
            statusText.text = "Item updated (local only)";
            editing = false;
            editingUI = null;
            ClearInputs();
        }
        else
        {
            // POST to API
            StartCoroutine(api.PostItem(nameInput.text, dataInput.text, item =>
            {
                // refresh list to show server-added item
                StartCoroutine(LoadAll());
                statusText.text = "Added new item!";
                ClearInputs();
            }));
        }
    }

    public void RequestDelete(ItemUI ui)
    {
        // LOCAL DELETE: remove item from UI immediately
        Destroy(ui.gameObject);
        statusText.text = "Deleted item (local only)";
    }
}
