using UnityEngine;

public class PaintingItem : MonoBehaviour
{
    [SerializeField] private string paintingName = "Sunset";
    [SerializeField] private int price = 100;

    public string PaintingName => paintingName;
    public int Price => price;
}