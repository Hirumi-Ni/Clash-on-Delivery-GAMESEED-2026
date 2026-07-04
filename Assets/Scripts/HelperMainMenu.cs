using UnityEngine;

public class HelperMainMenu : MonoBehaviour
{
    public void ToMainMenu()
    {
        GameManager.instance.ChangeScene("MainMenu");
    }
}
