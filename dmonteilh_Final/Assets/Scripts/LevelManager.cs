using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
	public string sceneToLoad = "Main";


	public void LoadMain ()
	{
		SceneManager.LoadScene(sceneToLoad);
	}
}
