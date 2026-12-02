using UnityEngine;

public class PaintingItem : MonoBehaviour
{
    [SerializeField] private string paintingName = "Sunset";
    [SerializeField] private int price = 100;
    [SerializeField] private float disappearDelay = 5f;

    public string PaintingName => paintingName;
    public int Price => price;

    public void Grabbed()
    {
        CancelInvoke(nameof(Disappear));
    }

    public void Released()
    {
        Invoke(nameof(Disappear), disappearDelay);
    }

    void Disappear()
    {
        Destroy(gameObject);
    }
}