using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour
{
    // Update is called once per frame
    // Check if the player wants to return to the Overworld
    void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PlayerStateManager.Instance.PrepareForOverworldReturn();

            SceneManager.LoadScene(sceneName:"Overworld");
        }
    }
}
