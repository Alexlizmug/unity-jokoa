
using UnityEngine;

public class ObjektuaErori : MonoBehaviour
{
    public static int AktiboKopurua = 0;
    public float abiadura = 2.6f;
    public float bizitzaMugaY = -5.8f;

    private void OnEnable()
    {
        AktiboKopurua++;
    }

    private void OnDisable()
    {
        AktiboKopurua = Mathf.Max(0, AktiboKopurua - 1);
    }

    private void Update()
    {
        float mult = JokoKudeatzailea.ObjektuAbiaduraBiderkatzailea;
        transform.position += Vector3.down * abiadura * mult * Time.deltaTime;
        if (transform.position.y < bizitzaMugaY)
            Destroy(gameObject);
    }

    public static void BerrezarriAktiboKopurua()
    {
        AktiboKopurua = 0;
    }
}
