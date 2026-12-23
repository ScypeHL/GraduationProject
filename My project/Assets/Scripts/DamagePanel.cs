using UnityEngine;
using UnityEngine.UI;

public class DamagePanel : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] float time;
    float current = 0;

    public void trigger() 
    {
        current = time;
        update_alpha(120);
    }

    private void update_alpha(float alpha)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, alpha);
    }

    private void FixedUpdate()
    {
        if (current > 0)
        {
            current -= Time.deltaTime;
            update_alpha((current / 3) / time);
        }else
        {
            gameObject.SetActive(false);
        }
    }
}
