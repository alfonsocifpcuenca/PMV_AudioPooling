using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region GameManagerSingleton
    /*
     * Implementamos un patrón singleton autoinstanciable, es decir no existe en la escena y 
     * cuando lo llama alguien se crea.
     * */
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject gm = new GameObject("GameManager");
                    _instance = gm.AddComponent<GameManager>();

                    // Inicializamos el AudioManager
                    _instance.AudioManager = new AudioManager(gm);
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        /*
         * Comprobamos si ya existe, por si alguien lo ha arrastrado a la escena y nos aseguramos
         * que dejamos unicamente uno en la escena
         * */ 
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }
    #endregion


    public AudioManager AudioManager;
}
