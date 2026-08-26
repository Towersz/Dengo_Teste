using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CartaManager : MonoBehaviour
{
    [Header("Cartas")]
    [SerializeField] Carta cartaPrefab;
    [SerializeField] Transform gridTransform;
    [SerializeField] Sprite[] sprites;

    [Header("Tempo")]
    [SerializeField] float tempoDeJogo = 45f;
    [SerializeField] TMP_Text tempoText;
    [Header("Pontuação")]
    [SerializeField] int pontosMaximo = 2000;
    [SerializeField]  int pontosMinimo = 900;

    int pontos;

     List<Sprite> spritePairs;

    [SerializeField]GameManager panelManager;
    Carta firstSelected;
    Carta secondSelected;
    int matchCount;

    float tempoRestante;
    bool jogoAtivo;
    

    public void IniciarJogo()
    {
        LimparCartas();

        matchCount = 0;

        firstSelected = null;
        secondSelected = null;

        PrepareSprites();
        CreateCartas();

        

        tempoRestante = tempoDeJogo;
        jogoAtivo = true;

        AtualizarTempo();
    }

    private void Update()
    {
        if (!jogoAtivo)
        {
            return;
        }
        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            jogoAtivo = false;
            AtualizarTempo();
            pontos = CalcularPontos();

            Derrota();

            return;
        }

        AtualizarTempo();
    }

    private void AtualizarTempo()
    {
        int minutos = Mathf.FloorToInt(tempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tempoRestante % 60f);

        tempoText.text = $"{minutos:00}:{segundos:00}";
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
        if (!jogoAtivo)
        {
            return;
        }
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
                FimJogo();
            }
        }
        else
        {
            a.Hide();
            b.Hide();
        }
    }

    private void FimJogo()
    {
        jogoAtivo = false;
        pontos = CalcularPontos();

        if (pontos >= pontosMinimo)
        {
            Vitoria();
        }
        else
        {
            Derrota();
        }
    }

    private void Vitoria()
    {
        panelManager.ShowResultado(true, pontos);
    }

    private void Derrota()
    {
        panelManager.ShowResultado(false,pontos);
    }

    private void LimparCartas()
    {
        foreach (Transform carta in gridTransform)
        {
            Destroy(carta.gameObject);
        }
    }

    private int CalcularPontos()
    {
        float porcentagemTempo = tempoRestante / tempoDeJogo;

        return Mathf.RoundToInt(pontosMaximo * porcentagemTempo);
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
