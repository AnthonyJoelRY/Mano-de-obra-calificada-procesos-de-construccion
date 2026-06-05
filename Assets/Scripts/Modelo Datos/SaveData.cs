using System.Collections.Generic;
using UnityEngine;
using Proyecto26;
using FullSerializer;
public class SaveData : MonoBehaviour
{
    public delegate void GetUsersCallback(Dictionary<string, User> users);
    private static fsSerializer serializer = new fsSerializer();
    private string url_firebase = "https://civillabutpl-default-rtdb.firebaseio.com/";

    public void writeNewUser(string name, string email, string username, string date)
    {
        User user = new User(name, email, username, date);
        RestClient.Post(url_firebase + "sim-mano-obra-calificada-utpl" + "/usuarios" + "/" + username + "/registros" + ".json", user).Then(
            response =>
            {
                Debug.Log("usuario registrado con éxito");
            }
        );

    }
}
