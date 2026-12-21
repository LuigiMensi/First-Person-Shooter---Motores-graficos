using UnityEngine;
using System.Collections;
public class EnemigoDispara : MonoBehaviour
{

    public int TiempoEspera;
    public GameObject Bala;
    public Transform PuntoDeDisparo;
    public int velocidadBalas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(disparoCoolDown());
    }

    // Update is called once per frame


    IEnumerator disparoCoolDown()
    {


        yield return new WaitForSeconds(TiempoEspera);
        GameObject newProjectile = Instantiate(Bala, PuntoDeDisparo.position + transform.forward, transform.rotation);

        newProjectile.GetComponent<Rigidbody>().AddForce(PuntoDeDisparo.up * velocidadBalas, ForceMode.Impulse);

        Destroy(newProjectile, 5f);

        StartCoroutine(disparoCoolDown());
        




    }
}
