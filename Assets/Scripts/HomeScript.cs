using UnityEngine;

public class HomeScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool isOccupied = false;

    public void Occupy()
    {
        isOccupied = true;
    }
}
