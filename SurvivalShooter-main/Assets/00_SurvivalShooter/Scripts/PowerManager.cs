using UnityEngine;
using System.Collections.Generic;

public class PowerManager : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;
    [SerializeField] private RectTransform[] panelsPos = new RectTransform[3];
    int rrr = 0;
    public void PowerSelect()
    {
        if (panels == null || panels.Length < 3)
        {
            Debug.LogError("No hay suficientes panels asignados.");
            return;
        }

        if (panelsPos == null || panelsPos.Length < 3)
        {
            Debug.LogError("No hay suficientes panelsPos asignados.");
            return;
        }

        for (int i = 0; i < panelsPos.Length; i++)
        {
            if (panelsPos[i] == null)
            {
                Debug.LogError($"panelsPos[{i}] está en Missing o null. Reasígnalo en el Inspector.");
                return;
            }
        }

        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }

        List<int> usados = new List<int>();

        for (int i = 0; i < 3; i++)
        {
            int randomIndex;

            do
            {
                randomIndex = Random.Range(0, panels.Length + rrr);
            }
            while (usados.Contains(randomIndex));

            usados.Add(randomIndex);

            if (panels[randomIndex] == null)
            {
                for (int j = randomIndex; j < panels.Length - 1; j++)
                {
                    panels[j] = panels[j + 1];
                }

                panels[panels.Length - 1] = null;
                rrr--;
            }

            RectTransform panelRect = panels[randomIndex].GetComponent<RectTransform>();

            if (panelRect == null)
            {
                Debug.LogError($"El panel {panels[randomIndex].name} no tiene RectTransform.");
                continue;
            }

            panelRect.anchoredPosition = panelsPos[i].anchoredPosition;
            panels[randomIndex].SetActive(true);
        }
    }
    public void ClosePowers()
    {
        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(false);
        }
    }
}