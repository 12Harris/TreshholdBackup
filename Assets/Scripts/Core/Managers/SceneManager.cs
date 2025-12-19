using System.Collections.Generic;
using PixelCrushers.SceneStreamer;
using StarterAssets;
using UnityEngine;
using UnityEngine.SceneManagement;
using AYellowpaper.SerializedCollections;


//put this class into a custom namespace to avoid name collision
namespace SceneManagement
{
    public class SceneManager : MonoBehaviour
    {
        private static Vector3 _savedCharacterPosition = Vector3.zero;
        public static Vector3 SavedCharacterPosition => _savedCharacterPosition;

        [SerializeField]
        private string _currentSceneName = "";
        private string _oldSceneName = "";

        //[SerializeField]
        private Animator _transitionAnim;
        public Light CurrentSceneDirectionalLight { get; set; }

        private SerializedDictionary<string, SceneTransitionData> _sceneTransitionData = new SerializedDictionary<string, SceneTransitionData>();
        public SerializedDictionary<string, SceneTransitionData> SceneTransitionData => _sceneTransitionData;

        [SerializeField]
        private TransitionManager _transitionManagerPrefab;

        private TransitionManager _transitionManager;

        void Awake()
        {
            GameEvents.OnGameStart += HandleGameStarted;

            GameEvents._onSceneTransitionEndAnimEnd += OnSceneFadedOut;

            //GameEvents.OnSceneTransition += TransitionToScene;
            SceneEdge._onSceneTransition += HandleSceneTransition;

            _transitionManager = Instantiate(_transitionManagerPrefab, Vector3.zero, Quaternion.identity);

            _transitionAnim = _transitionManager.gameObject.GetComponent<Animator>();
        }

        public void HandleGameStarted()
        {

        }

        public void OnSceneFadedOut()
        {
            _transitionAnim.SetTrigger("Start");
            ActivateScene(this, _currentSceneName);
            ActivateScene(this, _oldSceneName, false);

            if (_currentSceneName == "Harris1")
            {
                LightingController.MakeDayLighting();
            }

            else if (_currentSceneName == "Harris3" || _currentSceneName == "Harris2")
            {
                LightingController.MakeNightLighting();
                LightingController.EnableFog();
            }
            else if(_currentSceneName == "Harris6")
            {
                LightingController.EnableFog(true,0.9f);
            }

            if( FirstPersonController.Instance != null)
                FirstPersonController.Instance.transform.position = _savedCharacterPosition;
        }

        public void OnSceneFadedIn()
        {

        }

        private void HandleSceneTransition(SceneEdge edge, string oldScene, string newScene, float transitionTime)
        {
            Debug.Log("SCENE TRANSITION");
            //ActivateScene(oldScene, false);
            _oldSceneName = oldScene;
            _currentSceneName = newScene;

            Debug.Log("scene transition count: " + _transitionManager.SceneTransitions.Count);

            foreach (var sceneTrans in _transitionManager.SceneTransitions)
            {
                if (sceneTrans.SceneEdge == null)
                {
                    Debug.Log("Huch scene trans edge is null...");
                }
            }

            //SceneTransition trans = TransitionManager.Instance.GetSceneTransition(edge);

                SceneTransition trans = _transitionManager.GetSceneTransition(edge);
            //Do transition animations here
            _transitionAnim.gameObject.GetComponent<AnimationController>().UpdateAnimationClip("TransitionSceneStart", trans.Data.TransitionStartAnimation);
            _transitionAnim.gameObject.GetComponent<AnimationController>().UpdateAnimationClip("TransitionSceneEnd",trans.Data.TransitionEndAnimation);


            //Set Transition time
            _transitionAnim.SetFloat("SceneTransitionSpeed", 1.0f / transitionTime);
            _transitionAnim.SetTrigger("End");

            //Save player related data(only saves player position at the moment)
            if (FirstPersonController.Instance != null)
                SavePlayerData(FirstPersonController.Instance.PlayerData);
                
            SoundManager.PlaySoundEffect("SceneTransition");

        }

        public static void ActivateScene(SceneManager sceneManager, string sceneName, bool activate = true)
        {
            Scene s = UnityEngine.SceneManagement.SceneManager.GetSceneByName(sceneName);
            GameObject[] gameObjects = s.GetRootGameObjects();

            foreach (var go in gameObjects)
            {
                if (go.name == sceneName)//activate root gameobject
                {
                    go.SetActive(activate);
                    sceneManager.CurrentSceneDirectionalLight = go.transform.Find("Directional Light").gameObject.GetComponent<Light>();

                    for (int i = 0; i < go.transform.childCount; ++i)
                    {
                        sceneManager.SetActiveRecursively(go.transform.GetChild(i).gameObject, activate);
                    }
                }
            }
        }

        public void SetActiveRecursively(GameObject go, bool activate = true)
        {
            go.SetActive(activate);

            SceneEdge sceneEdge = go.GetComponent<SceneEdge>();
            if (sceneEdge != null){

                if(!(sceneEdge.enabled == false && sceneEdge.EnableOnLeave))
                    sceneEdge.enabled = activate;
            }

            for (int i = 0; i < go.transform.childCount; ++i)
            {
                SetActiveRecursively(go.transform.GetChild(i).gameObject);
            }
            
        }

        public void HandleSceneLoaded(string sceneName)
        {
            Debug.Log("scene " + sceneName + " loaded!");
        }

        void TransitionToScene(int oldSceneIndex, int newSceneIndex)
        {
            LoadSceneByIndex(newSceneIndex);
        }

        public void LoadSceneByName(string sceneName)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }

        public static void LoadSceneByIndex(int sceneIndex)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneIndex);
        }

        public static UnityEngine.SceneManagement.Scene GetActiveScene()
        {
            return UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        }

        public static void SavePlayerData(PlayerData playerData)
        {
            _savedCharacterPosition = playerData.currentPosition;
        }
    }
}