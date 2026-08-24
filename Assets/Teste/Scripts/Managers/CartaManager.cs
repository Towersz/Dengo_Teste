using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CartaManager : MonoBehaviour
{
    [SerializeField] Carta cartaPrefab;
    [SerializeField] Transform gridTransform;
    [SerializeField] Sprite[] sprites;
    
    private List<Sprite> spritePairs;

    Carta firstSelected;
    Carta secondSelected;
    int matchCount;

    public void IniciarJogo()
    {
        PrepareSprites();
        CreateCartas();
    }
    private void PrepareSprites()
    {
        spritePairs = new List<Sprite>();
        for (int i = 0; i < sprites.Length; i++)
        {
            spritePairs.Add(sprites[i]); 
            spritePairs.Add(sprites[i]);
        }
        RandomSprites(spritePairs);
    }

    void CreateCartas()
    {
        for (int i = 0; i < spritePairs.Count; i++)
        {
            Carta carta = Instantiate(cartaPrefab, gridTransform);
            carta.SetIcon(spritePairs[i]);
            carta.manager = this;
        }

    }

    public void CartaSelect(Carta carta)
    {
        if (carta.isSelected == false)
        {
            carta.Show();
        }

        if (firstSelected == null)
        {
            firstSelected = carta;
            return;
        }

        if (secondSelected == null)
        {
            secondSelected = carta;
            StartCoroutine(CheckMatch(firstSelected, secondSelected));
            firstSelected = null;
            secondSelected = null;
        }
    }

    IEnumerator CheckMatch(Carta a, Carta b)
    {
        yield return new WaitForSeconds(0.3f);
        if (a.showIcon == b.showIcon)
        {
            matchCount++;
            if (matchCount >= spritePairs.Count / 2)
            {

            }
        }
        else
        {
            a.Hide();
            b.Hide();
        }
    }

    void RandomSprites(List<Sprite> spritelist)
    {
        for (int i = spritelist.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            Sprite temp = spritelist[i];
            spritelist[i] = spritelist[randomIndex];
            spritelist[randomIndex] = temp;
        }
    }
}
