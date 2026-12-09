using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Hàm gắn vào sự kiện OnClick() của UI Button Play để chuyển sang Level1
    public void PlayGame()
    {
        Debug.Log("Bam nut Play - Chuyen sang Level1");
        SceneManager.LoadScene("Level1");
    }
}
