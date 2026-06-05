using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserDataMisiones
{
    public string reto;
    public int nroIntento;
    public string fechaControl;
    public string fechaInicioReto;
    public string nombreReto;

    public UserDataMisiones (string reto, int nroIntento, string fechaControl, string fecha_inicio, string nombreReto) {
        this.reto = reto;
        this.nroIntento = nroIntento;
        this.fechaControl = fechaControl;
        this.fechaInicioReto = fecha_inicio;
        this.nombreReto = nombreReto;
    }
}
