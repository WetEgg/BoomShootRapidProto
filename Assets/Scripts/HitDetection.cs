using UnityEngine;
using UnityEngine.UI;

public class HitDetection : MonoBehaviour
{
    [SerializeField] private float fadeSpeed = 0.01f;
    [SerializeField] private Image image;

    void Update()
    {
        if(image.color.a > 0)
        {
            Color color = image.color;
            color.a -= fadeSpeed;
            image.color = color;
        }
    }

    public void TookDamage()
    {
        Color color = image.color;
        color.a = 1;
        image.color = color;
    }
}
