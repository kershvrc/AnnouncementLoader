#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UdonSharpEditor;

public static class AnnouncementBoardGenerator
{
    [MenuItem("Tools/KershVRC/Generate Announcement Board Prefab")]
    public static void GenerateAnnouncementBoard()
    {
        // 1. Create Root GameObject
        GameObject root = new GameObject("AnnouncementBoard");

        // 2. Create 3D Backing Board Frame (2m wide x 1.2m tall)
        GameObject backing = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backing.name = "BoardFrame";
        backing.transform.SetParent(root.transform, false);
        backing.transform.localScale = new Vector3(2.04f, 1.24f, 0.05f);

        // 3. Create World Space Canvas
        GameObject canvasObj = new GameObject("Canvas");
        canvasObj.transform.SetParent(root.transform, false);
        canvasObj.transform.localPosition = new Vector3(0f, 0f, -0.026f);
        canvasObj.transform.localScale = new Vector3(0.001f, 0.001f, 0.001f);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvasObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(2000f, 1200f);

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;

        // 4. Create Background Panel
        GameObject panelObj = new GameObject("BackgroundPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);
        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0.11f, 0.12f, 0.15f, 1f);

        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        // 5. Create Header Title Text
        GameObject headerObj = new GameObject("HeaderText");
        headerObj.transform.SetParent(panelObj.transform, false);
        TextMeshProUGUI headerTMP = headerObj.AddComponent<TextMeshProUGUI>();
        headerTMP.text = "ANNOUNCEMENTS";
        headerTMP.fontSize = 95f;
        headerTMP.fontStyle = FontStyles.Bold;
        headerTMP.alignment = TextAlignmentOptions.Center;
        headerTMP.color = Color.white;

        RectTransform headerRect = headerObj.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.anchoredPosition = new Vector2(0f, -40f);
        headerRect.sizeDelta = new Vector2(-120f, 130f);

        // 6. Create Body Announcement Text
        GameObject bodyObj = new GameObject("AnnouncementBodyText");
        bodyObj.transform.SetParent(panelObj.transform, false);
        TextMeshProUGUI bodyTMP = bodyObj.AddComponent<TextMeshProUGUI>();
        bodyTMP.text = "Loading announcements...";
        bodyTMP.fontSize = 60f;
        bodyTMP.alignment = TextAlignmentOptions.TopLeft;
        bodyTMP.enableWordWrapping = true;
        bodyTMP.color = new Color(0.9f, 0.9f, 0.9f, 1f);

        RectTransform bodyRect = bodyObj.GetComponent<RectTransform>();
        bodyRect.anchorMin = Vector2.zero;
        bodyRect.anchorMax = Vector2.one;
        bodyRect.offsetMin = new Vector2(80f, 80f);
        bodyRect.offsetMax = new Vector2(-80f, -200f);

        // 7. Attach AnnouncementLoader UdonSharp Component & Apply Reference
        AnnouncementLoader loader = root.AddUdonSharpComponent<AnnouncementLoader>();
        if (loader != null)
        {
            loader.UpdateProxy();
            loader.displayText = bodyTMP;
            loader.ApplyProxyModifications();
        }
        else
        {
            Debug.LogWarning("[AnnouncementBoardGenerator] Could not attach AnnouncementLoader. Check that AnnouncementLoader.cs has no compile errors.");
        }

        // 8. Save as Prefab Asset
        string folderPath = "Assets/GeneratedPrefabs";
        if (!AssetDatabase.IsValidFolder(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            AssetDatabase.Refresh();
        }

        string prefabPath = AssetDatabase.GenerateUniqueAssetPath($"{folderPath}/AnnouncementBoard.prefab");
        GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath, out bool success);

        Object.DestroyImmediate(root);

        if (success && savedPrefab != null)
        {
            Selection.activeObject = savedPrefab;
            Debug.Log($"[AnnouncementBoardGenerator] Successfully generated prefab at: {prefabPath}");
        }
        else
        {
            Debug.LogError("[AnnouncementBoardGenerator] Failed to save prefab.");
        }
    }
}
#endif