using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

//Custom manager class for scene managment 
public class SceneDetails : MonoBehaviour
{
    [SerializeField] private List<SceneDetails> connectedScenes;
    public bool IsLoaded {  get; private set; }
    //Called when player enters the bounds of the scene, loads adjacent scenes when player enters 
    //Unloads scenes not conneced to this scene
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            //Load this scene
            LoadScene();
            //Update Game manager script to current scene
            GameplayManager.Instance.SetCurrentScene(this);

            //Load all connected Scenes
            foreach(var scene in connectedScenes)
            {
                scene.LoadScene();
            }


            //Unload all scenes that are no longer connected
            if(GameplayManager.Instance.PreviousScene != null)
            {
                var previoslyLoadedScenes = GameplayManager.Instance.PreviousScene.connectedScenes;
                foreach(var scene in previoslyLoadedScenes)
                {
                    Debug.Log(scene.name);
                    if(!connectedScenes.Contains(scene) && scene != this)
                    {
                        scene.UnloadScene();
                    }
                }
            }
        }
    }
    //Helper method to load assocated scene
    public void LoadScene()
    {
        if(!IsLoaded)
        {
            SceneManager.LoadSceneAsync(gameObject.name, LoadSceneMode.Additive);
            IsLoaded = true;
        }
    }
    //Helper method to unload assocated scene
    public void UnloadScene()
    {
        if (IsLoaded)
        {
            SceneManager.UnloadSceneAsync(gameObject.name);
            IsLoaded = false;
        }
    }
}
