using UnityEngine;

namespace UltrakillLayerConfigurator.Data;

public struct ScrollViewParameters {
    public float spacing = -1;
    public float elasticity = 0.1f;
    public float scrollSensitivity = 5;
    public float preferredElementHeight = 0;
    
    public Vector2 viewportAnchorMin = new Vector2(0, 0);
    public Vector2 viewportAnchorMax = new Vector2(1, 1);
    public Vector2 viewportOffsetMin = new Vector2(0, 0);
    public Vector2 viewportOffsetMax = new Vector2(0, 0);
    
    public Vector2 contentAnchorMin = new Vector2(0, 0);
    public Vector2 contentAnchorMax = new Vector2(1, 1);
    public Vector2 contentOffsetMin = new Vector2(0, 0);
    public Vector2 contentOffsetMax = new Vector2(0, 0);
    public Vector2 contentPivot = new Vector2(0.5f, 0.5f);
    
    public Vector2 anchorMin = new Vector2(0, 0);
    public Vector2 anchorMax = new Vector2(1, 1);
    public Vector2 offsetMin = new Vector2(0, 0);
    public Vector2 offsetMax = new Vector2(0, 0);
    public Vector2 pivot = new Vector2(0.5f, 0.5f);
    
    public Vector2 scrollbarOffsetMin = new Vector2(0, 0);
    public Vector2 scrollbarOffsetMax = new Vector2(20, 0);
    public Vector2 scrollbarAnchorMin = new Vector2(0, 0);
    public Vector2 scrollbarAnchorMax = new Vector2(0, 0);
    public Vector2 scrollbarPivot = new Vector2(0, 0);

    public ScrollViewParameters() {
    }
}