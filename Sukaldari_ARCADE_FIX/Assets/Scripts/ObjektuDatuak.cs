using UnityEngine;

public class ObjektuDatuak : MonoBehaviour
{
    [Header("Joko datuak")]
    public bool puntuagarria = true;

    // Script berriek erabiltzen dituzten izenak
    public int puntuak = 10;
    public int denboraGehitu = 0;

    // Script zaharrekin bateragarritasuna mantentzeko
    public int puntuKopurua = 10;
    public bool oztopoa = false;
    public bool beharDuJauzi = false;
    public bool beharDuIrrist = false;

    private void OnValidate()
    {
        puntuKopurua = puntuak;
        oztopoa = !puntuagarria;
    }
}
