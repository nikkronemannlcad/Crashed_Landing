using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPress : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioSource aus;
    [SerializeField] private AudioClip hover;
    [SerializeField] private AudioClip click;

    public void OnPointerEnter(PointerEventData eventData)
    {
        aus.PlayOneShot(hover);
    }

    public void playButton()
    {
        aus.PlayOneShot(click);
    }
}
