using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataUsuarios : MonoBehaviour
{
    public static DataUsuarios Instance;
    public string nombre;
    public string username;

    public string email;


    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    void Awake()
    {
        if (DataUsuarios.Instance == null)
        {
            DataUsuarios.Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GetUsersData(string nombreGet, string usernameGet, string emailGet)
    {
        nombre = nombreGet;
        username = usernameGet;
        email = emailGet;
    }
}
