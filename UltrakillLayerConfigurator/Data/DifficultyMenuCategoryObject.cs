using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace UltrakillLayerConfigurator.Data;

public class DifficultyMenuCategoryObject {
    private GameObject template;
    public GameObject Parent;
    public Transform Name;
    public Transform Line1;
    public Transform Line2;

    public DifficultyMenuCategoryObject(GameObject parent) {

        Parent = parent;
        
        template = new GameObject("Category Template", typeof(RectTransform), typeof(LayoutElement));
        template.transform.parent = Parent.transform;
        template.transform.localScale = new Vector3(1, 1, 1);
        template.GetComponent<RectTransform>().sizeDelta = Parent.GetComponent<RectTransform>().sizeDelta;
        template.GetComponent<RectTransform>().anchorMax = Parent.GetComponent<RectTransform>().anchorMax;
        template.GetComponent<RectTransform>().anchorMin = Parent.GetComponent<RectTransform>().anchorMin;
        template.GetComponent<RectTransform>().pivot = Parent.GetComponent<RectTransform>().pivot;
        Name = Object.Instantiate(parent.transform.Find("Easy"), template.transform);
        Name.name = "Category Title";
        Line1 = Object.Instantiate(parent.transform.Find("LineBreak (1)"), template.transform);
        Line1.name = "LineBreak 1";
        Line2 = Object.Instantiate(parent.transform.Find("LineBreak (3)"), template.transform);
        Line2.name = "LineBreak 2";
        
        template.transform.localScale = new Vector3(1, 1, 1);
    }

    public GameObject CreateNew(ref List<GameObject> toAppear, string category, List<DifficultySelectButton> buttons) {
        
        if (template == null)
        {
            LayerPlugin.Log.LogError("Missing Template");
            return null;
        }
        if (buttons.Count == 0)
        {
            return null;
        }

        int stopper = 0;
        template.transform.localScale = new Vector3(1, 1, 1);
        GameObject go = Object.Instantiate(template);
        go.name = "Category (" + category.ToLower() + ")";
        go.transform.localScale = new Vector3(1, 1, 1);
        

        float offset = (55 * (buttons.Count / 2f)) - 25;
        
        Transform name = go.transform.Find("Category Title");
        if (name == null)
        {
            LayerPlugin.Log.LogError("Missing Category Title");
            return go;
        }
        
        name.localPosition = new Vector3(17, offset + 50, 0);
        name.localScale = new Vector3(1, 1, 1);
        TextMeshProUGUI t = name.GetComponent<TextMeshProUGUI>();
        t.text = category;
        
        Transform line1 = go.transform.Find("LineBreak 1");
        if (line1 == null)
        {
            LayerPlugin.Log.LogError("Missing LineBreak 1");
            return go;
        }
        
        line1.localPosition = new Vector3(0, offset + 30, 0);
        line1.localScale = new Vector3(1, 1, 1);
        Transform line2 = go.transform.Find("LineBreak 2");
        if (line2 == null)
        {
            LayerPlugin.Log.LogError("Missing LineBreak 2");
            return go;
        }
        
        line2.localPosition = new Vector3(0, offset + 25, 0);
        line2.localScale = new Vector3(1, 1, 1);
        line2.localPosition -= new Vector3(0, buttons.Count * 55f, 0);
        
        
        for (int i = 0; i < buttons.Count; i++) {
            DifficultySelectButton b = buttons[i];
            if (b == null) continue;
            b.transform.SetParent(go.transform);
            b.transform.localScale = new Vector3(1, 1, 1);
            b.transform.localPosition = new Vector3(-2.5f, offset + (-55f * i), 0f);
        }
        

        toAppear.Add(name.gameObject);
        toAppear.Add(line1.gameObject);
        foreach (DifficultySelectButton button in buttons) {
            toAppear.Add(button.gameObject);
            button.gameObject.SetActive(false);
        }
        toAppear.Add(line2.gameObject);
        
        go.transform.localScale = new Vector3(1, 1, 1);
        return go;
    }

    public void Destroy() {
        Object.Destroy(template);
    }
}