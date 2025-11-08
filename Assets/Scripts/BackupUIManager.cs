//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;

//public class UIManager : MonoBehaviour
//{
//    private ApiManager api;
//    [Header("References")]
//    public Transform contentParent;
//    public GameObject itemPrefab;
//    public Button refreshButton;
//    public Button addButton;
//    public Button sendButton;
//    public TMP_InputField nameInput;
//    public TMP_InputField dataInput;
//    public TMP_Text statusText;

//    private List<ItemUI> itemList = new List<ItemUI>();
//    private bool editing = false;
//    private int editingId = -1;
//    private ItemUI editingUI = null;

//    void Start()
//    {
//        refreshButton.onClick.AddListener(() => StartCoroutine(LoadAll()));
//        addButton.onClick.AddListener(ClearInputs);
//        sendButton.onClick.AddListener(Send);
//        api = Object.FindFirstObjectByType<ApiManager>();

//        StartCoroutine(LoadAll());
//    }

//    private void ClearInputs()
//    {
//        nameInput.text = "";
//        dataInput.text = "";
//        editing = false;
//        editingId = -1;
//        editingUI = null;
//        statusText.text = "Ready to add new item.";
//    }

//    private IEnumerator LoadAll()
//    {
//        statusText.text = "Loading...";
//        foreach (Transform child in contentParent)
//            Destroy(child.gameObject);

//        yield return StartCoroutine(api.GetAll(items =>
//        {
//            foreach (var item in items)
//            {
//                var go = Instantiate(itemPrefab, contentParent);
//                var ui = go.GetComponent<ItemUI>();
//                ui.Initialize(item, this);
//            }
//            statusText.text = "Loaded " + items.Length + " items.";
//        }));
//    }
//    public void BeginEdit(DataItem item, ItemUI ui)
//    {
//        editing = true;
//        editingId = int.TryParse(item.id, out int parsedId) ? parsedId : -1;
//        editingUI = ui;

//        nameInput.text = item.name;
//        dataInput.text = item.data;
//        statusText.text = $"Editing item {item.id}";
//    }

//    private void Send()
//    {
//        if (editing)
//            StartCoroutine(api.PutItem(editingUI.GetId(), nameInput.text, dataInput.text, () =>
//            {
//                statusText.text = "Updated!";
//                StartCoroutine(LoadAll());
//            }));
//        else
//            StartCoroutine(api.PostItem(nameInput.text, dataInput.text, item =>
//            {
//                var go = Instantiate(itemPrefab, contentParent);
//                go.GetComponent<ItemUI>().Initialize(item, this);
//                //                statusText.text = "Added new item!";
//            }));
//    }

//    public void RequestDelete(string id, ItemUI ui)
//    {
//        StartCoroutine(api.DeleteItem(id, () =>
//        {
//            Destroy(ui.gameObject);
//            statusText.text = "Deleted item " + id;
//        }));
//    }

//}
