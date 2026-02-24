using UnityEngine;

public class CoreManager : MonoBehaviour
{

    void Start()
    {
        //Core Setup for the game
        //Load everything like audio, save stystem etc.
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
            .Perform();
    }
}
