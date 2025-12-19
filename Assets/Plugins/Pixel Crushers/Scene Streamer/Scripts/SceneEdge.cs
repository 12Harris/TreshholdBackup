using UnityEngine;
using System.Collections.Generic;
using System;

namespace PixelCrushers.SceneStreamer
{

	/// <summary>
	/// This trigger handler tells SceneStreamer about a neighboring scene. You'll generally
	/// add it to a trigger collider at the edge of a scene. When the player enters the edge,
	/// for example when entering the edge coming from a neighboring scene, the edge's scene
	/// is made the current scene.
	/// </summary>
	[AddComponentMenu("Scene Streamer/Scene Edge")]

	
	public class SceneEdge : MonoBehaviour
	{

		/// <summary>
		/// The current scene root.
		/// </summary>
		[Tooltip("The root GameObject of this scene")]
		public GameObject currentSceneRoot;

		/// <summary>
		/// The name of the next scene on the other side of the edge.
		/// </summary>
		[Tooltip("The name of the next scene on the other side of the edge")]
		public string nextSceneName;

		public static event Action<SceneEdge, string, string, float> _onSceneTransition;

		public static event Action<SceneEdge> _onCreation;

		public List<string> acceptedTags = new List<string>() { "Player" };


		[SerializeField]
		private bool _enableOnLeave;


		public float TransitionTime;


		public bool EnableOnLeave => _enableOnLeave;

		[SerializeField]
		public string TransitionStartAnimation;

		[SerializeField]
		public string TransitionEndAnimation;

		public string ID;

		private void Awake()
		{
			_onCreation?.Invoke(this);
		}

		private void Start()
		{
			Debug.Log("scene edge start animation: " + TransitionStartAnimation);
			Debug.Log("scene edge end animation: " + TransitionEndAnimation);
		}

		/// <summary>
		/// When the player enters this edge (for example coming in from a neighbor),
		/// makes sure to set the current scene to this edge's scene.
		/// </summary>
		/// <param name="other">Other.</param>
		public void OnTriggerEnter(Collider other)
		{
			if (!enabled)
				return;
			CheckEdge(other.tag);
		}

		/// <summary>
		/// When the player enters this edge (for example coming in from a neighbor),
		/// makes sure to set the current scene to this edge's scene.
		/// </summary>
		/// <param name="other">Other.</param>
		public void OnTriggerEnter2D(Collider2D other)
		{

			CheckEdge(other.tag);
		}

		private void CheckEdge(string otherTag)
		{
			if (acceptedTags == null || acceptedTags.Count == 0 || acceptedTags.Contains(otherTag))
			{
				SetCurrentScene();

				//Invoke scene transition event
				_onSceneTransition?.Invoke(this, currentSceneRoot.name, nextSceneName, TransitionTime);

				this.enabled = false;
			}
		}

		private void SetCurrentScene()
		{
			if (currentSceneRoot) SceneStreamer.SetCurrentScene(currentSceneRoot.name);
		}

	}

}