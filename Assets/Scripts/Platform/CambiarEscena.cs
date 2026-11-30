using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    public void Cargar(string escena)
    {
        SceneManager.LoadScene(escena);
    }
}