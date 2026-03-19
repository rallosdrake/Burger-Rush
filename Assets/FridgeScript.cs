using UnityEngine;

public class FridgeScript : MonoBehaviour
{
    public GameObject burgerPrefab;
    public Transform carryPoint;
    public Vector3 carryScale = new Vector3(0.75f, 0.75f, 0.75f);

    private bool playerInRange = false;
    private GameObject carriedBurger;

    void Update()
    {
        if (!playerInRange) return;

        if (playerInRange && Input.GetKeyDown(KeyCode.E) && carriedBurger == null)
        {
            Debug.Log("Picked up burger");

            carriedBurger = Instantiate(burgerPrefab, carryPoint);
            carriedBurger.transform.localPosition = Vector3.zero;
            carriedBurger.transform.localRotation = Quaternion.identity;
            carriedBurger.transform.localScale = carryScale;
        }
        else if (Input.GetKeyDown(KeyCode.E) && carriedBurger != null)
        {
            Debug.Log("Dropped burger");
            Destroy(carriedBurger);
            carriedBurger = null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {         
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player entered fridge area");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("Player left fridge area");
        }
    }
}