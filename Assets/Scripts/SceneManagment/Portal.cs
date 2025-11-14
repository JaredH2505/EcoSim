using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;


//Script to load new scene and move palyer
public class Portal : MonoBehaviour, IPlayerTriggerable
{

    public enum DestinationIdentifier { A, B, C, D, E, F, H, I,J }

    [SerializeField] private Transform spawnPoint;
    [SerializeField] int sceneToLoad = -1;
    [SerializeField] private DestinationIdentifier destinationIdentifier;

    public Transform SpawnPoint { get => spawnPoint; }

    private PlayerController player;
    //Interface method, called when playerentered triggered
    public void OnPlayerTriggered(PlayerController player)
    {
        StartCoroutine(SwitchScene());
        this.player = player;
    }


    //Loads new scene
    IEnumerator SwitchScene()
    {
        //Keep this when the new scene loads
        DontDestroyOnLoad(gameObject);
        //Stop game from processing input loaded
        GameplayManager.Instance.PauseGame(true);
        //Fade screen to balck
       yield return GameplayManager.Instance.Fader.FadeOut(0.4f);

        //Load new scene
        yield return SceneManager.LoadSceneAsync(sceneToLoad);

        //Find destination portal in new scene
        Portal destPortal = FindObjectsOfType<Portal>().First(x => x != this && x.destinationIdentifier == this.destinationIdentifier);
        //Move player to new portal spawn point
        player.SnapToGrid(destPortal.SpawnPoint.position);
        //Fade screen from balck to screen
        yield return GameplayManager.Instance.Fader.FadeIn(0.4f);
        //Unpause game
        GameplayManager.Instance.PauseGame(false);
        //Destroy this portal
        Destroy(gameObject);
    }
}
