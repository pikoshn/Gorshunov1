using UnityEngine;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    [SerializeField] private Button _mainButton;
    [SerializeField] private Button _listButton;
    [SerializeField] private GameObject _mainContent;
    [SerializeField] private GameObject _listContent;

    private void Awake()
    {
        OnClickMain();

        _mainButton.onClick.AddListener(OnClickMain);
        _listButton.onClick.AddListener(OnClickList);
    }

    private void OnClickMain()
    {
        _mainContent.SetActive(true);
        _listContent.SetActive(false);
    }

    private void OnClickList()
    {
        _mainContent.SetActive(false);
        _listContent.SetActive(true);
    }
}
