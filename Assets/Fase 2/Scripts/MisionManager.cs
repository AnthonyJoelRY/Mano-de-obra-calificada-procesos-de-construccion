using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Diagnostics;

[System.Serializable]
public class Mision
{
    public string nombre; // Nombre de la misión
    public int actual; // Progreso actual
    public int total; // Progreso total
    public bool Completada => actual >= total; // Verifica si está completada
}

[System.Serializable]
public class MisionesPorBloque
{
    public int bloqueId;
    public Mision[] misiones;
}

public class MisionManager : MonoBehaviour
{
    [Header("Configuración de Misiones")]
    [SerializeField] private List<MisionesPorBloque> misionesPorBloques;

    [SerializeField] private GameObject panelMisiones;
    [SerializeField] private GameObject prefabTextoMision;
    [SerializeField] private GameObject prefabBarraProgreso; // Prefab de la barra de progreso
    [SerializeField] private Sprite spriteProgresoLleno;
    //[SerializeField] private Sprite spriteProgresoVacio;

    private Dictionary<Mision, (TextMeshProUGUI texto, Transform barraProgreso)> textosMisiones = new Dictionary<Mision, (TextMeshProUGUI, Transform)>();

    private Mision[] misionesActuales;


    public void CambiarBloque(int bloqueId)
    {
        var bloque = misionesPorBloques.Find(m => m.bloqueId == bloqueId);

        if (bloque != null)
        {
            
            misionesActuales = bloque.misiones;
            ActualizarMisiones();
            UnityEngine.Debug.Log($"Cambiado al bloque {bloqueId} con {misionesActuales.Length} misiones.");
        }
        else
        {
            UnityEngine.Debug.LogError($"No se encontraron misiones para el bloque {bloqueId}");
        }
    }
    //

    private void ActualizarMisiones()
    {
        // Limpia misiones anteriores
        foreach (Transform hijo in panelMisiones.transform)
        {
            Destroy(hijo.gameObject);
        }
        textosMisiones.Clear();

        // Cargar nuevas misiones
        foreach (var mision in misionesActuales)
        {
            // Crear el texto de la misión
            GameObject nuevaMisionUI = Instantiate(prefabTextoMision, panelMisiones.transform);
            TextMeshProUGUI textoMision = nuevaMisionUI.GetComponent<TextMeshProUGUI>();

            // Crear la barra de progreso asociada
            GameObject barraProgresoUI = Instantiate(prefabBarraProgreso, panelMisiones.transform);
            barraProgresoUI.name = "BarraProgreso";

            // Posicionar la barra de progreso a la derecha
            var barraRectTransform = barraProgresoUI.GetComponent<RectTransform>();
            barraRectTransform.SetParent(panelMisiones.transform, false);
            barraRectTransform.anchorMin = new Vector2(1f, 0.5f); // Alinea a la derecha
            barraRectTransform.anchorMax = new Vector2(1f, 0.5f);
            barraRectTransform.pivot = new Vector2(1f, 0.5f);
            barraRectTransform.anchoredPosition = new Vector2(-10, 0); // Separación desde el borde derecho
            barraRectTransform.localScale = Vector3.one;

            textosMisiones[mision] = (textoMision, barraProgresoUI.transform);
            ActualizarTextoMision(mision);
        }
    }

    public void ActualizarProgresoMision(string nombreMision, int progreso)
    {
        foreach (var mision in misionesActuales)
        {
            if (mision.nombre == nombreMision)
            {
                mision.actual = Mathf.Min(mision.actual + progreso, mision.total); // Limita el progreso al máximo permitido
                ActualizarTextoMision(mision);
                UnityEngine.Debug.Log($"Misión '{nombreMision}' actualizada: {mision.actual}/{mision.total}");
                return;
            }
        }

        UnityEngine.Debug.LogWarning($"Misión no encontrada: {nombreMision}");
    }

    //private void ActualizarTextoMision(Mision mision)
    //{
    //    if (textosMisiones.ContainsKey(mision))
    //    {
    //        var (textoMision, barraProgreso) = textosMisiones[mision];

    //        // Actualizar texto
    //        string estado = mision.Completada ? " (Completada)" : "";
    //        textoMision.text = $"{mision.nombre}: {mision.actual}/{mision.total}{estado}";
    //        textoMision.color = mision.Completada ? Color.green : Color.white;

    //        // Limpiar la barra de progreso existente
    //        foreach (Transform hijo in barraProgreso)
    //        {
    //            Destroy(hijo.gameObject);
    //        }

    //        // Crear los sprites de progreso
    //        for (int i = 0; i < mision.total; i++)
    //        {
    //            GameObject spriteObj = new GameObject("SpriteProgreso", typeof(RectTransform), typeof(UnityEngine.UI.Image));
    //            var image = spriteObj.GetComponent<UnityEngine.UI.Image>();
    //            image.sprite = i < mision.actual ? spriteProgresoLleno : spriteProgresoVacio;
    //            spriteObj.transform.SetParent(barraProgreso, false);

    //            // Ajustar tamaño del sprite
    //            var rectTransform = spriteObj.GetComponent<RectTransform>();
    //            rectTransform.sizeDelta = new Vector2(20, 20); // Tamaño de los sprites
    //            rectTransform.localScale = Vector3.one;
    //        }

    //        // Configurar el tamaño del Grid Layout Group dinámicamente
    //        var gridLayout = barraProgreso.GetComponent<UnityEngine.UI.GridLayoutGroup>();
    //        if (gridLayout != null)
    //        {
    //            int maxColumns = 23; // Máximo número de columnas en una fila
    //            gridLayout.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
    //            gridLayout.constraintCount = Mathf.Min(maxColumns, mision.total); // Ajustar columnas según el progreso total
    //        }
    //    }
    //}
    private void ActualizarTextoMision(Mision mision)
    {
        if (textosMisiones.ContainsKey(mision))
        {
            var (textoMision, barraProgreso) = textosMisiones[mision];

            // Actualizar texto
            string estado = mision.Completada ? " (Completada)" : "";
            textoMision.text = $"{mision.nombre}: {mision.actual}/{mision.total}{estado}";
            textoMision.color = mision.Completada ? Color.green : Color.white;

            // Limpiar la barra de progreso existente
            foreach (Transform hijo in barraProgreso)
            {
                Destroy(hijo.gameObject);
            }

            // Crear solo los sprites de progreso lleno
            for (int i = 0; i < mision.actual; i++)
            {
                GameObject spriteObj = new GameObject("SpriteProgreso", typeof(RectTransform), typeof(UnityEngine.UI.Image));
                var image = spriteObj.GetComponent<UnityEngine.UI.Image>();
                image.sprite = spriteProgresoLleno;
                spriteObj.transform.SetParent(barraProgreso, false);

                // Ajustar tamaño del sprite
                var rectTransform = spriteObj.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(20, 20); // Tamaño de los sprites
                rectTransform.localScale = Vector3.one;
            }

            // Configurar el tamaño del Grid Layout Group dinámicamente
            var gridLayout = barraProgreso.GetComponent<UnityEngine.UI.GridLayoutGroup>();
            if (gridLayout != null)
            {
                int maxColumns = 21; // Máximo número de columnas en una fila
                gridLayout.constraint = UnityEngine.UI.GridLayoutGroup.Constraint.FixedColumnCount;
                gridLayout.constraintCount = Mathf.Min(maxColumns, mision.total);
            }
        }
    }

    /// <summary>
    /// Devuelve un arreglo con la información actual de misiones por bloque.
    /// </summary>
    public MisionesPorBloque[] ObtenerMisionesPorBloque()
    {
        return misionesPorBloques.ToArray();
    }

    /// <summary>
    /// Restaura las misiones usando los datos guardados y actualiza la UI.
    /// </summary>
    public void RestaurarMisiones(MisionesPorBloque[] datosMisiones)
    {
        // Reemplaza o actualiza la lista interna según tu lógica.
        misionesPorBloques = new List<MisionesPorBloque>(datosMisiones);

        // Si tienes un bloque activo, actualiza la UI para reflejar los nuevos datos.
        if (datosMisiones.Length > 0)
        {
            CambiarBloque(datosMisiones[0].bloqueId);
        }
    }

    
    //////
    ///

    public int ObtenerProgresoMision(string nombreMision)
    {
        foreach (var bloque in misionesPorBloques)
        {
            foreach (var mision in bloque.misiones)
            {
                if (mision.nombre == nombreMision)
                {
                    return mision.actual; // Retorna el progreso actual de la misión
                }
            }
        }

        UnityEngine.Debug.LogWarning($"No se encontró la misión: {nombreMision}");
        return 0; // Retorna 0 si la misión no se encuentra
    }

    public int ObtenerProgresoActualMision(string nombreMision)
    {
        foreach (var bloque in misionesPorBloques)
        {
            foreach (var mision in bloque.misiones)
            {
                if (mision.nombre == nombreMision)
                {
                    return mision.actual; // Retorna el progreso actual de la misión
                }
            }
        }

        UnityEngine.Debug.LogWarning($"No se encontró la misión: {nombreMision}");
        return 0; // Retorna 0 si la misión no se encuentra
    }
    // Nuevo método para obtener el total de la misión
    public int ObtenerTotalMision(string nombreMision)
    {
        foreach (var bloque in misionesPorBloques)
        {
            foreach (var mision in bloque.misiones)
            {
                if (mision.nombre == nombreMision)
                {
                    return mision.total; // Devuelve el total de la misión
                }
            }
        }
        UnityEngine.Debug.LogWarning($"No se encontró la misión: {nombreMision}");
        return 0; // Devuelve 0 si no se encuentra la misión
    }

    public string ObtenerProgresoMisionF2(string nombreMision)
    {
        foreach (var bloque in misionesPorBloques)
        {
            foreach (var mision in bloque.misiones)
            {
                if (mision.nombre == nombreMision)
                {
                    return $"{mision.actual}";
                }
            }

        }

        UnityEngine.Debug.LogWarning($"No se encontró la misión: {nombreMision}");
        return "0";
    }

    /*public string ObtenerProgresoMisionF2(string nombreMision)
    {
        foreach (var bloque in misionesPorBloques)
        {
            foreach (var mision in bloque.misiones)
            {
                if (mision.nombre == nombreMision)
                {
                    return $"{mision.actual}/{mision.total}";
                }
            }

        }

        UnityEngine.Debug.LogWarning($"No se encontró la misión: {nombreMision}");
        return "0/0";
    }*/



}
