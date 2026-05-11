using UnityEngine;

public class JokalariaMugitu : MonoBehaviour
{
    public float abiadura = 7f;

    [Header("Arcade kontrolak")]
    public bool arcadeModua = true;
    public float yMin = -4.15f;
    public float yMax = -1.35f;

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        // Arcade makina askok joysticka teklatu bezala bidaltzen dute:
        // A/D edo gezia ezker/eskuin, W/S edo gezia gora/behera.
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x = -1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x = 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y = 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y = -1f;

        Vector3 mugimendua = new Vector3(x, arcadeModua ? y : 0f, 0f);
        if (mugimendua.sqrMagnitude > 1f) mugimendua.Normalize();

        transform.position += mugimendua * abiadura * Time.deltaTime;

        Camera cam = Camera.main;
        float halfW = cam != null ? cam.orthographicSize * cam.aspect : 8f;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, -halfW + 0.7f, halfW - 0.7f);
        p.y = Mathf.Clamp(p.y, yMin, yMax);
        transform.position = p;
    }
}
