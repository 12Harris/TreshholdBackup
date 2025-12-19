using UnityEngine;

using System.Collections.Generic;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Treshhold.DataStrucures;
using PixelCrushers.SceneStreamer;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor.TerrainTools;
using System;
using UnityEditor.Animations;
using System.Diagnostics.PerformanceData;

namespace SceneManagement
{
    
    public class SelectedEntry
    {
        public Rect _rect;
        public Texture2D _tex;
        public bool _sel;
        public int _componentID;
        public SelectedEntry(Rect r, Texture2D t, int compID)
        {
            _rect = r;
            _tex = t;
            _sel = false;
            _componentID = compID;
        }
    }

    public class SceneTransitionEditor : EditorWindow
    {
        private static Composite<SceneEdge> _sceneEdges = null;

        private static Texture2D _selectedEntryIndicatorResource;

        public static Texture2D SelectedEntryIndicatorResource => _selectedEntryIndicatorResource;

        private static Texture2D _selectedEntryIndicatorResource2;

        public static Texture2D SelectedEntryIndicatorResource2 => _selectedEntryIndicatorResource2;

        private static Texture2D _sceneEdgeTex1;

        public static Texture2D SceneEdgeTex1 => _sceneEdgeTex1;

        private static Texture2D _sceneEdgeTex2;

        public static Texture2D SceneEdgeTex2 => _sceneEdgeTex2;
        private static int _selectedEntryIndex = 0;

        private Vector2 _hierarchy_offset = new Vector3(15, 40);

        private static List<SelectedEntry> _selectedEntries = new List<SelectedEntry>();
        public static List<SelectedEntry> SelectedEntries => _selectedEntries;
        private bool _leftMousePressed = false;
        private bool _rightMousePressed = false;
        private Vector2 _mouseGUICoords = Vector2.zero;


        private GUIContent _sceneSelectLabel = new GUIContent();

        private static int _currentEntry = 0;

        private static int oldSelectedEntryIndex = -1;

        private static List<IComponent<SceneEdge>> _sceneEdgesArr;

        private static GameObject _sceneTransitionsGO;

        private static string _selectedAnimation;

        private static int selectedIndex = -1;

        private static bool _focusOnGameObject = true;

        private static float _sceneTransitionTime = 0.0f;

        private static SceneEdge[] sceneEdgesArray;

        private void Awake()
        {
            Debug.Log("awake...");
            _sceneEdges = new Composite<SceneEdge>();
            EditorSceneManager.sceneOpened += HandleSceneOpened;
            _focusOnGameObject = true;
        }

        private void HandleSceneOpened(Scene scene, OpenSceneMode mode)
        {
            Debug.Log("scene opened..." + scene.name);
            _focusOnGameObject = true;
            Initialize();
        }

        [MenuItem("Tools/Scene Transition Editor/Open Editor", priority = 1)]
        static void ShowWindow()
        {
            var window = GetWindow<SceneTransitionEditor>();
            window.titleContent = new GUIContent("Scene Transition Editor");
            window.Show();

        }

        public static GameObject FindPrefabByName(string prefabName)
        {
            string[] guids = AssetDatabase.FindAssets(prefabName + " t:Prefab"); // Replace with your prefab name

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Debug.Log($"Found prefab: {prefab.name} at {path}");
                return prefab;
            }
            return null;
        }

        public static void Initialize()
        {

            var test = FindPrefabByName("Magic Mirror Scene");
            if (test == null)
                Debug.Log("test is null!!");
            else
                Debug.Log("Test is: " + test.gameObject.name);

            _sceneTransitionsGO = FindPrefabByName("SceneTransition");

            if (_sceneTransitionsGO == null)
                Debug.Log("scene transitíon go is null!");

            if (_sceneEdges == null)
            {
                _sceneEdges = new Composite<SceneEdge>();
            }

            _sceneEdges.Clear();
            sceneEdgesArray = Resources.FindObjectsOfTypeAll(typeof(SceneEdge)) as SceneEdge[];

            Debug.Log("scene edges count: " + sceneEdgesArray.Length);
            foreach (var sceneEdge in sceneEdgesArray)
            {
                _sceneEdges.Add(new Component<SceneEdge>(sceneEdge));
            }

            if (_selectedEntryIndicatorResource == null)
                _selectedEntryIndicatorResource = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Arts/Textures/arrow_right.png", typeof(Texture2D));


            if (_selectedEntryIndicatorResource2 == null)
                _selectedEntryIndicatorResource2 = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Arts/Textures/arrow_down.png", typeof(Texture2D));

            if (_sceneEdgeTex1 == null)
                _sceneEdgeTex1 = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Arts/Textures/circle_green.png", typeof(Texture2D));


            if (_sceneEdgeTex2 == null)
                _sceneEdgeTex2 = (Texture2D)AssetDatabase.LoadAssetAtPath("Assets/Arts/Textures/circle_gray.png", typeof(Texture2D));


            _sceneEdges.AssignLevels(0);
            _sceneEdges.GenerateID(0);

            _sceneEdgesArr = Composite<SceneEdge>.ToArray(_sceneEdges);


            Debug.Log("arr count: " + _sceneEdgesArr.Count);

            if (SelectedEntries.Count == 0)
            {
                Debug.Log("selected entries count = 0, adding new entries");
                for (int i = 0; i < _sceneEdgesArr.Count; i++)
                {
                    SelectedEntries.Add(new SelectedEntry(new Rect(0, 0, 0, 0), SelectedEntryIndicatorResource, _sceneEdgesArr[i].ID));
                }
            }

            SelectedEntries[0]._sel = true;
            _selectedEntryIndex = 0;
            _currentEntry = 0;
        }

        private void OnEnable()
        {
            Debug.Log("on enable");
            _focusOnGameObject = true;
            Initialize();
        }

        private void OnDisable()
        {
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            EditorSceneManager.sceneOpened -= HandleSceneOpened;
        }

        public static void DisplayHierarchy(Vector2 pos, int level)
        {
            GUIStyle style = new GUIStyle();
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(Vector3.zero, new Vector2(200, 20)), "Scene: " + EditorSceneManager.GetActiveScene().name, style);
            DisplayHieararchyRec(_sceneEdges, pos, level);
        }

        public static void DisplayHieararchyRec(IComponent<SceneEdge> node, Vector2 pos, int level)
        {
            string label = "";

            if (node is Composite<SceneEdge>)
            {
                Debug.Log("Node is Root");
                label = "Scene Edges in Scene";
            }
            else if (node is Component<SceneEdge>)
            {
                Debug.Log("Node is Component<SceneEdge>");
                label = node.Name.gameObject.name;
            }
    

            Debug.Log("selected entry resource: " + SelectedEntryIndicatorResource);

            GUI.Label(new Rect(pos, new Vector2(200, 20)), label);    

            if (node != null)
            {
                Debug.Log("selected entries count:  " + SelectedEntries.Count );
                SelectedEntries[_currentEntry]._rect = new Rect(20 * level, pos.y + 5, 15, 15);

                if (node is Composite<SceneEdge>)
                {
                    if (SelectedEntries[_currentEntry]._sel)
                    {
                        SelectedEntries[_currentEntry]._tex = SelectedEntryIndicatorResource2;
                    }
                    else
                        SelectedEntries[_currentEntry]._tex = SelectedEntryIndicatorResource;
                }
                else
                {
                    if (SelectedEntries[0]._sel)
                    {
                        if (SelectedEntries[_currentEntry]._sel)
                        {
                            SelectedEntries[_currentEntry]._tex = SceneEdgeTex1;
                        }
                        else
                        {
                            SelectedEntries[_currentEntry]._tex = SceneEdgeTex2;
                        }
                    }
                }
        
                GUI.DrawTexture(SelectedEntries[_currentEntry]._rect, SelectedEntries[_currentEntry]._tex, ScaleMode.ScaleToFit, true, 1.0F);

            }

            if (node is Composite<SceneEdge> && SelectedEntries[_currentEntry]._sel)
            {
                foreach (var component in (node as Composite<SceneEdge>).list)
                {
                    _currentEntry = component.ID;
                    pos = new Vector2(20 * (level + 1) + 15, pos.y + 20);

                    Debug.Log("displaying child:" + component.ID);
                    DisplayHieararchyRec(component, pos, level + 1);
                }
            }

        }

        private void OnLeftMouseReleased()
        {
            if (_selectedEntryIndex >= 0)
            {
                Debug.Log("Sel entry index on lm release: " + _selectedEntryIndex);
                _selectedEntries[_selectedEntryIndex]._sel = !_selectedEntries[_selectedEntryIndex]._sel;

            }
        }

        private void OnRightMouseReleased()
        {

        }

        private void OnGUI()
        {
            Debug.Log("on gui...");
            _mouseGUICoords = UnityEngine.Event.current.mousePosition;

            if (_sceneEdges == null)
                return;

            if (UnityEngine.Event.current.type == EventType.MouseDown && UnityEngine.Event.current.button == 0)
            {

                _leftMousePressed = true;
                Debug.Log("left mouse pressed = true");
            }
            if (_leftMousePressed && UnityEngine.Event.current.type == EventType.MouseUp && UnityEngine.Event.current.button == 0)
            {
                _leftMousePressed = false;
                Debug.Log("left mouse pressed = false");
                OnLeftMouseReleased();
            }

            if (UnityEngine.Event.current.type == EventType.MouseDown && UnityEngine.Event.current.button == 1)
            {
                _rightMousePressed = true;
            }
            if (_rightMousePressed && UnityEngine.Event.current.type == EventType.MouseUp && UnityEngine.Event.current.button == 1)
            {
                _rightMousePressed = false;
                OnRightMouseReleased();
            }


            if (_selectedEntryIndex > 0)
            {
                DisplaySceneEdgeData(_sceneEdges.list[_selectedEntryIndex - 1].Name);
            }


            using (var vertical = new EditorGUILayout.VerticalScope())
            {
                _currentEntry = 0;
                DisplayHierarchy(_hierarchy_offset, 0);
            }

            using (var vertical = new EditorGUILayout.VerticalScope())
            {
                _sceneSelectLabel.text = "Select Scene:";
                SelectSceneDropdown(new Rect(200, 5, 150, 20), _sceneSelectLabel);
            }
        }


        private void Update()
        {
            if (_sceneEdges == null)
                return;
                
            if (_leftMousePressed && _mouseGUICoords.x <= 500 && _mouseGUICoords.x >= 0 && _mouseGUICoords.y <= 800 && _mouseGUICoords.y >= 0)
                {
                    Debug.Log("left mouse pressed!");
                    if (_sceneEdges != null)
                        _selectedEntryIndex = GetEntry(_mouseGUICoords);

                }

            if (_focusOnGameObject && _selectedEntryIndex > 0)
            {

                Debug.Log("Focus and stop focus...");
                //1. select the gameobject that this scene edge is attached to in the scene hierarchy
                Selection.activeGameObject =_sceneEdges.list[_selectedEntryIndex - 1].Name.gameObject;

                // 2. Frame the Scene view camera on it
                if (SceneView.lastActiveSceneView != null)
                {
                    SceneView.lastActiveSceneView.FrameSelected();
                }

                _focusOnGameObject = false;
            }
            Repaint();


        }


        public int GetEntry(Vector2 mousePos)
        {
            //Debug.Log("Mouse gui pos: " + mousePos);

            bool found = false;

            if (_selectedEntryIndex > 0)
                oldSelectedEntryIndex = _selectedEntryIndex;


            //var oldSelectedEntryIndex = _selectedEntryIndex;
            for (int i = 0; i < _selectedEntries.Count; i++)
            {
                if (_selectedEntries[i]._rect.Contains(mousePos))
                {
                    _selectedEntryIndex = i;
                    found = true;
                    //if (_selectedEntryIndex != oldSelectedEntryIndex)
                        //onSelectionChanged(oldSelectedEntryIndex, _selectedEntryIndex);
                    //return _selectedEntryIndex;
                    break;
                }
            }

            if (found)
            {
                if (_selectedEntryIndex != oldSelectedEntryIndex)
                    onSelectionChanged(oldSelectedEntryIndex, _selectedEntryIndex);
            }

            else
            {
                //_selectedEntryIndex = -1;
            }

            //if (_selectedEntryIndex != oldSelectedEntryIndex)
                //onSelectionChanged(oldSelectedEntryIndex, _selectedEntryIndex);

                //_selectedEntryIndex = -1;
            return _selectedEntryIndex;
        }

        public static void DisplaySceneEdgeData(SceneEdge sceneEdge)
        {


            GUI.Label(new Rect(new Vector2(200, 40), new Vector2(200, 20)), sceneEdge.gameObject.name, EditorStyles.boldLabel);

            _sceneTransitionTime = EditorGUI.Slider(new Rect(new Vector2(200, 60), new Vector2(200, 20)), "Scene Transition Time", sceneEdge.TransitionTime, 0f, 3f);
            sceneEdge.TransitionTime = _sceneTransitionTime;

            var animationClips = _sceneTransitionsGO.GetComponent<Animator>().runtimeAnimatorController.animationClips;

            var nameList = new List<string>();

            foreach (var animClip in animationClips)
            {
                nameList.Add(animClip.name);
            }

            SetAnimation(sceneEdge, nameList);
            SetAnimation(sceneEdge, nameList, false);

        }

        private static void SetAnimation(SceneEdge sceneEdge, List<string> animationNames, bool start = true)
        {
            if (start)
                selectedIndex = EditorGUI.Popup(new Rect(new Vector2(200, 100), new Vector2(200, 20)), "Start Animation:", selectedIndex, animationNames.ToArray());

            else
                selectedIndex = EditorGUI.Popup(new Rect(new Vector2(200, 150), new Vector2(200, 20)), "End Animation:", selectedIndex, animationNames.ToArray());

            if (selectedIndex >= 0 && selectedIndex < animationNames.Count)
            {
                Debug.Log("Sel index: " + selectedIndex);
                _selectedAnimation = animationNames[selectedIndex];

                if (_selectedAnimation != null)
                {
                    EditorGUI.LabelField(new Rect(new Vector2(200, 100), new Vector2(200, 20)), _selectedAnimation + ", " + selectedIndex);

                    if (start)
                    {
                        Debug.Log("selected animation: " + _selectedAnimation);
                        sceneEdge.TransitionStartAnimation = _selectedAnimation;
                    }
                    else
                    {
                        //Debug.Log("selected animation: " + _selectedAnimation);
                        sceneEdge.TransitionEndAnimation = _selectedAnimation;
                    }
                }
            }
            selectedIndex = -1;
        }

        public static void HandleSceneSelected(object scene)
        {
            Debug.Log("scene selected...");
            _sceneEdges = null;
            _selectedEntries.Clear();
            EditorSceneManager.OpenScene(((EditorBuildSettingsScene)scene).path, OpenSceneMode.Single);
            Debug.Log("Selected entries count: " + _selectedEntries.Count);
        }


        public static void SelectSceneDropdown(Rect position, GUIContent label)
        {
            if (!EditorGUI.DropdownButton(position, label, FocusType.Passive))
            {
                return;
            }

            GenericMenu menu = new GenericMenu();

            var scenes = EditorBuildSettings.scenes;

            foreach (var scene in scenes)
            {
                menu.AddItem(new GUIContent(scene.path), false, HandleSceneSelected,scene);
            }

            menu.DropDown(position);
        }

        private void onSelectionChanged(int oldIndex, int newIndex)
        {
            Debug.Log("selection changed, " + oldIndex);
            if (oldIndex > 0 && _selectedEntries.Count > 0)
                _selectedEntries[oldIndex]._sel = false;
                
            _focusOnGameObject = true;
        }

    }
}