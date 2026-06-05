using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
[Serializable]
public class User
{
    public string nombres_completos;
    public string correo;
    public string username;
    public string date;
 
    public User()
    {

    }
    public User(string nombres_completos,string correo, string username, string date)
    {
        this.nombres_completos = nombres_completos;
        this.correo = correo;
        this.username = username;
        this.date = date;
    }

}
