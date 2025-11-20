using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class OyuncuKontrol : MonoBehaviour
{
    [Header("Yürüme Ayarları (Oyuncu 1: A/D)")]
    public float hareketHizi = 7f;

    [Header("Zıplama Ayarları (Oyuncu 2: Space)")]
    public float ziplamaGucu = 15f;
    public Transform zeminKontrolNoktasi;
    public LayerMask zeminKatmani;
    public float zeminKontrolYaricapi = 0.1f;

    [Header("Kazanma Ayarları")]
    public GameObject tebriklerMesajiObjesi;

    [Header("Kaybetme Ayarları")]
    public GameObject ezikMesajiObjesi;
    public float yenidenBaslatmaGecikmesi = 1.5f;

    private Rigidbody2D rb;
    private bool yerdeMi;
    private bool olduMu = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (olduMu || !this.enabled)
        {
            return;
        }

        yerdeMi = Physics2D.OverlapCircle(zeminKontrolNoktasi.position, zeminKontrolYaricapi, zeminKatmani);

        // --- OYUNCU 1: YÜRÜME KONTROLÜ (A ve D Tuşları) ---
        float yatayHareket = 0f;
        if (Input.GetKey(KeyCode.A)) { yatayHareket = -hareketHizi; }
        else if (Input.GetKey(KeyCode.D)) { yatayHareket = hareketHizi; }
        rb.linearVelocity = new Vector2(yatayHareket, rb.linearVelocity.y);

        // --- OYUNCU 2: ZIPLAMA KONTROLÜ (Boşluk Tuşu) ---
        if (Input.GetKeyDown(KeyCode.Space) && yerdeMi)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaGucu);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (olduMu) return;

        // BİTİŞ ÇİZGİSİ KONTROLÜ (DEĞİŞTİRDİĞİMİZ YER)
        if (other.CompareTag("Bitis"))
        {
            // Oyunu durdur
            rb.simulated = false;
            this.enabled = false;

            // Mevcut sahnenin Build Settings'deki sırasını al (örn: 0)
            int mevcutSahneIndex = SceneManager.GetActiveScene().buildIndex;
            // Sonraki sahnenin sırasını hesapla (örn: 1)
            int sonrakiSahneIndex = mevcutSahneIndex + 1;

            // Build Settings'deki toplam sahne sayısından daha küçükse...
            if (sonrakiSahneIndex < SceneManager.sceneCountInBuildSettings)
            {
                // Demek ki bir sonraki bölüm (Bölüm 2) var, onu yükle
                SceneManager.LoadScene(sonrakiSahneIndex);
            }
            else
            {
                // Demek ki bu son bölümdü, "Tebrikler" yazısını göster
                if (tebriklerMesajiObjesi != null)
                {
                    tebriklerMesajiObjesi.SetActive(true);
                }
            }
        }
        // ENGEL KONTROLÜ
        else if (other.CompareTag("EngelTag"))
        {
            olduMu = true;
            rb.simulated = false;

            if (ezikMesajiObjesi != null)
            {
                ezikMesajiObjesi.SetActive(true);
            }

            StartCoroutine(YenidenBaslatGecikmeli());
        }
    }

    IEnumerator YenidenBaslatGecikmeli()
    {
        yield return new WaitForSeconds(yenidenBaslatmaGecikmesi);
        // "Ezik" yazısı çıktığında mevcut sahneyi (hangi bölümdeysek onu) yeniden yükler
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}