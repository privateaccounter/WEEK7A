using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadInventory()
    {
        SceneManager.LoadScene("InventoryScene");
    }

    public void LoadItemEditor()
    {
        SceneManager.LoadScene("ItemEditorScene");
    }

    public void LoadEnemyViewer()
    {
        SceneManager.LoadScene("EnemyViewerScene");
    }

    public void LoadPlayerTest()
    {
        SceneManager.LoadScene("PlayerTestScene");
    }
}
