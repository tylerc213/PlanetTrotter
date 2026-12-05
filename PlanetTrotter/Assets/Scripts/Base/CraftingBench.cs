using UnityEngine;
using UnityEngine.SceneManagement;

public class CraftingBench : MonoBehaviour, Interactable
{
    // Go to crafting scene upon hitting spacebar
    public void Interact()
    {
        PlayerStateManager.Instance.SavePlayerState();

        SceneManager.LoadScene(sceneName: "Crafting");
    }
}
