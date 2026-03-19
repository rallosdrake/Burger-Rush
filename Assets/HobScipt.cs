using UnityEngine;

public class HobScipt : MonoBehaviour
{
    public Transform cookPoint;

    private bool playerInRange = false;
    private Transform playerCarryPoint;
    private GameObject burgerOnHob;

    void Update()
    {
        if (!playerInRange) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            PlaceBurgerOnHob();
        }
    }

    void PlaceBurgerOnHob()
    {
        if (playerCarryPoint == null) return;
        if (burgerOnHob != null) return;

        if (playerCarryPoint.childCount == 0)
        {
            Debug.Log("Player is not carrying anything");
            return;
        }

        GameObject carriedBurger = playerCarryPoint.GetChild(0).gameObject;

        carriedBurger.transform.SetParent(cookPoint);
        carriedBurger.transform.localPosition = Vector3.zero;
        carriedBurger.transform.localRotation = Quaternion.identity;

        burgerOnHob = carriedBurger;

        Debug.Log("Burger placed on hob");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            Transform foundCarryPoint = other.transform.Find("CarryPoint");
            if (foundCarryPoint != null)
            {
                playerCarryPoint = foundCarryPoint;
            }

            Debug.Log("Player entered hob area");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            playerCarryPoint = null;

            Debug.Log("Player left hob area");
        }
    }
}