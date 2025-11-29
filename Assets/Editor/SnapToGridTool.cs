using UnityEngine;
using UnityEditor;

public class SnapToGridTool : EditorWindow
{
    private bool enableSnapping = true;
    private float gridSize = 1f;
    private bool showGrid = true;
    private enum GridPlane { XZ, XY, ZY }
    private GridPlane defaultPlane = GridPlane.XZ;
    private int gridExtent = 20;
    private float visualOffset = 0.5f;

    [MenuItem("My Custom Tools/Snap To Grid Tool")]
    public static void ShowWindow()
    {
        GetWindow<SnapToGridTool>("Snap To Grid");
    }

    private void OnGUI()
    {
        GUILayout.Label("Snap To Grid Tool", EditorStyles.boldLabel);

        enableSnapping = EditorGUILayout.Toggle("Enable Snapping", enableSnapping);
        gridSize = EditorGUILayout.FloatField("Grid Size", gridSize);

        GUILayout.Space(10);

        showGrid = EditorGUILayout.Toggle("Show Grid", showGrid);

        GUILayout.Label("Grid Plane:");
        defaultPlane = (GridPlane)EditorGUILayout.EnumPopup(defaultPlane);

        gridExtent = EditorGUILayout.IntSlider("Grid Extent", gridExtent, 5, 100);

        GUILayout.Space(10);
        EditorGUILayout.HelpBox("Snaps objects to grid and draws exactly one plane of the grid.", MessageType.Info);
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += DuringSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= DuringSceneGUI;
    }

    private void DuringSceneGUI(SceneView sceneView)
    {
        if (showGrid)
            DrawGridPlane();

        if (!enableSnapping)
            return;

        foreach (Transform t in Selection.transforms)
        {
            Vector3 p = t.position;

            p.x = Mathf.Round(p.x / gridSize) * gridSize;
            p.y = Mathf.Round(p.y / gridSize) * gridSize;
            p.z = Mathf.Round(p.z / gridSize) * gridSize;

            t.position = p;
        }
    }

    private void DrawGridPlane()
    {
        Handles.color = new Color(0.3f, 0.7f, 1f, 0.4f);
        float o = visualOffset;

        switch (defaultPlane)
        {
            case GridPlane.XZ:
                DrawPlaneXZ(o);
                break;

            case GridPlane.XY:
                DrawPlaneXY(o);
                break;

            case GridPlane.ZY:
                DrawPlaneZY(o);
                break;
        }
    }

    private void DrawPlaneXZ(float offset)
    {
        int e = gridExtent;

        for (int x = -e; x <= e; x++)
        {
            Vector3 p1 = new Vector3(x * gridSize + offset, 0, -e * gridSize + offset);
            Vector3 p2 = new Vector3(x * gridSize + offset, 0, e * gridSize + offset);
            Handles.DrawLine(p1, p2);
        }

        for (int z = -e; z <= e; z++)
        {
            Vector3 p1 = new Vector3(-e * gridSize + offset, 0, z * gridSize + offset);
            Vector3 p2 = new Vector3(e * gridSize + offset, 0, z * gridSize + offset);
            Handles.DrawLine(p1, p2);
        }
    }

    private void DrawPlaneXY(float offset)
    {
        int e = gridExtent;

        for (int x = -e; x <= e; x++)
        {
            Vector3 p1 = new Vector3(x * gridSize + offset, -e * gridSize + offset, 0);
            Vector3 p2 = new Vector3(x * gridSize + offset, e * gridSize + offset, 0);
            Handles.DrawLine(p1, p2);
        }

        for (int y = -e; y <= e; y++)
        {
            Vector3 p1 = new Vector3(-e * gridSize + offset, y * gridSize + offset, 0);
            Vector3 p2 = new Vector3(e * gridSize + offset, y * gridSize + offset, 0);
            Handles.DrawLine(p1, p2);
        }
    }

    private void DrawPlaneZY(float offset)
    {
        int e = gridExtent;

        for (int z = -e; z <= e; z++)
        {
            Vector3 p1 = new Vector3(0, -e * gridSize + offset, z * gridSize + offset);
            Vector3 p2 = new Vector3(0, e * gridSize + offset, z * gridSize + offset);
            Handles.DrawLine(p1, p2);
        }

        for (int y = -e; y <= e; y++)
        {
            Vector3 p1 = new Vector3(0, y * gridSize + offset, -e * gridSize + offset);
            Vector3 p2 = new Vector3(0, y * gridSize + offset, e * gridSize + offset);
            Handles.DrawLine(p1, p2);
        }
    }
}
