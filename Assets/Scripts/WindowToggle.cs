using UnityEngine;

public class WindowToggle : MonoBehaviour
{
    [SerializeField] private GameObject window;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            window.SetActive(!window.activeSelf);
    }
}
