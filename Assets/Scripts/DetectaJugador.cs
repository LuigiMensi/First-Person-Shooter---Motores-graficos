using UnityEngine;

public class DetectaJugador : MonoBehaviour
{

    public GameObject BulletToCreate;
    public Transform DondeCrearlo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PlayerTecho"))
        {
            Debug.Log("Prota es detectado por volador!");

            Instantiate(BulletToCreate, DondeCrearlo.position, Quaternion.identity);




        }



    }


}
