using UnityEngine;
using UnityEngine.SceneManagement;
public class DoASceneChange : MonoBehaviour
{
    public void ChangeScene(int sceneNumber){
        SceneManager.LoadScene(sceneNumber);
     
    }
}
