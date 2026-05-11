
using System.Collections.Generic;
using UnityEngine;

public class ObjektuSortzailea : MonoBehaviour
{
    [System.Serializable]
    public class SortzekoObjektua
    {
        public GameObject prefaba;
        [Range(0f, 1f)] public float aukera = 0.5f;
    }

    public SortzekoObjektua[] objektuak;
    public float yAltuera = 5.7f;
    public float xMarjina = 0.8f;
    public float hasierakoTartea = 1.1f;
    public float gutxienekoTartea = 0.45f;
    public float azkartzeTartea = 0.015f;
    public int gehienezkoObjektuAktibo = 40;
    [Range(0f,1f)] public float txarProbabilitatea = 0.30f;
    public float hasierakoAtzerapena = 0.6f;

    private float hurrengoSortzea;
    private float unekoTartea;

    private void Start()
    {
        EzarriMaila(1);
    }

    public void EzarriMaila(int maila)
    {
        int m = Mathf.Max(1, maila);
        float t = Mathf.Clamp01((m - 1) / Mathf.Max(1f, JokoKudeatzailea.GehienezkoMaila - 1));
        hasierakoTartea = Mathf.Lerp(0.85f, 0.45f, t);
        gutxienekoTartea = Mathf.Lerp(0.32f, 0.18f, t);
        azkartzeTartea = Mathf.Lerp(0.025f, 0.055f, t);
        txarProbabilitatea = Mathf.Lerp(0.28f, 0.48f, t);
        unekoTartea = hasierakoTartea;
        hurrengoSortzea = Time.time + hasierakoAtzerapena;
    }

    private void Update()
    {
        if (JokoKudeatzailea.Unekoa == null || !JokoKudeatzailea.Unekoa.jolasean) return;
        if (Time.time < hurrengoSortzea) return;

        SortuObjektua();
        unekoTartea = Mathf.Max(gutxienekoTartea, unekoTartea - azkartzeTartea);
        hurrengoSortzea = Time.time + unekoTartea;
    }

    private void SortuObjektua()
    {
        if (objektuak == null || objektuak.Length == 0) return;

        List<SortzekoObjektua> onak = new List<SortzekoObjektua>();
        List<SortzekoObjektua> txarrak = new List<SortzekoObjektua>();

        foreach (SortzekoObjektua e in objektuak)
        {
            if (e == null || e.prefaba == null) continue;
            ObjektuDatuak d = e.prefaba.GetComponent<ObjektuDatuak>();
            if (d == null || d.puntuagarria) onak.Add(e);
            else txarrak.Add(e);
        }

        bool txarra = txarrak.Count > 0 && Random.value < txarProbabilitatea;
        SortzekoObjektua auk = txarra ? Aukeratu(txarrak) : Aukeratu(onak);
        if (auk == null || auk.prefaba == null) return;

        Camera cam = Camera.main;
        float halfW = cam != null ? cam.orthographicSize * cam.aspect : 8f;
        float x = Random.Range(-halfW + xMarjina, halfW - xMarjina);
        Vector3 pos = new Vector3(x, yAltuera, 0f);

        GameObject go = Instantiate(auk.prefaba, pos, Quaternion.identity);
        go.name = auk.prefaba.name;
        go.SetActive(true);
    }

    private SortzekoObjektua Aukeratu(List<SortzekoObjektua> list)
    {
        if (list == null || list.Count == 0) return null;
        float guztira = 0f;
        foreach (SortzekoObjektua e in list) guztira += Mathf.Max(0.01f, e.aukera);
        float r = Random.value * guztira;
        float p = 0f;
        foreach (SortzekoObjektua e in list)
        {
            p += Mathf.Max(0.01f, e.aukera);
            if (r <= p) return e;
        }
        return list[list.Count - 1];
    }

    public static bool ItzuliPoolera(GameObject instance)
    {
        if (instance != null) Destroy(instance);
        return true;
    }
}

public class PoolIdentity : MonoBehaviour
{
    public int prefabId;
}
