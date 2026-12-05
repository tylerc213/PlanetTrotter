using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CraftingManager : MonoBehaviour
{

    // Update is called once per frame
    // Checks if the player wants to return to the overworld
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PlayerStateManager.Instance.PrepareForOverworldReturn();

            SceneManager.LoadScene(sceneName: "Overworld");
        }
    }
}
