using UnityEngine;
using UnityEngine.UI;

public class UIHearts : MonoBehaviour
{
    public static UIHearts instance;

    public Image[] hearts;
    public Animator[] animators; // Nuevo

    public Sprite fullHeart;
    public Sprite emptyHeart;

    private int previousHearts;

    private void Awake()
    {
        instance = this;
    }

    public void UpdateHearts(int currentHearts)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            // Si ahora debe estar lleno
            if (i < currentHearts)
            {
                if (i >= previousHearts)
                {
                    animators[i].SetTrigger("Gain");
                }

                hearts[i].sprite = fullHeart;
            }
            else
            {
                if (i < previousHearts)
                {
                    animators[i].SetTrigger("Lose");
                }

                hearts[i].sprite = emptyHeart;
            }
        }

        previousHearts = currentHearts;
    }
}
