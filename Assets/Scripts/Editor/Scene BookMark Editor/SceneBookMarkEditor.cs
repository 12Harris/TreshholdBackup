using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class SceneBookmarkManager : EditorWindow
{
    [System.Serializable]
    public class Bookmark
    {
        public string name;
        public Vector3 position;
        public Quaternion rotation;
    }

    [System.Serializable]
    public class BookmarkCollection
    {
        public List<Bookmark> bookmarks = new List<Bookmark>();
    }

    private BookmarkCollection bookmarkCollection = new BookmarkCollection();
    private Vector2 scrollPos;

    private static string savePath => Path.Combine(Application.dataPath, "Scripts", "Editor", "SceneBookmarks.json");

    [MenuItem("Tools/Scene Bookmark Manager")]
    public static void ShowWindow()
    {
        var window = GetWindow<SceneBookmarkManager>("Scene Bookmarks");
        window.LoadBookmarks();
    }

    void OnGUI()
    {
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Current View"))
        {
            SaveCurrentView();
        }
        if (GUILayout.Button("Save to File"))
        {
            SaveToFile();
        }
        if (GUILayout.Button("Load from File"))
        {
            LoadBookmarks();
        }
        GUILayout.EndHorizontal();

        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        for (int i = 0; i < bookmarkCollection.bookmarks.Count; i++)
        {
            var bookmark = bookmarkCollection.bookmarks[i];

            EditorGUILayout.BeginHorizontal();

            bookmark.name = EditorGUILayout.TextField(bookmark.name);

            if (GUILayout.Button("Go To", GUILayout.Width(60)))
            {
                GoToBookmark(bookmark);
            }

            if (GUILayout.Button("X", GUILayout.Width(20)))
            {
                bookmarkCollection.bookmarks.RemoveAt(i);
                break;
            }

            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndScrollView();
    }

    void SaveCurrentView()
    {
        SceneView sceneView = SceneView.lastActiveSceneView;

        if (sceneView != null)
        {
            Bookmark newBookmark = new Bookmark()
            {
                name = "Bookmark " + (bookmarkCollection.bookmarks.Count + 1),
                position = sceneView.camera.transform.position,
                rotation = sceneView.camera.transform.rotation
            };

            bookmarkCollection.bookmarks.Add(newBookmark);
        }
        else
        {
            Debug.LogWarning("No active Scene view found!");
        }
    }

    void GoToBookmark(Bookmark bookmark)
    {
        SceneView sceneView = SceneView.lastActiveSceneView;

        if (sceneView != null)
        {
            sceneView.pivot = bookmark.position;
            sceneView.rotation = bookmark.rotation;
            sceneView.Repaint();
        }
    }

    void SaveToFile()
    {
        string directory = Path.GetDirectoryName(savePath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        string json = JsonUtility.ToJson(bookmarkCollection, true);
        File.WriteAllText(savePath, json);
        AssetDatabase.Refresh();
        Debug.Log("Bookmarks saved to: " + savePath);
    }

    void LoadBookmarks()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            bookmarkCollection = JsonUtility.FromJson<BookmarkCollection>(json);
            Debug.Log("Bookmarks loaded from: " + savePath);
        }
        else
        {
            Debug.Log("No bookmark file found. Starting with empty list.");
            bookmarkCollection = new BookmarkCollection();
        }
    }
}