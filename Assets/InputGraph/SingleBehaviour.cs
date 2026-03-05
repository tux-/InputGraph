using UnityEngine;

public class SingleBehaviour<T> : MonoBehaviour where T : Component
{
	private static T _instance;

	public static bool hasInstance => _instance != null;
	public static T TryGetInstance () => hasInstance ? _instance : null;

	public static T instance {
		get {
			if (_instance == null) {
				_instance = FindAnyObjectByType<T>();
				if (_instance == null) {
					var go = new GameObject(typeof(T).Name + " Auto-Generated");
					_instance = go.AddComponent<T>();
				}
			}

			return _instance;
		}
	}

	protected virtual void Awake ()
	{
		InitializeSingleton();
	}

	protected virtual void InitializeSingleton ()
	{
		if (!Application.isPlaying) {
			return;
		}

		_instance = this as T;
	}
}
