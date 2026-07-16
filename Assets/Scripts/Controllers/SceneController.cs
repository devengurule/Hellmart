using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    private Scene currentScene;
    private EventManager eventManager;

    void Start()
    {
        if(GameController.instance.eventManager != null) eventManager = GameController.instance.eventManager;

        SceneManager.activeSceneChanged += OnActiveSceneChanged;
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnActiveSceneChanged;
    }

    private void OnActiveSceneChanged(Scene current, Scene next)
    {
        if(eventManager != null)
        {
            eventManager.Publish(EventType.SceneChange);
        }
    }

    public void LoadScene(string sceneName)
    {
        try
        {
            SceneManager.LoadScene(sceneName);
        }
        catch
        {
            Debug.Log($"Failed to Load Scene: {sceneName}");
        }
    }

    public Scene GetCurrentScene()
    {
        return currentScene;
    }
}
