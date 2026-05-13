using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject m_menu;

    public static UIManager Instance;
   
    private Stack<GameObject> m_uiStates = new Stack<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        m_uiStates.Push(m_menu);
        if (Instance == null)
            Instance = this;
        
    }
    public void Pop()
    {
        GameObject lastui = m_uiStates.Pop();
        lastui.SetActive(false);
        if (m_uiStates.Count > 0)
        {
            GameObject currentUI = m_uiStates.Peek();

            currentUI.SetActive(true);
        }
    }
    public void Push(GameObject UI)
    {
        if (m_uiStates.Count > 0)
        {
            GameObject lastui = m_uiStates.Peek();
            if (lastui != null)
                lastui.SetActive(false);
        }
        m_uiStates.Push(UI);
        UI.SetActive(true);

    }
    public void Clear()
    {
        m_uiStates.Clear();
    }
}
