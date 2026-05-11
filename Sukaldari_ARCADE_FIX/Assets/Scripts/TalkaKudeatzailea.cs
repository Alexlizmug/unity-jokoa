using UnityEngine;

public class TalkaKudeatzailea : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        KudeatuTalka(other != null ? other.gameObject : null);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        KudeatuTalka(collision != null ? collision.gameObject : null);
    }

    private void KudeatuTalka(GameObject obj)
    {
        if (obj == null) return;
        if (JokoKudeatzailea.Unekoa == null || !JokoKudeatzailea.Unekoa.jolasean) return;

        ObjektuDatuak datuak = obj.GetComponent<ObjektuDatuak>();
        if (datuak == null) return;

        if (datuak.puntuagarria)
        {
            int puntu = Mathf.Max(0, datuak.puntuak);
            JokoKudeatzailea.Unekoa.PuntuakGehitu(puntu);

            if (datuak.denboraGehitu > 0)
                JokoKudeatzailea.Unekoa.DenboraGehitu(datuak.denboraGehitu);
        }
        else
        {
            JokoKudeatzailea.Unekoa.BiziakKendu(1);
        }

        Destroy(obj);
    }
}
