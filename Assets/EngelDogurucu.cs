using System.Collections;
using UnityEngine;

public class EngelDogurucu : MonoBehaviour
{
    public GameObject engelPrefab; // Kırmızı Engel kalıbı buraya gelecek
    public float dogurmaAraligi = 3f; // Kaç saniyede bir engel gelecek
    public Vector2 hareketYonuVeHizi; // Engel hangi yönde ve hızda gidecek

    void Start()
    {
        // Engelleri sonsuz döngüde doğurmak için Coroutine başlat
        StartCoroutine(EngelDogurmaRutini());
    }

    IEnumerator EngelDogurmaRutini()
    {
        while (true) // Sonsuz döngü
        {
            // 1. Belirlenen saniye kadar bekle
            yield return new WaitForSeconds(dogurmaAraligi);

            // 2. Engeli oluştur (Spawner'ın olduğu yerde)
            GameObject yeniEngel = Instantiate(engelPrefab, transform.position, Quaternion.identity);

            // 3. Oluşan engelin Rigidbody'sine ulaşıp hızı ayarla
            Rigidbody2D engelRb = yeniEngel.GetComponent<Rigidbody2D>();
            if (engelRb != null)
            {
                engelRb.linearVelocity = hareketYonuVeHizi;
            }

            // 4. Ekran dışına çıkan engelleri 10 saniye sonra yok et (performans için)
            Destroy(yeniEngel, 10f);
        }
    }
}