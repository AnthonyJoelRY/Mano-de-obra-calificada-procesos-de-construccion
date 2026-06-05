using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*[System.Serializable]
public class DatosJuego
{
    // Start is called before the first frame update
    public Vector3 posicion;
    //public MisionesPorBloque[] misionesGuardadas; // Nuevo campo para misiones
    public List<MisionBloqueGuardado> misionesPorBloque = new List<MisionBloqueGuardado>();

}
//Agregado
[System.Serializable]
public class MisionBloqueGuardado
{
    public int bloqueId;
    public List<MisionDatos> misiones = new List<MisionDatos>();
}

[System.Serializable]
public class MisionDatos
{
    public string nombre;
    public int actual;
    public int total;
}*/
[System.Serializable]
public class DatosJuego
{
    public Vector3 posicion;
    public MisionesPorBloque[] misionesPorBloques;
}

