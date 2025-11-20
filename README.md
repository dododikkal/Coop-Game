# Two-Player Co-op Climber (İki Kişilik Kule Tırmanışı)

Bu proje, Unity oyun motoru kullanılarak geliştirilmiş, yerel işbirliğine (local co-op) dayalı 2D bir platform oyunudur. Oyunun temel mekaniği, oyuncuların birbirine tam bağımlı olması üzerine kuruludur.

## 🎮 Oyun Hakkında
Sıradan platform oyunlarının aksine, bu oyunda tek bir karakteri iki kişi kontrol eder:
* **1. Oyuncu:** Karakterin sadece **sağa ve sola** gitmesini sağlar.
* **2. Oyuncu:** Karakterin sadece **zıplamasını** sağlar.

Bu mekanik, oyuncuların sürekli iletişim kurmasını ve zamanlamayı birlikte ayarlamasını zorunlu kılar.

## 🕹️ Kontroller (Tek Klavye)

| Oyuncu | Görev | Tuşlar |
| :--- | :--- | :--- |
| **Oyuncu 1** | Yürüme (Hareket) | **A** (Sol) - **D** (Sağ) |
| **Oyuncu 2** | Zıplama | **Boşluk (Space)** |

## 🚀 Özellikler
* **İşbirliği Odaklı Oynanış:** Biri olmadan diğeri oyunu tamamlayamaz.
* **Sonsuz Engel Sistemi:** 4 farklı yönden rastgele gelen engeller (Spawner sistemi).
* **Bölüm Geçiş Sistemi:** Bitiş çizgisine ulaşıldığında otomatik olarak bir sonraki zorluk seviyesine (Level 2) geçiş.
* **Kazanma/Kaybetme Durumları:** Hata yapıldığında "EZİK" mesajı ile cezalandırma, bitirildiğinde "TEBRİKLER" mesajı.
* **Fizik Tabanlı Mekanikler:** Unity 2D Fizik motoru (Rigidbody2D & Colliders).

---
*Bu proje Unity 2D kullanılarak eğitim amaçlı geliştirilmiştir.*
