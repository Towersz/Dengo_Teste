using UnityEngine;
using PrimeTween;
using UnityEngine.EventSystems;

public class Botao_Anim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] float apertoScale = 0.8f;
    [SerializeField] float duracao = 0.1f;
    Vector3 originalScale;

    void Awake()
    {
        originalScale= transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Tween.StopAll(transform);

        Tween.Scale(transform, originalScale * apertoScale, duracao);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Tween.StopAll(transform);

        Sequence.Create().Chain(Tween.Scale(transform, 
            originalScale * 1.1f, 
            duracao))
            .Chain(
                Tween.Scale(transform, originalScale,duracao));

    }
}
