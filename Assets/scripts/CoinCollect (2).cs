using System;
using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [SerializeField] private ParticleSystem effect;

    private int coinsCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (other == null || !string.Equals(other.gameObject.tag, "coin", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Vector3 collectedAt = other.transform.position;
        Destroy(other.gameObject);
        coinsCollected++;
        GameProgress.AddCoins(1);

        if (effect != null)
        {
            effect.transform.position = collectedAt;
            effect.Play();
        }

        LepeshkaProceduralAudio.PlayTone(GetComponent<AudioSource>(), 920f, 0.12f, 0.35f);
        LepeshkaLevelFlow flow = GetComponent<LepeshkaLevelFlow>();
        if (flow != null)
        {
            flow.NotifySeedCollected();
        }
    }
}
