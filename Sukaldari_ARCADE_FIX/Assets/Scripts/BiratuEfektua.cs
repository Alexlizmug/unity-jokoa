using UnityEngine;

public class BiratuEfektua : MonoBehaviour
{
    public float biraketaAbiadura = 120f;

    private void Update()
    {
        if (JokoKudeatzailea.Unekoa != null && !JokoKudeatzailea.Unekoa.jolasean)
        {
            return;
        }
        transform.Rotate(0f, 0f, biraketaAbiadura * Time.deltaTime);
    }
}
