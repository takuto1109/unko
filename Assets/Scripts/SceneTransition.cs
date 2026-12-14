using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
  
    // Update is called once per frame
    void Update()
    {
        if(StarCounter.Instance.Count <= 0)
        {
            //Ž©•ªŽ©g‚ðƒ[ƒh
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
