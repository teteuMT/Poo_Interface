using UnityEngine;
using UnityEngine.SceneManagement;

public class Cena : MonoBehaviour
{
   public string NomeDaCena;

   public void Carregar()
   {
      SceneManager.LoadScene(NomeDaCena);
   }

}
